# Cas de référence 2026 : couple propriétaire à Ottawa, 55 000 $ et 55 000 $, une maison de 650 000 $, une auto de 15 000 km

Feuille de calcul du cas `ottawa-owner-couple-55000-55000`, écrite à la main avant le code (`docs/architecture.md`, D5). Ses valeurs attendues sont dans [`data/reference-cases/2026/ottawa-owner-couple-55000-55000.json`](../../../data/reference-cases/2026/ottawa-owner-couple-55000-55000.json), statut `captured` (relevées par un agent, à contre-vérifier par le mainteneur). Le format des cas, les lignes d'un couple, les lignes du transport, les lignes du propriétaire et les identifiants de ligne sont dans [`data/reference-cases/README.md`](../../../data/reference-cases/README.md). Tâche 5.19 de `docs/product/roadmap.md`, sur la décision du mainteneur du 2026-11-30 (tâche 5.17) et les données de la tâche 5.18.

## Foyer

Couple d'Ottawa, mariés ou conjoints de fait qui vivent ensemble toute l'année (ni l'un ni l'autre ne vit seul), deux adultes de moins de 65 ans, sans enfant, propriétaires d'une maison unifamiliale existante achetée dans l'année au prix de 650 000 $, qui n'est pas leur premier logement, chauffée au gaz naturel d'Enbridge Gas (locaux et eau) ; adulte 1 : un revenu d'emploi de 55 000,00 $ d'un employeur de l'Ontario, lieu de travail à Ottawa toute l'année ; adulte 2 : un revenu d'emploi de 55 000,00 $ d'un employeur de l'Ontario, lieu de travail à Ottawa toute l'année ; une auto à essence de 15 000 km par an, conduite par un adulte titulaire de son permis de conduire, sans point d'inaptitude ; aucun adulte en transport en commun ; aucune autre déduction ni aucun autre crédit.

Cas des propriétaires de la tâche 5.19 : le couple de [`ottawa-transport-couple-55000-55000`](ottawa-transport-couple-55000-55000.md), le côté Ottawa du foyer type `couple-sans-enfant` avec son auto de 15 000 km, propriétaire d'une maison au lieu de locataire d'un logement de deux chambres, qui n'est pas son premier logement. La tâche 5.17 proposait un couple à 85 000 $ et 55 000 $ ; aucun cas existant n'a ce couple sans enfant, et chaque ligne d'impôt, de prestations, de taxes de vente et de l'auto doit être reprise d'un cas existant : le couple est donc celui du foyer type, à 55 000 $ et 55 000 $. Ce cas reprend ligne à ligne, avec leurs formulaires et leurs calculs, les lignes d'impôt, de cotisations, de prestations, de taxes de vente et de l'auto de `ottawa-transport-couple-55000-55000`, sauf celles que l'impôt foncier change : les lignes du CIOCEIF `benefits.ontario-energy-property.occupancy-cost` et `property-tax-component`, refaites sur l'impôt foncier de la maison (`energy-component`, `reduction`, `credit` et `benefits.total` gardent leur montant, le crédit restant nul). Il remplace les lignes du logement loué par celles de la maison (section « Maison ») et ajoute celles de son achat (section « À l'achat », à la fin). Ses relevés d'oracle sont pris à nouveau sur ce cas, par les mêmes parcours, le 2026-11-30. Son prix, 650 000 $, est celui que la tâche 5.17 propose.

*Partie reprise telle quelle de la feuille de [`ottawa-couple-55000-55000`](ottawa-couple-55000-55000.md), par celle de [`ottawa-transport-couple-55000-55000`](ottawa-transport-couple-55000-55000.md) (formulaires, hypothèses, impôt, cotisations, prestations, taxes de vente, auto et leurs relevés d'oracle), sous les captures prises sur ce cas, avec le CIOCEIF à l'impôt foncier de la maison.*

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
- **Un seul montant pour époux ou conjoint de fait** (ligne 30300, annexe 5, capture `2026-11-25-cra-t1-annexe-5-2025`). « Seul l'un des époux ou conjoints de fait peut demander le montant indiqué à la ligne 30300 pour l'autre pour la même année » (annexe 5, page 2) : l'adulte 1, au revenu le plus élevé, le demande, et la ligne de l'adulte 2 est nulle. Les lignes 1 à 5 de l'annexe : le montant personnel de base de la ligne 30000 du demandeur (le maximum, son revenu net étant de 181 440,00 $ ou moins), moins le revenu net de son conjoint (ligne 23600), jamais négatif. Le maximum et le minimum du montant (`federal $.spouseAmount`) sont ceux du montant personnel de base de 2026 de `data/`. Ici, le revenu net de chacun (54 485,00 $) dépasse le montant personnel de base de l'autre (16 452,00 $) : le montant est nul pour l'un comme pour l'autre.
- **Montant pour conjoint de l'Ontario** (ligne 58120, ON428, lignes 11 à 13) : le montant de base de 2026 (12 132,00 $) moins le revenu net du conjoint, jamais négatif, au plus 11 029,00 $ (`ontario $.spouseAmount`, qui remplacent les 10 823 $ imprimés sur l'ON428 de 2025). Le demande l'adulte qui demande la ligne 30300 (interprétation : l'ON428 reprend le montant fédéral, et le même revenu net du conjoint). Ici : 0,00 $ pour l'adulte 1, 0,00 $ pour l'adulte 2.
- **Montants transférés du conjoint** (ligne 32600, annexe 2, capture `2026-11-25-cra-t1-annexe-2-2025` ; ligne 58640, annexe ON(S2), capture `2026-11-25-cra-on-s2-2025`) : ni l'un ni l'autre n'a de montant transférable (montant en raison de l'âge, pour revenu de pension, pour personnes handicapées, frais de scolarité), les deux annexes donnent 0 $. Le montant personnel de base inutilisé d'un conjoint ne se transfère pas : c'est le montant pour conjoint qui en tient compte.
- **CIPFR d'un couple** (ON428-A, partie B, capture `2026-11-24-cra-on428-a-2025`) : chaque adulte calcule son crédit avec la partie B, « Calcul du crédit pour les personnes avec un époux ou conjoint de fait ». La réduction (ligne 40) est le taux appliqué au plus élevé de l'excédent de son revenu net rajusté sur le seuil individuel (32 500,00 $, ligne 32) et de l'excédent du revenu net familial rajusté (ligne 35, les deux revenus nets) sur le seuil familial (65 000,00 $, ligne 37). Le revenu net rajusté du conjoint (ligne 28) est sa ligne 23600, ses lignes 22, 23, 25 et 26 nulles. Le crédit est nul pour les deux adultes de ce cas, comme pour les personnes seules de ces revenus.
- **Réduction d'impôt et contribution-santé de l'Ontario** : chacun calcule les siennes sur sa déclaration, comme une personne seule. Sans enfant ni personne handicapée à charge, chaque adulte demande son montant de base de la réduction (ON428, ligne 74) ; la contribution-santé se calcule sur le revenu imposable de chaque adulte.
- **Totaux du couple.** Chaque adulte a ses propres totaux (`adult-1.total.*`, `adult-2.total.*`), dans le sens des cas d'une personne seule ; les lignes `total.*` sans préfixe sont leurs sommes, ce que le simulateur compare d'un côté à l'autre.

## Adulte 1 : cotisations

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `adult-1.cpp.contributory-earnings` | Gains soumis aux cotisations de base et aux premières cotisations supplémentaires au RPC | Annexe 8, partie 3, ligne 7 | le moins élevé de 55 000,00 $ et 74 600,00 $, moins 3 500,00 $ = 51 500,00 $ | `payroll $.cpp.maximumPensionableEarnings`, `payroll $.cpp.basicExemption` | 51 500,00 $ |
| `adult-1.cpp.second-contributory-earnings` | Gains soumis aux deuxièmes cotisations supplémentaires au RPC | Annexe 8, partie 3, ligne 4 | le moins élevé de 55 000,00 $ et 85 000,00 $, moins 74 600,00 $, jamais négatif = 0,00 $ | `payroll $.cpp.additionalMaximumPensionableEarnings`, `payroll $.cpp.maximumPensionableEarnings` | 0,00 $ |
| `adult-1.cpp.base` | Cotisation de base au RPC | Annexe 8, partie 3, ligne 11 | 51 500,00 $ × 0,0495 = 2 549,25 $ | `payroll $.cpp.baseRate` | 2 549,25 $ |
| `adult-1.cpp.first-enhancement` | Première cotisation supplémentaire au RPC | Annexe 8, partie 3, ligne 12 | 51 500,00 $ × 0,01 = 515,00 $ | `payroll $.cpp.firstEnhancementRate` | 515,00 $ |
| `adult-1.cpp.second-enhancement` | Deuxième cotisation supplémentaire au RPC | Annexe 8, partie 3, ligne 22 | 0,00 $ × 0,04 = 0,00 $ | `payroll $.cpp.secondEnhancementRate` | 0,00 $ |
| `adult-1.ei.insurable-earnings` | Rémunération assurable | T1, 31200 (case 24 du T4) | le moins élevé de 55 000,00 $ et 68 900,00 $ = 55 000,00 $ | `payroll $.ei.maximumInsurableEarnings` | 55 000,00 $ |
| `adult-1.ei.premium` | Cotisation de l'employé à l'assurance-emploi | T1, 31200 (case 18 du T4) | 55 000,00 $ × 0,0163 = 896,50 $ | `payroll $.ei.employeeRate` | 896,50 $ |

## Adulte 1 : impôt fédéral

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `adult-1.federal.employment-income` | Revenus d'emploi | T1, 10100 | revenu d'emploi brut de l'adulte 1, case 14 du T4 : 55 000,00 $ | aucune : lignes précédentes | 55 000,00 $ |
| `adult-1.federal.cpp-enhanced-deduction` | Déduction pour les cotisations bonifiées au RPC | T1, 22215 | `adult-1.cpp.first-enhancement` 515,00 $ + `adult-1.cpp.second-enhancement` 0,00 $ = 515,00 $ (annexe 8, partie 3b : ligne 48 = ligne 43, qui reprend la ligne 12, + ligne 47, qui reprend la ligne 22) | `payroll $.cpp.taxTreatment.deductionRate`, `payroll $.cpp.taxTreatment.secondEnhancementDeductedShare` | 515,00 $ |
| `adult-1.federal.net-income` | Revenu net | T1, 23600 | 55 000,00 $ − 515,00 $ = 54 485,00 $ (aucune autre déduction, ligne 23500 nulle) | aucune : lignes précédentes | 54 485,00 $ |
| `adult-1.federal.taxable-income` | Revenu imposable | T1, 26000 | ligne 23600, aucune déduction de l'étape 4 : 54 485,00 $ | aucune : lignes précédentes | 54 485,00 $ |
| `adult-1.federal.tax-on-taxable-income` | Impôt fédéral sur le revenu imposable | T1, étape 5, partie A, ligne 76 (puis 40400) | 54 485,00 $ × 0,14 = 7 627,90 $ | `federal $.brackets[0].rate`, `federal $.brackets[0].upTo` | 7 627,90 $ |
| `adult-1.federal.basic-personal-amount` | Montant personnel de base | T1, 30000 | ligne 23600 (54 485,00 $) de 181 440,00 $ ou moins : maximum 16 452,00 $ | `federal $.basicPersonalAmount.maximum`, `federal $.basicPersonalAmount.minimum`, `federal $.basicPersonalAmount.reductionStartsAbove`, `federal $.basicPersonalAmount.reductionEndsAt` | 16 452,00 $ |
| `adult-1.federal.spouse-amount` | Montant pour époux ou conjoint de fait | Annexe 5, lignes 1 à 5 (puis T1, 30300) | lignes 1 à 5 : ligne 1, le montant de la ligne 30000 de l'adulte 1, 16 452,00 $ (sa ligne 23600, 54 485,00 $, de 181 440,00 $ ou moins) ; ligne 2 nulle (aucun montant canadien pour aidant naturel), ligne 3 égale ; ligne 4, le revenu net de l'adulte 2 (sa ligne 23600), 54 485,00 $ ; ligne 5 : 16 452,00 $ − 54 485,00 $, jamais négatif = 0,00 $ | `federal $.spouseAmount.maximum`, `federal $.spouseAmount.minimum`, `federal $.basicPersonalAmount.reductionStartsAbove`, `federal $.basicPersonalAmount.reductionEndsAt` | 0,00 $ |
| `adult-1.federal.cpp-base-amount` | Cotisations de base au RPC pour les revenus d'emploi | T1, 30800 | annexe 8, partie 3b, ligne 36 = ligne 30 = ligne 15, qui reprend la ligne 11 : `adult-1.cpp.base` = 2 549,25 $ | `payroll $.cpp.taxTreatment.creditRate` | 2 549,25 $ |
| `adult-1.federal.ei-premium-amount` | Cotisations à l'assurance-emploi | T1, 31200 | case 18 du T4 : `adult-1.ei.premium` = 896,50 $ | aucune : lignes précédentes | 896,50 $ |
| `adult-1.federal.canada-employment-amount` | Montant canadien pour emploi | T1, 31260 | le moins élevé de 1 501,00 $ et de la ligne 10100 (55 000,00 $) = 1 501,00 $ | `federal $.canadaEmploymentAmount` | 1 501,00 $ |
| `adult-1.federal.spouse-transfer` | Montants transférés de l'époux ou conjoint de fait | Annexe 2, lignes 1 à 13 (puis T1, 32600) | lignes 1 à 5 nulles : l'adulte 2, de moins de 65 ans, sans revenu de pension, sans déficience ni frais de scolarité, n'a aucun des montants transférables (âge, aidant naturel pour enfants, revenu de pension, personnes handicapées, frais de scolarité) ; ligne 6 : 0,00 $ ; ligne 13 : ligne 6 moins ligne 12, jamais négatif = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-1.federal.credit-amounts` | Total des montants des crédits non remboursables | T1, 33500 | 16 452,00 $ + 0,00 $ + 2 549,25 $ + 896,50 $ + 1 501,00 $ + 0,00 $ = 21 398,75 $ (lignes 30000, 30300, 30800, 31200, 31260 et 32600) | aucune : lignes précédentes | 21 398,75 $ |
| `adult-1.federal.non-refundable-credits` | Crédits d'impôt non remboursables fédéraux | T1, 33800 (puis 35000) | 21 398,75 $ × 0,14 = 2 995,825, arrondi à 2 995,83 $ ; lignes 34900 et 34990 nulles | `federal $.nonRefundableCreditRate` | 2 995,83 $ |
| `adult-1.federal.basic-tax` | Impôt fédéral de base | T1, 42900 | 7 627,90 $ − 2 995,83 $ = 4 632,07 $ (lignes 40424 à 40427 nulles) | aucune : lignes précédentes | 4 632,07 $ |
| `adult-1.federal.net-tax` | Impôt fédéral net | T1, 42000 | aucun crédit des lignes 40500 à 41800 : 4 632,07 $ | aucune : lignes précédentes | 4 632,07 $ |

