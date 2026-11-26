# Cas de référence 2026 : couple à Ottawa, 85 000 $ et 0 $

Feuille de calcul du cas `ottawa-couple-85000-0`, écrite à la main avant le code (`docs/architecture.md`, D5). Ses valeurs attendues sont dans [`data/reference-cases/2026/ottawa-couple-85000-0.json`](../../../data/reference-cases/2026/ottawa-couple-85000-0.json), statut `captured` (relevées par un agent, à contre-vérifier par le mainteneur). Le format des cas, les lignes d'un couple et les identifiants de ligne sont dans [`data/reference-cases/README.md`](../../../data/reference-cases/README.md).

## Foyer

Couple d'Ottawa, mariés ou conjoints de fait qui vivent ensemble toute l'année (ni l'un ni l'autre ne vit seul), deux adultes de moins de 65 ans, sans enfant, locataires ; adulte 1 : un revenu d'emploi de 85 000,00 $ d'un employeur de l'Ontario, lieu de travail à Ottawa toute l'année ; adulte 2 : aucun revenu d'emploi ni aucun autre revenu, sans employeur ni lieu de travail ; aucune autre déduction ni aucun autre crédit. Côté Ottawa : l'impôt fédéral et l'impôt de l'Ontario de chaque adulte, sur sa propre déclaration, et ses cotisations au RPC et à l'AE. Les allocations et les crédits remboursables (Allocation canadienne pour les travailleurs, crédit pour la TPS/TVH, crédits de l'Ontario pour l'énergie et les impôts fonciers) sont un autre poste du simulateur et ne sont pas dans ce cas.

## Formulaires et données

Les formulaires de 2026 ne sont pas encore publiés : chaque ligne suit le formulaire de 2025, le plus récent, avec les valeurs de 2026 de `data/`, comme les cas d'une personne seule. Les annexes du couple (annexes 5 et 2 de la T1, annexe ON(S2)) ont été capturées le 2026-11-25 (tâche 2.6). Les numéros de ligne à cinq chiffres sont ceux de la T1 ; une ligne sans ce numéro est celle de la numérotation interne du formulaire.

| Formulaire | Source (`data/sources.json`) | Capture |
|---|---|---|
| Déclaration de revenus et de prestations T1 2025, Ontario (5006-R) | `cra-t1-ontario-2025` | `2026-11-24-cra-t1-ontario-2025` |
| Annexe 8 de 2025, Cotisations et paiement en trop au Régime de pensions du Canada (5000-S8) | `cra-t1-annexe-8-2025` | `2026-11-24-cra-t1-annexe-8-2025` |
| Feuille de travail fédérale de 2025 (5000-D1) | `cra-t1-feuille-travail-federale-2025` | `2026-11-24-cra-t1-feuille-travail-federale-2025` |
| Formulaire ON428 de 2025, Impôt de l'Ontario (5006-C) | `cra-on428-2025` | `2026-11-24-cra-on428-2025` |
| Annexe ON428-A de 2025, Crédit d'impôt pour les personnes et les familles à faible revenu (5006-A) | `cra-on428-a-2025` | `2026-11-24-cra-on428-a-2025` |
| Annexe 5 de 2025, Montants pour époux ou conjoint de fait et les personnes à charge (5000-S5) | `cra-t1-annexe-5-2025` | `2026-11-25-cra-t1-annexe-5-2025` |
| Annexe 2 de 2025, Montants fédéraux transférés de votre époux ou conjoint de fait (5000-S2) | `cra-t1-annexe-2-2025` | `2026-11-25-cra-t1-annexe-2-2025` |
| Annexe ON(S2) de 2025, Montants provinciaux transférés de votre époux ou conjoint de fait (5006-S2) | `cra-on-s2-2025` | `2026-11-25-cra-on-s2-2025` |

Les données : `data/2026/federal/income-tax.json`, `data/2026/federal/payroll.json`, `data/2026/ontario/income-tax.json`. La colonne « Données » de chaque tableau donne le chemin JSON des valeurs que la ligne utilise, dans le fichier que son préfixe nomme, comme les feuilles des personnes seules.

## Règles d'arrondi

Celles des cas d'une personne seule, que chaque adulte reprend (la feuille de [`ottawa-single-55000`](ottawa-single-55000.md), section « Règles d'arrondi ») : des montants en dollars et en cents, un produit de plus de deux décimales arrondi au cent, la moitié vers le haut, et l'impôt sur le revenu imposable par colonne. Chaque adulte se calcule sur sa propre déclaration ; le couple n'arrondit rien de plus, ses totaux sont des sommes.

## Hypothèses et points d'interprétation

- **Les hypothèses des cas d'une personne seule.** Chaque adulte se calcule sur sa propre déclaration, comme une personne seule de son côté et de son lieu de travail, et en reprend les hypothèses et les points d'interprétation (la feuille de [`ottawa-single-55000`](ottawa-single-55000.md), et pour l'adulte sans revenu d'emploi les mêmes règles, sur un revenu nul), sauf ce que le couple change ci-dessous.
- **Un seul montant pour époux ou conjoint de fait** (ligne 30300, annexe 5, capture `2026-11-25-cra-t1-annexe-5-2025`). « Seul l'un des époux ou conjoints de fait peut demander le montant indiqué à la ligne 30300 pour l'autre pour la même année » (annexe 5, page 2) : l'adulte 1, au revenu le plus élevé, le demande, et la ligne de l'adulte 2 est nulle. Les lignes 1 à 5 de l'annexe : le montant personnel de base de la ligne 30000 du demandeur (le maximum, son revenu net étant de 181 440,00 $ ou moins), moins le revenu net de son conjoint (ligne 23600), jamais négatif. Le maximum et le minimum du montant (`federal $.spouseAmount`) sont ceux du montant personnel de base de 2026 de `data/`. Ici, l'adulte 2 n'a aucun revenu : l'adulte 1 demande le montant entier, 16 452,00 $.
- **Montant pour conjoint de l'Ontario** (ligne 58120, ON428, lignes 11 à 13) : le montant de base de 2026 (12 132,00 $) moins le revenu net du conjoint, jamais négatif, au plus 11 029,00 $ (`ontario $.spouseAmount`, qui remplacent les 10 823 $ imprimés sur l'ON428 de 2025). Le demande l'adulte qui demande la ligne 30300 (interprétation : l'ON428 reprend le montant fédéral, et le même revenu net du conjoint). Ici : 11 029,00 $ pour l'adulte 1, 0,00 $ pour l'adulte 2.
- **Montants transférés du conjoint** (ligne 32600, annexe 2, capture `2026-11-25-cra-t1-annexe-2-2025` ; ligne 58640, annexe ON(S2), capture `2026-11-25-cra-on-s2-2025`) : ni l'un ni l'autre n'a de montant transférable (montant en raison de l'âge, pour revenu de pension, pour personnes handicapées, frais de scolarité), les deux annexes donnent 0 $. Le montant personnel de base inutilisé d'un conjoint ne se transfère pas : c'est le montant pour conjoint qui en tient compte.
- **CIPFR d'un couple** (ON428-A, partie B, capture `2026-11-24-cra-on428-a-2025`) : chaque adulte calcule son crédit avec la partie B, « Calcul du crédit pour les personnes avec un époux ou conjoint de fait ». La réduction (ligne 40) est le taux appliqué au plus élevé de l'excédent de son revenu net rajusté sur le seuil individuel (32 500,00 $, ligne 32) et de l'excédent du revenu net familial rajusté (ligne 35, les deux revenus nets) sur le seuil familial (65 000,00 $, ligne 37). Le revenu net rajusté du conjoint (ligne 28) est sa ligne 23600, ses lignes 22, 23, 25 et 26 nulles. Le crédit est nul pour les deux adultes de ce cas, comme pour les personnes seules de ces revenus.
- **Réduction d'impôt et contribution-santé de l'Ontario** : chacun calcule les siennes sur sa déclaration, comme une personne seule. Sans enfant ni personne handicapée à charge, chaque adulte demande son montant de base de la réduction (ON428, ligne 74) ; la contribution-santé se calcule sur le revenu imposable de chaque adulte.
- **L'adulte sans revenu produit sa déclaration.** Ses lignes sont celles d'un salarié de son côté sur un revenu nul : aucune cotisation, aucun impôt, ses crédits non remboursables sans effet, le montant pour conjoint de l'adulte 1 en tenant compte.
- **Totaux du couple.** Chaque adulte a ses propres totaux (`adult-1.total.*`, `adult-2.total.*`), dans le sens des cas d'une personne seule ; les lignes `total.*` sans préfixe sont leurs sommes, ce que le simulateur compare d'un côté à l'autre.

## Adulte 1 : cotisations

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `adult-1.cpp.contributory-earnings` | Gains soumis aux cotisations de base et aux premières cotisations supplémentaires au RPC | Annexe 8, partie 3, ligne 7 | le moins élevé de 85 000,00 $ et 74 600,00 $, moins 3 500,00 $ = 71 100,00 $ | `payroll $.cpp.maximumPensionableEarnings`, `payroll $.cpp.basicExemption` | 71 100,00 $ |
| `adult-1.cpp.second-contributory-earnings` | Gains soumis aux deuxièmes cotisations supplémentaires au RPC | Annexe 8, partie 3, ligne 4 | le moins élevé de 85 000,00 $ et 85 000,00 $, moins 74 600,00 $, jamais négatif = 10 400,00 $ | `payroll $.cpp.additionalMaximumPensionableEarnings`, `payroll $.cpp.maximumPensionableEarnings` | 10 400,00 $ |
| `adult-1.cpp.base` | Cotisation de base au RPC | Annexe 8, partie 3, ligne 11 | 71 100,00 $ × 0,0495 = 3 519,45 $ | `payroll $.cpp.baseRate` | 3 519,45 $ |
| `adult-1.cpp.first-enhancement` | Première cotisation supplémentaire au RPC | Annexe 8, partie 3, ligne 12 | 71 100,00 $ × 0,01 = 711,00 $ | `payroll $.cpp.firstEnhancementRate` | 711,00 $ |
| `adult-1.cpp.second-enhancement` | Deuxième cotisation supplémentaire au RPC | Annexe 8, partie 3, ligne 22 | 10 400,00 $ × 0,04 = 416,00 $ | `payroll $.cpp.secondEnhancementRate` | 416,00 $ |
| `adult-1.ei.insurable-earnings` | Rémunération assurable | T1, 31200 (case 24 du T4) | le moins élevé de 85 000,00 $ et 68 900,00 $ = 68 900,00 $ | `payroll $.ei.maximumInsurableEarnings` | 68 900,00 $ |
| `adult-1.ei.premium` | Cotisation de l'employé à l'assurance-emploi | T1, 31200 (case 18 du T4) | 68 900,00 $ × 0,0163 = 1 123,07 $ | `payroll $.ei.employeeRate` | 1 123,07 $ |

