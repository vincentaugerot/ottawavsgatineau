# Outil de capture des sources

Chaque valeur citée par Ottawa vs Gatineau renvoie à une preuve reproductible de sa source (`docs/architecture.md`, D4) : une capture de la page ou du PDF qui la donne, prise par cet outil et gardée dans `data/captures/<captureId>/`. Les relevés des oracles officiels des cas de référence (D5) passent aussi par lui.

C'est un petit paquet Node : TypeScript exécuté directement par Node 24 (sans étape de build), Playwright pour piloter Chromium sans interface, pdf.js pour lire le texte des PDF.

## Installation

```text
corepack enable
pnpm --dir tools/capture install --frozen-lockfile
```

Playwright est figé à la version `1.58.1`, dont Chromium (révision 1208) est déjà installé sur le VPS des agents dans `~/.cache/ms-playwright`. Sur une autre machine :

```text
pnpm --dir tools/capture exec playwright install chromium
```

## Capturer une source

Depuis la racine du dépôt :

```text
pnpm --dir tools/capture capture --url <URL> --id <captureId> [--selector <css>] [--open-details] [--pdf-page <n>]
```

| Option | Rôle |
|---|---|
| `--url <URL>` | URL absolue, `http` ou `https`, de la page ou du PDF. Avec `--file`, l'URL officielle d'où le PDF a été téléchargé. |
| `--http` | Télécharge la source avec un client HTTP ordinaire, sous le User-Agent honnête de l'outil, au lieu de Chromium sans interface : pour un site qui sert ce client mais refuse le navigateur (voir plus bas). Aucune capture d'écran. |
| `--zip-entry <nom>` | Avec `--http`, le fichier d'une archive ZIP dont le texte est gardé, quand l'archive en a plusieurs. |
| `--csv-where <colonne>=<valeur>` | Avec `--http`, ne garde du CSV que l'en-tête et les lignes dont la colonne vaut la valeur, chacune telle que servie. Se répète : les valeurs d'une même colonne sont des alternatives, toutes les colonnes doivent correspondre. |
| `--file <chemin>` | Un PDF téléchargé à la main depuis `--url`, pour une source qui refuse Chromium sans interface : rien n'est téléchargé (voir plus bas). |
| `--id <captureId>` | `<aaaa-mm-jj>-<éditeur>-<sujet>`, en minuscules, chiffres et tirets, daté du jour du relevé : `2026-11-25-cra-taux-federaux`. |
| `--selector <css>` | Capture d'écran de cette zone seulement, au lieu de la page entière (page HTML seulement). Le texte reste celui de toute la page. |
| `--open-details` | Ouvre chaque élément `<details>` de la page avant la capture d'écran et le texte (page HTML seulement), pour une valeur qu'une section repliée affiche quand le lecteur la déplie (les sections « Tout développer » de canada.ca). |
| `--pdf-page <n>` | Texte de la page `n` du PDF (à partir de 1), au lieu du document entier (PDF seulement). |
| `--timeout <secondes>` | Délai du chargement de la source, 60 par défaut. |
| `--locale <locale>` | Langue du navigateur et de son en-tête `Accept-Language`, `fr-CA` par défaut. |
| `--captures-dir <chemin>` | Dossier des captures, `data/captures` du dépôt par défaut. Un chemin relatif part du dossier où la commande est tapée. |
| `--help` | Affiche l'aide. |

L'outil ouvre l'URL dans Chromium sans interface (`--no-sandbox` en root, comme les agents sur le VPS), attend l'événement `load` puis, au plus 5 secondes, que le réseau se calme, et écrit dans `data/captures/<captureId>/` :

- `screenshot.png` : la page entière (fenêtre de 1280 pixels de large), ou la zone du sélecteur ;
- `text.txt` : le texte visible de la page (`innerText`), en UTF-8, fins de ligne Unix. Les espaces insécables (U+00A0, U+202F) de la typographie française sont gardés tels que la page les sert : une citation doit les reprendre, ou les comparer après normalisation ;
- `meta.json` : la description du relevé.

