# Cas de référence 2026 : famille à Ottawa, 125 000 $ et 0 $, deux enfants de 10 et 14 ans

Feuille de calcul du cas `ottawa-family-school-age-125000-0`, écrite à la main avant le code (`docs/architecture.md`, D5). Ses valeurs attendues sont dans [`data/reference-cases/2026/ottawa-family-school-age-125000-0.json`](../../../data/reference-cases/2026/ottawa-family-school-age-125000-0.json), statut `captured` (relevées par un agent, à contre-vérifier par le mainteneur). Le format des cas, les enfants et leur garde, les lignes d'un couple et les identifiants de ligne sont dans [`data/reference-cases/README.md`](../../../data/reference-cases/README.md). Tâche 2.13 de `docs/product/roadmap.md`.

## Foyer

Couple d'Ottawa, mariés ou conjoints de fait qui vivent ensemble toute l'année (ni l'un ni l'autre ne vit seul), deux adultes de moins de 65 ans, locataires ; adulte 1 : un revenu d'emploi de 125 000,00 $ d'un employeur de l'Ontario, lieu de travail à Ottawa toute l'année ; adulte 2 : aucun revenu d'emploi ni aucun autre revenu, sans employeur ni lieu de travail ; deux enfants de 10 et 14 ans au 31 décembre, sans revenu ni frais de garde ; aucune autre déduction ni aucun autre crédit.

## Formulaires et données

Les formulaires de 2026 ne sont pas encore publiés : chaque ligne suit le formulaire de 2025, le plus récent, avec les valeurs de 2026 de `data/`, comme les cas sans enfant. Les numéros de ligne à cinq chiffres sont ceux de la T1 ; une ligne sans ce numéro est celle de la numérotation interne du formulaire.

| Formulaire | Source (`data/sources.json`) | Capture |
|---|---|---|
| Déclaration de revenus et de prestations T1 2025 (5006-R), pour les résidents de l’Ontario | `cra-t1-ontario-2025` | `2026-11-24-cra-t1-ontario-2025` |
| Annexe 8, Cotisations et paiement en trop au Régime de pensions du Canada, T1-2025 (5000-S8) | `cra-t1-annexe-8-2025` | `2026-11-24-cra-t1-annexe-8-2025` |
| Feuille de travail fédérale 2025 (5000-D1) | `cra-t1-feuille-travail-federale-2025` | `2026-11-24-cra-t1-feuille-travail-federale-2025` |
| Formulaire ON428, Impôt de l’Ontario, 2025 (5006-C) | `cra-on428-2025` | `2026-11-24-cra-on428-2025` |
| Annexe ON428-A, Crédit d’impôt pour les personnes et les familles à faible revenu (CIPFR), 2025 (5006-A) | `cra-on428-a-2025` | `2026-11-24-cra-on428-a-2025` |
| Annexe 5, Montants pour époux ou conjoint de fait et les personnes à charge, T1-2025 (5000-S5) | `cra-t1-annexe-5-2025` | `2026-11-25-cra-t1-annexe-5-2025` |
| Annexe 2, Montants fédéraux transférés de votre époux ou conjoint de fait, T1-2025 (5000-S2) | `cra-t1-annexe-2-2025` | `2026-11-25-cra-t1-annexe-2-2025` |
| Annexe ON(S2), Montants provinciaux transférés de votre époux ou conjoint de fait, 2025 (5006-S2) | `cra-on-s2-2025` | `2026-11-25-cra-on-s2-2025` |
| T1-2025 Annexe 6, Allocation canadienne pour les travailleurs (5000-S6) | `cra-t1-annexe-6-2025` | `2026-11-25-cra-t1-annexe-6-2025` |
| Crédit d’impôt de l’Ontario pour les coûts d’énergie et les impôts fonciers (CIOCEIF) pour 2026 : Feuille de calcul pour personnes mariées ou conjoints de fait qui ont ou n’ont pas d’enfants | `cra-cioceif-feuille-couples-2026` | `2026-11-25-cra-cioceif-feuille-couples-2026` |

Les données : `data/2026/federal/benefits.json` (préfixe `federal-benefits`), `data/2026/federal/income-tax.json` (préfixe `federal`), `data/2026/federal/payroll.json` (préfixe `payroll`), `data/2026/ontario/benefits.json` (préfixe `ontario-benefits`), `data/2026/ontario/income-tax.json` (préfixe `ontario`). La colonne « Données » de chaque tableau donne le chemin JSON des valeurs que la ligne utilise, dans le fichier que son préfixe nomme.

## Règles d'arrondi

