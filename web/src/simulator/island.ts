// The island of the simulator, in the browser (task 4.6): the address of the page is the query of GET /comparisons. An address
// opened fills the form, the form writes the address, and each comparison is asked of the API from the browser (browserApi, CORS of
// task 4.3). A 400 shows under each field it names; a 429 and an API that does not answer say so in the status. The page that the
// build wrote shows the default household archetype until the API answers. Each household that the person compares with the button
// Comparer, or again from the list, goes on top of their latest simulations, kept in their browser alone (task 5.25, recent.ts).
// Since task 5.26 the household is read back in a sentence above the form, and a line of the result opens its detail under it.
// Since task 5.27 the form is a dialog: open in the page, not modal, on a page opened without household, so that the person starts
// there; closed once the person has compared one, or on an address that names one; « Modifier le foyer », above the result or in
// the bar of the verdict, then opens it as a modal over the result, which a household compared closes again. Closed otherwise
// (Fermer, Échap, a click beside it), it gives back the household of the address: what the person changed without comparing it is
// dropped, the result shown being that of the address.
import { browserApi } from "../api/address.ts";
import { ApiError, type ApiClient, type Schemas } from "../api/client.ts";
import { messagesOf, toConfirmHref, type Locale } from "../i18n/index.ts";
import {
  newAdult,
  newChild,
  normalizeQuery,
  parseHousehold,
  serializeHousehold,
  withTenure,
  type AdultState,
  type ChildState,
  type HouseholdState,
  type Tenure,
} from "./household.ts";
import { browserStorage, readRecent, recentLabel, recentStorageKey, renderRecent, withRecent, writeRecent, type RecentSimulation } from "./recent.ts";
import {
  detailTabs,
  fill,
  householdText,
  renderArchetypes,
  renderErrorSummary,
  renderFields,
  renderResult,
  type DetailTab,
  type ResultView,
  type SimulatorContext,
} from "./render.ts";
import { formatMoney } from "../format/canadian.ts";

/** What the build writes in the page for the island: the lists of the year and the query of the default archetype. */
export interface SimulatorData {
  readonly locale: Locale;
  readonly defaultQuery: string;
  readonly archetypes: readonly Schemas["HouseholdArchetypeDto"][];
  readonly neighbourhoods: readonly Schemas["NeighbourhoodDto"][];
  /** The point beyond money that an assumption leads to, by assumption, in the language of the page (task 4.9). */
  readonly beyondMoney: SimulatorContext["beyondMoney"];
}

type Errors = Readonly<Record<string, readonly string[]>>;

const blanks = /[\s  ]/g;

function required<T extends Element>(root: ParentNode, selector: string): T {
  const element = root.querySelector<T>(selector);
  if (element === null) {
    throw new Error(`The simulator has no ${selector}.`);
  }
  return element;
}

