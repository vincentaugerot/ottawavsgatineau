# Le site : `web/`

Le site public d'Ottawa vs Gatineau, en Astro prérendu (D8) : des pages statiques, en français d'abord sous `/fr/`, avec la structure de l'anglais sous `/en/` dès le départ. Le site ne calcule rien : chaque chiffre qu'il affiche vient de l'API du même commit (D7), au build pour les pages prérendues, dans le navigateur pour le simulateur (tâche 4.6). Aucun montant, taux, date de validité ni niveau de confiance n'est écrit dans `web/`.

## Prérequis

Node 24 et pnpm par corepack (`corepack enable`), comme `tools/capture/` ; le SDK .NET 10 de la solution (`export PATH="$HOME/.dotnet:$PATH"`), puisque le build lance l'API. Ni PostgreSQL ni Docker : l'API démarre et calcule sans base (D2).

## Les commandes de vérification

Depuis la racine du dépôt, dans cet ordre (les tests lisent les pages que le build écrit) :

```text
corepack enable
pnpm --dir web install --frozen-lockfile
pnpm --dir web check      # les types : astro check, puis tsc sur les scripts et les tests
pnpm --dir web build      # construit l'API du commit, la lance, vérifie les types de l'API, construit dist/
pnpm --dir web test       # les tests unitaires, puis ceux des pages de dist/
pnpm --dir web exec playwright install chromium   # une fois par machine
pnpm --dir web e2e        # de bout en bout : le site servi, l'API du commit, Chromium
```

Une tâche qui touche `web/` les lance toutes avant son commit, en plus de `bash scripts/check.sh`, qui ne les lance pas (règle commune 3 de la feuille de route). `.github/workflows/web.yml` lance les mêmes sur chaque push sur `main` et chaque pull request, sans rien déployer (phase 5).

`pnpm --dir web e2e` (tâche 4.6, `scripts/e2e.ts`) choisit l'origine du site, lance l'API du commit qui permet cette origine (`Cors__AllowedOrigins__0`), construit le site dans `dist-e2e/` avec `API_URL` et `PUBLIC_API_URL` à cette API, le sert, puis lance Playwright (`playwright.config.ts`, `e2e/`) à 375 et à 1 440 px : chaque foyer type ouvert par son adresse affiche les chiffres de `GET /comparisons` et redonne sa requête ; une page par foyer type de l'API, ni plus ni moins, avec les chiffres de sa comparaison, et la liste ; la page construite montre le foyer type par défaut sans l'API ; un 400 s'affiche sous chaque champ ; le formulaire écrit l'adresse et le bouton retour redonne le foyer précédent ; le détail d'un poste ; chaque formulaire d'une trace a un nom ; chaque point d'« au-delà de l'argent » tel que l'API le sert, et le lien de chaque hypothèse de la table vers son point ; axe (WCAG 2.2 AA). `dist/` n'est pas touché.

Les autres commandes :

- `pnpm --dir web api:types` : régénère `src/api/schema.ts` depuis le document OpenAPI de l'API du commit (`/openapi/v1.json`, tâche 4.3). À lancer, puis à committer, après tout changement de l'API : `pnpm build` échoue tant que le fichier n'est pas le document de l'API (`api-types: src/api/schema.ts is not the OpenAPI document...`).
- `pnpm --dir web dev` : le serveur de développement d'Astro (`http://localhost:4321`, l'origine que l'API permet en Development, CORS de 4.3), avec l'API du commit.
- `pnpm --dir web preview` : sert `dist/` après un build.

## L'API au build

`scripts/with-api.ts` lance une commande avec l'API à `API_URL` :

