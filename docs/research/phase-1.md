# Bilan de la phase 1 : fondations et premier poste vérifié

Écrit le 24 novembre 2026, à la fin de la tâche 1.18 de [`../product/roadmap.md`](../product/roadmap.md). Il sert au mainteneur : ce que la chaîne a donné, ce qui attend sa contre-vérification, et ce que la phase a appris de HardSlice. Les tableaux complets des valeurs relevées sont dans les « Résultat » des tâches 1.6 à 1.8 de la feuille de route ; ce bilan en garde ce qui demande une décision ou un œil.

Le but de la phase était de prouver toute la chaîne sur le poste qui compte le plus, l'impôt et les cotisations d'une personne seule salariée en 2026, des deux côtés. Il est atteint : `GET /comparisons?year=2026&income=<revenu>` sert les dix cas de référence au cent, avec la trace, les sources et l'édition des données. Rien n'est encore publiable : tout est « À confirmer » tant que le mainteneur n'a pas contre-vérifié (spec, section 4).

## 1. Ce que la chaîne a donné

### Les données

Cinq fichiers de `data/2026/`, 97 valeurs citées, chacune avec son texte exact retrouvé dans sa capture par le test des citations (tâche 1.4).

| Fichier | Valeurs | Interprétation 1 | 2 | 3 | Sources citées |
|---|---|---|---|---|---|
| `federal/income-tax.json` | 16 | 16 | 0 | 0 | `cra-taux-imposition-2026`, `cra-indexation-montants-2026`, `cra-t4127-122e-edition` |
| `federal/payroll.json` | 12 | 9 | 0 | 3 | `cra-taux-rpc-maximums-exemptions`, `cra-taux-rpc2-maximums`, `cra-taux-ae-maximums`, `cra-t4127-122e-edition` |
| `ontario/income-tax.json` | 41 | 40 | 1 | 0 | `cra-t4127-122e-edition`, `ontario-credit-travailleurs-faible-revenu` |
| `quebec/income-tax.json` | 14 | 9 | 0 | 5 | `finances-quebec-parametres-imposition-2026`, `finances-quebec-depenses-fiscales-2025`, `quebec-loi-2023-chapitre-19` |
| `quebec/payroll.json` | 14 | 8 | 0 | 6 | `retraite-quebec-role-employeur-rrq`, `quebec-rqap-revenu-maximal-assurable`, `cgap-baisse-taux-rqap-2026`, `finances-quebec-depenses-fiscales-2025`, `cra-t4127-122e-edition` |
| **Total** | **97** | **82** | **1** | **14** | **13 sources** |

- Le registre `data/sources.json` compte 28 sources, toutes d'autorité A sauf `taxtips-calculateur-impot-canada` (C) : 13 donnent des valeurs, 12 sont les formulaires de 2025 que suivent les feuilles de calcul (tâches 1.9 et 1.10), 3 sont les oracles (tâche 1.11).
- Le T4127 (122e édition, en vigueur le 1er janvier 2026) porte à lui seul 49 des 97 valeurs : la partie Ontario, les taux du RPC et le traitement fiscal des cotisations y sont écrits pour la paie, et la déclaration de 2026 n'est pas publiée.
- `data/captures/` compte 63 captures : 43 de sources (dont trois gardées comme preuve sans être citées : la cotisation au Fonds des services de santé et la prime de la RAMQ, tâche 1.8) et 20 relevés d'oracle.
- Aucune valeur n'a manqué de source officielle. Aucune valeur n'est écrite de mémoire.

Les quinze valeurs qui ne sont pas lues telles quelles :

