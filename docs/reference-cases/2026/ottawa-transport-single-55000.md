# Cas de référence 2026 : personne seule à Ottawa, 55 000 $, employeur de sa rive, en transport en commun trois jours par semaine, logement d'une chambre à la moyenne de la ville, chauffage compris

Feuille de calcul du cas `ottawa-transport-single-55000`, écrite à la main avant le code (`docs/architecture.md`, D5). Ses valeurs attendues sont dans [`data/reference-cases/2026/ottawa-transport-single-55000.json`](../../../data/reference-cases/2026/ottawa-transport-single-55000.json), statut `captured` (relevées par un agent, à contre-vérifier par le mainteneur). Le format des cas, les lignes du transport et les identifiants de ligne sont dans [`data/reference-cases/README.md`](../../../data/reference-cases/README.md). Tâche 4.1 de `docs/product/roadmap.md`.

## Foyer

Résident d'Ottawa, moins de 65 ans, seul (célibataire au 31 décembre, vit seul), sans enfant, locataire d'un logement d'une chambre à la moyenne de la ville d'Ottawa (« Ottawa (CV) » de la SCHL), au loyer de 1 597 $ par mois, chauffage compris (le chauffage des locaux et de l'eau), un seul revenu d'emploi de 55 000,00 $ d'un employeur de l'Ontario pour lequel il travaille à Ottawa toute l'année, sans auto, qui va à son bureau d'Ottawa en transport en commun trois jours par semaine et télétravaille les deux autres, aucune autre déduction ni aucun autre crédit.

Cas du transport de la tâche 4.1, le côté « sur sa rive » du foyer type `navetteur` (le côté Ottawa : un employeur à Ottawa, l'adulte sur sa rive ; le côté Gatineau en est `gatineau-transport-commuter-55000`) (feuille de route, phase 4, « Avant de créer les tâches ») : le foyer de [`ottawa-housing-single-city-average-55000`](ottawa-housing-single-city-average-55000.md), dans le même logement, dont l'employeur est de son côté (`workplace` `ottawa`), qui va au bureau en transport en commun (`household.adults[0].transit`) et n'a pas d'auto (`household.cars` vide). Ce cas reprend ligne à ligne toutes les lignes de `ottawa-housing-single-city-average-55000`, avec leurs formulaires et leurs calculs : l'impôt, les cotisations et les prestations de [`ottawa-single-55000`](ottawa-single-55000.md), dont le CIOCEIF au loyer du logement, le logement et les taxes de vente ; les jours de télétravail n'en changent aucune (complément de D5). Il ajoute les lignes du transport en commun (section « Transport en commun », à la fin), dont le bureau est de son côté de la rivière, un chemin du calcul que ni [`ottawa-transport-commuter-55000`](ottawa-transport-commuter-55000.md) ni aucun autre cas ne couvre. Ses relevés d'oracle sont pris à nouveau sur ce cas, par les mêmes parcours, le 2026-11-27 (le CDRP, TaxTips.ca et le calculateur de prestations de l'ARC, au loyer du logement) : leurs montants sont ceux des relevés de `ottawa-housing-single-city-average-55000`, au cent près, et leurs écarts et leurs explications aussi.

*Partie reprise telle quelle de la feuille de [`ottawa-housing-single-city-average-55000`](ottawa-housing-single-city-average-55000.md) (formulaires, hypothèses, impôt, cotisations, prestations, logement, taxes de vente et leurs relevés d'oracle), sous les captures prises sur ce cas.*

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

- **Retenues exactes.** L'employeur a retenu exactement les cotisations requises : case 16 du T4 3 064,25 $ (`cpp.base` plus `cpp.first-enhancement`), case 16A 0,00 $, case 18 896,50 $. L'annexe 8 donne alors un résultat nul à sa ligne 24 et passe par la partie 3b. Sa ligne 9 (3 064,25 $ × 83,1933 % = 2 549,25069525, arrondi à 2 549,25 $) redonne au cent la cotisation de base requise de la ligne 11 (2 549,25 $) : la ligne 16 est nulle, et les lignes 30800 et 22215 reprennent les cotisations requises des lignes 11, 12 et 22. Aucun paiement en trop (lignes 44800 et 45000 nulles).
- **Traitement fiscal du RPC** (interprétation 3 dans `data/`, `$.cpp.taxTreatment`) : la cotisation de base donne le crédit (ligne 30800 de la T1, 58240 de l'ON428), le premier et le deuxième supplément se déduisent (ligne 22215). C'est la forme de l'annexe 8 de 2025 (taux de 4,95 %, 1 % et 4 % des lignes 11, 12 et 22).
- **Numéros de ligne.** Les numéros de 2025 sont supposés inchangés en 2026. Les montants imprimés sur les formulaires de 2025 (16 129 $, 1 471 $, 12 747 $, 5 710 $, 7 307 $, 294 $, les constantes des colonnes) sont remplacés par ceux de 2026 de `data/`.
- **Crédit d'impôt compensatoire (ligne 34990).** Aucun paramètre de 2026 dans `data/`. En 2025, la feuille de travail fédérale le calcule sur l'excédent de la ligne 33800 sur l'impôt de la première tranche (8 319,38 $) : il est nul dès que la ligne 33800 est sous cet impôt. Ici, la ligne 33800 vaut 2 995,83 $, sous l'impôt de 2026 de la première tranche (8 193,22 $) : la feuille le prend nul, en supposant la même forme en 2026.
- **Réduction de l'impôt de l'Ontario.** La réduction de base de 2026 (300 $, `$.taxReduction.basicAmount`) remplace les 294 $ imprimés sur l'ON428 de 2025 (ligne 74) ; la ligne 78 la multiplie par 2 (`$.taxReduction.multiplier`).
- **Ordre de la réduction, du CIPFR et de la contribution-santé** : celui de l'ON428 de 2025, comme le demandait la tâche 1.7. La réduction (ligne 80) s'applique à l'impôt de base plus la surtaxe (ligne 73), puis le CIPFR (ligne 85) à ce qui reste (ligne 84), sans que le résultat devienne négatif (ligne 86), puis la contribution-santé s'ajoute (ligne 89), sans être réduite par l'un ni l'autre.
- **CIPFR.** Une personne seule remplit la partie A de l'ON428-A, sur le seuil individuel (`$.lowIncomeTaxCredit.individualThreshold`) : le seuil familial (`familyThreshold`) ne sert pas. Le revenu d'emploi de la ligne 3 est la ligne 10100 (la ligne 10400 est nulle).
- **Contribution-santé.** La grille de la ligne 89 de l'ON428 de 2025 et la formule V2 du T4127 de 2026 (page 23) donnent les mêmes paliers : les paliers de `data/` (`$.healthPremium`) sont ceux du T4127.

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
| `federal.employment-income` | Revenus d'emploi | T1, 10100 | revenu d'emploi brut du foyer, case 14 du T4 : 55 000,00 $ | aucune : lignes précédentes | 55 000,00 $ |
| `federal.cpp-enhanced-deduction` | Déduction pour les cotisations bonifiées au RPC | T1, 22215 | `cpp.first-enhancement` 515,00 $ + `cpp.second-enhancement` 0,00 $ = 515,00 $ (annexe 8, partie 3b : ligne 48 = ligne 43, qui reprend la ligne 12, + ligne 47, qui reprend la ligne 22) | `payroll $.cpp.taxTreatment.deductionRate`, `payroll $.cpp.taxTreatment.secondEnhancementDeductedShare` | 515,00 $ |
| `federal.net-income` | Revenu net | T1, 23600 | 55 000,00 $ − 515,00 $ = 54 485,00 $ (aucune autre déduction, ligne 23500 nulle) | aucune : lignes précédentes | 54 485,00 $ |
| `federal.taxable-income` | Revenu imposable | T1, 26000 | ligne 23600, aucune déduction de l'étape 4 : 54 485,00 $ | aucune : lignes précédentes | 54 485,00 $ |
| `federal.tax-on-taxable-income` | Impôt fédéral sur le revenu imposable | T1, étape 5, partie A, ligne 76 (puis 40400) | 54 485,00 $ × 0,14 = 7 627,90 $ | `federal $.brackets[0].rate`, `federal $.brackets[0].upTo` | 7 627,90 $ |
| `federal.basic-personal-amount` | Montant personnel de base | T1, 30000 | ligne 23600 (54 485,00 $) de 181 440,00 $ ou moins : maximum 16 452,00 $ | `federal $.basicPersonalAmount.maximum`, `federal $.basicPersonalAmount.minimum`, `federal $.basicPersonalAmount.reductionStartsAbove`, `federal $.basicPersonalAmount.reductionEndsAt` | 16 452,00 $ |
| `federal.cpp-base-amount` | Cotisations de base au RPC pour les revenus d'emploi | T1, 30800 | annexe 8, partie 3b, ligne 36 = ligne 30 = ligne 15, qui reprend la ligne 11 : `cpp.base` = 2 549,25 $ | `payroll $.cpp.taxTreatment.creditRate` | 2 549,25 $ |
| `federal.ei-premium-amount` | Cotisations à l'assurance-emploi | T1, 31200 | case 18 du T4 : `ei.premium` = 896,50 $ | aucune : lignes précédentes | 896,50 $ |
| `federal.canada-employment-amount` | Montant canadien pour emploi | T1, 31260 | le moins élevé de 1 501,00 $ et de la ligne 10100 (55 000,00 $) = 1 501,00 $ | `federal $.canadaEmploymentAmount` | 1 501,00 $ |
| `federal.credit-amounts` | Total des montants des crédits non remboursables | T1, 33500 | 16 452,00 $ + 2 549,25 $ + 896,50 $ + 1 501,00 $ = 21 398,75 $ | aucune : lignes précédentes | 21 398,75 $ |
| `federal.non-refundable-credits` | Crédits d'impôt non remboursables fédéraux | T1, 33800 (puis 35000) | 21 398,75 $ × 0,14 = 2 995,825, arrondi à 2 995,83 $ ; lignes 34900 et 34990 nulles | `federal $.nonRefundableCreditRate` | 2 995,83 $ |
| `federal.basic-tax` | Impôt fédéral de base | T1, 42900 | 7 627,90 $ − 2 995,83 $ = 4 632,07 $ (lignes 40424 à 40427 nulles) | aucune : lignes précédentes | 4 632,07 $ |
| `federal.net-tax` | Impôt fédéral net | T1, 42000 | aucun crédit des lignes 40500 à 41800 : 4 632,07 $ | aucune : lignes précédentes | 4 632,07 $ |

## Impôt de l'Ontario

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `ontario.tax-on-taxable-income` | Impôt de l'Ontario sur le revenu imposable | ON428, partie A, ligne 8 (puis 51) | colonne 2 : constante de la ligne 7 2 721,50 $ (impôt des tranches inférieures, 53 891 × 0,0505 = 2 721,4955, au cent) + (54 485,00 $ − 53 891,00 $) × 0,0915 = 54,351, arrondi à 54,35 $ ; total 2 775,85 $ | `ontario $.brackets[0].rate`, `ontario $.brackets[0].upTo`, `ontario $.brackets[1].rate`, `ontario $.brackets[1].upTo` | 2 775,85 $ |
| `ontario.basic-personal-amount` | Montant personnel de base de l'Ontario | ON428, 58040 (ligne 9) | montant de 2026 : 12 989,00 $ | `ontario $.basicPersonalAmount` | 12 989,00 $ |
| `ontario.cpp-base-amount` | Cotisations de base au RPC | ON428, 58240 (ligne 19) | ligne 30800 de la T1 : 2 549,25 $ | `payroll $.cpp.taxTreatment.creditRate` | 2 549,25 $ |
| `ontario.ei-premium-amount` | Cotisations à l'assurance-emploi | ON428, 58300 (ligne 21) | ligne 31200 de la T1 : 896,50 $ | aucune : lignes précédentes | 896,50 $ |
| `ontario.credit-amounts` | Total des montants des crédits non remboursables de l'Ontario | ON428, 58800 (ligne 44) | 12 989,00 $ + 2 549,25 $ + 896,50 $ = 16 434,75 $ (lignes 10 à 17, 20, 22, 23 et 27 à 43 nulles) | aucune : lignes précédentes | 16 434,75 $ |
| `ontario.non-refundable-credits` | Crédits d'impôt non remboursables de l'Ontario | ON428, 58840 (ligne 46), puis 61500 (ligne 50) | 16 434,75 $ × 0,0505 = 829,954875, arrondi à 829,95 $ ; dons (lignes 47 à 49) nuls | `ontario $.nonRefundableCreditRate` | 829,95 $ |
| `ontario.basic-tax` | Impôt de l'Ontario après les crédits non remboursables | ON428, partie C, ligne 53 (puis 61, 62 et 65) | 2 775,85 $ − 829,95 $ = 1 945,90 $ (lignes 54 à 60 et 64 nulles, donc lignes 53, 61, 62 et 65 égales) | aucune : lignes précédentes | 1 945,90 $ |
| `ontario.surtax` | Surtaxe de l'Ontario | ON428, partie C, lignes 66 à 68 | ligne 65 (1 945,90 $) de 5 818,00 $ ou moins : 0,00 $ | `ontario $.surtax[0].threshold`, `ontario $.surtax[0].rate`, `ontario $.surtax[1].threshold`, `ontario $.surtax[1].rate` | 0,00 $ |
| `ontario.tax-before-reduction` | Impôt de l'Ontario avant la réduction | ON428, partie C, ligne 69 (puis 71 et 73) | 1 945,90 $ + 0,00 $ = 1 945,90 $ (lignes 70 et 72 nulles) | aucune : lignes précédentes | 1 945,90 $ |
| `ontario.tax-reduction` | Réduction de l'impôt de l'Ontario | ON428, partie C, lignes 74 à 80 | ligne 78 : 300,00 $ × 2 = 600,00 $ ; moins la ligne 73 (1 945,90 $), jamais négatif = 0,00 $ | `ontario $.taxReduction.basicAmount`, `ontario $.taxReduction.multiplier` | 0,00 $ |
| `ontario.tax-after-reduction` | Impôt de l'Ontario après la réduction | ON428, partie C, ligne 81 (puis 83 et 84) | 1 945,90 $ − 0,00 $ = 1 945,90 $ (ligne 82 nulle) | aucune : lignes précédentes | 1 945,90 $ |
| `ontario.lift.maximum` | Crédit maximal admissible (CIPFR) | ON428-A, ligne 5 (puis 14) | lignes 1 à 5 : 55 000,00 $ × 0,0505 = 2 777,50 $, maximum 875,00 $ : 875,00 $ | `ontario $.lowIncomeTaxCredit.maximum`, `ontario $.lowIncomeTaxCredit.employmentIncomeRate` | 875,00 $ |
| `ontario.lift.adjusted-net-income` | Revenu net rajusté (CIPFR) | ON428-A, ligne 13 (puis 15) | ligne 23600 (54 485,00 $), lignes 7, 8, 10 et 11 nulles : 54 485,00 $ | aucune : lignes précédentes | 54 485,00 $ |
| `ontario.lift.reduction` | Réduction du crédit selon le revenu (CIPFR) | ON428-A, partie A, ligne 19 | lignes 15 à 19 : (54 485,00 $ − 32 500,00 $), jamais négatif, × 0,05 = 1 099,25 $ | `ontario $.lowIncomeTaxCredit.individualThreshold`, `ontario $.lowIncomeTaxCredit.reductionRate` | 1 099,25 $ |
| `ontario.lift.credit` | Crédit d'impôt pour les personnes et les familles à faible revenu | ON428-A, partie A, ligne 20 (puis ON428, 62140, ligne 85) | ligne 20 : 875,00 $ − 1 099,25 $, jamais négatif = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `ontario.tax-after-lift` | Impôt de l'Ontario après le CIPFR | ON428, partie C, ligne 86 (puis 88) | ligne 86 : 1 945,90 $ − 0,00 $, jamais négatif = 1 945,90 $ (ligne 87 nulle, donc ligne 88 égale) | aucune : lignes précédentes | 1 945,90 $ |
| `ontario.health-premium` | Contribution-santé de l'Ontario | ON428, partie C, ligne 89 et sa grille | palier de plus de 48 000,00 $ : le moins élevé de 600,00 $ et de 450,00 $ + (54 485,00 $ − 48 000,00 $) × 0,25 = 2 071,25 $ : 600,00 $ | `ontario $.healthPremium[2].threshold`, `ontario $.healthPremium[2].base`, `ontario $.healthPremium[2].rate`, `ontario $.healthPremium[2].maximum` | 600,00 $ |
| `ontario.tax` | Impôt de l'Ontario | ON428, partie C, ligne 90 (puis T1, 42800) | 1 945,90 $ + 600,00 $ = 2 545,90 $ | aucune : lignes précédentes | 2 545,90 $ |

## Total

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `total.contributions` | Cotisations retenues (RPC et AE) | aucun : somme propre au simulateur | 2 549,25 $ + 515,00 $ + 0,00 $ + 896,50 $ = 3 960,75 $ | aucune : lignes précédentes | 3 960,75 $ |
| `total.income-tax` | Impôt fédéral net et impôt de l'Ontario | T1, 43500 | ligne 42000 4 632,07 $ + ligne 42800 2 545,90 $ = 7 177,97 $ (lignes 42100 à 42200 nulles) | aucune : lignes précédentes | 7 177,97 $ |
| `total.taxes-and-contributions` | Impôts et cotisations | aucun : somme propre au simulateur | 7 177,97 $ + 3 960,75 $ = 11 138,72 $ | aucune : lignes précédentes | 11 138,72 $ |

## Impôts et cotisations

Total « impôts et cotisations » : **11 138,72 $**, soit l'impôt fédéral net (4 632,07 $), l'impôt de l'Ontario (2 545,90 $) et les cotisations au RPC et à l'AE (3 960,75 $).

## Relevés d'oracle

Chaque relevé compare les montants d'un oracle aux lignes du cas (tâche 1.11, `data/reference-cases/README.md`) : le montant de l'oracle sans son signe, le montant attendu (les lignes du cas qu'il couvre) et l'écart, oracle moins feuille. Un écart d'au plus un dollar est l'arrondi de l'oracle ; chaque écart de plus d'un dollar a son explication sous le tableau.

### Calculateur en direct de retenues sur la paie de l'ARC

Calculateur en direct de retenues sur la paie de l'ARC (`cra-cdrp`, autorité A, version du 2026-10-28 affichée sur ses pages), capture `2026-11-27-cra-cdrp-ottawa-transport-single-55000`, prise par le parcours `cra-pdoc` de `tools/capture`. Le CDRP n'a pas de période de paie annuelle (dix paies par an au moins) et son mode « Vérifier les cotisations au RPC et à l'AE » ne couvre que 2025 : le parcours rejoue l'année en dix paies de 5 500,00 $ (55 000,00 $ ÷ 10), datées du 15 mars au 15 décembre 2026, avec le code de demande 1 (le CDRP calcule lui-même le montant personnel de base) et, à chaque paie, les cumuls annuels des paies précédentes, puis additionne les dix retenues. Une retenue d'impôt annualise sa paie (facteur P = 10) et s'arrondit au cent à chaque paie : elle approche l'impôt de l'année, sans l'égaler.

| Montant de l'oracle | Lignes du cas | Oracle | Feuille | Écart |
|---|---|---|---|---|
| Retenue d'impôt fédéral, somme des 10 paies | `federal.net-tax` | 4 632,10 $ | 4 632,07 $ | +0,03 $ |
| Retenue d'impôt provincial, somme des 10 paies | `ontario.tax` | 2 545,40 $ | 2 545,90 $ | −0,50 $ |
| Retenues d'impôt fédéral et provincial, somme des 10 paies | `total.income-tax` | 7 177,50 $ | 7 177,97 $ | −0,47 $ |
| Cotisations au RPC (au RRQ au Québec), « Total pour ce dossier » de la paie 10 | `cpp.base` + `cpp.first-enhancement` | 3 064,30 $ | 3 064,25 $ | +0,05 $ |
| Cotisations au RPC2 (au RRQ2 au Québec), « Total pour ce dossier » de la paie 10 | `cpp.second-enhancement` | 0,00 $ | 0,00 $ | 0,00 $ |
| Retenues des cotisations supplémentaires du RPC (du RRQ au Québec), somme des 10 paies | `cpp.first-enhancement` + `cpp.second-enhancement` | 515,00 $ | 515,00 $ | 0,00 $ |
| Gains assurables, « Total pour ce dossier » de la paie 10 | `ei.insurable-earnings` | 55 000,00 $ | 55 000,00 $ | 0,00 $ |
| Cotisations à l'AE retenues, « Total pour ce dossier » de la paie 10 | `ei.premium` | 896,50 $ | 896,50 $ | 0,00 $ |
| Cotisations au RPC, au RPC2 et à l'AE, « Total pour ce dossier » de la paie 10 | `total.contributions` | 3 960,80 $ | 3 960,75 $ | +0,05 $ |

Aucun écart de plus d'un dollar.

### Calculateur de l'impôt de TaxTips.ca

Canadian Income Tax Calculator de TaxTips.ca (`taxtips-calculateur-impot-canada`, autorité C : un calculateur privé reconnu, faute d'oracle officiel complet de l'impôt de l'Ontario), capture `2026-11-27-taxtips-impot-ottawa-transport-single-55000`, prise par le parcours `taxtips-ontario` de `tools/capture` : Ontario, 2026, né en 1986, revenu d'emploi de 55 000,00 $ (case 14 du T4), sans l'Allocation canadienne pour les travailleurs. Le calculateur arrondit chaque ligne au dollar.

| Montant de l'oracle | Lignes du cas | Oracle | Feuille | Écart |
|---|---|---|---|---|
| Deduction for enhanced CPP contributions on employment income, 22215 | `federal.cpp-enhanced-deduction` | 515,00 $ | 515,00 $ | 0,00 $ |
| Federal tax before non-refundable tax credits (A), Line 40400 | `federal.tax-on-taxable-income` | 7 628,00 $ | 7 627,90 $ | +0,10 $ |
| Basic personal amount, federal, Line 30000 | `federal.basic-personal-amount` | 16 452,00 $ | 16 452,00 $ | 0,00 $ |
| CPP on employment earnings (excluding enhanced CPP), federal, Line 30800 | `federal.cpp-base-amount` | 2 549,00 $ | 2 549,25 $ | −0,25 $ |
| Employment insurance, federal, Lines 31200 | `federal.ei-premium-amount` | 897,00 $ | 896,50 $ | +0,50 $ |
| Canada employment credit amount, Line 31260 | `federal.canada-employment-amount` | 1 501,00 $ | 1 501,00 $ | 0,00 $ |
| Subtotal for non-refundable tax credits (B), federal, Line 33500 | `federal.credit-amounts` | 21 399,00 $ | 21 398,75 $ | +0,25 $ |
| Line 33800 Non-refundable tax credits, federal | `federal.non-refundable-credits` | 2 996,00 $ | 2 995,83 $ | +0,17 $ |
| Subtotal basic federal tax (zero if negative), Line 42900 | `federal.basic-tax` | 4 632,00 $ | 4 632,07 $ | −0,07 $ |
| Fed Line 42000 Net federal tax | `federal.net-tax` | 4 632,00 $ | 4 632,07 $ | −0,07 $ |
| ON tax before non-refundable tax credits (A), Line 40400 | `ontario.tax-on-taxable-income` | 2 776,00 $ | 2 775,85 $ | +0,15 $ |
| Basic personal amount, ON, Line 30000 | `ontario.basic-personal-amount` | 12 989,00 $ | 12 989,00 $ | 0,00 $ |
| CPP on employment earnings (excluding enhanced CPP), ON, Line 30800 | `ontario.cpp-base-amount` | 2 549,00 $ | 2 549,25 $ | −0,25 $ |
| Employment insurance, ON, Lines 31200 | `ontario.ei-premium-amount` | 897,00 $ | 896,50 $ | +0,50 $ |
| Subtotal for non-refundable tax credits (B), ON, Line 33500 | `ontario.credit-amounts` | 16 435,00 $ | 16 434,75 $ | +0,25 $ |
| Line 33800 Non-refundable tax credits, ON | `ontario.non-refundable-credits` | 830,00 $ | 829,95 $ | +0,05 $ |
| Tax subtotal before dividend tax credits (A) - (C), ON | `ontario.basic-tax` | 1 946,00 $ | 1 945,90 $ | +0,10 $ |
| Ontario provincial surtax | `ontario.surtax` | 0,00 $ | 0,00 $ | 0,00 $ |
| Subtotal basic ON tax (zero if negative), Line 42900 | `ontario.tax-before-reduction` | 1 946,00 $ | 1 945,90 $ | +0,10 $ |
| Tax reduction - non-refundable, can’t exceed tax prior to reduction | `ontario.tax-reduction` | 0,00 $ | 0,00 $ | 0,00 $ |
| ON low income individuals and families tax (LIFT) credit - non-refundable | `ontario.lift.credit` | 0,00 $ | 0,00 $ | 0,00 $ |
| Ontario health premium | `ontario.health-premium` | 600,00 $ | 600,00 $ | 0,00 $ |
| Provincial or territorial tax (zero if negative), Line 42800 | `ontario.tax` | 2 546,00 $ | 2 545,90 $ | +0,10 $ |
| Total federal and ON income taxes | `total.income-tax` | 7 178,00 $ | 7 177,97 $ | +0,03 $ |
| CPP & enhanced CPP paid on employment income | `cpp.base` + `cpp.first-enhancement` + `cpp.second-enhancement` | 3 064,00 $ | 3 064,25 $ | −0,25 $ |
| EI paid on employment income | `ei.premium` | 897,00 $ | 896,50 $ | +0,50 $ |
| Total taxes, clawbacks, CPP/EI premiums | `total.taxes-and-contributions` | 11 139,00 $ | 11 138,72 $ | +0,28 $ |

Aucun écart de plus d'un dollar.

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
- **Loyer** (tâche 3.4) : le foyer paie le loyer de son logement, 19 164,00 $ par an (12 × 1 597 $, `household.annualRent`, le loyer moyen de la SCHL de la section « Logement »), le même en 2025 (D6), pour son lieu principal de résidence en Ontario. Le chauffage compris ne change pas le loyer à inscrire : « Vous devez inscrire le loyer total payé pour votre résidence principale en 2025 à la case 61100. » (`cra-cioceif-questions-reponses`, capture `2026-11-26-cra-cioceif-questions-reponses`, question 10 ; interprétation 3 de la tâche 3.1, le chauffage n'étant pas nommé parmi les exclusions). Il rend la composante coûts d'énergie entière (à partir d'un loyer de 1 450 $) et laisse la composante impôts fonciers sous son plafond de 944 $ (atteint à un loyer de 47 200 $) : la même branche du calcul que le loyer de 19 164,00 $ de `ottawa-single-55000`, comme tout loyer d'Ottawa de la SCHL (de 12 084 $ à 33 888 $ par an, tâche 3.1). Un quartier au loyer en dessous de la moyenne n'y change donc rien non plus : aucun cas de plus (tâche 3.4).
- **CTVO et CIOCEIF** (la Prestation Trillium) : moins de 64 ans, une personne seule sans enfants (seuil individuel), locataire d'un logement ordinaire, hors du Nord de l'Ontario (aucun crédit pour les coûts d'énergie dans le Nord), hors d'une résidence étudiante et d'un foyer de soins de longue durée, sans impôt foncier ni coût d'énergie sur une réserve.

### Prestations

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `benefits.adjusted-family-net-income` | Revenu familial net rajusté des prestations de l'ARC | aucun : revenu net de la T1 | T1, ligne 23600 : `federal.net-income` = 54 485,00 $ | aucune | 54 485,00 $ |
| `benefits.groceries.base-amount` | Montants de base de l'ACEBE | aucun : calcul de l'ARC | 445,00 $ (personne admissible) | `federal-benefits $.groceriesAndEssentialsBenefit.adultAmount` | 445,00 $ |
| `benefits.groceries.single-supplement` | Supplément pour personne seule de l'ACEBE | aucun : calcul de l'ARC | le moins élevé de 234,00 $ et de (54 485,00 $ − 11 564,00 $) × 2 % = 858,42 $ : 234,00 $ | `federal-benefits $.groceriesAndEssentialsBenefit.singleSupplement.maximum`, `federal-benefits $.groceriesAndEssentialsBenefit.singleSupplement.phaseInThreshold`, `federal-benefits $.groceriesAndEssentialsBenefit.singleSupplement.phaseInRate` | 234,00 $ |
| `benefits.groceries.reduction` | Réduction de l'ACEBE selon le revenu familial net rajusté | aucun : calcul de l'ARC | (54 485,00 $ − 46 432,00 $, nul si négatif) × 5 % = 402,65 $ | `federal-benefits $.groceriesAndEssentialsBenefit.reductionThreshold`, `federal-benefits $.groceriesAndEssentialsBenefit.reductionRate` | 402,65 $ |
| `benefits.groceries.benefit` | Allocation canadienne pour l'épicerie et les besoins essentiels (ACEBE) | aucun : calcul de l'ARC | 445,00 $ + 234,00 $ − 402,65 $, nul si négatif = 276,35 $ | aucune | 276,35 $ |
| `benefits.workers.working-income` | Revenu de travail familial de l'ACT | Annexe 6, étape 1, partie A, ligne 6 (puis ligne 16) | ligne 5 (revenu d'emploi) : 55 000,00 $ | aucune | 55 000,00 $ |
| `benefits.workers.adjusted-net-income` | Revenu familial net rajusté de l'ACT | Annexe 6, étape 1, partie B, ligne 15 (puis ligne 23) | ligne 12, `federal.net-income` : 54 485,00 $ | aucune | 54 485,00 $ |
| `benefits.workers.phase-in` | ACT de base avant la réduction | Annexe 6, étape 2, lignes 16 à 22 | (55 000,00 $ − 3 000,00 $) × 27 % = 14 040,00 $, au plus 1 665,00 $ : 1 665,00 $ | `federal-benefits $.canadaWorkersBenefit.workingIncomeThreshold`, `federal-benefits $.canadaWorkersBenefit.phaseInRate`, `federal-benefits $.canadaWorkersBenefit.single.maximum` | 1 665,00 $ |
| `benefits.workers.reduction` | Réduction de l'ACT selon le revenu familial net rajusté | Annexe 6, étape 2, lignes 23 à 27 | (54 485,00 $ − 27 392,00 $, nul si négatif) × 15 % = 4 063,95 $ | `federal-benefits $.canadaWorkersBenefit.single.reductionThreshold`, `federal-benefits $.canadaWorkersBenefit.reductionRate` | 4 063,95 $ |
| `benefits.workers.benefit` | Allocation canadienne pour les travailleurs (ACT de base) | Annexe 6, étape 2, ligne 28 (puis T1, ligne 45300) | 1 665,00 $ − 4 063,95 $, nul si négatif = 0,00 $ | aucune | 0,00 $ |
| `benefits.ontario-sales-tax.base-amount` | Crédit de taxe de vente de l'Ontario avant la réduction | aucun : calcul de l'ARC pour l'Ontario | 378,00 $ × 1 adulte = 378,00 $ | `ontario-benefits $.salesTaxCredit.amountPerPerson` | 378,00 $ |
| `benefits.ontario-sales-tax.reduction` | Réduction du CTVO selon le revenu | aucun : calcul de l'ARC pour l'Ontario | (`benefits.adjusted-family-net-income` 54 485,00 $ − 29 047,00 $, nul si négatif) × 4 % = 1 017,52 $ | `ontario-benefits $.salesTaxCredit.singleReductionThreshold`, `ontario-benefits $.salesTaxCredit.reductionRate` | 1 017,52 $ |
| `benefits.ontario-sales-tax.credit` | Crédit de taxe de vente de l'Ontario (CTVO) | aucun : calcul de l'ARC pour l'Ontario | 378,00 $ − 1 017,52 $, nul si négatif = 0,00 $ | aucune | 0,00 $ |
| `benefits.ontario-energy-property.occupancy-cost` | Coût d'habitation du CIOCEIF | Feuille du CIOCEIF, étape 1 | loyer de 2025 (`household.annualRent`, le loyer du logement, pris égal à celui de 2026, D6) 19 164,00 $ × 20 % = 3 832,80 $ | `ontario-benefits $.energyAndPropertyTaxCredit.rentOccupancyCostRate` | 3 832,80 $ |
| `benefits.ontario-energy-property.energy-component` | Composante coûts d'énergie du CIOCEIF | Feuille du CIOCEIF, étape 2 | le moins élevé de 3 832,80 $ et de 290,00 $ : 290,00 $ | `ontario-benefits $.energyAndPropertyTaxCredit.energyComponentMaximum` | 290,00 $ |
| `benefits.ontario-energy-property.property-tax-component` | Composante impôts fonciers du CIOCEIF | Feuille du CIOCEIF, étape 3 | A = 3 832,80 $ × 10 % = 383,28 $ ; B, le moins élevé de A et de 944,00 $ : 383,28 $ ; C = B + 73,00 $ = 456,28 $ ; le moins élevé de C et de 3 832,80 $ : 456,28 $ | `ontario-benefits $.energyAndPropertyTaxCredit.propertyTaxComponent.occupancyCostRate`, `ontario-benefits $.energyAndPropertyTaxCredit.propertyTaxComponent.occupancyCostRateMaximum`, `ontario-benefits $.energyAndPropertyTaxCredit.propertyTaxComponent.baseAmount` | 456,28 $ |
| `benefits.ontario-energy-property.reduction` | Réduction du CIOCEIF selon le revenu | Feuille du CIOCEIF, étape 4, lignes B et C | (`benefits.adjusted-family-net-income` 54 485,00 $ − 29 047,00 $, nul si négatif) × 2 % = 508,76 $ | `ontario-benefits $.energyAndPropertyTaxCredit.singleReductionThreshold`, `ontario-benefits $.energyAndPropertyTaxCredit.reductionRate` | 508,76 $ |
| `benefits.ontario-energy-property.credit` | Crédit d'impôt de l'Ontario pour les coûts d'énergie et les impôts fonciers (CIOCEIF) | Feuille du CIOCEIF, étape 4, ligne D | 290,00 $ + 456,28 $ − 508,76 $, nul si négatif = 237,52 $ | aucune | 237,52 $ |
| `benefits.total` | Allocations et crédits remboursables reçus | aucun : somme propre au simulateur | `benefits.groceries.benefit` + `benefits.workers.benefit` + `benefits.ontario-sales-tax.credit` + `benefits.ontario-energy-property.credit` = 276,35 $ + 0,00 $ + 0,00 $ + 237,52 $ = 513,87 $ | aucune | 513,87 $ |
### Relevés d'oracle des prestations

Calculateur de prestations pour enfants et familles de l'ARC (`cra-calculateur-prestations-enfants-familles`, autorité A, version du 2026-10-17 affichée sur ses pages), capture `2026-11-27-cra-cfbc-ottawa-transport-single-55000`, prise par le parcours `cra-cfbc` de `tools/capture` : année de base 2025 (versements de juillet 2026 à juin 2027), résident du Canada en Ontario, célibataire, sans enfant, né le 1er janvier 1986, sans supplément pour personnes handicapées, le revenu net de la ligne `federal.net-income` et le revenu d'emploi comme revenu de travail, le loyer de 19 164,00 $, sans impôt foncier, hors du Nord de l'Ontario et d'une résidence étudiante. Le parcours écrit la somme des versements de la période à côté de chaque montant affiché (quatre trimestres de l'ACEBE, douze mois de la Prestation Trillium) ; un montant que le calculateur n'affiche pas vaut zéro.

Chaque prestation a sa comparaison. Les lignes qui la composent (revenus, montants de base, composantes, réductions) n'ont pas de montant dans l'oracle, qui ne donne que la prestation : elles sont couvertes par la comparaison de la prestation qu'elles composent, et `benefits.total` par celles de ses prestations (le total du calculateur n'est pas comparé : il n'est pas la somme de ses rangées annuelles, et le cas n'a pas d'avance de l'ACT).

| Montant de l'oracle | Lignes du cas | Oracle | Feuille | Écart |
|---|---|---|---|---|
| Allocation canadienne pour l’épicerie et les besoins essentiels, montant trimestriel × 4 (1) | `benefits.groceries.benefit` | 276,32 $ | 276,35 $ | −0,03 $ |
| Crédit de taxe de vente de l’Ontario, montant mensuel × 12 | `benefits.ontario-sales-tax.credit` | 0,00 $ | 0,00 $ | 0,00 $ |
| Crédit d’impôt de l’Ontario pour les coûts d’énergie et l’impôt foncier, montant mensuel × 12 (2) | `benefits.ontario-energy-property.credit` | 237,48 $ | 237,52 $ | −0,04 $ |
| Prestation Trillium de l’Ontario, montant mensuel × 12 (3) | `benefits.ontario-sales-tax.credit` + `benefits.ontario-energy-property.credit` | 237,48 $ | 237,52 $ | −0,04 $ |
| Montant annuel de l’AACT (avance de l’Allocation canadienne pour les travailleurs) | `benefits.workers.benefit` | 0,00 $ | 0,00 $ | 0,00 $ |

(1) L'ARC verse l'ACEBE en quatre versements trimestriels tronqués au cent (276,35 $ ÷ 4 = 69,0875 $, versé 69,08 $) : quatre versements font 276,32 $, 0,03 $ de moins que la feuille.

(2) L'ARC verse le CIOCEIF en douze versements mensuels tronqués au cent (237,52 $ ÷ 12 = 19,7933 $) : douze versements font 237,48 $.

(3) L'ARC verse la Prestation Trillium en douze versements mensuels tronqués au cent (237,52 $ ÷ 12 = 19,7933 $) : douze versements font 237,48 $.

## Logement

Partie ajoutée le 2026-11-26 par la tâche 3.4 : ce que le logement loué du foyer lui coûte dans l'année civile 2026, en deux postes, le loyer (`housing.rent`) et l'électricité et le chauffage (`housing.energy`, la somme des factures de l'année, taxes comprises). Ses lignes sont du signe des lignes payées : elles se retranchent de ce qu'il reste au foyer. Elles sont celles du foyer, sans préfixe d'adulte (`data/reference-cases/README.md`, « Lignes du logement »). Aucune ne suit un formulaire : chacune suit le tarif ou la source que sa colonne « Formulaire » nomme.

### Données et hypothèses

Les données : `data/2026/ottawa/rent.json` (préfixe `rent`), `data/2026/ottawa/electricity.json` (`electricity`), `data/2026/ottawa/energy-use.json` (`energy-use`) et `data/2026/ontario/sales-tax.json` (`ontario-sales-tax`), tâches 3.2 et 3.3. La colonne « Données » donne le chemin JSON de chaque valeur dans le fichier que son préfixe nomme.

- **Le loyer** (décision du mainteneur du 2026-11-26, tâche 3.1) : le loyer mensuel moyen d'octobre 2025 de l'Enquête sur les logements locatifs de la SCHL (autorité B, interprétation 1), de la moyenne de la ville (`cityAverage`), pour un logement de une chambre, 1 597 $, de cote « a » (« Ottawa (CV) 1 332 a 1 597 a », source `schl-loyers-subdivisions-ottawa`, capture `2026-11-26-schl-loyers-subdivisions-ottawa`). C'est un prix courant : sa citation vaut jusqu'au 2026-12-31 (`validUntil`). Il mesure le loyer de tous les logements loués des immeubles locatifs privés de trois logements ou plus, en dessous du loyer qu'un nouvel arrivant trouve affiché, et ne change pas selon que le chauffage est compris (la SCHL ne fait aucun rajustement, tâche 3.1). Le loyer annuel est 12 fois le loyer mensuel, `household.annualRent`, le même en 2025 (D6 : l'enquête d'octobre 2025 mesure d'ailleurs des loyers de 2025).
- **Pas d'oracle pour le loyer** : aucun calculateur ne donne le loyer d'un quartier. Sa ligne se vérifie par cette feuille et sa citation : la ligne du tableau de la SCHL citée finit par le loyer, que le test des données (`RentTables`) rapproche du texte de la capture.
- **Chauffage compris** (décision du mainteneur du 2026-11-26, tâche 3.3, décision 2) : le loyer comprend le chauffage des locaux et de l'eau, la chaudière de l'immeuble. Le foyer ne paie que l'électricité de ses appareils ménagers, de son éclairage et de sa climatisation.
- **La consommation** (décision du mainteneur du 2026-11-26, tâche 3.3, décision 1) : celle d'un appartement moyen de la province en 2023, toutes sources d'énergie, par utilisation finale (RNCan, Base de données complète sur la consommation d'énergie, autorité B, interprétation 2), la même pour tout nombre de chambres. Aucune source ne la donne par nombre de chambres, ni pour les seuls logements loués, ni pour la ville : le logement de ce cas consomme comme l'appartement moyen, quel que soit son nombre de chambres, et l'hypothèse du poste le dira. Un kWh vaut 3,6 MJ, donc 1 GJ vaut 1 000 ÷ 3,6 kWh ; un m³ de gaz vaut 39,08 MJ (`natural-gas $.heatingValueMegajoulesPerCubicMetre`, le pouvoir calorifique que la CEO prend). La consommation n'est jamais arrondie : seuls les montants le sont.
- **La répartition dans l'année** (interprétation 3, à confirmer) : la consommation de l'année se répartit uniformément, un douzième par mois pour les paliers mensuels d'Hydro Ottawa, comme la tâche 3.3 le proposait ; aucune source citée ne donne la part de chaque mois. Le chauffage se consomme surtout l'hiver : chaque mois reste ici sous le seuil du palier 1, été comme hiver, et la répartition ne change rien au palier.
- **Le plan de prix** (décision du mainteneur du 2026-11-26, tâche 3.3, décision 3) : le plan par paliers de la grille tarifaire réglementée de la CEO, qui se calcule sur la consommation du mois ; le plan par défaut est selon l'heure de consommation, et le foyer peut choisir.
- **La facture d'Hydro Ottawa**, mois par mois : le barème de la CEO de 2026 appliqué à toute l'année, sans l'avenant du revenu perdu ni celui de l'ajustement global (décision du mainteneur du 2026-11-26, tâche 3.3, décision 6). Les frais d'électricité sont les prix des paliers sur la consommation mesurée du mois. Les frais de livraison comptent les frais mensuels (frais de service, avenant mensuel des comptes d'écart, entité des compteurs intelligents), les frais par kWh de la livraison (basse tension, deux avenants des comptes d'écart, transport réseau et raccordement) et les pertes en ligne, 3,32 % des frais d'électricité : « Frais liés aux pertes en ligne : 3,32 % du montant total des frais d'électricité » (`hydro-ottawa-facture-tarifs`, capture `2026-11-26-hydro-ottawa-facture-tarifs`), soit le facteur de perte moins 1 (`electricity $.totalLossFactor`, 1,0332), multiplié par les frais d'électricité (interprétation 2). Les frais par kWh de la livraison et les frais réglementaires s'appliquent à la consommation mesurée, comme la page d'Hydro Ottawa les donne (« Frais de transport : 0,0216 $/kWh », « au maintien de sa fiabilité (0,0053 $/kWh) », même capture) : interprétation 3, le barème de la CEO ne disant pas s'ils s'appliquent à la consommation rajustée des pertes ; s'ils s'y appliquaient, la facture compterait 3,32 % de plus sur ces frais, 2,71 $ par an avant la remise et la TVH. La remise de l'Ontario s'applique à la facture avant la TVH de chaque mois (« Remise de 15,7 % appliquée avant taxes », même capture), à 23,5 % de janvier à octobre et à 15,7 % en novembre et en décembre (règlements de l'Ontario 230/25 et 328/26) ; la TVH de 13 % s'applique à la facture après la remise (« TVH (13 %) : Appliquée à la facture totale. », même capture).
- **Arrondi** : chaque ligne est la somme des montants exacts de l'année (mois par mois ou jour par jour, période d'effet par période d'effet), arrondie une fois au cent, la moitié vers le haut ; une taxe s'applique à la somme des lignes arrondies qui la précèdent, et le total est la somme des lignes. Une vraie facture arrondit chaque frais de chaque facture : l'écart avec elle se compte en cents.

### Loyer

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `housing.rent` | Loyer annuel du logement | aucun : Enquête sur les logements locatifs de la SCHL | 12 × 1 597,00 $ = 19 164,00 $ | `rent $.cityAverage.oneBedroom` | 19 164,00 $ |

### Électricité et chauffage

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `electricity.energy` | Frais d'électricité de la grille tarifaire réglementée, plan par paliers | aucun : prix de la CEO, facture d'Hydro Ottawa | consommation de l'année : 8,1 + 2,02 + 0,89 = 11,01 GJ × 1 000 ÷ 3,6 = 3 058,3333 kWh, soit 254,8611 kWh par mois ; janvier à avril (4 mois), seuil de 1 000 kWh, sous lequel reste chaque mois : 4 × 254,8611 kWh × 0,12 $ = 122,3333 $ ; mai à octobre (6 mois), seuil de 600 kWh, sous lequel reste chaque mois : 6 × 254,8611 kWh × 0,12 $ = 183,5000 $ ; novembre à décembre (2 mois), seuil de 1 000 kWh, sous lequel reste chaque mois : 2 × 254,8611 kWh × 0,112 $ = 57,0889 $ ; total 362,9222 $, arrondi à 362,92 $ | `energy-use $.apartmentAverage.appliances`, `energy-use $.apartmentAverage.lighting`, `energy-use $.apartmentAverage.spaceCooling`, `electricity $.periods[0].tierOneThreshold`, `electricity $.periods[0].tierOnePrice`, `electricity $.periods[0].tierTwoPrice` (et de même pour `periods[1]` et `periods[2]`) | 362,92 $ |
| `electricity.delivery` | Frais de livraison d'Hydro Ottawa | aucun : barème de la CEO pour Hydro Ottawa | frais mensuels 12 × (39,20 $ − 1,19 $ + 0,42 $) = 12 × 38,43 $ = 461,16 $ ; frais par kWh 3 058,3333 kWh × (0,00007 $ − 0,0010 $ + 0,0007 $ + 0,0138 $ + 0,0078 $ = 0,02137 $) = 65,3566 $ ; pertes en ligne (1,0332 − 1) × 362,9222 $ = 12,0490 $ ; total 538,5656 $, arrondi à 538,57 $ | `electricity $.delivery.monthlyServiceCharge`, `electricity $.delivery.monthlyGroupTwoDeferralRider`, `electricity $.delivery.monthlySmartMeteringEntityCharge`, `electricity $.delivery.lowVoltageRate`, `electricity $.delivery.groupOneDeferralRider`, `electricity $.delivery.capacityBasedRecoveryRider`, `electricity $.delivery.networkServiceRate`, `electricity $.delivery.connectionServiceRate`, `electricity $.totalLossFactor`, `energy-use $.apartmentAverage.appliances`, `energy-use $.apartmentAverage.lighting`, `energy-use $.apartmentAverage.spaceCooling` | 538,57 $ |
| `electricity.regulatory` | Frais réglementaires | aucun : barème de la CEO pour Hydro Ottawa | frais mensuels 12 × 0,25 $ = 3,00 $ ; frais par kWh 3 058,3333 kWh × (0,0041 $ + 0,0006 $ + 0,0006 $ = 0,0053 $) = 16,2092 $ ; total 19,2092 $, arrondi à 19,21 $ | `electricity $.regulatory.wholesaleMarketServiceRate`, `electricity $.regulatory.capacityBasedRecoveryRate`, `electricity $.regulatory.ruralRemoteRateProtectionRate`, `electricity $.regulatory.monthlyStandardSupplyServiceCharge`, `energy-use $.apartmentAverage.appliances`, `energy-use $.apartmentAverage.lighting`, `energy-use $.apartmentAverage.spaceCooling` | 19,21 $ |
| `electricity.ontario-rebate` | Remise de l'Ontario pour l'électricité | aucun : Règlement de l'Ontario 363/16 | chaque mois, le taux de sa période × (frais d'électricité + livraison + frais réglementaires du mois) ; janvier à avril : 4 × (30,5833 $ + 44,8917 $ + 1,6008 $) × 0,235 = 72,4513 $ ; mai à octobre : 6 × (30,5833 $ + 44,8917 $ + 1,6008 $) × 0,235 = 108,6769 $ ; novembre à décembre : 2 × (28,5444 $ + 44,8241 $ + 1,6008 $) × 0,157 = 23,5403 $ ; total 204,6686 $, arrondi à 204,67 $ | `electricity $.periods[0].ontarioElectricityRebateRate`, `electricity $.periods[1].ontarioElectricityRebateRate`, `electricity $.periods[2].ontarioElectricityRebateRate` | 204,67 $ |
| `electricity.hst` | TVH sur la facture d'électricité | aucun : taux de l'ARC | (362,92 $ + 538,57 $ + 19,21 $ − 204,67 $ = 716,03 $) × 0,13 = 93,0839 $, arrondi à 93,08 $ | `ontario-sales-tax $.hstRate` | 93,08 $ |
| `electricity.total` | Facture d'électricité de l'année, taxes comprises | aucun : somme propre au simulateur | 716,03 $ + 93,08 $ = 809,11 $ | aucune : lignes précédentes | 809,11 $ |
| `housing.energy` | Électricité et chauffage | aucun : somme propre au simulateur | `electricity.total` 809,11 $, sans facture de gaz (chauffage compris) = 809,11 $ | aucune : lignes précédentes | 809,11 $ |

### Relevés d'oracle du logement

Aucune ligne du logement n'a d'oracle, et chacune se vérifie par cette feuille et les citations de ses données :

- **Le loyer** : aucun calculateur ne donne le loyer d'un quartier ; `housing.rent` est la valeur citée de la SCHL multipliée par 12 (plus haut).
- **L'électricité** : la calculatrice de factures de la CEO (`https://oeb.ca/fr/consommateurs/calculatrice-de-facture`, celle vers laquelle la page d'Hydro Ottawa renvoie) ne répond pas à l'outil de capture (la connexion à `oeb.ca` n'aboutit pas, relevé de la tâche 3.3, refait le 2026-11-26) ; l'outil de comparaison des plans d'Hydro Ottawa n'est ouvert qu'à un client, dans MonCompte, sur sa propre consommation.
- **Le CIOCEIF**, que le loyer change, a son relevé : celui du calculateur de prestations de l'ARC, au loyer de ce cas (plus haut, « Relevés d'oracle des prestations »).

## Taxes de vente

Partie ajoutée le 2026-11-26 par la tâche 3.8 : les taxes de vente que le foyer paie dans l'année sur un panier de consommation estimé, le même des deux côtés de la rivière, selon la méthode de [`docs/methods/panier.md`](../../methods/panier.md) (décision du mainteneur du 2026-11-26 : ses huit recommandations, retenues telles quelles). À Ottawa, la TVH (`sales-tax.hst`). Ses lignes sont du signe des lignes payées : `sales-tax.total` se retranche de ce qu'il reste au foyer. Elles sont celles du foyer, sans préfixe d'adulte (`data/reference-cases/README.md`, « Lignes des taxes de vente »). Aucune ne suit un formulaire : aucun formulaire du contribuable ne calcule une taxe de vente, et la méthode écrit chaque règle.

### Données et hypothèses

Les données : `data/2026/federal/household-spending.json` (préfixe `household-spending`, le panier, tâche 3.7), `data/2026/federal/sales-tax.json` (`federal-sales-tax`), `data/2026/ontario/sales-tax.json` (`ontario-sales-tax`) et `data/2026/quebec/sales-tax.json` (`quebec-sales-tax`). La colonne « Données » donne le chemin JSON de chaque valeur dans le fichier que son préfixe nomme.

- **Le revenu qui situe le foyer** (méthode, section 4) : le revenu d'emploi brut de ses adultes, 55 000,00 $, le même des deux côtés, sans ses prestations (hypothèse affichée) ; ramené en dollars de 2023 par l'IPC d'ensemble du Canada, moyenne annuelle, de 2023 (157,1) à 2025 (164,2), la dernière année complète publiée (décision 7) : `sales-tax.reference-income`, arrondi au cent.
- **La position dans les quintiles** (décision 3) : le revenu moyen de chaque quintile de l'Enquête canadienne sur le revenu (tableau 11-10-0192-01, familles économiques et personnes hors famille économique, Canada, 2023), la moyenne de ses deux déciles, en dollars de 2024, ramené en dollars de 2023 par l'IPC (157,1 ÷ 160,9), sans arrondi : 22 456,81 $, 51 650,65 $, 83 920,11 $, 129 761,28 $, 263 086,36 $ (affichés au cent). L'unité de l'ECR, la famille économique, n'est pas celle de l'EDM, le ménage (interprétation 3, méthode, section 4).
- **L'interpolation** : 52 621,80 $ se situe entre le revenu moyen du deuxième quintile (51 650,65 $) et celui du troisième quintile (83 920,11 $) ; le poids du second est (52 621,80 $ − 51 650,65 $) ÷ (83 920,11 $ − 51 650,65 $) = 0,030095 (affiché à six décimales, jamais arrondi dans le calcul). Chaque catégorie vaut sa dépense du deuxième quintile plus 0,030095 fois l'écart jusqu'à celle du troisième quintile (Enquête sur les dépenses des ménages de 2023, tableau 11-10-0223-01, Canada, autorité B).
- **La composition** (décision 4 (a)) : un foyer sans enfant ; les vêtements pour enfants et les jouets valent 0, et leur dépense publiée dans un quintile se retranche de leur catégorie mère (méthode, section 7, règle 2). Une cellule supprimée (`F`) reste dans sa catégorie mère, jamais estimée (règle 3).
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
| Vêtements pour enfants (enfants âgés de moins de 14 ans) (`childrensClothing`) | vêtements pour enfants | 0 (foyer sans enfant) | 0 (foyer sans enfant) | 0,00 $ |
| Taxi (inclut les pourboires) (`taxi`) | au taux général | 72 $ | 72 $ | 72,00 $ |
| Autres moyens de transport locaux (`otherLocalTransport`) | au taux général | 27 $ | 43 $ | 27,48 $ |
| Services de transport entre particuliers (`ridesharing`) | au taux général | 71 $ | 111 $ | 72,20 $ |
| Services de déménagement et d'entreposage (`moving`) | au taux général | 69 $ | 136 $ | 71,02 $ |
| Médicaments, produits pharmaceutiques, articles et équipement pour soins de santé sans ordonnance (`nonPrescriptionHealthProducts`) | au taux général | 642 $ | 673 $ | 642,93 $ |
| Soins personnels (`personalCare`) | au taux général | 1 382 $ | 1 672 $ | 1 390,73 $ |
| Matériel de loisirs et services connexes (`recreationEquipment`) | au taux général | 1 072 $ | 1 362 $ − 131 $ = 1 231 $ | 1 076,79 $ |
| Jouets pour enfants (`toys`) | au taux général | supprimée (F) : dans la catégorie mère | 0 (foyer sans enfant) | 0,00 $ |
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
| `sales-tax.basket.general` | Panier au taux général des deux côtés | aucun : méthode du panier (`docs/methods/panier.md`) | somme des 33 catégories de ce traitement du tableau du panier, 18 927,92 $ (dollars de 2023) × 164,2 ÷ 157,1 = 19 783,35 $, arrondi à 19 783,35 $ | `household-spending` : `$.consumerPriceIndex[0].index`, `$.consumerPriceIndex[1].index`, `$.consumerPriceIndex[2].index`, `$.incomeDeciles[2].meanIncome`, `$.incomeDeciles[3].meanIncome`, `$.incomeDeciles[4].meanIncome`, `$.incomeDeciles[5].meanIncome`, `$.quintiles[1]` et `$.quintiles[2]` (chaque catégorie de ce traitement dans le tableau du panier), `$.storeFood.total` et ses six catégories taxables ; `federal-sales-tax $.taxableStoreFood` (ses six catégories) | 19 783,35 $ |
| `sales-tax.basket.childrens-clothing` | Vêtements pour enfants du panier | aucun : méthode du panier (`docs/methods/panier.md`) | la catégorie de ce traitement du tableau du panier, 0,00 $ (dollars de 2023) × 164,2 ÷ 157,1 = 0,00 $, arrondi à 0,00 $ | aucune : foyer sans enfant, catégorie à 0 | 0,00 $ |
| `sales-tax.basket.books` | Livres du panier | aucun : méthode du panier (`docs/methods/panier.md`) | la catégorie de ce traitement du tableau du panier, 71,99 $ (dollars de 2023) × 164,2 ÷ 157,1 = 75,25 $, arrondi à 75,25 $ | `household-spending` : `$.consumerPriceIndex[0].index`, `$.consumerPriceIndex[1].index`, `$.consumerPriceIndex[2].index`, `$.incomeDeciles[2].meanIncome`, `$.incomeDeciles[3].meanIncome`, `$.incomeDeciles[4].meanIncome`, `$.incomeDeciles[5].meanIncome`, `$.quintiles[1]` et `$.quintiles[2]` (chaque catégorie de ce traitement dans le tableau du panier) | 75,25 $ |
| `sales-tax.basket.other-paper-articles` | Autres articles en papier du panier | aucun : méthode du panier (`docs/methods/panier.md`) | la catégorie de ce traitement du tableau du panier, 197,37 $ (dollars de 2023) × 164,2 ÷ 157,1 = 206,29 $, arrondi à 206,29 $ | `household-spending` : `$.consumerPriceIndex[0].index`, `$.consumerPriceIndex[1].index`, `$.consumerPriceIndex[2].index`, `$.incomeDeciles[2].meanIncome`, `$.incomeDeciles[3].meanIncome`, `$.incomeDeciles[4].meanIncome`, `$.incomeDeciles[5].meanIncome`, `$.quintiles[1]` et `$.quintiles[2]` (chaque catégorie de ce traitement dans le tableau du panier) | 206,29 $ |
| `sales-tax.basket.total` | Panier taxable d'au moins un côté, en dollars de 2025 | aucun : somme propre au simulateur | 19 783,35 $ + 0,00 $ + 75,25 $ + 206,29 $ = 20 064,89 $ | aucune : lignes précédentes | 20 064,89 $ |
| `sales-tax.hst` | TVH sur le panier, remises de l'Ontario déduites | aucun : taux de l'ARC et remises au point de vente de l'Ontario | (19 783,35 $ + 206,29 $ = 19 989,64 $) × 0,13 + (0,00 $ + 75,25 $ = 75,25 $) × (0,13 − 0,08 = 0,05) = 2 602,4157 $, arrondi à 2 602,42 $ | `ontario-sales-tax $.hstRate`, `ontario-sales-tax $.pointOfSaleRebates.books`, `ontario-sales-tax $.pointOfSaleRebates.childrensClothing` | 2 602,42 $ |
| `sales-tax.total` | Taxes de vente de l'année | aucun : somme propre au simulateur | `sales-tax.hst` 2 602,42 $ | aucune : lignes précédentes | 2 602,42 $ |

### Relevés d'oracle des taxes de vente

Aucune ligne des taxes de vente n'a d'oracle, et chacune se vérifie par cette feuille, la méthode et les citations de ses données :

- **Le panier** : aucun calculateur officiel ne donne le panier d'un foyer ; Statistique Canada publie les dépenses moyennes par quintile et par type de ménage (tableaux cités), et chaque ligne du panier en découle par les règles de la section 7 de la méthode, que le tableau du panier montre catégorie par catégorie.
- **Les taxes** : aucun calculateur officiel ne calcule les taxes d'un panier, ni ne connaît les catégories détaxées, les remises au point de vente de l'Ontario ou les mesures propres à la TVQ. La calculatrice de la TPS/TVH de l'ARC (source `arc-taux-tps-tvh`, la page même dont le tableau des taux est cité, capture `2026-11-26-arc-taux-tps-tvh`) ne fait que multiplier un montant saisi par le taux d'une province : la relever sur les lignes du panier comparerait le produit d'un taux cité par un montant de cette feuille à lui-même, sans rien vérifier de la méthode ; elle n'est pas relevée.
- **La confiance** : le panier est d'autorité B, mais sa construction (la répartition de l'ECR pour l'EDM, la correspondance des catégories) est une interprétation 3 : ses lignes restent « À confirmer » jusqu'à la contre-vérification du mainteneur (méthode, « Ce qui reste à confirmer »).

## Transport en commun

Partie ajoutée le 2026-11-27 par la tâche 4.1, sur la feuille de [`ottawa-transport-commuter-55000`](ottawa-transport-commuter-55000.md) (tâche 3.13) : ce que le transport en commun de l'adulte lui coûte dans l'année civile 2026, pour aller à son bureau de Ottawa, de son côté de la rivière. Ses lignes sont du signe des lignes payées : `transit.total` se retranche de ce qu'il reste au foyer. Ce sont celles de l'adulte, sans préfixe dans un cas d'un adulte (`data/reference-cases/README.md`, « Lignes du transport »). Aucune ne suit un formulaire : chacune suit les tarifs que sa colonne « Formulaire » nomme.

### Données et hypothèses

Les données : `data/2026/ottawa/transit.json` (préfixe `ottawa-transit`), tâche 3.12. La colonne « Données » donne le chemin JSON de chaque valeur dans le fichier que son préfixe nomme.

- **La règle** : la règle de la tâche 3.12 ([`docs/research/transport-en-commun.md`](../../research/transport-en-commun.md), section 4), validée telle qu'elle est par le mainteneur le 2026-11-27 (feuille de route, phase 4, « Avant de créer les tâches ») et que l'hypothèse `transit.rule` de la réponse dit (interprétation 3). L'adulte télétravaille 2 jours par semaine (`household.adults[0].transit.teleworkDaysPerWeek`) : il va au bureau 5 − 2 = 3 jours, chacun un aller-retour, soit 2 × 3 × 52 = 312 passages dans l'année. Son bureau est de son côté de la rivière (`workplace` `ottawa`, « Même rive » de la règle) : son année coûte le moins cher de 12 laissez-passer mensuels de son réseau, OC Transpo, et de tous ses passages à son réseau, au tarif adulte. Aucun passage ne se paie à l'autre réseau : 1 279,20 $ au lieu des 1 263,60 $ de `ottawa-transport-commuter-55000`, dont la moitié des passages se paie à la STO, à 4,00 $.
- **Les tarifs** : une seule période d'effet, de janvier à décembre 2026 (`$.periods[0]`), couvre chaque mois de l'année. OC Transpo : le laissez-passer mensuel adulte, 138,50 $, et le passage adulte payé par carte, 4,10 $ (budget adopté de 2026 de la Ville d'Ottawa, `ottawa-budget-adopte-2026`, pages 411 et 412). Le laissez-passer mensuel est aussi le maximum d'un mois de passages payés par carte (« Laissez-passer mensuel pour adulte et maximum mensuel pour les tarifs payés par carte de crédit ou de débit, ou acquitté au moyen du portefeuille électronique », même budget, page 411) : à 26 passages par mois en moyenne (312 ÷ 12), 106,60 $, l'adulte reste sous lui, et le moins cher de la règle donne le même montant que le plafond.
- **Ce que la règle suppose**, que la réponse dit : le tarif adulte régulier ; les seuls trajets au travail ; 52 semaines au bureau, sans vacances ni jours fériés ; des passages payés par carte ou au porte-monnaie électronique, sans le prix des cartes ; un bureau desservi par OC Transpo ou par la STO ; le titre du réseau de sa rive.
- **Les jours de télétravail** ne changent ni l'impôt ni les cotisations (complément de D5) : les lignes reprises ne changent pas.
- **Pas d'auto** : `household.cars` est vide, le cas n'a aucune ligne `car.*`.
- **Arrondi** : chaque ligne est exacte au cent, aucun produit n'a plus de deux décimales.

### Lignes

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `transit.passes` | Douze laissez-passer mensuels du réseau de la rive de l'adulte | aucun : tarifs d'OC Transpo du budget de la Ville d'Ottawa | 12 × 138,50 $ (la période de janvier à décembre 2026) = 1 662,00 $ | `ottawa-transit $.periods[0].adultMonthlyPass` | 1 662,00 $ |
| `transit.fares` | Passages de l'année au tarif adulte, un aller-retour par jour au bureau | aucun : tarifs d'OC Transpo du budget de la Ville d'Ottawa | 2 × (5 − 2) × 52 = 312 passages, tous à OC Transpo : 312 × 4,10 $ = 1 279,20 $ | `ottawa-transit $.periods[0].adultSingleFare` | 1 279,20 $ |
| `transit.total` | Transport en commun : le moins cher des laissez-passer et des passages | aucun : somme propre au simulateur | le moins élevé de 1 662,00 $ et de 1 279,20 $ : 1 279,20 $ | aucune : lignes précédentes | 1 279,20 $ |

### Relevés d'oracle du transport en commun

Aucune ligne du transport en commun n'a d'oracle, et chacune se vérifie par cette feuille et les citations de ses données : ni OC Transpo ni la STO ne publient de calculateur de tarif, et le site d'OC Transpo refuse l'outil de capture (tâche 3.12) ; ses tarifs se lisent dans le budget adopté de la Ville d'Ottawa, qui les fixe. Le cas a ses relevés d'oracle pour ses autres lignes (plus haut).
