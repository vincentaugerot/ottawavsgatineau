# Cas de référence 2026 : famille à Gatineau, 125 000 $ et 0 $, deux enfants de 10 et 14 ans

Feuille de calcul du cas `gatineau-family-school-age-125000-0`, écrite à la main avant le code (`docs/architecture.md`, D5). Ses valeurs attendues sont dans [`data/reference-cases/2026/gatineau-family-school-age-125000-0.json`](../../../data/reference-cases/2026/gatineau-family-school-age-125000-0.json), statut `captured` (relevées par un agent, à contre-vérifier par le mainteneur). Le format des cas, les enfants et leur garde, les lignes d'un couple et les identifiants de ligne sont dans [`data/reference-cases/README.md`](../../../data/reference-cases/README.md). Tâche 2.13 de `docs/product/roadmap.md`.

## Foyer

Couple de Gatineau, mariés ou conjoints de fait qui vivent ensemble toute l'année (ni l'un ni l'autre ne vit seul), deux adultes de moins de 65 ans, locataires ; adulte 1 : un revenu d'emploi de 125 000,00 $ d'un employeur du Québec, lieu de travail à Gatineau toute l'année ; adulte 2 : aucun revenu d'emploi ni aucun autre revenu, sans employeur ni lieu de travail ; l'adulte 1 et les enfants couverts toute l'année par l'assurance médicaments de base du régime collectif auquel il a adhéré par son employeur, l'adulte 2 par ce même régime, auquel son conjoint a adhéré ; deux enfants de 10 et 14 ans au 31 décembre, sans revenu ni frais de garde ; aucune autre déduction ni aucun autre crédit.

## Formulaires et données

Les formulaires de 2026 ne sont pas encore publiés : chaque ligne suit le formulaire de 2025, le plus récent, avec les valeurs de 2026 de `data/`, comme les cas sans enfant. Les numéros de ligne à cinq chiffres sont ceux de la T1 ; une ligne sans ce numéro est celle de la numérotation interne du formulaire.

| Formulaire | Source (`data/sources.json`) | Capture |
|---|---|---|
| Déclaration de revenus et de prestations T1 2025 (5005-R), pour les résidents du Québec | `cra-t1-quebec-2025` | `2026-11-24-cra-t1-quebec-2025` |
| Annexe 8, Cotisations au Régime de rentes du Québec, T1-2025 (5005-S8) | `cra-t1-annexe-8-quebec-2025` | `2026-11-24-cra-t1-annexe-8-quebec-2025` |
| Feuille de travail fédérale 2025 (5000-D1) | `cra-t1-feuille-travail-federale-2025` | `2026-11-24-cra-t1-feuille-travail-federale-2025` |
| Déclaration de revenus 2025 (TP-1.D) | `revenu-quebec-tp1-2025` | `2026-11-24-revenu-quebec-tp1-2025` |
| Annexe B, Allègements fiscaux, 2025 (TP-1.D.B) | `revenu-quebec-tp1-annexe-b-2025` | `2026-11-24-revenu-quebec-tp1-annexe-b-2025` |
| Annexe U, Cotisation et déduction relatives au Régime de rentes du Québec (RRQ), 2025 (TP-1.D.U) | `revenu-quebec-tp1-annexe-u-2025` | `2026-11-24-revenu-quebec-tp1-annexe-u-2025` |
| Grilles de calcul 2025 (TP-1.D.GR) | `revenu-quebec-tp1-grilles-2025` | `2026-11-24-revenu-quebec-tp1-grilles-2025` |
| Guide de la déclaration de revenus 2025 (TP-1.G) | `revenu-quebec-tp1-guide-2025` | `2026-11-24-revenu-quebec-tp1-guide-2025` |
| Annexe 5, Montants pour époux ou conjoint de fait et les personnes à charge, T1-2025 (5000-S5) | `cra-t1-annexe-5-2025` | `2026-11-25-cra-t1-annexe-5-2025` |
| Annexe 2, Montants fédéraux transférés de votre époux ou conjoint de fait, T1-2025 (5000-S2) | `cra-t1-annexe-2-2025` | `2026-11-25-cra-t1-annexe-2-2025` |
| Annexe D, Crédit d’impôt pour solidarité, 2025 (TP-1.D.D) | `revenu-quebec-tp1-annexe-d-2025` | `2026-11-25-revenu-quebec-tp1-annexe-d-2025` |
| Annexe P, Crédits d’impôt relatifs à la prime au travail, 2025 (TP-1.D.P) | `revenu-quebec-tp1-annexe-p-2025` | `2026-11-25-revenu-quebec-tp1-annexe-p-2025` |

Les données : `data/2026/federal/benefits.json` (préfixe `federal-benefits`), `data/2026/federal/income-tax.json` (préfixe `federal`), `data/2026/federal/payroll.json` (préfixe `payroll`), `data/2026/quebec/benefits.json` (préfixe `quebec-benefits`), `data/2026/quebec/income-tax.json` (préfixe `quebec`), `data/2026/quebec/payroll.json` (préfixe `quebec-payroll`). La colonne « Données » de chaque tableau donne le chemin JSON des valeurs que la ligne utilise, dans le fichier que son préfixe nomme.

## Règles d'arrondi

