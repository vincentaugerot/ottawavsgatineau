# Recherche : le navetteur et le cas inverse

Écrit le 24 novembre 2026 par la tâche 2.1 de [`../product/roadmap.md`](../product/roadmap.md). Il établit, mécanisme par mécanisme, ce que paie et ce que récupère une personne qui vit d'un côté de la rivière et travaille pour un employeur de l'autre, avant toute donnée et tout code (D5). Les tâches 2.2 (données) et 2.3 (cas de référence et oracles) partent de ses trois dernières sections.

Les deux profils, tous deux une personne seule de moins de 65 ans, résidente de sa province toute l'année (donc au 31 décembre), qui touche un seul revenu d'emploi et aucun autre revenu :

- **le navetteur** : résident de Gatineau, son employeur a son établissement à Ottawa ;
- **le cas inverse** : résident d'Ottawa, son employeur a son établissement à Gatineau (dans la v1, complément de D5).

Méthode : chaque règle cite sa source du registre (`data/sources.json`), le texte exact copié du `text.txt` de sa capture (`data/captures/<id>/`) et le niveau d'interprétation de D3 (1 : lue telle quelle, 2 : dérivée par un calcul simple et écrit, 3 : règle interprétée d'un texte). Les formulaires de 2025 sont les plus récents publiés : une règle lue dans un formulaire de 2025 et appliquée à 2026 reste une interprétation 3 tant que le formulaire de 2026 n'est pas capturé. Tout est capturé par un agent et donc « À confirmer » jusqu'à la contre-vérification du mainteneur. Rien n'est écrit de mémoire. Les pages citées sont celles du PDF capturé. Les documents de Revenu Québec, qui refuse l'outil de capture (complément de D4), sont demandés au mainteneur à la [dernière section](#demande-au-mainteneur--les-documents-de-revenu-québec-de-la-phase-2), sans être lus ici.

## Résumé

| Mécanisme | Navetteur (vit à Gatineau, employeur à Ottawa) | Cas inverse (vit à Ottawa, employeur à Gatineau) | Niveau |
|---|---|---|---|
| Province de l'impôt | Québec : T1 d'un résident du Québec (abattement de 16,5 %) et TP-1 ; aucun impôt de l'Ontario | Ontario : T1 et ON428 ; aucun impôt du Québec, aucune TP-1 | 1 et 3 |
| Régime de retraite retenu | RPC | RRQ | 1 et 3 |
| Assurance-emploi retenue | taux hors Québec (1,63 % en 2026) | taux du Québec (1,30 % en 2026) | 1 |
| RQAP retenu | non | oui | 1 |
| Impôt retenu | fédéral sans abattement et impôt de l'Ontario | fédéral avec abattement et impôt du Québec | 1 |
| Ce que la T1 rattrape | crédit et déduction du RPC (RC381) ; RQAP dû sur un emploi hors Québec et trop-payé d'AE (annexe 10) ; transfert d'au plus 45 % de l'impôt retenu vers le Québec (ligne 43800) | impôt du Québec retenu compté comme impôt payé (ligne 43700) ; crédit et déduction du RRQ (RC381) ; AE et RQAP comptés ensemble, trop-payé au-delà de l'AE d'un résident hors Québec (T2204) | 2 et 3 |
| Ce que la TP-1 rattrape | RQAP (annexe R, ligne 439), déduction des suppléments du RPC (LE-35), transfert reçu (ligne 454) | rien : aucune TP-1 à produire | 3 |
| Coût annuel | celui d'un résident de Gatineau, sauf le RPC au lieu du RRQ (moins cher) | celui d'un résident d'Ottawa, sauf le RRQ au lieu du RPC (plus cher) | 2 et 3 |
| Trésorerie | retenue trop forte au fédéral, trop faible au Québec : solde dû au Québec, acomptes provisionnels du Québec dans une situation établie, à partir d'un revenu situé entre 55 000 $ et 85 000 $ | retenue plus forte que l'impôt dû : remboursement à la production | 2 et 3 |

Le principe qui ressort de toutes les sources : **les retenues suivent la province de l'établissement de l'employeur, l'impôt suit la résidence au 31 décembre**, et les déclarations rattrapent l'écart, à une exception près, le régime de retraite, qui suit la province d'emploi sans rattrapage.

## 1. L'impôt : la résidence au 31 décembre fixe la province

**Règle.** L'impôt provincial d'un salarié est celui de sa province de résidence au 31 décembre. Le navetteur produit la T1 d'un résident du Québec (formulaire 5005-R), avec l'abattement du Québec remboursable de 16,5 % de l'impôt fédéral de base, et la TP-1 de Revenu Québec. Aucun impôt de l'Ontario ne reste dû sur son salaire : l'impôt de l'Ontario retenu par l'employeur n'est qu'un acompte, rendu par la T1 et transféré en partie au Québec (section 4).

> « Si vous étiez un résident du Québec le 31 décembre 2025, calculez votre impôt à payer au Québec en produisant une Déclaration de revenus de Revenu Québec. »
> (`cra-guide-5000-g-2025`, capture `2026-11-24-cra-guide-5000-g-2025-page-35`, ligne 26000, page 35)

> « Calculez votre abattement si vous étiez un résident du Québec le 31 décembre 2025 et que vous n’avez pas exploité une entreprise ayant un établissement stable hors du Québec. »
> (`cra-guide-5000-g-2025`, capture `2026-11-24-cra-guide-5000-g-2025-page-58`, ligne 44000, page 58)

> « Abattement du Québec remboursable : Montant de la ligne 42900 × 16,5 % »
> (`cra-t1-quebec-2025`, capture `2026-11-24-cra-t1-quebec-2025`, étape 6, ligne 44000)

La seule répartition d'un revenu entre provinces que prévoit le guide fédéral est celle d'un revenu d'entreprise attribuable à un établissement stable hors de la province de résidence (formulaire T2203), jamais un revenu d'emploi :

> « Si vous résidiez dans une province ou un territoire à la fin de 2025, mais que la totalité ou une partie de votre revenu d’entreprise pour l’année a été gagnée et peut être allouée à un établissement stable situé à l’extérieur de cette province ou de ce territoire, utilisez le formulaire T2203 »
> (`cra-guide-5000-g-2025`, capture `2026-11-24-cra-guide-5000-g-2025-page-35`, ligne 26000, page 35)

Revenu Québec écrit la même règle pour le transfert de l'impôt retenu, réservé à qui réside au Québec le dernier jour de l'année :

> « l’article 1022 de la Loi sur les impôts (RLRQ, chapitre I-3) prévoit qu’un particulier qui réside au Québec le dernier jour d’une année d’imposition peut déduire de son impôt payable pour cette année une partie des retenues d’impôt versées au gouvernement du Canada. »
> (`revenu-quebec-interpretation-16-033642-001`, capture `2026-11-24-revenu-quebec-interpretation-16-033642-001`, page 1)

**Niveau.** 1 pour la déclaration du Québec et l'abattement d'un résident du Québec au 31 décembre ; 3 pour « aucun impôt de l'Ontario ne reste dû » : aucune source ne l'écrit en une phrase, il se lit de la règle de résidence et de l'absence de toute répartition d'un revenu d'emploi entre provinces.

**À confirmer.** Le guide et la T1 de 2026, quand l'ARC les publiera.

## 2. Les cotisations que retient l'employeur

### RPC ou RRQ

**Règle.** Le régime suit la province d'emploi, jamais la résidence. Un employeur dont l'employé a le Québec pour province d'emploi retient le RRQ, quelle que soit la résidence ; sinon il retient le RPC. Le navetteur, dont la province d'emploi est l'Ontario, cotise au RPC ; le cas inverse cotise au RRQ.

> « Si vous avez des employés dont la province d'emploi est le Québec, peu importe la province ou le territoire de résidence d'un employé, vous devez retenir les cotisations au Régime de rentes du Québec (RRQ) au lieu des cotisations au RPC. »
> (`cra-retenue-rpc`, capture `2026-11-24-cra-retenue-rpc`)

> « Les employeurs qui ont des employés au Québec doivent déduire les cotisations au RRQ au lieu du Régime de pensions du Canada (RPC), si le revenu ouvre droit à pension selon le RRQ. »
> (`cra-t4001-2025`, capture `2026-11-24-cra-t4001-2025-page-6`, chapitre 1, « Emploi au Québec », page 6)

**Niveau.** 1 pour le cas inverse (RRQ, écrit tel quel) ; 3 pour le navetteur (RPC, lu a contrario : la règle ne vise que la province d'emploi Québec, et le RPC est le régime de toute autre province d'emploi).

### Assurance-emploi et RQAP

**Règle.** Le taux réduit d'AE et la retenue du RQAP vont ensemble et suivent eux aussi la province d'emploi : l'employé qui travaille au Québec, quelle que soit sa résidence, paie l'AE au taux du Québec et le RQAP ; le navetteur paie l'AE au taux hors Québec et aucun RQAP n'est retenu.

> « La province d'emploi est le Québec : Si vous avez des employés dont la province d'emploi est le Québec, peu importe leur province ou leur territoire de résidence, vous devez déduire les cotisations au RRQ, au lieu du RPC, ainsi que les cotisations au RQAP. »
> (`cra-province-emploi`, capture `2026-11-24-cra-province-emploi`, onglet des situations, « L'employé se présente au travail (physiquement) dans un établissement de l'employeur »)

> « tous les employeurs qui ont des employés travaillant au Québec »
> (`cra-t4001-2025`, capture `2026-11-24-cra-t4001-2025-page-25`, chapitre 4, assurance-emploi, page 25)

> « (sans égard à leur province ou territoire de résidence) doivent retenir des cotisations à l’AE à un taux réduit (1,31 % pour 2025) pour ceux-ci, ainsi que les cotisations au RQAP. »
> (`cra-t4001-2025`, capture `2026-11-24-cra-t4001-2025-page-26`, suite de la phrase précédente, page 26)

Les taux de 2026, dans les formules de paie (déjà dans `data/2026/federal/payroll.json`, `$.ei.employeeRate` et `$.ei.quebecEmployeeRate`) :

> « AE = Le moins élevé des montants suivants : i) 1 123,07 $ – D1; ii) 0,0163 × IE Pour les employés du Québec seulement : AE = Le moins élevé des montants suivants : i) 895,70 $ – D1; ii) 0,0130 × IE* »
> (`cra-t4127-122e-edition`, capture `2026-11-24-cra-t4127-2026-page-33`, chapitre 7, page 33)

Revenu Québec décrit exactement la situation du navetteur, sans retenue du RQAP par l'employeur, et le RQAP qu'il doit alors payer lui-même :

> « 8. Un employé résidant au Québec travaillant pour une compagnie québécoise à l’extérieur du Québec au Canada se faisant prélever l’assurance-emploi au taux régulier : • L’employeur a un établissement au Canada à l’extérieur du Québec où l’employé se présente au travail et l’employé est payé d’un établissement de l’employeur au Québec. • La retenue à la source et la cotisation de l’employeur ne sont pas requises et l’employé doit payer lui-même sa cotisation au RQAP (article 51). »
> (`revenu-quebec-interpretation-07-010276-001`, capture `2026-11-24-revenu-quebec-interpretation-07-010276-001`, situation 8, page 9)

