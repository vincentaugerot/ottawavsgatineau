# Données de référence

Les barèmes, taux, seuils et tarifs dont le calcul a besoin, un fichier JSON par année, juridiction et sujet, et le registre des sources qu'ils citent (`docs/architecture.md`, D1, D3 et D4). Le projet web les embarque et `ReferenceCatalog` (module `Sources`) les lit et les valide au démarrage : l'API ne démarre pas sur des données invalides, et le calcul ne lit jamais la base.

## Arborescence

```text
data/
  README.md                          ce fichier
  sources.json                       registre des sources, embarqué
  <année>/<juridiction>/<sujet>.json  valeurs citées, embarquées (data/2026/federal/income-tax.json)
  captures/<captureId>/              preuve de chaque citation (tools/capture), jamais embarquée
  reference-cases/<année>/           cas de référence (D5), jamais embarqués ; format dans reference-cases/README.md
  beyond-money/<année>.json          points « au-delà de l'argent », embarqués à part du catalogue ; format plus bas
```

Le catalogue (`ReferenceCatalog`) lit `data/**/*.json` sauf `data/captures/`, `data/reference-cases/` et `data/beyond-money/`, que le projet web embarque chacun sous son chemin dans le dépôt (`data/sources.json`). Le projet embarque aussi `data/beyond-money/<année>.json`, sous un nom logique à lui, `beyond-money/<année>.json`, hors du préfixe `data/` que lit le catalogue (plus bas). Tout autre fichier JSON de `data/` doit suivre le chemin `data/<année>/<juridiction>/<sujet>.json` :

- `<année>` : l'année d'imposition, quatre chiffres (`2026`) ;
- `<juridiction>` : `federal`, `ontario`, `quebec`, `ottawa` ou `gatineau` ;
- `<sujet>` : des mots en minuscules et chiffres séparés par un tiret (`income-tax`, `payroll`, `transit`).

Une année nouvelle suit la procédure de la mise à jour annuelle, [`docs/sources/mise-a-jour-annuelle.md`](../docs/sources/mise-a-jour-annuelle.md) (tâche 5.1) : pour chaque fichier, ses sources, qui les publie et quand, ce qui change en cours d'année, l'ordre du travail et ce que chaque tâche vérifie, avec le calendrier de l'année suivante. Elle reprend les chemins JSON de l'année d'avant, sauf une règle qui change : `pnpm --dir tools/capture year-paths --year <année>` liste ceux d'une année absents de l'autre, et l'inverse, que la tâche de données explique dans son « Résultat ».

## Registre des sources : `data/sources.json`

Un objet qui n'a qu'un champ, `sources`, la liste des documents cités. Chaque source a exactement ces champs, tous obligatoires, et aucun autre :

| Champ | Contenu |
|---|---|
| `id` | identifiant unique, des mots en minuscules et chiffres séparés par un tiret (`cra-taux-imposition-2026`) ; une citation le nomme |
| `publisher` | l'organisme qui publie le document |
| `title` | le titre du document, tel qu'il le donne |
| `url` | l'adresse du document, absolue et en `https` |
| `authority` | `A`, `B`, `C` ou `D` (D3) : `A` l'organisme qui fixe la valeur, `B` un organisme public qui mesure sans fixer, `C` une source privée reconnue, `D` notre estimation |
| `authorityJustification` | la phrase qui justifie l'autorité |
| `language` | la langue du document, code ISO 639-1 en minuscules (`fr`, `en`) |

L'autorité est fixée une fois par source : une valeur d'une autre autorité cite une autre source.

## Fichier de données : `data/<année>/<juridiction>/<sujet>.json`

Un objet qui commence par trois champs d'en-tête, qui répètent le chemin du fichier : `year` (un nombre, `2026`), `jurisdiction` (`"federal"`) et `subject` (`"income-tax"`). Tous ses autres champs sont des valeurs nommées, au moins une :

- un **nom** est en camelCase, des lettres et chiffres qui commencent par une minuscule (`basicPersonalAmount`) ;
- une **valeur citée** est un objet qui a exactement deux champs : `value`, un nombre, et `citation`, sa citation ;
- un **groupe** est un objet de valeurs nommées (`"credits": { "basicPersonalAmount": { ... } }`) ;
- une **liste** est une liste de valeurs citées ou de groupes, par exemple une tranche d'imposition, groupe de valeurs citées.

Chaque feuille est une valeur citée, jamais un nombre nu, un texte, un booléen ou `null`. Une valeur qui n'existe pas s'omet : une tranche sans plafond s'écrit sans plafond, jamais avec un nombre arbitraire ni `null`. Un groupe ou une liste vide est refusé.

Chaque valeur se lit par son chemin JSON : `$.brackets[1].rate` (le taux de la deuxième tranche), `$.credits.basicPersonalAmount.maximum`.

