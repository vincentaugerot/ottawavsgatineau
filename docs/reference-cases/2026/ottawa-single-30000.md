# Cas de référence 2026 : personne seule à Ottawa, 30 000 $

Feuille de calcul du cas `ottawa-single-30000`, écrite à la main avant le code (`docs/architecture.md`, D5). Ses valeurs attendues sont dans [`data/reference-cases/2026/ottawa-single-30000.json`](../../../data/reference-cases/2026/ottawa-single-30000.json), statut `captured` (relevées par un agent, à contre-vérifier par le mainteneur). Le format des cas et les identifiants de ligne sont dans [`data/reference-cases/README.md`](../../../data/reference-cases/README.md).

## Foyer

Résident d'Ottawa, moins de 65 ans, seul (célibataire au 31 décembre, vit seul), sans enfant, locataire, un seul revenu d'emploi de 30 000,00 $ d'un employeur de l'Ontario pour toute l'année, aucune autre déduction ni aucun autre crédit. Côté Ottawa : impôt fédéral, impôt de l'Ontario, RPC et AE au taux hors Québec. Les allocations et les crédits remboursables (Allocation canadienne pour les travailleurs, crédit pour la TPS/TVH, Prestation Trillium) sont un autre poste du simulateur et ne sont pas dans ce cas.

## Formulaires et données

Les formulaires de 2026 (T1, annexe 8, ON428, ON428-A) ne sont pas encore publiés : chaque ligne suit le formulaire de 2025, le plus récent, capturé le 2026-11-24, avec les valeurs de 2026 de `data/`. Les numéros de ligne à cinq chiffres sont ceux de la déclaration ; une ligne sans ce numéro est celle de la numérotation interne du formulaire.

| Formulaire | Source (`data/sources.json`) | Capture |
|---|---|---|
| Déclaration de revenus et de prestations T1 2025, Ontario (5006-R) | `cra-t1-ontario-2025` | `2026-11-24-cra-t1-ontario-2025` |
| Annexe 8 de 2025, Cotisations et paiement en trop au Régime de pensions du Canada (5000-S8) | `cra-t1-annexe-8-2025` | `2026-11-24-cra-t1-annexe-8-2025` |
| Feuille de travail fédérale de 2025 (5000-D1) | `cra-t1-feuille-travail-federale-2025` | `2026-11-24-cra-t1-feuille-travail-federale-2025` |
| Formulaire ON428 de 2025, Impôt de l'Ontario (5006-C) | `cra-on428-2025` | `2026-11-24-cra-on428-2025` |
| Annexe ON428-A de 2025, Crédit d'impôt pour les personnes et les familles à faible revenu (5006-A) | `cra-on428-a-2025` | `2026-11-24-cra-on428-a-2025` |

Les données : `data/2026/federal/payroll.json` (RPC, AE), `data/2026/federal/income-tax.json` (impôt fédéral), `data/2026/ontario/income-tax.json` (impôt de l'Ontario). La colonne « Données » de chaque tableau donne le chemin JSON des valeurs que la ligne utilise, dans le fichier que son préfixe nomme : `payroll` pour le premier, `federal` pour le deuxième, `ontario` pour le troisième.

## Règle d'arrondi

Une seule autorité ici, l'Agence du revenu du Canada, qui administre l'impôt fédéral, l'impôt de l'Ontario (ON428), le RPC et l'AE.

- Tous les montants sont en dollars et en cents : l'annexe 8 le demande pour les lignes 30800 et 22215 (« Inscrivez ce montant (en dollars et en cents) »), et les formulaires ont une colonne des cents. Aucun arrondi au dollar.
- Un produit ou un quotient qui a plus de deux décimales s'arrondit au cent, la moitié vers le haut : c'est la règle que le T4127 (page 9, capture `2026-11-24-cra-t4127-2026-page-9`) écrit pour le montant personnel de base fédéral (« la deuxième décimale doit être arrondie au nombre supérieur, si la troisième décimale est égale ou supérieure à cinq »), sans arrondir la division qui le précède (« il n'y a pas d'arrondissement pour cette division »). Les formulaires de 2025 la suivent : la constante de la deuxième colonne de la partie A de la T1, 8 319,38 $, est 57 375 × 0,145 = 8 319,375 arrondi vers le haut. La feuille l'applique à chaque ligne qui multiplie : c'est une lecture (interprétation), aucun formulaire ne l'écrit pour toutes les lignes.
- L'impôt sur le revenu imposable (partie A de la T1 et de l'ON428) se calcule comme le formulaire : la constante de la colonne (ligne 7 de l'ON428, ligne 75 de la T1), qui est l'impôt exact des tranches inférieures arrondi au cent, plus l'excédent multiplié par le taux de la colonne, arrondi au cent. Les constantes de 2026 ne sont pas publiées : la feuille les dérive des tranches de `data/` de la même façon que celles de 2025 le sont (8 319,38 $, 20 081,25 $, 36 495,57 $ et 58 399,85 $ sur la T1 ; 2 670,74 $, 7 510,09 $, 12 445,60 $ et 20 957,60 $ sur l'ON428 se retrouvent toutes ainsi).

## Hypothèses et points d'interprétation

