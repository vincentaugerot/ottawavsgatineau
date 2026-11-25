# Bilan de la phase 2 : couples, familles et navetteur

Écrit le 25 novembre 2026, à la fin de la tâche 2.16 de [`../product/roadmap.md`](../product/roadmap.md), sur le modèle du [bilan de la phase 1](phase-1.md). Il sert au mainteneur : ce que la chaîne a donné, ce qui attend sa contre-vérification, et ce que la phase a appris de HardSlice. Les tableaux complets des valeurs relevées sont dans les « Résultat » des tâches 2.2, 2.6, 2.9, 2.10 et 2.11 de la feuille de route, et la recherche du navetteur dans [`navetteur.md`](navetteur.md) ; ce bilan en garde ce qui demande une décision ou un œil.

Le but de la phase était d'étendre le foyer de la phase 1 aux trois situations qui font la région : le navetteur et le cas inverse, avec leur trésorerie ; les couples et leurs transferts ; les familles, leur garde et leurs prestations. Il est atteint, avec deux manques connus et décidés par le mainteneur (l'Allocation famille et l'ACT du Québec, dont les paramètres ne sont pas publiés) : `GET /comparisons` sert les 36 cas de référence au cent, avec leurs adultes, leurs enfants, trois postes (impôts et cotisations, garde des enfants, allocations et crédits remboursables), la trésorerie de chaque adulte qui travaille de l'autre côté de la rivière, les hypothèses, la trace, les sources et l'édition. Rien n'est encore publiable : tout est « À confirmer » tant que le mainteneur n'a pas contre-vérifié (spec, section 4).

## 1. Ce que la chaîne a donné

### Les données

Seize fichiers dans `data/2026/` (cinq à la fin de la phase 1), 274 valeurs citées (97), chacune avec son texte exact retrouvé dans sa capture par le test des citations. La phase en a ajouté 177, dans onze nouveaux sujets et quatre fichiers existants :

| Fichier | Tâche | Valeurs ajoutées | Interprétation 1 | 2 | 3 |
|---|---|---|---|---|---|
| `federal/withholding.json`, `ontario/withholding.json`, `quebec/withholding.json` | 2.2 | 14 | 14 | 0 | 0 |
| `federal/settlement.json` | 2.2 | 12 | 11 | 0 | 1 |
| `quebec/settlement.json` | 2.2 | 12 | 9 | 0 | 3 |
| `federal/payroll.json` (`$.cpp.quebecTaxTreatment`) | 2.2 | 2 | 0 | 2 | 0 |
| `federal/income-tax.json` (`$.spouseAmount`, `$.eligibleDependantAmount`) | 2.6, 2.9 | 4 | 4 | 0 | 0 |
| `ontario/income-tax.json` (les mêmes, et `$.taxReduction.dependantChildAmount`) | 2.6, 2.9 | 5 | 3 | 2 | 0 |
| `federal/childcare.json`, `ontario/childcare.json`, `quebec/childcare.json` | 2.9 | 37 | 37 | 0 | 0 |
| `federal/benefits.json` | 2.10 | 38 | 33 | 0 | 5 |
| `ontario/benefits.json` | 2.10 | 15 | 15 | 0 | 0 |
| `quebec/benefits.json` | 2.11 | 38 | 31 | 7 | 0 |
| **Phase 2** | | **177** | **157** | **11** | **9** |
| **Total à la fin de la phase** | | **274** | **239** | **12** | **23** |

- Le registre `data/sources.json` compte 82 sources (28 à la fin de la phase 1), toutes d'autorité A sauf TaxTips.ca (C) ; 38 donnent des valeurs (13), les autres sont les formulaires que suivent les feuilles, les oracles et les preuves sans valeur citée (formulaires de 2025, lettres d'interprétation, feuilles du CIOCEIF des familles monoparentales, tarifs d'une garderie).
- Les documents qui portent le plus de valeurs : le T4127 (60, dont les constantes des formules de retenue), les paramètres du régime d'imposition de 2026 de Finances Québec (45), la page de l'ACE de l'ARC (16) et le barème du crédit ASGE de l'Ontario (15). Rouvrir ces quatre documents couvre la moitié de la contre-vérification.
- `data/captures/` compte 218 captures (63) : 130 de sources et 88 relevés d'oracle. La phase en a ajouté 155, dont 87 de sources et 68 relevés. Revenu Québec refuse toujours l'outil : ses onze documents de la phase sont des téléchargements du mainteneur (`--file`, complément de D4), seize en tout.
- Aucune valeur n'a manqué de source officielle, sauf trois groupes qui ne sont pas publiés et que le mainteneur a décidé d'attendre (plus bas) ; aucune valeur n'est écrite de mémoire, aucune n'a été indexée par un agent.
- Seize valeurs ne sont lues par aucun calcul : les cinq du supplément de l'ACEBE de 2027 (proposé, pas adopté) et les onze de l'Allocation famille (sa période de 2027 manque).
- Deux formes nouvelles du format de `data/` (`data/README.md`) : une date `{ month, day }` (2.2), une tranche à taux qui baisse par paliers et une fraction `{ numerator, denominator }` (2.9), et la période d'effet `periods` avec `effectiveFrom` et `effectiveUntil` (2.11), vérifiée dans tous les fichiers par `EffectivePeriods`. Une limite reste pour une estimation D faite de plusieurs captures : une citation n'en nomme qu'une (2.9).

Les vingt valeurs de la phase qui ne sont pas lues telles quelles :

