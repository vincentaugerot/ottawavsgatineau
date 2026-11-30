// The project ottawavsgatineau on Railway (docs/architecture.md, D9, task 5.14), as Infrastructure as Code: its two services, their
// domains, their region and their variables but the secrets. The maintainer applies it from this folder (railway config plan, then
// railway config apply, docs/operations/deploiement.md); Railway never reads it during a deployment. A change of this file is planned
// again and applied by hand: nothing applies it on its own.
import { defineRailway, github, preserve, project, service } from "railway/iac";

/** The domains of D9: the site at the root of ottawavsgatineau.com, every other host redirected there by its server. A single domain
 * bought (complement of D9 of 2026-11-30): gatineauvsottawa.com is not. Railway configuration never creates a custom domain, it only
 * keeps those that exist: each one is added first with railway domain (docs/operations/deploiement.md, section 2). */
const site = "ottawavsgatineau.com";
const api = `api.${site}`;
const redirected = [`www.${site}`];

/** The region nearest to Ottawa (D9: no region in Canada at Railway, the east of the United States at about 25 ms). */
const region = "us-east4";

/** The port that both images listen on, the one that each domain reaches (Dockerfile, web/deploy/Caddyfile). */
const port = 8080;

export default defineRailway(() => {
  // The API: built by Railway from the Dockerfile of the repository once every check of the commit on main has passed (checkSuites),
  // one instance always on (D9: a cold start of .NET costs one to two seconds).
  const apiService = service("api", {
    source: github("vincentaugerot/ottawavsgatineau", { branch: "main", checkSuites: true }),
    build: { builder: "DOCKERFILE", dockerfilePath: "Dockerfile", watchPatterns: ["Dockerfile", "global.json", "Directory.*.props", "Directory.Build.targets", "src/**", "data/**"] },
    deploy: { sleepApplication: false, restartPolicyType: "ON_FAILURE", restartPolicyMaxRetries: 10 },
    replicas: { [region]: 1 },
    healthcheck: "/health",
    healthcheckTimeout: 60,
    domains: [{ domain: api, port }],
    env: {
      // The edge of Railway writes the address of the visitor, which the limit by address reads (Shared/Http).
      ForwardedHeaders__RailwayEdge: "true",
      // The database of the waitlist (D2, P4): its connection string, set by the maintainer on Railway, never here.
      ConnectionStrings__Database: preserve(),
    },
  });

  // The site: Caddy and the files that web.yml builds and sends with railway up on every push to main and every day (no source of its
  // own: Railway never builds it from the repository).
  const siteService = service("site", {
    deploy: { sleepApplication: false, restartPolicyType: "ON_FAILURE", restartPolicyMaxRetries: 10 },
    replicas: { [region]: 1 },
    healthcheck: "/health",
    healthcheckTimeout: 30,
    domains: [site, ...redirected].map((domain) => ({ domain, port })),
    env: {
      SITE_HOST: site,
      SITE_ORIGIN: `https://${site}`,
      API_ORIGIN: `https://${api}`,
      // The password of the site until its launch (complement of D9 of 2026-11-28): the user, and the bcrypt hash of its password
      // (caddy hash-password), set by the maintainer on Railway, never here. The launch (task 5.15) removes both.
      SITE_USER: preserve(),
      SITE_PASSWORD_HASH: preserve(),
    },
  });

  return project("ottawavsgatineau", { resources: [apiService, siteService] });
});