La forme des valeurs d'un sujet (leurs noms, leurs groupes, leurs listes) est fixée par la tâche qui écrit le fichier, et lue par le module qui le traduit en value objects dans son contrat public. Conventions communes :

- un montant s'écrit en dollars, avec ses cents s'il en a (`58523`, `1234.56`) ;
- un taux s'écrit en fraction (`0.205` pour 20,5 %) ;
- une tranche d'imposition est un groupe `{ "upTo": ..., "rate": ... }` dont le plancher est le plafond de la tranche précédente (0 pour la première) ; la dernière n'a pas de `upTo` ;
- une date de l'année, comme une échéance, est un groupe de deux valeurs citées, `{ "month": ..., "day": ... }` (le mois de 1 à 12), l'année étant celle du fichier ou celle que le sujet dit (`balanceDueDate` du solde, payable l'année suivante) ;
- une liste qui va avec les tranches d'un autre fichier, comme les constantes des formules de retenue (`withholding`), a un élément par tranche, dans le même ordre ;
- un taux qui baisse par paliers à l'intérieur d'une tranche est un groupe `{ "upTo": ..., "rate": ..., "reductionPerStep": ..., "stepSize": ... }` : `rate` vaut au plancher de la tranche, et baisse de `reductionPerStep` pour chaque palier de `stepSize` dollars, ou partie de palier, au-dessus du plancher (le crédit de l'Ontario pour frais de garde, `ontario/childcare` `$.childcareTaxCredit.rates`) ; une tranche à taux fixe n'a que `upTo` et `rate` ;
- une fraction qui n'a pas d'écriture décimale exacte, comme les deux tiers, est un groupe de deux valeurs citées, `{ "numerator": ..., "denominator": ... }` (`federal/childcare` `$.childcareExpenseDeduction.earnedIncomeLimit`) ;
- des montants qui changent en cours de période, comme ceux d'une prestation versée de juillet à juin et indexée au 1er janvier, sont une liste `periods` d'un groupe par **période d'effet** (D6) : chaque groupe a `effectiveFrom` et `effectiveUntil`, son premier et son dernier mois, deux groupes `{ "year": ..., "month": ... }` de valeurs citées (le mois de 1 à 12), puis les montants de la période. Une borne peut aussi nommer son jour, `{ "year": ..., "month": ..., "day": ... }`, pour un changement qui prend effet en cours de mois (la TVQ détaxée le 15 juillet 2026, [`docs/methods/panier.md`](../docs/methods/panier.md)) : sans jour, une période commence le premier jour de son premier mois et finit le dernier jour de son dernier mois ; seul un sujet dont le module lit le jour l'écrit. Les périodes sont dans l'ordre, chacune commence le jour qui suit la fin de la précédente (le mois qui suit, sans jour), et le calcul répartit chaque montant au mois sur la partie de sa période qui tombe dans la période de versement (`quebec/benefits` `$.familyAllowance.periods`). Une valeur qui ne change pas pendant la période, comme un taux, reste hors de la liste. Un test (`ReferenceDataTests`) vérifie cette forme dans tous les fichiers ; le module qui traduit le fichier vérifie que ses périodes couvrent ce que le calcul demande.

## Loyers et quartiers : `data/<année>/<ville>/rent.json`

Le loyer moyen mensuel de l'Enquête sur les logements locatifs de la SCHL (décision du mainteneur du 2026-11-26, [`docs/research/loyers.md`](../docs/research/loyers.md)), pour l'année N celui de l'enquête d'octobre N−1, en dollars par mois tels que la SCHL les publie (le calcul les multiplie par 12). Un fichier par ville, `ottawa` et `gatineau` :

- `cityAverage` : le loyer de la ville entière, lu dans la ligne de sa subdivision de recensement (`Ottawa (CV)`, `Gatineau (V)`) du tableau « par subdivision de recensement » ;
- `neighbourhoods.<clé>` : le loyer de chaque quartier du portail de la SCHL qui est dans la ville et publie au moins un loyer, lu dans sa ligne du tableau « par quartier » ;
- sous chacun, un loyer par nombre de chambres, dans l'ordre des colonnes de la SCHL : `studio`, `oneBedroom`, `twoBedrooms`, `threeBedroomsOrMore` (3 chambres et plus). Rien d'autre.

Une cellule supprimée par la SCHL (`**`, coefficient de variation au-delà de 10 %) s'omet, comme toute valeur qui n'existe pas : jamais estimée. Une cellule de cote « d » (passable) s'écrit comme les autres, et sa justification le dit.

**La citation d'un loyer** copie la ligne de son tableau depuis le nom de la ligne jusqu'à la colonne du loyer, chaque cellule avec sa cote, une cellule supprimée écrite `**` : `"Alta Vista 1 292 a 1 605 b"` pour `$.neighbourhoods.altaVista.oneBedroom`, `"Barrhaven/Nepean (zones rurales) ** ** ** 1 997 a"` pour un loyer de 3 chambres et plus. La dernière cellule est le loyer et sa cote de fiabilité. Ainsi une ligne qui commence comme une autre (« Centre-ville » et « Centre-ville Ouest/Fisher Park ») reste reconnue. Chaque loyer est un prix courant : sa citation porte `validUntil`, le 31 décembre de l'année qu'il sert.

**Le nom d'un quartier.** Le format refuse un texte, donc :

- la **clé** du quartier dans `data/` dérive du nom de sa ligne à la SCHL : sa partie avant la première barre oblique, sans parenthèses ni accents, ses mots en camelCase (`Alta Vista` donne `altaVista`, `Côte-de-Sable` `coteDeSable`, `Orléans (Es)t/Ottawa (zones rurales Est)` `orleansEst`, `Lac-des-Fées/Mont-Bleu/Hautes-Plaines` `lacDesFees`) ;
- le **nom de la SCHL** est celui de la ligne que cite chaque loyer du quartier, au début de sa `quote` ;
- le **code** dans l'API et l'URL du site est la clé en kebab-case (`alta-vista`), et le **nom affiché** vit dans le contrat public du module `Housing`, avec le test qui vérifie que chaque clé a son nom et chaque nom sa clé, de chaque côté (tâche 3.6). Une clé est unique dans sa ville : `centreVille` existe des deux côtés.

Un test (`ReferenceDataTests`, par `RentTables`) vérifie chaque fichier `rent` : la forme ci-dessus, `validUntil` sur chaque loyer, la citation qui s'arrête à la colonne du loyer et dont la dernière cellule est la valeur, les loyers d'une même ligne cités sur la même ligne, la même source et la même capture, la clé de chaque quartier dérivée du nom de sa ligne, et la moyenne de la ville présente. Si la SCHL renomme un quartier, la clé change avec lui : la tâche qui écrit l'année le dit, pour les URL du site.

## Électricité, gaz naturel, consommation et taxes de vente

Écrits par la tâche 3.3 de la feuille de route, selon la décision du mainteneur du 2026-11-26 ([`docs/research/electricite-chauffage.md`](../docs/research/electricite-chauffage.md)). Chaque prix par unité s'écrit en dollars par kWh ou par m³ (`0.07065` pour 7,065 ¢/kWh). Un tarif porte ses périodes d'effet (`periods`), qui peuvent déborder l'année du fichier (novembre à avril, avril à mars), et pas de `validUntil` : il ne vieillit pas dans sa période.

- `ottawa/electricity` : `periods` (le seuil mensuel du palier 1 en kWh, `tierOneThreshold`, les prix `tierOnePrice` et `tierTwoPrice` de la grille tarifaire réglementée par palier, et `ontarioElectricityRebateRate`), `delivery` et `regulatory` (les frais du barème d'Hydro Ottawa, mensuels quand leur nom commence par `monthly`, par kWh sinon), `totalLossFactor` ;
- `gatineau/electricity` : `firstBlockDailyKwh` (la tranche du tarif D, en kWh par jour) et `periods` (`dailyAccessFee` par jour, `firstBlockPrice`, `remainingPrice`) ;
- `ottawa/natural-gas` : `periods` (`monthlyCustomerCharge`, `deliveryBlocks`, des tranches `{ "upTo": ..., "price": ... }` en m³ par mois dont la dernière n'a pas de `upTo`, `transportationCharge`, `commodityCharge`, `costAdjustment`) et `heatingValueMegajoulesPerCubicMetre` ;
- `<ville>/energy-use` : `apartmentAverage`, la consommation d'un appartement de la province en GJ par an, par utilisation finale (`spaceHeating`, `waterHeating`, `appliances`, `lighting`, `spaceCooling`) ;
- `federal/sales-tax` (`gstRate`), `ontario/sales-tax` (`hstRate`) et `quebec/sales-tax` (`qstRate`), que la tâche 3.7 complète des règles de son panier (ci-dessous).

## Les propriétaires

Écrits par la tâche 5.18, selon la décision du mainteneur du 2026-11-30 ([`docs/research/proprietaires.md`](../docs/research/proprietaires.md)) : ce qu'un foyer propriétaire paie chaque année pour sa maison (le poste « Impôt foncier et services municipaux »), l'énergie d'une maison, et ce que l'achat coûte une fois, montré à part. Les taux par 1 000 $ ou par 100 $ d'évaluation s'écrivent en fraction (`0.005224` pour 5,224 $ par 1 000 $), les montants en dollars, la consommation d'eau en mètres cubes par mois et en litres par personne et par jour.

- `ottawa/property-tax` : `assessmentIndex`, les deux indices de l'estimation de la valeur imposable ([`docs/methods/valeur-imposable-ottawa.md`](../docs/methods/valeur-imposable-ottawa.md)), `valuationDate`, celui du mois de la date d'évaluation de la SEFM, et `comparison`, celui du dernier mois publié, avec son `validUntil` ; `municipalRate`, le taux municipal de la zone urbaine (à défaut des taux du règlement, que `ottawa.ca` refuse à l'outil, le taux implicite de la maison urbaine moyenne du budget) ; `educationRate`, le taux scolaire résidentiel de l'Ontario ; `solidWasteCharge`, les frais annuels des déchets d'une maison, sur le compte d'impôt ;
- `ottawa/water` : `periods`, les tarifs de la facture d'eau par période d'effet (ils changent le 1er avril) : `dailyWaterCharge` et `dailyWastewaterCharge`, les frais fixes au jour d'un compteur de 15 mm, `annualFireCharge` et `annualStormwaterCharge`, les redevances annuelles des incendies et des eaux pluviales d'une maison raccordée, comptées au prorata des jours, et `waterBlocks` et `wastewaterBlocks`, les prix du mètre cube par tranche `{ "upTo": ..., "price": ... }` de la consommation d'un mois, dont la dernière n'a pas de `upTo` ; `residentialDailyUsePerPerson`, l'estimation de la consommation ([`docs/methods/eau-ottawa.md`](../docs/methods/eau-ottawa.md)) ;
- `gatineau/property-tax` : `comparativeFactor`, le facteur comparatif du rôle de l'année (la valeur au rôle est le prix divisé par lui) ; `schoolComparativeFactor`, celui de la première année du rôle, qui donne la valeur uniformisée de la taxe scolaire ; `baseRate`, le taux de base de la taxe foncière générale, pour toute maison ; `transitRate` et `debtRate`, les taxes foncières spéciales de la STO et de la dette ; `residualMaterialsCharge`, la compensation annuelle des matières résiduelles d'un logement ;
- `quebec/school-tax` : `exemption`, la part de la valeur uniformisée que la taxe n'impose pas, et `periods`, le taux `rate` de chaque année scolaire, du 1er juillet au 30 juin ;
- `ontario/land-transfer-tax` : `brackets`, les tranches des droits de cession d'une maison (un bien-fonds d'une ou deux habitations unifamiliales) ; `firstTimeBuyerRefundMaximum`, le remboursement maximal d'un premier logement ;
- `gatineau/transfer-duties` : `brackets`, les tranches des droits de mutation de la Ville en vigueur à la fin de l'année (en 2026, depuis le 25 février : un achat est supposé fait après) ;
- `quebec/home-buyers` : `firstHomeAmount`, le montant du crédit non remboursable pour l'achat d'une première habitation (le crédit est ce montant au taux de la première tranche de `quebec/income-tax`), et `propertyAccessCredit`, le crédit remboursable pour l'accès à la propriété (`fullRefundUpTo`, la part du droit de mutation rendue entière, `partialRefundAmount` et `partialRefundRate`, la part suivante et son taux, `reductionThreshold` et `reductionRate`, la réduction sur la base d'imposition au-delà du seuil) ;
- `federal/income-tax` `$.homeBuyersAmount` : le montant du crédit fédéral pour l'achat d'une habitation, au taux de `nonRefundableCreditRate` ;
- `<ville>/energy-use` `$.houseAverage` : la consommation d'une maison unifamiliale de la province en GJ par an, par utilisation finale, les mêmes noms que `apartmentAverage`.

Un taux ou un tarif de l'année ne porte pas de `validUntil`, un tarif à périodes d'effet non plus ; l'indice de `comparison`, un prix courant qui vieillit chaque mois, en porte un. Le module qui traduit ces fichiers, `Housing` (`HousingReference`, tâche 5.20), vérifie les règles de son sujet.

## Le panier et ses taxes de vente

Écrits par la tâche 3.7, selon la méthode de [`docs/methods/panier.md`](../docs/methods/panier.md) (décision du mainteneur du 2026-11-26), qui dit comment le calcul les lit.

- `federal/household-spending`, le panier de l'Enquête sur les dépenses des ménages de 2023 au Canada (Statistique Canada, autorité B), en dollars par an : `consumerPriceIndex`, une liste de groupes `{ "year": ..., "index": ... }` (l'IPC d'ensemble, moyenne annuelle) d'années qui se suivent, lue par sa place (tâche 3.9) : la première est l'année de l'enquête, celle des dollars du panier publié et du revenu de référence ; la deuxième, celle des dollars de `incomeDeciles` ; la dernière, celle des dollars du panier calculé, l'année qui précède le fichier ; l'année de chaque groupe ne fait que nommer son indice et ne compte pas dans la confiance ; `incomeDeciles`, dix groupes `{ "meanIncome": ... }` du premier au dixième décile (le revenu total moyen de l'Enquête canadienne sur le revenu, en dollars constants de 2024) ; `quintiles`, cinq groupes du premier au cinquième quintile, chacun avec la dépense moyenne par ménage de chaque catégorie du panier (une cellule supprimée par Statistique Canada, `F`, s'omet, jamais estimée) ; `householdTypes` (`coupleWithChildren`, `loneParent`) avec les catégories des enfants (`childrensClothing`, `toys`) ; `storeFood`, le `total` des aliments achetés au magasin et chaque catégorie d'aliments taxable. La citation d'une valeur copie sa ligne entière du CSV de Statistique Canada, telle que la capture la garde (`tools/capture --http --csv-where`).
- `federal/sales-tax` `$.taxableStoreFood` : la part taxable (1, toute la catégorie) de chaque catégorie d'aliments de `storeFood` qui est taxable ; les autres aliments sont détaxés des deux côtés.
- `ontario/sales-tax` `$.pointOfSaleRebates` : le taux remis au point de vente sur une catégorie du panier, la partie provinciale de la TVH (`books`, `childrensClothing`).
- `quebec/sales-tax` `$.basketRates` : le taux de la TVQ d'une catégorie du panier qui s'écarte de `qstRate`, une valeur citée (`books`) ou des périodes d'effet bornées au jour (`otherPaperArticles`, détaxé le 15 juillet 2026).

Une catégorie du panier sans règle propre a le taux général de son côté.

## L'auto et son carburant

Écrits par la tâche 3.11, selon la décision du mainteneur du 2026-11-26 ([`docs/research/auto.md`](../docs/research/auto.md)), en dollars par auto, par titulaire ou par litre :

- `ontario/vehicle` : `plateRenewal`, le droit annuel de la plaque d'une voiture de tourisme ; `driversLicence`, le droit de renouvellement du permis (`fee`) et sa durée en années (`validityYears`), dont le calcul compte la part d'une année ; `insurancePremium`, la prime estimée d'une auto (ci-dessous) ;
- `quebec/vehicle` : `registration`, le coût total de l'immatriculation d'un véhicule de promenade dans une municipalité desservie par le transport en commun, contribution d'assurance de la SAAQ comprise ; `driversLicence`, le coût annuel d'un permis de classe 5 sans point d'inaptitude ; `registrationReduction`, la réduction de l'immatriculation, des périodes d'effet (`periods`, `amount`) bornées aux mois des renouvellements qu'elle touche, que le calcul compte au mois sur l'année du fichier ; `insurancePremium`, la prime estimée d'une auto ;
- `gatineau/vehicle` : `registrationTax`, la taxe de la Ville sur l'immatriculation d'un véhicule de promenade ;
- `<ville>/fuel` : `gasolinePricePerLitre`, le prix moyen de l'essence ordinaire, taxes comprises, en dollars par litre ;
- `federal/vehicle` : `fuelConsumptionLitresPer100Kilometres`, la consommation moyenne sur route d'une voiture à essence, la même des deux côtés.

La prime, le prix de l'essence et tout prix courant portent `validUntil` ; un droit fixé pour l'année n'en porte pas.

## Le transport en commun

Écrit par la tâche 3.12 ([`docs/research/transport-en-commun.md`](../docs/research/transport-en-commun.md), qui donne la règle proposée du poste). Un fichier par réseau, `ottawa/transit` (OC Transpo, tarifs du budget adopté de la Ville d'Ottawa) et `gatineau/transit` (STO), en dollars :

- `periods` : les tarifs par période d'effet, une seule en 2026 (janvier à décembre), sans `validUntil`, comme un tarif d'électricité : `adultMonthlyPass`, le laissez-passer mensuel au tarif adulte régulier (à Ottawa, aussi le maximum d'un mois de passages payés par carte) ; `adultSingleFare`, un passage adulte payé par carte (Ottawa) ou par le porte-monnaie électronique (Gatineau) ; à Ottawa, `preTeenSingleFare`, le passage d'un préadolescent ; à Gatineau, `studentMonthlyPass` et `studentSingleFare`, les tarifs d'un étudiant à temps complet ;
- les âges, hors des périodes : `childFreeUpToAge`, l'âge le plus élevé du passage gratuit d'un enfant (à Gatineau, accompagné d'une personne qui paie) ; à Ottawa, `preTeenUpToAge`, la fin du tarif des préadolescents, le tarif adulte valant au-delà ; à Gatineau, `studentUpToAge`, la fin du tarif étudiant.

Ce qui vaut entre les deux réseaux (un abonnement accepté sur les deux, un passage payé au réseau où il commence) est une règle, sans valeur : elle est citée dans la recherche. Les valeurs des enfants ne servent au calcul que si le transport des enfants est compté (la spec ne compte que celui des adultes).

## Au-delà de l'argent : `data/beyond-money/<année>.json`

Écrit par la tâche 3.15 ([`docs/research/au-dela-de-l-argent.md`](../docs/research/au-dela-de-l-argent.md)) : ce qui change d'un côté de la rivière à l'autre sans être un montant du calcul (la langue de l'école, le délai de carence de l'assurance maladie, l'encadrement des loyers...), pour la page « Au-delà de l'argent » du site (spec, section 5). Ce n'est pas une donnée du calcul : le fichier est du texte, que le format des fichiers du catalogue refuse. Il est donc hors du catalogue et de l'édition. Depuis la tâche 4.4, l'API le sert : le projet web l'embarque sous un nom logique à lui (`beyond-money/<année>.json`, jamais sous `data/`, le préfixe que lit le catalogue), `BeyondMoneyCatalog` (contrat de `Sources`) le lit et le valide au démarrage, une donnée invalide arrêtant le démarrage avec son fichier et son chemin JSON, et `GET /sources/beyond-money?year=` sert chaque point avec le niveau de chaque citation, calculé par le domaine (`Citation.ConfidenceOn`, D3) au jour d'Ottawa. Le site ne lit jamais le fichier lui-même.

Un fichier par année, `data/beyond-money/<année>.json`, un objet de deux champs, `year` (l'année du nom du fichier, un nombre) et `points`, la liste des points, au moins un. Chaque point a exactement ces champs :

| Champ | Contenu |
|---|---|
| `id` | identifiant unique dans le fichier, des mots en minuscules et chiffres séparés par un tiret (`school-language`) ; le site peut en faire l'ancre ou l'URL du point |
| `title` | le titre du point, en français |
| `recordedOn` | la date du relevé du point, `aaaa-mm-jj` |
| `ottawa` et `gatineau`, ou `bothSides` | la règle de chaque côté, ou une règle qui vaut des deux côtés (les ponts), seule |
| `newcomer` | ce que la règle change pour un foyer qui arrive, en français |

Chaque côté (`ottawa`, `gatineau`, `bothSides`) a exactement deux champs : `rule`, la règle écrite par nous en une ou deux phrases, et `citations`, la liste de ses citations, au moins une. Une citation a les champs d'une [citation](#citation) des fichiers de données, mêmes règles : sa source au registre, sa `quote` dans le `text.txt` de sa capture, son interprétation (1 pour une règle lue telle quelle, 3 pour une règle qu'on en déduit, avec sa justification), sa vérification (un agent n'écrit que `captured`), et `validUntil` pour un chiffre qui vieillit. Aucun texte n'a de tiret cadratin. Les textes `rule` et `newcomer` ne disent que ce que leurs citations prouvent ; un point qu'aucune source capturée ne prouve n'entre pas, et la recherche dit pourquoi.

Au démarrage, `BeyondMoneyCatalog` vérifie chaque fichier : son nom et son année, chaque champ connu et présent, l'identifiant unique, un côté de chaque côté ou `bothSides` seul, chaque point, chaque règle et chaque citation construits par le domaine (`BeyondMoneyPoint`, `BeyondMoneyRule`, `Citation`, `Interpretation`, `Verification`), la source de chaque citation au registre du catalogue, aucun tiret cadratin. Les captures n'étant pas embarquées, un test (`BeyondMoneyTests`, par `BeyondMoney`) relit les fichiers du dépôt par les mêmes règles, puis vérifie que la capture de chaque citation est intacte et que sa citation est dans son texte ; il vérifie aussi que le catalogue ne lit aucun de ces fichiers.

## Estimations

Une valeur qu'aucune source ne donne pour le foyer, et que la comparaison estime, cite une source d'autorité D, « notre estimation » (D3) :

- la source D a pour adresse sa méthode dans le dépôt, `https://github.com/vincentaugerot/ottawavsgatineau/blob/main/docs/methods/<méthode>.md`, un fichier qui existe ; son éditeur est `Ottawa vs Gatineau` ;
- une méthode a une source D par valeur estimée qui ne lit pas la même capture (une par côté pour l'assurance, `estimation-assurance-auto-ottawa` et `estimation-assurance-auto-gatineau`) ; une estimation que les deux côtés lisent à l'identique a une seule source D, même quand ses valeurs lisent plusieurs captures, chacune la sienne (`estimation-panier`, le panier de `federal/household-spending.json`, sur cinq tableaux de Statistique Canada) ;
- la citation d'une valeur estimée nomme la capture de la valeur publiée que la méthode retient et copie le texte qui la donne, comme toute citation : une citation n'a qu'une capture ;
- son interprétation est de niveau 3, et sa justification dit la règle de la méthode.

Un test (`ReferenceDataTests`, par `Estimates`) vérifie chaque source D : son adresse, sa méthode qui existe, et le niveau 3 de chaque citation qui la nomme. Une estimation qui lirait plusieurs captures pour une seule valeur n'a pas encore de forme : la tâche qui en a besoin l'écrit ici.

## Citation

Chaque valeur citée porte sa citation (D3), avec exactement ces champs :

| Champ | Contenu |
|---|---|
| `source` | l'`id` d'une source du registre |
| `quote` | le texte exact de la source qui donne la valeur, copié du `text.txt` de sa capture (voir [Citations et captures](#citations-et-captures)) |
| `location` | l'emplacement précis de la citation dans la source (tableau, ligne, page) |
| `capture` | l'identifiant de la capture, `<aaaa-mm-jj>-<éditeur>-<sujet>`, un dossier de `data/captures/` |
| `recordedOn` | la date du relevé, `aaaa-mm-jj` (en général celle de la capture) |
| `interpretation` | `{ "level": 1, "justification": "..." }` : 1 lue telle quelle, 2 dérivée par un calcul simple et écrit, 3 règle interprétée d'un texte ; la justification en une phrase |
| `verification` | `{ "status": "captured", "by": "agent", "on": "aaaa-mm-jj" }` : statut `captured`, `counter-checked`, `reviewed` ou `disputed` ; `by` `agent` ou `maintainer` ; la date ; `note`, facultatif, une phrase de la seconde lecture, obligatoire pour `disputed` (ce qui n'a pas été retrouvé dans la source) et pour tout statut autre que `captured` posé par un agent, qui s'y nomme |
| `validUntil` | facultatif : le dernier jour où vaut un prix courant (loyer affiché, essence), `aaaa-mm-jj` ; absent pour une valeur d'une année d'imposition, qui ne vieillit pas |

La tâche de la file qui relève une valeur n'écrit que `"status": "captured", "by": "agent"`. `counter-checked`, `reviewed` et `disputed` sont posés par une seconde lecture : le mainteneur (`maintainer`), ou un agent autre que celui qui a relevé la valeur (`agent`), qui se nomme dans la `note` (D3, complément du 2026-12-09). Elle suit la procédure de [`docs/sources/contre-verification.md`](../docs/sources/contre-verification.md), et `GET /sources` liste ce qui l'attend. Le niveau affiché (Officiel, Estimation, À confirmer) n'est jamais écrit : le domaine le calcule (`Citation.ConfidenceOn`).

## Exemple complet

Le registre, abrégé à sa première source, celle de la page des taux fédéraux capturée par la tâche 1.2 (un test vérifie que chaque source de l'exemple est dans `data/sources.json`, mot pour mot et à la même place) :

<!-- example: data/sources.json -->
```json
{
  "sources": [
    {
      "id": "cra-taux-imposition-2026",
      "publisher": "Agence du revenu du Canada",
      "title": "Taux d’imposition et tranches de revenu pour l’année en cours (2026)",
      "url": "https://www.canada.ca/fr/agence-revenu/services/impot/particuliers/taux-imposition-tranches-revenu/annee-en-cours.html",
      "authority": "A",
      "authorityJustification": "Page de l’Agence du revenu du Canada, qui administre l’impôt fédéral sur le revenu et publie les taux et les tranches fédéraux de l’année ; la page précise que le taux est établi par le gouvernement du Canada.",
      "language": "fr"
    }
  ]
}
```

Un fichier de données abrégé à deux tranches, la première et la dernière, sans plafond (le barème fédéral complet de 2026 est `data/2026/federal/income-tax.json`, écrit par la tâche 1.6) :

<!-- example: data/2026/federal/income-tax.json -->
```json
{
  "year": 2026,
  "jurisdiction": "federal",
  "subject": "income-tax",
  "brackets": [
    {
      "upTo": {
        "value": 58523,
        "citation": {
          "source": "cra-taux-imposition-2026",
          "quote": "0 $ 58 523 $ 14 %",
          "location": "Tableau « Taux fédéral : 2026 », première ligne, colonne « jusqu’à »",
          "capture": "2026-11-24-cra-taux-federaux",
          "recordedOn": "2026-11-24",
          "interpretation": { "level": 1, "justification": "Plafond de la première tranche lu tel quel dans le tableau." },
          "verification": { "status": "captured", "by": "agent", "on": "2026-11-24" }
        }
      },
      "rate": {
        "value": 0.14,
        "citation": {
          "source": "cra-taux-imposition-2026",
          "quote": "0 $ 58 523 $ 14 %",
          "location": "Tableau « Taux fédéral : 2026 », première ligne, colonne « est imposée à »",
          "capture": "2026-11-24-cra-taux-federaux",
          "recordedOn": "2026-11-24",
          "interpretation": { "level": 1, "justification": "Taux lu tel quel dans le tableau, écrit en fraction." },
          "verification": { "status": "captured", "by": "agent", "on": "2026-11-24" }
        }
      }
    },
    {
      "rate": {
        "value": 0.33,
        "citation": {
          "source": "cra-taux-imposition-2026",
          "quote": "258 482,01 $ illimité 33 %",
          "location": "Tableau « Taux fédéral : 2026 », dernière ligne, colonne « est imposée à »",
          "capture": "2026-11-24-cra-taux-federaux",
          "recordedOn": "2026-11-24",
          "interpretation": { "level": 1, "justification": "Taux de la dernière tranche, sans plafond (« illimité »), lu tel quel dans le tableau." },
          "verification": { "status": "captured", "by": "agent", "on": "2026-11-24" }
        }
      }
    }
  ]
}
```

Un test (`ReferenceDataTests`) charge ces deux exemples avec le catalogue et vérifie leurs citations dans leur capture : ils restent valides.

## Validation au démarrage

`ReferenceCatalog` lit chaque fichier embarqué et refuse :

- un JSON invalide, un fichier hors de l'arborescence, un registre absent ;
- un champ inconnu ou écrit deux fois, à tous les niveaux (registre, source, valeur citée, citation, interprétation, vérification), et un champ obligatoire absent ;
- un en-tête qui ne répète pas le chemin du fichier, un nom qui n'est pas en camelCase, une feuille qui n'est pas une valeur citée, un groupe ou une liste vide ;
- une citation dont la source n'est pas dans le registre, une source déclarée deux fois ;
- une valeur que les value objects du domaine refusent (`Source`, `Citation`, `Interpretation`, `Verification`) : URL qui n'est pas en `https`, identifiant de capture mal formé, statut de seconde lecture posé par un agent sans note qui le nomme, citation contestée sans note, note vide, fin de validité avant le relevé.

Il rassemble toutes les erreurs de tous les fichiers en une fois, chacune avec son fichier et son chemin JSON, et l'application s'arrête au démarrage sur une `ReferenceDataException` qui les liste :

```text
The reference data are invalid (2 errors, format in data/README.md):
  data/2026/federal/income-tax.json: $.brackets[2].rate: citation missing.
  data/2026/federal/income-tax.json: $.brackets[3].rate.citation.source: unknown source 'cra-indexation-2026': declare it in data/sources.json.
```

Une règle d'un value object n'est vérifiée qu'une fois l'objet bien formé : une citation dont un champ manque n'affiche pas, en plus, l'erreur de son identifiant de capture. Les règles propres à un sujet (des tranches qui montent, un taux dans [0, 1]) appartiennent au module qui traduit le fichier, à la tâche qui l'écrit.

## Citations et captures

Un test (`ReferenceDataTests`, dans les tests unitaires) parcourt les vrais fichiers embarqués : chaque citation doit nommer une capture de `data/captures/` dont le `text.txt` correspond encore à l'empreinte `textSha256` de son `meta.json`, et son `quote` doit se trouver dans ce `text.txt`. Le check échoue sinon.

La comparaison est exacte, à une normalisation près : toute suite d'espaces des deux textes (espaces, espaces insécables U+00A0 et U+202F, tabulations entre les cellules d'un tableau, retours à la ligne) compte pour une espace ordinaire. Ainsi `0 $ 58 523 $ 14 %` se trouve dans la ligne `0 $⇥58 523 $⇥14 %` de la capture, avec ses insécables. Rien d'autre n'est normalisé : la casse, les accents, les apostrophes (`’` ou `'`) et les virgules décimales restent ceux de la source (`Citation.IsQuotedIn`).

## Édition

`ReferenceCatalog.Edition` donne les années présentes et l'empreinte SHA-256 des fichiers du catalogue (les points « au-delà de l'argent », embarqués à part, n'y entrent pas) : l'empreinte de la liste que `sha256sum` écrit pour eux, triés par chemin. La même commande la recalcule depuis la racine d'un clone :

```text
find data -name '*.json' -not -path 'data/captures/*' -not -path 'data/reference-cases/*' -not -path 'data/beyond-money/*' | LC_ALL=C sort | xargs sha256sum | sha256sum
```

## Lire les données dans le code

`ReferenceCatalog`, singleton enregistré par `AddSourcesModule` :

- `Years`, `Edition`, `Sources`, `Source(id)`, `Documents`, `Files` ;
- `Document(année, juridiction, sujet)`, ou `FindDocument` qui rend `null` ;
- `Value(année, juridiction, sujet, chemin)`, ou sur un document `Value(chemin)`, `FindValue(chemin)` qui rend `null` pour une valeur omise (le plafond de la dernière tranche), et `Count(chemin)` pour le nombre d'éléments d'une liste (`Count("$.brackets")`).

Un fichier, une valeur ou une liste absents lèvent une `KeyNotFoundException` qui nomme le fichier et le chemin.