## Adulte 1 : impôt fédéral

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `adult-1.federal.employment-income` | Revenus d'emploi | T1, 10100 | revenu d'emploi brut de l'adulte 1, case 14 du T4 : 85 000,00 $ | aucune : lignes précédentes | 85 000,00 $ |
| `adult-1.federal.cpp-enhanced-deduction` | Déduction pour les cotisations bonifiées au RPC | T1, 22215 | `adult-1.cpp.first-enhancement` 711,00 $ + `adult-1.cpp.second-enhancement` 416,00 $ = 1 127,00 $ (annexe 8, partie 3b : ligne 48 = ligne 43, qui reprend la ligne 12, + ligne 47, qui reprend la ligne 22) | `payroll $.cpp.taxTreatment.deductionRate`, `payroll $.cpp.taxTreatment.secondEnhancementDeductedShare` | 1 127,00 $ |
| `adult-1.federal.net-income` | Revenu net | T1, 23600 | 85 000,00 $ − 1 127,00 $ = 83 873,00 $ (aucune autre déduction, ligne 23500 nulle) | aucune : lignes précédentes | 83 873,00 $ |
| `adult-1.federal.taxable-income` | Revenu imposable | T1, 26000 | ligne 23600, aucune déduction de l'étape 4 : 83 873,00 $ | aucune : lignes précédentes | 83 873,00 $ |
| `adult-1.federal.tax-on-taxable-income` | Impôt fédéral sur le revenu imposable | T1, étape 5, partie A, ligne 76 (puis 40400) | colonne 2 : constante de la ligne 75 8 193,22 $ (impôt des tranches inférieures, 58 523 × 0,14 = 8 193,22, au cent) + (83 873,00 $ − 58 523,00 $) × 0,205 = 5 196,75 $ ; total 13 389,97 $ | `federal $.brackets[0].rate`, `federal $.brackets[0].upTo`, `federal $.brackets[1].rate`, `federal $.brackets[1].upTo` | 13 389,97 $ |
| `adult-1.federal.basic-personal-amount` | Montant personnel de base | T1, 30000 | ligne 23600 (83 873,00 $) de 181 440,00 $ ou moins : maximum 16 452,00 $ | `federal $.basicPersonalAmount.maximum`, `federal $.basicPersonalAmount.minimum`, `federal $.basicPersonalAmount.reductionStartsAbove`, `federal $.basicPersonalAmount.reductionEndsAt` | 16 452,00 $ |
| `adult-1.federal.spouse-amount` | Montant pour époux ou conjoint de fait | Annexe 5, lignes 1 à 5 (puis T1, 30300) | lignes 1 à 5 : ligne 1, le montant de la ligne 30000 de l'adulte 1, 16 452,00 $ (sa ligne 23600, 83 873,00 $, de 181 440,00 $ ou moins) ; ligne 2 nulle (aucun montant canadien pour aidant naturel), ligne 3 égale ; ligne 4, le revenu net de l'adulte 2 (sa ligne 23600), 0,00 $ ; ligne 5 : 16 452,00 $ − 0,00 $, jamais négatif = 16 452,00 $ | `federal $.spouseAmount.maximum`, `federal $.spouseAmount.minimum`, `federal $.basicPersonalAmount.reductionStartsAbove`, `federal $.basicPersonalAmount.reductionEndsAt` | 16 452,00 $ |
| `adult-1.federal.cpp-base-amount` | Cotisations de base au RPC pour les revenus d'emploi | T1, 30800 | annexe 8, partie 3b, ligne 36 = ligne 30 = ligne 15, qui reprend la ligne 11 : `adult-1.cpp.base` = 3 519,45 $ | `payroll $.cpp.taxTreatment.creditRate` | 3 519,45 $ |
| `adult-1.federal.ei-premium-amount` | Cotisations à l'assurance-emploi | T1, 31200 | case 18 du T4 : `adult-1.ei.premium` = 1 123,07 $ | aucune : lignes précédentes | 1 123,07 $ |
| `adult-1.federal.canada-employment-amount` | Montant canadien pour emploi | T1, 31260 | le moins élevé de 1 501,00 $ et de la ligne 10100 (85 000,00 $) = 1 501,00 $ | `federal $.canadaEmploymentAmount` | 1 501,00 $ |
| `adult-1.federal.spouse-transfer` | Montants transférés de l'époux ou conjoint de fait | Annexe 2, lignes 1 à 13 (puis T1, 32600) | lignes 1 à 5 nulles : l'adulte 2, de moins de 65 ans, sans revenu de pension, sans déficience ni frais de scolarité, n'a aucun des montants transférables (âge, aidant naturel pour enfants, revenu de pension, personnes handicapées, frais de scolarité) ; ligne 6 : 0,00 $ ; ligne 13 : ligne 6 moins ligne 12, jamais négatif = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-1.federal.credit-amounts` | Total des montants des crédits non remboursables | T1, 33500 | 16 452,00 $ + 16 452,00 $ + 3 519,45 $ + 1 123,07 $ + 1 501,00 $ + 0,00 $ = 39 047,52 $ (lignes 30000, 30300, 30800, 31200, 31260 et 32600) | aucune : lignes précédentes | 39 047,52 $ |
| `adult-1.federal.non-refundable-credits` | Crédits d'impôt non remboursables fédéraux | T1, 33800 (puis 35000) | 39 047,52 $ × 0,14 = 5 466,6528, arrondi à 5 466,65 $ ; lignes 34900 et 34990 nulles | `federal $.nonRefundableCreditRate` | 5 466,65 $ |
| `adult-1.federal.basic-tax` | Impôt fédéral de base | T1, 42900 | 13 389,97 $ − 5 466,65 $ = 7 923,32 $ (lignes 40424 à 40427 nulles) | aucune : lignes précédentes | 7 923,32 $ |
| `adult-1.federal.net-tax` | Impôt fédéral net | T1, 42000 | aucun crédit des lignes 40500 à 41800 : 7 923,32 $ | aucune : lignes précédentes | 7 923,32 $ |

## Adulte 1 : impôt de l'Ontario

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `adult-1.ontario.tax-on-taxable-income` | Impôt de l'Ontario sur le revenu imposable | ON428, partie A, ligne 8 (puis 51) | colonne 2 : constante de la ligne 7 2 721,50 $ (impôt des tranches inférieures, 53 891 × 0,0505 = 2 721,4955, au cent) + (83 873,00 $ − 53 891,00 $) × 0,0915 = 2 743,353, arrondi à 2 743,35 $ ; total 5 464,85 $ | `ontario $.brackets[0].rate`, `ontario $.brackets[0].upTo`, `ontario $.brackets[1].rate`, `ontario $.brackets[1].upTo` | 5 464,85 $ |
| `adult-1.ontario.basic-personal-amount` | Montant personnel de base de l'Ontario | ON428, 58040 (ligne 9) | montant de 2026 : 12 989,00 $ | `ontario $.basicPersonalAmount` | 12 989,00 $ |
| `adult-1.ontario.spouse-amount` | Montant pour époux ou conjoint de fait de l'Ontario | ON428, 58120 (lignes 11 à 13) | ligne 11 : montant de base 12 132,00 $ ; ligne 12 : revenu net de l'adulte 2 (sa ligne 23600), 0,00 $ ; ligne 13 : 12 132,00 $ − 0,00 $, jamais négatif, maximum 11 029,00 $ = 11 029,00 $ | `ontario $.spouseAmount.baseAmount`, `ontario $.spouseAmount.maximum` | 11 029,00 $ |
| `adult-1.ontario.cpp-base-amount` | Cotisations de base au RPC | ON428, 58240 (ligne 19) | ligne 30800 de la T1 : 3 519,45 $ | `payroll $.cpp.taxTreatment.creditRate` | 3 519,45 $ |
| `adult-1.ontario.ei-premium-amount` | Cotisations à l'assurance-emploi | ON428, 58300 (ligne 21) | ligne 31200 de la T1 : 1 123,07 $ | aucune : lignes précédentes | 1 123,07 $ |
| `adult-1.ontario.spouse-transfer` | Montants transférés de l'époux ou conjoint de fait de l'Ontario | Annexe ON(S2), lignes 1 à 11 (puis ON428, 58640, ligne 34) | lignes 1 à 3 nulles : l'adulte 2 n'a aucun des montants transférables (âge, revenu de pension, personnes handicapées) ; ligne 4 : 0,00 $ ; ligne 11 : ligne 4 moins ligne 10, jamais négatif = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-1.ontario.credit-amounts` | Total des montants des crédits non remboursables de l'Ontario | ON428, 58800 (ligne 44) | 12 989,00 $ + 11 029,00 $ + 3 519,45 $ + 1 123,07 $ + 0,00 $ = 28 660,52 $ (lignes 9, 13, 19, 21 et 34 ; lignes 10, 16, 17, 20, 22, 23, 27 à 33 et 36 à 43 nulles) | aucune : lignes précédentes | 28 660,52 $ |
| `adult-1.ontario.non-refundable-credits` | Crédits d'impôt non remboursables de l'Ontario | ON428, 58840 (ligne 46), puis 61500 (ligne 50) | 28 660,52 $ × 0,0505 = 1 447,35626, arrondi à 1 447,36 $ ; dons (lignes 47 à 49) nuls | `ontario $.nonRefundableCreditRate` | 1 447,36 $ |
| `adult-1.ontario.basic-tax` | Impôt de l'Ontario après les crédits non remboursables | ON428, partie C, ligne 53 (puis 61, 62 et 65) | 5 464,85 $ − 1 447,36 $ = 4 017,49 $ (lignes 54 à 60 et 64 nulles, donc lignes 53, 61, 62 et 65 égales) | aucune : lignes précédentes | 4 017,49 $ |
| `adult-1.ontario.surtax` | Surtaxe de l'Ontario | ON428, partie C, lignes 66 à 68 | ligne 65 (4 017,49 $) de 5 818,00 $ ou moins : 0,00 $ | `ontario $.surtax[0].threshold`, `ontario $.surtax[0].rate`, `ontario $.surtax[1].threshold`, `ontario $.surtax[1].rate` | 0,00 $ |
| `adult-1.ontario.tax-before-reduction` | Impôt de l'Ontario avant la réduction | ON428, partie C, ligne 69 (puis 71 et 73) | 4 017,49 $ + 0,00 $ = 4 017,49 $ (lignes 70 et 72 nulles) | aucune : lignes précédentes | 4 017,49 $ |
| `adult-1.ontario.tax-reduction` | Réduction de l'impôt de l'Ontario | ON428, partie C, lignes 74 à 80 | ligne 78 : 300,00 $ × 2 = 600,00 $ ; moins la ligne 73 (4 017,49 $), jamais négatif = 0,00 $ | `ontario $.taxReduction.basicAmount`, `ontario $.taxReduction.multiplier` | 0,00 $ |
| `adult-1.ontario.tax-after-reduction` | Impôt de l'Ontario après la réduction | ON428, partie C, ligne 81 (puis 83 et 84) | 4 017,49 $ − 0,00 $ = 4 017,49 $ (ligne 82 nulle) | aucune : lignes précédentes | 4 017,49 $ |
| `adult-1.ontario.lift.maximum` | Crédit maximal admissible (CIPFR) | ON428-A, ligne 5 (puis 29) | lignes 1 à 5 : 85 000,00 $ × 0,0505 = 4 292,50 $, maximum 875,00 $ : 875,00 $ | `ontario $.lowIncomeTaxCredit.maximum`, `ontario $.lowIncomeTaxCredit.employmentIncomeRate` | 875,00 $ |
| `adult-1.ontario.lift.adjusted-net-income` | Revenu net rajusté (CIPFR) | ON428-A, ligne 13 (puis 30 et 33) | ligne 23600 (83 873,00 $), lignes 7, 8, 10 et 11 nulles : 83 873,00 $ | aucune : lignes précédentes | 83 873,00 $ |
| `adult-1.ontario.lift.family-adjusted-net-income` | Revenu net familial rajusté (CIPFR) | ON428-A, partie B, ligne 35 | ligne 33 : 83 873,00 $ + ligne 34, le revenu net rajusté de l'adulte 2 (ligne 28 : sa ligne 23600, lignes 22, 23, 25 et 26 nulles), 0,00 $ = 83 873,00 $ | aucune : lignes précédentes | 83 873,00 $ |
| `adult-1.ontario.lift.reduction` | Réduction du crédit selon le revenu (CIPFR) | ON428-A, partie B, ligne 40 | ligne 32 : 83 873,00 $ − 32 500,00 $, jamais négatif = 51 373,00 $ ; ligne 37 : 83 873,00 $ − 65 000,00 $, jamais négatif = 18 873,00 $ ; ligne 38, le plus élevé : 51 373,00 $ ; ligne 40 : 51 373,00 $ × 0,05 = 2 568,65 $ | `ontario $.lowIncomeTaxCredit.individualThreshold`, `ontario $.lowIncomeTaxCredit.familyThreshold`, `ontario $.lowIncomeTaxCredit.reductionRate` | 2 568,65 $ |
| `adult-1.ontario.lift.credit` | Crédit d'impôt pour les personnes et les familles à faible revenu | ON428-A, partie B, ligne 41 (puis ON428, 62140, ligne 85) | ligne 41 : 875,00 $ − 2 568,65 $, jamais négatif = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-1.ontario.tax-after-lift` | Impôt de l'Ontario après le CIPFR | ON428, partie C, ligne 86 (puis 88) | ligne 86 : 4 017,49 $ − 0,00 $, jamais négatif = 4 017,49 $ (ligne 87 nulle, donc ligne 88 égale) | aucune : lignes précédentes | 4 017,49 $ |
| `adult-1.ontario.health-premium` | Contribution-santé de l'Ontario | ON428, partie C, ligne 89 et sa grille | palier de plus de 72 000,00 $ : le moins élevé de 750,00 $ et de 600,00 $ + (83 873,00 $ − 72 000,00 $) × 0,25 = 3 568,25 $ : 750,00 $ | `ontario $.healthPremium[3].threshold`, `ontario $.healthPremium[3].base`, `ontario $.healthPremium[3].rate`, `ontario $.healthPremium[3].maximum` | 750,00 $ |
| `adult-1.ontario.tax` | Impôt de l'Ontario | ON428, partie C, ligne 90 (puis T1, 42800) | 4 017,49 $ + 750,00 $ = 4 767,49 $ | aucune : lignes précédentes | 4 767,49 $ |

