# Méthode : le panier de consommation et ses taxes de vente

Écrit le 26 novembre 2026 par la tâche 3.7 de [`../product/roadmap.md`](../product/roadmap.md). Le poste « Taxes de vente » de la spec (section 3) compte la TVH à Ottawa, la TPS et la TVQ à Gatineau, sur un même panier de consommation estimé. Les taux sont fixés par la loi (autorité A) ; le panier ne l'est pas : il se mesure (Statistique Canada, B) et ce document dit comment, depuis les valeurs publiées, on obtient celui d'un foyer de la v1 (D3 : une estimation a sa méthode écrite ici).

**Statut : proposition, en attente des décisions du mainteneur (section 9) et des téléchargements de la section 10.** Statistique Canada refuse l'outil de capture (section 1) : aucune valeur du panier n'est encore citée. Les montants de ce document qui viennent de Statistique Canada ont été lus, pour la recherche seulement, dans les fichiers CSV que Statistique Canada publie ; ils seront relus dans les captures du mainteneur, et ce sont ces captures que les fichiers de données citeront.

## 1. Ce qui refuse l'outil

- **Statistique Canada** (`www150.statcan.gc.ca`) répond HTTP 403 à l'outil de capture, pour ses tableaux, ses publications en PDF et son interface de données (une page « Vérification de sécurité »). L'outil ne contourne pas un blocage (D4) : chaque tableau passe par le mainteneur.
- Le visualiseur de tableaux de Statistique Canada ne propose aucun PDF, seulement des CSV (« Télécharger les données telles qu'affichées », « Télécharger le tableau au complet »). Or `--file` n'accepte qu'un PDF. Deux voies (décision 9.1) : le mainteneur imprime la vue du tableau en PDF depuis son navigateur, comme 3.3 l'envisageait pour une page de Revenu Québec ; ou l'outil apprend à enregistrer un CSV téléchargé à la main.
- **Revenu Québec** refuse l'outil (complément de D4) : ses pages sur la TVQ passent aussi par le mainteneur, imprimées en PDF.
- Répondent à l'outil : l'ARC (`canada.ca`), le gouvernement de l'Ontario (`ontario.ca`) et le ministère des Finances du Québec (`cdn-contenu.quebec.ca`, bulletin d'information 2026-4).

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

