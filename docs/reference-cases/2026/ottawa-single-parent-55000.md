# Cas de référence 2026 : parent seul à Ottawa, 55 000 $, un enfant de 3 ans en garde subventionnée

Feuille de calcul du cas `ottawa-single-parent-55000`, écrite à la main avant le code (`docs/architecture.md`, D5). Ses valeurs attendues sont dans [`data/reference-cases/2026/ottawa-single-parent-55000.json`](../../../data/reference-cases/2026/ottawa-single-parent-55000.json), statut `captured` (relevées par un agent, à contre-vérifier par le mainteneur). Le format des cas, les enfants et leur garde, les lignes d'un couple et les identifiants de ligne sont dans [`data/reference-cases/README.md`](../../../data/reference-cases/README.md). Tâche 2.13 de `docs/product/roadmap.md`.

## Foyer

Parent seul d'Ottawa, moins de 65 ans, sans conjoint au 31 décembre, qui vit seul avec son enfant toute l'année, locataire ; un seul revenu d'emploi de 55 000,00 $ d'un employeur de l'Ontario, lieu de travail à Ottawa toute l'année ; un enfant de 3 ans au 31 décembre, sans revenu, gardé cinq jours par semaine toute l'année dans un programme agréé inscrit au système pancanadien d'apprentissage et de garde des jeunes enfants, au tarif plafonné de 22 $ par jour ; aucune autre déduction ni aucun autre crédit.

## Formulaires et données

Les formulaires de 2026 ne sont pas encore publiés : chaque ligne suit le formulaire de 2025, le plus récent, avec les valeurs de 2026 de `data/`, comme les cas sans enfant. Les numéros de ligne à cinq chiffres sont ceux de la T1 ; une ligne sans ce numéro est celle de la numérotation interne du formulaire.

| Formulaire | Source (`data/sources.json`) | Capture |
|---|---|---|
| Déclaration de revenus et de prestations T1 2025 (5006-R), pour les résidents de l’Ontario | `cra-t1-ontario-2025` | `2026-11-24-cra-t1-ontario-2025` |
| Annexe 8, Cotisations et paiement en trop au Régime de pensions du Canada, T1-2025 (5000-S8) | `cra-t1-annexe-8-2025` | `2026-11-24-cra-t1-annexe-8-2025` |
| Feuille de travail fédérale 2025 (5000-D1) | `cra-t1-feuille-travail-federale-2025` | `2026-11-24-cra-t1-feuille-travail-federale-2025` |
| Formulaire ON428, Impôt de l’Ontario, 2025 (5006-C) | `cra-on428-2025` | `2026-11-24-cra-on428-2025` |
| Annexe ON428-A, Crédit d’impôt pour les personnes et les familles à faible revenu (CIPFR), 2025 (5006-A) | `cra-on428-a-2025` | `2026-11-24-cra-on428-a-2025` |
| T1-2025 Annexe 6, Allocation canadienne pour les travailleurs (5000-S6) | `cra-t1-annexe-6-2025` | `2026-11-25-cra-t1-annexe-6-2025` |
| Crédit d’impôt de l’Ontario pour les coûts d’énergie et les impôts fonciers (CIOCEIF) pour 2026 : Feuille de calcul pour personnes seules ayant la garde exclusive d’au moins un enfant | `cra-cioceif-feuille-monoparentale-2026` | `2026-11-25-cra-cioceif-feuille-monoparentale-2026` |
| Annexe 5, Montants pour époux ou conjoint de fait et les personnes à charge, T1-2025 (5000-S5) | `cra-t1-annexe-5-2025` | `2026-11-25-cra-t1-annexe-5-2025` |
| T778, Déduction pour frais de garde d'enfants pour 2025 | `cra-t778-2025` | `2026-11-25-cra-t778-2025` |
| Annexe ON479-A, Crédit d'impôt de l'Ontario pour l'accès aux services de garde d'enfants et l'allègement des dépenses (ASGE), 2025 (5006-TCA) | `cra-on479-a-2025` | `2026-11-25-cra-on479-a-2025` |

Les données : `data/2026/federal/benefits.json` (préfixe `federal-benefits`), `data/2026/federal/childcare.json` (préfixe `federal-childcare`), `data/2026/federal/income-tax.json` (préfixe `federal`), `data/2026/federal/payroll.json` (préfixe `payroll`), `data/2026/ontario/benefits.json` (préfixe `ontario-benefits`), `data/2026/ontario/childcare.json` (préfixe `ontario-childcare`), `data/2026/ontario/income-tax.json` (préfixe `ontario`). La colonne « Données » de chaque tableau donne le chemin JSON des valeurs que la ligne utilise, dans le fichier que son préfixe nomme.

## Règles d'arrondi

