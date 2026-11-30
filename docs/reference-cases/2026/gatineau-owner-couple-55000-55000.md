# Cas de référence 2026 : couple propriétaire à Gatineau, 55 000 $ et 55 000 $, une maison de 550 000 $, une auto de 15 000 km

Feuille de calcul du cas `gatineau-owner-couple-55000-55000`, écrite à la main avant le code (`docs/architecture.md`, D5). Ses valeurs attendues sont dans [`data/reference-cases/2026/gatineau-owner-couple-55000-55000.json`](../../../data/reference-cases/2026/gatineau-owner-couple-55000-55000.json), statut `captured` (relevées par un agent, à contre-vérifier par le mainteneur). Le format des cas, les lignes d'un couple, les lignes du transport, les lignes du propriétaire et les identifiants de ligne sont dans [`data/reference-cases/README.md`](../../../data/reference-cases/README.md). Tâche 5.19 de `docs/product/roadmap.md`, sur la décision du mainteneur du 2026-11-30 (tâche 5.17) et les données de la tâche 5.18.

## Foyer

Couple de Gatineau, mariés ou conjoints de fait qui vivent ensemble toute l'année (ni l'un ni l'autre ne vit seul), deux adultes de moins de 65 ans, sans enfant, propriétaires d'une maison unifamiliale existante achetée dans l'année au prix de 550 000 $, qui n'est pas leur premier logement, chauffée à l'électricité d'Hydro-Québec (locaux et eau) ; adulte 1 : un revenu d'emploi de 55 000,00 $ d'un employeur du Québec, lieu de travail à Gatineau toute l'année ; adulte 2 : un revenu d'emploi de 55 000,00 $ d'un employeur du Québec, lieu de travail à Gatineau toute l'année ; chaque adulte couvert toute l'année par l'assurance médicaments de base du régime collectif auquel il a adhéré par son employeur ; une auto à essence de 15 000 km par an, conduite par un adulte titulaire de son permis de conduire, sans point d'inaptitude ; aucun adulte en transport en commun ; aucune autre déduction ni aucun autre crédit.

Cas des propriétaires de la tâche 5.19 : le couple de [`gatineau-transport-couple-55000-55000`](gatineau-transport-couple-55000-55000.md), le côté Gatineau du foyer type `couple-sans-enfant` avec son auto de 15 000 km, propriétaire d'une maison au lieu de locataire d'un logement de deux chambres, qui n'est pas son premier logement. La tâche 5.17 proposait un couple à 85 000 $ et 55 000 $ ; aucun cas existant n'a ce couple sans enfant, et chaque ligne d'impôt, de prestations, de taxes de vente et de l'auto doit être reprise d'un cas existant : le couple est donc celui du foyer type, à 55 000 $ et 55 000 $. Ce cas reprend ligne à ligne, avec leurs formulaires et leurs calculs, les lignes d'impôt, de cotisations, de prestations, de taxes de vente et de l'auto de `gatineau-transport-couple-55000-55000`, sans exception : la composante logement du crédit pour solidarité est la même pour un propriétaire que pour un locataire (tâche 5.17). Il remplace les lignes du logement loué par celles de la maison (section « Maison ») et ajoute celles de son achat (section « À l'achat », à la fin). Ses relevés d'oracle sont pris à nouveau sur ce cas, par les mêmes parcours, le 2026-11-30. Son prix, 550 000 $, est celui de l'exemple des droits de mutation de la Ville de Gatineau (7 110,50 $), son oracle fixe.

