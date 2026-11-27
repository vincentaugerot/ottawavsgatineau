# Cas de référence 2026 : personne seule à Gatineau, 55 000 $, employeur de sa rive, en transport en commun trois jours par semaine, logement d'une chambre à la moyenne de la ville, chauffage compris

Feuille de calcul du cas `gatineau-transport-single-55000`, écrite à la main avant le code (`docs/architecture.md`, D5). Ses valeurs attendues sont dans [`data/reference-cases/2026/gatineau-transport-single-55000.json`](../../../data/reference-cases/2026/gatineau-transport-single-55000.json), statut `captured` (relevées par un agent, à contre-vérifier par le mainteneur). Le format des cas, les lignes du transport et les identifiants de ligne sont dans [`data/reference-cases/README.md`](../../../data/reference-cases/README.md). Tâche 4.1 de `docs/product/roadmap.md`.

## Foyer

Résident de Gatineau, moins de 65 ans, seul (célibataire au 31 décembre, vit seul), sans enfant, locataire d'un logement d'une chambre à la moyenne de la ville de Gatineau (« Gatineau (V) » de la SCHL), au loyer de 1 360 $ par mois, chauffage compris (le chauffage des locaux et de l'eau), un seul revenu d'emploi de 55 000,00 $ d'un employeur du Québec pour lequel il travaille à Gatineau toute l'année, couvert toute l'année par l'assurance médicaments du régime collectif de son employeur, sans auto, qui va à son bureau de Gatineau en transport en commun trois jours par semaine et télétravaille les deux autres, aucune autre déduction ni aucun autre crédit.

Cas du transport de la tâche 4.1, le côté « sur sa rive » du foyer type `cas-inverse` (le côté Gatineau : un employeur à Gatineau, l'adulte sur sa rive ; le côté Ottawa en est `ottawa-transport-commuter-55000`) (feuille de route, phase 4, « Avant de créer les tâches ») : le foyer de [`gatineau-housing-single-city-average-55000`](gatineau-housing-single-city-average-55000.md), dans le même logement, dont l'employeur est de son côté (`workplace` `gatineau`), qui va au bureau en transport en commun (`household.adults[0].transit`) et n'a pas d'auto (`household.cars` vide). Ce cas reprend ligne à ligne toutes les lignes de `gatineau-housing-single-city-average-55000`, avec leurs formulaires et leurs calculs : l'impôt, les cotisations et les prestations de [`gatineau-single-55000`](gatineau-single-55000.md), le logement et les taxes de vente ; les jours de télétravail n'en changent aucune (complément de D5). Il ajoute les lignes du transport en commun (section « Transport en commun », à la fin), dont le bureau est de son côté de la rivière, un chemin du calcul que ni [`gatineau-transport-commuter-55000`](gatineau-transport-commuter-55000.md) ni aucun autre cas ne couvre. Ses relevés d'oracle sont pris à nouveau sur ce cas, par les mêmes parcours, le 2026-11-27 (le calculateur du revenu disponible du ministère des Finances du Québec et le CDRP) : leurs montants sont ceux des relevés de `gatineau-housing-single-city-average-55000`, au cent près, et leurs écarts et leurs explications aussi.

*Partie reprise telle quelle de la feuille de [`gatineau-housing-single-city-average-55000`](gatineau-housing-single-city-average-55000.md) (formulaires, hypothèses, impôt, cotisations, prestations, logement, taxes de vente et leurs relevés d'oracle), sous les captures prises sur ce cas.*

## Formulaires et données

Les formulaires de 2026 ne sont pas encore publiés : chaque ligne suit le formulaire de 2025, le plus récent, capturé le 2026-11-24, avec les valeurs de 2026 de `data/`. Ceux de l'Agence du revenu du Canada ont été téléchargés par l'outil de capture ; ceux de Revenu Québec, qui refuse l'outil, ont été téléchargés par le mainteneur dans son navigateur puis enregistrés avec `tools/capture --file` (`acquisition` à `manual-download` dans leur `meta.json`, `docs/architecture.md`, complément de D4). Les numéros de ligne à cinq chiffres sont ceux de la T1 ; une ligne sans ce numéro est celle de la numérotation interne du formulaire. Les lignes de la TP-1 ont trois chiffres.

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

Les données : `data/2026/federal/payroll.json` (AE), `data/2026/federal/income-tax.json` (impôt fédéral et abattement), `data/2026/quebec/payroll.json` (RRQ, RQAP), `data/2026/quebec/income-tax.json` (impôt du Québec). La colonne « Données » de chaque tableau donne le chemin JSON des valeurs que la ligne utilise, dans le fichier que son préfixe nomme : `payroll`, `federal`, `quebec-payroll` et `quebec`, dans cet ordre.

## Règles d'arrondi

Deux autorités ici. L'Agence du revenu du Canada administre l'impôt fédéral et l'AE ; Revenu Québec, l'impôt du Québec et les cotisations au RRQ et au RQAP du relevé 1. Les cotisations au RRQ et au RQAP entrent aussi dans la T1 (annexe 8 du Québec, ligne 31205).

- **Agence du revenu du Canada** : la règle de `data/reference-cases/README.md`. Des montants en dollars et en cents (l'annexe 8 le demande pour les lignes 30800 et 22215), un produit de plus de deux décimales arrondi au cent, la moitié vers le haut, sans arrondir une division intermédiaire (T4127, page 9), et l'impôt sur le revenu imposable par colonne (partie A de la T1, constante de la ligne 75 plus le produit de la ligne 76).
- **Revenu Québec** : des montants en dollars et en cents, jamais arrondis au dollar (la TP-1, ses annexes et ses grilles ont une colonne des cents, et l'annexe U écrit ses maximums au cent, « 4 339,20 $ »). Le guide de 2025 n'écrit aucune règle d'arrondi : la feuille applique celle de l'ARC, un produit arrondi au cent, la moitié vers le haut. C'est une lecture (interprétation). L'impôt sur le revenu imposable se calcule par colonne, comme la grille de calcul 401 : la constante de la ligne 7, qui est l'impôt exact des tranches inférieures (les constantes de 2025, 7 455,70 $, 17 571,30 $ et 23 114,10 $, se retrouvent toutes ainsi, sans arrondi), plus l'excédent de la ligne 4 multiplié par le taux de la ligne 5, arrondi au cent. Les constantes de 2026 ne sont pas publiées : la feuille les dérive des tranches de `data/` de la même façon (7 608,30 $, 17 931,95 $ et 23 587,55 $).

## Hypothèses et points d'interprétation

- **Retenues exactes.** L'employeur a retenu exactement les cotisations requises : case B.A du relevé 1 et case 17 du T4 3 244,50 $ (`qpp.base` plus `qpp.first-enhancement`), case B.B et case 17A 0,00 $, case 18 du T4 715,00 $, case H du relevé 1 et case 55 du T4 236,50 $. L'annexe 8 du Québec donne alors un résultat nul à sa ligne 24 et passe par la partie 2b. Sa ligne 9 (3 244,50 $ × 84,1270 % = 2 729,500515, arrondi à 2 729,50 $) redonne au cent la cotisation de base requise de la ligne 11 : la ligne 16 est nulle, et les lignes 30800 et 22215 reprennent les cotisations requises des lignes 11, 12 et 22. Aucun paiement en trop (lignes 44800 et 45000 de la T1, 452 et 457 de la TP-1, nulles).
- **Pourcentages des formulaires dérivés des taux de 2026.** L'annexe 8 du Québec de 2025 sépare la cotisation de base de la ligne 8 par 84,375 % (5,4 % sur 6,4 %) ; l'annexe U de 2025 tire la part du premier supplément de la ligne 10 par 0,156250 (1 % sur 6,4 %) et retire 6,4 % à la ligne 17.2. Les taux de 2026 du RRQ (`quebec-payroll $.qpp.baseRate`, 0,053, et `$.qpp.firstEnhancementRate`, 0,01) donnent 84,1270 % (5,3 % sur 6,3 %), 0,158730 (1 % sur 6,3 %) et 6,3 % : la feuille les dérive de la même façon (interprétation). Avec des retenues exactes, ni l'un ni l'autre ne change le résultat au cent.
- **Traitement fiscal du RRQ** (interprétation 3 dans `data/`, `$.qpp.federalTaxTreatment` et `$.qpp.quebecTaxTreatment`). Au fédéral, la cotisation de base donne le crédit (ligne 30800), le premier et le deuxième supplément se déduisent (ligne 22215). Au Québec, les deux suppléments se déduisent (ligne 248, annexe U, partie B), et ni la cotisation de base au RRQ, ni le RQAP, ni l'AE ne donnent de crédit : la TP-1 n'a aucune ligne pour eux dans ses crédits non remboursables (lignes 350 à 399).
- **RQAP au fédéral.** La cotisation au RQAP retenue sur le salaire (case 55 du T4) entre en entier à la ligne 31205 de la T1 (`quebec-payroll $.qpip.federalTaxTreatment.creditShare`) ; les lignes 31210 et 31215, pour un revenu hors Québec ou d'un travail autonome, sont nulles.
- **Abattement du Québec** (ligne 44000) : 16,5 % de l'impôt fédéral de base (ligne 42900), au cent. La T1 le place à l'étape 6, comme un paiement : il ne réduit pas la ligne 43500. Le simulateur le retire de l'impôt fédéral net pour donner l'impôt payé (`total.income-tax`).
- **Numéros de ligne.** Les numéros de 2025 sont supposés inchangés en 2026. Les montants imprimés sur les formulaires de 2025 (16 129 $, 1 471 $, 18 571 $, 1 420 $, 2 128 $, 42 090 $, les maximums de l'annexe U et de l'annexe 8, les constantes des colonnes) sont remplacés par ceux de 2026 de `data/`.
- **Crédit d'impôt compensatoire (ligne 34990).** Aucun paramètre de 2026 dans `data/`. En 2025, la feuille de travail fédérale le calcule sur l'excédent de la ligne 33800 sur l'impôt de la première tranche : il est nul dès que la ligne 33800 est sous cet impôt. Ici, la ligne 33800 vaut 3 028,76 $, sous l'impôt de 2026 de la première tranche (8 193,22 $) : la feuille le prend nul, en supposant la même forme en 2026.
- **Déduction pour travailleur** (grille 201) : ses revenus admissibles sont la ligne 101, le revenu d'emploi (case 211 du relevé 1 nulle). Le maximum de 2026 (1 450 $, `quebec $.workerDeduction.maximum`) remplace les 1 420 $ de la grille de 2025.
- **Montant pour personne vivant seule** (annexe B, partie B) : le revenu familial est la ligne 275 seule (aucun conjoint). L'annexe B de 2025 ajoute qu'il n'y a pas droit si la ligne 18 dépasse 64 699 $ pour une personne sans conjoint : son seuil de 2026 n'est pas dans `data/`, et il ne change rien ici, puisque la ligne 31 dépasse déjà la ligne 30 dès que la ligne 18 dépasse 11 584 $ (2 172 $ ÷ 0,1875).
- **Fonds des services de santé** (ligne 446, annexe F) : nul. La cotisation porte sur le revenu total moins, notamment, la plupart des revenus d'emploi (bulletin d'information 2025-8 du ministère des Finances, page 11, capture `2026-11-24-finances-quebec-bulletin-2025-8-page-11`, tâche 1.8) : un salarié sans autre revenu n'en paie pas.
- **Assurance médicaments** (ligne 447) : décision du mainteneur du 2026-11-24, l'employé est couvert toute l'année par l'assurance médicaments de base du régime collectif auquel il a adhéré par son employeur. Il inscrit 14 à la case 449, sans annexe K ni cotisation (guide de 2025, ligne 447, capture `2026-11-24-revenu-quebec-tp1-guide-2025`). La prime du régime public, quand le profil n'a pas de régime collectif, est hors de ce cas.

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
| `federal.employment-income` | Revenus d'emploi | T1, 10100 | revenu d'emploi brut du foyer, case 14 du T4 : 55 000,00 $ | aucune : lignes précédentes | 55 000,00 $ |
| `federal.qpp-enhanced-deduction` | Déduction pour les cotisations bonifiées au RRQ | Annexe 8 (Québec), partie 2b, ligne 47 (puis T1, 22215) | `qpp.first-enhancement` 515,00 $ + `qpp.second-enhancement` 0,00 $ = 515,00 $ (ligne 47 = ligne 42, qui reprend la ligne 18, donc la ligne 12, + ligne 46, qui reprend la ligne 22) | `quebec-payroll $.qpp.federalTaxTreatment.deductionRate`, `quebec-payroll $.qpp.federalTaxTreatment.secondEnhancementDeductedShare` | 515,00 $ |
| `federal.net-income` | Revenu net | T1, 23600 | 55 000,00 $ − 515,00 $ = 54 485,00 $ (aucune autre déduction, ligne 23500 nulle) | aucune : lignes précédentes | 54 485,00 $ |
| `federal.taxable-income` | Revenu imposable | T1, 26000 | ligne 23600, aucune déduction de l'étape 4 : 54 485,00 $ | aucune : lignes précédentes | 54 485,00 $ |
| `federal.tax-on-taxable-income` | Impôt fédéral sur le revenu imposable | T1, étape 5, partie A, ligne 77 (puis 40400) | colonne 1 : 54 485,00 $ × 0,14 = 7 627,90 $ | `federal $.brackets[0].rate`, `federal $.brackets[0].upTo` | 7 627,90 $ |
| `federal.basic-personal-amount` | Montant personnel de base | T1, 30000 | ligne 23600 (54 485,00 $) de 181 440,00 $ ou moins : maximum 16 452,00 $ | `federal $.basicPersonalAmount.maximum`, `federal $.basicPersonalAmount.minimum`, `federal $.basicPersonalAmount.reductionStartsAbove`, `federal $.basicPersonalAmount.reductionEndsAt` | 16 452,00 $ |
| `federal.qpp-base-amount` | Cotisations de base au RRQ pour les revenus d'emploi | Annexe 8 (Québec), partie 2b, ligne 35 (puis T1, 30800) | ligne 35 = ligne 33 = ligne 29, qui reprend la ligne 15, donc la ligne 11 (ligne 34 nulle) : `qpp.base` = 2 729,50 $ | `quebec-payroll $.qpp.federalTaxTreatment.creditRate` | 2 729,50 $ |
| `federal.ei-premium-amount` | Cotisations à l'assurance-emploi | T1, 31200 | case 18 du T4 : `ei.premium` = 715,00 $ | aucune : lignes précédentes | 715,00 $ |
| `federal.qpip-premium-amount` | Cotisations au régime provincial d'assurance parentale (RPAP) | T1, 31205 | case 55 du T4 : `qpip.premium` = 236,50 $, en entier | `quebec-payroll $.qpip.federalTaxTreatment.creditShare` | 236,50 $ |
| `federal.canada-employment-amount` | Montant canadien pour emploi | T1, 31260 | le moins élevé de 1 501,00 $ et de la ligne 10100 (55 000,00 $) = 1 501,00 $ | `federal $.canadaEmploymentAmount` | 1 501,00 $ |
| `federal.credit-amounts` | Total des montants des crédits non remboursables | T1, 33500 | 16 452,00 $ + 2 729,50 $ + 715,00 $ + 236,50 $ + 1 501,00 $ = 21 634,00 $ | aucune : lignes précédentes | 21 634,00 $ |
| `federal.non-refundable-credits` | Crédits d'impôt non remboursables fédéraux | T1, 33800 (puis 35000) | 21 634,00 $ × 0,14 = 3 028,76 $ ; lignes 34900 et 34990 nulles | `federal $.nonRefundableCreditRate` | 3 028,76 $ |
| `federal.basic-tax` | Impôt fédéral de base | T1, 42900 | 7 627,90 $ − 3 028,76 $ = 4 599,14 $ (lignes 40424 à 40427 nulles) | aucune : lignes précédentes | 4 599,14 $ |
| `federal.net-tax` | Impôt fédéral net | T1, 42000 | aucun crédit des lignes 40500 à 41800 : 4 599,14 $ | aucune : lignes précédentes | 4 599,14 $ |
| `federal.quebec-abatement` | Abattement du Québec remboursable | T1, 44000 | ligne 42900 4 599,14 $ × 0,165 = 758,8581, arrondi à 758,86 $ | `federal $.quebecAbatementRate` | 758,86 $ |

## Impôt du Québec

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `quebec.employment-income` | Revenus d'emploi | TP-1, 101 (case A du relevé 1) | revenu d'emploi brut du foyer, case A du relevé 1 : 55 000,00 $ | aucune : lignes précédentes | 55 000,00 $ |
| `quebec.worker-deduction` | Déduction pour travailleur | Grille de calcul 201, lignes 1 à 9 (puis TP-1, 201) | ligne 1 : ligne 101, 55 000,00 $ (lignes 2 à 5 et 7 nulles) ; 55 000,00 $ × 0,06 = 3 300,00 $, maximum 1 450,00 $ : 1 450,00 $ | `quebec $.workerDeduction.rate`, `quebec $.workerDeduction.maximum` | 1 450,00 $ |
| `quebec.qpp-deduction` | Déduction pour cotisation au RRQ | Annexe U, partie B, ligne 23 (puis TP-1, 248) | ligne 16 : le moins élevé de la ligne 11 (3 244,50 $ × 0,158730 = 514,999485, arrondi à 515,00 $) et de la ligne 15 (51 500,00 $ × 1 % = 515,00 $) = 515,00 $ ; ligne 22 : le moins élevé de la ligne 17.5 (0,00 $, ligne 17.3 nulle) et de la ligne 21 (0,00 $ × 4 % = 0,00 $) = 0,00 $ ; ligne 23 : 515,00 $ + 0,00 $ = 515,00 $ | `quebec-payroll $.qpp.quebecTaxTreatment.deductionRate`, `quebec-payroll $.qpp.quebecTaxTreatment.secondEnhancementDeductedShare` | 515,00 $ |
| `quebec.net-income` | Revenu net | TP-1, 275 (lignes 254 et 256) | ligne 254 : 1 450,00 $ + 515,00 $ = 1 965,00 $ ; ligne 256 : 55 000,00 $ − 1 965,00 $ = 53 035,00 $ (ligne 260 nulle) | aucune : lignes précédentes | 53 035,00 $ |
| `quebec.taxable-income` | Revenu imposable | TP-1, 299 | ligne 275, lignes 276 à 278 et 287 à 297 nulles : 53 035,00 $ | aucune : lignes précédentes | 53 035,00 $ |
| `quebec.tax-on-taxable-income` | Impôt sur le revenu imposable | Grille de calcul 401, ligne 8 (puis TP-1, 401) | colonne A : 53 035,00 $ × 0,14 = 7 424,90 $ | `quebec $.brackets[0].rate`, `quebec $.brackets[0].upTo` | 7 424,90 $ |
| `quebec.basic-personal-amount` | Montant personnel de base | TP-1, 350 (puis 359) | montant de 2026 : 18 952,00 $ (ligne 358 nulle) | `quebec $.basicPersonalAmount` | 18 952,00 $ |
| `quebec.living-alone-reduction` | Réduction selon le revenu familial | Annexe B, partie B, ligne 31 | ligne 18 : 53 035,00 $ (ligne 14 = ligne 10 = ligne 275) − 42 955,00 $, jamais négatif = 10 080,00 $ ; × 0,1875 = 1 890,00 $ | `quebec $.livingAloneAmount.reductionThreshold`, `quebec $.livingAloneAmount.reductionRate` | 1 890,00 $ |
| `quebec.living-alone-amount` | Montant pour personne vivant seule | Annexe B, partie B, ligne 32 (puis 34 et TP-1, 361) | ligne 30 = ligne 20 : 2 172,00 $ (lignes 21 à 28 nulles) ; 2 172,00 $ − 1 890,00 $, jamais négatif = 282,00 $ (ligne 33 nulle) | `quebec $.livingAloneAmount.amount` | 282,00 $ |
| `quebec.credit-amounts` | Total des montants des crédits non remboursables | TP-1, 377 | 18 952,00 $ + 282,00 $ = 19 234,00 $ (lignes 367 et 376 nulles) | aucune : lignes précédentes | 19 234,00 $ |
| `quebec.non-refundable-credits` | Crédits d'impôt non remboursables | TP-1, 377.1 (puis 399) | 19 234,00 $ × 0,14 = 2 692,76 $ ; lignes 378 à 398.1 nulles | `quebec $.nonRefundableCreditRate` | 2 692,76 $ |
| `quebec.tax-after-credits` | Impôt après les crédits non remboursables | TP-1, 413 (puis 430 et 432) | 7 424,90 $ − 2 692,76 $ = 4 732,14 $ (lignes 414 à 425 et 431 nulles, donc lignes 413, 430 et 432 égales) | aucune : lignes précédentes | 4 732,14 $ |
| `quebec.health-services-fund` | Cotisation au Fonds des services de santé | TP-1, 446 | aucun revenu autre que d'emploi : 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `quebec.drug-insurance-premium` | Cotisation au régime d'assurance médicaments du Québec | TP-1, 447 (case 449) | régime collectif de l'employeur toute l'année, numéro 14 à la case 449 : 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `quebec.tax` | Impôt et cotisations du Québec | TP-1, 450 | 4 732,14 $ + 0,00 $ + 0,00 $ = 4 732,14 $ (lignes 438 à 445 nulles) | aucune : lignes précédentes | 4 732,14 $ |

## Total

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `total.contributions` | Cotisations retenues (RRQ, AE et RQAP) | aucun : somme propre au simulateur | 2 729,50 $ + 515,00 $ + 0,00 $ + 715,00 $ + 236,50 $ = 4 196,00 $ | aucune : lignes précédentes | 4 196,00 $ |
| `total.income-tax` | Impôt fédéral net après l'abattement et impôt du Québec | aucun : T1, 43500 moins 44000, plus TP-1, 450 | ligne 42000 4 599,14 $ (ligne 43500, lignes 42100 à 42800 nulles) − ligne 44000 758,86 $ + TP-1, ligne 450 4 732,14 $ = 8 572,42 $ | aucune : lignes précédentes | 8 572,42 $ |
| `total.taxes-and-contributions` | Impôts et cotisations | aucun : somme propre au simulateur | 8 572,42 $ + 4 196,00 $ = 12 768,42 $ | aucune : lignes précédentes | 12 768,42 $ |

## Impôts et cotisations

Total « impôts et cotisations » : **12 768,42 $**, soit l'impôt fédéral net (4 599,14 $) moins l'abattement du Québec (758,86 $), l'impôt du Québec (4 732,14 $) et les cotisations au RRQ, à l'AE et au RQAP (4 196,00 $).

## Relevés d'oracle

Chaque relevé compare les montants d'un oracle aux lignes du cas (tâche 1.11, `data/reference-cases/README.md`) : le montant de l'oracle sans son signe, le montant attendu (les lignes du cas qu'il couvre) et l'écart, oracle moins feuille. Un écart d'au plus un dollar est l'arrondi de l'oracle ; chaque écart de plus d'un dollar a son explication sous le tableau.

### Calculateur du revenu disponible du ministère des Finances du Québec

Calcul de votre revenu disponible 2025 et 2026 du ministère des Finances du Québec (`finances-quebec-calculateur-revenu-disponible`, autorité A, mis à jour le 18 juin 2026), colonne 2026, capture `2026-11-27-finances-quebec-revenu-disponible-gatineau-transport-single-55000`, prise par le parcours `finances-quebec-revenu-disponible` de `tools/capture` : personne vivant seule, revenu de 55 000,00 $, 40 ans (un âge de moins de 65 ans, comme le cas). Le calculateur arrondit au dollar, affiche les impôts et les cotisations en négatif et suppose le régime public d'assurance médicaments. Ses transferts (crédit pour la solidarité, versement pour l'épicerie, allocation fédérale pour l'épicerie) sont hors des cas et ne se comparent pas.

| Montant de l'oracle | Lignes du cas | Oracle | Feuille | Écart |
|---|---|---|---|---|
| Régime fiscal du Québec : Impôt sur le revenu des particuliers, 2026 | `quebec.tax-after-credits` | 4 732,00 $ | 4 732,14 $ | −0,14 $ |
| Fonds des services de santé, 2026 | `quebec.health-services-fund` | 0,00 $ | 0,00 $ | 0,00 $ |
| Régime d’assurance médicaments du Québec, 2026 (1) | `quebec.drug-insurance-premium` | 766,00 $ | 0,00 $ | +766,00 $ |
| Régime fiscal fédéral : Impôt sur le revenu des particuliers, 2026 | `federal.net-tax` − `federal.quebec-abatement` | 3 840,00 $ | 3 840,28 $ | −0,28 $ |
| Impôt sur le revenu des particuliers, du Québec et fédéral, 2026 | `total.income-tax` | 8 572,00 $ | 8 572,42 $ | −0,42 $ |
| Régime de rentes du Québec (RRQ), 2026 | `qpp.base` + `qpp.first-enhancement` + `qpp.second-enhancement` | 3 245,00 $ | 3 244,50 $ | +0,50 $ |
| Assurance-emploi, 2026 | `ei.premium` | 715,00 $ | 715,00 $ | 0,00 $ |
| Régime québécois d’assurance parentale (RQAP), 2026 | `qpip.premium` | 237,00 $ | 236,50 $ | +0,50 $ |
| Régime de rentes du Québec, assurance-emploi et RQAP, 2026 (2) | `total.contributions` | 4 197,00 $ | 4 196,00 $ | +1,00 $ |

(1) Le calculateur compte la prime du régime public d'assurance médicaments (766 $ pour ce revenu), alors que le cas suppose l'assurance médicaments de base du régime collectif de l'employeur toute l'année, décision du mainteneur du 2026-11-24 (tâche 1.10, numéro 14 à la case 449 de la TP-1) : une hypothèse différente, la ligne 447 de la TP-1 nulle dans la feuille. Le calculateur n'a pas d'option pour un régime collectif.

(2) Un dollar tout juste, qui n'appelle pas d'explication : la somme de trois montants arrondis au dollar, le RRQ (3 245 $ pour 3 244,50 $) et le RQAP (237 $ pour 236,50 $), deux moitiés arrondies vers le haut.

### Calculateur en direct de retenues sur la paie de l'ARC

Calculateur en direct de retenues sur la paie de l'ARC (`cra-cdrp`, autorité A, version du 2026-10-28 affichée sur ses pages), capture `2026-11-27-cra-cdrp-gatineau-transport-single-55000`, prise par le parcours `cra-pdoc` de `tools/capture`. Le CDRP n'a pas de période de paie annuelle (dix paies par an au moins) et son mode « Vérifier les cotisations au RPC et à l'AE » ne couvre que 2025 : le parcours rejoue l'année en dix paies de 5 500,00 $ (55 000,00 $ ÷ 10), datées du 15 mars au 15 décembre 2026, avec le code de demande 1 (le CDRP calcule lui-même le montant personnel de base) et, à chaque paie, les cumuls annuels des paies précédentes, puis additionne les dix retenues. Une retenue d'impôt annualise sa paie (facteur P = 10) et s'arrondit au cent à chaque paie : elle approche l'impôt de l'année, sans l'égaler. Pour un employé du Québec, le CDRP retient le RRQ, la deuxième cotisation au RRQ, l'AE au taux du Québec et l'impôt fédéral net de l'abattement du Québec ; il ne calcule ni le RQAP ni l'impôt du Québec (retenue provinciale nulle, formule T2 du T4127), que le calculateur du ministère des Finances couvre.

| Montant de l'oracle | Lignes du cas | Oracle | Feuille | Écart |
|---|---|---|---|---|
| Retenue d'impôt fédéral, somme des 10 paies | `federal.net-tax` − `federal.quebec-abatement` | 3 840,30 $ | 3 840,28 $ | +0,02 $ |
| Cotisations au RPC (au RRQ au Québec), « Total pour ce dossier » de la paie 10 | `qpp.base` + `qpp.first-enhancement` | 3 244,50 $ | 3 244,50 $ | 0,00 $ |
| Cotisations au RPC2 (au RRQ2 au Québec), « Total pour ce dossier » de la paie 10 | `qpp.second-enhancement` | 0,00 $ | 0,00 $ | 0,00 $ |
| Retenues des cotisations supplémentaires du RPC (du RRQ au Québec), somme des 10 paies | `qpp.first-enhancement` + `qpp.second-enhancement` | 515,00 $ | 515,00 $ | 0,00 $ |
| Gains assurables, « Total pour ce dossier » de la paie 10 | `ei.insurable-earnings` | 55 000,00 $ | 55 000,00 $ | 0,00 $ |
| Cotisations à l'AE retenues, « Total pour ce dossier » de la paie 10 | `ei.premium` | 715,00 $ | 715,00 $ | 0,00 $ |

Aucun écart de plus d'un dollar.

## Allocations et crédits remboursables

Partie ajoutée le 2026-11-25 par la tâche 2.12 : les allocations et les crédits remboursables que le foyer reçoit, le premier poste qui s'ajoute à ce qu'il reste au lieu d'en être retranché. Elle remplace, pour ces prestations, la phrase du « Foyer » qui les laissait hors du cas ; les lignes précédentes et leurs relevés ne changent pas. Chaque ligne `benefits.*` est un montant positif ou nul : une réduction se retranche dans le calcul de sa prestation, et `benefits.total` s'ajoute à ce qu'il reste (revenu d'emploi, moins `total.taxes-and-contributions`, plus `benefits.total`).

### Formulaires, données et hypothèses

| Formulaire | Source (`data/sources.json`) | Capture |
|---|---|---|
| Annexe D de 2025, Crédit d'impôt pour solidarité (TP-1.D.D) | `revenu-quebec-tp1-annexe-d-2025` | `2026-11-25-revenu-quebec-tp1-annexe-d-2025` |
| Annexe P de 2025, Crédits d'impôt relatifs à la prime au travail (TP-1.D.P) | `revenu-quebec-tp1-annexe-p-2025` | `2026-11-25-revenu-quebec-tp1-annexe-p-2025` |

Les données : `data/2026/federal/benefits.json` (préfixe `federal-benefits`), `data/2026/quebec/benefits.json` (`quebec-benefits`), tâches 2.10 et 2.11. La colonne « Données » donne le chemin JSON de chaque valeur dans le fichier que son préfixe nomme.

- **Période** (D6) : les prestations versées de juillet 2026 à juin 2027 se calculent sur le revenu de 2025, pris égal à celui de 2026 du cas (un revenu stable) ; la prime au travail est celle de l'année 2026, demandée dans la déclaration de 2026. Le revenu familial net rajusté est la ligne 23600 de la T1.
- **Arrondi** : la règle des autres lignes, au cent, la moitié vers le haut. L'ARC verse l'ACEBE par trimestre et Revenu Québec le crédit pour solidarité par mois : la feuille garde le montant annuel.
- **ACEBE** (Allocation canadienne pour l'épicerie et les besoins essentiels, l'ancien crédit pour la TPS/TVH) : les montants de juillet 2026 à juin 2027 ; le supplément pour personne seule sans enfants se met en œuvre sur son revenu net. Le supplément unique de 2027 du Budget de 2026 n'est pas adopté : il n'est pas dans le cas (décision du mainteneur du 2026-11-25, tâche 2.10).
- **ACT** : aucune ligne. Les paramètres de l'ACT propre au Québec de 2026 ne sont publiés qu'avec l'annexe 6 du Québec de 2026, en janvier 2027 (décision du mainteneur du 2026-11-25, tâche 2.10) : le côté Gatineau n'a pas d'ACT d'ici là, et le relevé du calculateur de Finances Québec, qui en calcule une, n'est pas comparé sur ce montant (ci-dessous).
- **Crédit pour solidarité** (versé de juillet 2026 à juin 2027) : la situation au 31 décembre 2025 est celle du cas ; la personne a vécu seule toute l'année 2025 (annexe D, ligne 12, montant additionnel pour personne vivant seule) ; le foyer était locataire, au 31 décembre 2025, d'un logement admissible, son lieu principal de résidence, et a reçu le relevé 31 (lignes 32 et 33 ; décision du mainteneur du 2026-11-25, tâche 2.11) : la composante logement ne dépend pas du loyer, que le cas ne lit pas de ce côté. Sans enfant, aucun montant pour enfant. L'annexe D n'écrit pas le calcul : il suit les dépenses fiscales de 2025 (page C.30, capture 2026-11-25-finances-quebec-depenses-fiscales-2025-page-110), dont la réduction de 6 % ne descend pas sous ce que la composante relative à la TVQ seule donnerait, réduite de 3 %.
- **Prime au travail** : la prime au travail générale de 2026, sur l'annexe P de 2025 avec les seuils et l'exclusion de 2026 de `data/` au lieu de ceux qu'elle imprime (lignes 66, 70 et 80) ; aucun enfant à charge désigné (taux de 11,6 %), pas de prime au travail adaptée ni de supplément (colonne 2 et partie D). Le revenu de travail est la ligne 101 de la TP-1, le revenu d'emploi.
- **Allocation famille et supplément pour l'achat de fournitures scolaires** : nuls sans enfant, ils n'ont pas de ligne.
- **Versement spécial pour l'épicerie et l'énergie** : écarté, sans ligne (décision du mainteneur du 2026-11-26, `docs/product/roadmap.md`, phase 3, « Avant de créer les tâches », travail E). Le bulletin d'information 2026-4 du ministère des Finances du Québec du 25 mai 2026 (`finances-quebec-bulletin-2026-4`, autorité A, capture `2026-11-26-finances-quebec-bulletin-2026-4`, section 1, pages 3 à 7) l'instaure comme un crédit d'impôt remboursable « pour l’année d’imposition 2025 » : une aide ponctuelle, non réductible selon le revenu, de 100 $ pour une personne seule ou de 150 $ pour un couple, plus 50 $ par ménage qui a des enfants mineurs au 1er avril 2026. Sa date de versement : « à compter du 4 juin 2026, sans avoir à en faire la demande » (page 6). Ses conditions : le particulier admissible est celui « qui se qualifie à titre de particulier admissible au crédit d’impôt pour la solidarité à l’égard de la période de versement ayant commencé le 1er juillet 2025 et se terminant le 30 juin 2026 relative à l’année de référence qui a pris fin le 31 décembre 2024 » (page 4), qui devait donc, entre autres, résider au Québec à la fin de 2024, et il n'y a pas droit s'il « a cessé de résider au Québec avant le 1er avril 2026 » (page 7). Son document explicatif (`finances-quebec-bulletin-2026-4-information-complementaire`, autorité A, capture `2026-11-26-finances-quebec-bulletin-2026-4-information-complementaire`, section 1) le dit « un versement forfaitaire unique non réductible », réservé aux ménages qui bénéficient « du crédit d’impôt pour la solidarité relativement à la période de versement allant de juillet 2025 à juin 2026 ». Il ne touche donc pas la période de juillet 2026 à juin 2027 que suivent les prestations du cas (D6) : versé en juin 2026, au titre de 2025, à qui résidait au Québec à la fin de 2024, il n'est pas dû au foyer qui s'installe à Gatineau en 2026. Le calculateur de Finances Québec le compte dans son année 2026, qui couvre l'année civile (100,00 $ pour ce foyer, le montant d'une personne seule) : un écart de 100,00 $ entre son relevé et ce que le cas reçoit, expliqué par cette période et ces conditions, pas une erreur de la feuille ; aucune comparaison ne le reprend (« Relevés d'oracle des prestations »).

### Prestations

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `benefits.adjusted-family-net-income` | Revenu familial net rajusté des prestations de l'ARC | aucun : revenu net de la T1 | T1, ligne 23600 : `federal.net-income` = 54 485,00 $ | aucune | 54 485,00 $ |
| `benefits.groceries.base-amount` | Montants de base de l'ACEBE | aucun : calcul de l'ARC | 445,00 $ (personne admissible) | `federal-benefits $.groceriesAndEssentialsBenefit.adultAmount` | 445,00 $ |
| `benefits.groceries.single-supplement` | Supplément pour personne seule de l'ACEBE | aucun : calcul de l'ARC | le moins élevé de 234,00 $ et de (54 485,00 $ − 11 564,00 $) × 2 % = 858,42 $ : 234,00 $ | `federal-benefits $.groceriesAndEssentialsBenefit.singleSupplement.maximum`, `federal-benefits $.groceriesAndEssentialsBenefit.singleSupplement.phaseInThreshold`, `federal-benefits $.groceriesAndEssentialsBenefit.singleSupplement.phaseInRate` | 234,00 $ |
| `benefits.groceries.reduction` | Réduction de l'ACEBE selon le revenu familial net rajusté | aucun : calcul de l'ARC | (54 485,00 $ − 46 432,00 $, nul si négatif) × 5 % = 402,65 $ | `federal-benefits $.groceriesAndEssentialsBenefit.reductionThreshold`, `federal-benefits $.groceriesAndEssentialsBenefit.reductionRate` | 402,65 $ |
| `benefits.groceries.benefit` | Allocation canadienne pour l'épicerie et les besoins essentiels (ACEBE) | aucun : calcul de l'ARC | 445,00 $ + 234,00 $ − 402,65 $, nul si négatif = 276,35 $ | aucune | 276,35 $ |
| `benefits.quebec-family-income` | Revenu familial du Québec | Annexe P, partie C, ligne 54 (ligne 52) | TP-1, ligne 275 : `quebec.net-income` = 53 035,00 $ | aucune | 53 035,00 $ |
| `benefits.solidarity.qst-component` | Composante relative à la TVQ du crédit pour solidarité | Annexe D, partie A, ligne 12 | 363,00 $ + 172,00 $ (a vécu seul toute l'année) = 535,00 $ | `quebec-benefits $.solidarityCredit.qstComponent.baseAmount`, `quebec-benefits $.solidarityCredit.qstComponent.livingAloneAmount` | 535,00 $ |
| `benefits.solidarity.housing-component` | Composante relative au logement du crédit pour solidarité | Annexe D, partie A, lignes 32 et 33 | personne vivant seule, locataire d'un logement admissible au 31 décembre 2025 : 746,00 $ | `quebec-benefits $.solidarityCredit.housingComponent.singleOrSingleParentAmount` | 746,00 $ |
| `benefits.solidarity.reduction` | Réduction du crédit pour solidarité selon le revenu familial | aucun : calcul de Revenu Québec | (`benefits.quebec-family-income` 53 035,00 $ − 43 195,00 $, nul si négatif) × 6 % = 590,40 $ | `quebec-benefits $.solidarityCredit.reductionThreshold`, `quebec-benefits $.solidarityCredit.reductionRate` | 590,40 $ |
| `benefits.solidarity.credit` | Crédit d'impôt pour solidarité | aucun : calcul de Revenu Québec | le plus élevé de 535,00 $ + 746,00 $ − 590,40 $ = 690,60 $ et de la composante TVQ seule réduite de 3 %, 535,00 $ − 9 840,00 $ × 3 % = 239,80 $, nul si négatif : 690,60 $ | `quebec-benefits $.solidarityCredit.singleComponentReductionRate` | 690,60 $ |
| `benefits.work-premium.work-income` | Revenu de travail de la prime au travail | Annexe P, partie A, ligne 29 (puis partie E, ligne 64) | ligne 10, ligne 101 de la TP-1 (revenu d'emploi) : 55 000,00 $ | aucune | 55 000,00 $ |
| `benefits.work-premium.before-reduction` | Prime au travail avant la réduction | Annexe P, partie E, lignes 64 à 76 | ligne 68, le moins élevé de 55 000,00 $ et de 12 808,00 $ : 12 808,00 $ ; ligne 72 : 12 808,00 $ − 2 400,00 $ = 10 408,00 $ ; × 11,6 % (aucun enfant désigné) = 1 207,33 $ | `quebec-benefits $.workPremium.oneAdult.reductionThreshold`, `quebec-benefits $.workPremium.oneAdult.workIncomeExclusion`, `quebec-benefits $.workPremium.oneAdult.rateWithoutChild` | 1 207,33 $ |
| `benefits.work-premium.reduction` | Réduction de la prime au travail selon le revenu familial | Annexe P, partie E, lignes 78 à 83 | ligne 82 : `benefits.quebec-family-income` 53 035,00 $ − 12 808,00 $, nul si négatif ; × 10 % = 4 022,70 $ | `quebec-benefits $.workPremium.oneAdult.reductionThreshold`, `quebec-benefits $.workPremium.reductionRate` | 4 022,70 $ |
| `benefits.work-premium.credit` | Crédit d'impôt relatif à la prime au travail | Annexe P, partie E, ligne 84 (puis 87, 89 et 90 ; TP-1, ligne 456) | 1 207,33 $ − 4 022,70 $, nul si négatif = 0,00 $ | aucune | 0,00 $ |
| `benefits.total` | Allocations et crédits remboursables reçus | aucun : somme propre au simulateur | `benefits.groceries.benefit` + `benefits.solidarity.credit` + `benefits.work-premium.credit` = 276,35 $ + 690,60 $ + 0,00 $ = 966,95 $ | aucune | 966,95 $ |

### Relevés d'oracle des prestations

Calculateur du revenu disponible du ministère des Finances du Québec (`finances-quebec-calculateur-revenu-disponible`, autorité A), le relevé du cas déjà pris, capture `2026-11-27-finances-quebec-revenu-disponible-gatineau-transport-single-55000` : ses montants de 2026 de l'ACEBE, du crédit pour la solidarité et de la prime au travail, arrondis au dollar, se comparent aux lignes ajoutées. Le calculateur ne demande pas le lieu de travail ; un montant qu'il n'affiche pas (un tiret) vaut zéro.

Chaque prestation a sa comparaison. Les lignes qui la composent (revenus, montants de base, composantes, réductions) n'ont pas de montant dans l'oracle, qui ne donne que la prestation : elles sont couvertes par la comparaison de la prestation qu'elles composent, et `benefits.total` par celles de ses prestations (le calculateur n'a pas de total des seules prestations).

| Montant de l'oracle | Lignes du cas | Oracle | Feuille | Écart |
|---|---|---|---|---|
| Allocation canadienne pour l’épicerie et les besoins essentiels, 2026 (1) | `benefits.groceries.benefit` | 319,00 $ | 276,35 $ | +42,65 $ |
| Crédit pour la solidarité, 2026 | `benefits.solidarity.credit` | 691,00 $ | 690,60 $ | +0,40 $ |
| Prime au travail, 2026 | `benefits.work-premium.credit` | 0,00 $ | 0,00 $ | 0,00 $ |

(1) Le calculateur compte dans son année 2026, en plus de l'ACEBE de juillet 2026 à juin 2027 que le cas suit, le versement unique de juin 2026, la moitié du crédit pour la TPS/TVH de juillet 2025 à juin 2026 (85,00 $ dans sa colonne 2025, soit 42,50 $), qui tombe avant la période du cas (D6, tâche 2.10) : 276,35 $ + 42,50 $ = 318,85 $, arrondi par le calculateur à 319,00 $. Une période différente de celle du cas, pas une erreur de la feuille.

Le calculateur compte aussi une Allocation canadienne pour les travailleurs de 0,00 $ (un tiret) pour ce foyer, que le cas n'a pas (hypothèse ACT ci-dessus) : aucune ligne à comparer.

Il compte aussi un versement spécial pour l'épicerie et l'énergie de 100,00 $ dans son année 2026, que le cas n'a pas (écarté ci-dessus : versé à compter du 4 juin 2026, au titre du crédit pour solidarité de juillet 2025 à juin 2026) : aucune ligne à comparer, un écart de 100,00 $ expliqué.

## Logement

Partie ajoutée le 2026-11-26 par la tâche 3.4 : ce que le logement loué du foyer lui coûte dans l'année civile 2026, en deux postes, le loyer (`housing.rent`) et l'électricité et le chauffage (`housing.energy`, la somme des factures de l'année, taxes comprises). Ses lignes sont du signe des lignes payées : elles se retranchent de ce qu'il reste au foyer. Elles sont celles du foyer, sans préfixe d'adulte (`data/reference-cases/README.md`, « Lignes du logement »). Aucune ne suit un formulaire : chacune suit le tarif ou la source que sa colonne « Formulaire » nomme.

### Données et hypothèses

Les données : `data/2026/gatineau/rent.json` (préfixe `rent`), `data/2026/gatineau/electricity.json` (`electricity`), `data/2026/gatineau/energy-use.json` (`energy-use`), `data/2026/federal/sales-tax.json` (`federal-sales-tax`) et `data/2026/quebec/sales-tax.json` (`quebec-sales-tax`), tâches 3.2 et 3.3. La colonne « Données » donne le chemin JSON de chaque valeur dans le fichier que son préfixe nomme.

- **Le loyer** (décision du mainteneur du 2026-11-26, tâche 3.1) : le loyer mensuel moyen d'octobre 2025 de l'Enquête sur les logements locatifs de la SCHL (autorité B, interprétation 1), de la moyenne de la ville (`cityAverage`), pour un logement de une chambre, 1 360 $, de cote « a » (« Gatineau (V) 1 046 c 1 360 a », source `schl-loyers-subdivisions-gatineau`, capture `2026-11-26-schl-loyers-subdivisions-gatineau`). C'est un prix courant : sa citation vaut jusqu'au 2026-12-31 (`validUntil`). Il mesure le loyer de tous les logements loués des immeubles locatifs privés de trois logements ou plus, en dessous du loyer qu'un nouvel arrivant trouve affiché, et ne change pas selon que le chauffage est compris (la SCHL ne fait aucun rajustement, tâche 3.1). Le loyer annuel est 12 fois le loyer mensuel, `household.annualRent`, le même en 2025 (D6 : l'enquête d'octobre 2025 mesure d'ailleurs des loyers de 2025).
- **Pas d'oracle pour le loyer** : aucun calculateur ne donne le loyer d'un quartier. Sa ligne se vérifie par cette feuille et sa citation : la ligne du tableau de la SCHL citée finit par le loyer, que le test des données (`RentTables`) rapproche du texte de la capture.
- **Chauffage compris** (décision du mainteneur du 2026-11-26, tâche 3.3, décision 2) : le loyer comprend le chauffage des locaux et de l'eau, la chaudière de l'immeuble. Le foyer ne paie que l'électricité de ses appareils ménagers, de son éclairage et de sa climatisation.
- **La consommation** (décision du mainteneur du 2026-11-26, tâche 3.3, décision 1) : celle d'un appartement moyen de la province en 2023, toutes sources d'énergie, par utilisation finale (RNCan, Base de données complète sur la consommation d'énergie, autorité B, interprétation 2), la même pour tout nombre de chambres. Aucune source ne la donne par nombre de chambres, ni pour les seuls logements loués, ni pour la ville : le logement de ce cas consomme comme l'appartement moyen, quel que soit son nombre de chambres, et l'hypothèse du poste le dira. Un kWh vaut 3,6 MJ, donc 1 GJ vaut 1 000 ÷ 3,6 kWh ; un m³ de gaz vaut 39,08 MJ (`natural-gas $.heatingValueMegajoulesPerCubicMetre`, le pouvoir calorifique que la CEO prend). La consommation n'est jamais arrondie : seuls les montants le sont.
- **La répartition dans l'année** (interprétation 3, à confirmer) : la consommation de l'année se répartit uniformément, un 365e par jour pour la tranche de 40 kWh par jour du tarif D, comme la tâche 3.3 le proposait ; aucune source citée ne donne la part de chaque mois. Le chauffage se consomme surtout l'hiver : chaque jour reste ici sous les 40 kWh, et la répartition ne change rien à la tranche.
- **La facture d'Hydro-Québec** : le tarif D, jour par jour : des frais d'accès au réseau par jour, l'énergie jusqu'à 40 kWh par jour au premier prix, le reste au second (« 46,154 ¢ de frais d'accès au réseau par jour compris dans la période de consommation plus 7,065 ¢ le kilowattheure pour l'énergie consommée jusqu'à concurrence du produit de 40 kilowattheures par le nombre de jours de la période de consommation et 11,142 ¢ le kilowattheure pour le reste de l'énergie consommée », `hydro-quebec-tarifs-electricite-2026`, capture `2026-11-26-hydro-quebec-tarifs-electricite-2026`) ; les prix du 1er avril 2025 de janvier à mars 2026 (90 jours), ceux du 1er avril 2026 d'avril à décembre (275 jours). La TPS de 5 % et la TVQ de 9,975 % s'appliquent chacune à la facture avant les taxes, la TVQ sans la TPS (interprétation 3 de la tâche 3.3 : la fourniture d'électricité est taxable, et la TVQ est citée sur la page de l'ARC, qui la donne sans la fixer).
- **Arrondi** : chaque ligne est la somme des montants exacts de l'année (mois par mois ou jour par jour, période d'effet par période d'effet), arrondie une fois au cent, la moitié vers le haut ; une taxe s'applique à la somme des lignes arrondies qui la précèdent, et le total est la somme des lignes. Une vraie facture arrondit chaque frais de chaque facture : l'écart avec elle se compte en cents.

### Loyer

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `housing.rent` | Loyer annuel du logement | aucun : Enquête sur les logements locatifs de la SCHL | 12 × 1 360,00 $ = 16 320,00 $ | `rent $.cityAverage.oneBedroom` | 16 320,00 $ |

### Électricité et chauffage

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `electricity.access-fee` | Frais d'accès au réseau du tarif D | aucun : tarif D d'Hydro-Québec | 365 jours × 0,46154 $ (le même aux deux périodes) = 168,46210 $, arrondi à 168,46 $ | `electricity $.periods[0].dailyAccessFee`, `electricity $.periods[1].dailyAccessFee` | 168,46 $ |
| `electricity.first-block` | Énergie jusqu'à 40 kWh par jour | aucun : tarif D d'Hydro-Québec | consommation de l'année : 14,03 + 3,28 + 0,84 = 18,15 GJ × 1 000 ÷ 3,6 = 5 041,6667 kWh, soit 13,8128 kWh par jour sur 365 jours, sous les 40 kWh par jour : toute l'énergie au premier prix ; 90 jours × 13,8128 kWh × 0,06905 $ = 85,8396 $ + 275 jours × 13,8128 kWh × 0,07065 $ = 268,3652 $ ; total 354,2047 $, arrondi à 354,20 $ | `electricity $.firstBlockDailyKwh`, `electricity $.periods[0].firstBlockPrice`, `electricity $.periods[1].firstBlockPrice`, `energy-use $.apartmentAverage.appliances`, `energy-use $.apartmentAverage.lighting`, `energy-use $.apartmentAverage.spaceCooling` | 354,20 $ |
| `electricity.remaining-energy` | Reste de l'énergie | aucun : tarif D d'Hydro-Québec | 13,8128 kWh par jour, sous les 40 kWh : aucune énergie au second prix = 0,00 $ | `electricity $.firstBlockDailyKwh`, `electricity $.periods[0].remainingPrice`, `electricity $.periods[1].remainingPrice`, `energy-use $.apartmentAverage.appliances`, `energy-use $.apartmentAverage.lighting`, `energy-use $.apartmentAverage.spaceCooling` | 0,00 $ |
| `electricity.gst` | TPS sur la facture d'électricité | aucun : taux de l'ARC | (168,46 $ + 354,20 $ + 0,00 $ = 522,66 $) × 0,05 = 26,1330 $, arrondi à 26,13 $ | `federal-sales-tax $.gstRate` | 26,13 $ |
| `electricity.qst` | TVQ sur la facture d'électricité | aucun : taux cité par l'ARC | 522,66 $ × 0,09975 = 52,135335 $, arrondi à 52,14 $ | `quebec-sales-tax $.qstRate` | 52,14 $ |
| `electricity.total` | Facture d'électricité de l'année, taxes comprises | aucun : somme propre au simulateur | 522,66 $ + 26,13 $ + 52,14 $ = 600,93 $ | aucune : lignes précédentes | 600,93 $ |
| `housing.energy` | Électricité et chauffage | aucun : somme propre au simulateur | `electricity.total` 600,93 $, sans autre facture d'énergie = 600,93 $ | aucune : lignes précédentes | 600,93 $ |

### Relevés d'oracle du logement

Aucune ligne du logement n'a d'oracle, et chacune se vérifie par cette feuille et les citations de ses données :

- **Le loyer** : aucun calculateur ne donne le loyer d'un quartier ; `housing.rent` est la valeur citée de la SCHL multipliée par 12 (plus haut).
- **L'électricité** : Hydro-Québec n'a pas de calculateur de facture qui prenne une consommation sans l'adresse d'un client (relevé de la tâche 3.3) ; son outil sur l'utilisation de l'électricité donne une consommation type, pas une facture, et ne l'affiche qu'après un formulaire que l'outil de capture ne remplit pas.
- **Le côté Gatineau** ne lit le loyer nulle part ailleurs : la composante logement du crédit d'impôt pour solidarité ne dépend que d'être locataire (tâche 2.11), et l'Allocation-logement, qui dépend du loyer, est hors de la v1, sous des revenus que ce foyer dépasse (tâche 3.1).

## Taxes de vente

Partie ajoutée le 2026-11-26 par la tâche 3.8 : les taxes de vente que le foyer paie dans l'année sur un panier de consommation estimé, le même des deux côtés de la rivière, selon la méthode de [`docs/methods/panier.md`](../../methods/panier.md) (décision du mainteneur du 2026-11-26 : ses huit recommandations, retenues telles quelles). À Gatineau, la TPS et la TVQ (`sales-tax.gst`, `sales-tax.qst`). Ses lignes sont du signe des lignes payées : `sales-tax.total` se retranche de ce qu'il reste au foyer. Elles sont celles du foyer, sans préfixe d'adulte (`data/reference-cases/README.md`, « Lignes des taxes de vente »). Aucune ne suit un formulaire : aucun formulaire du contribuable ne calcule une taxe de vente, et la méthode écrit chaque règle.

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
| `sales-tax.gst` | TPS sur le panier | aucun : taux de l'ARC | 20 064,89 $ × 0,05 = 1 003,2445 $, arrondi à 1 003,24 $ | `federal-sales-tax $.gstRate` | 1 003,24 $ |
| `sales-tax.qst` | TVQ sur le panier | aucun : taux cité par l'ARC, règles du ministère des Finances du Québec | (19 783,35 $ + 0,00 $ = 19 783,35 $) × 0,09975 + 75,25 $ × 0 + 206,29 $ × (0,09975 × 195 + 0 × 170) ÷ 365 = 1 984,3826 $, arrondi à 1 984,38 $ | `quebec-sales-tax $.qstRate`, `quebec-sales-tax $.basketRates.books`, `quebec-sales-tax $.basketRates.otherPaperArticles.periods[0].rate`, `quebec-sales-tax $.basketRates.otherPaperArticles.periods[0].effectiveUntil.month`, `quebec-sales-tax $.basketRates.otherPaperArticles.periods[0].effectiveUntil.day`, `quebec-sales-tax $.basketRates.otherPaperArticles.periods[1].rate`, `quebec-sales-tax $.basketRates.otherPaperArticles.periods[1].effectiveFrom.month`, `quebec-sales-tax $.basketRates.otherPaperArticles.periods[1].effectiveFrom.day` | 1 984,38 $ |
| `sales-tax.total` | Taxes de vente de l'année | aucun : somme propre au simulateur | `sales-tax.gst` 1 003,24 $ + `sales-tax.qst` 1 984,38 $ = 2 987,62 $ | aucune : lignes précédentes | 2 987,62 $ |

### Relevés d'oracle des taxes de vente

Aucune ligne des taxes de vente n'a d'oracle, et chacune se vérifie par cette feuille, la méthode et les citations de ses données :

- **Le panier** : aucun calculateur officiel ne donne le panier d'un foyer ; Statistique Canada publie les dépenses moyennes par quintile et par type de ménage (tableaux cités), et chaque ligne du panier en découle par les règles de la section 7 de la méthode, que le tableau du panier montre catégorie par catégorie.
- **Les taxes** : aucun calculateur officiel ne calcule les taxes d'un panier, ni ne connaît les catégories détaxées, les remises au point de vente de l'Ontario ou les mesures propres à la TVQ. La calculatrice de la TPS/TVH de l'ARC (source `arc-taux-tps-tvh`, la page même dont le tableau des taux est cité, capture `2026-11-26-arc-taux-tps-tvh`) ne fait que multiplier un montant saisi par le taux d'une province : la relever sur les lignes du panier comparerait le produit d'un taux cité par un montant de cette feuille à lui-même, sans rien vérifier de la méthode ; elle n'est pas relevée.
- **La confiance** : le panier est d'autorité B, mais sa construction (la répartition de l'ECR pour l'EDM, la correspondance des catégories) est une interprétation 3 : ses lignes restent « À confirmer » jusqu'à la contre-vérification du mainteneur (méthode, « Ce qui reste à confirmer »).

## Transport en commun

Partie ajoutée le 2026-11-27 par la tâche 4.1, sur la feuille de [`gatineau-transport-commuter-55000`](gatineau-transport-commuter-55000.md) (tâche 3.13) : ce que le transport en commun de l'adulte lui coûte dans l'année civile 2026, pour aller à son bureau de Gatineau, de son côté de la rivière. Ses lignes sont du signe des lignes payées : `transit.total` se retranche de ce qu'il reste au foyer. Ce sont celles de l'adulte, sans préfixe dans un cas d'un adulte (`data/reference-cases/README.md`, « Lignes du transport »). Aucune ne suit un formulaire : chacune suit les tarifs que sa colonne « Formulaire » nomme.

### Données et hypothèses

Les données : `data/2026/gatineau/transit.json` (préfixe `gatineau-transit`), tâche 3.12. La colonne « Données » donne le chemin JSON de chaque valeur dans le fichier que son préfixe nomme.

- **La règle** : la règle de la tâche 3.12 ([`docs/research/transport-en-commun.md`](../../research/transport-en-commun.md), section 4), validée telle qu'elle est par le mainteneur le 2026-11-27 (feuille de route, phase 4, « Avant de créer les tâches ») et que l'hypothèse `transit.rule` de la réponse dit (interprétation 3). L'adulte télétravaille 2 jours par semaine (`household.adults[0].transit.teleworkDaysPerWeek`) : il va au bureau 5 − 2 = 3 jours, chacun un aller-retour, soit 2 × 3 × 52 = 312 passages dans l'année. Son bureau est de son côté de la rivière (`workplace` `gatineau`, « Même rive » de la règle) : son année coûte le moins cher de 12 laissez-passer mensuels de son réseau, la STO, et de tous ses passages à son réseau, au tarif adulte. Aucun passage ne se paie à l'autre réseau : 1 248,00 $ au lieu des 1 263,60 $ de `gatineau-transport-commuter-55000`, dont la moitié des passages se paie à OC Transpo, à 4,10 $.
- **Les tarifs** : une seule période d'effet, « En vigueur du 1er janvier au 31 décembre » 2026 (`$.periods[0]`, `sto-grille-tarifaire-2026`), couvre chaque mois de l'année. La STO : l'abonnement mensuel régulier, 116,50 $, et le passage au porte-monnaie électronique, 4,00 $ (`sto-tarifs-reguliers`, capture `2026-11-27-sto-tarifs-reguliers`). La STO n'a pas de plafond mensuel : l'adulte choisit le titre le moins cher, ce que fait la règle.
- **Ce que la règle suppose**, que la réponse dit : le tarif adulte régulier ; les seuls trajets au travail ; 52 semaines au bureau, sans vacances ni jours fériés ; des passages payés par carte ou au porte-monnaie électronique, sans le prix des cartes ; un bureau desservi par OC Transpo ou par la STO ; le titre du réseau de sa rive.
- **Les jours de télétravail** ne changent ni l'impôt ni les cotisations (complément de D5) : les lignes reprises ne changent pas.
- **Pas d'auto** : `household.cars` est vide, le cas n'a aucune ligne `car.*`.
- **Arrondi** : chaque ligne est exacte au cent, aucun produit n'a plus de deux décimales.

### Lignes

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `transit.passes` | Douze laissez-passer mensuels du réseau de la rive de l'adulte | aucun : grille tarifaire de la STO | 12 × 116,50 $ (la période de janvier à décembre 2026) = 1 398,00 $ | `gatineau-transit $.periods[0].adultMonthlyPass` | 1 398,00 $ |
| `transit.fares` | Passages de l'année au tarif adulte, un aller-retour par jour au bureau | aucun : grille tarifaire de la STO | 2 × (5 − 2) × 52 = 312 passages, tous à la STO : 312 × 4,00 $ = 1 248,00 $ | `gatineau-transit $.periods[0].adultSingleFare` | 1 248,00 $ |
| `transit.total` | Transport en commun : le moins cher des laissez-passer et des passages | aucun : somme propre au simulateur | le moins élevé de 1 398,00 $ et de 1 248,00 $ : 1 248,00 $ | aucune : lignes précédentes | 1 248,00 $ |

### Relevés d'oracle du transport en commun

Aucune ligne du transport en commun n'a d'oracle, et chacune se vérifie par cette feuille et les citations de ses données : ni OC Transpo ni la STO ne publient de calculateur de tarif, et le site d'OC Transpo refuse l'outil de capture (tâche 3.12) ; ses tarifs se lisent dans la grille tarifaire de la STO. Le cas a ses relevés d'oracle pour ses autres lignes (plus haut).
