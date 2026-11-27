# Bilan de la phase 3 : coût de la vie

Écrit le 27 novembre 2026, à la fin de la tâche 3.16 de [`../product/roadmap.md`](../product/roadmap.md), sur le modèle des bilans des phases [1](phase-1.md) et [2](phase-2.md). Il sert au mainteneur : ce que la chaîne a donné, ce qui attend sa contre-vérification (les prix courants et leurs dates de validité d'abord), et ce que la phase a appris de HardSlice. Les tableaux complets des valeurs relevées sont dans les « Résultat » des tâches 3.2, 3.3, 3.7, 3.11 et 3.12 de la feuille de route, et les recherches dans [`loyers.md`](loyers.md), [`electricite-chauffage.md`](electricite-chauffage.md), [`auto.md`](auto.md), [`transport-en-commun.md`](transport-en-commun.md) et [`au-dela-de-l-argent.md`](au-dela-de-l-argent.md), les méthodes dans [`../methods/panier.md`](../methods/panier.md) et [`../methods/assurance-auto.md`](../methods/assurance-auto.md) ; ce bilan en garde ce qui demande une décision ou un œil.

Le but de la phase était d'ajouter à la comparaison ce que le foyer dépense de chaque côté de la rivière : le loyer de son quartier, l'électricité et le chauffage, les taxes de vente sur un panier estimé, l'auto, le transport en commun et les jours de télétravail ; puis « au-delà de l'argent », sourcé. Il est atteint : `GET /comparisons` sert les 48 cas de référence au cent, avec les huit postes en argent de la spec (impôts et cotisations, garde des enfants, allocations et crédits remboursables, loyer, électricité et chauffage, taxes de vente, auto, transport en commun), la trésorerie de chaque adulte qui travaille de l'autre côté, les hypothèses, la trace, les sources et l'édition ; `GET /housing/neighbourhoods` donne les quartiers du formulaire ; `data/beyond-money/2026.json` tient les treize points d'« au-delà de l'argent ». Les manques connus et décidés de la phase 2 restent (l'Allocation famille, l'ACT du Québec) ; la phase n'en ajoute qu'un, décidé aussi : le transport en commun des enfants. Rien n'est encore publiable : tout est « À confirmer » tant que le mainteneur n'a pas contre-vérifié (spec, section 4), et les prix courants le redeviendront le 1er janvier 2027.

## 1. Ce que la chaîne a donné

### Les données

Trente-cinq fichiers dans `data/2026/` (seize à la fin de la phase 2), 782 valeurs citées (274), chacune avec son texte exact retrouvé dans sa capture par le test des citations. La phase en a ajouté 508, toutes dans dix-neuf fichiers nouveaux, les premiers des juridictions municipales (`ottawa`, `gatineau`) ; aucun fichier de la phase 2 n'a changé.

| Fichiers | Tâche | Valeurs ajoutées | Interprétation 1 | 2 | 3 | `validUntil` |
|---|---|---|---|---|---|---|
| `ottawa/rent.json`, `gatineau/rent.json` | 3.2 | 113 | 113 | 0 | 0 | 113 |
| `ottawa/electricity.json`, `gatineau/electricity.json` | 3.3 | 52 | 40 | 8 | 4 | 0 |
| `ottawa/natural-gas.json` | 3.3 | 61 | 37 | 18 | 6 | 0 |
| `ottawa/energy-use.json`, `gatineau/energy-use.json` | 3.3 | 10 | 0 | 10 | 0 | 0 |
| `federal/sales-tax.json`, `ontario/sales-tax.json`, `quebec/sales-tax.json` (taux généraux) | 3.3 | 3 | 3 | 0 | 0 | 0 |
| `federal/household-spending.json` | 3.7 | 213 | 213 | 0 | 0 | 0 |
| les trois `sales-tax.json` (règles du panier) | 3.7 | 21 | 3 | 8 | 10 | 0 |
| `ontario/vehicle.json`, `quebec/vehicle.json`, `gatineau/vehicle.json`, `federal/vehicle.json` | 3.11 | 14 | 9 | 0 | 5 | 2 |
| `ottawa/fuel.json`, `gatineau/fuel.json` | 3.11 | 2 | 0 | 2 | 0 | 2 |
| `ottawa/transit.json`, `gatineau/transit.json` | 3.12 | 19 | 16 | 0 | 3 | 0 |
| **Phase 3** | | **508** | **434** | **46** | **28** | **117** |
| **Total à la fin de la phase** | | **782** | **673** | **58** | **51** | **117** |

- **Les prix courants** : 117 valeurs portent `validUntil` au 2026-12-31 (D3), les seules du dépôt : les 113 loyers de la SCHL, les deux primes d'assurance estimées et les deux prix de l'essence. Les tarifs (Hydro Ottawa, Hydro-Québec, Enbridge, OC Transpo, la STO, la réduction de la SAAQ, la TVQ des articles en papier) portent leur période d'effet et ne vieillissent pas dans leur période.
- Le registre `data/sources.json` compte 188 sources (82 à la fin de la phase 2) : 106 de plus, dont 60 d'autorité A, 36 de B (la SCHL, Statistique Canada, RNCan, la Régie de l'énergie), 8 de C (Zumper, le GAA, le BAC) et les 2 premières de D (`estimation-assurance-auto-ottawa`, `estimation-assurance-auto-gatineau`). Des 106 : 41 donnent des valeurs, 33 ne servent qu'à « au-delà de l'argent », 32 fondent une règle ou une méthode sans valeur citée (le BAC, les régions du GAA, Zumper, la page de la STO sur OC Transpo, le programme FIDÉLITÉ...).
- Les documents qui portent le plus de valeurs : les cinq tableaux de Statistique Canada de l'Enquête sur les dépenses des ménages et de l'IPC (213), les quatre tableaux de quartiers et de subdivisions de la SCHL (113), les trois décisions trimestrielles de la CEO et l'avis d'octobre d'Enbridge (61), les pages de la CEO et d'Hydro Ottawa (37). Rouvrir ces quatre groupes couvre plus de la moitié de la contre-vérification de la phase.
- `data/captures/` compte 352 captures (218) : 134 de plus, 110 de sources et 24 relevés d'oracle. Les 110 : 95 pages et 29 PDF par Chromium, 8 par le client HTTP honnête `--http` (Statistique Canada, nouveau en 3.7 : 7 CSV et une page), 2 téléchargements du mainteneur (`--file` : la SAAQ et l'ARSF, en 3.11, après deux essais de PDF sans texte, restés sur `main` sans être cités).
- **Les sites qui refusent l'outil**, chacun contourné par une autre source officielle ou par le mainteneur, jamais par l'outil : OC Transpo et `ottawa.ca` (HTTP 403 : les tarifs viennent du budget adopté sur `documents.ottawa.ca`), Statistique Canada (Chromium refusé, `--http` accepté), Revenu Québec (remplacé par les « Dépenses fiscales » de Finances Québec), la SAAQ (vérification anti-robot), l'ARSF et l'AMF (403), la RAMQ (le délai de carence cité par la CDPDJ et la loi), Rentals.ca et liv.rent (403 et 405).
- **La première estimation D** : la prime d'assurance auto, une par côté et par auto (méthode `docs/methods/assurance-auto.md`), dont la forme est écrite dans `data/README.md` (« Estimations ») et vérifiée par `Estimates` : l'adresse d'une source D est une méthode de `docs/methods/` qui existe, et chaque citation qui la nomme est d'interprétation 3. La limite de 2.9 reste : une estimation qui lirait plusieurs captures pour une valeur n'a pas de forme. Le panier des taxes de vente a sa méthode (`docs/methods/panier.md`) mais n'est pas une estimation D : ses valeurs sont celles de Statistique Canada (B), lues telles quelles.
- **Trois formes nouvelles** du format de `data/` (`data/README.md`) : les tables de loyers (`RentTables` : la clé d'un quartier dérivée du nom de la ligne de la SCHL, la citation qui s'arrête à la colonne du loyer), le jour d'une borne de période (`{ year, month, day }`, 3.7), et un fichier de points cités hors du catalogue, `data/beyond-money/2026.json` (3.15, `BeyondMoneyTests`) : treize points, 62 citations (56 d'interprétation 1, 6 d'interprétation 3), que l'API ne lit pas et que l'édition ne compte pas.
- **Sept valeurs ne sont lues par aucun calcul**, en plus des seize de la phase 2 : les tarifs des enfants des deux réseaux (trois à Ottawa, quatre à Gatineau), qui attendent la décision de compter leur transport (3.12).