Pour un PDF (type de contenu `application/pdf`, ou téléchargement déclenché par la navigation), aucune capture d'écran : `meta.json` garde l'empreinte SHA-256 du fichier tel que téléchargé, et `text.txt` le texte de la page `--pdf-page`, ou de toutes les pages séparées par un saut de page (`\f`). Le PDF lui-même n'est pas gardé.

### `meta.json`

```json
{
  "id": "2026-11-24-cra-taux-federaux",
  "acquisition": "headless-chromium",
  "requestedUrl": "https://www.canada.ca/fr/...",
  "finalUrl": "https://www.canada.ca/fr/...",
  "capturedAt": "2026-11-24T10:40:23.719Z",
  "httpStatus": 200,
  "title": "Taux d’imposition et tranches de revenu pour l’année en cours (2026) - ...",
  "contentType": "text/html;charset=utf-8",
  "kind": "html",
  "selector": null,
  "openDetails": false,
  "pdfPage": null,
  "pdfPageCount": null,
  "fileSha256": null,
  "textSha256": "e8e62d76...",
  "files": { "screenshot": "screenshot.png", "text": "text.txt" },
  "downloadedFile": null,
  "locale": "fr-CA",
  "tool": { "name": "@ottawavsgatineau/capture", "version": "0.3.0", "browser": "chromium 145.0.7632.6" }
}
```

- `acquisition` : `headless-chromium` quand l'outil a lui-même téléchargé la source dans Chromium, `http` quand il l'a téléchargée avec un client HTTP ordinaire (`--http`, depuis la version 0.9.0), `manual-download` pour un PDF téléchargé à la main (`--file`). Les captures de la version 0.1.0 n'ont pas ce champ : toutes ont été téléchargées par l'outil.

- `capturedAt` : instant de la réponse, en UTC (ISO 8601).
- `finalUrl` : l'URL après les redirections.
- `openDetails` : `true` quand les sections repliées de la page ont été ouvertes (`--open-details`). Absent des captures des versions antérieures à 0.5.0, qui ne les ouvraient jamais.
- `kind` : `html`, `pdf` ou `csv` (avec `--http` seulement). Pour un PDF, `pdfPage` (`null` pour tout le document), `pdfPageCount` et `fileSha256` sont remplis, et `files.screenshot` vaut `null`.
- `textSha256` : empreinte des octets exacts de `text.txt`.

### Un client HTTP honnête : `--http`

Certains sites arrêtent Chromium sans interface par une vérification de sécurité qui doit s'exécuter dans un navigateur, mais servent leurs pages et leurs fichiers à un client HTTP ordinaire : Statistique Canada répond 403 à Chromium, et sert à `--http` ses pages, ses PDF et l'archive CSV officielle de chaque tableau. Quand Chromium reçoit un 403, l'outil le dit et propose `--http` ; il ne bascule jamais seul.

```text
pnpm --dir tools/capture capture --http --url <URL> --id <captureId> [--pdf-page <n>] [--zip-entry <nom>] [--csv-where <colonne>=<valeur> ...]
```

L'outil envoie le User-Agent `ottawavsgatineau-capture/<version> (+https://github.com/vincentaugerot/ottawavsgatineau)`, qui dit qui télécharge et où lire pourquoi, jamais celui d'un navigateur, suit les redirections, et lit la réponse selon ce qu'elle est :

- une page HTML : son texte est celui du HTML tel que servi, rendu hors ligne dans Chromium, sans ses scripts ni aucune requête, comme `innerText` le donne ; aucune capture d'écran, et `tool.browser` nomme le Chromium qui a lu le texte ;
- un PDF (son type de contenu, ou ses premiers octets `%PDF-`) : comme dans Chromium, `--pdf-page` compris ;
- un CSV (`text/csv`), ou une archive ZIP (ses premiers octets) dont `--zip-entry` choisit le fichier, sauf si elle n'en a qu'un : son texte, en UTF-8, sans marque d'ordre des octets, fins de ligne Unix. Avec `--csv-where`, seulement l'en-tête et les lignes qui correspondent à toutes les conditions, chacune écrite telle que le fichier l'écrit, de sorte qu'une citation reprend la ligne entière. Le séparateur est celui de l'en-tête (le point-virgule des tableaux en français de Statistique Canada, sinon la virgule).

