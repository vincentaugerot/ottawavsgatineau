# Cas de référence 2026 : couple avec trois enfants à Gatineau, 85 000 $ et 55 000 $, trois enfants de 2, 7 et 9 ans, le plus jeune en garde subventionnée, logement de trois chambres et plus à la moyenne de la ville, chauffage non compris, deux autos

Feuille de calcul du cas `gatineau-transport-family-three-children-85000-55000`, écrite à la main avant le code (`docs/architecture.md`, D5). Ses valeurs attendues sont dans [`data/reference-cases/2026/gatineau-transport-family-three-children-85000-55000.json`](../../../data/reference-cases/2026/gatineau-transport-family-three-children-85000-55000.json), statut `captured` (relevées par un agent, à contre-vérifier par le mainteneur). Le format des cas, les lignes du transport et les identifiants de ligne sont dans [`data/reference-cases/README.md`](../../../data/reference-cases/README.md). Tâche 5.28 de `docs/product/roadmap.md`, sur la décision du mainteneur du 2026-12-04 et le foyer des tâches 2.13, 3.4 et 3.13.

## Foyer

Couple de Gatineau, mariés ou conjoints de fait qui vivent ensemble toute l'année (ni l'un ni l'autre ne vit seul), deux adultes de moins de 65 ans, locataires d'un logement de trois chambres et plus à la moyenne de la ville de Gatineau (« Gatineau (V) » de la SCHL), au loyer de 1 506 $ par mois, chauffage non compris, chauffé à l'électricité d'Hydro-Québec (locaux et eau) ; adulte 1 : un revenu d'emploi de 85 000,00 $ d'un employeur du Québec, lieu de travail à Gatineau toute l'année ; adulte 2 : un revenu d'emploi de 55 000,00 $ d'un employeur du Québec, lieu de travail à Gatineau toute l'année ; chaque adulte couvert toute l'année par l'assurance médicaments de base du régime collectif auquel il a adhéré par son employeur, et les enfants par celui de l'adulte 1 ; trois enfants de 2, 7 et 9 ans au 31 décembre, sans revenu ; l'enfant de 2 ans gardé cinq jours par semaine toute l'année dans un service de garde subventionné (centre de la petite enfance), à la contribution réduite ; les enfants de 7 et 9 ans à l'école, sans frais de garde ; deux autos à essence, l'une de 15 000 km et l'autre de 8 000 km par an, chacune conduite par un adulte titulaire de son permis de conduire, sans point d'inaptitude ; aucun adulte en transport en commun ; aucune autre déduction ni aucun autre crédit.

Foyer type de la tâche 5.28 (décision du mainteneur du 2026-12-04, `couple-trois-enfants`) : le couple de [`gatineau-transport-family-85000-55000`](gatineau-transport-family-85000-55000.md) (`famille-garderie`) avec trois enfants, de 2, 7 et 9 ans, le plus jeune gardé dans les mêmes conditions, les deux autres à l'école, dans le même logement et avec les deux mêmes autos. Ce cas reprend ligne à ligne, avec leurs formulaires et leurs calculs, les cotisations des deux adultes, l'impôt de l'adulte 1 (seul change, sans changer de montant, le texte du montant pour époux ou conjoint de fait, qui lit le revenu net de l'adulte 2) et l'impôt du Québec de l'adulte 2, que la garde subventionnée ne change pas de `gatineau-transport-family-85000-55000`, et ses lignes du logement, des taxes de vente et des autos : le panier ne lit que le revenu d'emploi des adultes et le type de ménage, un couple avec enfants, quel que soit leur nombre. Il refait les lignes que les enfants changent : la déduction pour frais de garde de l'adulte 2, sur les frais du seul enfant gardé (2 518,65 $ au lieu de 5 037,30 $), et l'impôt fédéral qui en découlent, la garde et les prestations, chacune avec son calcul ci-dessous. Chaque ligne est aussi celle que `GET /comparisons` donne au même foyer, au cent (`?year=2026&income=85000&secondIncome=55000&child=2,5&child=7&child=9&bedrooms=three-bedrooms-or-more&heatingIncluded=false&car=15000&car=8000`). Ses relevés d'oracle sont pris sur ce cas, par le parcours du calculateur du revenu disponible du ministère des Finances du Québec, le 2026-12-04.

*Sections reprises de la feuille de [`gatineau-transport-family-85000-55000`](gatineau-transport-family-85000-55000.md), les lignes refaites à leur place, sous les captures prises sur ce cas.*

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
| T778, Déduction pour frais de garde d'enfants pour 2025 | `cra-t778-2025` | `2026-11-25-cra-t778-2025` |
| Annexe C, Crédit d’impôt pour frais de garde d’enfants, 2025 (TP-1.D.C) | `revenu-quebec-tp1-annexe-c-2025` | `2026-11-25-revenu-quebec-tp1-annexe-c-2025` |

Les données : `data/2026/federal/benefits.json` (préfixe `federal-benefits`), `data/2026/federal/childcare.json` (préfixe `federal-childcare`), `data/2026/federal/income-tax.json` (préfixe `federal`), `data/2026/federal/payroll.json` (préfixe `payroll`), `data/2026/quebec/benefits.json` (préfixe `quebec-benefits`), `data/2026/quebec/childcare.json` (préfixe `quebec-childcare`), `data/2026/quebec/income-tax.json` (préfixe `quebec`), `data/2026/quebec/payroll.json` (préfixe `quebec-payroll`). La colonne « Données » de chaque tableau donne le chemin JSON des valeurs que la ligne utilise, dans le fichier que son préfixe nomme.

## Règles d'arrondi

