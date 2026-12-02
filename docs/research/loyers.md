# Recherche : les loyers par quartier des deux villes

Écrit le 26 novembre 2026 par la tâche 3.1 de [`../product/roadmap.md`](../product/roadmap.md). Il choisit la source des loyers par quartier (question ouverte 1 de la spec), propose le découpage en quartiers des deux côtés, dit ce que les sources font du chauffage, mesure l'écart entre un loyer moyen et le loyer d'un nouvel arrivant, et relève ce que le loyer change ailleurs, avant toute donnée et tout code (D5). La tâche 3.2 (données) part de ses dernières sections, la tâche 3.4 (cas) de ses cas proposés.

Méthode : comme [`navetteur.md`](navetteur.md), chaque règle cite sa source du registre (`data/sources.json`), le texte exact copié du `text.txt` de sa capture (`data/captures/<id>/`) et le niveau d'interprétation de D3 (1 : lue telle quelle, 2 : dérivée par un calcul simple et écrit, 3 : règle interprétée d'un texte). Dans les tableaux de la SCHL, les cellules sont séparées par des tabulations, écrites ici par des espaces ; la lettre qui suit chaque loyer est sa cote de fiabilité. Tout est capturé par un agent et donc « À confirmer » jusqu'à la contre-vérification du mainteneur. Les chiffres qu'aucune capture ne porte (un tableau Excel, une page qui refuse l'outil) sont donnés pour éclairer la décision, avec leur adresse, et jamais proposés comme valeur citée.

**Décision du mainteneur, le 2026-11-26** : les quatre recommandations de la section 6 sont retenues (la SCHL seule, sans correction ; les quartiers du portail dans la ville ; le loyer qui ne change pas selon le chauffage ; les cotes « d » écrites et dites). La roadmap (« Résultat » de 3.1) et la spec (question ouverte 1) l'écrivent.

## Résumé

| Question | Réponse | Niveau |
|---|---|---|
| Source recommandée | L'Enquête sur les logements locatifs de la SCHL d'octobre 2025, loyer moyen par quartier et par nombre de chambres, lue dans le portail de l'information sur le marché de l'habitation (HMIP), et la moyenne de la ville dans sa subdivision de recensement (Ottawa (CV), Gatineau (V)) | B, interprétation 1 |
| Ce qu'elle mesure | Le loyer de tous les logements loués des immeubles d'initiative privée de 3 logements ou plus (appartements et maisons en rangée), vacants ou occupés, en octobre ; ni les appartements en copropriété loués, ni les maisons, ni les logements sociaux | 1 |
| Découpage | Les quartiers du portail de la SCHL qui sont dans la ville et publient au moins un loyer : 25 à Ottawa, 9 à Gatineau ; plus la moyenne de chaque ville | 1 pour les loyers, 3 pour le lien quartier-zone |
| Chauffage | Aucune source ne distingue un loyer chauffage compris : la SCHL mélange les deux sans rajustement. Le loyer ne change pas selon le choix du foyer ; seul le poste « Électricité et chauffage » (3.3) le lit | 1 |
| Loyer d'un nouvel arrivant | Plus haut que la moyenne de 2 % à 41 %, le plus souvent de 15 % à 30 %, selon la source, le côté et le nombre de chambres ; les sources ne s'accordent pas sur le côté où l'écart est le plus grand | 2 |
| Règles de hausse | Ontario : 2,1 % en 2026, aucun plafond entre deux locataires, logements occupés après le 15 novembre 2018 exemptés. Québec : 3,1 % au TAL en 2026, le nouveau locataire peut faire fixer son loyer s'il paie plus que le plus bas loyer des 12 derniers mois, sauf dans un immeuble de 5 ans ou moins | 1 |
| Ce que le loyer change ailleurs | Le CIOCEIF de l'Ontario (20 % du loyer de 2025), seul crédit des cas qui en dépend ; l'Allocation-logement du Québec ne vise que des revenus bien plus bas que ceux des cas | 1 et 3 |
| Décision | La SCHL seule, sans correction ; les quartiers du portail ; le loyer ne change pas selon le chauffage ; les cotes « d » écrites | prise le 2026-11-26 |

## 1. Les sources candidates

### La SCHL : l'Enquête sur les logements locatifs (autorité B)

**Ce qu'elle mesure.** Chaque octobre, un échantillon des immeubles locatifs d'initiative privée de 3 logements ou plus, dans les centres de 10 000 habitants ou plus. Le loyer moyen est celui de tous les logements, vacants ou occupés : un loyer payé, pas un loyer affiché. Le loyer des logements vacants, publié à part, est le loyer demandé.

> « La SCHL mène l’Enquête sur les logements locatifs chaque année en octobre pour mesurer les forces en présence sur le marché locatif. L’enquête porte sur un échantillon de logements pris dans tous les centres urbains de 10 000 habitants ou plus. Seuls les immeubles locatifs d’initiative privée qui comptent au moins 3 logements locatifs et qui sont sur le marché depuis au moins 3 mois sont inclus. Les logements ou les immeubles de logements sociaux et abordables ne sont pas inclus dans l’Enquête. »
> (`schl-methode-enquete-logements-locatifs`, capture `2026-11-26-schl-methode-enquete-logements-locatifs`, « Définitions et méthode d’enquête »)

> « Loyer moyen – Loyer moyen dans les immeubles neufs et existants. Il s’agit d’une moyenne pondérée des loyers de tous les logements, qu’ils soient vacants ou occupés. »
> (même capture)

> « Loyer moyen des logements vacants – Loyer moyen, dans les immeubles neufs et existants, des logements qui ont été déclarés comme étant vacants par les répondants. On parle aussi de loyer « demandé », c’est-à-dire le loyer que le propriétaire ou le gestionnaire de l’immeuble demande pour le logement vacant. »
> (même capture)

> « L’enquête a lieu pendant les 2 premières semaines d’octobre, et ses résultats reflètent la conjoncture du marché à ce moment-là. »
> (même capture)

**Découpage géographique.** La SCHL traite la RMR d'Ottawa-Gatineau comme deux centres : Ottawa (partie de l'Ontario, identifiant 1265 du portail) et Gatineau (partie du Québec, 1264). Le portail publie chacun par zone d'enquête, par subdivision de recensement (la municipalité), par quartier et par secteur de recensement. Les quartiers sont plus fins que les zones : 31 quartiers et 17 zones pour Ottawa, 12 quartiers et 4 zones pour Gatineau, dont certains hors des deux villes (Arnprior, Carleton Place, Clarence-Rockland, North Grenville, Cantley, le « reste » de la RMR).

