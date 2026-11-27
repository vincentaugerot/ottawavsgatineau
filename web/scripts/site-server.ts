// A static server of a built site, as the server of phase 5 (Caddy, D9) will serve it: a folder serves its index.html, nothing
// outside the folder, a path that is no file answered with 404 and the page 404.html (task 4.12), and a text file compressed
// with gzip for a browser that accepts it, so that a measure reads the bytes that a visitor receives. scripts/e2e.ts serves
// dist-e2e/ with it, scripts/lighthouse.ts dist-lighthouse/.
import { createReadStream, existsSync, statSync } from "node:fs";
import { createServer, type IncomingMessage, type Server, type ServerResponse } from "node:http";
import { extname, join, normalize, sep } from "node:path";
import { createGzip } from "node:zlib";

const contentTypes: Readonly<Record<string, string>> = {
  ".html": "text/html; charset=utf-8",
  ".css": "text/css; charset=utf-8",
  ".js": "text/javascript; charset=utf-8",
  ".json": "application/json; charset=utf-8",
  ".woff2": "font/woff2",
  ".woff": "font/woff",
  ".svg": "image/svg+xml",
  ".txt": "text/plain; charset=utf-8",
  ".xml": "application/xml; charset=utf-8",
};

/** The types whose files are compressed: a font is compressed already. */
const compressed = new Set([".html", ".css", ".js", ".json", ".svg", ".txt", ".xml"]);

/** Serves the folder `root` at 127.0.0.1:`port`, and resolves once it listens. */
export function serveSite(root: string, port: number): Promise<Server> {
  const server = createServer((request, response) => {
    const path = decodeURIComponent(new URL(request.url ?? "/", "http://site").pathname);
    let file = normalize(join(root, path));
    if (file !== root && !file.startsWith(root + sep)) {
      response.writeHead(403).end();
      return;
    }
    if (existsSync(file) && statSync(file).isDirectory()) {
      file = join(file, "index.html");
    }
    if (!existsSync(file)) {
      const notFound = join(root, "404.html");
      if (existsSync(notFound)) {
        send(request, response, notFound, 404);
      } else {
        response.writeHead(404, { "Content-Type": "text/plain; charset=utf-8" }).end("Not found");
      }
      return;
    }
    send(request, response, file, 200);
  });
  return new Promise((resolve, reject) => {
    server.once("error", reject);
    server.listen(port, "127.0.0.1", () => resolve(server));
  });
}

function send(request: IncomingMessage, response: ServerResponse, file: string, status: number): void {
  const extension = extname(file);
  const headers: Record<string, string> = { "Content-Type": contentTypes[extension] ?? "application/octet-stream", Vary: "Accept-Encoding" };
  const gzip = compressed.has(extension) && /\bgzip\b/.test(String(request.headers["accept-encoding"] ?? ""));
  if (gzip) {
    headers["Content-Encoding"] = "gzip";
  }
  response.writeHead(status, headers);
  const stream = createReadStream(file);
  if (gzip) {
    stream.pipe(createGzip()).pipe(response);
  } else {
    stream.pipe(response);
  }
}
