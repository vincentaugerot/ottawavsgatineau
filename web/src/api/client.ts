// The client of the API, the same at build time and in the browser: only its address changes (see address.ts). Its reads are GET,
// its only write the POST of the waitlist (task 4.11).
// Its paths, parameters and responses are the types generated from the OpenAPI document (schema.ts, D7). The document declares
// the 400 of the validation of each endpoint since task 5.H, as HttpValidationProblemDetails, but not the 429 of the rate limit, which
// the middleware writes: both are typed here, by what the site reads of them.
import type { components, paths } from "./schema.ts";

export type Schemas = components["schemas"];

/** The paths that the API serves with GET, its reads. */
export type GetPath = { [P in keyof paths]: paths[P] extends { get: object } ? P : never }[keyof paths];

/** The paths that the API serves with POST: the sign-up to the waitlist (task 4.11), its only write. */
export type PostPath = { [P in keyof paths]: paths[P] extends { post: object } ? P : never }[keyof paths];

type Operation<P extends GetPath> = paths[P]["get"];

/** The query string parameters of a path, named as the API reads them. */
export type QueryOf<P extends GetPath> = NonNullable<Operation<P>["parameters"]["query"]>;

/** The body of the 200 of a path. */
export type ResponseOf<P extends GetPath> = Operation<P>["responses"][200]["content"]["application/json"];

/** The JSON body that a POST of a path sends. */
export type BodyOf<P extends PostPath> = paths[P]["post"]["requestBody"]["content"]["application/json"];

/** The body of the 200 of a POST of a path. */
export type PostResponseOf<P extends PostPath> = paths[P]["post"]["responses"][200]["content"]["application/json"];

/** A query string value: a list repeats its parameter (child, car), in its order. */
export type QueryValue = string | number | boolean | readonly (string | number)[] | undefined;

/**
 * What the API answers: its 200, or the errors of its validation by parameter (`income`, `child[1]`), as the site shows
 * them next to their field, or the seconds to wait after its rate limit.
 */
export type ApiResult<T> =
  | { readonly ok: true; readonly data: T }
  | { readonly ok: false; readonly status: 400; readonly errors: Readonly<Record<string, readonly string[]>> }
  | { readonly ok: false; readonly status: 429; readonly retryAfterSeconds: number | undefined };

/** An answer of the API that is neither its 200, nor its 400, nor its 429, or a body that is not its JSON. */
export class ApiError extends Error {
  readonly status: number | undefined;

  constructor(message: string, status: number | undefined) {
    super(message);
    this.name = "ApiError";
    this.status = status;
  }
}

/** Writes a query string in the order of its parameters, a list as its parameter repeated, leaving out what is undefined. */
export function queryString(query: Readonly<Record<string, QueryValue>>): string {
  const search = new URLSearchParams();
  for (const [name, value] of Object.entries(query)) {
    if (value === undefined) {
      continue;
    }
    if (Array.isArray(value)) {
      for (const item of value as readonly (string | number)[]) {
        search.append(name, String(item));
      }
    } else {
      search.append(name, String(value));
    }
  }
  return search.toString();
}

export interface ApiClient {
  /**
   * GET of a path with its parameters, or with a query string as the API writes it, such as the `query` of a household
   * archetype, read as is.
   */
  get<P extends GetPath>(path: P, query?: QueryOf<P> | string): Promise<ApiResult<ResponseOf<P>>>;
  /** The same GET, whose 200 alone is an answer: a 400 or a 429 throws, as a build that cannot go on. */
  require<P extends GetPath>(path: P, query?: QueryOf<P> | string): Promise<ResponseOf<P>>;
  /** POST of a JSON body to a path: its 200, the errors of its validation by field (`email`), or the delay of its rate limit. */
  post<P extends PostPath>(path: P, body: BodyOf<P>): Promise<ApiResult<PostResponseOf<P>>>;
}

export function createApiClient(baseUrl: string, fetchImpl: typeof fetch = fetch): ApiClient {
  const base = new URL(baseUrl);
  const urlOf = (path: string, query: object | string | undefined): URL => {
    const url = new URL(path, base);
    url.search = typeof query === "string" ? query.replace(/^\?/, "") : queryString((query ?? {}) as Record<string, QueryValue>);
    return url;
  };

  // The same answers for every method: its 200, its 400 by field, its 429 with its delay; anything else throws.
  const send = async <T>(method: "GET" | "POST", url: URL, init: RequestInit): Promise<ApiResult<T>> => {
    const name = `${method} ${url.pathname}${url.search}`;
    let response: Response;
    try {
      response = await fetchImpl(url, { ...init, method });
    } catch (error) {
      throw new ApiError(`${name}: the API did not answer (${(error as Error).message}).`, undefined);
    }
    if (response.status === 429) {
      const retryAfter = Number.parseInt(response.headers.get("Retry-After") ?? "", 10);
      return { ok: false, status: 429, retryAfterSeconds: Number.isNaN(retryAfter) ? undefined : retryAfter };
    }
    const body = await readJson(response, name);
    if (response.status === 400) {
      return { ok: false, status: 400, errors: validationErrorsOf(body) };
    }
    if (!response.ok) {
      throw new ApiError(`${name}: the API answered ${response.status}.`, response.status);
    }
    return { ok: true, data: body as T };
  };

  const get = <P extends GetPath>(path: P, query?: QueryOf<P> | string): Promise<ApiResult<ResponseOf<P>>> =>
    send<ResponseOf<P>>("GET", urlOf(path, query), { headers: { Accept: "application/json" } });

  return {
    get,
    async require(path, query) {
      const result = await get(path, query);
      if (result.ok) {
        return result.data;
      }
      const detail = result.status === 400 ? JSON.stringify(result.errors) : "rate limited";
      throw new ApiError(`GET ${path}: the API answered ${result.status}, ${detail}.`, result.status);
    },
    post(path, body) {
      return send("POST", urlOf(path, undefined), {
        headers: { Accept: "application/json", "Content-Type": "application/json" },
        body: JSON.stringify(body),
      });
    },
  };
}

async function readJson(response: Response, name: string): Promise<unknown> {
  try {
    return await response.json();
  } catch {
    throw new ApiError(`${name}: the answer ${response.status} is not JSON.`, response.status);
  }
}

// The 400 of the API is a problem details whose errors name each parameter at fault (HttpValidationProblemDetails).
function validationErrorsOf(body: unknown): Record<string, readonly string[]> {
  const errors = (body as { errors?: unknown } | null)?.errors;
  if (typeof errors !== "object" || errors === null) {
    return {};
  }
  const result: Record<string, readonly string[]> = {};
  for (const [name, messages] of Object.entries(errors)) {
    result[name] = Array.isArray(messages) ? messages.map(String) : [String(messages)];
  }
  return result;
}