**Nombres de chambres.** Studio, 1 chambre, 2 chambres, 3 chambres et plus, et le total. Par défaut, le portail mélange appartements et maisons en rangée (« En rangée / Appartements »), comme les tableaux 3.1 des données de la SCHL.

**Date.** Relevé dans les deux premières semaines d'octobre, publié en décembre (rapport du 11 décembre 2025 pour octobre 2025). L'enquête d'octobre 2026 paraîtra en décembre 2026, après cette recherche.

**Fiabilité publiée.** Chaque estimation porte une cote selon son coefficient de variation ; au-delà de 10 %, elle est supprimée (`**`).

> « A – Si le coefficient de variation est supérieur à 0 et inférieur ou égal à 2,5, le degré de fiabilité est excellent. »
> « D – Si le coefficient de variation est supérieur à 7,5 et inférieur ou égal à 10, alors le degré de fiabilité est passable. »
> « ** – Si le coefficient de variation est supérieur à 10, les données estimatives sont supprimées et non publiées. »
> (`schl-methode-enquete-logements-locatifs`, capture `2026-11-26-schl-methode-enquete-logements-locatifs`, « Codes de fiabilité des moyennes et des totaux »)

**Les loyers qu'elle donne pour 2026.** L'enquête d'octobre 2025, la dernière publiée, par ville :

> « Ottawa (CV) 1 332 a 1 597 a 1 918 a 2 078 a 1 741 a »
> (`schl-loyers-subdivisions-ottawa`, capture `2026-11-26-schl-loyers-subdivisions-ottawa`, tableau « Ottawa – Loyer moyen, selon le nombre de chambres par subdivision de recensement », octobre 2025, colonnes studio, 1 chambre, 2 chambres, 3 chambres +, total)

> « Gatineau (V) 1 046 c 1 360 a 1 450 a 1 506 b 1 413 a »
> (`schl-loyers-subdivisions-gatineau`, capture `2026-11-26-schl-loyers-subdivisions-gatineau`, même tableau pour Gatineau)

| Loyer mensuel moyen, octobre 2025 | Studio | 1 chambre | 2 chambres | 3 chambres + |
|---|---|---|---|---|
| Ville d'Ottawa (CV) | 1 332 $ (a) | 1 597 $ (a) | 1 918 $ (a) | 2 078 $ (a) |
| Ville de Gatineau (V) | 1 046 $ (c) | 1 360 $ (a) | 1 450 $ (a) | 1 506 $ (b) |
| Écart | 286 $ | 237 $ | 468 $ | 572 $ |

**Capture.** Les tableaux du portail se capturent tels quels (six captures : quartiers, subdivisions et zones, de chaque côté). Le site principal de la SCHL (`www.cmhc-schl.gc.ca`) affiche son contenu après le calme du réseau : sans option, l'outil n'en garde que le menu (80 caractères) ; avec `--selector h1`, qui attend un titre visible, il le garde entier. Le Rapport sur le marché locatif 2025 met chaque marché dans un onglet que l'outil n'ouvre pas : sa capture (`2026-11-26-schl-rapport-marche-locatif-2025`) n'a que l'onglet national, et le texte sur Ottawa et Gatineau cité plus bas n'a pas de capture. Les tableaux de données détaillés (`rmr-ottawa-2025-fr.xlsx`, `rmr-gatineau-2025-fr.xlsx`) sont des classeurs Excel, que l'outil ne lit pas (HTML et PDF seulement).

**Reproduction.** Chaque tableau porte « © Société canadienne d'hypothèques et de logement ». Les conditions de reproduction dans un dépôt public restent à vérifier avec celles des autres captures (spec, question ouverte 4).

### Statistique Canada : les Statistiques trimestrielles sur les loyers (autorité B, sans capture)

**Ce qu'elle mesure.** Le loyer demandé moyen, tiré des annonces des grandes plateformes en ligne, et, quand il est publié, le loyer payé moyen (Enquête sur la population active), chaque trimestre, par partie de la RMR (Ottawa-Gatineau partie de l'Ontario, partie du Québec), par type de logement et nombre de chambres, en partenariat avec la SCHL. Il comprend le marché secondaire (appartements en copropriété, maisons), mais aucun découpage plus fin que la partie de la RMR, et les estimations sont « expérimentales ». Le loyer demandé ne tient pas compte des services compris.

**Les loyers qu'elle donne pour 2026** (tableau 46-10-0092-01, lu par son service de données le 26 novembre 2026, deuxième trimestre de 2026, le plus récent, diffusé le 9 septembre 2026) :

| Loyer demandé moyen, appartements, T2 2026 | Studio | 1 chambre | 2 chambres | 3 chambres + |
|---|---|---|---|---|
| Partie de l'Ontario | 1 550 $ | 1 900 $ | 2 360 $ | 2 740 $ |
| Partie du Québec | 1 070 $ | 1 440 $ | 1 700 $ | 1 910 $ |

Loyer payé moyen publié : 1 690 $ pour 1 chambre dans la partie de l'Ontario, 1 370 $ pour 2 chambres dans la partie du Québec ; les autres cellules de loyer payé sont supprimées dans le tableau.

