# Cas de référence

Les foyers types dont les valeurs attendues sont écrites à la main, ligne à ligne, avant tout code de calcul (`docs/architecture.md`, D5). Ce sont eux qui disent ce que le code doit trouver : la tâche qui écrit un calcul traduit ses cas en tests d'abord, et ne change jamais une valeur attendue. Un cas qui semble faux arrête la tâche (`sidehub-cli task blocker`).

## Arborescence

```text
data/reference-cases/
  README.md                       ce fichier
  <année>/<cas>.json              valeurs attendues d'un cas (data/reference-cases/2026/ottawa-single-30000.json)
docs/reference-cases/
  <année>/<cas>.md                sa feuille de calcul (docs/reference-cases/2026/ottawa-single-30000.md)
```

Les cas ne sont pas embarqués dans l'API (`data/README.md`) : ils servent aux tests. `<cas>` est l'identifiant du cas, `<côté>-<foyer>-<revenu>` en minuscules, chiffres et tirets : `ottawa-single-30000` pour une personne seule à Ottawa dont le revenu d'emploi brut est de 30 000 $. Il est unique dans son année.

## Fichier de cas : `data/reference-cases/<année>/<cas>.json`

Un objet qui a exactement ces champs. Un champ inconnu ou absent est refusé, sauf ceux que le tableau dit facultatifs.

| Champ | Contenu |
|---|---|
| `id` | l'identifiant du cas, celui du nom du fichier |
| `year` | l'année d'imposition, celle du dossier |
| `side` | le côté calculé : `ottawa` ou `gatineau` |
| `household` | le foyer (ci-dessous) |
| `worksheet` | le chemin de la feuille de calcul dans le dépôt, `docs/reference-cases/<année>/<cas>.md` |
| `forms` | les formulaires officiels que les lignes suivent (ci-dessous) |
| `lines` | les valeurs attendues, une par ligne (ci-dessous) |
| `oracles` | les relevés des oracles (ci-dessous), un au moins |
| `verification` | la vérification du cas, sur la grille des citations (ci-dessous) |

### Foyer : `household`

