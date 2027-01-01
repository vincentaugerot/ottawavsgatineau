// The verification of a deployment of the site and the API (task 5.14), read over HTTP as a visitor reads them: the site open without
// a password (complement of D9 of 2026-12-04), each kind of page served with its headers, the page 404 with its status, the
// redirects, the indexing open but for the page 404, and the API with its health, its CORS for the origin of the site and a 400 of
// POST /waitlist that writes nothing. scripts/verify-deployment.ts runs it on the domains after each deployment (web.yml),
// scripts/rehearse-deployment.ts on the two images started on this machine. Each check gives its verdict and what it read: none
// stops the others.
import { kindOf, type PageKind } from "../../perf/kinds.ts";
import { audienceOrigin, audienceScript } from "../../src/seo/audience.ts";

/** What a deployment is: the origins of the site and of the API, and the hosts redirected to the site. */
export interface Deployment {
  /** The origin of the site, such as https://ottawavsgatineau.com. */
  readonly site: string;
  /** The origin of the API, such as https://api.ottawavsgatineau.com. */
  readonly api: string;
  /** Other origins of the site, each redirected to `site` with its path, such as https://www.ottawavsgatineau.com. */
  readonly otherOrigins: readonly string[];
}

export interface CheckResult {
  readonly name: string;
  readonly ok: boolean;
  readonly detail: string;
}

/** A fetch that never follows a redirect, so that a check reads the redirect itself. */
export type Fetch = (url: string, init?: RequestInit) => Promise<Response>;

/** The headers that every page of the site sends (web/deploy/Caddyfile). */
export const securityHeaders = ["strict-transport-security", "x-content-type-options", "x-frame-options", "referrer-policy", "content-security-policy"] as const;