**Pourquoi pas de capture.** Statistique Canada répond HTTP 403 à l'outil (Chromium sans interface), sur le tableau, sur Le Quotidien et sur la page de l'enquête, alors que les mêmes adresses répondent à un client ordinaire : l'outil ne contourne pas ce blocage (complément de D4). Le complément de D4 ne prévoit que le PDF téléchargé à la main ; or le PDF du Quotidien (`https://www150.statcan.gc.ca/n1/daily-quotidien/260909/dq260909c-fra.pdf`) ne porte pas les montants d'Ottawa-Gatineau dans son texte (son graphique n'a que des barres), et le tableau ne se télécharge qu'en CSV. Ces chiffres ne peuvent donc pas être cités aujourd'hui.

**Reproduction.** Licence ouverte de Statistique Canada (à confirmer, question ouverte 4).

### Les rapports de loyers affichés (autorité C)

**Zumper** (capturé). La médiane des loyers affichés sur sa plateforme pendant les 30 derniers jours, à l'échelle de la ville, par nombre de chambres, mise à jour chaque jour ; aucun quartier dans le texte de la page (ses blocs de comparaison se chargent après la capture), aucune cote de fiabilité, un petit nombre d'annonces à Gatineau, et une page qui parle tour à tour de médiane et de moyenne.

> « Studios in Ottawa rent for about $1,708/month, 1-bedrooms around $1,950/month, and 2-bedrooms at $2,395/month, with 3-bedrooms at $2,650/month and 4+ bedrooms reaching $2,895/month. »
> (`zumper-loyers-ottawa`, capture `2026-11-26-zumper-loyers-ottawa`, retirée du dépôt le 2026-12-02, « Rent ranges by bedroom »)

> « Studios in Gatineau run around $1,295/month, 1-bedrooms around $1,495/month, and 2-bedrooms around $1,649/month, with 3-bedrooms at $1,895/month and 4+ bedrooms at $2,475/month. »
> « Gatineau sits 16.1% more affordable than the $1,900/month national median, with 99 total rentals primarily composed of apartments, making it a moderately priced market for renters. »
> (`zumper-loyers-gatineau`, capture `2026-11-26-zumper-loyers-gatineau`, retirée du dépôt le 2026-12-02)

> « Rent prices are based on Zumper's rental listings from the past 30 days. Median rent is calculated across all available listings and property types on the platform. »
> (`zumper-loyers-ottawa`, capture `2026-11-26-zumper-loyers-ottawa`, retirée du dépôt le 2026-12-02, « Methodology »)

**Rentals.ca et Urbanation** (rapport national mensuel des loyers affichés, par ville, Ottawa et Gatineau compris) : le site répond HTTP 403 à l'outil comme à un client ordinaire, sur le rapport comme sur les pages des villes. Pas de capture. Sa méthode (les annonces de son réseau) n'a donc pas pu être lue à la source.

**liv.rent** (rapports mensuels de l'Ontario) : HTTP 405 à l'outil. Pas de capture.

Aucune de ces sources ne publie un loyer par quartier lisible par l'outil : une source C ne pourrait servir qu'à la moyenne de la ville.

### Ce que publient les deux villes

Ni la Ville d'Ottawa ni la Ville de Gatineau ne publient une mesure des loyers à elles : leurs documents trouvés (plans et portraits de l'habitation) reprennent l'enquête de la SCHL. Pas de capture : il n'y a rien qu'elles mesurent. Leur découpage en quartiers ou en secteurs n'a pas de loyer.

### Le marché secondaire et les logements neufs

Le portail de la SCHL publie aussi un loyer moyen des appartements en copropriété loués (2 503 $ pour 2 chambres à Ottawa, 1 578 $ à Gatineau, selon le Rapport sur le marché locatif 2025, sans capture) et, dans ses classeurs, celui des immeubles achevés entre juillet 2022 et juin 2025 (tableau 3.1.7 : 2 140 $, 2 669 $ et 2 902 $ pour 1, 2 et 3 chambres ou plus à Ottawa ; 1 849 $, 2 187 $ et 2 257 $ à Gatineau). Ni l'un ni l'autre n'a de découpage par quartier utilisable. Ils montrent seulement que ce qu'un nouvel arrivant trouve à louer est souvent plus cher que la moyenne (section 4).

## 2. Le découpage en quartiers

**Proposition.** Les quartiers du portail de la SCHL (« Quartiers », type de géographie 6 du portail) qui sont dans la ville et publient au moins un loyer de 1 chambre, 2 chambres ou 3 chambres et plus, et la moyenne de la ville, lue dans la subdivision de recensement de la ville (Ottawa (CV), Gatineau (V)), et non dans le total de la partie de la RMR, qui compte des municipalités voisines.

- Un quartier du portail est une géographie de la source : son loyer s'y lit tel quel, sans aucun rattachement à faire.
- Les zones (17 et 4) sont plus grossières : 3 dans la ville de Gatineau seulement (Hull, Aylmer, Gatineau). Elles ne servent que si la décision retient une correction par zone (section 6, option B), puisque le loyer des logements vacants n'est publié que par zone.
- Écartés : les quartiers hors de la ville (Arnprior, Carleton Place, Clarence-Rockland, North Grenville (MU), Cantley, Gatineau RMR (reste)) et ceux dont aucun loyer n'est publié (Ottawa (zones rurales Ouest), Buckingham).

### Ottawa : 25 quartiers

Loyers mensuels moyens d'octobre 2025 (`schl-loyers-quartiers-ottawa`, capture `2026-11-26-schl-loyers-quartiers-ottawa`), avec leur cote ; `**` : supprimé par la SCHL. La zone est celle du portail dont le nom contient celui du quartier, ou dont les loyers sont les mêmes ; « ? » : à confirmer sur la carte du portail (interprétation 3, utile seulement pour l'option B).