*Partie reprise telle quelle de la feuille de [`gatineau-couple-55000-55000`](gatineau-couple-55000-55000.md), par celle de [`gatineau-transport-couple-55000-55000`](gatineau-transport-couple-55000-55000.md) (formulaires, hypothèses, impôt, cotisations, prestations, taxes de vente, auto et leurs relevés d'oracle), sous les captures prises sur ce cas.*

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

Calculateur en direct de retenues sur la paie de l'ARC (`cra-cdrp`, autorité A, version du 2026-10-28 affichée sur ses pages), capture `2026-11-30-cra-cdrp-gatineau-owner-couple-55000-55000-adult-1`, prise par le parcours `cra-pdoc` de `tools/capture` avec `--adult 1` : le CDRP calcule la paie d'un seul employé, l'adulte 1, payé en dix paies de 5 500,00 $ (55 000,00 $ ÷ 10) datées du 15 mars au 15 décembre 2026, province d'emploi le Québec (son lieu de travail), avec le code de demande 1 et les cumuls annuels des paies précédentes. Le code de demande 1 est le montant personnel de base seul : la retenue ne tient compte ni du montant pour conjoint ni de ce que l'autre adulte gagne, et ses montants sont ceux du relevé de `gatineau-single-55000`, le même salarié.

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

Calculateur en direct de retenues sur la paie de l'ARC (`cra-cdrp`, autorité A, version du 2026-10-28 affichée sur ses pages), capture `2026-11-30-cra-cdrp-gatineau-owner-couple-55000-55000-adult-2`, prise par le parcours `cra-pdoc` de `tools/capture` avec `--adult 2` : le CDRP calcule la paie d'un seul employé, l'adulte 2, payé en dix paies de 5 500,00 $ (55 000,00 $ ÷ 10) datées du 15 mars au 15 décembre 2026, province d'emploi le Québec (son lieu de travail), avec le code de demande 1 et les cumuls annuels des paies précédentes. Le code de demande 1 est le montant personnel de base seul : la retenue ne tient compte ni du montant pour conjoint ni de ce que l'autre adulte gagne, et ses montants sont ceux du relevé de `gatineau-single-55000`, le même salarié.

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

Calcul de votre revenu disponible 2025 et 2026 du ministère des Finances du Québec (`finances-quebec-calculateur-revenu-disponible`, autorité A, mis à jour le 18 juin 2026), colonne 2026, capture `2026-11-30-finances-quebec-revenu-disponible-gatineau-owner-couple-55000-55000`, prise par le parcours `finances-quebec-revenu-disponible` de `tools/capture` : « Couple », revenus de 55 000,00 $ (adulte 1) et de 55 000,00 $ (adulte 2), chacun de 40 ans, aucun enfant. Le calculateur calcule le couple entier : chaque montant est celui du foyer, comparé à la somme des lignes des deux adultes. Il arrondit au dollar, affiche les impôts et les cotisations en négatif, ne demande pas le lieu de travail et suppose le régime public d'assurance médicaments. Ses transferts (crédit pour la solidarité, versement pour l'épicerie, allocation fédérale pour l'épicerie, prime au travail) sont hors des cas et ne se comparent pas.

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

## Allocations et crédits remboursables

Partie ajoutée le 2026-11-25 par la tâche 2.12 : les allocations et les crédits remboursables que le foyer reçoit, le premier poste qui s'ajoute à ce qu'il reste au lieu d'en être retranché. Elle remplace, pour ces prestations, la phrase du « Foyer » qui les laissait hors du cas ; les lignes précédentes et leurs relevés ne changent pas. Chaque ligne `benefits.*` est un montant positif ou nul : une réduction se retranche dans le calcul de sa prestation, et `benefits.total` s'ajoute à ce qu'il reste (revenu d'emploi, moins `total.taxes-and-contributions`, plus `benefits.total`). Les prestations d'un couple sont celles du foyer : leurs lignes n'ont pas de préfixe d'adulte (`data/reference-cases/README.md`, « Lignes d'un couple »).

### Formulaires, données et hypothèses

| Formulaire | Source (`data/sources.json`) | Capture |
|---|---|---|
| Annexe D de 2025, Crédit d'impôt pour solidarité (TP-1.D.D) | `revenu-quebec-tp1-annexe-d-2025` | `2026-11-25-revenu-quebec-tp1-annexe-d-2025` |
| Annexe P de 2025, Crédits d'impôt relatifs à la prime au travail (TP-1.D.P) | `revenu-quebec-tp1-annexe-p-2025` | `2026-11-25-revenu-quebec-tp1-annexe-p-2025` |