- **Retenues exactes.** L'employeur a retenu exactement les cotisations requises : case 16 du T4 1 576,75 $ (`cpp.base` plus `cpp.first-enhancement`), case 16A 0,00 $, case 18 489,00 $. L'annexe 8 donne alors un résultat nul à sa ligne 24 et passe par la partie 3b. Sa ligne 9 (1 576,75 $ × 83,1933 % = 1 311,75035775, arrondi à 1 311,75 $) redonne au cent la cotisation de base requise de la ligne 11 (1 311,75 $) : la ligne 16 est nulle, et les lignes 30800 et 22215 reprennent les cotisations requises des lignes 11, 12 et 22. Aucun paiement en trop (lignes 44800 et 45000 nulles).
- **Traitement fiscal du RPC** (interprétation 3 dans `data/`, `$.cpp.taxTreatment`) : la cotisation de base donne le crédit (ligne 30800 de la T1, 58240 de l'ON428), le premier et le deuxième supplément se déduisent (ligne 22215). C'est la forme de l'annexe 8 de 2025 (taux de 4,95 %, 1 % et 4 % des lignes 11, 12 et 22).
- **Numéros de ligne.** Les numéros de 2025 sont supposés inchangés en 2026. Les montants imprimés sur les formulaires de 2025 (16 129 $, 1 471 $, 12 747 $, 5 710 $, 7 307 $, 294 $, les constantes des colonnes) sont remplacés par ceux de 2026 de `data/`.
- **Crédit d'impôt compensatoire (ligne 34990).** Aucun paramètre de 2026 dans `data/`. En 2025, la feuille de travail fédérale le calcule sur l'excédent de la ligne 33800 sur l'impôt de la première tranche (8 319,38 $) : il est nul dès que la ligne 33800 est sous cet impôt. Ici, la ligne 33800 vaut 2 765,53 $, sous l'impôt de 2026 de la première tranche (8 193,22 $) : la feuille le prend nul, en supposant la même forme en 2026.
- **Réduction de l'impôt de l'Ontario.** La réduction de base de 2026 (300 $, `$.taxReduction.basicAmount`) remplace les 294 $ imprimés sur l'ON428 de 2025 (ligne 74) ; la ligne 78 la multiplie par 2 (`$.taxReduction.multiplier`).
- **Ordre de la réduction, du CIPFR et de la contribution-santé** : celui de l'ON428 de 2025, comme le demandait la tâche 1.7. La réduction (ligne 80) s'applique à l'impôt de base plus la surtaxe (ligne 73), puis le CIPFR (ligne 85) à ce qui reste (ligne 84), sans que le résultat devienne négatif (ligne 86), puis la contribution-santé s'ajoute (ligne 89), sans être réduite par l'un ni l'autre.
- **CIPFR.** Une personne seule remplit la partie A de l'ON428-A, sur le seuil individuel (`$.lowIncomeTaxCredit.individualThreshold`) : le seuil familial (`familyThreshold`) ne sert pas. Le revenu d'emploi de la ligne 3 est la ligne 10100 (la ligne 10400 est nulle).
- **Contribution-santé.** La grille de la ligne 89 de l'ON428 de 2025 et la formule V2 du T4127 de 2026 (page 23) donnent les mêmes paliers : les paliers de `data/` (`$.healthPremium`) sont ceux du T4127.

## Cotisations

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `cpp.contributory-earnings` | Gains soumis aux cotisations de base et aux premières cotisations supplémentaires au RPC | Annexe 8, partie 3, ligne 7 | le moins élevé de 30 000,00 $ et 74 600,00 $, moins 3 500,00 $ = 26 500,00 $ | `payroll $.cpp.maximumPensionableEarnings`, `payroll $.cpp.basicExemption` | 26 500,00 $ |
| `cpp.second-contributory-earnings` | Gains soumis aux deuxièmes cotisations supplémentaires au RPC | Annexe 8, partie 3, ligne 4 | le moins élevé de 30 000,00 $ et 85 000,00 $, moins 74 600,00 $, jamais négatif = 0,00 $ | `payroll $.cpp.additionalMaximumPensionableEarnings`, `payroll $.cpp.maximumPensionableEarnings` | 0,00 $ |
| `cpp.base` | Cotisation de base au RPC | Annexe 8, partie 3, ligne 11 | 26 500,00 $ × 0,0495 = 1 311,75 $ | `payroll $.cpp.baseRate` | 1 311,75 $ |
| `cpp.first-enhancement` | Première cotisation supplémentaire au RPC | Annexe 8, partie 3, ligne 12 | 26 500,00 $ × 0,01 = 265,00 $ | `payroll $.cpp.firstEnhancementRate` | 265,00 $ |
| `cpp.second-enhancement` | Deuxième cotisation supplémentaire au RPC | Annexe 8, partie 3, ligne 22 | 0,00 $ × 0,04 = 0,00 $ | `payroll $.cpp.secondEnhancementRate` | 0,00 $ |
| `ei.insurable-earnings` | Rémunération assurable | T1, 31200 (case 24 du T4) | le moins élevé de 30 000,00 $ et 68 900,00 $ = 30 000,00 $ | `payroll $.ei.maximumInsurableEarnings` | 30 000,00 $ |
| `ei.premium` | Cotisation de l'employé à l'assurance-emploi | T1, 31200 (case 18 du T4) | 30 000,00 $ × 0,0163 = 489,00 $ | `payroll $.ei.employeeRate` | 489,00 $ |

## Impôt fédéral

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `federal.employment-income` | Revenus d'emploi | T1, 10100 | revenu d'emploi brut du foyer, case 14 du T4 : 30 000,00 $ | aucune : lignes précédentes | 30 000,00 $ |
| `federal.cpp-enhanced-deduction` | Déduction pour les cotisations bonifiées au RPC | T1, 22215 | `cpp.first-enhancement` 265,00 $ + `cpp.second-enhancement` 0,00 $ = 265,00 $ (annexe 8, partie 3b : ligne 48 = ligne 43, qui reprend la ligne 12, + ligne 47, qui reprend la ligne 22) | `payroll $.cpp.taxTreatment.deductionRate`, `payroll $.cpp.taxTreatment.secondEnhancementDeductedShare` | 265,00 $ |
| `federal.net-income` | Revenu net | T1, 23600 | 30 000,00 $ − 265,00 $ = 29 735,00 $ (aucune autre déduction, ligne 23500 nulle) | aucune : lignes précédentes | 29 735,00 $ |
| `federal.taxable-income` | Revenu imposable | T1, 26000 | ligne 23600, aucune déduction de l'étape 4 : 29 735,00 $ | aucune : lignes précédentes | 29 735,00 $ |
| `federal.tax-on-taxable-income` | Impôt fédéral sur le revenu imposable | T1, étape 5, partie A, ligne 76 (puis 40400) | 29 735,00 $ × 0,14 = 4 162,90 $ | `federal $.brackets[0].rate`, `federal $.brackets[0].upTo` | 4 162,90 $ |
| `federal.basic-personal-amount` | Montant personnel de base | T1, 30000 | ligne 23600 (29 735,00 $) de 181 440,00 $ ou moins : maximum 16 452,00 $ | `federal $.basicPersonalAmount.maximum`, `federal $.basicPersonalAmount.minimum`, `federal $.basicPersonalAmount.reductionStartsAbove`, `federal $.basicPersonalAmount.reductionEndsAt` | 16 452,00 $ |
| `federal.cpp-base-amount` | Cotisations de base au RPC pour les revenus d'emploi | T1, 30800 | annexe 8, partie 3b, ligne 36 = ligne 30 = ligne 15, qui reprend la ligne 11 : `cpp.base` = 1 311,75 $ | `payroll $.cpp.taxTreatment.creditRate` | 1 311,75 $ |
| `federal.ei-premium-amount` | Cotisations à l'assurance-emploi | T1, 31200 | case 18 du T4 : `ei.premium` = 489,00 $ | aucune : lignes précédentes | 489,00 $ |
| `federal.canada-employment-amount` | Montant canadien pour emploi | T1, 31260 | le moins élevé de 1 501,00 $ et de la ligne 10100 (30 000,00 $) = 1 501,00 $ | `federal $.canadaEmploymentAmount` | 1 501,00 $ |
| `federal.credit-amounts` | Total des montants des crédits non remboursables | T1, 33500 | 16 452,00 $ + 1 311,75 $ + 489,00 $ + 1 501,00 $ = 19 753,75 $ | aucune : lignes précédentes | 19 753,75 $ |
| `federal.non-refundable-credits` | Crédits d'impôt non remboursables fédéraux | T1, 33800 (puis 35000) | 19 753,75 $ × 0,14 = 2 765,525, arrondi à 2 765,53 $ ; lignes 34900 et 34990 nulles | `federal $.nonRefundableCreditRate` | 2 765,53 $ |
| `federal.basic-tax` | Impôt fédéral de base | T1, 42900 | 4 162,90 $ − 2 765,53 $ = 1 397,37 $ (lignes 40424 à 40427 nulles) | aucune : lignes précédentes | 1 397,37 $ |
| `federal.net-tax` | Impôt fédéral net | T1, 42000 | aucun crédit des lignes 40500 à 41800 : 1 397,37 $ | aucune : lignes précédentes | 1 397,37 $ |

## Impôt de l'Ontario

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `ontario.tax-on-taxable-income` | Impôt de l'Ontario sur le revenu imposable | ON428, partie A, ligne 8 (puis 51) | 29 735,00 $ × 0,0505 = 1 501,6175, arrondi à 1 501,62 $ | `ontario $.brackets[0].rate`, `ontario $.brackets[0].upTo` | 1 501,62 $ |
| `ontario.basic-personal-amount` | Montant personnel de base de l'Ontario | ON428, 58040 (ligne 9) | montant de 2026 : 12 989,00 $ | `ontario $.basicPersonalAmount` | 12 989,00 $ |
| `ontario.cpp-base-amount` | Cotisations de base au RPC | ON428, 58240 (ligne 19) | ligne 30800 de la T1 : 1 311,75 $ | `payroll $.cpp.taxTreatment.creditRate` | 1 311,75 $ |
| `ontario.ei-premium-amount` | Cotisations à l'assurance-emploi | ON428, 58300 (ligne 21) | ligne 31200 de la T1 : 489,00 $ | aucune : lignes précédentes | 489,00 $ |
| `ontario.credit-amounts` | Total des montants des crédits non remboursables de l'Ontario | ON428, 58800 (ligne 44) | 12 989,00 $ + 1 311,75 $ + 489,00 $ = 14 789,75 $ (lignes 10 à 17, 20, 22, 23 et 27 à 43 nulles) | aucune : lignes précédentes | 14 789,75 $ |
| `ontario.non-refundable-credits` | Crédits d'impôt non remboursables de l'Ontario | ON428, 58840 (ligne 46), puis 61500 (ligne 50) | 14 789,75 $ × 0,0505 = 746,882375, arrondi à 746,88 $ ; dons (lignes 47 à 49) nuls | `ontario $.nonRefundableCreditRate` | 746,88 $ |
| `ontario.basic-tax` | Impôt de l'Ontario après les crédits non remboursables | ON428, partie C, ligne 53 (puis 61, 62 et 65) | 1 501,62 $ − 746,88 $ = 754,74 $ (lignes 54 à 60 et 64 nulles, donc lignes 53, 61, 62 et 65 égales) | aucune : lignes précédentes | 754,74 $ |
| `ontario.surtax` | Surtaxe de l'Ontario | ON428, partie C, lignes 66 à 68 | ligne 65 (754,74 $) de 5 818,00 $ ou moins : 0,00 $ | `ontario $.surtax[0].threshold`, `ontario $.surtax[0].rate`, `ontario $.surtax[1].threshold`, `ontario $.surtax[1].rate` | 0,00 $ |
| `ontario.tax-before-reduction` | Impôt de l'Ontario avant la réduction | ON428, partie C, ligne 69 (puis 71 et 73) | 754,74 $ + 0,00 $ = 754,74 $ (lignes 70 et 72 nulles) | aucune : lignes précédentes | 754,74 $ |
| `ontario.tax-reduction` | Réduction de l'impôt de l'Ontario | ON428, partie C, lignes 74 à 80 | ligne 78 : 300,00 $ × 2 = 600,00 $ ; moins la ligne 73 (754,74 $), jamais négatif = 0,00 $ | `ontario $.taxReduction.basicAmount`, `ontario $.taxReduction.multiplier` | 0,00 $ |
| `ontario.tax-after-reduction` | Impôt de l'Ontario après la réduction | ON428, partie C, ligne 81 (puis 83 et 84) | 754,74 $ − 0,00 $ = 754,74 $ (ligne 82 nulle) | aucune : lignes précédentes | 754,74 $ |
| `ontario.lift.maximum` | Crédit maximal admissible (CIPFR) | ON428-A, ligne 5 (puis 14) | lignes 1 à 5 : 30 000,00 $ × 0,0505 = 1 515,00 $, maximum 875,00 $ : 875,00 $ | `ontario $.lowIncomeTaxCredit.maximum`, `ontario $.lowIncomeTaxCredit.employmentIncomeRate` | 875,00 $ |
| `ontario.lift.adjusted-net-income` | Revenu net rajusté (CIPFR) | ON428-A, ligne 13 (puis 15) | ligne 23600 (29 735,00 $), lignes 7, 8, 10 et 11 nulles : 29 735,00 $ | aucune : lignes précédentes | 29 735,00 $ |
| `ontario.lift.reduction` | Réduction du crédit selon le revenu (CIPFR) | ON428-A, partie A, ligne 19 | lignes 15 à 19 : (29 735,00 $ − 32 500,00 $), jamais négatif, × 0,05 = 0,00 $ | `ontario $.lowIncomeTaxCredit.individualThreshold`, `ontario $.lowIncomeTaxCredit.reductionRate` | 0,00 $ |
| `ontario.lift.credit` | Crédit d'impôt pour les personnes et les familles à faible revenu | ON428-A, partie A, ligne 20 (puis ON428, 62140, ligne 85) | ligne 20 : 875,00 $ − 0,00 $, jamais négatif = 875,00 $ | aucune : lignes précédentes | 875,00 $ |
| `ontario.tax-after-lift` | Impôt de l'Ontario après le CIPFR | ON428, partie C, ligne 86 (puis 88) | ligne 86 : 754,74 $ − 875,00 $, jamais négatif = 0,00 $ (ligne 87 nulle, donc ligne 88 égale) | aucune : lignes précédentes | 0,00 $ |
| `ontario.health-premium` | Contribution-santé de l'Ontario | ON428, partie C, ligne 89 et sa grille | palier de plus de 20 000,00 $ : le moins élevé de 300,00 $ et de (29 735,00 $ − 20 000,00 $) × 0,06 = 584,10 $ : 300,00 $ | `ontario $.healthPremium[0].threshold`, `ontario $.healthPremium[0].rate`, `ontario $.healthPremium[0].maximum` | 300,00 $ |
| `ontario.tax` | Impôt de l'Ontario | ON428, partie C, ligne 90 (puis T1, 42800) | 0,00 $ + 300,00 $ = 300,00 $ | aucune : lignes précédentes | 300,00 $ |

## Total

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `total.contributions` | Cotisations retenues (RPC et AE) | aucun : somme propre au simulateur | 1 311,75 $ + 265,00 $ + 0,00 $ + 489,00 $ = 2 065,75 $ | aucune : lignes précédentes | 2 065,75 $ |
| `total.income-tax` | Impôt fédéral net et impôt de l'Ontario | T1, 43500 | ligne 42000 1 397,37 $ + ligne 42800 300,00 $ = 1 697,37 $ (lignes 42100 à 42200 nulles) | aucune : lignes précédentes | 1 697,37 $ |
| `total.taxes-and-contributions` | Impôts et cotisations | aucun : somme propre au simulateur | 1 697,37 $ + 2 065,75 $ = 3 763,12 $ | aucune : lignes précédentes | 3 763,12 $ |

## Impôts et cotisations

Total « impôts et cotisations » : **3 763,12 $**, soit l'impôt fédéral net (1 397,37 $), l'impôt de l'Ontario (300,00 $) et les cotisations au RPC et à l'AE (2 065,75 $).

## Relevés d'oracle

Chaque relevé compare les montants d'un oracle aux lignes du cas (tâche 1.11, `data/reference-cases/README.md`) : le montant de l'oracle sans son signe, le montant attendu (les lignes du cas qu'il couvre) et l'écart, oracle moins feuille. Un écart d'au plus un dollar est l'arrondi de l'oracle ; chaque écart de plus d'un dollar a son explication sous le tableau.

### Calculateur en direct de retenues sur la paie de l'ARC

Calculateur en direct de retenues sur la paie de l'ARC (`cra-cdrp`, autorité A, version du 2026-10-28 affichée sur ses pages), capture `2026-11-24-cra-cdrp-ottawa-single-30000`, prise par le parcours `cra-pdoc` de `tools/capture`. Le CDRP n'a pas de période de paie annuelle (dix paies par an au moins) et son mode « Vérifier les cotisations au RPC et à l'AE » ne couvre que 2025 : le parcours rejoue l'année en dix paies de 3 000,00 $ (30 000,00 $ ÷ 10), datées du 15 mars au 15 décembre 2026, avec le code de demande 1 (le CDRP calcule lui-même le montant personnel de base) et, à chaque paie, les cumuls annuels des paies précédentes, puis additionne les dix retenues. Une retenue d'impôt annualise sa paie (facteur P = 10) et s'arrondit au cent à chaque paie : elle approche l'impôt de l'année, sans l'égaler.

| Montant de l'oracle | Lignes du cas | Oracle | Feuille | Écart |
|---|---|---|---|---|
| Retenue d'impôt fédéral, somme des 10 paies | `federal.net-tax` | 1 397,40 $ | 1 397,37 $ | +0,03 $ |
| Retenue d'impôt provincial, somme des 10 paies (1) | `ontario.tax` | 1 054,80 $ | 300,00 $ | +754,80 $ |
| Retenues d'impôt fédéral et provincial, somme des 10 paies (2) | `total.income-tax` | 2 452,20 $ | 1 697,37 $ | +754,83 $ |
| Cotisations au RPC (au RRQ au Québec), « Total pour ce dossier » de la paie 10 | `cpp.base` + `cpp.first-enhancement` | 1 576,70 $ | 1 576,75 $ | −0,05 $ |
| Cotisations au RPC2 (au RRQ2 au Québec), « Total pour ce dossier » de la paie 10 | `cpp.second-enhancement` | 0,00 $ | 0,00 $ | 0,00 $ |
| Retenues des cotisations supplémentaires du RPC (du RRQ au Québec), somme des 10 paies | `cpp.first-enhancement` + `cpp.second-enhancement` | 265,00 $ | 265,00 $ | 0,00 $ |
| Gains assurables, « Total pour ce dossier » de la paie 10 | `ei.insurable-earnings` | 30 000,00 $ | 30 000,00 $ | 0,00 $ |
| Cotisations à l'AE retenues, « Total pour ce dossier » de la paie 10 | `ei.premium` | 489,00 $ | 489,00 $ | 0,00 $ |
| Cotisations au RPC, au RPC2 et à l'AE, « Total pour ce dossier » de la paie 10 | `total.contributions` | 2 065,70 $ | 2 065,75 $ | −0,05 $ |

(1) La retenue de l'Ontario du CDRP suit la formule T2 du T4127 de 2026, « T2 = T4 + V1 + V2 – S – (P × LCP) » (page 21, capture 2026-11-24-cra-t4127-2026-page-21), qui n'a aucun terme pour le CIPFR : les dix paies retiennent l'impôt de l'Ontario après la réduction, sans le CIPFR (`ontario.tax-after-reduction`, 754,74 $), plus la contribution-santé (`ontario.health-premium`, 300,00 $), soit 1 054,74 $, à 0,06 $ près d'arrondi des paies. La feuille applique le CIPFR de la déclaration (ON428-A, 875,00 $, ramené par la ligne 86 de l'ON428 à l'impôt de 754,74 $) : une hypothèse différente de l'oracle, pas une erreur de la feuille ; l'employé récupère l'écart dans sa déclaration.

(2) L'écart de la retenue d'impôt provincial (754,80 $, la retenue de l'Ontario sans le CIPFR, expliquée à sa ligne), plus les 0,03 $ d'arrondi des paies de la retenue d'impôt fédéral.

### Calculateur de l'impôt de TaxTips.ca

Canadian Income Tax Calculator de TaxTips.ca (`taxtips-calculateur-impot-canada`, autorité C : un calculateur privé reconnu, faute d'oracle officiel complet de l'impôt de l'Ontario), capture `2026-11-24-taxtips-impot-ottawa-single-30000`, prise par le parcours `taxtips-ontario` de `tools/capture` : Ontario, 2026, né en 1986, revenu d'emploi de 30 000,00 $ (case 14 du T4), sans l'Allocation canadienne pour les travailleurs. Le calculateur arrondit chaque ligne au dollar.

| Montant de l'oracle | Lignes du cas | Oracle | Feuille | Écart |
|---|---|---|---|---|
| Deduction for enhanced CPP contributions on employment income, 22215 | `federal.cpp-enhanced-deduction` | 265,00 $ | 265,00 $ | 0,00 $ |
| Federal tax before non-refundable tax credits (A), Line 40400 | `federal.tax-on-taxable-income` | 4 163,00 $ | 4 162,90 $ | +0,10 $ |
| Basic personal amount, federal, Line 30000 | `federal.basic-personal-amount` | 16 452,00 $ | 16 452,00 $ | 0,00 $ |
| CPP on employment earnings (excluding enhanced CPP), federal, Line 30800 | `federal.cpp-base-amount` | 1 312,00 $ | 1 311,75 $ | +0,25 $ |
| Employment insurance, federal, Lines 31200 | `federal.ei-premium-amount` | 489,00 $ | 489,00 $ | 0,00 $ |
| Canada employment credit amount, Line 31260 | `federal.canada-employment-amount` | 1 501,00 $ | 1 501,00 $ | 0,00 $ |
| Subtotal for non-refundable tax credits (B), federal, Line 33500 | `federal.credit-amounts` | 19 754,00 $ | 19 753,75 $ | +0,25 $ |
| Line 33800 Non-refundable tax credits, federal | `federal.non-refundable-credits` | 2 766,00 $ | 2 765,53 $ | +0,47 $ |
| Subtotal basic federal tax (zero if negative), Line 42900 | `federal.basic-tax` | 1 397,00 $ | 1 397,37 $ | −0,37 $ |
| Fed Line 42000 Net federal tax | `federal.net-tax` | 1 397,00 $ | 1 397,37 $ | −0,37 $ |
| ON tax before non-refundable tax credits (A), Line 40400 | `ontario.tax-on-taxable-income` | 1 502,00 $ | 1 501,62 $ | +0,38 $ |
| Basic personal amount, ON, Line 30000 | `ontario.basic-personal-amount` | 12 989,00 $ | 12 989,00 $ | 0,00 $ |
| CPP on employment earnings (excluding enhanced CPP), ON, Line 30800 | `ontario.cpp-base-amount` | 1 312,00 $ | 1 311,75 $ | +0,25 $ |
| Employment insurance, ON, Lines 31200 | `ontario.ei-premium-amount` | 489,00 $ | 489,00 $ | 0,00 $ |
| Subtotal for non-refundable tax credits (B), ON, Line 33500 | `ontario.credit-amounts` | 14 790,00 $ | 14 789,75 $ | +0,25 $ |
| Line 33800 Non-refundable tax credits, ON | `ontario.non-refundable-credits` | 747,00 $ | 746,88 $ | +0,12 $ |
| Tax subtotal before dividend tax credits (A) - (C), ON | `ontario.basic-tax` | 755,00 $ | 754,74 $ | +0,26 $ |
| Ontario provincial surtax | `ontario.surtax` | 0,00 $ | 0,00 $ | 0,00 $ |
| Subtotal basic ON tax (zero if negative), Line 42900 | `ontario.tax-before-reduction` | 755,00 $ | 754,74 $ | +0,26 $ |
| Tax reduction - non-refundable, can’t exceed tax prior to reduction | `ontario.tax-reduction` | 0,00 $ | 0,00 $ | 0,00 $ |
| ON low income individuals and families tax (LIFT) credit - non-refundable (1) | `ontario.lift.credit` | 755,00 $ | 875,00 $ | −120,00 $ |
| Ontario health premium | `ontario.health-premium` | 300,00 $ | 300,00 $ | 0,00 $ |
| Provincial or territorial tax (zero if negative), Line 42800 | `ontario.tax` | 300,00 $ | 300,00 $ | 0,00 $ |
| Total federal and ON income taxes | `total.income-tax` | 1 697,00 $ | 1 697,37 $ | −0,37 $ |
| CPP & enhanced CPP paid on employment income | `cpp.base` + `cpp.first-enhancement` + `cpp.second-enhancement` | 1 577,00 $ | 1 576,75 $ | +0,25 $ |
| EI paid on employment income | `ei.premium` | 489,00 $ | 489,00 $ | 0,00 $ |
| Total taxes, clawbacks, CPP/EI premiums | `total.taxes-and-contributions` | 3 763,00 $ | 3 763,12 $ | −0,12 $ |

(1) TaxTips.ca affiche le CIPFR utilisé, limité à l'impôt de l'Ontario après la réduction (`ontario.tax-after-reduction`, 754,74 $, arrondi à 755 $), alors que la ligne `ontario.lift.credit` de la feuille est le crédit calculé de la ligne 20 de l'ON428-A (875,00 $), que la ligne 86 de l'ON428 ramène au même résultat : un impôt après le CIPFR nul et un impôt de l'Ontario de 300 $ des deux côtés (`ontario.tax`, écart nul). Une différence de présentation, pas une erreur de la feuille.

## Allocations et crédits remboursables

Partie ajoutée le 2026-11-25 par la tâche 2.12 : les allocations et les crédits remboursables que le foyer reçoit, le premier poste qui s'ajoute à ce qu'il reste au lieu d'en être retranché. Elle remplace, pour ces prestations, la phrase du « Foyer » qui les laissait hors du cas ; les lignes précédentes et leurs relevés ne changent pas. Chaque ligne `benefits.*` est un montant positif ou nul : une réduction se retranche dans le calcul de sa prestation, et `benefits.total` s'ajoute à ce qu'il reste (revenu d'emploi, moins `total.taxes-and-contributions`, plus `benefits.total`).

### Formulaires, données et hypothèses

| Formulaire | Source (`data/sources.json`) | Capture |
|---|---|---|
| Annexe 6 de 2025, Allocation canadienne pour les travailleurs (5000-S6) | `cra-t1-annexe-6-2025` | `2026-11-25-cra-t1-annexe-6-2025` |
| Feuille de calcul du CIOCEIF de 2026 pour personnes seules sans enfants | `cra-cioceif-feuille-seules-2026` | `2026-11-25-cra-cioceif-feuille-seules-2026` |

Les données : `data/2026/federal/benefits.json` (préfixe `federal-benefits`), `data/2026/ontario/benefits.json` (`ontario-benefits`), tâches 2.10 et 2.11. La colonne « Données » donne le chemin JSON de chaque valeur dans le fichier que son préfixe nomme.

- **Période** (D6) : les prestations versées de juillet 2026 à juin 2027 se calculent sur le revenu de 2025, pris égal à celui de 2026 du cas (un revenu stable) ; l'ACT est celle de l'année 2026, demandée dans la déclaration de 2026. Le revenu familial net rajusté est la ligne 23600 de la T1.
- **Arrondi** : la règle des autres lignes, au cent, la moitié vers le haut. L'ARC verse l'ACEBE par trimestre et la Prestation Trillium par mois, chaque versement tronqué au cent : la feuille garde le montant annuel, et les relevés comparent la somme des versements.
- **ACEBE** (Allocation canadienne pour l'épicerie et les besoins essentiels, l'ancien crédit pour la TPS/TVH) : les montants de juillet 2026 à juin 2027 ; le supplément pour personne seule sans enfants se met en œuvre sur son revenu net. Le supplément unique de 2027 du Budget de 2026 n'est pas adopté : il n'est pas dans le cas (décision du mainteneur du 2026-11-25, tâche 2.10).
- **ACT** : l'ACT de base de 2026 hors du Québec, sur l'annexe 6 de 2025 (5000-S6), la plus récente, avec les montants et les taux de 2026 de `data/` au lieu de ceux qu'elle imprime (lignes 17, 19, 21, 24 et 26, et le maximum de 16 386 $ de la ligne 14). Le revenu de travail est le revenu d'emploi de la ligne 1 ; pas de supplément pour personnes handicapées (étape 3), pas de feuillet RC210 (étape 4).
- **Loyer** (décision du mainteneur, tâche 2.10) : le foyer paie un loyer annuel de 18 000,00 $ (1 500 $ par mois, `household.annualRent`), le même en 2025, pour son lieu principal de résidence en Ontario. C'est une hypothèse écrite du foyer, comme son revenu, et pas un loyer du marché (les loyers par quartier arrivent en phase 3) : il donne un coût d'habitation de 3 600,00 $, qui rend la composante coûts d'énergie entière (à partir d'un loyer de 1 450 $) et laisse la composante impôts fonciers sous son plafond de 944 $ (atteint à un loyer de 47 200 $). La comparaison ne servira le CIOCEIF qu'avec le poste loyer de la phase 3 (tâche 2.15).
- **CTVO et CIOCEIF** (la Prestation Trillium) : moins de 64 ans, une personne seule sans enfants (seuil individuel), locataire d'un logement ordinaire, hors du Nord de l'Ontario (aucun crédit pour les coûts d'énergie dans le Nord), hors d'une résidence étudiante et d'un foyer de soins de longue durée, sans impôt foncier ni coût d'énergie sur une réserve.

### Prestations

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `benefits.adjusted-family-net-income` | Revenu familial net rajusté des prestations de l'ARC | aucun : revenu net de la T1 | T1, ligne 23600 : `federal.net-income` = 29 735,00 $ | aucune | 29 735,00 $ |
| `benefits.groceries.base-amount` | Montants de base de l'ACEBE | aucun : calcul de l'ARC | 445,00 $ (personne admissible) | `federal-benefits $.groceriesAndEssentialsBenefit.adultAmount` | 445,00 $ |
| `benefits.groceries.single-supplement` | Supplément pour personne seule de l'ACEBE | aucun : calcul de l'ARC | le moins élevé de 234,00 $ et de (29 735,00 $ − 11 564,00 $) × 2 % = 363,42 $ : 234,00 $ | `federal-benefits $.groceriesAndEssentialsBenefit.singleSupplement.maximum`, `federal-benefits $.groceriesAndEssentialsBenefit.singleSupplement.phaseInThreshold`, `federal-benefits $.groceriesAndEssentialsBenefit.singleSupplement.phaseInRate` | 234,00 $ |
| `benefits.groceries.reduction` | Réduction de l'ACEBE selon le revenu familial net rajusté | aucun : calcul de l'ARC | (29 735,00 $ − 46 432,00 $, nul si négatif) × 5 % = 0,00 $ | `federal-benefits $.groceriesAndEssentialsBenefit.reductionThreshold`, `federal-benefits $.groceriesAndEssentialsBenefit.reductionRate` | 0,00 $ |
| `benefits.groceries.benefit` | Allocation canadienne pour l'épicerie et les besoins essentiels (ACEBE) | aucun : calcul de l'ARC | 445,00 $ + 234,00 $ − 0,00 $, nul si négatif = 679,00 $ | aucune | 679,00 $ |
| `benefits.workers.working-income` | Revenu de travail familial de l'ACT | Annexe 6, étape 1, partie A, ligne 6 (puis ligne 16) | ligne 5 (revenu d'emploi) : 30 000,00 $ | aucune | 30 000,00 $ |
| `benefits.workers.adjusted-net-income` | Revenu familial net rajusté de l'ACT | Annexe 6, étape 1, partie B, ligne 15 (puis ligne 23) | ligne 12, `federal.net-income` : 29 735,00 $ | aucune | 29 735,00 $ |
| `benefits.workers.phase-in` | ACT de base avant la réduction | Annexe 6, étape 2, lignes 16 à 22 | (30 000,00 $ − 3 000,00 $) × 27 % = 7 290,00 $, au plus 1 665,00 $ : 1 665,00 $ | `federal-benefits $.canadaWorkersBenefit.workingIncomeThreshold`, `federal-benefits $.canadaWorkersBenefit.phaseInRate`, `federal-benefits $.canadaWorkersBenefit.single.maximum` | 1 665,00 $ |
| `benefits.workers.reduction` | Réduction de l'ACT selon le revenu familial net rajusté | Annexe 6, étape 2, lignes 23 à 27 | (29 735,00 $ − 27 392,00 $, nul si négatif) × 15 % = 351,45 $ | `federal-benefits $.canadaWorkersBenefit.single.reductionThreshold`, `federal-benefits $.canadaWorkersBenefit.reductionRate` | 351,45 $ |
| `benefits.workers.benefit` | Allocation canadienne pour les travailleurs (ACT de base) | Annexe 6, étape 2, ligne 28 (puis T1, ligne 45300) | 1 665,00 $ − 351,45 $, nul si négatif = 1 313,55 $ | aucune | 1 313,55 $ |
| `benefits.ontario-sales-tax.base-amount` | Crédit de taxe de vente de l'Ontario avant la réduction | aucun : calcul de l'ARC pour l'Ontario | 378,00 $ × 1 adulte = 378,00 $ | `ontario-benefits $.salesTaxCredit.amountPerPerson` | 378,00 $ |
| `benefits.ontario-sales-tax.reduction` | Réduction du CTVO selon le revenu | aucun : calcul de l'ARC pour l'Ontario | (`benefits.adjusted-family-net-income` 29 735,00 $ − 29 047,00 $, nul si négatif) × 4 % = 27,52 $ | `ontario-benefits $.salesTaxCredit.singleReductionThreshold`, `ontario-benefits $.salesTaxCredit.reductionRate` | 27,52 $ |
| `benefits.ontario-sales-tax.credit` | Crédit de taxe de vente de l'Ontario (CTVO) | aucun : calcul de l'ARC pour l'Ontario | 378,00 $ − 27,52 $, nul si négatif = 350,48 $ | aucune | 350,48 $ |
| `benefits.ontario-energy-property.occupancy-cost` | Coût d'habitation du CIOCEIF | Feuille du CIOCEIF, étape 1 | loyer de 2025 (`household.annualRent`) 18 000,00 $ × 20 % = 3 600,00 $ | `ontario-benefits $.energyAndPropertyTaxCredit.rentOccupancyCostRate` | 3 600,00 $ |
| `benefits.ontario-energy-property.energy-component` | Composante coûts d'énergie du CIOCEIF | Feuille du CIOCEIF, étape 2 | le moins élevé de 3 600,00 $ et de 290,00 $ : 290,00 $ | `ontario-benefits $.energyAndPropertyTaxCredit.energyComponentMaximum` | 290,00 $ |
| `benefits.ontario-energy-property.property-tax-component` | Composante impôts fonciers du CIOCEIF | Feuille du CIOCEIF, étape 3 | A = 3 600,00 $ × 10 % = 360,00 $ ; B, le moins élevé de A et de 944,00 $ : 360,00 $ ; C = B + 73,00 $ = 433,00 $ ; le moins élevé de C et de 3 600,00 $ : 433,00 $ | `ontario-benefits $.energyAndPropertyTaxCredit.propertyTaxComponent.occupancyCostRate`, `ontario-benefits $.energyAndPropertyTaxCredit.propertyTaxComponent.occupancyCostRateMaximum`, `ontario-benefits $.energyAndPropertyTaxCredit.propertyTaxComponent.baseAmount` | 433,00 $ |
| `benefits.ontario-energy-property.reduction` | Réduction du CIOCEIF selon le revenu | Feuille du CIOCEIF, étape 4, lignes B et C | (`benefits.adjusted-family-net-income` 29 735,00 $ − 29 047,00 $, nul si négatif) × 2 % = 13,76 $ | `ontario-benefits $.energyAndPropertyTaxCredit.singleReductionThreshold`, `ontario-benefits $.energyAndPropertyTaxCredit.reductionRate` | 13,76 $ |
| `benefits.ontario-energy-property.credit` | Crédit d'impôt de l'Ontario pour les coûts d'énergie et les impôts fonciers (CIOCEIF) | Feuille du CIOCEIF, étape 4, ligne D | 290,00 $ + 433,00 $ − 13,76 $, nul si négatif = 709,24 $ | aucune | 709,24 $ |
| `benefits.total` | Allocations et crédits remboursables reçus | aucun : somme propre au simulateur | `benefits.groceries.benefit` + `benefits.workers.benefit` + `benefits.ontario-sales-tax.credit` + `benefits.ontario-energy-property.credit` = 679,00 $ + 1 313,55 $ + 350,48 $ + 709,24 $ = 3 052,27 $ | aucune | 3 052,27 $ |

### Relevés d'oracle des prestations

Calculateur de prestations pour enfants et familles de l'ARC (`cra-calculateur-prestations-enfants-familles`, autorité A, version du 2026-10-17 affichée sur ses pages), capture `2026-11-25-cra-cfbc-ottawa-single-30000`, prise par le parcours `cra-cfbc` de `tools/capture` : année de base 2025 (versements de juillet 2026 à juin 2027), résident du Canada en Ontario, célibataire, sans enfant, né le 1er janvier 1986, sans supplément pour personnes handicapées, le revenu net de la ligne `federal.net-income` et le revenu d'emploi comme revenu de travail, le loyer de 18 000,00 $, sans impôt foncier, hors du Nord de l'Ontario et d'une résidence étudiante. Le parcours écrit la somme des versements de la période à côté de chaque montant affiché (quatre trimestres de l'ACEBE, douze mois de la Prestation Trillium) ; un montant que le calculateur n'affiche pas vaut zéro.

Chaque prestation a sa comparaison. Les lignes qui la composent (revenus, montants de base, composantes, réductions) n'ont pas de montant dans l'oracle, qui ne donne que la prestation : elles sont couvertes par la comparaison de la prestation qu'elles composent, et `benefits.total` par celles de ses prestations (le total du calculateur n'est pas comparé : il n'est pas la somme de ses rangées annuelles, et le cas n'a pas d'avance de l'ACT).

| Montant de l'oracle | Lignes du cas | Oracle | Feuille | Écart |
|---|---|---|---|---|
| Allocation canadienne pour l’épicerie et les besoins essentiels, montant trimestriel × 4 | `benefits.groceries.benefit` | 679,00 $ | 679,00 $ | 0,00 $ |
| Crédit de taxe de vente de l’Ontario, montant mensuel × 12 (1) | `benefits.ontario-sales-tax.credit` | 350,40 $ | 350,48 $ | −0,08 $ |
| Crédit d’impôt de l’Ontario pour les coûts d’énergie et l’impôt foncier, montant mensuel × 12 (2) | `benefits.ontario-energy-property.credit` | 709,20 $ | 709,24 $ | −0,04 $ |
| Prestation Trillium de l’Ontario, montant mensuel × 12 (3) | `benefits.ontario-sales-tax.credit` + `benefits.ontario-energy-property.credit` | 1 059,60 $ | 1 059,72 $ | −0,12 $ |
| Montant annuel de l’AACT (avance de l’Allocation canadienne pour les travailleurs) (4) | `benefits.workers.benefit` | 600,50 $ | 1 313,55 $ | −713,05 $ |

(1) L'ARC verse le CTVO en douze versements mensuels tronqués au cent (350,48 $ ÷ 12 = 29,2066 $) : douze versements font 350,40 $.

(2) L'ARC verse le CIOCEIF en douze versements mensuels tronqués au cent (709,24 $ ÷ 12 = 59,1033 $) : douze versements font 709,20 $.

(3) L'ARC verse la Prestation Trillium en douze versements mensuels tronqués au cent (1 059,72 $ ÷ 12 = 88,3100 $) : douze versements font 1 059,60 $.

(4) Le calculateur donne l'avance de l'ACT (AACT), versée de juillet 2026 à janvier 2027 sur la déclaration de 2025 : la moitié de l'ACT qu'il estime avec les montants de 2025 de l'annexe 6 (prestation maximale de 1 633 $ et montant de base de 26 855 $ des lignes 21 et 24, aussi dans la colonne 2025 de la page d'indexation de l'ARC, capture 2026-11-24-cra-indexation-2026), au lieu de l'ACT de l'année 2026 que le cas suit (1 665 $, 27 392 $) : (1 633,00 $ − (29 735,00 $ − 26 855,00 $) × 15 %) ÷ 2 = (1 633,00 $ − 432,00 $) ÷ 2 = 600,50 $, l'oracle au cent. Une hypothèse différente de l'oracle (une avance sur les montants de l'année précédente), pas une erreur de la feuille.

## Taxes de vente

Partie ajoutée le 2026-11-26 par la tâche 3.8 : les taxes de vente que le foyer paie dans l'année sur un panier de consommation estimé, le même des deux côtés de la rivière, selon la méthode de [`docs/methods/panier.md`](../../methods/panier.md) (décision du mainteneur du 2026-11-26 : ses huit recommandations, retenues telles quelles). À Ottawa, la TVH (`sales-tax.hst`). Ses lignes sont du signe des lignes payées : `sales-tax.total` se retranche de ce qu'il reste au foyer. Elles sont celles du foyer, sans préfixe d'adulte (`data/reference-cases/README.md`, « Lignes des taxes de vente »). Aucune ne suit un formulaire : aucun formulaire du contribuable ne calcule une taxe de vente, et la méthode écrit chaque règle.

### Données et hypothèses

Les données : `data/2026/federal/household-spending.json` (préfixe `household-spending`, le panier, tâche 3.7), `data/2026/federal/sales-tax.json` (`federal-sales-tax`), `data/2026/ontario/sales-tax.json` (`ontario-sales-tax`) et `data/2026/quebec/sales-tax.json` (`quebec-sales-tax`). La colonne « Données » donne le chemin JSON de chaque valeur dans le fichier que son préfixe nomme.

- **Le revenu qui situe le foyer** (méthode, section 4) : le revenu d'emploi brut de ses adultes, 30 000,00 $, le même des deux côtés, sans ses prestations (hypothèse affichée) ; ramené en dollars de 2023 par l'IPC d'ensemble du Canada, moyenne annuelle, de 2023 (157,1) à 2025 (164,2), la dernière année complète publiée (décision 7) : `sales-tax.reference-income`, arrondi au cent.
- **La position dans les quintiles** (décision 3) : le revenu moyen de chaque quintile de l'Enquête canadienne sur le revenu (tableau 11-10-0192-01, familles économiques et personnes hors famille économique, Canada, 2023), la moyenne de ses deux déciles, en dollars de 2024, ramené en dollars de 2023 par l'IPC (157,1 ÷ 160,9), sans arrondi : 22 456,81 $, 51 650,65 $, 83 920,11 $, 129 761,28 $, 263 086,36 $ (affichés au cent). L'unité de l'ECR, la famille économique, n'est pas celle de l'EDM, le ménage (interprétation 3, méthode, section 4).
- **L'interpolation** : 28 702,80 $ se situe entre le revenu moyen du quintile inférieur (22 456,81 $) et celui du deuxième quintile (51 650,65 $) ; le poids du second est (28 702,80 $ − 22 456,81 $) ÷ (51 650,65 $ − 22 456,81 $) = 0,213949 (affiché à six décimales, jamais arrondi dans le calcul). Chaque catégorie vaut sa dépense du quintile inférieur plus 0,213949 fois l'écart jusqu'à celle du deuxième quintile (Enquête sur les dépenses des ménages de 2023, tableau 11-10-0223-01, Canada, autorité B).
- **La composition** (décision 4 (a)) : un foyer sans enfant ; les vêtements pour enfants et les jouets valent 0, et leur dépense publiée dans un quintile se retranche de leur catégorie mère (méthode, section 7, règle 2). Une cellule supprimée (`F`) reste dans sa catégorie mère, jamais estimée (règle 3).
- **Les aliments achetés au magasin** (décision 4 (b)) : seule leur part taxable entre dans le panier, les boissons gazeuses sucrées, les confiseries et les croustilles du tableau 11-10-0125-01, tous ménages du Canada : 136 $ + 119 $ + 80 $ + 64 $ + 9 $ + 123 $ = 531 $ sur 8 579 $, soit 0,061895 (interprétation 2), appliquée à la dépense de chaque quintile ; le reste est détaxé des deux côtés.
- **Ce que le panier écarte** (méthode, section 3) : le loyer, l'électricité et le chauffage, la garde, tout le transport privé, le transport en commun, les voyages, les impôts et cotisations, l'assurance-vie et les dons ; et chaque catégorie détaxée ou exonérée des deux côtés (méthode, section 6), dont les primes d'assurance et l'immatriculation des véhicules récréatifs, retranchées de leur catégorie mère.
- **Les traitements** (méthode, section 6) : au taux général, la TVH de 13 % à Ottawa, la TPS de 5 % et la TVQ de 9,975 % à Gatineau ; les vêtements pour enfants, avec la remise de la partie provinciale de 8 % de la TVH à Ottawa (5 %), et la TPS et la TVQ à Gatineau ; les livres, avec la même remise à Ottawa, et la TPS seule à Gatineau (la TVQ ne s'y applique pas) ; les autres articles en papier (le papier hygiénique et les mouchoirs), sans TVQ à partir du 15 juillet 2026 : la TVQ s'y applique 195 jours sur 365 (du 1er janvier au 14 juillet).
- **Ce que la méthode suppose** (section 8, hypothèses du poste) : le panier d'un ménage moyen du Canada au même revenu, le même des deux côtés, tout acheté dans la province de résidence ; les dépenses de 2023 indexées par l'IPC d'ensemble, en dollars de 2025.
- **Arrondi** : le revenu de référence arrondi au cent ; chaque catégorie, interpolée sans arrondi ; chaque ligne du panier, la somme exacte des catégories de son traitement en dollars de 2023, multipliée par l'IPC (164,2 ÷ 157,1) et arrondie une fois au cent, la moitié vers le haut ; chaque taxe sur les lignes arrondies du panier, arrondie une fois au cent sur l'année (méthode, section 7, règle 5). Une vraie caisse arrondit la taxe de chaque achat : l'écart se compte en cents.

### Le panier

La dépense de chaque catégorie retenue dans les deux quintiles qui encadrent le foyer, puis celle du foyer, interpolée au poids 0,213949, en dollars de 2023 (affichée au cent) :

| Catégorie de l'EDM | Traitement | Quintile inférieur | Deuxième quintile | Dépense du foyer (dollars de 2023) |
|---|---|---|---|---|
| Part taxable des aliments achetés au magasin (`taxableStoreFood`) | au taux général | 5 581 $ × 0,061895 | 7 181 $ × 0,061895 | 366,63 $ |
| Aliments achetés au restaurant (`restaurantFood`) | au taux général | 1 587 $ | 2 402 $ | 1 761,37 $ |
| Communications (`communications`) | au taux général | 2 162 $ | 2 967 $ | 2 334,23 $ |
| Aide domestique et autres services d'entretien ménager (sauf les services de garde) (`domesticHelp`) | au taux général | 72 $ | 91 $ | 76,07 $ |
| Dépenses pour les animaux domestiques (`pets`) | au taux général | 371 $ | 551 $ | 409,51 $ |
| Produits et équipement de nettoyage (`cleaningProducts`) | au taux général | 159 $ | 251 $ | 178,68 $ |
| Papeterie (sauf les fournitures scolaires) (`stationery`) | au taux général | 44 $ | 72 $ | 49,99 $ |
| Autres articles en papier (`otherPaperArticles`) | autres articles en papier | 170 $ | 198 $ | 175,99 $ |
| Articles en plastique et en aluminium (`plasticAndFoilArticles`) | au taux général | 42 $ | 54 $ | 44,57 $ |
| Fournitures et services de jardinage (`gardening`) | au taux général | 228 $ | 304 $ | 244,26 $ |
| Autres accessoires pour la maison (`otherHouseAccessories`) | au taux général | 88 $ | 109 $ | 92,49 $ |
| Ameublement et équipement ménagers (`furnishingsAndEquipment`) | au taux général | 1 721 $ | 2 404 $ | 1 867,13 $ |
| Vêtements et accessoires (`clothingAndAccessories`) | au taux général | 1 315 $ − 82 $ = 1 233 $ | 2 076 $ − 203 $ = 1 873 $ | 1 369,93 $ |
| Vêtements pour enfants (enfants âgés de moins de 14 ans) (`childrensClothing`) | vêtements pour enfants | 0 (foyer sans enfant) | 0 (foyer sans enfant) | 0,00 $ |
| Taxi (inclut les pourboires) (`taxi`) | au taux général | 65 $ | 72 $ | 66,50 $ |
| Autres moyens de transport locaux (`otherLocalTransport`) | au taux général | 20 $ | 27 $ | 21,50 $ |
| Services de transport entre particuliers (`ridesharing`) | au taux général | 47 $ | 71 $ | 52,13 $ |
| Services de déménagement et d'entreposage (`moving`) | au taux général | 61 $ | 69 $ | 62,71 $ |
| Médicaments, produits pharmaceutiques, articles et équipement pour soins de santé sans ordonnance (`nonPrescriptionHealthProducts`) | au taux général | 410 $ | 642 $ | 459,64 $ |
| Soins personnels (`personalCare`) | au taux général | 859 $ | 1 382 $ | 970,90 $ |
| Matériel de loisirs et services connexes (`recreationEquipment`) | au taux général | 563 $ − 28 $ = 535 $ | 1 072 $ | 649,89 $ |
| Jouets pour enfants (`toys`) | au taux général | 0 (foyer sans enfant) | supprimée (F) : dans la catégorie mère | 0,00 $ |
| Matériel et services de divertissement au foyer (`homeEntertainment`) | au taux général | 155 $ | 236 $ | 172,33 $ |
| Divertissement (`entertainment`) | au taux général | 610 $ | 698 $ | 628,83 $ |
| Fréquentation d'établissements récréatifs et frais pour autres activités récréatives (`recreationFacilities`) | au taux général | 113 $ | 257 $ | 143,81 $ |
| Autres services récréatifs (`otherRecreationServices`) | au taux général | 28 $ | 61 $ | 35,06 $ |
| Véhicules récréatifs et services connexes (`recreationalVehicles`) | au taux général | 299 $ − 19 $ = 280 $ | 486 $ − 40 $ − 16 $ = 430 $ | 312,09 $ |
| Cours et leçons d’intérêt personnel (sauf les cours de conduite) (`personalInterestCourses`) | au taux général | 33 $ | 97 $ | 46,69 $ |
| Manuels et fournitures scolaires (`textbooksAndSupplies`) | au taux général | 39 $ | 81 $ | 47,99 $ |
| Matériel de lecture et autres imprimés (`readingMaterials`) | au taux général | 127 $ − 63 $ = 64 $ | 137 $ − 71 $ = 66 $ | 64,43 $ |
| Livres et livres numériques (sauf les manuels scolaires) (`books`) | livres | 63 $ | 71 $ | 64,71 $ |
| Produits de tabac, boissons alcoolisées et cannabis pour usage non-thérapeutique (`tobaccoAlcoholCannabis`) | au taux général | 1 049 $ | 1 569 $ | 1 160,25 $ |
| Honoraires d'avocat et de notaire non reliés au logement (`legalFees`) | au taux général | 68 $ | 115 $ | 78,06 $ |
| Contributions et cotisations à des clubs sociaux et d'autres organisations (`socialClubs`) | au taux général | 22 $ | 27 $ | 23,07 $ |
| Services funéraires (`funeralServices`) | au taux général | 140 $ | 208 $ | 154,55 $ |
| Adhésion aux magasins de gros/magasins de détails (`warehouseMemberships`) | au taux général | 48 $ | 90 $ | 56,99 $ |

### Lignes

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `sales-tax.reference-income` | Revenu du foyer qui situe son panier, en dollars de 2023 | aucun : méthode du panier (`docs/methods/panier.md`) | 30 000,00 $ × 157,1 ÷ 164,2 = 28 702,80 $, arrondi à 28 702,80 $ | `household-spending $.consumerPriceIndex[0].index`, `household-spending $.consumerPriceIndex[2].index` | 28 702,80 $ |
| `sales-tax.basket.general` | Panier au taux général des deux côtés | aucun : méthode du panier (`docs/methods/panier.md`) | somme des 33 catégories de ce traitement du tableau du panier, 14 002,25 $ (dollars de 2023) × 164,2 ÷ 157,1 = 14 635,07 $, arrondi à 14 635,07 $ | `household-spending` : `$.consumerPriceIndex[0].index`, `$.consumerPriceIndex[1].index`, `$.consumerPriceIndex[2].index`, `$.incomeDeciles[0].meanIncome`, `$.incomeDeciles[1].meanIncome`, `$.incomeDeciles[2].meanIncome`, `$.incomeDeciles[3].meanIncome`, `$.quintiles[0]` et `$.quintiles[1]` (chaque catégorie de ce traitement dans le tableau du panier), `$.storeFood.total` et ses six catégories taxables ; `federal-sales-tax $.taxableStoreFood` (ses six catégories) | 14 635,07 $ |
| `sales-tax.basket.childrens-clothing` | Vêtements pour enfants du panier | aucun : méthode du panier (`docs/methods/panier.md`) | la catégorie de ce traitement du tableau du panier, 0,00 $ (dollars de 2023) × 164,2 ÷ 157,1 = 0,00 $, arrondi à 0,00 $ | aucune : foyer sans enfant, catégorie à 0 | 0,00 $ |
| `sales-tax.basket.books` | Livres du panier | aucun : méthode du panier (`docs/methods/panier.md`) | la catégorie de ce traitement du tableau du panier, 64,71 $ (dollars de 2023) × 164,2 ÷ 157,1 = 67,64 $, arrondi à 67,64 $ | `household-spending` : `$.consumerPriceIndex[0].index`, `$.consumerPriceIndex[1].index`, `$.consumerPriceIndex[2].index`, `$.incomeDeciles[0].meanIncome`, `$.incomeDeciles[1].meanIncome`, `$.incomeDeciles[2].meanIncome`, `$.incomeDeciles[3].meanIncome`, `$.quintiles[0]` et `$.quintiles[1]` (chaque catégorie de ce traitement dans le tableau du panier) | 67,64 $ |
| `sales-tax.basket.other-paper-articles` | Autres articles en papier du panier | aucun : méthode du panier (`docs/methods/panier.md`) | la catégorie de ce traitement du tableau du panier, 175,99 $ (dollars de 2023) × 164,2 ÷ 157,1 = 183,94 $, arrondi à 183,94 $ | `household-spending` : `$.consumerPriceIndex[0].index`, `$.consumerPriceIndex[1].index`, `$.consumerPriceIndex[2].index`, `$.incomeDeciles[0].meanIncome`, `$.incomeDeciles[1].meanIncome`, `$.incomeDeciles[2].meanIncome`, `$.incomeDeciles[3].meanIncome`, `$.quintiles[0]` et `$.quintiles[1]` (chaque catégorie de ce traitement dans le tableau du panier) | 183,94 $ |
| `sales-tax.basket.total` | Panier taxable d'au moins un côté, en dollars de 2025 | aucun : somme propre au simulateur | 14 635,07 $ + 0,00 $ + 67,64 $ + 183,94 $ = 14 886,65 $ | aucune : lignes précédentes | 14 886,65 $ |
| `sales-tax.hst` | TVH sur le panier, remises de l'Ontario déduites | aucun : taux de l'ARC et remises au point de vente de l'Ontario | (14 635,07 $ + 183,94 $ = 14 819,01 $) × 0,13 + (0,00 $ + 67,64 $ = 67,64 $) × (0,13 − 0,08 = 0,05) = 1 929,8533 $, arrondi à 1 929,85 $ | `ontario-sales-tax $.hstRate`, `ontario-sales-tax $.pointOfSaleRebates.books`, `ontario-sales-tax $.pointOfSaleRebates.childrensClothing` | 1 929,85 $ |
| `sales-tax.total` | Taxes de vente de l'année | aucun : somme propre au simulateur | `sales-tax.hst` 1 929,85 $ | aucune : lignes précédentes | 1 929,85 $ |

### Relevés d'oracle des taxes de vente

Aucune ligne des taxes de vente n'a d'oracle, et chacune se vérifie par cette feuille, la méthode et les citations de ses données :

- **Le panier** : aucun calculateur officiel ne donne le panier d'un foyer ; Statistique Canada publie les dépenses moyennes par quintile et par type de ménage (tableaux cités), et chaque ligne du panier en découle par les règles de la section 7 de la méthode, que le tableau du panier montre catégorie par catégorie.
- **Les taxes** : aucun calculateur officiel ne calcule les taxes d'un panier, ni ne connaît les catégories détaxées, les remises au point de vente de l'Ontario ou les mesures propres à la TVQ. La calculatrice de la TPS/TVH de l'ARC (source `arc-taux-tps-tvh`, la page même dont le tableau des taux est cité, capture `2026-11-26-arc-taux-tps-tvh`) ne fait que multiplier un montant saisi par le taux d'une province : la relever sur les lignes du panier comparerait le produit d'un taux cité par un montant de cette feuille à lui-même, sans rien vérifier de la méthode ; elle n'est pas relevée.
- **La confiance** : le panier est d'autorité B, mais sa construction (la répartition de l'ECR pour l'EDM, la correspondance des catégories) est une interprétation 3 : ses lignes restent « À confirmer » jusqu'à la contre-vérification du mainteneur (méthode, « Ce qui reste à confirmer »).