Les 74 valeurs de la phase qui ne sont pas lues telles quelles, par groupe :

| Groupe | Valeurs | Niveau | Ce qui est interprété |
|---|---|---|---|
| Fins des périodes des tarifs (Hydro Ottawa, Hydro-Québec, Enbridge) | 14 | 2 | Le mois qui précède le changement de prix suivant. |
| Tranches de livraison d'Enbridge (`deliveryBlocks[].upTo`) | 12 | 2 | Les plafonds cumulés des tranches, de 30, 85 et 170 m³ par mois. |
| `ottawa/energy-use.json`, `gatineau/energy-use.json` | 10 | 2 | L'énergie de l'année par utilisation finale (RNCan, 2023) divisée par le nombre d'appartements de la province. |
| Bornes des périodes de la TVQ des autres articles en papier | 8 | 2 | Le 14 et le 15 juillet 2026 déduits de « après le 14 juillet 2026 », l'année du fichier pour le reste. |
| `ottawa/fuel.json`, `gatineau/fuel.json` | 2 | 2 | La moyenne des dix mois publiés de 2026 (Statistique Canada) et la moyenne cumulative de l'Outaouais (Régie de l'énergie). |
| `ottawa/electricity.json` : le seuil d'été de 600 kWh, les prix de l'hiver 2025-2026 appliqués à l'été 2026, les frais de 0,25 $ du service d'approvisionnement standard | 4 | 3 | Une page sans année, et la règle de la CEO qui ne change ses prix que le 1er novembre. |
| `ottawa/natural-gas.json` : les frais de transport sans celui de Dawn (trois trimestres), la fin du trimestre d'octobre en décembre, le pouvoir calorifique de 39,08 MJ/m³ | 6 | 3 | Ce qui vise un client qui achète son gaz à Enbridge ; le mécanisme trimestriel ; le facteur de conversion de la CEO. |
| `federal/sales-tax.json` `$.taxableStoreFood.*` | 6 | 3 | Les six catégories de l'EDM lues comme les exemples taxables du guide RC4022 (boissons gazeuses, confiseries, croustilles). |
| `ontario/sales-tax.json` `$.pointOfSaleRebates.*`, `quebec/sales-tax.json` `$.basketRates.books` et le taux nul du papier après le 14 juillet | 4 | 3 | La catégorie de l'EDM que couvre chaque remise ou détaxation. |
| `ontario/vehicle.json` `$.insurancePremium`, `quebec/vehicle.json` `$.insurancePremium` | 2 | 3 | Les deux estimations D : la prime moyenne de l'Ontario de l'ARSF (2 218 $) et celle des dommages matériels du GAA (1 067 $), la même par auto. |
| `quebec/vehicle.json` : l'immatriculation d'une municipalité desservie, le permis payé chaque année, la réduction de 50 $ comptée au mois | 3 | 3 | Gatineau desservie par le transport en commun ; le paiement annuel du permis ; la décision 3 de 3.10. |
| `ottawa/transit.json` (fin de la période en décembre), `gatineau/transit.json` `$.childFreeUpToAge` | 3 | 3 | Le tarif de l'année jusqu'au budget suivant ; l'enfant supposé accompagné. |

### Les décisions du mainteneur pendant la phase

Chacune est écrite dans la tâche qui l'a demandée et reprise dans « Avant de créer les tâches » de la phase 3 :

- la mise à niveau vers `0.3.0-preview.3` en tête de la phase (3.H), puis l'ordre de la file : E et 3.5 d'abord, le logement de bout en bout, puis les taxes de vente et le transport ;
- **la source des loyers** (question 1 de la spec, tranchée et écrite dans la spec) : le loyer moyen de l'Enquête sur les logements locatifs de la SCHL d'octobre N-1, sans correction, 25 quartiers à Ottawa et 9 à Gatineau, plus la moyenne de la ville, le loyer indépendant du chauffage, les cotes « d » écrites (3.1) ;
- **l'électricité et le chauffage** : les six recommandations de `electricite-chauffage.md` (3.3), dont la même consommation pour tout nombre de chambres, le mode de chauffage fixé de chaque côté (le gaz d'Enbridge à Ottawa, l'électricité à Gatineau) et le plan par paliers de l'Ontario ;
- **le panier** : les huit recommandations de `panier.md` (3.7), le même panier des deux côtés, situé par le revenu d'emploi ;
- **l'assurance auto** (question 2 de la spec) : une estimation D par auto et par côté (3.10), et trois autres recommandations : le carburant de l'Outaouais pour Gatineau, la réduction de 50 $ comptée au mois de l'année civile, un permis par auto au plus un par adulte ;
- les cas du coût de la vie (3.4, 3.8, 3.13), `HouseholdBudget` groupé avant le logement (3.5), `GetNeighbourhoods` retenue (3.6), le versement spécial du Québec écarté (E), la question 3 de la spec tranchée.

### Les cas de référence

48 cas (`data/reference-cases/2026/`) et leurs feuilles (`docs/reference-cases/2026/`), 4 674 lignes (3 030), sous 179 identifiants de ligne stables (139) : 20 du logement (`housing.*`, `electricity.*`, `natural-gas.*`), 10 des taxes de vente (`sales-tax.*`), 10 du transport (`car.*`, `transit.*`).