## Adulte 1 : total

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `adult-1.total.contributions` | Cotisations retenues (RPC et AE) | aucun : somme propre au simulateur | 3 519,45 $ + 711,00 $ + 416,00 $ + 1 123,07 $ = 5 769,52 $ | aucune : lignes précédentes | 5 769,52 $ |
| `adult-1.total.income-tax` | Impôt fédéral net et impôt de l'Ontario | T1, 43500 | ligne 42000 7 923,32 $ + ligne 42800 4 767,49 $ = 12 690,81 $ (lignes 42100 à 42200 nulles) | aucune : lignes précédentes | 12 690,81 $ |
| `adult-1.total.taxes-and-contributions` | Impôts et cotisations | aucun : somme propre au simulateur | 12 690,81 $ + 5 769,52 $ = 18 460,33 $ | aucune : lignes précédentes | 18 460,33 $ |

## Adulte 2 : cotisations

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `adult-2.cpp.contributory-earnings` | Gains soumis aux cotisations de base et aux premières cotisations supplémentaires au RPC | Annexe 8, partie 3, ligne 7 | le moins élevé de 0,00 $ et 74 600,00 $, moins 3 500,00 $, jamais négatif = 0,00 $ | `payroll $.cpp.maximumPensionableEarnings`, `payroll $.cpp.basicExemption` | 0,00 $ |
| `adult-2.cpp.second-contributory-earnings` | Gains soumis aux deuxièmes cotisations supplémentaires au RPC | Annexe 8, partie 3, ligne 4 | le moins élevé de 0,00 $ et 85 000,00 $, moins 74 600,00 $, jamais négatif = 0,00 $ | `payroll $.cpp.additionalMaximumPensionableEarnings`, `payroll $.cpp.maximumPensionableEarnings` | 0,00 $ |
| `adult-2.cpp.base` | Cotisation de base au RPC | Annexe 8, partie 3, ligne 11 | 0,00 $ × 0,0495 = 0,00 $ | `payroll $.cpp.baseRate` | 0,00 $ |
| `adult-2.cpp.first-enhancement` | Première cotisation supplémentaire au RPC | Annexe 8, partie 3, ligne 12 | 0,00 $ × 0,01 = 0,00 $ | `payroll $.cpp.firstEnhancementRate` | 0,00 $ |
| `adult-2.cpp.second-enhancement` | Deuxième cotisation supplémentaire au RPC | Annexe 8, partie 3, ligne 22 | 0,00 $ × 0,04 = 0,00 $ | `payroll $.cpp.secondEnhancementRate` | 0,00 $ |
| `adult-2.ei.insurable-earnings` | Rémunération assurable | T1, 31200 (case 24 du T4) | le moins élevé de 0,00 $ et 68 900,00 $ = 0,00 $ | `payroll $.ei.maximumInsurableEarnings` | 0,00 $ |
| `adult-2.ei.premium` | Cotisation de l'employé à l'assurance-emploi | T1, 31200 (case 18 du T4) | 0,00 $ × 0,0163 = 0,00 $ | `payroll $.ei.employeeRate` | 0,00 $ |

## Adulte 2 : impôt fédéral

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `adult-2.federal.employment-income` | Revenus d'emploi | T1, 10100 | aucun revenu d'emploi : 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-2.federal.cpp-enhanced-deduction` | Déduction pour les cotisations bonifiées au RPC | T1, 22215 | `adult-2.cpp.first-enhancement` 0,00 $ + `adult-2.cpp.second-enhancement` 0,00 $ = 0,00 $ (annexe 8, partie 3b : ligne 48 = ligne 43, qui reprend la ligne 12, + ligne 47, qui reprend la ligne 22) | `payroll $.cpp.taxTreatment.deductionRate`, `payroll $.cpp.taxTreatment.secondEnhancementDeductedShare` | 0,00 $ |
| `adult-2.federal.net-income` | Revenu net | T1, 23600 | 0,00 $ − 0,00 $ = 0,00 $ (aucune autre déduction, ligne 23500 nulle) | aucune : lignes précédentes | 0,00 $ |
| `adult-2.federal.taxable-income` | Revenu imposable | T1, 26000 | ligne 23600, aucune déduction de l'étape 4 : 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-2.federal.tax-on-taxable-income` | Impôt fédéral sur le revenu imposable | T1, étape 5, partie A, ligne 76 (puis 40400) | 0,00 $ × 0,14 = 0,00 $ | `federal $.brackets[0].rate`, `federal $.brackets[0].upTo` | 0,00 $ |
| `adult-2.federal.basic-personal-amount` | Montant personnel de base | T1, 30000 | ligne 23600 (0,00 $) de 181 440,00 $ ou moins : maximum 16 452,00 $ | `federal $.basicPersonalAmount.maximum`, `federal $.basicPersonalAmount.minimum`, `federal $.basicPersonalAmount.reductionStartsAbove`, `federal $.basicPersonalAmount.reductionEndsAt` | 16 452,00 $ |
| `adult-2.federal.spouse-amount` | Montant pour époux ou conjoint de fait | Annexe 5, lignes 1 à 5 (puis T1, 30300) | demandé par l'adulte 1 seulement (« Seul l'un des époux ou conjoints de fait peut demander le montant indiqué à la ligne 30300 pour l'autre ») : 0,00 $ ; ses lignes 1 à 5 donneraient aussi 16 452,00 $ − 83 873,00 $, jamais négatif = 0,00 $ | `federal $.spouseAmount.maximum`, `federal $.spouseAmount.minimum`, `federal $.basicPersonalAmount.reductionStartsAbove`, `federal $.basicPersonalAmount.reductionEndsAt` | 0,00 $ |
| `adult-2.federal.cpp-base-amount` | Cotisations de base au RPC pour les revenus d'emploi | T1, 30800 | annexe 8, partie 3b, ligne 36 = ligne 30 = ligne 15, qui reprend la ligne 11 : `adult-2.cpp.base` = 0,00 $ | `payroll $.cpp.taxTreatment.creditRate` | 0,00 $ |
| `adult-2.federal.ei-premium-amount` | Cotisations à l'assurance-emploi | T1, 31200 | case 18 du T4 : `adult-2.ei.premium` = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-2.federal.canada-employment-amount` | Montant canadien pour emploi | T1, 31260 | le moins élevé de 1 501,00 $ et de la ligne 10100 (0,00 $) = 0,00 $ | `federal $.canadaEmploymentAmount` | 0,00 $ |
| `adult-2.federal.spouse-transfer` | Montants transférés de l'époux ou conjoint de fait | Annexe 2, lignes 1 à 13 (puis T1, 32600) | lignes 1 à 5 nulles : l'adulte 1, de moins de 65 ans, sans revenu de pension, sans déficience ni frais de scolarité, n'a aucun des montants transférables (âge, aidant naturel pour enfants, revenu de pension, personnes handicapées, frais de scolarité) ; ligne 6 : 0,00 $ ; ligne 13 : ligne 6 moins ligne 12, jamais négatif = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-2.federal.credit-amounts` | Total des montants des crédits non remboursables | T1, 33500 | 16 452,00 $ + 0,00 $ + 0,00 $ + 0,00 $ + 0,00 $ + 0,00 $ = 16 452,00 $ (lignes 30000, 30300, 30800, 31200, 31260 et 32600) | aucune : lignes précédentes | 16 452,00 $ |
| `adult-2.federal.non-refundable-credits` | Crédits d'impôt non remboursables fédéraux | T1, 33800 (puis 35000) | 16 452,00 $ × 0,14 = 2 303,28 $ ; lignes 34900 et 34990 nulles | `federal $.nonRefundableCreditRate` | 2 303,28 $ |
| `adult-2.federal.basic-tax` | Impôt fédéral de base | T1, 42900 | 0,00 $ − 2 303,28 $, jamais négatif = 0,00 $ (lignes 40424 à 40427 nulles) | aucune : lignes précédentes | 0,00 $ |
| `adult-2.federal.net-tax` | Impôt fédéral net | T1, 42000 | aucun crédit des lignes 40500 à 41800 : 0,00 $ | aucune : lignes précédentes | 0,00 $ |