Celles des cas sans enfant (la feuille de [`ottawa-single-55000`](ottawa-single-55000.md), section « Règle d'arrondi ») : des montants en dollars et en cents, un produit de plus de deux décimales arrondi au cent, la moitié vers le haut, et l'impôt sur le revenu imposable par colonne. Les frais de garde d'une place sont son tarif journalier multiplié par ses jours de l'année, au cent.

## Hypothèses et points d'interprétation

- **Les hypothèses du cas sans enfant.** Le parent se calcule comme la personne seule de son côté et de son lieu de travail, dont il reprend les hypothèses et les points d'interprétation (la feuille de [`ottawa-single-55000`](ottawa-single-55000.md), le même revenu), sauf ce que son enfant change ci-dessous.
- **Les enfants.** Un enfant de 3 ans au 31 décembre 2026, sans revenu, qui vit toute l'année avec le parent, sans déficience ni garde partagée, le parent en ayant la garde exclusive. L'âge du 31 décembre décide des plafonds de la garde (moins de 7 ans à la fin de l'année pour la T778) et des montants des prestations ; aucun enfant ne change de tranche d'âge des prestations de juillet 2026 à juin 2027.
- **La place à 22 $ par jour.** Un programme agréé du système pancanadien facture au plus 22 $ par jour pour un enfant jusqu'au dernier jour du mois de ses six ans (`ontario-childcare $.cwelccBaseFee.dailyMaximum`, Règlement de l'Ontario 137/15, art. 77.2 (2), tâche 2.9). Le nombre de jours facturés n'est fixé par aucun texte : hypothèse de la tâche 2.13, cinq jours par semaine toute l'année, sans semaine de fermeture, les 261 jours de semaine de 2026.
- **Déduction pour frais de garde** (T778, ligne 21400, capture `2026-11-25-cra-t778-2025`) : « la personne ayant le revenu net le moins élevé (y compris un revenu nul) doit remplir ce formulaire » (T778, page 1) : le parent. Elle est la moins élevée des frais payés (ligne 5), de 8 000 $ par enfant de moins de 7 ans à la fin de l'année (ligne 4, `federal-childcare $.childcareExpenseDeduction.annualLimitUnder7`) et des deux tiers de son revenu gagné (ligne 6, `$.childcareExpenseDeduction.earnedIncomeLimit`) : 5 742,00 $. Elle vaut pour une place subventionnée aussi (tâche 2.9) et baisse le revenu net, donc l'impôt fédéral, la contribution-santé de l'Ontario (sur le revenu imposable), le CIPFR (sur le revenu net rajusté) et les prestations.
- **Montant pour une personne à charge admissible** (ligne 30400 de la T1, annexe 5, lignes 1 à 5, capture `2026-11-25-cra-t1-annexe-5-2025`) : un parent sans conjoint peut demander un enfant qui vit avec lui ; le montant est le montant personnel de base de la ligne 30000 moins le revenu net de l'enfant (0 $) : 16 452,00 $ (tâche 2.9).
- **Montant pour personne à charge admissible de l'Ontario** (ON428, ligne 58160, lignes 14 à 16) : le moins élevé de 11 029 $ et de 12 132 $ moins le revenu net de l'enfant (`ontario $.eligibleDependantAmount`, la base de 12 132 $ d'interprétation 2, tâche 2.9) : 11 029,00 $.
- **Réduction d'impôt de l'Ontario** (ON428, lignes 74 à 80, capture `2026-11-24-cra-on428-2025`) : 554 $ par enfant à charge de moins de 19 ans (ligne 75, « nés en 2007 ou après » sur l'ON428 de 2025, `ontario $.taxReduction.dependantChildAmount`, au lieu des 544 $ imprimés sur l'ON428 de 2025), ajoutés aux 300 $ de base avant le facteur 2 (ligne 78), au plus l'impôt de la ligne 73 ; le parent la demande pour son enfant.
- **Crédit de l'Ontario pour l'accès aux services de garde d'enfants et l'allègement des dépenses** (ASGE, ou CARE ; ON479-A, capture `2026-11-25-cra-on479-a-2025`) : le taux du barème selon le revenu familial rajusté, le revenu net du parent plus la déduction de la ligne 21400 (lignes 1 à 5), multiplié par la déduction (lignes 6 à 8) ; dans chaque tranche, le taux baisse de 2 points par palier entamé au-delà de son plancher (`ontario-childcare $.childcareTaxCredit.rates`). Il entre dans le poste « Garde des enfants » (décision du mainteneur, tâche 2.9), hors des impôts : TaxTips.ca le retranche de son total d'impôts, et ses comparaisons le retranchent aussi.
- **CIPFR et contribution-santé** : les enfants n'y changent rien (tâche 2.9) ; seule la déduction pour frais de garde les baisse.

## Cotisations

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `cpp.contributory-earnings` | Gains soumis aux cotisations de base et aux premières cotisations supplémentaires au RPC | Annexe 8, partie 3, ligne 7 | le moins élevé de 55 000,00 $ et 74 600,00 $, moins 3 500,00 $ = 51 500,00 $ | `payroll $.cpp.maximumPensionableEarnings`, `payroll $.cpp.basicExemption` | 51 500,00 $ |
| `cpp.second-contributory-earnings` | Gains soumis aux deuxièmes cotisations supplémentaires au RPC | Annexe 8, partie 3, ligne 4 | le moins élevé de 55 000,00 $ et 85 000,00 $, moins 74 600,00 $, jamais négatif = 0,00 $ | `payroll $.cpp.additionalMaximumPensionableEarnings`, `payroll $.cpp.maximumPensionableEarnings` | 0,00 $ |
| `cpp.base` | Cotisation de base au RPC | Annexe 8, partie 3, ligne 11 | 51 500,00 $ × 0,0495 = 2 549,25 $ | `payroll $.cpp.baseRate` | 2 549,25 $ |
| `cpp.first-enhancement` | Première cotisation supplémentaire au RPC | Annexe 8, partie 3, ligne 12 | 51 500,00 $ × 0,01 = 515,00 $ | `payroll $.cpp.firstEnhancementRate` | 515,00 $ |
| `cpp.second-enhancement` | Deuxième cotisation supplémentaire au RPC | Annexe 8, partie 3, ligne 22 | 0,00 $ × 0,04 = 0,00 $ | `payroll $.cpp.secondEnhancementRate` | 0,00 $ |
| `ei.insurable-earnings` | Rémunération assurable | T1, 31200 (case 24 du T4) | le moins élevé de 55 000,00 $ et 68 900,00 $ = 55 000,00 $ | `payroll $.ei.maximumInsurableEarnings` | 55 000,00 $ |
| `ei.premium` | Cotisation de l'employé à l'assurance-emploi | T1, 31200 (case 18 du T4) | 55 000,00 $ × 0,0163 = 896,50 $ | `payroll $.ei.employeeRate` | 896,50 $ |

## Impôt fédéral

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `federal.employment-income` | Revenus d'emploi | T1, 10100 | revenu d'emploi brut, case 14 du T4 : 55 000,00 $ | aucune : lignes précédentes | 55 000,00 $ |
| `federal.childcare-expense-deduction` | Déduction pour frais de garde d'enfants (familles), demandée par l'adulte au revenu net le plus bas | T778, partie B, lignes 4 à 9 (puis T1, 21400) | le moins élevé de la ligne 4 (1 enfant de moins de 7 ans × 8 000,00 $ = 8 000,00 $), des frais payés de la ligne 5 (`childcare.fees`, 5 742,00 $) et des deux tiers du revenu gagné de la ligne 6 (55 000,00 $ × 2/3 = 36 666,67 $) ; ligne 8 nulle = 5 742,00 $ | `federal-childcare $.childcareExpenseDeduction.annualLimitUnder7`, `federal-childcare $.childcareExpenseDeduction.earnedIncomeLimit.numerator`, `federal-childcare $.childcareExpenseDeduction.earnedIncomeLimit.denominator` | 5 742,00 $ |
| `federal.cpp-enhanced-deduction` | Déduction pour les cotisations bonifiées au RPC | T1, 22215 | `cpp.first-enhancement` 515,00 $ + `cpp.second-enhancement` 0,00 $ = 515,00 $ | `payroll $.cpp.taxTreatment.deductionRate`, `payroll $.cpp.taxTreatment.secondEnhancementDeductedShare` | 515,00 $ |
| `federal.net-income` | Revenu net | T1, 23600 | 55 000,00 $ − 5 742,00 $ − 515,00 $ = 48 743,00 $ (aucune autre déduction) | aucune : lignes précédentes | 48 743,00 $ |
| `federal.taxable-income` | Revenu imposable | T1, 26000 | ligne 23600, aucune déduction de l'étape 4 : 48 743,00 $ | aucune : lignes précédentes | 48 743,00 $ |
| `federal.tax-on-taxable-income` | Impôt fédéral sur le revenu imposable | T1, étape 5, partie A, ligne 76 (puis 40400) | 48 743,00 $ × 0,14 = 6 824,02 $ | `federal $.brackets[0].rate`, `federal $.brackets[0].upTo` | 6 824,02 $ |
| `federal.basic-personal-amount` | Montant personnel de base | T1, 30000 | ligne 23600 (48 743,00 $) de 181 440,00 $ ou moins : maximum 16 452,00 $ | `federal $.basicPersonalAmount.maximum`, `federal $.basicPersonalAmount.minimum`, `federal $.basicPersonalAmount.reductionStartsAbove`, `federal $.basicPersonalAmount.reductionEndsAt` | 16 452,00 $ |
| `federal.eligible-dependant-amount` | Montant pour une personne à charge admissible (familles : le parent seul, pour son premier enfant) | Annexe 5, ligne 30400, lignes 1 à 5 (puis T1, 30400) | annexe 5, ligne 30400, lignes 1 à 5 : montant personnel de base de la ligne 30000 (16 452,00 $) − revenu net de l'enfant à charge (0,00 $) = 16 452,00 $ | `federal $.eligibleDependantAmount.maximum`, `federal $.eligibleDependantAmount.minimum`, `federal $.basicPersonalAmount.reductionStartsAbove`, `federal $.basicPersonalAmount.reductionEndsAt` | 16 452,00 $ |
| `federal.cpp-base-amount` | Cotisations de base au RPC pour les revenus d'emploi | T1, 30800 | cotisation de base requise : `cpp.base` = 2 549,25 $ | `payroll $.cpp.taxTreatment.creditRate` | 2 549,25 $ |
| `federal.ei-premium-amount` | Cotisations à l'assurance-emploi | T1, 31200 | case 18 du T4 : `ei.premium` = 896,50 $ | aucune : lignes précédentes | 896,50 $ |
| `federal.canada-employment-amount` | Montant canadien pour emploi | T1, 31260 | le moins élevé de 1 501,00 $ et de la ligne 10100 (55 000,00 $) = 1 501,00 $ | `federal $.canadaEmploymentAmount` | 1 501,00 $ |
| `federal.credit-amounts` | Total des montants des crédits non remboursables | T1, 33500 | 16 452,00 $ + 16 452,00 $ + 2 549,25 $ + 896,50 $ + 1 501,00 $ = 37 850,75 $ | aucune : lignes précédentes | 37 850,75 $ |
| `federal.non-refundable-credits` | Crédits d'impôt non remboursables fédéraux | T1, 33800 (puis 35000) | 37 850,75 $ × 0,14 = 5299,105, arrondi à 5 299,11 $ | `federal $.nonRefundableCreditRate` | 5 299,11 $ |
| `federal.basic-tax` | Impôt fédéral de base | T1, 42900 | 6 824,02 $ − 5 299,11 $, jamais négatif = 1 524,91 $ | aucune : lignes précédentes | 1 524,91 $ |
| `federal.net-tax` | Impôt fédéral net | T1, 42000 | aucun crédit des lignes 40500 à 41800 : 1 524,91 $ | aucune : lignes précédentes | 1 524,91 $ |

## Impôt de l'Ontario

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `ontario.tax-on-taxable-income` | Impôt de l'Ontario sur le revenu imposable | ON428, partie A, ligne 8 (puis 51) | 48 743,00 $ × 0,0505 = 2 461,52 $ | `ontario $.brackets[0].rate`, `ontario $.brackets[0].upTo` | 2 461,52 $ |
| `ontario.basic-personal-amount` | Montant personnel de base de l'Ontario | ON428, 58040 (ligne 9) | montant de 2026 : 12 989,00 $ | `ontario $.basicPersonalAmount` | 12 989,00 $ |
| `ontario.eligible-dependant-amount` | Montant pour personne à charge admissible de l'Ontario (familles : le parent seul) | ON428, 58160 (lignes 14 à 16) | lignes 14 à 16 : 12 132,00 $ − revenu net de l'enfant à charge (0,00 $), jamais négatif, au plus 11 029,00 $ = 11 029,00 $ | `ontario $.eligibleDependantAmount.baseAmount`, `ontario $.eligibleDependantAmount.maximum` | 11 029,00 $ |
| `ontario.cpp-base-amount` | Cotisations de base au RPC | ON428, 58240 (ligne 19) | ligne 30800 de la T1 : 2 549,25 $ | `payroll $.cpp.taxTreatment.creditRate` | 2 549,25 $ |
| `ontario.ei-premium-amount` | Cotisations à l'assurance-emploi | ON428, 58300 (ligne 21) | ligne 31200 de la T1 : 896,50 $ | aucune : lignes précédentes | 896,50 $ |
| `ontario.credit-amounts` | Total des montants des crédits non remboursables de l'Ontario | ON428, 58800 (ligne 44) | 12 989,00 $ + 11 029,00 $ + 2 549,25 $ + 896,50 $ = 27 463,75 $ | aucune : lignes précédentes | 27 463,75 $ |
| `ontario.non-refundable-credits` | Crédits d'impôt non remboursables de l'Ontario | ON428, 58840 (ligne 46), puis 61500 (ligne 50) | 27 463,75 $ × 0,0505 = 1386,919375, arrondi à 1 386,92 $ | `ontario $.nonRefundableCreditRate` | 1 386,92 $ |
| `ontario.basic-tax` | Impôt de l'Ontario après les crédits non remboursables | ON428, partie C, ligne 53 (puis 61, 62 et 65) | 2 461,52 $ − 1 386,92 $, jamais négatif = 1 074,60 $ | aucune : lignes précédentes | 1 074,60 $ |
| `ontario.surtax` | Surtaxe de l'Ontario | ON428, partie C, lignes 66 à 68 | ligne 65 (1 074,60 $) de 5 818,00 $ ou moins : 0,00 $ | `ontario $.surtax[0].threshold`, `ontario $.surtax[0].rate`, `ontario $.surtax[1].threshold`, `ontario $.surtax[1].rate` | 0,00 $ |
| `ontario.tax-before-reduction` | Impôt de l'Ontario avant la réduction | ON428, partie C, ligne 69 (puis 71 et 73) | 1 074,60 $ + 0,00 $ = 1 074,60 $ | aucune : lignes précédentes | 1 074,60 $ |
| `ontario.tax-reduction` | Réduction de l'impôt de l'Ontario | ON428, partie C, lignes 74 à 80 | lignes 74 à 77 : 300,00 $ + 1 enfant à charge × 554,00 $ = 854,00 $ ; ligne 78 : × 2 = 1 708,00 $ ; ligne 80 : 1 708,00 $ − la ligne 73 (1 074,60 $), jamais négatif = 633,40 $ | `ontario $.taxReduction.basicAmount`, `ontario $.taxReduction.multiplier`, `ontario $.taxReduction.dependantChildAmount` | 633,40 $ |
| `ontario.tax-after-reduction` | Impôt de l'Ontario après la réduction | ON428, partie C, ligne 81 (puis 83 et 84) | 1 074,60 $ − 633,40 $ = 441,20 $ | aucune : lignes précédentes | 441,20 $ |
| `ontario.lift.maximum` | Crédit maximal admissible (CIPFR) | ON428-A, ligne 5 (puis 14) | lignes 1 à 5 : 55 000,00 $ × 0,0505 = 2 777,50 $, maximum 875,00 $ : 875,00 $ | `ontario $.lowIncomeTaxCredit.maximum`, `ontario $.lowIncomeTaxCredit.employmentIncomeRate` | 875,00 $ |
| `ontario.lift.adjusted-net-income` | Revenu net rajusté (CIPFR) | ON428-A, ligne 13 (puis 15) | ligne 23600 (48 743,00 $), lignes 7, 8, 10 et 11 nulles : 48 743,00 $ | aucune : lignes précédentes | 48 743,00 $ |
| `ontario.lift.reduction` | Réduction du crédit selon le revenu (CIPFR) | ON428-A, partie A, ligne 19 | lignes 15 à 19 : (48 743,00 $ − 32 500,00 $, nul si négatif) × 0,05 = 812,15 $ | `ontario $.lowIncomeTaxCredit.individualThreshold`, `ontario $.lowIncomeTaxCredit.reductionRate` | 812,15 $ |
| `ontario.lift.credit` | Crédit d'impôt pour les personnes et les familles à faible revenu | ON428-A, partie A, ligne 20 (puis ON428, 62140, ligne 85) | 875,00 $ − 812,15 $, jamais négatif = 62,85 $ | aucune : lignes précédentes | 62,85 $ |
| `ontario.tax-after-lift` | Impôt de l'Ontario après le CIPFR | ON428, partie C, ligne 86 (puis 88) | 441,20 $ − 62,85 $, jamais négatif = 378,35 $ | aucune : lignes précédentes | 378,35 $ |
| `ontario.health-premium` | Contribution-santé de l'Ontario | ON428, partie C, ligne 89 et sa grille | palier de plus de 48 000,00 $ : le moins élevé de 600,00 $ et de 450,00 $ + (48 743,00 $ − 48 000,00 $) × 0,25 = 635,75 $ : 600,00 $ | `ontario $.healthPremium[2].threshold`, `ontario $.healthPremium[2].base`, `ontario $.healthPremium[2].rate`, `ontario $.healthPremium[2].maximum` | 600,00 $ |
| `ontario.tax` | Impôt de l'Ontario | ON428, partie C, ligne 90 (puis T1, 42800) | 378,35 $ + 600,00 $ = 978,35 $ | aucune : lignes précédentes | 978,35 $ |

## Total

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `total.contributions` | Cotisations retenues (RPC et AE) | aucun : somme propre au simulateur | `cpp.base` 2 549,25 $ + `cpp.first-enhancement` 515,00 $ + `cpp.second-enhancement` 0,00 $ + `ei.premium` 896,50 $ = 3 960,75 $ | aucune : lignes précédentes | 3 960,75 $ |
| `total.income-tax` | Impôt fédéral net et impôt de l'Ontario | T1, 43500 | `federal.net-tax` 1 524,91 $ + `ontario.tax` 978,35 $ = 2 503,26 $ | aucune : lignes précédentes | 2 503,26 $ |
| `total.taxes-and-contributions` | Impôts et cotisations | aucun : somme propre au simulateur | 3 960,75 $ + 2 503,26 $ = 6 464,01 $ | aucune : lignes précédentes | 6 464,01 $ |

## Impôts et cotisations

Total « impôts et cotisations » : **6 464,01 $**, soit les impôts sur le revenu (2 503,26 $) et les cotisations (3 960,75 $). Le crédit remboursable de la province pour frais de garde n'y est pas : il réduit le coût de la garde, ci-dessous.

## Garde des enfants

Ce que la garde coûte au foyer dans l'année : les frais payés, moins le crédit remboursable de l'Ontario qui les réduit ; `childcare.total` (2 698,74 $) se retranche de ce qu'il reste au foyer. La déduction fédérale pour frais de garde est une ligne de l'adulte qui la demande (`federal.childcare-expense-deduction`), dans son impôt fédéral ci-dessus : elle baisse son revenu net, donc ses impôts.

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `childcare.fees` | Frais de garde d'enfants payés dans l'année (familles) | T778, partie A, ligne 67950 (puis partie B, ligne 5) | 22,00 $ × 261 jours = 5 742,00 $ | `ontario-childcare $.cwelccBaseFee.dailyMaximum` | 5 742,00 $ |
| `childcare.ontario-credit.family-income` | Revenu familial rajusté du crédit de l'Ontario pour l'accès aux services de garde d'enfants (CARE) | ON479-A, lignes 1 à 5 | 48 743,00 $ + la déduction de la ligne 21400 (5 742,00 $) = 54 485,00 $ | aucune : lignes précédentes | 54 485,00 $ |
| `childcare.ontario-credit.credit` | Crédit d'impôt de l'Ontario pour l'accès aux services de garde d'enfants et l'allègement des dépenses (CARE) | ON479-A, lignes 6 à 8 (puis ON479, 63050) | taux du barème selon 54 485,00 $ : tranche de plus de 40 000,00 $ à 60 000,00 $ : 59 % moins 2 points par palier de 5 000,00 $, une partie de palier comptant pour un palier, ⌈(54 485,00 $ − 40 000,00 $) / 5 000,00 $⌉ = 3 paliers : 53 % ; ligne 21400 5 742,00 $ × 53 % = 3 043,26 $ | `ontario-childcare $.childcareTaxCredit.rates[2].rate`, `ontario-childcare $.childcareTaxCredit.rates[2].upTo`, `ontario-childcare $.childcareTaxCredit.rates[2].reductionPerStep`, `ontario-childcare $.childcareTaxCredit.rates[2].stepSize`, `ontario-childcare $.childcareTaxCredit.rates[1].upTo` | 3 043,26 $ |
| `childcare.total` | Coût net de la garde : les frais moins le crédit remboursable de la province | aucun : somme propre au simulateur | 5 742,00 $ − 3 043,26 $ = 2 698,74 $ | aucune : lignes précédentes | 2 698,74 $ |

## Allocations et crédits remboursables

Les allocations et les crédits remboursables que le foyer reçoit pour la période de juillet 2026 à juin 2027, calculés sur le revenu de l'année de base pris égal à celui du cas (D6), sauf la prime au travail, celle de l'année 2026. Chaque ligne `benefits.*` est positive ou nulle, et `benefits.total` s'ajoute à ce qu'il reste : revenu d'emploi, moins `total.taxes-and-contributions` et `childcare.total`, plus `benefits.total`.

- **Allocation canadienne pour enfants** (ACE, `federal-benefits $.canadaChildBenefit`) : le montant maximal de chaque enfant selon son âge (moins de 6 ans ou de 6 à 17 ans), moins la réduction selon le revenu familial net rajusté et le nombre d'enfants, à deux taux au-delà de ses deux seuils ; calcul de l'ARC, sans formulaire du contribuable.
- **ACEBE d'un parent seul** : le premier enfant compte au montant d'un adulte (445 $ au lieu de 234 $), et le supplément pour personne seule (234 $) s'ajoute en entier, sans mise en œuvre selon le revenu, comme le calcule l'ARC pour un parent seul.
- **ACT d'une famille** : un parent seul est une famille (annexe 6, colonne 2) : le maximum et le seuil des familles.
- **Prestation ontarienne pour enfants** (POE, `ontario-benefits $.ontarioChildBenefit`) : un montant par enfant de moins de 18 ans, moins 8 % du revenu familial net rajusté au-delà du seuil, quel que soit le nombre d'enfants ; calcul de l'ARC pour l'Ontario.
- **Prestation Trillium de l'Ontario** : le crédit de taxe de vente compte chaque personne du foyer, adultes et enfants ; le CIOCEIF suit la feuille des personnes seules ayant la garde exclusive d'au moins un enfant (source `cra-cioceif-feuille-monoparentale-2026`), avec les montants et le seuil des familles.

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `benefits.adjusted-family-net-income` | Revenu familial net rajusté des prestations de l'ARC | aucun : revenu net de la T1 | ligne 23600 : 48 743,00 $ | aucune : lignes précédentes | 48 743,00 $ |
| `benefits.canada-child.base-amount` | Montant maximal de l'Allocation canadienne pour enfants (ACE), selon l'âge des enfants (familles) | aucun : calcul de l'ARC | 1 enfant de moins de 6 ans × 8 157,00 $ = 8 157,00 $ | `federal-benefits $.canadaChildBenefit.maximumPerChildUnder6` | 8 157,00 $ |
| `benefits.canada-child.reduction` | Réduction de l'ACE selon le revenu familial net rajusté et le nombre d'enfants | aucun : calcul de l'ARC | 1 enfant : (48 743,00 $ − 38 237,00 $, nul si négatif) × 0,07 = 735,42 $ | `federal-benefits $.canadaChildBenefit.firstReductionThreshold`, `federal-benefits $.canadaChildBenefit.secondReductionThreshold`, `federal-benefits $.canadaChildBenefit.reductions[0].firstRate` | 735,42 $ |
| `benefits.canada-child.benefit` | Allocation canadienne pour enfants | aucun : calcul de l'ARC | 8 157,00 $ − 735,42 $, jamais négatif = 7 421,58 $ | aucune : lignes précédentes | 7 421,58 $ |
| `benefits.groceries.base-amount` | Montants de base de l'ACEBE | aucun : calcul de l'ARC | 445,00 $ pour l'adulte | `federal-benefits $.groceriesAndEssentialsBenefit.adultAmount` | 445,00 $ |
| `benefits.groceries.child-amount` | Montants pour enfants de l'ACEBE (familles ; le premier enfant d'un parent seul au montant d'un conjoint) | aucun : calcul de l'ARC | parent seul : 445,00 $ pour le premier enfant, au lieu du montant pour enfant = 445,00 $ | `federal-benefits $.groceriesAndEssentialsBenefit.singleParentFirstChildAmount` | 445,00 $ |
| `benefits.groceries.single-supplement` | Supplément pour personne seule de l'ACEBE | aucun : calcul de l'ARC | parent seul : le supplément entier, sans mise en œuvre selon le revenu = 234,00 $ | `federal-benefits $.groceriesAndEssentialsBenefit.singleSupplement.maximum` | 234,00 $ |
| `benefits.groceries.reduction` | Réduction de l'ACEBE selon le revenu familial net rajusté | aucun : calcul de l'ARC | (48 743,00 $ − 46 432,00 $, nul si négatif) × 0,05 = 115,55 $ | `federal-benefits $.groceriesAndEssentialsBenefit.reductionThreshold`, `federal-benefits $.groceriesAndEssentialsBenefit.reductionRate` | 115,55 $ |
| `benefits.groceries.benefit` | Allocation canadienne pour l'épicerie et les besoins essentiels (ACEBE) | aucun : calcul de l'ARC | 445,00 $ + 445,00 $ + 234,00 $ − 115,55 $, jamais négatif = 1 008,45 $ | aucune : lignes précédentes | 1 008,45 $ |
| `benefits.workers.working-income` | Revenu de travail familial de l'ACT | Annexe 6, étape 1, partie A, ligne 6 (puis ligne 16) | revenu d'emploi : 55 000,00 $ | aucune : lignes précédentes | 55 000,00 $ |
| `benefits.workers.adjusted-net-income` | Revenu familial net rajusté de l'ACT | Annexe 6, étape 1, partie B, ligne 15 (puis ligne 23) | ligne 23600 : 48 743,00 $ | aucune : lignes précédentes | 48 743,00 $ |
| `benefits.workers.phase-in` | ACT de base avant la réduction | Annexe 6, étape 2, lignes 16 à 22 | le moins élevé de (55 000,00 $ − 3 000,00 $) × 0,27 = 14 040,00 $ et du maximum d'une famille 2 869,00 $ = 2 869,00 $ | `federal-benefits $.canadaWorkersBenefit.workingIncomeThreshold`, `federal-benefits $.canadaWorkersBenefit.phaseInRate`, `federal-benefits $.canadaWorkersBenefit.family.maximum` | 2 869,00 $ |
| `benefits.workers.reduction` | Réduction de l'ACT selon le revenu familial net rajusté | Annexe 6, étape 2, lignes 23 à 27 | (48 743,00 $ − 31 251,00 $, nul si négatif) × 0,15 = 2 623,80 $ | `federal-benefits $.canadaWorkersBenefit.family.reductionThreshold`, `federal-benefits $.canadaWorkersBenefit.reductionRate` | 2 623,80 $ |
| `benefits.workers.benefit` | Allocation canadienne pour les travailleurs (ACT de base) | Annexe 6, étape 2, ligne 28 (puis T1, ligne 45300) | 2 869,00 $ − 2 623,80 $, jamais négatif = 245,20 $ | aucune : lignes précédentes | 245,20 $ |
| `benefits.ontario-child.base-amount` | Montant maximal de la Prestation ontarienne pour enfants (POE) (familles) | aucun : calcul de l'ARC pour l'Ontario | 1 enfant de moins de 18 ans × 1 760,00 $ = 1 760,00 $ | `ontario-benefits $.ontarioChildBenefit.maximumPerChild` | 1 760,00 $ |
| `benefits.ontario-child.reduction` | Réduction de la POE selon le revenu familial net rajusté | aucun : calcul de l'ARC pour l'Ontario | (48 743,00 $ − 26 865,00 $, nul si négatif) × 0,08, quel que soit le nombre d'enfants = 1 750,24 $ | `ontario-benefits $.ontarioChildBenefit.reductionThreshold`, `ontario-benefits $.ontarioChildBenefit.reductionRate` | 1 750,24 $ |
| `benefits.ontario-child.benefit` | Prestation ontarienne pour enfants | aucun : calcul de l'ARC pour l'Ontario | 1 760,00 $ − 1 750,24 $, jamais négatif = 9,76 $ | aucune : lignes précédentes | 9,76 $ |
| `benefits.ontario-sales-tax.base-amount` | Crédit de taxe de vente de l'Ontario avant la réduction | aucun : calcul de l'ARC pour l'Ontario | 2 personnes × 378,00 $ = 756,00 $ | `ontario-benefits $.salesTaxCredit.amountPerPerson` | 756,00 $ |
| `benefits.ontario-sales-tax.reduction` | Réduction du CTVO selon le revenu | aucun : calcul de l'ARC pour l'Ontario | (48 743,00 $ − 36 309,00 $, nul si négatif) × 0,04 = 497,36 $ | `ontario-benefits $.salesTaxCredit.familyReductionThreshold`, `ontario-benefits $.salesTaxCredit.reductionRate` | 497,36 $ |
| `benefits.ontario-sales-tax.credit` | Crédit de taxe de vente de l'Ontario (CTVO) | aucun : calcul de l'ARC pour l'Ontario | 756,00 $ − 497,36 $, jamais négatif = 258,64 $ | aucune : lignes précédentes | 258,64 $ |
| `benefits.ontario-energy-property.occupancy-cost` | Coût d'habitation du CIOCEIF | Feuille du CIOCEIF, étape 1 | loyer 18 000,00 $ × 0,2 = 3 600,00 $ | `ontario-benefits $.energyAndPropertyTaxCredit.rentOccupancyCostRate` | 3 600,00 $ |
| `benefits.ontario-energy-property.energy-component` | Composante coûts d'énergie du CIOCEIF | Feuille du CIOCEIF, étape 2 | le moins élevé de 290,00 $ et du coût d'habitation 3 600,00 $ = 290,00 $ | `ontario-benefits $.energyAndPropertyTaxCredit.energyComponentMaximum` | 290,00 $ |
| `benefits.ontario-energy-property.property-tax-component` | Composante impôts fonciers du CIOCEIF | Feuille du CIOCEIF, étape 3 | 73,00 $ + le moins élevé de 3 600,00 $ × 0,1 = 360,00 $ et de 944,00 $, au plus le coût d'habitation = 433,00 $ | `ontario-benefits $.energyAndPropertyTaxCredit.propertyTaxComponent.occupancyCostRate`, `ontario-benefits $.energyAndPropertyTaxCredit.propertyTaxComponent.occupancyCostRateMaximum`, `ontario-benefits $.energyAndPropertyTaxCredit.propertyTaxComponent.baseAmount` | 433,00 $ |
| `benefits.ontario-energy-property.reduction` | Réduction du CIOCEIF selon le revenu | Feuille du CIOCEIF, étape 4, lignes B et C | (48 743,00 $ − 36 309,00 $, nul si négatif) × 0,02 = 248,68 $ | `ontario-benefits $.energyAndPropertyTaxCredit.familyReductionThreshold`, `ontario-benefits $.energyAndPropertyTaxCredit.reductionRate` | 248,68 $ |
| `benefits.ontario-energy-property.credit` | Crédit d'impôt de l'Ontario pour les coûts d'énergie et les impôts fonciers (CIOCEIF) | Feuille du CIOCEIF, étape 4, ligne D | 290,00 $ + 433,00 $ − 248,68 $, jamais négatif = 474,32 $ | aucune : lignes précédentes | 474,32 $ |
| `benefits.total` | Allocations et crédits remboursables reçus | aucun : somme propre au simulateur | 7 421,58 $ + 1 008,45 $ + 245,20 $ + 9,76 $ + 258,64 $ + 474,32 $ = 9 417,95 $ | aucune : lignes précédentes | 9 417,95 $ |

## Relevés d'oracle

Chaque relevé compare les montants d'un oracle aux lignes du cas (`data/reference-cases/README.md`, « Relevés d'oracle ») : le montant de l'oracle sans son signe, le montant attendu (les lignes du cas qu'il couvre, la somme de celles qu'il ajoute moins celles qu'il retranche) et l'écart, oracle moins feuille. Un écart d'au plus un dollar est l'arrondi de l'oracle ou de ses versements ; chaque écart de plus d'un dollar a son explication sous le tableau. Les lignes qui composent un montant comparé (revenus, montants de base, réductions) sont couvertes par la comparaison de ce montant.