Celles des cas sans enfant (la feuille de [`gatineau-single-55000`](gatineau-single-55000.md), section « Règles d'arrondi ») : des montants en dollars et en cents, un produit de plus de deux décimales arrondi au cent, la moitié vers le haut, et l'impôt sur le revenu imposable par colonne. Chaque adulte se calcule sur sa propre déclaration ; le couple n'arrondit rien de plus, ses totaux sont des sommes. Les frais de garde d'une place sont son tarif journalier multiplié par ses jours de l'année, au cent.

## Hypothèses et points d'interprétation

- **Les hypothèses des couples sans enfant.** Chaque adulte se calcule sur sa propre déclaration, comme un adulte d'un couple de son côté, et en reprend les hypothèses et les points d'interprétation (la feuille de [`gatineau-couple-85000-0`](gatineau-couple-85000-0.md) : un seul montant pour époux ou conjoint de fait au fédéral, demandé par l'adulte 1, le transfert des crédits entre conjoints du Québec, l'assurance médicaments d'un régime collectif), sauf ce que les enfants changent ci-dessous.
- **Les enfants.** Deux enfants de 10 et 14 ans au 31 décembre 2026, sans revenu, qui vivent toute l'année avec les deux adultes, sans déficience ni garde partagée. L'âge du 31 décembre décide des plafonds de la garde (moins de 7 ans à la fin de l'année pour la T778 et l'annexe C) et des montants des prestations ; aucun enfant ne change de tranche d'âge des prestations de juillet 2026 à juin 2027.
- **Pas de garde.** Les enfants de 10 et 14 ans vont à l'école et ne sont pas gardés : aucuns frais de garde, aucune déduction de la ligne 21400 ni aucun crédit pour frais de garde, ni ligne `childcare.*`.
- **Pas d'autre montant pour un enfant au Québec** : ni déduction pour frais de garde, ni montant pour enfant mineur, réservé à un enfant aux études professionnelles ou postsecondaires (tâche 2.9) ; l'aide pour les enfants passe par l'Allocation famille (ci-dessous). Les enfants sont couverts par l'assurance médicaments du régime collectif des parents.

## Adulte 1 : cotisations

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `adult-1.qpp.contributory-earnings` | Gains soumis aux cotisations de base et aux premières cotisations supplémentaires au RRQ | Annexe 8 (Québec), partie 2, ligne 7 | le moins élevé de 125 000,00 $ et 74 600,00 $, moins 3 500,00 $ = 71 100,00 $ | `quebec-payroll $.qpp.maximumPensionableEarnings`, `quebec-payroll $.qpp.basicExemption` | 71 100,00 $ |
| `adult-1.qpp.second-contributory-earnings` | Gains soumis aux deuxièmes cotisations supplémentaires au RRQ | Annexe 8 (Québec), partie 2, ligne 4 | le moins élevé de 125 000,00 $ et 85 000,00 $, moins 74 600,00 $, jamais négatif = 10 400,00 $ | `quebec-payroll $.qpp.additionalMaximumPensionableEarnings`, `quebec-payroll $.qpp.maximumPensionableEarnings` | 10 400,00 $ |
| `adult-1.qpp.base` | Cotisation de base au RRQ | Annexe 8 (Québec), partie 2, ligne 11 | 71 100,00 $ × 0,053 = 3 768,30 $ | `quebec-payroll $.qpp.baseRate` | 3 768,30 $ |
| `adult-1.qpp.first-enhancement` | Première cotisation supplémentaire au RRQ | Annexe 8 (Québec), partie 2, ligne 12 | 71 100,00 $ × 0,01 = 711,00 $ | `quebec-payroll $.qpp.firstEnhancementRate` | 711,00 $ |
| `adult-1.qpp.second-enhancement` | Deuxième cotisation supplémentaire au RRQ | Annexe 8 (Québec), partie 2, ligne 22 | 10 400,00 $ × 0,04 = 416,00 $ | `quebec-payroll $.qpp.secondEnhancementRate` | 416,00 $ |
| `adult-1.ei.insurable-earnings` | Rémunération assurable | T1, 31200 (case 24 du T4) | le moins élevé de 125 000,00 $ et 68 900,00 $ = 68 900,00 $ | `payroll $.ei.maximumInsurableEarnings` | 68 900,00 $ |
| `adult-1.ei.premium` | Cotisation de l'employé à l'assurance-emploi, au taux du Québec | T1, 31200 (case 18 du T4) | 68 900,00 $ × 0,013 = 895,70 $ | `payroll $.ei.quebecEmployeeRate` | 895,70 $ |
| `adult-1.qpip.insurable-earnings` | Gains assurables du RQAP | T1, 31205 (case 56 du T4 ; case I du relevé 1) | le moins élevé de 125 000,00 $ et 103 000,00 $ = 103 000,00 $ | `quebec-payroll $.qpip.maximumInsurableEarnings` | 103 000,00 $ |
| `adult-1.qpip.premium` | Cotisation de l'employé au RQAP | T1, 31205 (case 55 du T4 ; TP-1, ligne 97, case H du relevé 1) | 103 000,00 $ × 0,0043 = 442,90 $ | `quebec-payroll $.qpip.employeeRate` | 442,90 $ |

## Adulte 1 : impôt fédéral

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `adult-1.federal.employment-income` | Revenus d'emploi | T1, 10100 | revenu d'emploi brut, case 14 du T4 : 125 000,00 $ | aucune : lignes précédentes | 125 000,00 $ |
| `adult-1.federal.qpp-enhanced-deduction` | Déduction pour les cotisations bonifiées au RRQ | Annexe 8 (Québec), partie 2b, ligne 47 (puis T1, 22215) | `qpp.first-enhancement` 711,00 $ + `qpp.second-enhancement` 416,00 $ = 1 127,00 $ | `quebec-payroll $.qpp.federalTaxTreatment.deductionRate`, `quebec-payroll $.qpp.federalTaxTreatment.secondEnhancementDeductedShare` | 1 127,00 $ |
| `adult-1.federal.net-income` | Revenu net | T1, 23600 | 125 000,00 $ − 1 127,00 $ = 123 873,00 $ (aucune autre déduction) | aucune : lignes précédentes | 123 873,00 $ |
| `adult-1.federal.taxable-income` | Revenu imposable | T1, 26000 | ligne 23600, aucune déduction de l'étape 4 : 123 873,00 $ | aucune : lignes précédentes | 123 873,00 $ |
| `adult-1.federal.tax-on-taxable-income` | Impôt fédéral sur le revenu imposable | T1, étape 5, partie A, ligne 77 (puis 40400) | colonne 3 : constante 20 190,23 $ (impôt des tranches inférieures, 58523 × 0,14 + 58522 × 0,205 = 20190,23, au cent) + (123 873,00 $ − 117 045,00 $) × 0,26 = 1775,28, arrondi à 1 775,28 $ ; total 21 965,51 $ | `federal $.brackets[0].rate`, `federal $.brackets[0].upTo`, `federal $.brackets[1].rate`, `federal $.brackets[1].upTo`, `federal $.brackets[2].rate`, `federal $.brackets[2].upTo` | 21 965,51 $ |
| `adult-1.federal.basic-personal-amount` | Montant personnel de base | T1, 30000 | ligne 23600 (123 873,00 $) de 181 440,00 $ ou moins : maximum 16 452,00 $ | `federal $.basicPersonalAmount.maximum`, `federal $.basicPersonalAmount.minimum`, `federal $.basicPersonalAmount.reductionStartsAbove`, `federal $.basicPersonalAmount.reductionEndsAt` | 16 452,00 $ |
| `adult-1.federal.spouse-amount` | Montant pour époux ou conjoint de fait | Annexe 5, lignes 1 à 5 (puis T1, 30300) | annexe 5, lignes 1 à 5 : 16 452,00 $ (ligne 30000 du demandeur) − revenu net du conjoint 0,00 $, jamais négatif = 16 452,00 $ | `federal $.spouseAmount.maximum`, `federal $.spouseAmount.minimum`, `federal $.basicPersonalAmount.reductionStartsAbove`, `federal $.basicPersonalAmount.reductionEndsAt` | 16 452,00 $ |
| `adult-1.federal.qpp-base-amount` | Cotisations de base au RRQ pour les revenus d'emploi | Annexe 8 (Québec), partie 2b, ligne 35 (puis T1, 30800) | cotisation de base requise : `qpp.base` = 3 768,30 $ | `quebec-payroll $.qpp.federalTaxTreatment.creditRate` | 3 768,30 $ |
| `adult-1.federal.ei-premium-amount` | Cotisations à l'assurance-emploi | T1, 31200 | case 18 du T4 : `ei.premium` = 895,70 $ | aucune : lignes précédentes | 895,70 $ |
| `adult-1.federal.qpip-premium-amount` | Cotisations au régime provincial d'assurance parentale (RPAP) | T1, 31205 | case 55 du T4 : `qpip.premium` = 442,90 $ | `quebec-payroll $.qpip.federalTaxTreatment.creditShare` | 442,90 $ |
| `adult-1.federal.canada-employment-amount` | Montant canadien pour emploi | T1, 31260 | le moins élevé de 1 501,00 $ et de la ligne 10100 (125 000,00 $) = 1 501,00 $ | `federal $.canadaEmploymentAmount` | 1 501,00 $ |
| `adult-1.federal.spouse-transfer` | Montants transférés de l'époux ou conjoint de fait | Annexe 2, lignes 1 à 13 (puis T1, 32600) | annexe 2 : aucun montant transférable du conjoint = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-1.federal.credit-amounts` | Total des montants des crédits non remboursables | T1, 33500 | 16 452,00 $ + 16 452,00 $ + 3 768,30 $ + 895,70 $ + 442,90 $ + 1 501,00 $ + 0,00 $ = 39 511,90 $ | aucune : lignes précédentes | 39 511,90 $ |
| `adult-1.federal.non-refundable-credits` | Crédits d'impôt non remboursables fédéraux | T1, 33800 (puis 35000) | 39 511,90 $ × 0,14 = 5531,666, arrondi à 5 531,67 $ | `federal $.nonRefundableCreditRate` | 5 531,67 $ |
| `adult-1.federal.basic-tax` | Impôt fédéral de base | T1, 42900 | 21 965,51 $ − 5 531,67 $, jamais négatif = 16 433,84 $ | aucune : lignes précédentes | 16 433,84 $ |
| `adult-1.federal.net-tax` | Impôt fédéral net | T1, 42000 | aucun crédit des lignes 40500 à 41800 : 16 433,84 $ | aucune : lignes précédentes | 16 433,84 $ |
| `adult-1.federal.quebec-abatement` | Abattement du Québec remboursable | T1, 44000 | 16 433,84 $ × 0,165 = 2711,5836, arrondi à 2 711,58 $ | `federal $.quebecAbatementRate` | 2 711,58 $ |

## Adulte 1 : impôt du Québec

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `adult-1.quebec.employment-income` | Revenus d'emploi | TP-1, 101 (case A du relevé 1) | case A du relevé 1 : 125 000,00 $ | aucune : lignes précédentes | 125 000,00 $ |
| `adult-1.quebec.worker-deduction` | Déduction pour travailleur | Grille de calcul 201, lignes 1 à 9 (puis TP-1, 201) | le moins élevé de 125 000,00 $ × 0,06 = 7 500,00 $ et de 1 450,00 $ = 1 450,00 $ | `quebec $.workerDeduction.rate`, `quebec $.workerDeduction.maximum` | 1 450,00 $ |
| `adult-1.quebec.qpp-deduction` | Déduction pour cotisation au RRQ | Annexe U, partie B, ligne 23 (puis TP-1, 248) | annexe U, partie B : `qpp.first-enhancement` 711,00 $ + `qpp.second-enhancement` 416,00 $ = 1 127,00 $ | `quebec-payroll $.qpp.quebecTaxTreatment.deductionRate`, `quebec-payroll $.qpp.quebecTaxTreatment.secondEnhancementDeductedShare` | 1 127,00 $ |
| `adult-1.quebec.net-income` | Revenu net | TP-1, 275 (lignes 254 et 256) | 125 000,00 $ − 1 450,00 $ − 1 127,00 $ = 122 423,00 $ | aucune : lignes précédentes | 122 423,00 $ |
| `adult-1.quebec.taxable-income` | Revenu imposable | TP-1, 299 | ligne 275, aucune déduction des lignes 276 à 297 : 122 423,00 $ | aucune : lignes précédentes | 122 423,00 $ |
| `adult-1.quebec.tax-on-taxable-income` | Impôt sur le revenu imposable | Grille de calcul 401, ligne 8 (puis TP-1, 401) | colonne 3 : constante 17 931,95 $ (impôt des tranches inférieures, 54345 × 0,14 + 54335 × 0,19 = 17931,95, au cent) + (122 423,00 $ − 108 680,00 $) × 0,24 = 3298,32, arrondi à 3 298,32 $ ; total 21 230,27 $ | `quebec $.brackets[0].rate`, `quebec $.brackets[0].upTo`, `quebec $.brackets[1].rate`, `quebec $.brackets[1].upTo`, `quebec $.brackets[2].rate`, `quebec $.brackets[2].upTo` | 21 230,27 $ |
| `adult-1.quebec.basic-personal-amount` | Montant personnel de base | TP-1, 350 (puis 359) | montant de 2026 : 18 952,00 $ | `quebec $.basicPersonalAmount` | 18 952,00 $ |
| `adult-1.quebec.living-alone-amount` | Montant pour personne vivant seule | Annexe B, partie B, ligne 20 (puis 32, 34 et TP-1, 361) | les conjoints vivent ensemble : ligne 20 nulle = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-1.quebec.credit-amounts` | Total des montants des crédits non remboursables | TP-1, 377 | 18 952,00 $ + 0,00 $ = 18 952,00 $ | aucune : lignes précédentes | 18 952,00 $ |
| `adult-1.quebec.non-refundable-credits` | Crédits d'impôt non remboursables | TP-1, 377.1 (puis 399) | 18 952,00 $ × 0,14 = 2653,28, arrondi à 2 653,28 $ | `quebec $.nonRefundableCreditRate` | 2 653,28 $ |
| `adult-1.quebec.tax-before-transfer` | Impôt avant le transfert entre conjoints | TP-1, 430 (lignes 413 et 425) | 21 230,27 $ − 2 653,28 $, sans plancher = 18 576,99 $ | aucune : lignes précédentes | 18 576,99 $ |
| `adult-1.quebec.spouse-transfer` | Crédits transférés d'un conjoint à l'autre | TP-1, 431 | crédits inutilisés reçus du conjoint, le négatif de sa ligne 430 : 2 653,28 $ | aucune : lignes précédentes | 2 653,28 $ |
| `adult-1.quebec.tax-after-credits` | Impôt après les crédits non remboursables et le transfert entre conjoints | TP-1, 432 (ligne 430 moins ligne 431) | ligne 432 : 18 576,99 $ − 2 653,28 $, jamais négatif = 15 923,71 $ | aucune : lignes précédentes | 15 923,71 $ |
| `adult-1.quebec.health-services-fund` | Cotisation au Fonds des services de santé | TP-1, 446 | aucun revenu autre qu'un revenu d'emploi (annexe F) : 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-1.quebec.drug-insurance-premium` | Cotisation au régime d'assurance médicaments du Québec | TP-1, 447 (case 449) | couvert toute l'année par un régime collectif (case 449) : 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-1.quebec.tax` | Impôt et cotisations du Québec | TP-1, 450 | 15 923,71 $ + 0,00 $ + 0,00 $ = 15 923,71 $ | aucune : lignes précédentes | 15 923,71 $ |

## Adulte 1 : total

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `adult-1.total.contributions` | Cotisations retenues (RRQ, AE et RQAP) | aucun : somme propre au simulateur | `qpp.base` 3 768,30 $ + `qpp.first-enhancement` 711,00 $ + `qpp.second-enhancement` 416,00 $ + `ei.premium` 895,70 $ + `qpip.premium` 442,90 $ = 6 233,90 $ | aucune : lignes précédentes | 6 233,90 $ |
| `adult-1.total.income-tax` | Impôt fédéral net après l'abattement et impôt du Québec | aucun : T1, 43500 moins 44000, plus TP-1, 450 | `federal.net-tax` 16 433,84 $ − `federal.quebec-abatement` 2 711,58 $ + `quebec.tax` 15 923,71 $ = 29 645,97 $ | aucune : lignes précédentes | 29 645,97 $ |
| `adult-1.total.taxes-and-contributions` | Impôts et cotisations | aucun : somme propre au simulateur | 6 233,90 $ + 29 645,97 $ = 35 879,87 $ | aucune : lignes précédentes | 35 879,87 $ |

## Adulte 2 : cotisations

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `adult-2.qpp.contributory-earnings` | Gains soumis aux cotisations de base et aux premières cotisations supplémentaires au RRQ | Annexe 8 (Québec), partie 2, ligne 7 | le moins élevé de 0,00 $ et 74 600,00 $, moins 3 500,00 $, jamais négatif = 0,00 $ | `quebec-payroll $.qpp.maximumPensionableEarnings`, `quebec-payroll $.qpp.basicExemption` | 0,00 $ |
| `adult-2.qpp.second-contributory-earnings` | Gains soumis aux deuxièmes cotisations supplémentaires au RRQ | Annexe 8 (Québec), partie 2, ligne 4 | le moins élevé de 0,00 $ et 85 000,00 $, moins 74 600,00 $, jamais négatif = 0,00 $ | `quebec-payroll $.qpp.additionalMaximumPensionableEarnings`, `quebec-payroll $.qpp.maximumPensionableEarnings` | 0,00 $ |
| `adult-2.qpp.base` | Cotisation de base au RRQ | Annexe 8 (Québec), partie 2, ligne 11 | 0,00 $ × 0,053 = 0,00 $ | `quebec-payroll $.qpp.baseRate` | 0,00 $ |
| `adult-2.qpp.first-enhancement` | Première cotisation supplémentaire au RRQ | Annexe 8 (Québec), partie 2, ligne 12 | 0,00 $ × 0,01 = 0,00 $ | `quebec-payroll $.qpp.firstEnhancementRate` | 0,00 $ |
| `adult-2.qpp.second-enhancement` | Deuxième cotisation supplémentaire au RRQ | Annexe 8 (Québec), partie 2, ligne 22 | 0,00 $ × 0,04 = 0,00 $ | `quebec-payroll $.qpp.secondEnhancementRate` | 0,00 $ |
| `adult-2.ei.insurable-earnings` | Rémunération assurable | T1, 31200 (case 24 du T4) | le moins élevé de 0,00 $ et 68 900,00 $ = 0,00 $ | `payroll $.ei.maximumInsurableEarnings` | 0,00 $ |
| `adult-2.ei.premium` | Cotisation de l'employé à l'assurance-emploi, au taux du Québec | T1, 31200 (case 18 du T4) | 0,00 $ × 0,013 = 0,00 $ | `payroll $.ei.quebecEmployeeRate` | 0,00 $ |
| `adult-2.qpip.insurable-earnings` | Gains assurables du RQAP | T1, 31205 (case 56 du T4 ; case I du relevé 1) | le moins élevé de 0,00 $ et 103 000,00 $ = 0,00 $ | `quebec-payroll $.qpip.maximumInsurableEarnings` | 0,00 $ |
| `adult-2.qpip.premium` | Cotisation de l'employé au RQAP | T1, 31205 (case 55 du T4 ; TP-1, ligne 97, case H du relevé 1) | 0,00 $ × 0,0043 = 0,00 $ | `quebec-payroll $.qpip.employeeRate` | 0,00 $ |

## Adulte 2 : impôt fédéral

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `adult-2.federal.employment-income` | Revenus d'emploi | T1, 10100 | revenu d'emploi brut, case 14 du T4 : 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-2.federal.qpp-enhanced-deduction` | Déduction pour les cotisations bonifiées au RRQ | Annexe 8 (Québec), partie 2b, ligne 47 (puis T1, 22215) | `qpp.first-enhancement` 0,00 $ + `qpp.second-enhancement` 0,00 $ = 0,00 $ | `quebec-payroll $.qpp.federalTaxTreatment.deductionRate`, `quebec-payroll $.qpp.federalTaxTreatment.secondEnhancementDeductedShare` | 0,00 $ |
| `adult-2.federal.net-income` | Revenu net | T1, 23600 | 0,00 $ − 0,00 $ = 0,00 $ (aucune autre déduction) | aucune : lignes précédentes | 0,00 $ |
| `adult-2.federal.taxable-income` | Revenu imposable | T1, 26000 | ligne 23600, aucune déduction de l'étape 4 : 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-2.federal.tax-on-taxable-income` | Impôt fédéral sur le revenu imposable | T1, étape 5, partie A, ligne 77 (puis 40400) | 0,00 $ × 0,14 = 0,00 $ | `federal $.brackets[0].rate`, `federal $.brackets[0].upTo` | 0,00 $ |
| `adult-2.federal.basic-personal-amount` | Montant personnel de base | T1, 30000 | ligne 23600 (0,00 $) de 181 440,00 $ ou moins : maximum 16 452,00 $ | `federal $.basicPersonalAmount.maximum`, `federal $.basicPersonalAmount.minimum`, `federal $.basicPersonalAmount.reductionStartsAbove`, `federal $.basicPersonalAmount.reductionEndsAt` | 16 452,00 $ |
| `adult-2.federal.spouse-amount` | Montant pour époux ou conjoint de fait | Annexe 5, lignes 1 à 5 (puis T1, 30300) | l'adulte 1 demande le montant pour époux ou conjoint de fait : 0,00 $ | `federal $.spouseAmount.maximum`, `federal $.spouseAmount.minimum`, `federal $.basicPersonalAmount.reductionStartsAbove`, `federal $.basicPersonalAmount.reductionEndsAt` | 0,00 $ |
| `adult-2.federal.qpp-base-amount` | Cotisations de base au RRQ pour les revenus d'emploi | Annexe 8 (Québec), partie 2b, ligne 35 (puis T1, 30800) | cotisation de base requise : `qpp.base` = 0,00 $ | `quebec-payroll $.qpp.federalTaxTreatment.creditRate` | 0,00 $ |
| `adult-2.federal.ei-premium-amount` | Cotisations à l'assurance-emploi | T1, 31200 | case 18 du T4 : `ei.premium` = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-2.federal.qpip-premium-amount` | Cotisations au régime provincial d'assurance parentale (RPAP) | T1, 31205 | case 55 du T4 : `qpip.premium` = 0,00 $ | `quebec-payroll $.qpip.federalTaxTreatment.creditShare` | 0,00 $ |
| `adult-2.federal.canada-employment-amount` | Montant canadien pour emploi | T1, 31260 | le moins élevé de 1 501,00 $ et de la ligne 10100 (0,00 $) = 0,00 $ | `federal $.canadaEmploymentAmount` | 0,00 $ |
| `adult-2.federal.spouse-transfer` | Montants transférés de l'époux ou conjoint de fait | Annexe 2, lignes 1 à 13 (puis T1, 32600) | annexe 2 : aucun montant transférable du conjoint = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-2.federal.credit-amounts` | Total des montants des crédits non remboursables | T1, 33500 | 16 452,00 $ + 0,00 $ + 0,00 $ + 0,00 $ + 0,00 $ + 0,00 $ + 0,00 $ = 16 452,00 $ | aucune : lignes précédentes | 16 452,00 $ |
| `adult-2.federal.non-refundable-credits` | Crédits d'impôt non remboursables fédéraux | T1, 33800 (puis 35000) | 16 452,00 $ × 0,14 = 2303,28, arrondi à 2 303,28 $ | `federal $.nonRefundableCreditRate` | 2 303,28 $ |
| `adult-2.federal.basic-tax` | Impôt fédéral de base | T1, 42900 | 0,00 $ − 2 303,28 $, jamais négatif = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-2.federal.net-tax` | Impôt fédéral net | T1, 42000 | aucun crédit des lignes 40500 à 41800 : 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-2.federal.quebec-abatement` | Abattement du Québec remboursable | T1, 44000 | 0,00 $ × 0,165 = 0, arrondi à 0,00 $ | `federal $.quebecAbatementRate` | 0,00 $ |

## Adulte 2 : impôt du Québec

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `adult-2.quebec.employment-income` | Revenus d'emploi | TP-1, 101 (case A du relevé 1) | case A du relevé 1 : 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-2.quebec.worker-deduction` | Déduction pour travailleur | Grille de calcul 201, lignes 1 à 9 (puis TP-1, 201) | le moins élevé de 0,00 $ × 0,06 = 0,00 $ et de 1 450,00 $ = 0,00 $ | `quebec $.workerDeduction.rate`, `quebec $.workerDeduction.maximum` | 0,00 $ |
| `adult-2.quebec.qpp-deduction` | Déduction pour cotisation au RRQ | Annexe U, partie B, ligne 23 (puis TP-1, 248) | annexe U, partie B : `qpp.first-enhancement` 0,00 $ + `qpp.second-enhancement` 0,00 $ = 0,00 $ | `quebec-payroll $.qpp.quebecTaxTreatment.deductionRate`, `quebec-payroll $.qpp.quebecTaxTreatment.secondEnhancementDeductedShare` | 0,00 $ |
| `adult-2.quebec.net-income` | Revenu net | TP-1, 275 (lignes 254 et 256) | 0,00 $ − 0,00 $ − 0,00 $ = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-2.quebec.taxable-income` | Revenu imposable | TP-1, 299 | ligne 275, aucune déduction des lignes 276 à 297 : 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-2.quebec.tax-on-taxable-income` | Impôt sur le revenu imposable | Grille de calcul 401, ligne 8 (puis TP-1, 401) | 0,00 $ × 0,14 = 0,00 $ | `quebec $.brackets[0].rate`, `quebec $.brackets[0].upTo` | 0,00 $ |
| `adult-2.quebec.basic-personal-amount` | Montant personnel de base | TP-1, 350 (puis 359) | montant de 2026 : 18 952,00 $ | `quebec $.basicPersonalAmount` | 18 952,00 $ |
| `adult-2.quebec.living-alone-amount` | Montant pour personne vivant seule | Annexe B, partie B, ligne 20 (puis 32, 34 et TP-1, 361) | les conjoints vivent ensemble : ligne 20 nulle = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-2.quebec.credit-amounts` | Total des montants des crédits non remboursables | TP-1, 377 | 18 952,00 $ + 0,00 $ = 18 952,00 $ | aucune : lignes précédentes | 18 952,00 $ |
| `adult-2.quebec.non-refundable-credits` | Crédits d'impôt non remboursables | TP-1, 377.1 (puis 399) | 18 952,00 $ × 0,14 = 2653,28, arrondi à 2 653,28 $ | `quebec $.nonRefundableCreditRate` | 2 653,28 $ |
| `adult-2.quebec.tax-before-transfer` | Impôt avant le transfert entre conjoints | TP-1, 430 (lignes 413 et 425) | 0,00 $ − 2 653,28 $, sans plancher = −2 653,28 $ | aucune : lignes précédentes | -2 653,28 $ |
| `adult-2.quebec.spouse-transfer` | Crédits transférés d'un conjoint à l'autre | TP-1, 431 | ligne 430 négative, reportée à la ligne 431 et transférée au conjoint : −2 653,28 $ | aucune : lignes précédentes | -2 653,28 $ |
| `adult-2.quebec.tax-after-credits` | Impôt après les crédits non remboursables et le transfert entre conjoints | TP-1, 432 (ligne 430 moins ligne 431) | ligne 432 : −2 653,28 $ − −2 653,28 $, jamais négatif = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-2.quebec.health-services-fund` | Cotisation au Fonds des services de santé | TP-1, 446 | aucun revenu autre qu'un revenu d'emploi (annexe F) : 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-2.quebec.drug-insurance-premium` | Cotisation au régime d'assurance médicaments du Québec | TP-1, 447 (case 449) | couvert toute l'année par un régime collectif (case 449) : 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-2.quebec.tax` | Impôt et cotisations du Québec | TP-1, 450 | 0,00 $ + 0,00 $ + 0,00 $ = 0,00 $ | aucune : lignes précédentes | 0,00 $ |

## Adulte 2 : total

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `adult-2.total.contributions` | Cotisations retenues (RRQ, AE et RQAP) | aucun : somme propre au simulateur | `qpp.base` 0,00 $ + `qpp.first-enhancement` 0,00 $ + `qpp.second-enhancement` 0,00 $ + `ei.premium` 0,00 $ + `qpip.premium` 0,00 $ = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-2.total.income-tax` | Impôt fédéral net après l'abattement et impôt du Québec | aucun : T1, 43500 moins 44000, plus TP-1, 450 | `federal.net-tax` 0,00 $ − `federal.quebec-abatement` 0,00 $ + `quebec.tax` 0,00 $ = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-2.total.taxes-and-contributions` | Impôts et cotisations | aucun : somme propre au simulateur | 0,00 $ + 0,00 $ = 0,00 $ | aucune : lignes précédentes | 0,00 $ |

## Total du couple

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `total.contributions` | Cotisations du couple | aucun : somme propre au simulateur | `adult-1.total.contributions` 6 233,90 $ + `adult-2.total.contributions` 0,00 $ = 6 233,90 $ | aucune : lignes précédentes | 6 233,90 $ |
| `total.income-tax` | Impôts sur le revenu du couple | aucun : somme propre au simulateur | `adult-1.total.income-tax` 29 645,97 $ + `adult-2.total.income-tax` 0,00 $ = 29 645,97 $ | aucune : lignes précédentes | 29 645,97 $ |
| `total.taxes-and-contributions` | Impôts et cotisations du couple | aucun : somme propre au simulateur | 6 233,90 $ + 29 645,97 $ = 35 879,87 $ | aucune : lignes précédentes | 35 879,87 $ |

## Impôts et cotisations

Total « impôts et cotisations » du couple : **35 879,87 $**, soit les impôts sur le revenu (29 645,97 $) et les cotisations (6 233,90 $) ; l'adulte 1 en paie 35 879,87 $, l'adulte 2 0,00 $.

## Garde des enfants

Les enfants de 10 et 14 ans ne sont pas gardés : le cas n'a aucune ligne `childcare.*`, et aucune déduction pour frais de garde.

## Allocations et crédits remboursables

Les allocations et les crédits remboursables que le foyer reçoit pour la période de juillet 2026 à juin 2027, calculés sur le revenu de l'année de base pris égal à celui du cas (D6), sauf la prime au travail, celle de l'année 2026. Chaque ligne `benefits.*` est positive ou nulle, et `benefits.total` s'ajoute à ce qu'il reste : revenu d'emploi, moins `total.taxes-and-contributions` et `childcare.total`, plus `benefits.total`. Les prestations d'un couple sont celles du foyer : leurs lignes n'ont pas de préfixe d'adulte.

- **Allocation canadienne pour enfants** (ACE, `federal-benefits $.canadaChildBenefit`) : le montant maximal de chaque enfant selon son âge (moins de 6 ans ou de 6 à 17 ans), moins la réduction selon le revenu familial net rajusté et le nombre d'enfants, à deux taux au-delà de ses deux seuils ; calcul de l'ARC, sans formulaire du contribuable.
- **ACEBE d'un couple** : le montant des deux adultes et un montant par enfant de moins de 19 ans, sans supplément pour personne seule.
- **Crédit pour la solidarité** : la composante relative au logement s'augmente d'un montant par enfant (annexe D) ; le couple a le montant du conjoint dans la composante TVQ.
- **Prime au travail** : les taux et les seuils d'un foyer avec un enfant à charge (annexe P) ; elle est nulle pour ce revenu familial.
- **Supplément pour l'achat de fournitures scolaires** : 127 $ par enfant de 4 à 16 ans au 30 septembre, pour l'année scolaire 2026-2027, quel que soit le revenu familial (`quebec-benefits $.schoolSuppliesSupplement`) : versé en juillet 2026, il ne dépend pas des paramètres de 2027 de l'Allocation famille et a sa ligne.
- **Allocation famille : aucune ligne pour l'instant.** Ses montants de janvier à juin 2027 (`$.familyAllowance.periods[1]` de `data/2026/quebec/benefits.json`) ne sont pas publiés le 2026-11-25. Décision du mainteneur du 2026-11-25 (tâche 2.13) : le cas gagnera ses lignes de l'Allocation famille quand Finances Québec publiera les paramètres de 2027, et repassera alors à `captured`. D'ici là, `benefits.total` ne la compte pas, et le relevé de Finances Québec, qui en calcule une pour 2026, n'est pas comparé sur ce montant.
- **ACT** : aucune ligne, comme pour les foyers sans enfant de Gatineau (décision du mainteneur du 2026-11-25, tâche 2.10).
- **Versement spécial pour l'épicerie et l'énergie** : écarté, sans ligne (décision du mainteneur du 2026-11-26, `docs/product/roadmap.md`, phase 3, « Avant de créer les tâches », travail E). Le bulletin d'information 2026-4 du ministère des Finances du Québec du 25 mai 2026 (`finances-quebec-bulletin-2026-4`, autorité A, capture `2026-11-26-finances-quebec-bulletin-2026-4`, section 1, pages 3 à 7) l'instaure comme un crédit d'impôt remboursable « pour l’année d’imposition 2025 » : une aide ponctuelle, non réductible selon le revenu, de 100 $ pour une personne seule ou de 150 $ pour un couple, plus 50 $ par ménage qui a des enfants mineurs au 1er avril 2026. Sa date de versement : « à compter du 4 juin 2026, sans avoir à en faire la demande » (page 6). Ses conditions : le particulier admissible est celui « qui se qualifie à titre de particulier admissible au crédit d’impôt pour la solidarité à l’égard de la période de versement ayant commencé le 1er juillet 2025 et se terminant le 30 juin 2026 relative à l’année de référence qui a pris fin le 31 décembre 2024 » (page 4), qui devait donc, entre autres, résider au Québec à la fin de 2024, et il n'y a pas droit s'il « a cessé de résider au Québec avant le 1er avril 2026 » (page 7). Son document explicatif (`finances-quebec-bulletin-2026-4-information-complementaire`, autorité A, capture `2026-11-26-finances-quebec-bulletin-2026-4-information-complementaire`, section 1) le dit « un versement forfaitaire unique non réductible », réservé aux ménages qui bénéficient « du crédit d’impôt pour la solidarité relativement à la période de versement allant de juillet 2025 à juin 2026 ». Il ne touche donc pas la période de juillet 2026 à juin 2027 que suivent les prestations du cas (D6) : versé en juin 2026, au titre de 2025, à qui résidait au Québec à la fin de 2024, il n'est pas dû au foyer qui s'installe à Gatineau en 2026. Le calculateur de Finances Québec, qui le compte dans son année 2026, n'en donne aucun pour ce foyer (un tiret) : aucun écart avec son relevé.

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
| `benefits.quebec-family-income` | Revenu familial du Québec | Annexe P, partie C, ligne 54 | 122 423,00 $ + 0,00 $ = 122 423,00 $ | aucune : lignes précédentes | 122 423,00 $ |
| `benefits.solidarity.qst-component` | Composante relative à la TVQ du crédit pour solidarité | Annexe D, partie B, ligne 40 | 363,00 $ + 363,00 $ pour le conjoint = 726,00 $ | `quebec-benefits $.solidarityCredit.qstComponent.baseAmount`, `quebec-benefits $.solidarityCredit.qstComponent.spouseAmount` | 726,00 $ |
| `benefits.solidarity.housing-component` | Composante relative au logement du crédit pour solidarité | Annexe D, partie A, lignes 32 et 33 | 906,00 $ + 2 enfants × 158,00 $ = 1 222,00 $ | `quebec-benefits $.solidarityCredit.housingComponent.coupleAmount`, `quebec-benefits $.solidarityCredit.housingComponent.amountPerChild` | 1 222,00 $ |
| `benefits.solidarity.reduction` | Réduction du crédit pour solidarité selon le revenu familial | aucun : calcul de Revenu Québec | (122 423,00 $ − 43 195,00 $, nul si négatif) × 0,06 = 4 753,68 $ | `quebec-benefits $.solidarityCredit.reductionThreshold`, `quebec-benefits $.solidarityCredit.reductionRate` | 4 753,68 $ |
| `benefits.solidarity.credit` | Crédit d'impôt pour solidarité | aucun : calcul de Revenu Québec | 726,00 $ + 1 222,00 $ − 4 753,68 $, sans descendre sous la composante TVQ seule réduite à 0,03 (0,00 $) = 0,00 $ | `quebec-benefits $.solidarityCredit.singleComponentReductionRate` | 0,00 $ |
| `benefits.work-premium.work-income` | Revenu de travail de la prime au travail | Annexe P, partie A, lignes 29 et 49 (puis partie E, ligne 64) | 125 000,00 $ + 0,00 $ = 125 000,00 $ | aucune : lignes précédentes | 125 000,00 $ |
| `benefits.work-premium.before-reduction` | Prime au travail avant la réduction | Annexe P, partie E, lignes 64 à 76 | (le moins élevé de 125 000,00 $ et de 19 828,00 $, moins 3 600,00 $) × 0,25 (taux avec un enfant à charge) = 4 057,00 $ | `quebec-benefits $.workPremium.couple.reductionThreshold`, `quebec-benefits $.workPremium.couple.workIncomeExclusion`, `quebec-benefits $.workPremium.couple.rateWithChild` | 4 057,00 $ |
| `benefits.work-premium.reduction` | Réduction de la prime au travail selon le revenu familial | Annexe P, partie E, lignes 78 à 83 | (122 423,00 $ − 19 828,00 $, nul si négatif) × 0,1 = 10 259,50 $ | `quebec-benefits $.workPremium.couple.reductionThreshold`, `quebec-benefits $.workPremium.reductionRate` | 10 259,50 $ |
| `benefits.work-premium.credit` | Crédit d'impôt relatif à la prime au travail | Annexe P, partie E, ligne 84 (puis 87, 89 et 90 ; TP-1, ligne 456) | 4 057,00 $ − 10 259,50 $, jamais négatif = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `benefits.school-supplies` | Supplément pour l'achat de fournitures scolaires (familles, enfants de 4 à 16 ans) | aucun : calcul de Retraite Québec | 2 enfants de 4 à 16 ans au 30 septembre 2026 × 127,00 $ = 254,00 $ | `quebec-benefits $.schoolSuppliesSupplement.amount`, `quebec-benefits $.schoolSuppliesSupplement.minimumAge`, `quebec-benefits $.schoolSuppliesSupplement.maximumAge`, `quebec-benefits $.schoolSuppliesSupplement.ageDate.month`, `quebec-benefits $.schoolSuppliesSupplement.ageDate.day` | 254,00 $ |
| `benefits.total` | Allocations et crédits remboursables reçus | aucun : somme propre au simulateur | 5 405,52 $ + 0,00 $ + 0,00 $ + 0,00 $ + 254,00 $ = 5 659,52 $ | aucune : lignes précédentes | 5 659,52 $ |

## Relevés d'oracle

Chaque relevé compare les montants d'un oracle aux lignes du cas (`data/reference-cases/README.md`, « Relevés d'oracle ») : le montant de l'oracle sans son signe, le montant attendu (les lignes du cas qu'il couvre, la somme de celles qu'il ajoute moins celles qu'il retranche) et l'écart, oracle moins feuille. Un écart d'au plus un dollar est l'arrondi de l'oracle ou de ses versements ; chaque écart de plus d'un dollar a son explication sous le tableau. Les lignes qui composent un montant comparé (revenus, montants de base, réductions) sont couvertes par la comparaison de ce montant.