| Quartier (nom de la SCHL) | Zone | Studio | 1 ch. | 2 ch. | 3 ch. + |
|---|---|---|---|---|---|
| Alta Vista | Alta Vista | 1 292 a | 1 605 b | 1 907 b | ** |
| Barrhaven/Nepean (zones rurales) | Nepean ? | ** | ** | ** | 1 997 a |
| Basse-ville | Côte-de-Sable/Basse-ville | 1 402 b | 1 780 b | 2 067 c | ** |
| Bayshore/Crystal Beach/West College | Nepean ? | ** | 1 629 c | 1 799 c | 2 029 c |
| Beacon Hill/Cyrville | Gloucester Nord/Orléans ? | ** | 1 713 a | 1 847 c | 1 795 b |
| Britannia/Lincoln Heights | Westboro S/Parc Hampton/Britannia | 1 237 b | 1 420 a | 1 679 a | 2 056 b |
| Carlington | Carlington/Iris | 1 160 a | 1 367 a | 1 556 a | 2 068 b |
| Centre-ville | Centre-ville (mêmes loyers) | 1 358 a | 1 601 a | 2 021 a | 2 413 b |
| Centre-ville Ouest/Fisher Park | ? | 1 327 c | 1 692 d | 2 028 c | ** |
| Côte-de-Sable | Côte-de-Sable/Basse-ville | 1 342 a | 1 611 a | 2 158 b | 2 824 b |
| Glebe | Glebe/Vieil Ottawa-Sud | 1 357 b | 1 770 b | 1 992 b | 2 440 c |
| Gloucester/Orléans (Ouest) | Gloucester Nord/Orléans | 1 179 a | 1 494 b | 1 921 b | 1 814 b |
| Hampton Park | Westboro S/Parc Hampton/Britannia | ** | ** | 1 983 c | ** |
| Hunt Club/South Keys | Hunt Club/South Keys (mêmes loyers) | 1 007 a | 1 440 a | 1 768 b | 2 284 a |
| Iris/Queensway Terrace/Whitehaven | Carlington/Iris | 1 142 a | 1 370 a | 1 635 a | 1 928 b |
| Kanata/Stittsville | Périphérie d'Ottawa Ouest ? | 1 847 a | 2 109 a | 2 527 a | ** |
| Knoxdale/Merivale/East College | Nepean ? | 1 392 a | 1 517 a | 1 800 a | 2 123 a |
| New Edinburgh/Manor Park/Rockcliffe Park | New Edinb./Manor Park/Overbrook | 1 132 a | 1 354 b | 1 650 b | 1 654 b |
| Orléans (Es)t/Ottawa (zones rurales Est) | Périphérie d'Ottawa Est ? | ** | 2 004 a | 2 465 a | 2 766 a |
| Overbrook/Castle Heights | New Edinb./Manor Park/Overbrook | 1 168 a | 1 687 b | 2 108 c | 1 608 b |
| Quartier chinois/Hintonburg | Qtr chinois/Hintonburg/Westboro N | 1 341 b | 1 726 a | 2 213 b | ** |
| Vanier | Vanier (mêmes loyers) | 1 122 b | 1 407 a | 1 518 b | 1 721 c |
| Vieil Ottawa-Sud | Glebe/Vieil Ottawa-Sud | 1 319 c | 1 784 b | 2 123 b | 2 077 c |
| Westboro Nord/Pré Tunney | Qtr chinois/Hintonburg/Westboro N | 1 461 b | 1 625 b | 2 188 b | ** |
| Westboro Sud | Westboro S/Parc Hampton/Britannia | 1 196 a | 1 384 a | 1 649 b | ** |
| **Ville d'Ottawa (CV)** | | 1 332 a | 1 597 a | 1 918 a | 2 078 a |

Publiés : 20 sur 25 pour un studio, 23 pour 1 chambre, 24 pour 2 chambres, 17 pour 3 chambres et plus ; une seule cote « d » (Centre-ville Ouest/Fisher Park, 1 chambre).

### Gatineau : 9 quartiers

Loyers mensuels moyens d'octobre 2025 (`schl-loyers-quartiers-gatineau`, capture `2026-11-26-schl-loyers-quartiers-gatineau`).

| Quartier (nom de la SCHL) | Zone | Studio | 1 ch. | 2 ch. | 3 ch. + |
|---|---|---|---|---|---|
| Centre-ville | Hull ? | ** | 1 737 b | 1 893 c | 2 302 d |
| Du Moulin | Gatineau ? | ** | ** | 1 303 c | 1 233 c |
| Lac-Deschênes | Aylmer ? | 1 282 b | ** | ** | 1 927 d |
| Lac-des-Fées/Mont-Bleu/Hautes-Plaines | Hull ? | 895 d | 1 153 b | 1 218 b | ** |
| Le Plateau | Hull ou Aylmer ? | 1 598 a | 1 658 a | 1 771 a | 2 007 b |
| Les Golfs | Aylmer ? | ** | 1 746 a | 2 169 b | ** |
| Masson-Angers | Gatineau ? | ** | ** | ** | 1 830 a |
| Rivière-Blanche | Gatineau ? | ** | ** | 1 448 c | ** |
| Rivière-Gatineau/Les Rapides | Gatineau ? | ** | 956 b | 1 158 b | 1 198 d |
| **Ville de Gatineau (V)** | | 1 046 c | 1 360 a | 1 450 a | 1 506 b |

Publiés : 3 sur 9 pour un studio, 5 pour 1 chambre, 7 pour 2 chambres, 6 pour 3 chambres et plus ; quatre cotes « d ». Le côté Gatineau a donc beaucoup de trous : la SCHL y compte 33 553 appartements d'initiative privée, contre 82 160 dans la partie de l'Ontario (tableau 1.1.3 des classeurs, octobre 2025, sans capture), et supprime ce que son échantillon ne mesure pas assez bien.

**Ce que vaut « la moyenne de la ville ».** Le loyer moyen de la subdivision de recensement : tous les logements de l'univers de l'enquête dans la ville, pondérés par leur nombre. Ce n'est pas la moyenne des quartiers. Pour Gatineau, il est presque celui de la partie de la RMR (1 360 $ contre 1 362 $ pour 1 chambre), Chelsea et Thurso pesant peu ; pour Ottawa, aussi (1 597 $ contre 1 593 $).

**Un quartier sans loyer publié** pour le nombre de chambres du foyer : ni la SCHL ni nous ne l'estimons. 3.6 décide entre la moyenne de la ville, dite en hypothèse, et un 400 qui nomme le champ (consigne de 3.2).

**La cote « d »** (fiabilité « passable » pour la SCHL) : cinq cellules en tout parmi les quatre nombres de chambres (une à Ottawa, quatre à Gatineau). Recommandation : les écrire comme les autres, puisque la SCHL les publie et que la citation garde la lettre dans son texte, mais le dire dans l'hypothèse du poste. L'autre choix est de les traiter comme supprimées.

## 3. Le chauffage et l'électricité compris ou non

**Règle.** Aucune source ne publie un loyer selon que le chauffage ou l'électricité sont compris. La SCHL relève le loyer réel, services compris ou non, sans rajustement :