Les données : `data/2026/federal/benefits.json` (préfixe `federal-benefits`), `data/2026/quebec/benefits.json` (`quebec-benefits`), tâches 2.10 et 2.11. La colonne « Données » donne le chemin JSON de chaque valeur dans le fichier que son préfixe nomme.

- **Période** (D6) : les prestations versées de juillet 2026 à juin 2027 se calculent sur le revenu de 2025, pris égal à celui de 2026 du cas (un revenu stable) ; la prime au travail est celle de l'année 2026, demandée dans la déclaration de 2026. Le revenu familial net rajusté est la ligne 23600 de la T1 des deux conjoints.
- **Arrondi** : la règle des autres lignes, au cent, la moitié vers le haut. L'ARC verse l'ACEBE par trimestre et Revenu Québec le crédit pour solidarité par mois : la feuille garde le montant annuel.
- **ACEBE** (Allocation canadienne pour l'épicerie et les besoins essentiels, l'ancien crédit pour la TPS/TVH) : les montants de juillet 2026 à juin 2027 ; le supplément pour personne seule ne s'applique pas à un couple. Le supplément unique de 2027 du Budget de 2026 n'est pas adopté : il n'est pas dans le cas (décision du mainteneur du 2026-11-25, tâche 2.10).
- **ACT** : aucune ligne. Les paramètres de l'ACT propre au Québec de 2026 ne sont publiés qu'avec l'annexe 6 du Québec de 2026, en janvier 2027 (décision du mainteneur du 2026-11-25, tâche 2.10) : le côté Gatineau n'a pas d'ACT d'ici là, et le relevé du calculateur de Finances Québec, qui en calcule une, n'est pas comparé sur ce montant (ci-dessous).
- **Crédit pour solidarité** (versé de juillet 2026 à juin 2027) : la situation au 31 décembre 2025 est celle du cas ; le couple habitait ensemble (annexe D, ligne 40), un seul des deux le demande ; le foyer habitait, au 31 décembre 2025, un logement admissible, son lieu principal de résidence, avant l'achat de sa maison en 2026 : la composante logement est la même pour un propriétaire que pour un locataire (« dont le particulier ou, le cas échéant, son conjoint visé était propriétaire, locataire ou sous-locataire », dépenses fiscales de 2025, page C.29, capture `2026-11-25-finances-quebec-depenses-fiscales-2025-page-109`, tâche 5.17), et ne dépend ni du loyer ni de l'impôt foncier. Sans enfant, aucun montant pour enfant. L'annexe D n'écrit pas le calcul : il suit les dépenses fiscales de 2025 (page C.30, capture 2026-11-25-finances-quebec-depenses-fiscales-2025-page-110), dont la réduction de 6 % ne descend pas sous ce que la composante relative à la TVQ seule donnerait, réduite de 3 %.
- **Prime au travail** : la prime au travail générale de 2026, sur l'annexe P de 2025 avec les seuils et l'exclusion de 2026 de `data/` au lieu de ceux qu'elle imprime (lignes 66, 70 et 80) ; aucun enfant à charge désigné (taux de 11,6 %), pas de prime au travail adaptée ni de supplément (colonne 2 et partie D). Le revenu de travail est la ligne 101 de la TP-1, le revenu d'emploi. Un des conjoints la demande pour le couple.
- **Allocation famille et supplément pour l'achat de fournitures scolaires** : nuls sans enfant, ils n'ont pas de ligne.
- **Versement spécial pour l'épicerie et l'énergie** : écarté, sans ligne (décision du mainteneur du 2026-11-26, `docs/product/roadmap.md`, phase 3, « Avant de créer les tâches », travail E). Le bulletin d'information 2026-4 du ministère des Finances du Québec du 25 mai 2026 (`finances-quebec-bulletin-2026-4`, autorité A, capture `2026-11-26-finances-quebec-bulletin-2026-4`, section 1, pages 3 à 7) l'instaure comme un crédit d'impôt remboursable « pour l’année d’imposition 2025 » : une aide ponctuelle, non réductible selon le revenu, de 100 $ pour une personne seule ou de 150 $ pour un couple, plus 50 $ par ménage qui a des enfants mineurs au 1er avril 2026. Sa date de versement : « à compter du 4 juin 2026, sans avoir à en faire la demande » (page 6). Ses conditions : le particulier admissible est celui « qui se qualifie à titre de particulier admissible au crédit d’impôt pour la solidarité à l’égard de la période de versement ayant commencé le 1er juillet 2025 et se terminant le 30 juin 2026 relative à l’année de référence qui a pris fin le 31 décembre 2024 » (page 4), qui devait donc, entre autres, résider au Québec à la fin de 2024, et il n'y a pas droit s'il « a cessé de résider au Québec avant le 1er avril 2026 » (page 7). Son document explicatif (`finances-quebec-bulletin-2026-4-information-complementaire`, autorité A, capture `2026-11-26-finances-quebec-bulletin-2026-4-information-complementaire`, section 1) le dit « un versement forfaitaire unique non réductible », réservé aux ménages qui bénéficient « du crédit d’impôt pour la solidarité relativement à la période de versement allant de juillet 2025 à juin 2026 ». Il ne touche donc pas la période de juillet 2026 à juin 2027 que suivent les prestations du cas (D6) : versé en juin 2026, au titre de 2025, à qui résidait au Québec à la fin de 2024, il n'est pas dû au foyer qui s'installe à Gatineau en 2026. Le calculateur de Finances Québec, qui le compte dans son année 2026, n'en donne aucun pour ce foyer (un tiret) : aucun écart avec son relevé.

