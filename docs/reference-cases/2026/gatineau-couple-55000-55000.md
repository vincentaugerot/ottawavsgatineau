# Cas de référence 2026 : couple à Gatineau, 55 000 $ et 55 000 $

Feuille de calcul du cas `gatineau-couple-55000-55000`, écrite à la main avant le code (`docs/architecture.md`, D5). Ses valeurs attendues sont dans [`data/reference-cases/2026/gatineau-couple-55000-55000.json`](../../../data/reference-cases/2026/gatineau-couple-55000-55000.json), statut `captured` (relevées par un agent, à contre-vérifier par le mainteneur). Le format des cas, les lignes d'un couple et les identifiants de ligne sont dans [`data/reference-cases/README.md`](../../../data/reference-cases/README.md).

## Foyer

Couple de Gatineau, mariés ou conjoints de fait qui vivent ensemble toute l'année (ni l'un ni l'autre ne vit seul), deux adultes de moins de 65 ans, sans enfant, locataires ; adulte 1 : un revenu d'emploi de 55 000,00 $ d'un employeur du Québec, lieu de travail à Gatineau toute l'année ; adulte 2 : un revenu d'emploi de 55 000,00 $ d'un employeur du Québec, lieu de travail à Gatineau toute l'année ; chaque adulte couvert toute l'année par l'assurance médicaments de base du régime collectif auquel il a adhéré par son employeur ; aucune autre déduction ni aucun autre crédit. Côté Gatineau : l'impôt fédéral d'un résident du Québec (avec l'abattement du Québec) et l'impôt du Québec de chaque adulte, sur sa propre déclaration, et ses cotisations au RRQ, à l'AE au taux du Québec et au RQAP. Les allocations et les crédits remboursables (Allocation canadienne pour les travailleurs, crédit pour la TPS/TVH, crédit d'impôt pour solidarité, prime au travail) sont un autre poste du simulateur et ne sont pas dans ce cas.

## Formulaires et données

Les formulaires de 2026 ne sont pas encore publiés : chaque ligne suit le formulaire de 2025, le plus récent, avec les valeurs de 2026 de `data/`, comme les cas d'une personne seule. Les annexes du couple (annexes 5 et 2 de la T1) ont été capturées le 2026-11-25 (tâche 2.6). Les numéros de ligne à cinq chiffres sont ceux de la T1 ; une ligne sans ce numéro est celle de la numérotation interne du formulaire. Les lignes de la TP-1 ont trois chiffres.

| Formulaire | Source (`data/sources.json`) | Capture |
|---|---|---|
| Déclaration de revenus et de prestations T1 2025, Québec (5005-R) | `cra-t1-quebec-2025` | `2026-11-24-cra-t1-quebec-2025` |
| Annexe 8 de 2025, Cotisations au Régime de rentes du Québec (5005-S8) | `cra-t1-annexe-8-quebec-2025` | `2026-11-24-cra-t1-annexe-8-quebec-2025` |
| Feuille de travail fédérale de 2025 (5000-D1) | `cra-t1-feuille-travail-federale-2025` | `2026-11-24-cra-t1-feuille-travail-federale-2025` |
| Déclaration de revenus TP-1 2025 (TP-1.D) | `revenu-quebec-tp1-2025` | `2026-11-24-revenu-quebec-tp1-2025` |
| Annexe B de 2025, Allègements fiscaux (TP-1.D.B) | `revenu-quebec-tp1-annexe-b-2025` | `2026-11-24-revenu-quebec-tp1-annexe-b-2025` |
| Annexe U de 2025, Cotisation et déduction relatives au RRQ (TP-1.D.U) | `revenu-quebec-tp1-annexe-u-2025` | `2026-11-24-revenu-quebec-tp1-annexe-u-2025` |
| Grilles de calcul de 2025 (TP-1.D.GR) | `revenu-quebec-tp1-grilles-2025` | `2026-11-24-revenu-quebec-tp1-grilles-2025` |
| Guide de la déclaration de revenus 2025 (TP-1.G) | `revenu-quebec-tp1-guide-2025` | `2026-11-24-revenu-quebec-tp1-guide-2025` |
| Annexe 5 de 2025, Montants pour époux ou conjoint de fait et les personnes à charge (5000-S5) | `cra-t1-annexe-5-2025` | `2026-11-25-cra-t1-annexe-5-2025` |
| Annexe 2 de 2025, Montants fédéraux transférés de votre époux ou conjoint de fait (5000-S2) | `cra-t1-annexe-2-2025` | `2026-11-25-cra-t1-annexe-2-2025` |

Les données : `data/2026/federal/income-tax.json`, `data/2026/federal/payroll.json`, `data/2026/quebec/income-tax.json`, `data/2026/quebec/payroll.json`. La colonne « Données » de chaque tableau donne le chemin JSON des valeurs que la ligne utilise, dans le fichier que son préfixe nomme, comme les feuilles des personnes seules.

## Règles d'arrondi

Celles des cas d'une personne seule, que chaque adulte reprend (la feuille de [`gatineau-single-55000`](gatineau-single-55000.md), section « Règles d'arrondi ») : des montants en dollars et en cents, un produit de plus de deux décimales arrondi au cent, la moitié vers le haut, et l'impôt sur le revenu imposable par colonne. Chaque adulte se calcule sur sa propre déclaration ; le couple n'arrondit rien de plus, ses totaux sont des sommes.

## Hypothèses et points d'interprétation

