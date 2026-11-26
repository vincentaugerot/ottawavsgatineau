# Cas de référence 2026 : résident d'Ottawa qui travaille à Gatineau, 30 000,00 $

Feuille de calcul du cas `ottawa-commuter-30000`, le cas inverse du navetteur : un résident d'Ottawa dont l'employeur est à Gatineau. Écrite à la main avant le code (`docs/architecture.md`, D5), depuis les règles de `docs/research/navetteur.md` (tâches 2.1 et 2.2). Ses valeurs attendues sont dans [`data/reference-cases/2026/ottawa-commuter-30000.json`](../../../data/reference-cases/2026/ottawa-commuter-30000.json), statut `captured` (relevées par un agent, à contre-vérifier par le mainteneur). Le format des cas et les identifiants de ligne sont dans [`data/reference-cases/README.md`](../../../data/reference-cases/README.md). Une comparaison avec un lieu de travail à Gatineau met ce cas en face de `gatineau-single-30000` ; l'effet du lieu de travail se lit contre `ottawa-single-30000`, le même foyer dont l'employeur est à Ottawa.

## Foyer

Résident d'Ottawa, moins de 65 ans, seul (célibataire au 31 décembre, vit seul), sans enfant, locataire, un seul revenu d'emploi de 30 000,00 $ d'un employeur du Québec pour lequel il travaille à Gatineau toute l'année (province d'emploi : le Québec), payé en dix paies égales de 3 000,00 $, aucune autre déduction ni aucun autre crédit, dans la même situation depuis plusieurs années.

## Formulaires et données

Les formulaires de 2026 ne sont pas encore publiés : chaque ligne suit le formulaire de 2025, le plus récent, avec les valeurs de 2026 de `data/`, sauf le TP-1015.F, publié pour 2026 et enregistré avec `tools/capture --file` (complément de D4). Les numéros de ligne à cinq chiffres sont ceux de la T1 ; une autre ligne est celle de la numérotation interne de son formulaire.

Les données : `data/2026/federal/payroll.json` (AE, préfixe `payroll`), `data/2026/quebec/payroll.json` (RRQ et RQAP, et le traitement fiscal fédéral du RRQ, `quebec-payroll`), `data/2026/federal/income-tax.json` (`federal`), `data/2026/ontario/income-tax.json` (`ontario`), `data/2026/quebec/income-tax.json` (`quebec`, pour la retenue du Québec), la constante des formules de retenue `data/2026/federal/withholding.json` (`federal-withholding`), et les valeurs du solde et des acomptes `data/2026/federal/settlement.json` (`federal-settlement`).

| Formulaire | Source (`data/sources.json`) | Capture |
|---|---|---|
| Déclaration de revenus et de prestations T1 2025, Ontario (5006-R) | `cra-t1-ontario-2025` | `2026-11-24-cra-t1-ontario-2025` |
| T2204 de 2025, Paiement en trop de cotisations d'employé à l'assurance-emploi | `cra-t2204-2025` | `2026-11-24-cra-t2204-2025` |
| RC381 de 2025, page 6 (partie 3, lignes 27 à 46) | `cra-rc381-2025` | `2026-11-24-cra-rc381-2025-page-6` |
| RC381 de 2025, page 8 (parties 3a et 3b, lignes 70 à 81) | `cra-rc381-2025` | `2026-11-24-cra-rc381-2025-page-8` |
| RC381 de 2025, page 9 (partie 3b, lignes 82 à 93) | `cra-rc381-2025` | `2026-11-25-cra-rc381-2025-page-9` |
| Feuille de travail fédérale de 2025 (5000-D1) | `cra-t1-feuille-travail-federale-2025` | `2026-11-24-cra-t1-feuille-travail-federale-2025` |
| Formulaire ON428 de 2025, Impôt de l'Ontario (5006-C) | `cra-on428-2025` | `2026-11-24-cra-on428-2025` |
| Annexe ON428-A de 2025, CIPFR (5006-A) | `cra-on428-a-2025` | `2026-11-24-cra-on428-a-2025` |
| T4127, Formules pour le calcul des retenues sur la paie, 122e édition, page 24 (étape 6) | `cra-t4127-122e-edition` | `2026-11-24-cra-t4127-2026-page-24` |
| Formules pour le calcul des retenues à la source et des cotisations, 2026 (TP-1015.F) | `revenu-quebec-tp1015f-2026` | `2026-11-25-revenu-quebec-tp1015f-2026` |
| Qui doit en payer, Devoir payer ses impôts par acomptes provisionnels (page de l'ARC) | `cra-acomptes-qui-paie` | `2026-11-24-cra-acomptes-qui-paie` |

## Règles d'arrondi

Pour la déclaration, une seule autorité, l'Agence du revenu du Canada, qui administre l'impôt fédéral, l'impôt de l'Ontario (ON428), le RRQ d'un résident d'une autre province et l'AE ; les retenues du Québec suivent Revenu Québec.

- Tous les montants sont en dollars et en cents : le RC381 le demande, comme l'annexe 8, pour les lignes 30800 et 22215 (« Inscrivez ce montant (en dollars et en cents) »), et les formulaires ont une colonne des cents. Aucun arrondi au dollar.
- Un produit ou un quotient qui a plus de deux décimales s'arrondit au cent, la moitié vers le haut : c'est la règle que le T4127 (page 9, capture `2026-11-24-cra-t4127-2026-page-9`) écrit pour le montant personnel de base fédéral (« la deuxième décimale doit être arrondie au nombre supérieur, si la troisième décimale est égale ou supérieure à cinq »), sans arrondir la division qui le précède (« il n'y a pas d'arrondissement pour cette division »). Les formulaires de 2025 la suivent : la constante de la deuxième colonne de la partie A de la T1, 8 319,38 $, est 57 375 × 0,145 = 8 319,375 arrondi vers le haut. La feuille l'applique à chaque ligne qui multiplie : c'est une lecture (interprétation), aucun formulaire ne l'écrit pour toutes les lignes.
- L'impôt sur le revenu imposable (partie A de la T1 et de l'ON428) se calcule comme le formulaire : la constante de la colonne (ligne 7 de l'ON428, ligne 75 de la T1), qui est l'impôt exact des tranches inférieures arrondi au cent, plus l'excédent multiplié par le taux de la colonne, arrondi au cent. Les constantes de 2026 ne sont pas publiées : la feuille les dérive des tranches de `data/` de la même façon que celles de 2025 le sont (8 319,38 $, 20 081,25 $, 36 495,57 $ et 58 399,85 $ sur la T1 ; 2 670,74 $, 7 510,09 $, 12 445,60 $ et 20 957,60 $ sur l'ON428 se retrouvent toutes ainsi).
- **Retenues sur la paie** (T4127 et TP-1015.F) : chaque facteur s'arrondit au cent, la moitié vers le haut (« Pour toutes les formules suivantes, arrondissez le montant au centième près 0,01 $. », T4127, page 29, capture `2026-11-25-cra-t4127-2026-page-29`), et chaque retenue de la paie au cent.

## Hypothèses et points d'interprétation

- **Province d'emploi : le Québec.** L'employé se présente au travail à l'établissement de Gatineau de son employeur. L'employeur retient le RRQ, l'AE au taux du Québec, le RQAP, l'impôt fédéral des employés du Québec (T4127, avec l'abattement de 16,5 %) et l'impôt du Québec (TP-1015.F, partie 2.1.1) : la province de résidence n'y change rien. Aucune retenue volontaire (TD1 et TP-1015.3, facteur L nul ; décision du mainteneur).
- **Retenues exactes des cotisations.** Sur l'année, l'employeur a retenu exactement les cotisations requises : case 17 du T4 1 669,50 $ (`qpp.base` plus `qpp.first-enhancement`), case 17A 0,00 $, case 18 390,00 $, case 55 129,00 $. Le RC381 donne alors des lignes 53, 60 et 68 nulles (sa ligne 40, 1 669,50 $ × 84,1270 %, redonne au cent la cotisation de base requise) et passe par la partie 3b.
- **RC381 de 2025 avec les valeurs de 2026.** Un résident d'une autre province qui a cotisé au RRQ remplit le RC381 au lieu de l'annexe 8 (`cra-guide-5000-g-2025`, ligne 30800). Sa partie 2 donne douze mois aux lignes A et B et aucun mois de résidence au Québec : la ligne 6 vaut 0,00000 et la partie 3 passe par les lignes 27 à 46. Les maximums de 2026 de `data/` remplacent ceux de 2025 : ligne G 74 600 $, ligne H 10 400 $, ligne I 85 000 $, ligne J 3 500 $. Le pourcentage de la ligne 40, 84,1270 % (5,3 % sur 6,3 %), est le même en 2026.
- **Traitement fiscal du RRQ.** Celui que l'ARC applique au RRQ (`quebec-payroll $.qpp.federalTaxTreatment`) : la cotisation de base, à 5,3 %, donne le crédit de la ligne 30800 et de la ligne 58240 de l'ON428 (note (2) du formulaire), les suppléments se déduisent (ligne 22215), aux mêmes montants que ceux du RPC du cas `ottawa-single-30000` (1 % et 4 % des mêmes gains) : le revenu net et le revenu imposable sont les siens.
- **T2204 de 2025 avec les valeurs de 2026.** Un résident de l'Ontario qui a payé des cotisations au RQAP les compte avec l'AE à la ligne 4 (cases 18 et 55 du T4) : la ligne 10 calcule l'AE au taux hors Québec, 1,63 % (`payroll $.ei.employeeRate`), et la ligne 15 rend l'excédent, AE et RQAP compris (ligne 45000). Le RQAP retenu, qu'un résident de l'Ontario ne doit pas, revient par ce paiement en trop ; le crédit de la ligne 31200 est la ligne 16, l'AE au taux hors Québec. Sur l'année, l'AE du cas inverse est celle d'un salarié d'Ottawa (`docs/research/navetteur.md`, section 3).
- **Numéros de ligne.** Les numéros de 2025 sont supposés inchangés en 2026. Les montants imprimés sur les formulaires de 2025 (16 129 $, 1 471 $, 12 747 $, 5 710 $, 7 307 $, 294 $, les constantes des colonnes) sont remplacés par ceux de 2026 de `data/`.
- **Crédit d'impôt compensatoire (ligne 34990).** Aucun paramètre de 2026 dans `data/`. En 2025, la feuille de travail fédérale le calcule sur l'excédent de la ligne 33800 sur l'impôt de la première tranche : il est nul dès que la ligne 33800 est sous cet impôt. Ici, la ligne 33800 vaut 2 778,51 $, sous l'impôt de 2026 de la première tranche (8 193,22 $) : la feuille le prend nul, en supposant la même forme en 2026.
- **Réduction de l'impôt de l'Ontario.** La réduction de base de 2026 (300 $, `$.taxReduction.basicAmount`) remplace les 294 $ imprimés sur l'ON428 de 2025 (ligne 74) ; la ligne 78 la multiplie par 2 (`$.taxReduction.multiplier`).
- **Ordre de la réduction, du CIPFR et de la contribution-santé** : celui de l'ON428 de 2025, comme le demandait la tâche 1.7. La réduction (ligne 80) s'applique à l'impôt de base plus la surtaxe (ligne 73), puis le CIPFR (ligne 85) à ce qui reste (ligne 84), sans que le résultat devienne négatif (ligne 86), puis la contribution-santé s'ajoute (ligne 89), sans être réduite par l'un ni l'autre.
- **CIPFR.** Une personne seule remplit la partie A de l'ON428-A, sur le seuil individuel (`$.lowIncomeTaxCredit.individualThreshold`) : le seuil familial (`familyThreshold`) ne sert pas. Le revenu d'emploi de la ligne 3 est la ligne 10100 (la ligne 10400 est nulle).
- **Contribution-santé.** La grille de la ligne 89 de l'ON428 de 2025 et la formule V2 du T4127 de 2026 (page 23) donnent les mêmes paliers : les paliers de `data/` (`$.healthPremium`) sont ceux du T4127.
- **Impôt du Québec retenu.** L'impôt du Québec que l'employeur retient (case E du relevé 1) entre à la ligne 43700 de la T1 d'un résident de l'Ontario (`docs/research/navetteur.md`, section 4) : l'ARC le crédite comme un impôt retenu, et le résident ne produit pas de déclaration du Québec. Aucun transfert de la ligne 43800, réservé aux résidents du Québec.
- **Retenues d'impôt : dix paies** (fréquence fixée par 2.1, celle du parcours `cra-pdoc`). Dix paies égales de 3 000,00 $, le 15 de chaque mois de mars à décembre 2026, code de demande 1 au TD1 fédéral et le montant personnel de base seul au TP-1015.3, avec à chaque paie les cotisations cumulées des paies précédentes. L'impôt fédéral suit l'option 1 du T4127 pour un employé du Québec : A = P × (I − F5A) (étape 1, page 13), T3 = R × A − K − K1 − K2Q − K4 (étape 2, K2Q comptant la cotisation de base au RRQ, l'AE et le RQAP de la paie annualisée, ou leurs maximums une fois atteints), T1 = T3 − 0,165 × T3 (étape 3, l'abattement du Québec, page 16) et T = T1 ÷ P. L'impôt du Québec suit la partie 2.1.1 du TP-1015.F : I = P × (G − H − CSA) (H, la déduction pour travailleur de la paie, 6 % au plus 1 450 $ ÷ P ; CSA, la déduction des cotisations supplémentaires au RRQ), Y = T × I − K − E (E = 0,14 × le montant personnel de base) et A = Y ÷ P.
- **Acomptes provisionnels** (décision du mainteneur : une situation établie depuis plusieurs années, au même revenu). L'impôt net à payer d'un résident de l'Ontario se compare à 3 000 $ (`federal-settlement $.instalments.otherResidentThreshold`), cette année et l'une des deux années précédentes.

## Cotisations

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `qpp.contributory-earnings` | Gains soumis aux cotisations de base et aux premières cotisations supplémentaires au RRQ | RC381, partie 3, ligne 38 | ligne 31 : le moins élevé de la ligne 2 (30 000,00 $, case 26 du T4 dont la province d'emploi est le Québec, ligne 1 nulle, donc ligne 6 à 0,00000 et lignes 7 à 10 nulles) et de la ligne 27 (85 000,00 $, ligne I de la partie 2) = 30 000,00 $ ; ligne 36 : 30 000,00 $ − ligne 35 (0,00 $) = 30 000,00 $ ; ligne 38 : 30 000,00 $ − ligne 37 (3 500,00 $, ligne J) = 26 500,00 $ | `quebec-payroll $.qpp.maximumPensionableEarnings`, `quebec-payroll $.qpp.basicExemption`, `quebec-payroll $.qpp.additionalMaximumPensionableEarnings` | 26 500,00 $ |
| `qpp.second-contributory-earnings` | Gains soumis aux deuxièmes cotisations supplémentaires au RRQ | RC381, partie 3, ligne 35 | la ligne 3 (30 000,00 $) ne dépasse pas la ligne G de la partie 2 (74 600,00 $) : lignes 32 à 35 sans objet, 0,00 $ | `quebec-payroll $.qpp.additionalMaximumPensionableEarnings`, `quebec-payroll $.qpp.maximumPensionableEarnings` | 0,00 $ |
| `qpp.base` | Cotisation de base au RRQ | RC381, partie 3, ligne 42 | 26 500,00 $ × 0,053 = 1 404,50 $ | `quebec-payroll $.qpp.baseRate` | 1 404,50 $ |
| `qpp.first-enhancement` | Première cotisation supplémentaire au RRQ | RC381, partie 3, ligne 43 | 26 500,00 $ × 0,01 = 265,00 $ | `quebec-payroll $.qpp.firstEnhancementRate` | 265,00 $ |
| `qpp.second-enhancement` | Deuxième cotisation supplémentaire au RRQ | RC381, partie 3, ligne 46 | 0,00 $ × 0,04 = 0,00 $ | `quebec-payroll $.qpp.secondEnhancementRate` | 0,00 $ |
| `ei.insurable-earnings` | Rémunération assurable | T2204, ligne 1 (case 24 du T4) | le moins élevé de 30 000,00 $ et 68 900,00 $ = 30 000,00 $ | `payroll $.ei.maximumInsurableEarnings` | 30 000,00 $ |
| `ei.premium` | Cotisation de l'employé à l'assurance-emploi, au taux du Québec | T2204, ligne 4 (case 18 du T4) | retenue par l'employeur du Québec, au taux du Québec : 30 000,00 $ × 0,013 = 390,00 $ | `payroll $.ei.quebecEmployeeRate` | 390,00 $ |
| `qpip.insurable-earnings` | Gains assurables du RQAP | T2204, ligne 4 (case 56 du T4) | le moins élevé de 30 000,00 $ et 103 000,00 $ = 30 000,00 $, les gains de la case 55 | `quebec-payroll $.qpip.maximumInsurableEarnings` | 30 000,00 $ |
| `qpip.premium` | Cotisation de l'employé au RQAP | T2204, ligne 4 (case 55 du T4) | retenue par l'employeur du Québec : 30 000,00 $ × 0,0043 = 129,00 $ | `quebec-payroll $.qpip.employeeRate` | 129,00 $ |
| `ei.overpayment` | Paiement en trop d'assurance-emploi | T2204, ligne 15 (puis T1, 45000) | ligne 9 = ligne 6 = ligne 4 (résident ailleurs qu'au Québec, cases 18 et 55) : 390,00 $ + 129,00 $ = 519,00 $ ; ligne 7 : ligne 3 (= ligne 1, ligne 2 nulle) − 2 000,00 $ = 28 000,00 $ ; ligne 8 : 519,00 $ − 28 000,00 $, jamais négatif = 0,00 $ ; ligne 10 : 30 000,00 $ × 0,0163 = 489,00 $ ; ligne 13 : 519,00 $ − 489,00 $ = 30,00 $ ; ligne 14 : le plus élevé des lignes 8 et 13 = 30,00 $ ; ligne 15 : le moins élevé des lignes 9 et 14 = 30,00 $, plus de 1 $ | `payroll $.ei.employeeRate`, `federal-settlement $.eiOverpayment.minimumInsurableEarnings` | 30,00 $ |

## Impôt fédéral

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `federal.employment-income` | Revenus d'emploi | T1, 10100 | revenu d'emploi brut du foyer, case 14 du T4 : 30 000,00 $ | aucune : lignes précédentes | 30 000,00 $ |
| `federal.qpp-enhanced-deduction` | Déduction pour les cotisations bonifiées au RRQ | RC381, partie 3b, ligne 93 (puis T1, 22215) | ligne 88 = ligne 82 = ligne 59, qui reprend la ligne 43 (`qpp.first-enhancement` 265,00 $) ; ligne 92 = ligne 89 = ligne 67, qui reprend la ligne 46 (`qpp.second-enhancement` 0,00 $) ; 265,00 $ + 0,00 $ = 265,00 $ | `quebec-payroll $.qpp.federalTaxTreatment.deductionRate`, `quebec-payroll $.qpp.federalTaxTreatment.secondEnhancementDeductedShare` | 265,00 $ |
| `federal.net-income` | Revenu net | T1, 23600 | 30 000,00 $ − 265,00 $ = 29 735,00 $ (aucune autre déduction, ligne 23500 nulle) | aucune : lignes précédentes | 29 735,00 $ |
| `federal.taxable-income` | Revenu imposable | T1, 26000 | ligne 23600, aucune déduction de l'étape 4 : 29 735,00 $ | aucune : lignes précédentes | 29 735,00 $ |
| `federal.tax-on-taxable-income` | Impôt fédéral sur le revenu imposable | T1, étape 5, partie A, ligne 76 (puis 40400) | 29 735,00 $ × 0,14 = 4 162,90 $ | `federal $.brackets[0].rate`, `federal $.brackets[0].upTo` | 4 162,90 $ |
| `federal.basic-personal-amount` | Montant personnel de base | T1, 30000 | ligne 23600 (29 735,00 $) de 181 440,00 $ ou moins : maximum 16 452,00 $ | `federal $.basicPersonalAmount.maximum`, `federal $.basicPersonalAmount.minimum`, `federal $.basicPersonalAmount.reductionStartsAbove`, `federal $.basicPersonalAmount.reductionEndsAt` | 16 452,00 $ |
| `federal.qpp-base-amount` | Cotisations de base au RRQ pour les revenus d'emploi | RC381, partie 3b, ligne 81 (puis T1, 30800) | ligne 53 : ligne 49 (= ligne 48 = ligne 40 : case 17 du T4, 1 669,50 $, × 84,1270 % = 1 404,500265, arrondi à 1 404,50 $) − ligne 52 (= ligne 51 = ligne 42, 1 404,50 $) = 0,00 $ ; lignes 60 et 68 nulles aussi, donc ligne 69 nulle et partie 3b ; ligne 81 = ligne 79 = ligne 75 = ligne 52 (ligne 80 nulle) : `qpp.base` = 1 404,50 $ | `quebec-payroll $.qpp.federalTaxTreatment.creditRate` | 1 404,50 $ |
| `federal.ei-premium-amount` | Cotisations à l'assurance-emploi | T2204, ligne 16 (puis T1, 31200) | le moins élevé de la ligne 7 (28 000,00 $), de la ligne 9 (519,00 $) et de la ligne 12 (= ligne 10, 489,00 $) = 489,00 $ | aucune : lignes précédentes | 489,00 $ |
| `federal.canada-employment-amount` | Montant canadien pour emploi | T1, 31260 | le moins élevé de 1 501,00 $ et de la ligne 10100 (30 000,00 $) = 1 501,00 $ | `federal $.canadaEmploymentAmount` | 1 501,00 $ |
| `federal.credit-amounts` | Total des montants des crédits non remboursables | T1, 33500 | 16 452,00 $ + 1 404,50 $ + 489,00 $ + 1 501,00 $ = 19 846,50 $ (lignes 30000, 30800, 31200 et 31260) | aucune : lignes précédentes | 19 846,50 $ |
| `federal.non-refundable-credits` | Crédits d'impôt non remboursables fédéraux | T1, 33800 (puis 35000) | 19 846,50 $ × 0,14 = 2 778,51 $ ; lignes 34900 et 34990 nulles | `federal $.nonRefundableCreditRate` | 2 778,51 $ |
| `federal.basic-tax` | Impôt fédéral de base | T1, 42900 | 4 162,90 $ − 2 778,51 $ = 1 384,39 $ (lignes 40424 à 40427 nulles) | aucune : lignes précédentes | 1 384,39 $ |
| `federal.net-tax` | Impôt fédéral net | T1, 42000 | aucun crédit des lignes 40500 à 41800 : 1 384,39 $ | aucune : lignes précédentes | 1 384,39 $ |

## Impôt de l'Ontario

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `ontario.tax-on-taxable-income` | Impôt de l'Ontario sur le revenu imposable | ON428, partie A, ligne 8 (puis 51) | 29 735,00 $ × 0,0505 = 1 501,6175, arrondi à 1 501,62 $ | `ontario $.brackets[0].rate`, `ontario $.brackets[0].upTo` | 1 501,62 $ |
| `ontario.basic-personal-amount` | Montant personnel de base de l'Ontario | ON428, 58040 (ligne 9) | montant de 2026 : 12 989,00 $ | `ontario $.basicPersonalAmount` | 12 989,00 $ |
| `ontario.qpp-base-amount` | Cotisations de base au RRQ | ON428, 58240 (ligne 19) | ligne 81 du RC381 (ligne 30800 de la T1), note (2) du formulaire : 1 404,50 $ | `quebec-payroll $.qpp.federalTaxTreatment.creditRate` | 1 404,50 $ |
| `ontario.ei-premium-amount` | Cotisations à l'assurance-emploi | ON428, 58300 (ligne 21) | ligne 16 du T2204 (ligne 31200 de la T1) : 489,00 $ | aucune : lignes précédentes | 489,00 $ |
| `ontario.credit-amounts` | Total des montants des crédits non remboursables de l'Ontario | ON428, 58800 (ligne 44) | 12 989,00 $ + 1 404,50 $ + 489,00 $ = 14 882,50 $ (lignes 10 à 17, 20, 22, 23 et 27 à 43 nulles) | aucune : lignes précédentes | 14 882,50 $ |
| `ontario.non-refundable-credits` | Crédits d'impôt non remboursables de l'Ontario | ON428, 58840 (ligne 46), puis 61500 (ligne 50) | 14 882,50 $ × 0,0505 = 751,56625, arrondi à 751,57 $ ; dons (lignes 47 à 49) nuls | `ontario $.nonRefundableCreditRate` | 751,57 $ |
| `ontario.basic-tax` | Impôt de l'Ontario après les crédits non remboursables | ON428, partie C, ligne 53 (puis 61, 62 et 65) | 1 501,62 $ − 751,57 $ = 750,05 $ (lignes 54 à 60 et 64 nulles, donc lignes 53, 61, 62 et 65 égales) | aucune : lignes précédentes | 750,05 $ |
| `ontario.surtax` | Surtaxe de l'Ontario | ON428, partie C, lignes 66 à 68 | ligne 65 (750,05 $) de 5 818,00 $ ou moins : 0,00 $ | `ontario $.surtax[0].threshold`, `ontario $.surtax[0].rate`, `ontario $.surtax[1].threshold`, `ontario $.surtax[1].rate` | 0,00 $ |
| `ontario.tax-before-reduction` | Impôt de l'Ontario avant la réduction | ON428, partie C, ligne 69 (puis 71 et 73) | 750,05 $ + 0,00 $ = 750,05 $ (lignes 70 et 72 nulles) | aucune : lignes précédentes | 750,05 $ |
| `ontario.tax-reduction` | Réduction de l'impôt de l'Ontario | ON428, partie C, lignes 74 à 80 | ligne 78 : 300,00 $ × 2 = 600,00 $ ; moins la ligne 73 (750,05 $), jamais négatif, au plus la ligne 73 = 0,00 $ | `ontario $.taxReduction.basicAmount`, `ontario $.taxReduction.multiplier` | 0,00 $ |
| `ontario.tax-after-reduction` | Impôt de l'Ontario après la réduction | ON428, partie C, ligne 81 (puis 83 et 84) | 750,05 $ − 0,00 $ = 750,05 $ (ligne 82 nulle) | aucune : lignes précédentes | 750,05 $ |
| `ontario.lift.maximum` | Crédit maximal admissible (CIPFR) | ON428-A, ligne 5 (puis 14) | lignes 1 à 5 : 30 000,00 $ × 0,0505 = 1 515,00 $, maximum 875,00 $ : 875,00 $ | `ontario $.lowIncomeTaxCredit.maximum`, `ontario $.lowIncomeTaxCredit.employmentIncomeRate` | 875,00 $ |
| `ontario.lift.adjusted-net-income` | Revenu net rajusté (CIPFR) | ON428-A, ligne 13 (puis 15) | ligne 23600 (29 735,00 $), lignes 7, 8, 10 et 11 nulles : 29 735,00 $ | aucune : lignes précédentes | 29 735,00 $ |
| `ontario.lift.reduction` | Réduction du crédit selon le revenu (CIPFR) | ON428-A, partie A, ligne 19 | lignes 15 à 19 : (29 735,00 $ − 32 500,00 $), jamais négatif, × 0,05 = 0,00 $ | `ontario $.lowIncomeTaxCredit.individualThreshold`, `ontario $.lowIncomeTaxCredit.reductionRate` | 0,00 $ |
| `ontario.lift.credit` | Crédit d'impôt pour les personnes et les familles à faible revenu | ON428-A, partie A, ligne 20 (puis ON428, 62140, ligne 85) | ligne 20 : 875,00 $ − 0,00 $, jamais négatif = 875,00 $ | aucune : lignes précédentes | 875,00 $ |
| `ontario.tax-after-lift` | Impôt de l'Ontario après le CIPFR | ON428, partie C, ligne 86 (puis 88) | ligne 86 : 750,05 $ − 875,00 $, jamais négatif = 0,00 $ (ligne 87 nulle, donc ligne 88 égale) | aucune : lignes précédentes | 0,00 $ |
| `ontario.health-premium` | Contribution-santé de l'Ontario | ON428, partie C, ligne 89 et sa grille | palier de plus de 20 000,00 $ : le moins élevé de 300,00 $ et de (29 735,00 $ − 20 000,00 $) × 0,06 = 584,10 $ : 300,00 $ | `ontario $.healthPremium[0].threshold`, `ontario $.healthPremium[0].rate`, `ontario $.healthPremium[0].maximum` | 300,00 $ |
| `ontario.tax` | Impôt de l'Ontario | ON428, partie C, ligne 90 (puis T1, 42800) | 0,00 $ + 300,00 $ = 300,00 $ | aucune : lignes précédentes | 300,00 $ |

## Total

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `total.contributions` | Cotisations de l'année (RRQ, AE et RQAP) | aucun : somme propre au simulateur | RRQ 1 404,50 $ + 265,00 $ + 0,00 $ + AE 390,00 $ + RQAP 129,00 $ − paiement en trop de la ligne 45000 30,00 $ = 2 158,50 $, soit le RRQ (1 669,50 $) et l'AE au taux hors Québec (489,00 $), le RQAP n'étant pas dû par un résident de l'Ontario | aucune : lignes précédentes | 2 158,50 $ |
| `total.income-tax` | Impôt fédéral net et impôt de l'Ontario | T1, 43500 | ligne 42000 1 384,39 $ + ligne 42800 300,00 $ = 1 684,39 $ (lignes 42100 à 42200 nulles) | aucune : lignes précédentes | 1 684,39 $ |
| `total.taxes-and-contributions` | Impôts et cotisations | aucun : somme propre au simulateur | 1 684,39 $ + 2 158,50 $ = 3 842,89 $ | aucune : lignes précédentes | 3 842,89 $ |

## Retenues sur la paie

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `withholding.federal-tax` | Impôt fédéral retenu sur la paie | T4127, étape 6, T = (T1 / P) + L des employés du Québec, 10 paies | somme des retenues fédérales des 10 paies, avec l'abattement (tableau « Retenues de chaque paie ») : 10 × 115,25 $ = 1 152,50 $ | `federal $.brackets[0].rate`, `federal $.brackets[1].rate`, `federal $.brackets[2].rate`, `federal $.brackets[3].rate`, `federal $.brackets[4].rate`, `federal $.brackets[0].upTo`, `federal $.brackets[1].upTo`, `federal $.brackets[2].upTo`, `federal $.brackets[3].upTo`, `federal-withholding $.taxConstants[0]`, `federal-withholding $.taxConstants[1]`, `federal-withholding $.taxConstants[2]`, `federal-withholding $.taxConstants[3]`, `federal-withholding $.taxConstants[4]`, `federal $.nonRefundableCreditRate`, `federal $.basicPersonalAmount.maximum`, `federal $.basicPersonalAmount.minimum`, `federal $.basicPersonalAmount.reductionStartsAbove`, `federal $.basicPersonalAmount.reductionEndsAt`, `federal $.canadaEmploymentAmount`, `quebec-payroll $.qpp.baseRate`, `quebec-payroll $.qpp.firstEnhancementRate`, `quebec-payroll $.qpp.secondEnhancementRate`, `payroll $.ei.quebecEmployeeRate`, `quebec-payroll $.qpip.employeeRate`, `federal $.quebecAbatementRate` | 1 152,50 $ |
| `withholding.quebec-tax` | Impôt du Québec retenu sur la paie | TP-1015.F, partie 2.1.1, étapes 1 à 3, A = (Y ÷ P) + L, 10 paies | somme des retenues du Québec des 10 paies (tableau « Retenues de chaque paie ») : 10 × 130,66 $ = 1 306,60 $ | `quebec $.brackets[0].rate`, `quebec $.brackets[1].rate`, `quebec $.brackets[2].rate`, `quebec $.brackets[3].rate`, `quebec $.brackets[0].upTo`, `quebec $.brackets[1].upTo`, `quebec $.brackets[2].upTo`, `quebec-withholding $.taxConstants[0]`, `quebec-withholding $.taxConstants[1]`, `quebec-withholding $.taxConstants[2]`, `quebec-withholding $.taxConstants[3]`, `quebec $.nonRefundableCreditRate`, `quebec $.basicPersonalAmount`, `quebec $.workerDeduction.rate`, `quebec $.workerDeduction.maximum`, `quebec-payroll $.qpp.baseRate`, `quebec-payroll $.qpp.firstEnhancementRate`, `quebec-payroll $.qpp.secondEnhancementRate` | 1 306,60 $ |

## Solde de la déclaration et acomptes

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `settlement.federal.tax-withheld` | Impôt total retenu | T1, 43700 (case 22 du T4 et case E du relevé 1) | 1 152,50 $ + 1 306,60 $ = 2 459,10 $, l'impôt du Québec retenu compris | aucune : lignes précédentes | 2 459,10 $ |
| `instalments.federal.quarterly` | Acompte provisionnel fédéral de chaque trimestre | Page de l'ARC sur les acomptes, « Impôt net à payer en 2026 » | impôt net à payer : 1 684,39 $ − 2 459,10 $ − 30,00 $ = −804,71 $, pas plus de 3 000,00 $ : aucun acompte, 0,00 $ | `federal-settlement $.instalments.otherResidentThreshold` | 0,00 $ |
| `settlement.federal.balance` | Solde dû (positif) ou remboursement (négatif) de la déclaration fédérale | T1, 167 (puis 48400 ou 48500) | ligne 149 (= 43500, 1 684,39 $) − ligne 166 (48200 : 43700 2 459,10 $ + 44000 0,00 $ + 44800 0,00 $ + 45000 30,00 $ + 47600 0,00 $ = 2 489,10 $) = −804,71 $, un remboursement (ligne 48400) | aucune : lignes précédentes | -804,71 $ |

## Impôts et cotisations

Total « impôts et cotisations » : **3 842,89 $**, soit l'impôt fédéral net (1 384,39 $), l'impôt de l'Ontario (300,00 $) et les cotisations de l'année au RRQ et à l'AE (2 158,50 $). Le cas `ottawa-single-30000` donne 3 763,12 $ : l'écart, +79,77 $, vient du RRQ au lieu du RPC (une cotisation plus élevée, un crédit fédéral et de l'Ontario plus élevé).

Trésorerie : l'employeur retient 2 459,10 $ d'impôt (fédéral 1 152,50 $, Québec 1 306,60 $) ; la déclaration fédérale rembourse 804,71 $, le RQAP retenu compris par le paiement en trop de la ligne 45000 (30,00 $).

## Retenues de chaque paie

Le tableau suit le T4127 (option 1) pour l'impôt fédéral d'un employé dont la province d'emploi est le Québec, et la partie 2.1.1 du TP-1015.F pour l'impôt du Québec. I est la paie, C, C2, AE et RQAP les cotisations retenues sur la paie (C ne dépasse jamais 4 479,30 $ moins les cotisations déjà retenues, C2 416,00 $, l'AE 895,70 $, le RQAP 442,90 $), F5 la déduction des cotisations supplémentaires de la paie (C × 0,01 ÷ 0,063 + C2), A le revenu imposable annuel, R et K le taux et la constante de la tranche de A, K1 = 0,14 × le montant personnel de base, K2Q = 0,14 × (la cotisation de base au RRQ de la paie annualisée, au plus 3 768,30 $) + 0,14 × (l'AE annualisée, au plus 895,70 $) + 0,14 × (le RQAP annualisé, au plus 442,90 $), K4 = 0,14 × le moins élevé de A et 1 501 $, T1 = T3 moins l'abattement de 16,5 % ; H, CSA et I (TP-1015.F) donnent le revenu annuel du Québec, T et K le taux et la constante de sa tranche, Y l'impôt du Québec de l'année ; une ligne regroupe les paies identiques.

| Paies | I | C (RRQ) | C2 | AE | RQAP | F5 | A | R et K | K1 | K2Q | K4 | T3 | T1 | Fédéral (T1 ÷ 10) | H | CSA | I (TP-1015.F) | T et K | Y | Québec (Y ÷ 10) |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 à 10 | 3 000,00 $ | 166,95 $ | 0,00 $ | 39,00 $ | 12,90 $ | 26,50 $ | 29 735,00 $ | 0,14 et 0,00 $ | 2 303,28 $ | 269,29 $ | 210,14 $ | 1 380,19 $ | 1 152,46 $ | 115,25 $ | 145,00 $ | 26,50 $ | 28 285,00 $ | 0,14 et 0,00 $ | 1 306,62 $ | 130,66 $ |

## Relevés d'oracle

Chaque relevé compare les montants d'un oracle aux lignes du cas (tâche 1.11, `data/reference-cases/README.md`) : le montant de l'oracle sans son signe, le montant attendu (les lignes du cas qu'il couvre) et l'écart, oracle moins feuille. Un écart d'au plus un dollar est l'arrondi de l'oracle ou des paies ; chaque écart de plus d'un dollar a son explication sous le tableau. Aucun oracle ne calcule les déclarations annuelles d'une personne dont l'employeur est de l'autre côté de la rivière : les lignes `settlement.*` et `instalments.*` ne se vérifient que par cette feuille (D5).

### Calculateur en direct de retenues sur la paie de l'ARC

Calculateur en direct de retenues sur la paie de l'ARC (`cra-cdrp`, autorité A, version du 2026-10-28 affichée sur ses pages), capture `2026-11-25-cra-cdrp-ottawa-commuter-30000`, prise par le parcours `cra-pdoc` de `tools/capture`, qui prend la province d'emploi du lieu de travail du cas : le Québec. Il rejoue l'année en dix paies de 3 000,00 $, datées du 15 mars au 15 décembre 2026, avec le code de demande 1 et les cumuls annuels des paies précédentes. Le CDRP ne connaît pas la province de résidence : il calcule ce que retient l'employeur de Gatineau, et ses montants sont ceux du relevé du cas `gatineau-single-30000`. Il ne calcule pas l'impôt du Québec (sa retenue provinciale vaut 0,00 $, laissée au TP-1015.F) : `withholding.quebec-tax` ne se vérifie que par cette feuille.

| Montant de l'oracle | Lignes du cas | Oracle | Feuille | Écart |
|---|---|---|---|---|
| Retenue d'impôt fédéral, somme des 10 paies | `withholding.federal-tax` | 1 152,50 $ | 1 152,50 $ | 0,00 $ |
| Cotisations au RPC (au RRQ au Québec), « Total pour ce dossier » de la paie 10 | `qpp.base` + `qpp.first-enhancement` | 1 669,50 $ | 1 669,50 $ | 0,00 $ |
| Cotisations au RPC2 (au RRQ2 au Québec), « Total pour ce dossier » de la paie 10 | `qpp.second-enhancement` | 0,00 $ | 0,00 $ | 0,00 $ |
| Retenues des cotisations supplémentaires du RPC (du RRQ au Québec), somme des 10 paies | `qpp.first-enhancement` + `qpp.second-enhancement` | 265,00 $ | 265,00 $ | 0,00 $ |
| Gains assurables, « Total pour ce dossier » de la paie 10 | `ei.insurable-earnings` | 30 000,00 $ | 30 000,00 $ | 0,00 $ |
| Cotisations à l'AE retenues, « Total pour ce dossier » de la paie 10 | `ei.premium` | 390,00 $ | 390,00 $ | 0,00 $ |
| Cotisations au RPC (au RRQ au Québec), « Total pour ce dossier » de la paie 10 | `qpp.base` + `qpp.first-enhancement` + `qpp.second-enhancement` + `ei.premium` | 2 059,50 $ | 2 059,50 $ | 0,00 $ |

### Calculateur de l'impôt de TaxTips.ca

Canadian Income Tax Calculator de TaxTips.ca (`taxtips-calculateur-impot-canada`, autorité C : un calculateur privé reconnu, faute d'oracle officiel complet de l'impôt de l'Ontario), capture `2026-11-25-taxtips-impot-ottawa-commuter-30000`, prise par le parcours `taxtips-ontario` de `tools/capture` : Ontario, 2026, né en 1986, revenu d'emploi de 30 000,00 $ (case 14 du T4), sans l'Allocation canadienne pour les travailleurs. Le calculateur arrondit chaque ligne au dollar et ne demande pas la province d'emploi : il suppose le RPC et l'AE au taux hors Québec. Il contrôle l'impôt de l'Ontario et le fédéral du cas inverse, aux crédits du RRQ près ; l'AE au taux hors Québec est ici l'AE et le RQAP retenus moins le paiement en trop du T2204.

| Montant de l'oracle | Lignes du cas | Oracle | Feuille | Écart |
|---|---|---|---|---|
| Deduction for enhanced CPP contributions on employment income, 22215 | `federal.qpp-enhanced-deduction` | 265,00 $ | 265,00 $ | 0,00 $ |
| Federal tax before non-refundable tax credits (A), Line 40400 | `federal.tax-on-taxable-income` | 4 163,00 $ | 4 162,90 $ | +0,10 $ |
| Basic personal amount, federal, Line 30000 | `federal.basic-personal-amount` | 16 452,00 $ | 16 452,00 $ | 0,00 $ |
| CPP on employment earnings (excluding enhanced CPP), federal, Line 30800 (1) | `federal.qpp-base-amount` | 1 312,00 $ | 1 404,50 $ | −92,50 $ |
| Employment insurance, federal, Lines 31200 | `federal.ei-premium-amount` | 489,00 $ | 489,00 $ | 0,00 $ |
| Canada employment credit amount, Line 31260 | `federal.canada-employment-amount` | 1 501,00 $ | 1 501,00 $ | 0,00 $ |
| Subtotal for non-refundable tax credits (B), federal, Line 33500 (2) | `federal.credit-amounts` | 19 754,00 $ | 19 846,50 $ | −92,50 $ |
| Line 33800 Non-refundable tax credits, federal (3) | `federal.non-refundable-credits` | 2 766,00 $ | 2 778,51 $ | −12,51 $ |
| Subtotal basic federal tax (zero if negative), Line 42900 (4) | `federal.basic-tax` | 1 397,00 $ | 1 384,39 $ | +12,61 $ |
| Fed Line 42000 Net federal tax (5) | `federal.net-tax` | 1 397,00 $ | 1 384,39 $ | +12,61 $ |
| ON tax before non-refundable tax credits (A), Line 40400 | `ontario.tax-on-taxable-income` | 1 502,00 $ | 1 501,62 $ | +0,38 $ |
| Basic personal amount, ON, Line 30000 | `ontario.basic-personal-amount` | 12 989,00 $ | 12 989,00 $ | 0,00 $ |
| CPP on employment earnings (excluding enhanced CPP), ON, Line 30800 (6) | `ontario.qpp-base-amount` | 1 312,00 $ | 1 404,50 $ | −92,50 $ |
| Employment insurance, ON, Lines 31200 | `ontario.ei-premium-amount` | 489,00 $ | 489,00 $ | 0,00 $ |
| Subtotal for non-refundable tax credits (B), ON, Line 33500 (7) | `ontario.credit-amounts` | 14 790,00 $ | 14 882,50 $ | −92,50 $ |
| Line 33800 Non-refundable tax credits, ON (8) | `ontario.non-refundable-credits` | 747,00 $ | 751,57 $ | −4,57 $ |
| Tax subtotal before dividend tax credits (A) - (C), ON (9) | `ontario.basic-tax` | 755,00 $ | 750,05 $ | +4,95 $ |
| Ontario provincial surtax | `ontario.surtax` | 0,00 $ | 0,00 $ | 0,00 $ |
| Subtotal basic ON tax (zero if negative), Line 42900 (10) | `ontario.tax-before-reduction` | 755,00 $ | 750,05 $ | +4,95 $ |
| Tax reduction - non-refundable, can’t exceed tax prior to reduction | `ontario.tax-reduction` | 0,00 $ | 0,00 $ | 0,00 $ |
| ON low income individuals and families tax (LIFT) credit - non-refundable (11) | `ontario.lift.credit` | 755,00 $ | 875,00 $ | −120,00 $ |
| Ontario health premium | `ontario.health-premium` | 300,00 $ | 300,00 $ | 0,00 $ |
| Provincial or territorial tax (zero if negative), Line 42800 | `ontario.tax` | 300,00 $ | 300,00 $ | 0,00 $ |
| Total federal and ON income taxes (12) | `total.income-tax` | 1 697,00 $ | 1 684,39 $ | +12,61 $ |
| CPP & enhanced CPP paid on employment income (13) | `qpp.base` + `qpp.first-enhancement` + `qpp.second-enhancement` | 1 577,00 $ | 1 669,50 $ | −92,50 $ |
| EI paid on employment income | `ei.premium` + `qpip.premium` − `ei.overpayment` | 489,00 $ | 489,00 $ | 0,00 $ |
| Total taxes, clawbacks, CPP/EI premiums (14) | `total.taxes-and-contributions` | 3 763,00 $ | 3 842,89 $ | −79,89 $ |

(1) Le calculateur ne demande pas le lieu de travail : il calcule un salarié d'un employeur de l'Ontario, le cas `ottawa-single-30000`. Ce cas attend 1 311,75 $, celui-ci 1 404,50 $, soit −92,75 $ : le cas `ottawa-single-30000` cotise au RPC, dont la cotisation de base (1 311,75 $, 4,95 %) donne les crédits, celui-ci au RRQ (1 404,50 $, 5,3 % des mêmes gains), soit 92,75 $ de montant de plus. Le reste de l'écart, +0,25 $, est l'arrondi au dollar du calculateur, l'écart du cas `ottawa-single-30000`.

(2) Le calculateur ne demande pas le lieu de travail : il calcule un salarié d'un employeur de l'Ontario, le cas `ottawa-single-30000`. Ce cas attend 19 753,75 $, celui-ci 19 846,50 $, soit −92,75 $ : le cas `ottawa-single-30000` cotise au RPC, dont la cotisation de base (1 311,75 $, 4,95 %) donne les crédits, celui-ci au RRQ (1 404,50 $, 5,3 % des mêmes gains), soit 92,75 $ de montant de plus. Le reste de l'écart, +0,25 $, est l'arrondi au dollar du calculateur, l'écart du cas `ottawa-single-30000`.

(3) Le calculateur ne demande pas le lieu de travail : il calcule un salarié d'un employeur de l'Ontario, le cas `ottawa-single-30000`. Ce cas attend 2 765,53 $, celui-ci 2 778,51 $, soit −12,98 $ : le cas `ottawa-single-30000` cotise au RPC, dont la cotisation de base (1 311,75 $, 4,95 %) donne les crédits, celui-ci au RRQ (1 404,50 $, 5,3 % des mêmes gains), soit 92,75 $ de montant de plus, donc 92,75 $ × 0,14 = 12,985 $ de crédit fédéral de plus. Le reste de l'écart, +0,47 $, est l'arrondi au dollar du calculateur, l'écart du cas `ottawa-single-30000`.

(4) Le calculateur ne demande pas le lieu de travail : il calcule un salarié d'un employeur de l'Ontario, le cas `ottawa-single-30000`. Ce cas attend 1 397,37 $, celui-ci 1 384,39 $, soit +12,98 $ : le cas `ottawa-single-30000` cotise au RPC, dont la cotisation de base (1 311,75 $, 4,95 %) donne les crédits, celui-ci au RRQ (1 404,50 $, 5,3 % des mêmes gains), soit 92,75 $ de montant de plus, donc 92,75 $ × 0,14 = 12,985 $ de crédit fédéral de plus. Le reste de l'écart, −0,37 $, est l'arrondi au dollar du calculateur, l'écart du cas `ottawa-single-30000`.

(5) Le calculateur ne demande pas le lieu de travail : il calcule un salarié d'un employeur de l'Ontario, le cas `ottawa-single-30000`. Ce cas attend 1 397,37 $, celui-ci 1 384,39 $, soit +12,98 $ : le cas `ottawa-single-30000` cotise au RPC, dont la cotisation de base (1 311,75 $, 4,95 %) donne les crédits, celui-ci au RRQ (1 404,50 $, 5,3 % des mêmes gains), soit 92,75 $ de montant de plus, donc 92,75 $ × 0,14 = 12,985 $ de crédit fédéral de plus. Le reste de l'écart, −0,37 $, est l'arrondi au dollar du calculateur, l'écart du cas `ottawa-single-30000`.

(6) Le calculateur ne demande pas le lieu de travail : il calcule un salarié d'un employeur de l'Ontario, le cas `ottawa-single-30000`. Ce cas attend 1 311,75 $, celui-ci 1 404,50 $, soit −92,75 $ : le cas `ottawa-single-30000` cotise au RPC, dont la cotisation de base (1 311,75 $, 4,95 %) donne les crédits, celui-ci au RRQ (1 404,50 $, 5,3 % des mêmes gains), soit 92,75 $ de montant de plus. Le reste de l'écart, +0,25 $, est l'arrondi au dollar du calculateur, l'écart du cas `ottawa-single-30000`.

(7) Le calculateur ne demande pas le lieu de travail : il calcule un salarié d'un employeur de l'Ontario, le cas `ottawa-single-30000`. Ce cas attend 14 789,75 $, celui-ci 14 882,50 $, soit −92,75 $ : le cas `ottawa-single-30000` cotise au RPC, dont la cotisation de base (1 311,75 $, 4,95 %) donne les crédits, celui-ci au RRQ (1 404,50 $, 5,3 % des mêmes gains), soit 92,75 $ de montant de plus. Le reste de l'écart, +0,25 $, est l'arrondi au dollar du calculateur, l'écart du cas `ottawa-single-30000`.

(8) Le calculateur ne demande pas le lieu de travail : il calcule un salarié d'un employeur de l'Ontario, le cas `ottawa-single-30000`. Ce cas attend 746,88 $, celui-ci 751,57 $, soit −4,69 $ : le cas `ottawa-single-30000` cotise au RPC, dont la cotisation de base (1 311,75 $, 4,95 %) donne les crédits, celui-ci au RRQ (1 404,50 $, 5,3 % des mêmes gains), soit 92,75 $ de montant de plus, donc 92,75 $ × 0,0505 = 4,683875 $ de crédit de l'Ontario de plus. Le reste de l'écart, +0,12 $, est l'arrondi au dollar du calculateur, l'écart du cas `ottawa-single-30000`.

(9) Le calculateur ne demande pas le lieu de travail : il calcule un salarié d'un employeur de l'Ontario, le cas `ottawa-single-30000`. Ce cas attend 754,74 $, celui-ci 750,05 $, soit +4,69 $ : le cas `ottawa-single-30000` cotise au RPC, dont la cotisation de base (1 311,75 $, 4,95 %) donne les crédits, celui-ci au RRQ (1 404,50 $, 5,3 % des mêmes gains), soit 92,75 $ de montant de plus, donc 92,75 $ × 0,0505 = 4,683875 $ de crédit de l'Ontario de plus. Le reste de l'écart, +0,26 $, est l'arrondi au dollar du calculateur, l'écart du cas `ottawa-single-30000`.

(10) Le calculateur ne demande pas le lieu de travail : il calcule un salarié d'un employeur de l'Ontario, le cas `ottawa-single-30000`. Ce cas attend 754,74 $, celui-ci 750,05 $, soit +4,69 $ : le cas `ottawa-single-30000` cotise au RPC, dont la cotisation de base (1 311,75 $, 4,95 %) donne les crédits, celui-ci au RRQ (1 404,50 $, 5,3 % des mêmes gains), soit 92,75 $ de montant de plus, donc 92,75 $ × 0,0505 = 4,683875 $ de crédit de l'Ontario de plus, avec la surtaxe qui en dépend. Le reste de l'écart, +0,26 $, est l'arrondi au dollar du calculateur, l'écart du cas `ottawa-single-30000`.

(11) Le calculateur ne demande pas le lieu de travail : il calcule un salarié d'un employeur de l'Ontario, le cas `ottawa-single-30000`. Ce montant ne dépend pas du lieu de travail : la ligne vaut ici 875,00 $, comme au cas `ottawa-single-30000`, et l'écart est celui de ce cas : TaxTips.ca affiche le CIPFR utilisé, limité à l'impôt de l'Ontario après la réduction (`ontario.tax-after-reduction`, 754,74 $, arrondi à 755 $), alors que la ligne `ontario.lift.credit` de la feuille est le crédit calculé de la ligne 20 de l'ON428-A (875,00 $), que la ligne 86 de l'ON428 ramène au même résultat : un impôt après le CIPFR nul et un impôt de l'Ontario de 300 $ des deux côtés (`ontario.tax`, écart nul). Une différence de présentation, pas une erreur de la feuille.

(12) Le calculateur ne demande pas le lieu de travail : il calcule un salarié d'un employeur de l'Ontario, le cas `ottawa-single-30000`. Ce cas attend 1 697,37 $, celui-ci 1 684,39 $, soit +12,98 $ : le cas `ottawa-single-30000` cotise au RPC, dont la cotisation de base (1 311,75 $, 4,95 %) donne les crédits, celui-ci au RRQ (1 404,50 $, 5,3 % des mêmes gains), soit 92,75 $ de montant de plus, donc 92,75 $ × 0,14 de crédit fédéral et 92,75 $ × 0,0505 de crédit de l'Ontario de plus. Le reste de l'écart, −0,37 $, est l'arrondi au dollar du calculateur, l'écart du cas `ottawa-single-30000`.

(13) Le calculateur ne demande pas le lieu de travail : il calcule un salarié d'un employeur de l'Ontario, le cas `ottawa-single-30000`. Ce cas attend 1 576,75 $, celui-ci 1 669,50 $, soit −92,75 $ : le cas inverse cotise au RRQ, 6,30 % au lieu de 5,95 % des gains de base (26 500,00 $), la deuxième cotisation supplémentaire étant la même. Le reste de l'écart, +0,25 $, est l'arrondi au dollar du calculateur, l'écart du cas `ottawa-single-30000`.

(14) Le calculateur ne demande pas le lieu de travail : il calcule un salarié d'un employeur de l'Ontario, le cas `ottawa-single-30000`. Ce cas attend 3 763,12 $, celui-ci 3 842,89 $, soit −79,77 $ : le cas inverse cotise au RRQ, 6,30 % au lieu de 5,95 % des gains de base (26 500,00 $), la deuxième cotisation supplémentaire étant la même, moins les crédits plus élevés (le cas `ottawa-single-30000` cotise au RPC, dont la cotisation de base (1 311,75 $, 4,95 %) donne les crédits, celui-ci au RRQ (1 404,50 $, 5,3 % des mêmes gains), soit 92,75 $ de montant de plus, donc 92,75 $ × 0,14 de crédit fédéral et 92,75 $ × 0,0505 de crédit de l'Ontario de plus). Le reste de l'écart, −0,12 $, est l'arrondi au dollar du calculateur, l'écart du cas `ottawa-single-30000`.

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

Calculateur de prestations pour enfants et familles de l'ARC (`cra-calculateur-prestations-enfants-familles`, autorité A, version du 2026-10-17 affichée sur ses pages), capture `2026-11-25-cra-cfbc-ottawa-commuter-30000`, prise par le parcours `cra-cfbc` de `tools/capture` : année de base 2025 (versements de juillet 2026 à juin 2027), résident du Canada en Ontario, célibataire, sans enfant, né le 1er janvier 1986, sans supplément pour personnes handicapées, le revenu net de la ligne `federal.net-income` et le revenu d'emploi comme revenu de travail, le loyer de 18 000,00 $, sans impôt foncier, hors du Nord de l'Ontario et d'une résidence étudiante. Le parcours écrit la somme des versements de la période à côté de chaque montant affiché (quatre trimestres de l'ACEBE, douze mois de la Prestation Trillium) ; un montant que le calculateur n'affiche pas vaut zéro.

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