## Adulte 2 : impôt de l'Ontario

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `adult-2.ontario.tax-on-taxable-income` | Impôt de l'Ontario sur le revenu imposable | ON428, partie A, ligne 8 (puis 51) | 0,00 $ × 0,0505 = 0,00 $ | `ontario $.brackets[0].rate`, `ontario $.brackets[0].upTo` | 0,00 $ |
| `adult-2.ontario.basic-personal-amount` | Montant personnel de base de l'Ontario | ON428, 58040 (ligne 9) | montant de 2026 : 12 989,00 $ | `ontario $.basicPersonalAmount` | 12 989,00 $ |
| `adult-2.ontario.spouse-amount` | Montant pour époux ou conjoint de fait de l'Ontario | ON428, 58120 (lignes 11 à 13) | demandé par l'adulte 1 seulement, qui demande la ligne 30300 : 0,00 $ ; ses lignes 11 à 13 donneraient aussi 12 132,00 $ − 83 873,00 $, jamais négatif = 0,00 $ | `ontario $.spouseAmount.baseAmount`, `ontario $.spouseAmount.maximum` | 0,00 $ |
| `adult-2.ontario.cpp-base-amount` | Cotisations de base au RPC | ON428, 58240 (ligne 19) | ligne 30800 de la T1 : 0,00 $ | `payroll $.cpp.taxTreatment.creditRate` | 0,00 $ |
| `adult-2.ontario.ei-premium-amount` | Cotisations à l'assurance-emploi | ON428, 58300 (ligne 21) | ligne 31200 de la T1 : 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-2.ontario.spouse-transfer` | Montants transférés de l'époux ou conjoint de fait de l'Ontario | Annexe ON(S2), lignes 1 à 11 (puis ON428, 58640, ligne 34) | lignes 1 à 3 nulles : l'adulte 1 n'a aucun des montants transférables (âge, revenu de pension, personnes handicapées) ; ligne 4 : 0,00 $ ; ligne 11 : ligne 4 moins ligne 10, jamais négatif = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-2.ontario.credit-amounts` | Total des montants des crédits non remboursables de l'Ontario | ON428, 58800 (ligne 44) | 12 989,00 $ + 0,00 $ + 0,00 $ + 0,00 $ + 0,00 $ = 12 989,00 $ (lignes 9, 13, 19, 21 et 34 ; lignes 10, 16, 17, 20, 22, 23, 27 à 33 et 36 à 43 nulles) | aucune : lignes précédentes | 12 989,00 $ |
| `adult-2.ontario.non-refundable-credits` | Crédits d'impôt non remboursables de l'Ontario | ON428, 58840 (ligne 46), puis 61500 (ligne 50) | 12 989,00 $ × 0,0505 = 655,9445, arrondi à 655,94 $ ; dons (lignes 47 à 49) nuls | `ontario $.nonRefundableCreditRate` | 655,94 $ |
| `adult-2.ontario.basic-tax` | Impôt de l'Ontario après les crédits non remboursables | ON428, partie C, ligne 53 (puis 61, 62 et 65) | 0,00 $ − 655,94 $, jamais négatif = 0,00 $ (lignes 54 à 60 et 64 nulles, donc lignes 53, 61, 62 et 65 égales) | aucune : lignes précédentes | 0,00 $ |
| `adult-2.ontario.surtax` | Surtaxe de l'Ontario | ON428, partie C, lignes 66 à 68 | ligne 65 (0,00 $) de 5 818,00 $ ou moins : 0,00 $ | `ontario $.surtax[0].threshold`, `ontario $.surtax[0].rate`, `ontario $.surtax[1].threshold`, `ontario $.surtax[1].rate` | 0,00 $ |
| `adult-2.ontario.tax-before-reduction` | Impôt de l'Ontario avant la réduction | ON428, partie C, ligne 69 (puis 71 et 73) | 0,00 $ + 0,00 $ = 0,00 $ (lignes 70 et 72 nulles) | aucune : lignes précédentes | 0,00 $ |
| `adult-2.ontario.tax-reduction` | Réduction de l'impôt de l'Ontario | ON428, partie C, lignes 74 à 80 | ligne 73 nulle : « Inscrivez « 0 » à la ligne 80 si [...] le montant à la ligne 73 est « 0 » », lignes 74 à 79 sans objet : 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-2.ontario.tax-after-reduction` | Impôt de l'Ontario après la réduction | ON428, partie C, ligne 81 (puis 83 et 84) | 0,00 $ − 0,00 $ = 0,00 $ (ligne 82 nulle) | aucune : lignes précédentes | 0,00 $ |
| `adult-2.ontario.lift.maximum` | Crédit maximal admissible (CIPFR) | ON428-A, ligne 5 (puis 29) | lignes 1 à 5 : 0,00 $ × 0,0505 = 0,00 $, maximum 875,00 $ : 0,00 $ | `ontario $.lowIncomeTaxCredit.maximum`, `ontario $.lowIncomeTaxCredit.employmentIncomeRate` | 0,00 $ |
| `adult-2.ontario.lift.adjusted-net-income` | Revenu net rajusté (CIPFR) | ON428-A, ligne 13 (puis 30 et 33) | ligne 23600 (0,00 $), lignes 7, 8, 10 et 11 nulles : 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-2.ontario.lift.family-adjusted-net-income` | Revenu net familial rajusté (CIPFR) | ON428-A, partie B, ligne 35 | ligne 33 : 0,00 $ + ligne 34, le revenu net rajusté de l'adulte 1 (ligne 28 : sa ligne 23600, lignes 22, 23, 25 et 26 nulles), 83 873,00 $ = 83 873,00 $ | aucune : lignes précédentes | 83 873,00 $ |
| `adult-2.ontario.lift.reduction` | Réduction du crédit selon le revenu (CIPFR) | ON428-A, partie B, ligne 40 | ligne 32 : 0,00 $ − 32 500,00 $, jamais négatif = 0,00 $ ; ligne 37 : 83 873,00 $ − 65 000,00 $, jamais négatif = 18 873,00 $ ; ligne 38, le plus élevé : 18 873,00 $ ; ligne 40 : 18 873,00 $ × 0,05 = 943,65 $ | `ontario $.lowIncomeTaxCredit.individualThreshold`, `ontario $.lowIncomeTaxCredit.familyThreshold`, `ontario $.lowIncomeTaxCredit.reductionRate` | 943,65 $ |
| `adult-2.ontario.lift.credit` | Crédit d'impôt pour les personnes et les familles à faible revenu | ON428-A, partie B, ligne 41 (puis ON428, 62140, ligne 85) | ligne 41 : 0,00 $ − 943,65 $, jamais négatif = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-2.ontario.tax-after-lift` | Impôt de l'Ontario après le CIPFR | ON428, partie C, ligne 86 (puis 88) | ligne 86 : 0,00 $ − 0,00 $, jamais négatif = 0,00 $ (ligne 87 nulle, donc ligne 88 égale) | aucune : lignes précédentes | 0,00 $ |
| `adult-2.ontario.health-premium` | Contribution-santé de l'Ontario | ON428, partie C, ligne 89 et sa grille | ligne 26000 (0,00 $) de 20 000,00 $ ou moins : 0,00 $ | `ontario $.healthPremium[0].threshold` | 0,00 $ |
| `adult-2.ontario.tax` | Impôt de l'Ontario | ON428, partie C, ligne 90 (puis T1, 42800) | 0,00 $ + 0,00 $ = 0,00 $ | aucune : lignes précédentes | 0,00 $ |