## Adulte 1 : impôt de l'Ontario

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `adult-1.ontario.tax-on-taxable-income` | Impôt de l'Ontario sur le revenu imposable | ON428, partie A, ligne 8 (puis 51) | colonne 2 : constante de la ligne 7 2 721,50 $ (impôt des tranches inférieures, 53 891 × 0,0505 = 2 721,4955, au cent) + (54 485,00 $ − 53 891,00 $) × 0,0915 = 54,351, arrondi à 54,35 $ ; total 2 775,85 $ | `ontario $.brackets[0].rate`, `ontario $.brackets[0].upTo`, `ontario $.brackets[1].rate`, `ontario $.brackets[1].upTo` | 2 775,85 $ |
| `adult-1.ontario.basic-personal-amount` | Montant personnel de base de l'Ontario | ON428, 58040 (ligne 9) | montant de 2026 : 12 989,00 $ | `ontario $.basicPersonalAmount` | 12 989,00 $ |
| `adult-1.ontario.spouse-amount` | Montant pour époux ou conjoint de fait de l'Ontario | ON428, 58120 (lignes 11 à 13) | ligne 11 : montant de base 12 132,00 $ ; ligne 12 : revenu net de l'adulte 2 (sa ligne 23600), 54 485,00 $ ; ligne 13 : 12 132,00 $ − 54 485,00 $, jamais négatif, maximum 11 029,00 $ = 0,00 $ | `ontario $.spouseAmount.baseAmount`, `ontario $.spouseAmount.maximum` | 0,00 $ |
| `adult-1.ontario.cpp-base-amount` | Cotisations de base au RPC | ON428, 58240 (ligne 19) | ligne 30800 de la T1 : 2 549,25 $ | `payroll $.cpp.taxTreatment.creditRate` | 2 549,25 $ |
| `adult-1.ontario.ei-premium-amount` | Cotisations à l'assurance-emploi | ON428, 58300 (ligne 21) | ligne 31200 de la T1 : 896,50 $ | aucune : lignes précédentes | 896,50 $ |
| `adult-1.ontario.spouse-transfer` | Montants transférés de l'époux ou conjoint de fait de l'Ontario | Annexe ON(S2), lignes 1 à 11 (puis ON428, 58640, ligne 34) | lignes 1 à 3 nulles : l'adulte 2 n'a aucun des montants transférables (âge, revenu de pension, personnes handicapées) ; ligne 4 : 0,00 $ ; ligne 11 : ligne 4 moins ligne 10, jamais négatif = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-1.ontario.credit-amounts` | Total des montants des crédits non remboursables de l'Ontario | ON428, 58800 (ligne 44) | 12 989,00 $ + 0,00 $ + 2 549,25 $ + 896,50 $ + 0,00 $ = 16 434,75 $ (lignes 9, 13, 19, 21 et 34 ; lignes 10, 16, 17, 20, 22, 23, 27 à 33 et 36 à 43 nulles) | aucune : lignes précédentes | 16 434,75 $ |
| `adult-1.ontario.non-refundable-credits` | Crédits d'impôt non remboursables de l'Ontario | ON428, 58840 (ligne 46), puis 61500 (ligne 50) | 16 434,75 $ × 0,0505 = 829,954875, arrondi à 829,95 $ ; dons (lignes 47 à 49) nuls | `ontario $.nonRefundableCreditRate` | 829,95 $ |
| `adult-1.ontario.basic-tax` | Impôt de l'Ontario après les crédits non remboursables | ON428, partie C, ligne 53 (puis 61, 62 et 65) | 2 775,85 $ − 829,95 $ = 1 945,90 $ (lignes 54 à 60 et 64 nulles, donc lignes 53, 61, 62 et 65 égales) | aucune : lignes précédentes | 1 945,90 $ |
| `adult-1.ontario.surtax` | Surtaxe de l'Ontario | ON428, partie C, lignes 66 à 68 | ligne 65 (1 945,90 $) de 5 818,00 $ ou moins : 0,00 $ | `ontario $.surtax[0].threshold`, `ontario $.surtax[0].rate`, `ontario $.surtax[1].threshold`, `ontario $.surtax[1].rate` | 0,00 $ |
| `adult-1.ontario.tax-before-reduction` | Impôt de l'Ontario avant la réduction | ON428, partie C, ligne 69 (puis 71 et 73) | 1 945,90 $ + 0,00 $ = 1 945,90 $ (lignes 70 et 72 nulles) | aucune : lignes précédentes | 1 945,90 $ |
| `adult-1.ontario.tax-reduction` | Réduction de l'impôt de l'Ontario | ON428, partie C, lignes 74 à 80 | ligne 78 : 300,00 $ × 2 = 600,00 $ ; moins la ligne 73 (1 945,90 $), jamais négatif = 0,00 $ | `ontario $.taxReduction.basicAmount`, `ontario $.taxReduction.multiplier` | 0,00 $ |
| `adult-1.ontario.tax-after-reduction` | Impôt de l'Ontario après la réduction | ON428, partie C, ligne 81 (puis 83 et 84) | 1 945,90 $ − 0,00 $ = 1 945,90 $ (ligne 82 nulle) | aucune : lignes précédentes | 1 945,90 $ |
| `adult-1.ontario.lift.maximum` | Crédit maximal admissible (CIPFR) | ON428-A, ligne 5 (puis 29) | lignes 1 à 5 : 55 000,00 $ × 0,0505 = 2 777,50 $, maximum 875,00 $ : 875,00 $ | `ontario $.lowIncomeTaxCredit.maximum`, `ontario $.lowIncomeTaxCredit.employmentIncomeRate` | 875,00 $ |
| `adult-1.ontario.lift.adjusted-net-income` | Revenu net rajusté (CIPFR) | ON428-A, ligne 13 (puis 30 et 33) | ligne 23600 (54 485,00 $), lignes 7, 8, 10 et 11 nulles : 54 485,00 $ | aucune : lignes précédentes | 54 485,00 $ |
| `adult-1.ontario.lift.family-adjusted-net-income` | Revenu net familial rajusté (CIPFR) | ON428-A, partie B, ligne 35 | ligne 33 : 54 485,00 $ + ligne 34, le revenu net rajusté de l'adulte 2 (ligne 28 : sa ligne 23600, lignes 22, 23, 25 et 26 nulles), 54 485,00 $ = 108 970,00 $ | aucune : lignes précédentes | 108 970,00 $ |
| `adult-1.ontario.lift.reduction` | Réduction du crédit selon le revenu (CIPFR) | ON428-A, partie B, ligne 40 | ligne 32 : 54 485,00 $ − 32 500,00 $, jamais négatif = 21 985,00 $ ; ligne 37 : 108 970,00 $ − 65 000,00 $, jamais négatif = 43 970,00 $ ; ligne 38, le plus élevé : 43 970,00 $ ; ligne 40 : 43 970,00 $ × 0,05 = 2 198,50 $ | `ontario $.lowIncomeTaxCredit.individualThreshold`, `ontario $.lowIncomeTaxCredit.familyThreshold`, `ontario $.lowIncomeTaxCredit.reductionRate` | 2 198,50 $ |
| `adult-1.ontario.lift.credit` | Crédit d'impôt pour les personnes et les familles à faible revenu | ON428-A, partie B, ligne 41 (puis ON428, 62140, ligne 85) | ligne 41 : 875,00 $ − 2 198,50 $, jamais négatif = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-1.ontario.tax-after-lift` | Impôt de l'Ontario après le CIPFR | ON428, partie C, ligne 86 (puis 88) | ligne 86 : 1 945,90 $ − 0,00 $, jamais négatif = 1 945,90 $ (ligne 87 nulle, donc ligne 88 égale) | aucune : lignes précédentes | 1 945,90 $ |
| `adult-1.ontario.health-premium` | Contribution-santé de l'Ontario | ON428, partie C, ligne 89 et sa grille | palier de plus de 48 000,00 $ : le moins élevé de 600,00 $ et de 450,00 $ + (54 485,00 $ − 48 000,00 $) × 0,25 = 2 071,25 $ : 600,00 $ | `ontario $.healthPremium[2].threshold`, `ontario $.healthPremium[2].base`, `ontario $.healthPremium[2].rate`, `ontario $.healthPremium[2].maximum` | 600,00 $ |
| `adult-1.ontario.tax` | Impôt de l'Ontario | ON428, partie C, ligne 90 (puis T1, 42800) | 1 945,90 $ + 600,00 $ = 2 545,90 $ | aucune : lignes précédentes | 2 545,90 $ |

## Adulte 1 : total

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `adult-1.total.contributions` | Cotisations retenues (RPC et AE) | aucun : somme propre au simulateur | 2 549,25 $ + 515,00 $ + 0,00 $ + 896,50 $ = 3 960,75 $ | aucune : lignes précédentes | 3 960,75 $ |
| `adult-1.total.income-tax` | Impôt fédéral net et impôt de l'Ontario | T1, 43500 | ligne 42000 4 632,07 $ + ligne 42800 2 545,90 $ = 7 177,97 $ (lignes 42100 à 42200 nulles) | aucune : lignes précédentes | 7 177,97 $ |
| `adult-1.total.taxes-and-contributions` | Impôts et cotisations | aucun : somme propre au simulateur | 7 177,97 $ + 3 960,75 $ = 11 138,72 $ | aucune : lignes précédentes | 11 138,72 $ |

## Adulte 2 : cotisations

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `adult-2.cpp.contributory-earnings` | Gains soumis aux cotisations de base et aux premières cotisations supplémentaires au RPC | Annexe 8, partie 3, ligne 7 | le moins élevé de 55 000,00 $ et 74 600,00 $, moins 3 500,00 $ = 51 500,00 $ | `payroll $.cpp.maximumPensionableEarnings`, `payroll $.cpp.basicExemption` | 51 500,00 $ |
| `adult-2.cpp.second-contributory-earnings` | Gains soumis aux deuxièmes cotisations supplémentaires au RPC | Annexe 8, partie 3, ligne 4 | le moins élevé de 55 000,00 $ et 85 000,00 $, moins 74 600,00 $, jamais négatif = 0,00 $ | `payroll $.cpp.additionalMaximumPensionableEarnings`, `payroll $.cpp.maximumPensionableEarnings` | 0,00 $ |
| `adult-2.cpp.base` | Cotisation de base au RPC | Annexe 8, partie 3, ligne 11 | 51 500,00 $ × 0,0495 = 2 549,25 $ | `payroll $.cpp.baseRate` | 2 549,25 $ |
| `adult-2.cpp.first-enhancement` | Première cotisation supplémentaire au RPC | Annexe 8, partie 3, ligne 12 | 51 500,00 $ × 0,01 = 515,00 $ | `payroll $.cpp.firstEnhancementRate` | 515,00 $ |
| `adult-2.cpp.second-enhancement` | Deuxième cotisation supplémentaire au RPC | Annexe 8, partie 3, ligne 22 | 0,00 $ × 0,04 = 0,00 $ | `payroll $.cpp.secondEnhancementRate` | 0,00 $ |
| `adult-2.ei.insurable-earnings` | Rémunération assurable | T1, 31200 (case 24 du T4) | le moins élevé de 55 000,00 $ et 68 900,00 $ = 55 000,00 $ | `payroll $.ei.maximumInsurableEarnings` | 55 000,00 $ |
| `adult-2.ei.premium` | Cotisation de l'employé à l'assurance-emploi | T1, 31200 (case 18 du T4) | 55 000,00 $ × 0,0163 = 896,50 $ | `payroll $.ei.employeeRate` | 896,50 $ |

## Adulte 2 : impôt fédéral

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `adult-2.federal.employment-income` | Revenus d'emploi | T1, 10100 | revenu d'emploi brut de l'adulte 2, case 14 du T4 : 55 000,00 $ | aucune : lignes précédentes | 55 000,00 $ |
| `adult-2.federal.cpp-enhanced-deduction` | Déduction pour les cotisations bonifiées au RPC | T1, 22215 | `adult-2.cpp.first-enhancement` 515,00 $ + `adult-2.cpp.second-enhancement` 0,00 $ = 515,00 $ (annexe 8, partie 3b : ligne 48 = ligne 43, qui reprend la ligne 12, + ligne 47, qui reprend la ligne 22) | `payroll $.cpp.taxTreatment.deductionRate`, `payroll $.cpp.taxTreatment.secondEnhancementDeductedShare` | 515,00 $ |
| `adult-2.federal.net-income` | Revenu net | T1, 23600 | 55 000,00 $ − 515,00 $ = 54 485,00 $ (aucune autre déduction, ligne 23500 nulle) | aucune : lignes précédentes | 54 485,00 $ |
| `adult-2.federal.taxable-income` | Revenu imposable | T1, 26000 | ligne 23600, aucune déduction de l'étape 4 : 54 485,00 $ | aucune : lignes précédentes | 54 485,00 $ |
| `adult-2.federal.tax-on-taxable-income` | Impôt fédéral sur le revenu imposable | T1, étape 5, partie A, ligne 76 (puis 40400) | 54 485,00 $ × 0,14 = 7 627,90 $ | `federal $.brackets[0].rate`, `federal $.brackets[0].upTo` | 7 627,90 $ |
| `adult-2.federal.basic-personal-amount` | Montant personnel de base | T1, 30000 | ligne 23600 (54 485,00 $) de 181 440,00 $ ou moins : maximum 16 452,00 $ | `federal $.basicPersonalAmount.maximum`, `federal $.basicPersonalAmount.minimum`, `federal $.basicPersonalAmount.reductionStartsAbove`, `federal $.basicPersonalAmount.reductionEndsAt` | 16 452,00 $ |
| `adult-2.federal.spouse-amount` | Montant pour époux ou conjoint de fait | Annexe 5, lignes 1 à 5 (puis T1, 30300) | demandé par l'adulte 1 seulement (« Seul l'un des époux ou conjoints de fait peut demander le montant indiqué à la ligne 30300 pour l'autre ») : 0,00 $ ; ses lignes 1 à 5 donneraient aussi 16 452,00 $ − 54 485,00 $, jamais négatif = 0,00 $ | `federal $.spouseAmount.maximum`, `federal $.spouseAmount.minimum`, `federal $.basicPersonalAmount.reductionStartsAbove`, `federal $.basicPersonalAmount.reductionEndsAt` | 0,00 $ |
| `adult-2.federal.cpp-base-amount` | Cotisations de base au RPC pour les revenus d'emploi | T1, 30800 | annexe 8, partie 3b, ligne 36 = ligne 30 = ligne 15, qui reprend la ligne 11 : `adult-2.cpp.base` = 2 549,25 $ | `payroll $.cpp.taxTreatment.creditRate` | 2 549,25 $ |
| `adult-2.federal.ei-premium-amount` | Cotisations à l'assurance-emploi | T1, 31200 | case 18 du T4 : `adult-2.ei.premium` = 896,50 $ | aucune : lignes précédentes | 896,50 $ |
| `adult-2.federal.canada-employment-amount` | Montant canadien pour emploi | T1, 31260 | le moins élevé de 1 501,00 $ et de la ligne 10100 (55 000,00 $) = 1 501,00 $ | `federal $.canadaEmploymentAmount` | 1 501,00 $ |
| `adult-2.federal.spouse-transfer` | Montants transférés de l'époux ou conjoint de fait | Annexe 2, lignes 1 à 13 (puis T1, 32600) | lignes 1 à 5 nulles : l'adulte 1, de moins de 65 ans, sans revenu de pension, sans déficience ni frais de scolarité, n'a aucun des montants transférables (âge, aidant naturel pour enfants, revenu de pension, personnes handicapées, frais de scolarité) ; ligne 6 : 0,00 $ ; ligne 13 : ligne 6 moins ligne 12, jamais négatif = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-2.federal.credit-amounts` | Total des montants des crédits non remboursables | T1, 33500 | 16 452,00 $ + 0,00 $ + 2 549,25 $ + 896,50 $ + 1 501,00 $ + 0,00 $ = 21 398,75 $ (lignes 30000, 30300, 30800, 31200, 31260 et 32600) | aucune : lignes précédentes | 21 398,75 $ |
| `adult-2.federal.non-refundable-credits` | Crédits d'impôt non remboursables fédéraux | T1, 33800 (puis 35000) | 21 398,75 $ × 0,14 = 2 995,825, arrondi à 2 995,83 $ ; lignes 34900 et 34990 nulles | `federal $.nonRefundableCreditRate` | 2 995,83 $ |
| `adult-2.federal.basic-tax` | Impôt fédéral de base | T1, 42900 | 7 627,90 $ − 2 995,83 $ = 4 632,07 $ (lignes 40424 à 40427 nulles) | aucune : lignes précédentes | 4 632,07 $ |
| `adult-2.federal.net-tax` | Impôt fédéral net | T1, 42000 | aucun crédit des lignes 40500 à 41800 : 4 632,07 $ | aucune : lignes précédentes | 4 632,07 $ |