| Fichier et chemin | Valeur | Niveau | Ce qui est interprété |
|---|---|---|---|
| `federal/payroll.json` `$.cpp.quebecTaxTreatment.deductionRate`, `.secondEnhancementDeductedShare` | 0,01 ; 1 | 2 | Les lignes du LE-35 de 2026 combinées pour un seul employeur. |
| `ontario/income-tax.json` `$.spouseAmount.baseAmount`, `$.eligibleDependantAmount.baseAmount` | 12 132 ; 12 132 | 2 | Déduits de l'intervalle de la TD1ON-WS de 2026 (« entre 1 103 $ et 12 132 $ »), que la feuille préremplit. |
| `quebec/benefits.json` `$.familyAllowance.periods[0].effectiveUntil` (`year`, `month`) | 2026, 12 | 2 | La fin de la période déduite de l'indexation de janvier que Retraite Québec écrit. |
| `quebec/benefits.json` `$.workPremium.*.rateWithoutChild`, `.rateWithChild`, `$.workPremium.reductionRate` | 0,116 ; 0,30 ; 0,116 ; 0,25 ; 0,10 | 2 | Les taux de l'annexe P de 2025, dont chaque maximum de 2026 des paramètres se déduit exactement. |
| `federal/settlement.json` `$.eiOverpayment.minimumInsurableEarnings` | 2 000 | 3 | La règle du guide 5000-G de 2025 appliquée à 2026. |
| `quebec/settlement.json` `$.balanceDueDate` (`month`, `day`) | 4, 30 | 3 | La date limite du guide de la TP-1 de 2025 appliquée au solde de 2026. |
| `quebec/settlement.json` `$.qpipOutsideQuebec.minimumWorkIncome` | 2 000 | 3 | Le seuil de l'annexe R de 2025 appliqué à 2026. |
| `federal/benefits.json` `$.groceriesAndEssentialsBenefit.oneTimeSupplement2027.*` (cinq) | 223 ; 117 ; 117 ; 0,06 ; 0,15 | 3 | Une mesure du Budget fédéral de 2026, proposée, pas adoptée ; non servie (décision du mainteneur). |

### Les décisions du mainteneur pendant la phase

Chacune est écrite dans la tâche qui l'a demandée et reprise dans « Avant de créer les tâches » de la phase 2 :

- la mise à niveau de HardSlice lancée par un agent, sous les conditions d'`AGENTS.md` (2.H) ;
- le transfert de la ligne 43800 : le plus petit de 45 % de l'impôt retenu, de l'excédent de l'impôt retenu sur l'impôt fédéral net après l'abattement et de la ligne 450 de la TP-1 (2.3), qui reste d'interprétation 3, la loi laissant le choix au contribuable ;
- le prix d'une place non subventionnée : aucune source publique ; à Gatineau, le foyer donne son tarif journalier, à Ottawa une place est au tarif plafonné de 22 $ (2.9, spec modifiée) ;
- l'ACT propre au Québec de 2026 : attendre l'annexe 6 du Québec de 2026 (janvier 2027), et d'ici là pas d'ACT à Gatineau (2.10) ; le supplément de l'ACEBE de 2027 n'est servi qu'une fois adopté (2.10) ;
- les montants de 2027 de l'Allocation famille : 2.11 close sans eux, puis les familles de 2.13 faites sans ses lignes (2.11, 2.13) ; la composante logement du crédit pour solidarité servie à un foyer locataire d'un logement admissible (2.11).

### Les cas de référence

36 cas (`data/reference-cases/2026/`) et leurs feuilles (`docs/reference-cases/2026/`), 3 030 lignes, sous 139 identifiants de ligne stables (67 à la fin de la phase 1) : les dix personnes seules de la phase 1, qui ont gagné leurs prestations en 2.12, et 26 cas nouveaux.

| Cas nouveaux | Tâche | Ce qu'ils exercent |
|---|---|---|
| `gatineau-commuter-<revenu>` et `ottawa-commuter-<revenu>`, aux cinq revenus de la phase 1 | 2.3 | Le navetteur et le cas inverse : le RPC d'un résident du Québec (RC381), l'annexe 10 et le RQAP de l'annexe R, le T2204, la ligne 43800 et la ligne 454, puis les retenues de dix paies (T4127, TP-1015.F), le solde de chaque déclaration et les acomptes. |
| `<côté>-couple-55000-55000`, `-85000-0`, `-125000-12000`, `<côté>-commuter-couple-85000-55000` | 2.7 | Les montants pour conjoint en partie et entiers, les transferts nuls des lignes 32600 et 58640, le CIPFR sur le revenu familial, le transfert de la partie inutilisée des crédits du Québec (lignes 430 à 432), un couple dont chaque adulte travaille d'un côté. |
| `<côté>-single-parent-55000`, `-family-subsidized-85000-55000`, `-family-unsubsidized-85000-55000`, `-family-school-age-125000-0` | 2.13 | La déduction pour frais de garde, la personne à charge admissible, la réduction de l'Ontario pour enfants, la garde subventionnée et non subventionnée, les crédits CARE et de l'annexe C, l'ACE, la POE, l'ACEBE avec enfants, les fournitures scolaires. |

Ce que donnent les cas, sur ce qu'il reste au foyer par an (revenu d'emploi moins les impôts, les cotisations et la garde, plus les prestations ; à Ottawa avec le CIOCEIF du loyer de l'hypothèse des cas, 18 000 $, que `GET /comparisons` ne sert pas encore ; à Gatineau sans l'Allocation famille) :

| Paire comparée | Reste à Ottawa | Reste à Gatineau | Écart (Gatineau moins Ottawa) |
|---|---|---|---|
| Couple 55 000 $ et 55 000 $ | 87 722,56 $ | 84 384,20 $ | −3 338,36 $ |
| Couple 85 000 $ et 0 $ | 66 539,67 $ | 64 636,21 $ | −1 903,46 $ |
| Couple 125 000 $ et 12 000 $ | 102 123,22 $ | 97 416,87 $ | −4 706,35 $ |
| Couple 85 000 $ (Ottawa) et 55 000 $ (Gatineau) | 107 394,79 $ | 102 471,55 $ | −4 923,24 $ |
| Parent seul, 55 000 $, un enfant de 3 ans en garde subventionnée | 55 255,20 $ | 50 822,43 $ | −4 432,77 $ |
| Couple 85 000 $ et 55 000 $, deux enfants en garde subventionnée | 107 005,10 $ | 105 218,35 $ | −1 786,75 $ |
| Le même couple, garde non subventionnée (Ottawa au plafond de 22 $) | 107 005,10 $ | 98 147,56 $ | −8 857,54 $ |
| Couple 125 000 $ et 0 $, deux enfants de 10 et 14 ans | 98 749,96 $ | 94 779,65 $ | −3 970,31 $ |

