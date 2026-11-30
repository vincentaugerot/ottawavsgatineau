// The verification of a deployment of the site and the API (task 5.14), read over HTTP as a visitor reads them: the site closed by its
// password, each kind of page served with its headers, the page 404 with its status, the redirects, the indexing closed, and the API
// with its health, its CORS for the origin of the site and a 400 of POST /waitlist that writes nothing. scripts/verify-deployment.ts
// runs it on the domains after each deployment (web.yml), scripts/rehearse-deployment.ts on the two images started on this machine.
// Each check gives its verdict and what it read: none stops the others.
import { kindOf, type PageKind } from "../../perf/kinds.ts";

/** What a deployment is: the origins of the site and of the API, the password of the site, and the hosts redirected to the site. */
export interface Deployment {
  /** The origin of the site, such as https://ottawavsgatineau.com. */
  readonly site: string;
  /** The origin of the API, such as https://api.ottawavsgatineau.com. */
  readonly api: string;
  /** The user and the password of the site while it is closed (complement of D9 of 2026-11-28). */
  readonly user: string;
  readonly password: string;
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
  const authorization = `Basic ${Buffer.from(`${deployment.user}:${deployment.password}`).toString("base64")}`;
  const page = (path: string, headers: Record<string, string> = {}): Promise<Response> =>
    fetch(new URL(path, deployment.site).href, { headers: { Authorization: authorization, "Accept-Encoding": "gzip", ...headers }, redirect: "manual" });

  await check("site: health check, without the password", async () => {
    const response = await fetch(new URL("/health", deployment.site).href, { redirect: "manual" });
    expectStatus(response, 200);
    return "200";
  });

  await check("site: closed by its password", async () => {
    const response = await fetch(new URL("/fr/", deployment.site).href, { redirect: "manual" });
    expectStatus(response, 401);
    const challenge = response.headers.get("www-authenticate") ?? "";
    if (!/^Basic\b/i.test(challenge)) {
      throw new Error(`401 without a Basic challenge: WWW-Authenticate is "${challenge}".`);
    }
    const wrong = await fetch(new URL("/fr/", deployment.site).href, { headers: { Authorization: `Basic ${Buffer.from(`${deployment.user}:not-the-password`).toString("base64")}` }, redirect: "manual" });
    expectStatus(wrong, 401);
    return "401 without the password and with a wrong one";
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
      expectNoindex(html);
      expectNoThirdPartyScript(html, deployment.site);
      return "200, compressed, its headers, noindex, no script of a third party";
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

  await check("site: robots.txt keeps every crawler out", async () => {
    const response = await page("/robots.txt");
    expectStatus(response, 200);
    const text = await response.text();
    if (!/^User-agent: \*\s*$/m.test(text) || !/^Disallow: \/\s*$/m.test(text)) {
      throw new Error(`robots.txt does not keep every crawler out: ${JSON.stringify(text)}.`);
    }
    return "Disallow: /";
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
    // The health check of Railway calls /health on a host of its own: never redirected, never asked for the password.
    await check(`site: the health check on ${origin}, neither redirected nor closed`, async () => {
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
  if (cspSources(policy, "script-src").some((source) => source !== "'self'")) {
    throw new Error(`The content security policy allows scripts beyond the site: ${cspSources(policy, "script-src").join(" ")}.`);
  }
}

function expectNoindex(html: string): void {
  if (!/<meta name="robots" content="noindex[^"]*">/.test(html)) {
    throw new Error("The page says no noindex: the indexing is closed until the launch.");
  }
}

function expectNoThirdPartyScript(html: string, site: string): void {
  for (const match of html.matchAll(/<script\b[^>]*\bsrc="([^"]+)"/g)) {
    const source = new URL(match[1] ?? "", site);
    if (source.origin !== new URL(site).origin) {
      throw new Error(`The page loads a script of ${source.origin}.`);
    }
  }
}

function escape(text: string): string {
  return text.replace(/[.*+?^${}()|[\]\\]/g, "\\$&");
}