- sans `API_URL`, il construit `src/OttawaVsGatineau` (Release), le lance sur un port libre de `127.0.0.1`, en Production, sans base, sa limite de débit relevée pour le build (qui envoie toutes ses requêtes d'une seule adresse), attend son document OpenAPI (deux minutes au plus), lance la commande, puis arrête l'API ;
- avec `API_URL`, il lance la commande sur cette API, telle quelle (par exemple une API déjà lancée comme le dit « Running the API » d'`AGENTS.md`).

Les variables d'environnement :

| Variable | Lue par | Rôle |
|---|---|---|
| `API_URL` | le build (`src/api/address.ts`, `buildApi`) | L'adresse de l'API que lisent les pages prérendues ; `with-api.ts` la donne. |
| `PUBLIC_API_URL` | le navigateur (`browserApi`) | L'adresse publique de l'API, écrite dans le bundle au build, dont la politique de CORS permet l'origine du site. Le simulateur (4.6) la lit ; sans elle, la page montre le foyer type par défaut du build et son statut dit que le simulateur ne joint pas l'API. |
| `SITE_ORIGIN` | `playwright.config.ts` | L'origine du site servi pour les tests de bout en bout ; `scripts/e2e.ts` la donne. |
| `SITE_URL` | `astro.config.ts` | L'adresse du site pour les liens `canonical` et `hreflang` ; `https://ottawavsgatineau.com` par défaut (D9). |

## Ce que contient `web/`

| Chemin | Contient |
|---|---|
| `src/api/schema.ts` | Les types de l'API, générés par `scripts/api-types.ts` : ne jamais l'écrire à la main. |
| `src/api/client.ts` | Le client de l'API, le même au build et dans le navigateur : `get` rend le 200, les erreurs d'un 400 par paramètre (`income`, `child[1]`, `car[0]`) ou les secondes d'attente d'un 429 ; `require` lève sur tout sauf un 200 (le build). Le 400 et le 429 ne sont pas dans le document OpenAPI : le client les type lui-même. |
| `src/api/edition.ts` | L'année du site et l'édition des données, lues une fois par build : les années des citations (`GET /sources`), la plus récente dont l'API sert les foyers types (`GET /comparisons/archetypes`), puis la comparaison du premier (`GET /comparisons`), qui porte l'édition et le jour du calcul. L'API n'a pas d'endpoint de l'édition seule. |
| `src/format/canadian.ts` | Les formats canadiens : montants (« 1 234,56 $ », « 1 235 $ »), écarts signés (« +1 234,56 $ », « −717,18 $ »), nombres, pourcentages (« 5,95 % »), dates (« 27 novembre 2026 », « 1er janvier 2026 ») et heures à Ottawa (« 18 h 42 », « 18 h »). Chaque espace dans un chiffre est insécable, le signe moins est U+2212. |
| `src/i18n/` | `locales.ts` (les langues, le français par défaut, l'anglais pas encore publié, donc `noindex`), `fr.json` et `en.json` (les textes, les mêmes clés, aucun chiffre, sauf les noms des formulaires d'une trace, `forms`, seule exception décidée par le mainteneur le 2026-11-27), `index.ts` (les textes de chaque langue) et `pages.ts` (les pages et leur chemin dans chaque langue, sans les textes, que les tests de bout en bout lisent). |
| `src/layouts/Layout.astro` | La mise en page commune, depuis la maquette (`docs/design/maquette/`) : la mention d'indépendance, la barre et la navigation, le pied de page (l'édition lue dans l'API, « Estimation, pas un avis fiscal », les langues), les liens `canonical` et `hreflang`, un lien d'évitement. |
| `src/styles/` | `tokens.css` et `base.css`, ceux de la maquette tels quels (sauf le nom de la police du texte, servie en police variable « Newsreader Variable ») ; `layout.css`, la partie commune de `page.css`. |
| `src/simulator/` | Le simulateur de l'accueil (4.6) : `household.ts` (le foyer du formulaire, lu et écrit dans la requête de `GET /comparisons` paramètre pour paramètre, chaque valeur telle qu'écrite pour que l'API réponde ce qu'elle refuse sous son champ ; le champ de chaque paramètre d'un 400), `render.ts` (le HTML du formulaire, du résumé d'un 400 et du résultat : la feuille, les postes du plus gros écart au plus petit, le détail d'un poste avec sa trace de chaque côté, ses hypothèses par `assumptions[].lines` et ses sources avec les valeurs lues, la trésorerie à part, les hypothèses, l'édition), le même au build et dans le navigateur, et `island.ts` (l'îlot : l'adresse, l'appel de l'API, le redessin). `src/components/Simulator.astro` écrit au build le foyer type par défaut, le premier de `GET /comparisons/archetypes`, et les données de l'îlot (les foyers types, les quartiers). |
| `src/archetypes/` | Les pages des foyers types (4.7) : `data.ts` (les foyers types de l'année du site, `GET /comparisons/archetypes`, puis la comparaison de chacun par sa requête, `GET /comparisons`, lus une fois par build), `render.ts` (le HTML de la liste, ce qu'il reste à chaque foyer de chaque côté et l'écart ; et, sur la page d'un foyer, le détail de chaque poste écrit au build, un bloc replié par poste, les deux côtés côte à côte, sans îlot ; les cas de référence et le lien de leur feuille dans le dépôt ; le titre et la description de la page). `src/components/Archetypes.astro` et `Archetype.astro` les mettent en page, avec la feuille, la trésorerie et les hypothèses de `src/simulator/render.ts`. |
| `src/neighbourhoods/` | Les pages des quartiers (4.8) : `data.ts` (les quartiers de l'année du site avec leurs loyers et le quartier d'en face de chaque paire, `GET /housing/neighbourhoods`, la moyenne de chaque ville, `GET /housing/cities`, puis la comparaison du foyer de chaque page, `GET /comparisons`, lus une fois par build ; le foyer d'une ville et de ses quartiers est le premier foyer type d'un adulte dont l'employeur est dans la ville et qui y va en transport en commun, logé dans le quartier, chauffage compris et non compris ; celui d'une paire, le premier foyer type, logé dans les deux), `render.ts` (le HTML des loyers avec leur cote et leur confiance, de ce que mesure la SCHL et des sources des loyers, d'un poste du foyer de la page de son côté avec son calcul replié, de la liste des quartiers d'une ville, des paires et des loyers d'une paire avec l'écart par an). `src/components/Neighbourhoods.astro`, `Place.astro` (une ville ou un quartier) et `NeighbourhoodPair.astro` les mettent en page. |
| `src/beyond-money/` | La page « Au-delà de l'argent » (4.9) : `data.ts` (les points de l'année du site, `GET /sources/beyond-money`, lus une fois par build, chaque citation avec son niveau calculé par l'API ; le site ne lit jamais `data/beyond-money/`), `render.ts` (le HTML de l'index, puis de chaque point dans sa section, dont l'ancre est son identifiant : son titre, sa date, la règle de chaque côté ou des deux, ses citations repliées avec leur source, leur grille et leur niveau, ce qu'il change pour un nouvel arrivant), et `links.ts`, la table des hypothèses de la comparaison qui renvoient à un point (`assumptionPoints`, un choix du site, pas une valeur de l'API) : le build s'arrête sur un point que l'API ne sert pas, et chaque hypothèse affichée de la table porte le lien vers son point, au simulateur (au build et dans l'îlot), sur les pages des foyers types et des quartiers. `src/components/BeyondMoney.astro` la met en page. |
| `src/pages/` | `index.astro` (la racine, qui mène à `/fr/`), `fr/` et `en/` ; `fr/foyers-types/` et `en/household-types/`, la liste et une page par foyer type que l'API sert (`[code].astro`, `getStaticPaths`), ni plus ni moins ; `fr/quartiers/` et `en/neighbourhoods/`, la liste, une page par ville (`[city]/index.astro`), par quartier (`[city]/[code].astro`) et par paire (`face-a-face/[pair].astro`, `face-to-face/` en anglais) que l'API sert, ni plus ni moins ; `fr/au-dela-de-l-argent/` et `en/beyond-money/`, la page des points au-delà de l'argent. |
| `scripts/` | `api-process.ts` (lancer et arrêter l'API du commit), `with-api.ts`, `api-types.ts` et `e2e.ts`, lancés par Node 24 sans compilation. |
| `e2e/` | Les tests de bout en bout (Playwright et axe), lancés par `pnpm e2e` : le simulateur (`simulator.spec.ts`), les pages des foyers types (`archetypes.spec.ts` : une page par foyer type de l'API, ni plus ni moins, chacune avec les chiffres de `GET /comparisons` de sa requête) et les pages des quartiers (`neighbourhoods.spec.ts` : une page par ville, par quartier et par paire de l'API, ni plus ni moins, chaque loyer celui de l'API, l'électricité, le chauffage et le transport ceux de `GET /comparisons` du foyer de la page) et la page « Au-delà de l'argent » (`beyond-money.spec.ts` : chaque point de `GET /sources/beyond-money` dans son ordre, ses règles, sa date, ce qu'il change et chaque citation avec sa source et son niveau tels que l'API les sert ; chaque point et chaque hypothèse de la table des liens servis par l'API ; le lien de chaque hypothèse de la table vers son point, depuis la page d'un foyer type et depuis le simulateur dans le navigateur). |
| `test/` | Les tests (Vitest) : formats, client, édition, traductions, le simulateur (la requête aller et retour, le rendu d'une réponse), sources sans tiret cadratin, et les pages construites (`built-pages.test.ts` : chaque page dans chaque langue, aucun tiret cadratin, aucune ressource d'un tiers, les polices servies, aucun lien vers une page absente ni vers une ancre absente, la mise en page, l'édition, `hreflang`, `noindex` de l'anglais, le simulateur de l'accueil et son foyer type par défaut, l'anglais sans simulateur, les pages des foyers types, des quartiers et d'« au-delà de l'argent », et les liens des hypothèses vers leur point). `fixtures/comparison.ts` : une réponse de `GET /comparisons` pour les tests du rendu ; `beyond-money/fixture.ts` : des points de `GET /sources/beyond-money`. |

Les polices (Hanken Grotesk, Newsreader, IBM Plex Mono) viennent des paquets `@fontsource`, copiées dans `dist/_astro/` au build : le site ne fait aucune requête à un tiers (spec, section 6).

## Ajouter une page

1. Son chemin dans chaque langue dans `pages` de `src/i18n/pages.ts` (les chemins français en français : `/fr/foyers-types/`) ; une page par élément d'une liste de l'API, comme celle d'un foyer type, a son chemin sous celui de sa liste (`archetypePathOf`) et le donne à `Layout.astro` (`paths`).
2. Ses textes dans `fr.json` et `en.json`, les mêmes clés, sans chiffre : un chiffre vient de l'API.
3. Sa page dans `src/pages/fr/` et `src/pages/en/`, sur `Layout.astro` ; son lien dans la navigation de `Layout.astro` une fois la page construite (le test refuse un lien vers une page absente).
4. Ses chiffres : `buildApi()` et `client.require(...)` au build, avec les formats de `src/format/canadian.ts`.

L'anglais reste vide de contenu jusqu'après le lancement : sa page reprend la mise en page et dit que la version anglaise vient plus tard ; `published.en` de `src/i18n/locales.ts` passe à `true` quand elle est remplie.