## Adulte 2 : impôt de l'Ontario

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `adult-2.ontario.tax-on-taxable-income` | Impôt de l'Ontario sur le revenu imposable | ON428, partie A, ligne 8 (puis 51) | colonne 2 : constante de la ligne 7 2 721,50 $ (impôt des tranches inférieures, 53 891 × 0,0505 = 2 721,4955, au cent) + (54 485,00 $ − 53 891,00 $) × 0,0915 = 54,351, arrondi à 54,35 $ ; total 2 775,85 $ | `ontario $.brackets[0].rate`, `ontario $.brackets[0].upTo`, `ontario $.brackets[1].rate`, `ontario $.brackets[1].upTo` | 2 775,85 $ |
| `adult-2.ontario.basic-personal-amount` | Montant personnel de base de l'Ontario | ON428, 58040 (ligne 9) | montant de 2026 : 12 989,00 $ | `ontario $.basicPersonalAmount` | 12 989,00 $ |
| `adult-2.ontario.spouse-amount` | Montant pour époux ou conjoint de fait de l'Ontario | ON428, 58120 (lignes 11 à 13) | demandé par l'adulte 1 seulement, qui demande la ligne 30300 : 0,00 $ ; ses lignes 11 à 13 donneraient aussi 12 132,00 $ − 54 485,00 $, jamais négatif = 0,00 $ | `ontario $.spouseAmount.baseAmount`, `ontario $.spouseAmount.maximum` | 0,00 $ |
| `adult-2.ontario.cpp-base-amount` | Cotisations de base au RPC | ON428, 58240 (ligne 19) | ligne 30800 de la T1 : 2 549,25 $ | `payroll $.cpp.taxTreatment.creditRate` | 2 549,25 $ |
| `adult-2.ontario.ei-premium-amount` | Cotisations à l'assurance-emploi | ON428, 58300 (ligne 21) | ligne 31200 de la T1 : 896,50 $ | aucune : lignes précédentes | 896,50 $ |
| `adult-2.ontario.spouse-transfer` | Montants transférés de l'époux ou conjoint de fait de l'Ontario | Annexe ON(S2), lignes 1 à 11 (puis ON428, 58640, ligne 34) | lignes 1 à 3 nulles : l'adulte 1 n'a aucun des montants transférables (âge, revenu de pension, personnes handicapées) ; ligne 4 : 0,00 $ ; ligne 11 : ligne 4 moins ligne 10, jamais négatif = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-2.ontario.credit-amounts` | Total des montants des crédits non remboursables de l'Ontario | ON428, 58800 (ligne 44) | 12 989,00 $ + 0,00 $ + 2 549,25 $ + 896,50 $ + 0,00 $ = 16 434,75 $ (lignes 9, 13, 19, 21 et 34 ; lignes 10, 16, 17, 20, 22, 23, 27 à 33 et 36 à 43 nulles) | aucune : lignes précédentes | 16 434,75 $ |
| `adult-2.ontario.non-refundable-credits` | Crédits d'impôt non remboursables de l'Ontario | ON428, 58840 (ligne 46), puis 61500 (ligne 50) | 16 434,75 $ × 0,0505 = 829,954875, arrondi à 829,95 $ ; dons (lignes 47 à 49) nuls | `ontario $.nonRefundableCreditRate` | 829,95 $ |
| `adult-2.ontario.basic-tax` | Impôt de l'Ontario après les crédits non remboursables | ON428, partie C, ligne 53 (puis 61, 62 et 65) | 2 775,85 $ − 829,95 $ = 1 945,90 $ (lignes 54 à 60 et 64 nulles, donc lignes 53, 61, 62 et 65 égales) | aucune : lignes précédentes | 1 945,90 $ |
| `adult-2.ontario.surtax` | Surtaxe de l'Ontario | ON428, partie C, lignes 66 à 68 | ligne 65 (1 945,90 $) de 5 818,00 $ ou moins : 0,00 $ | `ontario $.surtax[0].threshold`, `ontario $.surtax[0].rate`, `ontario $.surtax[1].threshold`, `ontario $.surtax[1].rate` | 0,00 $ |
| `adult-2.ontario.tax-before-reduction` | Impôt de l'Ontario avant la réduction | ON428, partie C, ligne 69 (puis 71 et 73) | 1 945,90 $ + 0,00 $ = 1 945,90 $ (lignes 70 et 72 nulles) | aucune : lignes précédentes | 1 945,90 $ |
| `adult-2.ontario.tax-reduction` | Réduction de l'impôt de l'Ontario | ON428, partie C, lignes 74 à 80 | ligne 78 : 300,00 $ × 2 = 600,00 $ ; moins la ligne 73 (1 945,90 $), jamais négatif = 0,00 $ | `ontario $.taxReduction.basicAmount`, `ontario $.taxReduction.multiplier` | 0,00 $ |
| `adult-2.ontario.tax-after-reduction` | Impôt de l'Ontario après la réduction | ON428, partie C, ligne 81 (puis 83 et 84) | 1 945,90 $ − 0,00 $ = 1 945,90 $ (ligne 82 nulle) | aucune : lignes précédentes | 1 945,90 $ |
| `adult-2.ontario.lift.maximum` | Crédit maximal admissible (CIPFR) | ON428-A, ligne 5 (puis 29) | lignes 1 à 5 : 55 000,00 $ × 0,0505 = 2 777,50 $, maximum 875,00 $ : 875,00 $ | `ontario $.lowIncomeTaxCredit.maximum`, `ontario $.lowIncomeTaxCredit.employmentIncomeRate` | 875,00 $ |
| `adult-2.ontario.lift.adjusted-net-income` | Revenu net rajusté (CIPFR) | ON428-A, ligne 13 (puis 30 et 33) | ligne 23600 (54 485,00 $), lignes 7, 8, 10 et 11 nulles : 54 485,00 $ | aucune : lignes précédentes | 54 485,00 $ |
| `adult-2.ontario.lift.family-adjusted-net-income` | Revenu net familial rajusté (CIPFR) | ON428-A, partie B, ligne 35 | ligne 33 : 54 485,00 $ + ligne 34, le revenu net rajusté de l'adulte 1 (ligne 28 : sa ligne 23600, lignes 22, 23, 25 et 26 nulles), 54 485,00 $ = 108 970,00 $ | aucune : lignes précédentes | 108 970,00 $ |
| `adult-2.ontario.lift.reduction` | Réduction du crédit selon le revenu (CIPFR) | ON428-A, partie B, ligne 40 | ligne 32 : 54 485,00 $ − 32 500,00 $, jamais négatif = 21 985,00 $ ; ligne 37 : 108 970,00 $ − 65 000,00 $, jamais négatif = 43 970,00 $ ; ligne 38, le plus élevé : 43 970,00 $ ; ligne 40 : 43 970,00 $ × 0,05 = 2 198,50 $ | `ontario $.lowIncomeTaxCredit.individualThreshold`, `ontario $.lowIncomeTaxCredit.familyThreshold`, `ontario $.lowIncomeTaxCredit.reductionRate` | 2 198,50 $ |
| `adult-2.ontario.lift.credit` | Crédit d'impôt pour les personnes et les familles à faible revenu | ON428-A, partie B, ligne 41 (puis ON428, 62140, ligne 85) | ligne 41 : 875,00 $ − 2 198,50 $, jamais négatif = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-2.ontario.tax-after-lift` | Impôt de l'Ontario après le CIPFR | ON428, partie C, ligne 86 (puis 88) | ligne 86 : 1 945,90 $ − 0,00 $, jamais négatif = 1 945,90 $ (ligne 87 nulle, donc ligne 88 égale) | aucune : lignes précédentes | 1 945,90 $ |
| `adult-2.ontario.health-premium` | Contribution-santé de l'Ontario | ON428, partie C, ligne 89 et sa grille | palier de plus de 48 000,00 $ : le moins élevé de 600,00 $ et de 450,00 $ + (54 485,00 $ − 48 000,00 $) × 0,25 = 2 071,25 $ : 600,00 $ | `ontario $.healthPremium[2].threshold`, `ontario $.healthPremium[2].base`, `ontario $.healthPremium[2].rate`, `ontario $.healthPremium[2].maximum` | 600,00 $ |
| `adult-2.ontario.tax` | Impôt de l'Ontario | ON428, partie C, ligne 90 (puis T1, 42800) | 1 945,90 $ + 600,00 $ = 2 545,90 $ | aucune : lignes précédentes | 2 545,90 $ |

## Adulte 2 : total

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `adult-2.total.contributions` | Cotisations retenues (RPC et AE) | aucun : somme propre au simulateur | 2 549,25 $ + 515,00 $ + 0,00 $ + 896,50 $ = 3 960,75 $ | aucune : lignes précédentes | 3 960,75 $ |
| `adult-2.total.income-tax` | Impôt fédéral net et impôt de l'Ontario | T1, 43500 | ligne 42000 4 632,07 $ + ligne 42800 2 545,90 $ = 7 177,97 $ (lignes 42100 à 42200 nulles) | aucune : lignes précédentes | 7 177,97 $ |
| `adult-2.total.taxes-and-contributions` | Impôts et cotisations | aucun : somme propre au simulateur | 7 177,97 $ + 3 960,75 $ = 11 138,72 $ | aucune : lignes précédentes | 11 138,72 $ |

## Total du couple

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `total.contributions` | Cotisations du couple | aucun : somme propre au simulateur | `adult-1.total.contributions` 3 960,75 $ + `adult-2.total.contributions` 3 960,75 $ = 7 921,50 $ | aucune : lignes précédentes | 7 921,50 $ |
| `total.income-tax` | Impôts sur le revenu du couple | aucun : somme propre au simulateur | `adult-1.total.income-tax` 7 177,97 $ + `adult-2.total.income-tax` 7 177,97 $ = 14 355,94 $ | aucune : lignes précédentes | 14 355,94 $ |
| `total.taxes-and-contributions` | Impôts et cotisations du couple | aucun : somme propre au simulateur | `adult-1.total.taxes-and-contributions` 11 138,72 $ + `adult-2.total.taxes-and-contributions` 11 138,72 $ = 22 277,44 $ | aucune : lignes précédentes | 22 277,44 $ |

## Impôts et cotisations

Total « impôts et cotisations » du couple : **22 277,44 $**, soit les impôts sur le revenu des deux adultes (14 355,94 $) et leurs cotisations (7 921,50 $) ; l'adulte 1 en paie 11 138,72 $, l'adulte 2 11 138,72 $.

## Relevés d'oracle