export function startSimulator(root: HTMLElement): void {
  const data = JSON.parse(required<HTMLScriptElement>(root, "[data-simulator-data]").textContent ?? "{}") as SimulatorData;
  const messages = messagesOf(data.locale);
  const context: SimulatorContext = { t: messages.simulator, forms: messages.forms, archetypes: data.archetypes, neighbourhoods: data.neighbourhoods, beyondMoney: data.beyondMoney, levelHref: toConfirmHref(data.locale) };
  const t = context.t;

  const form = required<HTMLFormElement>(root, "[data-form]");
  const fields = required<HTMLElement>(root, "[data-fields]");
  const errorBox = required<HTMLElement>(root, "[data-errors]");
  const status = required<HTMLElement>(root, "[data-status]");
  const share = required<HTMLInputElement>(root, "[data-share]");
  const result = required<HTMLElement>(root, "[data-result]");
  const archetypeList = required<HTMLElement>(root, "[data-archetypes]");
  const stale = required<HTMLElement>(root, "[data-stale]");
  const recentBox = required<HTMLElement>(root, "[data-recent-box]");
  const recentList = required<HTMLElement>(root, "[data-recent-list]");
  const householdLine = required<HTMLElement>(root, "[data-household]");
  const panelToggle = required<HTMLButtonElement>(root, "[data-panel-toggle]");
  const dialog = required<HTMLDialogElement>(root, "[data-dialog]");
  const mini = required<HTMLElement>(root, "[data-mini]");
  const miniText = required<HTMLElement>(root, "[data-mini-text]");
  const storage = browserStorage();
  let recent: RecentSimulation[] = readRecent(storage);

  let api: ApiClient | undefined;
  try {
    api = browserApi();
  } catch {
    api = undefined;
  }

  const queryOfAddress = (): string => {
    const search = location.search.replace(/^\?/, "");
    return search === "" ? data.defaultQuery : search;
  };

  let household: HouseholdState = parseHousehold(queryOfAddress());
  let errors: Errors = {};
  let view: ResultView | undefined;
  let removedSecond: AdultState | undefined;
  let request = 0;

  const addressOf = (query: string): string => `${location.origin}${location.pathname}?${query}`;

  const drawForm = (focus?: string): void => {
    fields.innerHTML = renderFields(household, errors, context);
    errorBox.innerHTML = renderErrorSummary(errors, context);
    errorBox.hidden = Object.keys(errors).length === 0;
    share.value = addressOf(serializeHousehold(household));
    if (focus !== undefined) {
      document.getElementById(focus)?.focus();
    }
  };

  const drawArchetypes = (query: string): void => {
    archetypeList.innerHTML = renderArchetypes(context, query);
  };

  let shownQuery = queryOfAddress();
  const drawRecent = (): void => {
    recentList.innerHTML = renderRecent(recent, context, shownQuery);
    recentBox.hidden = recent.length === 0;
  };

  const drawResult = (focus?: string): void => {
    if (view === undefined) {
      return;
    }
    result.innerHTML = renderResult(view, context);
    result.hidden = false;
    stale.hidden = true;
    householdLine.textContent = householdText(view.response, context);
    const gap = view.response.remaining.gap;
    miniText.textContent =
      Math.round(gap) === 0
        ? t.panel.miniSame
        : fill(t.panel.mini, { amount: formatMoney(Math.abs(gap), { cents: false }), city: t.cities[gap > 0 ? "gatineau" : "ottawa"] });
    watchMini();
    if (focus !== undefined) {
      document.getElementById(focus)?.focus();
    }
  };

  // The form: « open » in the page, « modal » over the result, or « closed ». The button above the result says what it does.
  type Panel = "open" | "modal" | "closed";
  const setPanel = (panel: Panel): void => {
    root.dataset.panel = panel;
    // The page under the modal does not scroll.
    document.documentElement.classList.toggle("sim-locked", panel === "modal");
    drawMini();
    const folds = panel === "open";
    panelToggle.setAttribute("aria-expanded", String(panel !== "closed"));
    panelToggle.textContent = folds ? t.panel.hide : t.panel.edit;
    if (folds) {
      panelToggle.removeAttribute("aria-haspopup");
    } else {
      panelToggle.setAttribute("aria-haspopup", "dialog");
    }
    // The primary button to open the form; a quiet one to fold it, the form being already there.
    panelToggle.classList.toggle("btn--primary", !folds);
  };

  // Opens the form as a modal, on its heading: the rest of the page is inert under it, and Échap closes it.
  const openForm = (): void => {
    if (root.dataset.panel === "modal") {
      return;
    }
    if (dialog.open) {
      dialog.close();
    }
    dialog.showModal();
    setPanel("modal");
    document.getElementById("foyer-titre")?.focus();
  };

  // Closed, by the person or by a household compared: a modal gives back the household of the address (the same, once compared).
  dialog.addEventListener("close", () => {
    if (dialog.open) {
      return;
    }
    const wasModal = root.dataset.panel === "modal";
    setPanel("closed");
    if (wasModal) {
      household = parseHousehold(queryOfAddress());
      drawForm();
    }
  });

  // A click beside the modal, on its backdrop, closes it; not the end of a selection begun inside it.
  let pressedBeside = false;
  dialog.addEventListener("pointerdown", (event) => {
    pressedBeside = event.target === dialog && root.dataset.panel === "modal";
  });
  dialog.addEventListener("click", (event) => {
    if (pressedBeside && event.target === dialog) {
      dialog.close();
    }
    pressedBeside = false;
  });
  required<HTMLButtonElement>(root, "[data-dialog-close]").addEventListener("click", () => dialog.close());

  // The verdict stays at hand in a bar at the foot of the screen while the person reads the lines below it, the form folded: open,
  // the form holds its own button, and the bar would cover its last fields. Read from the positions at each scroll, at most once a
  // frame: an IntersectionObserver misses a verdict that a jump carries from below the screen to above it without ever crossing it.
  let frame = 0;
  const drawMini = (): void => {
    const verdict = document.getElementById("feuille");
    const gap = document.getElementById("ecart");
    const below = (element: HTMLElement): boolean => element.getBoundingClientRect().bottom > 0;
    const inView = (element: HTMLElement): boolean => {
      const box = element.getBoundingClientRect();
      return box.bottom > 0 && box.top < window.innerHeight;
    };
    mini.hidden = verdict === null || gap === null || result.hidden || below(verdict) || !inView(gap) || root.dataset.panel !== "closed";
  };
  const watchMini = (): void => {
    if (frame === 0) {
      frame = requestAnimationFrame(() => {
        frame = 0;
        drawMini();
      });
    }
  };
  addEventListener("scroll", watchMini, { passive: true });
  addEventListener("resize", watchMini, { passive: true });

  const say = (text: string): void => {
    status.textContent = text;
  };

  // Asks the API for the comparison of a query; the answer of an older request that comes after a newer one is dropped.
  const compare = async (query: string, byPerson: boolean, remember = false): Promise<void> => {
    const current = ++request;
    shownQuery = query;
    drawArchetypes(query);
    drawRecent();
    if (api === undefined) {
      say(t.status.noApi);
      root.dataset.state = "failed";
      return;
    }
    result.setAttribute("aria-busy", "true");
    root.dataset.state = "loading";
    say(t.status.computing);
    try {
      const answer = await api.get("/comparisons", query);
      if (current !== request) {
        return;
      }
      if (answer.ok) {
        const response = answer.data;
        const selected = view !== undefined && response.lines.some((line) => line.id === view?.selected) ? view.selected : "";
        view = { response, query, selected, tab: view?.tab ?? "calc", fullTrace: false };
        if (remember) {
          recent = withRecent(readRecent(storage), { query, label: recentLabel(response, context), savedAt: new Date().toISOString() });
          writeRecent(storage, recent);
          drawRecent();
        }
        errors = {};
        drawForm();
        drawResult();
        say(byPerson ? t.status.done : "");
        root.dataset.state = "ready";
        if (remember && dialog.open) {
          dialog.close();
        }
        if (remember || (byPerson && window.matchMedia("(max-width: 74.99rem)").matches)) {
          document.getElementById("resultat")?.focus();
        }
      } else if (answer.status === 400) {
        errors = answer.errors;
        drawForm();
        stale.hidden = view === undefined;
        say(t.status.invalid);
        root.dataset.state = "invalid";
        // The errors are under the fields of the form: it opens on them.
        if (root.dataset.panel === "closed") {
          openForm();
        }
        if (byPerson) {
          errorBox.focus();
        }
      } else {
        root.dataset.state = "failed";
        say(answer.retryAfterSeconds === undefined ? t.status.rateLimitedLater : fill(t.status.rateLimited, { seconds: answer.retryAfterSeconds }));
      }
    } catch (error) {
      if (current === request) {
        say(t.status.failed);
        root.dataset.state = "failed";
      }
      if (!(error instanceof ApiError)) {
        throw error;
      }
    } finally {
      if (current === request) {
        result.removeAttribute("aria-busy");
      }
    }
  };

  const go = (query: string, remember = false): void => {
    history.pushState(null, "", `?${query}`);
    void compare(query, true, remember);
  };

  // The form: each control changes the household; a choice that changes the shape of the form draws it again.
  const withAdult = (index: number, change: (adult: AdultState) => AdultState): void => {
    const adults = household.adults.map((adult, position) => (position === index ? change(adult) : adult)) as unknown as HouseholdState["adults"];
    household = { ...household, adults };
  };
  const withChild = (index: number, change: (child: ChildState) => ChildState): void => {
    household = { ...household, children: household.children.map((child, position) => (position === index ? change(child) : child)) };
  };

  form.addEventListener("input", (event) => {
    const target = event.target as HTMLInputElement;
    const value = target.value.replace(blanks, "");
    if (target.name === "home-price-ottawa" || target.name === "home-price-gatineau") {
      household = target.name === "home-price-ottawa" ? { ...household, ottawaHomePrice: value } : { ...household, gatineauHomePrice: value };
      share.value = addressOf(serializeHousehold(household));
      return;
    }
    const match = /^(income|rate|mileage)-(\d+)$/.exec(target.name);
    if (match === null) {
      return;
    }
    const index = Number(match[2]);
    if (match[1] === "income") {
      withAdult(index, (adult) => ({ ...adult, income: value }));
    } else if (match[1] === "rate") {
      withChild(index, (child) => ({ ...child, rate: value }));
    } else {
      household = { ...household, cars: household.cars.map((car, position) => (position === index ? value : car)) };
    }
    share.value = addressOf(serializeHousehold(household));
  });

  form.addEventListener("change", (event) => {
    const target = event.target as HTMLInputElement | HTMLSelectElement;
    const name = target.name;
    const value = target.value;
    const checked = target instanceof HTMLInputElement && target.checked;
    let match: RegExpExecArray | null;
    if (name === "adults-choice") {
      if (value === "2" && household.adults.length === 1) {
        household = { ...household, adults: [household.adults[0], removedSecond ?? newAdult()] };
      } else if (value === "1" && household.adults.length === 2) {
        removedSecond = household.adults[1];
        household = { ...household, adults: [household.adults[0]] };
      }
    } else if ((match = /^workplace-(\d)-choice$/.exec(name)) !== null) {
      withAdult(Number(match[1]), (adult) => ({ ...adult, workplace: value, transit: value === "" ? false : adult.transit }));
    } else if ((match = /^transit-(\d)$/.exec(name)) !== null) {
      withAdult(Number(match[1]), (adult) => ({ ...adult, transit: checked }));
    } else if ((match = /^telework-(\d)-choice$/.exec(name)) !== null) {
      withAdult(Number(match[1]), (adult) => ({ ...adult, telework: value }));
    } else if ((match = /^age-(\d+)$/.exec(name)) !== null) {
      const age = Number(value);
      withChild(Number(match[1]), (child) => ({ ...child, age: value, care: value !== "" && age <= 5 ? child.care : false }));
    } else if ((match = /^care-(\d+)$/.exec(name)) !== null) {
      withChild(Number(match[1]), (child) => ({ ...child, care: checked }));
    } else if ((match = /^days-(\d+)-choice$/.exec(name)) !== null) {
      withChild(Number(match[1]), (child) => ({ ...child, days: value }));
    } else if ((match = /^place-(\d+)-choice$/.exec(name)) !== null) {
      withChild(Number(match[1]), (child) => ({ ...child, subsidized: value === "subsidized" }));
    } else if (name === "tenure-choice") {
      household = withTenure(household, value as Tenure);
    } else if (name === "bedrooms-choice") {
      household = {
        ...household,
        bedrooms: value,
        ottawaNeighbourhood: "",
        gatineauNeighbourhood: "",
        heatingIncluded: household.heatingIncluded === "" ? "false" : household.heatingIncluded,
      };
    } else if (name === "neighbourhood-ottawa") {
      household = { ...household, ottawaNeighbourhood: value };
    } else if (name === "neighbourhood-gatineau") {
      household = { ...household, gatineauNeighbourhood: value };
    } else if (name === "heating") {
      household = { ...household, heatingIncluded: String(checked) };
    } else if (name === "first-home") {
      household = { ...household, firstHome: String(checked) };
    } else if (name === "car-count-choice") {
      const count = Number(value);
      household = { ...household, cars: Array.from({ length: count }, (_, index) => household.cars[index] ?? "") };
    } else {
      return;
    }
    drawForm(target.id);
  });

  form.addEventListener("click", (event) => {
    const button = (event.target as HTMLElement).closest<HTMLButtonElement>("[data-action]");
    if (button === null) {
      return;
    }
    if (button.dataset.action === "add-child") {
      household = { ...household, children: [...household.children, newChild()] };
      drawForm(`age-${household.children.length - 1}`);
    } else if (button.dataset.action === "remove-child") {
      const index = Number(button.dataset.index);
      household = { ...household, children: household.children.filter((_, position) => position !== index) };
      drawForm("children");
    }
  });

  form.addEventListener("submit", (event) => {
    event.preventDefault();
    go(serializeHousehold(household), true);
  });

  required<HTMLButtonElement>(root, "[data-copy]").addEventListener("click", () => {
    share.select();
    void navigator.clipboard?.writeText(share.value).then(() => say(t.share.copied), () => undefined);
  });

  archetypeList.addEventListener("click", (event) => {
    const button = (event.target as HTMLElement).closest<HTMLButtonElement>("[data-archetype]");
    if (button === null) {
      return;
    }
    const query = button.dataset.archetype ?? data.defaultQuery;
    household = parseHousehold(query);
    errors = {};
    drawForm();
    go(query);
  });

  // The latest simulations: a click compares the household again, and the button clears the list from the browser.
  recentList.addEventListener("click", (event) => {
    const button = (event.target as HTMLElement).closest<HTMLButtonElement>("[data-recent]");
    if (button === null) {
      return;
    }
    const query = button.dataset.recent ?? data.defaultQuery;
    household = parseHousehold(query);
    errors = {};
    drawForm();
    go(query, true);
  });

  required<HTMLButtonElement>(root, "[data-recent-clear]").addEventListener("click", () => {
    recent = [];
    writeRecent(storage, recent);
    drawRecent();
    say(t.recent.cleared);
    archetypeList.querySelector<HTMLButtonElement>("button")?.focus();
  });

  // Another tab of the site that changes the list changes it here too.
  window.addEventListener("storage", (event) => {
    if (event.key === recentStorageKey || event.key === null) {
      recent = readRecent(storage);
      drawRecent();
    }
  });

  // The result: a line opens its detail under it (and closes it again), a tab shows its calculation, its sources or its assumptions,
  // the button of a long trace all its lines.
  result.addEventListener("click", (event) => {
    if (view === undefined) {
      return;
    }
    const target = event.target as HTMLElement;
    const line = target.closest<HTMLElement>("[data-line]");
    const tab = target.closest<HTMLElement>("[data-tab]");
    if (line !== null) {
      const id = line.dataset.line ?? "";
      view = { ...view, selected: view.selected === id ? "" : id, tab: "calc", fullTrace: false };
      drawResult(`line-${id}`);
    } else if (tab !== null) {
      view = { ...view, tab: (tab.dataset.tab as DetailTab | undefined) ?? view.tab };
      drawResult(tab.id);
    } else if (target.closest("[data-action='trace']") !== null) {
      view = { ...view, fullTrace: !view.fullTrace };
      drawResult();
      result.querySelector<HTMLElement>("[data-action='trace']")?.focus();
    }
  });

  result.addEventListener("keydown", (event) => {
    const tab = (event.target as HTMLElement).closest<HTMLElement>("[role='tab']");
    if (tab === null || view === undefined) {
      return;
    }
    const index = detailTabs.indexOf((tab.dataset.tab as DetailTab | undefined) ?? "calc");
    const next =
      event.key === "ArrowRight" ? detailTabs[(index + 1) % detailTabs.length]
      : event.key === "ArrowLeft" ? detailTabs[(index + detailTabs.length - 1) % detailTabs.length]
      : event.key === "Home" ? detailTabs[0]
      : event.key === "End" ? detailTabs[detailTabs.length - 1]
      : undefined;
    if (next === undefined) {
      return;
    }
    event.preventDefault();
    view = { ...view, tab: next };
    drawResult(`tab-${view.selected}-${next}`);
  });

  panelToggle.addEventListener("click", () => {
    if (root.dataset.panel === "open") {
      dialog.close();
      panelToggle.focus();
    } else {
      openForm();
    }
  });

  required<HTMLButtonElement>(root, "[data-mini-edit]").addEventListener("click", openForm);

  window.addEventListener("popstate", () => {
    if (root.dataset.panel === "modal") {
      dialog.close();
    }
    household = parseHousehold(queryOfAddress());
    errors = {};
    drawForm();
    void compare(queryOfAddress(), false);
  });

  drawForm();
  drawRecent();
  panelToggle.hidden = false;
  // The form stays open in the page on a page opened without household, so that the person starts there; an address that names one
  // opens on its result.
  if (location.search.replace(/^\?/, "") === "") {
    setPanel("open");
  } else {
    dialog.close();
    setPanel("closed");
  }
  watchMini();
  // The page that the build wrote shows the default archetype: another household of the address waits for its own result.
  result.hidden = normalizeQuery(queryOfAddress()) !== normalizeQuery(data.defaultQuery);
  void compare(queryOfAddress(), false);
}
