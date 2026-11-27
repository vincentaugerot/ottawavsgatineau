// The site map (task 4.12): every page of each published language with its alternates (src/seo/sitemap.ts), which robots.txt
// names once the indexing is open (src/seo/robots.ts).
import type { APIRoute } from "astro";
import { sitePages } from "../seo/site-pages.ts";
import { sitemapXml } from "../seo/sitemap.ts";

export const GET: APIRoute = async ({ site, url }) =>
  new Response(sitemapXml(await sitePages(), site ?? new URL(url.origin)), { headers: { "Content-Type": "application/xml; charset=utf-8" } });
