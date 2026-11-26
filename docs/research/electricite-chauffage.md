# Recherche : l'électricité et le chauffage des deux côtés

Écrit le 26 novembre 2026 par la tâche 3.3 de [`../product/roadmap.md`](../product/roadmap.md). Il relève les tarifs d'électricité de 2026 des deux côtés, les modes de chauffage des logements loués, le tarif de l'énergie de chauffage qui l'emporte, ce que les sources disent de la consommation d'un logement loué, et ce que la facture compte des taxes, avant d'écrire les fichiers de données (D1, D3) et sans écrire de calcul. La tâche 3.4 (cas) et la tâche 3.6 (module `Housing`) partent de sa dernière section.

Méthode : comme [`loyers.md`](loyers.md), chaque règle cite sa source du registre (`data/sources.json`), le texte exact copié du `text.txt` de sa capture (`data/captures/<id>/`) et le niveau d'interprétation de D3 (1 : lue telle quelle, 2 : dérivée par un calcul simple et écrit, 3 : règle interprétée d'un texte). Dans les tableaux, les cellules séparées par des tabulations sont écrites ici par des espaces. Tout est capturé par un agent, donc « À confirmer » jusqu'à la contre-vérification du mainteneur.

**Décision du mainteneur du 2026-11-26** : les six recommandations de la section 7, retenues telles quelles. Les fichiers de données qui en découlent sont décrits dans le « Résultat » de la tâche 3.3 de la feuille de route.

## Résumé

