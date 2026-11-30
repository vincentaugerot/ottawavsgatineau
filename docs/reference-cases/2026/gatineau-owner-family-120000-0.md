# Cas de référence 2026 : le foyer du mainteneur, propriétaire à Gatineau, 120 000 $ et 0 $, un enfant de 7 ans, une maison de 475 000 $, une auto de 15 000 km

Feuille de calcul du cas `gatineau-owner-family-120000-0`, écrite à la main avant le code (`docs/architecture.md`, D5). Ses valeurs attendues sont dans [`data/reference-cases/2026/gatineau-owner-family-120000-0.json`](../../../data/reference-cases/2026/gatineau-owner-family-120000-0.json), statut `captured` (relevées par un agent, à contre-vérifier par le mainteneur). Le format des cas, les enfants et leur garde, les lignes d'un couple, les lignes du transport, les lignes du propriétaire et les identifiants de ligne sont dans [`data/reference-cases/README.md`](../../../data/reference-cases/README.md). Tâche 5.19 de `docs/product/roadmap.md`, sur la décision du mainteneur du 2026-11-30 (tâche 5.17) et les données de la tâche 5.18.

## Foyer

Couple de Gatineau, mariés ou conjoints de fait qui vivent ensemble toute l'année (ni l'un ni l'autre ne vit seul), deux adultes de moins de 65 ans, propriétaires d'une maison unifamiliale existante achetée dans l'année au prix de 475 000 $, qui n'est pas leur premier logement, chauffée à l'électricité d'Hydro-Québec (locaux et eau) ; adulte 1 : un revenu d'emploi de 120 000,00 $ d'un employeur du Québec, lieu de travail à Gatineau toute l'année ; adulte 2 : aucun revenu d'emploi ni aucun autre revenu, sans employeur ni lieu de travail ; l'adulte 1 et l'enfant couvert toute l'année par l'assurance médicaments de base du régime collectif auquel il a adhéré par son employeur, l'adulte 2 par ce même régime, auquel son conjoint a adhéré ; un enfant de 7 ans au 31 décembre, sans revenu ni frais de garde ; une auto à essence de 15 000 km par an, conduite par un adulte titulaire de son permis de conduire, sans point d'inaptitude ; aucun adulte en transport en commun ; aucune autre déduction ni aucun autre crédit.

