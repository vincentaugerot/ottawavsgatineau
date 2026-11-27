# Méthode : le panier de consommation et ses taxes de vente

Écrit le 26 novembre 2026 par la tâche 3.7 de [`../product/roadmap.md`](../product/roadmap.md). Le poste « Taxes de vente » de la spec (section 3) compte la TVH à Ottawa, la TPS et la TVQ à Gatineau, sur un même panier de consommation estimé. Les taux sont fixés par la loi (autorité A) ; le panier ne l'est pas : il se mesure (Statistique Canada, B) et ce document dit comment, depuis les valeurs publiées, on obtient celui d'un foyer de la v1 (D3 : une estimation a sa méthode écrite ici).

**Décision du mainteneur du 2026-11-26** : les huit recommandations de la section 9, retenues telles quelles.

**Décision du mainteneur du 2026-11-27** (tâche 4.0 de la feuille de route) : le panier est notre estimation, jamais une mesure de Statistique Canada. Chacune de ses valeurs cite la source D `estimation-panier` du registre, dont l'adresse est ce document, avec la capture du tableau de Statistique Canada dont elle copie la ligne, et une interprétation 3 qui dit la règle de la méthode ; les taux et les règles des taxes gardent leurs sources A. Le poste « Taxes de vente » s'affiche donc « Estimation » une fois revu, jamais « Officiel ».

**Statut : valeurs relevées le 2026-11-26** (section 11), chacune citée et capturée par l'outil, sans téléchargement du mainteneur : Statistique Canada par le client HTTP honnête de l'outil (`--http`, complément de D4 du 2026-11-26, section 1), les règles de la TVQ par le ministère des Finances du Québec à la place de Revenu Québec.

## 1. Ce qui refuse l'outil, et comment chaque source est capturée

- **Statistique Canada** (`www150.statcan.gc.ca`) arrête Chromium sans interface par une « Vérification de sécurité » qui doit s'exécuter dans un navigateur, et son visualiseur de tableaux ne s'affichait pas non plus dans le navigateur du mainteneur le 2026-11-26. Il sert pourtant ses pages et l'archive CSV officielle de chaque tableau (`https://www150.statcan.gc.ca/n1/tbl/csv/<tableau>-fra.zip`) à un client HTTP ordinaire. Décision du mainteneur du 2026-11-26, qui remplace la décision 9.1 : l'outil apprend ce client (`--http`, sous un User-Agent qui le nomme, jamais celui d'un navigateur ; complément de D4 du 2026-11-26) et ne garde dans `text.txt` que l'en-tête et les lignes citées de chaque tableau (`--csv-where`), l'empreinte de l'archive entière dans `meta.json`. Rien n'est contourné : le serveur sert ce client.
- **Revenu Québec** refuse l'outil, `--http` compris (403). Ses pages ne sont plus nécessaires : le rapport « Dépenses fiscales, édition 2025 » du ministère des Finances du Québec, que l'outil capture, décrit chaque mesure de la TVQ (la détaxation des livres, des couches, des produits alimentaires de base), avec son harmonisation ou non avec le fédéral ; le bulletin d'information 2026-4 décrit la détaxation du 15 juillet 2026.
- Répondent à l'outil : l'ARC (`canada.ca`), le gouvernement de l'Ontario (`ontario.ca`) et le ministère des Finances du Québec (`budget.finances.gouv.qc.ca`, `cdn-contenu.quebec.ca`).

## 2. La source du panier : l'Enquête sur les dépenses des ménages de 2023

L'Enquête sur les dépenses des ménages (EDM) de Statistique Canada mesure ce que les ménages dépensent, par catégorie de biens et de services (autorité B). Sa dernière année est 2023 (l'enquête est biennale depuis 2017) ; ses données ont été révisées le 18 septembre 2026, sur des poids tirés du Recensement de 2021. Les tableaux utiles, tous de 2023 et de 299 catégories :