/** Runs every check of a deployment, in order. */
export async function verifyDeployment(deployment: Deployment, fetch: Fetch): Promise<CheckResult[]> {
  const results: CheckResult[] = [];
  const check = async (name: string, run: () => Promise<string>): Promise<void> => {
    try {
      results.push({ name, ok: true, detail: await run() });
    } catch (error) {
      results.push({ name, ok: false, detail: error instanceof Error ? error.message : String(error) });
    }
  };
  const page = (path: string, headers: Record<string, string> = {}): Promise<Response> =>
    fetch(new URL(path, deployment.site).href, { headers: { "Accept-Encoding": "gzip", ...headers }, redirect: "manual" });

  await check("site: health check", async () => {
    const response = await fetch(new URL("/health", deployment.site).href, { redirect: "manual" });
    expectStatus(response, 200);
    return "200";
  });

  await check("site: open without a password", async () => {
    const response = await fetch(new URL("/fr/", deployment.site).href, { redirect: "manual" });
    expectStatus(response, 200);
    const challenge = response.headers.get("www-authenticate");
    if (challenge !== null) {
      throw new Error(`The home page asks for a password: WWW-Authenticate is "${challenge}".`);
    }
    return "200, no WWW-Authenticate";
  });

  await check("site: the root leads to /fr/", async () => {
    const response = await fetch(new URL("/", deployment.site).href, { redirect: "manual" });
    expectRedirect(response, [301, 302, 307, 308], new URL("/fr/", deployment.site).href, deployment.site);
    return `${response.status} to /fr/`;
  });

  let paths: string[] = [];
  await check("site: the site map", async () => {
    const response = await page("/sitemap.xml");
    expectStatus(response, 200);
    paths = sitemapPaths(await response.text());
    if (paths.length === 0) {
      throw new Error("The site map names no page.");
    }
    return `${paths.length} pages`;
  });

  let hashedAsset: string | undefined;
  for (const [kind, path] of onePagePerKind(paths)) {
    await check(`site: a page of the kind ${kind}, ${path}`, async () => {
      const response = await page(path);
      expectStatus(response, 200);
      // Read first: the file of _astro/ that its check reads does not depend on the headers of the page.
      const html = await response.text();
      hashedAsset ??= html.match(/(?:href|src)="(\/_astro\/[^"]+\.(?:css|js))"/)?.[1];
      expectHeader(response, "content-type", /^text\/html\b/);
      expectHeader(response, "content-encoding", /^(gzip|zstd)$/);
      expectHeader(response, "cache-control", /\bno-cache\b/);
      for (const header of securityHeaders) {
        expectHeader(response, header, /./);
      }
      expectConnectSrc(response.headers.get("content-security-policy") ?? "", deployment.api);
      expectIndexable(response, html);
      expectNoThirdPartyScript(html, deployment.site);
      return "200, compressed, its headers, open to indexing, its only third-party script the one that counts the visits";
    });
  }

  await check("site: a file of _astro/ kept a year", async () => {
    if (hashedAsset === undefined) {
      throw new Error("No page names a file of /_astro/.");
    }
    const response = await page(hashedAsset);
    expectStatus(response, 200);
    expectHeader(response, "cache-control", /\bimmutable\b/);
    return hashedAsset;
  });

  await check("site: an unknown address answered with the page 404 and its status", async () => {
    const response = await page("/fr/cette-page-n-existe-pas/");
    expectStatus(response, 404);
    expectHeader(response, "content-type", /^text\/html\b/);
    for (const header of securityHeaders) {
      expectHeader(response, header, /./);
    }
    expectNoindex(await response.text());
    return "404, the page 404.html";
  });

  await check("site: robots.txt lets every crawler in and names the site map", async () => {
    const response = await page("/robots.txt");
    expectStatus(response, 200);
    const text = await response.text();
    if (!/^User-agent: \*\s*$/m.test(text) || !/^Allow: \/\s*$/m.test(text) || /^Disallow: \S/m.test(text)) {
      throw new Error(`robots.txt does not let every crawler in: ${JSON.stringify(text)}.`);
    }
    const sitemap = new URL("/sitemap.xml", deployment.site).href;
    if (/^Sitemap: (\S+)\s*$/m.exec(text)?.[1] !== sitemap) {
      throw new Error(`robots.txt does not name the site map ${sitemap}: ${JSON.stringify(text)}.`);
    }
    return `Allow: /, ${sitemap}`;
  });

  if (new URL(deployment.site).protocol === "https:") {
    await check("site: HTTP redirected to HTTPS", async () => {
      const http = new URL("/fr/", deployment.site);
      http.protocol = "http:";
      const response = await fetch(http.href, { redirect: "manual" });
      expectRedirect(response, [301, 302, 307, 308], new URL("/fr/", deployment.site).href, deployment.site);
      return `${response.status}`;
    });
  }

  for (const origin of deployment.otherOrigins) {
    // The health check of Railway calls /health on a host of its own: never redirected.
    await check(`site: the health check on ${origin}, not redirected`, async () => {
      const response = await fetch(new URL("/health", origin).href, { redirect: "manual" });
      expectStatus(response, 200);
      return "200";
    });
    await check(`site: ${origin} redirected with its path`, async () => {
      const path = "/fr/methode/?verification=1";
      const response = await fetch(new URL(path, origin).href, { redirect: "manual" });
      expectRedirect(response, [301, 308], new URL(path, deployment.site).href, origin);
      return `${response.status} to ${new URL(path, deployment.site).href}`;
    });
  }

  await check("API: health check", async () => {
    const response = await fetch(new URL("/health", deployment.api).href, { redirect: "manual" });
    expectStatus(response, 200);
    const text = await response.text();
    if (text !== "Healthy") {
      throw new Error(`The health check says "${text}".`);
    }
    return "Healthy";
  });

  await check("API: a read from the site, its CORS and its compression", async () => {
    const response = await fetch(new URL("/waitlist/consent", deployment.api).href, { headers: { Origin: deployment.site, "Accept-Encoding": "br, gzip" }, redirect: "manual" });
    expectStatus(response, 200);
    expectHeader(response, "access-control-allow-origin", new RegExp(`^${escape(deployment.site)}$`));
    expectHeader(response, "content-encoding", /^(br|gzip)$/);
    return "200, allowed for the site, compressed";
  });

  await check("API: no CORS for another origin", async () => {
    const response = await fetch(new URL("/waitlist/consent", deployment.api).href, { headers: { Origin: "https://example.com" }, redirect: "manual" });
    expectStatus(response, 200);
    const allowed = response.headers.get("access-control-allow-origin");
    if (allowed !== null) {
      throw new Error(`Access-Control-Allow-Origin is "${allowed}" for https://example.com.`);
    }
    return "no Access-Control-Allow-Origin";
  });

  await check("API: the sign-up to the waitlist allowed for the site", async () => {
    const response = await fetch(new URL("/waitlist", deployment.api).href, {
      method: "OPTIONS",
      headers: { Origin: deployment.site, "Access-Control-Request-Method": "POST", "Access-Control-Request-Headers": "content-type" },
      redirect: "manual",
    });
    expectStatus(response, 204);
    expectHeader(response, "access-control-allow-origin", new RegExp(`^${escape(deployment.site)}$`));
    expectHeader(response, "access-control-allow-methods", /\bPOST\b/);
    expectHeader(response, "access-control-allow-headers", /\bcontent-type\b/i);
    return "204, POST and Content-Type allowed";
  });

  // A body without any field: the validator answers before the handler, so no row is written (task 4.11).
  await check("API: a sign-up refused with 400, nothing written", async () => {
    const response = await fetch(new URL("/waitlist", deployment.api).href, {
      method: "POST",
      headers: { Origin: deployment.site, "Content-Type": "application/json" },
      body: "{}",
      redirect: "manual",
    });
    expectStatus(response, 400);
    expectHeader(response, "content-type", /^application\/problem\+json\b/);
    const problem = (await response.json()) as { errors?: Record<string, unknown> };
    if (problem.errors?.["email"] === undefined) {
      throw new Error(`The 400 names no error under email: ${JSON.stringify(problem)}.`);
    }
    return "400 under email";
  });

  return results;
}