### Prestations

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `benefits.adjusted-family-net-income` | Revenu familial net rajusté des prestations de l'ARC | aucun : revenu net de la T1 | T1, ligne 23600 des deux conjoints : `adult-1.federal.net-income` + `adult-2.federal.net-income` = 54 485,00 $ + 54 485,00 $ = 108 970,00 $ | aucune | 108 970,00 $ |
| `benefits.groceries.base-amount` | Montants de base de l'ACEBE | aucun : calcul de l'ARC | 445,00 $ + 445,00 $ (conjoint) = 890,00 $ | `federal-benefits $.groceriesAndEssentialsBenefit.adultAmount`, `federal-benefits $.groceriesAndEssentialsBenefit.spouseAmount` | 890,00 $ |
| `benefits.groceries.single-supplement` | Supplément pour personne seule de l'ACEBE | aucun : calcul de l'ARC | sans objet pour un couple, le supplément est celui d'une personne seule : 0,00 $ | aucune | 0,00 $ |
| `benefits.groceries.reduction` | Réduction de l'ACEBE selon le revenu familial net rajusté | aucun : calcul de l'ARC | (108 970,00 $ − 46 432,00 $, nul si négatif) × 5 % = 3 126,90 $ | `federal-benefits $.groceriesAndEssentialsBenefit.reductionThreshold`, `federal-benefits $.groceriesAndEssentialsBenefit.reductionRate` | 3 126,90 $ |
| `benefits.groceries.benefit` | Allocation canadienne pour l'épicerie et les besoins essentiels (ACEBE) | aucun : calcul de l'ARC | 890,00 $ + 0,00 $ − 3 126,90 $, nul si négatif = 0,00 $ | aucune | 0,00 $ |
| `benefits.quebec-family-income` | Revenu familial du Québec | Annexe P, partie C, ligne 54 | TP-1, ligne 275 des deux conjoints : `adult-1.quebec.net-income` + `adult-2.quebec.net-income` = 53 035,00 $ + 53 035,00 $ = 106 070,00 $ | aucune | 106 070,00 $ |
| `benefits.solidarity.qst-component` | Composante relative à la TVQ du crédit pour solidarité | Annexe D, partie B, ligne 40 | 363,00 $ + 363,00 $ (conjoint) = 726,00 $ | `quebec-benefits $.solidarityCredit.qstComponent.baseAmount`, `quebec-benefits $.solidarityCredit.qstComponent.spouseAmount` | 726,00 $ |
| `benefits.solidarity.housing-component` | Composante relative au logement du crédit pour solidarité | Annexe D, partie A, lignes 32 et 33 | couple, locataire d'un logement admissible au 31 décembre 2025 : 906,00 $ | `quebec-benefits $.solidarityCredit.housingComponent.coupleAmount` | 906,00 $ |
| `benefits.solidarity.reduction` | Réduction du crédit pour solidarité selon le revenu familial | aucun : calcul de Revenu Québec | (`benefits.quebec-family-income` 106 070,00 $ − 43 195,00 $, nul si négatif) × 6 % = 3 772,50 $ | `quebec-benefits $.solidarityCredit.reductionThreshold`, `quebec-benefits $.solidarityCredit.reductionRate` | 3 772,50 $ |
| `benefits.solidarity.credit` | Crédit d'impôt pour solidarité | aucun : calcul de Revenu Québec | le plus élevé de 726,00 $ + 906,00 $ − 3 772,50 $ = -2 140,50 $ et de la composante TVQ seule réduite de 3 %, 726,00 $ − 62 875,00 $ × 3 % = -1 160,25 $, nul si négatif : 0,00 $ | `quebec-benefits $.solidarityCredit.singleComponentReductionRate` | 0,00 $ |
| `benefits.work-premium.work-income` | Revenu de travail de la prime au travail | Annexe P, partie A, lignes 29 et 49 (puis partie E, ligne 64) | ligne 29 (ligne 101 de la TP-1 de l'adulte 1) 55 000,00 $ + ligne 49 (adulte 2) 55 000,00 $ = 110 000,00 $ | aucune | 110 000,00 $ |
| `benefits.work-premium.before-reduction` | Prime au travail avant la réduction | Annexe P, partie E, lignes 64 à 76 | ligne 68, le moins élevé de 110 000,00 $ et de 19 828,00 $ : 19 828,00 $ ; ligne 72 : 19 828,00 $ − 3 600,00 $ = 16 228,00 $ ; × 11,6 % (aucun enfant désigné) = 1 882,45 $ | `quebec-benefits $.workPremium.couple.reductionThreshold`, `quebec-benefits $.workPremium.couple.workIncomeExclusion`, `quebec-benefits $.workPremium.couple.rateWithoutChild` | 1 882,45 $ |
| `benefits.work-premium.reduction` | Réduction de la prime au travail selon le revenu familial | Annexe P, partie E, lignes 78 à 83 | ligne 82 : `benefits.quebec-family-income` 106 070,00 $ − 19 828,00 $, nul si négatif ; × 10 % = 8 624,20 $ | `quebec-benefits $.workPremium.couple.reductionThreshold`, `quebec-benefits $.workPremium.reductionRate` | 8 624,20 $ |
| `benefits.work-premium.credit` | Crédit d'impôt relatif à la prime au travail | Annexe P, partie E, ligne 84 (puis 87, 89 et 90 ; TP-1, ligne 456) | 1 882,45 $ − 8 624,20 $, nul si négatif = 0,00 $ | aucune | 0,00 $ |
| `benefits.total` | Allocations et crédits remboursables reçus | aucun : somme propre au simulateur | `benefits.groceries.benefit` + `benefits.solidarity.credit` + `benefits.work-premium.credit` = 0,00 $ + 0,00 $ + 0,00 $ = 0,00 $ | aucune | 0,00 $ |

### Relevés d'oracle des prestations

Calculateur du revenu disponible du ministère des Finances du Québec (`finances-quebec-calculateur-revenu-disponible`, autorité A), le relevé du cas déjà pris, capture `2026-11-30-finances-quebec-revenu-disponible-gatineau-owner-couple-55000-55000` : ses montants de 2026 de l'ACEBE, du crédit pour la solidarité et de la prime au travail, arrondis au dollar, se comparent aux lignes ajoutées. Le calculateur ne demande pas le lieu de travail ; un montant qu'il n'affiche pas (un tiret) vaut zéro.

Chaque prestation a sa comparaison. Les lignes qui la composent (revenus, montants de base, composantes, réductions) n'ont pas de montant dans l'oracle, qui ne donne que la prestation : elles sont couvertes par la comparaison de la prestation qu'elles composent, et `benefits.total` par celles de ses prestations (le calculateur n'a pas de total des seules prestations).

