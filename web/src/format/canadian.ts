// The Canadian French formats of the site (spec, section 7; D10): « 1 234 $ », « 27 novembre 2026 », « 18 h 42 », « 5,95 % ».
// Every space inside a figure is a no-break space (U+00A0), so that a figure never breaks across two lines, whatever space the
// ICU of the runtime writes; a negative figure has a minus sign (U+2212), never a hyphen. The site formats what the API
// serves and computes nothing (D7): these functions only write a value.

const noBreakSpace = " ";
const minus = "−";

const months = [
  "janvier",
  "février",
  "mars",
  "avril",
  "mai",
  "juin",
  "juillet",
  "août",
  "septembre",
  "octobre",
  "novembre",
  "décembre",
] as const;

/** The time zone of the site, the one of Ottawa and Gatineau. */
export const siteTimeZone = "America/Toronto";

function decimal(value: number, fractionDigits: { min: number; max: number }): string {
  if (!Number.isFinite(value)) {
    throw new RangeError(`Not a finite number: ${value}.`);
  }
  const format = new Intl.NumberFormat("fr-CA", {
    minimumFractionDigits: fractionDigits.min,
    maximumFractionDigits: fractionDigits.max,
    useGrouping: true,
  });
  return format
    .formatToParts(value)
    .map((part) => {
      switch (part.type) {
        case "group":
        case "literal":
          return noBreakSpace;
        case "minusSign":
          return minus;
        case "decimal":
          return ",";
        default:
          return part.value;
      }
    })
    .join("")
    .replace(new RegExp(`^${minus}(0(,0+)?)$`), "$1");
}

/** A number in French, its groups of three digits split by a no-break space: « 15 000 », « 0,5 ». */
export function formatNumber(value: number, maxFractionDigits = 0): string {
  return decimal(value, { min: 0, max: maxFractionDigits });
}

/** An amount in dollars: « 1 234,56 $ », or « 1 235 $ » in whole dollars; « −1 234,56 $ » below zero. */
export function formatMoney(amount: number, options: { readonly cents?: boolean } = {}): string {
  const cents = options.cents ?? true;
  return `${decimal(amount, cents ? { min: 2, max: 2 } : { min: 0, max: 0 })}${noBreakSpace}$`;
}

/** A gap in dollars, always with its sign: « +1 234,56 $ », « −1 234,56 $ », « 0,00 $ » without one. */
export function formatSignedMoney(amount: number, options: { readonly cents?: boolean } = {}): string {
  const written = formatMoney(amount, options);
  return written.startsWith(minus) || /^0(,0+)? \$$/.test(written) ? written : `+${written}`;
}

/** A rate given as a fraction, as a percentage: 0.0595 is « 5,95 % », 0.14 is « 14 % ». */
export function formatPercent(rate: number, maxFractionDigits = 2): string {
  return `${decimal(rate * 100, { min: 0, max: maxFractionDigits })}${noBreakSpace}%`;
}

/**
 * A date of the API (ISO, `2026-11-27`), as a French day: « 27 novembre 2026 », and « 1er janvier 2026 » for the first day of
 * a month. The date is read as written, never shifted by a time zone.
 */
export function formatDate(isoDate: string): string {
  const match = /^(\d{4})-(\d{2})-(\d{2})$/.exec(isoDate);
  if (match === null) {
    throw new RangeError(`Not an ISO date (yyyy-mm-dd): ${isoDate}.`);
  }
  const [, year, month, day] = match as unknown as [string, string, string, string];
  const monthIndex = Number(month) - 1;
  const dayNumber = Number(day);
  const check = new Date(Date.UTC(Number(year), monthIndex, dayNumber));
  if (check.getUTCMonth() !== monthIndex || check.getUTCDate() !== dayNumber) {
    throw new RangeError(`Not a day of the calendar: ${isoDate}.`);
  }
  const dayText = dayNumber === 1 ? "1er" : String(dayNumber);
  return `${dayText}${noBreakSpace}${months[monthIndex]}${noBreakSpace}${year}`;
}

/** The time of an instant in Ottawa: « 18 h 42 », « 9 h 05 », and « 18 h » on the hour, without its zeros. */
export function formatTime(instant: Date | string, timeZone: string = siteTimeZone): string {
  const date = typeof instant === "string" ? new Date(instant) : instant;
  if (Number.isNaN(date.getTime())) {
    throw new RangeError(`Not an instant: ${String(instant)}.`);
  }
  const parts = new Intl.DateTimeFormat("en-CA", { timeZone, hour: "numeric", minute: "2-digit", hourCycle: "h23" }).formatToParts(date);
  const hour = Number(parts.find((part) => part.type === "hour")?.value);
  const minute = parts.find((part) => part.type === "minute")?.value ?? "00";
  return minute === "00" ? `${hour}${noBreakSpace}h` : `${hour}${noBreakSpace}h${noBreakSpace}${minute}`;
}
