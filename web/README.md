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
```

Une tâche qui touche `web/` les lance toutes avant son commit, en plus de `bash scripts/check.sh`, qui ne les lance pas (règle commune 3 de la feuille de route). `.github/workflows/web.yml` lance les mêmes sur chaque push sur `main` et chaque pull request, sans rien déployer (phase 5).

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
| `PUBLIC_API_URL` | le navigateur (`browserApi`) | L'adresse publique de l'API, écrite dans le bundle au build, dont la politique de CORS permet l'origine du site. Le simulateur (4.6) en est le premier lecteur. |
| `SITE_URL` | `astro.config.ts` | L'adresse du site pour les liens `canonical` et `hreflang` ; `https://ottawavsgatineau.com` par défaut (D9). |

## Ce que contient `web/`

| Chemin | Contient |
|---|---|
| `src/api/schema.ts` | Les types de l'API, générés par `scripts/api-types.ts` : ne jamais l'écrire à la main. |
| `src/api/client.ts` | Le client de l'API, le même au build et dans le navigateur : `get` rend le 200, les erreurs d'un 400 par paramètre (`income`, `child[1]`, `car[0]`) ou les secondes d'attente d'un 429 ; `require` lève sur tout sauf un 200 (le build). Le 400 et le 429 ne sont pas dans le document OpenAPI : le client les type lui-même. |
| `src/api/edition.ts` | L'année du site et l'édition des données, lues une fois par build : les années des citations (`GET /sources`), la plus récente dont l'API sert les foyers types (`GET /comparisons/archetypes`), puis la comparaison du premier (`GET /comparisons`), qui porte l'édition et le jour du calcul. L'API n'a pas d'endpoint de l'édition seule. |
| `src/format/canadian.ts` | Les formats canadiens : montants (« 1 234,56 $ », « 1 235 $ »), écarts signés (« +1 234,56 $ », « −717,18 $ »), nombres, pourcentages (« 5,95 % »), dates (« 27 novembre 2026 », « 1er janvier 2026 ») et heures à Ottawa (« 18 h 42 », « 18 h »). Chaque espace dans un chiffre est insécable, le signe moins est U+2212. |
| `src/i18n/` | `locales.ts` (les langues, le français par défaut, l'anglais pas encore publié, donc `noindex`), `fr.json` et `en.json` (les textes, les mêmes clés, aucun chiffre), `index.ts` (les pages et leur chemin dans chaque langue). |
| `src/layouts/Layout.astro` | La mise en page commune, depuis la maquette (`docs/design/maquette/`) : la mention d'indépendance, la barre et la navigation, le pied de page (l'édition lue dans l'API, « Estimation, pas un avis fiscal », les langues), les liens `canonical` et `hreflang`, un lien d'évitement. |
| `src/styles/` | `tokens.css` et `base.css`, ceux de la maquette tels quels (sauf le nom de la police du texte, servie en police variable « Newsreader Variable ») ; `layout.css`, la partie commune de `page.css`. |
| `src/pages/` | `index.astro` (la racine, qui mène à `/fr/`), `fr/` et `en/`. |
| `scripts/` | `with-api.ts` et `api-types.ts`, lancés par Node 24 sans compilation. |
| `test/` | Les tests (Vitest) : formats, client, édition, traductions, sources sans tiret cadratin, et les pages construites (`built-pages.test.ts` : chaque page dans chaque langue, aucun tiret cadratin, aucune ressource d'un tiers, les polices servies, aucun lien vers une page absente, la mise en page, l'édition, `hreflang`, `noindex` de l'anglais). |

Les polices (Hanken Grotesk, Newsreader, IBM Plex Mono) viennent des paquets `@fontsource`, copiées dans `dist/_astro/` au build : le site ne fait aucune requête à un tiers (spec, section 6).

## Ajouter une page

1. Son chemin dans chaque langue dans `pages` de `src/i18n/index.ts` (les chemins français en français : `/fr/foyers-types/`).
2. Ses textes dans `fr.json` et `en.json`, les mêmes clés, sans chiffre : un chiffre vient de l'API.
3. Sa page dans `src/pages/fr/` et `src/pages/en/`, sur `Layout.astro` ; son lien dans la navigation de `Layout.astro` une fois la page construite (le test refuse un lien vers une page absente).
4. Ses chiffres : `buildApi()` et `client.require(...)` au build, avec les formats de `src/format/canadian.ts`.

L'anglais reste vide de contenu jusqu'après le lancement : sa page reprend la mise en page et dit que la version anglaise vient plus tard ; `published.en` de `src/i18n/locales.ts` passe à `true` quand elle est remplie.