Chaque relevé compare les montants d'un oracle aux lignes du cas (tâche 1.11, `data/reference-cases/README.md`) : le montant de l'oracle sans son signe, le montant attendu (les lignes du cas qu'il couvre) et l'écart, oracle moins feuille. Un écart d'au plus un dollar est l'arrondi de l'oracle ou des paies ; chaque écart de plus d'un dollar a son explication sous le tableau. Le CDRP calcule un adulte à la fois (un relevé par adulte qui a un revenu d'emploi), TaxTips.ca le couple entier.

### Calculateur en direct de retenues sur la paie de l'ARC, adulte 1

Calculateur en direct de retenues sur la paie de l'ARC (`cra-cdrp`, autorité A, version du 2026-10-28 affichée sur ses pages), capture `2026-11-30-cra-cdrp-ottawa-owner-couple-55000-55000-adult-1`, prise par le parcours `cra-pdoc` de `tools/capture` avec `--adult 1` : le CDRP calcule la paie d'un seul employé, l'adulte 1, payé en dix paies de 5 500,00 $ (55 000,00 $ ÷ 10) datées du 15 mars au 15 décembre 2026, province d'emploi l'Ontario (son lieu de travail), avec le code de demande 1 et les cumuls annuels des paies précédentes. Le code de demande 1 est le montant personnel de base seul : la retenue ne tient compte ni du montant pour conjoint ni de ce que l'autre adulte gagne, et ses montants sont ceux du relevé de `ottawa-single-55000`, le même salarié.

| Montant de l'oracle | Lignes du cas | Oracle | Feuille | Écart |
|---|---|---|---|---|
| Retenue d'impôt fédéral, somme des 10 paies | `adult-1.federal.net-tax` | 4 632,10 $ | 4 632,07 $ | +0,03 $ |
| Retenue d'impôt provincial, somme des 10 paies | `adult-1.ontario.tax` | 2 545,40 $ | 2 545,90 $ | −0,50 $ |
| Retenues d'impôt fédéral et provincial, somme des 10 paies | `adult-1.total.income-tax` | 7 177,50 $ | 7 177,97 $ | −0,47 $ |
| Cotisations au RPC (au RRQ au Québec), « Total pour ce dossier » de la paie 10 | `adult-1.cpp.base` + `adult-1.cpp.first-enhancement` | 3 064,30 $ | 3 064,25 $ | +0,05 $ |
| Cotisations au RPC2 (au RRQ2 au Québec), « Total pour ce dossier » de la paie 10 | `adult-1.cpp.second-enhancement` | 0,00 $ | 0,00 $ | 0,00 $ |
| Retenues des cotisations supplémentaires du RPC (du RRQ au Québec), somme des 10 paies | `adult-1.cpp.first-enhancement` + `adult-1.cpp.second-enhancement` | 515,00 $ | 515,00 $ | 0,00 $ |
| Gains assurables, « Total pour ce dossier » de la paie 10 | `adult-1.ei.insurable-earnings` | 55 000,00 $ | 55 000,00 $ | 0,00 $ |
| Cotisations à l'AE retenues, « Total pour ce dossier » de la paie 10 | `adult-1.ei.premium` | 896,50 $ | 896,50 $ | 0,00 $ |
| Cotisations au RPC, au RPC2 et à l'AE, « Total pour ce dossier » de la paie 10 | `adult-1.total.contributions` | 3 960,80 $ | 3 960,75 $ | +0,05 $ |

Aucun écart de plus d'un dollar.

### Calculateur en direct de retenues sur la paie de l'ARC, adulte 2

Calculateur en direct de retenues sur la paie de l'ARC (`cra-cdrp`, autorité A, version du 2026-10-28 affichée sur ses pages), capture `2026-11-30-cra-cdrp-ottawa-owner-couple-55000-55000-adult-2`, prise par le parcours `cra-pdoc` de `tools/capture` avec `--adult 2` : le CDRP calcule la paie d'un seul employé, l'adulte 2, payé en dix paies de 5 500,00 $ (55 000,00 $ ÷ 10) datées du 15 mars au 15 décembre 2026, province d'emploi l'Ontario (son lieu de travail), avec le code de demande 1 et les cumuls annuels des paies précédentes. Le code de demande 1 est le montant personnel de base seul : la retenue ne tient compte ni du montant pour conjoint ni de ce que l'autre adulte gagne, et ses montants sont ceux du relevé de `ottawa-single-55000`, le même salarié.

| Montant de l'oracle | Lignes du cas | Oracle | Feuille | Écart |
|---|---|---|---|---|
| Retenue d'impôt fédéral, somme des 10 paies | `adult-2.federal.net-tax` | 4 632,10 $ | 4 632,07 $ | +0,03 $ |
| Retenue d'impôt provincial, somme des 10 paies | `adult-2.ontario.tax` | 2 545,40 $ | 2 545,90 $ | −0,50 $ |
| Retenues d'impôt fédéral et provincial, somme des 10 paies | `adult-2.total.income-tax` | 7 177,50 $ | 7 177,97 $ | −0,47 $ |
| Cotisations au RPC (au RRQ au Québec), « Total pour ce dossier » de la paie 10 | `adult-2.cpp.base` + `adult-2.cpp.first-enhancement` | 3 064,30 $ | 3 064,25 $ | +0,05 $ |
| Cotisations au RPC2 (au RRQ2 au Québec), « Total pour ce dossier » de la paie 10 | `adult-2.cpp.second-enhancement` | 0,00 $ | 0,00 $ | 0,00 $ |
| Retenues des cotisations supplémentaires du RPC (du RRQ au Québec), somme des 10 paies | `adult-2.cpp.first-enhancement` + `adult-2.cpp.second-enhancement` | 515,00 $ | 515,00 $ | 0,00 $ |
| Gains assurables, « Total pour ce dossier » de la paie 10 | `adult-2.ei.insurable-earnings` | 55 000,00 $ | 55 000,00 $ | 0,00 $ |
| Cotisations à l'AE retenues, « Total pour ce dossier » de la paie 10 | `adult-2.ei.premium` | 896,50 $ | 896,50 $ | 0,00 $ |
| Cotisations au RPC, au RPC2 et à l'AE, « Total pour ce dossier » de la paie 10 | `adult-2.total.contributions` | 3 960,80 $ | 3 960,75 $ | +0,05 $ |

Aucun écart de plus d'un dollar.

### Calculateur de l'impôt de TaxTips.ca

Canadian Income Tax Calculator de TaxTips.ca (`taxtips-calculateur-impot-canada`, autorité C : un calculateur privé reconnu, faute d'oracle officiel complet de l'impôt de l'Ontario), capture `2026-11-30-taxtips-impot-ottawa-owner-couple-55000-55000`, prise par le parcours `taxtips-ontario` de `tools/capture` : Ontario, 2026, « N » à « Are you single? », l'adulte 1 comme contribuable et l'adulte 2 comme conjoint, chacun né en 1986, sans l'Allocation canadienne pour les travailleurs, revenus d'emploi de 55 000,00 $ et de 55 000,00 $ (case 14 du T4). Le calculateur calcule chacun dans ses colonnes, avec le montant pour conjoint de l'un selon le revenu net de l'autre, arrondit chaque ligne au dollar et ne demande pas la province d'emploi : il suppose le RPC et l'AE au taux hors Québec. Les lignes du conjoint portent « , spouse ».

| Montant de l'oracle | Lignes du cas | Oracle | Feuille | Écart |
|---|---|---|---|---|
| Deduction for enhanced CPP contributions on employment income, 22215 | `adult-1.federal.cpp-enhanced-deduction` | 515,00 $ | 515,00 $ | 0,00 $ |
| Federal tax before non-refundable tax credits (A), Line 40400 | `adult-1.federal.tax-on-taxable-income` | 7 628,00 $ | 7 627,90 $ | +0,10 $ |
| Basic personal amount, federal, Line 30000 | `adult-1.federal.basic-personal-amount` | 16 452,00 $ | 16 452,00 $ | 0,00 $ |
| Spouse/equivalent amount, federal, Line 30300 | `adult-1.federal.spouse-amount` | 0,00 $ | 0,00 $ | 0,00 $ |
| Amounts transferred from spouse, federal, Schedule 2 Line 32600 | `adult-1.federal.spouse-transfer` | 0,00 $ | 0,00 $ | 0,00 $ |
| CPP on employment earnings (excluding enhanced CPP), federal, Line 30800 | `adult-1.federal.cpp-base-amount` | 2 549,00 $ | 2 549,25 $ | −0,25 $ |
| Employment insurance, federal, Lines 31200 | `adult-1.federal.ei-premium-amount` | 897,00 $ | 896,50 $ | +0,50 $ |
| Canada employment credit amount, Line 31260 | `adult-1.federal.canada-employment-amount` | 1 501,00 $ | 1 501,00 $ | 0,00 $ |
| Subtotal for non-refundable tax credits (B), federal, Line 33500 | `adult-1.federal.credit-amounts` | 21 399,00 $ | 21 398,75 $ | +0,25 $ |
| Line 33800 Non-refundable tax credits, federal | `adult-1.federal.non-refundable-credits` | 2 996,00 $ | 2 995,83 $ | +0,17 $ |
| Subtotal basic federal tax (zero if negative), Line 42900 | `adult-1.federal.basic-tax` | 4 632,00 $ | 4 632,07 $ | −0,07 $ |
| Fed Line 42000 Net federal tax | `adult-1.federal.net-tax` | 4 632,00 $ | 4 632,07 $ | −0,07 $ |
| ON tax before non-refundable tax credits (A), Line 40400 | `adult-1.ontario.tax-on-taxable-income` | 2 776,00 $ | 2 775,85 $ | +0,15 $ |
| Basic personal amount, ON, Line 30000 | `adult-1.ontario.basic-personal-amount` | 12 989,00 $ | 12 989,00 $ | 0,00 $ |
| Spouse/equivalent amount, ON, Line 30300 | `adult-1.ontario.spouse-amount` | 0,00 $ | 0,00 $ | 0,00 $ |
| Amounts transferred from spouse, ON, Schedule 2 Line 32600 | `adult-1.ontario.spouse-transfer` | 0,00 $ | 0,00 $ | 0,00 $ |
| CPP on employment earnings (excluding enhanced CPP), ON, Line 30800 | `adult-1.ontario.cpp-base-amount` | 2 549,00 $ | 2 549,25 $ | −0,25 $ |
| Employment insurance, ON, Lines 31200 | `adult-1.ontario.ei-premium-amount` | 897,00 $ | 896,50 $ | +0,50 $ |
| Subtotal for non-refundable tax credits (B), ON, Line 33500 | `adult-1.ontario.credit-amounts` | 16 435,00 $ | 16 434,75 $ | +0,25 $ |
| Line 33800 Non-refundable tax credits, ON | `adult-1.ontario.non-refundable-credits` | 830,00 $ | 829,95 $ | +0,05 $ |
| Tax subtotal before dividend tax credits (A) - (C), ON | `adult-1.ontario.basic-tax` | 1 946,00 $ | 1 945,90 $ | +0,10 $ |
| Ontario provincial surtax | `adult-1.ontario.surtax` | 0,00 $ | 0,00 $ | 0,00 $ |
| Subtotal basic ON tax (zero if negative), Line 42900 | `adult-1.ontario.tax-before-reduction` | 1 946,00 $ | 1 945,90 $ | +0,10 $ |
| Tax reduction - non-refundable, can’t exceed tax prior to reduction | `adult-1.ontario.tax-reduction` | 0,00 $ | 0,00 $ | 0,00 $ |
| ON low income individuals and families tax (LIFT) credit - non-refundable | `adult-1.ontario.lift.credit` | 0,00 $ | 0,00 $ | 0,00 $ |
| Ontario health premium | `adult-1.ontario.health-premium` | 600,00 $ | 600,00 $ | 0,00 $ |
| Provincial or territorial tax (zero if negative), Line 42800 | `adult-1.ontario.tax` | 2 546,00 $ | 2 545,90 $ | +0,10 $ |
| Total federal and ON income taxes | `adult-1.total.income-tax` | 7 178,00 $ | 7 177,97 $ | +0,03 $ |
| CPP & enhanced CPP paid on employment income | `adult-1.cpp.base` + `adult-1.cpp.first-enhancement` + `adult-1.cpp.second-enhancement` | 3 064,00 $ | 3 064,25 $ | −0,25 $ |
| EI paid on employment income | `adult-1.ei.premium` | 897,00 $ | 896,50 $ | +0,50 $ |
| Total taxes, clawbacks, CPP/EI premiums | `adult-1.total.taxes-and-contributions` | 11 139,00 $ | 11 138,72 $ | +0,28 $ |
| Deduction for enhanced CPP contributions on employment income, 22215, spouse | `adult-2.federal.cpp-enhanced-deduction` | 515,00 $ | 515,00 $ | 0,00 $ |
| Federal tax before non-refundable tax credits (A), Line 40400, spouse | `adult-2.federal.tax-on-taxable-income` | 7 628,00 $ | 7 627,90 $ | +0,10 $ |
| Basic personal amount, federal, Line 30000, spouse | `adult-2.federal.basic-personal-amount` | 16 452,00 $ | 16 452,00 $ | 0,00 $ |
| Spouse/equivalent amount, federal, Line 30300, spouse | `adult-2.federal.spouse-amount` | 0,00 $ | 0,00 $ | 0,00 $ |
| Amounts transferred from spouse, federal, Schedule 2 Line 32600, spouse | `adult-2.federal.spouse-transfer` | 0,00 $ | 0,00 $ | 0,00 $ |
| CPP on employment earnings (excluding enhanced CPP), federal, Line 30800, spouse | `adult-2.federal.cpp-base-amount` | 2 549,00 $ | 2 549,25 $ | −0,25 $ |
| Employment insurance, federal, Lines 31200, spouse | `adult-2.federal.ei-premium-amount` | 897,00 $ | 896,50 $ | +0,50 $ |
| Canada employment credit amount, Line 31260, spouse | `adult-2.federal.canada-employment-amount` | 1 501,00 $ | 1 501,00 $ | 0,00 $ |
| Subtotal for non-refundable tax credits (B), federal, Line 33500, spouse | `adult-2.federal.credit-amounts` | 21 399,00 $ | 21 398,75 $ | +0,25 $ |
| Line 33800 Non-refundable tax credits, federal, spouse | `adult-2.federal.non-refundable-credits` | 2 996,00 $ | 2 995,83 $ | +0,17 $ |
| Subtotal basic federal tax (zero if negative), Line 42900, spouse | `adult-2.federal.basic-tax` | 4 632,00 $ | 4 632,07 $ | −0,07 $ |
| Fed Line 42000 Net federal tax, spouse | `adult-2.federal.net-tax` | 4 632,00 $ | 4 632,07 $ | −0,07 $ |
| ON tax before non-refundable tax credits (A), Line 40400, spouse | `adult-2.ontario.tax-on-taxable-income` | 2 776,00 $ | 2 775,85 $ | +0,15 $ |
| Basic personal amount, ON, Line 30000, spouse | `adult-2.ontario.basic-personal-amount` | 12 989,00 $ | 12 989,00 $ | 0,00 $ |
| Spouse/equivalent amount, ON, Line 30300, spouse | `adult-2.ontario.spouse-amount` | 0,00 $ | 0,00 $ | 0,00 $ |
| Amounts transferred from spouse, ON, Schedule 2 Line 32600, spouse | `adult-2.ontario.spouse-transfer` | 0,00 $ | 0,00 $ | 0,00 $ |
| CPP on employment earnings (excluding enhanced CPP), ON, Line 30800, spouse | `adult-2.ontario.cpp-base-amount` | 2 549,00 $ | 2 549,25 $ | −0,25 $ |
| Employment insurance, ON, Lines 31200, spouse | `adult-2.ontario.ei-premium-amount` | 897,00 $ | 896,50 $ | +0,50 $ |
| Subtotal for non-refundable tax credits (B), ON, Line 33500, spouse | `adult-2.ontario.credit-amounts` | 16 435,00 $ | 16 434,75 $ | +0,25 $ |
| Line 33800 Non-refundable tax credits, ON, spouse | `adult-2.ontario.non-refundable-credits` | 830,00 $ | 829,95 $ | +0,05 $ |
| Tax subtotal before dividend tax credits (A) - (C), ON, spouse | `adult-2.ontario.basic-tax` | 1 946,00 $ | 1 945,90 $ | +0,10 $ |
| Ontario provincial surtax, spouse | `adult-2.ontario.surtax` | 0,00 $ | 0,00 $ | 0,00 $ |
| Subtotal basic ON tax (zero if negative), Line 42900, spouse | `adult-2.ontario.tax-before-reduction` | 1 946,00 $ | 1 945,90 $ | +0,10 $ |
| Tax reduction - non-refundable, can’t exceed tax prior to reduction, spouse | `adult-2.ontario.tax-reduction` | 0,00 $ | 0,00 $ | 0,00 $ |
| ON low income individuals and families tax (LIFT) credit - non-refundable, spouse | `adult-2.ontario.lift.credit` | 0,00 $ | 0,00 $ | 0,00 $ |
| Ontario health premium, spouse | `adult-2.ontario.health-premium` | 600,00 $ | 600,00 $ | 0,00 $ |
| Provincial or territorial tax (zero if negative), Line 42800, spouse | `adult-2.ontario.tax` | 2 546,00 $ | 2 545,90 $ | +0,10 $ |
| Total federal and ON income taxes, spouse | `adult-2.total.income-tax` | 7 178,00 $ | 7 177,97 $ | +0,03 $ |
| CPP & enhanced CPP paid on employment income, spouse | `adult-2.cpp.base` + `adult-2.cpp.first-enhancement` + `adult-2.cpp.second-enhancement` | 3 064,00 $ | 3 064,25 $ | −0,25 $ |
| EI paid on employment income, spouse | `adult-2.ei.premium` | 897,00 $ | 896,50 $ | +0,50 $ |
| Total taxes, clawbacks, CPP/EI premiums, spouse | `adult-2.total.taxes-and-contributions` | 11 139,00 $ | 11 138,72 $ | +0,28 $ |
| Total taxes, clawbacks, CPP/EI premiums, taxpayer and spouse | `total.taxes-and-contributions` | 22 278,00 $ | 22 277,44 $ | +0,56 $ |

Aucun écart de plus d'un dollar.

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
- **Impôt foncier** (décision du mainteneur du 2026-11-30, tâche 5.17) : le coût d'habitation d'un propriétaire est l'impôt foncier payé pour sa résidence principale (« Ajoutez votre Impôt foncier payé en Ontario pour 2025. », feuille du CIOCEIF des couples, étape 1, capture `2026-11-25-cra-cioceif-feuille-couples-2026`), « y compris les impôts fonciers municipaux et les taxes scolaires » (`cra-cioceif-questions-reponses`, capture `2026-11-26-cra-cioceif-questions-reponses`, question 11), sans loyer, ni les frais des déchets, ni la facture d'eau. L'impôt foncier de 2025 est pris égal à celui de 2026 de la section « Maison » (`property.municipal-tax` plus `property.school-tax`, 5 006,90 $), comme le revenu (D6) : l'année type du propriétaire. Il rend la composante coûts d'énergie entière et laisse la composante impôts fonciers sous son plafond de 944 $ ; le crédit reste nul, la réduction du couple (1 453,22 $) dépassant ses composantes.
- **CTVO et CIOCEIF** (la Prestation Trillium) : moins de 64 ans, un couple qui vit ensemble (seuil familial, feuille des couples), propriétaires de leur maison, leur lieu principal de résidence, hors du Nord de l'Ontario (aucun crédit pour les coûts d'énergie dans le Nord), hors d'une résidence étudiante et d'un foyer de soins de longue durée, sans coût d'énergie sur une réserve.

### Prestations

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `benefits.adjusted-family-net-income` | Revenu familial net rajusté des prestations de l'ARC | aucun : revenu net de la T1 | T1, ligne 23600 des deux conjoints : `adult-1.federal.net-income` + `adult-2.federal.net-income` = 54 485,00 $ + 54 485,00 $ = 108 970,00 $ | aucune | 108 970,00 $ |
| `benefits.groceries.base-amount` | Montants de base de l'ACEBE | aucun : calcul de l'ARC | 445,00 $ + 445,00 $ (conjoint) = 890,00 $ | `federal-benefits $.groceriesAndEssentialsBenefit.adultAmount`, `federal-benefits $.groceriesAndEssentialsBenefit.spouseAmount` | 890,00 $ |
| `benefits.groceries.single-supplement` | Supplément pour personne seule de l'ACEBE | aucun : calcul de l'ARC | sans objet pour un couple, le supplément est celui d'une personne seule : 0,00 $ | aucune | 0,00 $ |
| `benefits.groceries.reduction` | Réduction de l'ACEBE selon le revenu familial net rajusté | aucun : calcul de l'ARC | (108 970,00 $ − 46 432,00 $, nul si négatif) × 5 % = 3 126,90 $ | `federal-benefits $.groceriesAndEssentialsBenefit.reductionThreshold`, `federal-benefits $.groceriesAndEssentialsBenefit.reductionRate` | 3 126,90 $ |
| `benefits.groceries.benefit` | Allocation canadienne pour l'épicerie et les besoins essentiels (ACEBE) | aucun : calcul de l'ARC | 890,00 $ + 0,00 $ − 3 126,90 $, nul si négatif = 0,00 $ | aucune | 0,00 $ |
| `benefits.workers.working-income` | Revenu de travail familial de l'ACT | Annexe 6, étape 1, partie A, ligne 6 (puis ligne 16) | lignes 5 des colonnes 1 et 2 : 55 000,00 $ + 55 000,00 $ = 110 000,00 $ | aucune | 110 000,00 $ |
| `benefits.workers.adjusted-net-income` | Revenu familial net rajusté de l'ACT | Annexe 6, étape 1, partie B, ligne 15 (puis ligne 23) | ligne 13 : 54 485,00 $ + 54 485,00 $ = 108 970,00 $ ; ligne 14, le moins élevé de la colonne 2 (revenu de travail 55 000,00 $, revenu net 54 485,00 $) et de 16 714,00 $ : 16 714,00 $ ; 108 970,00 $ − 16 714,00 $ = 92 256,00 $ | `federal-benefits $.canadaWorkersBenefit.secondEarnerExemption` | 92 256,00 $ |
| `benefits.workers.phase-in` | ACT de base avant la réduction | Annexe 6, étape 2, lignes 16 à 22 | (110 000,00 $ − 3 000,00 $) × 27 % = 28 890,00 $, au plus 2 869,00 $ : 2 869,00 $ | `federal-benefits $.canadaWorkersBenefit.workingIncomeThreshold`, `federal-benefits $.canadaWorkersBenefit.phaseInRate`, `federal-benefits $.canadaWorkersBenefit.family.maximum` | 2 869,00 $ |
| `benefits.workers.reduction` | Réduction de l'ACT selon le revenu familial net rajusté | Annexe 6, étape 2, lignes 23 à 27 | (92 256,00 $ − 31 251,00 $, nul si négatif) × 15 % = 9 150,75 $ | `federal-benefits $.canadaWorkersBenefit.family.reductionThreshold`, `federal-benefits $.canadaWorkersBenefit.reductionRate` | 9 150,75 $ |
| `benefits.workers.benefit` | Allocation canadienne pour les travailleurs (ACT de base) | Annexe 6, étape 2, ligne 28 (puis T1, ligne 45300) | 2 869,00 $ − 9 150,75 $, nul si négatif = 0,00 $ | aucune | 0,00 $ |
| `benefits.ontario-sales-tax.base-amount` | Crédit de taxe de vente de l'Ontario avant la réduction | aucun : calcul de l'ARC pour l'Ontario | 378,00 $ × 2 adultes = 756,00 $ | `ontario-benefits $.salesTaxCredit.amountPerPerson` | 756,00 $ |
| `benefits.ontario-sales-tax.reduction` | Réduction du CTVO selon le revenu | aucun : calcul de l'ARC pour l'Ontario | (`benefits.adjusted-family-net-income` 108 970,00 $ − 36 309,00 $, nul si négatif) × 4 % = 2 906,44 $ | `ontario-benefits $.salesTaxCredit.familyReductionThreshold`, `ontario-benefits $.salesTaxCredit.reductionRate` | 2 906,44 $ |
| `benefits.ontario-sales-tax.credit` | Crédit de taxe de vente de l'Ontario (CTVO) | aucun : calcul de l'ARC pour l'Ontario | 756,00 $ − 2 906,44 $, nul si négatif = 0,00 $ | aucune | 0,00 $ |
| `benefits.ontario-energy-property.occupancy-cost` | Coût d'habitation du CIOCEIF | Feuille du CIOCEIF, étape 1 | impôt foncier payé en Ontario pour 2025, pris égal à celui de 2026 (D6), municipal et scolaire, sans les déchets ni l'eau : `property.municipal-tax` 4 398,77 $ + `property.school-tax` 608,13 $ = 5 006,90 $ ; aucun loyer | aucune : lignes précédentes | 5 006,90 $ |
| `benefits.ontario-energy-property.energy-component` | Composante coûts d'énergie du CIOCEIF | Feuille du CIOCEIF, étape 2 | le moins élevé de 4 603,20 $ et de 290,00 $ : 290,00 $ | `ontario-benefits $.energyAndPropertyTaxCredit.energyComponentMaximum` | 290,00 $ |
| `benefits.ontario-energy-property.property-tax-component` | Composante impôts fonciers du CIOCEIF | Feuille du CIOCEIF, étape 3 | A = 5 006,90 $ × 10 % = 500,69 $ ; B, le moins élevé de A et de 944,00 $ : 500,69 $ ; C = B + 73,00 $ = 573,69 $ ; le moins élevé de C et de 5 006,90 $ : 573,69 $ | `ontario-benefits $.energyAndPropertyTaxCredit.propertyTaxComponent.occupancyCostRate`, `ontario-benefits $.energyAndPropertyTaxCredit.propertyTaxComponent.occupancyCostRateMaximum`, `ontario-benefits $.energyAndPropertyTaxCredit.propertyTaxComponent.baseAmount` | 573,69 $ |
| `benefits.ontario-energy-property.reduction` | Réduction du CIOCEIF selon le revenu | Feuille du CIOCEIF, étape 4, lignes B et C | (`benefits.adjusted-family-net-income` 108 970,00 $ − 36 309,00 $, nul si négatif) × 2 % = 1 453,22 $ | `ontario-benefits $.energyAndPropertyTaxCredit.familyReductionThreshold`, `ontario-benefits $.energyAndPropertyTaxCredit.reductionRate` | 1 453,22 $ |
| `benefits.ontario-energy-property.credit` | Crédit d'impôt de l'Ontario pour les coûts d'énergie et les impôts fonciers (CIOCEIF) | Feuille du CIOCEIF, étape 4, ligne D | 290,00 $ + 533,32 $ − 1 453,22 $, nul si négatif = 0,00 $ | aucune | 0,00 $ |
| `benefits.total` | Allocations et crédits remboursables reçus | aucun : somme propre au simulateur | `benefits.groceries.benefit` + `benefits.workers.benefit` + `benefits.ontario-sales-tax.credit` + `benefits.ontario-energy-property.credit` = 0,00 $ + 0,00 $ + 0,00 $ + 0,00 $ = 0,00 $ | aucune | 0,00 $ |

### Relevés d'oracle des prestations

Calculateur de prestations pour enfants et familles de l'ARC (`cra-calculateur-prestations-enfants-familles`, autorité A, version du 2026-10-17 affichée sur ses pages), capture `2026-11-30-cra-cfbc-ottawa-owner-couple-55000-55000`, prise par le parcours `cra-cfbc` de `tools/capture` : année de base 2025 (versements de juillet 2026 à juin 2027), résident du Canada en Ontario, marié, sans enfant, les deux adultes nés le 1er janvier 1986, sans supplément pour personnes handicapées, le revenu net de la ligne `federal.net-income` de chaque adulte et le revenu d'emploi comme revenu de travail, sans loyer, l'impôt foncier de `benefits.ontario-energy-property.occupancy-cost` arrondi au dollar (5 007 $ pour 5 006,90 $, le calculateur n'acceptant pas de cents), hors du Nord de l'Ontario et d'une résidence étudiante. Le parcours écrit la somme des versements de la période à côté de chaque montant affiché (quatre trimestres de l'ACEBE, douze mois de la Prestation Trillium) ; un montant que le calculateur n'affiche pas vaut zéro.

Chaque prestation a sa comparaison. Les lignes qui la composent (revenus, montants de base, composantes, réductions) n'ont pas de montant dans l'oracle, qui ne donne que la prestation : elles sont couvertes par la comparaison de la prestation qu'elles composent, et `benefits.total` par celles de ses prestations (le total du calculateur n'est pas comparé : il n'est pas la somme de ses rangées annuelles, et le cas n'a pas d'avance de l'ACT).

| Montant de l'oracle | Lignes du cas | Oracle | Feuille | Écart |
|---|---|---|---|---|
| Allocation canadienne pour l’épicerie et les besoins essentiels, montant trimestriel × 4 | `benefits.groceries.benefit` | 0,00 $ | 0,00 $ | 0,00 $ |
| Crédit de taxe de vente de l’Ontario, montant mensuel × 12 | `benefits.ontario-sales-tax.credit` | 0,00 $ | 0,00 $ | 0,00 $ |
| Crédit d’impôt de l’Ontario pour les coûts d’énergie et l’impôt foncier, montant mensuel × 12 | `benefits.ontario-energy-property.credit` | 0,00 $ | 0,00 $ | 0,00 $ |
| Prestation Trillium de l’Ontario, montant mensuel × 12 | `benefits.ontario-sales-tax.credit` + `benefits.ontario-energy-property.credit` | 0,00 $ | 0,00 $ | 0,00 $ |
| Montant annuel de l’AACT (avance de l’Allocation canadienne pour les travailleurs) | `benefits.workers.benefit` | 0,00 $ | 0,00 $ | 0,00 $ |

## Maison

Partie ajoutée par la tâche 5.19, sur la décision du mainteneur du 2026-11-30 (tâche 5.17) et les données de la tâche 5.18 : ce que la maison du foyer lui coûte dans l'année civile 2026, à la place du loyer, en deux postes, l'impôt foncier et les services municipaux (`property.total`) et l'électricité et le chauffage de la maison (`housing.energy`, la somme des factures de l'année, taxes comprises). Ses lignes sont du signe des lignes payées : elles se retranchent de ce qu'il reste au foyer. Elles sont celles du foyer, sans préfixe d'adulte (`data/reference-cases/README.md`, « Lignes du propriétaire »). Aucune ne suit un formulaire : chacune suit le règlement, le tarif ou la source que sa colonne « Formulaire » nomme.