| Tableau | Ce qu'il donne | Géographie |
|---|---|---|
| 11-10-0223-01 | Dépense moyenne par ménage, selon le quintile de revenu du ménage avant impôt | Canada, régions, provinces |
| 11-10-0224-01 | Dépense moyenne par ménage, selon le type de ménage (personne seule, couple sans enfant, couple avec enfants, ménage monoparental...) | Canada seulement |
| 11-10-0125-01 | Dépenses alimentaires détaillées (environ 250 catégories d'aliments) | Canada, régions, provinces |

Ce qui manque, et que la méthode doit remplacer :

- **Aucune région métropolitaine** : l'EDM de 2023 ne publie pas Ottawa-Gatineau (seulement les capitales des trois territoires, tableau 11-10-0233-01). La région la plus proche est une province, ou le Canada (décision 9.2).
- **Aucune limite des quintiles** : la note 1 du tableau 11-10-0223-01 dit « Les limites de revenus sont disponibles sur demande auprès du Service à la clientèle. » Une réponse par courriel n'est pas une capture d'une page publiée. La méthode prend donc la répartition des revenus d'une autre enquête publiée (section 4).
- **Aucun croisement du revenu et de la composition** : le tableau par quintile mélange tous les types de ménage, le tableau par type n'existe que pour le Canada, sans quintile.
- **Des cellules supprimées** (`F`, coefficient de variation de 35 % ou plus, note 8). Dans le tableau par quintile, l'Ontario en a beaucoup parmi les catégories du panier (dans au moins un quintile : les fournitures de jardinage, les autres accessoires pour la maison, l'aide domestique, les couches jetables, les camps pour enfants, les véhicules récréatifs, les jeux de hasard), le Québec davantage (douze catégories dans le premier quintile) ; le Canada, une seule (les couches jetables, dans chaque quintile).

## 3. Ce que le panier écarte

Le panier ne compte que la consommation que les autres postes ne comptent pas, et que le foyer achète dans sa province de résidence :

