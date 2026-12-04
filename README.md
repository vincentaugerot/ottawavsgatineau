# Ottawa vs Gatineau

**Ce qu'il reste à un foyer chaque année, d'un côté ou de l'autre de la rivière, poste par poste, chaque chiffre avec sa source.**

[ottawavsgatineau.com](https://ottawavsgatineau.com) · [Méthode et sources](https://ottawavsgatineau.com/fr/methode/) · [API](https://api.ottawavsgatineau.com/openapi/v1.json)

Un foyer qui s'installe dans la région d'Ottawa et de Gatineau choisit d'abord une province : l'Ontario d'un côté, le Québec de l'autre. Presque tout change d'un pont à l'autre. Ottawa vs Gatineau compare les deux côtés pour un foyer donné (un ou deux adultes, leurs revenus et leur lieu de travail, les enfants et leur garde, le logement, locataire ou propriétaire, les autos et le transport en commun) :

- l'impôt fédéral et provincial, les cotisations (RPC ou RRQ, AE, RQAP) ;
- la garde des enfants et ses crédits ;
- les allocations et les crédits remboursables ;
- le loyer par quartier, ou l'impôt foncier d'un propriétaire, l'électricité et le chauffage ;
- les taxes de vente sur un panier estimé ;
- l'auto et le transport en commun ;
- le cas du navetteur, qui vit d'un côté et travaille de l'autre, avec l'effet sur sa trésorerie ;
- et ce qui change au-delà de l'argent (la langue de l'école, le délai de carence de l'assurance maladie, l'encadrement des loyers...).

Le site est en français ; l'anglais viendra après le lancement. Les données couvrent l'année 2026.

> Site indépendant, sans lien avec les gouvernements du Canada, de l'Ontario ou du Québec, ni les villes d'Ottawa et de Gatineau. Le résultat est une estimation, pas un avis fiscal.

## Vérifier un chiffre

Aucun chiffre n'est écrit à la main dans le calcul ni sur le site. Chaque valeur est **citée** :

1. **Sur le site**, chaque poste montre ses sources, la citation exacte de chacune, son emplacement dans le document et son niveau de confiance (officiel, estimation, ou « À confirmer » tant qu'il n'est pas contre-vérifié, [expliqué ici](https://ottawavsgatineau.com/fr/methode/#a-confirmer)).
2. **Dans `data/<année>/<juridiction>/<sujet>.json`**, chaque valeur porte sa source, la citation, son emplacement, son niveau d'interprétation (1 : lue telle quelle, 2 : un calcul simple et écrit, 3 : une règle interprétée) et sa vérification. Le registre des sources et leur autorité (A : l'organisme qui fixe la valeur, à D : notre estimation) est `data/sources.json`. Le format : [`data/README.md`](data/README.md).
3. **Dans `data/captures/<capture>/`**, la page ou le document cité tel qu'il était publié le jour de la capture : `screenshot.png`, `text.txt` (où se lit la citation), `meta.json` (adresse, date, empreinte). Ces captures ne sont pas à nous : voir [`data/captures/README.md`](data/captures/README.md).
4. **Les cas de référence** de `docs/reference-cases/<année>/` sont des foyers calculés à la main, ligne par ligne, avant le code, puis comparés aux calculateurs officiels (ARC, Revenu Québec, Finances Québec...) ; leurs fichiers de `data/reference-cases/<année>/` deviennent des tests, au cent près. Le format : [`data/reference-cases/README.md`](data/reference-cases/README.md).
5. **L'API** rend la trace de chaque calcul sous les identifiants de ligne de ces cas. Par exemple, une personne seule à 55 000 $ dans un une-chambre :

   ```text
   curl "https://api.ottawavsgatineau.com/comparisons?year=2026&income=55000&bedrooms=one-bedroom&heatingIncluded=true"
   ```

Une erreur, une source plus récente, une règle mal lue : ouvrez une [issue](https://github.com/vincentaugerot/ottawavsgatineau/issues), avec la source si possible.

## La vitrine de HardSlice

Ce dépôt est aussi la vitrine publique de [HardSlice](https://github.com/vincentaugerot/hardslice), un kit .NET qui impose aux agents de code une architecture en vertical slices autour d'un domaine riche : une règle enfreinte fait échouer `dotnet build` ou `dotnet test`, que le code vienne d'un humain ou d'un agent. Ce projet en éprouve le chemin « calcul » : un barème publié est une valeur, pas un agrégat, et le domaine est fait de value objects et de services purs.

Le projet a été écrit en grande partie par des agents (Claude Code, Codex), tâche après tâche, sous ces règles. L'historique en garde la trace, et ce qui a coincé est noté au fil de l'eau :

- [`AGENTS.md`](AGENTS.md) : la carte du projet et les règles que suit chaque agent ;
- [`docs/rules/`](docs/rules/) : une fiche par règle de HardSlice ;
- [`docs/hardslice-friction.md`](docs/hardslice-friction.md) : le journal des frictions, ce que HardSlice n'a pas bien couvert ;
- [`docs/architecture.md`](docs/architecture.md) : les décisions et leurs options écartées ;
- [`docs/product/spec.md`](docs/product/spec.md) et [`docs/product/roadmap.md`](docs/product/roadmap.md) : la spec et la feuille de route, avec le résultat de chaque tâche.

## Le dépôt

| Chemin | Contenu |
|---|---|
| `src/OttawaVsGatineau.Domain/` | Le domaine : impôts, cotisations, garde, prestations, logement, transport, comparaison. |
| `src/OttawaVsGatineau/` | L'API ASP.NET Core, en modules et slices (`Features/`). |
| `tests/` | Tests unitaires, d'architecture et d'intégration (PostgreSQL par Testcontainers). |
| `data/` | Les données de référence, les captures et les cas de référence. |
| `web/` | Le site, Astro prérendu ; chaque chiffre vient de l'API ([`web/README.md`](web/README.md)). |
| `tools/capture/` | L'outil qui capture une source ([`tools/capture/README.md`](tools/capture/README.md)). |
| `docs/` | Spec, architecture, méthodes, recherches, cas de référence, déploiement. |

## Lancer le projet

Il faut le SDK .NET 10, Docker (pour les tests d'intégration et la base locale) et, pour le site, Node 24 avec corepack.

Vérifier la solution (build, tests unitaires, d'architecture et d'intégration) :

```text
bash scripts/check.sh     # macOS, Linux, Git Bash
pwsh scripts/check.ps1    # Windows
```

Lancer l'API (elle calcule sans base de données ; seule la liste d'attente en demande une) :

```text
dotnet run --project src/OttawaVsGatineau -- --environment Development --urls http://localhost:5080
```

Construire et tester le site, contre l'API du même commit, qu'il démarre lui-même :

```text
corepack enable
pnpm --dir web install --frozen-lockfile
pnpm --dir web build
pnpm --dir web test
```

La base locale, les migrations et les tests de bout en bout : [`AGENTS.md`](AGENTS.md) et [`web/README.md`](web/README.md).

## Licences

- **Le code** : licence MIT, [`LICENSE`](LICENSE).
- **Nos données, la documentation de `docs/` et les textes du site** : CC BY 4.0, [`LICENSE-DATA`](LICENSE-DATA).
- **Les captures de `data/captures/`** ne sont couvertes par aucune de ces licences : elles restent sous les conditions de leurs éditeurs, et sont retirées à leur demande ([`data/captures/README.md`](data/captures/README.md)).
