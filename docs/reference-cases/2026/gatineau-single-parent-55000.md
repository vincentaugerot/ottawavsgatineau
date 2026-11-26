# Cas de référence 2026 : parent seul à Gatineau, 55 000 $, un enfant de 3 ans en garde subventionnée

Feuille de calcul du cas `gatineau-single-parent-55000`, écrite à la main avant le code (`docs/architecture.md`, D5). Ses valeurs attendues sont dans [`data/reference-cases/2026/gatineau-single-parent-55000.json`](../../../data/reference-cases/2026/gatineau-single-parent-55000.json), statut `captured` (relevées par un agent, à contre-vérifier par le mainteneur). Le format des cas, les enfants et leur garde, les lignes d'un couple et les identifiants de ligne sont dans [`data/reference-cases/README.md`](../../../data/reference-cases/README.md). Tâche 2.13 de `docs/product/roadmap.md`.

## Foyer

Parent seul de Gatineau, moins de 65 ans, sans conjoint au 31 décembre, qui vit seul avec son enfant toute l'année, locataire ; un seul revenu d'emploi de 55 000,00 $ d'un employeur du Québec, lieu de travail à Gatineau toute l'année ; couvert toute l'année, avec son enfant, par l'assurance médicaments du régime collectif de son employeur ; un enfant de 3 ans au 31 décembre, sans revenu, gardé cinq jours par semaine toute l'année dans un service de garde subventionné (centre de la petite enfance), à la contribution réduite ; aucune autre déduction ni aucun autre crédit.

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
| Annexe D, Crédit d’impôt pour solidarité, 2025 (TP-1.D.D) | `revenu-quebec-tp1-annexe-d-2025` | `2026-11-25-revenu-quebec-tp1-annexe-d-2025` |
| Annexe P, Crédits d’impôt relatifs à la prime au travail, 2025 (TP-1.D.P) | `revenu-quebec-tp1-annexe-p-2025` | `2026-11-25-revenu-quebec-tp1-annexe-p-2025` |
| Annexe 5, Montants pour époux ou conjoint de fait et les personnes à charge, T1-2025 (5000-S5) | `cra-t1-annexe-5-2025` | `2026-11-25-cra-t1-annexe-5-2025` |
| T778, Déduction pour frais de garde d'enfants pour 2025 | `cra-t778-2025` | `2026-11-25-cra-t778-2025` |
| Annexe C, Crédit d’impôt pour frais de garde d’enfants, 2025 (TP-1.D.C) | `revenu-quebec-tp1-annexe-c-2025` | `2026-11-25-revenu-quebec-tp1-annexe-c-2025` |

Les données : `data/2026/federal/benefits.json` (préfixe `federal-benefits`), `data/2026/federal/childcare.json` (préfixe `federal-childcare`), `data/2026/federal/income-tax.json` (préfixe `federal`), `data/2026/federal/payroll.json` (préfixe `payroll`), `data/2026/quebec/benefits.json` (préfixe `quebec-benefits`), `data/2026/quebec/childcare.json` (préfixe `quebec-childcare`), `data/2026/quebec/income-tax.json` (préfixe `quebec`), `data/2026/quebec/payroll.json` (préfixe `quebec-payroll`). La colonne « Données » de chaque tableau donne le chemin JSON des valeurs que la ligne utilise, dans le fichier que son préfixe nomme.

## Règles d'arrondi