### Calculateur du revenu disponible du ministère des Finances du Québec

Calcul de votre revenu disponible 2025 et 2026 du ministère des Finances du Québec (`finances-quebec-calculateur-revenu-disponible`, autorité A, mis à jour le 18 juin 2026), colonne 2026, capture `2026-11-25-finances-quebec-revenu-disponible-gatineau-family-school-age-125000-0`, prise par le parcours `finances-quebec-revenu-disponible` de `tools/capture` (version 0.8.0) : « Couple », revenus de 125 000,00 $ et 0,00 $, chaque adulte de 40 ans, deux enfants : un enfant de 10 ans, 0 $ de frais, place « Subventionné » ; un enfant de 14 ans, 0 $ de frais, place « Subventionné ». Le calculateur prend des dollars entiers, au plus 15 000 $ de frais par enfant (le parcours saisit les frais de la feuille arrondis au dollar ; pour une place subventionnée, sa part de `childcare.fees`) ; il calcule le foyer entier, arrondit au dollar, affiche les impôts et les cotisations en négatif, ne demande pas le lieu de travail et suppose le régime public d'assurance médicaments.

| Montant de l'oracle | Lignes du cas | Oracle | Feuille | Écart |
|---|---|---|---|---|
| Régime fiscal du Québec : Impôt sur le revenu des particuliers, 2026 | `adult-1.quebec.tax-after-credits` + `adult-2.quebec.tax-after-credits` | 15 924,00 $ | 15 923,71 $ | +0,29 $ |
| Fonds des services de santé, 2026 | `adult-1.quebec.health-services-fund` + `adult-2.quebec.health-services-fund` | 0,00 $ | 0,00 $ | 0,00 $ |
| Régime d’assurance médicaments du Québec, 2026 (1) | `adult-1.quebec.drug-insurance-premium` + `adult-2.quebec.drug-insurance-premium` | 1 532,00 $ | 0,00 $ | +1 532,00 $ |
| Régime fiscal fédéral : Impôt sur le revenu des particuliers, 2026 | `adult-1.federal.net-tax` + `adult-2.federal.net-tax` − `adult-1.federal.quebec-abatement` − `adult-2.federal.quebec-abatement` | 13 722,00 $ | 13 722,26 $ | −0,26 $ |
| Impôt sur le revenu des particuliers, du Québec et fédéral, 2026 | `total.income-tax` | 29 646,00 $ | 29 645,97 $ | +0,03 $ |
| Régime de rentes du Québec (RRQ), 2026 | `adult-1.qpp.base` + `adult-1.qpp.first-enhancement` + `adult-1.qpp.second-enhancement` + `adult-2.qpp.base` + `adult-2.qpp.first-enhancement` + `adult-2.qpp.second-enhancement` | 4 895,00 $ | 4 895,30 $ | −0,30 $ |
| Assurance-emploi, 2026 | `adult-1.ei.premium` + `adult-2.ei.premium` | 896,00 $ | 895,70 $ | +0,30 $ |
| Régime québécois d’assurance parentale (RQAP), 2026 | `adult-1.qpip.premium` + `adult-2.qpip.premium` | 443,00 $ | 442,90 $ | +0,10 $ |
| Régime de rentes du Québec, assurance-emploi et RQAP, 2026 | `total.contributions` | 6 234,00 $ | 6 233,90 $ | +0,10 $ |
| Allocation canadienne pour l’épicerie et les besoins essentiels, 2026 | `benefits.groceries.benefit` | 0,00 $ | 0,00 $ | 0,00 $ |
| Crédit pour la solidarité, 2026 | `benefits.solidarity.credit` | 0,00 $ | 0,00 $ | 0,00 $ |
| Prime au travail, 2026 | `benefits.work-premium.credit` | 0,00 $ | 0,00 $ | 0,00 $ |
| Allocation canadienne pour enfants, 2026 | `benefits.canada-child.benefit` | 5 405,00 $ | 5 405,52 $ | −0,52 $ |
| Supplément pour l’achat de fournitures scolaires, 2026 | `benefits.school-supplies` | 254,00 $ | 254,00 $ | 0,00 $ |

(1) Le calculateur compte la prime du régime public d'assurance médicaments (1 532,00 $ pour les deux adultes), alors que le cas suppose l'assurance médicaments de base d'un régime collectif toute l'année, chaque adulte par le régime collectif auquel il a adhéré par son employeur (numéro 14 à la case 449 de la TP-1), hypothèse des tâches 2.7 et 2.13 qui reprend la décision du mainteneur du 2026-11-24 (tâche 1.10) : une hypothèse différente, la ligne 447 de la TP-1 nulle dans la feuille. Le calculateur n'a pas d'option pour un régime collectif, et ses enfants y sont couverts sans prime.

Le calculateur compte aussi une Allocation famille de 3 655,00 $ pour 2026, que le cas n'a pas encore (ci-dessus, décision du mainteneur du 2026-11-25), et un versement spécial pour l'épicerie et l'énergie nul (un tiret), écarté ci-dessus : aucune ligne à comparer, aucun écart. Il ne compte pas d'Allocation canadienne pour les travailleurs pour ce foyer (un tiret).
