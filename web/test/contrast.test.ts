// The contrasts of the theme (task 4.12, WCAG 2.1 AA): each pair of colours that the styles of the site put together, a text on its
// background at 4.5 at least (1.4.3), a large text, a focus ring or the border of a field at 3 at least (1.4.11), computed from the
// tokens as the browser renders them (OKLCH to sRGB). axe checks the pages themselves (e2e/); this checks the theme, whatever
// the page shows.
import { readFileSync } from "node:fs";
import { describe, expect, it } from "vitest";

const styles = ["tokens.css", "layout.css"].map((name) => readFileSync(new URL(`../src/styles/${name}`, import.meta.url), "utf8")).join("\n");
const tokens = new Map([...styles.matchAll(/--(color-[\w-]+):\s*oklch\(([\d.]+)%\s+([\d.]+)\s+([\d.]+)\)/g)].map((match) => [match[1] ?? "", [Number(match[2]) / 100, Number(match[3]), Number(match[4])] as const]));

/** The relative luminance (WCAG) of a colour of OKLCH, clipped to sRGB as a browser renders it. */
function luminance(name: string): number {
  const color = tokens.get(name);
  if (color === undefined) {
    throw new Error(`no colour --${name} in the styles`);
  }
  const [lightness, chroma, hue] = color;
  const a = chroma * Math.cos((hue * Math.PI) / 180);
  const b = chroma * Math.sin((hue * Math.PI) / 180);
  const l = (lightness + 0.3963377774 * a + 0.2158037573 * b) ** 3;
  const m = (lightness - 0.1055613458 * a - 0.0638541728 * b) ** 3;
  const s = (lightness - 0.0894841775 * a - 1.291485548 * b) ** 3;
  const [red, green, blue] = [
    4.0767416621 * l - 3.3077115913 * m + 0.2309699292 * s,
    -1.2684380046 * l + 2.6097574011 * m - 0.3413193965 * s,
    -0.0041960863 * l - 0.7034186147 * m + 1.707614701 * s,
  ].map((channel) => Math.min(1, Math.max(0, channel)));
  return 0.2126 * (red ?? 0) + 0.7152 * (green ?? 0) + 0.0722 * (blue ?? 0);
}

function contrast(foreground: string, background: string): number {
  const [light, dark] = [luminance(foreground), luminance(background)].sort((x, y) => y - x);
  return ((light ?? 0) + 0.05) / ((dark ?? 0) + 0.05);
}

// A text and its background: the body, the headings and the links on the paper, the second paper of the footer and of a total, and
// the sheet of a field; the ink on the volt of the primary button, of the side ahead and of the year (theme Sport, 2026-12-07: the
// volt is only ever a fill under the ink, never a text); the text of the ink band and of the bar; a line received; the title of the
// summary of the errors.
const texts: readonly [string, string][] = [
  ...["color-ink", "color-ink-2", "color-muted"].flatMap((text) => ["color-paper", "color-paper-2", "color-sheet"].map((ground) => [text, ground] as [string, string])),
  ["color-accent-ink", "color-accent"],
  ["color-accent-ink", "color-accent-2"],
  ["color-paper", "color-ink"],
  ["color-on-ink", "color-ink"],
  ["color-on-ink-muted", "color-ink"],
  ["color-on-ink", "color-ink-2"],
  ["color-success-text", "color-paper"],
  ["color-success-text", "color-paper-2"],
  ["color-success-text", "color-sheet"],
  ["color-error", "color-sheet"],
];

// What is not a text: the focus ring on the paper and, the volt, on the ink; the rule of a field in error; the borders of the fields,
// of the segments and of a level, on the paper and on the ink band.
const components: readonly [string, string][] = [
  ...["color-paper", "color-paper-2", "color-sheet"].map((ground) => ["color-focus", ground] as [string, string]),
  ["color-accent", "color-ink"],
  ["color-error", "color-paper"],
  ["color-error", "color-sheet"],
  ["color-muted", "color-paper"],
  ["color-muted", "color-sheet"],
  ["color-rule-2", "color-paper"],
  ["color-rule-2", "color-sheet"],
  ["color-success", "color-sheet"],
  ["color-success", "color-ink"],
  ["color-on-ink-muted", "color-ink"],
];

describe("the contrasts of the theme", () => {
  it.each(texts)("a text of --%s on --%s: 4.5 at least", (text, ground) => {
    expect(contrast(text, ground)).toBeGreaterThanOrEqual(4.5);
  });

  it.each(components)("--%s on --%s, a ring or a border: 3 at least", (component, ground) => {
    expect(contrast(component, ground)).toBeGreaterThanOrEqual(3);
  });

  const sheets = ["layout.css", "simulator.css", "archetypes.css", "neighbourhoods.css", "beyond-money.css", "method.css", "waitlist.css", "privacy.css", "not-found.css"].map(
    (name) => [name, readFileSync(new URL(`../src/styles/${name}`, import.meta.url), "utf8")] as const,
  );

  it("never writes a text in the success colour of the theme, under 4.5 on the paper: its darker one instead", () => {
    expect(contrast("color-success", "color-paper")).toBeLessThan(4.5);
    for (const [name, css] of sheets) {
      expect(css, name).not.toMatch(/(?<![-\w])color:\s*var\(--color-success\)/);
    }
  });

  it("never writes a text in the volt, which is only a fill under the ink (theme Sport)", () => {
    expect(contrast("color-accent", "color-paper")).toBeLessThan(3);
    for (const [name, css] of sheets) {
      expect(css, name).not.toMatch(/(?<![-\w])color:\s*var\(--color-accent(-2)?\)/);
    }
  });
});
