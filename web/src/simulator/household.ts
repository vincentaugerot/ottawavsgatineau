// The household of the simulator as its form holds it, and the query string of GET /comparisons that carries it, parameter for
// parameter (task 4.6): the address of the page is that query, so that an address opened or shared fills the form again and
// gives the same comparison.
//
// Every value is kept as written, never read as a number: the site checks nothing and computes nothing (D7). A value that the
// API refuses, such as income=abc, a child too old for childcare or a telework without a workplace, goes to the API as it is, and
// its 400 comes back under its field. The form only changes a value when a person changes its control.

/** An adult of the household: its gross employment income, its workplace and its public transit, as the query writes them. */
export interface AdultState {
  readonly income: string;
  /** The city of its employer, `ottawa` or `gatineau`, or empty: each side then assumes an employer of its province. */
  readonly workplace: string;
  /** Whether it goes to its office by public transit, which needs a workplace. */
  readonly transit: boolean;
  /** Its telework days per week, as the query writes them. */
  readonly telework: string;
}

/** A child, from its token of the query: `age[,days[,daily rate]]`. */
export interface ChildState {
  readonly age: string;
  /** Whether it is in childcare: its token then has its days per week. */
  readonly care: boolean;
  readonly days: string;
  /** Whether its place is subsidized: otherwise its token has its daily rate. */
  readonly subsidized: boolean;
  readonly rate: string;
  /** What its token writes after its daily rate, kept so that the API answers it. */
  readonly extra: string;
}

export interface HouseholdState {
  readonly year: string;
  /** One adult, or two for a couple. */
  readonly adults: readonly [AdultState] | readonly [AdultState, AdultState];
  readonly children: readonly ChildState[];
  /** The number of bedrooms of the rented dwelling, a code of the API, or empty without a dwelling. */
  readonly bedrooms: string;
  readonly ottawaNeighbourhood: string;
  readonly gatineauNeighbourhood: string;
  /** `true`, `false`, or empty when the query does not write it. */
  readonly heatingIncluded: string;
  /** The annual mileage of each car. */
  readonly cars: readonly string[];
  /** The house of an owner (task 5.20), exclusive of the rented dwelling: each value as written, or null when the query lacks it. */
  readonly ottawaHomePrice: string | null;
  readonly gatineauHomePrice: string | null;
  /** `true`, `false`, or what the query writes, or null when it lacks it. */
  readonly firstHome: string | null;
}

/** How the household lives, as its form shows it: no dwelling counted, a rented dwelling, or a house of its own. */
export type Tenure = "" | "tenant" | "owner";

/** The number of bedrooms that the form chooses when a person says it rents, the one of the archetypes that rent. */
export const defaultBedrooms = "one-bedroom";

export const defaultTeleworkDays = "2";
export const defaultChildcareDays = "5";

export function newAdult(): AdultState {
  return { income: "", workplace: "", transit: false, telework: defaultTeleworkDays };
}

export function newChild(): ChildState {
  return { age: "", care: false, days: defaultChildcareDays, subsidized: true, rate: "", extra: "" };
}

/** Reads the household of a query string, with or without its leading `?`. */
export function parseHousehold(query: string): HouseholdState {
  const search = new URLSearchParams(query.replace(/^\?/, ""));
  const adultOf = (income: string | null, workplace: string | null, telework: string | null): AdultState => ({
    income: income ?? "",
    workplace: workplace ?? "",
    transit: telework !== null,
    telework: telework ?? defaultTeleworkDays,
  });
  const first = adultOf(search.get("income"), search.get("workplace"), search.get("transitTeleworkDays"));
  const couple = search.has("secondIncome") || search.has("secondWorkplace") || search.has("secondTransitTeleworkDays");
  const adults: HouseholdState["adults"] = couple
    ? [first, adultOf(search.get("secondIncome"), search.get("secondWorkplace"), search.get("secondTransitTeleworkDays"))]
    : [first];
  return {
    year: search.get("year") ?? "",
    adults,
    children: search.getAll("child").map(parseChild),
    bedrooms: search.get("bedrooms") ?? "",
    ottawaNeighbourhood: search.get("ottawaNeighbourhood") ?? "",
    gatineauNeighbourhood: search.get("gatineauNeighbourhood") ?? "",
    heatingIncluded: search.get("heatingIncluded") ?? "",
    cars: search.getAll("car"),
    ottawaHomePrice: search.get("ottawaHomePrice"),
    gatineauHomePrice: search.get("gatineauHomePrice"),
    firstHome: search.get("firstHome"),
  };
}

/** Whether the household gives a house, even in part: its fields then show, for a 400 too. */
export function hasHome(household: HouseholdState): boolean {
  return household.ottawaHomePrice !== null || household.gatineauHomePrice !== null || household.firstHome !== null;
}

/** Whether the household gives a rented dwelling, even in part. */
export function hasDwelling(household: HouseholdState): boolean {
  return household.bedrooms !== "" || household.ottawaNeighbourhood !== "" || household.gatineauNeighbourhood !== "" || household.heatingIncluded !== "";
}

/** How the household lives: a house first, since an address that gives both is answered with a 400 under the price of the house. */
export function tenureOf(household: HouseholdState): Tenure {
  return hasHome(household) ? "owner" : hasDwelling(household) ? "tenant" : "";
}

function parseChild(token: string): ChildState {
  const [age = "", days, rate, ...extra] = token.split(",");
  return {
    age,
    care: days !== undefined,
    days: days ?? defaultChildcareDays,
    subsidized: rate === undefined,
    rate: rate ?? "",
    extra: extra.join(","),
  };
}