## Adulte 2 : total

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `adult-2.total.contributions` | Cotisations retenues (RPC et AE) | aucun : somme propre au simulateur | 0,00 $ + 0,00 $ + 0,00 $ + 0,00 $ = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-2.total.income-tax` | Impôt fédéral net et impôt de l'Ontario | T1, 43500 | ligne 42000 0,00 $ + ligne 42800 0,00 $ = 0,00 $ (lignes 42100 à 42200 nulles) | aucune : lignes précédentes | 0,00 $ |
| `adult-2.total.taxes-and-contributions` | Impôts et cotisations | aucun : somme propre au simulateur | 0,00 $ + 0,00 $ = 0,00 $ | aucune : lignes précédentes | 0,00 $ |

## Total du couple

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `total.contributions` | Cotisations du couple | aucun : somme propre au simulateur | `adult-1.total.contributions` 5 769,52 $ + `adult-2.total.contributions` 0,00 $ = 5 769,52 $ | aucune : lignes précédentes | 5 769,52 $ |
| `total.income-tax` | Impôts sur le revenu du couple | aucun : somme propre au simulateur | `adult-1.total.income-tax` 12 690,81 $ + `adult-2.total.income-tax` 0,00 $ = 12 690,81 $ | aucune : lignes précédentes | 12 690,81 $ |
| `total.taxes-and-contributions` | Impôts et cotisations du couple | aucun : somme propre au simulateur | `adult-1.total.taxes-and-contributions` 18 460,33 $ + `adult-2.total.taxes-and-contributions` 0,00 $ = 18 460,33 $ | aucune : lignes précédentes | 18 460,33 $ |

## Impôts et cotisations

Total « impôts et cotisations » du couple : **18 460,33 $**, soit les impôts sur le revenu des deux adultes (12 690,81 $) et leurs cotisations (5 769,52 $) ; l'adulte 1 en paie 18 460,33 $, l'adulte 2 0,00 $.

## Relevés d'oracle

Chaque relevé compare les montants d'un oracle aux lignes du cas (tâche 1.11, `data/reference-cases/README.md`) : le montant de l'oracle sans son signe, le montant attendu (les lignes du cas qu'il couvre) et l'écart, oracle moins feuille. Un écart d'au plus un dollar est l'arrondi de l'oracle ou des paies ; chaque écart de plus d'un dollar a son explication sous le tableau. Le CDRP calcule un adulte à la fois (un relevé par adulte qui a un revenu d'emploi), TaxTips.ca le couple entier.

### Calculateur en direct de retenues sur la paie de l'ARC, adulte 1

Calculateur en direct de retenues sur la paie de l'ARC (`cra-cdrp`, autorité A, version du 2026-10-28 affichée sur ses pages), capture `2026-11-25-cra-cdrp-ottawa-couple-85000-0-adult-1`, prise par le parcours `cra-pdoc` de `tools/capture` avec `--adult 1` : le CDRP calcule la paie d'un seul employé, l'adulte 1, payé en dix paies de 8 500,00 $ (85 000,00 $ ÷ 10) datées du 15 mars au 15 décembre 2026, province d'emploi l'Ontario (son lieu de travail), avec le code de demande 1 et les cumuls annuels des paies précédentes. Le code de demande 1 est le montant personnel de base seul : la retenue ne tient compte ni du montant pour conjoint ni de ce que l'autre adulte gagne, et ses montants sont ceux du relevé de `ottawa-single-85000`, le même salarié.

| Montant de l'oracle | Lignes du cas | Oracle | Feuille | Écart |
|---|---|---|---|---|
| Retenue d'impôt fédéral, somme des 10 paies (1) | `adult-1.federal.net-tax` | 10 226,63 $ | 7 923,32 $ | +2 303,31 $ |
| Retenue d'impôt provincial, somme des 10 paies (2) | `adult-1.ontario.tax` | 5 323,96 $ | 4 767,49 $ | +556,47 $ |
| Retenues d'impôt fédéral et provincial, somme des 10 paies (3) | `adult-1.total.income-tax` | 15 550,59 $ | 12 690,81 $ | +2 859,78 $ |
| Cotisations au RPC (au RRQ au Québec), « Total pour ce dossier » de la paie 10 | `adult-1.cpp.base` + `adult-1.cpp.first-enhancement` | 4 230,45 $ | 4 230,45 $ | 0,00 $ |
| Cotisations au RPC2 (au RRQ2 au Québec), « Total pour ce dossier » de la paie 10 | `adult-1.cpp.second-enhancement` | 416,00 $ | 416,00 $ | 0,00 $ |
| Retenues des cotisations supplémentaires du RPC (du RRQ au Québec), somme des 10 paies | `adult-1.cpp.first-enhancement` + `adult-1.cpp.second-enhancement` | 1 127,01 $ | 1 127,00 $ | +0,01 $ |
| Gains assurables, « Total pour ce dossier » de la paie 10 | `adult-1.ei.insurable-earnings` | 68 900,00 $ | 68 900,00 $ | 0,00 $ |
| Cotisations à l'AE retenues, « Total pour ce dossier » de la paie 10 | `adult-1.ei.premium` | 1 123,07 $ | 1 123,07 $ | 0,00 $ |
| Cotisations au RPC, au RPC2 et à l'AE, « Total pour ce dossier » de la paie 10 | `adult-1.total.contributions` | 5 769,52 $ | 5 769,52 $ | 0,00 $ |

(1) Le CDRP retient selon le code de demande 1, le montant personnel de base seul : il ne connaît pas le montant pour époux ou conjoint de fait que l'adulte 1 demande dans sa déclaration. Il retient comme pour `ottawa-single-85000`, la même paie, qui attend 10 226,60 $, quand l'adulte 1 attend 7 923,32 $, soit +2 303,28 $ : le montant pour conjoint de la ligne 30300 (16 452,00 $), × 0,14 = 2 303,28 $ de crédit fédéral. Le reste de l'écart, +0,03 $, est l'arrondi des dix paies, l'écart du relevé de `ottawa-single-85000`.

(2) Le CDRP retient selon le code de demande 1, le montant personnel de base seul : il ne connaît pas le montant pour époux ou conjoint de fait que l'adulte 1 demande dans sa déclaration. Il retient comme pour `ottawa-single-85000`, la même paie, qui attend 5 324,46 $, quand l'adulte 1 attend 4 767,49 $, soit +556,97 $ : le montant pour conjoint de l'Ontario de la ligne 58120 (11 029,00 $) ajoute 556,97 $ aux crédits non remboursables de l'Ontario (ligne 50 : 1 447,36 $ au lieu de 890,39 $, 5,05 % du total des montants, arrondi au cent), la contribution-santé, la réduction d'impôt et le CIPFR restant les mêmes. Le reste de l'écart, −0,50 $, est l'arrondi des dix paies, l'écart du relevé de `ottawa-single-85000`.

(3) Le CDRP retient selon le code de demande 1, le montant personnel de base seul : il ne connaît pas le montant pour époux ou conjoint de fait que l'adulte 1 demande dans sa déclaration. Il retient comme pour `ottawa-single-85000`, la même paie, qui attend 15 551,06 $, quand l'adulte 1 attend 12 690,81 $, soit +2 860,25 $ : le montant pour conjoint de la ligne 30300 (16 452,00 $), × 0,14 = 2 303,28 $ de crédit fédéral, puis le montant pour conjoint de l'Ontario de la ligne 58120 (11 029,00 $) ajoute 556,97 $ aux crédits non remboursables de l'Ontario (ligne 50 : 1 447,36 $ au lieu de 890,39 $, 5,05 % du total des montants, arrondi au cent), la contribution-santé, la réduction d'impôt et le CIPFR restant les mêmes. Le reste de l'écart, −0,47 $, est l'arrondi des dix paies, l'écart du relevé de `ottawa-single-85000`.

### Calculateur de l'impôt de TaxTips.ca

Canadian Income Tax Calculator de TaxTips.ca (`taxtips-calculateur-impot-canada`, autorité C : un calculateur privé reconnu, faute d'oracle officiel complet de l'impôt de l'Ontario), capture `2026-11-25-taxtips-impot-ottawa-couple-85000-0`, prise par le parcours `taxtips-ontario` de `tools/capture` : Ontario, 2026, « N » à « Are you single? », l'adulte 1 comme contribuable et l'adulte 2 comme conjoint, chacun né en 1986, sans l'Allocation canadienne pour les travailleurs, revenus d'emploi de 85 000,00 $ et de 0,00 $ (case 14 du T4). Le calculateur calcule chacun dans ses colonnes, avec le montant pour conjoint de l'un selon le revenu net de l'autre, arrondit chaque ligne au dollar et ne demande pas la province d'emploi : il suppose le RPC et l'AE au taux hors Québec. Les lignes du conjoint portent « , spouse ».

| Montant de l'oracle | Lignes du cas | Oracle | Feuille | Écart |
|---|---|---|---|---|
| Deduction for enhanced CPP contributions on employment income, 22215 | `adult-1.federal.cpp-enhanced-deduction` | 1 127,00 $ | 1 127,00 $ | 0,00 $ |
| Federal tax before non-refundable tax credits (A), Line 40400 | `adult-1.federal.tax-on-taxable-income` | 13 390,00 $ | 13 389,97 $ | +0,03 $ |
| Basic personal amount, federal, Line 30000 | `adult-1.federal.basic-personal-amount` | 16 452,00 $ | 16 452,00 $ | 0,00 $ |
| Spouse/equivalent amount, federal, Line 30300 | `adult-1.federal.spouse-amount` | 16 452,00 $ | 16 452,00 $ | 0,00 $ |
| Amounts transferred from spouse, federal, Schedule 2 Line 32600 | `adult-1.federal.spouse-transfer` | 0,00 $ | 0,00 $ | 0,00 $ |
| CPP on employment earnings (excluding enhanced CPP), federal, Line 30800 | `adult-1.federal.cpp-base-amount` | 3 519,00 $ | 3 519,45 $ | −0,45 $ |
| Employment insurance, federal, Lines 31200 | `adult-1.federal.ei-premium-amount` | 1 123,00 $ | 1 123,07 $ | −0,07 $ |
| Canada employment credit amount, Line 31260 | `adult-1.federal.canada-employment-amount` | 1 501,00 $ | 1 501,00 $ | 0,00 $ |
| Subtotal for non-refundable tax credits (B), federal, Line 33500 | `adult-1.federal.credit-amounts` | 39 048,00 $ | 39 047,52 $ | +0,48 $ |
| Line 33800 Non-refundable tax credits, federal | `adult-1.federal.non-refundable-credits` | 5 467,00 $ | 5 466,65 $ | +0,35 $ |
| Subtotal basic federal tax (zero if negative), Line 42900 | `adult-1.federal.basic-tax` | 7 923,00 $ | 7 923,32 $ | −0,32 $ |
| Fed Line 42000 Net federal tax | `adult-1.federal.net-tax` | 7 923,00 $ | 7 923,32 $ | −0,32 $ |
| ON tax before non-refundable tax credits (A), Line 40400 | `adult-1.ontario.tax-on-taxable-income` | 5 465,00 $ | 5 464,85 $ | +0,15 $ |
| Basic personal amount, ON, Line 30000 | `adult-1.ontario.basic-personal-amount` | 12 989,00 $ | 12 989,00 $ | 0,00 $ |
| Spouse/equivalent amount, ON, Line 30300 | `adult-1.ontario.spouse-amount` | 11 029,00 $ | 11 029,00 $ | 0,00 $ |
| Amounts transferred from spouse, ON, Schedule 2 Line 32600 | `adult-1.ontario.spouse-transfer` | 0,00 $ | 0,00 $ | 0,00 $ |
| CPP on employment earnings (excluding enhanced CPP), ON, Line 30800 | `adult-1.ontario.cpp-base-amount` | 3 519,00 $ | 3 519,45 $ | −0,45 $ |
| Employment insurance, ON, Lines 31200 | `adult-1.ontario.ei-premium-amount` | 1 123,00 $ | 1 123,07 $ | −0,07 $ |
| Subtotal for non-refundable tax credits (B), ON, Line 33500 | `adult-1.ontario.credit-amounts` | 28 661,00 $ | 28 660,52 $ | +0,48 $ |
| Line 33800 Non-refundable tax credits, ON | `adult-1.ontario.non-refundable-credits` | 1 447,00 $ | 1 447,36 $ | −0,36 $ |
| Tax subtotal before dividend tax credits (A) - (C), ON | `adult-1.ontario.basic-tax` | 4 017,00 $ | 4 017,49 $ | −0,49 $ |
| Ontario provincial surtax | `adult-1.ontario.surtax` | 0,00 $ | 0,00 $ | 0,00 $ |
| Subtotal basic ON tax (zero if negative), Line 42900 | `adult-1.ontario.tax-before-reduction` | 4 017,00 $ | 4 017,49 $ | −0,49 $ |
| Tax reduction - non-refundable, can’t exceed tax prior to reduction | `adult-1.ontario.tax-reduction` | 0,00 $ | 0,00 $ | 0,00 $ |
| ON low income individuals and families tax (LIFT) credit - non-refundable | `adult-1.ontario.lift.credit` | 0,00 $ | 0,00 $ | 0,00 $ |
| Ontario health premium | `adult-1.ontario.health-premium` | 750,00 $ | 750,00 $ | 0,00 $ |
| Provincial or territorial tax (zero if negative), Line 42800 | `adult-1.ontario.tax` | 4 767,00 $ | 4 767,49 $ | −0,49 $ |
| Total federal and ON income taxes | `adult-1.total.income-tax` | 12 691,00 $ | 12 690,81 $ | +0,19 $ |
| CPP & enhanced CPP paid on employment income | `adult-1.cpp.base` + `adult-1.cpp.first-enhancement` + `adult-1.cpp.second-enhancement` | 4 646,00 $ | 4 646,45 $ | −0,45 $ |
| EI paid on employment income | `adult-1.ei.premium` | 1 123,00 $ | 1 123,07 $ | −0,07 $ |
| Total taxes, clawbacks, CPP/EI premiums | `adult-1.total.taxes-and-contributions` | 18 460,00 $ | 18 460,33 $ | −0,33 $ |
| Deduction for enhanced CPP contributions on employment income, 22215, spouse | `adult-2.federal.cpp-enhanced-deduction` | 0,00 $ | 0,00 $ | 0,00 $ |
| Federal tax before non-refundable tax credits (A), Line 40400, spouse | `adult-2.federal.tax-on-taxable-income` | 0,00 $ | 0,00 $ | 0,00 $ |
| Basic personal amount, federal, Line 30000, spouse | `adult-2.federal.basic-personal-amount` | 16 452,00 $ | 16 452,00 $ | 0,00 $ |
| Spouse/equivalent amount, federal, Line 30300, spouse | `adult-2.federal.spouse-amount` | 0,00 $ | 0,00 $ | 0,00 $ |
| Amounts transferred from spouse, federal, Schedule 2 Line 32600, spouse | `adult-2.federal.spouse-transfer` | 0,00 $ | 0,00 $ | 0,00 $ |
| CPP on employment earnings (excluding enhanced CPP), federal, Line 30800, spouse | `adult-2.federal.cpp-base-amount` | 0,00 $ | 0,00 $ | 0,00 $ |
| Employment insurance, federal, Lines 31200, spouse | `adult-2.federal.ei-premium-amount` | 0,00 $ | 0,00 $ | 0,00 $ |
| Canada employment credit amount, Line 31260, spouse | `adult-2.federal.canada-employment-amount` | 0,00 $ | 0,00 $ | 0,00 $ |
| Subtotal for non-refundable tax credits (B), federal, Line 33500, spouse | `adult-2.federal.credit-amounts` | 16 452,00 $ | 16 452,00 $ | 0,00 $ |
| Line 33800 Non-refundable tax credits, federal, spouse | `adult-2.federal.non-refundable-credits` | 2 303,00 $ | 2 303,28 $ | −0,28 $ |
| Subtotal basic federal tax (zero if negative), Line 42900, spouse | `adult-2.federal.basic-tax` | 0,00 $ | 0,00 $ | 0,00 $ |
| Fed Line 42000 Net federal tax, spouse | `adult-2.federal.net-tax` | 0,00 $ | 0,00 $ | 0,00 $ |
| ON tax before non-refundable tax credits (A), Line 40400, spouse | `adult-2.ontario.tax-on-taxable-income` | 0,00 $ | 0,00 $ | 0,00 $ |
| Basic personal amount, ON, Line 30000, spouse | `adult-2.ontario.basic-personal-amount` | 12 989,00 $ | 12 989,00 $ | 0,00 $ |
| Spouse/equivalent amount, ON, Line 30300, spouse | `adult-2.ontario.spouse-amount` | 0,00 $ | 0,00 $ | 0,00 $ |
| Amounts transferred from spouse, ON, Schedule 2 Line 32600, spouse | `adult-2.ontario.spouse-transfer` | 0,00 $ | 0,00 $ | 0,00 $ |
| CPP on employment earnings (excluding enhanced CPP), ON, Line 30800, spouse | `adult-2.ontario.cpp-base-amount` | 0,00 $ | 0,00 $ | 0,00 $ |
| Employment insurance, ON, Lines 31200, spouse | `adult-2.ontario.ei-premium-amount` | 0,00 $ | 0,00 $ | 0,00 $ |
| Subtotal for non-refundable tax credits (B), ON, Line 33500, spouse | `adult-2.ontario.credit-amounts` | 12 989,00 $ | 12 989,00 $ | 0,00 $ |
| Line 33800 Non-refundable tax credits, ON, spouse | `adult-2.ontario.non-refundable-credits` | 656,00 $ | 655,94 $ | +0,06 $ |
| Tax subtotal before dividend tax credits (A) - (C), ON, spouse (1) | `adult-2.ontario.basic-tax` | 656,00 $ | 0,00 $ | +656,00 $ |
| Ontario provincial surtax, spouse | `adult-2.ontario.surtax` | 0,00 $ | 0,00 $ | 0,00 $ |
| Subtotal basic ON tax (zero if negative), Line 42900, spouse | `adult-2.ontario.tax-before-reduction` | 0,00 $ | 0,00 $ | 0,00 $ |
| Tax reduction - non-refundable, can’t exceed tax prior to reduction, spouse | `adult-2.ontario.tax-reduction` | 0,00 $ | 0,00 $ | 0,00 $ |
| ON low income individuals and families tax (LIFT) credit - non-refundable, spouse | `adult-2.ontario.lift.credit` | 0,00 $ | 0,00 $ | 0,00 $ |
| Ontario health premium, spouse | `adult-2.ontario.health-premium` | 0,00 $ | 0,00 $ | 0,00 $ |
| Provincial or territorial tax (zero if negative), Line 42800, spouse | `adult-2.ontario.tax` | 0,00 $ | 0,00 $ | 0,00 $ |
| Total federal and ON income taxes, spouse | `adult-2.total.income-tax` | 0,00 $ | 0,00 $ | 0,00 $ |
| CPP & enhanced CPP paid on employment income, spouse | `adult-2.cpp.base` + `adult-2.cpp.first-enhancement` + `adult-2.cpp.second-enhancement` | 0,00 $ | 0,00 $ | 0,00 $ |
| EI paid on employment income, spouse | `adult-2.ei.premium` | 0,00 $ | 0,00 $ | 0,00 $ |
| Total taxes, clawbacks, CPP/EI premiums, spouse | `adult-2.total.taxes-and-contributions` | 0,00 $ | 0,00 $ | 0,00 $ |
| Total taxes, clawbacks, CPP/EI premiums, taxpayer and spouse | `total.taxes-and-contributions` | 18 460,00 $ | 18 460,33 $ | −0,33 $ |

(1) Le calculateur affiche le sous-total négatif, entre parenthèses (656,00 $ sans son signe) : l'impôt de l'Ontario de l'adulte 2 sur son revenu imposable (0,00 $) moins ses crédits non remboursables de l'Ontario (655,94 $). L'ON428 ne garde pas de négatif (ligne 53, « Ligne 51 moins ligne 52 (si négatif, inscrivez « 0 ») ») : la feuille inscrit 0,00 $, que la ligne suivante du calculateur, « Subtotal basic ON tax (zero if negative) », donne aussi.

## Allocations et crédits remboursables

Partie ajoutée le 2026-11-25 par la tâche 2.12 : les allocations et les crédits remboursables que le foyer reçoit, le premier poste qui s'ajoute à ce qu'il reste au lieu d'en être retranché. Elle remplace, pour ces prestations, la phrase du « Foyer » qui les laissait hors du cas ; les lignes précédentes et leurs relevés ne changent pas. Chaque ligne `benefits.*` est un montant positif ou nul : une réduction se retranche dans le calcul de sa prestation, et `benefits.total` s'ajoute à ce qu'il reste (revenu d'emploi, moins `total.taxes-and-contributions`, plus `benefits.total`). Les prestations d'un couple sont celles du foyer : leurs lignes n'ont pas de préfixe d'adulte (`data/reference-cases/README.md`, « Lignes d'un couple »).

### Formulaires, données et hypothèses

| Formulaire | Source (`data/sources.json`) | Capture |
|---|---|---|
| Annexe 6 de 2025, Allocation canadienne pour les travailleurs (5000-S6) | `cra-t1-annexe-6-2025` | `2026-11-25-cra-t1-annexe-6-2025` |
| Feuille de calcul du CIOCEIF de 2026 pour personnes mariées ou vivant en union de fait | `cra-cioceif-feuille-couples-2026` | `2026-11-25-cra-cioceif-feuille-couples-2026` |

Les données : `data/2026/federal/benefits.json` (préfixe `federal-benefits`), `data/2026/ontario/benefits.json` (`ontario-benefits`), tâches 2.10 et 2.11. La colonne « Données » donne le chemin JSON de chaque valeur dans le fichier que son préfixe nomme.

- **Période** (D6) : les prestations versées de juillet 2026 à juin 2027 se calculent sur le revenu de 2025, pris égal à celui de 2026 du cas (un revenu stable) ; l'ACT est celle de l'année 2026, demandée dans la déclaration de 2026. Le revenu familial net rajusté est la ligne 23600 de la T1 des deux conjoints.
- **Arrondi** : la règle des autres lignes, au cent, la moitié vers le haut. L'ARC verse l'ACEBE par trimestre et la Prestation Trillium par mois, chaque versement tronqué au cent : la feuille garde le montant annuel, et les relevés comparent la somme des versements.
- **ACEBE** (Allocation canadienne pour l'épicerie et les besoins essentiels, l'ancien crédit pour la TPS/TVH) : les montants de juillet 2026 à juin 2027 ; le supplément pour personne seule ne s'applique pas à un couple. Le supplément unique de 2027 du Budget de 2026 n'est pas adopté : il n'est pas dans le cas (décision du mainteneur du 2026-11-25, tâche 2.10).
- **ACT** : l'ACT de base de 2026 hors du Québec, sur l'annexe 6 de 2025 (5000-S6), la plus récente, avec les montants et les taux de 2026 de `data/` au lieu de ceux qu'elle imprime (lignes 17, 19, 21, 24 et 26, et le maximum de 16 386 $ de la ligne 14). Le revenu de travail est le revenu d'emploi de la ligne 1 ; pas de supplément pour personnes handicapées (étape 3), pas de feuillet RC210 (étape 4). Le revenu net rajusté de chaque adulte est sa ligne 23600 (lignes 10 à 12, sans PUGE ni REEI) ; l'adulte 1 demande l'ACT de base de la famille.
- **Loyer** (décision du mainteneur, tâche 2.10) : le foyer paie un loyer annuel de 18 000,00 $ (1 500 $ par mois, `household.annualRent`), le même en 2025, pour son lieu principal de résidence en Ontario. C'est une hypothèse écrite du foyer, comme son revenu, et pas un loyer du marché (les loyers par quartier arrivent en phase 3) : il donne un coût d'habitation de 3 600,00 $, qui rend la composante coûts d'énergie entière (à partir d'un loyer de 1 450 $) et laisse la composante impôts fonciers sous son plafond de 944 $ (atteint à un loyer de 47 200 $). La comparaison ne servira le CIOCEIF qu'avec le poste loyer de la phase 3 (tâche 2.15).
- **CTVO et CIOCEIF** (la Prestation Trillium) : moins de 64 ans, un couple qui vit ensemble (seuil familial, feuille des couples), locataire d'un logement ordinaire, hors du Nord de l'Ontario (aucun crédit pour les coûts d'énergie dans le Nord), hors d'une résidence étudiante et d'un foyer de soins de longue durée, sans impôt foncier ni coût d'énergie sur une réserve.

### Prestations

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `benefits.adjusted-family-net-income` | Revenu familial net rajusté des prestations de l'ARC | aucun : revenu net de la T1 | T1, ligne 23600 des deux conjoints : `adult-1.federal.net-income` + `adult-2.federal.net-income` = 83 873,00 $ + 0,00 $ = 83 873,00 $ | aucune | 83 873,00 $ |
| `benefits.groceries.base-amount` | Montants de base de l'ACEBE | aucun : calcul de l'ARC | 445,00 $ + 445,00 $ (conjoint) = 890,00 $ | `federal-benefits $.groceriesAndEssentialsBenefit.adultAmount`, `federal-benefits $.groceriesAndEssentialsBenefit.spouseAmount` | 890,00 $ |
| `benefits.groceries.single-supplement` | Supplément pour personne seule de l'ACEBE | aucun : calcul de l'ARC | sans objet pour un couple, le supplément est celui d'une personne seule : 0,00 $ | aucune | 0,00 $ |
| `benefits.groceries.reduction` | Réduction de l'ACEBE selon le revenu familial net rajusté | aucun : calcul de l'ARC | (83 873,00 $ − 46 432,00 $, nul si négatif) × 5 % = 1 872,05 $ | `federal-benefits $.groceriesAndEssentialsBenefit.reductionThreshold`, `federal-benefits $.groceriesAndEssentialsBenefit.reductionRate` | 1 872,05 $ |
| `benefits.groceries.benefit` | Allocation canadienne pour l'épicerie et les besoins essentiels (ACEBE) | aucun : calcul de l'ARC | 890,00 $ + 0,00 $ − 1 872,05 $, nul si négatif = 0,00 $ | aucune | 0,00 $ |
| `benefits.workers.working-income` | Revenu de travail familial de l'ACT | Annexe 6, étape 1, partie A, ligne 6 (puis ligne 16) | lignes 5 des colonnes 1 et 2 : 85 000,00 $ + 0,00 $ = 85 000,00 $ | aucune | 85 000,00 $ |
| `benefits.workers.adjusted-net-income` | Revenu familial net rajusté de l'ACT | Annexe 6, étape 1, partie B, ligne 15 (puis ligne 23) | ligne 13 : 83 873,00 $ + 0,00 $ = 83 873,00 $ ; ligne 14, le moins élevé de la colonne 2 (revenu de travail 0,00 $, revenu net 0,00 $) et de 16 714,00 $ : 0,00 $ ; 83 873,00 $ − 0,00 $ = 83 873,00 $ | `federal-benefits $.canadaWorkersBenefit.secondEarnerExemption` | 83 873,00 $ |
| `benefits.workers.phase-in` | ACT de base avant la réduction | Annexe 6, étape 2, lignes 16 à 22 | (85 000,00 $ − 3 000,00 $) × 27 % = 22 140,00 $, au plus 2 869,00 $ : 2 869,00 $ | `federal-benefits $.canadaWorkersBenefit.workingIncomeThreshold`, `federal-benefits $.canadaWorkersBenefit.phaseInRate`, `federal-benefits $.canadaWorkersBenefit.family.maximum` | 2 869,00 $ |
| `benefits.workers.reduction` | Réduction de l'ACT selon le revenu familial net rajusté | Annexe 6, étape 2, lignes 23 à 27 | (83 873,00 $ − 31 251,00 $, nul si négatif) × 15 % = 7 893,30 $ | `federal-benefits $.canadaWorkersBenefit.family.reductionThreshold`, `federal-benefits $.canadaWorkersBenefit.reductionRate` | 7 893,30 $ |
| `benefits.workers.benefit` | Allocation canadienne pour les travailleurs (ACT de base) | Annexe 6, étape 2, ligne 28 (puis T1, ligne 45300) | 2 869,00 $ − 7 893,30 $, nul si négatif = 0,00 $ | aucune | 0,00 $ |
| `benefits.ontario-sales-tax.base-amount` | Crédit de taxe de vente de l'Ontario avant la réduction | aucun : calcul de l'ARC pour l'Ontario | 378,00 $ × 2 adultes = 756,00 $ | `ontario-benefits $.salesTaxCredit.amountPerPerson` | 756,00 $ |
| `benefits.ontario-sales-tax.reduction` | Réduction du CTVO selon le revenu | aucun : calcul de l'ARC pour l'Ontario | (`benefits.adjusted-family-net-income` 83 873,00 $ − 36 309,00 $, nul si négatif) × 4 % = 1 902,56 $ | `ontario-benefits $.salesTaxCredit.familyReductionThreshold`, `ontario-benefits $.salesTaxCredit.reductionRate` | 1 902,56 $ |
| `benefits.ontario-sales-tax.credit` | Crédit de taxe de vente de l'Ontario (CTVO) | aucun : calcul de l'ARC pour l'Ontario | 756,00 $ − 1 902,56 $, nul si négatif = 0,00 $ | aucune | 0,00 $ |
| `benefits.ontario-energy-property.occupancy-cost` | Coût d'habitation du CIOCEIF | Feuille du CIOCEIF, étape 1 | loyer de 2025 (`household.annualRent`) 18 000,00 $ × 20 % = 3 600,00 $ | `ontario-benefits $.energyAndPropertyTaxCredit.rentOccupancyCostRate` | 3 600,00 $ |
| `benefits.ontario-energy-property.energy-component` | Composante coûts d'énergie du CIOCEIF | Feuille du CIOCEIF, étape 2 | le moins élevé de 3 600,00 $ et de 290,00 $ : 290,00 $ | `ontario-benefits $.energyAndPropertyTaxCredit.energyComponentMaximum` | 290,00 $ |
| `benefits.ontario-energy-property.property-tax-component` | Composante impôts fonciers du CIOCEIF | Feuille du CIOCEIF, étape 3 | A = 3 600,00 $ × 10 % = 360,00 $ ; B, le moins élevé de A et de 944,00 $ : 360,00 $ ; C = B + 73,00 $ = 433,00 $ ; le moins élevé de C et de 3 600,00 $ : 433,00 $ | `ontario-benefits $.energyAndPropertyTaxCredit.propertyTaxComponent.occupancyCostRate`, `ontario-benefits $.energyAndPropertyTaxCredit.propertyTaxComponent.occupancyCostRateMaximum`, `ontario-benefits $.energyAndPropertyTaxCredit.propertyTaxComponent.baseAmount` | 433,00 $ |
| `benefits.ontario-energy-property.reduction` | Réduction du CIOCEIF selon le revenu | Feuille du CIOCEIF, étape 4, lignes B et C | (`benefits.adjusted-family-net-income` 83 873,00 $ − 36 309,00 $, nul si négatif) × 2 % = 951,28 $ | `ontario-benefits $.energyAndPropertyTaxCredit.familyReductionThreshold`, `ontario-benefits $.energyAndPropertyTaxCredit.reductionRate` | 951,28 $ |
| `benefits.ontario-energy-property.credit` | Crédit d'impôt de l'Ontario pour les coûts d'énergie et les impôts fonciers (CIOCEIF) | Feuille du CIOCEIF, étape 4, ligne D | 290,00 $ + 433,00 $ − 951,28 $, nul si négatif = 0,00 $ | aucune | 0,00 $ |
| `benefits.total` | Allocations et crédits remboursables reçus | aucun : somme propre au simulateur | `benefits.groceries.benefit` + `benefits.workers.benefit` + `benefits.ontario-sales-tax.credit` + `benefits.ontario-energy-property.credit` = 0,00 $ + 0,00 $ + 0,00 $ + 0,00 $ = 0,00 $ | aucune | 0,00 $ |

### Relevés d'oracle des prestations

Calculateur de prestations pour enfants et familles de l'ARC (`cra-calculateur-prestations-enfants-familles`, autorité A, version du 2026-10-17 affichée sur ses pages), capture `2026-11-25-cra-cfbc-ottawa-couple-85000-0`, prise par le parcours `cra-cfbc` de `tools/capture` : année de base 2025 (versements de juillet 2026 à juin 2027), résident du Canada en Ontario, marié, sans enfant, les deux adultes nés le 1er janvier 1986, sans supplément pour personnes handicapées, le revenu net de la ligne `federal.net-income` de chaque adulte et le revenu d'emploi comme revenu de travail, le loyer de 18 000,00 $, sans impôt foncier, hors du Nord de l'Ontario et d'une résidence étudiante. Le parcours écrit la somme des versements de la période à côté de chaque montant affiché (quatre trimestres de l'ACEBE, douze mois de la Prestation Trillium) ; un montant que le calculateur n'affiche pas vaut zéro.

Chaque prestation a sa comparaison. Les lignes qui la composent (revenus, montants de base, composantes, réductions) n'ont pas de montant dans l'oracle, qui ne donne que la prestation : elles sont couvertes par la comparaison de la prestation qu'elles composent, et `benefits.total` par celles de ses prestations (le total du calculateur n'est pas comparé : il n'est pas la somme de ses rangées annuelles, et le cas n'a pas d'avance de l'ACT).

| Montant de l'oracle | Lignes du cas | Oracle | Feuille | Écart |
|---|---|---|---|---|
| Allocation canadienne pour l’épicerie et les besoins essentiels, montant trimestriel × 4 | `benefits.groceries.benefit` | 0,00 $ | 0,00 $ | 0,00 $ |
| Crédit de taxe de vente de l’Ontario, montant mensuel × 12 | `benefits.ontario-sales-tax.credit` | 0,00 $ | 0,00 $ | 0,00 $ |
| Crédit d’impôt de l’Ontario pour les coûts d’énergie et l’impôt foncier, montant mensuel × 12 | `benefits.ontario-energy-property.credit` | 0,00 $ | 0,00 $ | 0,00 $ |
| Prestation Trillium de l’Ontario, montant mensuel × 12 | `benefits.ontario-sales-tax.credit` + `benefits.ontario-energy-property.credit` | 0,00 $ | 0,00 $ | 0,00 $ |
| Montant annuel de l’AACT (avance de l’Allocation canadienne pour les travailleurs) | `benefits.workers.benefit` | 0,00 $ | 0,00 $ | 0,00 $ |

## Taxes de vente

Partie ajoutée le 2026-11-26 par la tâche 3.8 : les taxes de vente que le foyer paie dans l'année sur un panier de consommation estimé, le même des deux côtés de la rivière, selon la méthode de [`docs/methods/panier.md`](../../methods/panier.md) (décision du mainteneur du 2026-11-26 : ses huit recommandations, retenues telles quelles). À Ottawa, la TVH (`sales-tax.hst`). Ses lignes sont du signe des lignes payées : `sales-tax.total` se retranche de ce qu'il reste au foyer. Elles sont celles du foyer, sans préfixe d'adulte (`data/reference-cases/README.md`, « Lignes des taxes de vente »). Aucune ne suit un formulaire : aucun formulaire du contribuable ne calcule une taxe de vente, et la méthode écrit chaque règle.

### Données et hypothèses

Les données : `data/2026/federal/household-spending.json` (préfixe `household-spending`, le panier, tâche 3.7), `data/2026/federal/sales-tax.json` (`federal-sales-tax`), `data/2026/ontario/sales-tax.json` (`ontario-sales-tax`) et `data/2026/quebec/sales-tax.json` (`quebec-sales-tax`). La colonne « Données » donne le chemin JSON de chaque valeur dans le fichier que son préfixe nomme.

- **Le revenu qui situe le foyer** (méthode, section 4) : le revenu d'emploi brut de ses adultes, 85 000,00 $ + 0,00 $ = 85 000,00 $, le même des deux côtés, sans ses prestations (hypothèse affichée) ; ramené en dollars de 2023 par l'IPC d'ensemble du Canada, moyenne annuelle, de 2023 (157,1) à 2025 (164,2), la dernière année complète publiée (décision 7) : `sales-tax.reference-income`, arrondi au cent.
- **La position dans les quintiles** (décision 3) : le revenu moyen de chaque quintile de l'Enquête canadienne sur le revenu (tableau 11-10-0192-01, familles économiques et personnes hors famille économique, Canada, 2023), la moyenne de ses deux déciles, en dollars de 2024, ramené en dollars de 2023 par l'IPC (157,1 ÷ 160,9), sans arrondi : 22 456,81 $, 51 650,65 $, 83 920,11 $, 129 761,28 $, 263 086,36 $ (affichés au cent). L'unité de l'ECR, la famille économique, n'est pas celle de l'EDM, le ménage (interprétation 3, méthode, section 4).
- **L'interpolation** : 81 324,60 $ se situe entre le revenu moyen du deuxième quintile (51 650,65 $) et celui du troisième quintile (83 920,11 $) ; le poids du second est (81 324,60 $ − 51 650,65 $) ÷ (83 920,11 $ − 51 650,65 $) = 0,919568 (affiché à six décimales, jamais arrondi dans le calcul). Chaque catégorie vaut sa dépense du deuxième quintile plus 0,919568 fois l'écart jusqu'à celle du troisième quintile (Enquête sur les dépenses des ménages de 2023, tableau 11-10-0223-01, Canada, autorité B).
- **La composition** (décision 4 (a)) : un foyer sans enfant ; les vêtements pour enfants et les jouets valent 0, et leur dépense publiée dans un quintile se retranche de leur catégorie mère (méthode, section 7, règle 2). Une cellule supprimée (`F`) reste dans sa catégorie mère, jamais estimée (règle 3).
- **Les aliments achetés au magasin** (décision 4 (b)) : seule leur part taxable entre dans le panier, les boissons gazeuses sucrées, les confiseries et les croustilles du tableau 11-10-0125-01, tous ménages du Canada : 136 $ + 119 $ + 80 $ + 64 $ + 9 $ + 123 $ = 531 $ sur 8 579 $, soit 0,061895 (interprétation 2), appliquée à la dépense de chaque quintile ; le reste est détaxé des deux côtés.
- **Ce que le panier écarte** (méthode, section 3) : le loyer, l'électricité et le chauffage, la garde, tout le transport privé, le transport en commun, les voyages, les impôts et cotisations, l'assurance-vie et les dons ; et chaque catégorie détaxée ou exonérée des deux côtés (méthode, section 6), dont les primes d'assurance et l'immatriculation des véhicules récréatifs, retranchées de leur catégorie mère.
- **Les traitements** (méthode, section 6) : au taux général, la TVH de 13 % à Ottawa, la TPS de 5 % et la TVQ de 9,975 % à Gatineau ; les vêtements pour enfants, avec la remise de la partie provinciale de 8 % de la TVH à Ottawa (5 %), et la TPS et la TVQ à Gatineau ; les livres, avec la même remise à Ottawa, et la TPS seule à Gatineau (la TVQ ne s'y applique pas) ; les autres articles en papier (le papier hygiénique et les mouchoirs), sans TVQ à partir du 15 juillet 2026 : la TVQ s'y applique 195 jours sur 365 (du 1er janvier au 14 juillet).
- **Ce que la méthode suppose** (section 8, hypothèses du poste) : le panier d'un ménage moyen du Canada au même revenu, le même des deux côtés, tout acheté dans la province de résidence ; les dépenses de 2023 indexées par l'IPC d'ensemble, en dollars de 2025.
- **Arrondi** : le revenu de référence arrondi au cent ; chaque catégorie, interpolée sans arrondi ; chaque ligne du panier, la somme exacte des catégories de son traitement en dollars de 2023, multipliée par l'IPC (164,2 ÷ 157,1) et arrondie une fois au cent, la moitié vers le haut ; chaque taxe sur les lignes arrondies du panier, arrondie une fois au cent sur l'année (méthode, section 7, règle 5). Une vraie caisse arrondit la taxe de chaque achat : l'écart se compte en cents.

### Le panier

La dépense de chaque catégorie retenue dans les deux quintiles qui encadrent le foyer, puis celle du foyer, interpolée au poids 0,919568, en dollars de 2023 (affichée au cent) :

| Catégorie de l'EDM | Traitement | Deuxième quintile | Troisième quintile | Dépense du foyer (dollars de 2023) |
|---|---|---|---|---|
| Part taxable des aliments achetés au magasin (`taxableStoreFood`) | au taux général | 7 181 $ × 0,061895 | 7 904 $ × 0,061895 | 485,62 $ |
| Aliments achetés au restaurant (`restaurantFood`) | au taux général | 2 402 $ | 3 213 $ | 3 147,77 $ |
| Communications (`communications`) | au taux général | 2 967 $ | 3 502 $ | 3 458,97 $ |
| Aide domestique et autres services d'entretien ménager (sauf les services de garde) (`domesticHelp`) | au taux général | 91 $ | 107 $ | 105,71 $ |
| Dépenses pour les animaux domestiques (`pets`) | au taux général | 551 $ | 707 $ | 694,45 $ |
| Produits et équipement de nettoyage (`cleaningProducts`) | au taux général | 251 $ | 231 $ | 232,61 $ |
| Papeterie (sauf les fournitures scolaires) (`stationery`) | au taux général | 72 $ | 75 $ | 74,76 $ |
| Autres articles en papier (`otherPaperArticles`) | autres articles en papier | 198 $ | 177 $ | 178,69 $ |
| Articles en plastique et en aluminium (`plasticAndFoilArticles`) | au taux général | 54 $ | 51 $ | 51,24 $ |
| Fournitures et services de jardinage (`gardening`) | au taux général | 304 $ | 281 $ | 282,85 $ |
| Autres accessoires pour la maison (`otherHouseAccessories`) | au taux général | 109 $ | 214 $ | 205,55 $ |
| Ameublement et équipement ménagers (`furnishingsAndEquipment`) | au taux général | 2 404 $ | 3 162 $ | 3 101,03 $ |
| Vêtements et accessoires (`clothingAndAccessories`) | au taux général | 2 076 $ − 203 $ = 1 873 $ | 2 661 $ − 269 $ = 2 392 $ | 2 350,26 $ |
| Vêtements pour enfants (enfants âgés de moins de 14 ans) (`childrensClothing`) | vêtements pour enfants | 0 (foyer sans enfant) | 0 (foyer sans enfant) | 0,00 $ |
| Taxi (inclut les pourboires) (`taxi`) | au taux général | 72 $ | 72 $ | 72,00 $ |
| Autres moyens de transport locaux (`otherLocalTransport`) | au taux général | 27 $ | 43 $ | 41,71 $ |
| Services de transport entre particuliers (`ridesharing`) | au taux général | 71 $ | 111 $ | 107,78 $ |
| Services de déménagement et d'entreposage (`moving`) | au taux général | 69 $ | 136 $ | 130,61 $ |
| Médicaments, produits pharmaceutiques, articles et équipement pour soins de santé sans ordonnance (`nonPrescriptionHealthProducts`) | au taux général | 642 $ | 673 $ | 670,51 $ |
| Soins personnels (`personalCare`) | au taux général | 1 382 $ | 1 672 $ | 1 648,67 $ |
| Matériel de loisirs et services connexes (`recreationEquipment`) | au taux général | 1 072 $ | 1 362 $ − 131 $ = 1 231 $ | 1 218,21 $ |
| Jouets pour enfants (`toys`) | au taux général | supprimée (F) : dans la catégorie mère | 0 (foyer sans enfant) | 0,00 $ |
| Matériel et services de divertissement au foyer (`homeEntertainment`) | au taux général | 236 $ | 292 $ | 287,50 $ |
| Divertissement (`entertainment`) | au taux général | 698 $ | 837 $ | 825,82 $ |
| Fréquentation d'établissements récréatifs et frais pour autres activités récréatives (`recreationFacilities`) | au taux général | 257 $ | 341 $ | 334,24 $ |
| Autres services récréatifs (`otherRecreationServices`) | au taux général | 61 $ | 93 $ | 90,43 $ |
| Véhicules récréatifs et services connexes (`recreationalVehicles`) | au taux général | 486 $ − 40 $ − 16 $ = 430 $ | 697 $ − 51 $ − 23 $ = 623 $ | 607,48 $ |
| Cours et leçons d’intérêt personnel (sauf les cours de conduite) (`personalInterestCourses`) | au taux général | 97 $ | 170 $ | 164,13 $ |
| Manuels et fournitures scolaires (`textbooksAndSupplies`) | au taux général | 81 $ | 127 $ | 123,30 $ |
| Matériel de lecture et autres imprimés (`readingMaterials`) | au taux général | 137 $ − 71 $ = 66 $ | 169 $ − 104 $ = 65 $ | 65,08 $ |
| Livres et livres numériques (sauf les manuels scolaires) (`books`) | livres | 71 $ | 104 $ | 101,35 $ |
| Produits de tabac, boissons alcoolisées et cannabis pour usage non-thérapeutique (`tobaccoAlcoholCannabis`) | au taux général | 1 569 $ | 1 812 $ | 1 792,45 $ |
| Honoraires d'avocat et de notaire non reliés au logement (`legalFees`) | au taux général | 115 $ | 174 $ | 169,25 $ |
| Contributions et cotisations à des clubs sociaux et d'autres organisations (`socialClubs`) | au taux général | 27 $ | 53 $ | 50,91 $ |
| Services funéraires (`funeralServices`) | au taux général | 208 $ | 230 $ | 228,23 $ |
| Adhésion aux magasins de gros/magasins de détails (`warehouseMemberships`) | au taux général | 90 $ | 114 $ | 112,07 $ |

### Lignes

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `sales-tax.reference-income` | Revenu du foyer qui situe son panier, en dollars de 2023 | aucun : méthode du panier (`docs/methods/panier.md`) | 85 000,00 $ × 157,1 ÷ 164,2 = 81 324,60 $, arrondi à 81 324,60 $ | `household-spending $.consumerPriceIndex[0].index`, `household-spending $.consumerPriceIndex[2].index` | 81 324,60 $ |
| `sales-tax.basket.general` | Panier au taux général des deux côtés | aucun : méthode du panier (`docs/methods/panier.md`) | somme des 33 catégories de ce traitement du tableau du panier, 22 931,22 $ (dollars de 2023) × 164,2 ÷ 157,1 = 23 967,57 $, arrondi à 23 967,57 $ | `household-spending` : `$.consumerPriceIndex[0].index`, `$.consumerPriceIndex[1].index`, `$.consumerPriceIndex[2].index`, `$.incomeDeciles[2].meanIncome`, `$.incomeDeciles[3].meanIncome`, `$.incomeDeciles[4].meanIncome`, `$.incomeDeciles[5].meanIncome`, `$.quintiles[1]` et `$.quintiles[2]` (chaque catégorie de ce traitement dans le tableau du panier), `$.storeFood.total` et ses six catégories taxables ; `federal-sales-tax $.taxableStoreFood` (ses six catégories) | 23 967,57 $ |
| `sales-tax.basket.childrens-clothing` | Vêtements pour enfants du panier | aucun : méthode du panier (`docs/methods/panier.md`) | la catégorie de ce traitement du tableau du panier, 0,00 $ (dollars de 2023) × 164,2 ÷ 157,1 = 0,00 $, arrondi à 0,00 $ | aucune : foyer sans enfant, catégorie à 0 | 0,00 $ |
| `sales-tax.basket.books` | Livres du panier | aucun : méthode du panier (`docs/methods/panier.md`) | la catégorie de ce traitement du tableau du panier, 101,35 $ (dollars de 2023) × 164,2 ÷ 157,1 = 105,93 $, arrondi à 105,93 $ | `household-spending` : `$.consumerPriceIndex[0].index`, `$.consumerPriceIndex[1].index`, `$.consumerPriceIndex[2].index`, `$.incomeDeciles[2].meanIncome`, `$.incomeDeciles[3].meanIncome`, `$.incomeDeciles[4].meanIncome`, `$.incomeDeciles[5].meanIncome`, `$.quintiles[1]` et `$.quintiles[2]` (chaque catégorie de ce traitement dans le tableau du panier) | 105,93 $ |
| `sales-tax.basket.other-paper-articles` | Autres articles en papier du panier | aucun : méthode du panier (`docs/methods/panier.md`) | la catégorie de ce traitement du tableau du panier, 178,69 $ (dollars de 2023) × 164,2 ÷ 157,1 = 186,76 $, arrondi à 186,76 $ | `household-spending` : `$.consumerPriceIndex[0].index`, `$.consumerPriceIndex[1].index`, `$.consumerPriceIndex[2].index`, `$.incomeDeciles[2].meanIncome`, `$.incomeDeciles[3].meanIncome`, `$.incomeDeciles[4].meanIncome`, `$.incomeDeciles[5].meanIncome`, `$.quintiles[1]` et `$.quintiles[2]` (chaque catégorie de ce traitement dans le tableau du panier) | 186,76 $ |
| `sales-tax.basket.total` | Panier taxable d'au moins un côté, en dollars de 2025 | aucun : somme propre au simulateur | 23 967,57 $ + 0,00 $ + 105,93 $ + 186,76 $ = 24 260,26 $ | aucune : lignes précédentes | 24 260,26 $ |
| `sales-tax.hst` | TVH sur le panier, remises de l'Ontario déduites | aucun : taux de l'ARC et remises au point de vente de l'Ontario | (23 967,57 $ + 186,76 $ = 24 154,33 $) × 0,13 + (0,00 $ + 105,93 $ = 105,93 $) × (0,13 − 0,08 = 0,05) = 3 145,3594 $, arrondi à 3 145,36 $ | `ontario-sales-tax $.hstRate`, `ontario-sales-tax $.pointOfSaleRebates.books`, `ontario-sales-tax $.pointOfSaleRebates.childrensClothing` | 3 145,36 $ |
| `sales-tax.total` | Taxes de vente de l'année | aucun : somme propre au simulateur | `sales-tax.hst` 3 145,36 $ | aucune : lignes précédentes | 3 145,36 $ |

### Relevés d'oracle des taxes de vente

Aucune ligne des taxes de vente n'a d'oracle, et chacune se vérifie par cette feuille, la méthode et les citations de ses données :

- **Le panier** : aucun calculateur officiel ne donne le panier d'un foyer ; Statistique Canada publie les dépenses moyennes par quintile et par type de ménage (tableaux cités), et chaque ligne du panier en découle par les règles de la section 7 de la méthode, que le tableau du panier montre catégorie par catégorie.
- **Les taxes** : aucun calculateur officiel ne calcule les taxes d'un panier, ni ne connaît les catégories détaxées, les remises au point de vente de l'Ontario ou les mesures propres à la TVQ. La calculatrice de la TPS/TVH de l'ARC (source `arc-taux-tps-tvh`, la page même dont le tableau des taux est cité, capture `2026-11-26-arc-taux-tps-tvh`) ne fait que multiplier un montant saisi par le taux d'une province : la relever sur les lignes du panier comparerait le produit d'un taux cité par un montant de cette feuille à lui-même, sans rien vérifier de la méthode ; elle n'est pas relevée.
- **La confiance** : le panier est d'autorité B, mais sa construction (la répartition de l'ECR pour l'EDM, la correspondance des catégories) est une interprétation 3 : ses lignes restent « À confirmer » jusqu'à la contre-vérification du mainteneur (méthode, « Ce qui reste à confirmer »).