| Écarté | Pourquoi |
|---|---|
| Le loyer, les réparations payées par le locataire, son stationnement | Le poste « Loyer » (3.6), exonéré de toute façon (loyer d'un logement à long terme) |
| L'électricité, le gaz naturel, les autres combustibles, l'eau du logement | Le poste « Électricité et chauffage » (3.3, 3.6), qui compte déjà la TVH, la TPS et la TVQ de ses factures ; l'eau municipale est exonérée |
| Les dépenses d'un propriétaire (hypothèque, impôt foncier, frais de copropriété) et les résidences secondaires | Hors de la v1 (spec, section 8) |
| La garde des enfants | Le poste « Garde des enfants » (2.14), exonérée de toute façon |
| Le transport privé : l'achat ou la location d'un véhicule, son entretien, ses pièces, l'essence, l'assurance, l'immatriculation, le permis, le stationnement | Le poste « Auto » (3.10 à 3.14) : sa recherche dira ce qu'elle compte de l'achat et de l'entretien, et leurs taxes (décision 9.6) |
| L'autobus urbain, le métro, le train de banlieue | Le poste « Transport en commun » (3.12), exonéré de toute façon (transport en commun municipal) |
| Les voyages : hôtels et autres hébergements hors du foyer, avion, autobus et trains interurbains, forfaits-voyages | La taxe dépend du lieu du voyage, pas de la province de résidence (décision 9.5) |
| Les impôts sur le revenu, les cotisations (AE, RQAP, régimes de retraite), l'assurance-vie, les dons et les pensions alimentaires | Pas de la consommation courante ; les impôts et cotisations sont le poste « Impôts et cotisations » |

Le crédit pour la TPS/TVH, devenu l'Allocation canadienne pour l'épicerie et les besoins essentiels, est un poste reçu (« Allocations et crédits remboursables », 2.15) : le panier n'en tient pas compte.

## 4. Le panier d'un foyer selon son revenu

**Le revenu qui situe le foyer** : le revenu d'emploi brut de ses adultes, le même des deux côtés (le « même panier » de la spec). Les quintiles de l'EDM classent les ménages par leur revenu total avant impôt, transferts compris ; les prestations du foyer changent d'un côté à l'autre et ne servent pas à le situer (hypothèse affichée).

**La position dans les quintiles** (recommandation 9.3 (a)) : l'Enquête canadienne sur le revenu (ECR) publie, par province et pour le Canada, la limite supérieure et le revenu moyen de chaque décile du revenu total des familles économiques et des personnes hors famille économique (tableau 11-10-0192-01, en dollars constants de 2024). Le revenu moyen d'un quintile est la moyenne de ceux de ses deux déciles, de même effectif (interprétation 2) ; pour le Canada en 2023 : 23 000 $, 52 900 $, 85 950 $, 132 900 $ et 269 450 $ (dollars de 2024). L'unité de l'ECR (la famille économique) n'est pas celle de l'EDM (le ménage) : c'est l'interprétation 3 de la méthode, la justification le dit.

**Le panier, catégorie par catégorie** : la dépense de chaque catégorie retenue, interpolée linéairement selon le revenu du foyer entre les revenus moyens des deux quintiles qui l'encadrent ; sous le revenu moyen du premier quintile, la dépense du premier ; au-dessus de celui du cinquième, la dépense du cinquième (aucune extrapolation). Une interpolation plutôt qu'un quintile en escalier : un dollar de plus ne fait pas sauter le panier d'un quintile à l'autre.

**Les années** : l'EDM et l'ECR mesurent 2023, le foyer vit en 2026. Le revenu du foyer se ramène en dollars de 2023, et le panier en dollars de l'année du foyer, par l'Indice des prix à la consommation (IPC) d'ensemble du Canada, moyenne annuelle (tableau 18-10-0005-01) : une indexation publiée, interprétation 2 (décision 9.7). Les revenus moyens de l'ECR, en dollars de 2024, se ramènent en dollars de 2023 par le même indice.

## 5. La composition du foyer

Le tableau par quintile mélange tous les types de ménage. La composition ne change que les catégories propres aux enfants (recommandation 9.4 (a)) : les vêtements et chaussures des enfants de moins de 14 ans et les jouets. Pour un foyer sans enfant, elles valent 0 ; pour un foyer avec enfants, la dépense moyenne de son type de ménage au Canada (tableau 11-10-0224-01 : « Couples avec enfants » pour un couple, « Ménages monoparentaux sans personne additionnelle » pour un adulte seul), à la place de celle de son quintile. Le nombre d'enfants ne change rien : l'EDM ne le publie pas (hypothèse affichée).

## 6. Les catégories et leur traitement de chaque côté

Chaque catégorie retenue a, de chaque côté, le taux qui s'applique à elle. Les quatre traitements :

| Traitement | Ottawa | Gatineau | Exemples |
|---|---|---|---|
| Taxable | TVH 13 % | TPS 5 % et TVQ 9,975 % | La plupart des biens et services |
| Détaxé ou exonéré des deux côtés | 0 | 0 | Produits alimentaires de base, médicaments sur ordonnance, appareils médicaux, services de santé et dentaires, enseignement, leçons de musique, services financiers, assurance |
| Remise au point de vente de l'Ontario | 5 % (la partie provinciale de 8 % remise) | TPS et TVQ | Vêtements et chaussures pour enfants |
| Remise de l'Ontario, détaxé pour la TVQ | 5 % | TPS 5 % seulement | Livres imprimés, couches |

Les règles, chacune à citer (section 10) :

- **TPS/TVH** (ARC, guide RC4022, « Fournitures taxables (autres que détaxées) », « Fournitures détaxées » et « Fournitures exonérées ») : sont taxables, par exemple, « les boissons gazeuses, les confiseries et les croustilles » ; sont détaxés « les produits alimentaires de base comme le lait, le pain et les légumes », « les médicaments sur ordonnance et les frais de préparation d'ordonnances », « les appareils médicaux comme les appareils auditifs et les dents artificielles », « les produits d'hygiène féminine » ; sont exonérés « la plupart des services de santé et des services médicaux et dentaires », « les services de garde d'enfants », « la plupart des services d'enseignement », « les leçons de musique », « la plupart des services fournis par une institution financière », « l'émission de polices d'assurance ».
- **Remises de l'Ontario** (gouvernement de l'Ontario, « TVH : Remises au point de vente de l'Ontario ») : « une remise au point de vente de la partie provinciale de 8 % de la TVH » sur « les livres », « les vêtements et chaussures pour enfants », « les sièges d'auto pour enfants et les sièges d'appoint », « les couches », « certains aliments et boissons » (les repas et boissons de moins de 4 $) et « les journaux ».
- **TVQ** (ministère des Finances du Québec, « Dépenses fiscales, édition 2025 ») : « Certains biens et services sont détaxés, comme les produits alimentaires de base et les médicaments sur ordonnance. D'autres biens et services sont exonérés. » Chaque mesure dit si elle est harmonisée avec le fédéral : « De façon générale, les livres ne sont pas assujettis à la TVQ » et « la TVQ ne s'applique plus aux couches », toutes deux « Harmonisation avec le fédéral : Non », donc détaxés pour la TVQ seulement ; depuis le 15 juillet 2026, certains aliments et produits d'hygiène (ci-dessous).
- **La détaxation du 15 juillet 2026** (ministère des Finances du Québec, bulletin d'information 2026-4 du 25 mai 2026) : la TVQ ne s'applique plus, pour les fournitures « effectuées après le 14 juillet 2026 », à des aliments jusque-là taxables (la crème glacée, les produits de boulangerie sucrés et les poudings vendus en portion individuelle ou en quantité de moins de six unités, les salades et plateaux de fruits ou de légumes coupés, les noix et graines salées ou assaisonnées, les barres et mélanges à base de céréales, de noix ou de fruits séchés), sauf dans un établissement dont presque toutes les ventes d'aliments sont taxables, comme la plupart des restaurants, ni « au moyen d'un distributeur automatique » ; et au « papier hygiénique » et aux « mouchoirs en papier ». La TPS ne change pas. Pour 2026, la TVQ de ces catégories s'applique du 1er janvier au 14 juillet, 195 jours sur 365 (interprétation 2 ; décision 9.8 pour le format).

La correspondance des catégories de l'EDM (les clés sont celles de `data/2026/federal/household-spending.json`, section 11) :

| Catégorie de l'EDM | Traitement | Interprétation |
|---|---|---|
| Aliments achetés au magasin | Détaxé, sauf la part taxable (ci-dessous) | 3 |
| Aliments achetés au restaurant | Taxable, sans la remise de moins de 4 $ (l'EDM ne donne pas le montant de chaque achat) | 3 |
| Communications (téléphone, Internet, services numériques, poste) | Taxable | 1 |
| Aide domestique et autres services d'entretien ménager | Taxable | 3 (un petit fournisseur non inscrit ne perçoit pas la taxe) |
| Animaux domestiques, produits de nettoyage, articles en papier et en plastique, jardinage, accessoires pour la maison | Taxable ; « Autres articles en papier » (le papier hygiénique et les mouchoirs) sans TVQ après le 14 juillet 2026 | 1, et 3 pour les articles en papier |
| Ameublement et équipement ménagers | Taxable | 1 |
| Vêtements et accessoires, sauf ceux des enfants | Taxable | 1 |
| Vêtements pour enfants (moins de 14 ans, chaussures comprises) | Remise de l'Ontario | 3 (l'EDM coupe à 14 ans, l'Ontario par la taille) |
| Taxi, transport entre particuliers, autres transports locaux, déménagement | Taxable | 1 |
| Médicaments avec ordonnance ; services de soins de santé ; soins des yeux ; soins dentaires ; primes des régimes privés d'assurance-maladie | Détaxé ou exonéré | 1, et 3 pour les soins des yeux (lunettes d'ordonnance détaxées, examens exonérés) |
| Médicaments et articles de santé sans ordonnance | Taxable | 3 (certains appareils médicaux sont détaxés) |
| Produits et services de soins personnels | Taxable (les couches, supprimées dans chaque quintile, restent dans la catégorie mère : section 7) | 1 |
| Loisirs : matériel, divertissement au foyer, spectacles, cinéma, abonnements, cotisations sportives, autres services récréatifs, véhicules récréatifs (sans leurs primes d'assurance ni leur immatriculation) | Taxable | 1 |
| Camps pour enfants | Exonéré | 3 (un camp d'un organisme de bienfaisance ou de services publics est exonéré, pas tous) |
| Éducation : frais de scolarité, autres services éducatifs | Exonéré | 1 |
| Cours et leçons d'intérêt personnel ; manuels et fournitures scolaires | Taxable | 3 (les leçons de musique sont exonérées, les manuels imprimés ont les règles des livres) |
| Livres et livres numériques (sauf manuels) | Remise de l'Ontario, détaxé pour la TVQ | 3 (le livre numérique n'a pas les règles du livre imprimé) |
| Autre matériel de lecture | Taxable | 3 (les journaux, supprimés, restent dans la catégorie mère) |
| Tabac, alcool, cannabis | Taxable | 1 (les taxes spécifiques, comprises dans le prix, sont hors du poste) |
| Jeux de hasard | Exonéré (la taxe d'un billet de loterie de l'État n'est pas perçue de l'acheteur) | 3 |
| Services financiers ; cotisations syndicales et professionnelles ; services gouvernementaux ; contraventions ; frais de recyclage | Exonéré ou hors taxe | 3 |
| Honoraires d'avocat et de notaire, clubs sociaux, services funéraires, adhésion aux magasins de gros | Taxable | 1 |

**La part taxable des aliments achetés au magasin** (recommandation 9.4 (b)) : le tableau 11-10-0125-01 détaille les aliments, sans quintile. Les catégories taxables sont celles que nomme l'exemple du guide RC4022, « les boissons gazeuses, les confiseries et les croustilles » : les boissons gazeuses sucrées, les tablettes de chocolat, les autres produits chocolatés, les sucreries, la gomme à mâcher et les collations à base de pommes de terre (interprétation 3, chacune dans `federal/sales-tax` `$.taxableStoreFood`). La part taxable est leur somme divisée par les aliments achetés au magasin, tous ménages du Canada (531 $ sur 8 579 $ en 2023, 6,19 % ; interprétation 2), appliquée à la dépense de chaque quintile. L'eau gazéifiée et aromatisée mêle de l'eau gazéifiée, taxable, et de l'eau aromatisée, détaxée : elle reste détaxée. Les aliments que la TVQ détaxe le 15 juillet 2026 (la crème glacée, les pâtisseries et les poudings en portion individuelle, les noix salées, les barres de céréales) sont, pour la TPS, taxables en portion individuelle seulement, ce que l'EDM ne dit pas : ils restent détaxés des deux côtés (hypothèse affichée), et la TVQ de la part taxable des aliments ne change pas en cours d'année.

Une catégorie détaxée ou exonérée des deux côtés ne change aucune taxe : elle n'entre pas dans le calcul, et son montant n'est pas cité.

## 7. Les règles du calcul

1. Le revenu d'emploi brut du foyer, ramené en dollars de 2023 par l'IPC.
2. Pour chaque quintile, la dépense de chaque catégorie retenue (taxable d'au moins un côté). Une catégorie mère qui a des filles à un autre traitement (les vêtements et accessoires, le matériel de loisirs, les véhicules récréatifs, le matériel de lecture) compte sa dépense moins celle de ses filles publiées dans ce quintile (`childrensClothing`, `toys`, `recreationalVehicleInsurance` et `recreationalVehicleRegistration`, `books`). Pour un foyer avec enfants, la dépense de son type de ménage remplace celle d'une catégorie des enfants (`childrensClothing`, `toys`) dans un quintile où les deux sont publiées ; pour un foyer sans enfant, une catégorie des enfants vaut 0.
3. Une cellule supprimée (`F`) ne s'estime jamais : sa dépense reste dans la catégorie mère publiée, au traitement de la catégorie mère, et ne se remplace pas (les couches dans les produits de soins personnels ; les jouets du deuxième et du quatrième quintiles, et ceux des ménages monoparentaux, dans le matériel de loisirs ; l'immatriculation des véhicules récréatifs du premier quintile). Une catégorie sans valeur publiée dans un quintile, et sans catégorie mère, n'entre pas dans le panier de ce quintile : aucune ne l'est en 2023.
4. La dépense du foyer pour chaque catégorie, interpolée entre les quintiles qui encadrent son revenu (section 4), puis ramenée en dollars de l'année par l'IPC.
5. Chaque taxe sur la somme des catégories de son traitement, arrondie une fois au cent sur l'année : la TVH (13 % et 5 %) à Ottawa ; la TPS et la TVQ à Gatineau, la TVQ des catégories détaxées le 15 juillet au prorata des jours.
6. Le poste « Taxes de vente », payé : la TVH à Ottawa, la TPS plus la TVQ à Gatineau, avec sa trace (le panier, chaque traitement, chaque taxe), sous les identifiants `sales-tax.*` que la tâche 3.8 a écrits dans `data/reference-cases/README.md` (« Lignes des taxes de vente »), chaque cas avec sa partie « Taxes de vente » de sa feuille.

Ordre de grandeur sur les valeurs relevées (Canada, 2023, par quintile, sans indexation ni composition) : la dépense taxable d'au moins un côté va de 13 041 $ (premier quintile) à 40 600 $ (cinquième) ; la TVH d'Ottawa de 1 684 $ à 5 229 $, la TPS et la TVQ de Gatineau de 1 939 $ à 6 047 $, soit 255 $ à 818 $ de plus par an à Gatineau.

## 8. Ce que la méthode suppose

Chacune deviendra une hypothèse du poste (`Assumption`, tâche 3.9) :

- le panier est celui d'un ménage moyen de la région de l'EDM au même revenu, le même des deux côtés : la différence ne vient que des taxes, pas des habitudes d'achat d'une province ;
- tout est acheté dans la province de résidence, rien en ligne d'un vendeur d'ailleurs ni de l'autre côté de la rivière ;
- le revenu qui situe le foyer est son revenu d'emploi brut, sans ses prestations ; la répartition des revenus est celle des familles économiques de l'ECR ;
- le nombre d'enfants ne change pas les catégories des enfants ;
- les dépenses de 2023, indexées par l'IPC d'ensemble, pas par l'IPC de chaque catégorie ;
- les voyages, l'auto et ce que comptent les autres postes sont hors du panier (section 3) ;
- la taxe sur les primes d'assurance du Québec et la taxe de vente au détail de l'Ontario sur certaines primes ne sont pas des taxes de vente de ce poste ; l'assurance auto (3.10) dira si elle les compte.

## 9. Les décisions, et la recommandation retenue

Le mainteneur a retenu les huit recommandations le 2026-11-26 ; la décision 1 a été remplacée le même jour par le client HTTP de l'outil (section 1).

1. **La capture des tableaux de Statistique Canada.** (a) Recommandée : le mainteneur imprime en PDF la vue de chaque tableau (section 10) et l'enregistre avec `--file`, comme une page de Revenu Québec ; aucun changement de l'outil. (b) L'outil apprend à enregistrer un CSV téléchargé à la main (`--file` d'un fichier `text/csv`, son texte dans `text.txt`), un complément de D4 : l'empreinte du fichier se recalcule en retéléchargeant la même vue, et les citations copient une ligne du CSV.
2. **La région du panier.** (a) Recommandée : le Canada, le même panier des deux côtés, la plus grande taille d'échantillon (une seule catégorie supprimée), sans prendre les habitudes de l'une des deux provinces. (b) L'Ontario, la province de la plus grande part de la région métropolitaine, avec ses cellules supprimées (section 2). (c) Un panier par côté (l'Ontario à Ottawa, le Québec à Gatineau) : contraire au « même panier » de la spec, et le Québec est le plus troué.
3. **La position du foyer dans les quintiles.** (a) Recommandée : l'interpolation entre les revenus moyens des quintiles de l'ECR (section 4). (b) Le quintile dont les limites de l'ECR encadrent le revenu, en escalier. (c) Les limites de l'EDM obtenues du Service à la clientèle de Statistique Canada : pas une page publiée, sans capture possible.
4. **La composition et les aliments.** (a) Recommandée : les catégories des enfants par le type de ménage (section 5) ; sinon, aucune composition, le panier du quintile tel quel. (b) Recommandée : la part taxable des aliments par le tableau détaillé (section 6) ; sinon, tous les aliments achetés au magasin détaxés, ce qui sous-estime la taxe des deux côtés.
5. **Les voyages.** Recommandé : écartés (section 3). Sinon, taxables au taux de la province de résidence.
6. **Le transport privé.** Recommandé : tout entier écarté du panier ; la recherche de l'auto (3.10) dit ce qu'elle compte de l'achat, de l'entretien et de leurs taxes. Sinon, l'entretien et les pièces dans le panier, l'achat et l'essence à l'auto.
7. **L'indexation.** (a) Recommandée : l'IPC d'ensemble du Canada, moyenne annuelle, de 2023 à la dernière année complète publiée (2025 pour le foyer de 2026, en dollars de 2025, ce que l'hypothèse dit). (b) La moyenne des douze derniers mois publiés. (c) L'IPC de l'Ontario.
8. **La date du 15 juillet dans le format de `data/`.** Une période d'effet commence un mois (`effectiveFrom { year, month }`). Recommandé : un jour facultatif dans `effectiveFrom` et `effectiveUntil` (`{ year, month, day }`), écrit dans `data/README.md` et vérifié par `ReferenceDataTests`, et la TVQ de chaque catégorie détaxée le 15 juillet en deux périodes. Sinon, une fraction citée de l'année (`{ numerator: 195, denominator: 365 }`), interprétation 2.