| Cas | Tâche | Ce qu'ils exercent |
|---|---|---|
| `<côté>-housing-single-<quartier>-55000` et `<côté>-housing-family-<quartier>-85000-55000`, à la moyenne de la ville et à Orléans Est ou au Plateau (huit) | 3.4 | Le loyer d'une chambre chauffage compris et de trois chambres chauffage non compris, l'électricité, le gaz naturel à Ottawa, le CIOCEIF au loyer du quartier. |
| Les 44 cas, une partie « Taxes de vente » chacun (374 lignes) | 3.8 | Le panier situé par le revenu et le type de ménage, ses quatre traitements, la TVH à Ottawa, la TPS et la TVQ à Gatineau. |
| `<côté>-transport-commuter-55000` et `<côté>-transport-family-85000-55000` (quatre) | 3.13 | Le transport en commun d'une rive à l'autre, trois jours au bureau ; deux autos de 15 000 et 8 000 km. |

Ce que donnent les foyers de la phase, sur ce qu'il reste par an (le revenu d'emploi moins les impôts, les cotisations, la garde, le loyer, l'énergie, les taxes de vente, l'auto et le transport en commun, plus les prestations ; à Gatineau sans l'Allocation famille) :

| Foyer | Reste à Ottawa | Reste à Gatineau | Écart (Gatineau moins Ottawa) |
|---|---|---|---|
| Personne seule, 55 000 $, une chambre à la moyenne de la ville, chauffage compris | 21 799,62 $ | 23 289,98 $ | +1 490,36 $ |
| La même, à Orléans Est et au Plateau | 17 013,30 $ | 19 713,98 $ | +2 700,68 $ |
| Famille de 85 000 $ et 55 000 $, deux enfants en garde subventionnée, trois chambres à la moyenne, chauffage non compris | 76 569,80 $ | 80 663,24 $ | +4 093,44 $ |
| La même, à Orléans Est et au Plateau | 68 313,80 $ | 74 651,24 $ | +6 337,44 $ |
| La famille à la moyenne, avec deux autos | 69 205,75 $ | 74 771,28 $ | +5 565,53 $ |
| Personne seule, 55 000 $, employeur de l'autre côté, en transport en commun trois jours par semaine (le cas inverse à Ottawa, le navetteur à Gatineau) | 20 390,11 $ | 22 185,56 $ | +1 795,45 $ |

- **Le logement renverse l'écart.** Sans logement, chaque paire de la phase 2 garde plus à Ottawa, et les taxes de vente creusent cet écart (de −1 233,45 $ à −9 523,47 $, à Ottawa avec le CIOCEIF du loyer de 18 000 $ de l'hypothèse des cas). Avec un logement, chaque foyer de la phase garde plus à Gatineau : le loyer de la SCHL y est de 2 844 $ à 9 108 $ moins cher par an, plus que l'écart des impôts. Pour la personne seule à la moyenne : 1 629,70 $ d'impôts et de cotisations de plus à Gatineau, 453,08 $ de prestations de plus, 2 844,00 $ de loyer et 208,18 $ d'énergie de moins, 385,20 $ de taxes de vente de plus. Pour la famille avec deux autos : 7 062,11 $ d'impôts de plus à Gatineau, 5 642,82 $ de garde de moins, 367,46 $ de prestations de moins, 6 864,00 $ de loyer de moins, 317,88 $ d'énergie et 665,93 $ de taxes de vente de plus, 1 472,09 $ d'auto de moins.
- **Le loyer est le chiffre le plus fragile du résultat** : c'est la moyenne de tous les logements loués, sous le loyer qu'un nouvel arrivant trouve affiché (de 15 % à 30 % de plus des deux côtés, selon des sources qui ne s'accordent pas sur le côté où l'écart est le plus grand, `loyers.md`, section 4). L'hypothèse `housing.rent-source` le dit, et « au-delà de l'argent » donne les règles de hausse.
- **L'énergie** : chauffage compris, 809,11 $ à Ottawa et 600,93 $ à Gatineau ; sans lui, 1 506,04 $ (électricité et gaz) et 1 823,92 $ (tout à l'électricité). Aucune facture des cas ne passe un palier d'Hydro Ottawa ; la famille de Gatineau passe la tranche de 40 kWh par jour.
- **Les taxes de vente** : Gatineau paie de 284,13 $ (30 000 $) à 761,20 $ (250 000 $) de plus par an, le même panier des deux côtés.
- **L'auto** coûte moins à Gatineau (5 891,96 $ contre 7 364,05 $ pour les deux autos), parce que la prime estimée y est de 1 067 $ contre 2 218 $ : le préjudice corporel s'y paie à la SAAQ avec l'immatriculation (247,41 $ par auto). L'écart dépend donc d'abord de deux estimations D.
- **Le transport en commun** : 1 263,60 $ des deux côtés à trois jours au bureau d'une rive à l'autre ; à cinq jours, 1 662,00 $ à Ottawa et 1 398,00 $ à Gatineau.
- **L'Allocation famille manque toujours** aux familles de Gatineau (de 3 134 $ à 3 785 $ selon Finances Québec) : elle creuserait encore l'écart en faveur de Gatineau.

### Les oracles

112 relevés (88), 1 771 comparaisons ligne à ligne (1 332), chacune vérifiée par les tests du calcul. Les 24 relevés de la phase (16 en 3.4, 8 en 3.13) sont pris par les parcours existants, sans en étendre aucun : `cra-cfbc` saisit déjà le loyer du cas, et aucun calculateur ne lit les autos ni le transport en commun, qui ne changent aucun impôt ni aucune prestation. Les 189 écarts de plus d'un dollar (156) sont tous expliqués : les 33 de plus sont ceux des cas repris, avec les mêmes explications.

- **Aucune ligne du coût de la vie n'a d'oracle.** Le loyer (aucun calculateur ne donne le loyer d'un quartier), l'électricité (la calculatrice de la CEO ne répond pas à l'outil, celle d'Hydro Ottawa est réservée à ses clients, Hydro-Québec demande une adresse), le gaz (Enbridge n'en publie pas), le panier (la calculatrice de l'ARC multiplie un montant saisi par un taux), l'auto (la SAAQ refuse l'outil, aucun calculateur ne cote une prime) et le transport en commun (aucun calculateur de tarif) ne se vérifient que par leur feuille et leurs citations. Seul le mainteneur peut relire ces lignes contre une autre lecture que celle de l'agent.
- **La seule ligne nouvelle relevée sur un oracle** est le CIOCEIF au loyer du quartier : le calculateur de prestations de l'ARC donne 237,48 $ et 335,16 $, 0,04 $ sous la feuille (douze versements mensuels tronqués au cent).

### Le calcul et l'API