Celles des cas sans enfant (la feuille de [`ottawa-single-55000`](ottawa-single-55000.md), section « Règle d'arrondi ») : des montants en dollars et en cents, un produit de plus de deux décimales arrondi au cent, la moitié vers le haut, et l'impôt sur le revenu imposable par colonne. Chaque adulte se calcule sur sa propre déclaration ; le couple n'arrondit rien de plus, ses totaux sont des sommes. Les frais de garde d'une place sont son tarif journalier multiplié par ses jours de l'année, au cent.

## Hypothèses et points d'interprétation

- **Les hypothèses des couples sans enfant.** Chaque adulte se calcule sur sa propre déclaration, comme un adulte d'un couple de son côté, et en reprend les hypothèses et les points d'interprétation (la feuille de [`ottawa-couple-85000-0`](ottawa-couple-85000-0.md) : un seul montant pour époux ou conjoint de fait, demandé par l'adulte 1, les montants transférés du conjoint, le CIPFR d'un couple), sauf ce que les enfants changent ci-dessous.
- **Les enfants.** Deux enfants de 10 et 14 ans au 31 décembre 2026, sans revenu, qui vivent toute l'année avec les deux adultes, sans déficience ni garde partagée. L'âge du 31 décembre décide des plafonds de la garde (moins de 7 ans à la fin de l'année pour la T778) et des montants des prestations ; aucun enfant ne change de tranche d'âge des prestations de juillet 2026 à juin 2027.
- **Pas de garde.** Les enfants de 10 et 14 ans vont à l'école et ne sont pas gardés : aucuns frais de garde, aucune déduction de la ligne 21400 ni aucun crédit pour frais de garde, ni ligne `childcare.*`.
- **Réduction d'impôt de l'Ontario** (ON428, lignes 74 à 80, capture `2026-11-24-cra-on428-2025`) : 554 $ par enfant à charge de moins de 19 ans (ligne 75, « nés en 2007 ou après » sur l'ON428 de 2025, `ontario $.taxReduction.dependantChildAmount`, au lieu des 544 $ imprimés sur l'ON428 de 2025), ajoutés aux 300 $ de base avant le facteur 2 (ligne 78), au plus l'impôt de la ligne 73 ; « seule la personne ayant le revenu net le plus élevé peut demander les montants aux lignes 75 et 76 » (ON428, ligne 74) : l'adulte 1, qui les demande ; l'adulte 2 garde la réduction de base.
- **CIPFR et contribution-santé** : les enfants n'y changent rien (tâche 2.9) ; seule la déduction pour frais de garde les baisse, et ce foyer n'en a pas.

## Adulte 1 : cotisations

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `adult-1.cpp.contributory-earnings` | Gains soumis aux cotisations de base et aux premières cotisations supplémentaires au RPC | Annexe 8, partie 3, ligne 7 | le moins élevé de 125 000,00 $ et 74 600,00 $, moins 3 500,00 $ = 71 100,00 $ | `payroll $.cpp.maximumPensionableEarnings`, `payroll $.cpp.basicExemption` | 71 100,00 $ |
| `adult-1.cpp.second-contributory-earnings` | Gains soumis aux deuxièmes cotisations supplémentaires au RPC | Annexe 8, partie 3, ligne 4 | le moins élevé de 125 000,00 $ et 85 000,00 $, moins 74 600,00 $, jamais négatif = 10 400,00 $ | `payroll $.cpp.additionalMaximumPensionableEarnings`, `payroll $.cpp.maximumPensionableEarnings` | 10 400,00 $ |
| `adult-1.cpp.base` | Cotisation de base au RPC | Annexe 8, partie 3, ligne 11 | 71 100,00 $ × 0,0495 = 3 519,45 $ | `payroll $.cpp.baseRate` | 3 519,45 $ |
| `adult-1.cpp.first-enhancement` | Première cotisation supplémentaire au RPC | Annexe 8, partie 3, ligne 12 | 71 100,00 $ × 0,01 = 711,00 $ | `payroll $.cpp.firstEnhancementRate` | 711,00 $ |
| `adult-1.cpp.second-enhancement` | Deuxième cotisation supplémentaire au RPC | Annexe 8, partie 3, ligne 22 | 10 400,00 $ × 0,04 = 416,00 $ | `payroll $.cpp.secondEnhancementRate` | 416,00 $ |
| `adult-1.ei.insurable-earnings` | Rémunération assurable | T1, 31200 (case 24 du T4) | le moins élevé de 125 000,00 $ et 68 900,00 $ = 68 900,00 $ | `payroll $.ei.maximumInsurableEarnings` | 68 900,00 $ |
| `adult-1.ei.premium` | Cotisation de l'employé à l'assurance-emploi | T1, 31200 (case 18 du T4) | 68 900,00 $ × 0,0163 = 1 123,07 $ | `payroll $.ei.employeeRate` | 1 123,07 $ |

## Adulte 1 : impôt fédéral

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `adult-1.federal.employment-income` | Revenus d'emploi | T1, 10100 | revenu d'emploi brut, case 14 du T4 : 125 000,00 $ | aucune : lignes précédentes | 125 000,00 $ |
| `adult-1.federal.cpp-enhanced-deduction` | Déduction pour les cotisations bonifiées au RPC | T1, 22215 | `cpp.first-enhancement` 711,00 $ + `cpp.second-enhancement` 416,00 $ = 1 127,00 $ | `payroll $.cpp.taxTreatment.deductionRate`, `payroll $.cpp.taxTreatment.secondEnhancementDeductedShare` | 1 127,00 $ |
| `adult-1.federal.net-income` | Revenu net | T1, 23600 | 125 000,00 $ − 1 127,00 $ = 123 873,00 $ (aucune autre déduction) | aucune : lignes précédentes | 123 873,00 $ |
| `adult-1.federal.taxable-income` | Revenu imposable | T1, 26000 | ligne 23600, aucune déduction de l'étape 4 : 123 873,00 $ | aucune : lignes précédentes | 123 873,00 $ |
| `adult-1.federal.tax-on-taxable-income` | Impôt fédéral sur le revenu imposable | T1, étape 5, partie A, ligne 76 (puis 40400) | colonne 3 : constante 20 190,23 $ (impôt des tranches inférieures, 58523 × 0,14 + 58522 × 0,205 = 20190,23, au cent) + (123 873,00 $ − 117 045,00 $) × 0,26 = 1775,28, arrondi à 1 775,28 $ ; total 21 965,51 $ | `federal $.brackets[0].rate`, `federal $.brackets[0].upTo`, `federal $.brackets[1].rate`, `federal $.brackets[1].upTo`, `federal $.brackets[2].rate`, `federal $.brackets[2].upTo` | 21 965,51 $ |
| `adult-1.federal.basic-personal-amount` | Montant personnel de base | T1, 30000 | ligne 23600 (123 873,00 $) de 181 440,00 $ ou moins : maximum 16 452,00 $ | `federal $.basicPersonalAmount.maximum`, `federal $.basicPersonalAmount.minimum`, `federal $.basicPersonalAmount.reductionStartsAbove`, `federal $.basicPersonalAmount.reductionEndsAt` | 16 452,00 $ |
| `adult-1.federal.spouse-amount` | Montant pour époux ou conjoint de fait | Annexe 5, lignes 1 à 5 (puis T1, 30300) | annexe 5, lignes 1 à 5 : 16 452,00 $ (ligne 30000 du demandeur) − revenu net du conjoint 0,00 $, jamais négatif = 16 452,00 $ | `federal $.spouseAmount.maximum`, `federal $.spouseAmount.minimum`, `federal $.basicPersonalAmount.reductionStartsAbove`, `federal $.basicPersonalAmount.reductionEndsAt` | 16 452,00 $ |
| `adult-1.federal.cpp-base-amount` | Cotisations de base au RPC pour les revenus d'emploi | T1, 30800 | cotisation de base requise : `cpp.base` = 3 519,45 $ | `payroll $.cpp.taxTreatment.creditRate` | 3 519,45 $ |
| `adult-1.federal.ei-premium-amount` | Cotisations à l'assurance-emploi | T1, 31200 | case 18 du T4 : `ei.premium` = 1 123,07 $ | aucune : lignes précédentes | 1 123,07 $ |
| `adult-1.federal.canada-employment-amount` | Montant canadien pour emploi | T1, 31260 | le moins élevé de 1 501,00 $ et de la ligne 10100 (125 000,00 $) = 1 501,00 $ | `federal $.canadaEmploymentAmount` | 1 501,00 $ |
| `adult-1.federal.spouse-transfer` | Montants transférés de l'époux ou conjoint de fait | Annexe 2, lignes 1 à 13 (puis T1, 32600) | annexe 2 : aucun montant transférable du conjoint = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-1.federal.credit-amounts` | Total des montants des crédits non remboursables | T1, 33500 | 16 452,00 $ + 16 452,00 $ + 3 519,45 $ + 1 123,07 $ + 1 501,00 $ + 0,00 $ = 39 047,52 $ | aucune : lignes précédentes | 39 047,52 $ |
| `adult-1.federal.non-refundable-credits` | Crédits d'impôt non remboursables fédéraux | T1, 33800 (puis 35000) | 39 047,52 $ × 0,14 = 5466,6528, arrondi à 5 466,65 $ | `federal $.nonRefundableCreditRate` | 5 466,65 $ |
| `adult-1.federal.basic-tax` | Impôt fédéral de base | T1, 42900 | 21 965,51 $ − 5 466,65 $, jamais négatif = 16 498,86 $ | aucune : lignes précédentes | 16 498,86 $ |
| `adult-1.federal.net-tax` | Impôt fédéral net | T1, 42000 | aucun crédit des lignes 40500 à 41800 : 16 498,86 $ | aucune : lignes précédentes | 16 498,86 $ |

## Adulte 1 : impôt de l'Ontario

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `adult-1.ontario.tax-on-taxable-income` | Impôt de l'Ontario sur le revenu imposable | ON428, partie A, ligne 8 (puis 51) | colonne 3 : constante 7 652,80 $ (impôt des tranches inférieures, 53891 × 0,0505 + 53894 × 0,0915 = 7652,7965, au cent) + (123 873,00 $ − 107 785,00 $) × 0,1116 = 1795,4208, arrondi à 1 795,42 $ ; total 9 448,22 $ | `ontario $.brackets[0].rate`, `ontario $.brackets[0].upTo`, `ontario $.brackets[1].rate`, `ontario $.brackets[1].upTo`, `ontario $.brackets[2].rate`, `ontario $.brackets[2].upTo` | 9 448,22 $ |
| `adult-1.ontario.basic-personal-amount` | Montant personnel de base de l'Ontario | ON428, 58040 (ligne 9) | montant de 2026 : 12 989,00 $ | `ontario $.basicPersonalAmount` | 12 989,00 $ |
| `adult-1.ontario.spouse-amount` | Montant pour époux ou conjoint de fait de l'Ontario | ON428, 58120 (lignes 11 à 13) | lignes 11 à 13 : 12 132,00 $ − revenu net du conjoint 0,00 $, jamais négatif, au plus 11 029,00 $ = 11 029,00 $ | `ontario $.spouseAmount.baseAmount`, `ontario $.spouseAmount.maximum` | 11 029,00 $ |
| `adult-1.ontario.cpp-base-amount` | Cotisations de base au RPC | ON428, 58240 (ligne 19) | ligne 30800 de la T1 : 3 519,45 $ | `payroll $.cpp.taxTreatment.creditRate` | 3 519,45 $ |
| `adult-1.ontario.ei-premium-amount` | Cotisations à l'assurance-emploi | ON428, 58300 (ligne 21) | ligne 31200 de la T1 : 1 123,07 $ | aucune : lignes précédentes | 1 123,07 $ |
| `adult-1.ontario.spouse-transfer` | Montants transférés de l'époux ou conjoint de fait de l'Ontario | Annexe ON(S2), lignes 1 à 11 (puis ON428, 58640, ligne 34) | annexe ON(S2) : aucun montant transférable du conjoint = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-1.ontario.credit-amounts` | Total des montants des crédits non remboursables de l'Ontario | ON428, 58800 (ligne 44) | 12 989,00 $ + 11 029,00 $ + 3 519,45 $ + 1 123,07 $ + 0,00 $ = 28 660,52 $ | aucune : lignes précédentes | 28 660,52 $ |
| `adult-1.ontario.non-refundable-credits` | Crédits d'impôt non remboursables de l'Ontario | ON428, 58840 (ligne 46), puis 61500 (ligne 50) | 28 660,52 $ × 0,0505 = 1447,35626, arrondi à 1 447,36 $ | `ontario $.nonRefundableCreditRate` | 1 447,36 $ |
| `adult-1.ontario.basic-tax` | Impôt de l'Ontario après les crédits non remboursables | ON428, partie C, ligne 53 (puis 61, 62 et 65) | 9 448,22 $ − 1 447,36 $, jamais négatif = 8 000,86 $ | aucune : lignes précédentes | 8 000,86 $ |
| `adult-1.ontario.surtax` | Surtaxe de l'Ontario | ON428, partie C, lignes 66 à 68 | (8 000,86 $ − 5 818,00 $) × 0,2 + (8 000,86 $ − 7 446,00 $, nul si négatif) × 0,36 = 636,32 $ | `ontario $.surtax[0].threshold`, `ontario $.surtax[0].rate`, `ontario $.surtax[1].threshold`, `ontario $.surtax[1].rate` | 636,32 $ |
| `adult-1.ontario.tax-before-reduction` | Impôt de l'Ontario avant la réduction | ON428, partie C, ligne 69 (puis 71 et 73) | 8 000,86 $ + 636,32 $ = 8 637,18 $ | aucune : lignes précédentes | 8 637,18 $ |
| `adult-1.ontario.tax-reduction` | Réduction de l'impôt de l'Ontario | ON428, partie C, lignes 74 à 80 | lignes 74 à 77 : 300,00 $ + 2 enfants à charge × 554,00 $ = 1 408,00 $ ; ligne 78 : × 2 = 2 816,00 $ ; ligne 80 : 2 816,00 $ − la ligne 73 (8 637,18 $), jamais négatif = 0,00 $ | `ontario $.taxReduction.basicAmount`, `ontario $.taxReduction.multiplier`, `ontario $.taxReduction.dependantChildAmount` | 0,00 $ |
| `adult-1.ontario.tax-after-reduction` | Impôt de l'Ontario après la réduction | ON428, partie C, ligne 81 (puis 83 et 84) | 8 637,18 $ − 0,00 $ = 8 637,18 $ | aucune : lignes précédentes | 8 637,18 $ |
| `adult-1.ontario.lift.maximum` | Crédit maximal admissible (CIPFR) | ON428-A, ligne 5 (puis 29) | lignes 1 à 5 : 125 000,00 $ × 0,0505 = 6 312,50 $, maximum 875,00 $ : 875,00 $ | `ontario $.lowIncomeTaxCredit.maximum`, `ontario $.lowIncomeTaxCredit.employmentIncomeRate` | 875,00 $ |
| `adult-1.ontario.lift.adjusted-net-income` | Revenu net rajusté (CIPFR) | ON428-A, ligne 13 (puis 30 et 33) | ligne 23600 (123 873,00 $), lignes 7, 8, 10 et 11 nulles : 123 873,00 $ | aucune : lignes précédentes | 123 873,00 $ |
| `adult-1.ontario.lift.family-adjusted-net-income` | Revenu net familial rajusté (CIPFR) | ON428-A, partie B, ligne 35 | ligne 35 : revenu net rajusté des deux conjoints = 123 873,00 $ | aucune : lignes précédentes | 123 873,00 $ |
| `adult-1.ontario.lift.reduction` | Réduction du crédit selon le revenu (CIPFR) | ON428-A, partie B, ligne 40 | ligne 40 : le plus élevé de (123 873,00 $ − 32 500,00 $, nul si négatif) × 0,05 = 4 568,65 $ et de (123 873,00 $ − 65 000,00 $, nul si négatif) × 0,05 = 2 943,65 $ : 4 568,65 $ | `ontario $.lowIncomeTaxCredit.individualThreshold`, `ontario $.lowIncomeTaxCredit.familyThreshold`, `ontario $.lowIncomeTaxCredit.reductionRate` | 4 568,65 $ |
| `adult-1.ontario.lift.credit` | Crédit d'impôt pour les personnes et les familles à faible revenu | ON428-A, partie B, ligne 41 (puis ON428, 62140, ligne 85) | 875,00 $ − 4 568,65 $, jamais négatif = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-1.ontario.tax-after-lift` | Impôt de l'Ontario après le CIPFR | ON428, partie C, ligne 86 (puis 88) | 8 637,18 $ − 0,00 $, jamais négatif = 8 637,18 $ | aucune : lignes précédentes | 8 637,18 $ |
| `adult-1.ontario.health-premium` | Contribution-santé de l'Ontario | ON428, partie C, ligne 89 et sa grille | palier de plus de 72 000,00 $ : le moins élevé de 750,00 $ et de 600,00 $ + (123 873,00 $ − 72 000,00 $) × 0,25 = 13 568,25 $ : 750,00 $ | `ontario $.healthPremium[3].threshold`, `ontario $.healthPremium[3].base`, `ontario $.healthPremium[3].rate`, `ontario $.healthPremium[3].maximum` | 750,00 $ |
| `adult-1.ontario.tax` | Impôt de l'Ontario | ON428, partie C, ligne 90 (puis T1, 42800) | 8 637,18 $ + 750,00 $ = 9 387,18 $ | aucune : lignes précédentes | 9 387,18 $ |

## Adulte 1 : total

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `adult-1.total.contributions` | Cotisations retenues (RPC et AE) | aucun : somme propre au simulateur | `cpp.base` 3 519,45 $ + `cpp.first-enhancement` 711,00 $ + `cpp.second-enhancement` 416,00 $ + `ei.premium` 1 123,07 $ = 5 769,52 $ | aucune : lignes précédentes | 5 769,52 $ |
| `adult-1.total.income-tax` | Impôt fédéral net et impôt de l'Ontario | T1, 43500 | `federal.net-tax` 16 498,86 $ + `ontario.tax` 9 387,18 $ = 25 886,04 $ | aucune : lignes précédentes | 25 886,04 $ |
| `adult-1.total.taxes-and-contributions` | Impôts et cotisations | aucun : somme propre au simulateur | 5 769,52 $ + 25 886,04 $ = 31 655,56 $ | aucune : lignes précédentes | 31 655,56 $ |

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
| `adult-2.federal.employment-income` | Revenus d'emploi | T1, 10100 | revenu d'emploi brut, case 14 du T4 : 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-2.federal.cpp-enhanced-deduction` | Déduction pour les cotisations bonifiées au RPC | T1, 22215 | `cpp.first-enhancement` 0,00 $ + `cpp.second-enhancement` 0,00 $ = 0,00 $ | `payroll $.cpp.taxTreatment.deductionRate`, `payroll $.cpp.taxTreatment.secondEnhancementDeductedShare` | 0,00 $ |
| `adult-2.federal.net-income` | Revenu net | T1, 23600 | 0,00 $ − 0,00 $ = 0,00 $ (aucune autre déduction) | aucune : lignes précédentes | 0,00 $ |
| `adult-2.federal.taxable-income` | Revenu imposable | T1, 26000 | ligne 23600, aucune déduction de l'étape 4 : 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-2.federal.tax-on-taxable-income` | Impôt fédéral sur le revenu imposable | T1, étape 5, partie A, ligne 76 (puis 40400) | 0,00 $ × 0,14 = 0,00 $ | `federal $.brackets[0].rate`, `federal $.brackets[0].upTo` | 0,00 $ |
| `adult-2.federal.basic-personal-amount` | Montant personnel de base | T1, 30000 | ligne 23600 (0,00 $) de 181 440,00 $ ou moins : maximum 16 452,00 $ | `federal $.basicPersonalAmount.maximum`, `federal $.basicPersonalAmount.minimum`, `federal $.basicPersonalAmount.reductionStartsAbove`, `federal $.basicPersonalAmount.reductionEndsAt` | 16 452,00 $ |
| `adult-2.federal.spouse-amount` | Montant pour époux ou conjoint de fait | Annexe 5, lignes 1 à 5 (puis T1, 30300) | l'adulte 1 demande le montant pour époux ou conjoint de fait : 0,00 $ | `federal $.spouseAmount.maximum`, `federal $.spouseAmount.minimum`, `federal $.basicPersonalAmount.reductionStartsAbove`, `federal $.basicPersonalAmount.reductionEndsAt` | 0,00 $ |
| `adult-2.federal.cpp-base-amount` | Cotisations de base au RPC pour les revenus d'emploi | T1, 30800 | cotisation de base requise : `cpp.base` = 0,00 $ | `payroll $.cpp.taxTreatment.creditRate` | 0,00 $ |
| `adult-2.federal.ei-premium-amount` | Cotisations à l'assurance-emploi | T1, 31200 | case 18 du T4 : `ei.premium` = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-2.federal.canada-employment-amount` | Montant canadien pour emploi | T1, 31260 | le moins élevé de 1 501,00 $ et de la ligne 10100 (0,00 $) = 0,00 $ | `federal $.canadaEmploymentAmount` | 0,00 $ |
| `adult-2.federal.spouse-transfer` | Montants transférés de l'époux ou conjoint de fait | Annexe 2, lignes 1 à 13 (puis T1, 32600) | annexe 2 : aucun montant transférable du conjoint = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-2.federal.credit-amounts` | Total des montants des crédits non remboursables | T1, 33500 | 16 452,00 $ + 0,00 $ + 0,00 $ + 0,00 $ + 0,00 $ + 0,00 $ = 16 452,00 $ | aucune : lignes précédentes | 16 452,00 $ |
| `adult-2.federal.non-refundable-credits` | Crédits d'impôt non remboursables fédéraux | T1, 33800 (puis 35000) | 16 452,00 $ × 0,14 = 2303,28, arrondi à 2 303,28 $ | `federal $.nonRefundableCreditRate` | 2 303,28 $ |
| `adult-2.federal.basic-tax` | Impôt fédéral de base | T1, 42900 | 0,00 $ − 2 303,28 $, jamais négatif = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-2.federal.net-tax` | Impôt fédéral net | T1, 42000 | aucun crédit des lignes 40500 à 41800 : 0,00 $ | aucune : lignes précédentes | 0,00 $ |

## Adulte 2 : impôt de l'Ontario

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `adult-2.ontario.tax-on-taxable-income` | Impôt de l'Ontario sur le revenu imposable | ON428, partie A, ligne 8 (puis 51) | 0,00 $ × 0,0505 = 0,00 $ | `ontario $.brackets[0].rate`, `ontario $.brackets[0].upTo` | 0,00 $ |
| `adult-2.ontario.basic-personal-amount` | Montant personnel de base de l'Ontario | ON428, 58040 (ligne 9) | montant de 2026 : 12 989,00 $ | `ontario $.basicPersonalAmount` | 12 989,00 $ |
| `adult-2.ontario.spouse-amount` | Montant pour époux ou conjoint de fait de l'Ontario | ON428, 58120 (lignes 11 à 13) | l'adulte 1 demande le montant pour époux ou conjoint de fait : 0,00 $ | `ontario $.spouseAmount.baseAmount`, `ontario $.spouseAmount.maximum` | 0,00 $ |
| `adult-2.ontario.cpp-base-amount` | Cotisations de base au RPC | ON428, 58240 (ligne 19) | ligne 30800 de la T1 : 0,00 $ | `payroll $.cpp.taxTreatment.creditRate` | 0,00 $ |
| `adult-2.ontario.ei-premium-amount` | Cotisations à l'assurance-emploi | ON428, 58300 (ligne 21) | ligne 31200 de la T1 : 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-2.ontario.spouse-transfer` | Montants transférés de l'époux ou conjoint de fait de l'Ontario | Annexe ON(S2), lignes 1 à 11 (puis ON428, 58640, ligne 34) | annexe ON(S2) : aucun montant transférable du conjoint = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-2.ontario.credit-amounts` | Total des montants des crédits non remboursables de l'Ontario | ON428, 58800 (ligne 44) | 12 989,00 $ + 0,00 $ + 0,00 $ + 0,00 $ + 0,00 $ = 12 989,00 $ | aucune : lignes précédentes | 12 989,00 $ |
| `adult-2.ontario.non-refundable-credits` | Crédits d'impôt non remboursables de l'Ontario | ON428, 58840 (ligne 46), puis 61500 (ligne 50) | 12 989,00 $ × 0,0505 = 655,9445, arrondi à 655,94 $ | `ontario $.nonRefundableCreditRate` | 655,94 $ |
| `adult-2.ontario.basic-tax` | Impôt de l'Ontario après les crédits non remboursables | ON428, partie C, ligne 53 (puis 61, 62 et 65) | 0,00 $ − 655,94 $, jamais négatif = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-2.ontario.surtax` | Surtaxe de l'Ontario | ON428, partie C, lignes 66 à 68 | ligne 65 (0,00 $) de 5 818,00 $ ou moins : 0,00 $ | `ontario $.surtax[0].threshold`, `ontario $.surtax[0].rate`, `ontario $.surtax[1].threshold`, `ontario $.surtax[1].rate` | 0,00 $ |
| `adult-2.ontario.tax-before-reduction` | Impôt de l'Ontario avant la réduction | ON428, partie C, ligne 69 (puis 71 et 73) | 0,00 $ + 0,00 $ = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-2.ontario.tax-reduction` | Réduction de l'impôt de l'Ontario | ON428, partie C, lignes 74 à 80 | les lignes 75 et 76 sont demandées par l'adulte 1, au revenu net le plus élevé (ON428, ligne 74) ; ligne 73 nulle : l'ON428 fait inscrire 0 à la ligne 80 = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-2.ontario.tax-after-reduction` | Impôt de l'Ontario après la réduction | ON428, partie C, ligne 81 (puis 83 et 84) | 0,00 $ − 0,00 $ = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-2.ontario.lift.maximum` | Crédit maximal admissible (CIPFR) | ON428-A, ligne 5 (puis 29) | lignes 1 à 5 : 0,00 $ × 0,0505 = 0,00 $, maximum 875,00 $ : 0,00 $ | `ontario $.lowIncomeTaxCredit.maximum`, `ontario $.lowIncomeTaxCredit.employmentIncomeRate` | 0,00 $ |
| `adult-2.ontario.lift.adjusted-net-income` | Revenu net rajusté (CIPFR) | ON428-A, ligne 13 (puis 30 et 33) | ligne 23600 (0,00 $), lignes 7, 8, 10 et 11 nulles : 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-2.ontario.lift.family-adjusted-net-income` | Revenu net familial rajusté (CIPFR) | ON428-A, partie B, ligne 35 | ligne 35 : revenu net rajusté des deux conjoints = 123 873,00 $ | aucune : lignes précédentes | 123 873,00 $ |
| `adult-2.ontario.lift.reduction` | Réduction du crédit selon le revenu (CIPFR) | ON428-A, partie B, ligne 40 | ligne 40 : le plus élevé de (0,00 $ − 32 500,00 $, nul si négatif) × 0,05 = 0,00 $ et de (123 873,00 $ − 65 000,00 $, nul si négatif) × 0,05 = 2 943,65 $ : 2 943,65 $ | `ontario $.lowIncomeTaxCredit.individualThreshold`, `ontario $.lowIncomeTaxCredit.familyThreshold`, `ontario $.lowIncomeTaxCredit.reductionRate` | 2 943,65 $ |
| `adult-2.ontario.lift.credit` | Crédit d'impôt pour les personnes et les familles à faible revenu | ON428-A, partie B, ligne 41 (puis ON428, 62140, ligne 85) | 0,00 $ − 2 943,65 $, jamais négatif = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-2.ontario.tax-after-lift` | Impôt de l'Ontario après le CIPFR | ON428, partie C, ligne 86 (puis 88) | 0,00 $ − 0,00 $, jamais négatif = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-2.ontario.health-premium` | Contribution-santé de l'Ontario | ON428, partie C, ligne 89 et sa grille | revenu imposable de 0,00 $, de 20 000,00 $ ou moins : 0,00 $ | `ontario $.healthPremium[0].threshold` | 0,00 $ |
| `adult-2.ontario.tax` | Impôt de l'Ontario | ON428, partie C, ligne 90 (puis T1, 42800) | 0,00 $ + 0,00 $ = 0,00 $ | aucune : lignes précédentes | 0,00 $ |

## Adulte 2 : total

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `adult-2.total.contributions` | Cotisations retenues (RPC et AE) | aucun : somme propre au simulateur | `cpp.base` 0,00 $ + `cpp.first-enhancement` 0,00 $ + `cpp.second-enhancement` 0,00 $ + `ei.premium` 0,00 $ = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-2.total.income-tax` | Impôt fédéral net et impôt de l'Ontario | T1, 43500 | `federal.net-tax` 0,00 $ + `ontario.tax` 0,00 $ = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-2.total.taxes-and-contributions` | Impôts et cotisations | aucun : somme propre au simulateur | 0,00 $ + 0,00 $ = 0,00 $ | aucune : lignes précédentes | 0,00 $ |

## Total du couple

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `total.contributions` | Cotisations du couple | aucun : somme propre au simulateur | `adult-1.total.contributions` 5 769,52 $ + `adult-2.total.contributions` 0,00 $ = 5 769,52 $ | aucune : lignes précédentes | 5 769,52 $ |
| `total.income-tax` | Impôts sur le revenu du couple | aucun : somme propre au simulateur | `adult-1.total.income-tax` 25 886,04 $ + `adult-2.total.income-tax` 0,00 $ = 25 886,04 $ | aucune : lignes précédentes | 25 886,04 $ |
| `total.taxes-and-contributions` | Impôts et cotisations du couple | aucun : somme propre au simulateur | 5 769,52 $ + 25 886,04 $ = 31 655,56 $ | aucune : lignes précédentes | 31 655,56 $ |

## Impôts et cotisations

Total « impôts et cotisations » du couple : **31 655,56 $**, soit les impôts sur le revenu (25 886,04 $) et les cotisations (5 769,52 $) ; l'adulte 1 en paie 31 655,56 $, l'adulte 2 0,00 $.

## Garde des enfants

Les enfants de 10 et 14 ans ne sont pas gardés : le cas n'a aucune ligne `childcare.*`, et aucune déduction pour frais de garde.

## Allocations et crédits remboursables

Les allocations et les crédits remboursables que le foyer reçoit pour la période de juillet 2026 à juin 2027, calculés sur le revenu de l'année de base pris égal à celui du cas (D6), sauf la prime au travail, celle de l'année 2026. Chaque ligne `benefits.*` est positive ou nulle, et `benefits.total` s'ajoute à ce qu'il reste : revenu d'emploi, moins `total.taxes-and-contributions` et `childcare.total`, plus `benefits.total`. Les prestations d'un couple sont celles du foyer : leurs lignes n'ont pas de préfixe d'adulte.

- **Allocation canadienne pour enfants** (ACE, `federal-benefits $.canadaChildBenefit`) : le montant maximal de chaque enfant selon son âge (moins de 6 ans ou de 6 à 17 ans), moins la réduction selon le revenu familial net rajusté et le nombre d'enfants, à deux taux au-delà de ses deux seuils ; calcul de l'ARC, sans formulaire du contribuable.
- **ACEBE d'un couple** : le montant des deux adultes et un montant par enfant de moins de 19 ans, sans supplément pour personne seule.
- **ACT d'une famille** : les montants des familles, le revenu de travail des deux conjoints et l'exemption du revenu de travail du conjoint au revenu le plus bas (annexe 6, lignes 13 et 14).
- **Prestation ontarienne pour enfants** (POE, `ontario-benefits $.ontarioChildBenefit`) : un montant par enfant de moins de 18 ans, moins 8 % du revenu familial net rajusté au-delà du seuil, quel que soit le nombre d'enfants ; calcul de l'ARC pour l'Ontario.
- **Prestation Trillium de l'Ontario** : le crédit de taxe de vente compte chaque personne du foyer, adultes et enfants ; le CIOCEIF suit la feuille des couples, comme les couples sans enfant.

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `benefits.adjusted-family-net-income` | Revenu familial net rajusté des prestations de l'ARC | aucun : revenu net de la T1 | 123 873,00 $ + 0,00 $ = 123 873,00 $ | aucune : lignes précédentes | 123 873,00 $ |
| `benefits.canada-child.base-amount` | Montant maximal de l'Allocation canadienne pour enfants (ACE), selon l'âge des enfants (familles) | aucun : calcul de l'ARC | 2 enfants de 6 à 17 ans × 6 883,00 $ = 13 766,00 $ | `federal-benefits $.canadaChildBenefit.maximumPerChild6To17` | 13 766,00 $ |
| `benefits.canada-child.reduction` | Réduction de l'ACE selon le revenu familial net rajusté et le nombre d'enfants | aucun : calcul de l'ARC | 2 enfants, revenu au-delà de 82 847,00 $ : 6 022,00 $ + (123 873,00 $ − 82 847,00 $) × 0,057 = 8 360,48 $ | `federal-benefits $.canadaChildBenefit.secondReductionThreshold`, `federal-benefits $.canadaChildBenefit.reductions[1].secondBaseAmount`, `federal-benefits $.canadaChildBenefit.reductions[1].secondRate` | 8 360,48 $ |
| `benefits.canada-child.benefit` | Allocation canadienne pour enfants | aucun : calcul de l'ARC | 13 766,00 $ − 8 360,48 $, jamais négatif = 5 405,52 $ | aucune : lignes précédentes | 5 405,52 $ |
| `benefits.groceries.base-amount` | Montants de base de l'ACEBE | aucun : calcul de l'ARC | 445,00 $ pour l'adulte + 445,00 $ pour le conjoint = 890,00 $ | `federal-benefits $.groceriesAndEssentialsBenefit.adultAmount`, `federal-benefits $.groceriesAndEssentialsBenefit.spouseAmount` | 890,00 $ |
| `benefits.groceries.child-amount` | Montants pour enfants de l'ACEBE (familles ; le premier enfant d'un parent seul au montant d'un conjoint) | aucun : calcul de l'ARC | 2 enfants de moins de 19 ans × 234,00 $ = 468,00 $ | `federal-benefits $.groceriesAndEssentialsBenefit.childAmount` | 468,00 $ |
| `benefits.groceries.single-supplement` | Supplément pour personne seule de l'ACEBE | aucun : calcul de l'ARC | couple : aucun supplément pour personne seule = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `benefits.groceries.reduction` | Réduction de l'ACEBE selon le revenu familial net rajusté | aucun : calcul de l'ARC | (123 873,00 $ − 46 432,00 $, nul si négatif) × 0,05 = 3 872,05 $ | `federal-benefits $.groceriesAndEssentialsBenefit.reductionThreshold`, `federal-benefits $.groceriesAndEssentialsBenefit.reductionRate` | 3 872,05 $ |
| `benefits.groceries.benefit` | Allocation canadienne pour l'épicerie et les besoins essentiels (ACEBE) | aucun : calcul de l'ARC | 890,00 $ + 468,00 $ + 0,00 $ − 3 872,05 $, jamais négatif = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `benefits.workers.working-income` | Revenu de travail familial de l'ACT | Annexe 6, étape 1, partie A, ligne 6 (puis ligne 16) | 125 000,00 $ + 0,00 $ = 125 000,00 $ | aucune : lignes précédentes | 125 000,00 $ |
| `benefits.workers.adjusted-net-income` | Revenu familial net rajusté de l'ACT | Annexe 6, étape 1, partie B, ligne 15 (puis ligne 23) | ligne 13 : 123 873,00 $ + 0,00 $ = 123 873,00 $ ; ligne 14, le moins élevé de la colonne 2 (revenu de travail 0,00 $, revenu net 0,00 $) et de 16 714,00 $ : 0,00 $ ; 123 873,00 $ − 0,00 $ = 123 873,00 $ | `federal-benefits $.canadaWorkersBenefit.secondEarnerExemption` | 123 873,00 $ |
| `benefits.workers.phase-in` | ACT de base avant la réduction | Annexe 6, étape 2, lignes 16 à 22 | le moins élevé de (125 000,00 $ − 3 000,00 $) × 0,27 = 32 940,00 $ et du maximum d'une famille 2 869,00 $ = 2 869,00 $ | `federal-benefits $.canadaWorkersBenefit.workingIncomeThreshold`, `federal-benefits $.canadaWorkersBenefit.phaseInRate`, `federal-benefits $.canadaWorkersBenefit.family.maximum` | 2 869,00 $ |
| `benefits.workers.reduction` | Réduction de l'ACT selon le revenu familial net rajusté | Annexe 6, étape 2, lignes 23 à 27 | (123 873,00 $ − 31 251,00 $, nul si négatif) × 0,15 = 13 893,30 $ | `federal-benefits $.canadaWorkersBenefit.family.reductionThreshold`, `federal-benefits $.canadaWorkersBenefit.reductionRate` | 13 893,30 $ |
| `benefits.workers.benefit` | Allocation canadienne pour les travailleurs (ACT de base) | Annexe 6, étape 2, ligne 28 (puis T1, ligne 45300) | 2 869,00 $ − 13 893,30 $, jamais négatif = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `benefits.ontario-child.base-amount` | Montant maximal de la Prestation ontarienne pour enfants (POE) (familles) | aucun : calcul de l'ARC pour l'Ontario | 2 enfants de moins de 18 ans × 1 760,00 $ = 3 520,00 $ | `ontario-benefits $.ontarioChildBenefit.maximumPerChild` | 3 520,00 $ |
| `benefits.ontario-child.reduction` | Réduction de la POE selon le revenu familial net rajusté | aucun : calcul de l'ARC pour l'Ontario | (123 873,00 $ − 26 865,00 $, nul si négatif) × 0,08, quel que soit le nombre d'enfants = 7 760,64 $ | `ontario-benefits $.ontarioChildBenefit.reductionThreshold`, `ontario-benefits $.ontarioChildBenefit.reductionRate` | 7 760,64 $ |
| `benefits.ontario-child.benefit` | Prestation ontarienne pour enfants | aucun : calcul de l'ARC pour l'Ontario | 3 520,00 $ − 7 760,64 $, jamais négatif = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `benefits.ontario-sales-tax.base-amount` | Crédit de taxe de vente de l'Ontario avant la réduction | aucun : calcul de l'ARC pour l'Ontario | 4 personnes × 378,00 $ = 1 512,00 $ | `ontario-benefits $.salesTaxCredit.amountPerPerson` | 1 512,00 $ |
| `benefits.ontario-sales-tax.reduction` | Réduction du CTVO selon le revenu | aucun : calcul de l'ARC pour l'Ontario | (123 873,00 $ − 36 309,00 $, nul si négatif) × 0,04 = 3 502,56 $ | `ontario-benefits $.salesTaxCredit.familyReductionThreshold`, `ontario-benefits $.salesTaxCredit.reductionRate` | 3 502,56 $ |
| `benefits.ontario-sales-tax.credit` | Crédit de taxe de vente de l'Ontario (CTVO) | aucun : calcul de l'ARC pour l'Ontario | 1 512,00 $ − 3 502,56 $, jamais négatif = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `benefits.ontario-energy-property.occupancy-cost` | Coût d'habitation du CIOCEIF | Feuille du CIOCEIF, étape 1 | loyer 18 000,00 $ × 0,2 = 3 600,00 $ | `ontario-benefits $.energyAndPropertyTaxCredit.rentOccupancyCostRate` | 3 600,00 $ |
| `benefits.ontario-energy-property.energy-component` | Composante coûts d'énergie du CIOCEIF | Feuille du CIOCEIF, étape 2 | le moins élevé de 290,00 $ et du coût d'habitation 3 600,00 $ = 290,00 $ | `ontario-benefits $.energyAndPropertyTaxCredit.energyComponentMaximum` | 290,00 $ |
| `benefits.ontario-energy-property.property-tax-component` | Composante impôts fonciers du CIOCEIF | Feuille du CIOCEIF, étape 3 | 73,00 $ + le moins élevé de 3 600,00 $ × 0,1 = 360,00 $ et de 944,00 $, au plus le coût d'habitation = 433,00 $ | `ontario-benefits $.energyAndPropertyTaxCredit.propertyTaxComponent.occupancyCostRate`, `ontario-benefits $.energyAndPropertyTaxCredit.propertyTaxComponent.occupancyCostRateMaximum`, `ontario-benefits $.energyAndPropertyTaxCredit.propertyTaxComponent.baseAmount` | 433,00 $ |
| `benefits.ontario-energy-property.reduction` | Réduction du CIOCEIF selon le revenu | Feuille du CIOCEIF, étape 4, lignes B et C | (123 873,00 $ − 36 309,00 $, nul si négatif) × 0,02 = 1 751,28 $ | `ontario-benefits $.energyAndPropertyTaxCredit.familyReductionThreshold`, `ontario-benefits $.energyAndPropertyTaxCredit.reductionRate` | 1 751,28 $ |
| `benefits.ontario-energy-property.credit` | Crédit d'impôt de l'Ontario pour les coûts d'énergie et les impôts fonciers (CIOCEIF) | Feuille du CIOCEIF, étape 4, ligne D | 290,00 $ + 433,00 $ − 1 751,28 $, jamais négatif = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `benefits.total` | Allocations et crédits remboursables reçus | aucun : somme propre au simulateur | 5 405,52 $ + 0,00 $ + 0,00 $ + 0,00 $ + 0,00 $ + 0,00 $ = 5 405,52 $ | aucune : lignes précédentes | 5 405,52 $ |

## Relevés d'oracle

Chaque relevé compare les montants d'un oracle aux lignes du cas (`data/reference-cases/README.md`, « Relevés d'oracle ») : le montant de l'oracle sans son signe, le montant attendu (les lignes du cas qu'il couvre, la somme de celles qu'il ajoute moins celles qu'il retranche) et l'écart, oracle moins feuille. Un écart d'au plus un dollar est l'arrondi de l'oracle ou de ses versements ; chaque écart de plus d'un dollar a son explication sous le tableau. Les lignes qui composent un montant comparé (revenus, montants de base, réductions) sont couvertes par la comparaison de ce montant.