- **TPS/TVH** (ARC, guide RC4022, « Fournitures détaxées » et « Fournitures exonérées », capturable) : sont détaxés « les produits alimentaires de base comme le lait, le pain et les légumes », « les médicaments sur ordonnance et les frais de préparation d'ordonnances », « les appareils médicaux comme les appareils auditifs et les dents artificielles », « les produits d'hygiène féminine » ; sont exonérés « la plupart des services de santé et des services médicaux et dentaires », « les services de garde d'enfants », « la plupart des services d'enseignement », « les leçons de musique », « la plupart des services fournis par une institution financière », « l'émission de polices d'assurance ».
- **Remises de l'Ontario** (ministère des Finances de l'Ontario, « TVH : Remises au point de vente de l'Ontario », capturable) : « une remise au point de vente de la partie provinciale de 8 % de la TVH » sur « les livres », « les vêtements et chaussures pour enfants », « les sièges d'auto pour enfants et les sièges d'appoint », « les couches », « certains aliments et boissons » (les repas et boissons de moins de 4 $) et « les journaux ».
- **TVQ** (Revenu Québec, à télécharger) : le régime suit celui de la TPS pour les fournitures détaxées et exonérées, avec ses différences propres : le livre imprimé et les couches détaxés pour la TVQ seulement, et, depuis le 15 juillet 2026, certains aliments et produits d'hygiène (ci-dessous).
- **La détaxation du 15 juillet 2026** (ministère des Finances du Québec, bulletin d'information 2026-4 du 25 mai 2026, capturable ; précisions de Revenu Québec du 7 août 2026, à télécharger) : la TVQ ne s'applique plus, pour les fournitures « effectuées après le 14 juillet 2026 », à des aliments jusque-là taxables (la crème glacée, les produits de boulangerie sucrés et les poudings vendus en portion individuelle ou en quantité de moins de six unités, les salades et plateaux de fruits ou de légumes coupés, les noix et graines salées ou assaisonnées, les barres et mélanges à base de céréales, de noix ou de fruits séchés), sauf dans un établissement dont presque toutes les ventes d'aliments sont taxables, comme la plupart des restaurants, ni « au moyen d'un distributeur automatique » ; et au « papier hygiénique » et aux « mouchoirs en papier ». La TPS ne change pas. Pour 2026, la TVQ de ces catégories s'applique du 1er janvier au 14 juillet, 195 jours sur 365 (interprétation 2 ; décision 9.8 pour le format).

La correspondance des catégories de l'EDM, à confirmer par la décision 9.2 (les numéros sont ceux des catégories du tableau 11-10-0223-01) :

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

**La part taxable des aliments achetés au magasin** (recommandation 9.4 (b)) : le tableau 11-10-0125-01 détaille les aliments, sans quintile. La part taxable est la somme des catégories taxables (boissons gazeuses sucrées, eau gazéifiée et aromatisée, boissons énergisantes et sportives, bonbons et chocolats, collations à base de pommes de terre et autres collations, collations à base de céréales, barres de céréales) divisée par les aliments achetés au magasin, pour toute la région (interprétation 2 pour le calcul, 3 pour le choix des catégories), appliquée à la dépense de chaque quintile. Celles que la TVQ détaxe le 15 juillet 2026 (les barres de céréales) gardent la TPS toute l'année et la TVQ jusqu'au 14 juillet. La crème glacée, les pâtisseries et les noix ne se vendent pas toutes en portion individuelle : l'EDM ne le dit pas, elles restent détaxées (hypothèse affichée).

Une catégorie détaxée ou exonérée des deux côtés ne change aucune taxe : elle n'entre pas dans le calcul, et son montant n'est pas cité.

## 7. Les règles du calcul

1. Le revenu d'emploi brut du foyer, ramené en dollars de 2023 par l'IPC.
2. Pour chaque catégorie retenue (taxable d'au moins un côté) : sa dépense interpolée entre les quintiles, ou celle du type de ménage pour une catégorie des enfants, ramenée en dollars de l'année par l'IPC.
3. Une cellule supprimée (`F`) ne s'estime jamais : sa dépense reste dans la catégorie mère publiée, au traitement de la catégorie mère (les couches dans les produits de soins personnels, taxables des deux côtés). Une catégorie mère dont aucune valeur n'est publiée dans un quintile n'entre pas dans le panier de ce quintile, et l'hypothèse le dit.
4. Chaque taxe sur la somme des catégories de son traitement, arrondie une fois au cent sur l'année : la TVH (13 % et 5 %) à Ottawa ; la TPS et la TVQ à Gatineau, la TVQ des catégories détaxées le 15 juillet au prorata des jours.
5. Le poste « Taxes de vente », payé : la TVH à Ottawa, la TPS plus la TVQ à Gatineau, avec sa trace (le panier, chaque traitement, chaque taxe), sous des identifiants que la tâche 3.8 écrit (par exemple `sales-tax.*`).

Ordre de grandeur, lu pour la recherche (Canada, 2023, sans indexation ni composition, avec la part taxable des aliments approchée à 8 %) : le panier retenu va de 20 600 $ (premier quintile) à 61 300 $ (cinquième), et la taxe de Gatineau dépasse celle d'Ottawa d'environ 270 $ à 850 $ par an.

## 8. Ce que la méthode suppose

Chacune deviendra une hypothèse du poste (`Assumption`, tâche 3.9) :

- le panier est celui d'un ménage moyen de la région de l'EDM au même revenu, le même des deux côtés : la différence ne vient que des taxes, pas des habitudes d'achat d'une province ;
- tout est acheté dans la province de résidence, rien en ligne d'un vendeur d'ailleurs ni de l'autre côté de la rivière ;
- le revenu qui situe le foyer est son revenu d'emploi brut, sans ses prestations ; la répartition des revenus est celle des familles économiques de l'ECR ;
- le nombre d'enfants ne change pas les catégories des enfants ;
- les dépenses de 2023, indexées par l'IPC d'ensemble, pas par l'IPC de chaque catégorie ;
- les voyages, l'auto et ce que comptent les autres postes sont hors du panier (section 3) ;
- la taxe sur les primes d'assurance du Québec et la taxe de vente au détail de l'Ontario sur certaines primes ne sont pas des taxes de vente de ce poste ; l'assurance auto (3.10) dira si elle les compte.

## 9. Les décisions attendues, et la recommandation

1. **La capture des tableaux de Statistique Canada.** (a) Recommandée : le mainteneur imprime en PDF la vue de chaque tableau (section 10) et l'enregistre avec `--file`, comme une page de Revenu Québec ; aucun changement de l'outil. (b) L'outil apprend à enregistrer un CSV téléchargé à la main (`--file` d'un fichier `text/csv`, son texte dans `text.txt`), un complément de D4 : l'empreinte du fichier se recalcule en retéléchargeant la même vue, et les citations copient une ligne du CSV.
2. **La région du panier.** (a) Recommandée : le Canada, le même panier des deux côtés, la plus grande taille d'échantillon (une seule catégorie supprimée), sans prendre les habitudes de l'une des deux provinces. (b) L'Ontario, la province de la plus grande part de la région métropolitaine, avec ses cellules supprimées (section 2). (c) Un panier par côté (l'Ontario à Ottawa, le Québec à Gatineau) : contraire au « même panier » de la spec, et le Québec est le plus troué.
3. **La position du foyer dans les quintiles.** (a) Recommandée : l'interpolation entre les revenus moyens des quintiles de l'ECR (section 4). (b) Le quintile dont les limites de l'ECR encadrent le revenu, en escalier. (c) Les limites de l'EDM obtenues du Service à la clientèle de Statistique Canada : pas une page publiée, sans capture possible.
4. **La composition et les aliments.** (a) Recommandée : les catégories des enfants par le type de ménage (section 5) ; sinon, aucune composition, le panier du quintile tel quel. (b) Recommandée : la part taxable des aliments par le tableau détaillé (section 6) ; sinon, tous les aliments achetés au magasin détaxés, ce qui sous-estime la taxe des deux côtés.
5. **Les voyages.** Recommandé : écartés (section 3). Sinon, taxables au taux de la province de résidence.
6. **Le transport privé.** Recommandé : tout entier écarté du panier ; la recherche de l'auto (3.10) dit ce qu'elle compte de l'achat, de l'entretien et de leurs taxes. Sinon, l'entretien et les pièces dans le panier, l'achat et l'essence à l'auto.
7. **L'indexation.** (a) Recommandée : l'IPC d'ensemble du Canada, moyenne annuelle, de 2023 à la dernière année complète publiée (2025 pour le foyer de 2026, en dollars de 2025, ce que l'hypothèse dit). (b) La moyenne des douze derniers mois publiés. (c) L'IPC de l'Ontario.
8. **La date du 15 juillet dans le format de `data/`.** Une période d'effet commence un mois (`effectiveFrom { year, month }`). Recommandé : un jour facultatif dans `effectiveFrom` et `effectiveUntil` (`{ year, month, day }`), écrit dans `data/README.md` et vérifié par `ReferenceDataTests`, et la TVQ de chaque catégorie détaxée le 15 juillet en deux périodes. Sinon, une fraction citée de l'année (`{ numerator: 195, denominator: 365 }`), interprétation 2.