- Sept modules : `Housing` (3.6) et `Transportation` (3.14), nés d'`add-module` pendant la phase, rejoignent les cinq de la phase 2. Leurs contrats se construisent au démarrage par `AddSingletonBuiltAtStart` depuis le catalogue, dans un ordre libre de `Program.cs`.
- 57 value objects de plus, tous nés de `hardslice-value-object --fields` (22 dans `Housing`, 14 dans `Transportation`, 14 dans `Taxation` dont `TaxationParameters`, 7 dans `Comparison` : les cinq `Cited<Module>`, `CitedRent` et `CitedBasketValue`) ; cinq énumérations écrites à la main (`City`, `Bedrooms`, `BasketCategory`, `BasketHousehold`, `BasketTreatment`) ; un service du domaine statique (`BasketCategories`) ; quatre services de contrat (`HousingReference`, `HousingNames`, `SalesTaxReference`, `TransportationReference`). `EffectivePeriod`, la période d'effet au mois, est partagée par `Housing` et `Transportation` ; `SalesTaxPeriod` la borne au jour.
- `HouseholdBudget` est passé de 33 paramètres à 4 (3.5), puis à 6 : `HouseholdBudget(CitedTaxation, CitedChildcare, CitedBenefits, CitedHousing, CitedTransportation, ReferenceEdition)`. Chaque module nouveau a ajouté un paramètre ; les taxes de vente, un champ de `TaxationParameters` sans toucher au constructeur.
- `GET /comparisons` gagne le logement (`bedrooms`, `ottawaNeighbourhood`, `gatineauNeighbourhood`, `heatingIncluded`), les autos (`car` répété, erreur `car[<index>]`) et le transport en commun de chaque adulte (`transitTeleworkDays`, `secondTransitTeleworkDays`), cinq postes (`rent`, `electricity-and-heating`, `sales-tax`, toujours présent, `car`, `transit`), les champs `dwelling`, `cars` et `adults[].transit`, omis sans eux, et quinze hypothèses (cinq du logement, quatre des taxes de vente, six du transport). Le CIOCEIF est servi avec un logement. `GET /housing/neighbourhoods?year=` est né de `--result computed-many`, et `GetSources` en a été régénérée (3.H).
- Chaque cas exact au cent par les tests et par HTTP ; aucune valeur attendue n'a changé. À chaque changement de forme, les réponses existantes comparées octet pour octet avant et après (au `traceId` près pour un 400) : 51 en 3.H, 76 en 3.5, 46 en 3.6, 60 en 3.14, toutes identiques.
- `bash scripts/check.sh` à la fin de la phase : 2 833 tests unitaires, 91 d'architecture, 185 d'intégration (1 951, 91 et 122 à la fin de la phase 2) ; `pnpm --dir tools/capture test` : 114 tests (95), outil passé de la version 0.8.0 à 0.9.0 (`--http`, `--zip-entry`, `--csv-where`).

### Ce qui reste « À confirmer », et pourquoi

1. **Toutes les valeurs et tous les cas** : les 782 citations des données, les 62 d'« au-delà de l'argent » et les 48 cas sont `captured` par un agent. Aucun n'a encore été contre-vérifié.
2. **Les 51 interprétations 3 des données** (14 de la phase 1, 9 de la phase 2, 28 de la phase 3) et les 6 d'« au-delà de l'argent » demandent la revue du mainteneur ; les 58 interprétations 2, sa contre-vérification.
3. **Les prix courants vieillissent le 1er janvier 2027** : passé le 2026-12-31, les 117 valeurs à `validUntil` s'affichent « À confirmer » même contre-vérifiées. Les postes « Loyer » et « Auto » de 2026 le seront tous ; seules les données de 2027 (phase 5) les en sortiront.
4. **Les estimations** : les deux primes d'assurance sont d'autorité D et d'interprétation 3 ; même revues, le poste « Auto » ne dépassera pas « Estimation ». L'écart entre la moyenne de la province et la prime d'Ottawa ou de Gatineau n'est publié nulle part.
5. **Ce que la comparaison ne calcule pas encore**, chaque fois dit dans les hypothèses de la réponse : l'Allocation famille, l'ACT à Gatineau et le supplément de l'ACEBE de 2027 (phase 2) ; et, nouveaux, le transport en commun des enfants (`transit.rule`), le plan de l'Ontario selon l'heure de consommation (`housing.ontario-tiered-plan`), l'achat, l'entretien et le stationnement de l'auto (`car.exclusions`), le loyer affiché d'un nouvel arrivant (`housing.rent-source`).
6. **Une règle proposée, pas encore validée** : celle du transport en commun et du télétravail (3.12), avec sa question ouverte (l'abonnement de la STO pour un adulte d'Ottawa qui travaille à Gatineau).
7. **Les hypothèses des profils**, écrites dans chaque cas, en plus de celles des phases 1 et 2 : l'appartement moyen de la province pour tout nombre de chambres, réparti uniformément sur l'année ; le gaz d'Enbridge à Ottawa et l'électricité à Gatineau quand le loyer ne comprend pas le chauffage ; le panier du Canada, acheté du côté où le foyer vit ; une voiture de tourisme à essence, la consommation moyenne du Canada, les prix moyens de l'année ; un aller-retour par jour au bureau, 52 semaines, le tarif adulte par carte.

## 2. Ce qui attend le mainteneur

### Contre-vérifier (P3), les prix courants d'abord

La procédure est [`../sources/contre-verification.md`](../sources/contre-verification.md). Dans l'ordre où le temps presse :