> « Loyer : Montant réel que les locataires paient pour leur logement. Aucun rajustement n’est fait selon que des commodités et services tels que le chauffage, l’électricité, le stationnement et l’eau chaude sont inclus ou non dans le loyer (c’est-à-dire que les services comme le chauffage, l’électricité et l’eau chaude peuvent être inclus ou non dans le loyer). »
> (`schl-methode-enquete-logements-locatifs`, capture `2026-11-26-schl-methode-enquete-logements-locatifs`, « Définitions »)

Statistique Canada dit de même de ses loyers demandés (note aux lecteurs du 9 septembre 2026, sans capture) : ils « ne tiennent pas compte des variations de la qualité », dont « l'inclusion de services publics ». Zumper n'en dit rien.

**Conséquence pour 3.3 et 3.6 (interprétation 3).** Le loyer d'un quartier est le même que le foyer dise le chauffage compris ou non : c'est une moyenne qui mélange les deux. Le choix du foyer ne change que le poste « Électricité et chauffage » : chauffage compris, ce poste ne compte que l'électricité hors chauffage (et rien si l'électricité est aussi comprise, ce que 3.3 décide de demander ou non) ; chauffage non compris, il compte le chauffage. Le poste ne peut donc ni compter deux fois ni oublier un montant pour un logement donné, mais la moyenne de la SCHL comprend une part inconnue de chauffage : le loyer d'un logement chauffage non compris est un peu surestimé, celui d'un logement chauffage compris un peu sous-estimé. L'hypothèse du poste le dit. 3.3 cherche une source B de la part des logements loués dont le loyer comprend le chauffage, de chaque côté (par exemple le Recensement), pour en dire l'ordre de grandeur, sans changer le loyer.

## 4. L'écart entre une moyenne de tous les logements loués et le loyer d'un nouvel arrivant

**Ce que mesurent les sources.** Un nouvel arrivant signe un bail au loyer demandé d'un logement libre. Trois mesures publiques l'approchent ; aucune ne se lit par quartier.