- **Le lieu de travail** ne change l'année que par le régime de pension : à revenu égal, le navetteur garde de 81,91 $ à 219,76 $ de plus que le résident de Gatineau qui travaille à Gatineau (le RPC au lieu du RRQ, sans rattrapage), et le cas inverse de 79,77 $ à 201,44 $ de moins que le résident d'Ottawa qui travaille à Ottawa. **La trésorerie**, elle, change : le navetteur reçoit un remboursement fédéral (29,76 $ à 3 559,16 $), verse dès 85 000 $ quatre acomptes au Québec (823,02 $ à 2 783,64 $ chacun) et lui doit au 30 avril le RQAP de la ligne 439 (jusqu'à 1 557,26 $) ; le cas inverse ne doit aucun acompte et reçoit un remboursement fédéral de 804,71 $ à 7 816,27 $ (l'impôt du Québec retenu, rendu par la T1).
- **La garde subventionnée** coûte moins à Gatineau (5 037,30 $ pour deux enfants contre 10 680,12 $), mais l'écart des impôts l'emporte ; la garde non subventionnée de Gatineau (14 014,50 $ au tarif d'une garderie, crédit de l'annexe C déduit) creuse l'écart le plus grand de la phase.
- **L'Allocation famille manque aux quatre familles de Gatineau** : le calculateur de Finances Québec la donne de 3 134 $ à 3 785 $ dans sa colonne 2026 (année civile, pas la période de juillet à juin). C'est le plus gros manque connu de la comparaison : il réduirait de moitié ou plus l'écart de chaque famille, et pourrait renverser celui de la garde subventionnée. Tant qu'il manque, la réponse le dit (`benefits.family-allowance`).
- Les prestations des foyers sans enfant ne touchent que les revenus de 30 000 $ et de 55 000 $ d'une personne seule (3 052,27 $ et 490,59 $ à Ottawa, 1 960,00 $ et 966,95 $ à Gatineau) ; à 85 000 $ ou plus, et pour les quatre couples, toutes sont nulles.

### Les oracles

88 relevés (20 à la fin de la phase 1) par quatre parcours scriptés de `tools/capture/flows/`, 1 332 comparaisons ligne à ligne (255), chacune vérifiée par les tests du calcul :

| Oracle | Autorité | Relevés | Ce qu'il contrôle |
|---|---|---|---|
| CDRP de l'ARC (`cra-pdoc`) | A | 34 | Retenues et cotisations, par adulte d'un couple (`--adult`) ; province d'emploi lue dans `workplace`. |
| Calculateur du revenu disponible de Finances Québec | A | 18 | Impôts, cotisations, garde, crédit pour solidarité, prime au travail, ACE, fournitures scolaires, à Gatineau. |
| TaxTips.ca | C | 18 | Impôts fédéral et de l'Ontario, montants pour conjoint et personne à charge, déduction pour frais de garde, crédit CARE, à Ottawa. |
| Calculateur de prestations pour enfants et familles de l'ARC (`cra-cfbc`, nouveau en 2.12) | A | 18 | ACEBE, ACT (son avance), CTVO, CIOCEIF, ACE et POE, à Ottawa. |

Les 156 écarts de plus d'un dollar sont tous expliqués, chacun avec son explication dans le cas, et le test refait chaque explication. Ceux que la phase ajoute :

- **Aucun calculateur ne connaît le lieu de travail** sauf le CDRP, qui ne connaît pas la résidence : le navetteur et le cas inverse se relisent, à un dollar, contre le cas `single` du côté de la résidence, plus la cotisation de base au RPC ou au RRQ.
- **Le CDRP** retient au code de demande 1, sans le montant pour conjoint, et arrondit un demi-cent exact vers le bas (calcul en virgule flottante), contre la règle du T4127 que suivent les feuilles (au plus 0,10 $).
- **Finances Québec** compte la prime du régime public d'assurance médicaments (hypothèse des cas : le régime collectif de l'employeur), compte dans son année 2026 le versement de juin 2026 de l'ACEBE, une ACT du Québec de 2026 sans source publiée (832 $ à 30 000 $) et un « Versement spécial pour l'épicerie et l'énergie » (100 $ ou 150 $) que les données n'ont pas, et plafonne les frais de garde à 15 000 $ par enfant.
- **TaxTips.ca** affiche sans plancher le sous-total de l'impôt de l'Ontario d'un adulte aux crédits supérieurs à l'impôt, que l'ON428 ramène à 0.
- **Le calculateur de prestations de l'ARC** donne l'avance de l'ACT (AACT, sur les montants de 2025), pas l'ACT de l'année 2026, et son total n'est pas la somme de ses rangées (il n'est pas comparé).
- **Un écart dont la cause n'est pas trouvée**, seulement mesurée : avec la déduction pour frais de garde de l'adulte 2, Finances Québec réduit l'impôt fédéral des deux couples en garde d'environ 12,04 % de la déduction au lieu des 11,69 % de la feuille (5,39 $ et 43,85 $), alors que TaxTips.ca calcule la même déduction comme la feuille à Ottawa. À contre-vérifier en premier.

Les oracles ont servi : TaxTips.ca a révélé une erreur de la première version des feuilles des couples (la réduction de l'Ontario d'un adulte sans impôt, 600 $ au lieu de 0, ON428 ligne 80), corrigée avant tout commit, et le TP-1026 a corrigé l'ordre de grandeur des acomptes de la recherche (823,02 $ au lieu d'environ 858 $). Aucun oracle ne couvre les lignes `settlement.*` ni `instalments.*` : elles ne se vérifient que par leurs feuilles.

### Le calcul et l'API