| Montant de l'oracle | Lignes du cas | Oracle | Feuille | Écart |
|---|---|---|---|---|
| Allocation canadienne pour l’épicerie et les besoins essentiels, 2026 | `benefits.groceries.benefit` | 0,00 $ | 0,00 $ | 0,00 $ |
| Crédit pour la solidarité, 2026 | `benefits.solidarity.credit` | 0,00 $ | 0,00 $ | 0,00 $ |
| Prime au travail, 2026 | `benefits.work-premium.credit` | 0,00 $ | 0,00 $ | 0,00 $ |

Le calculateur compte aussi une Allocation canadienne pour les travailleurs de 0,00 $ (un tiret) pour ce foyer, que le cas n'a pas (hypothèse ACT ci-dessus) : aucune ligne à comparer.

Il ne compte pas de versement spécial pour l'épicerie et l'énergie pour ce foyer (un tiret), écarté ci-dessus : aucun écart.

## Maison

Partie ajoutée par la tâche 5.19, sur la décision du mainteneur du 2026-11-30 (tâche 5.17) et les données de la tâche 5.18 : ce que la maison du foyer lui coûte dans l'année civile 2026, à la place du loyer, en deux postes, l'impôt foncier et les services municipaux (`property.total`) et l'électricité et le chauffage de la maison (`housing.energy`, la facture d'Hydro-Québec de l'année, taxes comprises). Ses lignes sont du signe des lignes payées : elles se retranchent de ce qu'il reste au foyer. Elles sont celles du foyer, sans préfixe d'adulte (`data/reference-cases/README.md`, « Lignes du propriétaire »). Aucune ne suit un formulaire : chacune suit le règlement, le tarif ou la source que sa colonne « Formulaire » nomme.