Cas des propriétaires de la tâche 5.19 : le foyer du mainteneur (décision du 2026-11-30, tâche 5.17), propriétaire d'une maison de 475 000 $, près de la médiane des maisons unifamiliales de son côté (recherche de la tâche 5.17). Aucun cas existant n'a ce revenu ni cet enfant : ses lignes d'impôt, de cotisations, de prestations et de taxes de vente suivent, avec leurs formulaires et leurs calculs, celles de [`gatineau-family-school-age-125000-0`](gatineau-family-school-age-125000-0.md), le même couple à un seul revenu, à 120 000 $ au lieu de 125 000 $ et avec un enfant de 7 ans au lieu de deux de 10 et 14 ans ; les cotisations, au maximum aux deux revenus, gardent leur montant. Ses lignes de l'auto sont celles de [`gatineau-transport-couple-55000-55000`](gatineau-transport-couple-55000-55000.md), une auto de 15 000 km et un permis (section « Auto »). Chaque ligne d'impôt, de prestations, de taxes de vente et de l'auto est aussi celle que `GET /comparisons` donne, au cent, au même foyer sans maison (`?year=2026&income=120000&secondIncome=0&child=7&car=15000`). Il ajoute les lignes de la maison (section « Maison ») et de son achat (section « À l'achat », à la fin), qui n'est pas son premier logement. Ses relevés d'oracle sont pris sur ce cas, par les parcours de le calculateur du revenu disponible du ministère des Finances du Québec, le 2026-11-30.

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
- **L'enfant.** Un enfant de 7 ans au 31 décembre 2026, sans revenu, qui vit toute l'année avec les deux adultes, sans déficience ni garde partagée. L'âge du 31 décembre décide des plafonds de la garde (moins de 7 ans à la fin de l'année pour la T778 et l'annexe C) et des montants des prestations ; il ne change pas de tranche d'âge des prestations de juillet 2026 à juin 2027 (6 à 17 ans pour l'ACE).
- **Pas de garde.** L'enfant de 7 ans va à l'école et n'est pas gardé : aucuns frais de garde, aucune déduction de la ligne 21400 ni aucun crédit pour frais de garde, ni ligne `childcare.*`.
- **Pas d'autre montant pour un enfant au Québec** : ni déduction pour frais de garde, ni montant pour enfant mineur, réservé à un enfant aux études professionnelles ou postsecondaires (tâche 2.9) ; l'aide pour les enfants passe par l'Allocation famille (ci-dessous). Les enfants sont couverts par l'assurance médicaments du régime collectif des parents.

## Adulte 1 : cotisations

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `adult-1.qpp.contributory-earnings` | Gains soumis aux cotisations de base et aux premières cotisations supplémentaires au RRQ | Annexe 8 (Québec), partie 2, ligne 7 | le moins élevé de 120 000,00 $ et 74 600,00 $, moins 3 500,00 $ = 71 100,00 $ | `quebec-payroll $.qpp.maximumPensionableEarnings`, `quebec-payroll $.qpp.basicExemption` | 71 100,00 $ |
| `adult-1.qpp.second-contributory-earnings` | Gains soumis aux deuxièmes cotisations supplémentaires au RRQ | Annexe 8 (Québec), partie 2, ligne 4 | le moins élevé de 120 000,00 $ et 85 000,00 $, moins 74 600,00 $, jamais négatif = 10 400,00 $ | `quebec-payroll $.qpp.additionalMaximumPensionableEarnings`, `quebec-payroll $.qpp.maximumPensionableEarnings` | 10 400,00 $ |
| `adult-1.qpp.base` | Cotisation de base au RRQ | Annexe 8 (Québec), partie 2, ligne 11 | 71 100,00 $ × 0,053 = 3 768,30 $ | `quebec-payroll $.qpp.baseRate` | 3 768,30 $ |
| `adult-1.qpp.first-enhancement` | Première cotisation supplémentaire au RRQ | Annexe 8 (Québec), partie 2, ligne 12 | 71 100,00 $ × 0,01 = 711,00 $ | `quebec-payroll $.qpp.firstEnhancementRate` | 711,00 $ |
| `adult-1.qpp.second-enhancement` | Deuxième cotisation supplémentaire au RRQ | Annexe 8 (Québec), partie 2, ligne 22 | 10 400,00 $ × 0,04 = 416,00 $ | `quebec-payroll $.qpp.secondEnhancementRate` | 416,00 $ |
| `adult-1.ei.insurable-earnings` | Rémunération assurable | T1, 31200 (case 24 du T4) | le moins élevé de 120 000,00 $ et 68 900,00 $ = 68 900,00 $ | `payroll $.ei.maximumInsurableEarnings` | 68 900,00 $ |
| `adult-1.ei.premium` | Cotisation de l'employé à l'assurance-emploi, au taux du Québec | T1, 31200 (case 18 du T4) | 68 900,00 $ × 0,013 = 895,70 $ | `payroll $.ei.quebecEmployeeRate` | 895,70 $ |
| `adult-1.qpip.insurable-earnings` | Gains assurables du RQAP | T1, 31205 (case 56 du T4 ; case I du relevé 1) | le moins élevé de 120 000,00 $ et 103 000,00 $ = 103 000,00 $ | `quebec-payroll $.qpip.maximumInsurableEarnings` | 103 000,00 $ |
| `adult-1.qpip.premium` | Cotisation de l'employé au RQAP | T1, 31205 (case 55 du T4 ; TP-1, ligne 97, case H du relevé 1) | 103 000,00 $ × 0,0043 = 442,90 $ | `quebec-payroll $.qpip.employeeRate` | 442,90 $ |

## Adulte 1 : impôt fédéral

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `adult-1.federal.employment-income` | Revenus d'emploi | T1, 10100 | revenu d'emploi brut, case 14 du T4 : 120 000,00 $ | aucune : lignes précédentes | 120 000,00 $ |
| `adult-1.federal.qpp-enhanced-deduction` | Déduction pour les cotisations bonifiées au RRQ | Annexe 8 (Québec), partie 2b, ligne 47 (puis T1, 22215) | `qpp.first-enhancement` 711,00 $ + `qpp.second-enhancement` 416,00 $ = 1 127,00 $ | `quebec-payroll $.qpp.federalTaxTreatment.deductionRate`, `quebec-payroll $.qpp.federalTaxTreatment.secondEnhancementDeductedShare` | 1 127,00 $ |
| `adult-1.federal.net-income` | Revenu net | T1, 23600 | 120 000,00 $ − 1 127,00 $ = 118 873,00 $ (aucune autre déduction) | aucune : lignes précédentes | 118 873,00 $ |
| `adult-1.federal.taxable-income` | Revenu imposable | T1, 26000 | ligne 23600, aucune déduction de l'étape 4 : 118 873,00 $ | aucune : lignes précédentes | 118 873,00 $ |
| `adult-1.federal.tax-on-taxable-income` | Impôt fédéral sur le revenu imposable | T1, étape 5, partie A, ligne 77 (puis 40400) | colonne 3 : constante 20 190,23 $ (impôt des tranches inférieures, 58523 × 0,14 + 58522 × 0,205 = 20190,23, au cent) + (118 873,00 $ − 117 045,00 $) × 0,26 = 475,28, arrondi à 475,28 $ ; total 20 665,51 $ | `federal $.brackets[0].rate`, `federal $.brackets[0].upTo`, `federal $.brackets[1].rate`, `federal $.brackets[1].upTo`, `federal $.brackets[2].rate`, `federal $.brackets[2].upTo` | 20 665,51 $ |
| `adult-1.federal.basic-personal-amount` | Montant personnel de base | T1, 30000 | ligne 23600 (118 873,00 $) de 181 440,00 $ ou moins : maximum 16 452,00 $ | `federal $.basicPersonalAmount.maximum`, `federal $.basicPersonalAmount.minimum`, `federal $.basicPersonalAmount.reductionStartsAbove`, `federal $.basicPersonalAmount.reductionEndsAt` | 16 452,00 $ |
| `adult-1.federal.spouse-amount` | Montant pour époux ou conjoint de fait | Annexe 5, lignes 1 à 5 (puis T1, 30300) | annexe 5, lignes 1 à 5 : 16 452,00 $ (ligne 30000 du demandeur) − revenu net du conjoint 0,00 $, jamais négatif = 16 452,00 $ | `federal $.spouseAmount.maximum`, `federal $.spouseAmount.minimum`, `federal $.basicPersonalAmount.reductionStartsAbove`, `federal $.basicPersonalAmount.reductionEndsAt` | 16 452,00 $ |
| `adult-1.federal.qpp-base-amount` | Cotisations de base au RRQ pour les revenus d'emploi | Annexe 8 (Québec), partie 2b, ligne 35 (puis T1, 30800) | cotisation de base requise : `qpp.base` = 3 768,30 $ | `quebec-payroll $.qpp.federalTaxTreatment.creditRate` | 3 768,30 $ |
| `adult-1.federal.ei-premium-amount` | Cotisations à l'assurance-emploi | T1, 31200 | case 18 du T4 : `ei.premium` = 895,70 $ | aucune : lignes précédentes | 895,70 $ |
| `adult-1.federal.qpip-premium-amount` | Cotisations au régime provincial d'assurance parentale (RPAP) | T1, 31205 | case 55 du T4 : `qpip.premium` = 442,90 $ | `quebec-payroll $.qpip.federalTaxTreatment.creditShare` | 442,90 $ |
| `adult-1.federal.canada-employment-amount` | Montant canadien pour emploi | T1, 31260 | le moins élevé de 1 501,00 $ et de la ligne 10100 (120 000,00 $) = 1 501,00 $ | `federal $.canadaEmploymentAmount` | 1 501,00 $ |
| `adult-1.federal.spouse-transfer` | Montants transférés de l'époux ou conjoint de fait | Annexe 2, lignes 1 à 13 (puis T1, 32600) | annexe 2 : aucun montant transférable du conjoint = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-1.federal.credit-amounts` | Total des montants des crédits non remboursables | T1, 33500 | 16 452,00 $ + 16 452,00 $ + 3 768,30 $ + 895,70 $ + 442,90 $ + 1 501,00 $ + 0,00 $ = 39 511,90 $ | aucune : lignes précédentes | 39 511,90 $ |
| `adult-1.federal.non-refundable-credits` | Crédits d'impôt non remboursables fédéraux | T1, 33800 (puis 35000) | 39 511,90 $ × 0,14 = 5531,666, arrondi à 5 531,67 $ | `federal $.nonRefundableCreditRate` | 5 531,67 $ |
| `adult-1.federal.basic-tax` | Impôt fédéral de base | T1, 42900 | 20 665,51 $ − 5 531,67 $, jamais négatif = 15 133,84 $ | aucune : lignes précédentes | 15 133,84 $ |
| `adult-1.federal.net-tax` | Impôt fédéral net | T1, 42000 | aucun crédit des lignes 40500 à 41800 : 15 133,84 $ | aucune : lignes précédentes | 15 133,84 $ |
| `adult-1.federal.quebec-abatement` | Abattement du Québec remboursable | T1, 44000 | 15 133,84 $ × 0,165 = 2497,0836, arrondi à 2 497,08 $ | `federal $.quebecAbatementRate` | 2 497,08 $ |

## Adulte 1 : impôt du Québec

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `adult-1.quebec.employment-income` | Revenus d'emploi | TP-1, 101 (case A du relevé 1) | case A du relevé 1 : 120 000,00 $ | aucune : lignes précédentes | 120 000,00 $ |
| `adult-1.quebec.worker-deduction` | Déduction pour travailleur | Grille de calcul 201, lignes 1 à 9 (puis TP-1, 201) | le moins élevé de 120 000,00 $ × 0,06 = 7 200,00 $ et de 1 450,00 $ = 1 450,00 $ | `quebec $.workerDeduction.rate`, `quebec $.workerDeduction.maximum` | 1 450,00 $ |
| `adult-1.quebec.qpp-deduction` | Déduction pour cotisation au RRQ | Annexe U, partie B, ligne 23 (puis TP-1, 248) | annexe U, partie B : `qpp.first-enhancement` 711,00 $ + `qpp.second-enhancement` 416,00 $ = 1 127,00 $ | `quebec-payroll $.qpp.quebecTaxTreatment.deductionRate`, `quebec-payroll $.qpp.quebecTaxTreatment.secondEnhancementDeductedShare` | 1 127,00 $ |
| `adult-1.quebec.net-income` | Revenu net | TP-1, 275 (lignes 254 et 256) | 120 000,00 $ − 1 450,00 $ − 1 127,00 $ = 117 423,00 $ | aucune : lignes précédentes | 117 423,00 $ |
| `adult-1.quebec.taxable-income` | Revenu imposable | TP-1, 299 | ligne 275, aucune déduction des lignes 276 à 297 : 117 423,00 $ | aucune : lignes précédentes | 117 423,00 $ |
| `adult-1.quebec.tax-on-taxable-income` | Impôt sur le revenu imposable | Grille de calcul 401, ligne 8 (puis TP-1, 401) | colonne 3 : constante 17 931,95 $ (impôt des tranches inférieures, 54345 × 0,14 + 54335 × 0,19 = 17931,95, au cent) + (117 423,00 $ − 108 680,00 $) × 0,24 = 2098,32, arrondi à 2 098,32 $ ; total 20 030,27 $ | `quebec $.brackets[0].rate`, `quebec $.brackets[0].upTo`, `quebec $.brackets[1].rate`, `quebec $.brackets[1].upTo`, `quebec $.brackets[2].rate`, `quebec $.brackets[2].upTo` | 20 030,27 $ |
| `adult-1.quebec.basic-personal-amount` | Montant personnel de base | TP-1, 350 (puis 359) | montant de 2026 : 18 952,00 $ | `quebec $.basicPersonalAmount` | 18 952,00 $ |
| `adult-1.quebec.living-alone-amount` | Montant pour personne vivant seule | Annexe B, partie B, ligne 20 (puis 32, 34 et TP-1, 361) | les conjoints vivent ensemble : ligne 20 nulle = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-1.quebec.credit-amounts` | Total des montants des crédits non remboursables | TP-1, 377 | 18 952,00 $ + 0,00 $ = 18 952,00 $ | aucune : lignes précédentes | 18 952,00 $ |
| `adult-1.quebec.non-refundable-credits` | Crédits d'impôt non remboursables | TP-1, 377.1 (puis 399) | 18 952,00 $ × 0,14 = 2653,28, arrondi à 2 653,28 $ | `quebec $.nonRefundableCreditRate` | 2 653,28 $ |
| `adult-1.quebec.tax-before-transfer` | Impôt avant le transfert entre conjoints | TP-1, 430 (lignes 413 et 425) | 20 030,27 $ − 2 653,28 $, sans plancher = 17 376,99 $ | aucune : lignes précédentes | 17 376,99 $ |
| `adult-1.quebec.spouse-transfer` | Crédits transférés d'un conjoint à l'autre | TP-1, 431 | crédits inutilisés reçus du conjoint, le négatif de sa ligne 430 : 2 653,28 $ | aucune : lignes précédentes | 2 653,28 $ |
| `adult-1.quebec.tax-after-credits` | Impôt après les crédits non remboursables et le transfert entre conjoints | TP-1, 432 (ligne 430 moins ligne 431) | ligne 432 : 17 376,99 $ − 2 653,28 $, jamais négatif = 14 723,71 $ | aucune : lignes précédentes | 14 723,71 $ |
| `adult-1.quebec.health-services-fund` | Cotisation au Fonds des services de santé | TP-1, 446 | aucun revenu autre qu'un revenu d'emploi (annexe F) : 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-1.quebec.drug-insurance-premium` | Cotisation au régime d'assurance médicaments du Québec | TP-1, 447 (case 449) | couvert toute l'année par un régime collectif (case 449) : 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-1.quebec.tax` | Impôt et cotisations du Québec | TP-1, 450 | 14 723,71 $ + 0,00 $ + 0,00 $ = 14 723,71 $ | aucune : lignes précédentes | 14 723,71 $ |

## Adulte 1 : total

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `adult-1.total.contributions` | Cotisations retenues (RRQ, AE et RQAP) | aucun : somme propre au simulateur | `qpp.base` 3 768,30 $ + `qpp.first-enhancement` 711,00 $ + `qpp.second-enhancement` 416,00 $ + `ei.premium` 895,70 $ + `qpip.premium` 442,90 $ = 6 233,90 $ | aucune : lignes précédentes | 6 233,90 $ |
| `adult-1.total.income-tax` | Impôt fédéral net après l'abattement et impôt du Québec | aucun : T1, 43500 moins 44000, plus TP-1, 450 | `federal.net-tax` 15 133,84 $ − `federal.quebec-abatement` 2 497,08 $ + `quebec.tax` 14 723,71 $ = 27 360,47 $ | aucune : lignes précédentes | 27 360,47 $ |
| `adult-1.total.taxes-and-contributions` | Impôts et cotisations | aucun : somme propre au simulateur | 6 233,90 $ + 27 360,47 $ = 33 594,37 $ | aucune : lignes précédentes | 33 594,37 $ |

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
| `total.income-tax` | Impôts sur le revenu du couple | aucun : somme propre au simulateur | `adult-1.total.income-tax` 27 360,47 $ + `adult-2.total.income-tax` 0,00 $ = 27 360,47 $ | aucune : lignes précédentes | 27 360,47 $ |
| `total.taxes-and-contributions` | Impôts et cotisations du couple | aucun : somme propre au simulateur | 6 233,90 $ + 27 360,47 $ = 33 594,37 $ | aucune : lignes précédentes | 33 594,37 $ |

## Impôts et cotisations

Total « impôts et cotisations » du couple : **33 594,37 $**, soit les impôts sur le revenu (27 360,47 $) et les cotisations (6 233,90 $) ; l'adulte 1 en paie 33 594,37 $, l'adulte 2 0,00 $.

## Garde des enfants

L'enfant de 7 ans n'est pas gardé : le cas n'a aucune ligne `childcare.*`, et aucune déduction pour frais de garde.

## Allocations et crédits remboursables

Les allocations et les crédits remboursables que le foyer reçoit pour la période de juillet 2026 à juin 2027, calculés sur le revenu de l'année de base pris égal à celui du cas (D6), sauf la prime au travail, celle de l'année 2026. Chaque ligne `benefits.*` est positive ou nulle, et `benefits.total` s'ajoute à ce qu'il reste : revenu d'emploi, moins `total.taxes-and-contributions` et `childcare.total`, plus `benefits.total`. Les prestations d'un couple sont celles du foyer : leurs lignes n'ont pas de préfixe d'adulte.

- **Allocation canadienne pour enfants** (ACE, `federal-benefits $.canadaChildBenefit`) : le montant maximal de chaque enfant selon son âge (moins de 6 ans ou de 6 à 17 ans), moins la réduction selon le revenu familial net rajusté et le nombre d'enfants, à deux taux au-delà de ses deux seuils ; calcul de l'ARC, sans formulaire du contribuable.
- **ACEBE d'un couple** : le montant des deux adultes et un montant par enfant de moins de 19 ans, sans supplément pour personne seule.
- **Crédit pour la solidarité** : la composante relative au logement s'augmente d'un montant par enfant (annexe D) ; le couple a le montant du conjoint dans la composante TVQ. Le foyer habitait, au 31 décembre 2025, un logement admissible, son lieu principal de résidence, avant l'achat de sa maison en 2026 : la composante logement est la même pour un propriétaire que pour un locataire (« dont le particulier ou, le cas échéant, son conjoint visé était propriétaire, locataire ou sous-locataire », dépenses fiscales de 2025, page C.29, capture `2026-11-25-finances-quebec-depenses-fiscales-2025-page-109`, tâche 5.17).
- **Prime au travail** : les taux et les seuils d'un foyer avec un enfant à charge (annexe P) ; elle est nulle pour ce revenu familial.
- **Supplément pour l'achat de fournitures scolaires** : 127 $ par enfant de 4 à 16 ans au 30 septembre, pour l'année scolaire 2026-2027, quel que soit le revenu familial (`quebec-benefits $.schoolSuppliesSupplement`) : versé en juillet 2026, il ne dépend pas des paramètres de 2027 de l'Allocation famille et a sa ligne.
- **Allocation famille : aucune ligne pour l'instant.** Ses montants de janvier à juin 2027 (`$.familyAllowance.periods[1]` de `data/2026/quebec/benefits.json`) ne sont pas publiés le 2026-11-25. Décision du mainteneur du 2026-11-25 (tâche 2.13) : le cas gagnera ses lignes de l'Allocation famille quand Finances Québec publiera les paramètres de 2027, et repassera alors à `captured`. D'ici là, `benefits.total` ne la compte pas, et le relevé de Finances Québec, qui en calcule une pour 2026, n'est pas comparé sur ce montant.
- **ACT** : aucune ligne, comme pour les foyers sans enfant de Gatineau (décision du mainteneur du 2026-11-25, tâche 2.10).
- **Versement spécial pour l'épicerie et l'énergie** : écarté, sans ligne (décision du mainteneur du 2026-11-26, `docs/product/roadmap.md`, phase 3, « Avant de créer les tâches », travail E). Le bulletin d'information 2026-4 du ministère des Finances du Québec du 25 mai 2026 (`finances-quebec-bulletin-2026-4`, autorité A, capture `2026-11-26-finances-quebec-bulletin-2026-4`, section 1, pages 3 à 7) l'instaure comme un crédit d'impôt remboursable « pour l’année d’imposition 2025 » : une aide ponctuelle, non réductible selon le revenu, de 100 $ pour une personne seule ou de 150 $ pour un couple, plus 50 $ par ménage qui a des enfants mineurs au 1er avril 2026. Sa date de versement : « à compter du 4 juin 2026, sans avoir à en faire la demande » (page 6). Ses conditions : le particulier admissible est celui « qui se qualifie à titre de particulier admissible au crédit d’impôt pour la solidarité à l’égard de la période de versement ayant commencé le 1er juillet 2025 et se terminant le 30 juin 2026 relative à l’année de référence qui a pris fin le 31 décembre 2024 » (page 4), qui devait donc, entre autres, résider au Québec à la fin de 2024, et il n'y a pas droit s'il « a cessé de résider au Québec avant le 1er avril 2026 » (page 7). Son document explicatif (`finances-quebec-bulletin-2026-4-information-complementaire`, autorité A, capture `2026-11-26-finances-quebec-bulletin-2026-4-information-complementaire`, section 1) le dit « un versement forfaitaire unique non réductible », réservé aux ménages qui bénéficient « du crédit d’impôt pour la solidarité relativement à la période de versement allant de juillet 2025 à juin 2026 ». Il ne touche donc pas la période de juillet 2026 à juin 2027 que suivent les prestations du cas (D6) : versé en juin 2026, au titre de 2025, à qui résidait au Québec à la fin de 2024, il n'est pas dû au foyer qui s'installe à Gatineau en 2026. Le calculateur de Finances Québec, qui le compte dans son année 2026, n'en donne aucun pour ce foyer (un tiret) : aucun écart avec son relevé.

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `benefits.adjusted-family-net-income` | Revenu familial net rajusté des prestations de l'ARC | aucun : revenu net de la T1 | 118 873,00 $ + 0,00 $ = 118 873,00 $ | aucune : lignes précédentes | 118 873,00 $ |
| `benefits.canada-child.base-amount` | Montant maximal de l'Allocation canadienne pour enfants (ACE), selon l'âge des enfants (familles) | aucun : calcul de l'ARC | 1 enfant de 6 à 17 ans × 6 883,00 $ = 6 883,00 $ | `federal-benefits $.canadaChildBenefit.maximumPerChild6To17` | 6 883,00 $ |
| `benefits.canada-child.reduction` | Réduction de l'ACE selon le revenu familial net rajusté et le nombre d'enfants | aucun : calcul de l'ARC | 1 enfant, revenu au-delà de 82 847,00 $ : 3 123,00 $ + (118 873,00 $ − 82 847,00 $) × 0,032 = 4 275,832 $, arrondi à 4 275,83 $ | `federal-benefits $.canadaChildBenefit.secondReductionThreshold`, `federal-benefits $.canadaChildBenefit.reductions[0].secondBaseAmount`, `federal-benefits $.canadaChildBenefit.reductions[0].secondRate` | 4 275,83 $ |
| `benefits.canada-child.benefit` | Allocation canadienne pour enfants | aucun : calcul de l'ARC | 6 883,00 $ − 4 275,83 $, jamais négatif = 2 607,17 $ | aucune : lignes précédentes | 2 607,17 $ |
| `benefits.groceries.base-amount` | Montants de base de l'ACEBE | aucun : calcul de l'ARC | 445,00 $ pour l'adulte + 445,00 $ pour le conjoint = 890,00 $ | `federal-benefits $.groceriesAndEssentialsBenefit.adultAmount`, `federal-benefits $.groceriesAndEssentialsBenefit.spouseAmount` | 890,00 $ |
| `benefits.groceries.child-amount` | Montants pour enfants de l'ACEBE (familles ; le premier enfant d'un parent seul au montant d'un conjoint) | aucun : calcul de l'ARC | 1 enfant de moins de 19 ans × 234,00 $ = 234,00 $ | `federal-benefits $.groceriesAndEssentialsBenefit.childAmount` | 234,00 $ |
| `benefits.groceries.single-supplement` | Supplément pour personne seule de l'ACEBE | aucun : calcul de l'ARC | couple : aucun supplément pour personne seule = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `benefits.groceries.reduction` | Réduction de l'ACEBE selon le revenu familial net rajusté | aucun : calcul de l'ARC | (118 873,00 $ − 46 432,00 $, nul si négatif) × 0,05 = 3 622,05 $ | `federal-benefits $.groceriesAndEssentialsBenefit.reductionThreshold`, `federal-benefits $.groceriesAndEssentialsBenefit.reductionRate` | 3 622,05 $ |
| `benefits.groceries.benefit` | Allocation canadienne pour l'épicerie et les besoins essentiels (ACEBE) | aucun : calcul de l'ARC | 890,00 $ + 234,00 $ + 0,00 $ − 3 622,05 $, jamais négatif = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `benefits.quebec-family-income` | Revenu familial du Québec | Annexe P, partie C, ligne 54 | 117 423,00 $ + 0,00 $ = 117 423,00 $ | aucune : lignes précédentes | 117 423,00 $ |
| `benefits.solidarity.qst-component` | Composante relative à la TVQ du crédit pour solidarité | Annexe D, partie B, ligne 40 | 363,00 $ + 363,00 $ pour le conjoint = 726,00 $ | `quebec-benefits $.solidarityCredit.qstComponent.baseAmount`, `quebec-benefits $.solidarityCredit.qstComponent.spouseAmount` | 726,00 $ |
| `benefits.solidarity.housing-component` | Composante relative au logement du crédit pour solidarité | Annexe D, partie A, lignes 32 et 33 | 906,00 $ + 1 enfant × 158,00 $ = 1 064,00 $ | `quebec-benefits $.solidarityCredit.housingComponent.coupleAmount`, `quebec-benefits $.solidarityCredit.housingComponent.amountPerChild` | 1 064,00 $ |
| `benefits.solidarity.reduction` | Réduction du crédit pour solidarité selon le revenu familial | aucun : calcul de Revenu Québec | (117 423,00 $ − 43 195,00 $, nul si négatif) × 0,06 = 4 453,68 $ | `quebec-benefits $.solidarityCredit.reductionThreshold`, `quebec-benefits $.solidarityCredit.reductionRate` | 4 453,68 $ |
| `benefits.solidarity.credit` | Crédit d'impôt pour solidarité | aucun : calcul de Revenu Québec | 726,00 $ + 1 064,00 $ − 4 453,68 $, sans descendre sous la composante TVQ seule réduite à 0,03 (0,00 $) = 0,00 $ | `quebec-benefits $.solidarityCredit.singleComponentReductionRate` | 0,00 $ |
| `benefits.work-premium.work-income` | Revenu de travail de la prime au travail | Annexe P, partie A, lignes 29 et 49 (puis partie E, ligne 64) | 120 000,00 $ + 0,00 $ = 120 000,00 $ | aucune : lignes précédentes | 120 000,00 $ |
| `benefits.work-premium.before-reduction` | Prime au travail avant la réduction | Annexe P, partie E, lignes 64 à 76 | (le moins élevé de 120 000,00 $ et de 19 828,00 $, moins 3 600,00 $) × 0,25 (taux avec un enfant à charge) = 4 057,00 $ | `quebec-benefits $.workPremium.couple.reductionThreshold`, `quebec-benefits $.workPremium.couple.workIncomeExclusion`, `quebec-benefits $.workPremium.couple.rateWithChild` | 4 057,00 $ |
| `benefits.work-premium.reduction` | Réduction de la prime au travail selon le revenu familial | Annexe P, partie E, lignes 78 à 83 | (117 423,00 $ − 19 828,00 $, nul si négatif) × 0,1 = 9 759,50 $ | `quebec-benefits $.workPremium.couple.reductionThreshold`, `quebec-benefits $.workPremium.reductionRate` | 9 759,50 $ |
| `benefits.work-premium.credit` | Crédit d'impôt relatif à la prime au travail | Annexe P, partie E, ligne 84 (puis 87, 89 et 90 ; TP-1, ligne 456) | 4 057,00 $ − 9 759,50 $, jamais négatif = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `benefits.school-supplies` | Supplément pour l'achat de fournitures scolaires (familles, enfants de 4 à 16 ans) | aucun : calcul de Retraite Québec | 1 enfant de 4 à 16 ans au 30 septembre 2026 × 127,00 $ = 127,00 $ | `quebec-benefits $.schoolSuppliesSupplement.amount`, `quebec-benefits $.schoolSuppliesSupplement.minimumAge`, `quebec-benefits $.schoolSuppliesSupplement.maximumAge`, `quebec-benefits $.schoolSuppliesSupplement.ageDate.month`, `quebec-benefits $.schoolSuppliesSupplement.ageDate.day` | 127,00 $ |
| `benefits.total` | Allocations et crédits remboursables reçus | aucun : somme propre au simulateur | 2 607,17 $ + 0,00 $ + 0,00 $ + 0,00 $ + 127,00 $ = 2 734,17 $ | aucune : lignes précédentes | 2 734,17 $ |

## Relevés d'oracle

Chaque relevé compare les montants d'un oracle aux lignes du cas (`data/reference-cases/README.md`, « Relevés d'oracle ») : le montant de l'oracle sans son signe, le montant attendu (les lignes du cas qu'il couvre, la somme de celles qu'il ajoute moins celles qu'il retranche) et l'écart, oracle moins feuille. Un écart d'au plus un dollar est l'arrondi de l'oracle ou de ses versements ; chaque écart de plus d'un dollar a son explication sous le tableau. Les lignes qui composent un montant comparé (revenus, montants de base, réductions) sont couvertes par la comparaison de ce montant.

### Calculateur du revenu disponible du ministère des Finances du Québec

Calcul de votre revenu disponible 2025 et 2026 du ministère des Finances du Québec (`finances-quebec-calculateur-revenu-disponible`, autorité A, mis à jour le 18 juin 2026), colonne 2026, capture `2026-11-30-finances-quebec-revenu-disponible-gatineau-owner-family-120000-0`, prise par le parcours `finances-quebec-revenu-disponible` de `tools/capture` (version 0.10.0) : « Couple », revenus de 120 000,00 $ et 0,00 $, chaque adulte de 40 ans, un enfant : un enfant de 7 ans, 0 $ de frais, place « Subventionné ». Le calculateur prend des dollars entiers, au plus 15 000 $ de frais par enfant (le parcours saisit les frais de la feuille arrondis au dollar ; pour une place subventionnée, sa part de `childcare.fees`) ; il calcule le foyer entier, arrondit au dollar, affiche les impôts et les cotisations en négatif, ne demande pas le lieu de travail et suppose le régime public d'assurance médicaments.

| Montant de l'oracle | Lignes du cas | Oracle | Feuille | Écart |
|---|---|---|---|---|
| Régime fiscal du Québec : Impôt sur le revenu des particuliers, 2026 | `adult-1.quebec.tax-after-credits` + `adult-2.quebec.tax-after-credits` | 14 724,00 $ | 14 723,71 $ | +0,29 $ |
| Fonds des services de santé, 2026 | `adult-1.quebec.health-services-fund` + `adult-2.quebec.health-services-fund` | 0,00 $ | 0,00 $ | 0,00 $ |
| Régime d’assurance médicaments du Québec, 2026 (1) | `adult-1.quebec.drug-insurance-premium` + `adult-2.quebec.drug-insurance-premium` | 1 532,00 $ | 0,00 $ | +1 532,00 $ |
| Régime fiscal fédéral : Impôt sur le revenu des particuliers, 2026 | `adult-1.federal.net-tax` + `adult-2.federal.net-tax` − `adult-1.federal.quebec-abatement` − `adult-2.federal.quebec-abatement` | 12 637,00 $ | 12 636,76 $ | +0,24 $ |
| Impôt sur le revenu des particuliers, du Québec et fédéral, 2026 | `total.income-tax` | 27 361,00 $ | 27 360,47 $ | +0,53 $ |
| Régime de rentes du Québec (RRQ), 2026 | `adult-1.qpp.base` + `adult-1.qpp.first-enhancement` + `adult-1.qpp.second-enhancement` + `adult-2.qpp.base` + `adult-2.qpp.first-enhancement` + `adult-2.qpp.second-enhancement` | 4 895,00 $ | 4 895,30 $ | −0,30 $ |
| Assurance-emploi, 2026 | `adult-1.ei.premium` + `adult-2.ei.premium` | 896,00 $ | 895,70 $ | +0,30 $ |
| Régime québécois d’assurance parentale (RQAP), 2026 | `adult-1.qpip.premium` + `adult-2.qpip.premium` | 443,00 $ | 442,90 $ | +0,10 $ |
| Régime de rentes du Québec, assurance-emploi et RQAP, 2026 | `total.contributions` | 6 234,00 $ | 6 233,90 $ | +0,10 $ |
| Allocation canadienne pour l’épicerie et les besoins essentiels, 2026 | `benefits.groceries.benefit` | 0,00 $ | 0,00 $ | 0,00 $ |
| Crédit pour la solidarité, 2026 | `benefits.solidarity.credit` | 0,00 $ | 0,00 $ | 0,00 $ |
| Prime au travail, 2026 | `benefits.work-premium.credit` | 0,00 $ | 0,00 $ | 0,00 $ |
| Allocation canadienne pour enfants, 2026 | `benefits.canada-child.benefit` | 2 607,00 $ | 2 607,17 $ | −0,17 $ |
| Supplément pour l’achat de fournitures scolaires, 2026 | `benefits.school-supplies` | 127,00 $ | 127,00 $ | 0,00 $ |

(1) Le calculateur compte la prime du régime public d'assurance médicaments (1 532,00 $ pour les deux adultes), alors que le cas suppose l'assurance médicaments de base d'un régime collectif toute l'année, chaque adulte par le régime collectif auquel il a adhéré par son employeur (numéro 14 à la case 449 de la TP-1), hypothèse des tâches 2.7 et 2.13 qui reprend la décision du mainteneur du 2026-11-24 (tâche 1.10) : une hypothèse différente, la ligne 447 de la TP-1 nulle dans la feuille. Le calculateur n'a pas d'option pour un régime collectif, et ses enfants y sont couverts sans prime.

Le calculateur compte aussi une Allocation famille de 3 655,00 $ pour 2026, que le cas n'a pas encore (ci-dessus, décision du mainteneur du 2026-11-25), et un versement spécial pour l'épicerie et l'énergie nul (un tiret), écarté ci-dessus : aucune ligne à comparer, aucun écart. Il ne compte pas d'Allocation canadienne pour les travailleurs pour ce foyer (un tiret).

## Maison

Partie ajoutée par la tâche 5.19, sur la décision du mainteneur du 2026-11-30 (tâche 5.17) et les données de la tâche 5.18 : ce que la maison du foyer lui coûte dans l'année civile 2026, à la place du loyer, en deux postes, l'impôt foncier et les services municipaux (`property.total`) et l'électricité et le chauffage de la maison (`housing.energy`, la facture d'Hydro-Québec de l'année, taxes comprises). Ses lignes sont du signe des lignes payées : elles se retranchent de ce qu'il reste au foyer. Elles sont celles du foyer, sans préfixe d'adulte (`data/reference-cases/README.md`, « Lignes du propriétaire »). Aucune ne suit un formulaire : chacune suit le règlement, le tarif ou la source que sa colonne « Formulaire » nomme.

### Données et hypothèses

Les données : `data/2026/gatineau/property-tax.json` (préfixe `property-tax`), `data/2026/quebec/school-tax.json` (`school-tax`), `data/2026/gatineau/energy-use.json` (`energy-use`), `data/2026/gatineau/electricity.json` (`electricity`), `data/2026/federal/sales-tax.json` (`federal-sales-tax`) et `data/2026/quebec/sales-tax.json` (`quebec-sales-tax`), tâches 3.2, 3.3 et 5.18. La colonne « Données » donne le chemin JSON de chaque valeur dans le fichier que son préfixe nomme.

- **Le prix** (décision 5) : celui que le foyer donne, 475 000 $, une maison unifamiliale existante, sans prix par défaut ni par quartier. Le cas compte une année entière de la maison, l'année type du propriétaire : l'impôt foncier et les factures de janvier à décembre 2026, comme le loyer d'un locataire.
- **Ce qui n'est pas compté** (décision 4, complément de D11 du 2026-11-30) : l'hypothèque, ses intérêts et la mise de fonds ; l'assurance habitation, dont aucun organisme public ne publie la prime d'un propriétaire par province ; l'entretien de la maison.
- **La valeur au rôle** (décision 1, source `mamh-proportions-medianes`, autorité A, interprétation 1 pour le facteur) : le rôle d'évaluation de Gatineau de 2024 à 2026 est au marché du 1er juillet 2022 (interprétation 2, la règle des dix-huit mois) ; le facteur comparatif du rôle pour 2026, 1,02, ramène une valeur au rôle au marché de 2026. La feuille prend la valeur au rôle d'une maison vendue à son prix : prix ÷ 1,02, arrondi une fois au cent, la moitié vers le haut (interprétation 2 de la décision : le prix du foyer pris pour la valeur marchande de 2026).
- **Les taxes de la Ville** (règlement 994-2025, autorité A) : la taxe foncière générale au taux de base de la catégorie résidentielle, 5,224 $ par 1 000 $ d'évaluation, sans les taux par unité de voisinage, les taxes de secteur ni les compensations d'un secteur, que la décision écarte (interprétation 3 : le taux de base pris pour toute maison) ; les taxes spéciales du transport en commun (1,417 $) et du service de la dette (0,830 $) ; la compensation des matières résiduelles d'un logement, 178,83 $. L'eau et les égouts sont dans la taxe générale : aucune facture d'eau.
- **La taxe scolaire** (Loi sur l'instruction publique, autorité A) : sur la valeur uniformisée (la valeur au rôle × 1,00, le facteur de la première année du rôle, interprétation 3) moins l'exemption de 25 000 $, au taux de chaque année scolaire, du 1er juillet au 30 juin : 0,08423 $ par 100 $ en 2025-2026, puis 0,07899 $ en 2026-2027. L'année civile en compte la moitié à chaque taux (six mois chacun).
- **L'énergie de la maison** (décision 3) : celle de la maison unifamiliale moyenne du Québec en 2023 (`energy-use $.houseAverage`, RNCan, Base de données complète sur la consommation d'énergie, autorité B, interprétation 2), toutes sources d'énergie, la même pour toute maison, chauffée à l'électricité d'Hydro-Québec, le mode qui l'emporte dans les maisons du Québec (70,9 % de leur énergie, tableaux de RNCan), le bois compté comme électricité (décision 3) : toute l'énergie de la maison passe par la facture au tarif D.
- **Le tarif D**, ses périodes d'effet (avant et après le 1er avril 2026), la consommation répartie uniformément dans l'année et l'arrondi : ceux des logements de la tâche 3.3, que la feuille de [`gatineau-transport-couple-55000-55000`](gatineau-transport-couple-55000-55000.md) détaille (section « Logement »). La consommation d'une maison dépasse chaque jour les 40 kWh du premier prix : le reste de l'énergie est au second prix.
- **Arrondi** : chaque ligne est la somme des montants exacts de l'année (mois par mois ou jour par jour, période d'effet par période d'effet), arrondie une fois au cent, la moitié vers le haut ; une taxe s'applique à la somme des lignes arrondies qui la précèdent, et chaque total est la somme de ses lignes.

### Impôt foncier et services municipaux

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `property.assessed-value` | Valeur de la maison au rôle d'évaluation | aucun : facteur comparatif du rôle de Gatineau publié par le MAMH | prix de la maison 475 000,00 $ ÷ 1,02 (le facteur comparatif de Gatineau pour 2026) = 465 686,2745 $, arrondi à 465 686,27 $ | `property-tax $.comparativeFactor` | 465 686,27 $ |
| `property.municipal-tax` | Taxe foncière générale résidentielle, au taux de base | aucun : règlement 994-2025 de la Ville de Gatineau | 465 686,27 $ × 0,005224 (5,224 $ par 1 000 $ d'évaluation) = 2 432,7451 $, arrondi à 2 432,75 $ | `property-tax $.baseRate` | 2 432,75 $ |
| `property.transit-tax` | Taxe foncière spéciale du transport en commun | aucun : règlement 994-2025 de la Ville de Gatineau | 465 686,27 $ × 0,001417 (1,417 $ par 1 000 $ d'évaluation) = 659,8774 $, arrondi à 659,88 $ | `property-tax $.transitRate` | 659,88 $ |
| `property.debt-tax` | Taxe foncière spéciale du service de la dette | aucun : règlement 994-2025 de la Ville de Gatineau | 465 686,27 $ × 0,00083 (0,830 $ par 1 000 $ d'évaluation) = 386,5196 $, arrondi à 386,52 $ | `property-tax $.debtRate` | 386,52 $ |
| `property.school-tax` | Taxe scolaire, la moitié de l'année au taux de chaque année scolaire | aucun : Loi sur l'instruction publique et taux fixé par le gouvernement du Québec | valeur uniformisée 465 686,27 $ × 1,00 − 25 000,00 $ = 440 686,27 $ ; janvier à juin (6 mois), année scolaire 2025-2026 : 440 686,27 $ × 0,0008423 × 6 ÷ 12 = 185,5950 $ ; juillet à décembre (6 mois), année scolaire 2026-2027 : 440 686,27 $ × 0,0007899 × 6 ÷ 12 = 174,0490 $ ; total 359,6441 $, arrondi à 359,64 $ | `property-tax $.schoolComparativeFactor`, `school-tax $.exemption`, `school-tax $.periods[0].rate`, `school-tax $.periods[1].rate` | 359,64 $ |
| `property.waste` | Compensation pour la gestion des matières résiduelles | aucun : règlement 994-2025 de la Ville de Gatineau | compensation annuelle d'un logement : 178,83 $ | `property-tax $.residualMaterialsCharge` | 178,83 $ |
| `property.total` | Impôt foncier et services municipaux de l'année | aucun : somme propre au simulateur | `property.municipal-tax` 2 432,75 $ + `property.transit-tax` 659,88 $ + `property.debt-tax` 386,52 $ + `property.school-tax` 359,64 $ + `property.waste` 178,83 $ = 4 017,62 $ | aucune : lignes précédentes | 4 017,62 $ |

### Électricité et chauffage

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `electricity.access-fee` | Frais d'accès au réseau du tarif D | aucun : tarif D d'Hydro-Québec | 365 jours × 0,46154 $ (le même aux deux périodes) = 168,46210 $, arrondi à 168,46 $ | `electricity $.periods[0].dailyAccessFee`, `electricity $.periods[1].dailyAccessFee` | 168,46 $ |
| `electricity.first-block` | Énergie jusqu'à 40 kWh par jour | aucun : tarif D d'Hydro-Québec | consommation de l'année : 67,01 + 15,16 + 16,9 + 5,96 + 4,22 = 109,25 GJ × 1 000 ÷ 3,6 = 30 347,2222 kWh, soit 83,1431 kWh par jour sur 365 jours, au-delà des 40 kWh par jour : 40 kWh par jour au premier prix ; 90 jours × 40 kWh × 0,06905 $ = 248,58 $ + 275 jours × 40 kWh × 0,07065 $ = 777,15 $ = 1 025,73 $ | `electricity $.firstBlockDailyKwh`, `electricity $.periods[0].firstBlockPrice`, `electricity $.periods[1].firstBlockPrice`, `energy-use $.houseAverage.appliances`, `energy-use $.houseAverage.lighting`, `energy-use $.houseAverage.spaceCooling`, `energy-use $.houseAverage.spaceHeating`, `energy-use $.houseAverage.waterHeating` | 1 025,73 $ |
| `electricity.remaining-energy` | Reste de l'énergie | aucun : tarif D d'Hydro-Québec | 43,1431 kWh par jour au-delà des 40 kWh ; 90 jours × 43,1431 kWh × 0,10652 $ = 413,6040 $ + 275 jours × 43,1431 kWh × 0,11142 $ = 1 321,9254 $ ; total 1 735,5294 $, arrondi à 1 735,53 $ | `electricity $.firstBlockDailyKwh`, `electricity $.periods[0].remainingPrice`, `electricity $.periods[1].remainingPrice`, `energy-use $.houseAverage.appliances`, `energy-use $.houseAverage.lighting`, `energy-use $.houseAverage.spaceCooling`, `energy-use $.houseAverage.spaceHeating`, `energy-use $.houseAverage.waterHeating` | 1 735,53 $ |
| `electricity.gst` | TPS sur la facture d'électricité | aucun : taux de l'ARC | (168,46 $ + 1 025,73 $ + 1 735,53 $ = 2 929,72 $) × 0,05 = 146,4860 $, arrondi à 146,49 $ | `federal-sales-tax $.gstRate` | 146,49 $ |
| `electricity.qst` | TVQ sur la facture d'électricité | aucun : taux cité par l'ARC | 2 929,72 $ × 0,09975 = 292,239570 $, arrondi à 292,24 $ | `quebec-sales-tax $.qstRate` | 292,24 $ |
| `electricity.total` | Facture d'électricité de l'année, taxes comprises | aucun : somme propre au simulateur | 2 929,72 $ + 146,49 $ + 292,24 $ = 3 368,45 $ | aucune : lignes précédentes | 3 368,45 $ |
| `housing.energy` | Électricité et chauffage | aucun : somme propre au simulateur | `electricity.total` 3 368,45 $, sans autre facture d'énergie = 3 368,45 $ | aucune : lignes précédentes | 3 368,45 $ |

### Relevés d'oracle de la maison

Aucune ligne de la maison n'a d'oracle en ligne, et chacune se vérifie par cette feuille et les citations de ses données :

- **L'impôt foncier** : ni Gatineau ni le MAMH n'ont de calculateur de la taxe foncière (l'outil « Où vont mes taxes? » de Gatineau ne prend aucune valeur, recherche de la tâche 5.17). Les taux du règlement 994-2025 et de la taxe scolaire se lisent dans leurs captures.
- **L'électricité** : Hydro-Québec n'a pas de calculateur de facture qui prenne une consommation sans l'adresse d'un client (relevé de la tâche 3.3).

## Taxes de vente

Partie reprise de la feuille de [`gatineau-family-school-age-125000-0`](gatineau-family-school-age-125000-0.md) (tâche 3.8) : les taxes de vente que le foyer paie dans l'année sur un panier de consommation estimé, le même des deux côtés de la rivière, selon la méthode de [`docs/methods/panier.md`](../../methods/panier.md) (décision du mainteneur du 2026-11-26 : ses huit recommandations, retenues telles quelles). À Gatineau, la TPS et la TVQ (`sales-tax.gst`, `sales-tax.qst`). Ses lignes sont du signe des lignes payées : `sales-tax.total` se retranche de ce qu'il reste au foyer. Elles sont celles du foyer, sans préfixe d'adulte (`data/reference-cases/README.md`, « Lignes des taxes de vente »). Aucune ne suit un formulaire : aucun formulaire du contribuable ne calcule une taxe de vente, et la méthode écrit chaque règle.

### Données et hypothèses

Les données : `data/2026/federal/household-spending.json` (préfixe `household-spending`, le panier, tâche 3.7), `data/2026/federal/sales-tax.json` (`federal-sales-tax`), `data/2026/ontario/sales-tax.json` (`ontario-sales-tax`) et `data/2026/quebec/sales-tax.json` (`quebec-sales-tax`). La colonne « Données » donne le chemin JSON de chaque valeur dans le fichier que son préfixe nomme.

- **Le revenu qui situe le foyer** (méthode, section 4) : le revenu d'emploi brut de ses adultes, 120 000,00 $ + 0,00 $ = 120 000,00 $, le même des deux côtés, sans ses prestations (hypothèse affichée) ; ramené en dollars de 2023 par l'IPC d'ensemble du Canada, moyenne annuelle, de 2023 (157,1) à 2025 (164,2), la dernière année complète publiée (décision 7) : `sales-tax.reference-income`, arrondi au cent.
- **La position dans les quintiles** (décision 3) : le revenu moyen de chaque quintile de l'Enquête canadienne sur le revenu (tableau 11-10-0192-01, familles économiques et personnes hors famille économique, Canada, 2023), la moyenne de ses deux déciles, en dollars de 2024, ramené en dollars de 2023 par l'IPC (157,1 ÷ 160,9), sans arrondi : 22 456,81 $, 51 650,65 $, 83 920,11 $, 129 761,28 $, 263 086,36 $ (affichés au cent). L'unité de l'ECR, la famille économique, n'est pas celle de l'EDM, le ménage (interprétation 3, méthode, section 4).
- **L'interpolation** : 114 811,21 $ se situe entre le revenu moyen du troisième quintile (83 920,11 $) et celui du quatrième quintile (129 761,28 $) ; le poids du second est (114 811,21 $ − 83 920,11 $) ÷ (129 761,28 $ − 83 920,11 $) = 0,673872 (affiché à six décimales, jamais arrondi dans le calcul). Chaque catégorie vaut sa dépense du troisième quintile plus 0,673872 fois l'écart jusqu'à celle du quatrième quintile (Enquête sur les dépenses des ménages de 2023, tableau 11-10-0223-01, Canada, autorité B).
- **La composition** (décision 4 (a)) : un couple avec enfants (un enfant de 7 ans) ; les vêtements pour enfants et les jouets sont ceux des « Couples avec enfants » du Canada (tableau 11-10-0224-01 : 762 $ et 313 $), à la place de ceux d'un quintile où les deux sont publiés ; les jouets du deuxième et du quatrième quintiles, supprimés (`F`), restent dans le matériel de loisirs, et ne se remplacent pas (méthode, section 7, règles 2 et 3). Le nombre d'enfants ne change rien (hypothèse affichée). et la remise de l'Ontario se règle par la taille du vêtement, pas par l'âge (interprétation 3 de la catégorie).
- **Les aliments achetés au magasin** (décision 4 (b)) : seule leur part taxable entre dans le panier, les boissons gazeuses sucrées, les confiseries et les croustilles du tableau 11-10-0125-01, tous ménages du Canada : 136 $ + 119 $ + 80 $ + 64 $ + 9 $ + 123 $ = 531 $ sur 8 579 $, soit 0,061895 (interprétation 2), appliquée à la dépense de chaque quintile ; le reste est détaxé des deux côtés.
- **Ce que le panier écarte** (méthode, section 3) : le loyer, l'électricité et le chauffage, la garde, tout le transport privé, le transport en commun, les voyages, les impôts et cotisations, l'assurance-vie et les dons ; et chaque catégorie détaxée ou exonérée des deux côtés (méthode, section 6), dont les primes d'assurance et l'immatriculation des véhicules récréatifs, retranchées de leur catégorie mère.
- **Les traitements** (méthode, section 6) : au taux général, la TVH de 13 % à Ottawa, la TPS de 5 % et la TVQ de 9,975 % à Gatineau ; les vêtements pour enfants, avec la remise de la partie provinciale de 8 % de la TVH à Ottawa (5 %), et la TPS et la TVQ à Gatineau ; les livres, avec la même remise à Ottawa, et la TPS seule à Gatineau (la TVQ ne s'y applique pas) ; les autres articles en papier (le papier hygiénique et les mouchoirs), sans TVQ à partir du 15 juillet 2026 : la TVQ s'y applique 195 jours sur 365 (du 1er janvier au 14 juillet).
- **Ce que la méthode suppose** (section 8, hypothèses du poste) : le panier d'un ménage moyen du Canada au même revenu, le même des deux côtés, tout acheté dans la province de résidence ; les dépenses de 2023 indexées par l'IPC d'ensemble, en dollars de 2025.
- **Arrondi** : le revenu de référence arrondi au cent ; chaque catégorie, interpolée sans arrondi ; chaque ligne du panier, la somme exacte des catégories de son traitement en dollars de 2023, multipliée par l'IPC (164,2 ÷ 157,1) et arrondie une fois au cent, la moitié vers le haut ; chaque taxe sur les lignes arrondies du panier, arrondie une fois au cent sur l'année (méthode, section 7, règle 5). Une vraie caisse arrondit la taxe de chaque achat : l'écart se compte en cents.

### Le panier

La dépense de chaque catégorie retenue dans les deux quintiles qui encadrent le foyer, puis celle du foyer, interpolée au poids 0,673872, en dollars de 2023 (affichée au cent) :

| Catégorie de l'EDM | Traitement | Troisième quintile | Quatrième quintile | Dépense du foyer (dollars de 2023) |
|---|---|---|---|---|
| Part taxable des aliments achetés au magasin (`taxableStoreFood`) | au taux général | 7 904 $ × 0,061895 | 10 063 $ × 0,061895 | 579,27 $ |
| Aliments achetés au restaurant (`restaurantFood`) | au taux général | 3 213 $ | 3 583 $ | 3 462,33 $ |
| Communications (`communications`) | au taux général | 3 502 $ | 3 886 $ | 3 760,77 $ |
| Aide domestique et autres services d'entretien ménager (sauf les services de garde) (`domesticHelp`) | au taux général | 107 $ | 158 $ | 141,37 $ |
| Dépenses pour les animaux domestiques (`pets`) | au taux général | 707 $ | 899 $ | 836,38 $ |
| Produits et équipement de nettoyage (`cleaningProducts`) | au taux général | 231 $ | 287 $ | 268,74 $ |
| Papeterie (sauf les fournitures scolaires) (`stationery`) | au taux général | 75 $ | 115 $ | 101,95 $ |
| Autres articles en papier (`otherPaperArticles`) | autres articles en papier | 177 $ | 266 $ | 236,97 $ |
| Articles en plastique et en aluminium (`plasticAndFoilArticles`) | au taux général | 51 $ | 84 $ | 73,24 $ |
| Fournitures et services de jardinage (`gardening`) | au taux général | 281 $ | 625 $ | 512,81 $ |
| Autres accessoires pour la maison (`otherHouseAccessories`) | au taux général | 214 $ | 113 $ | 145,94 $ |
| Ameublement et équipement ménagers (`furnishingsAndEquipment`) | au taux général | 3 162 $ | 3 975 $ | 3 709,86 $ |
| Vêtements et accessoires (`clothingAndAccessories`) | au taux général | 2 661 $ − 269 $ = 2 392 $ | 3 158 $ − 412 $ = 2 746 $ | 2 630,55 $ |
| Vêtements pour enfants (enfants âgés de moins de 14 ans) (`childrensClothing`) | vêtements pour enfants | 762 $ (type de ménage) | 762 $ (type de ménage) | 762,00 $ |
| Taxi (inclut les pourboires) (`taxi`) | au taux général | 72 $ | 66 $ | 67,96 $ |
| Autres moyens de transport locaux (`otherLocalTransport`) | au taux général | 43 $ | 53 $ | 49,74 $ |
| Services de transport entre particuliers (`ridesharing`) | au taux général | 111 $ | 152 $ | 138,63 $ |
| Services de déménagement et d'entreposage (`moving`) | au taux général | 136 $ | 119 $ | 124,54 $ |
| Médicaments, produits pharmaceutiques, articles et équipement pour soins de santé sans ordonnance (`nonPrescriptionHealthProducts`) | au taux général | 673 $ | 626 $ | 641,33 $ |
| Soins personnels (`personalCare`) | au taux général | 1 672 $ | 2 218 $ | 2 039,93 $ |
| Matériel de loisirs et services connexes (`recreationEquipment`) | au taux général | 1 362 $ − 131 $ = 1 231 $ | 1 663 $ | 1 522,11 $ |
| Jouets pour enfants (`toys`) | au taux général | 313 $ (type de ménage) | supprimée (F) : dans la catégorie mère | 102,08 $ |
| Matériel et services de divertissement au foyer (`homeEntertainment`) | au taux général | 292 $ | 355 $ | 334,45 $ |
| Divertissement (`entertainment`) | au taux général | 837 $ | 958 $ | 918,54 $ |
| Fréquentation d'établissements récréatifs et frais pour autres activités récréatives (`recreationFacilities`) | au taux général | 341 $ | 602 $ | 516,88 $ |
| Autres services récréatifs (`otherRecreationServices`) | au taux général | 93 $ | 130 $ | 117,93 $ |
| Véhicules récréatifs et services connexes (`recreationalVehicles`) | au taux général | 697 $ − 51 $ − 23 $ = 623 $ | 1 405 $ − 69 $ − 23 $ = 1 313 $ | 1 087,97 $ |
| Cours et leçons d’intérêt personnel (sauf les cours de conduite) (`personalInterestCourses`) | au taux général | 170 $ | 277 $ | 242,10 $ |
| Manuels et fournitures scolaires (`textbooksAndSupplies`) | au taux général | 127 $ | 149 $ | 141,83 $ |
| Matériel de lecture et autres imprimés (`readingMaterials`) | au taux général | 169 $ − 104 $ = 65 $ | 261 $ − 138 $ = 123 $ | 104,08 $ |
| Livres et livres numériques (sauf les manuels scolaires) (`books`) | livres | 104 $ | 138 $ | 126,91 $ |
| Produits de tabac, boissons alcoolisées et cannabis pour usage non-thérapeutique (`tobaccoAlcoholCannabis`) | au taux général | 1 812 $ | 1 952 $ | 1 906,34 $ |
| Honoraires d'avocat et de notaire non reliés au logement (`legalFees`) | au taux général | 174 $ | 184 $ | 180,74 $ |
| Contributions et cotisations à des clubs sociaux et d'autres organisations (`socialClubs`) | au taux général | 53 $ | 66 $ | 61,76 $ |
| Services funéraires (`funeralServices`) | au taux général | 230 $ | 174 $ | 192,26 $ |
| Adhésion aux magasins de gros/magasins de détails (`warehouseMemberships`) | au taux général | 114 $ | 151 $ | 138,93 $ |

### Lignes

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `sales-tax.reference-income` | Revenu du foyer qui situe son panier, en dollars de 2023 | aucun : méthode du panier (`docs/methods/panier.md`) | 120 000,00 $ × 157,1 ÷ 164,2 = 114 811,2058 $, arrondi à 114 811,21 $ | `household-spending $.consumerPriceIndex[0].index`, `household-spending $.consumerPriceIndex[2].index` | 114 811,21 $ |
| `sales-tax.basket.general` | Panier au taux général des deux côtés | aucun : méthode du panier (`docs/methods/panier.md`) | somme des 33 catégories de ce traitement du tableau du panier, 26 853,36 $ (dollars de 2023) × 164,2 ÷ 157,1 = 28 066,9788 $, arrondi à 28 066,98 $ | `household-spending` : `$.consumerPriceIndex[0].index`, `$.consumerPriceIndex[1].index`, `$.consumerPriceIndex[2].index`, `$.incomeDeciles[4].meanIncome`, `$.incomeDeciles[5].meanIncome`, `$.incomeDeciles[6].meanIncome`, `$.incomeDeciles[7].meanIncome`, `$.householdTypes.coupleWithChildren.toys`, `$.quintiles[2]` et `$.quintiles[3]` (chaque catégorie de ce traitement dans le tableau du panier), `$.storeFood.total` et ses six catégories taxables ; `federal-sales-tax $.taxableStoreFood` (ses six catégories) | 28 066,98 $ |
| `sales-tax.basket.childrens-clothing` | Vêtements pour enfants du panier | aucun : méthode du panier (`docs/methods/panier.md`) | la catégorie de ce traitement du tableau du panier, 762,00 $ (dollars de 2023) × 164,2 ÷ 157,1 = 796,44 $, arrondi à 796,44 $ | `household-spending` : `$.consumerPriceIndex[0].index`, `$.consumerPriceIndex[1].index`, `$.consumerPriceIndex[2].index`, `$.incomeDeciles[4].meanIncome`, `$.incomeDeciles[5].meanIncome`, `$.incomeDeciles[6].meanIncome`, `$.incomeDeciles[7].meanIncome`, `$.householdTypes.coupleWithChildren.childrensClothing` | 796,44 $ |
| `sales-tax.basket.books` | Livres du panier | aucun : méthode du panier (`docs/methods/panier.md`) | la catégorie de ce traitement du tableau du panier, 126,91 $ (dollars de 2023) × 164,2 ÷ 157,1 = 132,6473 $, arrondi à 132,65 $ | `household-spending` : `$.consumerPriceIndex[0].index`, `$.consumerPriceIndex[1].index`, `$.consumerPriceIndex[2].index`, `$.incomeDeciles[4].meanIncome`, `$.incomeDeciles[5].meanIncome`, `$.incomeDeciles[6].meanIncome`, `$.incomeDeciles[7].meanIncome`, `$.quintiles[2]` et `$.quintiles[3]` (chaque catégorie de ce traitement dans le tableau du panier) | 132,65 $ |
| `sales-tax.basket.other-paper-articles` | Autres articles en papier du panier | aucun : méthode du panier (`docs/methods/panier.md`) | la catégorie de ce traitement du tableau du panier, 236,97 $ (dollars de 2023) × 164,2 ÷ 157,1 = 247,6845 $, arrondi à 247,68 $ | `household-spending` : `$.consumerPriceIndex[0].index`, `$.consumerPriceIndex[1].index`, `$.consumerPriceIndex[2].index`, `$.incomeDeciles[4].meanIncome`, `$.incomeDeciles[5].meanIncome`, `$.incomeDeciles[6].meanIncome`, `$.incomeDeciles[7].meanIncome`, `$.quintiles[2]` et `$.quintiles[3]` (chaque catégorie de ce traitement dans le tableau du panier) | 247,68 $ |
| `sales-tax.basket.total` | Panier taxable d'au moins un côté, en dollars de 2025 | aucun : somme propre au simulateur | 28 066,98 $ + 796,44 $ + 132,65 $ + 247,68 $ = 29 243,75 $ | aucune : lignes précédentes | 29 243,75 $ |
| `sales-tax.gst` | TPS sur le panier | aucun : taux de l'ARC | 29 243,75 $ × 0,05 = 1 462,1875 $, arrondi à 1 462,19 $ | `federal-sales-tax $.gstRate` | 1 462,19 $ |
| `sales-tax.qst` | TVQ sur le panier | aucun : taux cité par l'ARC, règles du ministère des Finances du Québec | (28 066,98 $ + 796,44 $ = 28 863,42 $) × 0,09975 + 132,65 $ × 0 + 247,68 $ × (0,09975 × 195 + 0 × 170) ÷ 365 = 2 892,3253 $, arrondi à 2 892,33 $ | `quebec-sales-tax $.qstRate`, `quebec-sales-tax $.basketRates.books`, `quebec-sales-tax $.basketRates.otherPaperArticles.periods[0].rate`, `quebec-sales-tax $.basketRates.otherPaperArticles.periods[0].effectiveUntil.month`, `quebec-sales-tax $.basketRates.otherPaperArticles.periods[0].effectiveUntil.day`, `quebec-sales-tax $.basketRates.otherPaperArticles.periods[1].rate`, `quebec-sales-tax $.basketRates.otherPaperArticles.periods[1].effectiveFrom.month`, `quebec-sales-tax $.basketRates.otherPaperArticles.periods[1].effectiveFrom.day` | 2 892,33 $ |
| `sales-tax.total` | Taxes de vente de l'année | aucun : somme propre au simulateur | `sales-tax.gst` 1 462,19 $ + `sales-tax.qst` 2 892,33 $ = 4 354,52 $ | aucune : lignes précédentes | 4 354,52 $ |

### Relevés d'oracle des taxes de vente

Aucune ligne des taxes de vente n'a d'oracle, et chacune se vérifie par cette feuille, la méthode et les citations de ses données :

- **Le panier** : aucun calculateur officiel ne donne le panier d'un foyer ; Statistique Canada publie les dépenses moyennes par quintile et par type de ménage (tableaux cités), et chaque ligne du panier en découle par les règles de la section 7 de la méthode, que le tableau du panier montre catégorie par catégorie.
- **Les taxes** : aucun calculateur officiel ne calcule les taxes d'un panier, ni ne connaît les catégories détaxées, les remises au point de vente de l'Ontario ou les mesures propres à la TVQ. La calculatrice de la TPS/TVH de l'ARC (source `arc-taux-tps-tvh`, la page même dont le tableau des taux est cité, capture `2026-11-26-arc-taux-tps-tvh`) ne fait que multiplier un montant saisi par le taux d'une province : la relever sur les lignes du panier comparerait le produit d'un taux cité par un montant de cette feuille à lui-même, sans rien vérifier de la méthode ; elle n'est pas relevée.
- **La confiance** : le panier est d'autorité B, mais sa construction (la répartition de l'ECR pour l'EDM, la correspondance des catégories) est une interprétation 3 : ses lignes restent « À confirmer » jusqu'à la contre-vérification du mainteneur (méthode, « Ce qui reste à confirmer »).

## Auto

Partie reprise de la feuille de [`gatineau-transport-couple-55000-55000`](gatineau-transport-couple-55000-55000.md) (tâche 4.1), elle-même reprise de celle de [`gatineau-transport-family-85000-55000`](gatineau-transport-family-85000-55000.md) (tâche 3.13), pour une seule auto (tâche 4.1) : ce que l'auto du foyer lui coûte dans l'année civile 2026, une auto de 15 000 km (`household.cars`). Ses lignes sont du signe des lignes payées : `car.total` se retranche de ce qu'il reste au foyer. Ce sont celles du foyer, sans préfixe d'adulte (`data/reference-cases/README.md`, « Lignes du transport »). Aucune ne suit un formulaire : chacune suit la source que sa colonne « Formulaire » nomme.

### Données et hypothèses

Les données : `data/2026/quebec/vehicle.json` (préfixe `quebec-vehicle`), `data/2026/gatineau/vehicle.json` (`gatineau-vehicle`), `data/2026/gatineau/fuel.json` (`gatineau-fuel`) et `data/2026/federal/vehicle.json` (`federal-vehicle`), tâche 3.11. La colonne « Données » donne le chemin JSON de chaque valeur dans le fichier que son préfixe nomme.

- **L'auto** : une voiture à essence, la même des deux côtés (décision 2 du mainteneur du 2026-11-26, tâche 3.10), à son kilométrage annuel, télétravail compris (règle de la tâche 3.12 : les jours de télétravail ne changent pas le kilométrage, le même des deux côtés). Chaque ligne est le montant de l'auto, arrondi une fois au cent, la moitié vers le haut (`data/reference-cases/README.md`, « Lignes du transport ») : les lignes de l'auto 1 de `gatineau-transport-family-85000-55000`, sauf le permis, que les deux adultes de ce cas ne prennent qu'une fois.
- **L'immatriculation** : « de 247,41 $ (si vous résidez dans une municipalité desservie par le transport en commun) » (`saaq-contributions-assurance`, capture `2026-11-27-saaq-contributions-assurance-texte`) : le renouvellement de l'immatriculation d'un véhicule de promenade en 2026, dont 71,96 $ de contribution d'assurance, le préjudice corporel du régime public ; Gatineau est desservie par la STO (interprétation 3).
- **La taxe de la Ville** : « la taxe sur l’immatriculation à 90 $ » (`gatineau-budget-2026`, capture `2026-11-26-gatineau-budget-2026`), par auto, que la SAAQ perçoit avec l'immatriculation (interprétation 1).
- **La réduction de l'immatriculation** : 50 $ par véhicule de promenade sur les renouvellements effectués du 1er septembre 2026 au 31 août 2027 (`finances-quebec-bulletin-2026-4-information-complementaire`), comptée au mois de sa période qui tombe dans l'année civile : septembre à décembre, 4 mois sur 12 (décision 3 du mainteneur du 2026-11-26, tâche 3.10 ; interprétation 3) ; 50,00 $ × 4 ÷ 12 = 16,6667 $, arrondi à 16,67 $ par auto. Elle est positive et se retranche du total.
- **Le permis** : « Si vous n’avez pas de points d’inaptitude inscrits dans votre dossier, le coût du permis de conduire pour 2026 est de 50,23 $. » (`saaq-contributions-assurance`, même capture), payé chaque année (interprétation 3). Un permis par auto, au plus un par adulte, sans point d'inaptitude (décision 4) : une auto, deux adultes, un permis, le plus petit des deux nombres (l'adulte qui conduit l'auto).
- **L'assurance** : l'estimation D de la méthode [`docs/methods/assurance-auto.md`](../../methods/assurance-auto.md), la prime moyenne des dommages matériels d'une voiture de tourisme au Québec en 2025 du GAA, 1 067 $, pour l'auto ; le préjudice corporel est payé à la SAAQ avec l'immatriculation et le permis (`estimation-assurance-auto-gatineau`, capture `2026-11-26-gaa-cout-voitures-tourisme`, interprétation 3, `validUntil` au 2026-12-31).
- **Le carburant** : le kilométrage de l'auto × la consommation d'une voiture à essence du Canada en 2023, 7,7 L/100 km (`rncan-bdce-voitures-canada`, interprétation 1), la même des deux côtés, ÷ 100 × le prix moyen cumulatif de l'essence ordinaire de l'Outaouais de janvier à octobre 2026, 1,703 $ le litre, tel quel pour Gatineau (`regie-energie-essence-ordinaire-2026`, interprétation 2, `validUntil` au 2026-12-31 ; décision 2), taxes comprises (l'accise fédérale, la taxe du Québec sur les carburants, la TPS et la TVQ, tâche 3.10).
- **Ce que le poste ne compte pas**, que la réponse dira : l'achat de l'auto et ses taxes, le financement, l'entretien et les pneus, le stationnement, les péages, la vérification mécanique (tâche 3.10).
- **Aucun transport en commun** : aucun adulte n'a `transit`, le cas n'a aucune ligne `transit.*`.
- **Arrondi** : Le carburant de l'auto tombe sur un demi-cent exact (1 966,965 $) : il s'arrondit à 1 966,97 $, la moitié vers le haut, et un arrondi au pair donnerait 1 966,96 $ ; le calcul arrondit la moitié vers le haut, comme les autres lignes. La réduction s'arrondit par auto, 16,67 $, comme la décision 3 l'écrit. Les autres lignes sont exactes au cent.

### Lignes

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `car.registration` | Immatriculation des autos du foyer | aucun : contributions d'assurance de la SAAQ | 1 auto × 247,41 $ = 247,41 $ | `quebec-vehicle $.registration` | 247,41 $ |
| `car.registration-tax` | Taxe de la Ville de Gatineau sur l'immatriculation des autos | aucun : budget de la Ville de Gatineau | 1 auto × 90,00 $ = 90,00 $ | `gatineau-vehicle $.registrationTax` | 90,00 $ |
| `car.registration-reduction` | Réduction de l'immatriculation du Québec, comptée au mois de sa période qui tombe dans l'année | aucun : bulletin d'information du ministère des Finances du Québec | période de septembre 2026 à août 2027, dont 4 mois en 2026 (septembre à décembre) : 50,00 $ × 4 ÷ 12 = 16,6667 $, arrondi à 16,67 $ par auto ; 1 auto × 16,67 $ = 16,67 $ | `quebec-vehicle $.registrationReduction.periods[0].effectiveFrom.year`, `quebec-vehicle $.registrationReduction.periods[0].effectiveFrom.month`, `quebec-vehicle $.registrationReduction.periods[0].effectiveUntil.year`, `quebec-vehicle $.registrationReduction.periods[0].effectiveUntil.month`, `quebec-vehicle $.registrationReduction.periods[0].amount` | 16,67 $ |
| `car.drivers-licence` | Permis de conduire, un par auto, au plus un par adulte | aucun : contributions d'assurance de la SAAQ | 1 permis (1 auto, 2 adultes) × 50,23 $ = 50,23 $ | `quebec-vehicle $.driversLicence` | 50,23 $ |
| `car.insurance` | Assurance automobile estimée, la prime moyenne de la province par auto | aucun : méthode de l'assurance auto (`docs/methods/assurance-auto.md`) | 1 auto × 1 067,00 $ = 1 067,00 $ | `quebec-vehicle $.insurancePremium` | 1 067,00 $ |
| `car.fuel` | Carburant des autos | aucun : prix de la Régie de l'énergie, consommation de RNCan | 15 000 km × 7,7 ÷ 100 = 1 155 L × 1,703 $ = 1 966,965 $, arrondi à 1 966,97 $ | `federal-vehicle $.fuelConsumptionLitresPer100Kilometres`, `gatineau-fuel $.gasolinePricePerLitre` | 1 966,97 $ |
| `car.total` | Auto : ce que les autos du foyer coûtent dans l'année | aucun : somme propre au simulateur | 247,41 $ + 90,00 $ − 16,67 $ + 50,23 $ + 1 067,00 $ + 1 966,97 $ = 3 404,94 $ | aucune : lignes précédentes | 3 404,94 $ |

### Relevés d'oracle de l'auto

Aucune ligne de l'auto n'a d'oracle, et chacune se vérifie par cette feuille et les citations de ses données : l'« Outil de calcul – permis de conduire » de la SAAQ est sur un site qui refuse l'outil de capture, aucun calculateur public ne cote une prime d'assurance ni le carburant (tâche 3.10). Le cas a ses relevés d'oracle pour ses autres lignes (plus haut).

## À l'achat

Partie ajoutée par la tâche 5.19 : ce que l'achat de la maison coûte une seule fois, une section à part du cas (`purchase.*`), qui ne change pas ce qu'il reste au foyer (décision du mainteneur du 2026-11-30, décision 2). Ce n'est pas le premier logement du foyer (`household.home.firstHome` à `false`) : seuls les droits payés à l'achat y sont, sans remboursement ni crédit.

### Données et hypothèses

Les données : `data/2026/gatineau/transfer-duties.json` (préfixe `transfer-duties`), `data/2026/gatineau/property-tax.json` (`property-tax`), `data/2026/quebec/home-buyers.json` (`home-buyers`), `data/2026/federal/income-tax.json` (`federal`) et `data/2026/quebec/income-tax.json` (`quebec`), tâche 5.18. La colonne « Données » donne le chemin JSON de chaque valeur dans le fichier que son préfixe nomme.

- **Les droits de mutation immobilière de Gatineau** (source `gatineau-droits-mutation`, autorité A, interprétation 1) : sur la base d'imposition, la plus élevée du prix, du montant de l'acte et de la valeur au rôle multipliée par le facteur comparatif, aux tranches du 25 février 2026 (0,5 % jusqu'à 62 900 $, 1 % jusqu'à 315 000 $, 1,5 % jusqu'à 500 000 $, 3 % au-delà), sans exemption pour un premier acheteur. L'achat est supposé fait après le 24 février 2026. Une maison existante ne paie ni TPS ni TVQ.
- **Une section à part** (décision 2) : ce que l'achat coûte une seule fois ne change jamais ce qu'il reste au foyer chaque année, comme la trésorerie d'un navetteur. `purchase.total` est le coût net de l'achat : les droits payés, moins le remboursement et les crédits d'un premier logement ; un montant négatif dit que les crédits rendent plus que les droits.
- **Arrondi** : chaque tranche des droits est un produit exact au cent ; chaque crédit est arrondi une fois au cent, la moitié vers le haut.

### Lignes

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `purchase.transfer-tax` | Droits de mutation immobilière de la Ville de Gatineau | aucun : droits de mutation de la Ville de Gatineau | sur la base d'imposition, le prix de la maison 475 000,00 $ (la valeur au rôle multipliée par le facteur comparatif, 465 686,27 $ × 1,02 = 475 000,00 $, ne le dépasse pas), aux tranches du 25 février 2026 : 62 900,00 $ × 0,005 = 314,50 $ + (315 000,00 $ − 62 900,00 $) × 0,01 = 2 521,00 $ + (475 000,00 $ − 315 000,00 $) × 0,015 = 2 400,00 $ ; total 5 235,50 $ | `transfer-duties $.brackets[0].upTo`, `transfer-duties $.brackets[0].rate`, `transfer-duties $.brackets[1].upTo`, `transfer-duties $.brackets[1].rate`, `transfer-duties $.brackets[2].upTo`, `transfer-duties $.brackets[2].rate` | 5 235,50 $ |
| `purchase.total` | Ce que l'achat coûte une seule fois, net du remboursement et des crédits d'un premier logement | aucun : somme propre au simulateur | `purchase.transfer-tax` 5 235,50 $ = 5 235,50 $ | aucune : lignes précédentes | 5 235,50 $ |

### Relevés d'oracle de l'achat

Aucun calculateur en ligne n'est relevé : ni Gatineau ni le MAMH n'en ont pour les droits de mutation (recherche de la tâche 5.17), et la page de la Ville donne des exemples. Son exemple d'une propriété existante de 550 000 $ sert d'oracle fixe : « Droits de mutation 6 403,50$ 6 360,50$ 7 110,50$ », la troisième colonne aux tranches du 25 février 2026 (capture `2026-11-30-gatineau-droits-mutation-2026`). Le cas, à 475 000 $, suit les mêmes tranches ; sa ligne se vérifie par cette feuille et les citations de ses tranches.
