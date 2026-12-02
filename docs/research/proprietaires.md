# Recherche : les propriétaires des deux côtés

Écrit le 30 novembre 2026 par la tâche 5.17 de [`../product/roadmap.md`](../product/roadmap.md), après la décision du mainteneur du même jour (complément de D11) : les propriétaires entrent dans la v1. Le foyer donne le prix de la maison visée de chaque côté ; l'API en déduira l'impôt foncier et les autres frais d'un propriétaire, avec des taux cités ; l'hypothèque n'est pas comptée. Ce document établit les règles et capture leurs sources, avant toute donnée et tout code (D5). La tâche 5.18 (données) part de ses dernières sections, la tâche 5.19 (cas) de ses cas proposés, la tâche 5.20 (calcul) de la forme proposée des paramètres.

Méthode : comme [`loyers.md`](loyers.md) et [`electricite-chauffage.md`](electricite-chauffage.md), chaque règle cite sa source du registre (`data/sources.json`), le texte exact copié du `text.txt` de sa capture (`data/captures/<id>/`) et le niveau d'interprétation de D3 (1 : lue telle quelle, 2 : dérivée par un calcul simple et écrit, 3 : règle interprétée d'un texte). Dans les tableaux, les cellules séparées par des tabulations ou des points-virgules (les CSV de Statistique Canada) sont écrites ici telles que la capture les donne, les tabulations par des espaces. Tout est capturé par un agent, donc « À confirmer » jusqu'à la contre-vérification (complément de D3 du 2026-11-30 : celle de codex compte, et chaque poste paraît avec son niveau). Les chiffres qu'aucune capture ne porte (une page qui refuse l'outil, un fichier Excel) sont donnés pour éclairer la décision, avec leur adresse, et jamais proposés comme valeur citée. Les montants des exemples sont des ordres de grandeur pour la décision, pas des valeurs attendues : les cas de 5.19 les fixeront au cent.

**Décision du mainteneur du 2026-11-30** : les recommandations de la section 9, toutes, et les choix de la section 10 tels que proposés (section 10). Elle est écrite dans le « Résultat » de 5.17, dans la spec (question 5) et dans `docs/architecture.md` (complément de D11 du 2026-11-30, tâche 5.17).

## Résumé

| Question | Ce que disent les sources | Niveau |
|---|---|---|
| 1. Du prix à la valeur imposable | **Ottawa** : la valeur imposable de 2026 est celle de la SEFM au 1er janvier 2016, la réévaluation restant reportée ; aucun facteur officiel ne relie un prix de 2026 à une valeur de 2016. Un indice B (prix des logements neufs, Statistique Canada) le fait à 0,6115 ; recoupé par les évaluations de 2024 (B) et les prix médians d'octobre 2026 (C). **Gatineau** : le rôle de 2024 à 2026 (marché du 1er juillet 2022) et son facteur comparatif de 2026, 1,02, publié par le MAMH : valeur au rôle = prix / 1,02 | Gatineau A, 2 ; Ottawa D, 3 |
| 2. Les taux de 2026 | **Ottawa** : taux scolaire de l'Ontario 0,153 % (A) ; les taux municipaux par secteur (ville entière, police, incendie, transport en commun) ne sont que sur `ottawa.ca`, qui refuse l'outil : téléchargement du mainteneur, sinon le taux implicite de la maison moyenne du budget (4 593 $ sur 415 000 $). **Gatineau** : depuis 2024, un taux résidentiel par unité de voisinage (1 092 taux de 1,613 $ à 7,544 $ par 1 000 $) ; le taux de base est de 5,224 $, plus 1,417 $ pour la STO et 0,830 $ pour la dette. **Taxe scolaire du Québec** : 0,08423 $ par 100 $ en 2025-2026, 0,07899 $ en 2026-2027, sur la valeur uniformisée au-delà de 25 000 $, par année scolaire | A, 1 (Gatineau : le taux de base pour toute maison, 3) |
| 3. Eau, égouts, ordures | **Ottawa** : ordures sur le compte d'impôt (267 $) ; eau, eaux usées et eaux pluviales sur une facture à part, fixe (au jour) et selon la consommation (quatre paliers), nouveaux tarifs au 1er avril. **Gatineau** : matières résiduelles 178,83 $ par logement ; l'eau et l'égout sont dans la taxe générale (un crédit si la maison n'est pas raccordée), sans compteur pour une maison | A, 1 ; la consommation d'eau à Ottawa, B puis D |
| 4. L'achat, une fois | **Ottawa** : droits de cession de l'Ontario (0,5 % à 2,5 %), remboursement d'au plus 4 000 $ à l'acheteur d'un premier logement, aucun droit municipal hors de Toronto. **Gatineau** : droits de mutation (0,5 %, 1 %, 1,5 %, puis 3 % au-delà de 500 000 $ depuis le 25 février 2026), aucune exemption d'un premier acheteur, mais un crédit d'impôt remboursable du Québec de 2026 qui en rend jusqu'à 5 875 $ (annoncé). Crédits non remboursables : 1 400 $ au fédéral (des deux côtés) et 1 400 $ au Québec | A, 1 (le crédit remboursable du Québec, annoncé : 3) |
| 5. L'énergie d'une maison | RNCan, maisons unifamiliales de 2023 : 101,93 GJ par ménage en Ontario, 109,31 GJ au Québec, par utilisation finale. Le gaz naturel l'emporte en Ontario (61,3 % de l'énergie), l'électricité au Québec (70,9 %). Les tarifs de 3.3 servent tels quels | B, 2 |
| 6. L'assurance habitation | Aucune prime moyenne d'un propriétaire par province publiée par un organisme public ; l'EDM de 2023 donne une dépense moyenne par ménage, tous ménages (Ontario 1 047 $, Québec 806 $), le BAC une prime du Québec de 2022 (1 301 $, C) | B, ou D |
| 7. Ce que la propriété change ailleurs | **CIOCEIF** : le coût d'habitation d'un propriétaire est l'impôt foncier payé (municipal et scolaire), au lieu de 20 % du loyer. **Crédit pour solidarité** : la composante logement est la même pour un propriétaire. Rien d'autre pour un foyer d'âge actif | A, 1 |
| 8. Le prix d'une maison | Aucune source publique d'un prix par quartier des deux côtés : médianes trimestrielles de Centris par secteur de Gatineau (C), médiane et indice de la ville d'Ottawa de l'OREB (C), évaluations de 2024 d'Ottawa (B, niveau de 2016) | C |
| 9. Recommandation | Section 9 ; décisions attendues en section 10 | |

## 1. Du prix à la valeur imposable

### Ottawa : l'évaluation de la SEFM au 1er janvier 2016

L'impôt foncier de 2026 se calcule sur la valeur imposable de la Société d'évaluation foncière des municipalités (SEFM), qui reste celle du 1er janvier 2016 :