`meta.json` a `acquisition` à `http`, `fileSha256` l'empreinte du corps de la réponse tel que servi (page, PDF, CSV ou archive), `files.screenshot` à `null`, et `request` : `userAgent`, le User-Agent envoyé, `zipEntry`, le fichier lu dans l'archive (`null` hors archive), `csvWhere`, les conditions groupées par colonne (`[{ "column": "GÉO", "values": ["Canada"] }]`, `null` sans filtre), et `csvRows`, le nombre de lignes gardées. Quiconque retélécharge la source vérifie son empreinte et refait l'extraction.

Pour un tableau de Statistique Canada, l'archive officielle en français est `https://www150.statcan.gc.ca/n1/tbl/csv/<8 chiffres du tableau>-fra.zip`, son fichier de données `<8 chiffres>.csv`, à côté de ses métadonnées `<8 chiffres>_MetaData.csv`, par exemple :

```text
pnpm --dir tools/capture capture --http --url https://www150.statcan.gc.ca/n1/tbl/csv/11100223-fra.zip --zip-entry 11100223.csv \
  --csv-where "PÉRIODE DE RÉFÉRENCE=2023" --csv-where GÉO=Canada --id 2026-11-26-statcan-edm-quintiles-2023
```

Un site qui refuse aussi ce client (Revenu Québec, LégisQuébec et la RAMQ répondent 403 à `--http`) ne se force pas : une autre source officielle qui accepte l'outil, sinon le téléchargement à la main ci-dessous. `--selector`, `--open-details`, `--file` et `--flow` sont refusés avec `--http`, et `--zip-entry` et `--csv-where` sans lui.

### Un PDF téléchargé à la main

Certains sites refusent Chromium sans interface : Revenu Québec répond HTTP 403 à l'outil, depuis le VPS comme depuis le Mac du mainteneur, alors que le même PDF s'ouvre dans un navigateur ordinaire. L'outil ne cherche pas à passer ce blocage. Le mainteneur télécharge le PDF dans son navigateur, puis l'outil l'enregistre :

```text
pnpm --dir tools/capture capture --url <URL officielle du PDF> --file <PDF téléchargé> --id <captureId> [--pdf-page <n>]
```

L'outil vérifie que le fichier est un PDF, n'ouvre aucune URL et écrit `text.txt` et `meta.json` comme pour un PDF téléchargé par lui, avec `acquisition` à `manual-download`. `finalUrl`, `httpStatus`, `contentType`, `locale` et `tool.browser` valent `null`, puisque rien n'a été téléchargé, et `downloadedFile` donne le nom du fichier et sa dernière modification en UTC, en général l'instant du téléchargement. `fileSha256` permet à quiconque retélécharge le PDF depuis `requestedUrl` de vérifier que c'est le même fichier. `--selector`, `--open-details`, `--timeout` et `--locale` sont refusés avec `--file`.

## Relever un oracle : `--flow`

Un oracle des cas de référence (`docs/architecture.md`, D5) est un calculateur en ligne : il faut remplir son formulaire avant de capturer son résultat. Un parcours scripté de `tools/capture/flows/<nom>.ts` le fait pour un cas de `data/reference-cases/` :

```text
pnpm --dir tools/capture capture --flow <nom> --case data/reference-cases/<année>/<cas>.json [--adult <n>] --id <captureId> [--url <URL>]
```

**L'année du relevé est celle du cas** (depuis la version 0.10.0, tâche 5.1) : chaque parcours saisit l'année du cas (`year`), ou l'année de base qui en découle pour le calculateur de prestations de l'ARC, et lit d'abord les années que le calculateur propose. Un calculateur qui ne propose pas encore l'année du cas fait échouer le relevé (`year-not-offered`), en nommant les années qu'il propose, plutôt que de relever une autre année : le relevé se prend le jour où le calculateur la propose. Le 2026-11-28, les quatre calculateurs proposaient 2026 et refusaient 2027 ainsi : le CDRP les années 2026, 2025, 2024 et 2023, TaxTips.ca 2025 et 2026, le calculateur de prestations les années de base 2025 et 2024, et celui de Finances Québec « 2025 et 2026 » (ses deux colonnes). Les jours de garde d'une place non subventionnée sont les jours de semaine de l'année du cas (261 en 2026 et en 2027, 260 en 2028).