1. **Les logements vacants de la SCHL** (même enquête, octobre 2025, tableau 3.1.9 des classeurs Excel, appartements et maisons en rangée, sans capture : l'outil ne lit pas un classeur). Loyer demandé des logements vacants contre loyer des logements occupés, par partie de la RMR :

   | Octobre 2025 | Studio | 1 ch. | 2 ch. | 3 ch. + |
   |---|---|---|---|---|
   | Ottawa, vacants / occupés | 1 508 / 1 325 (+14 %) | 2 025 / 1 579 (+28 %) | 2 438 / 1 902 (+28 %) | 2 428 / 2 084 (+17 %) |
   | Gatineau, vacants / occupés | 1 325 / 1 032 (+28 %) | 1 697 / 1 340 (+27 %) | 2 022 / 1 434 (+41 %) | ** / 1 496 |

   Le même classeur les donne par zone, avec beaucoup de cellules supprimées (à Gatineau, la zone « Gatineau » n'a que son total). Le Rapport sur le marché locatif 2025 le commente pour Ottawa (onglet non capturé) : « En général, les logements vacants sont 13 % plus chers que les unités occupées. Les écarts sont un peu plus élevés pour les logements de deux chambres et plus (17 %) », chiffres qu'il ne rattache à aucun tableau et que le tableau 3.1.9 ne redonne pas ; et pour Gatineau : « Les logements inoccupés, souvent nouvellement construits, affichent des loyers moyens plus élevés que les logements occupés ».

2. **Les loyers demandés de Statistique Canada** (deuxième trimestre de 2026, sans capture), rapportés au loyer moyen de la SCHL d'octobre 2025 de la même partie de la RMR : à Ottawa +16 % (studio), +19 % (1 chambre), +23 % (2 chambres), +31 % (3 chambres et plus) ; à Gatineau +2 %, +6 %, +17 % et +27 %. Le loyer demandé de 2 chambres de la partie du Québec dépasse son loyer payé de 24 % (1 700 $ contre 1 370 $), celui de 1 chambre de la partie de l'Ontario de 12 % (1 900 $ contre 1 690 $).

3. **Les loyers affichés de Zumper** (novembre 2026, capturés), rapportés au loyer moyen de la ville : à Ottawa +28 %, +22 %, +25 % et +28 % ; à Gatineau +24 %, +10 %, +14 % et +26 %.

La SCHL constate aussi, sans chiffre local capturé, que les loyers demandés baissent depuis 2025 :

> « Les loyers demandés1, c’est-à-dire les loyers annoncés pour les logements à louer, continuent de diminuer à Toronto, à Vancouver et à Calgary. Cependant, leur baisse a été moins marquée au quatrième trimestre de 2025 qu’un an plus tôt. Ottawa se joint maintenant à ce groupe, car les loyers demandés s’y sont repliés depuis le deuxième trimestre de 2025. »
> (`schl-mise-a-jour-marche-locatif-mi-annee-2026`, capture `2026-11-26-schl-mise-a-jour-mi-annee-2026`, « Faits saillants »)

**Ce qui en ressort (interprétation 2).** Le loyer d'un nouvel arrivant dépasse la moyenne de tous les logements loués de 2 % à 41 %, le plus souvent de 15 % à 30 %, des deux côtés. Mais les sources ne s'accordent pas sur le côté où l'écart est le plus grand, et c'est ce qui compte pour une comparaison :

| Écart mensuel Ottawa moins Gatineau | 1 chambre | 2 chambres | 3 chambres + |
|---|---|---|---|
| Loyer moyen de la SCHL, villes, octobre 2025 | 237 $ | 468 $ | 572 $ |
| Logements vacants de la SCHL, parties de la RMR, octobre 2025 | 328 $ | 416 $ | ** |
| Loyers demandés de Statistique Canada, T2 2026 | 460 $ | 660 $ | 830 $ |
| Loyers affichés de Zumper, villes, novembre 2026 | 455 $ | 746 $ | 755 $ |

Une correction tirée des logements vacants de la SCHL réduirait l'écart pour 2 chambres ; une correction tirée des loyers affichés l'agrandirait de 200 $ à 300 $ par mois. Le loyer moyen de la SCHL sous-estime le loyer d'un nouvel arrivant des deux côtés, d'environ 300 $ à 500 $ par mois pour 2 chambres, et sous-estime probablement l'écart entre les deux villes, sans qu'une source publique et capturable dise de combien.

**Les règles des deux provinces, pour « au-delà de l'argent » (3.15).**

*Ontario.* Le taux légal plafonne la hausse d'un locataire en place, mais pas le loyer entre deux locataires, ni celui d'un logement occupé pour la première fois après le 15 novembre 2018 :

> « Le taux légal ne s’applique pas dans les cas suivants : les nouveaux immeubles, les ajouts à des bâtiments existants et la plupart des nouveaux appartements en sous-sol qui sont occupés pour la première fois à des fins d’habitation après le 15 novembre 2018; les logements locatifs où il y a un changement de locataires (le locateur et le nouveau locataire s’entendent sur le montant du loyer); »
> « 2026 2,1 »
> « Le taux légal d’augmentation des loyers a été établi à 1,9 % pour 2027. »
> (`ontario-augmentations-loyers`, capture `2026-11-26-ontario-augmentations-loyers`, « Taux légal d’augmentation des loyers » et « Taux légaux d’augmentation antérieurs »)

*Québec.* Aucun plafond n'est fixé d'avance : le locateur propose une hausse, le locataire peut la refuser, et le Tribunal administratif du logement la fixe selon ses pourcentages (3,1 % de base pour un bail qui débute entre le 2 avril 2026 et le 1er avril 2027). Surtout, le nouveau locataire peut faire fixer son loyer s'il paie plus que le plus bas loyer des 12 mois précédents, sauf dans un immeuble de 5 ans ou moins :

> « Lors de la conclusion du bail, le locateur doit remettre au nouveau locataire un avis indiquant le loyer le plus bas payé au cours des 12 mois précédant le début du bail ou, le cas échéant, le loyer fixé par le Tribunal au cours de la même période, ainsi que toute autre mention prescrite par les règlements pris par le gouvernement. Le locateur doit, à cet effet, remplir la section G du formulaire de bail. »
> « le logement est situé dans un immeuble construit depuis 5 ans ou moins ou dont l’utilisation à des fins résidentielles résulte d’un changement d’affectation depuis 5 ans ou moins; »
> « Le nouveau locataire (ou sous-locataire) peut demander au Tribunal de fixer son loyer s'il paie un loyer supérieur à celui qui est indiqué dans l'avis ou à celui déjà fixé par le Tribunal. La demande doit alors être présentée dans les 10 jours qui suivent la date de la conclusion du bail (ou de la sous-location). »
> (`tal-avis-nouveau-locataire`, capture `2026-11-26-tal-avis-nouveau-locataire`)

> « Pourcentage de base pour le loyer 3,1 % »
> (`tal-pourcentages-fixation-loyer-2026`, capture `2026-11-26-tal-pourcentages-2026`, tableau 1, bail débutant entre le 2 avril 2026 et le 1er avril 2027 ; les cellules sont sur des lignes séparées dans le texte capturé)

**Niveau.** 1 pour chaque règle lue. 3 pour leur effet sur l'écart : aucune source ne mesure la part des nouveaux baux de Gatineau dont le loyer est fixé par le Tribunal, et l'écart des logements vacants de la SCHL (+41 % pour 2 chambres à Gatineau) montre que la règle du Québec n'empêche pas un loyer demandé bien au-dessus de la moyenne, en particulier dans les immeubles neufs, qu'elle exempte.

## 5. Ce que le loyer change ailleurs

**Le CIOCEIF de l'Ontario** (2.10, 2.15). Son coût d'habitation est 20 % du loyer payé en 2025, que la comparaison suppose égal au loyer de l'année (D6). Le loyer à inscrire est le loyer total, sans les autres produits et services :

> « Multipliez votre loyer payé en Ontario pour 2025 par 20 %. »
> (`cra-cioceif-feuille-seules-2026`, capture `2026-11-25-cra-cioceif-feuille-seules-2026`)

> « Vous devez inscrire le loyer total payé pour votre résidence principale en 2025 à la case 61100. »
> « les autres coûts liés à votre loyer pour les produits et services (par exemple, les frais pour la nourriture, l'entretien et d’autres commodités) »
> (`cra-cioceif-questions-reponses`, capture `2026-11-26-cra-cioceif-questions-reponses`, questions 10 et 12)

Un loyer chauffage compris s'inscrit donc en entier (interprétation 3 : le chauffage n'est pas nommé parmi les exclusions). Comme le loyer du quartier ne change pas avec le chauffage (section 3), le CIOCEIF non plus. L'enquête d'octobre 2025 mesure justement des loyers de 2025, ce qui rend l'hypothèse de D6 moins forte qu'avec un loyer de 2026.

Pour tout loyer annuel entre 1 450 $ (la composante énergie est entière) et 47 200 $ (la composante impôts fonciers atteint 944 $), le CIOCEIF d'un résident de moins de 64 ans vaut 290 + 73 + 2 % du loyer, moins 2 % du revenu au-delà du seuil : tous les loyers d'Ottawa de la section 2 (de 12 084 $ à 33 888 $ par an) tombent dans la même branche du calcul.

**L'Allocation-logement du Québec** (Société d'habitation du Québec, administrée par Revenu Québec). Elle dépend du loyer, mais seulement pour une famille avec un enfant à charge ou une personne de 50 ans ou plus, dont le loyer (plus 1 340 $ si l'électricité ou le chauffage ne sont pas compris, plus 445 $ d'assurance) atteint 30 % du revenu familial, et sous des revenus maximaux de 24 800 $ à 48 840 $ au 1er octobre 2026 :

> « Est admissible au Programme un particulier dont lui ou, le cas échéant, son conjoint a au moins un enfant à charge ou a cinquante (50) ans ou plus. »
> « Famille biparentale avec deux enfants et plus 48 000 $ 48 600 $ 48 840 $ »
> « 170 $ si le taux d’effort au logement est plus grand ou égal à 80 %. »
> (`shq-allocation-logement-normes`, capture `2026-11-26-shq-allocation-logement-normes`, sections 5.1, 5.3 et 8.1)

Elle se demande à Revenu Québec, versée d'octobre à septembre sur le revenu de l'année précédente. Aucun cas de référence n'y a droit (le plus bas revenu familial d'un cas avec enfants est de 55 000 $). Proposition : hors de la v1, dit dans l'hypothèse du poste des prestations pour un foyer qui pourrait y avoir droit ; une tâche à part l'ajoute si le mainteneur le veut.