| Fichier et chemin | Valeur | Niveau | Ce qui est interprété |
|---|---|---|---|
| `ontario/income-tax.json` `$.nonRefundableCreditRate` | 0,0505 | 2 | Le T4127 dit « le taux d’impôt provincial ou territorial le moins élevé » (règle K1P) : c'est le premier taux du tableau 8.1. |
| `federal/payroll.json` `$.cpp.taxTreatment.creditRate`, `.deductionRate`, `.secondEnhancementDeductedShare` | 0,0495 ; 0,01 ; 1 | 3 | Ce qui donne un crédit et ce qui se déduit, lu dans les formules de paie K2 et F5 du T4127 et appliqué aux lignes 30800 et 22215 de la déclaration annuelle, dont le guide de 2026 n'est pas publié. |
| `quebec/income-tax.json` `$.brackets[0..3].rate` et `$.nonRefundableCreditRate` | 0,14 ; 0,19 ; 0,24 ; 0,2575 ; 0,14 | 3 | Fixés par la loi de 2023 « à compter de l’année d’imposition 2023 » ; qu'ils valent encore en 2026 est une lecture (aucune modification trouvée), Revenu Québec et LégisQuébec refusant l'outil. |
| `quebec/payroll.json` `$.qpp.federalTaxTreatment.*` (trois) | 0,053 ; 0,01 ; 1 | 3 | Comme le RPC, par les formules K2Q et F5Q du T4127. |
| `quebec/payroll.json` `$.qpp.quebecTaxTreatment.*` (deux) | 0,01 ; 1 | 3 | Les deux suppléments du RRQ se déduisent, la cotisation de base ne donne aucun crédit : lu dans les dépenses fiscales du ministère des Finances, la TP-1 de 2026 n'étant pas publiée. |
| `quebec/payroll.json` `$.qpip.federalTaxTreatment.creditShare` | 1 | 3 | Toute la cotisation au RQAP donne le crédit fédéral (formule K2Q). |

### Les cas de référence

Dix cas (`data/reference-cases/2026/`) et leurs feuilles (`docs/reference-cases/2026/`) : une personne seule de moins de 65 ans, locataire, sans enfant, un seul revenu d'emploi d'un employeur de sa province, à cinq revenus. 41 lignes par cas d'Ottawa, 42 par cas de Gatineau, sous 67 identifiants de ligne stables (`data/reference-cases/README.md`).

| Revenu brut | Ottawa : impôts et cotisations | Gatineau : impôts et cotisations | Écart (Gatineau moins Ottawa) | Reste à Ottawa | Reste à Gatineau |
|---|---|---|---|---|---|
| 30 000 $ | 3 763,12 $ | 4 343,50 $ | 580,38 $ | 26 236,88 $ | 25 656,50 $ |
| 55 000 $ | 11 138,72 $ | 12 768,42 $ | 1 629,70 $ | 43 861,28 $ | 42 231,58 $ |
| 85 000 $ | 21 320,58 $ | 24 940,31 $ | 3 619,73 $ | 63 679,42 $ | 60 059,69 $ |
| 125 000 $ | 34 827,72 $ | 40 456,39 $ | 5 628,67 $ | 90 172,28 $ | 84 543,61 $ |
| 250 000 $ | 93 454,42 $ | 101 464,77 $ | 8 010,35 $ | 156 545,58 $ | 148 535,23 $ |

Ce que les cas exercent : le crédit LIFT qui annule l'impôt de l'Ontario à 30 000 $, la surtaxe de l'Ontario (125 000 $ et 250 000 $), chaque palier plafonné de la contribution-santé, le second supplément du RPC et du RRQ, le plafond du RQAP, les quatre colonnes de la grille 401 du Québec, le montant pour personne vivant seule entier puis réduit, la déduction pour travailleur à son maximum, la réduction du montant personnel de base fédéral à 250 000 $, l'arrondi de la moitié vers le haut. La réduction de l'impôt de l'Ontario est nulle dans les cinq cas : aucun cas ne la rend positive.

### Les oracles

Vingt relevés, deux par cas, par trois parcours scriptés de `tools/capture/flows/` : le CDRP de l'ARC (autorité A, les dix cas, rejoué en dix paies), le calculateur du revenu disponible de Finances Québec (A, Gatineau) et TaxTips.ca (C, Ottawa, faute d'oracle officiel de l'impôt de l'Ontario). 255 comparaisons ligne à ligne, chacune vérifiée par les tests du calcul (tâches 1.14 et 1.16).

