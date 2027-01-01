// The verification of a deployment (task 5.14, scripts/deployment/checks.ts), on a deployment that this test serves from memory: a
// sound one passes every check, and each defect that a deployment can have fails its own check, the others still passing. The
// rehearsal (pnpm deployment:rehearse) runs the same checks on the two images, and web.yml on the domains.
import { describe, expect, it } from "vitest";
import { cspSources, onePagePerKind, sitemapPaths, verifyDeployment, type CheckResult, type Deployment, type Fetch } from "../../scripts/deployment/checks.ts";

const deployment: Deployment = {
  site: "https://site.example",
  api: "https://api.example",
  otherOrigins: ["https://other.example"],
};

const policy = "default-src 'self'; script-src 'self' https://stats.sidehub.io; style-src 'self' 'unsafe-inline'; connect-src 'self' https://api.example https://stats.sidehub.io; frame-ancestors 'none'";
const pagePaths = ["/fr/", "/fr/foyers-types/", "/fr/foyers-types/personne-seule/", "/fr/methode/", "/fr/methode/sources/"];

/** What a deployment answers, as the server of web/deploy/Caddyfile and the API answer it; each defect changes one answer. */
interface Behaviour {
  closed: boolean;
  notFoundStatus: number;
  notFoundPage: string;
  robots: string;
  policy: string;
  page: string;
  otherHostRedirect: boolean;
  healthRedirected: boolean;
  allowOrigin: (origin: string) => string | null;
  waitlistStatus: number;
  compressed: boolean;
}

const sound: Behaviour = {
  closed: false,
  notFoundStatus: 404,
  notFoundPage: '<html><head><meta name="robots" content="noindex"></head></html>',
  robots: "User-agent: *\nAllow: /\n\nSitemap: https://site.example/sitemap.xml\n",
  policy,
  page: '<html><head><link rel="stylesheet" href="/_astro/Layout.abc.css"><script type="module" src="/_astro/Simulator.def.js"></script><script defer src="https://stats.sidehub.io/83p34mrdvk.js"></script></head></html>',
  otherHostRedirect: true,
  healthRedirected: false,
  allowOrigin: (origin) => (origin === "https://site.example" ? origin : null),
  waitlistStatus: 400,
  compressed: true,
};

