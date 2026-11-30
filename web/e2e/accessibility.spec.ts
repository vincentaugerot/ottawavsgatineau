// The accessibility of each kind of page from end to end (task 4.12, WCAG 2.1 AA): the site served as built, the API of the same
// commit, Chromium at 375 and 1 440 px. For the heaviest page of each kind (perf/kinds.ts, the one that pnpm lighthouse measures):
// axe, every folded block closed then open; the keyboard, the skip link first, then a visible focus on each element that the key
// Tab reaches; the reduced motion. The page 404 is served with its status at any path. The spec of each page runs axe on its own
// states too (a 400 of the simulator, the waitlist), and web/README.md holds the hand checklist of what neither sees.
import { fileURLToPath } from "node:url";
import AxeBuilder from "@axe-core/playwright";
import { expect, test, type Page } from "@playwright/test";
import { pageKinds, type PageKind } from "../perf/kinds.ts";
import { pageWeights } from "../perf/weights.ts";
import { pathOf } from "../src/i18n/pages.ts";

// The site that scripts/e2e.ts built and serves.
const built = fileURLToPath(new URL("../dist-e2e/", import.meta.url));
const weights = pageWeights(built);

/** The heaviest page of each kind that a visitor reads: the root leads to /fr/ at once. */
const pagesByKind: readonly { kind: PageKind; path: string }[] = pageKinds
  .filter((kind) => kind !== "root")
  .map((kind) => ({ kind, path: weights.filter((weight) => weight.kind === kind).sort((a, b) => b.total - a.total)[0]?.path ?? "" }));

async function scan(page: Page): Promise<void> {
  const results = await new AxeBuilder({ page }).withTags(["wcag2a", "wcag2aa", "wcag21a", "wcag21aa", "wcag22aa"]).analyze();
  expect(results.violations.map((violation) => `${violation.id}: ${violation.nodes.map((node) => node.target.join(" ")).join(", ")}`)).toEqual([]);
}

/** Opens the page and waits until it rests: the island of the simulator has drawn the answer of the API. */
async function open(page: Page, path: string): Promise<void> {
  await page.goto(path);
  if (path === pathOf("home", "fr")) {
    await expect(page.locator("[data-simulator]")).toHaveAttribute("data-state", "ready");
  }
}

test("every kind of page has a page to check", () => {
  expect(pagesByKind.every(({ path }) => path !== "")).toBe(true);
});

for (const { kind, path } of pagesByKind) {
  test.describe(`${kind} (${path})`, () => {
    // The page of the sources has 9 500 elements: axe reads them twice, and each picture of the focus renders it.
    test.describe.configure({ timeout: 120_000 });

    test("axe finds no violation, every folded block closed, then open", async ({ page }) => {
      await open(page, path);
      await scan(page);
      await page.locator("details").evaluateAll((all) => all.forEach((details) => details.setAttribute("open", "")));
      await scan(page);
    });

    test("the keyboard reaches the skip link first, which leads to the content, then shows where the focus is on each element", async ({ page }) => {
      await open(page, path);
      await page.keyboard.press("Tab");
      await expect(page.locator(".skip")).toBeFocused();
      expect(await focusShows(page), "the skip link, focused").toBe(true);
      await page.keyboard.press("Enter");
      await expect(page.locator("#contenu")).toBeFocused();

      // The first elements of the page that Tab reaches, each with a focus that shows: an outline, a border, a colour.
      const reached = new Set<string>();
      for (let step = 0; step < 30; step += 1) {
        await page.keyboard.press("Tab");
        const what = await page.evaluate(() => {
          const element = document.activeElement;
          return element === null || element === document.body ? "" : element.outerHTML.slice(0, 160);
        });
        if (what === "" || reached.has(what)) {
          break;
        }
        reached.add(what);
        expect(await focusShows(page), what).toBe(true);
      }
      expect(reached.size).toBeGreaterThan(0);
    });

    test("moves nothing when the visitor asks for reduced motion", async ({ page }) => {
      await page.emulateMedia({ reducedMotion: "reduce" });
      await open(page, path);
      const durations = await page.evaluate(() =>
        [...document.querySelectorAll("a, button, summary, label, [role='tab']")].flatMap((element) => {
          const style = getComputedStyle(element);
          return [...style.transitionDuration.split(","), ...style.animationDuration.split(",")].map((duration) => Number.parseFloat(duration) * (duration.trim().endsWith("ms") ? 1 : 1000));
        }),
      );
      expect(Math.max(0, ...durations)).toBeLessThanOrEqual(0.01);
    });
  });
}

test("the page 404 answers a path that leads to no page, with its status, and leads back to the site", async ({ page }) => {
  for (const path of ["/fr/une-page-absente/", "/en/missing/", "/nulle-part"]) {
    const response = await page.goto(path);
    expect(response?.status(), path).toBe(404);
    await expect(page.locator("h1")).toHaveCount(1);
    await expect(page.locator("[data-not-found]")).toBeVisible();
    await page.locator("[data-not-found] a").first().click();
    await expect(page).toHaveURL(new RegExp(`${pathOf("home", "fr")}$`));
  }
});

/**
 * Whether the focus shows on the focused element: the zone around it, or around the label of a field drawn by its label (the
 * segments), differs once the focus leaves it. The caret and the transitions are left out of both pictures; the focus comes back.
 */
async function focusShows(page: Page): Promise<boolean> {
  const box = await page.evaluate(() => {
    const element = document.activeElement as HTMLElement;
    const drawn = element instanceof HTMLInputElement && element.offsetWidth <= 1 && element.labels?.[0] !== undefined ? element.labels[0] : element;
    const rect = drawn.getBoundingClientRect();
    return { x: rect.x, y: rect.y, width: rect.width, height: rect.height };
  });
  const viewport = page.viewportSize() ?? { width: 0, height: 0 };
  const margin = 6;
  const x = Math.max(0, Math.floor(box.x - margin));
  const y = Math.max(0, Math.floor(box.y - margin));
  const clip = { x, y, width: Math.max(1, Math.min(viewport.width, Math.ceil(box.x + box.width + margin)) - x), height: Math.max(1, Math.min(viewport.height, Math.ceil(box.y + box.height + margin)) - y) };
  const focused = await page.screenshot({ clip, animations: "disabled", caret: "hide" });
  const element = await page.evaluateHandle(() => document.activeElement as HTMLElement);
  await element.evaluate((active) => active.blur());
  const blurred = await page.screenshot({ clip, animations: "disabled", caret: "hide" });
  // The focus back where the keyboard left it, for the next key.
  await element.evaluate((active) => active.focus());
  await element.dispose();
  return !focused.equals(blurred);
}
