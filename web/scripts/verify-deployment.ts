// Verifies a deployment of the site and the API (task 5.14, docs/operations/deploiement.md): node scripts/verify-deployment.ts, or
// pnpm --dir web deployment:verify, with
// - SITE_URL, the origin of the site, https://ottawavsgatineau.com by default, and API_URL, that of the API,
//   https://api.ottawavsgatineau.com by default;
// - SITE_USER and SITE_PASSWORD, the password of the site while it is closed (never written in the repository nor in a log);
// - OTHER_SITE_URLS, the other origins redirected to the site, separated by commas, such as
//   https://www.ottawavsgatineau.com,https://gatineauvsottawa.com;
// - VERIFY_BROWSER=0 to leave out the checks in Chromium (scripts/deployment/browser.ts).
// It prints each check with its verdict, and exits with 1 when one fails, 2 on a missing setting.
import { onePagePerKind, sitemapPaths, verifyDeployment, type CheckResult, type Deployment } from "./deployment/checks.ts";
import { verifyInBrowser } from "./deployment/browser.ts";

/** Runs the HTTP checks then those of the browser, prints them, and answers whether all passed. */
export async function verify(deployment: Deployment, browser: boolean): Promise<boolean> {
  const results = await verifyDeployment(deployment, (url, init) => fetch(url, init));
  if (browser) {
    const sitemap = await fetch(new URL("/sitemap.xml", deployment.site), {
      headers: { Authorization: `Basic ${Buffer.from(`${deployment.user}:${deployment.password}`).toString("base64")}` },
    });
    const paths = sitemap.ok ? [...onePagePerKind(sitemapPaths(await sitemap.text())).values()] : [];
    results.push(...(await verifyInBrowser(deployment, [...paths, "/fr/cette-page-n-existe-pas/"])));
  }
  print(results);
  return results.every((result) => result.ok);
}

function print(results: readonly CheckResult[]): void {
  for (const result of results) {
    console.log(`${result.ok ? "ok  " : "FAIL"} ${result.name}: ${result.detail}`);
  }
  const failed = results.filter((result) => !result.ok).length;
  console.log(failed === 0 ? `verify-deployment: the ${results.length} checks pass.` : `verify-deployment: ${failed} of ${results.length} checks fail.`);
}

if (import.meta.main) {
  const user = process.env.SITE_USER;
  const password = process.env.SITE_PASSWORD;
  if (!user || !password) {
    console.error("verify-deployment: set SITE_USER and SITE_PASSWORD, the password of the site while it is closed.");
    process.exit(2);
  }
  const deployment: Deployment = {
    site: new URL(process.env.SITE_URL ?? "https://ottawavsgatineau.com").origin,
    api: new URL(process.env.API_URL ?? "https://api.ottawavsgatineau.com").origin,
    user,
    password,
    otherOrigins: (process.env.OTHER_SITE_URLS ?? "").split(",").map((origin) => origin.trim()).filter((origin) => origin !== "").map((origin) => new URL(origin).origin),
  };
  process.exit((await verify(deployment, process.env.VERIFY_BROWSER !== "0")) ? 0 : 1);
}