/** The paths of the pages of a site map, in its order. */
export function sitemapPaths(xml: string): string[] {
  return [...xml.matchAll(/<loc>([^<]+)<\/loc>/g)].map((match) => new URL(match[1] ?? "").pathname);
}

/** The first page of each kind (perf/kinds.ts), in the order of the site map; a path of no kind is left out. */
export function onePagePerKind(paths: readonly string[]): Map<PageKind, string> {
  const pages = new Map<PageKind, string>();
  for (const path of paths) {
    let kind: PageKind;
    try {
      kind = kindOf(path);
    } catch {
      continue;
    }
    if (!pages.has(kind)) {
      pages.set(kind, path);
    }
  }
  return pages;
}

/** The sources of the content security policy that a page may call, such as `connect-src 'self' https://api.example`. */
export function cspSources(policy: string, directive: string): string[] {
  for (const part of policy.split(";")) {
    const [name, ...sources] = part.trim().split(/\s+/);
    if (name === directive) {
      return sources;
    }
  }
  return [];
}

function expectStatus(response: Response, status: number): void {
  if (response.status !== status) {
    throw new Error(`Status ${response.status}, expected ${status}.`);
  }
}

function expectHeader(response: Response, name: string, pattern: RegExp): void {
  const value = response.headers.get(name);
  if (value === null || !pattern.test(value)) {
    throw new Error(`The header ${name} is ${value === null ? "missing" : `"${value}"`}, expected ${pattern}.`);
  }
}

function expectRedirect(response: Response, statuses: readonly number[], target: string, base: string): void {
  if (!statuses.includes(response.status)) {
    throw new Error(`Status ${response.status}, expected a redirect (${statuses.join(", ")}).`);
  }
  const location = response.headers.get("location");
  if (location === null || new URL(location, base).href !== target) {
    throw new Error(`Redirected to ${location ?? "nowhere"}, expected ${target}.`);
  }
}

function expectConnectSrc(policy: string, api: string): void {
  const sources = cspSources(policy, "connect-src");
  if (!sources.includes(new URL(api).origin)) {
    throw new Error(`The content security policy lets a page call ${sources.join(" ") || "nothing"}, not the API at ${api}.`);
  }
  if (!sources.includes(audienceOrigin) || !cspSources(policy, "script-src").includes(audienceOrigin)) {
    throw new Error(`The content security policy refuses the measure of the audience at ${audienceOrigin}.`);
  }
  if (cspSources(policy, "script-src").some((source) => source !== "'self'" && source !== audienceOrigin)) {
    throw new Error(`The content security policy allows scripts beyond the site: ${cspSources(policy, "script-src").join(" ")}.`);
  }
}

const noindex = /<meta name="robots" content="noindex[^"]*">/;

/** A page of the site map: nothing asks a search engine to leave it out, neither the page nor its headers. */
function expectIndexable(response: Response, html: string): void {
  if (noindex.test(html) || /noindex/i.test(response.headers.get("x-robots-tag") ?? "")) {
    throw new Error("The page says noindex: the indexing is open since the launch.");
  }
}

/** The page 404, which stays out of the search engines. */
function expectNoindex(html: string): void {
  if (!noindex.test(html)) {
    throw new Error("The page says no noindex: it must stay out of the search engines.");
  }
}

/** No script of another origin but the one that counts the visits, which every page loads. */
function expectNoThirdPartyScript(html: string, site: string): void {
  if (!html.includes(`src="${audienceScript}"`)) {
    throw new Error("The page does not load the script that counts the visits.");
  }
  for (const match of html.matchAll(/<script\b[^>]*\bsrc="([^"]+)"/g)) {
    const source = new URL(match[1] ?? "", site);
    if (source.origin !== new URL(site).origin && source.href !== audienceScript) {
      throw new Error(`The page loads a script of ${source.origin}.`);
    }
  }
}

function escape(text: string): string {
  return text.replace(/[.*+?^${}()|[\]\\]/g, "\\$&");
}