### Données et hypothèses

Les données : `data/2026/ottawa/property-tax.json` (préfixe `property-tax`), `data/2026/ottawa/water.json` (`water`), `data/2026/ottawa/energy-use.json` (`energy-use`), `data/2026/ottawa/electricity.json` (`electricity`), `data/2026/ottawa/natural-gas.json` (`natural-gas`) et `data/2026/ontario/sales-tax.json` (`ontario-sales-tax`), tâches 3.2, 3.3 et 5.18. La colonne « Données » donne le chemin JSON de chaque valeur dans le fichier que son préfixe nomme.

- **Le prix** (décision 5) : celui que le foyer donne, 650 000 $, une maison unifamiliale existante, sans prix par défaut ni par quartier. Le cas compte une année entière de la maison, l'année type du propriétaire : l'impôt foncier et les factures de janvier à décembre 2026, comme le loyer d'un locataire.
- **Ce qui n'est pas compté** (décision 4, complément de D11 du 2026-11-30) : l'hypothèque, ses intérêts et la mise de fonds ; l'assurance habitation, dont aucun organisme public ne publie la prime d'un propriétaire par province ; l'entretien de la maison.
- **La valeur imposable** (décision 1, source `estimation-valeur-imposable-ottawa`, autorité D, interprétation 3, méthode [`docs/methods/valeur-imposable-ottawa.md`](../../methods/valeur-imposable-ottawa.md)) : la Société d'évaluation foncière des municipalités évalue toujours au 1er janvier 2016, la réévaluation étant reportée, et ne publie aucun facteur vers un prix de 2026. La feuille ramène le prix à 2016 par l'Indice des prix des logements neufs de Statistique Canada, partie ontarienne d'Ottawa-Gatineau, maison et terrain : prix × 99,0 ÷ 161,9 (janvier 2016, puis octobre 2026, le dernier mois publié, cité jusqu'au 2026-12-31). Le rapport est gardé entier, et le produit arrondi une fois au cent, la moitié vers le haut, comme tout produit de cette feuille : c'est la règle que la tâche 5.18 laissait à la feuille.
- **Le taux municipal** (source `ottawa-budget-provisoire-2026`, autorité A, interprétation 2) : les taux du règlement de 2026 sont sur des pages d'`ottawa.ca` qui refusent l'outil de capture ; à leur place, le taux implicite de la maison urbaine moyenne du budget provisoire de 2026, 4 593 $ d'impôt municipal pour une évaluation de 415 000 $, soit 0,011067 (arrondi à six décimales). Il tient lieu des taux de la zone urbaine (ville entière, police, incendie, transport en commun), sans la taxe scolaire.
- **Le taux scolaire** (Règlement de l'Ontario 400/98, autorité A, interprétation 1) : 0,153 % des biens résidentiels.
- **Les déchets solides** : 267 $ par an sur le compte d'impôt foncier d'une maison à la collecte en bordure de rue (facture finale de 2026 de la Ville).
- **L'eau** : une facture à part de la Ville, au compteur de 15 mm d'une maison, aux tarifs de 2025 jusqu'en mars 2026 et à ceux de 2026 depuis le 1er avril (budget adopté de 2026) : chaque jour, des frais fixes d'eau et d'eaux usées ; chaque année, les frais des incendies et des eaux pluviales (maison raccordée de la zone urbaine), comptés au prorata des jours de chaque période ; et la consommation, par tranches. La consommation est estimée (source `estimation-eau-ottawa`, autorité D, interprétation 3, méthode [`docs/methods/eau-ottawa.md`](../../methods/eau-ottawa.md)) : 184 litres par personne et par jour, la consommation résidentielle moyenne de l'Ontario de Statistique Canada, pour les 2 personnes du foyer. La période des tranches n'est pas citée (la page qui la donne refuse l'outil) : la feuille compte chaque mois à ses tranches de 6, 25 et 180 m³ (interprétation 3, « À confirmer »).
- **L'énergie de la maison** (décision 3) : celle de la maison unifamiliale moyenne de l'Ontario en 2023 (`energy-use $.houseAverage`, RNCan, Base de données complète sur la consommation d'énergie, autorité B, interprétation 2 : l'énergie de l'année de chaque utilisation finale divisée par le nombre de ménages), toutes sources d'énergie, la même pour toute maison. Le foyer chauffe les locaux et l'eau au gaz naturel d'Enbridge Gas, le mode qui l'emporte dans les maisons de l'Ontario (61,3 % de leur énergie, tableaux de RNCan), et paie à Hydro Ottawa l'électricité de ses appareils ménagers, de son éclairage et de sa climatisation.
- **Les tarifs** de l'électricité et du gaz, leur répartition uniforme dans l'année, le plan par paliers et l'arrondi : ceux des logements de la tâche 3.3, que la feuille de [`ottawa-transport-couple-55000-55000`](ottawa-transport-couple-55000-55000.md) détaille (section « Logement »). La consommation d'une maison place chaque mois de gaz dans la quatrième tranche de livraison (plus de 170 m³), au lieu de la deuxième pour un appartement ; chaque mois d'électricité reste sous le seuil du palier 1.
- **Arrondi** : chaque ligne est la somme des montants exacts de l'année (mois par mois ou jour par jour, période d'effet par période d'effet), arrondie une fois au cent, la moitié vers le haut ; une taxe s'applique à la somme des lignes arrondies qui la précèdent, et chaque total est la somme de ses lignes.

### Impôt foncier et services municipaux

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `property.assessed-value` | Valeur imposable de la maison, ramenée au 1er janvier 2016 | aucun : estimation de la valeur imposable (`docs/methods/valeur-imposable-ottawa.md`) | prix de la maison 650 000,00 $ × 99,0 ÷ 161,9 (l'Indice des prix des logements neufs de Statistique Canada, partie ontarienne d'Ottawa-Gatineau, maison et terrain : janvier 2016, le mois de la date d'évaluation, et octobre 2026, le dernier mois publié ; le rapport gardé entier) = 397 467,5726 $, arrondi à 397 467,57 $ | `property-tax $.assessmentIndex.valuationDate`, `property-tax $.assessmentIndex.comparison` | 397 467,57 $ |
| `property.municipal-tax` | Impôt foncier municipal, au taux urbain implicite de la maison moyenne | aucun : budget provisoire de 2026 de la Ville d'Ottawa | 397 467,57 $ × 0,011067 = 4 398,7736 $, arrondi à 4 398,77 $ | `property-tax $.municipalRate` | 4 398,77 $ |
| `property.school-tax` | Impôt scolaire, au taux résidentiel de l'Ontario | aucun : Règlement de l'Ontario 400/98 | 397 467,57 $ × 0,00153 = 608,1254 $, arrondi à 608,13 $ | `property-tax $.educationRate` | 608,13 $ |
| `property.waste` | Frais des déchets solides du compte d'impôt foncier | aucun : compte d'impôt foncier de la Ville d'Ottawa | frais annuels d'une maison à la collecte en bordure de rue : 267,00 $ | `property-tax $.solidWasteCharge` | 267,00 $ |
| `property.water.fixed-charges` | Frais fixes de la facture d'eau : eau et eaux usées au jour, incendies et eaux pluviales au prorata des jours | aucun : budget adopté de 2026 de la Ville d'Ottawa | janvier à mars (90 jours), tarifs de la période 1 : 90 × (0,375 $ + 0,337 $) = 64,0800 $ et (54,21 $ + 235,10 $) × 90 ÷ 365 = 71,3367 $ ; avril à décembre (275 jours), tarifs de la période 2 : 275 × (0,385 $ + 0,354 $) = 203,2250 $ et (55,67 $ + 252,97 $) × 275 ÷ 365 = 232,5370 $ ; total 571,1787 $, arrondi à 571,18 $ | `water $.periods[0].dailyWaterCharge`, `water $.periods[0].dailyWastewaterCharge`, `water $.periods[0].annualFireCharge`, `water $.periods[0].annualStormwaterCharge`, `water $.periods[1].dailyWaterCharge`, `water $.periods[1].dailyWastewaterCharge`, `water $.periods[1].annualFireCharge`, `water $.periods[1].annualStormwaterCharge` | 571,18 $ |
| `property.water.consumption-charges` | Eau et eaux usées consommées, par tranches mensuelles, sur la consommation estimée | aucun : budget adopté de 2026 de la Ville d'Ottawa et méthode de l'eau (`docs/methods/eau-ottawa.md`) | 2 personnes × 184 litres par jour = 0,368 m³ par jour, chaque mois compté à ses tranches de 6, 25 et 180 m³ ; janvier à mars (3 mois, 33,120 m³), tarifs de la période 1 : 18,000 m³ à la première tranche × (0,94 $ + 0,88 $) + 15,120 m³ à la deuxième × (1,86 $ + 1,76 $) = 87,4944 $ ; avril à décembre (9 mois, 101,200 m³), tarifs de la période 2 : 54,000 m³ à la première tranche × (0,96 $ + 0,92 $) + 47,200 m³ à la deuxième × (1,91 $ + 1,85 $) = 278,9920 $ ; total 366,4864 $, arrondi à 366,49 $ | `water $.residentialDailyUsePerPerson`, `water $.periods[0].waterBlocks[0].upTo`, `water $.periods[0].waterBlocks[0].price`, `water $.periods[0].wastewaterBlocks[0].upTo`, `water $.periods[0].wastewaterBlocks[0].price`, `water $.periods[0].waterBlocks[1].upTo`, `water $.periods[0].waterBlocks[1].price`, `water $.periods[0].wastewaterBlocks[1].upTo`, `water $.periods[0].wastewaterBlocks[1].price`, `water $.periods[1].waterBlocks[0].upTo`, `water $.periods[1].waterBlocks[0].price`, `water $.periods[1].wastewaterBlocks[0].upTo`, `water $.periods[1].wastewaterBlocks[0].price`, `water $.periods[1].waterBlocks[1].upTo`, `water $.periods[1].waterBlocks[1].price`, `water $.periods[1].wastewaterBlocks[1].upTo`, `water $.periods[1].wastewaterBlocks[1].price` | 366,49 $ |
| `property.total` | Impôt foncier et services municipaux de l'année | aucun : somme propre au simulateur | `property.municipal-tax` 4 398,77 $ + `property.school-tax` 608,13 $ + `property.waste` 267,00 $ + `property.water.fixed-charges` 571,18 $ + `property.water.consumption-charges` 366,49 $ = 6 211,57 $ | aucune : lignes précédentes | 6 211,57 $ |

### Électricité et chauffage

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `electricity.energy` | Frais d'électricité de la grille tarifaire réglementée, plan par paliers | aucun : prix de la CEO, facture d'Hydro Ottawa | consommation de l'année : 10,49 + 3,66 + 4,06 = 18,21 GJ × 1 000 ÷ 3,6 = 5 058,3333 kWh, soit 421,5278 kWh par mois ; janvier à avril (4 mois), seuil de 1 000 kWh, sous lequel reste chaque mois : 4 × 421,5278 kWh × 0,12 $ = 202,3333 $ ; mai à octobre (6 mois), seuil de 600 kWh, sous lequel reste chaque mois : 6 × 421,5278 kWh × 0,12 $ = 303,5000 $ ; novembre à décembre (2 mois), seuil de 1 000 kWh, sous lequel reste chaque mois : 2 × 421,5278 kWh × 0,112 $ = 94,4222 $ ; total 600,2556 $, arrondi à 600,26 $ | `energy-use $.houseAverage.appliances`, `energy-use $.houseAverage.lighting`, `energy-use $.houseAverage.spaceCooling`, `electricity $.periods[0].tierOneThreshold`, `electricity $.periods[0].tierOnePrice`, `electricity $.periods[0].tierTwoPrice`, `electricity $.periods[1].tierOneThreshold`, `electricity $.periods[1].tierOnePrice`, `electricity $.periods[1].tierTwoPrice`, `electricity $.periods[2].tierOneThreshold`, `electricity $.periods[2].tierOnePrice`, `electricity $.periods[2].tierTwoPrice` | 600,26 $ |
| `electricity.delivery` | Frais de livraison d'Hydro Ottawa | aucun : barème de la CEO pour Hydro Ottawa | frais mensuels 12 × (39,20 $ − 1,19 $ + 0,42 $) = 12 × 38,43 $ = 461,16 $ ; frais par kWh 5 058,3333 kWh × (0,00007 $ − 0,0010 $ + 0,0007 $ + 0,0138 $ + 0,0078 $ = 0,02137 $) = 108,0966 $ ; pertes en ligne (1,0332 − 1) × 600,2556 $ = 19,9285 $ ; total 589,1851 $, arrondi à 589,19 $ | `electricity $.delivery.monthlyServiceCharge`, `electricity $.delivery.monthlyGroupTwoDeferralRider`, `electricity $.delivery.monthlySmartMeteringEntityCharge`, `electricity $.delivery.lowVoltageRate`, `electricity $.delivery.groupOneDeferralRider`, `electricity $.delivery.capacityBasedRecoveryRider`, `electricity $.delivery.networkServiceRate`, `electricity $.delivery.connectionServiceRate`, `electricity $.totalLossFactor`, `energy-use $.houseAverage.appliances`, `energy-use $.houseAverage.lighting`, `energy-use $.houseAverage.spaceCooling` | 589,19 $ |
| `electricity.regulatory` | Frais réglementaires | aucun : barème de la CEO pour Hydro Ottawa | frais mensuels 12 × 0,25 $ = 3,00 $ ; frais par kWh 5 058,3333 kWh × (0,0041 $ + 0,0006 $ + 0,0006 $ = 0,0053 $) = 26,8092 $ ; total 29,8092 $, arrondi à 29,81 $ | `electricity $.regulatory.wholesaleMarketServiceRate`, `electricity $.regulatory.capacityBasedRecoveryRate`, `electricity $.regulatory.ruralRemoteRateProtectionRate`, `electricity $.regulatory.monthlyStandardSupplyServiceCharge`, `energy-use $.houseAverage.appliances`, `energy-use $.houseAverage.lighting`, `energy-use $.houseAverage.spaceCooling` | 29,81 $ |
| `electricity.ontario-rebate` | Remise de l'Ontario pour l'électricité | aucun : Règlement de l'Ontario 363/16 | chaque mois, le taux de sa période × (frais d'électricité + livraison + frais réglementaires du mois) ; janvier à avril : 4 × (50,5833 $ + 49,1174 $ + 2,4841 $) × 0,235 = 96,0538 $ ; mai à octobre : 6 × (50,5833 $ + 49,1174 $ + 2,4841 $) × 0,235 = 144,0806 $ ; novembre à décembre : 2 × (47,2111 $ + 49,0055 $ + 2,4841 $) × 0,157 = 30,9920 $ ; total 271,1264 $, arrondi à 271,13 $ | `electricity $.periods[0].ontarioElectricityRebateRate`, `electricity $.periods[1].ontarioElectricityRebateRate`, `electricity $.periods[2].ontarioElectricityRebateRate` | 271,13 $ |
| `electricity.hst` | TVH sur la facture d'électricité | aucun : taux de l'ARC | (600,26 $ + 589,19 $ + 29,81 $ − 271,13 $ = 948,13 $) × 0,13 = 123,2569 $, arrondi à 123,26 $ | `ontario-sales-tax $.hstRate` | 123,26 $ |
| `electricity.total` | Facture d'électricité de l'année, taxes comprises | aucun : somme propre au simulateur | 948,13 $ + 123,26 $ = 1 071,39 $ | aucune : lignes précédentes | 1 071,39 $ |
| `natural-gas.customer-charge` | Frais mensuels du client d'Enbridge Gas | aucun : tarif 1 d'Enbridge Gas approuvé par la CEO | 12 mois × 27,69 $ (le même chaque trimestre) = 332,28 $ | `natural-gas $.periods[0].monthlyCustomerCharge`, `natural-gas $.periods[1].monthlyCustomerCharge`, `natural-gas $.periods[2].monthlyCustomerCharge`, `natural-gas $.periods[3].monthlyCustomerCharge` | 332,28 $ |
| `natural-gas.delivery` | Livraison du gaz naturel, par tranches mensuelles | aucun : tarif 1 d'Enbridge Gas approuvé par la CEO | consommation de l'année : 66,37 GJ + 17,35 GJ = 83,72 GJ × 1 000 ÷ 39,08 = 2 142,2723 m³, soit 178,5227 m³ par mois, dans la quatrième tranche (plus de 170 m³) ; janvier à mars : 3 × (30 m³ × 0,145727 $ + 55 m³ × 0,137344 $ + 85 m³ × 0,13078 $ + 8,5227 m³ × 0,125886 $) = 72,3448 $ ; avril à juin : 3 × (30 m³ × 0,147285 $ + 55 m³ × 0,138902 $ + 85 m³ × 0,132338 $ + 8,5227 m³ × 0,127444 $) = 73,1792 $ ; juillet à septembre : 3 × (30 m³ × 0,143745 $ + 55 m³ × 0,135362 $ + 85 m³ × 0,128798 $ + 8,5227 m³ × 0,123904 $) = 71,2833 $ ; octobre à décembre : 3 × (30 m³ × 0,142691 $ + 55 m³ × 0,134308 $ + 85 m³ × 0,127744 $ + 8,5227 m³ × 0,12285 $) = 70,7188 $ ; total 287,5259 $, arrondi à 287,53 $ | `energy-use $.houseAverage.spaceHeating`, `energy-use $.houseAverage.waterHeating`, `natural-gas $.heatingValueMegajoulesPerCubicMetre`, `natural-gas $.periods[0].deliveryBlocks[0].upTo`, `natural-gas $.periods[0].deliveryBlocks[0].price`, `natural-gas $.periods[0].deliveryBlocks[1].upTo`, `natural-gas $.periods[0].deliveryBlocks[1].price`, `natural-gas $.periods[0].deliveryBlocks[2].upTo`, `natural-gas $.periods[0].deliveryBlocks[2].price`, `natural-gas $.periods[0].deliveryBlocks[3].price`, `natural-gas $.periods[1].deliveryBlocks[0].upTo`, `natural-gas $.periods[1].deliveryBlocks[0].price`, `natural-gas $.periods[1].deliveryBlocks[1].upTo`, `natural-gas $.periods[1].deliveryBlocks[1].price`, `natural-gas $.periods[1].deliveryBlocks[2].upTo`, `natural-gas $.periods[1].deliveryBlocks[2].price`, `natural-gas $.periods[1].deliveryBlocks[3].price`, `natural-gas $.periods[2].deliveryBlocks[0].upTo`, `natural-gas $.periods[2].deliveryBlocks[0].price`, `natural-gas $.periods[2].deliveryBlocks[1].upTo`, `natural-gas $.periods[2].deliveryBlocks[1].price`, `natural-gas $.periods[2].deliveryBlocks[2].upTo`, `natural-gas $.periods[2].deliveryBlocks[2].price`, `natural-gas $.periods[2].deliveryBlocks[3].price`, `natural-gas $.periods[3].deliveryBlocks[0].upTo`, `natural-gas $.periods[3].deliveryBlocks[0].price`, `natural-gas $.periods[3].deliveryBlocks[1].upTo`, `natural-gas $.periods[3].deliveryBlocks[1].price`, `natural-gas $.periods[3].deliveryBlocks[2].upTo`, `natural-gas $.periods[3].deliveryBlocks[2].price`, `natural-gas $.periods[3].deliveryBlocks[3].price` | 287,53 $ |
| `natural-gas.transportation` | Transport du gaz naturel vers Enbridge | aucun : tarif 1 d'Enbridge Gas approuvé par la CEO | 535,5681 m³ par trimestre (le quart de 2 142,2723 m³) × (0,056716 $ + 0,06251 $ + 0,054267 $ + 0,054818 $) = 122,2761 $, arrondi à 122,28 $ | `natural-gas $.periods[0].transportationCharge`, `natural-gas $.periods[1].transportationCharge`, `natural-gas $.periods[2].transportationCharge`, `natural-gas $.periods[3].transportationCharge`, `energy-use $.houseAverage.spaceHeating`, `energy-use $.houseAverage.waterHeating`, `natural-gas $.heatingValueMegajoulesPerCubicMetre` | 122,28 $ |
| `natural-gas.commodity` | Approvisionnement en gaz naturel | aucun : tarif 1 d'Enbridge Gas approuvé par la CEO | 535,5681 m³ par trimestre (le quart de 2 142,2723 m³) × (0,137599 $ + 0,101745 $ + 0,103025 $ + 0,094741 $) = 234,1022 $, arrondi à 234,10 $ | `natural-gas $.periods[0].commodityCharge`, `natural-gas $.periods[1].commodityCharge`, `natural-gas $.periods[2].commodityCharge`, `natural-gas $.periods[3].commodityCharge`, `energy-use $.houseAverage.spaceHeating`, `energy-use $.houseAverage.waterHeating`, `natural-gas $.heatingValueMegajoulesPerCubicMetre` | 234,10 $ |
| `natural-gas.cost-adjustment` | Ajustement des coûts du gaz naturel | aucun : tarif 1 d'Enbridge Gas approuvé par la CEO | 535,5681 m³ par trimestre (le quart de 2 142,2723 m³) × ((−0,025663 $) + (−0,025697 $) + (−0,001686 $) + 0,005322 $) = −25,5595 $, arrondi à −25,56 $ | `natural-gas $.periods[0].costAdjustment`, `natural-gas $.periods[1].costAdjustment`, `natural-gas $.periods[2].costAdjustment`, `natural-gas $.periods[3].costAdjustment`, `energy-use $.houseAverage.spaceHeating`, `energy-use $.houseAverage.waterHeating`, `natural-gas $.heatingValueMegajoulesPerCubicMetre` | -25,56 $ |
| `natural-gas.hst` | TVH sur la facture de gaz naturel | aucun : taux de l'ARC | (332,28 $ + 287,53 $ + 122,28 $ + 234,10 $ − 25,56 $ = 950,63 $) × 0,13 = 123,5819 $, arrondi à 123,58 $ | `ontario-sales-tax $.hstRate` | 123,58 $ |
| `natural-gas.total` | Facture de gaz naturel de l'année, taxes comprises | aucun : somme propre au simulateur | 950,63 $ + 123,58 $ = 1 074,21 $ | aucune : lignes précédentes | 1 074,21 $ |
| `housing.energy` | Électricité et chauffage | aucun : somme propre au simulateur | `electricity.total` 1 071,39 $ + `natural-gas.total` 1 074,21 $ = 2 145,60 $ | aucune : lignes précédentes | 2 145,60 $ |

### Relevés d'oracle de la maison

Aucune ligne de la maison n'a d'oracle en ligne, et chacune se vérifie par cette feuille et les citations de ses données :

- **L'impôt foncier** : l'estimateur de l'impôt foncier d'Ottawa est sur `ottawa.ca`, qui refuse l'outil de capture (recherche de la tâche 5.17), et aucun outil ne ramène un prix à une valeur de 2016. L'exemple du budget provisoire sert d'oracle fixe du taux municipal : la maison urbaine moyenne, évaluée 415 000 $, paie 4 593 $ ; au taux de la feuille, 415 000,00 $ × 0,011067 = 4 592,81 $, à 0,19 $ près (le taux arrondi à six décimales).
- **L'eau** : la Ville ne publie pas de calculateur de la facture d'eau ; ses tarifs se lisent dans le budget adopté de 2026.
- **L'électricité et le gaz naturel** : comme pour les logements de la tâche 3.3, la calculatrice de factures de la CEO ne répond pas à l'outil de capture, et Enbridge Gas ne publie aucun calculateur qui prenne une consommation.
- **Le CIOCEIF**, que l'impôt foncier change, a son relevé : celui du calculateur de prestations de l'ARC, à l'impôt foncier de ce cas (section « Allocations et crédits remboursables »).

## Taxes de vente

Partie ajoutée le 2026-11-26 par la tâche 3.8 : les taxes de vente que le foyer paie dans l'année sur un panier de consommation estimé, le même des deux côtés de la rivière, selon la méthode de [`docs/methods/panier.md`](../../methods/panier.md) (décision du mainteneur du 2026-11-26 : ses huit recommandations, retenues telles quelles). À Ottawa, la TVH (`sales-tax.hst`). Ses lignes sont du signe des lignes payées : `sales-tax.total` se retranche de ce qu'il reste au foyer. Elles sont celles du foyer, sans préfixe d'adulte (`data/reference-cases/README.md`, « Lignes des taxes de vente »). Aucune ne suit un formulaire : aucun formulaire du contribuable ne calcule une taxe de vente, et la méthode écrit chaque règle.

### Données et hypothèses

Les données : `data/2026/federal/household-spending.json` (préfixe `household-spending`, le panier, tâche 3.7), `data/2026/federal/sales-tax.json` (`federal-sales-tax`), `data/2026/ontario/sales-tax.json` (`ontario-sales-tax`) et `data/2026/quebec/sales-tax.json` (`quebec-sales-tax`). La colonne « Données » donne le chemin JSON de chaque valeur dans le fichier que son préfixe nomme.

- **Le revenu qui situe le foyer** (méthode, section 4) : le revenu d'emploi brut de ses adultes, 55 000,00 $ + 55 000,00 $ = 110 000,00 $, le même des deux côtés, sans ses prestations (hypothèse affichée) ; ramené en dollars de 2023 par l'IPC d'ensemble du Canada, moyenne annuelle, de 2023 (157,1) à 2025 (164,2), la dernière année complète publiée (décision 7) : `sales-tax.reference-income`, arrondi au cent.
- **La position dans les quintiles** (décision 3) : le revenu moyen de chaque quintile de l'Enquête canadienne sur le revenu (tableau 11-10-0192-01, familles économiques et personnes hors famille économique, Canada, 2023), la moyenne de ses deux déciles, en dollars de 2024, ramené en dollars de 2023 par l'IPC (157,1 ÷ 160,9), sans arrondi : 22 456,81 $, 51 650,65 $, 83 920,11 $, 129 761,28 $, 263 086,36 $ (affichés au cent). L'unité de l'ECR, la famille économique, n'est pas celle de l'EDM, le ménage (interprétation 3, méthode, section 4).
- **L'interpolation** : 105 243,61 $ se situe entre le revenu moyen du troisième quintile (83 920,11 $) et celui du quatrième quintile (129 761,28 $) ; le poids du second est (105 243,61 $ − 83 920,11 $) ÷ (129 761,28 $ − 83 920,11 $) = 0,465161 (affiché à six décimales, jamais arrondi dans le calcul). Chaque catégorie vaut sa dépense du troisième quintile plus 0,465161 fois l'écart jusqu'à celle du quatrième quintile (Enquête sur les dépenses des ménages de 2023, tableau 11-10-0223-01, Canada, autorité B).
- **La composition** (décision 4 (a)) : un foyer sans enfant ; les vêtements pour enfants et les jouets valent 0, et leur dépense publiée dans un quintile se retranche de leur catégorie mère (méthode, section 7, règle 2). Une cellule supprimée (`F`) reste dans sa catégorie mère, jamais estimée (règle 3).
- **Les aliments achetés au magasin** (décision 4 (b)) : seule leur part taxable entre dans le panier, les boissons gazeuses sucrées, les confiseries et les croustilles du tableau 11-10-0125-01, tous ménages du Canada : 136 $ + 119 $ + 80 $ + 64 $ + 9 $ + 123 $ = 531 $ sur 8 579 $, soit 0,061895 (interprétation 2), appliquée à la dépense de chaque quintile ; le reste est détaxé des deux côtés.
- **Ce que le panier écarte** (méthode, section 3) : le loyer, l'électricité et le chauffage, la garde, tout le transport privé, le transport en commun, les voyages, les impôts et cotisations, l'assurance-vie et les dons ; et chaque catégorie détaxée ou exonérée des deux côtés (méthode, section 6), dont les primes d'assurance et l'immatriculation des véhicules récréatifs, retranchées de leur catégorie mère.
- **Les traitements** (méthode, section 6) : au taux général, la TVH de 13 % à Ottawa, la TPS de 5 % et la TVQ de 9,975 % à Gatineau ; les vêtements pour enfants, avec la remise de la partie provinciale de 8 % de la TVH à Ottawa (5 %), et la TPS et la TVQ à Gatineau ; les livres, avec la même remise à Ottawa, et la TPS seule à Gatineau (la TVQ ne s'y applique pas) ; les autres articles en papier (le papier hygiénique et les mouchoirs), sans TVQ à partir du 15 juillet 2026 : la TVQ s'y applique 195 jours sur 365 (du 1er janvier au 14 juillet).
- **Ce que la méthode suppose** (section 8, hypothèses du poste) : le panier d'un ménage moyen du Canada au même revenu, le même des deux côtés, tout acheté dans la province de résidence ; les dépenses de 2023 indexées par l'IPC d'ensemble, en dollars de 2025.
- **Arrondi** : le revenu de référence arrondi au cent ; chaque catégorie, interpolée sans arrondi ; chaque ligne du panier, la somme exacte des catégories de son traitement en dollars de 2023, multipliée par l'IPC (164,2 ÷ 157,1) et arrondie une fois au cent, la moitié vers le haut ; chaque taxe sur les lignes arrondies du panier, arrondie une fois au cent sur l'année (méthode, section 7, règle 5). Une vraie caisse arrondit la taxe de chaque achat : l'écart se compte en cents.

### Le panier

La dépense de chaque catégorie retenue dans les deux quintiles qui encadrent le foyer, puis celle du foyer, interpolée au poids 0,465161, en dollars de 2023 (affichée au cent) :

| Catégorie de l'EDM | Traitement | Troisième quintile | Quatrième quintile | Dépense du foyer (dollars de 2023) |
|---|---|---|---|---|
| Part taxable des aliments achetés au magasin (`taxableStoreFood`) | au taux général | 7 904 $ × 0,061895 | 10 063 $ × 0,061895 | 551,38 $ |
| Aliments achetés au restaurant (`restaurantFood`) | au taux général | 3 213 $ | 3 583 $ | 3 385,11 $ |
| Communications (`communications`) | au taux général | 3 502 $ | 3 886 $ | 3 680,62 $ |
| Aide domestique et autres services d'entretien ménager (sauf les services de garde) (`domesticHelp`) | au taux général | 107 $ | 158 $ | 130,72 $ |
| Dépenses pour les animaux domestiques (`pets`) | au taux général | 707 $ | 899 $ | 796,31 $ |
| Produits et équipement de nettoyage (`cleaningProducts`) | au taux général | 231 $ | 287 $ | 257,05 $ |
| Papeterie (sauf les fournitures scolaires) (`stationery`) | au taux général | 75 $ | 115 $ | 93,61 $ |
| Autres articles en papier (`otherPaperArticles`) | autres articles en papier | 177 $ | 266 $ | 218,40 $ |
| Articles en plastique et en aluminium (`plasticAndFoilArticles`) | au taux général | 51 $ | 84 $ | 66,35 $ |
| Fournitures et services de jardinage (`gardening`) | au taux général | 281 $ | 625 $ | 441,02 $ |
| Autres accessoires pour la maison (`otherHouseAccessories`) | au taux général | 214 $ | 113 $ | 167,02 $ |
| Ameublement et équipement ménagers (`furnishingsAndEquipment`) | au taux général | 3 162 $ | 3 975 $ | 3 540,18 $ |
| Vêtements et accessoires (`clothingAndAccessories`) | au taux général | 2 661 $ − 269 $ = 2 392 $ | 3 158 $ − 412 $ = 2 746 $ | 2 556,67 $ |
| Vêtements pour enfants (enfants âgés de moins de 14 ans) (`childrensClothing`) | vêtements pour enfants | 0 (foyer sans enfant) | 0 (foyer sans enfant) | 0,00 $ |
| Taxi (inclut les pourboires) (`taxi`) | au taux général | 72 $ | 66 $ | 69,21 $ |
| Autres moyens de transport locaux (`otherLocalTransport`) | au taux général | 43 $ | 53 $ | 47,65 $ |
| Services de transport entre particuliers (`ridesharing`) | au taux général | 111 $ | 152 $ | 130,07 $ |
| Services de déménagement et d'entreposage (`moving`) | au taux général | 136 $ | 119 $ | 128,09 $ |
| Médicaments, produits pharmaceutiques, articles et équipement pour soins de santé sans ordonnance (`nonPrescriptionHealthProducts`) | au taux général | 673 $ | 626 $ | 651,14 $ |
| Soins personnels (`personalCare`) | au taux général | 1 672 $ | 2 218 $ | 1 925,98 $ |
| Matériel de loisirs et services connexes (`recreationEquipment`) | au taux général | 1 362 $ − 131 $ = 1 231 $ | 1 663 $ | 1 431,95 $ |
| Jouets pour enfants (`toys`) | au taux général | 0 (foyer sans enfant) | supprimée (F) : dans la catégorie mère | 0,00 $ |
| Matériel et services de divertissement au foyer (`homeEntertainment`) | au taux général | 292 $ | 355 $ | 321,31 $ |
| Divertissement (`entertainment`) | au taux général | 837 $ | 958 $ | 893,28 $ |
| Fréquentation d'établissements récréatifs et frais pour autres activités récréatives (`recreationFacilities`) | au taux général | 341 $ | 602 $ | 462,41 $ |
| Autres services récréatifs (`otherRecreationServices`) | au taux général | 93 $ | 130 $ | 110,21 $ |
| Véhicules récréatifs et services connexes (`recreationalVehicles`) | au taux général | 697 $ − 51 $ − 23 $ = 623 $ | 1 405 $ − 69 $ − 23 $ = 1 313 $ | 943,96 $ |
| Cours et leçons d’intérêt personnel (sauf les cours de conduite) (`personalInterestCourses`) | au taux général | 170 $ | 277 $ | 219,77 $ |
| Manuels et fournitures scolaires (`textbooksAndSupplies`) | au taux général | 127 $ | 149 $ | 137,23 $ |
| Matériel de lecture et autres imprimés (`readingMaterials`) | au taux général | 169 $ − 104 $ = 65 $ | 261 $ − 138 $ = 123 $ | 91,98 $ |
| Livres et livres numériques (sauf les manuels scolaires) (`books`) | livres | 104 $ | 138 $ | 119,82 $ |
| Produits de tabac, boissons alcoolisées et cannabis pour usage non-thérapeutique (`tobaccoAlcoholCannabis`) | au taux général | 1 812 $ | 1 952 $ | 1 877,12 $ |
| Honoraires d'avocat et de notaire non reliés au logement (`legalFees`) | au taux général | 174 $ | 184 $ | 178,65 $ |
| Contributions et cotisations à des clubs sociaux et d'autres organisations (`socialClubs`) | au taux général | 53 $ | 66 $ | 59,05 $ |
| Services funéraires (`funeralServices`) | au taux général | 230 $ | 174 $ | 203,95 $ |
| Adhésion aux magasins de gros/magasins de détails (`warehouseMemberships`) | au taux général | 114 $ | 151 $ | 131,21 $ |

### Lignes

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `sales-tax.reference-income` | Revenu du foyer qui situe son panier, en dollars de 2023 | aucun : méthode du panier (`docs/methods/panier.md`) | 110 000,00 $ × 157,1 ÷ 164,2 = 105 243,61 $, arrondi à 105 243,61 $ | `household-spending $.consumerPriceIndex[0].index`, `household-spending $.consumerPriceIndex[2].index` | 105 243,61 $ |
| `sales-tax.basket.general` | Panier au taux général des deux côtés | aucun : méthode du panier (`docs/methods/panier.md`) | somme des 33 catégories de ce traitement du tableau du panier, 25 680,25 $ (dollars de 2023) × 164,2 ÷ 157,1 = 26 840,85 $, arrondi à 26 840,85 $ | `household-spending` : `$.consumerPriceIndex[0].index`, `$.consumerPriceIndex[1].index`, `$.consumerPriceIndex[2].index`, `$.incomeDeciles[4].meanIncome`, `$.incomeDeciles[5].meanIncome`, `$.incomeDeciles[6].meanIncome`, `$.incomeDeciles[7].meanIncome`, `$.quintiles[2]` et `$.quintiles[3]` (chaque catégorie de ce traitement dans le tableau du panier), `$.storeFood.total` et ses six catégories taxables ; `federal-sales-tax $.taxableStoreFood` (ses six catégories) | 26 840,85 $ |
| `sales-tax.basket.childrens-clothing` | Vêtements pour enfants du panier | aucun : méthode du panier (`docs/methods/panier.md`) | la catégorie de ce traitement du tableau du panier, 0,00 $ (dollars de 2023) × 164,2 ÷ 157,1 = 0,00 $, arrondi à 0,00 $ | aucune : foyer sans enfant, catégorie à 0 | 0,00 $ |
| `sales-tax.basket.books` | Livres du panier | aucun : méthode du panier (`docs/methods/panier.md`) | la catégorie de ce traitement du tableau du panier, 119,82 $ (dollars de 2023) × 164,2 ÷ 157,1 = 125,23 $, arrondi à 125,23 $ | `household-spending` : `$.consumerPriceIndex[0].index`, `$.consumerPriceIndex[1].index`, `$.consumerPriceIndex[2].index`, `$.incomeDeciles[4].meanIncome`, `$.incomeDeciles[5].meanIncome`, `$.incomeDeciles[6].meanIncome`, `$.incomeDeciles[7].meanIncome`, `$.quintiles[2]` et `$.quintiles[3]` (chaque catégorie de ce traitement dans le tableau du panier) | 125,23 $ |
| `sales-tax.basket.other-paper-articles` | Autres articles en papier du panier | aucun : méthode du panier (`docs/methods/panier.md`) | la catégorie de ce traitement du tableau du panier, 218,40 $ (dollars de 2023) × 164,2 ÷ 157,1 = 228,27 $, arrondi à 228,27 $ | `household-spending` : `$.consumerPriceIndex[0].index`, `$.consumerPriceIndex[1].index`, `$.consumerPriceIndex[2].index`, `$.incomeDeciles[4].meanIncome`, `$.incomeDeciles[5].meanIncome`, `$.incomeDeciles[6].meanIncome`, `$.incomeDeciles[7].meanIncome`, `$.quintiles[2]` et `$.quintiles[3]` (chaque catégorie de ce traitement dans le tableau du panier) | 228,27 $ |
| `sales-tax.basket.total` | Panier taxable d'au moins un côté, en dollars de 2025 | aucun : somme propre au simulateur | 26 840,85 $ + 0,00 $ + 125,23 $ + 228,27 $ = 27 194,35 $ | aucune : lignes précédentes | 27 194,35 $ |
| `sales-tax.hst` | TVH sur le panier, remises de l'Ontario déduites | aucun : taux de l'ARC et remises au point de vente de l'Ontario | (26 840,85 $ + 228,27 $ = 27 069,12 $) × 0,13 + (0,00 $ + 125,23 $ = 125,23 $) × (0,13 − 0,08 = 0,05) = 3 525,2471 $, arrondi à 3 525,25 $ | `ontario-sales-tax $.hstRate`, `ontario-sales-tax $.pointOfSaleRebates.books`, `ontario-sales-tax $.pointOfSaleRebates.childrensClothing` | 3 525,25 $ |
| `sales-tax.total` | Taxes de vente de l'année | aucun : somme propre au simulateur | `sales-tax.hst` 3 525,25 $ | aucune : lignes précédentes | 3 525,25 $ |

### Relevés d'oracle des taxes de vente

Aucune ligne des taxes de vente n'a d'oracle, et chacune se vérifie par cette feuille, la méthode et les citations de ses données :

- **Le panier** : aucun calculateur officiel ne donne le panier d'un foyer ; Statistique Canada publie les dépenses moyennes par quintile et par type de ménage (tableaux cités), et chaque ligne du panier en découle par les règles de la section 7 de la méthode, que le tableau du panier montre catégorie par catégorie.
- **Les taxes** : aucun calculateur officiel ne calcule les taxes d'un panier, ni ne connaît les catégories détaxées, les remises au point de vente de l'Ontario ou les mesures propres à la TVQ. La calculatrice de la TPS/TVH de l'ARC (source `arc-taux-tps-tvh`, la page même dont le tableau des taux est cité, capture `2026-11-26-arc-taux-tps-tvh`) ne fait que multiplier un montant saisi par le taux d'une province : la relever sur les lignes du panier comparerait le produit d'un taux cité par un montant de cette feuille à lui-même, sans rien vérifier de la méthode ; elle n'est pas relevée.
- **La confiance** : le panier est d'autorité B, mais sa construction (la répartition de l'ECR pour l'EDM, la correspondance des catégories) est une interprétation 3 : ses lignes restent « À confirmer » jusqu'à la contre-vérification du mainteneur (méthode, « Ce qui reste à confirmer »).

## Auto

Partie reprise de la feuille de [`ottawa-transport-family-85000-55000`](ottawa-transport-family-85000-55000.md) (tâche 3.13), pour une seule auto (tâche 4.1) : ce que l'auto du foyer lui coûte dans l'année civile 2026, une auto de 15 000 km (`household.cars`). Ses lignes sont du signe des lignes payées : `car.total` se retranche de ce qu'il reste au foyer. Ce sont celles du foyer, sans préfixe d'adulte (`data/reference-cases/README.md`, « Lignes du transport »). Aucune ne suit un formulaire : chacune suit la source que sa colonne « Formulaire » nomme.

### Données et hypothèses

Les données : `data/2026/ontario/vehicle.json` (préfixe `ontario-vehicle`), `data/2026/ottawa/fuel.json` (`ottawa-fuel`) et `data/2026/federal/vehicle.json` (`federal-vehicle`), tâche 3.11. La colonne « Données » donne le chemin JSON de chaque valeur dans le fichier que son préfixe nomme.

- **L'auto** : une voiture à essence, la même des deux côtés (décision 2 du mainteneur du 2026-11-26, tâche 3.10), à son kilométrage annuel, télétravail compris (règle de la tâche 3.12 : les jours de télétravail ne changent pas le kilométrage, le même des deux côtés). Chaque ligne est le montant de l'auto, arrondi une fois au cent, la moitié vers le haut (`data/reference-cases/README.md`, « Lignes du transport ») : les lignes de l'auto 1 de `ottawa-transport-family-85000-55000`, sauf le permis, que les deux adultes de ce cas ne prennent qu'une fois.
- **L'immatriculation** : « Permis pour une voiture de tourisme ou une habitation motorisée, si le titulaire du permis n’est pas un résident du Nord de l’Ontario 120 $ 0 $ » (`ontario-droits-permis-immatriculation`, capture `2026-11-26-ontario-droits-permis-immatriculation`) : 0 $ par auto depuis le 13 mars 2022 (interprétation 1).
- **Le permis** : « Un permis de conduire valide pendant cinq ans coûte 90 $. » (`ontario-renouveler-permis-conduire`, capture `2026-11-26-ontario-renouveler-permis-conduire`) : une année établie en porte le cinquième, 18,00 $ par titulaire (interprétation 2). Un permis par auto, au plus un par adulte (décision 4 du mainteneur du 2026-11-26, tâche 3.10) : une auto, deux adultes, un permis, le plus petit des deux nombres (l'adulte qui conduit l'auto).
- **L'assurance** : l'estimation D de la méthode [`docs/methods/assurance-auto.md`](../../methods/assurance-auto.md), la prime moyenne de l'Ontario de l'ARSF en date de juin 2026, 2 218 $, toutes garanties, pour l'auto, sans correction par région, âge, dossier ou kilométrage (`estimation-assurance-auto-ottawa`, capture `2026-11-27-fsra-prime-moyenne-texte`, interprétation 3, `validUntil` au 2026-12-31).
- **Le carburant** : le kilométrage de l'auto × la consommation d'une voiture à essence du Canada en 2023, 7,7 L/100 km (`rncan-bdce-voitures-canada`, interprétation 1), ÷ 100 × le prix moyen de l'essence ordinaire à Ottawa de janvier à octobre 2026, 1,633 $ le litre (`statcan-prix-detail-essence`, interprétation 2, `validUntil` au 2026-12-31), taxes comprises (l'accise fédérale, la taxe de l'Ontario sur l'essence et la TVH, tâche 3.10).
- **Ce que le poste ne compte pas**, que la réponse dira : l'achat de l'auto et ses taxes, le financement, l'entretien et les pneus, le stationnement, les péages, la vérification mécanique (tâche 3.10).
- **Aucun transport en commun** : aucun adulte n'a `transit`, le cas n'a aucune ligne `transit.*`.
- **Arrondi** : Le carburant de l'auto tombe sur un demi-cent exact (1 886,115 $) : il s'arrondit à 1 886,12 $, la moitié vers le haut ; un arrondi au pair donnerait aussi 1 886,12 $. Les autres lignes sont exactes au cent.

### Lignes

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `car.registration` | Immatriculation des autos du foyer | aucun : droits de ServiceOntario | 1 auto × 0,00 $ = 0,00 $ | `ontario-vehicle $.plateRenewal` | 0,00 $ |
| `car.drivers-licence` | Permis de conduire, un par auto, au plus un par adulte | aucun : droits de ServiceOntario | 1 permis (1 auto, 2 adultes) × (90,00 $ ÷ 5 ans = 18,00 $) = 18,00 $ | `ontario-vehicle $.driversLicence.fee`, `ontario-vehicle $.driversLicence.validityYears` | 18,00 $ |
| `car.insurance` | Assurance automobile estimée, la prime moyenne de la province par auto | aucun : méthode de l'assurance auto (`docs/methods/assurance-auto.md`) | 1 auto × 2 218,00 $ = 2 218,00 $ | `ontario-vehicle $.insurancePremium` | 2 218,00 $ |
| `car.fuel` | Carburant des autos | aucun : prix de Statistique Canada, consommation de RNCan | 15 000 km × 7,7 ÷ 100 = 1 155 L × 1,633 $ = 1 886,115 $, arrondi à 1 886,12 $ | `federal-vehicle $.fuelConsumptionLitresPer100Kilometres`, `ottawa-fuel $.gasolinePricePerLitre` | 1 886,12 $ |
| `car.total` | Auto : ce que les autos du foyer coûtent dans l'année | aucun : somme propre au simulateur | 0,00 $ + 18,00 $ + 2 218,00 $ + 1 886,12 $ = 4 122,12 $ | aucune : lignes précédentes | 4 122,12 $ |

### Relevés d'oracle de l'auto

Aucune ligne de l'auto n'a d'oracle, et chacune se vérifie par cette feuille et les citations de ses données : l'Ontario n'a pas de calculateur (ses droits sont fixes), aucun calculateur public ne cote une prime d'assurance ni le carburant (tâche 3.10). Le cas a ses relevés d'oracle pour ses autres lignes (plus haut).

## À l'achat

Partie ajoutée par la tâche 5.19 : ce que l'achat de la maison coûte une seule fois, une section à part du cas (`purchase.*`), qui ne change pas ce qu'il reste au foyer (décision du mainteneur du 2026-11-30, décision 2). Ce n'est pas le premier logement du foyer (`household.home.firstHome` à `false`) : seuls les droits payés à l'achat y sont, sans remboursement ni crédit.

### Données et hypothèses

Les données : `data/2026/ontario/land-transfer-tax.json` (préfixe `land-transfer-tax`) et `data/2026/federal/income-tax.json` (`federal`), tâche 5.18. La colonne « Données » donne le chemin JSON de chaque valeur dans le fichier que son préfixe nomme.

- **Les droits de cession immobilière de l'Ontario** (source `ontario-calcul-droits-cession-immobiliere`, autorité A, interprétation 1) : sur la contrepartie, le prix d'une maison existante, aux tranches du bien-fonds d'une ou deux habitations unifamiliales (0,5 % jusqu'à 55 000 $, 1 % jusqu'à 250 000 $, 1,5 % jusqu'à 400 000 $, 2 % jusqu'à 2 000 000 $, 2,5 % au-delà). Ottawa ne perçoit aucun droit municipal : la page de l'Ontario ne nomme que celui de Toronto (interprétation 3). Une maison existante ne paie ni TPS ni TVH.
- **Une section à part** (décision 2) : ce que l'achat coûte une seule fois ne change jamais ce qu'il reste au foyer chaque année, comme la trésorerie d'un navetteur. `purchase.total` est le coût net de l'achat : les droits payés, moins le remboursement et les crédits d'un premier logement ; un montant négatif dit que les crédits rendent plus que les droits.
- **Arrondi** : chaque tranche des droits est un produit exact au cent ; chaque crédit est arrondi une fois au cent, la moitié vers le haut.

### Lignes

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `purchase.transfer-tax` | Droits de cession immobilière de l'Ontario | aucun : droits de cession immobilière du ministère des Finances de l'Ontario | sur la contrepartie, le prix de la maison 650 000,00 $ : 55 000,00 $ × 0,005 = 275,00 $ + (250 000,00 $ − 55 000,00 $) × 0,01 = 1 950,00 $ + (400 000,00 $ − 250 000,00 $) × 0,015 = 2 250,00 $ + (650 000,00 $ − 400 000,00 $) × 0,02 = 5 000,00 $ ; total 9 475,00 $ | `land-transfer-tax $.brackets[0].upTo`, `land-transfer-tax $.brackets[0].rate`, `land-transfer-tax $.brackets[1].upTo`, `land-transfer-tax $.brackets[1].rate`, `land-transfer-tax $.brackets[2].upTo`, `land-transfer-tax $.brackets[2].rate`, `land-transfer-tax $.brackets[3].upTo`, `land-transfer-tax $.brackets[3].rate` | 9 475,00 $ |
| `purchase.total` | Ce que l'achat coûte une seule fois, net du remboursement et des crédits d'un premier logement | aucun : somme propre au simulateur | `purchase.transfer-tax` 9 475,00 $ = 9 475,00 $ | aucune : lignes précédentes | 9 475,00 $ |

### Relevés d'oracle de l'achat

Aucun calculateur en ligne n'est relevé : l'Ontario n'en a pas pour les droits de cession (recherche de la tâche 5.17), et sa page de calcul donne des exemples. Son exemple d'un bien-fonds de 400 000 $ sert d'oracle fixe : « Total des droits de cession immobilière = 4 475 $ » (capture `2026-11-30-ontario-calcul-droits-cession-immobiliere`). Le cas, à 650 000 $, suit les mêmes tranches ; sa ligne se vérifie par cette feuille et les citations de ses tranches.