Celles des cas sans enfant (la feuille de [`gatineau-single-55000`](gatineau-single-55000.md), section « Règles d'arrondi ») : des montants en dollars et en cents, un produit de plus de deux décimales arrondi au cent, la moitié vers le haut, et l'impôt sur le revenu imposable par colonne. Chaque adulte se calcule sur sa propre déclaration ; le couple n'arrondit rien de plus, ses totaux sont des sommes. Les frais de garde d'une place sont son tarif journalier multiplié par ses jours de l'année, au cent.

## Hypothèses et points d'interprétation

- **Les hypothèses des couples sans enfant.** Chaque adulte se calcule sur sa propre déclaration, comme un adulte d'un couple de son côté, et en reprend les hypothèses et les points d'interprétation (la feuille de [`gatineau-couple-55000-55000`](gatineau-couple-55000-55000.md) : un seul montant pour époux ou conjoint de fait au fédéral, demandé par l'adulte 1, le transfert des crédits entre conjoints du Québec, l'assurance médicaments d'un régime collectif), sauf ce que les enfants changent ci-dessous.
- **Les enfants.** Trois enfants de 2, 7 et 9 ans au 31 décembre 2026, sans revenu, qui vivent toute l'année avec les deux adultes, sans déficience ni garde partagée. L'enfant de 2 ans est gardé ; ceux de 7 et 9 ans vont à l'école, sans frais de garde (aucune garde avant ou après l'école dans ce cas). L'âge du 31 décembre décide des plafonds de la garde (moins de 7 ans à la fin de l'année pour la T778 et l'annexe C) et des montants des prestations ; aucun enfant ne change de tranche d'âge des prestations de juillet 2026 à juin 2027 (l'enfant de 7 ans a ses 6 ans dès 2025, et l'ACE le compte de 6 à 17 ans toute la période).
- **La contribution réduite.** Une place subventionnée (CPE, garderie subventionnée ou milieu familial reconnu) coûte 9,65 $ par jour, pour 261 journées au plus par enfant et par année (`quebec-childcare $.reducedContribution.dailyRate`, `$.reducedContribution.maximumDaysPerYear`) : cinq jours par semaine toute l'année, les 261 jours de semaine de 2026, soit 2 518,65 $ par enfant.
- **Déduction pour frais de garde** (T778, ligne 21400, capture `2026-11-25-cra-t778-2025`) : « la personne ayant le revenu net le moins élevé (y compris un revenu nul) doit remplir ce formulaire » (T778, page 1) : l'adulte 2. Elle est la moins élevée des frais payés (ligne 5), de 8 000 $ par enfant de moins de 7 ans à la fin de l'année (ligne 4, `federal-childcare $.childcareExpenseDeduction.annualLimitUnder7`) et des deux tiers de son revenu gagné (ligne 6, `$.childcareExpenseDeduction.earnedIncomeLimit`) : 2 518,65 $. Elle vaut pour une place subventionnée aussi (tâche 2.9) et baisse le revenu net, donc l'impôt fédéral et les prestations fédérales ; le Québec n'a pas de déduction pour frais de garde.
- **Crédit d'impôt pour frais de garde d'enfants** (annexe C, capture `2026-11-25-revenu-quebec-tp1-annexe-c-2025`) : la contribution réduite n'y donne pas droit (tâche 2.9 ; guide de la TP-1 de 2025, ligne 455, qui renvoie à l'IN-103 ; l'annexe C ne retient que les frais « donnant droit au crédit », case E du relevé 24, ligne 26.1). Les frais admissibles sont nuls et le crédit aussi ; le revenu familial de la ligne 80 est écrit quand même. Le calculateur de Finances Québec donne aussi un crédit nul.
- **Pas d'autre montant pour un enfant au Québec** : ni déduction pour frais de garde, ni montant pour enfant mineur, réservé à un enfant aux études professionnelles ou postsecondaires (tâche 2.9) ; l'aide pour les enfants passe par l'Allocation famille (ci-dessous). Les enfants sont couverts par l'assurance médicaments du régime collectif des parents.

## Adulte 1 : cotisations

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `adult-1.qpp.contributory-earnings` | Gains soumis aux cotisations de base et aux premières cotisations supplémentaires au RRQ | Annexe 8 (Québec), partie 2, ligne 7 | le moins élevé de 85 000,00 $ et 74 600,00 $, moins 3 500,00 $ = 71 100,00 $ | `quebec-payroll $.qpp.maximumPensionableEarnings`, `quebec-payroll $.qpp.basicExemption` | 71 100,00 $ |
| `adult-1.qpp.second-contributory-earnings` | Gains soumis aux deuxièmes cotisations supplémentaires au RRQ | Annexe 8 (Québec), partie 2, ligne 4 | le moins élevé de 85 000,00 $ et 85 000,00 $, moins 74 600,00 $, jamais négatif = 10 400,00 $ | `quebec-payroll $.qpp.additionalMaximumPensionableEarnings`, `quebec-payroll $.qpp.maximumPensionableEarnings` | 10 400,00 $ |
| `adult-1.qpp.base` | Cotisation de base au RRQ | Annexe 8 (Québec), partie 2, ligne 11 | 71 100,00 $ × 0,053 = 3 768,30 $ | `quebec-payroll $.qpp.baseRate` | 3 768,30 $ |
| `adult-1.qpp.first-enhancement` | Première cotisation supplémentaire au RRQ | Annexe 8 (Québec), partie 2, ligne 12 | 71 100,00 $ × 0,01 = 711,00 $ | `quebec-payroll $.qpp.firstEnhancementRate` | 711,00 $ |
| `adult-1.qpp.second-enhancement` | Deuxième cotisation supplémentaire au RRQ | Annexe 8 (Québec), partie 2, ligne 22 | 10 400,00 $ × 0,04 = 416,00 $ | `quebec-payroll $.qpp.secondEnhancementRate` | 416,00 $ |
| `adult-1.ei.insurable-earnings` | Rémunération assurable | T1, 31200 (case 24 du T4) | le moins élevé de 85 000,00 $ et 68 900,00 $ = 68 900,00 $ | `payroll $.ei.maximumInsurableEarnings` | 68 900,00 $ |
| `adult-1.ei.premium` | Cotisation de l'employé à l'assurance-emploi, au taux du Québec | T1, 31200 (case 18 du T4) | 68 900,00 $ × 0,013 = 895,70 $ | `payroll $.ei.quebecEmployeeRate` | 895,70 $ |
| `adult-1.qpip.insurable-earnings` | Gains assurables du RQAP | T1, 31205 (case 56 du T4 ; case I du relevé 1) | le moins élevé de 85 000,00 $ et 103 000,00 $ = 85 000,00 $ | `quebec-payroll $.qpip.maximumInsurableEarnings` | 85 000,00 $ |
| `adult-1.qpip.premium` | Cotisation de l'employé au RQAP | T1, 31205 (case 55 du T4 ; TP-1, ligne 97, case H du relevé 1) | 85 000,00 $ × 0,0043 = 365,50 $ | `quebec-payroll $.qpip.employeeRate` | 365,50 $ |

## Adulte 1 : impôt fédéral

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `adult-1.federal.employment-income` | Revenus d'emploi | T1, 10100 | revenu d'emploi brut, case 14 du T4 : 85 000,00 $ | aucune : lignes précédentes | 85 000,00 $ |
| `adult-1.federal.qpp-enhanced-deduction` | Déduction pour les cotisations bonifiées au RRQ | Annexe 8 (Québec), partie 2b, ligne 47 (puis T1, 22215) | `qpp.first-enhancement` 711,00 $ + `qpp.second-enhancement` 416,00 $ = 1 127,00 $ | `quebec-payroll $.qpp.federalTaxTreatment.deductionRate`, `quebec-payroll $.qpp.federalTaxTreatment.secondEnhancementDeductedShare` | 1 127,00 $ |
| `adult-1.federal.net-income` | Revenu net | T1, 23600 | 85 000,00 $ − 1 127,00 $ = 83 873,00 $ (aucune autre déduction) | aucune : lignes précédentes | 83 873,00 $ |
| `adult-1.federal.taxable-income` | Revenu imposable | T1, 26000 | ligne 23600, aucune déduction de l'étape 4 : 83 873,00 $ | aucune : lignes précédentes | 83 873,00 $ |
| `adult-1.federal.tax-on-taxable-income` | Impôt fédéral sur le revenu imposable | T1, étape 5, partie A, ligne 77 (puis 40400) | colonne 2 : constante 8 193,22 $ (impôt des tranches inférieures, 58523 × 0,14 = 8193,22, au cent) + (83 873,00 $ − 58 523,00 $) × 0,205 = 5196,75, arrondi à 5 196,75 $ ; total 13 389,97 $ | `federal $.brackets[0].rate`, `federal $.brackets[0].upTo`, `federal $.brackets[1].rate`, `federal $.brackets[1].upTo` | 13 389,97 $ |
| `adult-1.federal.basic-personal-amount` | Montant personnel de base | T1, 30000 | ligne 23600 (83 873,00 $) de 181 440,00 $ ou moins : maximum 16 452,00 $ | `federal $.basicPersonalAmount.maximum`, `federal $.basicPersonalAmount.minimum`, `federal $.basicPersonalAmount.reductionStartsAbove`, `federal $.basicPersonalAmount.reductionEndsAt` | 16 452,00 $ |
| `adult-1.federal.spouse-amount` | Montant pour époux ou conjoint de fait | Annexe 5, lignes 1 à 5 (puis T1, 30300) | annexe 5, lignes 1 à 5 : 16 452,00 $ (ligne 30000 du demandeur) − revenu net du conjoint 51 966,35 $, jamais négatif = 0,00 $ | `federal $.spouseAmount.maximum`, `federal $.spouseAmount.minimum`, `federal $.basicPersonalAmount.reductionStartsAbove`, `federal $.basicPersonalAmount.reductionEndsAt` | 0,00 $ |
| `adult-1.federal.qpp-base-amount` | Cotisations de base au RRQ pour les revenus d'emploi | Annexe 8 (Québec), partie 2b, ligne 35 (puis T1, 30800) | cotisation de base requise : `qpp.base` = 3 768,30 $ | `quebec-payroll $.qpp.federalTaxTreatment.creditRate` | 3 768,30 $ |
| `adult-1.federal.ei-premium-amount` | Cotisations à l'assurance-emploi | T1, 31200 | case 18 du T4 : `ei.premium` = 895,70 $ | aucune : lignes précédentes | 895,70 $ |
| `adult-1.federal.qpip-premium-amount` | Cotisations au régime provincial d'assurance parentale (RPAP) | T1, 31205 | case 55 du T4 : `qpip.premium` = 365,50 $ | `quebec-payroll $.qpip.federalTaxTreatment.creditShare` | 365,50 $ |
| `adult-1.federal.canada-employment-amount` | Montant canadien pour emploi | T1, 31260 | le moins élevé de 1 501,00 $ et de la ligne 10100 (85 000,00 $) = 1 501,00 $ | `federal $.canadaEmploymentAmount` | 1 501,00 $ |
| `adult-1.federal.spouse-transfer` | Montants transférés de l'époux ou conjoint de fait | Annexe 2, lignes 1 à 13 (puis T1, 32600) | annexe 2 : aucun montant transférable du conjoint = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-1.federal.credit-amounts` | Total des montants des crédits non remboursables | T1, 33500 | 16 452,00 $ + 0,00 $ + 3 768,30 $ + 895,70 $ + 365,50 $ + 1 501,00 $ + 0,00 $ = 22 982,50 $ | aucune : lignes précédentes | 22 982,50 $ |
| `adult-1.federal.non-refundable-credits` | Crédits d'impôt non remboursables fédéraux | T1, 33800 (puis 35000) | 22 982,50 $ × 0,14 = 3217,55, arrondi à 3 217,55 $ | `federal $.nonRefundableCreditRate` | 3 217,55 $ |
| `adult-1.federal.basic-tax` | Impôt fédéral de base | T1, 42900 | 13 389,97 $ − 3 217,55 $, jamais négatif = 10 172,42 $ | aucune : lignes précédentes | 10 172,42 $ |
| `adult-1.federal.net-tax` | Impôt fédéral net | T1, 42000 | aucun crédit des lignes 40500 à 41800 : 10 172,42 $ | aucune : lignes précédentes | 10 172,42 $ |
| `adult-1.federal.quebec-abatement` | Abattement du Québec remboursable | T1, 44000 | 10 172,42 $ × 0,165 = 1678,4493, arrondi à 1 678,45 $ | `federal $.quebecAbatementRate` | 1 678,45 $ |

## Adulte 1 : impôt du Québec

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `adult-1.quebec.employment-income` | Revenus d'emploi | TP-1, 101 (case A du relevé 1) | case A du relevé 1 : 85 000,00 $ | aucune : lignes précédentes | 85 000,00 $ |
| `adult-1.quebec.worker-deduction` | Déduction pour travailleur | Grille de calcul 201, lignes 1 à 9 (puis TP-1, 201) | le moins élevé de 85 000,00 $ × 0,06 = 5 100,00 $ et de 1 450,00 $ = 1 450,00 $ | `quebec $.workerDeduction.rate`, `quebec $.workerDeduction.maximum` | 1 450,00 $ |
| `adult-1.quebec.qpp-deduction` | Déduction pour cotisation au RRQ | Annexe U, partie B, ligne 23 (puis TP-1, 248) | annexe U, partie B : `qpp.first-enhancement` 711,00 $ + `qpp.second-enhancement` 416,00 $ = 1 127,00 $ | `quebec-payroll $.qpp.quebecTaxTreatment.deductionRate`, `quebec-payroll $.qpp.quebecTaxTreatment.secondEnhancementDeductedShare` | 1 127,00 $ |
| `adult-1.quebec.net-income` | Revenu net | TP-1, 275 (lignes 254 et 256) | 85 000,00 $ − 1 450,00 $ − 1 127,00 $ = 82 423,00 $ | aucune : lignes précédentes | 82 423,00 $ |
| `adult-1.quebec.taxable-income` | Revenu imposable | TP-1, 299 | ligne 275, aucune déduction des lignes 276 à 297 : 82 423,00 $ | aucune : lignes précédentes | 82 423,00 $ |
| `adult-1.quebec.tax-on-taxable-income` | Impôt sur le revenu imposable | Grille de calcul 401, ligne 8 (puis TP-1, 401) | colonne 2 : constante 7 608,30 $ (impôt des tranches inférieures, 54345 × 0,14 = 7608,3, au cent) + (82 423,00 $ − 54 345,00 $) × 0,19 = 5334,82, arrondi à 5 334,82 $ ; total 12 943,12 $ | `quebec $.brackets[0].rate`, `quebec $.brackets[0].upTo`, `quebec $.brackets[1].rate`, `quebec $.brackets[1].upTo` | 12 943,12 $ |
| `adult-1.quebec.basic-personal-amount` | Montant personnel de base | TP-1, 350 (puis 359) | montant de 2026 : 18 952,00 $ | `quebec $.basicPersonalAmount` | 18 952,00 $ |
| `adult-1.quebec.living-alone-amount` | Montant pour personne vivant seule | Annexe B, partie B, ligne 20 (puis 32, 34 et TP-1, 361) | les conjoints vivent ensemble : ligne 20 nulle = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-1.quebec.credit-amounts` | Total des montants des crédits non remboursables | TP-1, 377 | 18 952,00 $ + 0,00 $ = 18 952,00 $ | aucune : lignes précédentes | 18 952,00 $ |
| `adult-1.quebec.non-refundable-credits` | Crédits d'impôt non remboursables | TP-1, 377.1 (puis 399) | 18 952,00 $ × 0,14 = 2653,28, arrondi à 2 653,28 $ | `quebec $.nonRefundableCreditRate` | 2 653,28 $ |
| `adult-1.quebec.tax-before-transfer` | Impôt avant le transfert entre conjoints | TP-1, 430 (lignes 413 et 425) | 12 943,12 $ − 2 653,28 $, sans plancher = 10 289,84 $ | aucune : lignes précédentes | 10 289,84 $ |
| `adult-1.quebec.spouse-transfer` | Crédits transférés d'un conjoint à l'autre | TP-1, 431 | le conjoint n'a aucun crédit inutilisé à transférer : 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-1.quebec.tax-after-credits` | Impôt après les crédits non remboursables et le transfert entre conjoints | TP-1, 432 (ligne 430 moins ligne 431) | ligne 432 : 10 289,84 $ − 0,00 $, jamais négatif = 10 289,84 $ | aucune : lignes précédentes | 10 289,84 $ |
| `adult-1.quebec.health-services-fund` | Cotisation au Fonds des services de santé | TP-1, 446 | aucun revenu autre qu'un revenu d'emploi (annexe F) : 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-1.quebec.drug-insurance-premium` | Cotisation au régime d'assurance médicaments du Québec | TP-1, 447 (case 449) | couvert toute l'année par un régime collectif (case 449) : 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-1.quebec.tax` | Impôt et cotisations du Québec | TP-1, 450 | 10 289,84 $ + 0,00 $ + 0,00 $ = 10 289,84 $ | aucune : lignes précédentes | 10 289,84 $ |

## Adulte 1 : total

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `adult-1.total.contributions` | Cotisations retenues (RRQ, AE et RQAP) | aucun : somme propre au simulateur | `qpp.base` 3 768,30 $ + `qpp.first-enhancement` 711,00 $ + `qpp.second-enhancement` 416,00 $ + `ei.premium` 895,70 $ + `qpip.premium` 365,50 $ = 6 156,50 $ | aucune : lignes précédentes | 6 156,50 $ |
| `adult-1.total.income-tax` | Impôt fédéral net après l'abattement et impôt du Québec | aucun : T1, 43500 moins 44000, plus TP-1, 450 | `federal.net-tax` 10 172,42 $ − `federal.quebec-abatement` 1 678,45 $ + `quebec.tax` 10 289,84 $ = 18 783,81 $ | aucune : lignes précédentes | 18 783,81 $ |
| `adult-1.total.taxes-and-contributions` | Impôts et cotisations | aucun : somme propre au simulateur | 6 156,50 $ + 18 783,81 $ = 24 940,31 $ | aucune : lignes précédentes | 24 940,31 $ |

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
| `adult-2.federal.employment-income` | Revenus d'emploi | T1, 10100 | revenu d'emploi brut, case 14 du T4 : 55 000,00 $ | aucune : lignes précédentes | 55 000,00 $ |
| `adult-2.federal.childcare-expense-deduction` | Déduction pour frais de garde d'enfants (familles), demandée par l'adulte au revenu net le plus bas | T778, partie B, lignes 4 à 9 (puis T1, 21400) | le moins élevé de la ligne 4 (1 enfant de moins de 7 ans × 8 000,00 $ = 8 000,00 $, plus le plafond des enfants de 7 et 9 ans, qui n'ont pas de frais et ne changent pas la déduction), des frais payés de la ligne 5 (`childcare.fees`, 2 518,65 $) et des deux tiers du revenu gagné de la ligne 6 (55 000,00 $ × 2/3 = 36 666,67 $) ; ligne 8 nulle = 2 518,65 $ | `federal-childcare $.childcareExpenseDeduction.annualLimitUnder7`, `federal-childcare $.childcareExpenseDeduction.earnedIncomeLimit.numerator`, `federal-childcare $.childcareExpenseDeduction.earnedIncomeLimit.denominator` | 2 518,65 $ |
| `adult-2.federal.qpp-enhanced-deduction` | Déduction pour les cotisations bonifiées au RRQ | Annexe 8 (Québec), partie 2b, ligne 47 (puis T1, 22215) | `qpp.first-enhancement` 515,00 $ + `qpp.second-enhancement` 0,00 $ = 515,00 $ | `quebec-payroll $.qpp.federalTaxTreatment.deductionRate`, `quebec-payroll $.qpp.federalTaxTreatment.secondEnhancementDeductedShare` | 515,00 $ |
| `adult-2.federal.net-income` | Revenu net | T1, 23600 | 55 000,00 $ − 2 518,65 $ − 515,00 $ = 51 966,35 $ (aucune autre déduction) | aucune : lignes précédentes | 51 966,35 $ |
| `adult-2.federal.taxable-income` | Revenu imposable | T1, 26000 | ligne 23600, aucune déduction de l'étape 4 : 51 966,35 $ | aucune : lignes précédentes | 51 966,35 $ |
| `adult-2.federal.tax-on-taxable-income` | Impôt fédéral sur le revenu imposable | T1, étape 5, partie A, ligne 77 (puis 40400) | 51 966,35 $ × 0,14 = 7275,289, arrondi à 7 275,29 $ | `federal $.brackets[0].rate`, `federal $.brackets[0].upTo` | 7 275,29 $ |
| `adult-2.federal.basic-personal-amount` | Montant personnel de base | T1, 30000 | ligne 23600 (51 966,35 $) de 181 440,00 $ ou moins : maximum 16 452,00 $ | `federal $.basicPersonalAmount.maximum`, `federal $.basicPersonalAmount.minimum`, `federal $.basicPersonalAmount.reductionStartsAbove`, `federal $.basicPersonalAmount.reductionEndsAt` | 16 452,00 $ |
| `adult-2.federal.spouse-amount` | Montant pour époux ou conjoint de fait | Annexe 5, lignes 1 à 5 (puis T1, 30300) | l'adulte 1 demande le montant pour époux ou conjoint de fait : 0,00 $ | `federal $.spouseAmount.maximum`, `federal $.spouseAmount.minimum`, `federal $.basicPersonalAmount.reductionStartsAbove`, `federal $.basicPersonalAmount.reductionEndsAt` | 0,00 $ |
| `adult-2.federal.qpp-base-amount` | Cotisations de base au RRQ pour les revenus d'emploi | Annexe 8 (Québec), partie 2b, ligne 35 (puis T1, 30800) | cotisation de base requise : `qpp.base` = 2 729,50 $ | `quebec-payroll $.qpp.federalTaxTreatment.creditRate` | 2 729,50 $ |
| `adult-2.federal.ei-premium-amount` | Cotisations à l'assurance-emploi | T1, 31200 | case 18 du T4 : `ei.premium` = 715,00 $ | aucune : lignes précédentes | 715,00 $ |
| `adult-2.federal.qpip-premium-amount` | Cotisations au régime provincial d'assurance parentale (RPAP) | T1, 31205 | case 55 du T4 : `qpip.premium` = 236,50 $ | `quebec-payroll $.qpip.federalTaxTreatment.creditShare` | 236,50 $ |
| `adult-2.federal.canada-employment-amount` | Montant canadien pour emploi | T1, 31260 | le moins élevé de 1 501,00 $ et de la ligne 10100 (55 000,00 $) = 1 501,00 $ | `federal $.canadaEmploymentAmount` | 1 501,00 $ |
| `adult-2.federal.spouse-transfer` | Montants transférés de l'époux ou conjoint de fait | Annexe 2, lignes 1 à 13 (puis T1, 32600) | annexe 2 : aucun montant transférable du conjoint = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-2.federal.credit-amounts` | Total des montants des crédits non remboursables | T1, 33500 | 16 452,00 $ + 0,00 $ + 2 729,50 $ + 715,00 $ + 236,50 $ + 1 501,00 $ + 0,00 $ = 21 634,00 $ | aucune : lignes précédentes | 21 634,00 $ |
| `adult-2.federal.non-refundable-credits` | Crédits d'impôt non remboursables fédéraux | T1, 33800 (puis 35000) | 21 634,00 $ × 0,14 = 3028,76, arrondi à 3 028,76 $ | `federal $.nonRefundableCreditRate` | 3 028,76 $ |
| `adult-2.federal.basic-tax` | Impôt fédéral de base | T1, 42900 | 7 275,29 $ − 3 028,76 $, jamais négatif = 4 246,53 $ | aucune : lignes précédentes | 4 246,53 $ |
| `adult-2.federal.net-tax` | Impôt fédéral net | T1, 42000 | aucun crédit des lignes 40500 à 41800 : 4 246,53 $ | aucune : lignes précédentes | 4 246,53 $ |
| `adult-2.federal.quebec-abatement` | Abattement du Québec remboursable | T1, 44000 | 4 246,53 $ × 0,165 = 700,67745, arrondi à 700,68 $ | `federal $.quebecAbatementRate` | 700,68 $ |

## Adulte 2 : impôt du Québec

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `adult-2.quebec.employment-income` | Revenus d'emploi | TP-1, 101 (case A du relevé 1) | case A du relevé 1 : 55 000,00 $ | aucune : lignes précédentes | 55 000,00 $ |
| `adult-2.quebec.worker-deduction` | Déduction pour travailleur | Grille de calcul 201, lignes 1 à 9 (puis TP-1, 201) | le moins élevé de 55 000,00 $ × 0,06 = 3 300,00 $ et de 1 450,00 $ = 1 450,00 $ | `quebec $.workerDeduction.rate`, `quebec $.workerDeduction.maximum` | 1 450,00 $ |
| `adult-2.quebec.qpp-deduction` | Déduction pour cotisation au RRQ | Annexe U, partie B, ligne 23 (puis TP-1, 248) | annexe U, partie B : `qpp.first-enhancement` 515,00 $ + `qpp.second-enhancement` 0,00 $ = 515,00 $ | `quebec-payroll $.qpp.quebecTaxTreatment.deductionRate`, `quebec-payroll $.qpp.quebecTaxTreatment.secondEnhancementDeductedShare` | 515,00 $ |
| `adult-2.quebec.net-income` | Revenu net | TP-1, 275 (lignes 254 et 256) | 55 000,00 $ − 1 450,00 $ − 515,00 $ = 53 035,00 $ | aucune : lignes précédentes | 53 035,00 $ |
| `adult-2.quebec.taxable-income` | Revenu imposable | TP-1, 299 | ligne 275, aucune déduction des lignes 276 à 297 : 53 035,00 $ | aucune : lignes précédentes | 53 035,00 $ |
| `adult-2.quebec.tax-on-taxable-income` | Impôt sur le revenu imposable | Grille de calcul 401, ligne 8 (puis TP-1, 401) | 53 035,00 $ × 0,14 = 7 424,90 $ | `quebec $.brackets[0].rate`, `quebec $.brackets[0].upTo` | 7 424,90 $ |
| `adult-2.quebec.basic-personal-amount` | Montant personnel de base | TP-1, 350 (puis 359) | montant de 2026 : 18 952,00 $ | `quebec $.basicPersonalAmount` | 18 952,00 $ |
| `adult-2.quebec.living-alone-amount` | Montant pour personne vivant seule | Annexe B, partie B, ligne 20 (puis 32, 34 et TP-1, 361) | les conjoints vivent ensemble : ligne 20 nulle = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-2.quebec.credit-amounts` | Total des montants des crédits non remboursables | TP-1, 377 | 18 952,00 $ + 0,00 $ = 18 952,00 $ | aucune : lignes précédentes | 18 952,00 $ |
| `adult-2.quebec.non-refundable-credits` | Crédits d'impôt non remboursables | TP-1, 377.1 (puis 399) | 18 952,00 $ × 0,14 = 2653,28, arrondi à 2 653,28 $ | `quebec $.nonRefundableCreditRate` | 2 653,28 $ |
| `adult-2.quebec.tax-before-transfer` | Impôt avant le transfert entre conjoints | TP-1, 430 (lignes 413 et 425) | 7 424,90 $ − 2 653,28 $, sans plancher = 4 771,62 $ | aucune : lignes précédentes | 4 771,62 $ |
| `adult-2.quebec.spouse-transfer` | Crédits transférés d'un conjoint à l'autre | TP-1, 431 | le conjoint n'a aucun crédit inutilisé à transférer : 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-2.quebec.tax-after-credits` | Impôt après les crédits non remboursables et le transfert entre conjoints | TP-1, 432 (ligne 430 moins ligne 431) | ligne 432 : 4 771,62 $ − 0,00 $, jamais négatif = 4 771,62 $ | aucune : lignes précédentes | 4 771,62 $ |
| `adult-2.quebec.health-services-fund` | Cotisation au Fonds des services de santé | TP-1, 446 | aucun revenu autre qu'un revenu d'emploi (annexe F) : 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-2.quebec.drug-insurance-premium` | Cotisation au régime d'assurance médicaments du Québec | TP-1, 447 (case 449) | couvert toute l'année par un régime collectif (case 449) : 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-2.quebec.tax` | Impôt et cotisations du Québec | TP-1, 450 | 4 771,62 $ + 0,00 $ + 0,00 $ = 4 771,62 $ | aucune : lignes précédentes | 4 771,62 $ |

## Adulte 2 : total

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `adult-2.total.contributions` | Cotisations retenues (RRQ, AE et RQAP) | aucun : somme propre au simulateur | `qpp.base` 2 729,50 $ + `qpp.first-enhancement` 515,00 $ + `qpp.second-enhancement` 0,00 $ + `ei.premium` 715,00 $ + `qpip.premium` 236,50 $ = 4 196,00 $ | aucune : lignes précédentes | 4 196,00 $ |
| `adult-2.total.income-tax` | Impôt fédéral net après l'abattement et impôt du Québec | aucun : T1, 43500 moins 44000, plus TP-1, 450 | `federal.net-tax` 4 246,53 $ − `federal.quebec-abatement` 700,68 $ + `quebec.tax` 4 771,62 $ = 8 317,47 $ | aucune : lignes précédentes | 8 317,47 $ |
| `adult-2.total.taxes-and-contributions` | Impôts et cotisations | aucun : somme propre au simulateur | 4 196,00 $ + 8 317,47 $ = 12 513,47 $ | aucune : lignes précédentes | 12 513,47 $ |

## Total du couple

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `total.contributions` | Cotisations du couple | aucun : somme propre au simulateur | `adult-1.total.contributions` 6 156,50 $ + `adult-2.total.contributions` 4 196,00 $ = 10 352,50 $ | aucune : lignes précédentes | 10 352,50 $ |
| `total.income-tax` | Impôts sur le revenu du couple | aucun : somme propre au simulateur | `adult-1.total.income-tax` 18 783,81 $ + `adult-2.total.income-tax` 8 317,47 $ = 27 101,28 $ | aucune : lignes précédentes | 27 101,28 $ |
| `total.taxes-and-contributions` | Impôts et cotisations du couple | aucun : somme propre au simulateur | 10 352,50 $ + 27 101,28 $ = 37 453,78 $ | aucune : lignes précédentes | 37 453,78 $ |

## Impôts et cotisations

Total « impôts et cotisations » du couple : **37 453,78 $**, soit les impôts sur le revenu (27 101,28 $) et les cotisations (10 352,50 $) ; l'adulte 1 en paie 24 940,31 $, l'adulte 2 12 513,47 $. Le crédit remboursable de la province pour frais de garde n'y est pas : il réduit le coût de la garde, ci-dessous.

## Garde des enfants

Ce que la garde coûte au foyer dans l'année : les frais payés, moins le crédit remboursable du Québec qui les réduit ; `childcare.total` (2 518,65 $) se retranche de ce qu'il reste au foyer. La déduction fédérale pour frais de garde est une ligne de l'adulte qui la demande (`federal.childcare-expense-deduction`), dans son impôt fédéral ci-dessus : elle baisse son revenu net, donc ses impôts.

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `childcare.fees` | Frais de garde d'enfants payés dans l'année (familles) | T778, partie A, ligne 67950 (puis partie B, ligne 5) | 9,65 $ × 261 jours = 2 518,65 $ | `quebec-childcare $.reducedContribution.dailyRate`, `quebec-childcare $.reducedContribution.maximumDaysPerYear` | 2 518,65 $ |
| `childcare.quebec-credit.eligible-expenses` | Frais de garde admissibles au crédit d'impôt du Québec | Annexe C, ligne 85 (lignes 39 à 50) | la contribution réduite ne donne pas droit au crédit : lignes 39 à 85 nulles = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `childcare.quebec-credit.family-income` | Revenu familial du crédit d'impôt pour frais de garde d'enfants du Québec | Annexe C, ligne 80 (lignes 76 et 78) | 82 423,00 $ + 53 035,00 $ = 135 458,00 $ | aucune : lignes précédentes | 135 458,00 $ |
| `childcare.quebec-credit.credit` | Crédit d'impôt remboursable pour frais de garde d'enfants du Québec | Annexe C, lignes 92 à 98 (puis TP-1, 455) | taux du barème selon 135 458,00 $ : plus de 122 290,00 $ : 67 % ; 0,00 $ × 67 % = 0,00 $ | `quebec-childcare $.childcareTaxCredit.rates[7].rate`, `quebec-childcare $.childcareTaxCredit.rates[6].upTo` | 0,00 $ |
| `childcare.total` | Coût net de la garde : les frais moins le crédit remboursable de la province | aucun : somme propre au simulateur | 2 518,65 $ − 0,00 $ = 2 518,65 $ | aucune : lignes précédentes | 2 518,65 $ |

## Allocations et crédits remboursables

Les allocations et les crédits remboursables que le foyer reçoit pour la période de juillet 2026 à juin 2027, calculés sur le revenu de l'année de base pris égal à celui du cas (D6), sauf la prime au travail, celle de l'année 2026. Chaque ligne `benefits.*` est positive ou nulle, et `benefits.total` s'ajoute à ce qu'il reste : revenu d'emploi, moins `total.taxes-and-contributions` et `childcare.total`, plus `benefits.total`. Les prestations d'un couple sont celles du foyer : leurs lignes n'ont pas de préfixe d'adulte.

- **Allocation canadienne pour enfants** (ACE, `federal-benefits $.canadaChildBenefit`) : le montant maximal de chaque enfant selon son âge (moins de 6 ans ou de 6 à 17 ans), moins la réduction selon le revenu familial net rajusté et le nombre d'enfants, à deux taux au-delà de ses deux seuils ; calcul de l'ARC, sans formulaire du contribuable.
- **ACEBE d'un couple** : le montant des deux adultes et un montant par enfant de moins de 19 ans, sans supplément pour personne seule.
- **Crédit pour la solidarité** : la composante relative au logement s'augmente d'un montant par enfant (annexe D) ; le couple a le montant du conjoint dans la composante TVQ.
- **Prime au travail** : les taux et les seuils d'un foyer avec un enfant à charge (annexe P) ; elle est nulle pour ce revenu familial.
- **Supplément pour l'achat de fournitures scolaires** : 127 $ par enfant de 4 à 16 ans au 30 septembre, pour l'année scolaire 2026-2027, quel que soit le revenu familial (`quebec-benefits $.schoolSuppliesSupplement`) : versé en juillet 2026, il ne dépend pas des paramètres de 2027 de l'Allocation famille et a sa ligne, pour les enfants de 7 et 9 ans ; l'enfant de 2 ans n'y a pas droit.
- **Allocation famille : aucune ligne pour l'instant.** Ses montants de janvier à juin 2027 (`$.familyAllowance.periods[1]` de `data/2026/quebec/benefits.json`) ne sont pas publiés le 2026-11-25. Décision du mainteneur du 2026-11-25 (tâche 2.13) : le cas gagnera ses lignes de l'Allocation famille quand Finances Québec publiera les paramètres de 2027, et repassera alors à `captured`. D'ici là, `benefits.total` ne la compte pas, et le relevé de Finances Québec, qui en calcule une pour 2026, n'est pas comparé sur ce montant.
- **ACT** : aucune ligne, comme pour les foyers sans enfant de Gatineau (décision du mainteneur du 2026-11-25, tâche 2.10).
- **Versement spécial pour l'épicerie et l'énergie** : écarté, sans ligne (décision du mainteneur du 2026-11-26, `docs/product/roadmap.md`, phase 3, « Avant de créer les tâches », travail E). Le bulletin d'information 2026-4 du ministère des Finances du Québec du 25 mai 2026 (`finances-quebec-bulletin-2026-4`, autorité A, capture `2026-11-26-finances-quebec-bulletin-2026-4`, section 1, pages 3 à 7) l'instaure comme un crédit d'impôt remboursable « pour l’année d’imposition 2025 » : une aide ponctuelle, non réductible selon le revenu, de 100 $ pour une personne seule ou de 150 $ pour un couple, plus 50 $ par ménage qui a des enfants mineurs au 1er avril 2026. Sa date de versement : « à compter du 4 juin 2026, sans avoir à en faire la demande » (page 6). Ses conditions : le particulier admissible est celui « qui se qualifie à titre de particulier admissible au crédit d’impôt pour la solidarité à l’égard de la période de versement ayant commencé le 1er juillet 2025 et se terminant le 30 juin 2026 relative à l’année de référence qui a pris fin le 31 décembre 2024 » (page 4), qui devait donc, entre autres, résider au Québec à la fin de 2024, et il n'y a pas droit s'il « a cessé de résider au Québec avant le 1er avril 2026 » (page 7). Son document explicatif (`finances-quebec-bulletin-2026-4-information-complementaire`, autorité A, capture `2026-11-26-finances-quebec-bulletin-2026-4-information-complementaire`, section 1) le dit « un versement forfaitaire unique non réductible », réservé aux ménages qui bénéficient « du crédit d’impôt pour la solidarité relativement à la période de versement allant de juillet 2025 à juin 2026 ». Il ne touche donc pas la période de juillet 2026 à juin 2027 que suivent les prestations du cas (D6) : versé en juin 2026, au titre de 2025, à qui résidait au Québec à la fin de 2024, il n'est pas dû au foyer qui s'installe à Gatineau en 2026. Le calculateur de Finances Québec, qui le compte dans son année 2026, n'en donne aucun pour ce foyer (un tiret) : aucun écart avec son relevé.

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `benefits.adjusted-family-net-income` | Revenu familial net rajusté des prestations de l'ARC | aucun : revenu net de la T1 | 83 873,00 $ + 51 966,35 $ = 135 839,35 $ | aucune : lignes précédentes | 135 839,35 $ |
| `benefits.canada-child.base-amount` | Montant maximal de l'Allocation canadienne pour enfants (ACE), selon l'âge des enfants (familles) | aucun : calcul de l'ARC | 1 enfant de moins de 6 ans × 8 157,00 $ + 2 enfants de 6 à 17 ans × 6 883,00 $ = 21 923,00 $ | `federal-benefits $.canadaChildBenefit.maximumPerChildUnder6`, `federal-benefits $.canadaChildBenefit.maximumPerChild6To17` | 21 923,00 $ |
| `benefits.canada-child.reduction` | Réduction de l'ACE selon le revenu familial net rajusté et le nombre d'enfants | aucun : calcul de l'ARC | 3 enfants, revenu au-delà de 82 847,00 $ : 8 476,00 $ + (135 839,35 $ − 82 847,00 $) × 0,08 = 12 715,39 $ | `federal-benefits $.canadaChildBenefit.secondReductionThreshold`, `federal-benefits $.canadaChildBenefit.reductions[2].secondBaseAmount`, `federal-benefits $.canadaChildBenefit.reductions[2].secondRate` | 12 715,39 $ |
| `benefits.canada-child.benefit` | Allocation canadienne pour enfants | aucun : calcul de l'ARC | 21 923,00 $ − 12 715,39 $, jamais négatif = 9 207,61 $ | aucune : lignes précédentes | 9 207,61 $ |
| `benefits.groceries.base-amount` | Montants de base de l'ACEBE | aucun : calcul de l'ARC | 445,00 $ pour l'adulte + 445,00 $ pour le conjoint = 890,00 $ | `federal-benefits $.groceriesAndEssentialsBenefit.adultAmount`, `federal-benefits $.groceriesAndEssentialsBenefit.spouseAmount` | 890,00 $ |
| `benefits.groceries.child-amount` | Montants pour enfants de l'ACEBE (familles ; le premier enfant d'un parent seul au montant d'un conjoint) | aucun : calcul de l'ARC | 3 enfants de moins de 19 ans × 234,00 $ = 702,00 $ | `federal-benefits $.groceriesAndEssentialsBenefit.childAmount` | 702,00 $ |
| `benefits.groceries.single-supplement` | Supplément pour personne seule de l'ACEBE | aucun : calcul de l'ARC | couple : aucun supplément pour personne seule = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `benefits.groceries.reduction` | Réduction de l'ACEBE selon le revenu familial net rajusté | aucun : calcul de l'ARC | (135 839,35 $ − 46 432,00 $, nul si négatif) × 0,05 = 4 470,37 $ | `federal-benefits $.groceriesAndEssentialsBenefit.reductionThreshold`, `federal-benefits $.groceriesAndEssentialsBenefit.reductionRate` | 4 470,37 $ |
| `benefits.groceries.benefit` | Allocation canadienne pour l'épicerie et les besoins essentiels (ACEBE) | aucun : calcul de l'ARC | 890,00 $ + 702,00 $ + 0,00 $ − 4 470,37 $, jamais négatif = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `benefits.quebec-family-income` | Revenu familial du Québec | Annexe P, partie C, ligne 54 | 82 423,00 $ + 53 035,00 $ = 135 458,00 $ | aucune : lignes précédentes | 135 458,00 $ |
| `benefits.solidarity.qst-component` | Composante relative à la TVQ du crédit pour solidarité | Annexe D, partie B, ligne 40 | 363,00 $ + 363,00 $ pour le conjoint = 726,00 $ | `quebec-benefits $.solidarityCredit.qstComponent.baseAmount`, `quebec-benefits $.solidarityCredit.qstComponent.spouseAmount` | 726,00 $ |
| `benefits.solidarity.housing-component` | Composante relative au logement du crédit pour solidarité | Annexe D, partie A, lignes 32 et 33 | 906,00 $ + 3 enfants × 158,00 $ = 1 380,00 $ | `quebec-benefits $.solidarityCredit.housingComponent.coupleAmount`, `quebec-benefits $.solidarityCredit.housingComponent.amountPerChild` | 1 380,00 $ |
| `benefits.solidarity.reduction` | Réduction du crédit pour solidarité selon le revenu familial | aucun : calcul de Revenu Québec | (135 458,00 $ − 43 195,00 $, nul si négatif) × 0,06 = 5 535,78 $ | `quebec-benefits $.solidarityCredit.reductionThreshold`, `quebec-benefits $.solidarityCredit.reductionRate` | 5 535,78 $ |
| `benefits.solidarity.credit` | Crédit d'impôt pour solidarité | aucun : calcul de Revenu Québec | 726,00 $ + 1 380,00 $ − 5 535,78 $, sans descendre sous la composante TVQ seule réduite à 0,03 (0,00 $) = 0,00 $ | `quebec-benefits $.solidarityCredit.singleComponentReductionRate` | 0,00 $ |
| `benefits.work-premium.work-income` | Revenu de travail de la prime au travail | Annexe P, partie A, lignes 29 et 49 (puis partie E, ligne 64) | 85 000,00 $ + 55 000,00 $ = 140 000,00 $ | aucune : lignes précédentes | 140 000,00 $ |
| `benefits.work-premium.before-reduction` | Prime au travail avant la réduction | Annexe P, partie E, lignes 64 à 76 | (le moins élevé de 140 000,00 $ et de 19 828,00 $, moins 3 600,00 $) × 0,25 (taux avec un enfant à charge) = 4 057,00 $ | `quebec-benefits $.workPremium.couple.reductionThreshold`, `quebec-benefits $.workPremium.couple.workIncomeExclusion`, `quebec-benefits $.workPremium.couple.rateWithChild` | 4 057,00 $ |
| `benefits.work-premium.reduction` | Réduction de la prime au travail selon le revenu familial | Annexe P, partie E, lignes 78 à 83 | (135 458,00 $ − 19 828,00 $, nul si négatif) × 0,1 = 11 563,00 $ | `quebec-benefits $.workPremium.couple.reductionThreshold`, `quebec-benefits $.workPremium.reductionRate` | 11 563,00 $ |
| `benefits.work-premium.credit` | Crédit d'impôt relatif à la prime au travail | Annexe P, partie E, ligne 84 (puis 87, 89 et 90 ; TP-1, ligne 456) | 4 057,00 $ − 11 563,00 $, jamais négatif = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `benefits.school-supplies` | Supplément pour l'achat de fournitures scolaires (familles, enfants de 4 à 16 ans) | aucun : calcul de Retraite Québec | 2 enfants de 4 à 16 ans au 30 septembre 2026 (7 et 9 ans ; l'enfant de 2 ans n'y a pas droit) × 127,00 $ = 254,00 $ | `quebec-benefits $.schoolSuppliesSupplement.amount`, `quebec-benefits $.schoolSuppliesSupplement.minimumAge`, `quebec-benefits $.schoolSuppliesSupplement.maximumAge`, `quebec-benefits $.schoolSuppliesSupplement.ageDate.month`, `quebec-benefits $.schoolSuppliesSupplement.ageDate.day` | 254,00 $ |
| `benefits.total` | Allocations et crédits remboursables reçus | aucun : somme propre au simulateur | 9 207,61 $ + 0,00 $ + 0,00 $ + 0,00 $ + 254,00 $ = 9 461,61 $ | aucune : lignes précédentes | 9 461,61 $ |

## Relevés d'oracle

Chaque relevé compare les montants d'un oracle aux lignes du cas (`data/reference-cases/README.md`, « Relevés d'oracle ») : le montant de l'oracle sans son signe, le montant attendu (les lignes du cas qu'il couvre, la somme de celles qu'il ajoute moins celles qu'il retranche) et l'écart, oracle moins feuille. Un écart d'au plus un dollar est l'arrondi de l'oracle ou de ses versements ; chaque écart de plus d'un dollar a son explication sous le tableau. Les lignes qui composent un montant comparé (revenus, montants de base, réductions) sont couvertes par la comparaison de ce montant.