| Cas | Impôt fédéral (feuille) | CDRP | TaxTips ou Finances Québec | Plus grand des autres écarts |
|---|---|---|---|---|
| Ottawa 30 000 $ | 1 397,37 $ | 1 397,40 $ | 1 397 $ | 0,47 $ |
| Ottawa 55 000 $ | 4 632,07 $ | 4 632,10 $ | 4 632 $ | 0,50 $ |
| Ottawa 85 000 $ | 10 226,60 $ | 10 226,63 $ | 10 227 $ | 0,50 $ |
| Ottawa 125 000 $ | 18 802,14 $ | 18 802,58 $ | 18 802 $ | 0,49 $ |
| Ottawa 250 000 $ | 53 524,01 $ | 53 523,65 $ | 53 524 $ | 0,50 $ |
| Gatineau 30 000 $ (net de l'abattement) | 1 152,46 $ | 1 152,50 $ | 1 152 $ | 0,50 $ |
| Gatineau 55 000 $ | 3 840,28 $ | 3 840,30 $ | 3 840 $ | 1,00 $ |
| Gatineau 85 000 $ | 8 493,97 $ | 8 493,99 $ | 8 494 $ | 0,50 $ |
| Gatineau 125 000 $ | 15 645,50 $ | 15 645,91 $ | 15 646 $ | 0,51 $ |
| Gatineau 250 000 $ | 44 638,26 $ | 44 638,01 $ | 44 638 $ | 0,39 $ |

Les écarts de plus d'un dollar, tous expliqués, aucun dû à une erreur de feuille :

- **Ottawa 30 000 $, CDRP** : la retenue de l'Ontario (1 054,80 $ pour un impôt de 300,00 $) n'a pas de terme pour le CIPFR (formule T2 du T4127) ; la déclaration le rattrape. Le test compare la retenue à l'impôt de l'Ontario plus le CIPFR utilisé (1 054,74 $).
- **Ottawa 30 000 $, TaxTips.ca** : il affiche le CIPFR utilisé (755 $, limité à l'impôt), la feuille le crédit calculé de l'ON428-A (875 $) ; l'impôt de l'Ontario est le même.
- **Gatineau, Finances Québec** : le calculateur compte la prime du régime public d'assurance médicaments (744 $ à 30 000 $, 766 $ au-delà), sans option pour un régime collectif ; le cas suppose celui de l'employeur (décision du mainteneur, tâche 1.10).

Les autres écarts, au plus un dollar, viennent de l'arrondi au dollar de TaxTips.ca et de Finances Québec et de l'arrondi au cent de chacune des dix paies du CDRP (à Gatineau 55 000 $, trois arrondis au dollar s'additionnent pour faire 1,00 $). Les cotisations du CDRP égalent les feuilles à 0,05 $ près, et ses maximums sont exacts.

### Le calcul et l'API

- Modules `Sources` (la grille de confiance, le catalogue, `GET /sources`), `Taxation` (38 value objects : cotisations et impôts des deux côtés) et `Comparison` (`Household`, `LineItem`, `ComparisonResult`, le service `HouseholdBudget`, `GET /comparisons`).
- Chaque cas exact au cent du premier coup, ligne à ligne, à chacune des tâches 1.12 à 1.16 ; aucune valeur attendue n'a changé depuis son écriture (`git diff` vide sur `data/reference-cases/` et `docs/reference-cases/` à chaque tâche de calcul).
- `bash scripts/check.sh` à la fin de la phase : 993 tests unitaires, 91 d'architecture, 41 d'intégration ; `pnpm --dir tools/capture test` : 55 tests.
- La confiance suit la grille : sur les vraies données, toutes `captured`, le poste est `to-confirm` ; un test qui les passe toutes `counter-checked` (ou `reviewed`) le rend `official`, et une seule laissée `captured` le ramène à `to-confirm`.

### Ce qui reste « À confirmer », et pourquoi

1. **Toutes les valeurs et tous les cas** : les 97 citations et les dix cas sont `captured` par un agent. La grille (D3) les affiche « À confirmer » jusqu'à la contre-vérification du mainteneur. C'est voulu.
2. **Les quatorze interprétations 3** du tableau plus haut demandent en plus la revue du mainteneur (`reviewed`), et l'interprétation 2 sa contre-vérification.
3. **Les formulaires de 2026 ne sont pas publiés.** Les feuilles suivent ceux de 2025 (T1 5006-R et 5005-R, annexes 8, feuille de travail fédérale, ON428, ON428-A, TP-1 et ses annexes B et U, grilles, guide), numéros de ligne supposés inchangés, et le traitement fiscal des cotisations vient des formules de paie. À recapturer quand l'ARC et Revenu Québec les publieront (début 2027).
4. **Les règles d'arrondi sont des lectures** : celle de l'ARC (au cent, la moitié vers le haut, l'impôt par colonne comme la partie A) vient du T4127 et des constantes des formulaires ; Revenu Québec n'en écrit aucune dans son guide de 2025, et les cas appliquent celle de l'ARC.
5. **Revenu Québec, LégisQuébec et la RAMQ refusent l'outil de capture** (HTTP 403). Les taux du Québec viennent de la loi de 2023 et les formulaires de 2025 de téléchargements du mainteneur (`tools/capture --file`, complément de D4).
6. **Les hypothèses du profil**, écrites dans chaque cas : retenues de l'employeur exactes (ligne 16 de l'annexe 8 nulle), régime collectif d'assurance médicaments toute l'année, aucune cotisation au Fonds des services de santé sur un revenu d'emploi, crédit d'impôt compensatoire fédéral (ligne 34990) nul et non calculé, seuil de 64 699 $ de l'annexe B (2025) sans valeur de 2026, sans effet pour une personne seule.

## 2. Ce qui attend le mainteneur

### Contre-vérifier (P3)

La procédure est [`../sources/contre-verification.md`](../sources/contre-verification.md) : `curl "http://localhost:5080/sources?status=captured"` liste les 97 citations, les interprétations 3 d'abord.

- **Les quatorze interprétations 3**, en trois groupes, à poser `reviewed` ou `disputed` :
  - le traitement fiscal fédéral du RPC (`federal/payroll.json`, `$.cpp.taxTreatment`, trois valeurs) et du RRQ et du RQAP (`quebec/payroll.json`, `$.qpp.federalTaxTreatment` et `$.qpip.federalTaxTreatment`, quatre valeurs) : à lire dans le guide 5000-G et l'annexe 8 de 2026 quand ils paraîtront, ou dès maintenant dans ceux de 2025 ;
  - le traitement du RRQ à l'impôt du Québec (`$.qpp.quebecTaxTreatment`, deux valeurs) : l'annexe U et la ligne 248 de la TP-1 ;
  - les quatre taux de la table d'impôt du Québec et le taux de ses crédits (`quebec/income-tax.json`) : la page des taux de Revenu Québec ou la Loi sur les impôts codifiée, dans un navigateur, puisque l'outil y est refusé.
- **Les 83 autres citations**, à poser `counter-checked` ou `disputed` (avec sa note). Le T4127 en porte 49 : un seul document à rouvrir pour la moitié du travail.
- **Les dix cas et leurs vingt relevés d'oracle** (D5, point 6) : la spec (section 4) ne publie un poste que si ses cas ont été contre-vérifiés. Le format des cas a une `verification`, mais la procédure ne dit pas encore comment contre-vérifier un cas : relire la feuille et refaire un relevé d'oracle sans partir de la capture de l'agent semble le plus proche de celle des citations. À écrire dans la procédure quand le mainteneur l'aura fixé.

### Recapturer quand 2026 paraîtra

- ARC : la T1 de 2026 (5006-R, 5005-R), les annexes 8, la feuille de travail fédérale, l'ON428 et l'ON428-A, le guide 5000-G. Puis pointer vers eux `forms` des cas et les trois citations de `$.cpp.taxTreatment`, et les citations de l'Ontario dont la règle vient d'une formule de paie (surtaxe, contribution-santé, réduction). Relire les numéros de ligne et la ligne 34990.
- Revenu Québec, par un téléchargement du mainteneur et `tools/capture --file` : la TP-1 de 2026, son guide, ses annexes B et U et ses grilles. Puis pointer vers eux les interprétations 3 du Québec et relire les pourcentages dérivés du RRQ.
- Une recapture fait repartir sa citation de `captured` : la contre-vérification de la valeur recapturée est à refaire.

### Prérequis encore ouverts

P1 (hook pre-commit, facultatif), P2 (pousser `main`), P3 (ci-dessus) ; P4 à P8 viennent avec les phases 4 et 5 ; P9 (un template de query qui calcule) est la première demande du bilan HardSlice ci-dessous.

### Décisions à prendre avant la phase 2

Elles sont reprises dans la phase 2 de la feuille de route, là où une tâche en dépend.

1. **Les éléments écrits à la main** (décidé le 2026-11-24 : complément daté de D6, repris dans `AGENTS.md`). La phase 1 a écrit à la main, faute de template, des éléments que la règle « toujours le template » ne couvre pas par D6 : le service du domaine `HouseholdBudget`, les services des contrats publics (`ReferenceCatalog`, `PayrollReference`, `IncomeTaxReference`, `TaxationReference`, `ComparisonReference`) et les énumérations du domaine. Chaque fois, la tâche le demandait. La phase 2 en écrira d'autres (les modules `Childcare` et `Benefits`). Proposition : un complément daté de D6 qui les ajoute aux exceptions, jusqu'à ce que HardSlice ait leurs templates, sur la forme que la phase 1 a fixée.
2. **Les prestations qui dépendent du loyer** (la part impôts fonciers de la Prestation Trillium de l'Ontario, et toute autre que la recherche trouvera) alors que le loyer n'arrive qu'en phase 3. Proposition dans la tâche 2.10.
3. **La contre-vérification d'un cas de référence** : sa procédure (ci-dessus), écrite par la tâche 2.0.
4. **Le lieu de travail par défaut de `GET /comparisons`**, quand la chaîne de requête ne le donne pas. Proposition dans la tâche 2.4.

## 3. Bilan HardSlice

### En chiffres

- 18 tâches, 25 entrées au journal des frictions : 5 écrites avec l'architecture, avant tout code, et 20 au fil des tâches (1.1 : 2, 1.2 : 1, 1.3 : 3, 1.4 : 3, 1.5 : 2, 1.9 : 1, 1.12 : 2, 1.13 à 1.16 : 1 chacune, 1.17 : 2). Les tâches de données, d'outillage et de documents (1.6, 1.7, 1.8, 1.10, 1.11) n'en ont ajouté aucune : HardSlice ne les touchait pas. Toutes sont encore ouvertes.
- Aucune règle affaiblie, aucun fichier protégé modifié, aucune suppression de diagnostic, aucun `hardslice-justification`. Le check a toujours fini en moins d'une minute (de 21 à 44 secondes quand une tâche l'a mesuré).
- Aucun faux positif d'un analyseur. Le seul diagnostic levé pendant la phase, HS015 entre l'écriture d'une slice à la main et son enregistrement (1.5), était juste. HS012 et HS016 n'ont jamais levé, mais ont façonné le code : deux éléments sont passés au contrat d'un module avant qu'ils ne lèvent (1.17). HS006 n'a rien à examiner dans un handler qui ne lit aucun `DbSet`.
- Le coût réel est ailleurs : tout ce que la phase a construit dans le domaine est fait de value objects et de services (D6), le chemin « calcul » que ce projet éprouve, et c'est là que les templates manquent. les 48 value objects générés par `hardslice-value-object` (7 dans `Sources`, 38 dans `Taxation`, 3 dans `Comparison`) ont tous été réécrits en entier ; deux slices, un service du domaine, les douze types des contrats publics (catalogue, traductions, références) et six énumérations ont été écrits à la main.

### Les classes

- **Bloquante** : HardSlice n'offre aucun moyen de faire la chose dans ses règles ; la phase n'a avancé que par une exception écrite (D6) ou par un élément écrit à la main que la tâche autorisait, et la phase 2 le refera. Aucune tâche n'a été arrêtée.
- **À corriger avant la prochaine version** : la chose se fait, mais au prix d'un travail perdu à chaque tâche, d'un conflit avec une règle du projet (les tests d'abord, D5) ou d'un nom faux qui se propage dans l'API publique.
- **À mettre dans ses issues** : un manque de documentation, une suggestion ou une limite connue, sans coût répété.

### Chaque entrée du journal

Les entrées sont dans l'ordre du journal ; leur titre est celui du journal, en anglais.

| # | Entrée | Tâche | Verdict du journal | Classe | Ce qu'il faudrait |
|---|---|---|---|---|---|
| 1 | hardslice-api, PostgreSQL required by an application whose reads never touch a database | architecture | suggestion | Issues | Une option de `hardslice-api` sans base, ou une base ajoutée avec le premier agrégat. |
| 2 | hardslice-query, no form for a query that computes without a stored aggregate | architecture | template manquant | **Bloquante** | `hardslice-query --result computed`, sans `--aggregate`, dont le handler reçoit un service du contrat du module. Exception D6 tant qu'il manque (P9). |
| 3 | no place for reference data that several modules read | architecture | documentation | Issues | Tranché en 1.4 (entrée 12) ; dire dans la fiche de HS017 où va un store qui construit le domaine d'un module. |
| 4 | hardslice-value-object, no shared kernel for value objects every module uses | architecture | suggestion | Issues | Un dossier de noyau partagé du domaine, accepté par `hardslice-value-object` sans module. Sans coût : `Money` et `Rate` vivent dans `Taxation` (D6). |
| 5 | no mechanism for the confirmation e-mail of a waitlist | architecture | limite connue | Issues | Une outbox. Hors de la v1 (D11). |
| 6 | hardslice-api, the generated `.gitignore` leaves `.claude/settings.local.json` to be committed | 1.1 | suggestion | Issues | La ligne dans le `.gitignore` généré ; retirer alors celle du dépôt. |
| 7 | hardslice-api, generating into an existing repository is not documented, and `.claude/` is protected as a whole | 1.1 | documentation, suggestion | Issues | Une section « Generate into an existing repository » ; protéger les fichiers que HardSlice écrit dans `.claude/` plutôt que tout le dossier. |
| 8 | check and hooks, a tool outside .NET is neither verified nor spared | 1.2 | suggestion | Issues | `extraChecks` dans `hardslice.json`, lancés par le check et la CI générée ; un hook de fin de tour qui saute la partie .NET quand rien de .NET n'a changé. La phase 4 (`web/`) le ressentira. |
| 9 | hardslice-value-object, one `decimal Value` for value objects of several fields | 1.3 | suggestion | **À corriger** | `--fields Name:Type,...` sur le modèle de `--parameters`, avec un refus et un test par champ ; l'égalité d'une collection dans le skill. |
| 10 | no template nor guidance for the enumerations of the domain | 1.3 | template manquant, documentation | **À corriger** | `hardslice-enum`, ou une ligne d'`add-aggregate` (à la main, valeurs explicites à partir de 1, `Enum.IsDefined`). Peu coûteux, et chaque phase en ajoute. |
| 11 | hardslice-module, a module made only of value objects works, its folders created by the first value object | 1.3 | règle qui marche, documentation | Issues | Nommer le module sans agrégat dans la dernière étape d'`add-module`. |
| 12 | a store loaded at startup that several modules read, placed in the public contract of a module | 1.4 | documentation | Issues | Dire qu'un store qui construit le domaine d'un module va dans son contrat ; la validation au démarrage rejoint l'entrée 19. |
| 13 | embedded resources from a folder outside the web project, which works but which the edit hook does not watch | 1.4 | suggestion | Issues | Le hook d'édition qui construit aussi après l'édition d'une ressource embarquée. |
| 14 | no template for a service of a module's public contract | 1.4 | suggestion | **Bloquante** | `hardslice-contract-service --module --name` : le service, sa ligne d'enregistrement, ses tests. Douze types de contrat public écrits à la main en phase 1 ; `Childcare` et `Benefits` en demanderont. |
| 15 | hardslice-query, a query without stored aggregate written by hand: what the rules saw, and optional filters | 1.5 | template manquant | **Bloquante** | Le même manque que l'entrée 2 (première slice à la main), plus un filtre facultatif (`Year:int?`) et un filtre d'énumération dans `--parameters`. |
| 16 | hardslice-query, the DTO of a list is named in the plural for each of its elements | 1.5 | suggestion | **À corriger** | Nommer l'élément au singulier (`SourceDto`) ; dire où vont les DTO imbriqués. Le nom passe dans l'OpenAPI et les types TypeScript du site (phase 4). |
| 17 | HS018, a test of data that follows no slice placed in the module folder that reads the data | 1.9 | documentation | Issues | Un dossier de tests des données (`tests/<Project>.Tests/Data/`) que HS018 ignore exprès, documenté. |
| 18 | hardslice-value-object, ten value objects of a calculation rewritten whole, the common ones born in a module | 1.12 | suggestion | **À corriger** | Le même `--fields` que l'entrée 9, et `--kind result` pour un résultat calculé sans règle propre. |
| 19 | a module whose registration translates the store that another module loads at startup | 1.12 | documentation, suggestion | **À corriger** | Une façon documentée de construire au démarrage les valeurs d'un module depuis le store d'un autre, qui tienne sous `AppFactory`, et l'ordre des modules imprimé par `hardslice-module`. Trois modules en dépendent déjà ; la phase 2 en ajoute deux. |
| 20 | hardslice-value-object, a domain service that composes several value objects has no form of its own | 1.13 | template manquant, documentation | **Bloquante** | `hardslice-domain-service --module --name`, et une section d'`add-aggregate` sur le choix entre service et méthode d'un value object. `HouseholdBudget` écrit à la main en 1.17. |
| 21 | hardslice-value-object, generated tests that do not compile block the tests of the reference cases written first | 1.14 | suggestion | **À corriger** | Des tests générés qui compilent quelle que soit la forme du value object (ou `--fields`). Aujourd'hui, ils contredisent les tests d'abord (D5) : il a fallu les écarter du projet en 1.16. |
| 22 | hardslice-value-object, a second plan computed like the first is duplicated whole, with no form to share the computation | 1.15 | suggestion, documentation | **À corriger** | Un paragraphe d'`add-aggregate` sur deux value objects qui partagent un calcul (un value object commun qu'ils tiennent, ou un service). Le navetteur et les couples multiplient ces calculs. |
| 23 | hardslice-value-object, the federal tax of a resident of Quebec duplicates that of Ontario, and a treatment shared by two plans needs one overload per plan | 1.16 | suggestion | **À corriger** | La même forme que l'entrée 22 ; environ 150 lignes répétées, et une surcharge par régime faute d'interface que les templates connaissent. |
| 24 | hardslice-query, the central query written by hand on the form of `--result summary`, its 404 without a case and its route on the group | 1.17 | template manquant, documentation | **Bloquante** | Le même manque que l'entrée 2 (deuxième slice à la main), plus un validateur qui lit un service du module, une option sans 404, et `--route /` documenté. |
| 25 | HS012 and HS016, the central query composes three modules through their public contracts: nothing blocked, two things moved to a contract | 1.17 | règle qui marche | Issues | Rien à corriger dans les règles ; les suggestions rejoignent les entrées 19 et 20. |

Bilan : 5 bloquantes (2, 14, 15, 20, 24), 8 à corriger avant la prochaine version (9, 10, 16, 18, 19, 21, 22, 23), 12 à mettre dans ses issues (1, 3, 4, 5, 6, 7, 8, 11, 12, 13, 17, 25).

### Ce que HardSlice devrait faire d'abord

Les 25 entrées se ramènent à huit demandes, dans l'ordre où elles soulageraient la phase 2 :

1. **`hardslice-query --result computed`** (entrées 2, 15, 24) : la query sans agrégat stocké, avec un validateur qui lit un service du module, des filtres facultatifs et d'énumération, et sans 404 quand le validateur connaît la sélection. Trois slices de ce projet l'attendent (`GetSources`, `CompareHouseholds`, `GetHouseholdArchetypes`).
2. **`hardslice-domain-service`** (entrées 20, 22, 23) et une section d'`add-aggregate` sur le partage d'un calcul entre value objects.
3. **`hardslice-value-object --fields`** et des tests générés qui compilent toujours (entrées 9, 18, 21) : la demande qui ferait gagner le plus de temps à chaque tâche de calcul, et lèverait le conflit avec les tests d'abord.
4. **`hardslice-contract-service`** (entrée 14) et une façon documentée de dépendre, au démarrage, des valeurs d'un autre module (entrées 12, 19).
5. **Les énumérations** du domaine (entrée 10).
6. **La documentation** : `--route /` (24), le nom des DTO d'une liste (16), les tests de données (17), le module sans agrégat (11), la génération dans un dépôt existant (7), la place d'un store (3, 12).
7. **L'outillage** : les vérifications hors .NET (8), le hook sur les ressources embarquées (13), le `.gitignore` (6), la protection de `.claude/` (7).
8. **La plateforme** : une application sans base (1), l'outbox (5), le noyau partagé (4).

### Ce qui a bien marché

- La génération de la solution dans un dépôt existant, du premier coup, et un premier check vert sans module d'exemple (1.1).
- Un outil hors .NET (`tools/capture`) sans aucune gêne des règles ni des dossiers protégés (1.2).
- Les règles de modules et de slices (HS012, HS016) qui poussent au bon endroit, par le contrat public, sans jamais bloquer une composition légitime de trois modules (1.17).
- Le hook d'édition qui renvoie les erreurs de build en quelques secondes, et le check de fin de tour qui garde la règle « fini quand le check passe ».
