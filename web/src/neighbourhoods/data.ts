// What the pages of the neighbourhoods read from the API at build time (task 4.8): the neighbourhoods of the year of the site,
// with their rents and the neighbourhood across the river of each pair (GET /housing/neighbourhoods), the average rents of each
// city (GET /housing/cities), then, for each page, the comparison of its household (GET /comparisons), once per build and shared
// by the list, the page of each city and of each neighbourhood, the page of each pair and the paths that Astro writes. The API
// decides which neighbourhoods and which pairs exist: one page each.
//
// The household of a page is a household archetype of the API, never one written here: for a city and its neighbourhoods, the
// first archetype whose employer is in that city and who goes to work by public transit, so that the page shows the transit of
// its network (on the side where it lives and works); for a pair, the first archetype, the default of the simulator. The page puts
// its dwelling in its neighbourhood, with the number of bedrooms of the archetype when the SCHL publishes its rent there, the first
// it publishes otherwise, once with the heating in the rent and once without.
import { buildApi } from "../api/address.ts";
import type { ApiClient, Schemas } from "../api/client.ts";
import { siteEdition } from "../api/edition.ts";
import { parseHousehold, serializeHousehold } from "../simulator/household.ts";
import { sides, type Side } from "../simulator/render.ts";

type Comparison = Schemas["ComparisonDto"];
type Archetype = Schemas["HouseholdArchetypeDto"];
export type Neighbourhood = Schemas["NeighbourhoodDto"];
export type City = Schemas["CityDto"];

/** The comparison of the household of a page, its heating in the rent and not. */
export interface PageHousehold {
  /** The query of the household with its heating in the rent, which the link to the simulator opens. */
  readonly query: string;
  readonly heated: Comparison;
  readonly unheated: Comparison;
}

/** The page of the average of a city, or of one of its neighbourhoods. */
export interface PlacePage {
  readonly city: Side;
  /** Its neighbourhood, or undefined for the average of the city. */
  readonly neighbourhood: Neighbourhood | undefined;
  readonly household: PageHousehold;
}

/** The page of two neighbourhoods across the river. */
export interface PairPage {
  readonly ottawa: Neighbourhood;
  readonly gatineau: Neighbourhood;
  /** The query of its household, which the link to the simulator opens. */
  readonly query: string;
  readonly response: Comparison;
  /** The comparison of its household for each number of bedrooms both publish, in the order of the API, for the gap of the rent. */
  readonly byBedrooms: readonly { readonly bedrooms: string; readonly response: Comparison }[];
}

export interface NeighbourhoodData {
  readonly year: number;
  readonly cities: readonly City[];
  readonly neighbourhoods: readonly Neighbourhood[];
  readonly archetypes: readonly Archetype[];
  readonly places: readonly PlacePage[];
  readonly pairs: readonly PairPage[];
}

/** The side of a city code of the API. */
export function sideOf(city: string): Side {
  const side = sides.find((candidate) => candidate === city);
  if (side === undefined) {
    throw new Error(`The API serves a city « ${city} » that the site does not know.`);
  }
  return side;
}

/** The archetype whose household a city and its neighbourhoods show: its employer in that city, by public transit. */
export function placeArchetype(archetypes: readonly Archetype[], city: Side): Archetype {
  const archetype = archetypes.find((candidate) => {
    const household = parseHousehold(candidate.query);
    return household.adults.length === 1 && household.adults[0].workplace === city && household.adults[0].transit;
  });
  if (archetype === undefined) {
    throw new Error(`GET /comparisons/archetypes: no archetype of one adult whose employer is in ${city}, by public transit, for its neighbourhoods.`);
  }
  return archetype;
}

/**
 * The query of an archetype with its dwelling in a neighbourhood of each side (none for the average of the city), its heating in
 * the rent or not, and the number of bedrooms of the archetype when every neighbourhood publishes it, the first they all publish
 * otherwise.
 */