- **Les hypothèses des cas d'une personne seule.** Chaque adulte se calcule sur sa propre déclaration, comme une personne seule de son côté et de son lieu de travail, et en reprend les hypothèses et les points d'interprétation (la feuille de [`gatineau-single-55000`](gatineau-single-55000.md), et pour l'adulte sans revenu d'emploi les mêmes règles, sur un revenu nul), sauf ce que le couple change ci-dessous.
- **Un seul montant pour époux ou conjoint de fait** (ligne 30300, annexe 5, capture `2026-11-25-cra-t1-annexe-5-2025`). « Seul l'un des époux ou conjoints de fait peut demander le montant indiqué à la ligne 30300 pour l'autre pour la même année » (annexe 5, page 2) : l'adulte 1, au revenu le plus élevé, le demande, et la ligne de l'adulte 2 est nulle. Les lignes 1 à 5 de l'annexe : le montant personnel de base de la ligne 30000 du demandeur (le maximum, son revenu net étant de 181 440,00 $ ou moins), moins le revenu net de son conjoint (ligne 23600), jamais négatif. Le maximum et le minimum du montant (`federal $.spouseAmount`) sont ceux du montant personnel de base de 2026 de `data/`. Ici, le revenu net de chacun (54 485,00 $) dépasse le montant personnel de base de l'autre (16 452,00 $) : le montant est nul pour l'un comme pour l'autre.
- **Montants transférés du conjoint, au fédéral** (ligne 32600, annexe 2, capture `2026-11-25-cra-t1-annexe-2-2025`) : ni l'un ni l'autre n'a de montant transférable (montant en raison de l'âge, pour revenu de pension, pour personnes handicapées, frais de scolarité), l'annexe donne 0 $. Le montant personnel de base inutilisé d'un conjoint ne se transfère pas au fédéral : c'est le montant pour conjoint qui en tient compte.
- **Pas de montant pour personne vivant seule** (annexe B, partie B) : les conjoints vivent ensemble toute l'année, la ligne 20 de l'annexe B est nulle pour chacun, et sa réduction selon le revenu familial (ligne 31) ne se calcule pas : le cas n'a pas la ligne `quebec.living-alone-reduction`.
- **Transfert des crédits entre conjoints** (TP-1, lignes 430 à 432 ; guide de 2025, ligne 431, pages 62 et 63, capture `2026-11-24-revenu-quebec-tp1-guide-2025`). Le Québec n'a pas de montant pour conjoint : la partie inutilisée des crédits non remboursables d'un conjoint, le montant négatif de sa ligne 430 (ligne 413, l'impôt de la ligne 401 moins les crédits de la ligne 406, sans plancher), se transfère à l'autre. Celui qui transfère « reporte le montant de la ligne 430 à la ligne 431 et inscrit « 0 » à la ligne 432 » ; celui qui reçoit « peut inscrire ce montant négatif à la ligne 431 ». La TP-1 imprime un signe moins devant la ligne 431, que la ligne 432 retranche de la ligne 430 : la feuille l'inscrit chez celui qui reçoit en positif, pour réduire son impôt (interprétation, que le calculateur du ministère des Finances confirme sur le couple entier, ci-dessous). Ici, la ligne 430 de chacun est positive : aucun transfert.
- **Assurance médicaments** (ligne 447) : hypothèse du foyer de la tâche 2.7, chaque adulte est couvert toute l'année par l'assurance médicaments de base du régime collectif de l'employeur de l'un des conjoints, sans annexe K ni cotisation (guide de 2025, ligne 447, page 67). Chacun a adhéré au régime de son employeur et inscrit 14 à la case 449 (« un régime d'assurance collective [...] auquel vous aviez adhéré »).
- **Totaux du couple.** Chaque adulte a ses propres totaux (`adult-1.total.*`, `adult-2.total.*`), dans le sens des cas d'une personne seule ; les lignes `total.*` sans préfixe sont leurs sommes, ce que le simulateur compare d'un côté à l'autre.

## Adulte 1 : cotisations

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `adult-1.qpp.contributory-earnings` | Gains soumis aux cotisations de base et aux premières cotisations supplémentaires au RRQ | Annexe 8 (Québec), partie 2, ligne 7 | le moins élevé de 55 000,00 $ et 74 600,00 $, moins 3 500,00 $ = 51 500,00 $ | `quebec-payroll $.qpp.maximumPensionableEarnings`, `quebec-payroll $.qpp.basicExemption` | 51 500,00 $ |
| `adult-1.qpp.second-contributory-earnings` | Gains soumis aux deuxièmes cotisations supplémentaires au RRQ | Annexe 8 (Québec), partie 2, ligne 4 | le moins élevé de 55 000,00 $ et 85 000,00 $, moins 74 600,00 $, jamais négatif = 0,00 $ | `quebec-payroll $.qpp.additionalMaximumPensionableEarnings`, `quebec-payroll $.qpp.maximumPensionableEarnings` | 0,00 $ |
| `adult-1.qpp.base` | Cotisation de base au RRQ | Annexe 8 (Québec), partie 2, ligne 11 | 51 500,00 $ × 0,053 = 2 729,50 $ | `quebec-payroll $.qpp.baseRate` | 2 729,50 $ |
| `adult-1.qpp.first-enhancement` | Première cotisation supplémentaire au RRQ | Annexe 8 (Québec), partie 2, ligne 12 | 51 500,00 $ × 0,01 = 515,00 $ | `quebec-payroll $.qpp.firstEnhancementRate` | 515,00 $ |
| `adult-1.qpp.second-enhancement` | Deuxième cotisation supplémentaire au RRQ | Annexe 8 (Québec), partie 2, ligne 22 | 0,00 $ × 0,04 = 0,00 $ | `quebec-payroll $.qpp.secondEnhancementRate` | 0,00 $ |
| `adult-1.ei.insurable-earnings` | Rémunération assurable | T1, 31200 (case 24 du T4) | le moins élevé de 55 000,00 $ et 68 900,00 $ = 55 000,00 $ | `payroll $.ei.maximumInsurableEarnings` | 55 000,00 $ |
| `adult-1.ei.premium` | Cotisation de l'employé à l'assurance-emploi, au taux du Québec | T1, 31200 (case 18 du T4) | 55 000,00 $ × 0,013 = 715,00 $ | `payroll $.ei.quebecEmployeeRate` | 715,00 $ |
| `adult-1.qpip.insurable-earnings` | Gains assurables du RQAP | T1, 31205 (case 56 du T4 ; case I du relevé 1) | le moins élevé de 55 000,00 $ et 103 000,00 $ = 55 000,00 $ | `quebec-payroll $.qpip.maximumInsurableEarnings` | 55 000,00 $ |
| `adult-1.qpip.premium` | Cotisation de l'employé au RQAP | T1, 31205 (case 55 du T4 ; TP-1, ligne 97, case H du relevé 1) | 55 000,00 $ × 0,0043 = 236,50 $ | `quebec-payroll $.qpip.employeeRate` | 236,50 $ |

## Adulte 1 : impôt fédéral

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `adult-1.federal.employment-income` | Revenus d'emploi | T1, 10100 | revenu d'emploi brut de l'adulte 1, case 14 du T4 : 55 000,00 $ | aucune : lignes précédentes | 55 000,00 $ |
| `adult-1.federal.qpp-enhanced-deduction` | Déduction pour les cotisations bonifiées au RRQ | Annexe 8 (Québec), partie 2b, ligne 47 (puis T1, 22215) | `adult-1.qpp.first-enhancement` 515,00 $ + `adult-1.qpp.second-enhancement` 0,00 $ = 515,00 $ (ligne 47 = ligne 42, qui reprend la ligne 18, donc la ligne 12, + ligne 46, qui reprend la ligne 22) | `quebec-payroll $.qpp.federalTaxTreatment.deductionRate`, `quebec-payroll $.qpp.federalTaxTreatment.secondEnhancementDeductedShare` | 515,00 $ |
| `adult-1.federal.net-income` | Revenu net | T1, 23600 | 55 000,00 $ − 515,00 $ = 54 485,00 $ (aucune autre déduction, ligne 23500 nulle) | aucune : lignes précédentes | 54 485,00 $ |
| `adult-1.federal.taxable-income` | Revenu imposable | T1, 26000 | ligne 23600, aucune déduction de l'étape 4 : 54 485,00 $ | aucune : lignes précédentes | 54 485,00 $ |
| `adult-1.federal.tax-on-taxable-income` | Impôt fédéral sur le revenu imposable | T1, étape 5, partie A, ligne 77 (puis 40400) | colonne 1 : 54 485,00 $ × 0,14 = 7 627,90 $ | `federal $.brackets[0].rate`, `federal $.brackets[0].upTo` | 7 627,90 $ |
| `adult-1.federal.basic-personal-amount` | Montant personnel de base | T1, 30000 | ligne 23600 (54 485,00 $) de 181 440,00 $ ou moins : maximum 16 452,00 $ | `federal $.basicPersonalAmount.maximum`, `federal $.basicPersonalAmount.minimum`, `federal $.basicPersonalAmount.reductionStartsAbove`, `federal $.basicPersonalAmount.reductionEndsAt` | 16 452,00 $ |
| `adult-1.federal.spouse-amount` | Montant pour époux ou conjoint de fait | Annexe 5, lignes 1 à 5 (puis T1, 30300) | lignes 1 à 5 : ligne 1, le montant de la ligne 30000 de l'adulte 1, 16 452,00 $ (sa ligne 23600, 54 485,00 $, de 181 440,00 $ ou moins) ; ligne 2 nulle (aucun montant canadien pour aidant naturel), ligne 3 égale ; ligne 4, le revenu net de l'adulte 2 (sa ligne 23600), 54 485,00 $ ; ligne 5 : 16 452,00 $ − 54 485,00 $, jamais négatif = 0,00 $ | `federal $.spouseAmount.maximum`, `federal $.spouseAmount.minimum`, `federal $.basicPersonalAmount.reductionStartsAbove`, `federal $.basicPersonalAmount.reductionEndsAt` | 0,00 $ |
| `adult-1.federal.qpp-base-amount` | Cotisations de base au RRQ pour les revenus d'emploi | Annexe 8 (Québec), partie 2b, ligne 35 (puis T1, 30800) | ligne 35 = ligne 33 = ligne 29, qui reprend la ligne 15, donc la ligne 11 (ligne 34 nulle) : `adult-1.qpp.base` = 2 729,50 $ | `quebec-payroll $.qpp.federalTaxTreatment.creditRate` | 2 729,50 $ |
| `adult-1.federal.ei-premium-amount` | Cotisations à l'assurance-emploi | T1, 31200 | case 18 du T4 : `adult-1.ei.premium` = 715,00 $ | aucune : lignes précédentes | 715,00 $ |
| `adult-1.federal.qpip-premium-amount` | Cotisations au régime provincial d'assurance parentale (RPAP) | T1, 31205 | case 55 du T4 : `adult-1.qpip.premium` = 236,50 $, en entier | `quebec-payroll $.qpip.federalTaxTreatment.creditShare` | 236,50 $ |
| `adult-1.federal.canada-employment-amount` | Montant canadien pour emploi | T1, 31260 | le moins élevé de 1 501,00 $ et de la ligne 10100 (55 000,00 $) = 1 501,00 $ | `federal $.canadaEmploymentAmount` | 1 501,00 $ |
| `adult-1.federal.spouse-transfer` | Montants transférés de l'époux ou conjoint de fait | Annexe 2, lignes 1 à 13 (puis T1, 32600) | lignes 1 à 5 nulles : l'adulte 2, de moins de 65 ans, sans revenu de pension, sans déficience ni frais de scolarité, n'a aucun des montants transférables (âge, aidant naturel pour enfants, revenu de pension, personnes handicapées, frais de scolarité) ; ligne 6 : 0,00 $ ; ligne 13 : ligne 6 moins ligne 12, jamais négatif = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-1.federal.credit-amounts` | Total des montants des crédits non remboursables | T1, 33500 | 16 452,00 $ + 0,00 $ + 2 729,50 $ + 715,00 $ + 236,50 $ + 1 501,00 $ + 0,00 $ = 21 634,00 $ (lignes 30000, 30300, 30800, 31200, 31205, 31260 et 32600) | aucune : lignes précédentes | 21 634,00 $ |
| `adult-1.federal.non-refundable-credits` | Crédits d'impôt non remboursables fédéraux | T1, 33800 (puis 35000) | 21 634,00 $ × 0,14 = 3 028,76 $ ; lignes 34900 et 34990 nulles | `federal $.nonRefundableCreditRate` | 3 028,76 $ |
| `adult-1.federal.basic-tax` | Impôt fédéral de base | T1, 42900 | 7 627,90 $ − 3 028,76 $ = 4 599,14 $ (lignes 40424 à 40427 nulles) | aucune : lignes précédentes | 4 599,14 $ |
| `adult-1.federal.net-tax` | Impôt fédéral net | T1, 42000 | aucun crédit des lignes 40500 à 41800 : 4 599,14 $ | aucune : lignes précédentes | 4 599,14 $ |
| `adult-1.federal.quebec-abatement` | Abattement du Québec remboursable | T1, 44000 | ligne 42900 4 599,14 $ × 0,165 = 758,8581, arrondi à 758,86 $ | `federal $.quebecAbatementRate` | 758,86 $ |

## Adulte 1 : impôt du Québec

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `adult-1.quebec.employment-income` | Revenus d'emploi | TP-1, 101 (case A du relevé 1) | revenu d'emploi brut de l'adulte 1, case A du relevé 1 : 55 000,00 $ | aucune : lignes précédentes | 55 000,00 $ |
| `adult-1.quebec.worker-deduction` | Déduction pour travailleur | Grille de calcul 201, lignes 1 à 9 (puis TP-1, 201) | ligne 1 : ligne 101, 55 000,00 $ (lignes 2 à 5 et 7 nulles) ; 55 000,00 $ × 0,06 = 3 300,00 $, maximum 1 450,00 $ : 1 450,00 $ | `quebec $.workerDeduction.rate`, `quebec $.workerDeduction.maximum` | 1 450,00 $ |
| `adult-1.quebec.qpp-deduction` | Déduction pour cotisation au RRQ | Annexe U, partie B, ligne 23 (puis TP-1, 248) | ligne 16 : le moins élevé de la ligne 11 (3 244,50 $ × 0,158730 = 514,999485, arrondi à 515,00 $) et de la ligne 15 (51 500,00 $ × 1 % = 515,00 $) = 515,00 $ ; ligne 22 : le moins élevé de la ligne 17.5 (0,00 $, ligne 17.3 nulle) et de la ligne 21 (0,00 $ × 4 % = 0,00 $) = 0,00 $ ; ligne 23 : 515,00 $ + 0,00 $ = 515,00 $ | `quebec-payroll $.qpp.quebecTaxTreatment.deductionRate`, `quebec-payroll $.qpp.quebecTaxTreatment.secondEnhancementDeductedShare` | 515,00 $ |
| `adult-1.quebec.net-income` | Revenu net | TP-1, 275 (lignes 254 et 256) | ligne 254 : 1 450,00 $ + 515,00 $ = 1 965,00 $ ; ligne 256 : 55 000,00 $ − 1 965,00 $ = 53 035,00 $ (ligne 260 nulle) | aucune : lignes précédentes | 53 035,00 $ |
| `adult-1.quebec.taxable-income` | Revenu imposable | TP-1, 299 | ligne 275, lignes 276 à 278 et 287 à 297 nulles : 53 035,00 $ | aucune : lignes précédentes | 53 035,00 $ |
| `adult-1.quebec.tax-on-taxable-income` | Impôt sur le revenu imposable | Grille de calcul 401, ligne 8 (puis TP-1, 401) | colonne A : 53 035,00 $ × 0,14 = 7 424,90 $ | `quebec $.brackets[0].rate`, `quebec $.brackets[0].upTo` | 7 424,90 $ |
| `adult-1.quebec.basic-personal-amount` | Montant personnel de base | TP-1, 350 (puis 359) | montant de 2026 : 18 952,00 $ (ligne 358 nulle) | `quebec $.basicPersonalAmount` | 18 952,00 $ |
| `adult-1.quebec.living-alone-amount` | Montant pour personne vivant seule | Annexe B, partie B, ligne 20 (puis 32, 34 et TP-1, 361) | ligne 20 nulle : l'adulte 1 vit toute l'année avec son conjoint, il ne vivait pas seul ; lignes 21 à 32 nulles, ligne 361 : 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-1.quebec.credit-amounts` | Total des montants des crédits non remboursables | TP-1, 377 | 18 952,00 $ + 0,00 $ = 18 952,00 $ (lignes 367 et 376 nulles) | aucune : lignes précédentes | 18 952,00 $ |
| `adult-1.quebec.non-refundable-credits` | Crédits d'impôt non remboursables | TP-1, 377.1 (puis 399) | 18 952,00 $ × 0,14 = 2 653,28 $ ; lignes 378 à 398.1 nulles | `quebec $.nonRefundableCreditRate` | 2 653,28 $ |
| `adult-1.quebec.tax-before-transfer` | Impôt avant le transfert entre conjoints | TP-1, 430 (lignes 413 et 425) | ligne 413 : ligne 401 7 424,90 $ − ligne 406 2 653,28 $ = 4 771,62 $ ; lignes 414 à 425 nulles, donc ligne 430 égale | aucune : lignes précédentes | 4 771,62 $ |
| `adult-1.quebec.spouse-transfer` | Crédits transférés d'un conjoint à l'autre | TP-1, 431 | ni l'un ni l'autre des conjoints n'a de montant négatif à la ligne 430 : aucun transfert, 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-1.quebec.tax-after-credits` | Impôt après les crédits non remboursables et le transfert entre conjoints | TP-1, 432 (ligne 430 moins ligne 431) | ligne 432 : 4 771,62 $ − 0,00 $ = 4 771,62 $ | aucune : lignes précédentes | 4 771,62 $ |
| `adult-1.quebec.health-services-fund` | Cotisation au Fonds des services de santé | TP-1, 446 | aucun revenu autre que d'emploi : 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-1.quebec.drug-insurance-premium` | Cotisation au régime d'assurance médicaments du Québec | TP-1, 447 (case 449) | régime collectif de l'employeur toute l'année, numéro 14 à la case 449 : 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-1.quebec.tax` | Impôt et cotisations du Québec | TP-1, 450 | 4 771,62 $ + 0,00 $ + 0,00 $ = 4 771,62 $ (lignes 438 à 445 nulles) | aucune : lignes précédentes | 4 771,62 $ |

## Adulte 1 : total

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `adult-1.total.contributions` | Cotisations retenues (RRQ, AE et RQAP) | aucun : somme propre au simulateur | 2 729,50 $ + 515,00 $ + 0,00 $ + 715,00 $ + 236,50 $ = 4 196,00 $ | aucune : lignes précédentes | 4 196,00 $ |
| `adult-1.total.income-tax` | Impôt fédéral net après l'abattement et impôt du Québec | aucun : T1, 43500 moins 44000, plus TP-1, 450 | ligne 42000 4 599,14 $ (ligne 43500, lignes 42100 à 42800 nulles) − ligne 44000 758,86 $ + TP-1, ligne 450 4 771,62 $ = 8 611,90 $ | aucune : lignes précédentes | 8 611,90 $ |
| `adult-1.total.taxes-and-contributions` | Impôts et cotisations | aucun : somme propre au simulateur | 8 611,90 $ + 4 196,00 $ = 12 807,90 $ | aucune : lignes précédentes | 12 807,90 $ |

## Adulte 2 : cotisations

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `adult-2.qpp.contributory-earnings` | Gains soumis aux cotisations de base et aux premières cotisations supplémentaires au RRQ | Annexe 8 (Québec), partie 2, ligne 7 | le moins élevé de 55 000,00 $ et 74 600,00 $, moins 3 500,00 $ = 51 500,00 $ | `quebec-payroll $.qpp.maximumPensionableEarnings`, `quebec-payroll $.qpp.basicExemption` | 51 500,00 $ |
| `adult-2.qpp.second-contributory-earnings` | Gains soumis aux deuxièmes cotisations supplémentaires au RRQ | Annexe 8 (Québec), partie 2, ligne 4 | le moins élevé de 55 000,00 $ et 85 000,00 $, moins 74 600,00 $, jamais négatif = 0,00 $ | `quebec-payroll $.qpp.additionalMaximumPensionableEarnings`, `quebec-payroll $.qpp.maximumPensionableEarnings` | 0,00 $ |
| `adult-2.qpp.base` | Cotisation de base au RRQ | Annexe 8 (Québec), partie 2, ligne 11 | 51 500,00 $ × 0,053 = 2 729,50 $ | `quebec-payroll $.qpp.baseRate` | 2 729,50 $ |
| `adult-2.qpp.first-enhancement` | Première cotisation supplémentaire au RRQ | Annexe 8 (Québec), partie 2, ligne 12 | 51 500,00 $ × 0,01 = 515,00 $ | `quebec-payroll $.qpp.firstEnhancementRate` | 515,00 $ |
| `adult-2.qpp.second-enhancement` | Deuxième cotisation supplémentaire au RRQ | Annexe 8 (Québec), partie 2, ligne 22 | 0,00 $ × 0,04 = 0,00 $ | `quebec-payroll $.qpp.secondEnhancementRate` | 0,00 $ |
| `adult-2.ei.insurable-earnings` | Rémunération assurable | T1, 31200 (case 24 du T4) | le moins élevé de 55 000,00 $ et 68 900,00 $ = 55 000,00 $ | `payroll $.ei.maximumInsurableEarnings` | 55 000,00 $ |
| `adult-2.ei.premium` | Cotisation de l'employé à l'assurance-emploi, au taux du Québec | T1, 31200 (case 18 du T4) | 55 000,00 $ × 0,013 = 715,00 $ | `payroll $.ei.quebecEmployeeRate` | 715,00 $ |
| `adult-2.qpip.insurable-earnings` | Gains assurables du RQAP | T1, 31205 (case 56 du T4 ; case I du relevé 1) | le moins élevé de 55 000,00 $ et 103 000,00 $ = 55 000,00 $ | `quebec-payroll $.qpip.maximumInsurableEarnings` | 55 000,00 $ |
| `adult-2.qpip.premium` | Cotisation de l'employé au RQAP | T1, 31205 (case 55 du T4 ; TP-1, ligne 97, case H du relevé 1) | 55 000,00 $ × 0,0043 = 236,50 $ | `quebec-payroll $.qpip.employeeRate` | 236,50 $ |

## Adulte 2 : impôt fédéral

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `adult-2.federal.employment-income` | Revenus d'emploi | T1, 10100 | revenu d'emploi brut de l'adulte 2, case 14 du T4 : 55 000,00 $ | aucune : lignes précédentes | 55 000,00 $ |
| `adult-2.federal.qpp-enhanced-deduction` | Déduction pour les cotisations bonifiées au RRQ | Annexe 8 (Québec), partie 2b, ligne 47 (puis T1, 22215) | `adult-2.qpp.first-enhancement` 515,00 $ + `adult-2.qpp.second-enhancement` 0,00 $ = 515,00 $ (ligne 47 = ligne 42, qui reprend la ligne 18, donc la ligne 12, + ligne 46, qui reprend la ligne 22) | `quebec-payroll $.qpp.federalTaxTreatment.deductionRate`, `quebec-payroll $.qpp.federalTaxTreatment.secondEnhancementDeductedShare` | 515,00 $ |
| `adult-2.federal.net-income` | Revenu net | T1, 23600 | 55 000,00 $ − 515,00 $ = 54 485,00 $ (aucune autre déduction, ligne 23500 nulle) | aucune : lignes précédentes | 54 485,00 $ |
| `adult-2.federal.taxable-income` | Revenu imposable | T1, 26000 | ligne 23600, aucune déduction de l'étape 4 : 54 485,00 $ | aucune : lignes précédentes | 54 485,00 $ |
| `adult-2.federal.tax-on-taxable-income` | Impôt fédéral sur le revenu imposable | T1, étape 5, partie A, ligne 77 (puis 40400) | colonne 1 : 54 485,00 $ × 0,14 = 7 627,90 $ | `federal $.brackets[0].rate`, `federal $.brackets[0].upTo` | 7 627,90 $ |
| `adult-2.federal.basic-personal-amount` | Montant personnel de base | T1, 30000 | ligne 23600 (54 485,00 $) de 181 440,00 $ ou moins : maximum 16 452,00 $ | `federal $.basicPersonalAmount.maximum`, `federal $.basicPersonalAmount.minimum`, `federal $.basicPersonalAmount.reductionStartsAbove`, `federal $.basicPersonalAmount.reductionEndsAt` | 16 452,00 $ |
| `adult-2.federal.spouse-amount` | Montant pour époux ou conjoint de fait | Annexe 5, lignes 1 à 5 (puis T1, 30300) | demandé par l'adulte 1 seulement (« Seul l'un des époux ou conjoints de fait peut demander le montant indiqué à la ligne 30300 pour l'autre ») : 0,00 $ ; ses lignes 1 à 5 donneraient aussi 16 452,00 $ − 54 485,00 $, jamais négatif = 0,00 $ | `federal $.spouseAmount.maximum`, `federal $.spouseAmount.minimum`, `federal $.basicPersonalAmount.reductionStartsAbove`, `federal $.basicPersonalAmount.reductionEndsAt` | 0,00 $ |
| `adult-2.federal.qpp-base-amount` | Cotisations de base au RRQ pour les revenus d'emploi | Annexe 8 (Québec), partie 2b, ligne 35 (puis T1, 30800) | ligne 35 = ligne 33 = ligne 29, qui reprend la ligne 15, donc la ligne 11 (ligne 34 nulle) : `adult-2.qpp.base` = 2 729,50 $ | `quebec-payroll $.qpp.federalTaxTreatment.creditRate` | 2 729,50 $ |
| `adult-2.federal.ei-premium-amount` | Cotisations à l'assurance-emploi | T1, 31200 | case 18 du T4 : `adult-2.ei.premium` = 715,00 $ | aucune : lignes précédentes | 715,00 $ |
| `adult-2.federal.qpip-premium-amount` | Cotisations au régime provincial d'assurance parentale (RPAP) | T1, 31205 | case 55 du T4 : `adult-2.qpip.premium` = 236,50 $, en entier | `quebec-payroll $.qpip.federalTaxTreatment.creditShare` | 236,50 $ |
| `adult-2.federal.canada-employment-amount` | Montant canadien pour emploi | T1, 31260 | le moins élevé de 1 501,00 $ et de la ligne 10100 (55 000,00 $) = 1 501,00 $ | `federal $.canadaEmploymentAmount` | 1 501,00 $ |
| `adult-2.federal.spouse-transfer` | Montants transférés de l'époux ou conjoint de fait | Annexe 2, lignes 1 à 13 (puis T1, 32600) | lignes 1 à 5 nulles : l'adulte 1, de moins de 65 ans, sans revenu de pension, sans déficience ni frais de scolarité, n'a aucun des montants transférables (âge, aidant naturel pour enfants, revenu de pension, personnes handicapées, frais de scolarité) ; ligne 6 : 0,00 $ ; ligne 13 : ligne 6 moins ligne 12, jamais négatif = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-2.federal.credit-amounts` | Total des montants des crédits non remboursables | T1, 33500 | 16 452,00 $ + 0,00 $ + 2 729,50 $ + 715,00 $ + 236,50 $ + 1 501,00 $ + 0,00 $ = 21 634,00 $ (lignes 30000, 30300, 30800, 31200, 31205, 31260 et 32600) | aucune : lignes précédentes | 21 634,00 $ |
| `adult-2.federal.non-refundable-credits` | Crédits d'impôt non remboursables fédéraux | T1, 33800 (puis 35000) | 21 634,00 $ × 0,14 = 3 028,76 $ ; lignes 34900 et 34990 nulles | `federal $.nonRefundableCreditRate` | 3 028,76 $ |
| `adult-2.federal.basic-tax` | Impôt fédéral de base | T1, 42900 | 7 627,90 $ − 3 028,76 $ = 4 599,14 $ (lignes 40424 à 40427 nulles) | aucune : lignes précédentes | 4 599,14 $ |
| `adult-2.federal.net-tax` | Impôt fédéral net | T1, 42000 | aucun crédit des lignes 40500 à 41800 : 4 599,14 $ | aucune : lignes précédentes | 4 599,14 $ |
| `adult-2.federal.quebec-abatement` | Abattement du Québec remboursable | T1, 44000 | ligne 42900 4 599,14 $ × 0,165 = 758,8581, arrondi à 758,86 $ | `federal $.quebecAbatementRate` | 758,86 $ |

## Adulte 2 : impôt du Québec

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `adult-2.quebec.employment-income` | Revenus d'emploi | TP-1, 101 (case A du relevé 1) | revenu d'emploi brut de l'adulte 2, case A du relevé 1 : 55 000,00 $ | aucune : lignes précédentes | 55 000,00 $ |
| `adult-2.quebec.worker-deduction` | Déduction pour travailleur | Grille de calcul 201, lignes 1 à 9 (puis TP-1, 201) | ligne 1 : ligne 101, 55 000,00 $ (lignes 2 à 5 et 7 nulles) ; 55 000,00 $ × 0,06 = 3 300,00 $, maximum 1 450,00 $ : 1 450,00 $ | `quebec $.workerDeduction.rate`, `quebec $.workerDeduction.maximum` | 1 450,00 $ |
| `adult-2.quebec.qpp-deduction` | Déduction pour cotisation au RRQ | Annexe U, partie B, ligne 23 (puis TP-1, 248) | ligne 16 : le moins élevé de la ligne 11 (3 244,50 $ × 0,158730 = 514,999485, arrondi à 515,00 $) et de la ligne 15 (51 500,00 $ × 1 % = 515,00 $) = 515,00 $ ; ligne 22 : le moins élevé de la ligne 17.5 (0,00 $, ligne 17.3 nulle) et de la ligne 21 (0,00 $ × 4 % = 0,00 $) = 0,00 $ ; ligne 23 : 515,00 $ + 0,00 $ = 515,00 $ | `quebec-payroll $.qpp.quebecTaxTreatment.deductionRate`, `quebec-payroll $.qpp.quebecTaxTreatment.secondEnhancementDeductedShare` | 515,00 $ |
| `adult-2.quebec.net-income` | Revenu net | TP-1, 275 (lignes 254 et 256) | ligne 254 : 1 450,00 $ + 515,00 $ = 1 965,00 $ ; ligne 256 : 55 000,00 $ − 1 965,00 $ = 53 035,00 $ (ligne 260 nulle) | aucune : lignes précédentes | 53 035,00 $ |
| `adult-2.quebec.taxable-income` | Revenu imposable | TP-1, 299 | ligne 275, lignes 276 à 278 et 287 à 297 nulles : 53 035,00 $ | aucune : lignes précédentes | 53 035,00 $ |
| `adult-2.quebec.tax-on-taxable-income` | Impôt sur le revenu imposable | Grille de calcul 401, ligne 8 (puis TP-1, 401) | colonne A : 53 035,00 $ × 0,14 = 7 424,90 $ | `quebec $.brackets[0].rate`, `quebec $.brackets[0].upTo` | 7 424,90 $ |
| `adult-2.quebec.basic-personal-amount` | Montant personnel de base | TP-1, 350 (puis 359) | montant de 2026 : 18 952,00 $ (ligne 358 nulle) | `quebec $.basicPersonalAmount` | 18 952,00 $ |
| `adult-2.quebec.living-alone-amount` | Montant pour personne vivant seule | Annexe B, partie B, ligne 20 (puis 32, 34 et TP-1, 361) | ligne 20 nulle : l'adulte 2 vit toute l'année avec son conjoint, il ne vivait pas seul ; lignes 21 à 32 nulles, ligne 361 : 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-2.quebec.credit-amounts` | Total des montants des crédits non remboursables | TP-1, 377 | 18 952,00 $ + 0,00 $ = 18 952,00 $ (lignes 367 et 376 nulles) | aucune : lignes précédentes | 18 952,00 $ |
| `adult-2.quebec.non-refundable-credits` | Crédits d'impôt non remboursables | TP-1, 377.1 (puis 399) | 18 952,00 $ × 0,14 = 2 653,28 $ ; lignes 378 à 398.1 nulles | `quebec $.nonRefundableCreditRate` | 2 653,28 $ |
| `adult-2.quebec.tax-before-transfer` | Impôt avant le transfert entre conjoints | TP-1, 430 (lignes 413 et 425) | ligne 413 : ligne 401 7 424,90 $ − ligne 406 2 653,28 $ = 4 771,62 $ ; lignes 414 à 425 nulles, donc ligne 430 égale | aucune : lignes précédentes | 4 771,62 $ |
| `adult-2.quebec.spouse-transfer` | Crédits transférés d'un conjoint à l'autre | TP-1, 431 | ni l'un ni l'autre des conjoints n'a de montant négatif à la ligne 430 : aucun transfert, 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-2.quebec.tax-after-credits` | Impôt après les crédits non remboursables et le transfert entre conjoints | TP-1, 432 (ligne 430 moins ligne 431) | ligne 432 : 4 771,62 $ − 0,00 $ = 4 771,62 $ | aucune : lignes précédentes | 4 771,62 $ |
| `adult-2.quebec.health-services-fund` | Cotisation au Fonds des services de santé | TP-1, 446 | aucun revenu autre que d'emploi : 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-2.quebec.drug-insurance-premium` | Cotisation au régime d'assurance médicaments du Québec | TP-1, 447 (case 449) | régime collectif de l'employeur toute l'année, numéro 14 à la case 449 : 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-2.quebec.tax` | Impôt et cotisations du Québec | TP-1, 450 | 4 771,62 $ + 0,00 $ + 0,00 $ = 4 771,62 $ (lignes 438 à 445 nulles) | aucune : lignes précédentes | 4 771,62 $ |

## Adulte 2 : total

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `adult-2.total.contributions` | Cotisations retenues (RRQ, AE et RQAP) | aucun : somme propre au simulateur | 2 729,50 $ + 515,00 $ + 0,00 $ + 715,00 $ + 236,50 $ = 4 196,00 $ | aucune : lignes précédentes | 4 196,00 $ |
| `adult-2.total.income-tax` | Impôt fédéral net après l'abattement et impôt du Québec | aucun : T1, 43500 moins 44000, plus TP-1, 450 | ligne 42000 4 599,14 $ (ligne 43500, lignes 42100 à 42800 nulles) − ligne 44000 758,86 $ + TP-1, ligne 450 4 771,62 $ = 8 611,90 $ | aucune : lignes précédentes | 8 611,90 $ |
| `adult-2.total.taxes-and-contributions` | Impôts et cotisations | aucun : somme propre au simulateur | 8 611,90 $ + 4 196,00 $ = 12 807,90 $ | aucune : lignes précédentes | 12 807,90 $ |

## Total du couple

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `total.contributions` | Cotisations du couple | aucun : somme propre au simulateur | `adult-1.total.contributions` 4 196,00 $ + `adult-2.total.contributions` 4 196,00 $ = 8 392,00 $ | aucune : lignes précédentes | 8 392,00 $ |
| `total.income-tax` | Impôts sur le revenu du couple | aucun : somme propre au simulateur | `adult-1.total.income-tax` 8 611,90 $ + `adult-2.total.income-tax` 8 611,90 $ = 17 223,80 $ | aucune : lignes précédentes | 17 223,80 $ |
| `total.taxes-and-contributions` | Impôts et cotisations du couple | aucun : somme propre au simulateur | `adult-1.total.taxes-and-contributions` 12 807,90 $ + `adult-2.total.taxes-and-contributions` 12 807,90 $ = 25 615,80 $ | aucune : lignes précédentes | 25 615,80 $ |

## Impôts et cotisations

Total « impôts et cotisations » du couple : **25 615,80 $**, soit les impôts sur le revenu des deux adultes (17 223,80 $) et leurs cotisations (8 392,00 $) ; l'adulte 1 en paie 12 807,90 $, l'adulte 2 12 807,90 $.

## Relevés d'oracle

Chaque relevé compare les montants d'un oracle aux lignes du cas (tâche 1.11, `data/reference-cases/README.md`) : le montant de l'oracle sans son signe, le montant attendu (les lignes du cas qu'il couvre) et l'écart, oracle moins feuille. Un écart d'au plus un dollar est l'arrondi de l'oracle ou des paies ; chaque écart de plus d'un dollar a son explication sous le tableau. Le CDRP calcule un adulte à la fois (un relevé par adulte qui a un revenu d'emploi), le calculateur du ministère des Finances le couple entier.

### Calculateur en direct de retenues sur la paie de l'ARC, adulte 1

Calculateur en direct de retenues sur la paie de l'ARC (`cra-cdrp`, autorité A, version du 2026-10-28 affichée sur ses pages), capture `2026-11-25-cra-cdrp-gatineau-couple-55000-55000-adult-1`, prise par le parcours `cra-pdoc` de `tools/capture` avec `--adult 1` : le CDRP calcule la paie d'un seul employé, l'adulte 1, payé en dix paies de 5 500,00 $ (55 000,00 $ ÷ 10) datées du 15 mars au 15 décembre 2026, province d'emploi le Québec (son lieu de travail), avec le code de demande 1 et les cumuls annuels des paies précédentes. Le code de demande 1 est le montant personnel de base seul : la retenue ne tient compte ni du montant pour conjoint ni de ce que l'autre adulte gagne, et ses montants sont ceux du relevé de `gatineau-single-55000`, le même salarié.

| Montant de l'oracle | Lignes du cas | Oracle | Feuille | Écart |
|---|---|---|---|---|
| Retenue d'impôt fédéral, somme des 10 paies | `adult-1.federal.net-tax` − `adult-1.federal.quebec-abatement` | 3 840,30 $ | 3 840,28 $ | +0,02 $ |
| Cotisations au RPC (au RRQ au Québec), « Total pour ce dossier » de la paie 10 | `adult-1.qpp.base` + `adult-1.qpp.first-enhancement` | 3 244,50 $ | 3 244,50 $ | 0,00 $ |
| Cotisations au RPC2 (au RRQ2 au Québec), « Total pour ce dossier » de la paie 10 | `adult-1.qpp.second-enhancement` | 0,00 $ | 0,00 $ | 0,00 $ |
| Retenues des cotisations supplémentaires du RPC (du RRQ au Québec), somme des 10 paies | `adult-1.qpp.first-enhancement` + `adult-1.qpp.second-enhancement` | 515,00 $ | 515,00 $ | 0,00 $ |
| Gains assurables, « Total pour ce dossier » de la paie 10 | `adult-1.ei.insurable-earnings` | 55 000,00 $ | 55 000,00 $ | 0,00 $ |
| Cotisations à l'AE retenues, « Total pour ce dossier » de la paie 10 | `adult-1.ei.premium` | 715,00 $ | 715,00 $ | 0,00 $ |

Aucun écart de plus d'un dollar.

### Calculateur en direct de retenues sur la paie de l'ARC, adulte 2

Calculateur en direct de retenues sur la paie de l'ARC (`cra-cdrp`, autorité A, version du 2026-10-28 affichée sur ses pages), capture `2026-11-25-cra-cdrp-gatineau-couple-55000-55000-adult-2`, prise par le parcours `cra-pdoc` de `tools/capture` avec `--adult 2` : le CDRP calcule la paie d'un seul employé, l'adulte 2, payé en dix paies de 5 500,00 $ (55 000,00 $ ÷ 10) datées du 15 mars au 15 décembre 2026, province d'emploi le Québec (son lieu de travail), avec le code de demande 1 et les cumuls annuels des paies précédentes. Le code de demande 1 est le montant personnel de base seul : la retenue ne tient compte ni du montant pour conjoint ni de ce que l'autre adulte gagne, et ses montants sont ceux du relevé de `gatineau-single-55000`, le même salarié.

| Montant de l'oracle | Lignes du cas | Oracle | Feuille | Écart |
|---|---|---|---|---|
| Retenue d'impôt fédéral, somme des 10 paies | `adult-2.federal.net-tax` − `adult-2.federal.quebec-abatement` | 3 840,30 $ | 3 840,28 $ | +0,02 $ |
| Cotisations au RPC (au RRQ au Québec), « Total pour ce dossier » de la paie 10 | `adult-2.qpp.base` + `adult-2.qpp.first-enhancement` | 3 244,50 $ | 3 244,50 $ | 0,00 $ |
| Cotisations au RPC2 (au RRQ2 au Québec), « Total pour ce dossier » de la paie 10 | `adult-2.qpp.second-enhancement` | 0,00 $ | 0,00 $ | 0,00 $ |
| Retenues des cotisations supplémentaires du RPC (du RRQ au Québec), somme des 10 paies | `adult-2.qpp.first-enhancement` + `adult-2.qpp.second-enhancement` | 515,00 $ | 515,00 $ | 0,00 $ |
| Gains assurables, « Total pour ce dossier » de la paie 10 | `adult-2.ei.insurable-earnings` | 55 000,00 $ | 55 000,00 $ | 0,00 $ |
| Cotisations à l'AE retenues, « Total pour ce dossier » de la paie 10 | `adult-2.ei.premium` | 715,00 $ | 715,00 $ | 0,00 $ |

Aucun écart de plus d'un dollar.

### Calculateur du revenu disponible du ministère des Finances du Québec

Calcul de votre revenu disponible 2025 et 2026 du ministère des Finances du Québec (`finances-quebec-calculateur-revenu-disponible`, autorité A, mis à jour le 18 juin 2026), colonne 2026, capture `2026-11-25-finances-quebec-revenu-disponible-gatineau-couple-55000-55000`, prise par le parcours `finances-quebec-revenu-disponible` de `tools/capture` : « Couple », revenus de 55 000,00 $ (adulte 1) et de 55 000,00 $ (adulte 2), chacun de 40 ans, aucun enfant. Le calculateur calcule le couple entier : chaque montant est celui du foyer, comparé à la somme des lignes des deux adultes. Il arrondit au dollar, affiche les impôts et les cotisations en négatif, ne demande pas le lieu de travail et suppose le régime public d'assurance médicaments. Ses transferts (crédit pour la solidarité, versement pour l'épicerie, allocation fédérale pour l'épicerie, prime au travail) sont hors des cas et ne se comparent pas.

| Montant de l'oracle | Lignes du cas | Oracle | Feuille | Écart |
|---|---|---|---|---|
| Régime fiscal du Québec : Impôt sur le revenu des particuliers, 2026 | `adult-1.quebec.tax-after-credits` + `adult-2.quebec.tax-after-credits` | 9 543,00 $ | 9 543,24 $ | −0,24 $ |
| Fonds des services de santé, 2026 | `adult-1.quebec.health-services-fund` + `adult-2.quebec.health-services-fund` | 0,00 $ | 0,00 $ | 0,00 $ |
| Régime d’assurance médicaments du Québec, 2026 (1) | `adult-1.quebec.drug-insurance-premium` + `adult-2.quebec.drug-insurance-premium` | 1 532,00 $ | 0,00 $ | +1 532,00 $ |
| Régime fiscal fédéral : Impôt sur le revenu des particuliers, 2026 | `adult-1.federal.net-tax` + `adult-2.federal.net-tax` − `adult-1.federal.quebec-abatement` − `adult-2.federal.quebec-abatement` | 7 681,00 $ | 7 680,56 $ | +0,44 $ |
| Impôt sur le revenu des particuliers, du Québec et fédéral, 2026 | `total.income-tax` | 17 224,00 $ | 17 223,80 $ | +0,20 $ |
| Régime de rentes du Québec (RRQ), 2026 | `adult-1.qpp.base` + `adult-1.qpp.first-enhancement` + `adult-1.qpp.second-enhancement` + `adult-2.qpp.base` + `adult-2.qpp.first-enhancement` + `adult-2.qpp.second-enhancement` | 6 489,00 $ | 6 489,00 $ | 0,00 $ |
| Assurance-emploi, 2026 | `adult-1.ei.premium` + `adult-2.ei.premium` | 1 430,00 $ | 1 430,00 $ | 0,00 $ |
| Régime québécois d’assurance parentale (RQAP), 2026 | `adult-1.qpip.premium` + `adult-2.qpip.premium` | 473,00 $ | 473,00 $ | 0,00 $ |
| Régime de rentes du Québec, assurance-emploi et RQAP, 2026 | `total.contributions` | 8 392,00 $ | 8 392,00 $ | 0,00 $ |

(1) Le calculateur compte la prime du régime public d'assurance médicaments des deux adultes (1 532,00 $ pour le couple), alors que le cas suppose l'assurance médicaments de base d'un régime collectif toute l'année, chaque adulte par le régime collectif auquel il a adhéré par son employeur (numéro 14 à la case 449 de la TP-1), hypothèse de la tâche 2.7 qui reprend la décision du mainteneur du 2026-11-24 (tâche 1.10) : une hypothèse différente, la ligne 447 de la TP-1 nulle pour chacun dans la feuille. Le calculateur n'a pas d'option pour un régime collectif.