1. **Les prix courants, avant le 31 décembre 2026**, après quoi ils s'affichent « À confirmer » de toute façon :
   - les **113 loyers** de la SCHL (enquête d'octobre 2025), dans quatre captures (`2026-11-26-schl-loyers-quartiers-ottawa`, `-gatineau`, `2026-11-26-schl-loyers-subdivisions-ottawa`, `-gatineau`) : la contre-vérification la plus rentable de la phase, une ligne de tableau par citation ;
   - les **deux primes d'assurance** (ARSF, juin 2026 ; GAA, 2025) : interprétations 3 et estimations D, à revoir sur la méthode `assurance-auto.md` ;
   - les **deux prix de l'essence** (Statistique Canada pour Ottawa, Régie de l'énergie pour l'Outaouais, janvier à octobre 2026) : interprétations 2, à refaire sur les mois publiés.
2. **Les tarifs datés par leurs périodes** : Hydro Ottawa et la CEO (trois périodes, dont les prix du 1er novembre 2026 à relire sur un document de `oeb.ca`), Hydro-Québec (deux), Enbridge (quatre trimestres), OC Transpo et la STO de 2026, la SAAQ et la taxe de la Ville de Gatineau de 2026, la réduction de septembre 2026 à août 2027, la TVQ des articles en papier.
3. **Les 28 interprétations 3 de la phase**, en quatre groupes, à poser `reviewed` ou `disputed` :
   - l'énergie (dix) : le seuil d'été, les prix d'hiver appliqués à l'été, les frais du service d'approvisionnement standard, le frais de Dawn exclu, la fin du trimestre d'octobre, le pouvoir calorifique ;
   - le panier (dix) : les six catégories d'aliments taxables, les deux remises au point de vente, les livres sans TVQ, le papier détaxé ;
   - l'auto (cinq) : les deux estimations, Gatineau desservie, le permis annuel, la réduction comptée au mois ;
   - le transport en commun (trois) : la fin de la période d'Ottawa, l'enfant accompagné à Gatineau.
4. **Les 46 interprétations 2 de la phase** : surtout des fins de période et des tranches cumulées, chacune un calcul d'une ligne ; la consommation de RNCan, une division de deux nombres publiés.
5. **Les six interprétations 3 d'« au-delà de l'argent »** (la langue de l'école, la lecture du tableau des places de l'Outaouais, le délai de carence par la CDPDJ, l'assurance médicaments de l'Ontario, le congé parental selon la résidence, les pneus d'hiver de l'Ontario) et ses 56 autres citations.
6. **Les 23 interprétations 3 des phases 1 et 2** et leurs 251 autres citations, dans les groupes de leurs bilans.
7. **Les 48 cas et leurs 112 relevés**. Pour les douze cas de la phase, les lignes du coût de la vie n'ont pas d'oracle : la contre-vérification d'un cas refait sa feuille depuis les captures (la section « Logement », la partie « Taxes de vente », l'auto et le transport), sans partir de la première lecture.
8. **Les recherches et méthodes de la phase**, chacune avec sa section « Ce qui reste à confirmer » : `loyers.md`, `electricite-chauffage.md`, `auto.md`, `transport-en-commun.md`, `au-dela-de-l-argent.md`, `panier.md`, `assurance-auto.md`.

### Valider ou trancher

1. **La règle du transport en commun** (3.12) : la valider, ou la changer ; répondre à sa question (l'abonnement de la STO pour un adulte d'Ottawa) ; décider de compter ou non le transport des enfants. Chaque réponse change le seul `TransportationParameters.OttawaTransitOf` ou `GatineauTransitOf`, les lignes `transit.*` de deux cas et l'hypothèse `transit.rule`, par une tâche qui le dit (3.14).
2. **La question 2 de la spec** : elle dit encore « À trancher par la recherche de la phase 3 », alors que la décision du 2026-11-26 est prise (3.10, « Avant de créer les tâches » de la phase 3). L'écrire dans la spec, comme la question 1.
3. **Le niveau du poste « Taxes de vente »** : ses valeurs sont d'autorité A (les taux, les règles) et B (le panier de Statistique Canada) ; contre-vérifié et revu, il s'afficherait « Officiel » par la règle de D3, alors que la tâche 3.9 le voyait « Estimation, jamais Officiel » et que `panier.md` (« Ce qui reste à confirmer ») laisse au mainteneur le choix d'une source D pour la méthode. À décider avant que le site l'affiche.
4. **Les décisions de la phase 4**, dans « Avant de créer les tâches » de sa section de la feuille de route : les foyers types et leurs cas, la lecture d'« au-delà de l'argent », les quartiers voisins, la personne responsable de la politique de confidentialité, les questions de la maquette.

### Recapturer quand les documents paraîtront

- **Les travaux A à D de la phase 3** attendent toujours leurs documents : les paramètres de 2027 de Finances Québec (l'Allocation famille), les formulaires de 2026, l'annexe 6 du Québec de 2026, la loi du supplément de l'ACEBE de 2027. Ils passent avant la tâche suivante de la file dès que leur document paraît.
- **Pour 2027** (phase 5) : l'enquête d'octobre 2026 de la SCHL (décembre 2026), les prix de la CEO du 1er novembre 2027, le tarif D du 1er avril 2027, les quatre trimestres d'Enbridge de 2027, la base de RNCan la plus récente, les primes de l'ARSF et du GAA, les prix de l'essence, les droits de la SAAQ et de l'Ontario, le budget de 2027 de la Ville d'Ottawa et la grille de 2027 de la STO, l'IPC de 2026 (le panier), et un `data/beyond-money/2027.json` relevé de nouveau. L'Enquête sur les dépenses des ménages de 2025, si elle paraît, changerait le panier.
- **Le rapport de la Régie de l'énergie au 31 décembre 2026** : l'écart de prix de l'essence entre Gatineau et l'Outaouais en 2026.

### Prérequis encore ouverts

P1 (hook pre-commit, facultatif), P2 (pousser `main`), P3 (ci-dessus) ; **P4 (la base de données) devient utile en phase 4** : la liste d'attente est le premier agrégat du projet, mais ses tests ont leur PostgreSQL (Testcontainers) et l'API démarre sans base, si bien que P4 ne sert qu'à lancer l'API sur une vraie base avant la phase 5. P5 à P8 viennent avec la phase 5. P9 est rempli : `--result computed` et `--result computed-many` couvrent toutes les queries du projet.

## 3. Bilan HardSlice

### En chiffres

- 17 tâches (3.H, puis 3.1 à 3.16) et le travail E, 8 entrées au journal des frictions, numérotées ici 52 à 59 à la suite des 51 des phases 1 et 2 : 2 en 3.H, 1 en 3.5, 3 en 3.6, 1 en 3.9 et 1 en 3.14. Les tâches de recherche, de données, d'outillage et de cas (E, 3.1 à 3.4, 3.7, 3.8, 3.10 à 3.13, 3.15) n'en ont ajouté aucune : HardSlice ne les touchait pas.
- **Une friction qui revient se compte sur sa première entrée** (règle du journal depuis 3.H) : 3.H en a noté deux (15, 29), 3.5 une (53), 3.6 une (53), 3.9 trois (53, 54, 56) et 3.14 sept (40, 46, 53, 54, 56, 57, 58). L'entrée 53 (un champ requis d'un type du domaine que `--fields` ne refuse pas) est revenue dans chaque tâche de calcul de la phase.
- Une mise à niveau, `0.3.0-preview.3`, lancée par un agent comme le template le permet désormais (PB-125), dans un commit à elle, un seul conflit (`AGENTS.md`, la dernière fois, comme annoncé). Aucune règle affaiblie, aucun fichier protégé édité à la main, aucune suppression de diagnostic, aucun `hardslice-justification`. Aucune version de HardSlice n'a paru depuis (NuGet.org : `0.3.0-preview.3` est la dernière, le 2026-11-27).
- Aucun faux positif d'un analyseur. La seule erreur de build que le journal rapporte vient d'un script ancré sur le début du contrat généré, qui commence par une ligne vide (CS1061, entrée 59), aucune d'une règle. HS012 a encore façonné le code sans bloquer : les codes du logement dans le contrat de `Housing`, lus par `Comparison` ; `EffectivePeriod` dans le domaine, partagée par deux modules ; et une copie qu'il a révélée, le lecteur d'une période recopié entre deux contrats (entrée 56).
- **Le coût s'est déplacé encore** : `--fields` a donné les listes et les types d'un autre module du premier coup (les sept frictions les plus fréquentes de la phase 2 ont disparu), mais chacun des 57 value objects a demandé à la main le refus de ses champs requis d'un type du domaine ou d'une énumération, ses tests réécrits sur un échantillon partagé (`HousingSamples`, `SalesTaxSamples`, `TransportationSamples`), et trois d'entre eux les règles d'une suite de périodes d'effet.