### Calculateur du revenu disponible du ministère des Finances du Québec

Calcul de votre revenu disponible 2025 et 2026 du ministère des Finances du Québec (`finances-quebec-calculateur-revenu-disponible`, autorité A, mis à jour le 18 juin 2026), colonne 2026, capture `2026-12-04-finances-quebec-revenu-disponible-gatineau-transport-family-three-children-85000-55000`, prise par le parcours `finances-quebec-revenu-disponible` de `tools/capture` (version 0.10.0) : « Couple », revenus de 85 000,00 $ et 55 000,00 $, chaque adulte de 40 ans, trois enfants : un enfant de 2 ans, 2 519 $ de frais, place « Subventionné » ; un enfant de 7 ans et un enfant de 9 ans, 0 $ de frais (le type de place, que le calculateur demande pour chaque enfant, est sans effet sans frais). Le calculateur prend des dollars entiers, au plus 15 000 $ de frais par enfant (le parcours saisit les frais de la feuille arrondis au dollar ; pour une place subventionnée, sa part de `childcare.fees`) ; il calcule le foyer entier, arrondit au dollar, affiche les impôts et les cotisations en négatif, ne demande pas le lieu de travail et suppose le régime public d'assurance médicaments.

| Montant de l'oracle | Lignes du cas | Oracle | Feuille | Écart |
|---|---|---|---|---|
| Régime fiscal du Québec : Impôt sur le revenu des particuliers, 2026 | `adult-1.quebec.tax-after-credits` + `adult-2.quebec.tax-after-credits` | 15 061,00 $ | 15 061,46 $ | −0,46 $ |
| Fonds des services de santé, 2026 | `adult-1.quebec.health-services-fund` + `adult-2.quebec.health-services-fund` | 0,00 $ | 0,00 $ | 0,00 $ |
| Régime d’assurance médicaments du Québec, 2026 (1) | `adult-1.quebec.drug-insurance-premium` + `adult-2.quebec.drug-insurance-premium` | 1 532,00 $ | 0,00 $ | +1 532,00 $ |
| Régime fiscal fédéral : Impôt sur le revenu des particuliers, 2026 | `adult-1.federal.net-tax` + `adult-2.federal.net-tax` − `adult-1.federal.quebec-abatement` − `adult-2.federal.quebec-abatement` | 12 040,00 $ | 12 039,82 $ | +0,18 $ |
| Impôt sur le revenu des particuliers, du Québec et fédéral, 2026 | `total.income-tax` | 27 101,00 $ | 27 101,28 $ | −0,28 $ |
| Régime de rentes du Québec (RRQ), 2026 | `adult-1.qpp.base` + `adult-1.qpp.first-enhancement` + `adult-1.qpp.second-enhancement` + `adult-2.qpp.base` + `adult-2.qpp.first-enhancement` + `adult-2.qpp.second-enhancement` | 8 140,00 $ | 8 139,80 $ | +0,20 $ |
| Assurance-emploi, 2026 | `adult-1.ei.premium` + `adult-2.ei.premium` | 1 611,00 $ | 1 610,70 $ | +0,30 $ |
| Régime québécois d’assurance parentale (RQAP), 2026 | `adult-1.qpip.premium` + `adult-2.qpip.premium` | 602,00 $ | 602,00 $ | 0,00 $ |
| Régime de rentes du Québec, assurance-emploi et RQAP, 2026 | `total.contributions` | 10 353,00 $ | 10 352,50 $ | +0,50 $ |
| Allocation canadienne pour l’épicerie et les besoins essentiels, 2026 | `benefits.groceries.benefit` | 0,00 $ | 0,00 $ | 0,00 $ |
| Crédit pour la solidarité, 2026 | `benefits.solidarity.credit` | 0,00 $ | 0,00 $ | 0,00 $ |
| Prime au travail, 2026 | `benefits.work-premium.credit` | 0,00 $ | 0,00 $ | 0,00 $ |
| Supplément pour l’achat de fournitures scolaires, 2026 | `benefits.school-supplies` | 254,00 $ | 254,00 $ | 0,00 $ |
| Frais de garde, 2026 | `childcare.fees` | 2 519,00 $ | 2 518,65 $ | +0,35 $ |
| Crédit d’impôt pour frais de garde d’enfants, 2026 | `childcare.quebec-credit.credit` | 0,00 $ | 0,00 $ | 0,00 $ |
| Allocation canadienne pour enfants, 2026 | `benefits.canada-child.benefit` | 9 208,00 $ | 9 207,61 $ | +0,39 $ |