### Calculateur de l'impôt de TaxTips.ca

Canadian Income Tax Calculator de TaxTips.ca (`taxtips-calculateur-impot-canada`, autorité C : un calculateur privé reconnu, faute d'oracle officiel complet de l'impôt de l'Ontario), capture `2026-11-25-taxtips-impot-ottawa-family-school-age-125000-0`, prise par le parcours `taxtips-ontario` de `tools/capture` (version 0.8.0) : Ontario, 2026, né en 1986, revenu d'emploi de 125 000,00 $ et 0,00 $ (l'adulte 2 comme conjoint, même année de naissance), sans l'Allocation canadienne pour les travailleurs ; onglet « Dependants » : deux enfants de 7 à 16 ans. Le calculateur arrondit chaque ligne au dollar.

| Montant de l'oracle | Lignes du cas | Oracle | Feuille | Écart |
|---|---|---|---|---|
| Deduction for enhanced CPP contributions on employment income, 22215 | `adult-1.federal.cpp-enhanced-deduction` | 1 127,00 $ | 1 127,00 $ | 0,00 $ |
| Federal tax before non-refundable tax credits (A), Line 40400 | `adult-1.federal.tax-on-taxable-income` | 21 966,00 $ | 21 965,51 $ | +0,49 $ |
| Basic personal amount, federal, Line 30000 | `adult-1.federal.basic-personal-amount` | 16 452,00 $ | 16 452,00 $ | 0,00 $ |
| Spouse/equivalent amount, federal, Line 30300 | `adult-1.federal.spouse-amount` | 16 452,00 $ | 16 452,00 $ | 0,00 $ |
| Amounts transferred from spouse, federal, Schedule 2 Line 32600 | `adult-1.federal.spouse-transfer` | 0,00 $ | 0,00 $ | 0,00 $ |
| CPP on employment earnings (excluding enhanced CPP), federal, Line 30800 | `adult-1.federal.cpp-base-amount` | 3 519,00 $ | 3 519,45 $ | −0,45 $ |
| Employment insurance, federal, Lines 31200 | `adult-1.federal.ei-premium-amount` | 1 123,00 $ | 1 123,07 $ | −0,07 $ |
| Canada employment credit amount, Line 31260 | `adult-1.federal.canada-employment-amount` | 1 501,00 $ | 1 501,00 $ | 0,00 $ |
| Subtotal for non-refundable tax credits (B), federal, Line 33500 | `adult-1.federal.credit-amounts` | 39 048,00 $ | 39 047,52 $ | +0,48 $ |
| Line 33800 Non-refundable tax credits, federal | `adult-1.federal.non-refundable-credits` | 5 467,00 $ | 5 466,65 $ | +0,35 $ |
| Subtotal basic federal tax (zero if negative), Line 42900 | `adult-1.federal.basic-tax` | 16 499,00 $ | 16 498,86 $ | +0,14 $ |
| Fed Line 42000 Net federal tax | `adult-1.federal.net-tax` | 16 499,00 $ | 16 498,86 $ | +0,14 $ |
| ON tax before non-refundable tax credits (A), Line 40400 | `adult-1.ontario.tax-on-taxable-income` | 9 448,00 $ | 9 448,22 $ | −0,22 $ |
| Basic personal amount, ON, Line 30000 | `adult-1.ontario.basic-personal-amount` | 12 989,00 $ | 12 989,00 $ | 0,00 $ |
| Spouse/equivalent amount, ON, Line 30300 | `adult-1.ontario.spouse-amount` | 11 029,00 $ | 11 029,00 $ | 0,00 $ |
| Amounts transferred from spouse, ON, Schedule 2 Line 32600 | `adult-1.ontario.spouse-transfer` | 0,00 $ | 0,00 $ | 0,00 $ |
| CPP on employment earnings (excluding enhanced CPP), ON, Line 30800 | `adult-1.ontario.cpp-base-amount` | 3 519,00 $ | 3 519,45 $ | −0,45 $ |
| Employment insurance, ON, Lines 31200 | `adult-1.ontario.ei-premium-amount` | 1 123,00 $ | 1 123,07 $ | −0,07 $ |
| Subtotal for non-refundable tax credits (B), ON, Line 33500 | `adult-1.ontario.credit-amounts` | 28 661,00 $ | 28 660,52 $ | +0,48 $ |
| Line 33800 Non-refundable tax credits, ON | `adult-1.ontario.non-refundable-credits` | 1 447,00 $ | 1 447,36 $ | −0,36 $ |
| Tax subtotal before dividend tax credits (A) - (C), ON | `adult-1.ontario.basic-tax` | 8 001,00 $ | 8 000,86 $ | +0,14 $ |
| Ontario provincial surtax | `adult-1.ontario.surtax` | 636,00 $ | 636,32 $ | −0,32 $ |
| Subtotal basic ON tax (zero if negative), Line 42900 | `adult-1.ontario.tax-before-reduction` | 8 637,00 $ | 8 637,18 $ | −0,18 $ |
| Tax reduction - non-refundable, can’t exceed tax prior to reduction | `adult-1.ontario.tax-reduction` | 0,00 $ | 0,00 $ | 0,00 $ |
| ON low income individuals and families tax (LIFT) credit - non-refundable | `adult-1.ontario.lift.credit` | 0,00 $ | 0,00 $ | 0,00 $ |
| Ontario health premium | `adult-1.ontario.health-premium` | 750,00 $ | 750,00 $ | 0,00 $ |
| Provincial or territorial tax (zero if negative), Line 42800 | `adult-1.ontario.tax` | 9 387,00 $ | 9 387,18 $ | −0,18 $ |
| Total federal and ON income taxes | `adult-1.total.income-tax` | 25 886,00 $ | 25 886,04 $ | −0,04 $ |
| CPP & enhanced CPP paid on employment income | `adult-1.cpp.base` + `adult-1.cpp.first-enhancement` + `adult-1.cpp.second-enhancement` | 4 646,00 $ | 4 646,45 $ | −0,45 $ |
| EI paid on employment income | `adult-1.ei.premium` | 1 123,00 $ | 1 123,07 $ | −0,07 $ |
| Total taxes, clawbacks, CPP/EI premiums | `adult-1.total.taxes-and-contributions` | 31 656,00 $ | 31 655,56 $ | +0,44 $ |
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
| Total taxes, clawbacks, CPP/EI premiums, taxpayer and spouse | `total.taxes-and-contributions` | 31 656,00 $ | 31 655,56 $ | +0,44 $ |

(1) Le calculateur affiche le sous-total négatif, entre parenthèses (656,00 $ sans son signe) : l'impôt de l'Ontario de l'adulte 2 sur son revenu imposable (0,00 $) moins ses crédits non remboursables de l'Ontario (655,94 $). L'ON428 ne garde pas de négatif (ligne 53, « Ligne 51 moins ligne 52 (si négatif, inscrivez « 0 ») ») : la feuille inscrit 0,00 $, que la ligne suivante du calculateur, « Subtotal basic ON tax (zero if negative) », donne aussi.

### Calculateur de prestations pour enfants et familles de l'ARC

Calculateur de prestations pour enfants et familles de l'ARC (`cra-calculateur-prestations-enfants-familles`, autorité A, version du 2026-10-17 affichée sur ses pages), capture `2026-11-25-cra-cfbc-ottawa-family-school-age-125000-0`, prise par le parcours `cra-cfbc` de `tools/capture` (version 0.8.0) : année de base 2025 (versements de juillet 2026 à juin 2027), résident du Canada en Ontario, marié, né le 1er janvier 1986 (le conjoint aussi), sans supplément pour personnes handicapées, deux enfants nés le 1er janvier 2016 et le 1er janvier 2012 (l'âge du 31 décembre 2026), sans handicap ni garde partagée, le revenu net de la ligne `federal.net-income` et le revenu d'emploi comme revenu de travail de chaque adulte, le loyer de 18 000,00 $, sans impôt foncier, hors du Nord de l'Ontario et d'une résidence étudiante. Le parcours écrit la somme des versements de la période à côté de chaque montant affiché ; un montant que le calculateur n'affiche pas vaut zéro.

| Montant de l'oracle | Lignes du cas | Oracle | Feuille | Écart |
|---|---|---|---|---|
| Allocation canadienne pour l’épicerie et les besoins essentiels, montant trimestriel × 4 | `benefits.groceries.benefit` | 0,00 $ | 0,00 $ | 0,00 $ |
| Allocation canadienne pour enfants, montant mensuel × 12 (1) | `benefits.canada-child.benefit` | 5 405,40 $ | 5 405,52 $ | −0,12 $ |
| Prestation ontarienne pour enfants, montant mensuel × 12 | `benefits.ontario-child.benefit` | 0,00 $ | 0,00 $ | 0,00 $ |
| Crédit de taxe de vente de l’Ontario, montant mensuel × 12 | `benefits.ontario-sales-tax.credit` | 0,00 $ | 0,00 $ | 0,00 $ |
| Crédit d’impôt de l’Ontario pour les coûts d’énergie et l’impôt foncier, montant mensuel × 12 | `benefits.ontario-energy-property.credit` | 0,00 $ | 0,00 $ | 0,00 $ |
| Prestation Trillium de l’Ontario, montant mensuel × 12 | `benefits.ontario-sales-tax.credit` + `benefits.ontario-energy-property.credit` | 0,00 $ | 0,00 $ | 0,00 $ |
| Montant annuel de l’AACT (avance de l’Allocation canadienne pour les travailleurs) | `benefits.workers.benefit` | 0,00 $ | 0,00 $ | 0,00 $ |

(1) L'ARC verse l'Allocation canadienne pour enfants en douze versements mensuels tronqués au cent (5 405,52 $ ÷ 12 = 450,4600 $) : douze versements font 5 405,40 $.

Le total du calculateur n'est pas comparé : il n'est pas la somme de ses rangées annuelles (des versements tronqués au cent) et compte l'avance de l'ACT sur les montants de 2025.
