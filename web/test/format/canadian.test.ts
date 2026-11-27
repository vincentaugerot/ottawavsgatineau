import { describe, expect, it } from "vitest";
import { formatDate, formatMoney, formatNumber, formatPercent, formatSignedMoney, formatTime } from "../../src/format/canadian.ts";

// A no-break space, the only space inside a figure, and the minus sign of a negative figure.
const s = " ";
const minus = "−";

describe("formatMoney", () => {
  it("writes dollars and cents, the groups split by a no-break space, the sign after", () => {
    expect(formatMoney(1234.5)).toBe(`1${s}234,50${s}$`);
    expect(formatMoney(1234567.891)).toBe(`1${s}234${s}567,89${s}$`);
    expect(formatMoney(0)).toBe(`0,00${s}$`);
    expect(formatMoney(9.65)).toBe(`9,65${s}$`);
  });

  it("writes whole dollars on demand, rounded half away from zero", () => {
    expect(formatMoney(1234, { cents: false })).toBe(`1${s}234${s}$`);
    expect(formatMoney(1234.5, { cents: false })).toBe(`1${s}235${s}$`);
    expect(formatMoney(999.49, { cents: false })).toBe(`999${s}$`);
  });

  it("writes a negative amount with a minus sign, never a hyphen, and no negative zero", () => {
    expect(formatMoney(-1234.5)).toBe(`${minus}1${s}234,50${s}$`);
    expect(formatMoney(-0.001)).toBe(`0,00${s}$`);
    expect(formatMoney(-0.4, { cents: false })).toBe(`0${s}$`);
  });

  it("refuses what is not a finite number", () => {
    expect(() => formatMoney(Number.NaN)).toThrow(RangeError);
    expect(() => formatMoney(Number.POSITIVE_INFINITY)).toThrow(RangeError);
  });
});

describe("formatSignedMoney", () => {
  it("writes a gap with its sign, and zero without one", () => {
    expect(formatSignedMoney(5628.67)).toBe(`+5${s}628,67${s}$`);
    expect(formatSignedMoney(-717.18)).toBe(`${minus}717,18${s}$`);
    expect(formatSignedMoney(0)).toBe(`0,00${s}$`);
    expect(formatSignedMoney(-0.001)).toBe(`0,00${s}$`);
    expect(formatSignedMoney(1500, { cents: false })).toBe(`+1${s}500${s}$`);
  });
});

describe("formatNumber", () => {
  it("writes a number in French", () => {
    expect(formatNumber(15000)).toBe(`15${s}000`);
    expect(formatNumber(312)).toBe("312");
    expect(formatNumber(0.5, 1)).toBe("0,5");
    expect(formatNumber(-2500)).toBe(`${minus}2${s}500`);
  });
});

describe("formatPercent", () => {
  it("writes a fraction as a percentage, a no-break space before the sign", () => {
    expect(formatPercent(0.0595)).toBe(`5,95${s}%`);
    expect(formatPercent(0.14)).toBe(`14${s}%`);
    expect(formatPercent(0.205)).toBe(`20,5${s}%`);
    expect(formatPercent(0.0165, 3)).toBe(`1,65${s}%`);
    expect(formatPercent(1)).toBe(`100${s}%`);
  });
});

describe("formatDate", () => {
  it("writes an ISO date as a French day", () => {
    expect(formatDate("2026-11-27")).toBe(`27${s}novembre${s}2026`);
    expect(formatDate("2026-08-15")).toBe(`15${s}août${s}2026`);
    expect(formatDate("2027-02-28")).toBe(`28${s}février${s}2027`);
  });

  it("writes the first day of a month « 1er »", () => {
    expect(formatDate("2026-01-01")).toBe(`1er${s}janvier${s}2026`);
    expect(formatDate("2026-07-01")).toBe(`1er${s}juillet${s}2026`);
  });

  it("refuses what is not a day of the calendar", () => {
    expect(() => formatDate("2026-11-27T00:00:00Z")).toThrow(RangeError);
    expect(() => formatDate("27/11/2026")).toThrow(RangeError);
    expect(() => formatDate("2026-02-30")).toThrow(RangeError);
    expect(() => formatDate("2026-13-01")).toThrow(RangeError);
  });
});

describe("formatTime", () => {
  it("writes the time of an instant in Ottawa", () => {
    expect(formatTime("2026-11-27T23:42:00Z")).toBe(`18${s}h${s}42`);
    expect(formatTime("2026-07-01T13:05:00Z")).toBe(`9${s}h${s}05`);
    expect(formatTime(new Date("2026-11-28T05:15:00Z"))).toBe(`0${s}h${s}15`);
  });

  it("writes a time on the hour without its zeros", () => {
    expect(formatTime("2026-11-27T23:00:00Z")).toBe(`18${s}h`);
  });

  it("follows daylight saving time", () => {
    expect(formatTime("2026-01-15T17:30:00Z")).toBe(`12${s}h${s}30`);
    expect(formatTime("2026-06-15T17:30:00Z")).toBe(`13${s}h${s}30`);
  });

  it("reads another time zone on demand, and refuses what is not an instant", () => {
    expect(formatTime("2026-11-27T23:42:00Z", "UTC")).toBe(`23${s}h${s}42`);
    expect(() => formatTime("hier")).toThrow(RangeError);
  });
});
