import { describe, expect, it } from "vitest";
import { ApiError, createApiClient, queryString } from "../../src/api/client.ts";

interface Call {
  readonly url: string;
}

function fakeFetch(answer: (url: URL) => Response): { fetch: typeof fetch; calls: Call[] } {
  const calls: Call[] = [];
  const fetchImpl = (async (input: string | URL | Request) => {
    const url = new URL(input instanceof Request ? input.url : input);
    calls.push({ url: url.href });
    return answer(url);
  }) as typeof fetch;
  return { fetch: fetchImpl, calls };
}

const json = (status: number, body: unknown, headers: Record<string, string> = {}): Response =>
  new Response(JSON.stringify(body), { status, headers: { "Content-Type": "application/json", ...headers } });

describe("queryString", () => {
  it("writes the parameters in their order, a list as its parameter repeated, without what is undefined", () => {
    expect(queryString({ year: 2026, income: 85000, child: ["1,5", "3,5"], workplace: undefined, heatingIncluded: false, car: [15000, 8000] })).toBe(
      "year=2026&income=85000&child=1%2C5&child=3%2C5&heatingIncluded=false&car=15000&car=8000",
    );
    expect(queryString({})).toBe("");
  });
});

describe("createApiClient", () => {
  it("sends a GET of the path with its parameters, at the address it is given", async () => {
    const fake = fakeFetch(() => json(200, []));
    const api = createApiClient("http://api.test:5080", fake.fetch);

    const result = await api.get("/housing/neighbourhoods", { year: 2026 });

    expect(result).toEqual({ ok: true, data: [] });
    expect(fake.calls.map((call) => call.url)).toEqual(["http://api.test:5080/housing/neighbourhoods?year=2026"]);
  });

  it("sends a query string as the API writes it, such as the query of a household archetype, as is", async () => {
    const fake = fakeFetch(() => json(200, { year: 2026 }));
    const api = createApiClient("http://api.test/", fake.fetch);

    await api.get("/comparisons", "year=2026&income=55000&child=1,5");
    await api.get("/comparisons", "?year=2026&car=15000&car=8000");

    expect(fake.calls.map((call) => call.url)).toEqual([
      "http://api.test/comparisons?year=2026&income=55000&child=1,5",
      "http://api.test/comparisons?year=2026&car=15000&car=8000",
    ]);
  });

  it("gives the errors of a 400 by parameter, as the site shows them next to their field", async () => {
    const fake = fakeFetch(() =>
      json(400, {
        title: "One or more validation errors occurred.",
        status: 400,
        errors: { income: ["'Income' must be between 0 and 1000000."], "car[0]": ["'car' must be the annual mileage of the car."] },
        traceId: "00-trace",
      }),
    );
    const api = createApiClient("http://api.test", fake.fetch);

    const result = await api.get("/comparisons", { year: 2026, income: -5, car: ["0"] });

    expect(result).toEqual({
      ok: false,
      status: 400,
      errors: { income: ["'Income' must be between 0 and 1000000."], "car[0]": ["'car' must be the annual mileage of the car."] },
    });
  });

  it("gives the seconds to wait after a 429", async () => {
    const api = createApiClient("http://api.test", fakeFetch(() => json(429, { status: 429 }, { "Retry-After": "42" })).fetch);
    expect(await api.get("/sources")).toEqual({ ok: false, status: 429, retryAfterSeconds: 42 });

    const without = createApiClient("http://api.test", fakeFetch(() => new Response("", { status: 429 })).fetch);
    expect(await without.get("/sources")).toEqual({ ok: false, status: 429, retryAfterSeconds: undefined });
  });

  it("throws on another status, on a body that is not JSON and on an API that does not answer", async () => {
    const notFound = createApiClient("http://api.test", fakeFetch(() => json(404, {})).fetch);
    await expect(notFound.get("/sources")).rejects.toThrow(new ApiError("GET /sources: the API answered 404.", 404));

    const html = createApiClient("http://api.test", fakeFetch(() => new Response("<html>", { status: 200 })).fetch);
    await expect(html.get("/sources")).rejects.toThrow(/is not JSON/);

    const down = createApiClient("http://api.test", (async () => {
      throw new TypeError("fetch failed");
    }) as typeof fetch);
    await expect(down.get("/sources")).rejects.toThrow(/did not answer \(fetch failed\)/);
  });

  it("requires a 200 for a build, a 400 or a 429 thrown with its status", async () => {
    const ok = createApiClient("http://api.test", fakeFetch(() => json(200, [{ code: "personne-seule" }])).fetch);
    expect(await ok.require("/comparisons/archetypes", { year: 2026 })).toEqual([{ code: "personne-seule" }]);

    const invalid = createApiClient("http://api.test", fakeFetch(() => json(400, { errors: { year: ["bad"] } })).fetch);
    await expect(invalid.require("/comparisons/archetypes", { year: 1999 })).rejects.toMatchObject({ name: "ApiError", status: 400 });

    const limited = createApiClient("http://api.test", fakeFetch(() => json(429, {})).fetch);
    await expect(limited.require("/sources")).rejects.toMatchObject({ status: 429 });
  });

  it("posts a JSON body and reads its 200, its 400 by field and its 429 as a GET does", async () => {
    const requests: { method: string; url: string; contentType: string | null; body: string }[] = [];
    const answers = [
      json(200, { email: "jo@example.ca", language: "fr", consentVersion: "1" }),
      json(400, { errors: { email: ["Ce courriel n'est pas une adresse."] } }),
      json(429, {}, { "Retry-After": "120" }),
    ];
    const fetchImpl = (async (input: string | URL | Request, init?: RequestInit) => {
      requests.push({
        method: init?.method ?? "GET",
        url: String(input),
        contentType: new Headers(init?.headers).get("Content-Type"),
        body: String(init?.body),
      });
      const answer = answers.shift();
      if (answer === undefined) {
        throw new Error("no more answers");
      }
      return answer;
    }) as typeof fetch;
    const api = createApiClient("http://api.test", fetchImpl);
    const body = { email: "Jo@Example.ca", language: "fr", consentVersion: "1" };

    expect(await api.post("/waitlist", body)).toEqual({ ok: true, data: { email: "jo@example.ca", language: "fr", consentVersion: "1" } });
    expect(await api.post("/waitlist", { email: "jo", language: "fr", consentVersion: null })).toEqual({
      ok: false,
      status: 400,
      errors: { email: ["Ce courriel n'est pas une adresse."] },
    });
    expect(await api.post("/waitlist", body)).toEqual({ ok: false, status: 429, retryAfterSeconds: 120 });
    expect(requests[0]).toEqual({ method: "POST", url: "http://api.test/waitlist", contentType: "application/json", body: JSON.stringify(body) });
  });

  it("throws on another status of a POST, such as the 500 of an API without its database", async () => {
    const failing = createApiClient("http://api.test", fakeFetch(() => json(500, {})).fetch);

    await expect(failing.post("/waitlist", { email: "jo@example.ca", language: "fr", consentVersion: "1" })).rejects.toThrow(
      new ApiError("POST /waitlist: the API answered 500.", 500),
    );
  });
});
