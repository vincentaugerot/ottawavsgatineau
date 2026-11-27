import { describe, expect, it } from "vitest";
import { browserApi, buildApi } from "../../src/api/address.ts";

describe("the address of the API", () => {
  it("is read from API_URL at build time, and required", () => {
    expect(buildApi({ API_URL: "http://127.0.0.1:5080" })).toBeDefined();
    expect(() => buildApi({})).toThrow(/API_URL is not set/);
    expect(() => buildApi({ API_URL: "" })).toThrow(/API_URL is not set/);
  });

  it("is PUBLIC_API_URL in the browser, and required", () => {
    expect(browserApi("https://api.example.test")).toBeDefined();
    expect(() => browserApi("")).toThrow(/PUBLIC_API_URL is not set/);
  });
});