### Les classes

Celles des phases 1 et 2 :

- **Bloquante** : HardSlice n'offre aucun moyen de faire la chose dans ses règles ; la phase n'avance que par une exception écrite (D6).
- **À corriger avant la prochaine version** : la chose se fait, mais au prix d'un travail perdu à chaque tâche, d'un conflit avec une règle du projet, ou d'un coût qui revient à chaque mise à niveau.
- **À mettre dans ses issues** : un manque de documentation, une suggestion ou une limite connue, sans coût répété.

### Chaque entrée du journal de la phase 3

Les entrées sont dans l'ordre du journal ; leur titre est celui du journal, en anglais, abrégé.

| # | Entrée | Tâche, retours | Verdict du journal | Classe | Ce qu'il faudrait |
|---|---|---|---|---|---|
| 52 | dotnet hardslice upgrade refuses an untracked file that no tool of the solution writes | 3.H | suggestion | **À corriger** | Accepter un fichier non suivi que la génération ne tient pas, ou imprimer `git stash push --include-untracked` dans le refus. Un fichier non suivi d'un autre outil (le dossier `.hallmark/` en 3.H) arrête chaque mise à niveau. |
| 53 | hardslice-value-object, a required field of a domain type is not refused when missing, unlike a list | 3.H ; 3.5, 3.6, 3.9, 3.14 | suggestion | **À corriger** | Le refus d'un champ requis d'un type du domaine absent (`DomainException`), avec son test (`null!`), comme pour une liste. Écrit à la main dans presque chacun des 57 value objects de la phase : la friction la plus fréquente. |
| 54 | add-aggregate, the third form of a domain service says where the parameters of a module go, not the values that come with them | 3.5 ; 3.9, 3.14 | documentation, suggestion | Issues | Dire dans la troisième forme où vont les valeurs qu'un module donne à côté de ses paramètres (ici les citations, dans un `Cited<Module>` du module qui compose), un en-tête et une troisième consigne du template qui nomment un service du domaine comme porteur, une option qui refuse une liste vide, un paramètre par ligne dans un long constructeur. La forme a tenu trois fois sans changer. |
| 55 | hardslice-value-object, a field of an enumeration of the domain is not refused when it is not defined | 3.6 | suggestion | **À corriger** | Le refus `Enum.IsDefined` d'un champ d'une énumération du module, et son test avec une valeur non définie : le skill l'exige, le template ne le génère pas. |
| 56 | hardslice-value-object, tariffs with periods of effect: the list comes out of `--fields`, the rules of the sequence are written by hand | 3.6 ; 3.9, 3.14 | suggestion | **À corriger** | Un mot d'`add-aggregate` sur des valeurs qui changent à une date dans l'année (la période de chaque élément, les règles de la suite sur la liste, la couverture de l'année vérifiée par qui connaît l'année), puis une forme partagée : trois cas, deux grains (`EffectivePeriod` au mois, `SalesTaxPeriod` au jour), un lecteur recopié. |
| 57 | hardslice-query --result computed, a dwelling of four optional parameters added by hand, its codes in the contract of another module | 3.6 ; 3.14 | documentation | Issues | Dire dans `add-module` qu'un autre module peut lire la classe des codes d'un contrat, et dans `add-slice` comment une query calculée ajoute une partie à sa réponse sans changer les réponses servies (`JsonIgnore(Condition = WhenWritingNull)`). |
| 58 | hardslice-value-object, the generated tests of value objects that compose others are rewritten around a shared sample | 3.9 ; 3.14 | suggestion | **À corriger** | Une option `--samples <Classe>` qui fait appeler à chaque `Valid<Champ>` sa méthode de l'échantillon du module, et une valeur valide générée seulement quand la règle du domaine est connue. Tous les tests générés de quatre modules réécrits (la suite de l'entrée 33). |
| 59 | hardslice-module, the generated contract starts with a blank line | 3.14 | suggestion (cosmétique) | Issues | Le contrat sans sa ligne vide ; et une option `--built-at-start <Service>` qui écrit l'enregistrement par `AddSingletonBuiltAtStart`, ses `using` et les tests du démarrage et d'une valeur refusée, que ce dépôt écrit à la main pour chaque module depuis 1.4. |

Bilan : aucune bloquante, 5 à corriger avant la prochaine version (52, 53, 55, 56, 58), 3 à mettre dans ses issues (54, 57, 59). Quatre des cinq viennent du même template, `hardslice-value-object --fields`, qui connaît désormais le type de chaque champ mais n'en tire ni ses refus ni ses valeurs valides.

### Les entrées des phases 1 et 2 : ce que HardSlice a corrigé entre-temps

HardSlice `0.3.0-preview.3` (26 novembre 2026, tickets PB-121 à PB-126, arbitrage 30 de son backlog) a répondu au bilan de la phase 2, et la tâche 3.H a mis le dépôt à niveau et retiré les contournements ; la tâche 3.5 a retiré ceux de `HouseholdBudget`. Aucune version n'a paru depuis. L'état de chaque entrée à la fin de la phase 3 :