Celles des cas sans enfant (la feuille de [`gatineau-single-55000`](gatineau-single-55000.md), section « Règles d'arrondi ») : des montants en dollars et en cents, un produit de plus de deux décimales arrondi au cent, la moitié vers le haut, et l'impôt sur le revenu imposable par colonne. Les frais de garde d'une place sont son tarif journalier multiplié par ses jours de l'année, au cent.

## Hypothèses et points d'interprétation

- **Les hypothèses du cas sans enfant.** Le parent se calcule comme la personne seule de son côté et de son lieu de travail, dont il reprend les hypothèses et les points d'interprétation (la feuille de [`gatineau-single-55000`](gatineau-single-55000.md), le même revenu), sauf ce que son enfant change ci-dessous.
- **Les enfants.** Un enfant de 3 ans au 31 décembre 2026, sans revenu, qui vit toute l'année avec le parent, sans déficience ni garde partagée, le parent en ayant la garde exclusive. L'âge du 31 décembre décide des plafonds de la garde (moins de 7 ans à la fin de l'année pour la T778 et l'annexe C) et des montants des prestations ; aucun enfant ne change de tranche d'âge des prestations de juillet 2026 à juin 2027.
- **La contribution réduite.** Une place subventionnée (CPE, garderie subventionnée ou milieu familial reconnu) coûte 9,65 $ par jour, pour 261 journées au plus par enfant et par année (`quebec-childcare $.reducedContribution.dailyRate`, `$.reducedContribution.maximumDaysPerYear`) : cinq jours par semaine toute l'année, les 261 jours de semaine de 2026, soit 2 518,65 $ par enfant.
- **Déduction pour frais de garde** (T778, ligne 21400, capture `2026-11-25-cra-t778-2025`) : « la personne ayant le revenu net le moins élevé (y compris un revenu nul) doit remplir ce formulaire » (T778, page 1) : le parent. Elle est la moins élevée des frais payés (ligne 5), de 8 000 $ par enfant de moins de 7 ans à la fin de l'année (ligne 4, `federal-childcare $.childcareExpenseDeduction.annualLimitUnder7`) et des deux tiers de son revenu gagné (ligne 6, `$.childcareExpenseDeduction.earnedIncomeLimit`) : 2 518,65 $. Elle vaut pour une place subventionnée aussi (tâche 2.9) et baisse le revenu net, donc l'impôt fédéral et les prestations fédérales ; le Québec n'a pas de déduction pour frais de garde.
- **Montant pour une personne à charge admissible** (ligne 30400 de la T1, annexe 5, lignes 1 à 5, capture `2026-11-25-cra-t1-annexe-5-2025`) : un parent sans conjoint peut demander un enfant qui vit avec lui ; le montant est le montant personnel de base de la ligne 30000 moins le revenu net de l'enfant (0 $) : 16 452,00 $ (tâche 2.9).
- **Montant pour personne vivant seule** (annexe B de la TP-1, ligne 20) : un parent qui vit uniquement avec des personnes mineures le garde (tâche 2.9), réduit selon le revenu familial comme celui d'une personne seule ; pas de supplément pour famille monoparentale (ligne 21), qui exige un enfant majeur aux études postsecondaires (guide de la TP-1, ligne 361).
- **Crédit d'impôt pour frais de garde d'enfants** (annexe C, capture `2026-11-25-revenu-quebec-tp1-annexe-c-2025`) : la contribution réduite n'y donne pas droit (tâche 2.9 ; guide de la TP-1 de 2025, ligne 455, qui renvoie à l'IN-103 ; l'annexe C ne retient que les frais « donnant droit au crédit », case E du relevé 24, ligne 26.1). Les frais admissibles sont nuls et le crédit aussi ; le revenu familial de la ligne 80 est écrit quand même. Le calculateur de Finances Québec donne aussi un crédit nul.
- **Pas d'autre montant pour un enfant au Québec** : ni déduction pour frais de garde, ni montant pour enfant mineur, réservé à un enfant aux études professionnelles ou postsecondaires (tâche 2.9) ; l'aide pour les enfants passe par l'Allocation famille (ci-dessous). Les enfants sont couverts par l'assurance médicaments du régime collectif du parent.

## Cotisations

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `qpp.contributory-earnings` | Gains soumis aux cotisations de base et aux premières cotisations supplémentaires au RRQ | Annexe 8 (Québec), partie 2, ligne 7 | le moins élevé de 55 000,00 $ et 74 600,00 $, moins 3 500,00 $ = 51 500,00 $ | `quebec-payroll $.qpp.maximumPensionableEarnings`, `quebec-payroll $.qpp.basicExemption` | 51 500,00 $ |
| `qpp.second-contributory-earnings` | Gains soumis aux deuxièmes cotisations supplémentaires au RRQ | Annexe 8 (Québec), partie 2, ligne 4 | le moins élevé de 55 000,00 $ et 85 000,00 $, moins 74 600,00 $, jamais négatif = 0,00 $ | `quebec-payroll $.qpp.additionalMaximumPensionableEarnings`, `quebec-payroll $.qpp.maximumPensionableEarnings` | 0,00 $ |
| `qpp.base` | Cotisation de base au RRQ | Annexe 8 (Québec), partie 2, ligne 11 | 51 500,00 $ × 0,053 = 2 729,50 $ | `quebec-payroll $.qpp.baseRate` | 2 729,50 $ |
| `qpp.first-enhancement` | Première cotisation supplémentaire au RRQ | Annexe 8 (Québec), partie 2, ligne 12 | 51 500,00 $ × 0,01 = 515,00 $ | `quebec-payroll $.qpp.firstEnhancementRate` | 515,00 $ |
| `qpp.second-enhancement` | Deuxième cotisation supplémentaire au RRQ | Annexe 8 (Québec), partie 2, ligne 22 | 0,00 $ × 0,04 = 0,00 $ | `quebec-payroll $.qpp.secondEnhancementRate` | 0,00 $ |
| `ei.insurable-earnings` | Rémunération assurable | T1, 31200 (case 24 du T4) | le moins élevé de 55 000,00 $ et 68 900,00 $ = 55 000,00 $ | `payroll $.ei.maximumInsurableEarnings` | 55 000,00 $ |
| `ei.premium` | Cotisation de l'employé à l'assurance-emploi, au taux du Québec | T1, 31200 (case 18 du T4) | 55 000,00 $ × 0,013 = 715,00 $ | `payroll $.ei.quebecEmployeeRate` | 715,00 $ |
| `qpip.insurable-earnings` | Gains assurables du RQAP | T1, 31205 (case 56 du T4 ; case I du relevé 1) | le moins élevé de 55 000,00 $ et 103 000,00 $ = 55 000,00 $ | `quebec-payroll $.qpip.maximumInsurableEarnings` | 55 000,00 $ |
| `qpip.premium` | Cotisation de l'employé au RQAP | T1, 31205 (case 55 du T4 ; TP-1, ligne 97, case H du relevé 1) | 55 000,00 $ × 0,0043 = 236,50 $ | `quebec-payroll $.qpip.employeeRate` | 236,50 $ |

## Impôt fédéral

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `federal.employment-income` | Revenus d'emploi | T1, 10100 | revenu d'emploi brut, case 14 du T4 : 55 000,00 $ | aucune : lignes précédentes | 55 000,00 $ |
| `federal.childcare-expense-deduction` | Déduction pour frais de garde d'enfants (familles), demandée par l'adulte au revenu net le plus bas | T778, partie B, lignes 4 à 9 (puis T1, 21400) | le moins élevé de la ligne 4 (1 enfant de moins de 7 ans × 8 000,00 $ = 8 000,00 $), des frais payés de la ligne 5 (`childcare.fees`, 2 518,65 $) et des deux tiers du revenu gagné de la ligne 6 (55 000,00 $ × 2/3 = 36 666,67 $) ; ligne 8 nulle = 2 518,65 $ | `federal-childcare $.childcareExpenseDeduction.annualLimitUnder7`, `federal-childcare $.childcareExpenseDeduction.earnedIncomeLimit.numerator`, `federal-childcare $.childcareExpenseDeduction.earnedIncomeLimit.denominator` | 2 518,65 $ |
| `federal.qpp-enhanced-deduction` | Déduction pour les cotisations bonifiées au RRQ | Annexe 8 (Québec), partie 2b, ligne 47 (puis T1, 22215) | `qpp.first-enhancement` 515,00 $ + `qpp.second-enhancement` 0,00 $ = 515,00 $ | `quebec-payroll $.qpp.federalTaxTreatment.deductionRate`, `quebec-payroll $.qpp.federalTaxTreatment.secondEnhancementDeductedShare` | 515,00 $ |
| `federal.net-income` | Revenu net | T1, 23600 | 55 000,00 $ − 2 518,65 $ − 515,00 $ = 51 966,35 $ (aucune autre déduction) | aucune : lignes précédentes | 51 966,35 $ |
| `federal.taxable-income` | Revenu imposable | T1, 26000 | ligne 23600, aucune déduction de l'étape 4 : 51 966,35 $ | aucune : lignes précédentes | 51 966,35 $ |
| `federal.tax-on-taxable-income` | Impôt fédéral sur le revenu imposable | T1, étape 5, partie A, ligne 77 (puis 40400) | 51 966,35 $ × 0,14 = 7 275,29 $ | `federal $.brackets[0].rate`, `federal $.brackets[0].upTo` | 7 275,29 $ |
| `federal.basic-personal-amount` | Montant personnel de base | T1, 30000 | ligne 23600 (51 966,35 $) de 181 440,00 $ ou moins : maximum 16 452,00 $ | `federal $.basicPersonalAmount.maximum`, `federal $.basicPersonalAmount.minimum`, `federal $.basicPersonalAmount.reductionStartsAbove`, `federal $.basicPersonalAmount.reductionEndsAt` | 16 452,00 $ |
| `federal.eligible-dependant-amount` | Montant pour une personne à charge admissible (familles : le parent seul, pour son premier enfant) | Annexe 5, ligne 30400, lignes 1 à 5 (puis T1, 30400) | annexe 5, ligne 30400, lignes 1 à 5 : montant personnel de base de la ligne 30000 (16 452,00 $) − revenu net de l'enfant à charge (0,00 $) = 16 452,00 $ | `federal $.eligibleDependantAmount.maximum`, `federal $.eligibleDependantAmount.minimum`, `federal $.basicPersonalAmount.reductionStartsAbove`, `federal $.basicPersonalAmount.reductionEndsAt` | 16 452,00 $ |
| `federal.qpp-base-amount` | Cotisations de base au RRQ pour les revenus d'emploi | Annexe 8 (Québec), partie 2b, ligne 35 (puis T1, 30800) | cotisation de base requise : `qpp.base` = 2 729,50 $ | `quebec-payroll $.qpp.federalTaxTreatment.creditRate` | 2 729,50 $ |
| `federal.ei-premium-amount` | Cotisations à l'assurance-emploi | T1, 31200 | case 18 du T4 : `ei.premium` = 715,00 $ | aucune : lignes précédentes | 715,00 $ |
| `federal.qpip-premium-amount` | Cotisations au régime provincial d'assurance parentale (RPAP) | T1, 31205 | case 55 du T4 : `qpip.premium` = 236,50 $ | `quebec-payroll $.qpip.federalTaxTreatment.creditShare` | 236,50 $ |
| `federal.canada-employment-amount` | Montant canadien pour emploi | T1, 31260 | le moins élevé de 1 501,00 $ et de la ligne 10100 (55 000,00 $) = 1 501,00 $ | `federal $.canadaEmploymentAmount` | 1 501,00 $ |
| `federal.credit-amounts` | Total des montants des crédits non remboursables | T1, 33500 | 16 452,00 $ + 16 452,00 $ + 2 729,50 $ + 715,00 $ + 236,50 $ + 1 501,00 $ = 38 086,00 $ | aucune : lignes précédentes | 38 086,00 $ |
| `federal.non-refundable-credits` | Crédits d'impôt non remboursables fédéraux | T1, 33800 (puis 35000) | 38 086,00 $ × 0,14 = 5332,04, arrondi à 5 332,04 $ | `federal $.nonRefundableCreditRate` | 5 332,04 $ |
| `federal.basic-tax` | Impôt fédéral de base | T1, 42900 | 7 275,29 $ − 5 332,04 $, jamais négatif = 1 943,25 $ | aucune : lignes précédentes | 1 943,25 $ |
| `federal.net-tax` | Impôt fédéral net | T1, 42000 | aucun crédit des lignes 40500 à 41800 : 1 943,25 $ | aucune : lignes précédentes | 1 943,25 $ |
| `federal.quebec-abatement` | Abattement du Québec remboursable | T1, 44000 | 1 943,25 $ × 0,165 = 320,63625, arrondi à 320,64 $ | `federal $.quebecAbatementRate` | 320,64 $ |

## Impôt du Québec

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `quebec.employment-income` | Revenus d'emploi | TP-1, 101 (case A du relevé 1) | case A du relevé 1 : 55 000,00 $ | aucune : lignes précédentes | 55 000,00 $ |
| `quebec.worker-deduction` | Déduction pour travailleur | Grille de calcul 201, lignes 1 à 9 (puis TP-1, 201) | le moins élevé de 55 000,00 $ × 0,06 = 3 300,00 $ et de 1 450,00 $ = 1 450,00 $ | `quebec $.workerDeduction.rate`, `quebec $.workerDeduction.maximum` | 1 450,00 $ |
| `quebec.qpp-deduction` | Déduction pour cotisation au RRQ | Annexe U, partie B, ligne 23 (puis TP-1, 248) | annexe U, partie B : `qpp.first-enhancement` 515,00 $ + `qpp.second-enhancement` 0,00 $ = 515,00 $ | `quebec-payroll $.qpp.quebecTaxTreatment.deductionRate`, `quebec-payroll $.qpp.quebecTaxTreatment.secondEnhancementDeductedShare` | 515,00 $ |
| `quebec.net-income` | Revenu net | TP-1, 275 (lignes 254 et 256) | 55 000,00 $ − 1 450,00 $ − 515,00 $ = 53 035,00 $ | aucune : lignes précédentes | 53 035,00 $ |
| `quebec.taxable-income` | Revenu imposable | TP-1, 299 | ligne 275, aucune déduction des lignes 276 à 297 : 53 035,00 $ | aucune : lignes précédentes | 53 035,00 $ |
| `quebec.tax-on-taxable-income` | Impôt sur le revenu imposable | Grille de calcul 401, ligne 8 (puis TP-1, 401) | 53 035,00 $ × 0,14 = 7 424,90 $ | `quebec $.brackets[0].rate`, `quebec $.brackets[0].upTo` | 7 424,90 $ |
| `quebec.basic-personal-amount` | Montant personnel de base | TP-1, 350 (puis 359) | montant de 2026 : 18 952,00 $ | `quebec $.basicPersonalAmount` | 18 952,00 $ |
| `quebec.living-alone-reduction` | Réduction selon le revenu familial | Annexe B, partie B, ligne 31 | lignes 24 à 31 : (revenu familial 53 035,00 $ − 42 955,00 $, nul si négatif) × 0,1875 = 1 890,00 $ | `quebec $.livingAloneAmount.reductionThreshold`, `quebec $.livingAloneAmount.reductionRate` | 1 890,00 $ |
| `quebec.living-alone-amount` | Montant pour personne vivant seule | Annexe B, partie B, ligne 32 (puis 34 et TP-1, 361) | ligne 20 : 2 172,00 $ − 1 890,00 $, jamais négatif = 282,00 $ | `quebec $.livingAloneAmount.amount` | 282,00 $ |
| `quebec.credit-amounts` | Total des montants des crédits non remboursables | TP-1, 377 | 18 952,00 $ + 282,00 $ = 19 234,00 $ | aucune : lignes précédentes | 19 234,00 $ |
| `quebec.non-refundable-credits` | Crédits d'impôt non remboursables | TP-1, 377.1 (puis 399) | 19 234,00 $ × 0,14 = 2692,76, arrondi à 2 692,76 $ | `quebec $.nonRefundableCreditRate` | 2 692,76 $ |
| `quebec.tax-after-credits` | Impôt après les crédits non remboursables | TP-1, 413 (puis 430 et 432) | 7 424,90 $ − 2 692,76 $, jamais négatif = 4 732,14 $ | aucune : lignes précédentes | 4 732,14 $ |
| `quebec.health-services-fund` | Cotisation au Fonds des services de santé | TP-1, 446 | aucun revenu autre qu'un revenu d'emploi (annexe F) : 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `quebec.drug-insurance-premium` | Cotisation au régime d'assurance médicaments du Québec | TP-1, 447 (case 449) | couvert toute l'année par un régime collectif (case 449) : 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `quebec.tax` | Impôt et cotisations du Québec | TP-1, 450 | 4 732,14 $ + 0,00 $ + 0,00 $ = 4 732,14 $ | aucune : lignes précédentes | 4 732,14 $ |

## Total

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `total.contributions` | Cotisations retenues (RRQ, AE et RQAP) | aucun : somme propre au simulateur | `qpp.base` 2 729,50 $ + `qpp.first-enhancement` 515,00 $ + `qpp.second-enhancement` 0,00 $ + `ei.premium` 715,00 $ + `qpip.premium` 236,50 $ = 4 196,00 $ | aucune : lignes précédentes | 4 196,00 $ |
| `total.income-tax` | Impôt fédéral net après l'abattement et impôt du Québec | aucun : T1, 43500 moins 44000, plus TP-1, 450 | `federal.net-tax` 1 943,25 $ − `federal.quebec-abatement` 320,64 $ + `quebec.tax` 4 732,14 $ = 6 354,75 $ | aucune : lignes précédentes | 6 354,75 $ |
| `total.taxes-and-contributions` | Impôts et cotisations | aucun : somme propre au simulateur | 4 196,00 $ + 6 354,75 $ = 10 550,75 $ | aucune : lignes précédentes | 10 550,75 $ |

## Impôts et cotisations

Total « impôts et cotisations » : **10 550,75 $**, soit les impôts sur le revenu (6 354,75 $) et les cotisations (4 196,00 $). Le crédit remboursable de la province pour frais de garde n'y est pas : il réduit le coût de la garde, ci-dessous.

## Garde des enfants

Ce que la garde coûte au foyer dans l'année : les frais payés, moins le crédit remboursable du Québec qui les réduit ; `childcare.total` (2 518,65 $) se retranche de ce qu'il reste au foyer. La déduction fédérale pour frais de garde est une ligne de l'adulte qui la demande (`federal.childcare-expense-deduction`), dans son impôt fédéral ci-dessus : elle baisse son revenu net, donc ses impôts.

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `childcare.fees` | Frais de garde d'enfants payés dans l'année (familles) | T778, partie A, ligne 67950 (puis partie B, ligne 5) | 9,65 $ × 261 jours = 2 518,65 $ | `quebec-childcare $.reducedContribution.dailyRate`, `quebec-childcare $.reducedContribution.maximumDaysPerYear` | 2 518,65 $ |
| `childcare.quebec-credit.eligible-expenses` | Frais de garde admissibles au crédit d'impôt du Québec | Annexe C, ligne 85 (lignes 39 à 50) | la contribution réduite ne donne pas droit au crédit : lignes 39 à 85 nulles = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `childcare.quebec-credit.family-income` | Revenu familial du crédit d'impôt pour frais de garde d'enfants du Québec | Annexe C, ligne 80 (lignes 76 et 78) | ligne 275 : 53 035,00 $ | aucune : lignes précédentes | 53 035,00 $ |
| `childcare.quebec-credit.credit` | Crédit d'impôt remboursable pour frais de garde d'enfants du Québec | Annexe C, lignes 92 à 98 (puis TP-1, 455) | taux du barème selon 53 035,00 $ : de plus de 51 225,00 $ à 122 290,00 $ : 70 % ; 0,00 $ × 70 % = 0,00 $ | `quebec-childcare $.childcareTaxCredit.rates[6].rate`, `quebec-childcare $.childcareTaxCredit.rates[6].upTo`, `quebec-childcare $.childcareTaxCredit.rates[5].upTo` | 0,00 $ |
| `childcare.total` | Coût net de la garde : les frais moins le crédit remboursable de la province | aucun : somme propre au simulateur | 2 518,65 $ − 0,00 $ = 2 518,65 $ | aucune : lignes précédentes | 2 518,65 $ |

## Allocations et crédits remboursables

Les allocations et les crédits remboursables que le foyer reçoit pour la période de juillet 2026 à juin 2027, calculés sur le revenu de l'année de base pris égal à celui du cas (D6), sauf la prime au travail, celle de l'année 2026. Chaque ligne `benefits.*` est positive ou nulle, et `benefits.total` s'ajoute à ce qu'il reste : revenu d'emploi, moins `total.taxes-and-contributions` et `childcare.total`, plus `benefits.total`.

- **Allocation canadienne pour enfants** (ACE, `federal-benefits $.canadaChildBenefit`) : le montant maximal de chaque enfant selon son âge (moins de 6 ans ou de 6 à 17 ans), moins la réduction selon le revenu familial net rajusté et le nombre d'enfants, à deux taux au-delà de ses deux seuils ; calcul de l'ARC, sans formulaire du contribuable.
- **ACEBE d'un parent seul** : le premier enfant compte au montant d'un adulte (445 $ au lieu de 234 $), et le supplément pour personne seule (234 $) s'ajoute en entier, sans mise en œuvre selon le revenu, comme le calcule l'ARC pour un parent seul.
- **Crédit pour la solidarité** : la composante relative au logement s'augmente d'un montant par enfant (annexe D) ; un parent qui n'habite qu'avec des enfants de moins de 18 ans a le montant pour personne vivant seule de la composante TVQ (annexe D, ligne 12).
- **Prime au travail** : les taux et les seuils d'un foyer avec un enfant à charge (annexe P) ; elle est nulle pour ce revenu familial.
- **Allocation famille : aucune ligne pour l'instant.** Ses montants de janvier à juin 2027 (`$.familyAllowance.periods[1]` de `data/2026/quebec/benefits.json`) ne sont pas publiés le 2026-11-25. Décision du mainteneur du 2026-11-25 (tâche 2.13) : le cas gagnera ses lignes de l'Allocation famille quand Finances Québec publiera les paramètres de 2027, et repassera alors à `captured`. D'ici là, `benefits.total` ne la compte pas, et le relevé de Finances Québec, qui en calcule une pour 2026, n'est pas comparé sur ce montant.
- **ACT** : aucune ligne, comme pour les foyers sans enfant de Gatineau (décision du mainteneur du 2026-11-25, tâche 2.10).
- **Versement spécial pour l'épicerie et l'énergie** : écarté, sans ligne (décision du mainteneur du 2026-11-26, `docs/product/roadmap.md`, phase 3, « Avant de créer les tâches », travail E). Le bulletin d'information 2026-4 du ministère des Finances du Québec du 25 mai 2026 (`finances-quebec-bulletin-2026-4`, autorité A, capture `2026-11-26-finances-quebec-bulletin-2026-4`, section 1, pages 3 à 7) l'instaure comme un crédit d'impôt remboursable « pour l’année d’imposition 2025 » : une aide ponctuelle, non réductible selon le revenu, de 100 $ pour une personne seule ou de 150 $ pour un couple, plus 50 $ par ménage qui a des enfants mineurs au 1er avril 2026. Sa date de versement : « à compter du 4 juin 2026, sans avoir à en faire la demande » (page 6). Ses conditions : le particulier admissible est celui « qui se qualifie à titre de particulier admissible au crédit d’impôt pour la solidarité à l’égard de la période de versement ayant commencé le 1er juillet 2025 et se terminant le 30 juin 2026 relative à l’année de référence qui a pris fin le 31 décembre 2024 » (page 4), qui devait donc, entre autres, résider au Québec à la fin de 2024, et il n'y a pas droit s'il « a cessé de résider au Québec avant le 1er avril 2026 » (page 7). Son document explicatif (`finances-quebec-bulletin-2026-4-information-complementaire`, autorité A, capture `2026-11-26-finances-quebec-bulletin-2026-4-information-complementaire`, section 1) le dit « un versement forfaitaire unique non réductible », réservé aux ménages qui bénéficient « du crédit d’impôt pour la solidarité relativement à la période de versement allant de juillet 2025 à juin 2026 ». Il ne touche donc pas la période de juillet 2026 à juin 2027 que suivent les prestations du cas (D6) : versé en juin 2026, au titre de 2025, à qui résidait au Québec à la fin de 2024, il n'est pas dû au foyer qui s'installe à Gatineau en 2026. Le calculateur de Finances Québec le compte dans son année 2026, qui couvre l'année civile (150,00 $ pour ce foyer, 100 $ et le montant additionnel de 50 $ des enfants mineurs) : un écart de 150,00 $ entre son relevé et ce que le cas reçoit, expliqué par cette période et ces conditions, pas une erreur de la feuille ; aucune comparaison ne le reprend (« Relevés d'oracle des prestations »).

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `benefits.adjusted-family-net-income` | Revenu familial net rajusté des prestations de l'ARC | aucun : revenu net de la T1 | ligne 23600 : 51 966,35 $ | aucune : lignes précédentes | 51 966,35 $ |
| `benefits.canada-child.base-amount` | Montant maximal de l'Allocation canadienne pour enfants (ACE), selon l'âge des enfants (familles) | aucun : calcul de l'ARC | 1 enfant de moins de 6 ans × 8 157,00 $ = 8 157,00 $ | `federal-benefits $.canadaChildBenefit.maximumPerChildUnder6` | 8 157,00 $ |
| `benefits.canada-child.reduction` | Réduction de l'ACE selon le revenu familial net rajusté et le nombre d'enfants | aucun : calcul de l'ARC | 1 enfant : (51 966,35 $ − 38 237,00 $, nul si négatif) × 0,07 = 961,05 $ | `federal-benefits $.canadaChildBenefit.firstReductionThreshold`, `federal-benefits $.canadaChildBenefit.secondReductionThreshold`, `federal-benefits $.canadaChildBenefit.reductions[0].firstRate` | 961,05 $ |
| `benefits.canada-child.benefit` | Allocation canadienne pour enfants | aucun : calcul de l'ARC | 8 157,00 $ − 961,05 $, jamais négatif = 7 195,95 $ | aucune : lignes précédentes | 7 195,95 $ |
| `benefits.groceries.base-amount` | Montants de base de l'ACEBE | aucun : calcul de l'ARC | 445,00 $ pour l'adulte | `federal-benefits $.groceriesAndEssentialsBenefit.adultAmount` | 445,00 $ |
| `benefits.groceries.child-amount` | Montants pour enfants de l'ACEBE (familles ; le premier enfant d'un parent seul au montant d'un conjoint) | aucun : calcul de l'ARC | parent seul : 445,00 $ pour le premier enfant, au lieu du montant pour enfant = 445,00 $ | `federal-benefits $.groceriesAndEssentialsBenefit.singleParentFirstChildAmount` | 445,00 $ |
| `benefits.groceries.single-supplement` | Supplément pour personne seule de l'ACEBE | aucun : calcul de l'ARC | parent seul : le supplément entier, sans mise en œuvre selon le revenu = 234,00 $ | `federal-benefits $.groceriesAndEssentialsBenefit.singleSupplement.maximum` | 234,00 $ |
| `benefits.groceries.reduction` | Réduction de l'ACEBE selon le revenu familial net rajusté | aucun : calcul de l'ARC | (51 966,35 $ − 46 432,00 $, nul si négatif) × 0,05 = 276,72 $ | `federal-benefits $.groceriesAndEssentialsBenefit.reductionThreshold`, `federal-benefits $.groceriesAndEssentialsBenefit.reductionRate` | 276,72 $ |
| `benefits.groceries.benefit` | Allocation canadienne pour l'épicerie et les besoins essentiels (ACEBE) | aucun : calcul de l'ARC | 445,00 $ + 445,00 $ + 234,00 $ − 276,72 $, jamais négatif = 847,28 $ | aucune : lignes précédentes | 847,28 $ |
| `benefits.quebec-family-income` | Revenu familial du Québec | Annexe P, partie C, ligne 54 (ligne 52) | ligne 275 : 53 035,00 $ | aucune : lignes précédentes | 53 035,00 $ |
| `benefits.solidarity.qst-component` | Composante relative à la TVQ du crédit pour solidarité | Annexe D, partie A, ligne 12 | 363,00 $ + 172,00 $ pour une personne qui vit seule (un parent qui n'habite qu'avec des enfants de moins de 18 ans, annexe D, ligne 12) = 535,00 $ | `quebec-benefits $.solidarityCredit.qstComponent.baseAmount`, `quebec-benefits $.solidarityCredit.qstComponent.livingAloneAmount` | 535,00 $ |
| `benefits.solidarity.housing-component` | Composante relative au logement du crédit pour solidarité | Annexe D, partie A, lignes 32 et 33 | 746,00 $ + 1 enfant × 158,00 $ = 904,00 $ | `quebec-benefits $.solidarityCredit.housingComponent.singleOrSingleParentAmount`, `quebec-benefits $.solidarityCredit.housingComponent.amountPerChild` | 904,00 $ |
| `benefits.solidarity.reduction` | Réduction du crédit pour solidarité selon le revenu familial | aucun : calcul de Revenu Québec | (53 035,00 $ − 43 195,00 $, nul si négatif) × 0,06 = 590,40 $ | `quebec-benefits $.solidarityCredit.reductionThreshold`, `quebec-benefits $.solidarityCredit.reductionRate` | 590,40 $ |
| `benefits.solidarity.credit` | Crédit d'impôt pour solidarité | aucun : calcul de Revenu Québec | 535,00 $ + 904,00 $ − 590,40 $, sans descendre sous la composante TVQ seule réduite à 0,03 (239,80 $) = 848,60 $ | `quebec-benefits $.solidarityCredit.singleComponentReductionRate` | 848,60 $ |
| `benefits.work-premium.work-income` | Revenu de travail de la prime au travail | Annexe P, partie A, ligne 29 (puis partie E, ligne 64) | revenu d'emploi : 55 000,00 $ | aucune : lignes précédentes | 55 000,00 $ |
| `benefits.work-premium.before-reduction` | Prime au travail avant la réduction | Annexe P, partie E, lignes 64 à 76 | (le moins élevé de 55 000,00 $ et de 12 808,00 $, moins 2 400,00 $) × 0,3 (taux avec un enfant à charge) = 3 122,40 $ | `quebec-benefits $.workPremium.oneAdult.reductionThreshold`, `quebec-benefits $.workPremium.oneAdult.workIncomeExclusion`, `quebec-benefits $.workPremium.oneAdult.rateWithChild` | 3 122,40 $ |
| `benefits.work-premium.reduction` | Réduction de la prime au travail selon le revenu familial | Annexe P, partie E, lignes 78 à 83 | (53 035,00 $ − 12 808,00 $, nul si négatif) × 0,1 = 4 022,70 $ | `quebec-benefits $.workPremium.oneAdult.reductionThreshold`, `quebec-benefits $.workPremium.reductionRate` | 4 022,70 $ |
| `benefits.work-premium.credit` | Crédit d'impôt relatif à la prime au travail | Annexe P, partie E, ligne 84 (puis 87, 89 et 90 ; TP-1, ligne 456) | 3 122,40 $ − 4 022,70 $, jamais négatif = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `benefits.total` | Allocations et crédits remboursables reçus | aucun : somme propre au simulateur | 7 195,95 $ + 847,28 $ + 848,60 $ + 0,00 $ = 8 891,83 $ | aucune : lignes précédentes | 8 891,83 $ |

## Relevés d'oracle

Chaque relevé compare les montants d'un oracle aux lignes du cas (`data/reference-cases/README.md`, « Relevés d'oracle ») : le montant de l'oracle sans son signe, le montant attendu (les lignes du cas qu'il couvre, la somme de celles qu'il ajoute moins celles qu'il retranche) et l'écart, oracle moins feuille. Un écart d'au plus un dollar est l'arrondi de l'oracle ou de ses versements ; chaque écart de plus d'un dollar a son explication sous le tableau. Les lignes qui composent un montant comparé (revenus, montants de base, réductions) sont couvertes par la comparaison de ce montant.