| Question | Réponse | Niveau |
|---|---|---|
| Ottawa, électricité | Prix de la grille tarifaire réglementée de la CEO (fixés au 1er novembre pour un an) : trois périodes couvrent 2026 (novembre 2025 à avril 2026, mai à octobre 2026, novembre 2026 à avril 2027, le seuil des paliers changeant à chaque saison) ; frais de livraison et frais réglementaires d'Hydro Ottawa du barème de la CEO en vigueur le 1er janvier 2026 ; facteur de perte ; remise de l'Ontario de 23,5 % puis de 15,7 % le 1er novembre 2026 ; TVH de 13 % sur toute la facture | A, 1 (le barème appliqué à toute l'année : 3) |
| Gatineau, électricité | Tarif D d'Hydro-Québec : frais d'accès au réseau par jour, 40 premiers kWh par jour au prix bas, le reste au prix haut ; prix du 1er avril 2025 (janvier à mars 2026) puis du 1er avril 2026 | A, 1 |
| Modes de chauffage | Québec : 80,7 % des systèmes de chauffage des appartements sont électriques (plus 1,7 % de thermopompes) ; Ontario : 67,1 % au gaz naturel, 26,4 % électriques ; Ottawa-Gatineau, tous logements : 61,6 % des ménages au gaz naturel ou au propane, 24,0 % à l'électricité | B, 1 |
| Énergie de chauffage qui l'emporte | Gatineau : l'électricité, donc le tarif D. Ottawa : le gaz naturel, tarif 1 d'Enbridge Gas (zone EGD), qui change chaque trimestre | B pour le mode, A pour le tarif |
| Consommation d'un logement loué | Aucune source B ne la donne par nombre de chambres. RNCan donne la consommation moyenne d'un appartement de chaque province par utilisation finale (2023) ; Hydro-Québec, celle d'un logement de plex ou d'immeuble à logements multiples (13 000 kWh par an) ; l'enquête de RNCan de 2019, celle d'un ménage locataire d'Ottawa-Gatineau, les deux côtés ensemble | B, 2 |
| Taxes de la facture | La TVH à Ottawa (13 %, après la remise de l'Ontario), la TPS et la TVQ à Gatineau (5 % et 9,975 %) : le poste les compte, le panier de 3.7 écarte l'électricité et le chauffage | A, 1 et 3 |
| Le format de `data/` | Suffit : une tranche par jour, un seuil par saison et des périodes qui ne suivent pas l'année civile s'écrivent avec les formes existantes (section 6) | |

## 1. Ottawa : l'électricité

La facture d'un client résidentiel d'Hydro Ottawa au plan de prix réglementé a quatre parties : l'électricité (le prix de la CEO), la livraison (Hydro Ottawa, le transport et les pertes en ligne), les frais réglementaires, puis la remise de l'Ontario et la TVH.

### Les prix de la grille tarifaire réglementée (GTR)

La CEO fixe trois plans au choix du client : selon l'heure de consommation (FHC, le plan par défaut), par palier, et de nuit très bas. Ses prix valent un an à compter du 1er novembre ; les heures et le seuil des paliers changent à chaque saison :

> « Ses prix sont fixés par la Commission de l’énergie de l’Ontario (CEO) et mis à jour le 1er novembre de chaque année. Les heures de consommation et les seuils des tarifs par paliers changent selon la saison, le 1er mai et le 1er novembre. »
> (`hydro-ottawa-facture-tarifs`, capture `2026-11-26-hydro-ottawa-facture-tarifs`, section « Plans tarifaires »)

**Du 1er novembre 2025 au 31 octobre 2026** (janvier à octobre 2026), la fiche de la CEO distribuée par Hydro Ottawa (son texte mêle les cellules de ses graphiques ; chaque prix y est lisible) :

> « Nouvelle tarification de l’électricité En vigueur le 1er novembre 2025 au 30 avril 2026 »
> « 15,7 ¢/kWh » (période médiane), « 9,8 ¢/kWh » (période creuse), « 20,3 ¢/kWh » (période de pointe), « Résidentielle 0 1000 kWh 12,0 ¢/kWh » (palier 1) et « 14,2 ¢/kWh » (palier 2)
> (`oeb-prix-electricite-2025-11`, capture `2026-11-26-oeb-prix-electricite-2025-11`)

La fiche couvre la saison d'hiver ; les mêmes prix valent l'été (mai à octobre 2026), puisqu'ils ne changent qu'au 1er novembre (interprétation 2, citation plus haut), avec le seuil d'été de 600 kWh, que la page d'Hydro Ottawa donne pour chaque saison.

**À compter du 1er novembre 2026** (novembre et décembre 2026), la page d'Hydro Ottawa (la CEO ne répond pas à l'outil, plus bas) :

> « Palier 1 Consommation allant jusqu’à 1000 kWh/mois Consommation allant jusqu’à 600 kWh/mois 11,2 ¢/kWh »
> « Palier 2 Consommation supérieure à 1000 kWh/mois Consommation supérieure à 600 kWh/mois 13,2 ¢/kWh »
> « Période médiane Jours de semaine, de 11 h à 17 h Jours de semaine, de 7 h à 11 h et de 17 h à 19 h 14,6 ¢/kWh »
> « Période de pointe Jours de semaine, de 7 h à 11 h et de 17 h à 19 h Jours de semaine, de 11 h à 17 h 18,9 ¢/kWh »
> (même capture ; colonnes : hiver, du 1er novembre au 30 avril, puis été, du 1er mai au 31 octobre, puis le prix ; la période creuse est à 9,1 ¢/kWh)

| Période | Palier 1 | Palier 2 | Seuil du palier 1 | Creuse | Médiane | Pointe |
|---|---|---|---|---|---|---|
| novembre 2025 à avril 2026 | 12,0 ¢ | 14,2 ¢ | 1 000 kWh par mois | 9,8 ¢ | 15,7 ¢ | 20,3 ¢ |
| mai à octobre 2026 | 12,0 ¢ | 14,2 ¢ | 600 kWh par mois | 9,8 ¢ | 15,7 ¢ | 20,3 ¢ |
| novembre 2026 à avril 2027 | 11,2 ¢ | 13,2 ¢ | 1 000 kWh par mois | 9,1 ¢ | 14,6 ¢ | 18,9 ¢ |

Le plan selon l'heure de consommation demande la part de la consommation à chaque période ; la CEO en suppose une pour fixer ses prix (son rapport sur la GTR), mais son site ne répond pas à l'outil. Le plan par palier se calcule sur la seule consommation du mois (question 3).

### La livraison et les frais réglementaires d'Hydro Ottawa

Le barème de la CEO pour 2026, en vigueur le 1er janvier 2026 et appliqué à compter du 1er juin 2026 :

> « Hydro Ottawa Limited TARIFF OF RATES AND CHARGES Effective Date January 1, 2026 Implementation Date June 1, 2026 »
> « RESIDENTIAL SERVICE CLASSIFICATION » … « Service Charge $ 39.20 », « Rate Rider for recovery of 2026 Foregone Revenue (2026) - effective until May 31, 2027 $ 1.80 », « Smart Metering Entity Charge - effective until December 31, 2026 $ 0.42 », « Low Voltage Service Rate $/kWh 0.00007 », « Retail Transmission Rate - Network Service Rate $/kWh 0.0138 », « Retail Transmission Rate - Line and Transformation Connection Service Rate $/kWh 0.0078 », « Wholesale Market Service Rate (WMS) - not including CBR $/kWh 0.0041 », « Capacity Based Recovery (CBR) - Applicable for Class B Customers $/kWh 0.0006 », « Rural or Remote Electricity Rate Protection Charge (RRRP) $/kWh 0.0006 », « Standard Supply Service - Administrative Charge (if applicable) $ 0.25 »
> « Total Loss Factor - Secondary Metered Customer < 5,000 kW 1.0332 »
> (`oeb-hydro-ottawa-tarifs-2026`, capture `2026-11-26-oeb-hydro-ottawa-tarifs-2026`, annexe A, catégorie résidentielle, pages 1 et 17 du barème)

La même catégorie porte trois avenants de comptes d'écart en vigueur jusqu'au 31 décembre 2026 (« $ (1.19) » par mois, « $/kWh (0.0010) » et « $/kWh 0.0007 ») et un avenant de l'ajustement global « Applicable to Non-RPP Customers Only », qui ne vise pas un client de la GTR. La page d'Hydro Ottawa redonne ces montants par jour depuis le 1er juin 2026 (39,20 $ × 12 / 365 = 1,2888 $ par jour) : la facture est la même sur l'année.

**Ce qu'a payé un client de janvier à mai 2026 (interprétation 3).** Le barème de 2026 vaut depuis le 1er janvier, mais n'a été appliqué qu'au 1er juin ; l'avenant de 1,80 $ par mois, de juin 2026 à mai 2027, récupère le revenu des mois facturés à l'ancien barème. La recommandation : appliquer le barème de 2026 à toute l'année, sans cet avenant, qui ne fait que déplacer dans le temps le montant que l'année compte déjà. Un foyer arrivé en 2026 paie un peu plus que ce calcul de juin à décembre (au plus 12,60 $) et un peu moins de janvier à mai.

### La remise de l'Ontario pour l'électricité et la TVH

> « 1. L’article 2 du Règlement de l’Ontario 363/16 est modifié par remplacement de «13,1 %» par «23,5 %». » et « 4. (1) Sauf disposition contraire du présent article, le présent règlement entre en vigueur le dernier en date du 1er novembre 2025 et du jour de son dépôt. »
> (`ontario-reglement-230-25`, capture `2026-11-26-ontario-reglement-230-25`)

> « 1. L’article 2 du Règlement de l’Ontario 363/16 est modifié par remplacement de «23,5 %» par «15,7 %». » et « 3. Le présent règlement entre en vigueur le dernier en date du 1er novembre 2026 et du jour de son dépôt. »
> (`ontario-reglement-328-26`, capture `2026-11-26-ontario-reglement-328-26`)

> « Remise sur l'électricité en Ontario : Remise de 15,7 % appliquée avant taxes aux clients admissibles. » et « TVH (13 %) : Appliquée à la facture totale. »
> (`hydro-ottawa-facture-tarifs`, capture `2026-11-26-hydro-ottawa-facture-tarifs`, section « Autres frais et taxes »)

> « Ontario 13 % S/O »
> (`arc-taux-tps-tvh`, capture `2026-11-26-arc-taux-tps-tvh`, tableau « Taux de TPS/TVH et de TVP »)

Le règlement 230/25 a été déposé le 10 octobre 2025 : la remise de 23,5 % vaut du 1er novembre 2025 au 31 octobre 2026, celle de 15,7 % à compter du 1er novembre 2026 (interprétation 1 ; le règlement ne fixe pas de fin).

## 2. Gatineau : le tarif D d'Hydro-Québec

> « La structure du tarif D pour un abonnement hebdomadaire est la suivante : 46,154 ¢ de frais d’accès au réseau par jour compris dans la période de consommation plus 7,065 ¢ le kilowattheure pour l’énergie consommée jusqu’à concurrence du produit de 40 kilowattheures par le nombre de jours de la période de consommation et 11,142 ¢ le kilowattheure pour le reste de l’énergie consommée. »
> (`hydro-quebec-tarifs-electricite-2026`, capture `2026-11-26-hydro-quebec-tarifs-electricite-2026`, article 2.5, page 10 du document)

> « 2.5 2.5 Tarif D Frais d’accès au réseau, par jour 46,154 ¢ 46,154 ¢ 0,0 % Jusqu’à 40 kWh d’énergie par jour, par kWh 6,905 ¢ 7,065 ¢ 2,3 % Reste de l’énergie, par kWh 10,652 ¢ 11,142 ¢ 4,6 % »
> (`hydro-quebec-grille-tarifaire-2026`, capture `2026-11-26-hydro-quebec-grille-tarifaire-2026`, colonnes « Prix au 1er avril 2025 », « Prix au 1er avril 2026 », « Variation 2025-2026 »)

> « 1er avril : Les nouveaux tarifs entrent en vigueur. »
> (`hydro-quebec-prix-electricite`, capture `2026-11-26-hydro-quebec-prix-electricite`, section « Processus triennal auprès de la Régie de l’énergie »)

| Période | Frais d'accès au réseau | Jusqu'à 40 kWh par jour | Reste |
|---|---|---|---|
| avril 2025 à mars 2026 | 46,154 ¢ par jour | 6,905 ¢ | 10,652 ¢ |
| avril 2026 à mars 2027 | 46,154 ¢ par jour | 7,065 ¢ | 11,142 ¢ |

Le tarif D n'a pas de prix d'hiver : la tranche de 40 kWh se compte par jour de la période de consommation, toute l'année. La TPS et la TVQ s'ajoutent (section 6).

## 3. Les modes de chauffage des logements loués

Aucune source trouvée ne donne le mode de chauffage des seuls logements loués, ni de chaque ville. Les plus proches, de RNCan (B) : le parc des systèmes de chauffage des appartements de chaque province en 2023, et la source de chauffage des ménages d'Ottawa-Gatineau en 2019, propriétaires compris.

> « Électrique 68.2 77.2 78.1 78.9 79.6 80.3 80.7 » (part en %, 2000 puis 2018 à 2023) ; « Thermopompe 0.5 0.9 0.9 1.1 1.3 1.5 1.7 » ; « Gaz naturel – Efficacité élevée 0.7 5.1 5.0 5.0 5.0 5.0 5.0 »
> (`rncan-bdce-systemes-chauffage-appartements-quebec`, capture `2026-11-26-rncan-bdce-systemes-chauffage-appartements-quebec`, tableau 24, Québec)

> « Gaz naturel – Efficacité moyenne 19.6 15.0 13.4 11.8 10.3 9.0 7.8 » ; « Gaz naturel – Efficacité élevée 15.4 52.6 54.3 55.9 57.2 58.3 59.3 » ; « Électrique 17.8 24.9 25.5 25.9 26.1 26.3 26.4 »
> (`rncan-bdce-systemes-chauffage-appartements-ontario`, capture `2026-11-26-rncan-bdce-systemes-chauffage-appartements-ontario`, tableau 24, Ontario)

> « Ottawa − Gatineau, Ontario/Québec 685,132 A 4.58% 164,145 M 23.96% 422,038 A 61.60% − U − »
> (`rncan-eum-rmr-source-chauffage`, capture `2026-11-26-rncan-eum-rmr-source-chauffage`, tableau 4.2 de l'Enquête 2019 sur l'utilisation de l'énergie par les ménages : total, électricité, gaz naturel et propane, mazout)

**Ce qui l'emporte (interprétation 3).** À Gatineau, l'électricité, sans conteste. À Ottawa, le gaz naturel dans les appartements (67,1 % des systèmes de l'Ontario) comme dans l'ensemble des logements de la RMR. Mais un appartement chauffé au gaz l'est le plus souvent par la chaudière de l'immeuble, chauffage compris dans le loyer, et aucune source trouvée ne dit quel mode chauffe les logements loués d'Ottawa dont le locataire paie le chauffage. La SCHL ne publie pas la part des loyers chauffage compris (3.1, section 3), et le Recensement de Statistique Canada, qui refuse l'outil (3.1), non plus dans ses tableaux de logement.

## 4. Le gaz naturel à Ottawa : le tarif 1 d'Enbridge Gas

Ottawa est dans la zone tarifaire EGD d'Enbridge Gas ; ses tarifs, approuvés par la CEO, changent chaque trimestre (mécanisme trimestriel, le 1er janvier, avril, juillet et octobre). L'avis du 1er octobre 2026 :

> « Customer Charge $27.69 Monthly fee No change », « First 30 m³ 14.2691 ¢/m³ », « Next 55 m³ 13.4308 ¢/m³ », « Next 85 m³ 12.7744 ¢/m³ », « Over 170 m³ 12.2850 ¢/m³ », « Transportation to Enbridge 5.4818 ¢/m³ $1.32 », « Gas Supply Commodity Charge* 9.4741 ¢/m³ ($19.88) », « Cost Adjustment 0.5322 ¢/m³ $16.82 »
> (`enbridge-tarif-1-octobre-2026`, capture `2026-11-26-enbridge-tarif-1-octobre-2026`, tableau de l'avis ; la version française suit dans le même document)

Enbridge remplace cet avis à chaque trimestre : ceux du 1er janvier, du 1er avril et du 1er juillet 2026 ne sont plus sur son site. La CEO publie les avis trimestriels sur `oeb.ca`, qui ne répond pas à l'outil, mais les demandes et ordonnances trimestrielles sont dans son répertoire de documents réglementaires (`rds.oeb.ca`), qui répond : celle d'avril 2026 (EB-2026-0091) porte l'annexe B du manuel des tarifs (« EGD Rate 1 – Delivery Charges (commodity) (pg. 8) »). Le gaz étant retenu (question 2), la tâche a relevé les trois premiers trimestres de 2026 dans les décisions trimestrielles de la CEO de ce répertoire (EB-2025-0308, EB-2026-0091 et EB-2026-0156, recherche `CaseNumber:<dossier>`), sans téléchargement du mainteneur. Chaque trimestre ajoute une dizaine de valeurs (frais mensuels, quatre tranches de livraison par mois, transport, approvisionnement, ajustement, avenants), et la consommation de gaz demande un pouvoir calorifique cité pour passer des GJ de RNCan aux m³ de la facture.

## 5. La consommation d'un logement loué

**Aucune source B ne la donne par nombre de chambres.** Ce que les sources trouvées donnent :

**RNCan, Base de données complète sur la consommation d'énergie (2023), appartements de chaque province, par utilisation finale** (B) :

> « Chauffage des locaux 54.8 64.0 66.6 61.9 61.1 66.5 61.4 », « Chauffage de l'eau 20.2 16.2 16.3 17.2 17.2 17.4 17.7 », « Appareils ménagers 18.7 20.2 20.5 21.9 22.2 22.7 23.5 », « Éclairage 3.4 4.9 4.9 5.2 5.2 5.4 5.5 », « Climatisation 0.1 1.1 0.8 1.2 1.2 1.2 1.4 », « Nombre total de ménages (milliers) 1 401.1 1 604.8 1 619.4 1 633.2 1 646.9 1 661.1 1 675.3 »
> (`rncan-bdce-appartements-utilisation-quebec`, capture `2026-11-26-rncan-bdce-appartements-utilisation-quebec`, tableau 39, en PJ, 2000 puis 2018 à 2023)

> « Chauffage des locaux 45.1 48.0 49.9 45.1 43.6 46.0 42.1 », « Chauffage de l'eau 20.7 20.7 21.0 21.6 22.2 21.3 21.4 », « Appareils ménagers 13.5 12.3 12.7 13.2 13.9 12.9 13.6 », « Éclairage 2.1 3.1 3.2 3.3 3.5 3.2 3.4 », « Climatisation 0.4 2.0 1.4 2.1 2.0 1.7 1.5 », « Nombre total de ménages (milliers) 1 263.5 1 559.0 1 581.7 1 606.2 1 630.7 1 654.9 1 679.1 »
> (`rncan-bdce-appartements-utilisation-ontario`, capture `2026-11-26-rncan-bdce-appartements-utilisation-ontario`, tableau 39)

Par ménage en 2023 (interprétation 2 : l'énergie de l'année divisée par le nombre de ménages, 1 GJ valant 277,78 kWh) :

| Utilisation finale | Québec | Ontario |
|---|---|---|
| Chauffage des locaux | 36,65 GJ (10 181 kWh) | 25,07 GJ (6 965 kWh) |
| Chauffage de l'eau | 10,57 GJ (2 935 kWh) | 12,74 GJ (3 540 kWh) |
| Appareils ménagers | 14,03 GJ (3 896 kWh) | 8,10 GJ (2 250 kWh) |
| Éclairage | 3,28 GJ (912 kWh) | 2,02 GJ (562 kWh) |
| Climatisation | 0,84 GJ (232 kWh) | 0,89 GJ (248 kWh) |

C'est l'énergie de toutes les sources (au Québec, 87 % d'électricité ; en Ontario, 62 % de gaz), de tous les appartements, loués ou non, de toute la province, d'une année plus froide ou plus chaude que la normale (indice de degrés-jours de chauffage de 0,81 au Québec et de 0,79 en Ontario en 2023, même tableau). L'écart des appareils ménagers entre les deux provinces (14,03 GJ contre 8,10 GJ) est celui du modèle de RNCan ; aucune source trouvée ne l'explique.

**Hydro-Québec** publie la consommation moyenne d'électricité d'un logement de plex ou d'immeuble à logements multiples sans climatisation : 13 000 kWh par an, dont 49 % de chauffage des espaces, 22 % de chauffage de l'eau, 21 % d'électroménagers et d'appareils électroniques, 5 % d'éclairage et 3 % d'autres usages (14 000 kWh avec climatisation). Le chiffre est mesuré sur sa clientèle (B), mais la page (`https://www.hydroquebec.com/residentiel/espace-clients/consommation/outils/utilisation-electricite.html`) ne l'affiche qu'après qu'on a rempli son petit formulaire : `innerText` ne le lit pas, et l'outil de capture n'a pas d'option pour cliquer. Le citer demande une option de plus à l'outil (par exemple `--click <sélecteur>`, répétable), avec ses tests. Rien de tel n'existe pour Ottawa.

**L'Enquête 2019 sur l'utilisation de l'énergie par les ménages** (RNCan et Statistique Canada, B) donne, pour la RMR d'Ottawa-Gatineau entière, les deux côtés ensemble :

> « Ottawa − Gatineau, Ontario/Québec 92.9 A 113.8 A 45.9 A − − »
> (`rncan-eum-rmr-mode-occupation`, capture `2026-11-26-rncan-eum-rmr-mode-occupation`, tableau 5.7 : consommation moyenne d'énergie du ménage en GJ, tous, propriétaires, locataires)

> « Ottawa − Gatineau, Ontario/Québec 137.8 A 163.4 A 145.6 A 83.5 A − U »
> (`rncan-eum-rmr-superficie-type-logement`, capture `2026-11-26-rncan-eum-rmr-superficie-type-logement`, tableau 2.5 : superficie moyenne chauffée en m², tous, maison individuelle, maison jumelée ou en rangée, immeuble résidentiel bas ou tour d'habitation)

Un ménage locataire de la RMR consomme 45,9 GJ par an (12 750 kWh), toutes sources. L'enquête ne sépare pas Ottawa de Gatineau, ni l'énergie payée par le locataire de celle de l'immeuble.

**Par nombre de chambres.** Aucune des trois ne publie la consommation, ni la superficie, selon le nombre de chambres. Une estimation D devrait supposer la superficie d'un studio, d'un logement d'une, de deux et de trois chambres ou plus, qu'aucune source trouvée ne donne : ce serait inventer le facteur (question 1).

## 6. Les taxes de la facture et le format de `data/`

**Les taxes.** L'électricité et le gaz naturel ne sont ni détaxés ni exonérés : la TVH s'applique à toute la facture d'Hydro Ottawa (citation de la section 1), après la remise de l'Ontario, et à celle d'Enbridge ; la TPS et la TVQ à celle d'Hydro-Québec.

> « Québec 5 % 9,975 % »
> (`arc-taux-tps-tvh`, capture `2026-11-26-arc-taux-tps-tvh`, tableau « Taux de TPS/TVH et de TVP » : la TPS, puis la taxe provinciale)

Hydro-Québec ne dit pas sur une page capturée que sa facture porte la TPS et la TVQ ; Revenu Québec, qui le dirait, refuse l'outil (HTTP 403). La règle est d'interprétation 3 (la fourniture d'électricité est taxable), et la TVQ citée sur la page de l'ARC, qui la donne pour les provinces hors de la TVH sans la fixer (question 4).

**Recommandation pour 3.7.** Le poste « Électricité et chauffage » compte ses taxes, comme la facture : le panier de 3.7 écarte l'électricité et le chauffage, et ne les taxe pas une seconde fois. Les taux sont ceux que 3.7 relèvera aussi : pour ne les écrire qu'une fois, la tâche de données les écrit dans les fichiers que 3.7 propose (`data/2026/federal/sales-tax.json` pour la TPS, `ontario/sales-tax.json` pour la TVH, `quebec/sales-tax.json` pour la TVQ), et 3.7 y ajoute son panier.

**Le format de `data/` suffit** (journal HardSlice : rien, le format est celui du dépôt) :

- la tranche de 40 kWh par jour du tarif D est une valeur citée (`firstBlockDailyKWh`), que le calcul multiplie par les jours ;
- le seuil des paliers de l'Ontario change le 1er mai et le 1er novembre : une liste `periods` de trois éléments, le seuil et les prix dans chacun, couvre 2026 sans forme nouvelle ;
- des périodes qui ne suivent pas l'année civile (novembre à avril, avril à mars) s'écrivent déjà : `EffectivePeriods` ne demande que des mois qui se suivent ;
- les tranches de livraison d'Enbridge, par mois, sont des tranches `{ upTo, price }` comme celles de l'impôt.

Un tarif porte sa période d'effet et ne vieillit pas dans sa période : ses valeurs n'ont pas de `validUntil`, réservé à un prix affiché comme un loyer (3.2). La comparaison de 2027 lira les fichiers de 2027.

## 7. Les décisions attendues, et la recommandation

1. **La consommation.** (a) Recommandée : la consommation moyenne d'un appartement de la province par utilisation finale (RNCan, 2023, B, interprétation 2), la même pour tout nombre de chambres, l'hypothèse du poste le disant ; la même source des deux côtés, la plus récente. (b) Côté Gatineau, la mesure d'Hydro-Québec (13 000 kWh, un logement de plex ou d'immeuble), en ajoutant `--click` à l'outil ; Ottawa garde (a), et les deux côtés ne viennent plus de la même source. (c) Une estimation D par nombre de chambres, avec sa méthode dans `docs/methods/` : seulement si le mainteneur donne la règle de la superficie ou du facteur, qu'aucune source ne donne.
2. **Le mode de chauffage quand il n'est pas compris.** (a) Recommandée : celui qui l'emporte de chaque côté, fixé, sans choix du foyer en v1 : le gaz naturel d'Enbridge à Ottawa (relevé dans `rds.oeb.ca`, section 4), l'électricité d'Hydro-Québec à Gatineau ; l'hypothèse dit que le mode des logements loués n'est pas mesuré. (b) Le foyer choisit, à Ottawa, l'électricité ou le gaz (le format du logement de 3.4 nomme « le mode de chauffage »). (c) L'électricité des deux côtés, sans gaz : le plus simple, mais contraire au mode qui l'emporte à Ottawa.
   Et ce que « chauffage compris » couvre : recommandé, le chauffage des locaux et de l'eau (la chaudière de l'immeuble chauffe les deux), le poste comptant alors les appareils, l'éclairage et la climatisation ; sinon, le chauffage des locaux seul.
3. **Le plan de prix de l'Ontario.** (a) Recommandé : le plan par palier, qui se calcule sur la consommation du mois ; l'hypothèse dit que le plan par défaut est selon l'heure de consommation et que le foyer peut choisir. (b) Le plan selon l'heure de consommation, avec une répartition des heures que la tâche devra sourcer (le rapport de la CEO sur `oeb.ca`, téléchargé par le mainteneur) ou estimer (D).
4. **La TVQ.** (a) Recommandée : citée sur la page de l'ARC (A), interprétation 1, la justification disant que l'ARC la donne sans la fixer. (b) Une page de Revenu Québec imprimée en PDF par le mainteneur et enregistrée avec `--file`.
5. **L'autorité des pages d'Hydro Ottawa et d'Enbridge.** Recommandée : A, comme l'ARC pour les crédits de l'Ontario, puisque le distributeur facture les prix et frais que la CEO fixe ou lui approuve ; le barème de la CEO (`rds.oeb.ca`) reste la source de chaque frais de livraison. Sinon, C, et les prix de novembre 2026 attendent un document de la CEO.
6. **Le barème d'Hydro Ottawa de janvier à mai 2026** : celui de 2026, appliqué à toute l'année, sans l'avenant du revenu perdu (section 1, interprétation 3). Sinon, l'ancien barème de janvier à mai et l'avenant de juin à décembre, qui demandent le barème de 2025.

**Ce qui refuse l'outil** : `oeb.ca` ne répond pas depuis le VPS (connexion qui n'aboutit pas, en HTTP comme dans Chromium), ni Revenu Québec (403). Aucun téléchargement n'est nécessaire avec les recommandations : les prix de la CEO se lisent sur sa fiche et sur la page d'Hydro Ottawa, les tarifs d'Enbridge dans `rds.oeb.ca`. Avec 3 (b), le mainteneur télécharge le rapport sur la GTR de la CEO d'octobre 2026 ; avec 4 (b), une page de Revenu Québec.

## Pour la suite : les valeurs écrites

La tâche 3.3 a écrit, avec les recommandations (noms exacts et valeurs dans son « Résultat ») :

- `data/2026/ottawa/electricity.json` : `periods` (trois périodes : prix des paliers et leur seuil, remise de l'Ontario), `delivery` (frais mensuels et par kWh du barème de 2026, sans l'avenant du revenu perdu ni celui de l'ajustement global), `regulatory`, `totalLossFactor` ;
- `data/2026/gatineau/electricity.json` : `firstBlockDailyKwh` (40) et `periods` (deux périodes : frais d'accès au réseau par jour, prix de la première tranche et du reste), en dollars ;
- `data/2026/ottawa/natural-gas.json` : `periods` (les quatre trimestres d'Enbridge) et le pouvoir calorifique ;
- `data/2026/ottawa/energy-use.json` et `data/2026/gatineau/energy-use.json` : la consommation d'un appartement de la province par utilisation finale ;
- `data/2026/federal/sales-tax.json` (`gstRate`), `ontario/sales-tax.json` (`hstRate`), `quebec/sales-tax.json` (`qstRate`).

Pour 3.4 : le calculateur de facture de la CEO (`oeb.ca`) ne répond pas à l'outil ; Hydro-Québec n'a pas de calculateur sans adresse. Les lignes de l'électricité se vérifieront par leur feuille et leurs citations, sauf un oracle trouvé alors.

## Ce qui reste à confirmer

- La contre-vérification de chaque citation par le mainteneur, et l'autorité des pages d'Hydro Ottawa et d'Enbridge.
- Le mode de chauffage des logements loués d'Ottawa dont le locataire paie le chauffage, et la part des loyers chauffage compris de chaque côté : aucune source trouvée.
- Les prix de la CEO du 1er novembre 2026 lus sur un document de la CEO (`oeb.ca`).
- Les conditions de reproduction des documents capturés dans un dépôt public (spec, question ouverte 4).