| # | Entrée (abrégée) | Classe | État à la fin de la phase 2 | Corrigée en phase 3 par | État à la fin de la phase 3 |
|---|---|---|---|---|---|
| 1 | PostgreSQL exigé sans lecture en base | Issues | Ouverte | aucun ticket | Ouverte (arbitrage 29). La liste d'attente de la phase 4 donne enfin à la base son usage. |
| 2 | Aucune forme de query qui calcule sans agrégat | **Bloquante** | En partie (la liste) | PB-122 | Corrigée : `GetSources` régénérée (3.H), `GetNeighbourhoods` née de `--result computed-many` (3.6). |
| 3 | Aucune place pour des données lues par plusieurs modules | Issues | Corrigée | | Corrigée. |
| 4 | Aucun noyau partagé des value objects | Issues | Corrigée par la consigne | PB-121 | Corrigée : le type qualifié par son module (`Taxation.Money`) au lieu d'un dossier de noyau. |
| 5 | Aucun mécanisme pour le courriel de la liste d'attente | Issues | Ouverte | aucun ticket | Ouverte (limite connue) ; la phase 4 la rencontre, sans courriel. |
| 6 | Le `.gitignore` généré oublie `.claude/settings.local.json` | Issues | Corrigée | | Corrigée. |
| 7 | La génération dans un dépôt existant n'est pas documentée | Issues | Corrigée | | Corrigée ; `.claude/` reste protégé en entier. |
| 8 | Un outil hors .NET ni vérifié ni épargné | Issues | Ouverte | aucun ticket | Ouverte (arbitrage 29) ; elle devient pressante avec `web/` en phase 4. |
| 9 | Un seul `decimal Value` pour des value objects à plusieurs champs | **À corriger** | Corrigée, sans liste | PB-121 | Corrigée entière : les listes de `--fields`. |
| 10 | Aucun template ni consigne pour les énumérations | **À corriger** | Corrigée par la consigne | | Corrigée par la consigne ; cinq énumérations de plus écrites dessus, sans template (le refus manque au template, entrée 55). |
| 11 | Un module fait de value objects seuls | Issues | Corrigée | | Corrigée ; `Transportation` né ainsi. |
| 12 | Un store chargé au démarrage dans le contrat d'un module | Issues | Corrigée | | Corrigée. |
| 13 | Le hook d'édition ne surveille pas les ressources embarquées | Issues | Ouverte | aucun ticket | Ouverte (arbitrage 29). |
| 14 | Aucun template de service de contrat | **Bloquante** | Corrigée par la consigne | PB-126 | Corrigée par la consigne et le lecteur partagé ; quatre services de plus écrits dessus. Template écarté de nouveau (arbitrage 30) ; l'option de l'entrée 59 en serait une part. |
| 15 | Une query sans agrégat écrite à la main, ses filtres facultatifs | **Bloquante** | En partie | PB-122, PB-126 | En partie : `GetSources` générée (3.H). Revenue en 3.H : `--parameters` ne génère pas de filtre facultatif. Le filtre d'une énumération en chaîne est la forme documentée ; son second cas réel est venu (`bedrooms`, 3.6). |
| 16 | Le DTO d'une liste nommé au pluriel | **À corriger** | Corrigée | | Corrigée ; `NeighbourhoodDto` au singulier par `--dto`. |
| 17 | Un test de données qui ne suit aucune slice | Issues | Corrigée | | Corrigée ; `RentTables`, `Estimates` et `BeyondMoney` dans `Sources`. |
| 18 | Dix value objects d'un calcul réécrits en entier | **À corriger** | Corrigée par `--fields` | PB-121 | Corrigée (le `using`) ; `--kind result` n'a pas été fait. |
| 19 | Un module qui traduit au démarrage le store d'un autre | **À corriger** | Corrigée | | Corrigée ; sept modules dans un ordre libre. |
| 20 | Un service du domaine sans forme à lui | **Bloquante** | En partie | PB-126 | Corrigée : la troisième forme, que `HouseholdBudget` suit depuis 3.5. Template écarté. |
| 21 | Des tests générés qui ne compilent pas bloquent les tests d'abord | **À corriger** | Corrigée | | Corrigée : les tests des cas d'abord à chaque tâche de calcul. |
| 22 | Un second régime calculé comme le premier, copié en entier | **À corriger** | Consigne, code ouvert | | Corrigée chez HardSlice ; le RRQ et le RQAP répètent toujours le RPC et l'AE (aucune tâche ne les a touchés) : à ce dépôt de le faire. |
| 23 | L'impôt fédéral d'un résident du Québec copie celui de l'Ontario | **À corriger** | En partie | | En partie : les surcharges de `CppTaxTreatment` restent, à ce dépôt de les retirer. |
| 24 | La query centrale écrite à la main sur `--result summary` | **Bloquante** | Corrigée | | Corrigée ; `CompareHouseholds` étendue quatre fois sans quitter sa forme. |
| 25 | HS012 et HS016 : la query compose trois modules | Issues | Corrigée | | Corrigée ; règle qui marche, vérifiée avec sept modules. |
| 26 | La mise à niveau réservée au mainteneur | **À corriger** | Ouverte | PB-125 | Corrigée, contournement retiré en 3.H. |
| 27 | Un conflit dans `AGENTS.md` sur le paragraphe des fichiers protégés | **À corriger** | Ouverte | PB-125 | Corrigée : une phrase par ligne ; le conflit est revenu une dernière fois en 3.H. |
| 28 | Les templates restés à l'ancienne version | **À corriger** | Ouverte | PB-124 | Corrigée : la ligne `dotnet new install` imprimée, l'avertissement du check. |
| 29 | La query centrale régénérée, sans `--dry-run` | Issues | Ouverte | aucun ticket | Ouverte (arbitrage 30). Revenue en 3.H : `GetSources` régénérée par la même procédure. |
| 30 | Aucune liste calculée sans agrégat (`GetSources`) | **Bloquante** | Ouverte | PB-122 | Corrigée, contournement retiré en 3.H. |
| 31 | `AddSingletonBuiltAtStart` entre trois modules, `StartFailure` | Issues | Ouverte | PB-123 | Corrigée, contournement retiré en 3.H (`app.StartFailure<TException>()`). |
| 32 | `HouseholdBudget` hors des deux formes de la consigne | **À corriger** | Ouverte | PB-126, PB-121 | Corrigée, contournement retiré en 3.5. |
| 33 | L'impôt fédéral de quatre situations calculé une fois | **À corriger** | Ouverte | PB-126 | Corrigée pour la consigne (la trace portée par un value object partagé). Les valeurs valides qui suivent le type n'ont pas été prises (arbitrage 30) : elles reviennent dans l'entrée 58. |
| 34 | Le filtre d'une énumération reste une chaîne | **À corriger** | Ouverte | PB-126 | Corrigée par la consigne ; le type d'énumération de `--parameters` attendait un second cas réel, venu en 3.6 (`bedrooms`). |
| 35 | Un champ ajouté à un value object de la phase 1 | Issues | Ouverte | PB-126, PB-121 | Corrigée par la consigne, qui a suffi en 3.6, 3.9 et 3.14 (`Household`, `Adult`, `TaxationParameters`) ; l'option de template reste à décider. |
| 36 | Pas de liste dans `--fields` (trésorerie) | **À corriger** | Ouverte | PB-121 | Corrigée ; les cinq écrits à la main gardent leur forme. |
| 37 | Les retenues, un service du domaine statique | Issues | Ouverte | PB-126 | Corrigée par la consigne ; `BasketCategories` écrit dessus (3.9). |
| 38 | Une partie de la réponse qui n'est pas un poste (`cashFlow`) | Issues | Ouverte | | Close : règle qui marche. |
| 39 | Le `using` d'un autre module (`Adult`) | **À corriger** | Ouverte | PB-121 | Corrigée : `<Module>.<Type>`, utilisé partout en phase 3. |
| 40 | Deux paramètres liés d'un second adulte | **À corriger** | Ouverte | PB-126 | Corrigée par la consigne, qui a suffi en 3.14 (`transitTeleworkDays`). |
| 41 | Pas de liste dans `--fields` (`Household`) | **À corriger** | Ouverte | PB-121 | Corrigée ; `Household` garde sa forme. |
| 42 | `HouseholdBudget` à dix-neuf paramètres | **À corriger** | Ouverte | PB-126 | Corrigée, contournement retiré en 3.5. |
| 43 | Une liste générée comme une valeur (`CreditRateSchedule`) | **À corriger** | Ouverte | PB-121 | Corrigée ; `CreditRateSchedule` garde sa forme. |
| 44 | Le `using` manquant dans `Childcare` | **À corriger** | Ouverte | PB-121 | Corrigée. |
| 45 | Le lecteur des fichiers de référence passé à `Sources` | Issues | Ouverte | PB-126 | Corrigée par la consigne ; trois contrats de plus l'utilisent. |
| 46 | Un paramètre répété de la chaîne de requête | **À corriger** | Ouverte | PB-126 | Corrigée par la consigne, qui a suffi en 3.14 (`car`) : c'est le second cas réel qu'attendait le type de liste de `--parameters`. |
| 47 | `HouseholdBudget` à vingt-sept paramètres | **À corriger** | Ouverte | PB-126 | Corrigée, contournement retiré en 3.5. |
| 48 | Vingt-trois value objects de `Benefits` sans `using` | **À corriger** | Ouverte | PB-121 | Corrigée ; l'option d'ajout d'un champ reste à décider. |
| 49 | Les quatre réductions de l'ACE en quatre champs | **À corriger** | Ouverte | PB-121 | Corrigée, contournement retiré en 3.H. |
| 50 | `HouseholdBudget` à trente-trois paramètres | **À corriger** | Ouverte | PB-126 | Corrigée, contournement retiré en 3.5. |
| 51 | Un module qui ne dépend d'aucun autre au démarrage | Issues | Ouverte | PB-126 | Corrigée par la consigne ; `Housing` et `Transportation` suivent la même règle. |

