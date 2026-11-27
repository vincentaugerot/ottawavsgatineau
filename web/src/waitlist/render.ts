// The waitlist of the detailed report (task 4.11, spec, section 5), as HTML: the form of the home page, written by the build with the
// text of consent of GET /waitlist/consent and its version, and the messages that the island shows once the API answered POST
// /waitlist. The same functions at build time and in the browser, as those of the simulator. The site has no rule of its own: the
// box of consent is never checked in advance, and each 400 of the API shows under its field.
import type { Schemas } from "../api/client.ts";
import type { Messages } from "../i18n/index.ts";
import { escapeHtml as esc, fill } from "../simulator/render.ts";

export type WaitlistConsent = Schemas["WaitlistConsentDto"];
export type WaitlistReceipt = Schemas["WaitlistReceiptDto"];
export type WaitlistBody = Schemas["JoinWaitlistCommand"];

/** The fields of POST /waitlist, as the API names them in its 400, in the order of the form. */
export const waitlistFields = ["email", "language", "consentVersion"] as const;

export type WaitlistField = (typeof waitlistFields)[number];

export interface WaitlistContext {
  readonly t: Messages["waitlist"];
  /** The language of the page, whose text of consent the form shows, and the language checked by default. */
  readonly language: string;
  readonly privacyHref: string;
}

/** The id of the element that holds the message of the API under a field. */
export function errorIdOf(field: WaitlistField): string {
  return `waitlist-${field}-error`;
}

/** The text of consent of a language, as the API serves it: the build stops on a language that it does not serve. */
export function consentTextOf(consent: WaitlistConsent, language: string): string {
  const text = consent.texts.find((item) => item.language === language)?.text;
  if (text === undefined) {
    throw new Error(`GET /waitlist/consent: the API serves no text of consent of version ${consent.version} in ${language}.`);
  }
  return text;
}

/** The form: the address, the language of the announcement, the box of consent unchecked with its text and its version. */
export function renderWaitlistForm(consent: WaitlistConsent, context: WaitlistContext): string {
  const { t } = context;
  const languages = Object.entries(t.languages)
    .map(([code, name]) => {
      const id = `waitlist-language-${esc(code)}`;
      const checked = code === context.language ? " checked" : "";
      return `<input type="radio" name="language" id="${id}" value="${esc(code)}"${checked}><label for="${id}" lang="${esc(code)}">${esc(name)}</label>`;
    })
    .join("");
  return `<div class="field" data-field="email">
<label for="waitlist-email">${esc(t.email)}</label>
<input class="wait-email" type="email" id="waitlist-email" name="email" autocomplete="email" inputmode="email" spellcheck="false">
<p class="field-error" id="${errorIdOf("email")}" data-error-for="email" hidden></p>
</div>
<fieldset class="field" data-field="language">
<legend>${esc(t.language)}</legend>
<div class="seg">${languages}</div>
<p class="field-error" id="${errorIdOf("language")}" data-error-for="language" hidden></p>
</fieldset>
<div class="field" data-field="consentVersion">
<div class="consent">
<input type="checkbox" id="waitlist-consent" name="consentVersion" value="${esc(consent.version)}" aria-describedby="waitlist-consent-version">
<label for="waitlist-consent" data-consent-text>${esc(consentTextOf(consent, context.language))}</label>
</div>
<p class="help" id="waitlist-consent-version" data-consent-version="${esc(consent.version)}">${esc(fill(t.consentVersion, { version: consent.version }))}</p>
<p class="field-error" id="${errorIdOf("consentVersion")}" data-error-for="consentVersion" hidden></p>
</div>
<p class="wait-privacy"><a href="${esc(context.privacyHref)}">${esc(t.privacyLink)}</a></p>`;
}

/** What the form sends: the address and the language as typed and checked, the version only when the box is checked. */
export function waitlistBodyOf(values: { readonly email: string; readonly language: string | undefined; readonly consentVersion: string | undefined }): WaitlistBody {
  return { email: values.email, language: values.language ?? null, consentVersion: values.consentVersion ?? null };
}

/** The message once the API noted the sign-up: the address and the language as the API noted them, the same for an address already on the list. */
export function receiptMessage(receipt: WaitlistReceipt, t: Messages["waitlist"]): string {
  const languages = t.doneLanguages as Readonly<Record<string, string>>;
  return fill(t.done, { email: receipt.email, language: languages[receipt.language] ?? receipt.language });
}

/** The messages of a 400 by field of the form, and those of no field of the form, which the status shows. */
export function errorsByField(errors: Readonly<Record<string, readonly string[]>>): {
  readonly fields: Partial<Record<WaitlistField, string>>;
  readonly other: readonly string[];
} {
  const fields: Partial<Record<WaitlistField, string>> = {};
  const other: string[] = [];
  for (const [name, messages] of Object.entries(errors)) {
    const field = waitlistFields.find((item) => item === name);
    if (field === undefined) {
      other.push(...messages);
    } else {
      fields[field] = messages.join(" ");
    }
  }
  return { fields, other };
}
