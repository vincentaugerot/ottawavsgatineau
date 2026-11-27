// The waitlist and the privacy policy from end to end (task 4.11): the site served as built, the API of the same commit, a browser.
// The API of the end-to-end tests starts without a database (D2): its 400 and its 500 come from it as they are, and its 200, which
// needs PostgreSQL, is answered by the test in place of the API (page.route), after checking what the form sends. The integration
// tests of the solution check the sign-up stored on PostgreSQL (JoinWaitlistTests).
import { readFileSync } from "node:fs";
import AxeBuilder from "@axe-core/playwright";
import { expect, test, type Page, type Route } from "@playwright/test";
import type { Schemas } from "../src/api/client.ts";
import { pathOf } from "../src/i18n/pages.ts";

type Consent = Schemas["WaitlistConsentDto"];

const api = process.env.API_URL ?? "";
const waitlistUrl = new URL("/waitlist", api).href;
const fr = JSON.parse(readFileSync(new URL("../src/i18n/fr.json", import.meta.url), "utf8")) as {
  waitlist: { submit: string; consentVersion: string; failed: string; invalid: string; rateLimited: string };
  privacy: { heading: string; consent: { current: string } };
};

async function consentOfApi(): Promise<Consent> {
  const response = await fetch(new URL("/waitlist/consent", api));
  expect(response.status).toBe(200);
  return (await response.json()) as Consent;
}

/** What the API answers to a body, asked by the test itself. */
async function postToApi(body: object): Promise<{ status: number; body: { errors?: Record<string, string[]> } }> {
  const response = await fetch(waitlistUrl, { method: "POST", headers: { "Content-Type": "application/json" }, body: JSON.stringify(body) });
  return { status: response.status, body: (await response.json()) as { errors?: Record<string, string[]> } };
}

async function openForm(page: Page): Promise<void> {
  await page.goto("/fr/#rapport");
  await expect(page.locator("[data-waitlist]")).toHaveAttribute("data-state", "ready");
}

/** Answers POST /waitlist in place of the API, with the CORS headers that the API gives the site, and keeps the bodies sent. */
async function answerInPlaceOfTheApi(page: Page, status: number, body: object, headers: Record<string, string> = {}): Promise<unknown[]> {
  const sent: unknown[] = [];
  const origin = new URL(page.url() === "about:blank" ? (process.env.SITE_ORIGIN ?? "") : page.url()).origin;
  await page.route(waitlistUrl, async (route: Route) => {
    if (route.request().method() !== "POST") {
      await route.continue();
      return;
    }
    sent.push(route.request().postDataJSON());
    await route.fulfill({
      status,
      contentType: "application/json",
      headers: { "Access-Control-Allow-Origin": origin, ...headers },
      body: JSON.stringify(body),
    });
  });
  return sent;
}

test("shows the text of consent of the API and its version, the box unchecked, French checked", async ({ page }) => {
  const consent = await consentOfApi();
  await openForm(page);

  const text = consent.texts.find((item) => item.language === "fr")?.text ?? "";
  await expect(page.locator("[data-consent-text]")).toHaveText(text);
  await expect(page.locator("#waitlist-consent")).not.toBeChecked();
  await expect(page.locator("#waitlist-consent")).toHaveAttribute("value", consent.version);
  await expect(page.locator("#waitlist-consent-version")).toHaveText(fr.waitlist.consentVersion?.replace("{version}", consent.version) ?? "");
  await expect(page.locator("#waitlist-language-fr")).toBeChecked();
  await expect(page.getByLabel(text)).toBeVisible();
});

test("shows each 400 of the API under its field, the address focused, the box left unchecked", async ({ page }) => {
  await openForm(page);
  await page.locator("#waitlist-email").fill("jo@example");
  await page.getByRole("button", { name: fr.waitlist.submit }).click();
  await expect(page.locator("[data-waitlist]")).toHaveAttribute("data-state", "invalid");

  const expected = await postToApi({ email: "jo@example", language: "fr", consentVersion: null });
  expect(expected.status).toBe(400);
  await expect(page.locator("#waitlist-email-error")).toHaveText(expected.body.errors?.email?.join(" ") ?? "-");
  await expect(page.locator("#waitlist-consentVersion-error")).toHaveText(expected.body.errors?.consentVersion?.join(" ") ?? "-");
  await expect(page.locator("#waitlist-language-error")).toBeHidden();
  await expect(page.locator("#waitlist-email")).toHaveAttribute("aria-invalid", "true");
  await expect(page.locator("#waitlist-email")).toHaveAttribute("aria-describedby", "waitlist-email-error");
  await expect(page.locator("#waitlist-consent")).toHaveAttribute("aria-describedby", "waitlist-consent-version waitlist-consentVersion-error");
  await expect(page.locator("#waitlist-email")).toBeFocused();
  await expect(page.locator("[data-waitlist-status]")).toHaveText(fr.waitlist.invalid ?? "");

  const results = await new AxeBuilder({ page }).include("#rapport").withTags(["wcag2a", "wcag2aa", "wcag21a", "wcag21aa", "wcag22aa"]).analyze();
  expect(results.violations.map((violation) => `${violation.id}: ${violation.nodes.map((node) => node.target.join(" ")).join(", ")}`)).toEqual([]);
});

