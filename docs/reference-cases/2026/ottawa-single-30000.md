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