> « Les évaluations foncières pour l’année d’imposition foncière 2026 resteront fondées sur les valeurs du 1er janvier 2016, qui sont entièrement appliquées progressivement. »
> (`mpac-avis-evaluation-2026-exemple`, capture `2026-11-30-mpac-avis-evaluation-2026-exemple`, page 1, encadré ; un avis d'exemple)

> « Votre municipalité utilisera votre évaluation pour calculer vos impôts fonciers pour 2026. »
> (même capture)

> « La date d’évaluation fixée pour 2027 demeure le 1er janvier 2016, soit la fin du dernier cycle d’évaluation. »
> « L’évaluation de 2026 correspond au prix de vente de la propriété le 1er janvier 2016 »
> « Considérez-la comme le prix de la propriété à cette date. »
> (`mpac-avis-notifications`, capture `2026-11-30-mpac-avis-evaluation-2016`, section « Avis d’évaluation foncière »)

> « Ainsi, le report de la réévaluation reste en vigueur pour l’ensemble de la province, par souci de stabilité dans la vie des contribuables. »
> (`ontario-expose-automne-2026-annexe`, capture `2026-11-30-ontario-perspectives-automne-2026-report-reevaluation`, section « Offrir de la stabilité au moment de l’évaluation foncière »)

> « La valeur foncière moyenne des propriétés est fondée sur l’évaluation de 2016 de la Société d’évaluation foncière des municipalités (SEFM). »
> « La réévaluation de 2020 prévue dans le cycle d’évaluation de la SEFM a été retardée en raison de la pandémie et elle demeure reportée par le gouvernement provincial sans date certaine de reprise. »
> (`ottawa-budget-provisoire-2026`, capture `2026-11-30-ottawa-budget-2026-maison-moyenne`, page 24)

**Aucun facteur officiel** ne relie un prix de 2026 à une valeur de 2016 : ni la SEFM, ni la Ville, ni la Province n'en publient. Le passage demande donc une estimation (D), de l'une de ces formes :

**(a) Un indice des prix, de janvier 2016 au mois le plus récent.** L'indice B qui couvre Ottawa et répond à l'outil est l'Indice des prix des logements neufs de Statistique Canada, partie ontarienne de la RMR, maison et terrain :

> « "2016-01";"Ottawa-Gatineau, partie Ontario, Ontario/Québec";"2011S050335505";"Total (maison et terrain)";"Indice, 201612=100";"347";"unités";"0";"v111955493";"18.1";"99.0";"";"";"";"1" »
> « "2026-10";"Ottawa-Gatineau, partie Ontario, Ontario/Québec";"2011S050335505";"Total (maison et terrain)";"Indice, 201612=100";"347";"unités";"0";"v111955493";"18.1";"161.9";"";"";"";"1" »
> (`statcan-ipln`, capture `2026-11-30-statcan-ipln-ottawa-gatineau`, tableau 18-10-0205-01)

Valeur imposable = prix × 99,0 / 161,9 = prix × 0,6115. L'indice mesure le prix des maisons **neuves** de qualité constante, pas la revente ; il reste la seule mesure publique qui couvre les deux dates. L'indice MLS de l'ACI (C) pour la maison unifamiliale d'Ottawa (153,0 en janvier 2016, 281,4 en octobre 2026, soit 0,5437) n'est publié qu'en fichiers Excel, que l'outil ne lit pas : non capturé. L'indice de prix des propriétés résidentielles de Statistique Canada (18-10-0169) s'est arrêté en 2021 ; celui de Teranet n'est servi que derrière un formulaire.

**Le recoupement (B et C)**, qui soutient (a) : le Programme de la statistique du logement donne l'évaluation de 2024 des maisons individuelles d'Ottawa occupées par leur propriétaire, au niveau de 2016 :

> « "coordinate":"904.2.1.2.1.5.0.0.0.0","vectorId":1756193817,"vectorDataPoint":[{"refPer":"2024-01-01","refPer2":"","refPerRaw":"2024-01-01","refPerRaw2":"","value":446000.0 »
> « "coordinate":"904.2.1.2.1.4.0.0.0.0","vectorId":1756193816,"vectorDataPoint":[{"refPer":"2024-01-01","refPer2":"","refPerRaw":"2024-01-01","refPerRaw2":"","value":490000.0 »
> (`statcan-pslc-proprietes-residentielles`, capture `2026-11-30-statcan-pslc-ottawa-maisons-evaluation-2024`, tableau 46-10-0093-01 par ses vecteurs : 904, la Ville d'Ottawa ; 2, maison individuelle non attenante ; 2, occupée par le propriétaire ; 5, valeur médiane de l'évaluation, 4, valeur moyenne)

et l'OREB, le prix médian et moyen des maisons unifamiliales vendues en octobre 2026 :

> « Median Price $749,950 -2.4% -0.7% -0.0% 0.7% 47.2% 87.5% »
> « Average Price $823,204 -3.8% 2.3% 1.4% 4.3% 50.8% 87.4% »
> (`oreb-marche-octobre-2026`, capture `2026-11-30-oreb-marche-octobre-2026`, retirée du dépôt le 2026-12-02, « MLS® Single Family Market Activity », octobre 2026)

Médiane : 446 000 / 749 950 = 0,5947 ; moyenne : 490 000 / 823 204 = 0,5952. L'indice (a) donne 0,6115, soit une valeur imposable plus haute de 2,8 % que le rapport des médianes : il surestime un peu l'impôt d'une maison revendue. **(b) Ce rapport lui-même** (0,595, B et C, interprétation 3) serait plus proche de la revente, mais il compare un parc de 2024 à des ventes d'un mois, et lit une source C.

**(c) La valeur imposable demandée au foyer**, que l'annonce d'une maison donne souvent : exacte pour la maison visée, mais un champ de plus, que le foyer ne connaît pas toujours, et le site devrait dire où la trouver. Elle ne vaut que pour Ottawa : à Gatineau, le prix suffit (plus bas).

### Gatineau : le rôle de 2024 à 2026 et son facteur comparatif

Le rôle en vigueur en 2026 est la troisième année du rôle triennal de 2024 à 2026 ; le nouveau rôle, au marché du 1er juillet 2025, entre en vigueur en 2027 :

> « Le nouveau rôle d’évaluation foncière de Gatineau est maintenant disponible. Il entrera en vigueur le 1er janvier 2027 et sera valide jusqu’au 31 décembre 2029. »
> « La valeur de votre propriété y est établie selon les conditions du marché immobilier au 1er juillet 2025, la date de référence pour ce rôle. »
> « C’est la valeur totale de la propriété qui sert de base au calcul des taxes municipales. »
> (`gatineau-evaluation-fonciere`, capture `2026-11-30-gatineau-evaluation-fonciere`)

> « l’évaluatrice ou l’évaluateur tient compte des conditions du marché immobilier telles qu’elles existaient dix-huit mois avant l’entrée en vigueur du rôle d’évaluation, laquelle a toujours lieu un 1er janvier. »
> (`mamh-evaluation-fonciere-propriete`, capture `2026-11-30-mamh-evaluation-fonciere-propriete-page-7`, page 7)

Le rôle de 2024 est donc au marché du 1er juillet 2022 (interprétation 2 : dix-huit mois avant le 1er janvier 2024). Le facteur comparatif, publié par le MAMH pour chaque rôle et chaque exercice, ramène la valeur au rôle à la valeur marchande :

> « Le facteur comparatif permet de ramener sur une base comparable les évaluations qui proviennent de rôles différents. Le résultat obtenu de la multiplication de la valeur au rôle par le facteur comparatif constitue l'évaluation foncière uniformisée. »
> (`quebec-proportions-medianes-a-propos`, capture `2026-11-30-quebec-proportions-medianes-a-propos`)

> « CodeGeo,AnneeExercice,NomMunicipalite,DescriptionAbregeeDesignation,ProportionMediane,FacteurComparatif,Triennal »
> « 81017,2026,Gatineau,V,98.00,1.02,3 »
> (`mamh-proportions-medianes`, capture `2026-11-30-mamh-proportions-medianes`, fichier de données de l'outil « Trouver la proportion médiane d'un rôle d'évaluation », ligne de Gatineau pour l'exercice 2026)

> « Il permet d'ajuster la valeur au rôle d'évaluation afin de refléter le plus possible la valeur marchande au moment du transfert. »
> « 1,02 pour 2026 »
> (`gatineau-droits-mutation`, capture `2026-11-30-gatineau-droits-mutation-2026`, section « Facteur comparatif »)

**Valeur au rôle = prix / 1,02** (A, interprétation 2), en supposant que le prix donné est la valeur marchande : la proportion médiane de 98 % dit que, à Gatineau, une maison vendue en 2026 est inscrite au rôle, au milieu de la distribution, à 98 % de son prix.

### Ce que chaque choix coûte en confiance

| Choix | Ottawa | Gatineau | Niveau affiché |
|---|---|---|---|
| Un facteur publié | aucun n'existe | le facteur comparatif, A, 2 | Gatineau : « Officiel » une fois contre-vérifié |
| L'indice B, en estimation D | (a), D, 3 | sans objet | « Estimation » |
| Le rapport des médianes | (b), D, 3, sur une source C | sans objet | « Estimation » |
| La valeur demandée au foyer | (c), sans citation | inutile | la valeur du foyer, dite dans l'hypothèse |

## 2. Les taux de l'impôt foncier de 2026

### Ottawa : les taux municipaux et le taux scolaire

Le compte d'impôt foncier d'Ottawa multiplie la valeur imposable par les taux municipaux du Conseil et le taux scolaire de la Province, puis ajoute les frais des déchets solides :

> « Les montants sont calculés en fonction de ce qui suit : • la valeur d’évaluation établie par la SÉFM • taux d’imposition municipaux fixés par le Conseil municipal; • les taux d’imposition scolaires établis par la Province. »
> « Les factures finales sont émises en mai et doivent être acquittées au plus tard le 18 juin 2026. »
> (`ottawa-facture-finale-impots-fonciers-2026`, capture `2026-11-30-ottawa-facture-finale-impots-fonciers-2026`)

**Le taux scolaire** (A, 1) :

> « 1. (1) Pour 2026, le taux des impôts scolaires applicable aux biens résidentiels est prescrit comme étant égal à 0,153 % de la valeur imposable du bien. »
> (`ontario-reglement-400-98`, capture `2026-11-30-ontario-taux-scolaires-reglement-400-98`, article 1, version du 1er janvier 2026)

**Les taux municipaux** (le taux de la ville entière, de la police, du service d'incendie selon le secteur et du transport en commun selon la zone urbaine ou rurale A ou B, plus l'office de protection de la nature) sont dans le règlement de 2026 de la Ville, publié sur `ottawa.ca` et dans le rapport « 2026 Tax Policy and Other Revenue Matters » du Conseil (`pub-ottawa.escribemeetings.com`) : les deux répondent HTTP 403 à l'outil, en Chromium comme en `--http`. `documents.ottawa.ca`, qui sert l'outil, n'en a pas le tableau. Des calculateurs privés donnent, pour la zone urbaine, environ 0,593 % (ville entière), 0,181 % (police), 0,095 % (incendie), 0,242 % (transport en commun) et 0,008 % (protection de la nature), soit 1,12 % : non capturés, jamais proposés comme valeur.

Ce que la Ville publie dans un document qui répond, la maison urbaine moyenne de son budget provisoire :

> « Imposition en 2026 4 593 $ 3 690 $ 3 487 $ 9 794 $ »
> (`ottawa-budget-provisoire-2026`, capture `2026-11-30-ottawa-budget-2026-maison-moyenne`, page 24, tableau 1 : maison en zone urbaine, en zone rurale A, en zone rurale B, propriété commerciale, chacune d'une « Évaluation moyenne » de 415 000 $, la commerciale de 460 000 $)

4 593 / 415 000 = 1,1067 % (interprétation 2), le taux municipal urbain implicite, sans la part scolaire (0,153 % de 415 000 $ ferait 635 $ de plus, que le tableau ne compte pas : c'est la part de la Ville, interprétation 3). C'est le budget **provisoire** (« Budget provisoire de 2026 », pied de la page 24) ; aucun document capturé ne redonne ce tableau dans la version adoptée du budget.

**Ce qui change selon le lieu** : le transport en commun (zone urbaine, zones rurales A et B, notes 1 et 2 du tableau) et le service d'incendie. Les quartiers des loyers (3.2) et les foyers des cas sont dans la zone urbaine ; la recommandation est de n'offrir que les taux urbains, l'hypothèse le disant.

**Le niveau de confiance** : les taux du règlement, une fois téléchargés par le mainteneur (complément de D4 du 2026-11-30, section 11), seraient A, 1 ; le taux implicite du budget, A, 2, mais sur un budget provisoire et une maison moyenne.

### Gatineau : un taux par unité de voisinage, le taux de base et les taxes spéciales

Le règlement de taxation de 2026 (règlement numéro 994-2025) :

> « 1. Le taux de base est fixé à 5,224 $ par 1 000 $ d’évaluation. »
> (`gatineau-reglement-994-2025`, capture `2026-11-30-gatineau-reglement-994-2025-page-2`, article 1)

> « Les taux de taxe sont déterminés selon l’unité de voisinage. Une unité de voisinage est un ensemble de propriétés avoisinantes, dans un environnement similaire, ayant des caractéristiques homogènes. »
> (capture `2026-11-30-gatineau-reglement-994-2025-page-3`, article 7, la taxe foncière générale résidentielle « aux taux prévus à l’annexe I »)

> « 11. La taxe foncière spéciale pour défrayer le coût de la contribution de la Ville au déficit d’exploitation de la Société de transport de l’Outaouais pour le transport en commun au taux de 1,417 $ par 1 000 $ d’évaluation est imposée et prélevée sur tous les immeubles imposables inscrits au rôle d’évaluation en vigueur de la Ville de Gatineau. »
> « 12. La taxe foncière spéciale de la Ville de Gatineau pour défrayer le coût du service de la dette au taux de 0,830 $ par 1 000 $ d’évaluation est imposée et prélevée sur tous les immeubles imposables inscrits au rôle d’évaluation en vigueur de la Ville de Gatineau. »
> (même capture, articles 11 et 12)

> « Taxe générale résidentielle – »
> (capture `2026-11-30-gatineau-reglement-994-2025-page-8`, annexe I, « Taux des unités de voisinage par 1 000$ d’évaluation », pages 8 à 13)

> « G611 1,613 GD50 6,499 GJ41 4,609 »
> (capture `2026-11-30-gatineau-reglement-994-2025-page-10`, une ligne de l'annexe I : trois unités et leur taux, de 1,613 $ pour G611, le plus bas, à 7,544 $, le plus haut, qu'ont plusieurs dizaines d'unités)

Les 1 092 taux de l'annexe I vont de 1,613 $ à 7,544 $ ; leur médiane non pondérée est de 5,231 $ (relevée par l'agent sur les six pages, interprétation 2, pour éclairer la décision), proche du taux de base. Le règlement ajoute, selon le secteur de l'ancienne ville, des taxes de quelques cents par 1 000 $ et des compensations de quelques dollars (ex-Hull 0,036 $, ex-Buckingham 0,018 $ par 1 000 $ ; ex-Aylmer 6,42 $, ex-Gatineau 9,53 $ par logement, article 15, capture `2026-11-30-gatineau-reglement-994-2025-page-4`), moins de 30 $ par an pour une maison de 750 000 $.

Le compte de 2026 se paie en quatre versements, du 18 mars au 13 novembre 2026 :

> « La facture de taxes municipales 2026 a été envoyée par la poste en février 2026. »
> (`gatineau-taxes-municipales`, capture `2026-11-30-gatineau-taxes-municipales`)

**Ce qu'aucune unité de voisinage ne donne au foyer** : il ne connaît pas l'unité de la maison visée, et le site ne pourrait la lui demander qu'avec une carte des 1 092 unités, qu'aucune source capturée ne donne. La recommandation : **le taux de base** (5,224 $, A, interprétation 3, la justification disant que c'est le taux de référence du règlement, proche de la médiane des unités), plus les deux taxes spéciales (1,417 $ et 0,830 $), soit 7,471 $ par 1 000 $ de valeur au rôle, sans les taxes de secteur ; l'hypothèse du poste dit que le taux réel dépend de l'unité de voisinage, de 1,613 $ à 7,544 $.

### La taxe scolaire du Québec

Un taux unique pour tout le Québec, fixé par le gouvernement pour chaque année scolaire, sur la valeur uniformisée au-delà de 25 000 $ :

> « 303. Une taxe scolaire est imposée pour chaque année scolaire sur tout immeuble imposable. »
> « Cette taxe est imposée sur la valeur de l’évaluation uniformisée ajustée de l’immeuble qui excède 25 000 $. »
> (`quebec-loi-2019-c5`, capture `2026-11-30-quebec-loi-2019-c5-page-5`, Loi visant l'instauration d'un taux unique de taxation scolaire, article 4, nouvel article 303 de la Loi sur l'instruction publique)

> « Le taux en vigueur pour 2026-2027 est de 0,07899 $ (taux 2025-2026 : 0,08423 $) pour chaque 100 $ d’évaluation uniformisée. Ce taux est fixé par le gouvernement du Québec. »
> (`cssps-feuillet-taxe-scolaire-2026-2027`, capture `2026-11-30-cssps-feuillet-taxe-scolaire-2026-2027`)

> « La période couverte par ce compte de taxe correspond à une année scolaire qui débute le 1er juillet pour se terminer le 30 juin de l’année suivante. »
> « Taux de taxe 2026-2027 : 0,07899 $ / 100 $ d'évaluation foncière »
> (`cssd-taxe-scolaire`, capture `2026-11-30-cssd-taxe-scolaire` : le centre de services scolaire des Draveurs, l'est de Gatineau)

> « recevront leur facture de taxe scolaire pour l’exercice débutant le 1er juillet 2026 et se terminant le 30 juin 2027. »
> (`csspo-avis-taxe-scolaire-2026-2027`, capture `2026-11-30-csspo-avis-taxe-scolaire-2026-2027` : le centre de services scolaire des Portages-de-l'Outaouais, Hull et Aylmer)

**Une année civile** compte la moitié de chaque année scolaire : janvier à juin au taux de 2025-2026, juillet à décembre à celui de 2026-2027 (interprétation 2, deux périodes d'effet comme les tarifs de 3.3).

**La valeur uniformisée d'une année scolaire** : le MAMH écrit que la taxe scolaire suit le facteur de la première année du cycle triennal :

> « à l’émission de l'avis d'évaluation et du compte de taxes scolaires; »
> (`quebec-proportions-medianes-a-propos`, même capture, sous « Pour la première année du cycle triennal »)

Pour le rôle de 2024 à 2026, ce facteur est de 1,00 (« 1,00 pour 2024 », page de Gatineau, plus haut). La recommandation : la valeur au rôle (prix / 1,02) multipliée par 1,00 (interprétation 3), sans l'étalement de la variation que la loi permet, l'hypothèse le disant.

## 3. L'eau, les égouts, les ordures

### Ottawa : les ordures sur le compte d'impôt, l'eau sur une facture à part

> « L’impôt foncier comprend des frais pour les déchets solides : 267 $/année pour les déchets ménagers en bordure de rue et 184 $/année pour les propriétés à logements multiples. »
> (`ottawa-facture-finale-impots-fonciers-2026`, même capture)

> « Résidences unifamiliales 145,00 243,00 267,00 9,9 % 84,1 % 1 janv. 2026 »
> (`ottawa-budget-adopte-2026`, capture `2026-11-30-ottawa-budget-adopte-2026-dechets-solides`, page 212, « Services des déchets solides – Frais d'utilisation », colonnes 2024, 2025, 2026)

L'eau, les eaux usées et les eaux pluviales sont sur la facture des services d'eau, à des tarifs qui changent le 1er avril. Le budget adopté donne ceux de 2025 et de 2026, soit toute l'année 2026 (janvier à mars aux tarifs de 2025, avril à décembre à ceux de 2026) :

> « 0 - 6 m3 0,92 0,94 0,96 2,7% 4,8% 1 avr. 2026 »
> « >6 - 25 m3 1,83 1,86 1,91 2,7% 4,8% 1 avr. 2026 »
> « >25 - 180 m3 2,01 2,05 2,10 2,7% 4,8% 1 avr. 2026 »
> « >180 m3 2,24 2,29 2,35 2,7% 4,8% 1 avr. 2026 »
> « 15 mm 0,37 0,375 0,385 2,7% 4,8% 1 avr. 2026 »
> « 15 mm 52,63 54,21 55,67 2,7% 5,8% 1 avr. 2026 »
> (`ottawa-budget-adopte-2026`, capture `2026-11-30-ottawa-budget-adopte-2026-eau-potable`, page 175 : le tarif variable par m³, le tarif quotidien fixe d'un compteur de 15 mm et les redevances d'eau pour les incendies, colonnes 2024, 2025, 2026)

> « 0 - 6 m3 0,86 0,88 0,92 4,9% 8,0% 1 avr. 2026 »
> « >6 - 25 m3 1,71 1,76 1,85 4,9% 8,0% 1 avr. 2026 »
> « >25 - 180 m3 1,88 1,94 2,03 4,9% 8,0% 1 avr. 2026 »
> « >180 m3 2,12 2,18 2,29 4,9% 8,0% 1 avr. 2026 »
> « 15 mm 0,33 0,337 0,354 4,9% 8,0% 1 avr. 2026 »
> (capture `2026-11-30-ottawa-budget-adopte-2026-eaux-usees`, page 181 : le supplément d'égout)

> « Maison individuelle/maison jumelée urbaine 209,91 235,10 252,97 7,6 % 20,5 % 1 avr. 2026 »
> (capture `2026-11-30-ottawa-budget-adopte-2026-eaux-pluviales`, page 187 : les eaux pluviales d'une maison raccordée)

> « Les redevances résidentielles fixes annuelles sont énumérées ci-dessous. Elles seront calculées au prorata sur votre facture des services d’eau en fonction du nombre de jours facturés. »
> « 15 mm 140,45 $ 129,21 $ 55,67 $ »
> (`ottawa-redevances-eau-2026`, capture `2026-11-30-ottawa-redevances-eau-2026`, encart de la facture d'eau du 1er avril 2026)

**Ce qui manque** : la période des paliers (les 6 premiers m³ de quoi ?). La page de la Ville (`ottawa.ca/facturedeau`) le dirait (par période de facturation de 30 jours, selon des extraits de recherche), mais `ottawa.ca` refuse l'outil : téléchargement du mainteneur (section 11). Et la consommation d'une maison, que la Ville ne publie dans aucun document capturé. La mesure B la plus proche, l'utilisation résidentielle quotidienne par personne de l'Ontario en 2024 :

> « "2024";"Ontario";"2021A000235";"Utilisation quotidienne moyenne à des fins résidentielles par habitant de la population desservie";"Litres par personne par jour";"318";"unités";"0";"v91504449";"7.8";"184";"A";"";"";"0" »
> (`statcan-utilisation-eau-potable`, capture `2026-11-30-statcan-utilisation-eau-potable-2024`, tableau 38-10-0271-01, Enquête sur les usines de traitement de l'eau potable)

Une estimation D : 184 litres par personne et par jour, multipliés par les personnes du foyer et les jours de l'année (pour trois personnes, 201,5 m³ par an, 16,8 m³ par mois), répartis au mois. Pour une maison de trois personnes, la facture d'eau de 2026 serait d'environ 1 190 $ (570 $ de frais fixes, eaux pluviales comprises, et 620 $ de consommation, aux paliers comptés par mois).

### Gatineau : les matières résiduelles par logement, l'eau dans la taxe générale

> « 16. Une compensation annuelle de 178,83 $ pour chaque local ou unité de logement et de 59,61 $ pour chaque chambre locative, bénéficiant des services de gestion des matières résiduelles, est imposée et prélevée sur tous les immeubles imposables inscrits au rôle d’évaluation en vigueur de la Ville de Gatineau pour pourvoir au paiement des dépenses reliées à la gestion des matières résiduelles résidentielles. »
> (`gatineau-reglement-994-2025`, capture `2026-11-30-gatineau-reglement-994-2025-page-5`, article 16)

> « 13. Un crédit au taux de 0,386 $ par 1 000 $ d’évaluation est alloué à tous les immeubles imposables visés aux articles 2 à 8 n’étant pas raccordés au service d’aqueduc. »
> (capture `2026-11-30-gatineau-reglement-994-2025-page-3`, article 13 ; l'article 14, page 4, fait de même pour l'égout, 0,523 $)

> « 18. Une compensation pour l’eau, au taux de 0,983 $ par mètre cube pour toute consommation annuelle excédant 300 mètres cubes par compteur »
> (capture `2026-11-30-gatineau-reglement-994-2025-page-5`, article 18, pour les seuls immeubles dont la consommation est mesurée par compteur)

L'eau et l'égout d'une maison raccordée sont payés par la taxe foncière générale, puisqu'une maison qui ne l'est pas a un crédit (interprétation 3) ; une maison sans compteur ne paie rien de plus. La piscine ajoute 80 $ (article 19), hors du foyer type.

### Pour comparer des choses comparables

À Gatineau, l'impôt foncier paie l'eau ; à Ottawa, une facture à part. Ne compter que l'impôt foncier avantagerait Ottawa d'environ 1 200 $ par an. La recommandation : **le poste du propriétaire compte l'eau, les égouts et les ordures des deux côtés**, l'impôt foncier et la facture d'eau d'Ottawa, la taxe générale et la compensation des matières résiduelles de Gatineau.

**Ce que le locataire paie déjà** : aucune source capturée ne dit ce que comprend le loyer de la SCHL (3.1 ne relève que le chauffage). L'eau d'un appartement est en général dans le loyer, mais rien ne le cite : le poste « Loyer » n'en dit rien de plus.

### Ce que mesure l'Enquête sur les dépenses des ménages

Pour situer les ordres de grandeur, la dépense moyenne de 2023, par ménage, **tous ménages compris** (les locataires y comptent pour zéro) :

> « "2023";"Ontario";"2016A000235";"Dépense moyenne par ménage";"Taxes foncières et scolaires pour logement appartenant à l'occupant";"Dollars";"81";"unités";"0";"v64471030";"8.1.60";"2913";"";"";"";"0" »
> « "2023";"Ontario";"2016A000235";"Dépense moyenne par ménage";"Services d'aqueduc et d'égouts pour le logement principal";"Dollars";"81";"unités";"0";"v64471039";"8.1.69";"697";"";"";"";"0" »
> « "2023";"Québec";"2016A000224";"Dépense moyenne par ménage";"Services d'aqueduc et d'égouts pour le logement principal";"Dollars";"81";"unités";"0";"v64470766";"7.1.69";"52";"";"";"";"0" »
> (`statcan-edm-provinces-2023`, capture `2026-11-30-statcan-edm-provinces-proprietaires-2023`, tableau 11-10-0222-01)

697 $ en Ontario contre 52 $ au Québec : l'eau facturée à part en Ontario, comprise dans la taxe au Québec, comme à Ottawa et à Gatineau.

## 4. Ce que l'achat coûte une seule fois

### Ottawa : les droits de cession immobilière de l'Ontario

> « Jusqu'à 55 000 $ inclusivement : 0,5 % »
> « Plus de 55 000 $ à 250 000 $ inclusivement : 1 % »
> « Plus de 250 000 $ à 400 000 $ inclusivement : 1,5 % »
> « Montant supérieur à 400 000 $ : 2 % »
> « Montant supérieur à 2 000 000 $ lorsque le bien‑fonds comporte une ou deux habitations unifamilales : 2,5 % »
> « Total des droits de cession immobilière = 4 475 $. »
> (`ontario-calcul-droits-cession-immobiliere`, capture `2026-11-30-ontario-calcul-droits-cession-immobiliere`, sections « Taux des droits » et l'exemple d'une contrepartie de 400 000 $)

Le remboursement à l'acheteur d'un premier logement :

> « Dès le 1er janvier 2017, les acheteurs d'un premier logement admissibles n'auront pas à acquitter de droits de cession immobilière sur la première tranche de 368 000 $ de la valeur de la contrepartie des logements reconnus. Les acheteurs d'un premier logement dont la valeur est supérieure à 368 000 $ recevront le remboursement maximal de 4 000 $. »
> « Dès le 1er janvier 2017, l'admissibilité au programme de remboursement pour les acheteurs d'un premier logement est limitée aux citoyens canadiens et aux résidents permanents du Canada. »
> « L'acheteur doit occuper le logement à titre de résidence principale dans les neuf mois qui suivent la date de la cession. »
> (`ontario-remboursement-droits-cession-premier-logement`, capture `2026-11-30-ontario-remboursement-premier-logement`)

Le remboursement demande que l'acheteur n'ait jamais été propriétaire d'un logement, où que ce soit dans le monde (même page) : un nouvel arrivant qui a possédé une maison à l'étranger n'y a pas droit.

**Aucun droit municipal à Ottawa** : la page de l'Ontario ne nomme que celui de Toronto (interprétation 3) :

> « Si vous achetez un bien‑fonds à Toronto, vous pourriez également devoir payer les droits de cession immobilière municipaux imposés par la Ville de Toronto. »
> (`ontario-droits-cession-immobiliere`, capture `2026-11-30-ontario-droits-cession-immobiliere`)

### Gatineau : les droits de mutation (« taxe de bienvenue »)

> « Le ou les acquéreurs d'un immeuble sont tenus solidairement au paiement de ce droit en un seul versement dans les 30 jours suivant la facturation. »
> « la valeur de l'immeuble au rôle d'évaluation au moment du transfert multipliée par le facteur comparatif déterminé pour l'année au cours de laquelle le transfert est effectué. »
> (`gatineau-droits-mutation`, capture `2026-11-30-gatineau-droits-mutation-2026` : la base est la plus élevée du prix, du montant de l'acte et de cette valeur)

Gatineau a changé ses tranches au 25 février 2026 :

> « Qui excède 315 000 $ et sans excéder 750 000 $ 1,5 % Qui excède 750 000 $ et sans excéder 1 000 000 $ 2,5 % Qui excède 1 000 000 $ 3,0 % »
> (même capture, « Tranches de la base d'imposition 2026 (du 1er janvier au 24 février) »)

> « Qui n'excède pas 62 900 $ 0,5 % Qui excède 62 900 $ et sans excéder 315 000 $ 1,0 % Qui excède 315 000 $ et sans excéder 500 000 $ 1,5 % Qui excède 500 000 $ 3,0 % »
> (même capture, « Tranches de la base d'imposition 2026 (du 25 février au 31 décembre) »)

> « Droits de mutation 6 403,50$ 6 360,50$ 7 110,50$ »
> (même capture, « Exemple – Droits de mutation pour l'achat d'une propriété existante de 550 000 $ », colonnes 2025, 2026 jusqu'au 24 février, 2026 depuis le 25 février)

La loi du Québec fixe les trois premières tranches, indexées chaque année, et permet à la municipalité un taux d'au plus 3 % au-delà de 500 000 $ :

> « Une municipalité peut, par règlement, fixer un taux supérieur sur toute tranche supérieure à 500 000 $. Un tel taux ne peut toutefois excéder 3 %, sauf dans le cas de la Ville de Montréal qui peut fixer un taux supérieur. »
> « Le droit de mutation doit être versé à la municipalité avant le 31e jour suivant l’envoi du compte par la municipalité, à défaut de quoi les intérêts commencent à courir. »
> (`quebec-droits-mutations-immobilieres`, capture `2026-11-30-quebec-droits-mutations-immobilieres`)

> « les montants applicables en vertu du premier alinéa de l’article 2 de la Loi concernant les droits sur les mutations immobilières passent respectivement de 62 900 $ à 64 400 $ et de 315 000 $ à 322 600 $. »
> (`quebec-tranches-droits-mutation-2027`, capture `2026-11-30-quebec-tranches-droits-mutation-2027`, les tranches de 2027)

**Aucune exemption d'un premier acheteur** : la page du Québec n'en nomme aucune (les exemptions visent les transferts entre proches et une base de moins de 5 000 $). Mais le Québec a annoncé en 2026 un crédit d'impôt remboursable qui rend une partie des droits payés pour une première habitation :

> « un nouveau crédit d’impôt remboursable pour l’accès à la propriété sera instauré à compter de l’année d’imposition 2026. »
> (`finances-quebec-bulletin-2026-2`, capture `2026-11-30-finances-quebec-bulletin-2026-2-page-1`, page 1)

> « Le montant du crédit d’impôt remboursable pour l’accès à la propriété permettra de rembourser jusqu’à 5 875 $ au titre du droit de mutation payé à une municipalité sur le transfert d’un immeuble qui constitue une habitation admissible. »
> « le crédit d’impôt remboursable sera réduit d’un montant correspondant à 2,35 % de l’excédent de la base d’imposition du droit de mutation sur 750 000 $, de sorte que le crédit d’impôt aura une valeur nulle dès que la base d’imposition sera d’au moins 1 million de dollars. »
> (capture `2026-11-30-finances-quebec-bulletin-2026-2-page-3`, page 3 : 100 % des premiers 5 000 $ de droits et 25 % des 3 500 $ suivants)

C'est une mesure annoncée par un bulletin du ministère des Finances le 17 avril 2026 ; sa loi n'a pas été trouvée (Revenu Québec et LégisQuébec refusent l'outil) : interprétation 3, « À confirmer » tant qu'elle n'est pas adoptée.

### Les crédits d'impôt d'un premier achat

**Fédéral** (les deux côtés) : 10 000 $ au taux de base, soit 1 400 $ en 2026 (le taux de 14 % de `federal/income-tax.json`) :

> « (3) Est déductible dans le calcul de l’impôt à payer par un particulier en vertu de la présente partie pour une année d’imposition au cours de laquelle une habitation admissible relative au particulier est acquise le produit de 10 000 $ par le taux de base pour l’année. »
> (`justice-lir-article-118-05`, capture `2026-11-30-justice-lir-article-118-05`)

> « Vous n'avez pas habité dans une autre habitation au Canada ou à l'étranger que vous (ou votre époux ou conjoint de fait) possédiez l'année de l'acquisition ou au cours de l'une des quatre années précédentes (acheteur d'une première habitation), sauf si vous êtes une personne handicapée. »
> (`cra-ligne-31270`, capture `2026-11-30-cra-ligne-31270` ; la page vise encore l'année 2025)

**Québec** : 1 400 $, non remboursable :

> « Pour une habitation admissible acquise depuis le 1er janvier 2022, ce crédit d’impôt est égal à 1 500 $ pour l’année d’imposition 2022 et à 1 400 $ à compter de 2023, soit le produit obtenu en multipliant 10 000 $ par le taux applicable à la première tranche de revenu imposable de la table d’impôt des particuliers pour l’année (15 % jusqu’en 2022; 14 % à compter de 2023). »
> (`finances-quebec-depenses-fiscales-2025`, capture `2026-11-30-finances-quebec-depenses-fiscales-2025-page-293`, page C.213)

**Écartés** : le Régime d'accession à la propriété (un retrait de son propre REER, remboursé ensuite, pas un coût : « Actuellement, la limite de retrait du RAP est de 60 000 $. », `cra-regime-accession-propriete`, capture `2026-11-30-cra-regime-accession-propriete`) ; les remboursements de la TPS et de la TVH, qui ne visent qu'une habitation neuve achetée d'un constructeur :

> « offre un remboursement de 100 % de la TPS (ou de la partie fédérale de la TVH) sur les habitations neuves valant jusqu’à 1 million de dollars; »
> (`cra-remboursement-tps-premiere-habitation`, capture `2026-11-30-cra-remboursement-tps-premiere-habitation`)

> « acheté d’un constructeur une habitation neuve ou ayant fait l'objet de rénovations majeures »
> (`cra-remboursement-habitations-neuves`, capture `2026-11-30-cra-remboursement-habitations-neuves`)

> « La taxe de vente harmonisée (TVH) s'applique aux habitations nouvellement construites »
> (`ontario-droits-cession-immobiliere`, même capture que plus haut, la phrase continuant « mais non aux habitations existantes »)

La recommandation suppose une maison existante (la revente), sans TPS ni TVH.

### Ce que l'achat coûte, pour une maison de 750 000 $

| | Ottawa | Gatineau |
|---|---|---|
| Droits | 750 000 × 2 % − 3 525 = 11 475 $ | 314,50 + 2 521 + 2 775 + 7 500 = 13 110,50 $ |
| Premier logement | − 4 000 $ (remboursement) | − 5 875 $ (crédit remboursable, annoncé) |
| Crédits non remboursables d'un premier achat | 1 400 $ (fédéral) | 1 400 $ (fédéral) + 1 400 $ (Québec) |

### Comment le montrer

Le poste « Auto » compte une année établie : l'immatriculation, le permis, l'assurance, l'essence, jamais l'achat de l'auto. « Ce qu'il reste » est celui d'une année de résidence complète (spec, section 3). Trois façons :

- **(a) Recommandée : à part, comme la trésorerie** : une section « À l'achat » de la réponse, de chaque côté, les droits, le remboursement ou le crédit d'un premier achat et les crédits non remboursables, avec leur trace et leurs sources ; elle ne change jamais ce qu'il reste. Le foyer dit s'il achète un premier logement (un paramètre de plus), puisque le remboursement et les crédits en dépendent et qu'un nouvel arrivant n'y a pas toujours droit.
- (b) Dans l'année calculée : l'année de l'achat cesse d'être une année établie, et l'écart des droits (1 600 $ à 750 000 $, bien plus au-delà de 1 M$) se mêle à l'écart récurrent.
- (c) Étalés sur une durée de détention : une durée qu'aucune source ne donne (estimation D sans base).

## 5. L'énergie d'une maison

Ressources naturelles Canada, Base de données complète sur la consommation d'énergie, maisons unifamiliales de chaque province en 2023 (B), les mêmes tableaux que ceux des appartements de 3.3 :

> « Chauffage des locaux 259.8 282.8 290.5 283.3 245.3 250.8 258.5 265.4 237.1 226.3 238.0 215.8 »
> « Chauffage de l'eau 56.7 58.5 55.3 58.9 52.8 51.5 54.5 55.3 57.1 58.6 56.2 56.4 »
> « Appareils ménagers 37.4 35.0 33.8 34.1 31.3 32.2 31.4 32.2 33.5 35.0 32.4 34.1 »
> « Éclairage 16.1 14.5 13.8 14.2 12.7 12.5 11.9 12.0 12.2 12.6 11.5 11.9 »
> « Climatisation 8.8 13.8 11.6 15.8 21.6 13.5 18.6 12.1 18.4 18.0 14.9 13.2 »
> « Nombre total de ménages (milliers) 2 400.3 2 847.4 2 877.3 2 905.5 2 943.6 2 963.0 3 008.8 3 054.7 3 104.2 3 153.6 3 202.5 3 251.3 »
> (`rncan-bdce-maisons-utilisation-ontario`, capture `2026-11-30-rncan-bdce-maisons-utilisation-ontario`, tableau 35, en PJ, 2000 puis 2013 à 2023)

> « Chauffage des locaux 121.1 137.3 137.6 125.5 122.2 129.2 115.8 »
> « Chauffage de l'eau 26.0 23.6 23.8 25.3 25.3 25.7 26.2 »
> « Appareils ménagers 23.3 25.0 25.4 27.2 27.5 28.2 29.2 »
> « Éclairage 8.9 9.2 9.2 9.8 9.8 10.0 10.3 »
> « Climatisation 0.8 7.3 4.6 6.6 6.4 6.3 7.3 »
> « Nombre total de ménages (milliers) 1 332.9 1 631.8 1 651.6 1 670.5 1 689.4 1 708.7 1 728.1 »
> (`rncan-bdce-maisons-utilisation-quebec`, capture `2026-11-30-rncan-bdce-maisons-utilisation-quebec`, tableau 35, en PJ, 2000 puis 2018 à 2023)

Par ménage en 2023 (interprétation 2, comme `apartmentAverage` de 3.3 : l'énergie de l'année divisée par le nombre de ménages) :

| Utilisation finale | Ontario | Québec |
|---|---|---|
| Chauffage des locaux | 66,37 GJ | 67,01 GJ |
| Chauffage de l'eau | 17,35 GJ | 15,16 GJ |
| Appareils ménagers | 10,49 GJ | 16,90 GJ |
| Éclairage | 3,66 GJ | 5,96 GJ |
| Climatisation | 4,06 GJ | 4,22 GJ |
| Total | 101,93 GJ (101,9 au tableau) | 109,25 GJ (109,3 au tableau, aux arrondis près) |

**Le mode de chauffage qui l'emporte** :

> « Gaz naturel 59.4 60.5 61.2 61.6 58.5 59.3 61.3 63.3 61.5 61.0 62.6 61.3 »
> (`rncan-bdce-maisons-source-ontario`, capture `2026-11-30-rncan-bdce-maisons-source-ontario`, tableau 34, part de l'énergie en %)

> « Électricité 56.5 67.2 67.8 69.9 69.5 69.3 70.9 »
> « Bois de chauffage 16.1 18.8 17.5 17.2 17.4 17.9 17.3 »
> (`rncan-bdce-maisons-source-quebec`, capture `2026-11-30-rncan-bdce-maisons-source-quebec`, tableau 34, part de l'énergie en %)

Le parc des systèmes de chauffage le confirme (tableau 22 : en Ontario, 1 747,4 milliers de systèmes au gaz à haute efficacité sur 3 284,2 ; au Québec, électriques, thermopompes et « bois de chauffage et électricité » ; captures `2026-11-30-rncan-bdce-systemes-chauffage-maisons-ontario` et `-quebec`). La maison type de l'OREB (C) est chauffée au gaz (« Heating Fuel Natural Gas », même capture que plus haut).

**Ce que 3.3 et 3.6 reprennent** : tout. Les tarifs d'Hydro Ottawa (par paliers), d'Enbridge (tarif 1) et d'Hydro-Québec (tarif D) ne dépendent pas du logement. La maison d'Ottawa chauffe les locaux et l'eau au gaz, le reste à l'électricité, comme l'appartement non chauffé de 3.6 ; celle de Gatineau tout à l'électricité (le bois, 17 % de l'énergie des maisons du Québec, compté comme de l'électricité, interprétation 3, l'hypothèse le disant). Pour la décision, une maison de Gatineau consomme ainsi 30 365 kWh par an, au-delà de la première tranche du tarif D (40 kWh par jour, 14 600 kWh) pour moitié.

Ce sont des moyennes de la province, de toutes les maisons unifamiliales (propriétaires et locataires) ; l'Enquête de 2019 sur la RMR d'Ottawa-Gatineau (113,8 GJ pour un ménage propriétaire, 163,4 m² chauffés pour une maison individuelle, captures `2026-11-26-rncan-eum-rmr-mode-occupation` et `-superficie-type-logement` de 3.3) ne sépare pas les deux côtés.

## 6. L'assurance habitation

**Aucune prime moyenne d'un propriétaire par province n'est publiée par un organisme public.** L'AMF et l'ARSF ne publient que l'assurance auto ; le Bureau d'assurance du Canada ne publie aucun chiffre de l'Ontario. Ce qui existe :

> « "2023";"Ontario";"2016A000235";"Dépense moyenne par ménage";"Primes d'assurance des propriétaires pour logement appartenant à l'occupant";"Dollars";"81";"unités";"0";"v64471031";"8.1.61";"1047";"";"";"";"0" »
> « "2023";"Québec";"2016A000224";"Dépense moyenne par ménage";"Primes d'assurance des propriétaires pour logement appartenant à l'occupant";"Dollars";"81";"unités";"0";"v64470758";"7.1.61";"806";"";"";"";"0" »
> (`statcan-edm-provinces-2023`, capture `2026-11-30-statcan-edm-provinces-proprietaires-2023`, tableau 11-10-0222-01 : la dépense moyenne de **tous** les ménages, locataires compris)

> « "2023";"Canada";"2016A000011124";"Dépense moyenne par ménage";"Propriétaire";"Primes d'assurance des propriétaires pour logement appartenant à l'occupant";"Dollars";"81";"unités";"0";"v64476491";"1.1.2.61";"1526";"";"";"";"0" »
> (`statcan-edm-mode-occupation-2023`, capture `2026-11-30-statcan-edm-mode-occupation-2023`, tableau 11-10-0225-01 : par ménage propriétaire, pour le Canada seulement)

> « 2021;Ontario;2021A000235;Total - Statut de copropriété;Total - Nombre de chambres à coucher;Total - Taille du ménage;Nombre de ménages privés;Total – Type de construction résidentielle;54.1.1.1.1.1;5491200;;3755720;;1724965;;10510; »
> « 2021;Québec;2021A000224;Total - Statut de copropriété;Total - Nombre de chambres à coucher;Total - Taille du ménage;Nombre de ménages privés;Total – Type de construction résidentielle;24.1.1.1.1.1;3749035;;2245600;;1497005;;6430; »
> (`statcan-recensement-mode-occupation-2021`, capture `2026-11-30-statcan-recensement-mode-occupation-2021`, tableau 98-10-0239-01 : ménages, propriétaires, locataires)

> « En 2022, la prime moyenne en assurance habitation était de 956 $, une hausse annuelle de 5,2 %. Pour un propriétaire occupant, elle s’élevait à 1 301 $. Pour un propriétaire d’une unité de condo, à 544 $. »
> (`bac-primes-assurance-habitation`, capture `2026-11-30-protegez-vous-bac-primes-assurance-habitation`, retirée du dépôt le 2026-12-02 : un article du Bureau d'assurance du Canada, Québec, publié comme contenu commandité)

Une estimation D par ménage propriétaire diviserait la dépense de la province par sa part de propriétaires du Recensement : Ontario 1 047 / (3 755 720 / 5 491 200) = 1 531 $, Québec 806 / (2 245 600 / 3 749 035) = 1 346 $, à indexer de 2023 à 2026 par l'IPC de l'assurance habitation (Ontario 343,0 puis 387,0 en 2025, Québec 216,8 puis 234,7, capture `2026-11-30-statcan-ipc-assurance-habitation`, `statcan-ipc-annuel`). Elle mêle les propriétaires de condos aux maisons, deux années d'enquête et une assurance hypothécaire que l'IPC compte avec l'assurance habitation. L'écart entre les deux côtés serait d'environ 200 $.

**Ce que le résultat doit dire**, sans estimation : que l'assurance habitation n'est pas comptée, comme l'assurance du locataire ne l'est pas dans le poste « Loyer », et qu'une prime dépend de la maison et de l'assureur.

## 7. Ce que la propriété change ailleurs

**Le CIOCEIF de l'Ontario** (2.10) : le coût d'habitation d'un propriétaire est l'impôt foncier payé, municipal et scolaire, en entier :

> « Multipliez votre loyer payé en Ontario pour 2025 par 20 %. »
> « Ajoutez votre impôt foncier payé en Ontario pour 2025. »
> (`cra-cioceif-feuille-seules-2026`, capture `2026-11-25-cra-cioceif-feuille-seules-2026`, étape 1)

> « Inscrivez à la case 61120 le total de l'impôt foncier payé pour votre résidence principale pour 2025, y compris les impôts fonciers municipaux et les taxes scolaires. »
> (`cra-cioceif-questions-reponses`, capture `2026-11-26-cra-cioceif-questions-reponses`, question 11)

L'impôt foncier d'une maison (plusieurs milliers de dollars) dépasse de loin 20 % d'un loyer : le coût d'habitation d'un propriétaire atteint les plafonds des deux composantes (`energyComponentMaximum` et `propertyTaxComponent` de `ontario/benefits.json`), avant la réduction de 2 % du revenu familial au-delà du seuil (29 047 $ pour une personne seule, 36 309 $ pour une famille). Le revenu de la plupart des cas l'annule (le foyer du mainteneur, à 120 000 $, n'en reçoit rien) ; le cas proposé d'une personne seule à 55 000 $ (plus bas) en reçoit une part, que le calcul de 2.10 donne tel quel. La recommandation : le CIOCEIF lit l'impôt foncier de l'année du foyer propriétaire, municipal et scolaire, sans les frais des déchets ni la facture d'eau, comme il lit le loyer de l'année (l'hypothèse du revenu stable de 2.10 s'étend à l'impôt foncier).

**Le crédit pour solidarité du Québec** (2.11) : la composante logement est la même pour un propriétaire que pour un locataire :

> « Lorsque le particulier ayant droit, pour une année de référence, à la composante relative à la TVQ habite, à la fin de cette année, un logement situé au Québec qui est son lieu principal de résidence et dont le particulier ou, le cas échéant, son conjoint visé était propriétaire, locataire ou sous-locataire, il peut aussi avoir droit pour cette année à la composante relative au logement »
> (`finances-quebec-depenses-fiscales-2025`, capture `2026-11-25-finances-quebec-depenses-fiscales-2025-page-109`, page C.29)

Le calcul ne change pas ; seule l'hypothèse (« locataire d'un logement admissible ») devient « propriétaire ».

**Rien d'autre** pour un foyer d'âge actif : la recherche n'a trouvé aucune autre prestation ni crédit qui lise la propriété ou l'impôt foncier, de chaque côté (le report de l'impôt foncier des aînés de l'Ontario et la subvention du Québec aux aînés pour une hausse de taxes, pages C.101 et C.102 des dépenses fiscales, ne visent pas les foyers de la spec). Les crédits d'un premier achat sont à la section 4.

## 8. Le prix d'une maison

**Aucune source publique ne donne un prix par quartier des deux côtés** ; aucune ne suit les quartiers de la SCHL des loyers (3.2).

**Gatineau, par secteur** (C) : Centris, le système des courtiers du Québec, publie le prix médian trimestriel des unifamiliales vendues dans cinq secteurs (Aylmer, Hull, Gatineau, Buckingham, Masson-Angers), et la Fédération des chambres immobilières (APCIQ) les mêmes dans son baromètre :

> « 475 000 $ -5 % »
> (`centris-statistiques-gatineau-hull`, capture `2026-11-30-centris-statistiques-gatineau-hull`, retirée du dépôt le 2026-12-02, « Unifamiliale », « Prix médian », 3e trimestre 2026 ; Aylmer 530 750 $, Gatineau 464 900 $, Buckingham 390 000 $, Masson-Angers 407 500 $ et l'Outaouais 450 000 $ dans les sources du même nom, `centris-statistiques-gatineau-aylmer`, `-gatineau`, `-buckingham`, `-masson-angers` et `centris-statistiques-outaouais`, chacune capturée sous son nom précédé de `2026-11-30-`)

> « 505102 Hull 475 000 $ -5 % 🡇 -0,05 »
> (`apciq-barometre-gatineau-2026-t3`, capture `2026-11-30-apciq-barometre-gatineau-2026-t3`, retirée du dépôt le 2026-12-02, « Prix médian des unifamiliales » par secteur)

**Ottawa, la ville entière** (C) : l'OREB, l'indice MLS de la maison unifamiliale et ses prix médian et moyen (section 1), sur sept sous-marchés sans prix par sous-marché. **Ottawa, les évaluations** (B) : la médiane de 446 000 $ des maisons occupées par leur propriétaire, au niveau de 2016 (section 1).

**Les maisons neuves** (B) : la SCHL publie le prix médian des maisons individuelles et jumelées neuves écoulées par quartier, mensuel, presque tout supprimé à Gatineau :

> « Ottawa 755 000 878 000 985 000 1 103 000 952 500 940 871 186 »
> « Gatineau ** ** ** ** ** 497 860 7 »
> (`schl-prix-maisons-neuves-ottawa` et `schl-prix-maisons-neuves-gatineau`, captures `2026-11-30-schl-prix-maisons-neuves-quartiers-ottawa` et `-gatineau`, octobre 2026)

Le Recensement de 2021 donne la valeur des maisons individuelles déclarée par leurs propriétaires, par ville, mais son fichier est trop gros pour l'outil (`ERR_STRING_TOO_LONG`) : non capturé.

**La recommandation** : pas de prix par défaut. Le prix reste celui du foyer, seul, puisqu'aucune source ne suit les quartiers et que les seules médianes par secteur sont C, trimestrielles et d'un seul côté. Le formulaire peut proposer, sans valeur par défaut, un ordre de grandeur cité (la médiane des unifamiliales de l'OREB et celle de Centris pour l'Outaouais, C, avec leur `validUntil`), si le mainteneur le veut.

## 9. Les recommandations, et ce qu'elles donneraient

| # | Question | Recommandation | Autorité, interprétation | Niveau affiché après contre-vérification |
|---|---|---|---|---|
| 1 | Valeur imposable, Ottawa | (a) le prix × l'Indice des prix des logements neufs de janvier 2016 / celui du dernier mois publié (99,0 / 161,9 = 0,6115), une estimation D, méthode `docs/methods/valeur-imposable-ottawa.md`, `validUntil` au 31 décembre ; l'hypothèse dit l'évaluation de 2016 et l'indice | D, 3 | Estimation |
| 1 | Valeur au rôle, Gatineau | le prix / le facteur comparatif de l'année (1,02 en 2026) | A, 2 | Officiel |
| 2 | Taux d'Ottawa | les taux du règlement de 2026, zone urbaine et service d'incendie urbain, téléchargés par le mainteneur (section 11) ; à défaut, le taux implicite de la maison moyenne (1,1067 %), plus le taux scolaire de 0,153 % et les frais des déchets de 267 $ | A, 1 (à défaut : A, 2) | Officiel |
| 2 | Taux de Gatineau | le taux de base, 5,224 $, plus 1,417 $ (STO) et 0,830 $ (dette) par 1 000 $, et 178,83 $ par logement ; ni unité de voisinage ni taxe de secteur ; l'hypothèse dit la fourchette des unités | A, 3 pour le taux de base, 1 pour le reste | À confirmer tant que le mainteneur n'a pas revu l'interprétation 3 |
| 2 | Taxe scolaire | la moitié de l'année à 0,08423 $, l'autre à 0,07899 $ par 100 $, sur la valeur au rôle × 1,00 au-delà de 25 000 $ | A, 1 (la base, 3) | À confirmer, puis Officiel une fois revue |
| 3 | Eau, égouts, ordures | des deux côtés, dans le poste ; à Ottawa, la facture d'eau aux tarifs du budget adopté et une consommation estimée (184 litres par personne et par jour, D), les paliers comptés par mois si la page de la Ville le confirme | A, 1 ; la consommation D, 3 | Estimation (Ottawa), Officiel (Gatineau) |
| 4 | L'achat | à part, une section « À l'achat » de chaque côté qui ne change pas ce qu'il reste, avec un paramètre « premier achat » ; les tranches de Gatineau depuis le 25 février 2026 ; le crédit remboursable du Québec compté, « À confirmer » tant que sa loi n'est pas trouvée | A, 1 (le crédit du Québec, 3) | Officiel, sauf ce crédit |
| 5 | L'énergie | la maison unifamiliale moyenne de la province (RNCan 2023), au gaz à Ottawa (chauffage des locaux et de l'eau) et à l'électricité à Gatineau, aux tarifs de 3.3 | B, 2 | Officiel |
| 6 | L'assurance | non comptée, l'hypothèse le disant | sans valeur | sans objet |
| 7 | Les crédits | le CIOCEIF sur l'impôt foncier de l'année (municipal et scolaire) ; la composante logement du crédit pour solidarité inchangée, son hypothèse « propriétaire » | A, 1 | Officiel |
| 8 | Le prix | celui du foyer, sans défaut ni prix par quartier | sans valeur | sans objet |

**Un seul poste du propriétaire**, à la place du loyer : « Impôt foncier et services municipaux » (`property-tax`), payé, l'impôt foncier et la part scolaire, l'eau, les égouts et les ordures de chaque côté, avec sa trace ; le poste « Électricité et chauffage » reste, sur la consommation d'une maison. Le séparer en deux postes ferait croire que Gatineau ne facture pas l'eau.

**Pour la décision**, une maison de 750 000 $ de chaque côté, pour trois personnes, avec la recommandation :

| | Ottawa | Gatineau |
|---|---|---|
| Valeur imposable | 458 616 $ (indice) | 735 294 $ (au rôle) |
| Impôt municipal | 5 076 $ (taux implicite du budget) | 5 493 $ |
| Part scolaire | 702 $ | 580 $ |
| Déchets ou matières résiduelles | 267 $ | 178,83 $ |
| Eau et égouts | environ 1 190 $ | compris |
| Le poste | environ 7 230 $ | environ 6 250 $ |

## 10. Les décisions du mainteneur

**Tranché le 2026-11-30** : le mainteneur suit chaque recommandation (« ok ça me va »), soit 1 (a), 2 (a) avec le crédit remboursable du Québec compté « À confirmer », 3 la maison moyenne de la province, 4 l'assurance non comptée, 5 aucun prix par défaut, et les choix du point 6. Les taux municipaux d'Ottawa : le mainteneur n'a pas déposé les téléchargements de la section 11 ; 5.18 écrit ceux du règlement s'ils sont dans `/root/ovg-captures/` quand elle commence, sinon le taux implicite de la maison urbaine moyenne du budget (4 593 $ sur 415 000 $, A, 2), et la période des paliers d'eau reste le mois (interprétation 3, « À confirmer »).

Les options qui étaient proposées :

1. **La valeur imposable à Ottawa** : (a) l'indice des logements neufs, une estimation D (recommandée) ; (b) le rapport des médianes (évaluations de 2024 et prix de l'OREB) ; (c) la valeur imposable donnée par le foyer.
2. **L'achat** : (a) à part, une section « À l'achat » et un paramètre « premier achat » (recommandée) ; (b) dans l'année ; (c) étalé ; et le crédit remboursable du Québec de 2026, compté « À confirmer » (recommandé) ou attendu jusqu'à sa loi.
3. **L'énergie** : la maison unifamiliale moyenne de la province, au gaz à Ottawa et à l'électricité à Gatineau (recommandée), ou un mode de chauffage choisi par le foyer.
4. **L'assurance habitation** : non comptée (recommandée), ou l'estimation D par ménage propriétaire (section 6).
5. **Le prix par défaut** : aucun (recommandé), ou un ordre de grandeur cité (C) dans le formulaire.
6. Et les choix sans autre option sérieuse, à confirmer d'un mot : le taux de base de Gatineau sans unité de voisinage ; les taux urbains d'Ottawa ; l'eau d'Ottawa comptée avec une consommation estimée ; un seul poste « Impôt foncier et services municipaux ».

## 11. Ce qui refuse l'outil

| Site | Refus | Ce qu'il porte | Chemin |
|---|---|---|---|
| `ottawa.ca` | HTTP 403 à Chromium et à `--http` | les taux municipaux de 2026, l'estimateur de l'impôt foncier, la page des tarifs d'eau et la période de leurs paliers | le navigateur du mainteneur (complément de D4 du 2026-11-30), liste plus bas |
| `pub-ottawa.escribemeetings.com` | HTTP 403 à Chromium et à `--http` | le rapport « 2026 Tax Policy and Other Revenue Matters » (ses taux) | idem, si la page des taux ne les donne pas |
| Revenu Québec, LégisQuébec | HTTP 403 (connu) | la loi du crédit remboursable pour l'accès à la propriété, la Loi sur l'instruction publique refondue | le bulletin de Finances Québec et la loi annuelle de 2019 des Publications du Québec, qui répondent |
| Statistique Canada, pages des tableaux et Recensement de 2021 (98-10-0257) | vérification de sécurité ; fichier trop gros pour l'outil | la valeur des logements des propriétaires par ville | les CSV officiels en `--http`, et le service de données par vecteur ; le Recensement non capturé |
| ACI (indice MLS) | fichiers Excel seulement | l'indice de la maison unifamiliale d'Ottawa depuis 2016 | non capturé ; l'indice des logements neufs à la place |

Les téléchargements demandés au mainteneur, au format de [`../sources/telechargement-navigateur.md`](../sources/telechargement-navigateur.md) :

```text
| n | URL officielle | captureId | type | texte attendu |
| 1 | https://ottawa.ca/en/city-hall/taxes/property-taxes/property-tax-information/fees (ou sa version française, « Comprendre votre impôt foncier ») | 2026-12-01-ottawa-taux-impot-foncier-2026 | page | taux 2026 résidentiel, ville entière, police, incendie, transport en commun |
| 2 | https://pub-ottawa.escribemeetings.com/filestream.ashx?DocumentId=307486 (si la ligne 1 ne donne pas les taux) | 2026-12-01-ottawa-politique-fiscale-2026 | pdf | Residential, tax rates 2026 |
| 3 | https://ottawa.ca/facturedeau | 2026-12-01-ottawa-tarifs-eau-2026 | page | paliers de consommation (0 à 6 m³), leur période |
```

## Pour 5.18 : les fichiers et les valeurs à écrire

Selon la décision ; avec les recommandations, chaque valeur au format de `data/README.md`, statut `captured` par `agent` :

- **`data/2026/ottawa/property-tax.json`** (nouveau sujet) :
  - `assessmentIndex { valuationDate, comparison }` : 99,0 et 161,9 (`statcan-ipln`, capture `2026-11-30-statcan-ipln-ottawa-gatineau`, interprétation 1 ; la source D `estimation-valeur-imposable-ottawa` cite ces valeurs, interprétation 3, `validUntil` 2026-12-31 sur `comparison`, un indice qui vieillit chaque mois) ;
  - `rates { cityWide, police, fire, transit, conservation }` (zone urbaine, règlement de 2026, captures du mainteneur) ou, à défaut, `municipalRate` (0,011067, `ottawa-budget-provisoire-2026`, interprétation 2) ; `educationRate` (0,00153, `ontario-reglement-400-98`, 1) ;
  - `solidWasteCharge` (267, `ottawa-facture-finale-impots-fonciers-2026` ou `ottawa-budget-adopte-2026` page 212, 1).
- **`data/2026/ottawa/water.json`** (nouveau sujet) : `periods`, deux périodes (avril 2025 à mars 2026, avril 2026 à mars 2027), chacune avec `dailyWaterCharge` (0,375 puis 0,385), `dailyWastewaterCharge` (0,337 puis 0,354), `annualFireCharge` (54,21 puis 55,67), `annualStormwaterCharge` (235,10 puis 252,97), `consumptionBlocks` (tranches `{ upTo, price }` par mois, eau et eaux usées additionnées par le calcul, ou deux listes : 6, 25, 180, puis le reste), toutes du budget adopté (pages 175, 181, 187), interprétation 1 (le mois des paliers : 3 sans la page de la Ville) ; `residentialDailyUsePerPerson` (184 litres, `statcan-utilisation-eau-potable`, citée par la source D `estimation-eau-ottawa`, 3). Un tarif à périodes d'effet, sans `validUntil`, comme 3.3.
- **`data/2026/ontario/land-transfer-tax.json`** (nouveau sujet) : `brackets` (55 000 à 0,005, 250 000 à 0,01, 400 000 à 0,015, 2 000 000 à 0,02, puis 0,025, la dernière pour une ou deux habitations unifamiliales), `firstTimeBuyerRefundMaximum` (4 000), `ontario-calcul-droits-cession-immobiliere` et `ontario-remboursement-droits-cession-premier-logement`, 1.
- **`data/2026/gatineau/property-tax.json`** (nouveau sujet) : `comparativeFactor` (1,02, `mamh-proportions-medianes`, 1), `schoolComparativeFactor` (1,00, `gatineau-droits-mutation`, 3), `baseRate` (0,005224, 3), `transitRate` (0,001417), `debtRate` (0,00083), `residualMaterialsCharge` (178,83), toutes du règlement 994-2025, 1 sauf le taux de base.
- **`data/2026/quebec/school-tax.json`** (nouveau sujet) : `exemption` (25 000, `quebec-loi-2019-c5`, 1) et `periods`, deux années scolaires (juillet 2025 à juin 2026, 0,0008423 ; juillet 2026 à juin 2027, 0,0007899, `cssps-feuillet-taxe-scolaire-2026-2027`, 1).
- **`data/2026/gatineau/transfer-duties.json`** (nouveau sujet) : `brackets` du 25 février 2026 (62 900 à 0,005, 315 000 à 0,01, 500 000 à 0,015, puis 0,03), `gatineau-droits-mutation`, 1 ; la période du 1er janvier au 24 février écartée (hypothèse : un achat après le 24 février).
- **`data/2026/quebec/home-buyers.json`** (nouveau sujet) : `firstHomeAmount` (10 000, `finances-quebec-depenses-fiscales-2025` page 293, 1 ; le taux est celui de la première tranche de `quebec/income-tax.json`) et `propertyAccessCredit { fullRefundUpTo, partialRefundAmount, partialRefundRate, reductionThreshold, reductionRate }` (5 000, 3 500, 0,25, 750 000, 0,0235, `finances-quebec-bulletin-2026-2`, 3 : annoncé).
- **`data/2026/federal/income-tax.json`** : `homeBuyersAmount` (10 000, `justice-lir-article-118-05`, 1), le crédit au taux de base que le fichier cite déjà.
- **`data/2026/ottawa/energy-use.json`** et **`data/2026/gatineau/energy-use.json`** : `houseAverage { spaceHeating, waterHeating, appliances, lighting, spaceCooling }` (Ontario 66,37, 17,35, 10,49, 3,66, 4,06 ; Québec 67,01, 15,16, 16,90, 5,96, 4,22), tableaux 35 de RNCan, 2, comme `apartmentAverage`.
- **Aucune valeur nouvelle** pour le CIOCEIF ni le crédit pour solidarité : leurs paramètres sont dans `ontario/benefits.json` et `quebec/benefits.json`.
- **Les sources nouvelles** sont au registre depuis 5.17 ; 5.18 ajoute les deux sources D et leurs méthodes (`docs/methods/valeur-imposable-ottawa.md`, `docs/methods/eau-ottawa.md`).

## Les oracles

Aucun calculateur officiel en ligne : l'estimateur de l'impôt foncier d'Ottawa est sur `ottawa.ca`, qui refuse l'outil ; l'Ontario n'a pas de calculateur des droits de cession ; ni Gatineau ni le MAMH n'en ont pour la taxe foncière ou les droits de mutation (l'outil « Où vont mes taxes? » de Gatineau ne prend aucune valeur). Les exemples officiels, capturés, servent d'oracles fixes :

- les droits de cession de l'Ontario d'une contrepartie de 400 000 $ : 4 475 $ (`2026-11-30-ontario-calcul-droits-cession-immobiliere`) ;
- les droits de mutation de Gatineau d'une base de 550 000 $ depuis le 25 février 2026 : 7 110,50 $ (`2026-11-30-gatineau-droits-mutation-2026`) ;
- l'impôt municipal de la maison urbaine moyenne d'Ottawa, 415 000 $ d'évaluation : 4 593 $ (budget provisoire, `2026-11-30-ottawa-budget-2026-maison-moyenne`), à quelques dollars près des taux adoptés.

Le calculateur de prestations de l'ARC (`cra-cfbc`) demande l'impôt foncier d'un propriétaire : son parcours, qui saisit aujourd'hui « aucun impôt foncier », peut le saisir pour relever le CIOCEIF d'un cas propriétaire d'Ottawa. Le calculateur de Finances Québec ne demande pas la propriété.

## Pour 5.19 : les cas proposés

Chaque cas reprend les lignes d'un cas existant ou d'un foyer de 2026 pour les impôts, les prestations, les taxes de vente et l'auto (3.4, 4.1), et ajoute les lignes `property.*` (le poste « Impôt foncier et services municipaux »), `electricity.*` et `natural-gas.*` d'une maison, et `purchase.*` (la section « À l'achat », si la décision la retient) :

| Cas | Foyer | Prix à Ottawa | Prix à Gatineau | Premier achat | Pourquoi |
|---|---|---|---|---|---|
| `ottawa-owner-family-120000-0`, `gatineau-owner-family-120000-0` | le foyer du mainteneur : 120 000 $, un conjoint sans revenu, un enfant de 7 ans, une auto de 15 000 km | 750 000 $ | 475 000 $ | non | la décision du 2026-11-30 ; près des médianes des unifamiliales (OREB, Centris pour Hull) |
| `ottawa-owner-single-55000`, `gatineau-owner-single-55000` | une personne seule, 55 000 $ | 400 000 $ | 500 000 $ | oui | à la limite d'une tranche des deux côtés (2 % au-delà de 400 000 $, 3 % au-delà de 500 000 $) ; le remboursement de l'Ontario entier (4 000 $) et le crédit du Québec partiel (5 610,50 $ de droits, 5 152,63 $ rendus) ; le CIOCEIF d'un propriétaire non nul |
| `ottawa-owner-couple-85000-55000`, `gatineau-owner-couple-85000-55000` | un couple, 85 000 $ et 55 000 $ | 650 000 $ | 550 000 $ | non | l'exemple officiel de Gatineau (7 110,50 $) |

Les oracles : les exemples officiels de la section précédente, et la feuille de chaque cas, citation par citation.

## La forme proposée des paramètres de `GET /comparisons`

Des paramètres plats et optionnels, comme le logement de 3.6 (un 400 nomme le champ fautif, l'URL d'un foyer sans maison ne change pas) :

- `ottawaHomePrice` et `gatineauHomePrice` : le prix de la maison visée de chaque côté, en dollars entiers, de 50 000 à 10 000 000 ; l'un sans l'autre est refusé (un 400 sur le champ absent) ; avec `bedrooms`, `ottawaNeighbourhood`, `gatineauNeighbourhood` ou `heatingIncluded`, refusés (un 400 sur le prix : « Un foyer propriétaire n'a pas de loyer »). Leur présence fait naître la maison : le mode propriétaire n'a pas de paramètre à lui.
- `firstHome` : `true` si le foyer achète son premier logement, `false` sans lui, refusé sans les prix (si l'achat est montré).
- Par exemple : `?year=2026&income=120000&secondIncome=0&child=7&car=15000&ottawaHomePrice=750000&gatineauHomePrice=475000`.

La réponse renvoie la maison (`home` : les deux prix et `firstHome`), omise sans maison, le poste `property-tax` à la place de `rent`, le poste `electricity-and-heating` sur la consommation d'une maison, la section `purchase` à part (de chaque côté : les droits, le remboursement ou le crédit, les crédits non remboursables, la trace et les sources) et les hypothèses : l'hypothèque non comptée, la valeur imposable de chaque côté, le taux de base de Gatineau, l'eau estimée d'Ottawa, l'assurance non comptée, ce que l'achat coûte.

## Le calendrier des documents de 2027

À ajouter à la section 7 de [`../sources/mise-a-jour-annuelle.md`](../sources/mise-a-jour-annuelle.md) (5.18), sous le logement (5.5) :

| Document de 2027 | Fichiers | Parution connue | État au 2026-11-30 |
|---|---|---|---|
| Date d'évaluation de la SEFM pour 2027 | `ottawa/property-tax` | page de la SEFM | **Paru** : « La date d’évaluation fixée pour 2027 demeure le 1er janvier 2016 » |
| Indice des prix des logements neufs (18-10-0205) | `ottawa/property-tax` | chaque mois, vers le 20 | le mois le plus récent au moment de la tâche de données |
| Budget de 2027 de la Ville d'Ottawa (tarifs d'eau du 1er avril 2027, frais des déchets) | `ottawa/water`, `ottawa/property-tax` | budget provisoire en novembre 2026, adopté en décembre 2026 | Attendu : le livre du budget adopté de 2027 sur `documents.ottawa.ca` |
| Taux d'imposition de 2027 de la Ville d'Ottawa | `ottawa/property-tax` | règlement du printemps 2027 (factures finales en mai) | Attendu ; `ottawa.ca` refuse l'outil : téléchargement du mainteneur |
| Taux scolaire de l'Ontario de 2027 (Règl. 400/98) | `ottawa/property-tax` | modification du règlement, avant les factures | Attendu |
| Droits de cession de l'Ontario | `ontario/land-transfer-tax` | taux fixés par la loi, sans indexation | Sans objet : à recapturer |
| Règlement de taxation de 2027 de la Ville de Gatineau | `gatineau/property-tax` | adopté en décembre 2026 | Attendu |
| Nouveau rôle de Gatineau (2027 à 2029, marché du 1er juillet 2025) et son facteur comparatif de 2027 | `gatineau/property-tax` | rôle déposé ; le fichier du MAMH n'a pas de ligne de 2027 pour Gatineau | Attendu : le facteur de 2027 au fichier du MAMH ; le facteur scolaire de 2027-2028, celui de la première année du nouveau rôle |
| Taux de la taxe scolaire de 2027-2028 | `quebec/school-tax` | publié à la Gazette officielle au plus tard le 15 juin | Attendu ; celui de 2026-2027 couvre janvier à juin 2027 |
| Tranches des droits de mutation de 2027, et les taux de Gatineau au-delà de 500 000 $ | `gatineau/transfer-duties` | les tranches du Québec publiées le 31 juillet 2026 | **Paru** pour les tranches (64 400 $ et 322 600 $) ; les taux de Gatineau de 2027 attendus |
| Crédit d'impôt remboursable pour l'accès à la propriété (sa loi) | `quebec/home-buyers` | annoncé le 17 avril 2026 | Attendu : la loi qui l'adopte |
| Taux de base fédéral de 2027 | `federal/income-tax` | page des taux de l'ARC | voir 5.3 |
| BDCE de RNCan, année de données 2024 | `ottawa/energy-use`, `gatineau/energy-use` | voir 5.5 | Attendu |
| Utilisation de l'eau potable (38-10-0271), année 2026 | `ottawa/water` | une enquête aux deux ans | Sans objet : l'année 2024 reste la plus récente |

## Réponse à la question ouverte 5 de la spec

Retenue par le mainteneur le 2026-11-30 et écrite dans la spec. Le foyer donne le prix de la maison visée de chaque côté. À Ottawa, la valeur imposable est le prix ramené au 1er janvier 2016, date des évaluations de la SEFM, par l'Indice des prix des logements neufs de Statistique Canada (notre estimation) ; à Gatineau, le prix divisé par le facteur comparatif du rôle publié par le MAMH. Le poste « Impôt foncier et services municipaux » compte, à Ottawa, les taux municipaux urbains et scolaire de 2026, les frais des déchets et la facture d'eau (une consommation estimée) ; à Gatineau, le taux de base, les taxes de la STO et de la dette, les matières résiduelles et la taxe scolaire du Québec. L'énergie est celle d'une maison unifamiliale moyenne de la province, au gaz à Ottawa et à l'électricité à Gatineau. L'achat (droits de cession ou de mutation, remboursement ou crédit d'un premier achat) est montré à part et ne change pas ce qu'il reste. L'assurance habitation et l'hypothèque ne sont pas comptées ; le CIOCEIF lit l'impôt foncier du propriétaire.

## Ce qui reste à confirmer

- La contre-vérification de chaque citation, et la revue des interprétations 3 : le taux de base de Gatineau pour toute maison, le facteur scolaire de 1,00, l'eau d'Ottawa dans le loyer et hors du loyer, le bois compté comme électricité, l'absence de droit municipal à Ottawa.
- Les taux municipaux d'Ottawa de 2026 et la période des paliers d'eau : sur `ottawa.ca`, téléchargement du mainteneur.
- La loi du crédit d'impôt remboursable du Québec pour l'accès à la propriété.
- Le rôle de Gatineau de 2024 au marché du 1er juillet 2022 : dérivé de la règle des dix-huit mois, aucune page ne le dit pour ce rôle.
- Les conditions de reproduction des documents capturés dans un dépôt public (spec, question ouverte 4).
