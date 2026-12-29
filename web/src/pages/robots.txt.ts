// robots.txt (task 4.12): open to every crawler, with the site map, since the launch opened the indexing (src/seo/robots.ts).
import type { APIRoute } from "astro";
import { indexingOpen } from "../seo/indexing.ts";
import { robotsText } from "../seo/robots.ts";

export const GET: APIRoute = ({ site, url }) =>
  new Response(robotsText(indexingOpen, site ?? new URL(url.origin)), { headers: { "Content-Type": "text/plain; charset=utf-8" } });