(1) Le calculateur compte la prime du régime public d'assurance médicaments (1 532,00 $ pour les deux adultes), alors que le cas suppose l'assurance médicaments de base d'un régime collectif toute l'année, chaque adulte par le régime collectif auquel il a adhéré par son employeur (numéro 14 à la case 449 de la TP-1), hypothèse des tâches 2.7 et 2.13 qui reprend la décision du mainteneur du 2026-11-24 (tâche 1.10) : une hypothèse différente, la ligne 447 de la TP-1 nulle dans la feuille. Le calculateur n'a pas d'option pour un régime collectif, et ses enfants y sont couverts sans prime.

L'impôt fédéral concorde ici au dollar : l'écart que le calculateur montre pour [`gatineau-transport-family-85000-55000`](gatineau-transport-family-85000-55000.md) (sa note 2, une déduction pour frais de garde de 5 037,30 $) ne paraît pas avec la déduction de ce cas, 2 518,65 $, comme pour le parent seul (`gatineau-single-parent-55000`, la même déduction).

Le calculateur compte aussi une Allocation famille de 6 202,00 $ pour 2026, que le cas n'a pas encore (ci-dessus, décision du mainteneur du 2026-11-25), et un versement spécial pour l'épicerie et l'énergie nul (un tiret), écarté ci-dessus : aucune ligne à comparer, aucun écart. Il ne compte pas d'Allocation canadienne pour les travailleurs pour ce foyer (un tiret).

