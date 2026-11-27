// The island of the waitlist, in the browser (task 4.11): the form posts its fields to POST /waitlist (browserApi, CORS of tasks
// 4.3 and 4.11) and shows what the API answers. A 400 shows under each field it names (aria-invalid, aria-describedby), the first
// one focused; a 429 and an API that does not answer say so in the status. The site checks nothing itself: an address left empty or
// the box left unchecked goes to the API as is, which answers under its field. No e-mail is sent: the status says what was noted.
import { browserApi } from "../api/address.ts";
import type { ApiClient } from "../api/client.ts";
import { messagesOf, type Locale } from "../i18n/index.ts";
import { fill } from "../simulator/render.ts";
import { errorIdOf, errorsByField, receiptMessage, waitlistBodyOf, waitlistFields, type WaitlistField } from "./render.ts";

/** The states of the form, in its `data-state`: the end-to-end tests wait on them. */
export type WaitlistState = "ready" | "sending" | "done" | "invalid" | "limited" | "failed";

function required<T extends Element>(root: ParentNode, selector: string): T {
  const element = root.querySelector<T>(selector);
  if (element === null) {
    throw new Error(`The form of the waitlist has no ${selector}.`);
  }
  return element;
}

export function startWaitlist(form: HTMLFormElement): void {
  const locale = (form.dataset.locale ?? "fr") as Locale;
  const t = messagesOf(locale).waitlist;
  const status = required<HTMLElement>(form, "[data-waitlist-status]");
  const submit = required<HTMLButtonElement>(form, "button[type=submit]");
  const email = required<HTMLInputElement>(form, "#waitlist-email");
  const consent = required<HTMLInputElement>(form, "#waitlist-consent");

  let api: ApiClient | undefined;
  try {
    api = browserApi();
  } catch {
    api = undefined;
  }

  const setState = (state: WaitlistState, message: string): void => {
    form.dataset.state = state;
    status.textContent = message;
  };

  // The control that carries the message of a field: the input of the address, the radios of the language, the box of consent.
  const controlsOf = (field: WaitlistField): HTMLInputElement[] => [...form.querySelectorAll<HTMLInputElement>(`[name="${field}"]`)];

  const showErrors = (fields: Partial<Record<WaitlistField, string>>): void => {
    for (const field of waitlistFields) {
      const message = fields[field];
      const container = required<HTMLElement>(form, `[data-field="${field}"]`);
      const error = required<HTMLElement>(form, `#${errorIdOf(field)}`);
      container.classList.toggle("is-invalid", message !== undefined);
      error.textContent = message ?? "";
      error.hidden = message === undefined;
      for (const control of controlsOf(field)) {
        const described = (control.getAttribute("aria-describedby") ?? "").split(" ").filter((id) => id !== "" && id !== error.id);
        if (message === undefined) {
          control.removeAttribute("aria-invalid");
        } else {
          control.setAttribute("aria-invalid", "true");
          described.push(error.id);
        }
        if (described.length === 0) {
          control.removeAttribute("aria-describedby");
        } else {
          control.setAttribute("aria-describedby", described.join(" "));
        }
      }
    }
    const first = waitlistFields.find((field) => fields[field] !== undefined);
    if (first !== undefined) {
      controlsOf(first).find((control) => control.type !== "radio" || control.checked)?.focus() ?? controlsOf(first)[0]?.focus();
    }
  };

  form.addEventListener("submit", (event) => {
    event.preventDefault();
    if (form.dataset.state === "sending") {
      return;
    }
    if (api === undefined) {
      setState("failed", t.noApi);
      return;
    }
    const language = form.querySelector<HTMLInputElement>('input[name="language"]:checked')?.value;
    const body = waitlistBodyOf({ email: email.value, language, consentVersion: consent.checked ? consent.value : undefined });
    setState("sending", t.sending);
    submit.disabled = true;
    void (async () => {
      try {
        const answer = await api.post("/waitlist", body);
        if (answer.ok) {
          showErrors({});
          setState("done", receiptMessage(answer.data, t));
          email.value = "";
          consent.checked = false;
        } else if (answer.status === 400) {
          const { fields, other } = errorsByField(answer.errors);
          showErrors(fields);
          setState("invalid", [t.invalid, ...other].join(" "));
        } else {
          setState("limited", answer.retryAfterSeconds === undefined ? t.rateLimitedLater : fill(t.rateLimited, { seconds: answer.retryAfterSeconds }));
        }
      } catch {
        setState("failed", t.failed);
      } finally {
        submit.disabled = false;
      }
    })();
  });

  form.dataset.state = "ready";
}