### Calculateur du revenu disponible du ministère des Finances du Québec

Calcul de votre revenu disponible 2025 et 2026 du ministère des Finances du Québec (`finances-quebec-calculateur-revenu-disponible`, autorité A, mis à jour le 18 juin 2026), colonne 2026, capture `2026-11-25-finances-quebec-revenu-disponible-gatineau-single-parent-55000`, prise par le parcours `finances-quebec-revenu-disponible` de `tools/capture` (version 0.8.0) : « Famille monoparentale », revenu de 55 000,00 $, 40 ans, un enfant : un enfant de 3 ans, 2 519 $ de frais, place « Subventionné ». Le calculateur prend des dollars entiers, au plus 15 000 $ de frais par enfant (le parcours saisit les frais de la feuille arrondis au dollar ; pour une place subventionnée, sa part de `childcare.fees`) ; il calcule le foyer entier, arrondit au dollar, affiche les impôts et les cotisations en négatif, ne demande pas le lieu de travail et suppose le régime public d'assurance médicaments.

| Montant de l'oracle | Lignes du cas | Oracle | Feuille | Écart |
|---|---|---|---|---|
| Régime fiscal du Québec : Impôt sur le revenu des particuliers, 2026 | `quebec.tax-after-credits` | 4 732,00 $ | 4 732,14 $ | −0,14 $ |
| Fonds des services de santé, 2026 | `quebec.health-services-fund` | 0,00 $ | 0,00 $ | 0,00 $ |
| Régime d’assurance médicaments du Québec, 2026 (1) | `quebec.drug-insurance-premium` | 766,00 $ | 0,00 $ | +766,00 $ |
| Régime fiscal fédéral : Impôt sur le revenu des particuliers, 2026 | `federal.net-tax` − `federal.quebec-abatement` | 1 623,00 $ | 1 622,61 $ | +0,39 $ |
| Impôt sur le revenu des particuliers, du Québec et fédéral, 2026 | `total.income-tax` | 6 355,00 $ | 6 354,75 $ | +0,25 $ |
| Régime de rentes du Québec (RRQ), 2026 | `qpp.base` + `qpp.first-enhancement` + `qpp.second-enhancement` | 3 245,00 $ | 3 244,50 $ | +0,50 $ |
| Assurance-emploi, 2026 | `ei.premium` | 715,00 $ | 715,00 $ | 0,00 $ |
| Régime québécois d’assurance parentale (RQAP), 2026 | `qpip.premium` | 237,00 $ | 236,50 $ | +0,50 $ |
| Régime de rentes du Québec, assurance-emploi et RQAP, 2026 (2) | `total.contributions` | 4 197,00 $ | 4 196,00 $ | +1,00 $ |
| Allocation canadienne pour l’épicerie et les besoins essentiels, 2026 (3) | `benefits.groceries.benefit` | 1 127,00 $ | 847,28 $ | +279,72 $ |
| Crédit pour la solidarité, 2026 | `benefits.solidarity.credit` | 849,00 $ | 848,60 $ | +0,40 $ |
| Prime au travail, 2026 | `benefits.work-premium.credit` | 0,00 $ | 0,00 $ | 0,00 $ |
| Frais de garde, 2026 | `childcare.fees` | 2 519,00 $ | 2 518,65 $ | +0,35 $ |
| Crédit d’impôt pour frais de garde d’enfants, 2026 | `childcare.quebec-credit.credit` | 0,00 $ | 0,00 $ | 0,00 $ |
| Allocation canadienne pour enfants, 2026 | `benefits.canada-child.benefit` | 7 196,00 $ | 7 195,95 $ | +0,05 $ |