## Logement

Partie ajoutée le 2026-11-26 par la tâche 3.4 : ce que le logement loué du foyer lui coûte dans l'année civile 2026, en deux postes, le loyer (`housing.rent`) et l'électricité et le chauffage (`housing.energy`, la somme des factures de l'année, taxes comprises). Ses lignes sont du signe des lignes payées : elles se retranchent de ce qu'il reste au foyer. Elles sont celles du foyer, sans préfixe d'adulte (`data/reference-cases/README.md`, « Lignes du logement »). Aucune ne suit un formulaire : chacune suit le tarif ou la source que sa colonne « Formulaire » nomme.

### Données et hypothèses

Les données : `data/2026/gatineau/rent.json` (préfixe `rent`), `data/2026/gatineau/electricity.json` (`electricity`), `data/2026/gatineau/energy-use.json` (`energy-use`), `data/2026/federal/sales-tax.json` (`federal-sales-tax`) et `data/2026/quebec/sales-tax.json` (`quebec-sales-tax`), tâches 3.2 et 3.3. La colonne « Données » donne le chemin JSON de chaque valeur dans le fichier que son préfixe nomme.

- **Le loyer** (décision du mainteneur du 2026-11-26, tâche 3.1) : le loyer mensuel moyen d'octobre 2025 de l'Enquête sur les logements locatifs de la SCHL (autorité B, interprétation 1), de la moyenne de la ville (`cityAverage`), pour un logement de trois chambres et plus, 1 506 $, de cote « b » (« Gatineau (V) 1 046 c 1 360 a 1 450 a 1 506 b », source `schl-loyers-subdivisions-gatineau`, capture `2026-11-26-schl-loyers-subdivisions-gatineau`). C'est un prix courant : sa citation vaut jusqu'au 2026-12-31 (`validUntil`). Il mesure le loyer de tous les logements loués des immeubles locatifs privés de trois logements ou plus, en dessous du loyer qu'un nouvel arrivant trouve affiché, et ne change pas selon que le chauffage est compris (la SCHL ne fait aucun rajustement, tâche 3.1). Le loyer annuel est 12 fois le loyer mensuel, `household.annualRent`, le même en 2025 (D6 : l'enquête d'octobre 2025 mesure d'ailleurs des loyers de 2025).
- **Pas d'oracle pour le loyer** : aucun calculateur ne donne le loyer d'un quartier. Sa ligne se vérifie par cette feuille et sa citation : la ligne du tableau de la SCHL citée finit par le loyer, que le test des données (`RentTables`) rapproche du texte de la capture.
- **Chauffage non compris** (décision du mainteneur du 2026-11-26, tâche 3.3, décision 2) : le foyer chauffe les locaux et l'eau à l'électricité d'Hydro-Québec, le mode qui l'emporte à Gatineau (`dwelling.heating` `electricity`, 80,7 % des systèmes de chauffage des appartements du Québec, RNCan, tâche 3.3) : toute sa consommation passe par la facture d'électricité.
- **La consommation** (décision du mainteneur du 2026-11-26, tâche 3.3, décision 1) : celle d'un appartement moyen de la province en 2023, toutes sources d'énergie, par utilisation finale (RNCan, Base de données complète sur la consommation d'énergie, autorité B, interprétation 2), la même pour tout nombre de chambres. Aucune source ne la donne par nombre de chambres, ni pour les seuls logements loués, ni pour la ville : le logement de ce cas consomme comme l'appartement moyen, quel que soit son nombre de chambres, et l'hypothèse du poste le dira. Un kWh vaut 3,6 MJ, donc 1 GJ vaut 1 000 ÷ 3,6 kWh ; un m³ de gaz vaut 39,08 MJ (`natural-gas $.heatingValueMegajoulesPerCubicMetre`, le pouvoir calorifique que la CEO prend). La consommation n'est jamais arrondie : seuls les montants le sont.
- **La répartition dans l'année** (interprétation 3, à confirmer) : la consommation de l'année se répartit uniformément, un 365e par jour pour la tranche de 40 kWh par jour du tarif D, comme la tâche 3.3 le proposait ; aucune source citée ne donne la part de chaque mois. Le chauffage se consomme surtout l'hiver : la répartition uniforme sous-estime la part de la consommation au-delà de 40 kWh par jour, au prix le plus haut, puisqu'un jour d'hiver en consomme bien plus que la moyenne et un jour d'été moins.
- **La facture d'Hydro-Québec** : le tarif D, jour par jour : des frais d'accès au réseau par jour, l'énergie jusqu'à 40 kWh par jour au premier prix, le reste au second (« 46,154 ¢ de frais d'accès au réseau par jour compris dans la période de consommation plus 7,065 ¢ le kilowattheure pour l'énergie consommée jusqu'à concurrence du produit de 40 kilowattheures par le nombre de jours de la période de consommation et 11,142 ¢ le kilowattheure pour le reste de l'énergie consommée », `hydro-quebec-tarifs-electricite-2026`, capture `2026-11-26-hydro-quebec-tarifs-electricite-2026`) ; les prix du 1er avril 2025 de janvier à mars 2026 (90 jours), ceux du 1er avril 2026 d'avril à décembre (275 jours). La TPS de 5 % et la TVQ de 9,975 % s'appliquent chacune à la facture avant les taxes, la TVQ sans la TPS (interprétation 3 de la tâche 3.3 : la fourniture d'électricité est taxable, et la TVQ est citée sur la page de l'ARC, qui la donne sans la fixer).
- **Arrondi** : chaque ligne est la somme des montants exacts de l'année (mois par mois ou jour par jour, période d'effet par période d'effet), arrondie une fois au cent, la moitié vers le haut ; une taxe s'applique à la somme des lignes arrondies qui la précèdent, et le total est la somme des lignes. Une vraie facture arrondit chaque frais de chaque facture : l'écart avec elle se compte en cents.

### Loyer

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `housing.rent` | Loyer annuel du logement | aucun : Enquête sur les logements locatifs de la SCHL | 12 × 1 506,00 $ = 18 072,00 $ | `rent $.cityAverage.threeBedroomsOrMore` | 18 072,00 $ |

### Électricité et chauffage

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `electricity.access-fee` | Frais d'accès au réseau du tarif D | aucun : tarif D d'Hydro-Québec | 365 jours × 0,46154 $ (le même aux deux périodes) = 168,46210 $, arrondi à 168,46 $ | `electricity $.periods[0].dailyAccessFee`, `electricity $.periods[1].dailyAccessFee` | 168,46 $ |
| `electricity.first-block` | Énergie jusqu'à 40 kWh par jour | aucun : tarif D d'Hydro-Québec | consommation de l'année : 14,03 + 3,28 + 0,84 + 36,65 + 10,57 = 65,37 GJ × 1 000 ÷ 3,6 = 18 158,3333 kWh, soit 49,7489 kWh par jour sur 365 jours, au-delà des 40 kWh par jour : 40 kWh par jour au premier prix ; 90 jours × 40 kWh × 0,06905 $ = 248,58 $ + 275 jours × 40 kWh × 0,07065 $ = 777,15 $ = 1 025,73 $ | `electricity $.firstBlockDailyKwh`, `electricity $.periods[0].firstBlockPrice`, `electricity $.periods[1].firstBlockPrice`, `energy-use $.apartmentAverage.appliances`, `energy-use $.apartmentAverage.lighting`, `energy-use $.apartmentAverage.spaceCooling`, `energy-use $.apartmentAverage.spaceHeating`, `energy-use $.apartmentAverage.waterHeating` | 1 025,73 $ |
| `electricity.remaining-energy` | Reste de l'énergie | aucun : tarif D d'Hydro-Québec | 9,7489 kWh par jour au-delà des 40 kWh ; 90 jours × 9,7489 kWh × 0,10652 $ = 93,4604 $ + 275 jours × 9,7489 kWh × 0,11142 $ = 298,7099 $ ; total 392,1703 $, arrondi à 392,17 $ | `electricity $.firstBlockDailyKwh`, `electricity $.periods[0].remainingPrice`, `electricity $.periods[1].remainingPrice`, `energy-use $.apartmentAverage.appliances`, `energy-use $.apartmentAverage.lighting`, `energy-use $.apartmentAverage.spaceCooling`, `energy-use $.apartmentAverage.spaceHeating`, `energy-use $.apartmentAverage.waterHeating` | 392,17 $ |
| `electricity.gst` | TPS sur la facture d'électricité | aucun : taux de l'ARC | (168,46 $ + 1 025,73 $ + 392,17 $ = 1 586,36 $) × 0,05 = 79,3180 $, arrondi à 79,32 $ | `federal-sales-tax $.gstRate` | 79,32 $ |
| `electricity.qst` | TVQ sur la facture d'électricité | aucun : taux cité par l'ARC | 1 586,36 $ × 0,09975 = 158,239410 $, arrondi à 158,24 $ | `quebec-sales-tax $.qstRate` | 158,24 $ |
| `electricity.total` | Facture d'électricité de l'année, taxes comprises | aucun : somme propre au simulateur | 1 586,36 $ + 79,32 $ + 158,24 $ = 1 823,92 $ | aucune : lignes précédentes | 1 823,92 $ |
| `housing.energy` | Électricité et chauffage | aucun : somme propre au simulateur | `electricity.total` 1 823,92 $, sans autre facture d'énergie = 1 823,92 $ | aucune : lignes précédentes | 1 823,92 $ |

### Relevés d'oracle du logement

Aucune ligne du logement n'a d'oracle, et chacune se vérifie par cette feuille et les citations de ses données :

- **Le loyer** : aucun calculateur ne donne le loyer d'un quartier ; `housing.rent` est la valeur citée de la SCHL multipliée par 12 (plus haut).
- **L'électricité** : Hydro-Québec n'a pas de calculateur de facture qui prenne une consommation sans l'adresse d'un client (relevé de la tâche 3.3) ; son outil sur l'utilisation de l'électricité donne une consommation type, pas une facture, et ne l'affiche qu'après un formulaire que l'outil de capture ne remplit pas.
- **Le côté Gatineau** ne lit le loyer nulle part ailleurs : la composante logement du crédit d'impôt pour solidarité ne dépend que d'être locataire (tâche 2.11), et l'Allocation-logement, qui dépend du loyer, est hors de la v1, sous des revenus que ce foyer dépasse (tâche 3.1).

## Taxes de vente

Partie ajoutée le 2026-11-26 par la tâche 3.8 : les taxes de vente que le foyer paie dans l'année sur un panier de consommation estimé, le même des deux côtés de la rivière, selon la méthode de [`docs/methods/panier.md`](../../methods/panier.md) (décision du mainteneur du 2026-11-26 : ses huit recommandations, retenues telles quelles). À Gatineau, la TPS et la TVQ (`sales-tax.gst`, `sales-tax.qst`). Ses lignes sont du signe des lignes payées : `sales-tax.total` se retranche de ce qu'il reste au foyer. Elles sont celles du foyer, sans préfixe d'adulte (`data/reference-cases/README.md`, « Lignes des taxes de vente »). Aucune ne suit un formulaire : aucun formulaire du contribuable ne calcule une taxe de vente, et la méthode écrit chaque règle.

### Données et hypothèses

Les données : `data/2026/federal/household-spending.json` (préfixe `household-spending`, le panier, tâche 3.7), `data/2026/federal/sales-tax.json` (`federal-sales-tax`), `data/2026/ontario/sales-tax.json` (`ontario-sales-tax`) et `data/2026/quebec/sales-tax.json` (`quebec-sales-tax`). La colonne « Données » donne le chemin JSON de chaque valeur dans le fichier que son préfixe nomme.

- **Le revenu qui situe le foyer** (méthode, section 4) : le revenu d'emploi brut de ses adultes, 85 000,00 $ + 55 000,00 $ = 140 000,00 $, le même des deux côtés, sans ses prestations (hypothèse affichée) ; ramené en dollars de 2023 par l'IPC d'ensemble du Canada, moyenne annuelle, de 2023 (157,1) à 2025 (164,2), la dernière année complète publiée (décision 7) : `sales-tax.reference-income`, arrondi au cent.
- **La position dans les quintiles** (décision 3) : le revenu moyen de chaque quintile de l'Enquête canadienne sur le revenu (tableau 11-10-0192-01, familles économiques et personnes hors famille économique, Canada, 2023), la moyenne de ses deux déciles, en dollars de 2024, ramené en dollars de 2023 par l'IPC (157,1 ÷ 160,9), sans arrondi : 22 456,81 $, 51 650,65 $, 83 920,11 $, 129 761,28 $, 263 086,36 $ (affichés au cent). L'unité de l'ECR, la famille économique, n'est pas celle de l'EDM, le ménage (interprétation 3, méthode, section 4).
- **L'interpolation** : 133 946,41 $ se situe entre le revenu moyen du quatrième quintile (129 761,28 $) et celui du quintile supérieur (263 086,36 $) ; le poids du second est (133 946,41 $ − 129 761,28 $) ÷ (263 086,36 $ − 129 761,28 $) = 0,031390 (affiché à six décimales, jamais arrondi dans le calcul). Chaque catégorie vaut sa dépense du quatrième quintile plus 0,031390 fois l'écart jusqu'à celle du quintile supérieur (Enquête sur les dépenses des ménages de 2023, tableau 11-10-0223-01, Canada, autorité B).
- **La composition** (décision 4 (a)) : un couple avec enfants (2, 7 et 9 ans) ; les vêtements pour enfants et les jouets sont ceux des « Couples avec enfants » du Canada (tableau 11-10-0224-01 : 762 $ et 313 $), à la place de ceux d'un quintile où les deux sont publiés ; les jouets du deuxième et du quatrième quintiles, supprimés (`F`), restent dans le matériel de loisirs, et ne se remplacent pas (méthode, section 7, règles 2 et 3). Le nombre d'enfants ne change rien (hypothèse affichée).
- **Les aliments achetés au magasin** (décision 4 (b)) : seule leur part taxable entre dans le panier, les boissons gazeuses sucrées, les confiseries et les croustilles du tableau 11-10-0125-01, tous ménages du Canada : 136 $ + 119 $ + 80 $ + 64 $ + 9 $ + 123 $ = 531 $ sur 8 579 $, soit 0,061895 (interprétation 2), appliquée à la dépense de chaque quintile ; le reste est détaxé des deux côtés.
- **Ce que le panier écarte** (méthode, section 3) : le loyer, l'électricité et le chauffage, la garde, tout le transport privé, le transport en commun, les voyages, les impôts et cotisations, l'assurance-vie et les dons ; et chaque catégorie détaxée ou exonérée des deux côtés (méthode, section 6), dont les primes d'assurance et l'immatriculation des véhicules récréatifs, retranchées de leur catégorie mère.
- **Les traitements** (méthode, section 6) : au taux général, la TVH de 13 % à Ottawa, la TPS de 5 % et la TVQ de 9,975 % à Gatineau ; les vêtements pour enfants, avec la remise de la partie provinciale de 8 % de la TVH à Ottawa (5 %), et la TPS et la TVQ à Gatineau ; les livres, avec la même remise à Ottawa, et la TPS seule à Gatineau (la TVQ ne s'y applique pas) ; les autres articles en papier (le papier hygiénique et les mouchoirs), sans TVQ à partir du 15 juillet 2026 : la TVQ s'y applique 195 jours sur 365 (du 1er janvier au 14 juillet).
- **Ce que la méthode suppose** (section 8, hypothèses du poste) : le panier d'un ménage moyen du Canada au même revenu, le même des deux côtés, tout acheté dans la province de résidence ; les dépenses de 2023 indexées par l'IPC d'ensemble, en dollars de 2025.
- **Arrondi** : le revenu de référence arrondi au cent ; chaque catégorie, interpolée sans arrondi ; chaque ligne du panier, la somme exacte des catégories de son traitement en dollars de 2023, multipliée par l'IPC (164,2 ÷ 157,1) et arrondie une fois au cent, la moitié vers le haut ; chaque taxe sur les lignes arrondies du panier, arrondie une fois au cent sur l'année (méthode, section 7, règle 5). Une vraie caisse arrondit la taxe de chaque achat : l'écart se compte en cents.

### Le panier

La dépense de chaque catégorie retenue dans les deux quintiles qui encadrent le foyer, puis celle du foyer, interpolée au poids 0,031390, en dollars de 2023 (affichée au cent) :

| Catégorie de l'EDM | Traitement | Quatrième quintile | Quintile supérieur | Dépense du foyer (dollars de 2023) |
|---|---|---|---|---|
| Part taxable des aliments achetés au magasin (`taxableStoreFood`) | au taux général | 10 063 $ × 0,061895 | 12 152 $ × 0,061895 | 626,91 $ |
| Aliments achetés au restaurant (`restaurantFood`) | au taux général | 3 583 $ | 5 764 $ | 3 651,46 $ |
| Communications (`communications`) | au taux général | 3 886 $ | 4 606 $ | 3 908,60 $ |
| Aide domestique et autres services d'entretien ménager (sauf les services de garde) (`domesticHelp`) | au taux général | 158 $ | 422 $ | 166,29 $ |
| Dépenses pour les animaux domestiques (`pets`) | au taux général | 899 $ | 1 249 $ | 909,99 $ |
| Produits et équipement de nettoyage (`cleaningProducts`) | au taux général | 287 $ | 397 $ | 290,45 $ |
| Papeterie (sauf les fournitures scolaires) (`stationery`) | au taux général | 115 $ | 126 $ | 115,35 $ |
| Autres articles en papier (`otherPaperArticles`) | autres articles en papier | 266 $ | 332 $ | 268,07 $ |
| Articles en plastique et en aluminium (`plasticAndFoilArticles`) | au taux général | 84 $ | 55 $ | 83,09 $ |
| Fournitures et services de jardinage (`gardening`) | au taux général | 625 $ | 802 $ | 630,56 $ |
| Autres accessoires pour la maison (`otherHouseAccessories`) | au taux général | 113 $ | 260 $ | 117,61 $ |
| Ameublement et équipement ménagers (`furnishingsAndEquipment`) | au taux général | 3 975 $ | 5 659 $ | 4 027,86 $ |
| Vêtements et accessoires (`clothingAndAccessories`) | au taux général | 3 158 $ − 412 $ = 2 746 $ | 4 368 $ − 439 $ = 3 929 $ | 2 783,13 $ |
| Vêtements pour enfants (enfants âgés de moins de 14 ans) (`childrensClothing`) | vêtements pour enfants | 762 $ (type de ménage) | 762 $ (type de ménage) | 762,00 $ |
| Taxi (inclut les pourboires) (`taxi`) | au taux général | 66 $ | 74 $ | 66,25 $ |
| Autres moyens de transport locaux (`otherLocalTransport`) | au taux général | 53 $ | 56 $ | 53,09 $ |
| Services de transport entre particuliers (`ridesharing`) | au taux général | 152 $ | 214 $ | 153,95 $ |
| Services de déménagement et d'entreposage (`moving`) | au taux général | 119 $ | 160 $ | 120,29 $ |
| Médicaments, produits pharmaceutiques, articles et équipement pour soins de santé sans ordonnance (`nonPrescriptionHealthProducts`) | au taux général | 626 $ | 932 $ | 635,61 $ |
| Soins personnels (`personalCare`) | au taux général | 2 218 $ | 3 067 $ | 2 244,65 $ |
| Matériel de loisirs et services connexes (`recreationEquipment`) | au taux général | 1 663 $ | 2 470 $ − 402 $ = 2 068 $ | 1 675,71 $ |
| Jouets pour enfants (`toys`) | au taux général | supprimée (F) : dans la catégorie mère | 313 $ (type de ménage) | 9,83 $ |
| Matériel et services de divertissement au foyer (`homeEntertainment`) | au taux général | 355 $ | 448 $ | 357,92 $ |
| Divertissement (`entertainment`) | au taux général | 958 $ | 1 296 $ | 968,61 $ |
| Fréquentation d'établissements récréatifs et frais pour autres activités récréatives (`recreationFacilities`) | au taux général | 602 $ | 1 058 $ | 616,31 $ |
| Autres services récréatifs (`otherRecreationServices`) | au taux général | 130 $ | 236 $ | 133,33 $ |
| Véhicules récréatifs et services connexes (`recreationalVehicles`) | au taux général | 1 405 $ − 69 $ − 23 $ = 1 313 $ | 1 616 $ − 113 $ − 39 $ = 1 464 $ | 1 317,74 $ |
| Cours et leçons d’intérêt personnel (sauf les cours de conduite) (`personalInterestCourses`) | au taux général | 277 $ | 404 $ | 280,99 $ |
| Manuels et fournitures scolaires (`textbooksAndSupplies`) | au taux général | 149 $ | 229 $ | 151,51 $ |
| Matériel de lecture et autres imprimés (`readingMaterials`) | au taux général | 261 $ − 138 $ = 123 $ | 271 $ − 179 $ = 92 $ | 122,03 $ |
| Livres et livres numériques (sauf les manuels scolaires) (`books`) | livres | 138 $ | 179 $ | 139,29 $ |
| Produits de tabac, boissons alcoolisées et cannabis pour usage non-thérapeutique (`tobaccoAlcoholCannabis`) | au taux général | 1 952 $ | 2 654 $ | 1 974,04 $ |
| Honoraires d'avocat et de notaire non reliés au logement (`legalFees`) | au taux général | 184 $ | 284 $ | 187,14 $ |
| Contributions et cotisations à des clubs sociaux et d'autres organisations (`socialClubs`) | au taux général | 66 $ | 115 $ | 67,54 $ |
| Services funéraires (`funeralServices`) | au taux général | 174 $ | 207 $ | 175,04 $ |
| Adhésion aux magasins de gros/magasins de détails (`warehouseMemberships`) | au taux général | 151 $ | 169 $ | 151,57 $ |

### Lignes

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `sales-tax.reference-income` | Revenu du foyer qui situe son panier, en dollars de 2023 | aucun : méthode du panier (`docs/methods/panier.md`) | 140 000,00 $ × 157,1 ÷ 164,2 = 133 946,41 $, arrondi à 133 946,41 $ | `household-spending $.consumerPriceIndex[0].index`, `household-spending $.consumerPriceIndex[2].index` | 133 946,41 $ |
| `sales-tax.basket.general` | Panier au taux général des deux côtés | aucun : méthode du panier (`docs/methods/panier.md`) | somme des 33 catégories de ce traitement du tableau du panier, 28 774,43 $ (dollars de 2023) × 164,2 ÷ 157,1 = 30 074,86 $, arrondi à 30 074,86 $ | `household-spending` : `$.consumerPriceIndex[0].index`, `$.consumerPriceIndex[1].index`, `$.consumerPriceIndex[2].index`, `$.incomeDeciles[6].meanIncome`, `$.incomeDeciles[7].meanIncome`, `$.incomeDeciles[8].meanIncome`, `$.incomeDeciles[9].meanIncome`, `$.householdTypes.coupleWithChildren.toys`, `$.quintiles[3]` et `$.quintiles[4]` (chaque catégorie de ce traitement dans le tableau du panier), `$.storeFood.total` et ses six catégories taxables ; `federal-sales-tax $.taxableStoreFood` (ses six catégories) | 30 074,86 $ |
| `sales-tax.basket.childrens-clothing` | Vêtements pour enfants du panier | aucun : méthode du panier (`docs/methods/panier.md`) | la catégorie de ce traitement du tableau du panier, 762,00 $ (dollars de 2023) × 164,2 ÷ 157,1 = 796,44 $, arrondi à 796,44 $ | `household-spending` : `$.consumerPriceIndex[0].index`, `$.consumerPriceIndex[1].index`, `$.consumerPriceIndex[2].index`, `$.incomeDeciles[6].meanIncome`, `$.incomeDeciles[7].meanIncome`, `$.incomeDeciles[8].meanIncome`, `$.incomeDeciles[9].meanIncome`, `$.householdTypes.coupleWithChildren.childrensClothing` | 796,44 $ |
| `sales-tax.basket.books` | Livres du panier | aucun : méthode du panier (`docs/methods/panier.md`) | la catégorie de ce traitement du tableau du panier, 139,29 $ (dollars de 2023) × 164,2 ÷ 157,1 = 145,58 $, arrondi à 145,58 $ | `household-spending` : `$.consumerPriceIndex[0].index`, `$.consumerPriceIndex[1].index`, `$.consumerPriceIndex[2].index`, `$.incomeDeciles[6].meanIncome`, `$.incomeDeciles[7].meanIncome`, `$.incomeDeciles[8].meanIncome`, `$.incomeDeciles[9].meanIncome`, `$.quintiles[3]` et `$.quintiles[4]` (chaque catégorie de ce traitement dans le tableau du panier) | 145,58 $ |
| `sales-tax.basket.other-paper-articles` | Autres articles en papier du panier | aucun : méthode du panier (`docs/methods/panier.md`) | la catégorie de ce traitement du tableau du panier, 268,07 $ (dollars de 2023) × 164,2 ÷ 157,1 = 280,19 $, arrondi à 280,19 $ | `household-spending` : `$.consumerPriceIndex[0].index`, `$.consumerPriceIndex[1].index`, `$.consumerPriceIndex[2].index`, `$.incomeDeciles[6].meanIncome`, `$.incomeDeciles[7].meanIncome`, `$.incomeDeciles[8].meanIncome`, `$.incomeDeciles[9].meanIncome`, `$.quintiles[3]` et `$.quintiles[4]` (chaque catégorie de ce traitement dans le tableau du panier) | 280,19 $ |
| `sales-tax.basket.total` | Panier taxable d'au moins un côté, en dollars de 2025 | aucun : somme propre au simulateur | 30 074,86 $ + 796,44 $ + 145,58 $ + 280,19 $ = 31 297,07 $ | aucune : lignes précédentes | 31 297,07 $ |
| `sales-tax.gst` | TPS sur le panier | aucun : taux de l'ARC | 31 297,07 $ × 0,05 = 1 564,8535 $, arrondi à 1 564,85 $ | `federal-sales-tax $.gstRate` | 1 564,85 $ |
| `sales-tax.qst` | TVQ sur le panier | aucun : taux cité par l'ARC, règles du ministère des Finances du Québec | (30 074,86 $ + 796,44 $ = 30 871,30 $) × 0,09975 + 145,58 $ × 0 + 280,19 $ × (0,09975 × 195 + 0 × 170) ÷ 365 = 3 094,3438 $, arrondi à 3 094,34 $ | `quebec-sales-tax $.qstRate`, `quebec-sales-tax $.basketRates.books`, `quebec-sales-tax $.basketRates.otherPaperArticles.periods[0].rate`, `quebec-sales-tax $.basketRates.otherPaperArticles.periods[0].effectiveUntil.month`, `quebec-sales-tax $.basketRates.otherPaperArticles.periods[0].effectiveUntil.day`, `quebec-sales-tax $.basketRates.otherPaperArticles.periods[1].rate`, `quebec-sales-tax $.basketRates.otherPaperArticles.periods[1].effectiveFrom.month`, `quebec-sales-tax $.basketRates.otherPaperArticles.periods[1].effectiveFrom.day` | 3 094,34 $ |
| `sales-tax.total` | Taxes de vente de l'année | aucun : somme propre au simulateur | `sales-tax.gst` 1 564,85 $ + `sales-tax.qst` 3 094,34 $ = 4 659,19 $ | aucune : lignes précédentes | 4 659,19 $ |

### Relevés d'oracle des taxes de vente

Aucune ligne des taxes de vente n'a d'oracle, et chacune se vérifie par cette feuille, la méthode et les citations de ses données :

- **Le panier** : aucun calculateur officiel ne donne le panier d'un foyer ; Statistique Canada publie les dépenses moyennes par quintile et par type de ménage (tableaux cités), et chaque ligne du panier en découle par les règles de la section 7 de la méthode, que le tableau du panier montre catégorie par catégorie.
- **Les taxes** : aucun calculateur officiel ne calcule les taxes d'un panier, ni ne connaît les catégories détaxées, les remises au point de vente de l'Ontario ou les mesures propres à la TVQ. La calculatrice de la TPS/TVH de l'ARC (source `arc-taux-tps-tvh`, la page même dont le tableau des taux est cité, capture `2026-11-26-arc-taux-tps-tvh`) ne fait que multiplier un montant saisi par le taux d'une province : la relever sur les lignes du panier comparerait le produit d'un taux cité par un montant de cette feuille à lui-même, sans rien vérifier de la méthode ; elle n'est pas relevée.
- **La confiance** : le panier est d'autorité B, mais sa construction (la répartition de l'ECR pour l'EDM, la correspondance des catégories) est une interprétation 3 : ses lignes restent « À confirmer » jusqu'à la contre-vérification du mainteneur (méthode, « Ce qui reste à confirmer »).

## Auto

Partie ajoutée le 2026-11-27 par la tâche 3.13 : ce que les deux autos du foyer lui coûtent dans l'année civile 2026, l'une de 15 000 km et l'autre de 8 000 km (`household.cars`). Ses lignes sont du signe des lignes payées : `car.total` se retranche de ce qu'il reste au foyer. Ce sont celles du foyer, sans préfixe d'adulte (`data/reference-cases/README.md`, « Lignes du transport »). Aucune ne suit un formulaire : chacune suit la source que sa colonne « Formulaire » nomme.

### Données et hypothèses

Les données : `data/2026/quebec/vehicle.json` (préfixe `quebec-vehicle`), `data/2026/gatineau/vehicle.json` (`gatineau-vehicle`), `data/2026/gatineau/fuel.json` (`gatineau-fuel`) et `data/2026/federal/vehicle.json` (`federal-vehicle`), tâche 3.11. La colonne « Données » donne le chemin JSON de chaque valeur dans le fichier que son préfixe nomme.

- **Les autos** : deux voitures à essence, la même des deux côtés (décision 2 du mainteneur du 2026-11-26, tâche 3.10), chacune à son kilométrage annuel, télétravail compris (règle proposée de la tâche 3.12 : les jours de télétravail ne changent pas le kilométrage, le même des deux côtés). Chaque ligne est la somme, sur les deux autos, du montant d'une auto, arrondi une fois au cent, la moitié vers le haut (`data/reference-cases/README.md`, « Lignes du transport »).
- **L'immatriculation** : « de 247,41 $ (si vous résidez dans une municipalité desservie par le transport en commun) » (`saaq-contributions-assurance`, capture `2026-11-27-saaq-contributions-assurance-texte`) : le renouvellement de l'immatriculation d'un véhicule de promenade en 2026, dont 71,96 $ de contribution d'assurance, le préjudice corporel du régime public ; Gatineau est desservie par la STO (interprétation 3).
- **La taxe de la Ville** : « la taxe sur l’immatriculation à 90 $ » (`gatineau-budget-2026`, capture `2026-11-26-gatineau-budget-2026`), par auto, que la SAAQ perçoit avec l'immatriculation (interprétation 1).
- **La réduction de l'immatriculation** : 50 $ par véhicule de promenade sur les renouvellements effectués du 1er septembre 2026 au 31 août 2027 (`finances-quebec-bulletin-2026-4-information-complementaire`), comptée au mois de sa période qui tombe dans l'année civile : septembre à décembre, 4 mois sur 12 (décision 3 du mainteneur du 2026-11-26, tâche 3.10 ; interprétation 3) ; 50,00 $ × 4 ÷ 12 = 16,6667 $, arrondi à 16,67 $ par auto. Elle est positive et se retranche du total.
- **Le permis** : « Si vous n’avez pas de points d’inaptitude inscrits dans votre dossier, le coût du permis de conduire pour 2026 est de 50,23 $. » (`saaq-contributions-assurance`, même capture), payé chaque année (interprétation 3). Un permis par auto, au plus un par adulte, sans point d'inaptitude (décision 4) : deux autos, deux adultes, deux permis.
- **L'assurance** : l'estimation D de la méthode [`docs/methods/assurance-auto.md`](../../methods/assurance-auto.md), la prime moyenne des dommages matériels d'une voiture de tourisme au Québec en 2025 du GAA, 1 067 $, la même pour chaque auto ; le préjudice corporel est payé à la SAAQ avec l'immatriculation et le permis (`estimation-assurance-auto-gatineau`, capture `2026-11-26-gaa-cout-voitures-tourisme`, interprétation 3, `validUntil` au 2026-12-31).
- **Le carburant** : le kilométrage de chaque auto × la consommation d'une voiture à essence du Canada en 2023, 7,7 L/100 km (`rncan-bdce-voitures-canada`, interprétation 1), la même des deux côtés, ÷ 100 × le prix moyen cumulatif de l'essence ordinaire de l'Outaouais de janvier à octobre 2026, 1,703 $ le litre, tel quel pour Gatineau (`regie-energie-essence-ordinaire-2026`, interprétation 2, `validUntil` au 2026-12-31 ; décision 2), taxes comprises (l'accise fédérale, la taxe du Québec sur les carburants, la TPS et la TVQ, tâche 3.10).
- **Ce que le poste ne compte pas**, que la réponse dira : l'achat de l'auto et ses taxes, le financement, l'entretien et les pneus, le stationnement, les péages, la vérification mécanique (tâche 3.10).
- **Aucun transport en commun** : aucun adulte n'a `transit`, le cas n'a aucune ligne `transit.*`.
- **Arrondi** : Le carburant de la première auto tombe sur un demi-cent exact (1 966,965 $) : il s'arrondit à 1 966,97 $, la moitié vers le haut, et un arrondi au pair donnerait 1 966,96 $ ; le calcul arrondit la moitié vers le haut, comme les autres lignes. La réduction s'arrondit par auto, 16,67 $, comme la décision 3 l'écrit (deux autos, 33,34 $, et non 33,33 $ sur leur somme). Les autres lignes sont exactes au cent.

### Lignes

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `car.registration` | Immatriculation des autos du foyer | aucun : contributions d'assurance de la SAAQ | 2 autos × 247,41 $ = 494,82 $ | `quebec-vehicle $.registration` | 494,82 $ |
| `car.registration-tax` | Taxe de la Ville de Gatineau sur l'immatriculation des autos | aucun : budget de la Ville de Gatineau | 2 autos × 90,00 $ = 180,00 $ | `gatineau-vehicle $.registrationTax` | 180,00 $ |
| `car.registration-reduction` | Réduction de l'immatriculation du Québec, comptée au mois de sa période qui tombe dans l'année | aucun : bulletin d'information du ministère des Finances du Québec | période de septembre 2026 à août 2027, dont 4 mois en 2026 (septembre à décembre) : 50,00 $ × 4 ÷ 12 = 16,6667 $, arrondi à 16,67 $ par auto ; 2 autos × 16,67 $ = 33,34 $ | `quebec-vehicle $.registrationReduction.periods[0].effectiveFrom.year`, `quebec-vehicle $.registrationReduction.periods[0].effectiveFrom.month`, `quebec-vehicle $.registrationReduction.periods[0].effectiveUntil.year`, `quebec-vehicle $.registrationReduction.periods[0].effectiveUntil.month`, `quebec-vehicle $.registrationReduction.periods[0].amount` | 33,34 $ |
| `car.drivers-licence` | Permis de conduire, un par auto, au plus un par adulte | aucun : contributions d'assurance de la SAAQ | 2 permis × 50,23 $ = 100,46 $ | `quebec-vehicle $.driversLicence` | 100,46 $ |
| `car.insurance` | Assurance automobile estimée, la prime moyenne de la province par auto | aucun : méthode de l'assurance auto (`docs/methods/assurance-auto.md`) | 2 autos × 1 067,00 $ = 2 134,00 $ | `quebec-vehicle $.insurancePremium` | 2 134,00 $ |
| `car.fuel` | Carburant des autos | aucun : prix de la Régie de l'énergie, consommation de RNCan | auto 1 : 15 000 km × 7,7 ÷ 100 = 1 155 L × 1,703 $ = 1 966,965 $, arrondi à 1 966,97 $ ; auto 2 : 8 000 km × 7,7 ÷ 100 = 616 L × 1,703 $ = 1 049,048 $, arrondi à 1 049,05 $ ; 1 966,97 $ + 1 049,05 $ = 3 016,02 $ | `federal-vehicle $.fuelConsumptionLitresPer100Kilometres`, `gatineau-fuel $.gasolinePricePerLitre` | 3 016,02 $ |
| `car.total` | Auto : ce que les autos du foyer coûtent dans l'année | aucun : somme propre au simulateur | 494,82 $ + 180,00 $ − 33,34 $ + 100,46 $ + 2 134,00 $ + 3 016,02 $ = 5 891,96 $ | aucune : lignes précédentes | 5 891,96 $ |

### Relevés d'oracle de l'auto

Aucune ligne de l'auto n'a d'oracle, et chacune se vérifie par cette feuille et les citations de ses données : l'« Outil de calcul – permis de conduire » de la SAAQ est sur un site qui refuse l'outil de capture, aucun calculateur public ne cote une prime d'assurance ni le carburant (tâche 3.10). Le cas a ses relevés d'oracle pour ses autres lignes (plus haut).
