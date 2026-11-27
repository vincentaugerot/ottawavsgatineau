import { describe, expect, it } from "vitest";
import { messagesOf } from "../../src/i18n/index.ts";
import { privacyContact } from "../../src/waitlist/contact.ts";
import { privacySections, renderPrivacy } from "../../src/waitlist/privacy.ts";
import {
  consentTextOf,
  errorIdOf,
  errorsByField,
  receiptMessage,
  renderWaitlistForm,
  waitlistBodyOf,
  type WaitlistConsent,
} from "../../src/waitlist/render.ts";

// A response of GET /waitlist/consent, its texts written for the test: the site writes no text of consent of its own.
const consent: WaitlistConsent = {
  version: "7",
  texts: [
    { language: "fr", text: "J’accepte le texte <de test> & sa version." },
    { language: "en", text: "I agree to the text of the test." },
  ],
};

const fr = messagesOf("fr");
const context = { t: fr.waitlist, language: "fr", privacyHref: "/fr/confidentialite/" };

describe("the form of the waitlist", () => {
  it("shows the text of consent of the language of the page, escaped, and sends its version from a box never checked", () => {
    const html = renderWaitlistForm(consent, context);

    expect(html).toContain('<label for="waitlist-consent" data-consent-text>J’accepte le texte &#60;de test&#62; &#38; sa version.</label>');
    expect(html).toContain('<input type="checkbox" id="waitlist-consent" name="consentVersion" value="7" aria-describedby="waitlist-consent-version">');
    expect(html).not.toMatch(/type="checkbox"[^>]*checked/);
    expect(html).toContain("Consentement, version 7.");
    expect(html).toContain('<a href="/fr/confidentialite/">');
  });

  it("checks the language of the page by default", () => {
    const french = renderWaitlistForm(consent, context);
    const english = renderWaitlistForm(consent, { ...context, language: "en" });

    expect(french).toContain('id="waitlist-language-fr" value="fr" checked>');
    expect(french).toContain('id="waitlist-language-en" value="en">');
    expect(english).toContain('id="waitlist-language-en" value="en" checked>');
    expect(english).toContain("I agree to the text of the test.");
  });

  it("has a place for the message of the API under each field", () => {
    const html = renderWaitlistForm(consent, context);
    for (const field of ["email", "language", "consentVersion"] as const) {
      expect(html).toContain(`<p class="field-error" id="${errorIdOf(field)}" data-error-for="${field}" hidden></p>`);
    }
  });

  it("stops on a language whose text the API does not serve", () => {
    expect(() => consentTextOf(consent, "es")).toThrow("GET /waitlist/consent: the API serves no text of consent of version 7 in es.");
  });
});

describe("what the form sends and shows", () => {
  it("sends the address and the language as given, and the version only when the box is checked", () => {
    expect(waitlistBodyOf({ email: " Jo@Example.ca ", language: "fr", consentVersion: "7" })).toEqual({ email: " Jo@Example.ca ", language: "fr", consentVersion: "7" });
    expect(waitlistBodyOf({ email: "", language: undefined, consentVersion: undefined })).toEqual({ email: "", language: null, consentVersion: null });
  });

  it("says what the API noted, the language by its name", () => {
    expect(receiptMessage({ email: "jo@example.ca", language: "en", consentVersion: "7" }, fr.waitlist)).toBe(
      "C’est noté : jo@example.ca recevra l’annonce du rapport détaillé, en anglais.",
    );
  });

  it("puts each message of a 400 under its field, and the others in the status", () => {
    expect(errorsByField({ email: ["Pas une adresse."], consentVersion: ["Cochez.", "Encore."], "": ["Le corps manque."] })).toEqual({
      fields: { email: "Pas une adresse.", consentVersion: "Cochez. Encore." },
      other: ["Le corps manque."],
    });
  });
});

describe("the privacy policy", () => {
  const html = renderPrivacy(consent, { p: fr.privacy, language: "fr", waitlistHref: "/fr/#rapport" });

  it("has each section under its anchor, in the index and in its order", () => {
    const sections = [...html.matchAll(/data-privacy-section="([^"]+)"/g)].map((match) => match[1]);
    expect(sections).toEqual([...privacySections]);
    for (const anchor of [...html.matchAll(/<li><a href="#([^"]+)">/g)].map((match) => match[1])) {
      expect(html).toContain(` id="${anchor}"`);
    }
  });

  it("names the person in charge and links the address to write to", () => {
    expect(html).toContain(`<strong data-privacy-name>${privacyContact.name}</strong>`);
    expect(html).toContain(`<a href="mailto:${privacyContact.email}" data-privacy-email>${privacyContact.email}</a>`);
    expect(html).not.toContain("{email}");
    expect(html).not.toContain("{name}");
  });

  it("quotes the text of consent and its version as the API serves them", () => {
    expect(html).toContain("Le texte d’aujourd’hui, version 7 :");
    expect(html).toContain('<blockquote class="pv-consent" data-consent-version="7"><p>J’accepte le texte &#60;de test&#62; &#38; sa version.</p></blockquote>');
  });
});