(1) Le calculateur compte la prime du régime public d'assurance médicaments (766,00 $ pour ce revenu), alors que le cas suppose l'assurance médicaments de base d'un régime collectif toute l'année, par le régime collectif auquel l'adulte a adhéré par son employeur (numéro 14 à la case 449 de la TP-1), hypothèse des tâches 2.7 et 2.13 qui reprend la décision du mainteneur du 2026-11-24 (tâche 1.10) : une hypothèse différente, la ligne 447 de la TP-1 nulle dans la feuille. Le calculateur n'a pas d'option pour un régime collectif, et ses enfants y sont couverts sans prime.

(2) Un dollar tout juste, qui n'appelle pas d'explication : la somme de trois montants arrondis au dollar, le RRQ (3 245 $ pour 3 244,50 $) et le RQAP (237 $ pour 236,50 $), deux moitiés arrondies vers le haut.

(3) Le calculateur compte dans son année 2026, en plus de l'ACEBE de juillet 2026 à juin 2027 que le cas suit, le versement unique de juin 2026, la moitié du crédit pour la TPS/TVH de juillet 2025 à juin 2026 (560,00 $ dans sa colonne 2025, soit 280,00 $), qui tombe avant la période du cas (D6, tâche 2.10) : 847,28 $ + 280,00 $ = 1 127,28 $, arrondi par le calculateur à 1 127,00 $. Une période différente de celle du cas, pas une erreur de la feuille.

