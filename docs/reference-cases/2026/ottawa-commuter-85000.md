# Cas de référence 2026 : résident d'Ottawa qui travaille à Gatineau, 85 000,00 $

Feuille de calcul du cas `ottawa-commuter-85000`, le cas inverse du navetteur : un résident d'Ottawa dont l'employeur est à Gatineau. Écrite à la main avant le code (`docs/architecture.md`, D5), depuis les règles de `docs/research/navetteur.md` (tâches 2.1 et 2.2). Ses valeurs attendues sont dans [`data/reference-cases/2026/ottawa-commuter-85000.json`](../../../data/reference-cases/2026/ottawa-commuter-85000.json), statut `captured` (relevées par un agent, à contre-vérifier par le mainteneur). Le format des cas et les identifiants de ligne sont dans [`data/reference-cases/README.md`](../../../data/reference-cases/README.md). Une comparaison avec un lieu de travail à Gatineau met ce cas en face de `gatineau-single-85000` ; l'effet du lieu de travail se lit contre `ottawa-single-85000`, le même foyer dont l'employeur est à Ottawa.

## Foyer

Résident d'Ottawa, moins de 65 ans, seul (célibataire au 31 décembre, vit seul), sans enfant, locataire, un seul revenu d'emploi de 85 000,00 $ d'un employeur du Québec pour lequel il travaille à Gatineau toute l'année (province d'emploi : le Québec), payé en dix paies égales de 8 500,00 $, aucune autre déduction ni aucun autre crédit, dans la même situation depuis plusieurs années.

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
- **Retenues exactes des cotisations.** Sur l'année, l'employeur a retenu exactement les cotisations requises : case 17 du T4 4 479,30 $ (`qpp.base` plus `qpp.first-enhancement`), case 17A 416,00 $, case 18 895,70 $, case 55 365,50 $. Le RC381 donne alors des lignes 53, 60 et 68 nulles (sa ligne 40, 4 479,30 $ × 84,1270 %, redonne au cent la cotisation de base requise) et passe par la partie 3b.
- **RC381 de 2025 avec les valeurs de 2026.** Un résident d'une autre province qui a cotisé au RRQ remplit le RC381 au lieu de l'annexe 8 (`cra-guide-5000-g-2025`, ligne 30800). Sa partie 2 donne douze mois aux lignes A et B et aucun mois de résidence au Québec : la ligne 6 vaut 0,00000 et la partie 3 passe par les lignes 27 à 46. Les maximums de 2026 de `data/` remplacent ceux de 2025 : ligne G 74 600 $, ligne H 10 400 $, ligne I 85 000 $, ligne J 3 500 $. Le pourcentage de la ligne 40, 84,1270 % (5,3 % sur 6,3 %), est le même en 2026.
- **Traitement fiscal du RRQ.** Celui que l'ARC applique au RRQ (`quebec-payroll $.qpp.federalTaxTreatment`) : la cotisation de base, à 5,3 %, donne le crédit de la ligne 30800 et de la ligne 58240 de l'ON428 (note (2) du formulaire), les suppléments se déduisent (ligne 22215), aux mêmes montants que ceux du RPC du cas `ottawa-single-85000` (1 % et 4 % des mêmes gains) : le revenu net et le revenu imposable sont les siens.
- **T2204 de 2025 avec les valeurs de 2026.** Un résident de l'Ontario qui a payé des cotisations au RQAP les compte avec l'AE à la ligne 4 (cases 18 et 55 du T4) : la ligne 10 calcule l'AE au taux hors Québec, 1,63 % (`payroll $.ei.employeeRate`), et la ligne 15 rend l'excédent, AE et RQAP compris (ligne 45000). Le RQAP retenu, qu'un résident de l'Ontario ne doit pas, revient par ce paiement en trop ; le crédit de la ligne 31200 est la ligne 16, l'AE au taux hors Québec. Sur l'année, l'AE du cas inverse est celle d'un salarié d'Ottawa (`docs/research/navetteur.md`, section 3).
- **Numéros de ligne.** Les numéros de 2025 sont supposés inchangés en 2026. Les montants imprimés sur les formulaires de 2025 (16 129 $, 1 471 $, 12 747 $, 5 710 $, 7 307 $, 294 $, les constantes des colonnes) sont remplacés par ceux de 2026 de `data/`.
- **Crédit d'impôt compensatoire (ligne 34990).** Aucun paramètre de 2026 dans `data/`. En 2025, la feuille de travail fédérale le calcule sur l'excédent de la ligne 33800 sur l'impôt de la première tranche : il est nul dès que la ligne 33800 est sous cet impôt. Ici, la ligne 33800 vaut 3 198,21 $, sous l'impôt de 2026 de la première tranche (8 193,22 $) : la feuille le prend nul, en supposant la même forme en 2026.
- **Réduction de l'impôt de l'Ontario.** La réduction de base de 2026 (300 $, `$.taxReduction.basicAmount`) remplace les 294 $ imprimés sur l'ON428 de 2025 (ligne 74) ; la ligne 78 la multiplie par 2 (`$.taxReduction.multiplier`).
- **Ordre de la réduction, du CIPFR et de la contribution-santé** : celui de l'ON428 de 2025, comme le demandait la tâche 1.7. La réduction (ligne 80) s'applique à l'impôt de base plus la surtaxe (ligne 73), puis le CIPFR (ligne 85) à ce qui reste (ligne 84), sans que le résultat devienne négatif (ligne 86), puis la contribution-santé s'ajoute (ligne 89), sans être réduite par l'un ni l'autre.
- **CIPFR.** Une personne seule remplit la partie A de l'ON428-A, sur le seuil individuel (`$.lowIncomeTaxCredit.individualThreshold`) : le seuil familial (`familyThreshold`) ne sert pas. Le revenu d'emploi de la ligne 3 est la ligne 10100 (la ligne 10400 est nulle).
- **Contribution-santé.** La grille de la ligne 89 de l'ON428 de 2025 et la formule V2 du T4127 de 2026 (page 23) donnent les mêmes paliers : les paliers de `data/` (`$.healthPremium`) sont ceux du T4127.
- **Impôt du Québec retenu.** L'impôt du Québec que l'employeur retient (case E du relevé 1) entre à la ligne 43700 de la T1 d'un résident de l'Ontario (`docs/research/navetteur.md`, section 4) : l'ARC le crédite comme un impôt retenu, et le résident ne produit pas de déclaration du Québec. Aucun transfert de la ligne 43800, réservé aux résidents du Québec.
- **Retenues d'impôt : dix paies** (fréquence fixée par 2.1, celle du parcours `cra-pdoc`). Dix paies égales de 8 500,00 $, le 15 de chaque mois de mars à décembre 2026, code de demande 1 au TD1 fédéral et le montant personnel de base seul au TP-1015.3, avec à chaque paie les cotisations cumulées des paies précédentes. L'impôt fédéral suit l'option 1 du T4127 pour un employé du Québec : A = P × (I − F5A) (étape 1, page 13), T3 = R × A − K − K1 − K2Q − K4 (étape 2, K2Q comptant la cotisation de base au RRQ, l'AE et le RQAP de la paie annualisée, ou leurs maximums une fois atteints), T1 = T3 − 0,165 × T3 (étape 3, l'abattement du Québec, page 16) et T = T1 ÷ P. L'impôt du Québec suit la partie 2.1.1 du TP-1015.F : I = P × (G − H − CSA) (H, la déduction pour travailleur de la paie, 6 % au plus 1 450 $ ÷ P ; CSA, la déduction des cotisations supplémentaires au RRQ), Y = T × I − K − E (E = 0,14 × le montant personnel de base) et A = Y ÷ P.
- **Acomptes provisionnels** (décision du mainteneur : une situation établie depuis plusieurs années, au même revenu). L'impôt net à payer d'un résident de l'Ontario se compare à 3 000 $ (`federal-settlement $.instalments.otherResidentThreshold`), cette année et l'une des deux années précédentes.

## Cotisations

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `qpp.contributory-earnings` | Gains soumis aux cotisations de base et aux premières cotisations supplémentaires au RRQ | RC381, partie 3, ligne 38 | ligne 31 : le moins élevé de la ligne 2 (85 000,00 $, case 26 du T4 dont la province d'emploi est le Québec, ligne 1 nulle, donc ligne 6 à 0,00000 et lignes 7 à 10 nulles) et de la ligne 27 (85 000,00 $, ligne I de la partie 2) = 85 000,00 $ ; ligne 36 : 85 000,00 $ − ligne 35 (10 400,00 $) = 74 600,00 $ ; ligne 38 : 74 600,00 $ − ligne 37 (3 500,00 $, ligne J) = 71 100,00 $ | `quebec-payroll $.qpp.maximumPensionableEarnings`, `quebec-payroll $.qpp.basicExemption`, `quebec-payroll $.qpp.additionalMaximumPensionableEarnings` | 71 100,00 $ |
| `qpp.second-contributory-earnings` | Gains soumis aux deuxièmes cotisations supplémentaires au RRQ | RC381, partie 3, ligne 35 | lignes 32 à 34 : 85 000,00 $ (ligne 31) − ligne 33 (74 600,00 $ : ligne G de la partie 2 moins la ligne 8, nulle) = 10 400,00 $ ; ligne 35 : le moins élevé de la ligne 30 (10 400,00 $, ligne H moins la ligne 10, nulle) et de la ligne 34 = 10 400,00 $ | `quebec-payroll $.qpp.additionalMaximumPensionableEarnings`, `quebec-payroll $.qpp.maximumPensionableEarnings` | 10 400,00 $ |
| `qpp.base` | Cotisation de base au RRQ | RC381, partie 3, ligne 42 | 71 100,00 $ × 0,053 = 3 768,30 $ | `quebec-payroll $.qpp.baseRate` | 3 768,30 $ |
| `qpp.first-enhancement` | Première cotisation supplémentaire au RRQ | RC381, partie 3, ligne 43 | 71 100,00 $ × 0,01 = 711,00 $ | `quebec-payroll $.qpp.firstEnhancementRate` | 711,00 $ |
| `qpp.second-enhancement` | Deuxième cotisation supplémentaire au RRQ | RC381, partie 3, ligne 46 | 10 400,00 $ × 0,04 = 416,00 $ | `quebec-payroll $.qpp.secondEnhancementRate` | 416,00 $ |
| `ei.insurable-earnings` | Rémunération assurable | T2204, ligne 1 (case 24 du T4) | le moins élevé de 85 000,00 $ et 68 900,00 $ = 68 900,00 $ | `payroll $.ei.maximumInsurableEarnings` | 68 900,00 $ |
| `ei.premium` | Cotisation de l'employé à l'assurance-emploi, au taux du Québec | T2204, ligne 4 (case 18 du T4) | retenue par l'employeur du Québec, au taux du Québec : 68 900,00 $ × 0,013 = 895,70 $ | `payroll $.ei.quebecEmployeeRate` | 895,70 $ |
| `qpip.insurable-earnings` | Gains assurables du RQAP | T2204, ligne 4 (case 56 du T4) | le moins élevé de 85 000,00 $ et 103 000,00 $ = 85 000,00 $, les gains de la case 55 | `quebec-payroll $.qpip.maximumInsurableEarnings` | 85 000,00 $ |
| `qpip.premium` | Cotisation de l'employé au RQAP | T2204, ligne 4 (case 55 du T4) | retenue par l'employeur du Québec : 85 000,00 $ × 0,0043 = 365,50 $ | `quebec-payroll $.qpip.employeeRate` | 365,50 $ |
| `ei.overpayment` | Paiement en trop d'assurance-emploi | T2204, ligne 15 (puis T1, 45000) | ligne 9 = ligne 6 = ligne 4 (résident ailleurs qu'au Québec, cases 18 et 55) : 895,70 $ + 365,50 $ = 1 261,20 $ ; ligne 7 : ligne 3 (= ligne 1, ligne 2 nulle) − 2 000,00 $ = 66 900,00 $ ; ligne 8 : 1 261,20 $ − 66 900,00 $, jamais négatif = 0,00 $ ; ligne 10 : 68 900,00 $ × 0,0163 = 1 123,07 $ ; ligne 13 : 1 261,20 $ − 1 123,07 $ = 138,13 $ ; ligne 14 : le plus élevé des lignes 8 et 13 = 138,13 $ ; ligne 15 : le moins élevé des lignes 9 et 14 = 138,13 $, plus de 1 $ | `payroll $.ei.employeeRate`, `federal-settlement $.eiOverpayment.minimumInsurableEarnings` | 138,13 $ |

## Impôt fédéral

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `federal.employment-income` | Revenus d'emploi | T1, 10100 | revenu d'emploi brut du foyer, case 14 du T4 : 85 000,00 $ | aucune : lignes précédentes | 85 000,00 $ |
| `federal.qpp-enhanced-deduction` | Déduction pour les cotisations bonifiées au RRQ | RC381, partie 3b, ligne 93 (puis T1, 22215) | ligne 88 = ligne 82 = ligne 59, qui reprend la ligne 43 (`qpp.first-enhancement` 711,00 $) ; ligne 92 = ligne 89 = ligne 67, qui reprend la ligne 46 (`qpp.second-enhancement` 416,00 $) ; 711,00 $ + 416,00 $ = 1 127,00 $ | `quebec-payroll $.qpp.federalTaxTreatment.deductionRate`, `quebec-payroll $.qpp.federalTaxTreatment.secondEnhancementDeductedShare` | 1 127,00 $ |
| `federal.net-income` | Revenu net | T1, 23600 | 85 000,00 $ − 1 127,00 $ = 83 873,00 $ (aucune autre déduction, ligne 23500 nulle) | aucune : lignes précédentes | 83 873,00 $ |
| `federal.taxable-income` | Revenu imposable | T1, 26000 | ligne 23600, aucune déduction de l'étape 4 : 83 873,00 $ | aucune : lignes précédentes | 83 873,00 $ |
| `federal.tax-on-taxable-income` | Impôt fédéral sur le revenu imposable | T1, étape 5, partie A, ligne 76 (puis 40400) | colonne 2 : constante de la ligne 75 8 193,22 $ (impôt des tranches inférieures, 58 523 × 0,14 = 8 193,22, au cent) + (83 873,00 $ − 58 523,00 $) × 0,205 = 5 196,75 $ ; total 13 389,97 $ | `federal $.brackets[0].rate`, `federal $.brackets[0].upTo`, `federal $.brackets[1].rate`, `federal $.brackets[1].upTo` | 13 389,97 $ |
| `federal.basic-personal-amount` | Montant personnel de base | T1, 30000 | ligne 23600 (83 873,00 $) de 181 440,00 $ ou moins : maximum 16 452,00 $ | `federal $.basicPersonalAmount.maximum`, `federal $.basicPersonalAmount.minimum`, `federal $.basicPersonalAmount.reductionStartsAbove`, `federal $.basicPersonalAmount.reductionEndsAt` | 16 452,00 $ |
| `federal.qpp-base-amount` | Cotisations de base au RRQ pour les revenus d'emploi | RC381, partie 3b, ligne 81 (puis T1, 30800) | ligne 53 : ligne 49 (= ligne 48 = ligne 40 : case 17 du T4, 4 479,30 $, × 84,1270 % = 3 768,300711, arrondi à 3 768,30 $) − ligne 52 (= ligne 51 = ligne 42, 3 768,30 $) = 0,00 $ ; lignes 60 et 68 nulles aussi, donc ligne 69 nulle et partie 3b ; ligne 81 = ligne 79 = ligne 75 = ligne 52 (ligne 80 nulle) : `qpp.base` = 3 768,30 $ | `quebec-payroll $.qpp.federalTaxTreatment.creditRate` | 3 768,30 $ |
| `federal.ei-premium-amount` | Cotisations à l'assurance-emploi | T2204, ligne 16 (puis T1, 31200) | le moins élevé de la ligne 7 (66 900,00 $), de la ligne 9 (1 261,20 $) et de la ligne 12 (= ligne 10, 1 123,07 $) = 1 123,07 $ | aucune : lignes précédentes | 1 123,07 $ |
| `federal.canada-employment-amount` | Montant canadien pour emploi | T1, 31260 | le moins élevé de 1 501,00 $ et de la ligne 10100 (85 000,00 $) = 1 501,00 $ | `federal $.canadaEmploymentAmount` | 1 501,00 $ |
| `federal.credit-amounts` | Total des montants des crédits non remboursables | T1, 33500 | 16 452,00 $ + 3 768,30 $ + 1 123,07 $ + 1 501,00 $ = 22 844,37 $ (lignes 30000, 30800, 31200 et 31260) | aucune : lignes précédentes | 22 844,37 $ |
| `federal.non-refundable-credits` | Crédits d'impôt non remboursables fédéraux | T1, 33800 (puis 35000) | 22 844,37 $ × 0,14 = 3 198,2118, arrondi à 3 198,21 $ ; lignes 34900 et 34990 nulles | `federal $.nonRefundableCreditRate` | 3 198,21 $ |
| `federal.basic-tax` | Impôt fédéral de base | T1, 42900 | 13 389,97 $ − 3 198,21 $ = 10 191,76 $ (lignes 40424 à 40427 nulles) | aucune : lignes précédentes | 10 191,76 $ |
| `federal.net-tax` | Impôt fédéral net | T1, 42000 | aucun crédit des lignes 40500 à 41800 : 10 191,76 $ | aucune : lignes précédentes | 10 191,76 $ |

## Impôt de l'Ontario

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `ontario.tax-on-taxable-income` | Impôt de l'Ontario sur le revenu imposable | ON428, partie A, ligne 8 (puis 51) | colonne 2 : constante de la ligne 7 2 721,50 $ (impôt des tranches inférieures, 53 891 × 0,0505 = 2 721,4955, au cent) + (83 873,00 $ − 53 891,00 $) × 0,0915 = 2 743,353, arrondi à 2 743,35 $ ; total 5 464,85 $ | `ontario $.brackets[0].rate`, `ontario $.brackets[0].upTo`, `ontario $.brackets[1].rate`, `ontario $.brackets[1].upTo` | 5 464,85 $ |
| `ontario.basic-personal-amount` | Montant personnel de base de l'Ontario | ON428, 58040 (ligne 9) | montant de 2026 : 12 989,00 $ | `ontario $.basicPersonalAmount` | 12 989,00 $ |
| `ontario.qpp-base-amount` | Cotisations de base au RRQ | ON428, 58240 (ligne 19) | ligne 81 du RC381 (ligne 30800 de la T1), note (2) du formulaire : 3 768,30 $ | `quebec-payroll $.qpp.federalTaxTreatment.creditRate` | 3 768,30 $ |
| `ontario.ei-premium-amount` | Cotisations à l'assurance-emploi | ON428, 58300 (ligne 21) | ligne 16 du T2204 (ligne 31200 de la T1) : 1 123,07 $ | aucune : lignes précédentes | 1 123,07 $ |
| `ontario.credit-amounts` | Total des montants des crédits non remboursables de l'Ontario | ON428, 58800 (ligne 44) | 12 989,00 $ + 3 768,30 $ + 1 123,07 $ = 17 880,37 $ (lignes 10 à 17, 20, 22, 23 et 27 à 43 nulles) | aucune : lignes précédentes | 17 880,37 $ |
| `ontario.non-refundable-credits` | Crédits d'impôt non remboursables de l'Ontario | ON428, 58840 (ligne 46), puis 61500 (ligne 50) | 17 880,37 $ × 0,0505 = 902,958685, arrondi à 902,96 $ ; dons (lignes 47 à 49) nuls | `ontario $.nonRefundableCreditRate` | 902,96 $ |
| `ontario.basic-tax` | Impôt de l'Ontario après les crédits non remboursables | ON428, partie C, ligne 53 (puis 61, 62 et 65) | 5 464,85 $ − 902,96 $ = 4 561,89 $ (lignes 54 à 60 et 64 nulles, donc lignes 53, 61, 62 et 65 égales) | aucune : lignes précédentes | 4 561,89 $ |
| `ontario.surtax` | Surtaxe de l'Ontario | ON428, partie C, lignes 66 à 68 | ligne 65 (4 561,89 $) de 5 818,00 $ ou moins : 0,00 $ | `ontario $.surtax[0].threshold`, `ontario $.surtax[0].rate`, `ontario $.surtax[1].threshold`, `ontario $.surtax[1].rate` | 0,00 $ |
| `ontario.tax-before-reduction` | Impôt de l'Ontario avant la réduction | ON428, partie C, ligne 69 (puis 71 et 73) | 4 561,89 $ + 0,00 $ = 4 561,89 $ (lignes 70 et 72 nulles) | aucune : lignes précédentes | 4 561,89 $ |
| `ontario.tax-reduction` | Réduction de l'impôt de l'Ontario | ON428, partie C, lignes 74 à 80 | ligne 78 : 300,00 $ × 2 = 600,00 $ ; moins la ligne 73 (4 561,89 $), jamais négatif, au plus la ligne 73 = 0,00 $ | `ontario $.taxReduction.basicAmount`, `ontario $.taxReduction.multiplier` | 0,00 $ |
| `ontario.tax-after-reduction` | Impôt de l'Ontario après la réduction | ON428, partie C, ligne 81 (puis 83 et 84) | 4 561,89 $ − 0,00 $ = 4 561,89 $ (ligne 82 nulle) | aucune : lignes précédentes | 4 561,89 $ |
| `ontario.lift.maximum` | Crédit maximal admissible (CIPFR) | ON428-A, ligne 5 (puis 14) | lignes 1 à 5 : 85 000,00 $ × 0,0505 = 4 292,50 $, maximum 875,00 $ : 875,00 $ | `ontario $.lowIncomeTaxCredit.maximum`, `ontario $.lowIncomeTaxCredit.employmentIncomeRate` | 875,00 $ |
| `ontario.lift.adjusted-net-income` | Revenu net rajusté (CIPFR) | ON428-A, ligne 13 (puis 15) | ligne 23600 (83 873,00 $), lignes 7, 8, 10 et 11 nulles : 83 873,00 $ | aucune : lignes précédentes | 83 873,00 $ |
| `ontario.lift.reduction` | Réduction du crédit selon le revenu (CIPFR) | ON428-A, partie A, ligne 19 | lignes 15 à 19 : (83 873,00 $ − 32 500,00 $), jamais négatif, × 0,05 = 2 568,65 $ | `ontario $.lowIncomeTaxCredit.individualThreshold`, `ontario $.lowIncomeTaxCredit.reductionRate` | 2 568,65 $ |
| `ontario.lift.credit` | Crédit d'impôt pour les personnes et les familles à faible revenu | ON428-A, partie A, ligne 20 (puis ON428, 62140, ligne 85) | ligne 20 : 875,00 $ − 2 568,65 $, jamais négatif = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `ontario.tax-after-lift` | Impôt de l'Ontario après le CIPFR | ON428, partie C, ligne 86 (puis 88) | ligne 86 : 4 561,89 $ − 0,00 $, jamais négatif = 4 561,89 $ (ligne 87 nulle, donc ligne 88 égale) | aucune : lignes précédentes | 4 561,89 $ |
| `ontario.health-premium` | Contribution-santé de l'Ontario | ON428, partie C, ligne 89 et sa grille | palier de plus de 72 000,00 $ : le moins élevé de 750,00 $ et de 600,00 $ + (83 873,00 $ − 72 000,00 $) × 0,25 = 3 568,25 $ : 750,00 $ | `ontario $.healthPremium[3].threshold`, `ontario $.healthPremium[3].base`, `ontario $.healthPremium[3].rate`, `ontario $.healthPremium[3].maximum` | 750,00 $ |
| `ontario.tax` | Impôt de l'Ontario | ON428, partie C, ligne 90 (puis T1, 42800) | 4 561,89 $ + 750,00 $ = 5 311,89 $ | aucune : lignes précédentes | 5 311,89 $ |

## Total

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `total.contributions` | Cotisations de l'année (RRQ, AE et RQAP) | aucun : somme propre au simulateur | RRQ 3 768,30 $ + 711,00 $ + 416,00 $ + AE 895,70 $ + RQAP 365,50 $ − paiement en trop de la ligne 45000 138,13 $ = 6 018,37 $, soit le RRQ (4 895,30 $) et l'AE au taux hors Québec (1 123,07 $), le RQAP n'étant pas dû par un résident de l'Ontario | aucune : lignes précédentes | 6 018,37 $ |
| `total.income-tax` | Impôt fédéral net et impôt de l'Ontario | T1, 43500 | ligne 42000 10 191,76 $ + ligne 42800 5 311,89 $ = 15 503,65 $ (lignes 42100 à 42200 nulles) | aucune : lignes précédentes | 15 503,65 $ |
| `total.taxes-and-contributions` | Impôts et cotisations | aucun : somme propre au simulateur | 15 503,65 $ + 6 018,37 $ = 21 522,02 $ | aucune : lignes précédentes | 21 522,02 $ |

## Retenues sur la paie

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `withholding.federal-tax` | Impôt fédéral retenu sur la paie | T4127, étape 6, T = (T1 / P) + L des employés du Québec, 10 paies | somme des retenues fédérales des 10 paies, avec l'abattement (tableau « Retenues de chaque paie ») : 8 × 854,74 $ + 845,58 $ + 810,49 $ = 8 493,99 $ | `federal $.brackets[0].rate`, `federal $.brackets[1].rate`, `federal $.brackets[2].rate`, `federal $.brackets[3].rate`, `federal $.brackets[4].rate`, `federal $.brackets[0].upTo`, `federal $.brackets[1].upTo`, `federal $.brackets[2].upTo`, `federal $.brackets[3].upTo`, `federal-withholding $.taxConstants[0]`, `federal-withholding $.taxConstants[1]`, `federal-withholding $.taxConstants[2]`, `federal-withholding $.taxConstants[3]`, `federal-withholding $.taxConstants[4]`, `federal $.nonRefundableCreditRate`, `federal $.basicPersonalAmount.maximum`, `federal $.basicPersonalAmount.minimum`, `federal $.basicPersonalAmount.reductionStartsAbove`, `federal $.basicPersonalAmount.reductionEndsAt`, `federal $.canadaEmploymentAmount`, `quebec-payroll $.qpp.baseRate`, `quebec-payroll $.qpp.firstEnhancementRate`, `quebec-payroll $.qpp.secondEnhancementRate`, `payroll $.ei.quebecEmployeeRate`, `quebec-payroll $.qpip.employeeRate`, `federal $.quebecAbatementRate` | 8 493,99 $ |
| `withholding.quebec-tax` | Impôt du Québec retenu sur la paie | TP-1015.F, partie 2.1.1, étapes 1 à 3, A = (Y ÷ P) + L, 10 paies | somme des retenues du Québec des 10 paies (tableau « Retenues de chaque paie ») : 8 × 1 034,94 $ + 1 024,77 $ + 985,82 $ = 10 290,11 $ | `quebec $.brackets[0].rate`, `quebec $.brackets[1].rate`, `quebec $.brackets[2].rate`, `quebec $.brackets[3].rate`, `quebec $.brackets[0].upTo`, `quebec $.brackets[1].upTo`, `quebec $.brackets[2].upTo`, `quebec-withholding $.taxConstants[0]`, `quebec-withholding $.taxConstants[1]`, `quebec-withholding $.taxConstants[2]`, `quebec-withholding $.taxConstants[3]`, `quebec $.nonRefundableCreditRate`, `quebec $.basicPersonalAmount`, `quebec $.workerDeduction.rate`, `quebec $.workerDeduction.maximum`, `quebec-payroll $.qpp.baseRate`, `quebec-payroll $.qpp.firstEnhancementRate`, `quebec-payroll $.qpp.secondEnhancementRate` | 10 290,11 $ |

## Solde de la déclaration et acomptes

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `settlement.federal.tax-withheld` | Impôt total retenu | T1, 43700 (case 22 du T4 et case E du relevé 1) | 8 493,99 $ + 10 290,11 $ = 18 784,10 $, l'impôt du Québec retenu compris | aucune : lignes précédentes | 18 784,10 $ |
| `instalments.federal.quarterly` | Acompte provisionnel fédéral de chaque trimestre | Page de l'ARC sur les acomptes, « Impôt net à payer en 2026 » | impôt net à payer : 15 503,65 $ − 18 784,10 $ − 138,13 $ = −3 418,58 $, pas plus de 3 000,00 $ : aucun acompte, 0,00 $ | `federal-settlement $.instalments.otherResidentThreshold` | 0,00 $ |
| `settlement.federal.balance` | Solde dû (positif) ou remboursement (négatif) de la déclaration fédérale | T1, 167 (puis 48400 ou 48500) | ligne 149 (= 43500, 15 503,65 $) − ligne 166 (48200 : 43700 18 784,10 $ + 44000 0,00 $ + 44800 0,00 $ + 45000 138,13 $ + 47600 0,00 $ = 18 922,23 $) = −3 418,58 $, un remboursement (ligne 48400) | aucune : lignes précédentes | -3 418,58 $ |

## Impôts et cotisations

Total « impôts et cotisations » : **21 522,02 $**, soit l'impôt fédéral net (10 191,76 $), l'impôt de l'Ontario (5 311,89 $) et les cotisations de l'année au RRQ et à l'AE (6 018,37 $). Le cas `ottawa-single-85000` donne 21 320,58 $ : l'écart, +201,44 $, vient du RRQ au lieu du RPC (une cotisation plus élevée, un crédit fédéral et de l'Ontario plus élevé).

Trésorerie : l'employeur retient 18 784,10 $ d'impôt (fédéral 8 493,99 $, Québec 10 290,11 $) ; la déclaration fédérale rembourse 3 418,58 $, le RQAP retenu compris par le paiement en trop de la ligne 45000 (138,13 $).

## Retenues de chaque paie

Le tableau suit le T4127 (option 1) pour l'impôt fédéral d'un employé dont la province d'emploi est le Québec, et la partie 2.1.1 du TP-1015.F pour l'impôt du Québec. I est la paie, C, C2, AE et RQAP les cotisations retenues sur la paie (C ne dépasse jamais 4 479,30 $ moins les cotisations déjà retenues, C2 416,00 $, l'AE 895,70 $, le RQAP 442,90 $), F5 la déduction des cotisations supplémentaires de la paie (C × 0,01 ÷ 0,063 + C2), A le revenu imposable annuel, R et K le taux et la constante de la tranche de A, K1 = 0,14 × le montant personnel de base, K2Q = 0,14 × (la cotisation de base au RRQ de la paie annualisée, au plus 3 768,30 $) + 0,14 × (l'AE annualisée, au plus 895,70 $) + 0,14 × (le RQAP annualisé, au plus 442,90 $), K4 = 0,14 × le moins élevé de A et 1 501 $, T1 = T3 moins l'abattement de 16,5 % ; H, CSA et I (TP-1015.F) donnent le revenu annuel du Québec, T et K le taux et la constante de sa tranche, Y l'impôt du Québec de l'année ; une ligne regroupe les paies identiques.

| Paies | I | C (RRQ) | C2 | AE | RQAP | F5 | A | R et K | K1 | K2Q | K4 | T3 | T1 | Fédéral (T1 ÷ 10) | H | CSA | I (TP-1015.F) | T et K | Y | Québec (Y ÷ 10) |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 à 8 | 8 500,00 $ | 513,45 $ | 0,00 $ | 110,50 $ | 36,55 $ | 81,50 $ | 84 185,00 $ | 0,205 et 3 804,00 $ | 2 303,28 $ | 704,13 $ | 210,14 $ | 10 236,38 $ | 8 547,38 $ | 854,74 $ | 145,00 $ | 81,50 $ | 82 735,00 $ | 0,19 et 2 717,00 $ | 10 349,37 $ | 1 034,94 $ |
| 9 | 8 500,00 $ | 371,70 $ | 76,00 $ | 11,70 $ | 36,55 $ | 135,00 $ | 83 650,00 $ | 0,205 et 3 804,00 $ | 2 303,28 $ | 704,13 $ | 210,14 $ | 10 126,70 $ | 8 455,79 $ | 845,58 $ | 145,00 $ | 135,00 $ | 82 200,00 $ | 0,19 et 2 717,00 $ | 10 247,72 $ | 1 024,77 $ |
| 10 | 8 500,00 $ | 0,00 $ | 340,00 $ | 0,00 $ | 36,55 $ | 340,00 $ | 81 600,00 $ | 0,205 et 3 804,00 $ | 2 303,28 $ | 704,13 $ | 210,14 $ | 9 706,45 $ | 8 104,89 $ | 810,49 $ | 145,00 $ | 340,00 $ | 80 150,00 $ | 0,19 et 2 717,00 $ | 9 858,22 $ | 985,82 $ |

## Relevés d'oracle

Chaque relevé compare les montants d'un oracle aux lignes du cas (tâche 1.11, `data/reference-cases/README.md`) : le montant de l'oracle sans son signe, le montant attendu (les lignes du cas qu'il couvre) et l'écart, oracle moins feuille. Un écart d'au plus un dollar est l'arrondi de l'oracle ou des paies ; chaque écart de plus d'un dollar a son explication sous le tableau. Aucun oracle ne calcule les déclarations annuelles d'une personne dont l'employeur est de l'autre côté de la rivière : les lignes `settlement.*` et `instalments.*` ne se vérifient que par cette feuille (D5).

### Calculateur en direct de retenues sur la paie de l'ARC

Calculateur en direct de retenues sur la paie de l'ARC (`cra-cdrp`, autorité A, version du 2026-10-28 affichée sur ses pages), capture `2026-11-25-cra-cdrp-ottawa-commuter-85000`, prise par le parcours `cra-pdoc` de `tools/capture`, qui prend la province d'emploi du lieu de travail du cas : le Québec. Il rejoue l'année en dix paies de 8 500,00 $, datées du 15 mars au 15 décembre 2026, avec le code de demande 1 et les cumuls annuels des paies précédentes. Le CDRP ne connaît pas la province de résidence : il calcule ce que retient l'employeur de Gatineau, et ses montants sont ceux du relevé du cas `gatineau-single-85000`. Il ne calcule pas l'impôt du Québec (sa retenue provinciale vaut 0,00 $, laissée au TP-1015.F) : `withholding.quebec-tax` ne se vérifie que par cette feuille.

| Montant de l'oracle | Lignes du cas | Oracle | Feuille | Écart |
|---|---|---|---|---|
| Retenue d'impôt fédéral, somme des 10 paies | `withholding.federal-tax` | 8 493,99 $ | 8 493,99 $ | 0,00 $ |
| Cotisations au RPC (au RRQ au Québec), « Total pour ce dossier » de la paie 10 | `qpp.base` + `qpp.first-enhancement` | 4 479,30 $ | 4 479,30 $ | 0,00 $ |
| Cotisations au RPC2 (au RRQ2 au Québec), « Total pour ce dossier » de la paie 10 | `qpp.second-enhancement` | 416,00 $ | 416,00 $ | 0,00 $ |
| Retenues des cotisations supplémentaires du RPC (du RRQ au Québec), somme des 10 paies | `qpp.first-enhancement` + `qpp.second-enhancement` | 1 127,00 $ | 1 127,00 $ | 0,00 $ |
| Gains assurables, « Total pour ce dossier » de la paie 10 | `ei.insurable-earnings` | 68 900,00 $ | 68 900,00 $ | 0,00 $ |
| Cotisations à l'AE retenues, « Total pour ce dossier » de la paie 10 | `ei.premium` | 895,70 $ | 895,70 $ | 0,00 $ |
| Cotisations au RPC (au RRQ au Québec), « Total pour ce dossier » de la paie 10 | `qpp.base` + `qpp.first-enhancement` + `qpp.second-enhancement` + `ei.premium` | 5 791,00 $ | 5 791,00 $ | 0,00 $ |

### Calculateur de l'impôt de TaxTips.ca

Canadian Income Tax Calculator de TaxTips.ca (`taxtips-calculateur-impot-canada`, autorité C : un calculateur privé reconnu, faute d'oracle officiel complet de l'impôt de l'Ontario), capture `2026-11-25-taxtips-impot-ottawa-commuter-85000`, prise par le parcours `taxtips-ontario` de `tools/capture` : Ontario, 2026, né en 1986, revenu d'emploi de 85 000,00 $ (case 14 du T4), sans l'Allocation canadienne pour les travailleurs. Le calculateur arrondit chaque ligne au dollar et ne demande pas la province d'emploi : il suppose le RPC et l'AE au taux hors Québec. Il contrôle l'impôt de l'Ontario et le fédéral du cas inverse, aux crédits du RRQ près ; l'AE au taux hors Québec est ici l'AE et le RQAP retenus moins le paiement en trop du T2204.

| Montant de l'oracle | Lignes du cas | Oracle | Feuille | Écart |
|---|---|---|---|---|
| Deduction for enhanced CPP contributions on employment income, 22215 | `federal.qpp-enhanced-deduction` | 1 127,00 $ | 1 127,00 $ | 0,00 $ |
| Federal tax before non-refundable tax credits (A), Line 40400 | `federal.tax-on-taxable-income` | 13 390,00 $ | 13 389,97 $ | +0,03 $ |
| Basic personal amount, federal, Line 30000 | `federal.basic-personal-amount` | 16 452,00 $ | 16 452,00 $ | 0,00 $ |
| CPP on employment earnings (excluding enhanced CPP), federal, Line 30800 (1) | `federal.qpp-base-amount` | 3 519,00 $ | 3 768,30 $ | −249,30 $ |
| Employment insurance, federal, Lines 31200 | `federal.ei-premium-amount` | 1 123,00 $ | 1 123,07 $ | −0,07 $ |
| Canada employment credit amount, Line 31260 | `federal.canada-employment-amount` | 1 501,00 $ | 1 501,00 $ | 0,00 $ |
| Subtotal for non-refundable tax credits (B), federal, Line 33500 (2) | `federal.credit-amounts` | 22 596,00 $ | 22 844,37 $ | −248,37 $ |
| Line 33800 Non-refundable tax credits, federal (3) | `federal.non-refundable-credits` | 3 163,00 $ | 3 198,21 $ | −35,21 $ |
| Subtotal basic federal tax (zero if negative), Line 42900 (4) | `federal.basic-tax` | 10 227,00 $ | 10 191,76 $ | +35,24 $ |
| Fed Line 42000 Net federal tax (5) | `federal.net-tax` | 10 227,00 $ | 10 191,76 $ | +35,24 $ |
| ON tax before non-refundable tax credits (A), Line 40400 | `ontario.tax-on-taxable-income` | 5 465,00 $ | 5 464,85 $ | +0,15 $ |
| Basic personal amount, ON, Line 30000 | `ontario.basic-personal-amount` | 12 989,00 $ | 12 989,00 $ | 0,00 $ |
| CPP on employment earnings (excluding enhanced CPP), ON, Line 30800 (6) | `ontario.qpp-base-amount` | 3 519,00 $ | 3 768,30 $ | −249,30 $ |
| Employment insurance, ON, Lines 31200 | `ontario.ei-premium-amount` | 1 123,00 $ | 1 123,07 $ | −0,07 $ |
| Subtotal for non-refundable tax credits (B), ON, Line 33500 (7) | `ontario.credit-amounts` | 17 632,00 $ | 17 880,37 $ | −248,37 $ |
| Line 33800 Non-refundable tax credits, ON (8) | `ontario.non-refundable-credits` | 890,00 $ | 902,96 $ | −12,96 $ |
| Tax subtotal before dividend tax credits (A) - (C), ON (9) | `ontario.basic-tax` | 4 574,00 $ | 4 561,89 $ | +12,11 $ |
| Ontario provincial surtax | `ontario.surtax` | 0,00 $ | 0,00 $ | 0,00 $ |
| Subtotal basic ON tax (zero if negative), Line 42900 (10) | `ontario.tax-before-reduction` | 4 574,00 $ | 4 561,89 $ | +12,11 $ |
| Tax reduction - non-refundable, can’t exceed tax prior to reduction | `ontario.tax-reduction` | 0,00 $ | 0,00 $ | 0,00 $ |
| ON low income individuals and families tax (LIFT) credit - non-refundable | `ontario.lift.credit` | 0,00 $ | 0,00 $ | 0,00 $ |
| Ontario health premium | `ontario.health-premium` | 750,00 $ | 750,00 $ | 0,00 $ |
| Provincial or territorial tax (zero if negative), Line 42800 (11) | `ontario.tax` | 5 324,00 $ | 5 311,89 $ | +12,11 $ |
| Total federal and ON income taxes (12) | `total.income-tax` | 15 551,00 $ | 15 503,65 $ | +47,35 $ |
| CPP & enhanced CPP paid on employment income (13) | `qpp.base` + `qpp.first-enhancement` + `qpp.second-enhancement` | 4 646,00 $ | 4 895,30 $ | −249,30 $ |
| EI paid on employment income | `ei.premium` + `qpip.premium` − `ei.overpayment` | 1 123,00 $ | 1 123,07 $ | −0,07 $ |
| Total taxes, clawbacks, CPP/EI premiums (14) | `total.taxes-and-contributions` | 21 321,00 $ | 21 522,02 $ | −201,02 $ |

(1) Le calculateur ne demande pas le lieu de travail : il calcule un salarié d'un employeur de l'Ontario, le cas `ottawa-single-85000`. Ce cas attend 3 519,45 $, celui-ci 3 768,30 $, soit −248,85 $ : le cas `ottawa-single-85000` cotise au RPC, dont la cotisation de base (3 519,45 $, 4,95 %) donne les crédits, celui-ci au RRQ (3 768,30 $, 5,3 % des mêmes gains), soit 248,85 $ de montant de plus. Le reste de l'écart, −0,45 $, est l'arrondi au dollar du calculateur, l'écart du cas `ottawa-single-85000`.

(2) Le calculateur ne demande pas le lieu de travail : il calcule un salarié d'un employeur de l'Ontario, le cas `ottawa-single-85000`. Ce cas attend 22 595,52 $, celui-ci 22 844,37 $, soit −248,85 $ : le cas `ottawa-single-85000` cotise au RPC, dont la cotisation de base (3 519,45 $, 4,95 %) donne les crédits, celui-ci au RRQ (3 768,30 $, 5,3 % des mêmes gains), soit 248,85 $ de montant de plus. Le reste de l'écart, +0,48 $, est l'arrondi au dollar du calculateur, l'écart du cas `ottawa-single-85000`.

(3) Le calculateur ne demande pas le lieu de travail : il calcule un salarié d'un employeur de l'Ontario, le cas `ottawa-single-85000`. Ce cas attend 3 163,37 $, celui-ci 3 198,21 $, soit −34,84 $ : le cas `ottawa-single-85000` cotise au RPC, dont la cotisation de base (3 519,45 $, 4,95 %) donne les crédits, celui-ci au RRQ (3 768,30 $, 5,3 % des mêmes gains), soit 248,85 $ de montant de plus, donc 248,85 $ × 0,14 = 34,839 $ de crédit fédéral de plus. Le reste de l'écart, −0,37 $, est l'arrondi au dollar du calculateur, l'écart du cas `ottawa-single-85000`.

(4) Le calculateur ne demande pas le lieu de travail : il calcule un salarié d'un employeur de l'Ontario, le cas `ottawa-single-85000`. Ce cas attend 10 226,60 $, celui-ci 10 191,76 $, soit +34,84 $ : le cas `ottawa-single-85000` cotise au RPC, dont la cotisation de base (3 519,45 $, 4,95 %) donne les crédits, celui-ci au RRQ (3 768,30 $, 5,3 % des mêmes gains), soit 248,85 $ de montant de plus, donc 248,85 $ × 0,14 = 34,839 $ de crédit fédéral de plus. Le reste de l'écart, +0,40 $, est l'arrondi au dollar du calculateur, l'écart du cas `ottawa-single-85000`.

(5) Le calculateur ne demande pas le lieu de travail : il calcule un salarié d'un employeur de l'Ontario, le cas `ottawa-single-85000`. Ce cas attend 10 226,60 $, celui-ci 10 191,76 $, soit +34,84 $ : le cas `ottawa-single-85000` cotise au RPC, dont la cotisation de base (3 519,45 $, 4,95 %) donne les crédits, celui-ci au RRQ (3 768,30 $, 5,3 % des mêmes gains), soit 248,85 $ de montant de plus, donc 248,85 $ × 0,14 = 34,839 $ de crédit fédéral de plus. Le reste de l'écart, +0,40 $, est l'arrondi au dollar du calculateur, l'écart du cas `ottawa-single-85000`.

(6) Le calculateur ne demande pas le lieu de travail : il calcule un salarié d'un employeur de l'Ontario, le cas `ottawa-single-85000`. Ce cas attend 3 519,45 $, celui-ci 3 768,30 $, soit −248,85 $ : le cas `ottawa-single-85000` cotise au RPC, dont la cotisation de base (3 519,45 $, 4,95 %) donne les crédits, celui-ci au RRQ (3 768,30 $, 5,3 % des mêmes gains), soit 248,85 $ de montant de plus. Le reste de l'écart, −0,45 $, est l'arrondi au dollar du calculateur, l'écart du cas `ottawa-single-85000`.

(7) Le calculateur ne demande pas le lieu de travail : il calcule un salarié d'un employeur de l'Ontario, le cas `ottawa-single-85000`. Ce cas attend 17 631,52 $, celui-ci 17 880,37 $, soit −248,85 $ : le cas `ottawa-single-85000` cotise au RPC, dont la cotisation de base (3 519,45 $, 4,95 %) donne les crédits, celui-ci au RRQ (3 768,30 $, 5,3 % des mêmes gains), soit 248,85 $ de montant de plus. Le reste de l'écart, +0,48 $, est l'arrondi au dollar du calculateur, l'écart du cas `ottawa-single-85000`.

(8) Le calculateur ne demande pas le lieu de travail : il calcule un salarié d'un employeur de l'Ontario, le cas `ottawa-single-85000`. Ce cas attend 890,39 $, celui-ci 902,96 $, soit −12,57 $ : le cas `ottawa-single-85000` cotise au RPC, dont la cotisation de base (3 519,45 $, 4,95 %) donne les crédits, celui-ci au RRQ (3 768,30 $, 5,3 % des mêmes gains), soit 248,85 $ de montant de plus, donc 248,85 $ × 0,0505 = 12,566925 $ de crédit de l'Ontario de plus. Le reste de l'écart, −0,39 $, est l'arrondi au dollar du calculateur, l'écart du cas `ottawa-single-85000`.

(9) Le calculateur ne demande pas le lieu de travail : il calcule un salarié d'un employeur de l'Ontario, le cas `ottawa-single-85000`. Ce cas attend 4 574,46 $, celui-ci 4 561,89 $, soit +12,57 $ : le cas `ottawa-single-85000` cotise au RPC, dont la cotisation de base (3 519,45 $, 4,95 %) donne les crédits, celui-ci au RRQ (3 768,30 $, 5,3 % des mêmes gains), soit 248,85 $ de montant de plus, donc 248,85 $ × 0,0505 = 12,566925 $ de crédit de l'Ontario de plus. Le reste de l'écart, −0,46 $, est l'arrondi au dollar du calculateur, l'écart du cas `ottawa-single-85000`.

(10) Le calculateur ne demande pas le lieu de travail : il calcule un salarié d'un employeur de l'Ontario, le cas `ottawa-single-85000`. Ce cas attend 4 574,46 $, celui-ci 4 561,89 $, soit +12,57 $ : le cas `ottawa-single-85000` cotise au RPC, dont la cotisation de base (3 519,45 $, 4,95 %) donne les crédits, celui-ci au RRQ (3 768,30 $, 5,3 % des mêmes gains), soit 248,85 $ de montant de plus, donc 248,85 $ × 0,0505 = 12,566925 $ de crédit de l'Ontario de plus, avec la surtaxe qui en dépend. Le reste de l'écart, −0,46 $, est l'arrondi au dollar du calculateur, l'écart du cas `ottawa-single-85000`.

(11) Le calculateur ne demande pas le lieu de travail : il calcule un salarié d'un employeur de l'Ontario, le cas `ottawa-single-85000`. Ce cas attend 5 324,46 $, celui-ci 5 311,89 $, soit +12,57 $ : le cas `ottawa-single-85000` cotise au RPC, dont la cotisation de base (3 519,45 $, 4,95 %) donne les crédits, celui-ci au RRQ (3 768,30 $, 5,3 % des mêmes gains), soit 248,85 $ de montant de plus, donc 248,85 $ × 0,0505 = 12,566925 $ de crédit de l'Ontario de plus, avec la surtaxe qui en dépend. Le reste de l'écart, −0,46 $, est l'arrondi au dollar du calculateur, l'écart du cas `ottawa-single-85000`.

(12) Le calculateur ne demande pas le lieu de travail : il calcule un salarié d'un employeur de l'Ontario, le cas `ottawa-single-85000`. Ce cas attend 15 551,06 $, celui-ci 15 503,65 $, soit +47,41 $ : le cas `ottawa-single-85000` cotise au RPC, dont la cotisation de base (3 519,45 $, 4,95 %) donne les crédits, celui-ci au RRQ (3 768,30 $, 5,3 % des mêmes gains), soit 248,85 $ de montant de plus, donc 248,85 $ × 0,14 de crédit fédéral et 248,85 $ × 0,0505 de crédit de l'Ontario de plus. Le reste de l'écart, −0,06 $, est l'arrondi au dollar du calculateur, l'écart du cas `ottawa-single-85000`.

(13) Le calculateur ne demande pas le lieu de travail : il calcule un salarié d'un employeur de l'Ontario, le cas `ottawa-single-85000`. Ce cas attend 4 646,45 $, celui-ci 4 895,30 $, soit −248,85 $ : le cas inverse cotise au RRQ, 6,30 % au lieu de 5,95 % des gains de base (71 100,00 $), la deuxième cotisation supplémentaire étant la même. Le reste de l'écart, −0,45 $, est l'arrondi au dollar du calculateur, l'écart du cas `ottawa-single-85000`.

(14) Le calculateur ne demande pas le lieu de travail : il calcule un salarié d'un employeur de l'Ontario, le cas `ottawa-single-85000`. Ce cas attend 21 320,58 $, celui-ci 21 522,02 $, soit −201,44 $ : le cas inverse cotise au RRQ, 6,30 % au lieu de 5,95 % des gains de base (71 100,00 $), la deuxième cotisation supplémentaire étant la même, moins les crédits plus élevés (le cas `ottawa-single-85000` cotise au RPC, dont la cotisation de base (3 519,45 $, 4,95 %) donne les crédits, celui-ci au RRQ (3 768,30 $, 5,3 % des mêmes gains), soit 248,85 $ de montant de plus, donc 248,85 $ × 0,14 de crédit fédéral et 248,85 $ × 0,0505 de crédit de l'Ontario de plus). Le reste de l'écart, +0,42 $, est l'arrondi au dollar du calculateur, l'écart du cas `ottawa-single-85000`.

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
| `benefits.adjusted-family-net-income` | Revenu familial net rajusté des prestations de l'ARC | aucun : revenu net de la T1 | T1, ligne 23600 : `federal.net-income` = 83 873,00 $ | aucune | 83 873,00 $ |
| `benefits.groceries.base-amount` | Montants de base de l'ACEBE | aucun : calcul de l'ARC | 445,00 $ (personne admissible) | `federal-benefits $.groceriesAndEssentialsBenefit.adultAmount` | 445,00 $ |
| `benefits.groceries.single-supplement` | Supplément pour personne seule de l'ACEBE | aucun : calcul de l'ARC | le moins élevé de 234,00 $ et de (83 873,00 $ − 11 564,00 $) × 2 % = 1 446,18 $ : 234,00 $ | `federal-benefits $.groceriesAndEssentialsBenefit.singleSupplement.maximum`, `federal-benefits $.groceriesAndEssentialsBenefit.singleSupplement.phaseInThreshold`, `federal-benefits $.groceriesAndEssentialsBenefit.singleSupplement.phaseInRate` | 234,00 $ |
| `benefits.groceries.reduction` | Réduction de l'ACEBE selon le revenu familial net rajusté | aucun : calcul de l'ARC | (83 873,00 $ − 46 432,00 $, nul si négatif) × 5 % = 1 872,05 $ | `federal-benefits $.groceriesAndEssentialsBenefit.reductionThreshold`, `federal-benefits $.groceriesAndEssentialsBenefit.reductionRate` | 1 872,05 $ |
| `benefits.groceries.benefit` | Allocation canadienne pour l'épicerie et les besoins essentiels (ACEBE) | aucun : calcul de l'ARC | 445,00 $ + 234,00 $ − 1 872,05 $, nul si négatif = 0,00 $ | aucune | 0,00 $ |
| `benefits.workers.working-income` | Revenu de travail familial de l'ACT | Annexe 6, étape 1, partie A, ligne 6 (puis ligne 16) | ligne 5 (revenu d'emploi) : 85 000,00 $ | aucune | 85 000,00 $ |
| `benefits.workers.adjusted-net-income` | Revenu familial net rajusté de l'ACT | Annexe 6, étape 1, partie B, ligne 15 (puis ligne 23) | ligne 12, `federal.net-income` : 83 873,00 $ | aucune | 83 873,00 $ |
| `benefits.workers.phase-in` | ACT de base avant la réduction | Annexe 6, étape 2, lignes 16 à 22 | (85 000,00 $ − 3 000,00 $) × 27 % = 22 140,00 $, au plus 1 665,00 $ : 1 665,00 $ | `federal-benefits $.canadaWorkersBenefit.workingIncomeThreshold`, `federal-benefits $.canadaWorkersBenefit.phaseInRate`, `federal-benefits $.canadaWorkersBenefit.single.maximum` | 1 665,00 $ |
| `benefits.workers.reduction` | Réduction de l'ACT selon le revenu familial net rajusté | Annexe 6, étape 2, lignes 23 à 27 | (83 873,00 $ − 27 392,00 $, nul si négatif) × 15 % = 8 472,15 $ | `federal-benefits $.canadaWorkersBenefit.single.reductionThreshold`, `federal-benefits $.canadaWorkersBenefit.reductionRate` | 8 472,15 $ |
| `benefits.workers.benefit` | Allocation canadienne pour les travailleurs (ACT de base) | Annexe 6, étape 2, ligne 28 (puis T1, ligne 45300) | 1 665,00 $ − 8 472,15 $, nul si négatif = 0,00 $ | aucune | 0,00 $ |
| `benefits.ontario-sales-tax.base-amount` | Crédit de taxe de vente de l'Ontario avant la réduction | aucun : calcul de l'ARC pour l'Ontario | 378,00 $ × 1 adulte = 378,00 $ | `ontario-benefits $.salesTaxCredit.amountPerPerson` | 378,00 $ |
| `benefits.ontario-sales-tax.reduction` | Réduction du CTVO selon le revenu | aucun : calcul de l'ARC pour l'Ontario | (`benefits.adjusted-family-net-income` 83 873,00 $ − 29 047,00 $, nul si négatif) × 4 % = 2 193,04 $ | `ontario-benefits $.salesTaxCredit.singleReductionThreshold`, `ontario-benefits $.salesTaxCredit.reductionRate` | 2 193,04 $ |
| `benefits.ontario-sales-tax.credit` | Crédit de taxe de vente de l'Ontario (CTVO) | aucun : calcul de l'ARC pour l'Ontario | 378,00 $ − 2 193,04 $, nul si négatif = 0,00 $ | aucune | 0,00 $ |
| `benefits.ontario-energy-property.occupancy-cost` | Coût d'habitation du CIOCEIF | Feuille du CIOCEIF, étape 1 | loyer de 2025 (`household.annualRent`) 18 000,00 $ × 20 % = 3 600,00 $ | `ontario-benefits $.energyAndPropertyTaxCredit.rentOccupancyCostRate` | 3 600,00 $ |
| `benefits.ontario-energy-property.energy-component` | Composante coûts d'énergie du CIOCEIF | Feuille du CIOCEIF, étape 2 | le moins élevé de 3 600,00 $ et de 290,00 $ : 290,00 $ | `ontario-benefits $.energyAndPropertyTaxCredit.energyComponentMaximum` | 290,00 $ |
| `benefits.ontario-energy-property.property-tax-component` | Composante impôts fonciers du CIOCEIF | Feuille du CIOCEIF, étape 3 | A = 3 600,00 $ × 10 % = 360,00 $ ; B, le moins élevé de A et de 944,00 $ : 360,00 $ ; C = B + 73,00 $ = 433,00 $ ; le moins élevé de C et de 3 600,00 $ : 433,00 $ | `ontario-benefits $.energyAndPropertyTaxCredit.propertyTaxComponent.occupancyCostRate`, `ontario-benefits $.energyAndPropertyTaxCredit.propertyTaxComponent.occupancyCostRateMaximum`, `ontario-benefits $.energyAndPropertyTaxCredit.propertyTaxComponent.baseAmount` | 433,00 $ |
| `benefits.ontario-energy-property.reduction` | Réduction du CIOCEIF selon le revenu | Feuille du CIOCEIF, étape 4, lignes B et C | (`benefits.adjusted-family-net-income` 83 873,00 $ − 29 047,00 $, nul si négatif) × 2 % = 1 096,52 $ | `ontario-benefits $.energyAndPropertyTaxCredit.singleReductionThreshold`, `ontario-benefits $.energyAndPropertyTaxCredit.reductionRate` | 1 096,52 $ |
| `benefits.ontario-energy-property.credit` | Crédit d'impôt de l'Ontario pour les coûts d'énergie et les impôts fonciers (CIOCEIF) | Feuille du CIOCEIF, étape 4, ligne D | 290,00 $ + 433,00 $ − 1 096,52 $, nul si négatif = 0,00 $ | aucune | 0,00 $ |
| `benefits.total` | Allocations et crédits remboursables reçus | aucun : somme propre au simulateur | `benefits.groceries.benefit` + `benefits.workers.benefit` + `benefits.ontario-sales-tax.credit` + `benefits.ontario-energy-property.credit` = 0,00 $ + 0,00 $ + 0,00 $ + 0,00 $ = 0,00 $ | aucune | 0,00 $ |

### Relevés d'oracle des prestations

Calculateur de prestations pour enfants et familles de l'ARC (`cra-calculateur-prestations-enfants-familles`, autorité A, version du 2026-10-17 affichée sur ses pages), capture `2026-11-25-cra-cfbc-ottawa-commuter-85000`, prise par le parcours `cra-cfbc` de `tools/capture` : année de base 2025 (versements de juillet 2026 à juin 2027), résident du Canada en Ontario, célibataire, sans enfant, né le 1er janvier 1986, sans supplément pour personnes handicapées, le revenu net de la ligne `federal.net-income` et le revenu d'emploi comme revenu de travail, le loyer de 18 000,00 $, sans impôt foncier, hors du Nord de l'Ontario et d'une résidence étudiante. Le parcours écrit la somme des versements de la période à côté de chaque montant affiché (quatre trimestres de l'ACEBE, douze mois de la Prestation Trillium) ; un montant que le calculateur n'affiche pas vaut zéro.

Chaque prestation a sa comparaison. Les lignes qui la composent (revenus, montants de base, composantes, réductions) n'ont pas de montant dans l'oracle, qui ne donne que la prestation : elles sont couvertes par la comparaison de la prestation qu'elles composent, et `benefits.total` par celles de ses prestations (le total du calculateur n'est pas comparé : il n'est pas la somme de ses rangées annuelles, et le cas n'a pas d'avance de l'ACT).

| Montant de l'oracle | Lignes du cas | Oracle | Feuille | Écart |
|---|---|---|---|---|
| Allocation canadienne pour l’épicerie et les besoins essentiels, montant trimestriel × 4 | `benefits.groceries.benefit` | 0,00 $ | 0,00 $ | 0,00 $ |
| Crédit de taxe de vente de l’Ontario, montant mensuel × 12 | `benefits.ontario-sales-tax.credit` | 0,00 $ | 0,00 $ | 0,00 $ |
| Crédit d’impôt de l’Ontario pour les coûts d’énergie et l’impôt foncier, montant mensuel × 12 | `benefits.ontario-energy-property.credit` | 0,00 $ | 0,00 $ | 0,00 $ |
| Prestation Trillium de l’Ontario, montant mensuel × 12 | `benefits.ontario-sales-tax.credit` + `benefits.ontario-energy-property.credit` | 0,00 $ | 0,00 $ | 0,00 $ |
| Montant annuel de l’AACT (avance de l’Allocation canadienne pour les travailleurs) | `benefits.workers.benefit` | 0,00 $ | 0,00 $ | 0,00 $ |

## Taxes de vente

Partie ajoutée le 2026-11-26 par la tâche 3.8 : les taxes de vente que le foyer paie dans l'année sur un panier de consommation estimé, le même des deux côtés de la rivière, selon la méthode de [`docs/methods/panier.md`](../../methods/panier.md) (décision du mainteneur du 2026-11-26 : ses huit recommandations, retenues telles quelles). À Ottawa, la TVH (`sales-tax.hst`). Ses lignes sont du signe des lignes payées : `sales-tax.total` se retranche de ce qu'il reste au foyer. Elles sont celles du foyer, sans préfixe d'adulte (`data/reference-cases/README.md`, « Lignes des taxes de vente »). Aucune ne suit un formulaire : aucun formulaire du contribuable ne calcule une taxe de vente, et la méthode écrit chaque règle.

### Données et hypothèses

Les données : `data/2026/federal/household-spending.json` (préfixe `household-spending`, le panier, tâche 3.7), `data/2026/federal/sales-tax.json` (`federal-sales-tax`), `data/2026/ontario/sales-tax.json` (`ontario-sales-tax`) et `data/2026/quebec/sales-tax.json` (`quebec-sales-tax`). La colonne « Données » donne le chemin JSON de chaque valeur dans le fichier que son préfixe nomme.

- **Le revenu qui situe le foyer** (méthode, section 4) : le revenu d'emploi brut de ses adultes, 85 000,00 $, le même des deux côtés, sans ses prestations (hypothèse affichée) ; ramené en dollars de 2023 par l'IPC d'ensemble du Canada, moyenne annuelle, de 2023 (157,1) à 2025 (164,2), la dernière année complète publiée (décision 7) : `sales-tax.reference-income`, arrondi au cent.
- **La position dans les quintiles** (décision 3) : le revenu moyen de chaque quintile de l'Enquête canadienne sur le revenu (tableau 11-10-0192-01, familles économiques et personnes hors famille économique, Canada, 2023), la moyenne de ses deux déciles, en dollars de 2024, ramené en dollars de 2023 par l'IPC (157,1 ÷ 160,9), sans arrondi : 22 456,81 $, 51 650,65 $, 83 920,11 $, 129 761,28 $, 263 086,36 $ (affichés au cent). L'unité de l'ECR, la famille économique, n'est pas celle de l'EDM, le ménage (interprétation 3, méthode, section 4).
- **L'interpolation** : 81 324,60 $ se situe entre le revenu moyen du deuxième quintile (51 650,65 $) et celui du troisième quintile (83 920,11 $) ; le poids du second est (81 324,60 $ − 51 650,65 $) ÷ (83 920,11 $ − 51 650,65 $) = 0,919568 (affiché à six décimales, jamais arrondi dans le calcul). Chaque catégorie vaut sa dépense du deuxième quintile plus 0,919568 fois l'écart jusqu'à celle du troisième quintile (Enquête sur les dépenses des ménages de 2023, tableau 11-10-0223-01, Canada, autorité B).
- **La composition** (décision 4 (a)) : un foyer sans enfant ; les vêtements pour enfants et les jouets valent 0, et leur dépense publiée dans un quintile se retranche de leur catégorie mère (méthode, section 7, règle 2). Une cellule supprimée (`F`) reste dans sa catégorie mère, jamais estimée (règle 3).
- **Les aliments achetés au magasin** (décision 4 (b)) : seule leur part taxable entre dans le panier, les boissons gazeuses sucrées, les confiseries et les croustilles du tableau 11-10-0125-01, tous ménages du Canada : 136 $ + 119 $ + 80 $ + 64 $ + 9 $ + 123 $ = 531 $ sur 8 579 $, soit 0,061895 (interprétation 2), appliquée à la dépense de chaque quintile ; le reste est détaxé des deux côtés.
- **Ce que le panier écarte** (méthode, section 3) : le loyer, l'électricité et le chauffage, la garde, tout le transport privé, le transport en commun, les voyages, les impôts et cotisations, l'assurance-vie et les dons ; et chaque catégorie détaxée ou exonérée des deux côtés (méthode, section 6), dont les primes d'assurance et l'immatriculation des véhicules récréatifs, retranchées de leur catégorie mère.
- **Les traitements** (méthode, section 6) : au taux général, la TVH de 13 % à Ottawa, la TPS de 5 % et la TVQ de 9,975 % à Gatineau ; les vêtements pour enfants, avec la remise de la partie provinciale de 8 % de la TVH à Ottawa (5 %), et la TPS et la TVQ à Gatineau ; les livres, avec la même remise à Ottawa, et la TPS seule à Gatineau (la TVQ ne s'y applique pas) ; les autres articles en papier (le papier hygiénique et les mouchoirs), sans TVQ à partir du 15 juillet 2026 : la TVQ s'y applique 195 jours sur 365 (du 1er janvier au 14 juillet).
- **Ce que la méthode suppose** (section 8, hypothèses du poste) : le panier d'un ménage moyen du Canada au même revenu, le même des deux côtés, tout acheté dans la province de résidence ; les dépenses de 2023 indexées par l'IPC d'ensemble, en dollars de 2025.
- **Arrondi** : le revenu de référence arrondi au cent ; chaque catégorie, interpolée sans arrondi ; chaque ligne du panier, la somme exacte des catégories de son traitement en dollars de 2023, multipliée par l'IPC (164,2 ÷ 157,1) et arrondie une fois au cent, la moitié vers le haut ; chaque taxe sur les lignes arrondies du panier, arrondie une fois au cent sur l'année (méthode, section 7, règle 5). Une vraie caisse arrondit la taxe de chaque achat : l'écart se compte en cents.

### Le panier

La dépense de chaque catégorie retenue dans les deux quintiles qui encadrent le foyer, puis celle du foyer, interpolée au poids 0,919568, en dollars de 2023 (affichée au cent) :

| Catégorie de l'EDM | Traitement | Deuxième quintile | Troisième quintile | Dépense du foyer (dollars de 2023) |
|---|---|---|---|---|
| Part taxable des aliments achetés au magasin (`taxableStoreFood`) | au taux général | 7 181 $ × 0,061895 | 7 904 $ × 0,061895 | 485,62 $ |
| Aliments achetés au restaurant (`restaurantFood`) | au taux général | 2 402 $ | 3 213 $ | 3 147,77 $ |
| Communications (`communications`) | au taux général | 2 967 $ | 3 502 $ | 3 458,97 $ |
| Aide domestique et autres services d'entretien ménager (sauf les services de garde) (`domesticHelp`) | au taux général | 91 $ | 107 $ | 105,71 $ |
| Dépenses pour les animaux domestiques (`pets`) | au taux général | 551 $ | 707 $ | 694,45 $ |
| Produits et équipement de nettoyage (`cleaningProducts`) | au taux général | 251 $ | 231 $ | 232,61 $ |
| Papeterie (sauf les fournitures scolaires) (`stationery`) | au taux général | 72 $ | 75 $ | 74,76 $ |
| Autres articles en papier (`otherPaperArticles`) | autres articles en papier | 198 $ | 177 $ | 178,69 $ |
| Articles en plastique et en aluminium (`plasticAndFoilArticles`) | au taux général | 54 $ | 51 $ | 51,24 $ |
| Fournitures et services de jardinage (`gardening`) | au taux général | 304 $ | 281 $ | 282,85 $ |
| Autres accessoires pour la maison (`otherHouseAccessories`) | au taux général | 109 $ | 214 $ | 205,55 $ |
| Ameublement et équipement ménagers (`furnishingsAndEquipment`) | au taux général | 2 404 $ | 3 162 $ | 3 101,03 $ |
| Vêtements et accessoires (`clothingAndAccessories`) | au taux général | 2 076 $ − 203 $ = 1 873 $ | 2 661 $ − 269 $ = 2 392 $ | 2 350,26 $ |
| Vêtements pour enfants (enfants âgés de moins de 14 ans) (`childrensClothing`) | vêtements pour enfants | 0 (foyer sans enfant) | 0 (foyer sans enfant) | 0,00 $ |
| Taxi (inclut les pourboires) (`taxi`) | au taux général | 72 $ | 72 $ | 72,00 $ |
| Autres moyens de transport locaux (`otherLocalTransport`) | au taux général | 27 $ | 43 $ | 41,71 $ |
| Services de transport entre particuliers (`ridesharing`) | au taux général | 71 $ | 111 $ | 107,78 $ |
| Services de déménagement et d'entreposage (`moving`) | au taux général | 69 $ | 136 $ | 130,61 $ |
| Médicaments, produits pharmaceutiques, articles et équipement pour soins de santé sans ordonnance (`nonPrescriptionHealthProducts`) | au taux général | 642 $ | 673 $ | 670,51 $ |
| Soins personnels (`personalCare`) | au taux général | 1 382 $ | 1 672 $ | 1 648,67 $ |
| Matériel de loisirs et services connexes (`recreationEquipment`) | au taux général | 1 072 $ | 1 362 $ − 131 $ = 1 231 $ | 1 218,21 $ |
| Jouets pour enfants (`toys`) | au taux général | supprimée (F) : dans la catégorie mère | 0 (foyer sans enfant) | 0,00 $ |
| Matériel et services de divertissement au foyer (`homeEntertainment`) | au taux général | 236 $ | 292 $ | 287,50 $ |
| Divertissement (`entertainment`) | au taux général | 698 $ | 837 $ | 825,82 $ |
| Fréquentation d'établissements récréatifs et frais pour autres activités récréatives (`recreationFacilities`) | au taux général | 257 $ | 341 $ | 334,24 $ |
| Autres services récréatifs (`otherRecreationServices`) | au taux général | 61 $ | 93 $ | 90,43 $ |
| Véhicules récréatifs et services connexes (`recreationalVehicles`) | au taux général | 486 $ − 40 $ − 16 $ = 430 $ | 697 $ − 51 $ − 23 $ = 623 $ | 607,48 $ |
| Cours et leçons d’intérêt personnel (sauf les cours de conduite) (`personalInterestCourses`) | au taux général | 97 $ | 170 $ | 164,13 $ |
| Manuels et fournitures scolaires (`textbooksAndSupplies`) | au taux général | 81 $ | 127 $ | 123,30 $ |
| Matériel de lecture et autres imprimés (`readingMaterials`) | au taux général | 137 $ − 71 $ = 66 $ | 169 $ − 104 $ = 65 $ | 65,08 $ |
| Livres et livres numériques (sauf les manuels scolaires) (`books`) | livres | 71 $ | 104 $ | 101,35 $ |
| Produits de tabac, boissons alcoolisées et cannabis pour usage non-thérapeutique (`tobaccoAlcoholCannabis`) | au taux général | 1 569 $ | 1 812 $ | 1 792,45 $ |
| Honoraires d'avocat et de notaire non reliés au logement (`legalFees`) | au taux général | 115 $ | 174 $ | 169,25 $ |
| Contributions et cotisations à des clubs sociaux et d'autres organisations (`socialClubs`) | au taux général | 27 $ | 53 $ | 50,91 $ |
| Services funéraires (`funeralServices`) | au taux général | 208 $ | 230 $ | 228,23 $ |
| Adhésion aux magasins de gros/magasins de détails (`warehouseMemberships`) | au taux général | 90 $ | 114 $ | 112,07 $ |

### Lignes

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `sales-tax.reference-income` | Revenu du foyer qui situe son panier, en dollars de 2023 | aucun : méthode du panier (`docs/methods/panier.md`) | 85 000,00 $ × 157,1 ÷ 164,2 = 81 324,60 $, arrondi à 81 324,60 $ | `household-spending $.consumerPriceIndex[0].index`, `household-spending $.consumerPriceIndex[2].index` | 81 324,60 $ |
| `sales-tax.basket.general` | Panier au taux général des deux côtés | aucun : méthode du panier (`docs/methods/panier.md`) | somme des 33 catégories de ce traitement du tableau du panier, 22 931,22 $ (dollars de 2023) × 164,2 ÷ 157,1 = 23 967,57 $, arrondi à 23 967,57 $ | `household-spending` : `$.consumerPriceIndex[0].index`, `$.consumerPriceIndex[1].index`, `$.consumerPriceIndex[2].index`, `$.incomeDeciles[2].meanIncome`, `$.incomeDeciles[3].meanIncome`, `$.incomeDeciles[4].meanIncome`, `$.incomeDeciles[5].meanIncome`, `$.quintiles[1]` et `$.quintiles[2]` (chaque catégorie de ce traitement dans le tableau du panier), `$.storeFood.total` et ses six catégories taxables ; `federal-sales-tax $.taxableStoreFood` (ses six catégories) | 23 967,57 $ |
| `sales-tax.basket.childrens-clothing` | Vêtements pour enfants du panier | aucun : méthode du panier (`docs/methods/panier.md`) | la catégorie de ce traitement du tableau du panier, 0,00 $ (dollars de 2023) × 164,2 ÷ 157,1 = 0,00 $, arrondi à 0,00 $ | aucune : foyer sans enfant, catégorie à 0 | 0,00 $ |
| `sales-tax.basket.books` | Livres du panier | aucun : méthode du panier (`docs/methods/panier.md`) | la catégorie de ce traitement du tableau du panier, 101,35 $ (dollars de 2023) × 164,2 ÷ 157,1 = 105,93 $, arrondi à 105,93 $ | `household-spending` : `$.consumerPriceIndex[0].index`, `$.consumerPriceIndex[1].index`, `$.consumerPriceIndex[2].index`, `$.incomeDeciles[2].meanIncome`, `$.incomeDeciles[3].meanIncome`, `$.incomeDeciles[4].meanIncome`, `$.incomeDeciles[5].meanIncome`, `$.quintiles[1]` et `$.quintiles[2]` (chaque catégorie de ce traitement dans le tableau du panier) | 105,93 $ |
| `sales-tax.basket.other-paper-articles` | Autres articles en papier du panier | aucun : méthode du panier (`docs/methods/panier.md`) | la catégorie de ce traitement du tableau du panier, 178,69 $ (dollars de 2023) × 164,2 ÷ 157,1 = 186,76 $, arrondi à 186,76 $ | `household-spending` : `$.consumerPriceIndex[0].index`, `$.consumerPriceIndex[1].index`, `$.consumerPriceIndex[2].index`, `$.incomeDeciles[2].meanIncome`, `$.incomeDeciles[3].meanIncome`, `$.incomeDeciles[4].meanIncome`, `$.incomeDeciles[5].meanIncome`, `$.quintiles[1]` et `$.quintiles[2]` (chaque catégorie de ce traitement dans le tableau du panier) | 186,76 $ |
| `sales-tax.basket.total` | Panier taxable d'au moins un côté, en dollars de 2025 | aucun : somme propre au simulateur | 23 967,57 $ + 0,00 $ + 105,93 $ + 186,76 $ = 24 260,26 $ | aucune : lignes précédentes | 24 260,26 $ |
| `sales-tax.hst` | TVH sur le panier, remises de l'Ontario déduites | aucun : taux de l'ARC et remises au point de vente de l'Ontario | (23 967,57 $ + 186,76 $ = 24 154,33 $) × 0,13 + (0,00 $ + 105,93 $ = 105,93 $) × (0,13 − 0,08 = 0,05) = 3 145,3594 $, arrondi à 3 145,36 $ | `ontario-sales-tax $.hstRate`, `ontario-sales-tax $.pointOfSaleRebates.books`, `ontario-sales-tax $.pointOfSaleRebates.childrensClothing` | 3 145,36 $ |
| `sales-tax.total` | Taxes de vente de l'année | aucun : somme propre au simulateur | `sales-tax.hst` 3 145,36 $ | aucune : lignes précédentes | 3 145,36 $ |

### Relevés d'oracle des taxes de vente

Aucune ligne des taxes de vente n'a d'oracle, et chacune se vérifie par cette feuille, la méthode et les citations de ses données :

- **Le panier** : aucun calculateur officiel ne donne le panier d'un foyer ; Statistique Canada publie les dépenses moyennes par quintile et par type de ménage (tableaux cités), et chaque ligne du panier en découle par les règles de la section 7 de la méthode, que le tableau du panier montre catégorie par catégorie.
- **Les taxes** : aucun calculateur officiel ne calcule les taxes d'un panier, ni ne connaît les catégories détaxées, les remises au point de vente de l'Ontario ou les mesures propres à la TVQ. La calculatrice de la TPS/TVH de l'ARC (source `arc-taux-tps-tvh`, la page même dont le tableau des taux est cité, capture `2026-11-26-arc-taux-tps-tvh`) ne fait que multiplier un montant saisi par le taux d'une province : la relever sur les lignes du panier comparerait le produit d'un taux cité par un montant de cette feuille à lui-même, sans rien vérifier de la méthode ; elle n'est pas relevée.
- **La confiance** : le panier est d'autorité B, mais sa construction (la répartition de l'ECR pour l'EDM, la correspondance des catégories) est une interprétation 3 : ses lignes restent « À confirmer » jusqu'à la contre-vérification du mainteneur (méthode, « Ce qui reste à confirmer »).
