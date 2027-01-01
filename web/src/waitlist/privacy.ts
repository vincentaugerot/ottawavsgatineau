// The privacy policy (task 4.11, spec, section 5; LPRPDE and the Quebec act respecting the protection of personal information in the
// private sector): what the site collects and why, how long it keeps it, the rights, and the person in charge with the address to
// write to (contact.ts). Its texts are those of the translation files; the text of consent that it quotes, and its version, are those
// that GET /waitlist/consent serves, the ones the form shows and the API records.
import type { Messages } from "../i18n/index.ts";
import { escapeHtml as esc } from "../simulator/render.ts";
import { privacyContact } from "./contact.ts";
import { consentTextOf, type WaitlistConsent } from "./render.ts";

export interface PrivacyContext {
  readonly p: Messages["privacy"];
  readonly language: string;
  readonly waitlistHref: string;
}

/** The sections of the policy, in their order, each with its anchor. */
export const privacySections = ["responsible", "collected", "purpose", "consent", "storage", "retention", "rights", "incidents"] as const;

type Section = (typeof privacySections)[number];

const anchors: Readonly<Record<Section, string>> = {
  responsible: "responsable",
  collected: "renseignements",
  purpose: "fins",
  consent: "consentement",
  storage: "conservation",
  retention: "duree",
  rights: "droits",
  incidents: "incidents",
};

export function privacyAnchorOf(section: Section): string {
  return anchors[section];
}

// A text with the name of the person in charge and the address to write to, as a link.
function withContact(text: string): string {
  const mail = `<a href="mailto:${esc(privacyContact.email)}" data-privacy-email>${esc(privacyContact.email)}</a>`;
  return esc(text)
    .replace("{name}", `<strong data-privacy-name>${esc(privacyContact.name)}</strong>`)
    .replace("{email}", mail);
}

function paragraphs(texts: readonly string[]): string {
  return texts.map((text) => `<p>${withContact(text)}</p>`).join("");
}

function bodyOf(section: Section, consent: WaitlistConsent, context: PrivacyContext): string {
  const { p } = context;
  switch (section) {
    case "responsible":
      return paragraphs([p.responsible.p1, p.responsible.p2]);
    case "collected":
      return paragraphs([p.collected.simulator, p.collected.history, p.collected.waitlist, p.collected.cookies, p.collected.audience, p.collected.logs]);
    case "purpose":
      return paragraphs([p.purpose.p1, p.purpose.p2, p.purpose.p3]);
    case "consent":
      return `${paragraphs([p.consent.p1])}<p>${esc(p.consent.current.replace("{version}", consent.version))}</p>
<blockquote class="pv-consent" data-consent-version="${esc(consent.version)}"><p>${esc(consentTextOf(consent, context.language))}</p></blockquote>
${paragraphs([p.consent.p2])}`;
    case "storage":
      return paragraphs([p.storage.p1, p.storage.p2, p.storage.p3]);
    case "retention":
      return paragraphs([p.retention.p1, p.retention.p2]);
    case "rights":
      return paragraphs([p.rights.p1, p.rights.p2]);
    case "incidents":
      return paragraphs([p.incidents.p1]);
  }
}

/** The policy: the index of its sections, then each section under its anchor, then the link to the form of the waitlist. */
export function renderPrivacy(consent: WaitlistConsent, context: PrivacyContext): string {
  const { p } = context;
  const index = privacySections
    .map((section) => `<li><a href="#${anchors[section]}">${esc(p[section].heading)}</a></li>`)
    .join("");
  const sections = privacySections
    .map(
      (section) => `<section class="pv-section" id="${anchors[section]}" aria-labelledby="${anchors[section]}-titre" data-privacy-section="${section}">
<h2 id="${anchors[section]}-titre">${esc(p[section].heading)}</h2>
${bodyOf(section, consent, context)}
</section>`,
    )
    .join("\n");
  return `<nav class="pv-index" aria-labelledby="pv-index-titre"><h2 id="pv-index-titre">${esc(p.index)}</h2><ol>${index}</ol></nav>
<div class="pv-sections">${sections}</div>
<p class="pv-join"><a class="btn" href="${esc(context.waitlistHref)}">${esc(p.join)}</a></p>`;
}