### Données et hypothèses

Les données : `data/2026/gatineau/property-tax.json` (préfixe `property-tax`), `data/2026/quebec/school-tax.json` (`school-tax`), `data/2026/gatineau/energy-use.json` (`energy-use`), `data/2026/gatineau/electricity.json` (`electricity`), `data/2026/federal/sales-tax.json` (`federal-sales-tax`) et `data/2026/quebec/sales-tax.json` (`quebec-sales-tax`), tâches 3.2, 3.3 et 5.18. La colonne « Données » donne le chemin JSON de chaque valeur dans le fichier que son préfixe nomme.

- **Le prix** (décision 5) : celui que le foyer donne, 550 000 $, une maison unifamiliale existante, sans prix par défaut ni par quartier. Le cas compte une année entière de la maison, l'année type du propriétaire : l'impôt foncier et les factures de janvier à décembre 2026, comme le loyer d'un locataire.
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
| `property.assessed-value` | Valeur de la maison au rôle d'évaluation | aucun : facteur comparatif du rôle de Gatineau publié par le MAMH | prix de la maison 550 000,00 $ ÷ 1,02 (le facteur comparatif de Gatineau pour 2026) = 539 215,6863 $, arrondi à 539 215,69 $ | `property-tax $.comparativeFactor` | 539 215,69 $ |
| `property.municipal-tax` | Taxe foncière générale résidentielle, au taux de base | aucun : règlement 994-2025 de la Ville de Gatineau | 539 215,69 $ × 0,005224 (5,224 $ par 1 000 $ d'évaluation) = 2 816,8628 $, arrondi à 2 816,86 $ | `property-tax $.baseRate` | 2 816,86 $ |
| `property.transit-tax` | Taxe foncière spéciale du transport en commun | aucun : règlement 994-2025 de la Ville de Gatineau | 539 215,69 $ × 0,001417 (1,417 $ par 1 000 $ d'évaluation) = 764,0686 $, arrondi à 764,07 $ | `property-tax $.transitRate` | 764,07 $ |
| `property.debt-tax` | Taxe foncière spéciale du service de la dette | aucun : règlement 994-2025 de la Ville de Gatineau | 539 215,69 $ × 0,00083 (0,830 $ par 1 000 $ d'évaluation) = 447,5490 $, arrondi à 447,55 $ | `property-tax $.debtRate` | 447,55 $ |
| `property.school-tax` | Taxe scolaire, la moitié de l'année au taux de chaque année scolaire | aucun : Loi sur l'instruction publique et taux fixé par le gouvernement du Québec | valeur uniformisée 539 215,69 $ × 1,00 − 25 000,00 $ = 514 215,69 $ ; janvier à juin (6 mois), année scolaire 2025-2026 : 514 215,69 $ × 0,0008423 × 6 ÷ 12 = 216,5619 $ ; juillet à décembre (6 mois), année scolaire 2026-2027 : 514 215,69 $ × 0,0007899 × 6 ÷ 12 = 203,0895 $ ; total 419,6514 $, arrondi à 419,65 $ | `property-tax $.schoolComparativeFactor`, `school-tax $.exemption`, `school-tax $.periods[0].rate`, `school-tax $.periods[1].rate` | 419,65 $ |
| `property.waste` | Compensation pour la gestion des matières résiduelles | aucun : règlement 994-2025 de la Ville de Gatineau | compensation annuelle d'un logement : 178,83 $ | `property-tax $.residualMaterialsCharge` | 178,83 $ |
| `property.total` | Impôt foncier et services municipaux de l'année | aucun : somme propre au simulateur | `property.municipal-tax` 2 816,86 $ + `property.transit-tax` 764,07 $ + `property.debt-tax` 447,55 $ + `property.school-tax` 419,65 $ + `property.waste` 178,83 $ = 4 626,96 $ | aucune : lignes précédentes | 4 626,96 $ |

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

Partie ajoutée le 2026-11-26 par la tâche 3.8 : les taxes de vente que le foyer paie dans l'année sur un panier de consommation estimé, le même des deux côtés de la rivière, selon la méthode de [`docs/methods/panier.md`](../../methods/panier.md) (décision du mainteneur du 2026-11-26 : ses huit recommandations, retenues telles quelles). À Gatineau, la TPS et la TVQ (`sales-tax.gst`, `sales-tax.qst`). Ses lignes sont du signe des lignes payées : `sales-tax.total` se retranche de ce qu'il reste au foyer. Elles sont celles du foyer, sans préfixe d'adulte (`data/reference-cases/README.md`, « Lignes des taxes de vente »). Aucune ne suit un formulaire : aucun formulaire du contribuable ne calcule une taxe de vente, et la méthode écrit chaque règle.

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
| `sales-tax.gst` | TPS sur le panier | aucun : taux de l'ARC | 27 194,35 $ × 0,05 = 1 359,7175 $, arrondi à 1 359,72 $ | `federal-sales-tax $.gstRate` | 1 359,72 $ |
| `sales-tax.qst` | TVQ sur le panier | aucun : taux cité par l'ARC, règles du ministère des Finances du Québec | (26 840,85 $ + 0,00 $ = 26 840,85 $) × 0,09975 + 125,23 $ × 0 + 228,27 $ × (0,09975 × 195 + 0 × 170) ÷ 365 = 2 689,5395 $, arrondi à 2 689,54 $ | `quebec-sales-tax $.qstRate`, `quebec-sales-tax $.basketRates.books`, `quebec-sales-tax $.basketRates.otherPaperArticles.periods[0].rate`, `quebec-sales-tax $.basketRates.otherPaperArticles.periods[0].effectiveUntil.month`, `quebec-sales-tax $.basketRates.otherPaperArticles.periods[0].effectiveUntil.day`, `quebec-sales-tax $.basketRates.otherPaperArticles.periods[1].rate`, `quebec-sales-tax $.basketRates.otherPaperArticles.periods[1].effectiveFrom.month`, `quebec-sales-tax $.basketRates.otherPaperArticles.periods[1].effectiveFrom.day` | 2 689,54 $ |
| `sales-tax.total` | Taxes de vente de l'année | aucun : somme propre au simulateur | `sales-tax.gst` 1 359,72 $ + `sales-tax.qst` 2 689,54 $ = 4 049,26 $ | aucune : lignes précédentes | 4 049,26 $ |

### Relevés d'oracle des taxes de vente

Aucune ligne des taxes de vente n'a d'oracle, et chacune se vérifie par cette feuille, la méthode et les citations de ses données :

- **Le panier** : aucun calculateur officiel ne donne le panier d'un foyer ; Statistique Canada publie les dépenses moyennes par quintile et par type de ménage (tableaux cités), et chaque ligne du panier en découle par les règles de la section 7 de la méthode, que le tableau du panier montre catégorie par catégorie.
- **Les taxes** : aucun calculateur officiel ne calcule les taxes d'un panier, ni ne connaît les catégories détaxées, les remises au point de vente de l'Ontario ou les mesures propres à la TVQ. La calculatrice de la TPS/TVH de l'ARC (source `arc-taux-tps-tvh`, la page même dont le tableau des taux est cité, capture `2026-11-26-arc-taux-tps-tvh`) ne fait que multiplier un montant saisi par le taux d'une province : la relever sur les lignes du panier comparerait le produit d'un taux cité par un montant de cette feuille à lui-même, sans rien vérifier de la méthode ; elle n'est pas relevée.
- **La confiance** : le panier est d'autorité B, mais sa construction (la répartition de l'ECR pour l'EDM, la correspondance des catégories) est une interprétation 3 : ses lignes restent « À confirmer » jusqu'à la contre-vérification du mainteneur (méthode, « Ce qui reste à confirmer »).

## Auto

Partie reprise de la feuille de [`gatineau-transport-family-85000-55000`](gatineau-transport-family-85000-55000.md) (tâche 3.13), pour une seule auto (tâche 4.1) : ce que l'auto du foyer lui coûte dans l'année civile 2026, une auto de 15 000 km (`household.cars`). Ses lignes sont du signe des lignes payées : `car.total` se retranche de ce qu'il reste au foyer. Ce sont celles du foyer, sans préfixe d'adulte (`data/reference-cases/README.md`, « Lignes du transport »). Aucune ne suit un formulaire : chacune suit la source que sa colonne « Formulaire » nomme.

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
| `purchase.transfer-tax` | Droits de mutation immobilière de la Ville de Gatineau | aucun : droits de mutation de la Ville de Gatineau | sur la base d'imposition, le prix de la maison 550 000,00 $ (la valeur au rôle multipliée par le facteur comparatif, 539 215,69 $ × 1,02 = 550 000,00 $, ne le dépasse pas), aux tranches du 25 février 2026 : 62 900,00 $ × 0,005 = 314,50 $ + (315 000,00 $ − 62 900,00 $) × 0,01 = 2 521,00 $ + (500 000,00 $ − 315 000,00 $) × 0,015 = 2 775,00 $ + (550 000,00 $ − 500 000,00 $) × 0,03 = 1 500,00 $ ; total 7 110,50 $ | `transfer-duties $.brackets[0].upTo`, `transfer-duties $.brackets[0].rate`, `transfer-duties $.brackets[1].upTo`, `transfer-duties $.brackets[1].rate`, `transfer-duties $.brackets[2].upTo`, `transfer-duties $.brackets[2].rate`, `transfer-duties $.brackets[3].rate` | 7 110,50 $ |
| `purchase.total` | Ce que l'achat coûte une seule fois, net du remboursement et des crédits d'un premier logement | aucun : somme propre au simulateur | `purchase.transfer-tax` 7 110,50 $ = 7 110,50 $ | aucune : lignes précédentes | 7 110,50 $ |

### Relevés d'oracle de l'achat

Aucun calculateur en ligne n'est relevé : ni Gatineau ni le MAMH n'en ont pour les droits de mutation (recherche de la tâche 5.17), et la page de la Ville donne des exemples. Son exemple d'une propriété existante de 550 000 $ sert d'oracle fixe : « Droits de mutation 6 403,50$ 6 360,50$ 7 110,50$ », la troisième colonne aux tranches du 25 février 2026 (capture `2026-11-30-gatineau-droits-mutation-2026`). La ligne `purchase.transfer-tax` de ce cas, au même prix, donne 7 110,50 $, sans écart.