## 10. Les documents

**Capturées par l'outil** :

| Identifiant de capture | Source | Pour |
|---|---|---|
| `2026-11-26-cra-rc4022-fournitures` | ARC, RC4022, « Renseignements généraux sur la TPS/TVH pour les inscrits » | Fournitures détaxées et exonérées |
| `2026-11-26-ontario-remises-point-de-vente` | Ministère des Finances de l'Ontario, « TVH : Remises au point de vente de l'Ontario » | Les remises de la partie provinciale |
| `2026-11-26-finances-quebec-bulletin-2026-4` | Ministère des Finances du Québec, bulletin d'information 2026-4 (PDF entier), déjà capturé par le travail E | La détaxation du 15 juillet 2026 |

**Capturées par l'outil avec `--http`** (Statistique Canada), l'en-tête et les lignes citées de chaque tableau :

| Identifiant de capture | Source | Lignes gardées |
|---|---|---|
| `2026-11-26-statcan-edm-quintiles-2023` | Tableau 11-10-0223-01, archive `11100223-fra.zip` | 2023, Canada (299 catégories, six quintiles) |
| `2026-11-26-statcan-edm-types-menage-2023` | Tableau 11-10-0224-01, archive `11100224-fra.zip` | 2023, Canada, « Toutes les classes », « Couples avec enfants », « Ménages monoparentaux sans personne additionnelle » |
| `2026-11-26-statcan-edm-aliments-2023` | Tableau 11-10-0125-01, archive `11100125-fra.zip` | 2023, Canada |
| `2026-11-26-statcan-ecr-deciles-2023` | Tableau 11-10-0192-01, archive `11100192-fra.zip` | 2023, Canada, « Familles économiques et personnes hors famille économique », « Revenu total », « Limite supérieure du revenu » et « Revenu moyen » |
| `2026-11-26-statcan-ipc-annuel` | Tableau 18-10-0005-01, archive `18100005-fra.zip` | 2023 à 2025, Canada, « Ensemble » |
| `2026-11-26-statcan-quotidien-edm-2026-09-18` | Le Quotidien du 18 septembre 2026 | La page entière (la révision des poids, non citée) |