| Champ | Contenu |
|---|---|
| `description` | le foyer en une phrase, celle de la feuille de calcul |
| `adults` | la liste des adultes, un ou deux : `age` (`under-65` pour moins de 65 ans), `employmentIncome` (revenu d'emploi annuel brut, en dollars) et `workplace` (`ottawa`, `gatineau` ou `remote`) |
| `children` | la liste des enfants, chacun avec son `age` (0 à 17) ; vide pour un foyer sans enfant |
| `livesAlone` | `true` si l'adulte vit seul (le montant pour personne vivant seule du Québec en dépend) |
| `housing` | `tenant` (locataire) |

Les champs du foyer s'ajoutent avec les postes qui en ont besoin (garde, logement, autos), dans ce fichier d'abord.

### Formulaires : `forms`

Chaque formulaire : `id` (un nom court que les lignes reprennent, comme `t1` ou `on428`), `source` (son identifiant dans `data/sources.json`) et `capture` (son identifiant dans `data/captures/`). Tant que le formulaire de l'année n'est pas publié, le cas suit celui de l'année précédente, capturé, et sa feuille le dit.

### Lignes : `lines`

Chaque ligne :

| Champ | Contenu |
|---|---|
| `id` | son identifiant, un de ceux du tableau ci-dessous, une seule fois par cas |
| `amount` | le montant attendu, en dollars, au cent près (deux décimales au plus) |
| `form` | facultatif : l'`id` du formulaire qu'elle suit ; absent pour une somme propre au simulateur (`total.contributions`) |
| `formLine` | la ligne de ce formulaire, en texte (`30800`, `partie 3, ligne 11`) ; présent si et seulement si `form` l'est |
| `data` | les valeurs de `data/` que la ligne utilise, chacune `{ "file": "data/2026/federal/payroll.json", "path": "$.cpp.baseRate" }` (le fichier et le chemin JSON de la valeur citée, comme les écrit `GET /sources`) ; une liste vide pour une ligne qui ne fait que reprendre ou additionner des lignes précédentes |

Chaque cas a la ligne `total.taxes-and-contributions`.

### Relevés d'oracle : `oracles`

Un relevé au moins par cas (tâche 1.11). Un relevé est pris par un parcours scripté de `tools/capture/flows/` (`tools/capture/README.md`) : il remplit le calculateur avec le foyer du cas, capture ses pages de résultat dans `data/captures/<id>/` et y écrit les montants lus, dans `amounts.json`. Chaque relevé :

| Champ | Contenu |
|---|---|
| `source` | le calculateur, dans `data/sources.json` |
| `capture` | la capture que le parcours a prise sur ce cas : son `meta.json` nomme le parcours et le fichier du cas |
| `flow` | le nom du parcours, celui de son fichier dans `tools/capture/flows/` |
| `lines` | les comparaisons, une par montant comparé (ci-dessous) |
| `counterCheck` | facultatif : le relevé refait par le mainteneur pour contre-vérifier le cas (ci-dessous) ; jamais écrit par un agent |

Chaque comparaison :

| Champ | Contenu |
|---|---|
| `label` | le libellé du montant sur la page de résultat, celui de `amounts.json` |
| `amount` | le montant de l'oracle, sans signe : la somme des montants de `from`, chacun sans son signe (le calculateur du Québec affiche les impôts en négatif), un montant absent (un tiret) valant zéro |
| `from` | les clés de `amounts.json` dont il est la somme |
| `add` et `subtract` | les lignes du cas auxquelles il se compare : la somme de `add`, moins celle de `subtract`, facultatif (l'impôt fédéral net de l'abattement du Québec) |
| `expected` | cette somme |
| `gap` | `amount` moins `expected` |
| `explanation` | obligatoire pour un écart de plus d'un dollar, facultatif sinon : la raison de l'écart, un arrondi de l'oracle, une hypothèse différente ou une erreur de la feuille (corrigée avant tout code, la feuille disant pourquoi) |

Un écart d'au plus un dollar est l'arrondi d'un oracle qui arrondit au dollar ou des paies d'un calcul de retenues ; un écart de plus d'un dollar sans explication fait échouer le test des cas. La feuille de calcul reprend chaque relevé dans un tableau d'écarts.

#### Relevé refait : `counterCheck`

Le mainteneur refait chaque relevé sans partir de la capture de l'agent, puis compare ses montants à ceux du cas ([`docs/sources/contre-verification.md`](../../docs/sources/contre-verification.md), « Contre-vérifier un cas de référence »). Il écrit ce relevé dans le relevé de l'agent qu'il refait, à côté de `flow` :

| Champ | Contenu |
|---|---|
| `on` | la date du relevé refait, `aaaa-mm-jj` |
| `capture` | facultatif : la capture du relevé refait, prise par le même parcours sur le même cas, sous un identifiant du jour qui n'est jamais celle de l'agent (`capture` du relevé) ; son `amounts.json` a chaque clé des `from` du relevé |
| `note` | facultative avec `capture`, obligatoire sans : pour un calculateur que le parcours ne rejoue plus, rempli à la main dans un navigateur, ce qui a été saisi et lu |

```json
"counterCheck": { "on": "2026-11-25", "capture": "2026-11-25-cra-cdrp-ottawa-single-85000" }
```

```json
"counterCheck": { "on": "2026-11-25", "note": "Le parcours échoue (page changée). Rempli à la main le 2026-11-25 : Ontario, 2026, 85 000 $ ; lu : impôt fédéral 10 227 $, impôt de l'Ontario 5 324 $, total 21 321 $." }
```

Ses montants ne s'écrivent pas dans le cas : `amount`, `expected` et `gap` restent ceux du relevé de l'agent, et la capture du relevé refait garde les siens. Un cas `counter-checked` ou `reviewed` a un `counterCheck` à chacun de ses relevés. Un cas qui gagne des lignes repasse à `captured` et garde les `counterCheck` de ses anciens relevés ; ses nouveaux relevés n'en ont pas jusqu'à la contre-vérification suivante.

### Vérification : `verification`

La même grille que les citations (`data/README.md`, `docs/architecture.md`, D3) : `status` (`captured`, `counter-checked`, `reviewed`, `disputed`), `by` (`agent` ou `maintainer`), `on` (la date, `aaaa-mm-jj`) et `note` (facultative, obligatoire pour `disputed`). Un agent n'écrit jamais que `captured` par `agent`, ni aucun `counterCheck` ; le mainteneur contre-vérifie les cas avec leurs relevés d'oracle avant le lancement, selon la procédure de [`docs/sources/contre-verification.md`](../../docs/sources/contre-verification.md), et un cas `counter-checked` ou `reviewed` a refait chacun de ses relevés (`counterCheck`). Un cas `disputed` arrête toute tâche qui le lit (`sidehub-cli task blocker`) jusqu'à ce qu'une tâche le corrige, en le disant dans sa feuille, et le remette à `captured`.

## Feuille de calcul : `docs/reference-cases/<année>/<cas>.md`

En français. Elle donne le foyer, les formulaires et leurs captures, la règle d'arrondi de chaque autorité, les hypothèses et les points d'interprétation (une donnée qui manque, une règle d'un formulaire qui ne se lit pas sans interprétation), puis un tableau par partie du calcul, une rangée par ligne du cas :

```text
| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
| `cpp.base` | Cotisation de base au RPC | Annexe 8, partie 3, ligne 11 | 26 500,00 $ × 0,0495 = 1 311,75 $ | `payroll $.cpp.baseRate` | 1 311,75 $ |
```

La rangée commence par l'identifiant de la ligne entre accents graves et finit par son montant au format canadien (`1 311,75 $`), le même que dans le fichier de cas. Chaque ligne du fichier a sa rangée, et chaque rangée sa ligne dans le fichier. La feuille finit par le total « impôts et cotisations » et les relevés d'oracle.

## Règles d'arrondi

Chaque feuille écrit la règle de chaque autorité qu'elle suit. Pour les cas de 2026 :

- **Agence du revenu du Canada** (impôt fédéral, impôt de l'Ontario de l'ON428, RPC, AE) : des montants en dollars et en cents, jamais arrondis au dollar ; un produit ou un quotient de plus de deux décimales s'arrondit au cent, la moitié vers le haut (règle du T4127, page 9, et constantes des formulaires de 2025), sans arrondir la division qui précède ; l'impôt sur le revenu imposable se calcule par colonne, comme la partie A de la T1 et de l'ON428.
- **Revenu Québec** (impôt du Québec de la TP-1, cotisations au RRQ et au RQAP du relevé 1) : des montants en dollars et en cents, jamais arrondis au dollar (la TP-1, ses annexes et ses grilles ont une colonne des cents, et l'annexe U écrit ses maximums au cent) ; le guide de la TP-1 de 2025 n'écrit aucune règle d'arrondi, et les cas appliquent celle de l'ARC : un produit de plus de deux décimales s'arrondit au cent, la moitié vers le haut (une lecture, notée dans chaque feuille) ; l'impôt sur le revenu imposable se calcule par colonne, comme la grille de calcul 401 (constante de la ligne 7, l'impôt exact des tranches inférieures, plus l'excédent multiplié par le taux, arrondi au cent).
- Les pourcentages qu'un formulaire de 2025 dérive des taux de l'année (84,375 % de l'annexe 8 du Québec, 0,156250 de l'annexe U) se dérivent des taux de 2026 de la même façon, et chaque feuille le dit.

D5 demande la précision au cent sur les feuilles, au dollar face à un oracle qui arrondit.

## Identifiants de ligne

Les identifiants sont stables : le code les reprend dans sa trace (`docs/architecture.md`, D5), les tests comparent ligne par ligne. Un identifiant nouveau s'ajoute à ce tableau avant d'entrer dans un cas ; on ne renomme jamais un identifiant qu'un cas utilise. Les deux dernières colonnes donnent la ligne suivie par les cas de 2026 de chaque côté (T1 5006-R et ON428 pour Ottawa, T1 5005-R et TP-1 pour Gatineau), « sans objet » pour une ligne que ce côté n'a pas.

| Identifiant | Libellé | Formulaire (Ottawa) | Formulaire (Gatineau) |
|---|---|---|---|
| `cpp.contributory-earnings` | Gains soumis aux cotisations de base et aux premières cotisations supplémentaires au RPC | annexe 8, partie 3, ligne 7 | sans objet |
| `cpp.second-contributory-earnings` | Gains soumis aux deuxièmes cotisations supplémentaires au RPC | annexe 8, partie 3, ligne 4 | sans objet |
| `cpp.base` | Cotisation de base au RPC | annexe 8, partie 3, ligne 11 | sans objet |
| `cpp.first-enhancement` | Première cotisation supplémentaire au RPC | annexe 8, partie 3, ligne 12 | sans objet |
| `cpp.second-enhancement` | Deuxième cotisation supplémentaire au RPC | annexe 8, partie 3, ligne 22 | sans objet |
| `qpp.contributory-earnings` | Gains soumis aux cotisations de base et aux premières cotisations supplémentaires au RRQ | sans objet | annexe 8 du Québec, partie 2, ligne 7 |
| `qpp.second-contributory-earnings` | Gains soumis aux deuxièmes cotisations supplémentaires au RRQ | sans objet | annexe 8 du Québec, partie 2, ligne 4 |
| `qpp.base` | Cotisation de base au RRQ | sans objet | annexe 8 du Québec, partie 2, ligne 11 |
| `qpp.first-enhancement` | Première cotisation supplémentaire au RRQ | sans objet | annexe 8 du Québec, partie 2, ligne 12 |
| `qpp.second-enhancement` | Deuxième cotisation supplémentaire au RRQ | sans objet | annexe 8 du Québec, partie 2, ligne 22 |
| `ei.insurable-earnings` | Rémunération assurable | T1, ligne 31200 (case 24 du T4) | T1, ligne 31200 (case 24 du T4) |
| `ei.premium` | Cotisation de l'employé à l'assurance-emploi | T1, ligne 31200 (case 18 du T4) | T1, ligne 31200 (case 18 du T4), au taux du Québec |
| `qpip.insurable-earnings` | Gains assurables du RQAP | sans objet | T1, ligne 31205 (case 56 du T4) |
| `qpip.premium` | Cotisation de l'employé au RQAP | sans objet | T1, ligne 31205 (case 55 du T4 ; TP-1, ligne 97) |
| `federal.employment-income` | Revenus d'emploi | T1, ligne 10100 | T1, ligne 10100 |
| `federal.cpp-enhanced-deduction` | Déduction pour les cotisations bonifiées au RPC | T1, ligne 22215 | sans objet |
| `federal.qpp-enhanced-deduction` | Déduction pour les cotisations bonifiées au RRQ | sans objet | annexe 8 du Québec, partie 2b, ligne 47 (puis T1, ligne 22215) |
| `federal.net-income` | Revenu net | T1, ligne 23600 | T1, ligne 23600 |
| `federal.taxable-income` | Revenu imposable | T1, ligne 26000 | T1, ligne 26000 |
| `federal.tax-on-taxable-income` | Impôt fédéral sur le revenu imposable | T1, étape 5, partie A, ligne 76 (puis 40400) | T1, étape 5, partie A, ligne 77 (puis 40400) |
| `federal.basic-personal-amount` | Montant personnel de base | T1, ligne 30000 (feuille de travail fédérale quand il se réduit) | T1, ligne 30000 (feuille de travail fédérale quand il se réduit) |
| `federal.cpp-base-amount` | Cotisations de base au RPC pour les revenus d'emploi | T1, ligne 30800 | sans objet |
| `federal.qpp-base-amount` | Cotisations de base au RRQ pour les revenus d'emploi | sans objet | annexe 8 du Québec, partie 2b, ligne 35 (puis T1, ligne 30800) |
| `federal.ei-premium-amount` | Cotisations à l'assurance-emploi | T1, ligne 31200 | T1, ligne 31200 |
| `federal.qpip-premium-amount` | Cotisations au régime provincial d'assurance parentale (RPAP) | sans objet | T1, ligne 31205 |
| `federal.canada-employment-amount` | Montant canadien pour emploi | T1, ligne 31260 | T1, ligne 31260 |
| `federal.credit-amounts` | Total des montants des crédits non remboursables | T1, ligne 33500 | T1, ligne 33500 |
| `federal.non-refundable-credits` | Crédits d'impôt non remboursables fédéraux | T1, ligne 33800 (puis 35000) | T1, ligne 33800 (puis 35000) |
| `federal.basic-tax` | Impôt fédéral de base | T1, ligne 42900 | T1, ligne 42900 |
| `federal.net-tax` | Impôt fédéral net | T1, ligne 42000 | T1, ligne 42000 |
| `federal.quebec-abatement` | Abattement du Québec remboursable | sans objet | T1, ligne 44000 |
| `ontario.tax-on-taxable-income` | Impôt de l'Ontario sur le revenu imposable | ON428, partie A, ligne 8 | sans objet |
| `ontario.basic-personal-amount` | Montant personnel de base de l'Ontario | ON428, ligne 58040 | sans objet |
| `ontario.cpp-base-amount` | Cotisations de base au RPC | ON428, ligne 58240 | sans objet |
| `ontario.ei-premium-amount` | Cotisations à l'assurance-emploi | ON428, ligne 58300 | sans objet |
| `ontario.credit-amounts` | Total des montants des crédits non remboursables de l'Ontario | ON428, ligne 58800 | sans objet |
| `ontario.non-refundable-credits` | Crédits d'impôt non remboursables de l'Ontario | ON428, ligne 58840 (puis 61500) | sans objet |
| `ontario.basic-tax` | Impôt de l'Ontario après les crédits non remboursables | ON428, partie C, ligne 53 | sans objet |
| `ontario.surtax` | Surtaxe de l'Ontario | ON428, partie C, lignes 66 à 68 | sans objet |
| `ontario.tax-before-reduction` | Impôt de l'Ontario avant la réduction | ON428, partie C, ligne 73 | sans objet |
| `ontario.tax-reduction` | Réduction de l'impôt de l'Ontario | ON428, partie C, ligne 80 | sans objet |
| `ontario.tax-after-reduction` | Impôt de l'Ontario après la réduction | ON428, partie C, ligne 84 | sans objet |
| `ontario.lift.maximum` | Crédit maximal admissible du CIPFR | ON428-A, ligne 5 | sans objet |
| `ontario.lift.adjusted-net-income` | Revenu net rajusté du CIPFR | ON428-A, ligne 13 | sans objet |
| `ontario.lift.reduction` | Réduction du CIPFR selon le revenu | ON428-A, partie A, ligne 19 | sans objet |
| `ontario.lift.credit` | Crédit d'impôt pour les personnes et les familles à faible revenu (CIPFR) | ON428-A, partie A, ligne 20 (puis ON428, ligne 62140) | sans objet |
| `ontario.tax-after-lift` | Impôt de l'Ontario après le CIPFR | ON428, partie C, ligne 88 | sans objet |
| `ontario.health-premium` | Contribution-santé de l'Ontario | ON428, partie C, ligne 89 | sans objet |
| `ontario.tax` | Impôt de l'Ontario | ON428, partie C, ligne 90 (puis T1, ligne 42800) | sans objet |
| `quebec.employment-income` | Revenus d'emploi du Québec | sans objet | TP-1, ligne 101 (case A du relevé 1) |
| `quebec.worker-deduction` | Déduction pour travailleur | sans objet | grille de calcul 201, ligne 9 (puis TP-1, ligne 201) |
| `quebec.qpp-deduction` | Déduction pour cotisation au RRQ | sans objet | annexe U, partie B, ligne 23 (puis TP-1, ligne 248) |
| `quebec.net-income` | Revenu net du Québec | sans objet | TP-1, ligne 275 |
| `quebec.taxable-income` | Revenu imposable du Québec | sans objet | TP-1, ligne 299 |
| `quebec.tax-on-taxable-income` | Impôt du Québec sur le revenu imposable | sans objet | grille de calcul 401, ligne 8 (puis TP-1, ligne 401) |
| `quebec.basic-personal-amount` | Montant personnel de base du Québec | sans objet | TP-1, ligne 350 |
| `quebec.living-alone-reduction` | Réduction du montant pour personne vivant seule selon le revenu familial | sans objet | annexe B, partie B, ligne 31 |
| `quebec.living-alone-amount` | Montant pour personne vivant seule | sans objet | annexe B, partie B, ligne 32 (puis TP-1, ligne 361) |
| `quebec.credit-amounts` | Total des montants des crédits non remboursables du Québec | sans objet | TP-1, ligne 377 |
| `quebec.non-refundable-credits` | Crédits d'impôt non remboursables du Québec | sans objet | TP-1, ligne 377.1 (puis 399) |
| `quebec.tax-after-credits` | Impôt du Québec après les crédits non remboursables | sans objet | TP-1, ligne 413 (puis 430 et 432) |
| `quebec.health-services-fund` | Cotisation au Fonds des services de santé | sans objet | TP-1, ligne 446 |
| `quebec.drug-insurance-premium` | Cotisation au régime d'assurance médicaments du Québec | sans objet | TP-1, ligne 447 |
| `quebec.tax` | Impôt et cotisations du Québec | sans objet | TP-1, ligne 450 |
| `total.contributions` | Cotisations retenues sur le salaire | aucun : somme propre au simulateur | aucun : somme propre au simulateur (RRQ, AE et RQAP) |
| `total.income-tax` | Impôts sur le revenu | T1, ligne 43500 | aucun : T1, ligne 43500 moins ligne 44000, plus TP-1, ligne 450 |
| `total.taxes-and-contributions` | Impôts et cotisations | aucun : somme propre au simulateur | aucun : somme propre au simulateur |

## Vérification par les tests

`ReferenceCasesTests` (`tests/OttawaVsGatineau.Tests/Features/Sources/`) vérifie la forme de chaque cas, sans aucun calcul : le chemin du fichier, l'identifiant et l'année, les champs et leurs valeurs permises, les identifiants de ligne de ce tableau, des montants au cent, la feuille de calcul présente et ses rangées qui reprennent chaque ligne et son montant, chaque formulaire dont la source est au registre et la capture dans `data/captures/`, chaque valeur de `data/` qui existe, la vérification sur la grille des citations, et chaque relevé refait (`counterCheck`) : sa capture, prise par le même parcours sur le même cas et autre que celle de l'agent, ou sa note, et un relevé refait à chaque relevé d'un cas contre-vérifié. Il rassemble tous les écarts, chacun avec son fichier et son champ, et le check échoue tant qu'il en reste un.

Les tests du calcul (`tests/OttawaVsGatineau.Tests/Features/Taxation/`) lisent les lignes des cas et les comparent au cent, jamais aux oracles. `OttawaOntarioIncomeTaxCasesTests` compare en plus chaque relevé d'oracle des cas d'Ottawa au calcul, à un dollar près ; un écart expliqué (`explanation`) s'y compare au montant que l'oracle calcule selon son explication (sans le CIPFR pour le CDRP, le CIPFR utilisé pour TaxTips.ca), et un écart de plus d'un dollar qu'il ne sait pas expliquer le fait échouer.