### Calculateur de l'impôt de TaxTips.ca

Canadian Income Tax Calculator de TaxTips.ca (`taxtips-calculateur-impot-canada`, autorité C : un calculateur privé reconnu, faute d'oracle officiel complet de l'impôt de l'Ontario), capture `2026-11-25-taxtips-impot-ottawa-single-parent-55000`, prise par le parcours `taxtips-ontario` de `tools/capture` (version 0.8.0) : Ontario, 2026, né en 1986, revenu d'emploi de 55 000,00 $, sans l'Allocation canadienne pour les travailleurs ; onglet « Dependants » : un enfant de 6 ans ou moins, l'enfant de 3 ans demandé comme personne à charge admissible, sans revenu net ; la déduction pour frais de garde de la ligne 21400 du parent, 5 742,00 $, saisie en dollars, que le calculateur ne vérifie pas. Le calculateur arrondit chaque ligne au dollar, calcule le crédit CARE de l'Ontario sur la déduction et le retranche de son total d'impôts.

| Montant de l'oracle | Lignes du cas | Oracle | Feuille | Écart |
|---|---|---|---|---|
| Deduction for enhanced CPP contributions on employment income, 22215 | `federal.cpp-enhanced-deduction` | 515,00 $ | 515,00 $ | 0,00 $ |
| Federal tax before non-refundable tax credits (A), Line 40400 | `federal.tax-on-taxable-income` | 6 824,00 $ | 6 824,02 $ | −0,02 $ |
| Basic personal amount, federal, Line 30000 | `federal.basic-personal-amount` | 16 452,00 $ | 16 452,00 $ | 0,00 $ |
| CPP on employment earnings (excluding enhanced CPP), federal, Line 30800 | `federal.cpp-base-amount` | 2 549,00 $ | 2 549,25 $ | −0,25 $ |
| Employment insurance, federal, Lines 31200 | `federal.ei-premium-amount` | 897,00 $ | 896,50 $ | +0,50 $ |
| Canada employment credit amount, Line 31260 | `federal.canada-employment-amount` | 1 501,00 $ | 1 501,00 $ | 0,00 $ |
| Subtotal for non-refundable tax credits (B), federal, Line 33500 | `federal.credit-amounts` | 37 851,00 $ | 37 850,75 $ | +0,25 $ |
| Line 33800 Non-refundable tax credits, federal | `federal.non-refundable-credits` | 5 299,00 $ | 5 299,11 $ | −0,11 $ |
| Subtotal basic federal tax (zero if negative), Line 42900 | `federal.basic-tax` | 1 525,00 $ | 1 524,91 $ | +0,09 $ |
| Fed Line 42000 Net federal tax | `federal.net-tax` | 1 525,00 $ | 1 524,91 $ | +0,09 $ |
| ON tax before non-refundable tax credits (A), Line 40400 | `ontario.tax-on-taxable-income` | 2 462,00 $ | 2 461,52 $ | +0,48 $ |
| Basic personal amount, ON, Line 30000 | `ontario.basic-personal-amount` | 12 989,00 $ | 12 989,00 $ | 0,00 $ |
| CPP on employment earnings (excluding enhanced CPP), ON, Line 30800 | `ontario.cpp-base-amount` | 2 549,00 $ | 2 549,25 $ | −0,25 $ |
| Employment insurance, ON, Lines 31200 | `ontario.ei-premium-amount` | 897,00 $ | 896,50 $ | +0,50 $ |
| Subtotal for non-refundable tax credits (B), ON, Line 33500 | `ontario.credit-amounts` | 27 464,00 $ | 27 463,75 $ | +0,25 $ |
| Line 33800 Non-refundable tax credits, ON | `ontario.non-refundable-credits` | 1 387,00 $ | 1 386,92 $ | +0,08 $ |
| Tax subtotal before dividend tax credits (A) - (C), ON | `ontario.basic-tax` | 1 075,00 $ | 1 074,60 $ | +0,40 $ |
| Ontario provincial surtax | `ontario.surtax` | 0,00 $ | 0,00 $ | 0,00 $ |
| Subtotal basic ON tax (zero if negative), Line 42900 | `ontario.tax-before-reduction` | 1 075,00 $ | 1 074,60 $ | +0,40 $ |
| Tax reduction - non-refundable, can’t exceed tax prior to reduction | `ontario.tax-reduction` | 633,00 $ | 633,40 $ | −0,40 $ |
| ON low income individuals and families tax (LIFT) credit - non-refundable | `ontario.lift.credit` | 63,00 $ | 62,85 $ | +0,15 $ |
| Ontario health premium | `ontario.health-premium` | 600,00 $ | 600,00 $ | 0,00 $ |
| Provincial or territorial tax (zero if negative), Line 42800 | `ontario.tax` | 978,00 $ | 978,35 $ | −0,35 $ |
| Total federal and ON income taxes (1) | `childcare.ontario-credit.credit` − `total.income-tax` | 540,00 $ | 540,00 $ | 0,00 $ |
| CPP & enhanced CPP paid on employment income | `cpp.base` + `cpp.first-enhancement` + `cpp.second-enhancement` | 3 064,00 $ | 3 064,25 $ | −0,25 $ |
| EI paid on employment income | `ei.premium` | 897,00 $ | 896,50 $ | +0,50 $ |
| Total taxes, clawbacks, CPP/EI premiums (2) | `total.taxes-and-contributions` − `childcare.ontario-credit.credit` | 3 421,00 $ | 3 420,75 $ | +0,25 $ |
| Child care costs, Line 21400 | `federal.childcare-expense-deduction` | 5 742,00 $ | 5 742,00 $ | 0,00 $ |
| ON refundable CARE childcare credit | `childcare.ontario-credit.credit` | 3 043,00 $ | 3 043,26 $ | −0,26 $ |
| Spouse/equivalent amount (eligible dependant), federal, Line 30400 | `federal.eligible-dependant-amount` | 16 452,00 $ | 16 452,00 $ | 0,00 $ |
| Spouse/equivalent amount (eligible dependant), ON, Line 30400 | `ontario.eligible-dependant-amount` | 11 029,00 $ | 11 029,00 $ | 0,00 $ |

(1) Le calculateur retranche de ce total le crédit remboursable de l'Ontario pour l'accès aux services de garde d'enfants (CARE) qu'il calcule (ligne 63050 de l'ON479, 3 043,26 $), plus grand que les impôts (2 503,26 $) : il affiche un remboursement de 540,00 $, entre parenthèses, comparé sans son signe au crédit moins les impôts du cas, qui garde le crédit dans `childcare.ontario-credit.credit`, hors des impôts.

(2) Le calculateur retranche de ce total le crédit remboursable de l'Ontario pour l'accès aux services de garde d'enfants (CARE) qu'il calcule (ligne 63050 de l'ON479, 3 043,26 $), que le cas garde dans `childcare.ontario-credit.credit` avec le coût de la garde, hors des impôts : la comparaison le retranche aussi.

### Calculateur de prestations pour enfants et familles de l'ARC

Calculateur de prestations pour enfants et familles de l'ARC (`cra-calculateur-prestations-enfants-familles`, autorité A, version du 2026-10-17 affichée sur ses pages), capture `2026-11-25-cra-cfbc-ottawa-single-parent-55000`, prise par le parcours `cra-cfbc` de `tools/capture` (version 0.8.0) : année de base 2025 (versements de juillet 2026 à juin 2027), résident du Canada en Ontario, célibataire, né le 1er janvier 1986, sans supplément pour personnes handicapées, un enfant né le 1er janvier 2023 (l'âge du 31 décembre 2026), sans handicap ni garde partagée, le revenu net de la ligne `federal.net-income` et le revenu d'emploi comme revenu de travail de chaque adulte, le loyer de 18 000,00 $, sans impôt foncier, hors du Nord de l'Ontario et d'une résidence étudiante. Le parcours écrit la somme des versements de la période à côté de chaque montant affiché ; un montant que le calculateur n'affiche pas vaut zéro.

| Montant de l'oracle | Lignes du cas | Oracle | Feuille | Écart |
|---|---|---|---|---|
| Allocation canadienne pour l’épicerie et les besoins essentiels, montant trimestriel × 4 (1) | `benefits.groceries.benefit` | 1 008,44 $ | 1 008,45 $ | −0,01 $ |
| Allocation canadienne pour enfants, montant mensuel × 12 (2) | `benefits.canada-child.benefit` | 7 421,52 $ | 7 421,58 $ | −0,06 $ |
| Prestation ontarienne pour enfants, montant mensuel × 12 (3) | `benefits.ontario-child.benefit` | 9,72 $ | 9,76 $ | −0,04 $ |
| Crédit de taxe de vente de l’Ontario, montant mensuel × 12 (4) | `benefits.ontario-sales-tax.credit` | 258,60 $ | 258,64 $ | −0,04 $ |
| Crédit d’impôt de l’Ontario pour les coûts d’énergie et l’impôt foncier, montant mensuel × 12 (5) | `benefits.ontario-energy-property.credit` | 474,24 $ | 474,32 $ | −0,08 $ |
| Prestation Trillium de l’Ontario, montant mensuel × 12 (6) | `benefits.ontario-sales-tax.credit` + `benefits.ontario-energy-property.credit` | 732,84 $ | 732,96 $ | −0,12 $ |
| Montant annuel de l’AACT (avance de l’Allocation canadienne pour les travailleurs) (7) | `benefits.workers.benefit` | 48,70 $ | 245,20 $ | −196,50 $ |

(1) L'ARC verse l'ACEBE en quatre versements trimestriels tronqués au cent (1 008,45 $ ÷ 4 = 252,1125 $) : quatre versements font 1 008,44 $.

(2) L'ARC verse l'Allocation canadienne pour enfants en douze versements mensuels tronqués au cent (7 421,58 $ ÷ 12 = 618,4650 $) : douze versements font 7 421,52 $.

(3) L'ARC verse la Prestation ontarienne pour enfants en douze versements mensuels tronqués au cent (9,76 $ ÷ 12 = 0,8133 $) : douze versements font 9,72 $.

(4) L'ARC verse le crédit de taxe de vente de l’Ontario en douze versements mensuels tronqués au cent (258,64 $ ÷ 12 = 21,5533 $) : douze versements font 258,60 $.

(5) L'ARC verse le CIOCEIF en douze versements mensuels tronqués au cent (474,32 $ ÷ 12 = 39,5267 $) : douze versements font 474,24 $.

(6) L'ARC verse chaque mois la Prestation Trillium, la somme du crédit de taxe de vente et du CIOCEIF mensuels, chacun tronqué au cent (21,55 $ + 39,52 $ = 61,07 $) : douze versements font 732,84 $.

(7) Le calculateur donne l'avance de l'ACT (AACT), versée de juillet 2026 à janvier 2027 sur la déclaration de 2025 : la moitié de l'ACT qu'il estime avec les montants de 2025 de l'annexe 6 pour une famille (prestation maximale de 2 813 $ et seuil de 30 639 $, dans la colonne 2025 de la page d'indexation de l'ARC, capture 2026-11-24-cra-indexation-2026), au lieu de l'ACT de l'année 2026 que le cas suit (2 869 $, 31 251 $) : (2 813,00 $ − (48 743,00 $ − 30 639,00 $) × 15 %) ÷ 2 = (2 813,00 $ − 2 715,60 $) ÷ 2 = 48,70 $, l'oracle au cent. Une hypothèse différente de l'oracle (une avance sur les montants de l'année précédente), pas une erreur de la feuille.

Le total du calculateur n'est pas comparé : il n'est pas la somme de ses rangées annuelles (des versements tronqués au cent) et compte l'avance de l'ACT sur les montants de 2025.

## Taxes de vente

Partie ajoutée le 2026-11-26 par la tâche 3.8 : les taxes de vente que le foyer paie dans l'année sur un panier de consommation estimé, le même des deux côtés de la rivière, selon la méthode de [`docs/methods/panier.md`](../../methods/panier.md) (décision du mainteneur du 2026-11-26 : ses huit recommandations, retenues telles quelles). À Ottawa, la TVH (`sales-tax.hst`). Ses lignes sont du signe des lignes payées : `sales-tax.total` se retranche de ce qu'il reste au foyer. Elles sont celles du foyer, sans préfixe d'adulte (`data/reference-cases/README.md`, « Lignes des taxes de vente »). Aucune ne suit un formulaire : aucun formulaire du contribuable ne calcule une taxe de vente, et la méthode écrit chaque règle.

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
| `sales-tax.hst` | TVH sur le panier, remises de l'Ontario déduites | aucun : taux de l'ARC et remises au point de vente de l'Ontario | (19 787,47 $ + 206,29 $ = 19 993,76 $) × 0,13 + (460,93 $ + 75,25 $ = 536,18 $) × (0,13 − 0,08 = 0,05) = 2 625,9978 $, arrondi à 2 626,00 $ | `ontario-sales-tax $.hstRate`, `ontario-sales-tax $.pointOfSaleRebates.books`, `ontario-sales-tax $.pointOfSaleRebates.childrensClothing` | 2 626,00 $ |
| `sales-tax.total` | Taxes de vente de l'année | aucun : somme propre au simulateur | `sales-tax.hst` 2 626,00 $ | aucune : lignes précédentes | 2 626,00 $ |

### Relevés d'oracle des taxes de vente

Aucune ligne des taxes de vente n'a d'oracle, et chacune se vérifie par cette feuille, la méthode et les citations de ses données :

- **Le panier** : aucun calculateur officiel ne donne le panier d'un foyer ; Statistique Canada publie les dépenses moyennes par quintile et par type de ménage (tableaux cités), et chaque ligne du panier en découle par les règles de la section 7 de la méthode, que le tableau du panier montre catégorie par catégorie.
- **Les taxes** : aucun calculateur officiel ne calcule les taxes d'un panier, ni ne connaît les catégories détaxées, les remises au point de vente de l'Ontario ou les mesures propres à la TVQ. La calculatrice de la TPS/TVH de l'ARC (source `arc-taux-tps-tvh`, la page même dont le tableau des taux est cité, capture `2026-11-26-arc-taux-tps-tvh`) ne fait que multiplier un montant saisi par le taux d'une province : la relever sur les lignes du panier comparerait le produit d'un taux cité par un montant de cette feuille à lui-même, sans rien vérifier de la méthode ; elle n'est pas relevée.
- **La confiance** : le panier est d'autorité B, mais sa construction (la répartition de l'ECR pour l'EDM, la correspondance des catégories) est une interprétation 3 : ses lignes restent « À confirmer » jusqu'à la contre-vérification du mainteneur (méthode, « Ce qui reste à confirmer »).