En somme : des 26 entrées de la phase 2, `0.3.0-preview.3` en a corrigé 24 en tout ou en partie (seules restent l'entrée 29, ouverte, et l'entrée 38, close sans changement) ; neuf de ses contournements ont été retirés, cinq par 3.H (26, 28, 30, 31, 49) et quatre par 3.5 (les entrées de `HouseholdBudget` : 32, 42, 47, 50). Des 25 entrées de la phase 1, sept ont été complétées (2, 4, 9, 14, 15, 18, 20), dont trois par le retrait d'un contournement (2 et 15 par `GetSources` en 3.H, 20 par 3.5) ; quatre restent ouvertes (1, 5, 8, 13), et deux le sont dans le code de ce dépôt, pas chez HardSlice (22, 23). Trois points de l'arbitrage 30 « à décider sur un second cas réel » l'ont reçu pendant la phase : le type d'énumération de `--parameters` (34), son type de liste (46) et l'ajout d'un champ (35, trois fois).

### Ce que HardSlice devrait faire d'abord

Les entrées à corriger, et celles qui restent ouvertes, se ramènent à six demandes, dans l'ordre où elles soulageraient la phase 4, qui ajoute le premier agrégat du projet (la liste d'attente, sa commande, sa migration), une ou deux listes calculées (les foyers types, « au-delà de l'argent »), la politique de CORS et la limite de débit dans `Shared/Http`, et le front `web/`, hors de .NET :

1. **Les refus que `--fields` peut tirer du type** (53, 55) : un champ requis d'un type du domaine absent, une énumération non définie, chacun avec son test. Demandé dans chaque tâche de calcul de la phase.
2. **Un outil hors .NET vérifié par le check** (8, et 13) : le front de la phase 4 aura ses commandes (`pnpm --dir web ...`) que `dotnet hardslice check` ne lance pas, et le hook de fin de tour lancera la vérification .NET complète après un tour qui n'a touché que `web/`. `extraChecks` dans `hardslice.json`, que le CI généré hérite, ferait entrer le front sous la règle « pas fini tant que le check échoue ».
3. **Les échantillons partagés des tests générés** (58, et 33) : `--samples`, des valeurs valides seulement quand la règle est connue.
4. **Les types de paramètres de `--parameters`** (15, 34, 46) : un filtre facultatif, une énumération par ses codes, une liste répétée, chacun avec son 400 ; chacun a maintenant ses deux cas réels.
5. **Les périodes d'effet** (56) : la consigne d'`add-aggregate`, puis une forme partagée au mois et au jour.
6. **La mise à niveau qui accepte un fichier non suivi d'un autre outil** (52).

Puis la documentation (54, 57 : les valeurs qui accompagnent les paramètres d'un module, la classe des codes lue par un autre module, une partie de réponse omise), le contrat généré et l'option `--built-at-start` (59), le `--dry-run` d'une slice (29), et ce que la phase 1 laisse ouvert sur la plateforme (1, 5).

### Ce que ce dépôt peut faire lui-même

Trois copies relevées par le journal ne dépendent pas de HardSlice, et une tâche de ce dépôt peut les retirer sans changer aucun résultat (les réponses comparées octet pour octet, comme en 3.5) :

- le lecteur d'une période d'effet, recopié de `HousingReference` dans `TransportationReference` (entrée 56) : un lecteur de période dans `ReferenceReader` (contrat de `Sources`), à côté du type du domaine qu'il construit ;
- le RRQ et le RQAP qui répètent le RPC et l'AE (entrée 22) ;
- les surcharges de `CppTaxTreatment` par régime (entrée 23).

Aucune ne bloque la phase 4 ; la première vaut d'être faite avant les données de 2027, qui reliront chaque période.

### Ce qui a bien marché

- **`--fields` avec listes et types d'un autre module** : les 57 value objects de la phase en sont nés, les listes et leur égalité élément par élément du premier coup, les `Cited<Module>` qui tiennent les types de trois autres modules sans une ligne à la main ; les sept frictions de la phase 2 sur les listes et les `using` n'ont plus reparu.
- **La troisième forme d'un service du domaine** : `HouseholdBudget` est passé de 33 paramètres à 4 sans changer une réponse, puis chaque module nouveau ne lui a ajouté qu'un paramètre, et les taxes de vente aucun.
- **`--result computed-many`** : `GetSources` régénérée à l'identique, `GetNeighbourhoods` sortie du template au premier essai.
- **`add-module` et `AddSingletonBuiltAtStart`** : deux modules de plus, sans slice pour l'un, traduits au démarrage depuis le catalogue, chaque donnée invalide arrêtant le démarrage avec son fichier et son chemin, dans un ordre libre.
- **La consigne de PB-126** a suffi, sans template, aux paramètres liés d'un adulte, au paramètre répété des autos, au champ ajouté à un value object existant et au service statique du panier.
- **La première mise à niveau lancée par un agent sous la règle du template** : un conflit, celui qu'annonçait le changelog, et le check vert juste après.
- HS012 et HS016 ont tenu sept modules et un service qui les compose tous, sans un faux positif, en poussant chaque partage vers un contrat ou vers le domaine.