Le parcours lit le foyer du cas (son loyer `annualRent` compris, depuis la version 0.7.0, et ses enfants avec leur âge et leur garde, depuis la version 0.8.0) et, pour celui qui en a besoin, les montants de ses lignes (le revenu net de `federal.net-income`, depuis la version 0.7.0), ouvre l'URL officielle de son calculateur (`--url` en donne une autre, ce que font les tests), le remplit, et enregistre chaque page de résultat. La capture est celle d'une page HTML : `screenshot.png` est la dernière page de résultat, `text.txt` le texte de toutes les pages enregistrées, séparées par un saut de page (`\f`), chaque champ du formulaire écrit à sa place avec sa valeur (un calculateur affiche ses résultats dans des champs en lecture seule, que `innerText` omet), et `capturedAt` l'instant de la dernière. L'outil écrit en plus `amounts.json`, les montants lus sur les pages :

```json
{
  "flow": "cra-pdoc",
  "case": "data/reference-cases/2026/ottawa-single-55000.json",
  "inputs": { "year": "2026", "province": "ONTARIO", "periods": "10", "salaryPerPeriod": "5500.00", "claimCode": "CLAIM_CODE_1" },
  "amounts": [{ "key": "federal-tax", "label": "Retenue d'impôt fédéral, somme des 10 paies", "amount": 4632.1 }]
}
```

Chaque montant est en dollars, avec le signe que le calculateur affiche (le calculateur du Québec écrit les impôts en négatif), et `null` quand il n'en affiche aucun (un tiret). `meta.json` nomme le fichier dans `files.amounts` et le relevé dans `flow` : `name`, `case` (le fichier du cas, relatif à la racine du dépôt), `adult` (l'adulte d'un couple que `--adult` a choisi, absent quand le parcours saisit tout le foyer ; depuis la version 0.6.0), `inputs` (les valeurs saisies) et `pages` (le nombre de pages enregistrées) ; `flow` est absent d'une capture sans parcours. `amounts.json` reprend `adult` de la même façon. Le délai par défaut d'un parcours est de 300 secondes en tout, 30 au plus par action. `--selector`, `--open-details`, `--pdf-page` et `--file` sont refusés avec `--flow`, et un cas que le parcours ne couvre pas est refusé avant d'ouvrir une page.

Un couple (tâche 2.7) se saisit selon le calculateur : le CDRP calcule la paie d'un seul employé, et `--adult 1` ou `--adult 2` choisit l'adulte du couple dont il saisit le salaire, un relevé par adulte qui a un revenu d'emploi (un adulte sans revenu d'emploi, ou un couple sans `--adult`, est refusé) ; les calculateurs du ministère des Finances, de TaxTips.ca et des prestations de l'ARC calculent le couple entier en un relevé, et refusent `--adult`, comme tous les parcours pour une personne seule.