- Cinq modules : `Sources`, `Taxation`, `Comparison`, et deux nés d'`add-module` pendant la phase, `Childcare` et `Benefits`, sans slice (la comparaison les appelle par le domaine, D6). Leurs contrats se construisent au démarrage par `AddSingletonBuiltAtStart`, dans un ordre libre de `Program.cs` (un test les enregistre dans l'ordre inverse).
- 66 value objects de plus, tous nés de `hardslice-value-object --fields` (28 dans `Taxation`, 4 dans `Comparison`, 11 dans `Childcare`, 23 dans `Benefits`) ; quatre énumérations écrites à la main (`PensionPlan`, `Province`, `Workplace`, `LineDirection`) ; un service du domaine statique (`PayWithholding`) ; trois services de contrat (`WithholdingReference`, `ChildcareReference`, `BenefitsReference`) et la classe des codes de la comparaison (`ComparisonNames`). `ReferenceReader` est passé au contrat de `Sources`. `HouseholdBudget` compose désormais un adulte ou un couple, avec ou sans enfants, et prend 33 paramètres.
- L'impôt fédéral se calcule une seule fois pour les quatre situations, sur `FederalContributionAmounts` : la copie de 1.16 a disparu (2.4).
- `GET /comparisons?year=&income=&workplace=&secondIncome=&secondWorkplace=&child=` : le second adulte par deux paramètres plats, les enfants par `child` répété (`age[,jours[,tarif]]`), chaque erreur nommée (`secondWorkplace`, `child[<index>]`). La réponse donne `adults`, `children`, chaque poste avec son sens (`paid` ou `received`), `cashFlows` (une par adulte qui travaille de l'autre côté), `assumptions` et l'édition.
- Chaque cas exact au cent par les tests et par HTTP, à chacune des tâches 2.4, 2.5, 2.8, 2.14 et 2.15 ; aucune valeur attendue n'a changé (`git diff` vide sur `data/` à chaque tâche de calcul, et sur les cas des tâches de cas, sauf les ajouts que permet la règle des cas qui gagnent des lignes).
- `bash scripts/check.sh` à la fin de la phase : 1 951 tests unitaires, 91 d'architecture, 122 d'intégration (993, 91 et 41 à la fin de la phase 1) ; `pnpm --dir tools/capture test` : 95 tests (55), outil passé de la version 0.3.0 à 0.8.0 (`compare`, `--open-details`, `--adult`, le parcours `cra-cfbc`, les enfants dans les trois parcours).

### Ce qui reste « À confirmer », et pourquoi

1. **Toutes les valeurs et tous les cas** : les 274 citations et les 36 cas sont `captured` par un agent. Aucune n'a encore été contre-vérifiée.
2. **Les 23 interprétations 3** (14 de la phase 1, 9 de la phase 2) demandent la revue du mainteneur, et les 12 interprétations 2 sa contre-vérification.
3. **Les formulaires de 2026 ne sont pas publiés.** La phase en suit beaucoup plus que la phase 1 : au fédéral la 5005-R, les annexes 2, 5, 6 et 10, le RC381, le T2204, le T778, l'ON428, l'ON428-A, l'ON479-A et l'ON(S2) ; au Québec la TP-1, son guide et ses annexes A, B, C, D, P, R et U. Les règles lues sur ceux de 2025 restent d'interprétation 3 pour 2026 dans la recherche du navetteur.
4. **Ce que la comparaison ne calcule pas encore**, chaque fois dit dans les hypothèses de la réponse :
   - l'Allocation famille (`benefits.family-allowance`), jusqu'aux paramètres de 2027 de Finances Québec ;
   - l'ACT à Gatineau (`benefits.gatineau-no-workers-benefit`), jusqu'à l'annexe 6 du Québec de 2026 ;
   - le supplément de l'ACEBE de 2027 (`benefits.groceries-2027-supplement`), jusqu'à son adoption ;
   - le CIOCEIF par HTTP (`benefits.ontario-energy-property-rent`), jusqu'au poste loyer de la phase 3 ;
   - et sans hypothèse dans la réponse, faute de décision : le « Versement spécial pour l'épicerie et l'énergie » du Québec que compte Finances Québec (2.12, 2.13).
5. **Ce que les profils de la v1 n'exercent pas**, laissé hors du calcul et écrit dans les « Résultat » : la condition « plus de 1 $ » de la ligne 15 du T2204, la limite de la déduction pour frais de garde des enfants de 7 à 16 ans, le supplément pour famille monoparentale du Québec (un enfant majeur aux études), la première année du navetteur (une note, pas un calcul), plusieurs employeurs.
6. **Les hypothèses des profils**, écrites dans chaque cas, en plus de celles de la phase 1 : dix paies égales, une situation établie depuis plusieurs années, aucune retenue volontaire, l'adulte au revenu le plus élevé qui demande le montant pour conjoint et reçoit le transfert du Québec, la déduction pour frais de garde chez l'adulte au revenu net le plus bas, 261 jours de garde sans fermeture, les tarifs de la Garderie Ami Câlin pour la garde non subventionnée de Gatineau, un loyer de 18 000 $ et un logement admissible.
7. **Revenu Québec refuse l'outil de capture** (HTTP 403), et les pages de Retraite Québec qui replient leur contenu dans des accordéons ne s'ouvrent pas avec `--open-details` (2.11).

## 2. Ce qui attend le mainteneur

### Contre-vérifier (P3)

La procédure est [`../sources/contre-verification.md`](../sources/contre-verification.md), pour les citations et, depuis 2.0, pour les cas (relire la feuille, refaire chaque relevé par son parcours sous un nouvel identifiant, comparer par `pnpm --dir tools/capture compare`).

- **Les neuf interprétations 3 de la phase**, en deux groupes, à poser `reviewed` ou `disputed` :
  - trois règles de 2025 appliquées à 2026 : le seuil de 2 000 $ de l'AE (`federal/settlement.json`), celui du RQAP hors Québec et la date du solde au 30 avril (`quebec/settlement.json`) ; à relire dans le guide 5000-G, l'annexe R et le guide de la TP-1 de 2026 quand ils paraîtront ;
  - les cinq valeurs du supplément de l'ACEBE de 2027 : à revoir une fois la mesure adoptée, sur la loi.
- **Les quatorze interprétations 3 de la phase 1**, dans les trois groupes de son bilan.
- **Les 251 autres citations**, à poser `counter-checked` ou `disputed`. Le T4127 en porte 60 et les paramètres de 2026 de Finances Québec 45.
- **Les 36 cas et leurs 88 relevés** : la spec ne publie un poste que si ses cas ont été contre-vérifiés. Aucun ne l'est : la règle des cas qui gagnent des lignes n'a donc encore remis aucun cas contre-vérifié à `captured`. Par parcours : 34 relevés du CDRP, 18 de Finances Québec, 18 de TaxTips.ca, 18 du calculateur de prestations de l'ARC. Les explications des écarts sont à juger avec les relevés, l'écart de l'impôt fédéral des couples en garde chez Finances Québec d'abord.
- **La recherche du navetteur** ([`navetteur.md`](navetteur.md), « Ce qui reste à confirmer ») et sa réponse proposée à la question ouverte 3 de la spec, qui reste ouverte : la spec ne change que par une décision du mainteneur.

### Recapturer quand les documents paraîtront

- **Paramètres de 2027 de Finances Québec** (fin novembre ou décembre 2026) : les montants de janvier à juin 2027 de l'Allocation famille, puis ses lignes dans les quatre familles de Gatineau et son calcul.
- **Formulaires de 2026** (début 2027) : ceux du point 3 plus haut, puis pointer vers eux `forms` des cas et les citations qu'ils couvrent, et faire passer à leur texte les interprétations 3.
- **Annexe 6 du Québec de 2026** (janvier 2027) : l'ACT propre au Québec, puis ses lignes dans les cas de Gatineau.
- **La loi du supplément de l'ACEBE de 2027**, s'il est adopté.

La feuille de route détaille ces quatre travaux dans la phase 3 (« Les tâches qui attendent une publication »). Une recapture fait repartir sa citation de `captured`.

### Prérequis encore ouverts

P1 (hook pre-commit, facultatif), P2 (pousser `main`), P3 (ci-dessus) ; P4 à P8 viennent avec les phases 4 et 5. P9 (un template de query qui calcule sans agrégat stocké) est rempli par HardSlice `0.3.0-preview.2` (PB-116) pour un seul DTO ; la liste calculée reste à faire (entrée 30 ci-dessous).

### Décisions à prendre avant la phase 3

Elles sont reprises dans « Avant de créer les tâches » de la phase 3 de la feuille de route.

1. **Le « Versement spécial pour l'épicerie et l'énergie » du Québec** (2.12, 2.13) : le relever (s'il tombe dans la période de juillet 2026 à juin 2027) ou l'écarter, et le dire.
2. **Les cas du coût de la vie** : de nouveaux cas pour le logement et le transport, et les taxes de vente ajoutées aux 36 cas existants (proposition de la phase 3).
3. **La forme de `HouseholdBudget`** : grouper ses 33 paramètres avant que le logement et le transport en ajoutent (proposition de la tâche 3.5).
4. **La liste des quartiers** que le site proposera : une slice de la phase 3, ou le site de la phase 4.
5. **La question ouverte 3 de la spec** : la trancher sur la réponse de la recherche du navetteur.
6. **Une mise à niveau de HardSlice** si une version répond à ce bilan avant la phase 3.

## 3. Bilan HardSlice

### En chiffres

- 17 tâches (2.H, puis 2.0 à 2.15) et la préparation de la phase, 26 entrées au journal des frictions, numérotées ici 26 à 51 à la suite des 25 de la phase 1 : 1 à la préparation de la phase, 6 en 2.H, 3 en 2.4, 3 en 2.5, 4 en 2.8, 5 en 2.14 et 4 en 2.15. Les tâches de recherche, de données, d'outillage et de cas (2.0 à 2.3, 2.6, 2.7, 2.9 à 2.13) n'en ont ajouté aucune : HardSlice ne les touchait pas. Les 26 sont encore ouvertes : aucune version de HardSlice n'a paru depuis `0.3.0-preview.2`.
- Une mise à niveau, lancée par un agent sous la règle du mainteneur, dans un commit à elle. Aucune règle affaiblie, aucun fichier protégé édité à la main, aucune suppression de diagnostic, aucun `hardslice-justification`.
- Aucun faux positif d'un analyseur. Les seules erreurs de build que le journal rapporte viennent d'un défaut de template (le `using` manquant, CS0246), aucune d'une règle. HS012 a encore façonné le code sans bloquer : `ReferenceReader` est passé au contrat de `Sources`, et `Benefits` ne lit aucun autre module au démarrage.
- Les templates servent enfin le chemin « calcul » : les 66 value objects sont nés de `--fields` avec leurs champs, et leurs tests générés compilent, si bien que les tests des cas écrits d'abord ont tourné à côté d'eux (D5). Aucun n'a été réécrit en entier, sauf ceux qui tiennent une liste. Le coût s'est déplacé : le `using` ajouté à la main à chaque value object de `Childcare` et de `Benefits` et à ses tests, les listes et leur égalité écrites à la main, les tests générés réécrits sur des échantillons partagés pour vérifier une règle, et la croissance de `HouseholdBudget` reprise à chaque tâche de calcul.

### Les classes

Celles de la phase 1 :

- **Bloquante** : HardSlice n'offre aucun moyen de faire la chose dans ses règles ; la phase n'avance que par une exception écrite (D6).
- **À corriger avant la prochaine version** : la chose se fait, mais au prix d'un travail perdu à chaque tâche, d'un conflit avec une règle du projet, ou d'un coût qui revient à chaque mise à niveau.
- **À mettre dans ses issues** : un manque de documentation, une suggestion ou une limite connue, sans coût répété.

### Chaque entrée du journal de la phase 2

Les entrées sont dans l'ordre du journal ; leur titre est celui du journal, en anglais, abrégé.

| # | Entrée | Tâche | Verdict du journal | Classe | Ce qu'il faudrait |
|---|---|---|---|---|---|
| 26 | dotnet hardslice upgrade, reserved to a maintainer, while the work after it is an agent's | préparation | suggestion | **À corriger** | Une mise à niveau qu'un agent peut lancer sous conditions, écrite dans l'`AGENTS.md` généré, ou un mode `--agent` qui refuse de résoudre un conflit dans un fichier protégé. Tant que le template garde la phrase, chaque mise à niveau d'un projet qui l'a changée rencontre l'entrée 27. |
| 27 | dotnet hardslice upgrade, a conflict in `AGENTS.md` on the paragraph of the protected files | 2.H | suggestion | **À corriger** | Une phrase par ligne dans l'`AGENTS.md` généré, pour qu'une fusion à trois voies ne laisse qu'un conflit d'une phrase. |
| 28 | dotnet hardslice upgrade, the item templates of `HardSlice.Templates` stay at the previous version | 2.H | documentation, suggestion | **À corriger** | La ligne d'installation imprimée (ou lancée) à la fin de la mise à niveau, et un avertissement du check quand les templates installés ne sont pas à la version de l'outil : un vieux template génère l'ancienne forme sans aucun refus. |
| 29 | hardslice-query --result computed, the central query regenerated: the HTTP response unchanged | 2.H | règle qui marche, suggestion | Issues | Un `--dry-run` qui compare une slice existante à la forme du template, sans déplacer de fichiers. |
| 30 | hardslice-query, no computed form for a list without stored aggregate (`GetSources`) | 2.H | template manquant | **Bloquante** | `--result computed` pour une liste (`IReadOnlyList<Dto>`, `--dto` pour l'élément). `GetSources` reste écrite à la main par l'exception de D6 ; `GetHouseholdArchetypes` (phase 4), et peut-être la liste des quartiers (phase 3), la referont. |
| 31 | AddSingletonBuiltAtStart between three modules: the order is free, and a test that replaces a store rebuilds every service built from it | 2.H | règle qui marche, documentation | Issues | Le dire dans `add-module`, et un moyen public d'`AppFactory` de lire pourquoi une instance n'a pas démarré (`StartFailure`, écrit de nouveau ici). |
| 32 | add-aggregate, a domain service that holds the parameters of a year fits neither form of the guidance (`HouseholdBudget`) | 2.H | documentation | **À corriger** | Un troisième cas dans « A computation that composes several value objects » : un service sans état construit une fois des valeurs qu'il compose. Première des quatre entrées sur `HouseholdBudget` (32, 42, 47, 50). |
| 33 | add-aggregate, the federal tax of four situations computed once on a value object of the amounts it takes from the contributions | 2.4 | règle qui marche, suggestion | **À corriger** | Des valeurs valides générées qui suivent le type donné à `--fields` (une année, la première valeur d'une énumération, un record construit de ses propres valeurs valides) : les tests générés de huit value objects ont été réécrits. Et un mot d'`add-aggregate` sur un value object partagé qui porte les étapes d'une trace. |
| 34 | add-slice, an optional filter of an enumeration in a computed query stays a string checked against its codes | 2.4 | suggestion | **À corriger** | Un type d'énumération dans `--parameters`, lié depuis son code, validé avec le 400 d'un problème de validation ; une forme pour la classe des codes d'un module (`ReferenceNames`, `ComparisonNames`). La phase 3 ajoute des codes (quartier, chauffage). |
| 35 | hardslice-value-object, a value object of phase 1 gains an optional field, and a result gains a list | 2.4 | suggestion | Issues | Une section d'`add-aggregate` sur un champ ajouté à un value object existant. Sa liste rejoint les entrées 36, 41, 43 et 49. |
| 36 | hardslice-value-object refuses a list field, and four of the value objects of the cash flow hold one | 2.5 | template manquant | **À corriger** | Un type de liste dans `--fields` (`Constants:Money[]`), avec la copie, l'égalité de séquence et ses tests. Troisième demande (après 32 et 35), cinq listes et leur égalité écrites à la main. |
| 37 | add-aggregate, the withholdings are a domain service of three pure functions that no template writes (`PayWithholding`) | 2.5 | règle qui marche, documentation | Issues | Dire que les records privés d'un service statique restent privés ; le template `hardslice-domain-service`, écarté par HardSlice pour `0.3.0-preview.2` (arbitrage 29), reste une suggestion : la consigne a suffi. |
| 38 | a part of a response that is not a line item, in a query generated with --result computed (`cashFlow`) | 2.5 | règle qui marche | Issues | Rien à corriger ; la liste qu'elle tient rejoint l'entrée 36. |
| 39 | hardslice-value-object, a field of a domain type of another module generates no `using` | 2.8 | défaut de template | **À corriger** | Le `using` de l'espace de noms de chaque type que `--fields` accepte, dans le value object et ses tests. |
| 40 | hardslice-query --result computed, two optional parameters of a second adult, linked to each other | 2.8 | suggestion | **À corriger** | Une forme dans `add-slice` pour un filtre qui en demande un autre, ou une option de `--parameters`, avec le test de son 400. La phase 3 ajoute des paramètres liés à un adulte (jours de télétravail) ou à une auto. |
| 41 | hardslice-value-object refuses a list field: `Household` of one or two adults, the fourth time | 2.8 | template manquant | **À corriger** | Le même type de liste que l'entrée 36. |
| 42 | add-aggregate, the domain service `HouseholdBudget` grows to nineteen parameters | 2.8 | documentation | **À corriger** | La forme de l'entrée 32, par exemple un value object de paramètres par côté. |
| 43 | hardslice-value-object, a list field generated as a single value: `CreditRateSchedule` | 2.14 | template manquant | **À corriger** | Le même type de liste ; cinquième demande, un value object réécrit en entier. |
| 44 | hardslice-value-object, the `using` of another module missing again, in `Childcare` | 2.14 | défaut de template | **À corriger** | Le même que l'entrée 39 : chaque fichier d'un module dont le domaine repose sur `Money` et `Rate`. |
| 45 | add-module, a reader of reference files shared by the contracts of two modules moved to the contract of `Sources` | 2.14 | règle qui marche, documentation | Issues | Dire dans `add-module` que le lecteur des données de référence appartient au module qui possède le store, ou le fournir. |
| 46 | hardslice-query --result computed, a repeated parameter of the query string and the index of the element at fault | 2.14 | suggestion | **À corriger** | Un type de liste dans `--parameters` (`Child:string[]`), avec son `RuleForEach` et le test du 400 sous `child[<index>]`. La phase 3 en ajoute une (les autos). |
| 47 | add-aggregate, the domain service `HouseholdBudget` grows to twenty-seven parameters | 2.14 | documentation | **À corriger** | La forme de l'entrée 32. |
| 48 | hardslice-value-object, twenty-three value objects of `Benefits` generated without the `using` of `Taxation`, then rewritten | 2.15 | défaut de template, suggestion | **À corriger** | Le même `using` que l'entrée 39 ; et une option qui ajoute un champ à un value object existant (deux supprimés puis générés de nouveau). |
| 49 | hardslice-value-object refuses a list field: the four reductions of the Canada child benefit as four named fields, the sixth time | 2.15 | template manquant | **À corriger** | Le même type de liste ; sixième demande, une liste de longueur fixe aplatie en quatre champs. |
| 50 | add-aggregate, the domain service `HouseholdBudget` grows to thirty-three parameters | 2.15 | documentation | **À corriger** | La forme de l'entrée 32 ; `BenefitsParameters` en montre une, un value object de paramètres par module. |
| 51 | add-module, a module that the roadmap saw depending on two others depends on none at start | 2.15 | règle qui marche, documentation | Issues | Un mot d'`add-module` sur un module dont le calcul demande les résultats d'autres : il les reçoit en paramètres, et le service qui compose les enchaîne. |

Bilan : 1 bloquante (30), 18 à corriger avant la prochaine version (26, 27, 28, 32, 33, 34, 36, 39, 40, 41, 42, 43, 44, 46, 47, 48, 49, 50), 7 à mettre dans ses issues (29, 31, 35, 37, 38, 45, 51). Les 18 se ramènent à six demandes, plus bas.

### Les entrées de la phase 1 : ce que HardSlice a corrigé entre-temps

HardSlice `0.3.0-preview.2` (24 novembre 2026, tickets PB-114 à PB-118) a répondu au bilan de la phase 1, et la tâche 2.H a mis le dépôt à niveau et retiré les contournements. Aucune version n'a paru depuis. L'état de chaque entrée à la fin de la phase 2 :

| # | Entrée de la phase 1 (abrégée) | Classe en phase 1 | Corrigée par | État à la fin de la phase 2 |
|---|---|---|---|---|
| 1 | PostgreSQL exigé sans lecture en base | Issues | aucun ticket | Ouverte (à arbitrer chez HardSlice, arbitrage 29). |
| 2 | Aucune forme de query qui calcule sans agrégat | **Bloquante** | PB-116 (`--result computed`) | Corrigée, contournement retiré pour `CompareHouseholds` ; la liste reste ouverte (entrée 30). |
| 3 | Aucune place pour des données lues par plusieurs modules | Issues | PB-117 (`HS017.md`) | Corrigée, rien à retirer. |
| 4 | Aucun noyau partagé des value objects | Issues | PB-117 (consigne) | Corrigée par la consigne ; le dossier de noyau partagé n'a pas été fait, et il revient en défaut de template (entrées 39, 44, 48). |
| 5 | Aucun mécanisme pour le courriel de la liste d'attente | Issues | aucun ticket | Ouverte (limite connue, hors de la v1). |
| 6 | Le `.gitignore` généré oublie `.claude/settings.local.json` | Issues | PB-118 | Corrigée, contournement retiré en 2.H. |
| 7 | La génération dans un dépôt existant n'est pas documentée | Issues | PB-118 | Corrigée pour la documentation ; `.claude/` reste protégé en entier. |
| 8 | Un outil hors .NET ni vérifié ni épargné | Issues | aucun ticket | Ouverte (à arbitrer, arbitrage 29) : `pnpm --dir tools/capture test` ne tourne toujours que si l'agent s'en souvient. |
| 9 | Un seul `decimal Value` pour des value objects à plusieurs champs | **À corriger** | PB-114 (`--fields`) | Corrigée, 66 value objects nés avec leurs champs ; la liste manque (entrées 36, 41, 43, 49). |
| 10 | Aucun template ni consigne pour les énumérations | **À corriger** | PB-117 (consigne) | Corrigée par la consigne, sans template ; quatre énumérations écrites dessus sans friction. |
| 11 | Un module fait de value objects seuls | Issues | PB-117 | Corrigée ; `Childcare` et `Benefits` sont nés ainsi sans friction. |
| 12 | Un store chargé au démarrage dans le contrat d'un module | Issues | PB-115 et PB-117 | Corrigée, contournement retiré en 2.H. |
| 13 | Le hook d'édition ne surveille pas les ressources embarquées | Issues | aucun ticket | Ouverte (à arbitrer, arbitrage 29). |
| 14 | Aucun template de service de contrat | **Bloquante** | PB-117 (consigne) | Corrigée par la consigne, sans template (HardSlice a écarté les templates, arbitrage 29) : trois services de contrat écrits dessus sans friction de forme ; seul le lecteur partagé a demandé un mot (entrée 45). |
| 15 | Une query sans agrégat écrite à la main, ses filtres facultatifs | **Bloquante** | PB-116 | En partie : `GetSources` reste à la main (entrée 30), le filtre d'une énumération reste une chaîne (entrée 34). |
| 16 | Le DTO d'une liste nommé au pluriel | **À corriger** | PB-116 (`--dto`) | Corrigée, rien à renommer. |
| 17 | Un test de données qui ne suit aucune slice | Issues | PB-117 (`HS018.md`) | Corrigée, rien à retirer. |
| 18 | Dix value objects d'un calcul réécrits en entier | **À corriger** | PB-114 et PB-117 | Corrigée par `--fields` ; `--kind result` n'a pas été fait. |
| 19 | Un module qui traduit au démarrage le store d'un autre | **À corriger** | PB-115 (`AddSingletonBuiltAtStart`) | Corrigée, contournement retiré en 2.H ; cinq modules dans un ordre libre à la fin de la phase. |
| 20 | Un service du domaine sans forme à lui | **Bloquante** | PB-117 (consigne) | En partie : la consigne a donné `PayWithholding` (2.5) ; `HouseholdBudget` n'entre dans aucune de ses formes (entrées 32, 42, 47, 50). |
| 21 | Des tests générés qui ne compilent pas bloquent les tests d'abord | **À corriger** | PB-114 | Corrigée : les tests des cas écrits d'abord ont tourné à côté des tests générés à chaque tâche de calcul. |
| 22 | Un second régime calculé comme le premier, copié en entier | **À corriger** | PB-117 (consigne) | Corrigée par la consigne, encore ouverte dans le code : le RRQ et le RQAP répètent le RPC et l'AE (aucune tâche ne les a touchés). |
| 23 | L'impôt fédéral d'un résident du Québec copie celui de l'Ontario | **À corriger** | PB-117 (consigne) | En partie : la copie est retirée en 2.4 (`FederalContributionAmounts`), les surcharges de `CppTaxTreatment` restent. |
| 24 | La query centrale écrite à la main sur `--result summary` | **Bloquante** | PB-116 | Corrigée, contournement retiré : `CompareHouseholds` régénérée en 2.H, puis étendue sans friction de forme. |
| 25 | HS012 et HS016 : la query compose trois modules | Issues | PB-115 | Corrigée pour l'ordre des modules ; règle qui marche, encore vérifiée avec cinq modules. |

En somme : des cinq bloquantes, trois sont corrigées par `--result computed` (2 et 24 entières, 15 en partie) et deux par la consigne, sans template (14 entière, 20 en partie) ; des huit à corriger, six sont corrigées (9, 10, 16, 18, 19, 21) et deux le sont dans la consigne mais pas encore dans tout le code (22, 23) ; des douze à mettre dans les issues, huit sont corrigées (3, 4, 6, 7, 11, 12, 17, 25) et quatre restent ouvertes (1, 5, 8, 13). Mais trois corrections de la phase 1 ont fait naître les frictions les plus fréquentes de la phase 2 : `--fields` sans liste ni `using`, la consigne du service du domaine sans la forme de `HouseholdBudget`, et `--result computed` sans liste.

### Ce que HardSlice devrait faire d'abord

Les entrées à corriger se ramènent à six demandes, dans l'ordre où elles soulageraient la phase 3, qui ajoute deux modules (`Housing`, `Transportation`), des tarifs par tranches et par période, une liste d'autos et des paramètres par adulte :

1. **Un type de liste dans `--fields`** (entrées 36, 41, 43, 49, et 32, 35), demandé six fois : la copie, l'égalité de séquence et leurs tests. La phase 3 en tient partout (les quartiers, les tranches d'un tarif d'électricité, les autos d'un foyer).
2. **Le `using` des types d'un autre module et des valeurs valides qui suivent le type** dans les fichiers de `--fields` (39, 44, 48, 33), et l'ajout d'un champ à un value object existant (48, 35) : le défaut qui touche chaque fichier d'un module bâti sur `Money` et `Rate`.
3. **Une forme pour un service sans état construit une fois** des valeurs qu'il compose (32, 42, 47, 50) : `HouseholdBudget` a 33 paramètres, et le logement et le transport en ajouteront. La phase 3 propose de les grouper d'abord (tâche 3.5), sur la consigne actuelle, sans attendre.
4. **Des types de paramètres de la query calculée** (34, 40, 46) : une énumération par ses codes, une liste répétée et son erreur par indice, un paramètre qui en demande un autre. La phase 3 en ajoute de chaque sorte.
5. **`--result computed` pour une liste** (30), la seule bloquante : `GetSources`, `GetHouseholdArchetypes` et peut-être la liste des quartiers.
6. **La mise à niveau** (26, 27, 28) : un mode pour un agent, une phrase par ligne dans l'`AGENTS.md` généré, et les templates installés à la version de l'outil.

Puis la documentation (31, 37, 45, 51 : le test qui remplace un store, les records privés d'un service statique, le lecteur des données de référence, le module qui calcule sur les résultats d'autres), le `--dry-run` d'une slice (29), et ce que la phase 1 laisse ouvert : la plateforme (1, 5) et l'outillage (8, 13).

### Ce qui a bien marché

- La première mise à niveau d'un projet réel sur les paquets publiés, lancée par un agent : deux conflits résolus dans les fichiers de l'application, aucun fichier protégé touché à la main, le check vert juste après (2.H).
- `--result computed` sur la query centrale : régénérée à l'identique par HTTP, puis étendue sur quatre tâches (le lieu de travail, le second adulte, les enfants, le sens des postes) sans jamais quitter sa forme.
- `AddSingletonBuiltAtStart` : cinq modules dans un ordre libre, une donnée invalide qui arrête le démarrage avec son fichier et son chemin JSON, sous `AppFactory` aussi, et l'API qui calcule sans base joignable.
- `--fields` et les tests générés qui compilent : la règle des tests d'abord (D5) a tenu à chaque tâche de calcul, et chaque cas a été exact au cent sans qu'une valeur attendue change.
- La consigne d'`add-aggregate` sur le partage d'un calcul : `FederalContributionAmounts` a retiré la copie de l'impôt fédéral de la phase 1 et servi quatre situations, puis les couples et les familles sans nouvelle copie.
- HS012 et HS016 ont tenu cinq modules et un service qui les compose tous, en poussant chaque partage vers un contrat public, sans un seul faux positif.