function served(behaviour: Behaviour): Fetch {
  return async (url, init) => {
    const target = new URL(url);
    const headers = new Headers(init?.headers);
    const html = (status: number, body: string): Response =>
      new Response(body, {
        status,
        headers: {
          "Content-Type": "text/html; charset=utf-8",
          ...(behaviour.compressed ? { "Content-Encoding": "gzip" } : {}),
          "Cache-Control": "no-cache",
          "Strict-Transport-Security": "max-age=31536000",
          "X-Content-Type-Options": "nosniff",
          "X-Frame-Options": "DENY",
          "Referrer-Policy": "strict-origin-when-cross-origin",
          "Content-Security-Policy": behaviour.policy,
        },
      });

    if (target.origin === "https://api.example") {
      const origin = headers.get("origin");
      const allowed = origin === null ? null : behaviour.allowOrigin(origin);
      const cors: Record<string, string> = allowed === null ? {} : { "Access-Control-Allow-Origin": allowed };
      if (target.pathname === "/health") {
        return new Response("Healthy", { status: 200 });
      }
      if (target.pathname === "/waitlist/consent") {
        return new Response("{}", { status: 200, headers: { ...cors, "Content-Encoding": "br", "Content-Type": "application/json" } });
      }
      if (target.pathname === "/waitlist" && init?.method === "OPTIONS") {
        return new Response(null, { status: 204, headers: { ...cors, "Access-Control-Allow-Methods": "GET,POST", "Access-Control-Allow-Headers": "Content-Type" } });
      }
      if (target.pathname === "/waitlist" && init?.method === "POST") {
        return new Response(JSON.stringify({ errors: { email: ["Le courriel est requis."] } }), { status: behaviour.waitlistStatus, headers: { ...cors, "Content-Type": "application/problem+json" } });
      }
      return new Response(null, { status: 404 });
    }

    if (target.pathname === "/health") {
      return target.origin !== "https://site.example" && behaviour.healthRedirected
        ? new Response(null, { status: 301, headers: { Location: `https://site.example${target.pathname}` } })
        : new Response("ok", { status: 200 });
    }
    if (target.origin === "https://other.example") {
      return behaviour.otherHostRedirect ? new Response(null, { status: 301, headers: { Location: `https://site.example${target.pathname}${target.search}` } }) : html(200, behaviour.page);
    }
    if (target.protocol === "http:") {
      return new Response(null, { status: 308, headers: { Location: url.replace("http:", "https:") } });
    }
    if (target.pathname === "/") {
      return new Response(null, { status: 302, headers: { Location: "/fr/" } });
    }
    if (behaviour.closed) {
      return new Response(null, { status: 401, headers: { "WWW-Authenticate": 'Basic realm="Ottawa vs Gatineau"' } });
    }
    if (target.pathname === "/sitemap.xml") {
      return new Response(`<urlset>${pagePaths.map((path) => `<url><loc>https://site.example${path}</loc></url>`).join("")}</urlset>`, { status: 200 });
    }
    if (target.pathname === "/robots.txt") {
      return new Response(behaviour.robots, { status: 200 });
    }
    if (target.pathname.startsWith("/_astro/")) {
      return new Response("body{}", { status: 200, headers: { "Cache-Control": "public, max-age=31536000, immutable" } });
    }
    if (pagePaths.includes(target.pathname)) {
      return html(200, behaviour.page);
    }
    return html(behaviour.notFoundStatus, behaviour.notFoundPage);
  };
}

async function failuresOf(changes: Partial<Behaviour>): Promise<CheckResult[]> {
  return (await verifyDeployment(deployment, served({ ...sound, ...changes }))).filter((result) => !result.ok);
}

describe("the verification of a deployment", () => {
  it("passes every check of a sound deployment", async () => {
    const results = await verifyDeployment(deployment, served(sound));

    expect(results.filter((result) => !result.ok)).toEqual([]);
    expect(results.map((result) => result.name)).toEqual([
      "site: health check",
      "site: open without a password",
      "site: the root leads to /fr/",
      "site: the site map",
      "site: a page of the kind home, /fr/",
      "site: a page of the kind archetypes, /fr/foyers-types/",
      "site: a page of the kind archetype, /fr/foyers-types/personne-seule/",
      "site: a page of the kind method, /fr/methode/",
      "site: a page of the kind sources, /fr/methode/sources/",
      "site: a file of _astro/ kept a year",
      "site: an unknown address answered with the page 404 and its status",
      "site: robots.txt lets every crawler in and names the site map",
      "site: HTTP redirected to HTTPS",
      "site: the health check on https://other.example, not redirected",
      "site: https://other.example redirected with its path",
      "API: health check",
      "API: a read from the site, its CORS and its compression",
      "API: no CORS for another origin",
      "API: the sign-up to the waitlist allowed for the site",
      "API: a sign-up refused with 400, nothing written",
    ]);
  });

  it("fails a site still closed by a password", async () => {
    const failures = await failuresOf({ closed: true });

    expect(failures.map((result) => result.name)).toContain("site: open without a password");
    expect(failures[0]?.detail).toBe("Status 401, expected 200.");
  });

  it("fails a page 404 served with the status 200", async () => {
    const failures = await failuresOf({ notFoundStatus: 200 });

    expect(failures.map((result) => result.name)).toEqual(["site: an unknown address answered with the page 404 and its status"]);
    expect(failures[0]?.detail).toBe("Status 200, expected 404.");
  });

  it("fails a robots.txt that keeps crawlers out, or that does not name the site map of the site", async () => {
    for (const robots of ["User-agent: *\nDisallow: /\n", "User-agent: *\nAllow: /\n", "User-agent: *\nAllow: /\n\nSitemap: https://other.example/sitemap.xml\n"]) {
      expect((await failuresOf({ robots })).map((result) => result.name)).toEqual(["site: robots.txt lets every crawler in and names the site map"]);
    }
  });

  it("fails every page of a content security policy that does not let the pages call the API", async () => {
    const failures = await failuresOf({ policy: "default-src 'self'; script-src 'self'; connect-src 'self'" });

    expect(failures).toHaveLength(pagePaths.length);
    expect(failures[0]?.detail).toBe("The content security policy lets a page call 'self', not the API at https://api.example.");
  });

  it("fails a content security policy that runs the scripts of another origin", async () => {
    const failures = await failuresOf({ policy: policy.replace("script-src 'self'", "script-src 'self' https://static.cloudflareinsights.com") });

    expect(failures[0]?.detail).toBe("The content security policy allows scripts beyond the site: 'self' https://static.cloudflareinsights.com https://stats.sidehub.io.");
  });

  it("fails a page that loads a script of a third party", async () => {
    const failures = await failuresOf({ page: sound.page.replace("</head>", '<script src="https://static.cloudflareinsights.com/beacon.min.js"></script></head>') });

    expect(failures[0]?.detail).toBe("The page loads a script of https://static.cloudflareinsights.com.");
  });

  it("fails a page that does not count its visits, and a policy that refuses it", async () => {
    const page = await failuresOf({ page: sound.page.replace(/<script defer[^>]*><\/script>/, "") });
    expect(page[0]?.detail).toBe("The page does not load the script that counts the visits.");

    for (const refused of [policy.replace("script-src 'self' https://stats.sidehub.io", "script-src 'self'"), policy.replace(" https://stats.sidehub.io; frame", "; frame")]) {
      expect((await failuresOf({ policy: refused }))[0]?.detail).toBe("The content security policy refuses the measure of the audience at https://stats.sidehub.io.");
    }
  });

  it("fails another script of the origin that counts the visits", async () => {
    const failures = await failuresOf({ page: sound.page.replace("</head>", '<script src="https://stats.sidehub.io/other.js"></script></head>') });

    expect(failures[0]?.detail).toBe("The page loads a script of https://stats.sidehub.io.");
  });

  it("fails every page of the site map that says noindex", async () => {
    const failures = await failuresOf({ page: sound.page.replace("<head>", '<head><meta name="robots" content="noindex">') });

    expect(failures[0]?.detail).toBe("The page says noindex: the indexing is open since the launch.");
  });

  it("fails a page 404 open to indexing", async () => {
    const failures = await failuresOf({ notFoundPage: "<html><head></head></html>" });

    expect(failures.map((result) => result.name)).toEqual(["site: an unknown address answered with the page 404 and its status"]);
    expect(failures[0]?.detail).toBe("The page says no noindex: it must stay out of the search engines.");
  });

  it("fails pages served without compression", async () => {
    expect(await failuresOf({ compressed: false })).toHaveLength(pagePaths.length);
  });

  it("fails another host that is not redirected, and a health check redirected on it", async () => {
    expect((await failuresOf({ otherHostRedirect: false })).map((result) => result.name)).toEqual(["site: https://other.example redirected with its path"]);
    expect((await failuresOf({ healthRedirected: true })).map((result) => result.name)).toEqual(["site: the health check on https://other.example, not redirected"]);
  });

  it("fails an API that answers every origin", async () => {
    const failures = await failuresOf({ allowOrigin: () => "*" });

    expect(failures.map((result) => result.name)).toEqual(["API: a read from the site, its CORS and its compression", "API: no CORS for another origin", "API: the sign-up to the waitlist allowed for the site"]);
  });

  it("fails a sign-up that the API does not refuse", async () => {
    expect((await failuresOf({ waitlistStatus: 200 })).map((result) => result.name)).toEqual(["API: a sign-up refused with 400, nothing written"]);
  });
});

describe("the pages that the verification reads", () => {
  it("reads the paths of a site map in its order", () => {
    expect(sitemapPaths("<urlset><url><loc>https://site.example/fr/</loc></url><url><loc>https://site.example/fr/methode/</loc></url></urlset>")).toEqual(["/fr/", "/fr/methode/"]);
  });

  it("takes the first page of each kind, and leaves out a path of no kind", () => {
    const pages = onePagePerKind(["/fr/", "/fr/foyers-types/navetteur/", "/fr/foyers-types/personne-seule/", "/fr/methode/", "/fr/methode/sources/", "/autre/"]);

    expect([...pages]).toEqual([
      ["home", "/fr/"],
      ["archetype", "/fr/foyers-types/navetteur/"],
      ["method", "/fr/methode/"],
      ["sources", "/fr/methode/sources/"],
    ]);
  });

  it("reads the sources of a directive of a content security policy", () => {
    expect(cspSources(policy, "connect-src")).toEqual(["'self'", "https://api.example", "https://stats.sidehub.io"]);
    expect(cspSources(policy, "img-src")).toEqual([]);
  });
});