| Parcours | Calculateur | Cas couverts | Ce qu'il fait |
|---|---|---|---|
| `cra-pdoc` | Calculateur en direct de retenues sur la paie (CDRP) de l'ARC, `https://apps.cra-arc.gc.ca/ebci/rhpd/beta/entry` | personne seule de moins de 65 ans sans enfant, Ottawa et Gatineau, navetteurs compris : la province d'emploi est celle du lieu de travail (`workplace`), pas du côté ; pour un couple de moins de 65 ans sans enfant, l'adulte de `--adult`, avec le code de demande 1 (sans montant pour conjoint) | Rejoue l'année en dix paies (le CDRP n'a pas de période annuelle, et son mode de vérification des cotisations ne couvre que 2025), datées du 15 mars au 15 décembre, avec le code de demande 1 et les cumuls annuels des paies précédentes ; additionne les dix retenues d'impôt et lit les cotisations totales de la dixième paie, après avoir vérifié qu'elles sont la somme des dix paies. Il n'y a ni RQAP ni impôt du Québec dans le CDRP. |
| `cra-cfbc` | Calculateur de prestations pour enfants et familles de l'ARC, ouvert depuis sa page de canada.ca, `https://www.canada.ca/fr/agence-revenu/services/prestations-enfants-familles/calculateur-prestations-enfants-familles.html` (l'application refuse d'être ouverte directement) ; depuis la version 0.7.0 | personne seule, parent seul ou couple de moins de 65 ans, avec ses enfants depuis la version 0.8.0, Ottawa, les cas inverses du navetteur compris, saisis comme le foyer d'Ottawa des mêmes revenus (le calculateur ne demande pas le lieu de travail), avec le loyer du foyer (`annualRent`, refusé s'il manque) ou, pour un propriétaire (`housing` à `owner`, tâche 5.19), l'impôt foncier de la ligne `benefits.ontario-energy-property.occupancy-cost` (refusé s'il manque), et la ligne `federal.net-income` de chaque adulte (refusée si elle manque ou a des cents, que le calculateur n'accepte pas) | Choisit l'année de base, l'année du cas moins 1 (pour 2026, l'année de base 2025 et les versements de juillet 2026 à juin 2027), puis saisit, étape par étape, un résident du Canada en Ontario, célibataire ou marié, né le 1er janvier de l'année moins 40 (le conjoint aussi), sans supplément pour personnes handicapées, le nombre d'enfants et, pour chacun, sur une étape à lui, sa date de naissance (le 1er janvier de l'année du cas moins son âge au 31 décembre), sans handicap ni garde partagée, le revenu net et le revenu de travail (le revenu d'emploi) de chaque adulte, le loyer et aucun impôt foncier, ou, pour un propriétaire, aucun loyer et l'impôt foncier arrondi au dollar (le calculateur n'accepte pas de cents), hors du Nord de l'Ontario et d'une résidence étudiante. Lit le total et chaque rangée du sommaire des prestations : `groceries-quarterly`, `child-benefit-monthly` et `ontario-child-benefit-monthly` (l'Allocation canadienne pour enfants et la Prestation ontarienne pour enfants, depuis la version 0.8.0), `trillium-monthly`, `energy-property-monthly`, `sales-tax-monthly` tels qu'affichés, avec à côté la somme des versements de la période (`groceries`, quatre trimestres ; `child-benefit`, `ontario-child-benefit`, `trillium`, `energy-property` et `sales-tax`, douze mois), et `workers-advance`, `workers-advance-total` (l'avance de l'Allocation canadienne pour les travailleurs). Une rangée que le calculateur n'affiche pas vaut `null` (tout est nul au-dessus des seuils : il n'affiche alors que le total, 0) ; une rangée qu'il ne connaît pas fait échouer le relevé, plutôt que d'oublier une prestation. |
| `finances-quebec-revenu-disponible` | Calcul de votre revenu disponible du ministère des Finances du Québec, qui compare deux années (« 2025 et 2026 » le 2026-11-28) | personne seule de moins de 65 ans sans enfant vivant seule, parent seul (depuis la version 0.8.0) ou couple de moins de 65 ans, avec ses enfants (au plus cinq), Gatineau, l'une des deux années du titre du calculateur, les navetteurs compris, saisis comme le foyer de Gatineau des mêmes revenus (le calculateur ne demande pas le lieu de travail) | Saisit la situation (« Personne vivant seule », « Famille monoparentale » ou « Couple »), le revenu de travail de chaque adulte (l'adulte 1, puis l'adulte 2 dans la colonne du conjoint), un âge de 40 ans et, pour un couple ou un parent seul, le nombre d'enfants (« Aucun enfant » pour un couple sans enfant), puis, pour chaque enfant, son âge au 31 décembre, ses frais de garde de l'année et le type de sa place (« Subventionné » ou « Non subventionné »). Les frais d'une place non subventionnée sont son tarif journalier (`dailyRate`) multiplié par ses jours de l'année (les jours de semaine de l'année du cas, 261 en 2026, ramenés aux jours par semaine sur cinq) ; ceux des places subventionnées, le reste de la ligne `childcare.fees` du cas, partagé selon leurs jours (refusé si la ligne manque). Le calculateur prend des dollars entiers, au plus 15 000 $ par enfant : le parcours saisit les frais arrondis au dollar, et 15 000 $ au-delà. Ouvre le détail des régimes du Québec et fédéral et des cotisations, attend un revenu disponible qui ne change plus, et lit chaque montant de la colonne de l'année du cas (les champs `_old` pour la première année du titre, `_new` pour la seconde), arrondi au dollar, celui du foyer pour un couple. |
| `taxtips-ontario` | Canadian Income Tax Calculator de TaxTips.ca | personne seule, parent seul ou couple de moins de 65 ans, avec ses enfants depuis la version 0.8.0, Ottawa, les cas inverses du navetteur compris, saisis comme le foyer d'Ottawa des mêmes revenus (le calculateur ne demande pas le lieu de travail) | Saisit la province, l'année, l'année de naissance (l'année moins 40), aucune Allocation canadienne pour les travailleurs et le revenu d'emploi (case 14 du T4), puis lit les lignes fédérales et de l'Ontario, arrondies au dollar. Pour un couple, répond « N » à « Are you single? », saisit l'adulte 2 comme conjoint (même année de naissance, aucune Allocation canadienne pour les travailleurs, son revenu d'emploi dans la colonne 8), et lit en plus les montants pour conjoint et les montants transférés du conjoint (lignes 30300 et 32600) de chacun, puis les mêmes lignes du conjoint, colonnes 10 et 12, sous des clés préfixées par `spouse-`. Pour une famille (depuis la version 0.8.0), répond « Y » aux personnes à charge et, dans l'onglet « Dependants », donne le nombre d'enfants par groupe d'âge du calculateur (6 ans ou moins, 7 à 16 ans, 17 ans, au 31 décembre) ; un parent seul y demande son premier enfant comme personne à charge admissible (« equivalent to spouse »), de son âge, sans revenu net. Saisit la déduction pour frais de garde de la ligne 21400 de l'adulte qui la demande (la ligne `federal.childcare-expense-deduction` du cas, refusée si elle a des cents), que le calculateur ne vérifie pas, et lit en plus, pour chaque adulte, cette déduction (`childcare-deduction`) et le crédit remboursable de l'Ontario pour l'accès aux services de garde d'enfants qu'il en calcule (`ontario-care-credit`), et pour un parent seul, les montants pour personne à charge admissible de la rangée du montant pour conjoint (`federal-eligible-dependant-amount`, `ontario-eligible-dependant-amount`). |

Les relevés de la tâche 1.11 ont été pris ainsi le 2026-11-24, depuis le VPS, sur les dix cas `single` de 2026, ceux de la tâche 2.3 le 2026-11-25 sur les dix cas `commuter`, et ceux de la tâche 2.7 le 2026-11-25 sur les huit couples, avec la version 0.6.0, sauf deux relevés pris avec la version 0.6.1 : celui du Québec de `gatineau-couple-125000-12000`, repris parce que le parcours du Québec attend désormais un revenu disponible autre que 0, que le calculateur écrit un instant dans chaque champ quand on choisit le nombre d'enfants d'un couple, avant de calculer (la version 0.6.0 l'avait relevé ainsi, tout à 0, sans erreur), et celui du CDRP de l'adulte 2 de `gatineau-commuter-couple-85000-55000`, dont la première tentative avait échoué sur un délai dépassé du site de l'ARC, le parcours `cra-pdoc` étant le même dans les deux versions (`data/reference-cases/README.md` décrit leur comparaison avec les cas) : les tests ne remplacent pas un relevé réel, puisque leurs pages ne font que reproduire la forme des calculateurs. Ceux du parcours `cra-cfbc` (tâche 2.12) ont été pris le 2026-11-25 sur les quatorze cas d'Ottawa (dix personnes seules et cas inverses, quatre couples) avec la version 0.7.0. Ceux des familles (tâche 2.13), des trois parcours `finances-quebec-revenu-disponible`, `taxtips-ontario` et `cra-cfbc`, l'ont été le 2026-11-25 sur les huit cas de familles avec la version 0.8.0. Ceux des propriétaires (tâche 5.19), des quatre parcours, l'ont été le 2026-11-30 sur les six cas avec la version 0.10.0, dont le parcours `cra-cfbc` saisit l'impôt foncier d'un propriétaire.

## Comparer un relevé refait : `compare`

Pour contre-vérifier un cas de référence, le mainteneur refait chaque relevé d'oracle avec le même parcours, sous sa propre capture (`docs/sources/contre-verification.md`, « Contre-vérifier un cas de référence »), puis compare ses montants à ceux du cas :

```text
pnpm --dir tools/capture compare --case data/reference-cases/2026/<cas>.json --capture <captureId> [--captures-dir <chemin>]
```

L'outil lit le `meta.json` de la capture, vérifie qu'elle a été prise par un parcours sur ce cas et qu'elle n'est pas celle de l'agent, puis, pour chaque relevé du cas pris par ce parcours, relit chaque montant comparé dans son `amounts.json`, comme le cas le lit (la somme des montants de `from`, chacun sans son signe, un tiret valant zéro). Il écrit une ligne par montant : le montant refait, celui que l'agent a lu, celui du cas (`expected`) et l'écart au cas, précédés d'un verdict, `ok` (à un dollar ou moins du cas), `EXPLAINED` (à plus d'un dollar, mais l'oracle redonne à un dollar près ce que l'agent a lu et le cas explique l'écart, explication écrite en dessous), `GAP` (tout autre écart de plus d'un dollar) ou `MISSING` (un montant absent de la capture), puis le décompte. Il ne lit ni n'écrit rien d'autre.

| Code | Cas |
|---|---|
| 0 | Chaque montant est `ok` ou `EXPLAINED`. |
| 1 | Un `GAP` ou un `MISSING`. |
| 2 | Argument invalide : option manquante ou inconnue, cas illisible, capture absente, prise sans parcours, sur un autre cas ou par un parcours que le cas n'a pas, ou capture de l'agent. |

## Comparer les chemins de deux années : `year-paths`

Une année nouvelle des données reprend les chemins JSON de l'année d'avant, sauf une règle qui change (`docs/sources/mise-a-jour-annuelle.md`). Depuis la version 0.10.0 (tâche 5.1), l'outil liste, fichier par fichier, les chemins des valeurs citées d'une année que l'autre n'a pas, et l'inverse :

```text
pnpm --dir tools/capture year-paths --year <année> [--previous <année>] [--file <juridiction>/<sujet> ...] [--data-dir <chemin>]
```

`--previous` vaut par défaut l'année d'avant ; `--file` (répétable) ne compare que les fichiers d'une tâche de données, `federal/payroll` ou `beyond-money`. Un chemin est celui d'une valeur citée tel que `GET /sources` l'écrit (`$.brackets[1].rate`), sans entrer dans sa citation ni compter l'en-tête (`year`, `jurisdiction`, `subject`) ; pour `data/beyond-money/<année>.json`, chaque point par son identifiant (`$.points[school-language]`) et chacun de ses côtés (`$.points[school-language].ottawa`), ses textes et ses citations changeant chaque année. L'outil écrit, sous chaque fichier qui diffère, `+ <chemin>  only in <année>` et `- <chemin>  only in <année>`, une ligne pour un fichier qu'une seule année a, puis le décompte. Les valeurs ne comptent pas : seule la forme se compare. La tâche de données explique chaque ligne dans son « Résultat ».

| Code | Cas |
|---|---|
| 0 | Les mêmes chemins dans les deux années. |
| 1 | Un chemin ou un fichier qu'une seule année a. |
| 2 | Argument invalide : `--year` manquant, année qui n'a pas quatre chiffres, deux fois la même année, année sans données, `--file` qu'aucune des deux années n'a, fichier qui n'est pas du JSON. |

## Une capture est immuable

Un identifiant qui existe déjà dans `data/captures/` est refusé, sans rien écrire. Une capture se prépare dans un dossier temporaire caché du dossier des captures, puis prend sa place d'un coup : un relevé qui échoue n'écrit rien. Une capture commitée ne se modifie, ne se remplace ni ne se supprime jamais : une page qui change se capture de nouveau sous un nouvel identifiant, et la citation pointe vers lui.

## Erreurs

Le message dit ce qui a échoué, précédé de sa nature entre parenthèses, et rien n'est écrit.

| Code | Cas |
|---|---|
| 0 | Capture écrite. |
| 1 | `already-exists` (identifiant pris), `unreachable` (URL injoignable : nom inconnu, connexion refusée), `http-error` (statut 4xx ou 5xx ; un 403 à Chromium propose `--http`), `timeout` (chargement trop long), `selector-not-found` (aucun élément visible ne correspond au sélecteur, après 5 secondes d'attente), `pdf-page-out-of-range`, `navigation-failed` (dont un parcours qui ne trouve pas un champ, une page ou un montant attendu, ou que le calculateur refuse), `year-not-offered` (le calculateur d'un parcours ne propose pas l'année du cas, depuis la version 0.10.0), `browser-failed` (Chromium ne démarre pas). |
| 2 | Argument invalide : option inconnue ou manquante, identifiant mal formé ou date impossible, URL relative, sélecteur invalide, `--selector` ou `--open-details` sur un PDF, `--pdf-page` sur une page HTML, `--file` illisible ou qui n'est pas un PDF, `--selector`, `--open-details`, `--timeout` ou `--locale` avec `--file`, `--flow` sans `--case` ou l'inverse, parcours inconnu, cas illisible ou que le parcours ne couvre pas, `--selector`, `--open-details`, `--pdf-page` ou `--file` avec `--flow`, `--adult` sans `--flow`, qui n'est pas un entier positif, ou qui ne convient pas au cas ou au parcours ; avec `--http`, `--selector`, `--open-details`, `--file` ou `--flow`, `--zip-entry` ou `--csv-where` sans `--http`, `--zip-entry` absent de l'archive ou manquant pour une archive de plusieurs fichiers, `--csv-where` mal formé, qui nomme une colonne absente ou qu'aucune ligne ne satisfait, `--csv-where` ou `--pdf-page` sur une page, `--zip-entry` hors d'une archive. |

## Limites

- Le texte caché de la page n'est pas dans `text.txt`, par exemple le contenu d'un `<details>` fermé (les taux provinciaux de la page des taux de l'ARC), sauf avec `--open-details`, qui ouvre chaque `<details>` comme le lecteur déplie chaque section. Un autre texte caché (un onglet, un élément `display:none`) reste absent : capturer la page où la valeur s'affiche, ou le PDF du même document.
- Une page qui exige une action (cookie, formulaire) n'est pas couverte, sauf un calculateur qui a son parcours dans `flows/` (ci-dessus) : l'outil ne fait sinon que charger l'URL.
- Un parcours suit la page de son calculateur telle qu'elle est le jour de son écriture : une refonte du calculateur le casse, et le relevé échoue (`navigation-failed`, `timeout`) sans rien écrire. Il se corrige alors dans `flows/`, avec sa page de test.

## Tests

```text
pnpm --dir tools/capture test
```

Vérifie les types (`tsc --noEmit`), puis lance `node --test` sans Internet : un serveur local sert une page HTML, un PDF de deux pages généré par les tests, une redirection, un 404, un 500 et une URL qui ne répond jamais, et, pour `--http`, une page qui refuse Chromium et sert un autre client, un CSV de Statistique Canada et son archive ZIP construite par les tests. Le serveur sert aussi, pour chaque parcours, une page qui reproduit la forme de son calculateur (ses champs, ses boutons, ses étapes, ses formats de montant) avec des formules simples : les tests vérifient que le parcours remplit et lit la page, pas les montants du vrai calculateur. Les tests passent par la ligne de commande, comme un agent : page entière, zone d'un sélecteur, redirection, PDF entier et une de ses pages, PDF téléchargé à la main (`--file`), client HTTP (`--http` : page, PDF sans type de contenu, CSV entier, archive filtrée, et chaque refus), chaque parcours sur un cas réel, puis sur un cas d'une autre année (une copie d'un cas de 2026 dans un dossier temporaire, son année changée), que la page de test propose ou non (`?years=`), identifiant déjà pris, et chaque erreur, qui ne doit rien écrire. Ceux de `compare` relisent une copie d'une capture réelle sous un autre identifiant, telle quelle puis changée, et chacun de ses refus ; ceux de `year-paths`, deux années d'un dossier temporaire, de même forme puis changées, une copie des données de 2026 du dépôt comme une autre année, et chacun de ses refus. `bash scripts/check.sh` ne lance pas ces tests : les lancer après toute modification de l'outil.