**Capturées par l'outil dans Chromium** : les pages 47, 460 et 461 du rapport « Dépenses fiscales, édition 2025 » du ministère des Finances du Québec (`2026-11-26-finances-quebec-depenses-fiscales-2025-taxes-consommation`, `-livres`, `-couches`).

## 11. Les valeurs relevées

- `data/2026/federal/household-spending.json` (nouveau sujet, le panier) : `consumerPriceIndex` (l'IPC de 2023, 2024 et 2025, `{ year, index }`), `incomeDeciles` (le revenu moyen de chaque décile de l'ECR, en dollars de 2024, `meanIncome`), `quintiles` (un groupe par quintile, du premier au cinquième, avec la dépense de chaque catégorie retenue de la section 6 ; une cellule supprimée s'omet), `householdTypes` (`coupleWithChildren` et `loneParent`, avec `childrensClothing` et `toys` quand ils sont publiés) et `storeFood` (`total`, les aliments achetés au magasin, et chaque catégorie taxable). Chaque valeur cite sa ligne entière du CSV, telle que servie, sous la source D `estimation-panier` (tâche 4.0) et avec la capture de son tableau ; les sources B de Statistique Canada restent au registre, chacune nommée par sa capture.
- `data/2026/federal/sales-tax.json` : `taxableStoreFood`, la part taxable (1) de chaque catégorie d'aliments taxable, sur l'exemple du guide RC4022.
- `data/2026/ontario/sales-tax.json` : `pointOfSaleRebates`, le taux remis au point de vente (0,08) sur `books` et `childrensClothing`.
- `data/2026/quebec/sales-tax.json` : `basketRates`, le taux de la TVQ des catégories qui s'écartent du taux général : `books` (0), et `otherPaperArticles` en deux périodes d'effet, au taux général du 1er janvier au 14 juillet 2026 puis à 0 du 15 juillet au 31 décembre.
- Toute autre catégorie du panier a le taux général de son côté : `hstRate`, `gstRate` et `qstRate`.

## Ce qui reste à confirmer

- Chaque citation, contre-vérifiée par le mainteneur.
- Le niveau affiché, décidé par le mainteneur le 2026-11-27 (tâche 4.0) : le poste est une estimation. Le panier est notre construction (la répartition de l'ECR pour l'EDM, la correspondance des catégories, la composition et l'indexation), cité sous la source D `estimation-panier` en interprétation 3 ; le poste reste « À confirmer » jusqu'à la contre-vérification et la revue du mainteneur, puis « Estimation », jamais « Officiel », même quand ses taux et ses règles, d'autorité A, sont contre-vérifiés.