**Le reste.** La composante logement du crédit d'impôt pour solidarité ne dépend pas du loyer, seulement d'être locataire (2.11). Aucune prestation fédérale ni autre crédit de l'Ontario ne dépend du loyer (2.10). Aucun crédit du Québec relevé par la phase 2 n'en dépend.

## 6. Recommandation

Quatre options, avec ce qu'elles donnent :

| Option | Loyer d'un quartier | Autorité, interprétation | Niveau affiché | Capture | Ce qu'il manque |
|---|---|---|---|---|---|
| **A. La SCHL seule** (recommandée) | Loyer moyen d'octobre du quartier, ou de la ville | B, 1 | Officiel après contre-vérification | les tableaux du portail, déjà capturés | rien |
| B. La SCHL corrigée par ses logements vacants | Loyer moyen du quartier × (loyer des vacants ÷ loyer moyen) de la partie de la RMR et du nombre de chambres | B, 2 | Officiel après contre-vérification | le tableau 3.1.9 n'existe qu'en classeur Excel | une option de l'outil pour lire un classeur (tâche d'outillage) ; le rapport de 3 chambres et plus de Gatineau est supprimé |
| C. La SCHL corrigée par les loyers demandés de Statistique Canada | Loyer moyen du quartier × (loyer demandé ÷ loyer moyen SCHL) de la partie de la RMR | D (deux sources, deux dates, deux univers), méthode dans `docs/methods/` | Estimation | Statistique Canada refuse l'outil et ne publie pas ces montants en PDF | une capture possible ; une décision sur la forme d'une estimation faite de plusieurs captures |
| D. Un rapport de loyers affichés seul | Loyer affiché de la ville, sans quartier | C, 1 | Estimation | Zumper oui, Rentals.ca non | les quartiers ; la fiabilité à Gatineau (99 annonces) |

**Pourquoi A.** C'est ce que la spec demande (« Loyer moyen par quartier et nombre de chambres »), la seule source publique qui descend au quartier, mesurée de la même façon et le même mois des deux côtés, capturable aujourd'hui, et lue telle quelle. Une correction ajoute une incertitude que les sources ne savent pas trancher : selon la source, elle agrandit ou réduit l'écart entre les deux villes (section 4). A ne prétend pas donner le loyer d'un nouvel arrivant : le poste le dit dans son hypothèse (« loyer moyen de tous les logements loués en octobre 2025 dans les immeubles locatifs de 3 logements ou plus ; un logement libre se loue en général plus cher, des deux côtés »), et « au-delà de l'argent » (3.15) donne l'écart mesuré et les règles des deux provinces.

**Ce qu'il en coûte.** Le loyer servi est sous-estimé pour un nouvel arrivant, de quelques centaines de dollars par mois, des deux côtés ; l'écart entre les villes l'est probablement aussi. Si le mainteneur préfère approcher le loyer d'un nouvel arrivant, l'option B est la seule qui reste dans la même source et la même autorité : elle demande d'abord une petite tâche d'outillage (capturer le texte d'un classeur Excel, comme un PDF) et la règle des cellules supprimées.

**L'année.** Pour 2026, l'enquête d'octobre 2025, la dernière publiée avant le début de l'année et celle qui mesure des loyers de 2025 comme le CIOCEIF ; pour 2027, celle d'octobre 2026, publiée en décembre 2026. Chaque loyer porte `validUntil` au 31 décembre de l'année qu'il sert (un prix courant, D3) : 2026-12-31 pour l'enquête d'octobre 2025.

**Décision demandée au mainteneur** (une seule fois, `sidehub-cli task blocker`) :

1. la source : A (recommandée), B, C ou D ;
2. le découpage : les quartiers du portail de la SCHL dans la ville (recommandé, 25 et 9), ou les zones (14 et 3) ;
3. le chauffage : le loyer ne change pas selon le chauffage compris, seul le poste de 3.3 le lit (recommandé) ;
4. les cellules de cote « d » : écrites et dites dans l'hypothèse (recommandé), ou traitées comme supprimées.

Aucun document n'est à télécharger par le mainteneur pour l'option A. Pour mémoire, ce qui refuse l'outil ou qu'il ne lit pas : Statistique Canada (HTTP 403, et aucun PDF ne porte les montants), Rentals.ca (403), liv.rent (405), les classeurs Excel de la SCHL et l'onglet de chaque marché de son rapport.

## Pour 3.2 : les valeurs à écrire

Selon l'option A, sous réserve de la décision.

**Chemins.** `data/2026/ottawa/rent.json` et `data/2026/gatineau/rent.json` (sujet `rent`, juridictions municipales déjà prévues), en dollars par mois, tels que la SCHL les publie (le calcul de 3.6 les multiplie par 12) :

```text
{
  "year": 2026, "jurisdiction": "ottawa", "subject": "rent",
  "cityAverage": { "studio": ..., "oneBedroom": ..., "twoBedrooms": ..., "threeBedroomsOrMore": ... },
  "neighbourhoods": {
    "altaVista": { "studio": ..., "oneBedroom": ..., "twoBedrooms": ... },
    ...
  }
}
```

Une cellule supprimée (`**`) s'omet, comme une valeur qui n'existe pas (`data/README.md`) ; un quartier garde au moins une valeur, sinon il n'est pas dans la liste.

**Citations.**

| Valeurs | Source | Capture | Citation type |
|---|---|---|---|
| `$.cityAverage.*` d'Ottawa | `schl-loyers-subdivisions-ottawa` | `2026-11-26-schl-loyers-subdivisions-ottawa` | `"Ottawa (CV) 1 332 a 1 597 a 1 918 a 2 078 a"`, emplacement : ligne « Ottawa (CV) », colonne du nombre de chambres |
| `$.cityAverage.*` de Gatineau | `schl-loyers-subdivisions-gatineau` | `2026-11-26-schl-loyers-subdivisions-gatineau` | `"Gatineau (V) 1 046 c 1 360 a 1 450 a 1 506 b"` |
| `$.neighbourhoods.<code>.*` d'Ottawa | `schl-loyers-quartiers-ottawa` | `2026-11-26-schl-loyers-quartiers-ottawa` | la ligne du quartier jusqu'à la colonne citée, par exemple `"Alta Vista 1 292 a 1 605 b"` |
| `$.neighbourhoods.<code>.*` de Gatineau | `schl-loyers-quartiers-gatineau` | `2026-11-26-schl-loyers-quartiers-gatineau` | par exemple `"Le Plateau 1 598 a 1 658 a 1 771 a 2 007 b"` |