/**
 * The household once a person chooses how it lives: a tenant gets the default number of bedrooms and the heating outside the rent,
 * an owner the two prices to write, empty since the form has no default price (decision of the maintainer of 2026-11-30, task 5.17),
 * and no first home. Each choice drops the fields of the others; choosing again what the household already is keeps them.
 */
export function withTenure(household: HouseholdState, tenure: Tenure): HouseholdState {
  if (tenure === tenureOf(household) && !(hasHome(household) && hasDwelling(household))) {
    return household;
  }
  const none = { bedrooms: "", ottawaNeighbourhood: "", gatineauNeighbourhood: "", heatingIncluded: "", ottawaHomePrice: null, gatineauHomePrice: null, firstHome: null };
  if (tenure === "tenant") {
    return { ...household, ...none, bedrooms: hasDwelling(household) && household.bedrooms !== "" ? household.bedrooms : defaultBedrooms, heatingIncluded: "false" };
  }
  if (tenure === "owner") {
    return {
      ...household,
      ...none,
      ottawaHomePrice: household.ottawaHomePrice ?? "",
      gatineauHomePrice: household.gatineauHomePrice ?? "",
      firstHome: household.firstHome ?? "false",
    };
  }
  return { ...household, ...none };
}

/** The token of a child in the query: `3`, `3,5` or `3,5,54`. */
export function childToken(child: ChildState): string {
  const parts = [child.age];
  if (child.care) {
    parts.push(child.days);
    if (!child.subsidized) {
      parts.push(child.rate);
    }
  }
  const token = parts.join(",");
  return child.extra === "" ? token : `${token},${child.extra}`;
}

/**
 * Writes the query string of a household, without its leading `?`, in the order of the API (that of the `query` of its household
 * archetypes, that of QueryOf): year, the first adult, the second, the children, the dwelling, the cars, the public transit of each
 * adult, then the house (task 5.20). The commas of a child stay as they are.
 */
export function serializeHousehold(household: HouseholdState): string {
  const parts: string[] = [];
  const add = (name: string, value: string): void => {
    parts.push(`${name}=${encodeURIComponent(value).replace(/%2C/gi, ",")}`);
  };
  const [first, second] = household.adults;
  add("year", household.year);
  add("income", first.income);
  if (first.workplace !== "") {
    add("workplace", first.workplace);
  }
  if (second !== undefined) {
    add("secondIncome", second.income);
    if (second.workplace !== "") {
      add("secondWorkplace", second.workplace);
    }
  }
  for (const child of household.children) {
    add("child", childToken(child));
  }
  if (household.bedrooms !== "") {
    add("bedrooms", household.bedrooms);
  }
  if (household.ottawaNeighbourhood !== "") {
    add("ottawaNeighbourhood", household.ottawaNeighbourhood);
  }
  if (household.gatineauNeighbourhood !== "") {
    add("gatineauNeighbourhood", household.gatineauNeighbourhood);
  }
  if (household.heatingIncluded !== "") {
    add("heatingIncluded", household.heatingIncluded);
  }
  for (const car of household.cars) {
    add("car", car);
  }
  if (first.transit) {
    add("transitTeleworkDays", first.telework);
  }
  if (second?.transit === true) {
    add("secondTransitTeleworkDays", second.telework);
  }
  if (household.ottawaHomePrice !== null) {
    add("ottawaHomePrice", household.ottawaHomePrice);
  }
  if (household.gatineauHomePrice !== null) {
    add("gatineauHomePrice", household.gatineauHomePrice);
  }
  if (household.firstHome !== null) {
    add("firstHome", household.firstHome);
  }
  return parts.join("&");
}

/** The query of an address as the simulator writes it, so that two addresses of the same household compare equal. */
export function normalizeQuery(query: string): string {
  return serializeHousehold(parseHousehold(query));
}

// The fields of the form, by the parameter that the API names in its 400 (`income`, `child[1]`, `car[0]`): the id of the
// element under which its message shows. The year has no field: its message shows in the summary of the errors alone.
const fieldsByParameter: Readonly<Record<string, string>> = {
  income: "income-0",
  workplace: "workplace-0",
  transitTeleworkDays: "telework-0",
  secondIncome: "income-1",
  secondWorkplace: "workplace-1",
  secondTransitTeleworkDays: "telework-1",
  child: "children",
  bedrooms: "bedrooms",
  ottawaNeighbourhood: "neighbourhood-ottawa",
  gatineauNeighbourhood: "neighbourhood-gatineau",
  heatingIncluded: "heating",
  car: "cars",
  ottawaHomePrice: "home-price-ottawa",
  gatineauHomePrice: "home-price-gatineau",
  firstHome: "first-home",
};

/** The id of the field of a parameter of a 400, or undefined for one without a field, such as the year. */
export function fieldOf(parameter: string): string | undefined {
  const indexed = /^(child|car)\[(\d+)\]$/.exec(parameter);
  if (indexed !== null) {
    return `${indexed[1]}-${indexed[2]}`;
  }
  return fieldsByParameter[parameter];
}

/** The messages of a 400 that show under a field. */
export function errorsOf(errors: Readonly<Record<string, readonly string[]>>, field: string): string[] {
  return Object.entries(errors)
    .filter(([parameter]) => fieldOf(parameter) === field)
    .flatMap(([, messages]) => messages);
}