export function dwellingQuery(
  archetype: Archetype,
  neighbourhoods: Readonly<Partial<Record<Side, Neighbourhood>>>,
  heatingIncluded: boolean,
  bedrooms?: string,
): string {
  const household = parseHousehold(archetype.query);
  const placed = sides.flatMap((side) => (neighbourhoods[side] === undefined ? [] : [neighbourhoods[side]]));
  const published = placed.reduce<readonly string[] | undefined>(
    (common, neighbourhood) => (common === undefined ? neighbourhood.bedrooms : common.filter((code) => neighbourhood.bedrooms.includes(code))),
    undefined,
  );
  const chosen =
    bedrooms ?? (published === undefined || published.includes(household.bedrooms) ? household.bedrooms : published[0]);
  if (chosen === undefined || chosen === "") {
    throw new Error(`No number of bedrooms that ${placed.map((neighbourhood) => `${neighbourhood.city}/${neighbourhood.code}`).join(" and ")} both publish.`);
  }
  return serializeHousehold({
    ...household,
    bedrooms: chosen,
    ottawaNeighbourhood: neighbourhoods.ottawa?.code ?? "",
    gatineauNeighbourhood: neighbourhoods.gatineau?.code ?? "",
    heatingIncluded: String(heatingIncluded),
  });
}

async function placeHousehold(api: ApiClient, archetype: Archetype, city: Side, neighbourhood: Neighbourhood | undefined): Promise<PageHousehold> {
  const placed = neighbourhood === undefined ? {} : { [city]: neighbourhood };
  const query = dwellingQuery(archetype, placed, true);
  return {
    query,
    heated: await api.require("/comparisons", query),
    unheated: await api.require("/comparisons", dwellingQuery(archetype, placed, false)),
  };
}

/** The pairs that the API names: each neighbourhood of Ottawa with the neighbourhood of Gatineau across the river from it. */
export function pairsOf(neighbourhoods: readonly Neighbourhood[]): { readonly ottawa: Neighbourhood; readonly gatineau: Neighbourhood }[] {
  return neighbourhoods
    .filter((neighbourhood) => neighbourhood.city === "ottawa" && neighbourhood.across)
    .map((ottawa) => {
      const gatineau = neighbourhoods.find((candidate) => candidate.city === "gatineau" && candidate.code === ottawa.across);
      if (gatineau === undefined || gatineau.across !== ottawa.code) {
        throw new Error(`GET /housing/neighbourhoods: ${ottawa.code} faces « ${String(ottawa.across)} », which does not face it back.`);
      }
      return { ottawa, gatineau };
    });
}

async function read(): Promise<NeighbourhoodData> {
  const { year } = await siteEdition(buildApi);
  const api = buildApi();
  const neighbourhoods = await api.require("/housing/neighbourhoods", { year });
  const cities = await api.require("/housing/cities", { year });
  const archetypes = await api.require("/comparisons/archetypes", { year });

  const places: PlacePage[] = [];
  for (const city of cities) {
    const side = sideOf(city.city);
    const archetype = placeArchetype(archetypes, side);
    places.push({ city: side, neighbourhood: undefined, household: await placeHousehold(api, archetype, side, undefined) });
    for (const neighbourhood of neighbourhoods.filter((candidate) => candidate.city === city.city)) {
      places.push({ city: side, neighbourhood, household: await placeHousehold(api, archetype, side, neighbourhood) });
    }
  }

  const [first] = archetypes;
  if (first === undefined) {
    throw new Error(`GET /comparisons/archetypes?year=${year}: no archetype, whose household the pairs of neighbourhoods show.`);
  }
  const pairs: PairPage[] = [];
  for (const { ottawa, gatineau } of pairsOf(neighbourhoods)) {
    const query = dwellingQuery(first, { ottawa, gatineau }, parseHousehold(first.query).heatingIncluded !== "false");
    const byBedrooms = [];
    for (const bedrooms of ottawa.bedrooms.filter((code) => gatineau.bedrooms.includes(code))) {
      byBedrooms.push({ bedrooms, response: await api.require("/comparisons", dwellingQuery(first, { ottawa, gatineau }, true, bedrooms)) });
    }
    pairs.push({ ottawa, gatineau, query, response: await api.require("/comparisons", query), byBedrooms });
  }
  return { year, cities, neighbourhoods, archetypes, places, pairs };
}

let current: Promise<NeighbourhoodData> | undefined;

/** The neighbourhoods of this build, their cities, their pairs and the comparisons of their pages, read once. */
export function neighbourhoodData(): Promise<NeighbourhoodData> {
  current ??= read();
  return current;
}