## 10. Les documents

**Capturables par l'outil** (la tâche les capture une fois les décisions prises) :

| Identifiant de capture | Source | Pour |
|---|---|---|
| `<date>-cra-rc4022-fournitures` | ARC, RC4022, « Renseignements généraux sur la TPS/TVH pour les inscrits » | Fournitures détaxées et exonérées |
| `<date>-ontario-remises-point-de-vente` | Ministère des Finances de l'Ontario, « TVH : Remises au point de vente de l'Ontario » | Les remises de la partie provinciale |
| `<date>-finances-quebec-bulletin-2026-4` | Ministère des Finances du Québec, bulletin d'information 2026-4 (PDF) | La détaxation du 15 juillet 2026 |

**À télécharger par le mainteneur**, chacun imprimé en PDF depuis son navigateur (« Enregistrer au format PDF ») puis enregistré avec, depuis la racine du dépôt :

```text
corepack pnpm --dir tools/capture capture --url "<URL>" --file <fichier.pdf> --id <identifiant>
```

L'identifiant porte la date du jour du téléchargement (`<date>`, par exemple `2026-11-27`). Avec la décision 9.2 (b), remplacer « Canada » par « Ontario » dans la géographie choisie.

| Identifiant | URL | Vue à imprimer |
|---|---|---|
| `<date>-statcan-edm-quintiles-2023` | `https://www150.statcan.gc.ca/t1/tbl1/fr/tv.action?pid=1110022301` | Géographie : Canada ; période : 2023 ; tous les quintiles ; toutes les catégories (« Ajouter/retirer des données ») |
| `<date>-statcan-edm-types-menage-2023` | `https://www150.statcan.gc.ca/t1/tbl1/fr/tv.action?pid=1110022401` | Canada ; 2023 ; « Toutes les classes », « Couples avec enfants », « Ménages monoparentaux sans personne additionnelle » ; toutes les catégories |
| `<date>-statcan-edm-aliments-2023` | `https://www150.statcan.gc.ca/t1/tbl1/fr/tv.action?pid=1110012501` | Canada ; 2023 ; toutes les catégories |
| `<date>-statcan-ecr-deciles-2023` | `https://www150.statcan.gc.ca/t1/tbl1/fr/tv.action?pid=1110019201` | Canada ; 2023 ; « Familles économiques et personnes hors famille économique » ; « Revenu total » ; « Limite supérieure du revenu » et « Revenu moyen » ; tous les déciles |
| `<date>-statcan-ipc-annuel` | `https://www150.statcan.gc.ca/t1/tbl1/fr/tv.action?pid=1810000501` | Canada ; « Ensemble » ; 2023, 2024 et 2025 |
| `<date>-statcan-quotidien-edm-2026-09-18` | `https://www150.statcan.gc.ca/n1/daily-quotidien/260918/dq260918a-fra.htm` | La page entière (la révision du 18 septembre 2026) |
| `<date>-revenu-quebec-fournitures-detaxees` | `https://www.revenuquebec.ca/fr/entreprises/taxes/tpstvh-et-tvq/regles-de-base-relatives-a-lapplication-de-la-tpstvh-et-de-la-tvq/types-de-fournitures/fournitures-detaxees/` | La page entière |
| `<date>-revenu-quebec-produits-enfants` | `https://www.revenuquebec.ca/fr/citoyens/taxes/biens-et-services-taxables-detaxes-ou-exoneres/tps-et-tvq/autres-situations/produits-et-services-pour-enfants/` | La page entière (les couches) |
| `<date>-revenu-quebec-livre-imprime` | `https://www.revenuquebec.ca/fr/citoyens/taxes/biens-et-services-taxables-detaxes-ou-exoneres/tps-et-tvq/autres-situations/livres/livre-imprime` | La page entière |
| `<date>-revenu-quebec-produits-alimentaires-base` | `https://www.revenuquebec.ca/fr/citoyens/taxes/biens-et-services-taxables-detaxes-ou-exoneres/tps-et-tvq/alimentation-produits-taxables-detaxes-ou-exoneres/produits-alimentaires-de-base/` | La page entière |
| `<date>-revenu-quebec-precisions-detaxation-2026` | `https://www.revenuquebec.ca/fr/salle-de-presse/nouvelles-fiscales/details/2026-08-07/precisions-concernant-la-detaxation-de-certains-produits-dans-le-regime-de-la-tvq/` | La page entière |

Avec la décision 9.1 (b), les six tableaux de Statistique Canada se téléchargent plutôt en CSV (« Télécharger les données telles qu'affichées »), après le changement de l'outil.

## Ce qui reste à confirmer

- Les décisions de la section 9, puis chaque citation, contre-vérifiée par le mainteneur.
- Le niveau affiché : le panier est d'autorité B, mais sa construction (la répartition de l'ECR pour l'EDM, la correspondance des catégories) est une interprétation 3 ; le poste restera « À confirmer » jusqu'à la revue du mainteneur, puis « Estimation » ou « Officiel » selon l'autorité de la source D que le mainteneur voudra pour la méthode (une source `D` du registre qui nomme ce document, si la méthode est jugée notre estimation plutôt qu'une mesure de Statistique Canada).