Chaque citation : interprétation 1 (« Loyer moyen mensuel d'octobre 2025 lu tel quel dans le tableau de la SCHL, colonne du nombre de chambres ; la lettre est sa cote de fiabilité. »), `recordedOn` 2026-11-26, `validUntil` 2026-12-31. La comparaison des citations normalise les tabulations et les espaces insécables des tableaux (`data/README.md`) ; une ligne qui commence par le même nom qu'une autre (« Centre-ville » et « Centre-ville Ouest/Fisher Park ») se cite avec ses premiers loyers, qui la rendent unique. Si la SCHL publie l'enquête d'octobre 2026 avant 3.2, celle-ci la capture aussi, sous de nouveaux identifiants, pour `data/2027/`.

**La forme du nom d'un quartier.** Le format de `data/` refuse un texte. Proposition :

- dans `data/`, le **code** du quartier est sa clé camelCase, choisie courte et stable à partir du nom de la SCHL (`altaVista`, `coteDeSable`, `quartierChinoisHintonburg`, `orleansEst`, `lePlateau`) ;
- dans l'API et l'URL du site, le même code en kebab-case (`alta-vista`, `le-plateau`), dérivé mécaniquement, comme les autres codes de `ComparisonNames` ;
- le **nom affiché** et le **nom de la SCHL** vivent dans le contrat public de `Housing` (une classe de codes, comme `ReferenceNames` et `ComparisonNames`), et un test vérifie que chaque clé de `$.neighbourhoods` a son nom et que chaque nom a sa clé, de chaque côté, et que le nom de la SCHL se trouve dans la citation de chaque loyer du quartier (il y est, en tête de ligne).

3.2 écrit cette forme dans `data/README.md`.

**Les quartiers à écrire.** Ceux des deux tables de la section 2, avec leurs cellules publiées : 25 à Ottawa (84 loyers), 9 à Gatineau (21 loyers), plus les quatre loyers de la moyenne de chaque ville ; une cellule de moins à Ottawa et quatre de moins à Gatineau si la décision exclut les cotes « d ».

## Pour 3.4 : les cas proposés

Les huit cas validés le 2026-11-26, avec les loyers de l'option A (loyer annuel = 12 × loyer mensuel, que `household.annualRent` porte et que le CIOCEIF lit) :

| Cas | Logement | Loyer mensuel | Loyer annuel |
|---|---|---|---|
| Personne seule, 55 000 $, Ottawa, moyenne de la ville | 1 chambre, chauffage compris | 1 597 $ | 19 164 $ |
| Personne seule, 55 000 $, Ottawa, Orléans (Est) | 1 chambre, chauffage compris | 2 004 $ (a) | 24 048 $ |
| Personne seule, 55 000 $, Gatineau, moyenne de la ville | 1 chambre, chauffage compris | 1 360 $ | 16 320 $ |
| Personne seule, 55 000 $, Gatineau, Le Plateau | 1 chambre, chauffage compris | 1 658 $ (a) | 19 896 $ |
| Couple 85 000 $ et 55 000 $, deux enfants de 1 et 3 ans en garde subventionnée, Ottawa, moyenne de la ville | 3 chambres et plus, chauffage non compris | 2 078 $ | 24 936 $ |
| Le même, Ottawa, Orléans (Est) | idem | 2 766 $ (a) | 33 192 $ |
| Le même, Gatineau, moyenne de la ville | idem | 1 506 $ | 18 072 $ |
| Le même, Gatineau, Le Plateau | idem | 2 007 $ (b) | 24 084 $ |

**Pourquoi ces quartiers.** Les seuls au loyer au-dessus de la moyenne de leur ville qui publient à la fois 1 chambre et 3 chambres et plus, avec les meilleures cotes : Orléans (Es)t/Ottawa (zones rurales Est), nom écrit tel quel par la SCHL (a et a ; Côte-de-Sable, a et b, en remplacement), Le Plateau (a et b ; Centre-ville, b et d, en remplacement).

**Un quartier au loyer en dessous de la moyenne** ne fait pas changer de branche le CIOCEIF de la personne seule d'Ottawa : tous les loyers de la section 2 sont dans la même branche (section 5), et son crédit reste positif tant que le loyer annuel dépasse environ son revenu net moins 47 200 $ (environ 7 500 $ pour 55 000 $ de salaire). Aucun cas de plus n'est proposé. Le couple d'Ottawa n'a pas de CIOCEIF (sa réduction dépasse le maximum de 1 307 $), quel que soit le quartier.

## Réponse proposée à la question ouverte 1 de la spec

« Le loyer de chaque côté est le loyer moyen de l'Enquête sur les logements locatifs de la SCHL (autorité B), par quartier du portail de la SCHL et par nombre de chambres, ou celui de la ville entière ; pour l'année N, l'enquête d'octobre N−1. C'est le loyer de tous les logements loués des immeubles locatifs de 3 logements ou plus, en dessous du loyer qu'un nouvel arrivant trouve affiché : le résultat le dit, et « au-delà de l'argent » donne l'écart mesuré et les règles de hausse des deux provinces. Un quartier sans loyer publié pour le nombre de chambres demandé suit la règle décidée en 3.6. » (Proposition, sans modifier la spec : la décision du mainteneur l'y écrira.)

## Ce qui reste à confirmer

- La contre-vérification de chaque citation par le mainteneur.
- Le lien entre chaque quartier et sa zone (« ? » des tables), seulement si l'option B est retenue : sur la carte du portail.
- L'enquête d'octobre 2026 (décembre 2026), pour 2027.
- La part des logements loués chauffage compris de chaque côté (3.3).
- Les conditions de reproduction des tableaux de la SCHL et des pages de Zumper dans un dépôt public (spec, question ouverte 4).
- Les chiffres sans capture de la section 4 (classeurs de la SCHL, Statistique Canada) : ils n'entrent dans aucune donnée tant qu'ils n'en ont pas.