test("sends the address, the language and the version of the consent once the box is checked, and says what was noted", async ({ page }) => {
  const consent = await consentOfApi();
  await openForm(page);
  const sent = await answerInPlaceOfTheApi(page, 200, { email: "jo@example.ca", language: "en", consentVersion: consent.version });

  await page.locator("#waitlist-email").fill("  Jo@Example.ca ");
  await page.locator('label[for="waitlist-language-en"]').click();
  await page.locator("#waitlist-consent").check();
  await page.getByRole("button", { name: fr.waitlist.submit }).click();
  await expect(page.locator("[data-waitlist]")).toHaveAttribute("data-state", "done");

  // The browser trims the value of an email field itself; the API puts it in lowercase.
  expect(sent).toEqual([{ email: "Jo@Example.ca", language: "en", consentVersion: consent.version }]);
  await expect(page.locator("[data-waitlist-status]")).toHaveText("C’est noté : jo@example.ca recevra l’annonce du rapport détaillé, en anglais.");
  await expect(page.locator("#waitlist-email")).toHaveValue("");
  await expect(page.locator("#waitlist-consent")).not.toBeChecked();
});

test("says that the waitlist does not answer when the API cannot keep the sign-up, without a database", async ({ page }) => {
  const consent = await consentOfApi();
  expect((await postToApi({ email: "jo@example.ca", language: "fr", consentVersion: consent.version })).status).toBe(500);
  await openForm(page);

  await page.locator("#waitlist-email").fill("jo@example.ca");
  await page.locator("#waitlist-consent").check();
  await page.getByRole("button", { name: fr.waitlist.submit }).click();

  await expect(page.locator("[data-waitlist]")).toHaveAttribute("data-state", "failed");
  await expect(page.locator("[data-waitlist-status]")).toHaveText(fr.waitlist.failed ?? "");
  await expect(page.locator("#waitlist-email")).toHaveValue("jo@example.ca");
});

test("says the delay of the rate limit of the writes", async ({ page }) => {
  await openForm(page);
  await answerInPlaceOfTheApi(page, 429, { title: "Too many requests." }, { "Retry-After": "120", "Access-Control-Expose-Headers": "Retry-After" });

  await page.locator("#waitlist-email").fill("jo@example.ca");
  await page.locator("#waitlist-consent").check();
  await page.getByRole("button", { name: fr.waitlist.submit }).click();

  await expect(page.locator("[data-waitlist]")).toHaveAttribute("data-state", "limited");
  await expect(page.locator("[data-waitlist-status]")).toHaveText(fr.waitlist.rateLimited?.replace("{seconds}", "120") ?? "");
});

test("the privacy policy quotes the text of consent of the API, names the person in charge and is accessible", async ({ page }) => {
  const consent = await consentOfApi();
  await page.goto(pathOf("privacy", "fr"));

  await expect(page.getByRole("heading", { level: 1 })).toHaveText(fr.privacy.heading);
  await expect(page.locator(".pv-consent")).toHaveText(consent.texts.find((item) => item.language === "fr")?.text ?? "-");
  await expect(page.locator(".pv-consent")).toHaveAttribute("data-consent-version", consent.version);
  await expect(page.locator("[data-privacy-name]").first()).toHaveText("Vincent Augerot");
  await expect(page.locator('a[href="mailto:vie-privee@ottawavsgatineau.com"]').first()).toBeVisible();

  const results = await new AxeBuilder({ page }).withTags(["wcag2a", "wcag2aa", "wcag21a", "wcag21aa", "wcag22aa"]).analyze();
  expect(results.violations.map((violation) => `${violation.id}: ${violation.nodes.map((node) => node.target.join(" ")).join(", ")}`)).toEqual([]);
  const overflow = await page.evaluate(() => document.documentElement.scrollWidth - document.documentElement.clientWidth);
  expect(overflow).toBeLessThanOrEqual(0);
});

test("leads from the footer to the policy, and from the policy to the form", async ({ page }) => {
  await page.goto("/fr/");
  await page.locator("footer [data-privacy-link]").click();
  await expect(page).toHaveURL(new RegExp(`${pathOf("privacy", "fr")}$`));
  await page.locator(".pv-join a").click();
  await expect(page).toHaveURL(/\/fr\/#rapport$/);
  await expect(page.locator("#rapport")).toBeInViewport();
});

test("the English policy keeps its layout alone", async ({ page }) => {
  await page.goto(pathOf("privacy", "en"));
  await expect(page.locator("[data-privacy-section]")).toHaveCount(0);
});