Le calculateur compte aussi une Allocation famille de 3 785,00 $ pour 2026, que le cas n'a pas encore (ci-dessus, décision du mainteneur du 2026-11-25), et un versement spécial pour l'épicerie et l'énergie de 150,00 $, que le cas n'a pas (écarté ci-dessus : versé à compter du 4 juin 2026, au titre du crédit pour solidarité de juillet 2025 à juin 2026) : aucune ligne à comparer, un écart de 150,00 $ expliqué. Il ne compte pas d'Allocation canadienne pour les travailleurs pour ce foyer (un tiret).

## Taxes de vente

Partie ajoutée le 2026-11-26 par la tâche 3.8 : les taxes de vente que le foyer paie dans l'année sur un panier de consommation estimé, le même des deux côtés de la rivière, selon la méthode de [`docs/methods/panier.md`](../../methods/panier.md) (décision du mainteneur du 2026-11-26 : ses huit recommandations, retenues telles quelles). À Gatineau, la TPS et la TVQ (`sales-tax.gst`, `sales-tax.qst`). Ses lignes sont du signe des lignes payées : `sales-tax.total` se retranche de ce qu'il reste au foyer. Elles sont celles du foyer, sans préfixe d'adulte (`data/reference-cases/README.md`, « Lignes des taxes de vente »). Aucune ne suit un formulaire : aucun formulaire du contribuable ne calcule une taxe de vente, et la méthode écrit chaque règle.