**Niveau.** 1 pour les taux de 2026 et pour le cas inverse ; 1 pour le navetteur (situation 8, même si son employeur y est québécois : c'est l'établissement où il se présente qui décide) ; la lettre date de 2010 et ne lie pas comme la loi : son actualité est à confirmer par le guide de l'employeur TP-1015.G de 2026 (capturé, `2026-11-25-revenu-quebec-tp1015g-2026`, à lire par 2.2).

## 3. Ce que les déclarations rattrapent

### Le RQAP dû sur un revenu d'emploi hors du Québec, et le trop-payé d'AE

**Règle.** Seul un résident du Québec au 31 décembre doit le RQAP, sur un revenu de travail d'au moins 2 000 $ :

> « Sommairement, seule une personne qui réside au Québec à la fin d’une année civile peut être assujettie à la cotisation au RQAP pour cette année si son revenu de travail est d’au moins 2 000 $ pour l’année (articles 50, 54 et 55). »
> (`revenu-quebec-interpretation-07-010276-001`, capture `2026-11-24-revenu-quebec-interpretation-07-010276-001`, page 3)

Le navetteur le paie par ses déclarations. Côté fédéral, l'annexe 10 de la T1 d'un résident du Québec calcule, quand un T4 a une province d'emploi autre que le Québec : en partie B, le RQAP à payer sur le revenu d'emploi (au taux du RQAP, jusqu'au revenu maximal assurable), qui donne un crédit non remboursable à la ligne 31210 ; en partie C, le trop-payé d'AE, soit l'AE retenue moins l'AE au taux du Québec sur la rémunération assurable, inscrit à la ligne 45000.

> « La case 10 de l'un de vos feuillets T4 indique une province ou un territoire d'emploi autre que le Québec et vous avez déclaré un revenu d'emploi (y compris un revenu d'emploi gagné à l'extérieur du Canada) de 2 000 $ ou plus. »
> (`cra-t1-annexe-10-quebec-2025`, capture `2026-11-24-cra-t1-annexe-10-quebec-2025`, conditions, page 1)

> « Crédit d'impôt non remboursable pour les cotisations au RPAP à payer sur le revenu d'emploi : Ligne 15 multipliée par le pourcentage de la ligne 16 Inscrivez ce montant à la ligne 31210 de votre déclaration fédérale. (maximum 484,12 $) »
> (`cra-t1-annexe-10-quebec-2025`, capture `2026-11-24-cra-t1-annexe-10-quebec-2025`, partie B, ligne 17 ; en 2025, ligne 12 : 98 000,00 $, ligne 16 : 0,494 %)

> « Paiement en trop d'assurance-emploi : Ligne 21 moins ligne 22 (si négatif, inscrivez « 0 ») Inscrivez ce montant à la ligne 45000 de votre déclaration fédérale. »
> (`cra-t1-annexe-10-quebec-2025`, capture `2026-11-24-cra-t1-annexe-10-quebec-2025`, partie C, ligne 23 ; ligne 20 : « (maximum 860,67 $) », soit 65 700 $ au taux du Québec de 2025)

La T1 retranche du trop-payé d'AE le RQAP à payer, et l'ARC transfère cette part à Revenu Québec :

> « Cependant, si vous avez rempli l’annexe 10, inscrivez le montant de la ligne 23 de l’annexe 10 à la ligne 45000 de votre déclaration. Le paiement en trop à la ligne 45000 est réduit des primes du RPAP que vous devez payer (ligne 31210 de votre déclaration). La partie du paiement en trop utilisée sera transférée directement à Revenu Québec. »
> (`cra-guide-5000-g-2025`, capture `2026-11-24-cra-guide-5000-g-2025-page-42`, ligne 31200, page 42)

> « Paiement net en trop d'AE Ligne 157 moins ligne 158 (si négatif, inscrivez « 0 ») »
> (`cra-t1-quebec-2025`, capture `2026-11-24-cra-t1-quebec-2025`, étape 6, ligne 45100 ; ligne 158 : « Montant de la ligne 31210 »)

Côté Québec, la TP-1 renvoie à l'annexe R :

> « Si vous avez travaillé au Canada mais hors du Québec, ou si vous avez travaillé hors du Canada, et que vous n’avez pas reçu de relevé 1 pour cet emploi, remplissez l’annexe R pour savoir si vous devez payer une cotisation au RQAP. »
> (`revenu-quebec-tp1-guide-2025`, capture `2026-11-24-revenu-quebec-tp1-guide-2025`, ligne 97, « Vous avez travaillé hors du Québec », page 20 ; la même phrase revient à la ligne 439, page 63)

**Effet, dérivé (niveau 2 sur les formulaires de 2025, 3 pour 2026).** En 2026, à 85 000 $ : AE retenue 1 123,07 $ ; AE au taux du Québec 68 900 $ × 1,30 % = 895,70 $ ; trop-payé d'AE 227,37 $ ; RQAP à payer 85 000 $ × 0,43 % = 365,50 $ ; paiement net en trop d'AE nul, les 227,37 $ vont à Revenu Québec, et il reste 138,13 $ de RQAP à payer au Québec. AE et RQAP coûtent au total 1 261,20 $, exactement ce que paie un salarié de Gatineau (895,70 $ + 365,50 $) : **sur l'année, l'AE et le RQAP du navetteur sont ceux d'un résident du Québec** ; seule la trésorerie change.

**À confirmer.** L'annexe R de la TP-1 (capturée, `2026-11-25-revenu-quebec-tp1-annexe-r-2025`, à lire par 2.2) : comment la ligne 439 compte la part du trop-payé d'AE que l'ARC transfère, pour que les 227,37 $ ne soient pas payés deux fois. Le seuil de 2 000 $ et la forme de l'annexe 10 de 2026. Les taux de 2026 (1,30 % et 0,43 %, 103 000 $) sont déjà cités dans `data/2026/`.

### Le RPC dans la T1 d'un résident du Québec

**Règle.** Un résident du Québec qui a cotisé au RPC remplit le formulaire RC381 au lieu de l'annexe 8. La partie 3 recalcule les cotisations requises au taux du régime de chaque province d'emploi ; la partie 3a porte les cotisations de base requises à la ligne 30800 (crédit), les premières et deuxièmes cotisations supplémentaires à la ligne 22215 (déduction), et un trop-payé, pour un résident du Québec, à la ligne 452 de la TP-1, jamais à la ligne 44800 de la T1.

> « au RPC (ou au RPC et au RRQ), remplissez le formulaire RC381, Calcul interprovincial pour les cotisations et les paiements en trop au RPC et au RRQ. »
> (`cra-guide-5000-g-2025`, capture `2026-11-24-cra-guide-5000-g-2025-page-27`, ligne 30800, « Résidents du Québec le 31 décembre 2025 », page 27)

> « Vous avez gagné un revenu d'emploi dans une province ou un territoire autre que le Québec en 2025 et vous étiez résident du Québec le 31 décembre 2025. »
> (`cra-rc381-2025`, capture `2026-11-24-cra-rc381-2025-page-1`, « Déterminez si ce formulaire s'applique à vous », page 1)

> « Cotisations de base requises sur les gains ouvrant droit à pension du RPC : montant de la ligne 18 × 4,95 % = (maximum 3 356,10 $) »
> (`cra-rc381-2025`, capture `2026-11-24-cra-rc381-2025-page-5`, partie 3, ligne 22, page 5)

> « Cotisations de base pour les revenus d'emploi : Inscrivez le montant de la ligne 52. Inscrivez ce montant (en dollars et en cents) à la ligne 30800 de votre déclaration. »
> (`cra-rc381-2025`, capture `2026-11-24-cra-rc381-2025-page-8`, partie 3a, ligne 70, page 8)

> « Déduction pour les cotisations bonifiées sur un revenu d'emploi : Ligne 71 plus ligne 72 Inscrivez ce montant (en dollars et en cents) à la ligne 22215 de votre déclaration. »
> (`cra-rc381-2025`, capture `2026-11-24-cra-rc381-2025-page-8`, partie 3a, ligne 73, page 8)

> « La ligne 44800 ne s’applique pas à vous. Si, après avoir rempli l’annexe 8, Cotisations au Régime de rentes du Québec (5005‑S8), ou le formulaire RC381, Calcul interprovincial pour les cotisations et les paiements en trop au RPC et au RRQ, selon le cas, il reste un montant excédentaire de cotisations, vous demanderez ce montant dans votre Déclaration de revenus de Revenu Québec. »
> (`cra-guide-5000-g-2025`, capture `2026-11-24-cra-guide-5000-g-2025-page-58`, ligne 44800, « Résidents du Québec le 31 décembre 2025 », page 58)

**Niveau.** 2 : avec un seul employeur toute l'année, le RC381 donne le même crédit et la même déduction que l'annexe 8 d'un résident de l'Ontario (cotisation de base au taux de 4,95 %, suppléments déduits), c'est-à-dire les valeurs déjà citées de `$.cpp.taxTreatment` ; aucun trop-payé. 3 pour 2026 (RC381 de 2026 non publié).

### Le RPC dans la TP-1

**Règle.** La TP-1 reçoit les cotisations au RPC aux lignes 96, 96.1 et 96.2 et calcule la déduction des suppléments par le formulaire LE-35 :

> « Si vous avez inscrit un montant à la ligne 96 et, s’il y a lieu, à la ligne 96.2, remplissez le formulaire Cotisation et déduction relatives au RRQ ou au RPC (LE-35) pour calculer le montant que vous devez inscrire à la ligne 248. »
> (`revenu-quebec-tp1-guide-2025`, capture `2026-11-24-revenu-quebec-tp1-guide-2025`, ligne 96, page 19)

Un trop-payé du RPC seul se demande à la ligne 452 de la TP-1 (seuil de 2025) :

> « Si le total des montants que vous avez inscrits aux lignes 96 et 96.2 dépasse 4 430,10 $, inscrivez l’excédent, soit la cotisation payée en trop, à la ligne 452. »
> (`revenu-quebec-tp1-guide-2025`, capture `2026-11-24-revenu-quebec-tp1-guide-2025`, ligne 452, page 70)

Le revenu d'emploi hors du Québec entre à la ligne 101 comme tout salaire (la déduction pour travailleur s'y applique donc comme à Gatineau) :

> « Vous devez inclure à la ligne 101 les revenus d’emploi que vous avez gagnés hors du Québec. »
> (`revenu-quebec-tp1-guide-2025`, capture `2026-11-24-revenu-quebec-tp1-guide-2025`, ligne 101, page 20)

**Niveau.** 3. Que la ligne 248 déduise les suppléments du RPC comme ceux du RRQ (`$.qpp.quebecTaxTreatment`, déjà cité par les dépenses fiscales) est une lecture : le LE-35 est capturé dans son édition de 2026 (`2026-11-25-revenu-quebec-le35-2025`, dont l'identifiant dit 2025 alors que le formulaire publié est celui d'octobre 2026), à lire par 2.2.

### Les trop-payés

- **AE** : rendu par l'annexe 10, partie C (ci-dessus), net du RQAP à payer ; nul en 2026 à tout revenu des cas proposés, le RQAP à payer dépassant le trop-payé (calcul à la section [Ordre de grandeur](#ordre-de-grandeur)).
- **RPC** : aucun avec un seul employeur ; sinon ligne 452 de la TP-1 (ci-dessus).
- **RQAP** : aucun n'est retenu au navetteur, il n'y a rien à rendre.

## 4. Les retenues d'impôt

### Ce que retient un employeur de l'Ontario

**Règle.** L'employeur retient selon la province d'emploi, l'Ontario : l'impôt fédéral par la formule générale, sans l'abattement du Québec, réservé aux « employés du Québec », et l'impôt de l'Ontario (facteur T2).

> « T1 = Retenues annuelles d’impôt fédéral, sauf pour les employés du Québec, de l’extérieur du Canada et au Canada au-delà des limites d’une province ou d’un territoire. = T3 – (P × LCF)* »
> (`cra-t4127-122e-edition`, capture `2026-11-24-cra-t4127-2026-page-16`, étape 3, page 16)

> « Employés du Québec seulement : T1 = [(T3 – (P × LCF))* – (0,165 × T3)]* »
> (`cra-t4127-122e-edition`, capture `2026-11-24-cra-t4127-2026-page-16`, étape 3, page 16)

> « Étape 6 – Formules pour calculer une estimation des retenues d’impôt fédéral et provincial ou territorial (T) pour la période de paie T = [(T1 + T2) / P] + L »
> (`cra-t4127-122e-edition`, capture `2026-11-24-cra-t4127-2026-page-24`, étape 6, page 24)

Le plus grand employeur de la région, la paye de la fonction publique fédérale, l'écrit pour ses employés :

> « L’impôt sur le revenu est calculé en fonction de la province de travail. »
> (`spac-paye-fonction-publique`, capture `2026-11-24-spac-paye-fonction-publique`, section des retenues d'impôt)

> « Si votre province de résidence est autre que votre province d’emploi ou si vous recevez des revenus imposables d’une source autre que ceux verser par votre employeur, il se peut que vous ayez à payer des impôts au moment de produire votre déclaration d’impôt sur le revenu. »
> (`spac-paye-fonction-publique`, capture `2026-11-24-spac-paye-fonction-publique`, section des retenues d'impôt)

**Niveau.** 1. La retenue de l'Ontario suit les formules du T4127, pas l'impôt annuel : elle n'a pas de terme pour le CIPFR (constat de la phase 1 à 30 000 $), et un navetteur à bas revenu se voit retenir bien plus que l'impôt de l'Ontario d'un résident.

### Le transfert vers le Québec : ligne 43800 de la T1 et ligne 454 de la TP-1

**Règle.** Le résident du Québec au 31 décembre qui a eu de l'impôt retenu hors du Québec peut transférer au Québec jusqu'à 45 % de l'impôt sur le revenu de ses feuillets de payeurs hors du Québec : le montant qu'il choisit, jusqu'à ce maximum, réduit son impôt payé à la T1 (ligne 43800, puis 43850) et devient un crédit de même montant à la ligne 454 de la TP-1. Sans transfert à la ligne 43800, pas de crédit à la ligne 454.

> « Vous pouvez transférer à la province de Québec jusqu’à 45 % de l’impôt sur le revenu figurant dans les feuillets de renseignements qui vous ont été émis par des payeurs hors du Québec. »
> (`cra-guide-5000-g-2025`, capture `2026-11-24-cra-guide-5000-g-2025-page-58`, ligne 43800, page 58)

> « Inscrivez le montant que vous désirez transférer (jusqu'au maximum) à la ligne 43800 de votre déclaration fédérale et à la ligne 454 de votre Déclaration de revenus de Revenu Québec. Aucun transfert n'est nécessaire si le revenu imposable figurant dans votre Déclaration de revenus de Revenu Québec est nul. »
> (`cra-ligne-43800`, capture `2026-11-24-cra-ligne-43800`)

> « Si vous résidiez au Québec le 31 décembre 2025 et que votre employeur (ou un payeur) a retenu de l’impôt à la source pour une autre province ou pour un territoire canadien, vous pouvez obtenir un crédit représentant une partie de l’impôt total retenu. »
> (`revenu-quebec-tp1-guide-2025`, capture `2026-11-24-revenu-quebec-tp1-guide-2025`, ligne 454, page 70)

> « avoir demandé un transfert à la ligne 43800 de votre déclaration de revenus fédérale. Inscrivez le montant de ce transfert. »
> (`revenu-quebec-tp1-guide-2025`, capture `2026-11-24-revenu-quebec-tp1-guide-2025`, ligne 454, page 70)

> « Transfert d'impôt pour les résidents du Québec »
> (`cra-t1-quebec-2025`, capture `2026-11-24-cra-t1-quebec-2025`, étape 6, ligne 43800, retranchée de la ligne 43700)

**Niveau.** 1 pour le taux maximal de 45 % et le lien entre les deux lignes. 3 pour le montant transféré : la loi laisse le choix au contribuable, et aucune source ne dit lequel retenir. **Hypothèse proposée** (à trancher par le mainteneur pour 2.2) : le simulateur transfère le plus petit de trois montants, 45 % de l'impôt retenu, l'excédent de l'impôt retenu sur l'impôt fédéral net après abattement, et l'impôt du Québec à payer. Ainsi aucune des deux déclarations ne devient un solde dû par le transfert, et l'écart restant tombe là où l'impôt manque. Le choix ne change jamais le coût annuel, seulement la répartition entre le remboursement fédéral et le solde du Québec.

**Décision du mainteneur (2026-11-25, tâche 2.3).** L'hypothèse est retenue, et l'impôt du Québec à payer du troisième montant est la ligne 450 de la TP-1, le RQAP de la ligne 439 compris, et non la ligne 432 : le transfert de la ligne 454 se déduit de la ligne 450, et le plafonner à la ligne 432 laisserait un solde du RQAP au Québec en face d'un remboursement fédéral. Sur les cas de 2026, les deux lectures ne diffèrent qu'à 30 000 $ (30,00 $ de transfert de plus).

### Les retenues supplémentaires qu'un salarié peut demander

**Règle.** Le salarié peut demander une retenue d'impôt fédéral supplémentaire par le TD1 (facteur L) ; la paye fédérale le propose au salarié dont la province de résidence diffère de la province d'emploi, et nomme le formulaire TP-1015.3 pour une retenue de l'impôt du Québec.

> « L Retenues d’impôt additionnelles pour la période de paie, demandées par l’employé ou le pensionné, comme indiqué sur le formulaire TD1 »
> (`cra-t4127-122e-edition`, capture `2026-11-24-cra-t4127-2026-page-11`, définition des facteurs, page 11)

> « Si vous pensez être dans cette situation, vous avez l’option de faire augmenter les retenues d’impôt sur le revenu. »
> (`spac-paye-fonction-publique`, capture `2026-11-24-spac-paye-fonction-publique`, section des retenues d'impôt)

> « Si votre organisation est desservie par le Centre des services de paye, si vous résidez au Québec et si vous souhaitez qu’un montant précis soit ajouté à l’impôt sur le revenu prélevé à la source par le Québec, remplissez les formulaires suivants et envoyez-les au Centre : »
> (`spac-paye-fonction-publique`, capture `2026-11-24-spac-paye-fonction-publique`, « Augmenter vos retenues d'impôt »)

**Niveau.** 1 pour le TD1 ; 3 pour le TP-1015.3 d'un navetteur : la phrase de la paye fédérale vise l'impôt « prélevé à la source par le Québec », sans dire si elle vaut pour un employé dont la province d'emploi est l'Ontario. Décision du mainteneur : aucune retenue volontaire par défaut ; le simulateur n'en suppose aucune.

### Un employeur de l'Ontario retient-il l'impôt du Québec ?

**Règle.** Il n'y est pas tenu, et aucune source trouvée ne montre un employeur qui le fasse d'office, la paye fédérale comprise.

> « puisque vous ne vous présentez pas à un établissement de votre employeur situé au Québec, et que votre salaire n’est pas non plus versé d’un établissement de votre employeur situé au Québec, aucune retenue au titre de l’impôt québécois n’a à être effectuée à l’égard du salaire qui vous est versé à partir d’un établissement de votre employeur situé en Ontario »
> (`revenu-quebec-interpretation-16-033642-001`, capture `2026-11-24-revenu-quebec-interpretation-16-033642-001`, page 1)

**Ce qui a été cherché.** L'administration fédérale d'abord : la page de la paye de la fonction publique calcule l'impôt « en fonction de la province de travail » et ne parle d'impôt du Québec que sur demande (TP-1015.3, ci-dessus) ; le T4001 et la page de l'ARC sur la province d'emploi ne prévoient aucune retenue de l'impôt d'une autre province que celle de l'emploi. Aucun autre grand employeur n'a de page publique sur ce point. Le guide de l'employeur de Revenu Québec (TP-1015.G) est demandé au mainteneur.

**Niveau.** 1 pour l'absence d'obligation (lettre de 2016, qui ne lie pas comme la loi) ; 3 pour « aucun employeur ne le fait d'office », faute de preuve contraire, et la décision du mainteneur s'applique : pas de retenue de l'impôt du Québec par défaut.

## 5. Le solde et les acomptes provisionnels

### Au fédéral

**Règle.** La province de résidence au 31 décembre fixe le seuil : un résident du Québec verse des acomptes fédéraux si son impôt net fédéral à payer dépasse 1 800 $ en 2026 et en 2025 ou en 2024 (3 000 $ pour un résident d'une autre province). Quatre échéances. Des intérêts composés quotidiennement au taux prescrit, facturés au-delà de 25 $, et une pénalité si ces intérêts dépassent 1 000 $.

> « La province ou le territoire où vous habitez le 31 décembre détermine votre impôt net à payer par acomptes provisionnels. »
> (`cra-acomptes-qui-paie`, capture `2026-11-24-cra-acomptes-qui-paie`)

> « Si votre impôt net à payer en 2025 ou en 2024 est aussi supérieur à 3 000 $, ou 1 800 $ pour le Québec. »
> (`cra-acomptes-qui-paie`, capture `2026-11-24-cra-acomptes-qui-paie`, « Impôt net à payer en 2025 ou en 2024 »)

> « Si votre impôt net à payer est supérieur à 3 000 $, ou 1 800 $ pour le Québec. »
> (`cra-acomptes-qui-paie`, capture `2026-11-24-cra-acomptes-qui-paie`, « Impôt net à payer en 2026 »)

Les échéances (15 mars, 15 juin, 15 septembre, 15 décembre) sont dans la capture `2026-11-24-cra-acomptes-dates-limites` (`cra-acomptes-dates-limites`), une par ligne. Les intérêts :

> « L'ARC impose des intérêts sur tous les paiements d’acomptes provisionnels qui sont insuffisants ou en retard. L’intérêt sur les acomptes provisionnels est composé quotidiennement et calculé au taux d'intérêt prescrit, qui peut changer tous les trois mois. »
> (`cra-acomptes-interets-penalites`, capture `2026-11-24-cra-acomptes-interets-penalites`)

> « L'ARC impose cette pénalité seulement si les intérêts à payer pour l'année 2026 dépassent 1 000 $. »
> (`cra-acomptes-interets-penalites`, capture `2026-11-24-cra-acomptes-interets-penalites`, « Pénalité sur acomptes provisionnels »)

Le seuil plus bas des résidents du Québec, et sa hausse proposée, sans effet sur 2026 :

> « Les seuils des acomptes provisionnels pour l'impôt sur le revenu sont moins élevés pour les résidents du Québec, parce que le gouvernement fédéral ne perçoit pas l'impôt sur le revenu provincial au Québec. »
> (`finances-canada-budget-2026-mesures-fiscales`, capture `2026-11-24-finances-canada-budget-2026-mesures-fiscales`, « Augmentation des seuils des acomptes provisionnels »)

> « Le Budget de 2026 propose d'augmenter le seuil de 3 000 $ à 7 500 $ pour les sociétés et les particuliers résidant à l'extérieur du Québec, et de 1 800 $ à 4 500 $ pour les particuliers résidant au Québec. »
> (`finances-canada-budget-2026-mesures-fiscales`, capture `2026-11-24-finances-canada-budget-2026-mesures-fiscales`, même section)

> « Cette mesure s'appliquerait aux années d'imposition qui commencent le 1er janvier 2028 ou après. »
> (`finances-canada-budget-2026-mesures-fiscales`, capture `2026-11-24-finances-canada-budget-2026-mesures-fiscales`, même section)

**Pour le navetteur.** L'employeur de l'Ontario retient plus que l'impôt fédéral net d'un résident du Québec (pas d'abattement, plus l'impôt de l'Ontario) : avec le transfert proposé, l'impôt net fédéral à payer est nul, et aucun acompte fédéral n'est dû (niveau 2 sur les montants de la section [Ordre de grandeur](#ordre-de-grandeur)).

**Niveau.** 1 pour les seuils, les échéances et les intérêts ; le taux prescrit n'est pas relevé : les cas supposent des acomptes payés à temps, sans intérêt.

### Au Québec

**Règle.** Le même seuil de 1 800 $, sur l'impôt net du Québec de 2026 et de 2025 ou 2024, qui comprend le RRQ, le RQAP, le Fonds des services de santé et l'assurance médicaments ; les mêmes quatre échéances ; des intérêts composés quotidiennement, et 10 % par année de plus si moins de 75 % du versement a été payé. Le solde de l'année est dû le 30 avril suivant.

> « Pour l’année d’imposition 2026, vous devrez verser des acomptes provisionnels si l’impôt net que vous estimez devoir payer pour cette année dépasse 1 800 $ et que votre impôt net à payer pour 2025 ou 2024 dépassait 1 800 $. »
> (`revenu-quebec-tp1-guide-2025`, capture `2026-11-24-revenu-quebec-tp1-guide-2025`, « Acomptes provisionnels », page 10)

> « L’impôt net à payer correspond à l’impôt à payer pour l’année moins le total de l’impôt retenu à la source et des crédits d’impôt remboursables pour la même année. »
> (`revenu-quebec-tp1-guide-2025`, capture `2026-11-24-revenu-quebec-tp1-guide-2025`, même section)

> « Ils correspondent à une partie de son impôt de l’année courante et de ses cotisations au Régime de rentes du Québec, au Régime québécois d’assurance parentale, au Fonds des services de santé et au régime d’assurance médicaments du Québec. »
> (`revenu-quebec-tp1-guide-2025`, capture `2026-11-24-revenu-quebec-tp1-guide-2025`, même section)

> « Si vous devez verser des acomptes provisionnels pour 2026, vous devez faire vos versements quatre fois durant l’année, au plus tard •• le 15 mars ; •• le 15 juin ; •• le 15 septembre ; •• le 15 décembre. »
> (`revenu-quebec-tp1-guide-2025`, capture `2026-11-24-revenu-quebec-tp1-guide-2025`, même section)

> « De plus, des intérêts supplémentaires de 10 % par année, capitalisés quotidiennement, seront ajoutés sur tout versement ou toute partie de versement que vous n’avez pas effectué à la date prévue, si la somme que vous avez versée correspond à moins de 75 % du versement que vous deviez faire. »
> (`revenu-quebec-tp1-guide-2025`, capture `2026-11-24-revenu-quebec-tp1-guide-2025`, ligne 453, page 70)

> « Tout solde à payer pour l’année 2025 doit être payé au plus tard le 30 avril 2026. »
> (`revenu-quebec-tp1-guide-2025`, capture `2026-11-24-revenu-quebec-tp1-guide-2025`, « Date limite », page 8)

Le transfert de la ligne 454 compte dans ce calcul :

> « Le montant transféré réduira le solde d’impôt à payer et sera pris en compte dans la détermination du montant d’acompte provisionnel à verser auprès de Revenu Québec, s’il y a lieu. »
> (`revenu-quebec-interpretation-16-033642-001`, capture `2026-11-24-revenu-quebec-interpretation-16-033642-001`, page 2)

**Situation établie depuis plusieurs années** (décision du mainteneur : les années précédentes sont celles de la même situation, au même revenu). L'impôt net du Québec du navetteur est l'impôt de la ligne 450 de la TP-1, plus le RQAP de l'annexe R, moins le transfert de la ligne 454, puisque rien n'est retenu au Québec. S'il dépasse 1 800 $, il le dépassait aussi les années précédentes, et quatre acomptes sont dus. **Hypothèse proposée** (niveau 3) : quatre versements égaux du quart de l'impôt net de l'année, la méthode du calcul sur l'année courante. Revenu Québec calcule ses avis (TPZ-1026.A) sur 2024 et 2025, qui donnent le même montant dans une situation établie au même revenu.

**La première année** (note de la réponse, hors du calcul de la v1) : si l'impôt net du Québec de 2025 et de 2024 ne dépassait pas 1 800 $, par exemple quand la personne travaillait au Québec, aucun acompte n'est dû en 2026 et tout le solde est dû le 30 avril 2027. C'est l'année des surprises : le site le dit au navetteur qui commence.

**Niveau.** 1 pour le seuil, les échéances et les intérêts du Québec ; 3 pour la date du solde de 2026 (le 30 avril 2027, par la règle de 2025, le guide de 2026 n'étant pas publié) et pour le montant de chaque acompte : la publication IN-105 et le formulaire TP-1026 sont capturés (`2026-11-25-revenu-quebec-in105`, `2026-11-25-revenu-quebec-tp1026-2026`), à lire par 2.2.

## 6. Ce qui décide des retenues et des cotisations

**Règle.** La province d'emploi, celle de l'établissement de l'employeur où le salarié se présente en personne, sans durée minimale ; pour un télétravailleur à temps plein, l'établissement qui est son lieu de travail désigné ; pour qui ne se présente à aucun établissement, celui d'où il est payé ; pour qui se présente à plusieurs, celui où il passe le plus de temps. La résidence ne compte pas pour les retenues.

> « Si l’employé se présente à votre établissement en personne, la province ou le territoire d’emploi de l’employé est celui où cet établissement se trouve. Il n’existe aucun minimum de temps où l’employé doit se présenter à cet endroit. Lorsqu’une entente de travail à distance à temps plein a été conclue, un employé sera également considéré comme relevant de votre établissement s’il peut raisonnablement être considéré comme « ayant un lieu de travail désigné de l’employeur ». »
> (`cra-t4001-2025`, capture `2026-11-24-cra-t4001-2025-page-10`, « L’employé se présente à votre établissement », page 10)

> « La province d'emploi est l'endroit où l'employé se présente physiquement au travail ou l'endroit qui est considéré comme son lieu de travail désigné. »
> (`cra-province-emploi`, capture `2026-11-24-cra-province-emploi`, onglet des situations)

> « La province d'emploi est la province ou le territoire où est situé l'établissement de l'employeur à partir duquel le salaire de l’employé est versé. »
> (`cra-province-emploi`, capture `2026-11-24-cra-province-emploi`, situation de l'employé qui ne se présente à aucun établissement)

Revenu Québec applique la même règle à un télétravailleur qui réside en Ontario :

> « l’employeur est assujetti aux retenues à la source et aux cotisations de l’employeur du Québec à l’égard du salaire assujetti qu’il verse à ces deux employés, et ce, malgré qu’un employé ne soit pas un résident aux fins de la Loi sur les impôts (RLRQ, c. I-3) de la province du Québec, puisque ces derniers ne se présentent à aucun établissement et que leurs salaires sont versés à partir d’un établissement de leur employeur situé au Québec. »
> (`revenu-quebec-interpretation-22-061558-001`, capture `2026-11-24-revenu-quebec-interpretation-22-061558-001`, page 1)

**Ce que devient le lieu de travail du foyer.** `ottawa` ou `gatineau` (complément de D5) désigne la province de l'établissement auquel le salarié se rattache, pas la ville où il travaille ce jour-là : un télétravailleur rattaché à un établissement d'Ottawa, ou d'ailleurs en Ontario, est `ottawa` ; rattaché à Gatineau, ou ailleurs au Québec, `gatineau`. **Question proposée pour le site** : « Où est l'établissement de votre employeur où vous vous présentez, ou auquel vous êtes rattaché en télétravail ? Ottawa (ou ailleurs en Ontario), Gatineau (ou ailleurs au Québec) ». Le cas de plusieurs établissements dans les deux provinces, et celui du télétravailleur sans lieu désigné, sont hors de la v1.

**Niveau.** 1.

## 7. Le cas inverse : résident d'Ottawa, employeur à Gatineau

Il se calcule. Le coût annuel n'utilise que des valeurs déjà citées ; seule la retenue de l'impôt du Québec, pour la trésorerie, attend les formules de Revenu Québec (TP-1015.F, capturée, `2026-11-25-revenu-quebec-tp1015f-2026`, à lire par 2.2).

**Cotisations retenues.** RRQ, AE au taux du Québec et RQAP, quelle que soit la résidence (section 2, niveau 1).

**Impôt retenu.** L'impôt fédéral avec l'abattement (formule des « employés du Québec », section 4) et l'impôt du Québec, que l'employeur verse à Revenu Québec :

> « Envoyez les montants que vous déduisez selon le RRQ, le RQAP et les retenues de l’impôt sur le revenu de la province du Québec à Revenu Québec. »
> (`cra-t4001-2025`, capture `2026-11-24-cra-t4001-2025-page-6`, « Emploi au Québec », page 6)

> « Employés du Québec, de l’extérieur du Canada ou au Canada au-delà des limites d’une province ou d’un territoire seulement : T = (T1 / P) + L »
> (`cra-t4127-122e-edition`, capture `2026-11-24-cra-t4127-2026-page-24`, étape 6, page 24)

La paye fédérale offre, sur demande, de retenir l'impôt de la province de résidence :

> « Si vous travaillez au Québec et résidez en Ontario, au Nouveau-Brunswick ou en Nouvelle-Écosse, vous pouvez demander l’activation de l’indicateur interprovincial dans Phénix. Lorsque cela sera fait, vous payerez l’impôt provincial sur le revenu en fonction des taux qui s’appliquent à votre province de résidence et non aux taux plus élevés du Québec. »
> (`spac-paye-fonction-publique`, capture `2026-11-24-spac-paye-fonction-publique`, section des retenues d'impôt)

Niveau 1. L'indicateur est une demande du salarié, pas le défaut : selon la décision du mainteneur, le simulateur retient l'impôt du Québec et le dit, avec une note sur l'indicateur pour les fonctionnaires fédéraux.

**Impôt dû.** Celui d'un résident de l'Ontario (T1 5006-R, ON428), sans abattement et sans impôt du Québec (section 1, niveau 1). L'impôt du Québec retenu compte comme impôt payé à la ligne 43700 de la T1 :

> « Si des retenues d’impôt provincial du Québec ont été faites sur votre revenu, inscrivez ces montants à la ligne 43700 de votre déclaration. »
> (`cra-guide-5000-g-2025`, capture `2026-11-24-cra-guide-5000-g-2025-page-57`, ligne 43700, « Résidents d’une province ou d’un territoire autre que le Québec », page 57)

Le guide de la TP-1 ne compte pas le salarié résident d'une autre province parmi ceux qui doivent produire une déclaration du Québec (seuls y figurent, hors résidents du Québec, l'entrepreneur au Québec et le non-résident du Canada) : aucune TP-1 (niveau 3, lu d'une liste, capture `2026-11-24-revenu-quebec-tp1-guide-2025`, « Devez-vous produire une déclaration de revenus ? », page 6).

**RRQ dans la T1.** RC381 aussi : la cotisation de base requise est celle du RRQ (5,4 % en 2025, 5,3 % en 2026), qui donne le crédit de la ligne 30800 et de la ligne 58240 de l'ON428 ; les suppléments se déduisent (ligne 22215) ; un trop-payé irait à la ligne 44800.

> « au RRQ (ou au RRQ et au RPC), remplissez le formulaire RC381, Calcul interprovincial pour les cotisations et les paiements en trop au RPC et au RRQ. »
> (`cra-guide-5000-g-2025`, capture `2026-11-24-cra-guide-5000-g-2025-page-27`, ligne 30800, « Résidents d’une province ou d’un territoire autre que le Québec le 31 décembre 2025 », page 27)

> « Cotisations de base requises sur les gains ouvrant droit à pension du RRQ : montant de la ligne 38 × 5,4 % = (maximum 3 661,20 $) »
> (`cra-rc381-2025`, capture `2026-11-24-cra-rc381-2025-page-6`, partie 3, ligne 42, page 6)

> « Paiement en trop : Inscrivez le montant de la ligne 69. Inscrivez ce montant (en dollars et en cents) à la ligne 44800 de votre déclaration. »
> (`cra-rc381-2025`, capture `2026-11-24-cra-rc381-2025-page-8`, partie 3a, ligne 74, page 8)

Niveau 2 : le crédit et la déduction sont les valeurs déjà citées de `$.qpp.federalTaxTreatment`. Niveau 3 : la cotisation requise au RRQ étant celle de l'emploi au Québec, le surcoût du RRQ sur le RPC (0,35 % des gains entre 3 500 $ et 74 600 $, soit 248,85 $ en 2026 au maximum) n'est pas rendu.

**AE et RQAP dans la T1.** Le résident hors du Québec compte ensemble l'AE (case 18) et le RQAP (case 55) au T2204, contre l'AE au taux hors Québec : ce qui dépasse est rendu à la ligne 45000, et le crédit de la ligne 31200 comprend le RQAP.

> « Résidents d’une province ou d’un territoire autre que le Québec le 31 décembre 2025 Demandez le total des montants que vous avez cotisés à l’assurance-emploi (AE) selon la case 18 et à un régime provincial d’assurance parentale (RPAP) selon la case 55, s’il y a lieu, de tous vos feuillets T4. »
> (`cra-guide-5000-g-2025`, capture `2026-11-24-cra-guide-5000-g-2025-page-42`, ligne 31200, page 42)

> « Résidents ailleurs qu'au Québec Montant de la ligne 1 × 1,64 % = (maximum 1 077,48 $) »
> (`cra-t2204-2025`, capture `2026-11-24-cra-t2204-2025`, ligne 10 ; ligne 4 : « Résidents ailleurs qu'au Québec (cases 18 et 55 de vos feuillets T4) »)

Revenu Québec ne rend pas ce RQAP, l'ARC l'ajuste :

> « Toutefois, un tel employé ne peut pas demander le remboursement des montants de cotisation au RQAP qui sont relatifs à un revenu qui est assujetti à une cotisation au régime canadien d’assurance-emploi ou à un régime similaire au RQAP d’une province ou d’un territoire canadien (article 72 de la LAP). »
> (`revenu-quebec-interpretation-07-010276-001`, capture `2026-11-24-revenu-quebec-interpretation-07-010276-001`, section F, page 10)

Effet dérivé (niveau 2 sur le T2204 de 2025, 3 pour 2026) : à 85 000 $, AE 895,70 $ et RQAP 365,50 $ retenus, 1 261,20 $ ; requis 68 900 $ × 1,63 % = 1 123,07 $ ; 138,13 $ rendus. **Sur l'année, l'AE et le RQAP du cas inverse coûtent l'AE d'un résident de l'Ontario.**

**Trésorerie.** La retenue (fédéral avec abattement et impôt du Québec) dépasse l'impôt dû (fédéral et Ontario) dès que l'impôt du Québec retenu dépasse l'impôt de l'Ontario plus l'abattement : le cas inverse attend un remboursement à la production, sans acompte (le seuil fédéral de 3 000 $ d'un résident de l'Ontario porte sur un impôt net à payer négatif). À chiffrer quand les formules TP-1015.F de 2026 seront capturées.

**À confirmer.** Les formules de retenue de l'impôt du Québec de 2026 (TP-1015.F) ; le RC381 et le T2204 de 2026 ; la date limite de la T1 de 2026, que cette recherche n'a pas capturée (sans effet sur les montants).

## Ordre de grandeur

Pour situer la trésorerie du navetteur, un calcul dérivé (niveau 2) des relevés et des cas de la phase 1, qui ne sont pas ceux du navetteur : la retenue est la somme des retenues fédérale et de l'Ontario du CDRP pour un emploi en Ontario (`2026-11-24-cra-cdrp-ottawa-single-<revenu>`), l'impôt fédéral net après abattement est la retenue fédérale du CDRP pour un emploi au Québec (`2026-11-24-cra-cdrp-gatineau-single-<revenu>`, égale au cent près à l'impôt fédéral net moins l'abattement des cas de Gatineau), l'impôt du Québec est la ligne `quebec.tax` des cas de Gatineau, et le transfert suit l'hypothèse de la section 4. Le crédit fédéral du RPC (4,95 %) au lieu du RRQ (5,3 %) change ces montants de quelques dizaines de dollars : les cas du navetteur (2.3) les remplaceront.

| Revenu | Impôt retenu | 45 % | Impôt fédéral net après abattement | Impôt du Québec (ligne 450) | Transfert proposé | Remboursement fédéral | RQAP restant dû au Québec | Solde du Québec |
|---|---|---|---|---|---|---|---|---|
| 30 000 $ | 2 452,20 $ | 1 103,49 $ | 1 152,50 $ | 1 002,54 $ | 1 002,54 $ | 297,16 $ | 30,00 $ | 30,00 $ |
| 55 000 $ | 7 177,50 $ | 3 229,88 $ | 3 840,30 $ | 4 732,14 $ | 3 229,88 $ | 107,32 $ | 55,00 $ | 1 557,26 $ |
| 85 000 $ | 15 550,59 $ | 6 997,77 $ | 8 493,99 $ | 10 289,84 $ | 6 997,77 $ | 58,83 $ | 138,13 $ | 3 430,20 $ |
| 125 000 $ | 29 058,68 $ | 13 076,41 $ | 15 645,91 $ | 18 576,99 $ | 13 076,41 $ | 336,36 $ | 215,53 $ | 5 716,11 $ |
| 250 000 $ | 87 684,57 $ | 39 458,06 $ | 44 638,01 $ | 50 592,61 $ | 39 458,06 $ | 3 588,50 $ | 215,53 $ | 11 350,08 $ |

Le RQAP restant dû est le RQAP d'un salarié de Gatineau (`qpip.premium`) moins le trop-payé d'AE (AE du cas d'Ottawa moins celle du cas de Gatineau), que l'ARC transfère. Lecture : dans une situation établie, le navetteur verse des acomptes au Québec dès 85 000 $ (le seuil de 1 800 $ tombe entre 55 000 $ et 85 000 $), environ 858 $ par trimestre à 85 000 $ ; il n'en verse jamais au fédéral. À 30 000 $, la retenue de l'Ontario (1 054,80 $, sans le CIPFR) dépasse de loin son impôt de l'Ontario de résident : c'est le transfert qui est plafonné par l'impôt du Québec, et le fédéral rembourse le reste.

## Lecture des documents de Revenu Québec (tâche 2.2)

Ajouté le 25 novembre 2026 par la tâche 2.2, qui a lu les sept documents du navetteur reçus du mainteneur (dernière section) et écrit les valeurs de `data/2026/` (« Résultat » de 2.2 dans la feuille de route). Chaque citation est copiée du `text.txt` de sa capture, la page étant celle du PDF capturé en entier.

**Annexe R de la TP-1 de 2025 : le RQAP du navetteur n'est pas payé deux fois.** La partie B calcule le RQAP sur le revenu d'emploi hors du Québec (au taux de 2025, 0,494 %, jusqu'au revenu maximal assurable de 98 000 $), puis en retranche la part du trop-payé d'AE que l'ARC a transférée, c'est-à-dire la ligne 45000 de la T1 moins la ligne 45100 :

> « Montant de la ligne 38 moins celui de la ligne 40 »
> (`revenu-quebec-tp1-annexe-r-2025`, capture `2026-11-25-revenu-quebec-tp1-annexe-r-2025`, partie B, ligne 42 ; ligne 38 : « Montant de la ligne 45000 de votre déclaration de revenus fédérale », ligne 40 : « Montant de la ligne 45100 de votre déclaration de revenus fédérale »)

> « Montant de la ligne 37 moins celui de la ligne 42. Reportez le résultat à la ligne 439 de votre déclaration de revenus provinciale. »
> (même capture, partie B, ligne 44)

L'effet de la section 3 se confirme (à 85 000 $ en 2026, 138,13 $ restent dus à la ligne 439). Le seuil de 2 000 $ est écrit en tête de l'annexe, pour toute l'annexe (`$.qpipOutsideQuebec.minimumWorkIncome` de `quebec/settlement.json`). Niveau 1 sur l'annexe de 2025, 3 pour 2026 : l'annexe de 2026 n'est pas publiée.

**LE-35 de 2026 : la TP-1 déduit les suppléments du RPC comme ceux du RRQ.** Le formulaire vise exactement le navetteur :

> « Ce formulaire s’adresse à vous si vous résidiez au Québec le 31 décembre 2026 et que vous avez versé des cotisations au Régime de pensions du Canada (RPC) ou reçu un salaire admissible au RPC. »
> (`revenu-quebec-le35-2026`, capture `2026-11-25-revenu-quebec-le35-2025`, page 1)

La partie 1.4 déduit à la ligne 248 la première cotisation supplémentaire au RPC (1,00 % des gains, ligne 22, bornée par 0,168067 fois la cotisation retenue, soit 0,0100/0,0595) et toute la deuxième (ligne 78.1). Ces deux règles sont maintenant des valeurs citées, `$.cpp.quebecTaxTreatment.deductionRate` et `$.cpp.quebecTaxTreatment.secondEnhancementDeductedShare` de `federal/payroll.json`, à côté de `$.cpp.taxTreatment` (le traitement d'un régime est rangé avec lui, comme `$.qpp.federalTaxTreatment`). Niveau 2 : formulaire de 2026, valeurs lues en combinant ses lignes pour un seul employeur. La ligne 58 du même formulaire porte un trop-payé du RPC à la ligne 452 de la TP-1, aucun avec un seul employeur.

**TP-1015.F de 2026 : la retenue de l'impôt du Québec du cas inverse.** Pour une rémunération fixe, l'employeur annualise la paie, retranche la déduction pour travailleur et la déduction des suppléments du RRQ, applique le taux de la tranche moins une constante, puis le crédit des montants personnels :

> « H = déduction pour travailleur pour la période de paie = (0,06 × D), jusqu’à concurrence de 1 450 $ ÷ P »
> (`revenu-quebec-tp1015f-2026`, capture `2026-11-25-revenu-quebec-tp1015f-2026`, partie 2.1.1, étape 1, page 13)

> « (T × I) – K – K1 – (0,14 × E) – (0,15 × P × Q) – (0,15 × P × Q1) »
> (même capture, partie 2.1.1, étape 2, page 15)

Tout y est déjà cité (les tranches et les taux, `$.workerDeduction`, `$.basicPersonalAmount` et `$.nonRefundableCreditRate` de `quebec/income-tax.json`, les taux du RRQ de `quebec/payroll.json` pour la déduction des suppléments `CSA`), sauf les constantes K, arrondies au dollar : elles sont dans `quebec/withholding.json`. Le crédit de 0,14 × E est le taux le plus bas, celui de `$.nonRefundableCreditRate`. Sans formulaire TP-1015.3, E est le seul montant personnel de base :

> « Si vous ne remplissez pas ce formulaire, votre employeur ou le payeur déterminera l’impôt à retenir en tenant compte uniquement du montant personnel de base. »
> (`revenu-quebec-tp10153-2026`, capture `2026-11-25-revenu-quebec-tp10153-2026`, « Devez-vous remplir ce formulaire? », page 4)

**Hypothèse proposée** pour les cas de 2.3 (niveau 3) : le cas inverse ne remplit pas de TP-1015.3, son employeur retient avec le seul montant personnel de base, sans le montant pour personne vivant seule. Les formules fédérales et de l'Ontario du T4127 avaient de même leurs tranches, leurs taux et leurs montants dans `data/2026/`, sauf leurs constantes K et KP, arrondies au dollar elles aussi : `federal/withholding.json` et `ontario/withholding.json`.

**TP-1015.G de 2026 : la règle de l'établissement, à jour.** Le guide de l'employeur de 2026 écrit ce que les lettres de 2016 et de 2022 disaient (sections 2 et 6, niveau 1 désormais sur un document de l'année) :

> « En règle générale, si une employée ou un employé se présente au travail uniquement à l’un de vos établissements situés à l’extérieur du Québec, ou si elle ou il n’est pas obligé de se présenter au travail à l’un de vos établissements (situés au Québec ou ailleurs), mais qu’elle ou il est payé de l’un de vos établissements situés à l’extérieur du Québec, vous n’avez pas à faire de retenues à la source ni à payer de cotisations d’employeur sur les sommes que vous lui versez. »
> (`revenu-quebec-tp1015g-2026`, capture `2026-11-25-revenu-quebec-tp1015g-2026`, partie 10.8.2, page 109)

Le guide ne dit rien d'un employeur hors du Québec qui retiendrait l'impôt du Québec sur demande : la section 4 (« Un employeur de l'Ontario retient-il l'impôt du Québec ? ») reste au niveau 3, et la décision du mainteneur s'applique (aucune retenue par défaut).

**TP-1026 de 2026 et IN-105 : quatre acomptes égaux.** La méthode de calcul sur l'année courante divise par quatre l'impôt et les cotisations de l'année, qui tient compte de la ligne 454 :

> « Total de l’impôt du Québec retenu à la source (ligne 451) et de la partie transférable de l’impôt retenu pour une autre province (ligne 454) pour 2025, ou total estimatif de ces montants pour 2026 »
> (`revenu-quebec-tp1026-2026`, capture `2026-11-25-revenu-quebec-tp1026-2026`, partie 1, ligne 5, page 1)

> « Montant de la ligne 51 divisé par 4. Le résultat obtenu correspond à chacun des versements à effectuer au plus tard le 15e jour des mois de mars, de juin, de septembre et de décembre 2026. »
> (même capture, partie 3.1, ligne 52, page 2)

> « Nous calculerons pour vous vos deux premiers versements pour 2026 en tenant compte de votre déclaration de revenus de 2024, et vos deux derniers versements pour 2026 en tenant compte de votre déclaration de revenus de 2025. »
> (même capture, « Échéances », page 3)

L'hypothèse des acomptes égaux de la section 5 est donc tranchée par le formulaire (niveau 1) : dans une situation établie au même revenu, les avis de Revenu Québec, calculés sur 2024 et 2025, donnent le même montant. Le seuil de 1 800 $ et les échéances se citent désormais sur le formulaire de 2026 (`quebec/settlement.json`).

**Un constat qui corrige la section 5 et l'ordre de grandeur.** Le TP-1026 part de l'impôt de la ligne 432 de la TP-1 et n'ajoute que les cotisations d'un travail autonome (lignes 36 à 44, « Revenus nets d’entreprise (ligne 27 de l’annexe L de votre déclaration). ») et le Fonds des services de santé et l'assurance médicaments (lignes 46 et 47) : le RQAP de la partie B de l'annexe R (ligne 439) n'entre dans aucune de ses lignes. La section 5 comptait ce RQAP dans l'impôt net du Québec du navetteur. Lu sur le formulaire (niveau 3 pour l'impôt net qui sert au seuil, que les « Modalités » définissent sans nommer les cotisations) : l'acompte du navetteur est le quart de l'impôt de la ligne 432 moins le transfert de la ligne 454, et le RQAP de la ligne 439 se paie avec le solde, au 30 avril. Sur les montants de l'ordre de grandeur, à 85 000 $ : 3 430,20 $ moins 138,13 $ de RQAP, soit 3 292,07 $ d'impôt net et quatre acomptes de 823,02 $ (et non environ 858 $) ; à 55 000 $, 1 502,26 $, sous le seuil, comme avant. Les cas de 2.3 le calculent sur leurs propres montants.

**IN-105 : la retenue supplémentaire au Québec.** La publication propose, à qui a des retenues insuffisantes, d'augmenter sa retenue d'impôt du Québec (« Si vous désirez augmenter votre montant d’impôt retenu à la source, remplissez le formulaire Demande de retenue supplémentaire d’impôt (TP-1017). », `revenu-quebec-in105`, capture `2026-11-25-revenu-quebec-in105`, « Pourquoi payer votre impôt par acomptes provisionnels? ») : comme le TP-1015.3, elle vise un employeur qui retient déjà l'impôt du Québec, pas l'employeur de l'Ontario du navetteur. La note de la réponse sur la retenue supplémentaire possible (périmètre, point 4) reste celle du TD1 au fédéral.

**Ce qui reste ouvert après 2.2.** Le montant transféré à la ligne 43800 (section 4) : aucun de ces documents ne le fixe, l'hypothèse attend toujours la décision du mainteneur pour 2.3. La date du solde de 2026 (30 avril 2027) reste lue sur le guide de 2025 (`$.balanceDueDate`, niveau 3). Les formulaires de 2026 de l'ARC et l'annexe R de 2026.

## Les cas de référence (tâche 2.3)

Les dix cas `commuter` de 2026 (`data/reference-cases/2026/`, feuilles dans `docs/reference-cases/2026/`) suivent les règles de ce document, payés en dix paies, dans une situation établie, sans retenue volontaire, avec le transfert de la section 4 tranché par le mainteneur (le plafond est l'impôt et les cotisations du Québec de la ligne 450). Un montant négatif du solde est un remboursement.

Le navetteur, contre le même foyer dont l'employeur est à Gatineau :

| Revenu | Navetteur, total | `gatineau-single`, total | Écart | Retenu | Transfert (43800) | Fédéral (172) | Acomptes du Québec | Solde du Québec |
|---|---|---|---|---|---|---|---|---|
| 30 000,00 $ | 4 261,59 $ | 4 343,50 $ | −81,91 $ | 2 452,10 $ | 1 032,54 $ | −256,26 $ | 4 × 0,00 $ | 0,00 $ |
| 55 000,00 $ | 12 609,24 $ | 12 768,42 $ | −159,18 $ | 7 177,50 $ | 3 229,88 $ | −86,27 $ | 4 × 0,00 $ | 1 557,26 $ |
| 85 000,00 $ | 24 720,55 $ | 24 940,31 $ | −219,76 $ | 15 550,59 $ | 6 997,77 $ | −29,76 $ | 4 × 823,02 $ | 138,12 $ |
| 125 000,00 $ | 40 236,63 $ | 40 456,39 $ | −219,76 $ | 29 058,68 $ | 13 076,41 $ | −307,68 $ | 4 × 1 375,15 $ | 215,51 $ |
| 250 000,00 $ | 101 245,01 $ | 101 464,77 $ | −219,76 $ | 87 684,57 $ | 39 458,06 $ | −3 559,16 $ | 4 × 2 783,64 $ | 215,52 $ |

Le cas inverse, contre le même foyer dont l'employeur est à Ottawa :

| Revenu | Cas inverse, total | `ottawa-single`, total | Écart | Retenu (fédéral et Québec) | Paiement en trop d'AE et de RQAP (45000) | Fédéral (167) |
|---|---|---|---|---|---|---|
| 30 000,00 $ | 3 842,89 $ | 3 763,12 $ | +79,77 $ | 2 459,10 $ | 30,00 $ | −804,71 $ |
| 55 000,00 $ | 11 284,63 $ | 11 138,72 $ | +145,91 $ | 8 611,90 $ | 55,00 $ | −1 523,27 $ |
| 85 000,00 $ | 21 522,02 $ | 21 320,58 $ | +201,44 $ | 18 784,10 $ | 138,13 $ | −3 418,58 $ |
| 125 000,00 $ | 35 022,11 $ | 34 827,72 $ | +194,39 $ | 34 223,13 $ | 215,53 $ | −5 434,92 $ |
| 250 000,00 $ | 93 648,82 $ | 93 454,42 $ | +194,40 $ | 95 231,19 $ | 215,53 $ | −7 816,27 $ |

Ce que les cas ont établi :

- **L'effet annuel du lieu de travail est celui du régime de pension.** L'impôt du Québec du navetteur est celui d'un salarié de Gatineau, ligne pour ligne (le LE-35 déduit les mêmes suppléments que l'annexe U), et son AE et son RQAP de l'année sont ceux d'un salarié de Gatineau une fois l'annexe 10 et l'annexe R réglées. Seul le RPC change : une cotisation de base plus basse (4,95 % au lieu de 5,3 %), donc moins de cotisations et un crédit fédéral plus bas. Le cas inverse est le miroir : le RRQ coûte plus que le RPC, son crédit fédéral et de l'Ontario est plus élevé, et l'AE et le RQAP retenus reviennent par le T2204 à l'AE d'un salarié d'Ottawa.
- **La trésorerie, elle, change.** Le navetteur reçoit un remboursement fédéral et, dès 85 000 $, verse quatre acomptes au Québec ; le solde du Québec qui reste est le RQAP de la ligne 439, que le TP-1026 n'inclut pas dans les acomptes (section « Lecture des documents de Revenu Québec »). Le cas inverse ne doit aucun acompte : l'impôt du Québec retenu dépasse l'impôt de l'Ontario, et la T1 rembourse l'écart.
- **Les oracles ne connaissent pas le lieu de travail.** Le CDRP prend la province d'emploi (le parcours `cra-pdoc` la lit dans `workplace`) et ne connaît pas la résidence : ses relevés reprennent ceux des cas `single` du même côté que l'employeur, au cent. Le calculateur du ministère des Finances du Québec et TaxTips.ca ne demandent ni l'un ni l'autre (la question ouverte de la section « Oracles » sur TaxTips.ca est tranchée : il suppose le RPC et l'AE hors Québec) : ils calculent le cas `single` du côté de la résidence. Chaque écart de plus d'un dollar s'explique par la cotisation de base au RPC ou au RRQ, plus l'écart, déjà expliqué, du cas `single` (l'assurance médicaments, le CIPFR affiché) ou l'arrondi au dollar.
- **Arrondi du CDRP.** Le CDRP calcule en virgule flottante : une cotisation de la paie qui tombe sur un demi-cent exact (0,0595 × 2 650,00 $ = 157,675 $) y donne 157,67 $ et non 157,68 $, la moitié vers le haut qu'écrit le T4127. Les feuilles suivent le T4127 ; les écarts de quelques cents des relevés en viennent (au plus 0,10 $ sur l'année).
- **Aucun oracle des déclarations annuelles** : les lignes `settlement.*` et `instalments.*` ne se vérifient que par les feuilles, comme la section « Oracles » le prévoyait.

## Ce qui reste à confirmer

Tout ce document est « À confirmer » jusqu'à la contre-vérification du mainteneur. En particulier :

1. **Annexe R de la TP-1** (lue par 2.2 : la ligne 44 retranche le trop-payé d'AE transféré, voir la [lecture de 2.2](#lecture-des-documents-de-revenu-québec-tâche-22)) : le calcul de la ligne 439, et la prise en compte de la part du trop-payé d'AE que l'ARC transfère à Revenu Québec (section 3).
2. **LE-35** (lue par 2.2 : la ligne 248 déduit les suppléments du RPC, `$.cpp.quebecTaxTreatment`) : la déduction des suppléments du RPC à la ligne 248 (section 3).
3. **TP-1015.F de 2026** (lue par 2.2 : ses constantes sont dans `quebec/withholding.json`) : les formules de retenue de l'impôt du Québec, pour la trésorerie du cas inverse (section 7).
4. **TP-1015.G et TP-1015.3** (lus par 2.2 : la règle de l'établissement est à jour ; rien sur une retenue de l'impôt du Québec par un employeur hors du Québec) : si un employeur hors du Québec peut retenir l'impôt du Québec sur demande, et la règle d'établissement de Revenu Québec à jour (sections 2 et 4).
5. **IN-105 et TP-1026** (lus par 2.2 : quatre acomptes égaux, sans le RQAP de l'annexe R ; la date du solde de 2026 reste lue sur le guide de 2025) : le montant de chaque acompte du Québec, et la date du solde de 2026 (section 5).
6. **Le montant transféré à la ligne 43800** : l'hypothèse de la section 4, tranchée par le mainteneur le 2026-11-25 (plafond à la ligne 450) ; elle reste d'interprétation 3, la loi laissant le choix au contribuable.
7. **Les formulaires de 2026** (5005-R, annexe 10, RC381, T2204, TP-1 et son guide), quand ils paraîtront : toutes les règles lues sur ceux de 2025 restent d'interprétation 3 pour 2026.
8. **Les trois lettres d'interprétation de Revenu Québec** (2010, 2016, 2022) : actuelles à la date de leur rédaction, elles ne lient pas comme la loi.

## Valeurs nouvelles pour `data/2026/`

Tous les taux, maximums et formules de cotisation et d'impôt que le navetteur et le cas inverse utilisent sont déjà dans les cinq fichiers de la phase 1 : `federal/payroll.json` (`$.cpp.*`, `$.ei.employeeRate`, `$.ei.quebecEmployeeRate`, `$.ei.maximumInsurableEarnings`), `quebec/payroll.json` (`$.qpp.*`, `$.qpip.*`), `federal/income-tax.json` (`$.quebecAbatementRate` et les paramètres des formules de paie du T4127), `ontario/income-tax.json` (les paramètres du facteur T2, que le T4127 donne). Les valeurs nouvelles vont dans de **nouveaux sujets**, pour ne pas toucher `TaxationReferenceTests` (phase 2, « Ce que la phase 1 apprend ») :

| Chemin proposé | Valeur | Source | Capture | Interprétation |
|---|---|---|---|---|
| `data/2026/federal/settlement.json` `$.quebecTaxTransfer.maximumShare` | 0.45 | `cra-ligne-43800` | `2026-11-24-cra-ligne-43800` | 1 : « jusqu’à 45 % », page courante sans année ; le guide de 2025 dit de même |
| `data/2026/federal/settlement.json` `$.instalments.quebecResidentThreshold` | 1800 | `cra-acomptes-qui-paie` | `2026-11-24-cra-acomptes-qui-paie` | 1 : « 1 800 $ pour le Québec », pour 2026 et pour 2025 ou 2024 |
| `data/2026/federal/settlement.json` `$.instalments.otherResidentThreshold` | 3000 | `cra-acomptes-qui-paie` | `2026-11-24-cra-acomptes-qui-paie` | 1 : le seuil du cas inverse |
| `data/2026/federal/settlement.json` `$.instalments.dueDates[0..3]` (`month`, `day`) | 3 et 15, 6 et 15, 9 et 15, 12 et 15 | `cra-acomptes-dates-limites` | `2026-11-24-cra-acomptes-dates-limites` | 1 ; une date n'est pas un nombre : le format (deux valeurs citées par date, ou un champ de date ajouté à `data/README.md`) est à trancher par 2.2 |
| `data/2026/federal/settlement.json` `$.eiOverpayment.minimumInsurableEarnings` | 2000 | `cra-guide-5000-g-2025` | `2026-11-24-cra-guide-5000-g-2025-page-42` | 3 : « de 2 000 $ ou moins » en 2025, appliqué à 2026 ; ne sert que sous 2 000 $ de revenu |
| `data/2026/quebec/settlement.json` `$.instalments.threshold` | 1800 | `revenu-quebec-tp1-guide-2025` | `2026-11-24-revenu-quebec-tp1-guide-2025` | 1 : écrit « Pour l’année d’imposition 2026 » |
| `data/2026/quebec/settlement.json` `$.instalments.dueDates[0..3]` | les mêmes quatre dates | `revenu-quebec-tp1-guide-2025` | `2026-11-24-revenu-quebec-tp1-guide-2025` | 1 |
| `data/2026/quebec/settlement.json` `$.qpipOutsideQuebec.minimumWorkIncome` | 2000 | `revenu-quebec-interpretation-07-010276-001` | `2026-11-24-revenu-quebec-interpretation-07-010276-001` | 3 : « d’au moins 2 000 $ » (articles 50, 54 et 55, 2010) ; à recouper par l'annexe R |
| `data/2026/quebec/withholding.json` (les paramètres des formules de retenue de l'impôt du Québec de 2026) | à relever | `revenu-quebec-tp1015f-2026` | `2026-11-25-revenu-quebec-tp1015f-2026` | 1 attendu |

**Écrites par 2.2**, avec ces changements (table complète dans le « Résultat » de 2.2) : les seuils et les échéances du Québec citent le TP-1026 de 2026 ; le seuil du RQAP cite l'annexe R de 2025 ; le seuil de l'AE cite la ligne 31200 du guide de 2025, page 42 ; `quebec/settlement.json` gagne `$.balanceDueDate` (le 30 avril, interprétation 3) ; une date s'écrit en deux valeurs citées, `month` et `day` ; `quebec/withholding.json` n'a que les constantes K du TP-1015.F, et `federal/withholding.json` et `ontario/withholding.json` les constantes K et KP du T4127, tout le reste des formules étant déjà cité ; `federal/payroll.json` gagne `$.cpp.quebecTaxTreatment` (LE-35).

Ne sont pas proposés, faute d'usage dans la v1 : le taux prescrit des intérêts (fédéral et Québec), les 10 % et 75 % du Québec, la pénalité fédérale : les cas supposent des acomptes payés à temps. Les règles du RC381, de l'annexe 10 et du T2204 sont des calculs sur des valeurs existantes : elles vont dans le domaine, chacune avec sa citation dans la trace (lignes ci-dessous).

## Oracles

| Oracle | Autorité | Ce qu'il couvre | Ce qu'il ne couvre pas |
|---|---|---|---|
| CDRP de l'ARC (`cra-cdrp`), province d'emploi ONTARIO | A | Navetteur : retenues fédérale et de l'Ontario, RPC, AE au taux hors Québec. Le CDRP ne connaît pas la résidence : ses relevés sont ceux des cas d'Ottawa au même revenu, déjà capturés (`2026-11-24-cra-cdrp-ottawa-single-<revenu>`), que les cas du navetteur peuvent citer tels quels, ou reprendre sous leur propre identifiant si `ReferenceCases` exige une capture par cas | l'annexe 10, le RC381, la ligne 43800, la TP-1 |
| CDRP de l'ARC, province d'emploi QUÉBEC | A | Cas inverse : retenue fédérale avec abattement, RRQ, AE au taux du Québec (relevés des cas de Gatineau, `2026-11-24-cra-cdrp-gatineau-single-<revenu>`) | la retenue de l'impôt du Québec et le RQAP (le CDRP calcule les impôts de toutes les provinces sauf le Québec), le T2204 |
| Calculateur du revenu disponible de Finances Québec (`finances-quebec-calculateur-revenu-disponible`) | A | L'impôt du Québec et le RQAP d'un résident du Québec : un second contrôle de la ligne 450 et du RQAP annuel du navetteur, qui sont ceux d'un salarié de Gatineau au RPC près | l'emploi hors du Québec : il ne demande que la situation, le revenu et l'âge (champs `#Situation`, `#Revenu1`, `#AgeAdulte1` du parcours), et suppose le RRQ |
| TaxTips.ca (`taxtips-calculateur-impot-canada`) | C | L'impôt d'un résident de l'Ontario (cas inverse), comme en phase 1 | vérifié par 2.3 : il ne demande pas la province d'emploi et suppose le RPC (section « Les cas de référence ») |
| Calcul des retenues de Revenu Québec | A | La retenue de l'impôt du Québec du cas inverse | Revenu Québec refuse l'outil : à chercher et relever par le mainteneur s'il publie un calculateur ; sinon la feuille de calcul sur le TP-1015.F reste le seul contrôle |

Aucun oracle officiel ne calcule les déclarations annuelles du navetteur (annexe 10, RC381, transfert, annexe R) : les lignes `settlement.*` ne se vérifient que par leur feuille de calcul (D5), et le restent « À confirmer » jusqu'à la contre-vérification du mainteneur.

## Cas de référence proposés

- **Identifiants** : `gatineau-commuter-<revenu>` (navetteur, côté `gatineau`, `workplace: "ottawa"`) et `ottawa-commuter-<revenu>` (cas inverse, côté `ottawa`, `workplace: "gatineau"`), aux cinq revenus de la phase 1 : 30 000 $, 55 000 $, 85 000 $, 125 000 $ et 250 000 $. Même foyer que la phase 1 sinon (seul, moins de 65 ans, locataire, vit seul, sans enfant).
- **Lignes existantes réutilisées**, avec une nouvelle colonne de formulaire dans la table du README quand le formulaire change : `cpp.*` du côté Gatineau (RC381 au lieu de l'annexe 8), `qpp.*` du côté Ottawa (RC381), `ei.*`, `federal.*`, `ontario.*`, `quebec.*`, `total.*`.
- **Lignes nouvelles** :

| Identifiant | Libellé | Navetteur | Cas inverse |
|---|---|---|---|
| `qpip.outside-quebec-premium` | RQAP à payer sur un revenu d'emploi hors du Québec | annexe 10, partie B, ligne 17 (T1, ligne 31210) ; TP-1, ligne 439 (annexe R) | sans objet |
| `ei.overpayment` | Paiement en trop d'assurance-emploi | annexe 10, partie C, ligne 23 (T1, ligne 45000) | T2204, ligne 15 (T1, ligne 45000) |
| `ei.net-overpayment` | Paiement net en trop d'AE | T1, ligne 45100 | sans objet |
| `withholding.federal-tax` | Impôt fédéral retenu | T4127, formule générale | T4127, formule des employés du Québec |
| `withholding.ontario-tax` | Impôt de l'Ontario retenu | T4127, facteur T2 | sans objet |
| `withholding.quebec-tax` | Impôt du Québec retenu | sans objet (aucun par défaut) | TP-1015.F (relevé 1, case E) |
| `settlement.federal.tax-withheld` | Impôt total retenu | T1, ligne 43700 | T1, ligne 43700 (impôt du Québec compris) |
| `settlement.federal.quebec-transfer` | Transfert d'impôt pour les résidents du Québec | T1, ligne 43800 | sans objet |
| `settlement.federal.balance` | Remboursement (négatif) ou solde dû au fédéral | T1, ligne 48400 ou 48500 | T1, ligne 48400 ou 48500 |
| `settlement.quebec.transfer` | Partie transférable de l'impôt retenu | TP-1, ligne 454 | sans objet |
| `settlement.quebec.balance` | Remboursement (négatif) ou solde à payer au Québec | TP-1, ligne 474 ou 475 | sans objet |
| `instalments.federal.quarterly` | Acompte fédéral par trimestre | 0 dans une situation établie, sinon le quart | 0 |
| `instalments.quebec.quarterly` | Acompte du Québec par trimestre | le quart de l'impôt net du Québec s'il dépasse 1 800 $ | sans objet |

- **Fréquence de paie des retenues** : dix paies, comme le parcours `cra-pdoc` (`PERIODS = 10`) qui refuse un salaire qui ne se partage pas au cent, et comme les relevés déjà capturés. Une paie aux deux semaines (26 paies, celle de la fonction publique fédérale, `2026-11-24-spac-paye-fonction-publique`) ne partage aucun des cinq revenus au cent. Les formules du T4127 annualisent la paie : la retenue annuelle d'un salaire stable ne dépend de la fréquence qu'aux arrondis près, ce que le site dit. À trancher par le mainteneur pour 2.3 si une autre fréquence est voulue.
- **Hypothèses écrites dans chaque feuille** : le transfert de la section 4, aucune retenue volontaire, aucun indicateur interprovincial pour le cas inverse, une situation établie (acomptes dus si le seuil est dépassé), des acomptes payés à temps.

## Le périmètre de la trésorerie dans la v1

Dans la v1, le site montre, à part de l'écart annuel et pour le seul adulte dont le lieu de travail est de l'autre côté :

1. les retenues sur la paie de l'année (impôt fédéral, impôt de l'Ontario ou du Québec, cotisations), avec la note que la fréquence de paie ne les change qu'aux arrondis près ;
2. ce que rend ou réclame chaque déclaration (remboursement fédéral, solde du Québec, ou le remboursement du cas inverse), avec le transfert de la ligne 43800 et le RQAP ;
3. pour le navetteur, les acomptes du Québec : leur montant par trimestre et leurs quatre échéances quand le seuil est dépassé dans une situation établie, sinon la date du solde ;
4. une note sur la première année (aucun acompte, tout le solde au 30 avril de l'année suivante), une sur la retenue supplémentaire possible (TD1, TP-1015.3), et pour le cas inverse une sur l'indicateur interprovincial de la paye fédérale.

Hors de la v1 : les intérêts et pénalités, les autres méthodes de calcul des acomptes, la première année calculée, plusieurs employeurs ou établissements dans les deux provinces, le télétravail sans lieu désigné. Pour le cas inverse, la retenue de l'impôt du Québec attend la TP-1015.F : sans elle, le site montre son coût annuel et dit que sa trésorerie est à venir.

## Réponse proposée à la question ouverte 3 de la spec

Proposée au mainteneur, sans modifier la spec :

> L'impôt suit la résidence au 31 décembre, les retenues et les cotisations suivent la province de l'établissement de l'employeur où le salarié se présente ou auquel il est rattaché en télétravail. Le navetteur (résident de Gatineau, employeur à Ottawa) paie sur l'année l'impôt du Québec, l'impôt fédéral avec l'abattement, l'AE et le RQAP d'un résident du Québec (par l'annexe 10 de la T1 et l'annexe R de la TP-1), mais le RPC au lieu du RRQ, sans rattrapage. Son employeur retient l'impôt fédéral sans abattement et l'impôt de l'Ontario ; il transfère au Québec jusqu'à 45 % de l'impôt retenu (lignes 43800 et 454), et doit le reste à Revenu Québec, par quatre acomptes dans une situation établie quand l'impôt net du Québec dépasse 1 800 $. Le cas inverse (résident d'Ottawa, employeur à Gatineau) paie l'impôt d'un résident de l'Ontario et l'AE d'un résident de l'Ontario (par le T2204, RQAP compris), mais le RRQ au lieu du RPC ; l'impôt du Québec retenu lui est rendu par la T1. Le site montre l'écart annuel, puis la trésorerie : retenues, transfert, solde de chaque déclaration et acomptes.

## Demande au mainteneur : les documents de Revenu Québec de la phase 2

**Reçus le 2026-11-25.** Le mainteneur a téléchargé les onze PDF et les a enregistrés avec `--file` (`acquisition` : `manual-download`) ; chacun est au registre (sources `revenu-quebec-tp1-annexe-r-2025`, `-tp1-annexe-a-2025`, `-tp1-annexe-c-2025`, `-tp1-annexe-d-2025`, `-tp1-annexe-p-2025`, `-le35-2026`, `-tp1015f-2026`, `-tp1015g-2026`, `-tp10153-2026`, `-in105`, `-tp1026-2026`), sous l'identifiant de capture du tableau, daté du 2026-11-25. Éditions publiées : annexes de 2025 (2025-12), LE-35 d'octobre 2026, pour l'année 2026 (son identifiant de capture dit 2025, une capture ne se renomme pas), TP-1015.F, TP-1015.G et TP-1015.3 de janvier 2026, TP-1026 de février 2026, IN-105 de mai 2025. Aucune citation n'en est encore tirée : les tâches qui les lisent les citent.

Revenu Québec refuse l'outil de capture (complément de D4). Voici, en une seule demande pour toute la phase (2.1, 2.2, 2.3, 2.6, 2.9 et 2.11), les PDF à télécharger dans un navigateur, depuis le site de Revenu Québec, et à enregistrer avec `--file`. Le guide de la TP-1 de 2025, la TP-1 et ses annexes B et U et les grilles de calcul sont déjà dans `data/captures/` : ils ne sont pas redemandés.

Sur un Mac : `corepack` devant `pnpm`, et le PDF hors de `~/Downloads` et de `~/Documents` (macOS refuse l'accès au Terminal) ; l'identifiant prend la date du jour du téléchargement à la place de `<aaaa-mm-jj>`. Pour chaque document :

```text
corepack pnpm --dir tools/capture capture --url <URL officielle du PDF> --file <chemin du PDF> --id <aaaa-mm-jj>-revenu-quebec-<sujet>
```

| Pour | Document | Identifiant de capture | URL officielle |
|---|---|---|---|
| 2.1 à 2.3, navetteur | Annexe R de la TP-1 de 2025 (RQAP, travail hors du Québec) | `2026-11-25-revenu-quebec-tp1-annexe-r-2025` | `https://www.revenuquebec.ca/documents/fr/formulaires/tp/2025-12/TP-1.D.R%282025-12%29.pdf` |
| 2.1 à 2.3, navetteur | LE-35, Cotisation et déduction relatives au RRQ ou au RPC (édition publiée : 2026) | `2026-11-25-revenu-quebec-le35-2025` | `https://www.revenuquebec.ca/documents/fr/formulaires/le/LE-35%282026-10%29.pdf` |
| 2.2 et 2.3, cas inverse | TP-1015.F, formules de calcul des retenues à la source, en vigueur le 1er janvier 2026 | `2026-11-25-revenu-quebec-tp1015f-2026` | `https://www.revenuquebec.ca/documents/fr/formulaires/tp/TP-1015.F%282026-01%29.pdf` |
| 2.2, navetteur et cas inverse | TP-1015.G, Guide de l'employeur, retenues à la source et cotisations, de 2026 | `2026-11-25-revenu-quebec-tp1015g-2026` | `https://www.revenuquebec.ca/documents/fr/formulaires/tp/TP-1015.G%282026-01%29.pdf` |
| 2.2, navetteur | TP-1015.3, Déclaration pour la retenue d'impôt, de 2026 | `2026-11-25-revenu-quebec-tp10153-2026` | `https://www.revenuquebec.ca/documents/fr/formulaires/tp/TP-1015.3%282026-01%29.pdf` |
| 2.2, navetteur | IN-105, Les paiements d'impôt par acomptes provisionnels | `2026-11-25-revenu-quebec-in105` | `https://www.revenuquebec.ca/documents/fr/publications/in/IN-105%282025-05%29.pdf` |
| 2.2, navetteur | TP-1026, Calcul des acomptes provisionnels des particuliers, de 2026 | `2026-11-25-revenu-quebec-tp1026-2026` | `https://www.revenuquebec.ca/documents/fr/formulaires/tp/TP-1026%282026-02%29.pdf` |
| 2.9, familles | Annexe A de la TP-1 de 2025 (personnes à charge) | `2026-11-25-revenu-quebec-tp1-annexe-a-2025` | `https://www.revenuquebec.ca/documents/fr/formulaires/tp/2025-12/TP-1.D.A%282025-12%29.pdf` |
| 2.9, familles | Annexe C de la TP-1 de 2025 (crédit d'impôt pour frais de garde d'enfants) | `2026-11-25-revenu-quebec-tp1-annexe-c-2025` | `https://www.revenuquebec.ca/documents/fr/formulaires/tp/2025-12/TP-1.D.C%282025-12%29.pdf` |
| 2.11, allocations | Annexe D de la TP-1 de 2025 (crédit d'impôt pour solidarité) | `2026-11-25-revenu-quebec-tp1-annexe-d-2025` | `https://www.revenuquebec.ca/documents/fr/formulaires/tp/2025-12/TP-1.D.D%282025-12%29.pdf` |
| 2.6 et 2.11, couples et allocations | Annexe P de la TP-1 de 2025 (prime au travail) | `2026-11-25-revenu-quebec-tp1-annexe-p-2025` | `https://www.revenuquebec.ca/documents/fr/formulaires/tp/2025-12/TP-1.D.P%282025-12%29.pdf` |

Le supplément pour famille monoparentale est dans l'annexe B déjà capturée (`2026-11-24-revenu-quebec-tp1-annexe-b-2025`), et le transfert des crédits entre conjoints de 2.6 dans la TP-1 et ses grilles déjà capturées : 2.6 et 2.9 y vérifient d'abord leurs textes, et ne s'arrêtent que pour un document que cette liste a manqué. Les lettres d'interprétation de Revenu Québec, servies par les Publications du Québec, acceptent l'outil : elles sont déjà capturées.