### Données et hypothèses

Les données : `data/2026/federal/household-spending.json` (préfixe `household-spending`, le panier, tâche 3.7), `data/2026/federal/sales-tax.json` (`federal-sales-tax`), `data/2026/ontario/sales-tax.json` (`ontario-sales-tax`) et `data/2026/quebec/sales-tax.json` (`quebec-sales-tax`). La colonne « Données » donne le chemin JSON de chaque valeur dans le fichier que son préfixe nomme.

- **Le revenu qui situe le foyer** (méthode, section 4) : le revenu d'emploi brut de ses adultes, 55 000,00 $, le même des deux côtés, sans ses prestations (hypothèse affichée) ; ramené en dollars de 2023 par l'IPC d'ensemble du Canada, moyenne annuelle, de 2023 (157,1) à 2025 (164,2), la dernière année complète publiée (décision 7) : `sales-tax.reference-income`, arrondi au cent.
- **La position dans les quintiles** (décision 3) : le revenu moyen de chaque quintile de l'Enquête canadienne sur le revenu (tableau 11-10-0192-01, familles économiques et personnes hors famille économique, Canada, 2023), la moyenne de ses deux déciles, en dollars de 2024, ramené en dollars de 2023 par l'IPC (157,1 ÷ 160,9), sans arrondi : 22 456,81 $, 51 650,65 $, 83 920,11 $, 129 761,28 $, 263 086,36 $ (affichés au cent). L'unité de l'ECR, la famille économique, n'est pas celle de l'EDM, le ménage (interprétation 3, méthode, section 4).
- **L'interpolation** : 52 621,80 $ se situe entre le revenu moyen du deuxième quintile (51 650,65 $) et celui du troisième quintile (83 920,11 $) ; le poids du second est (52 621,80 $ − 51 650,65 $) ÷ (83 920,11 $ − 51 650,65 $) = 0,030095 (affiché à six décimales, jamais arrondi dans le calcul). Chaque catégorie vaut sa dépense du deuxième quintile plus 0,030095 fois l'écart jusqu'à celle du troisième quintile (Enquête sur les dépenses des ménages de 2023, tableau 11-10-0223-01, Canada, autorité B).
- **La composition** (décision 4 (a)) : un parent seul et son enfant ; les vêtements pour enfants sont ceux des « Ménages monoparentaux sans personne additionnelle » du Canada (tableau 11-10-0224-01 : 441 $) ; leurs jouets sont supprimés (`F`) : ceux du quintile restent dans le matériel de loisirs, à son traitement, jamais estimés (méthode, section 7, règle 3 ; « Ce qui change » de la tâche 3.7).
- **Les aliments achetés au magasin** (décision 4 (b)) : seule leur part taxable entre dans le panier, les boissons gazeuses sucrées, les confiseries et les croustilles du tableau 11-10-0125-01, tous ménages du Canada : 136 $ + 119 $ + 80 $ + 64 $ + 9 $ + 123 $ = 531 $ sur 8 579 $, soit 0,061895 (interprétation 2), appliquée à la dépense de chaque quintile ; le reste est détaxé des deux côtés.
- **Ce que le panier écarte** (méthode, section 3) : le loyer, l'électricité et le chauffage, la garde, tout le transport privé, le transport en commun, les voyages, les impôts et cotisations, l'assurance-vie et les dons ; et chaque catégorie détaxée ou exonérée des deux côtés (méthode, section 6), dont les primes d'assurance et l'immatriculation des véhicules récréatifs, retranchées de leur catégorie mère.
- **Les traitements** (méthode, section 6) : au taux général, la TVH de 13 % à Ottawa, la TPS de 5 % et la TVQ de 9,975 % à Gatineau ; les vêtements pour enfants, avec la remise de la partie provinciale de 8 % de la TVH à Ottawa (5 %), et la TPS et la TVQ à Gatineau ; les livres, avec la même remise à Ottawa, et la TPS seule à Gatineau (la TVQ ne s'y applique pas) ; les autres articles en papier (le papier hygiénique et les mouchoirs), sans TVQ à partir du 15 juillet 2026 : la TVQ s'y applique 195 jours sur 365 (du 1er janvier au 14 juillet).
- **Ce que la méthode suppose** (section 8, hypothèses du poste) : le panier d'un ménage moyen du Canada au même revenu, le même des deux côtés, tout acheté dans la province de résidence ; les dépenses de 2023 indexées par l'IPC d'ensemble, en dollars de 2025.
- **Arrondi** : le revenu de référence arrondi au cent ; chaque catégorie, interpolée sans arrondi ; chaque ligne du panier, la somme exacte des catégories de son traitement en dollars de 2023, multipliée par l'IPC (164,2 ÷ 157,1) et arrondie une fois au cent, la moitié vers le haut ; chaque taxe sur les lignes arrondies du panier, arrondie une fois au cent sur l'année (méthode, section 7, règle 5). Une vraie caisse arrondit la taxe de chaque achat : l'écart se compte en cents.

### Le panier

La dépense de chaque catégorie retenue dans les deux quintiles qui encadrent le foyer, puis celle du foyer, interpolée au poids 0,030095, en dollars de 2023 (affichée au cent) :

| Catégorie de l'EDM | Traitement | Deuxième quintile | Troisième quintile | Dépense du foyer (dollars de 2023) |
|---|---|---|---|---|
| Part taxable des aliments achetés au magasin (`taxableStoreFood`) | au taux général | 7 181 $ × 0,061895 | 7 904 $ × 0,061895 | 445,82 $ |
| Aliments achetés au restaurant (`restaurantFood`) | au taux général | 2 402 $ | 3 213 $ | 2 426,41 $ |
| Communications (`communications`) | au taux général | 2 967 $ | 3 502 $ | 2 983,10 $ |
| Aide domestique et autres services d'entretien ménager (sauf les services de garde) (`domesticHelp`) | au taux général | 91 $ | 107 $ | 91,48 $ |
| Dépenses pour les animaux domestiques (`pets`) | au taux général | 551 $ | 707 $ | 555,69 $ |
| Produits et équipement de nettoyage (`cleaningProducts`) | au taux général | 251 $ | 231 $ | 250,40 $ |
| Papeterie (sauf les fournitures scolaires) (`stationery`) | au taux général | 72 $ | 75 $ | 72,09 $ |
| Autres articles en papier (`otherPaperArticles`) | autres articles en papier | 198 $ | 177 $ | 197,37 $ |
| Articles en plastique et en aluminium (`plasticAndFoilArticles`) | au taux général | 54 $ | 51 $ | 53,91 $ |
| Fournitures et services de jardinage (`gardening`) | au taux général | 304 $ | 281 $ | 303,31 $ |
| Autres accessoires pour la maison (`otherHouseAccessories`) | au taux général | 109 $ | 214 $ | 112,16 $ |
| Ameublement et équipement ménagers (`furnishingsAndEquipment`) | au taux général | 2 404 $ | 3 162 $ | 2 426,81 $ |
| Vêtements et accessoires (`clothingAndAccessories`) | au taux général | 2 076 $ − 203 $ = 1 873 $ | 2 661 $ − 269 $ = 2 392 $ | 1 888,62 $ |
| Vêtements pour enfants (enfants âgés de moins de 14 ans) (`childrensClothing`) | vêtements pour enfants | 441 $ (type de ménage) | 441 $ (type de ménage) | 441,00 $ |
| Taxi (inclut les pourboires) (`taxi`) | au taux général | 72 $ | 72 $ | 72,00 $ |
| Autres moyens de transport locaux (`otherLocalTransport`) | au taux général | 27 $ | 43 $ | 27,48 $ |
| Services de transport entre particuliers (`ridesharing`) | au taux général | 71 $ | 111 $ | 72,20 $ |
| Services de déménagement et d'entreposage (`moving`) | au taux général | 69 $ | 136 $ | 71,02 $ |
| Médicaments, produits pharmaceutiques, articles et équipement pour soins de santé sans ordonnance (`nonPrescriptionHealthProducts`) | au taux général | 642 $ | 673 $ | 642,93 $ |
| Soins personnels (`personalCare`) | au taux général | 1 382 $ | 1 672 $ | 1 390,73 $ |
| Matériel de loisirs et services connexes (`recreationEquipment`) | au taux général | 1 072 $ | 1 362 $ − 131 $ = 1 231 $ | 1 076,79 $ |
| Jouets pour enfants (`toys`) | au taux général | supprimée (F) : dans la catégorie mère | 131 $ (type de ménage supprimé : le quintile, dans sa catégorie mère) | 3,94 $ |
| Matériel et services de divertissement au foyer (`homeEntertainment`) | au taux général | 236 $ | 292 $ | 237,69 $ |
| Divertissement (`entertainment`) | au taux général | 698 $ | 837 $ | 702,18 $ |
| Fréquentation d'établissements récréatifs et frais pour autres activités récréatives (`recreationFacilities`) | au taux général | 257 $ | 341 $ | 259,53 $ |
| Autres services récréatifs (`otherRecreationServices`) | au taux général | 61 $ | 93 $ | 61,96 $ |
| Véhicules récréatifs et services connexes (`recreationalVehicles`) | au taux général | 486 $ − 40 $ − 16 $ = 430 $ | 697 $ − 51 $ − 23 $ = 623 $ | 435,81 $ |
| Cours et leçons d’intérêt personnel (sauf les cours de conduite) (`personalInterestCourses`) | au taux général | 97 $ | 170 $ | 99,20 $ |
| Manuels et fournitures scolaires (`textbooksAndSupplies`) | au taux général | 81 $ | 127 $ | 82,38 $ |
| Matériel de lecture et autres imprimés (`readingMaterials`) | au taux général | 137 $ − 71 $ = 66 $ | 169 $ − 104 $ = 65 $ | 65,97 $ |
| Livres et livres numériques (sauf les manuels scolaires) (`books`) | livres | 71 $ | 104 $ | 71,99 $ |
| Produits de tabac, boissons alcoolisées et cannabis pour usage non-thérapeutique (`tobaccoAlcoholCannabis`) | au taux général | 1 569 $ | 1 812 $ | 1 576,31 $ |
| Honoraires d'avocat et de notaire non reliés au logement (`legalFees`) | au taux général | 115 $ | 174 $ | 116,78 $ |
| Contributions et cotisations à des clubs sociaux et d'autres organisations (`socialClubs`) | au taux général | 27 $ | 53 $ | 27,78 $ |
| Services funéraires (`funeralServices`) | au taux général | 208 $ | 230 $ | 208,66 $ |
| Adhésion aux magasins de gros/magasins de détails (`warehouseMemberships`) | au taux général | 90 $ | 114 $ | 90,72 $ |

### Lignes

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `sales-tax.reference-income` | Revenu du foyer qui situe son panier, en dollars de 2023 | aucun : méthode du panier (`docs/methods/panier.md`) | 55 000,00 $ × 157,1 ÷ 164,2 = 52 621,80 $, arrondi à 52 621,80 $ | `household-spending $.consumerPriceIndex[0].index`, `household-spending $.consumerPriceIndex[2].index` | 52 621,80 $ |
| `sales-tax.basket.general` | Panier au taux général des deux côtés | aucun : méthode du panier (`docs/methods/panier.md`) | somme des 33 catégories de ce traitement du tableau du panier, 18 931,86 $ (dollars de 2023) × 164,2 ÷ 157,1 = 19 787,47 $, arrondi à 19 787,47 $ | `household-spending` : `$.consumerPriceIndex[0].index`, `$.consumerPriceIndex[1].index`, `$.consumerPriceIndex[2].index`, `$.incomeDeciles[2].meanIncome`, `$.incomeDeciles[3].meanIncome`, `$.incomeDeciles[4].meanIncome`, `$.incomeDeciles[5].meanIncome`, `$.quintiles[1]` et `$.quintiles[2]` (chaque catégorie de ce traitement dans le tableau du panier), `$.storeFood.total` et ses six catégories taxables ; `federal-sales-tax $.taxableStoreFood` (ses six catégories) | 19 787,47 $ |
| `sales-tax.basket.childrens-clothing` | Vêtements pour enfants du panier | aucun : méthode du panier (`docs/methods/panier.md`) | la catégorie de ce traitement du tableau du panier, 441,00 $ (dollars de 2023) × 164,2 ÷ 157,1 = 460,93 $, arrondi à 460,93 $ | `household-spending` : `$.consumerPriceIndex[0].index`, `$.consumerPriceIndex[1].index`, `$.consumerPriceIndex[2].index`, `$.incomeDeciles[2].meanIncome`, `$.incomeDeciles[3].meanIncome`, `$.incomeDeciles[4].meanIncome`, `$.incomeDeciles[5].meanIncome`, `$.householdTypes.loneParent.childrensClothing` | 460,93 $ |
| `sales-tax.basket.books` | Livres du panier | aucun : méthode du panier (`docs/methods/panier.md`) | la catégorie de ce traitement du tableau du panier, 71,99 $ (dollars de 2023) × 164,2 ÷ 157,1 = 75,25 $, arrondi à 75,25 $ | `household-spending` : `$.consumerPriceIndex[0].index`, `$.consumerPriceIndex[1].index`, `$.consumerPriceIndex[2].index`, `$.incomeDeciles[2].meanIncome`, `$.incomeDeciles[3].meanIncome`, `$.incomeDeciles[4].meanIncome`, `$.incomeDeciles[5].meanIncome`, `$.quintiles[1]` et `$.quintiles[2]` (chaque catégorie de ce traitement dans le tableau du panier) | 75,25 $ |
| `sales-tax.basket.other-paper-articles` | Autres articles en papier du panier | aucun : méthode du panier (`docs/methods/panier.md`) | la catégorie de ce traitement du tableau du panier, 197,37 $ (dollars de 2023) × 164,2 ÷ 157,1 = 206,29 $, arrondi à 206,29 $ | `household-spending` : `$.consumerPriceIndex[0].index`, `$.consumerPriceIndex[1].index`, `$.consumerPriceIndex[2].index`, `$.incomeDeciles[2].meanIncome`, `$.incomeDeciles[3].meanIncome`, `$.incomeDeciles[4].meanIncome`, `$.incomeDeciles[5].meanIncome`, `$.quintiles[1]` et `$.quintiles[2]` (chaque catégorie de ce traitement dans le tableau du panier) | 206,29 $ |
| `sales-tax.basket.total` | Panier taxable d'au moins un côté, en dollars de 2025 | aucun : somme propre au simulateur | 19 787,47 $ + 460,93 $ + 75,25 $ + 206,29 $ = 20 529,94 $ | aucune : lignes précédentes | 20 529,94 $ |
| `sales-tax.gst` | TPS sur le panier | aucun : taux de l'ARC | 20 529,94 $ × 0,05 = 1 026,4970 $, arrondi à 1 026,50 $ | `federal-sales-tax $.gstRate` | 1 026,50 $ |
| `sales-tax.qst` | TVQ sur le panier | aucun : taux cité par l'ARC, règles du ministère des Finances du Québec | (19 787,47 $ + 460,93 $ = 20 248,40 $) × 0,09975 + 75,25 $ × 0 + 206,29 $ × (0,09975 × 195 + 0 × 170) ÷ 365 = 2 030,7713 $, arrondi à 2 030,77 $ | `quebec-sales-tax $.qstRate`, `quebec-sales-tax $.basketRates.books`, `quebec-sales-tax $.basketRates.otherPaperArticles.periods[0].rate`, `quebec-sales-tax $.basketRates.otherPaperArticles.periods[0].effectiveUntil.month`, `quebec-sales-tax $.basketRates.otherPaperArticles.periods[0].effectiveUntil.day`, `quebec-sales-tax $.basketRates.otherPaperArticles.periods[1].rate`, `quebec-sales-tax $.basketRates.otherPaperArticles.periods[1].effectiveFrom.month`, `quebec-sales-tax $.basketRates.otherPaperArticles.periods[1].effectiveFrom.day` | 2 030,77 $ |
| `sales-tax.total` | Taxes de vente de l'année | aucun : somme propre au simulateur | `sales-tax.gst` 1 026,50 $ + `sales-tax.qst` 2 030,77 $ = 3 057,27 $ | aucune : lignes précédentes | 3 057,27 $ |

### Relevés d'oracle des taxes de vente

Aucune ligne des taxes de vente n'a d'oracle, et chacune se vérifie par cette feuille, la méthode et les citations de ses données :

- **Le panier** : aucun calculateur officiel ne donne le panier d'un foyer ; Statistique Canada publie les dépenses moyennes par quintile et par type de ménage (tableaux cités), et chaque ligne du panier en découle par les règles de la section 7 de la méthode, que le tableau du panier montre catégorie par catégorie.
- **Les taxes** : aucun calculateur officiel ne calcule les taxes d'un panier, ni ne connaît les catégories détaxées, les remises au point de vente de l'Ontario ou les mesures propres à la TVQ. La calculatrice de la TPS/TVH de l'ARC (source `arc-taux-tps-tvh`, la page même dont le tableau des taux est cité, capture `2026-11-26-arc-taux-tps-tvh`) ne fait que multiplier un montant saisi par le taux d'une province : la relever sur les lignes du panier comparerait le produit d'un taux cité par un montant de cette feuille à lui-même, sans rien vérifier de la méthode ; elle n'est pas relevée.
- **La confiance** : le panier est d'autorité B, mais sa construction (la répartition de l'ECR pour l'EDM, la correspondance des catégories) est une interprétation 3 : ses lignes restent « À confirmer » jusqu'à la contre-vérification du mainteneur (méthode, « Ce qui reste à confirmer »).
