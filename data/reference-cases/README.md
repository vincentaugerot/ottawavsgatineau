# Cas de référence

Les foyers types dont les valeurs attendues sont écrites à la main, ligne à ligne, avant tout code de calcul (`docs/architecture.md`, D5). Ce sont eux qui disent ce que le code doit trouver : la tâche qui écrit un calcul traduit ses cas en tests d'abord, et ne change jamais une valeur attendue. Un cas qui semble faux arrête la tâche (`sidehub-cli task blocker`).

## Arborescence

```text
data/reference-cases/
  README.md                       ce fichier
  <année>/<cas>.json              valeurs attendues d'un cas (data/reference-cases/2026/ottawa-single-30000.json)
docs/reference-cases/
  <année>/<cas>.md                sa feuille de calcul (docs/reference-cases/2026/ottawa-single-30000.md)
```

Les cas ne sont pas embarqués dans l'API (`data/README.md`) : ils servent aux tests. `<cas>` est l'identifiant du cas, `<côté>-<foyer>-<revenu>` en minuscules, chiffres et tirets : `ottawa-single-30000` pour une personne seule à Ottawa dont le revenu d'emploi brut est de 30 000 $. Il est unique dans son année.

Les foyers de 2026 :

- `single` : une personne seule dont l'employeur est du même côté qu'elle (`ottawa-single-<revenu>`, `gatineau-single-<revenu>`, tâches 1.10 et 1.11) ;
- `commuter` : une personne seule dont l'employeur est de l'autre côté de la rivière (tâche 2.3), le navetteur de Gatineau qui travaille à Ottawa (`gatineau-commuter-<revenu>`, `workplace` `ottawa`) et le cas inverse, le résident d'Ottawa qui travaille à Gatineau (`ottawa-commuter-<revenu>`, `workplace` `gatineau`). Payé en dix paies, dans la même situation depuis plusieurs années, il a en plus les retenues de l'employeur (`withholding.*`), le solde de chaque déclaration (`settlement.*`) et les acomptes provisionnels (`instalments.*`).

Chacun aux revenus 30 000, 55 000, 85 000, 125 000 et 250 000 $. Puis les couples sans enfant (tâche 2.7), deux adultes mariés ou conjoints de fait qui vivent ensemble toute l'année, dont l'identifiant porte les deux revenus, celui de l'adulte 1 puis celui de l'adulte 2, `<côté>-<foyer>-<revenu1>-<revenu2>` :

- `couple` : chaque adulte qui a un revenu d'emploi a un employeur du côté où le couple habite (`ottawa-couple-<revenu1>-<revenu2>`, `gatineau-couple-<revenu1>-<revenu2>`), aux revenus 55 000 et 55 000 $ (deux revenus égaux), 85 000 et 0 $ (un seul revenu) et 125 000 et 12 000 $ (un second revenu assez bas pour que le montant pour époux ou conjoint de fait ne se réduise qu'en partie et que des crédits non remboursables du Québec restent à transférer) ;
- `commuter-couple` : l'adulte 1 travaille à Ottawa et l'adulte 2 à Gatineau, des deux côtés (`ottawa-commuter-couple-85000-55000`, `gatineau-commuter-couple-85000-55000`). Côté Gatineau, l'adulte 1 est le navetteur (les lignes de `gatineau-commuter-85000`) ; côté Ottawa, l'adulte 2 est le cas inverse (celles de `ottawa-commuter-55000`).

Puis les familles (tâche 2.13), des deux côtés, chaque adulte qui travaille ayant un employeur du côté où la famille habite, dont l'identifiant porte le ou les revenus, `<côté>-<foyer>-<revenu1>[-<revenu2>]` :

- `single-parent` : un parent seul et son enfant de 3 ans, gardé cinq jours par semaine dans une place subventionnée, au revenu de 55 000 $ (`ottawa-single-parent-55000`, `gatineau-single-parent-55000`) ;
- `family-subsidized` : un couple et ses enfants de 1 et 3 ans, gardés cinq jours par semaine dans des places subventionnées, aux revenus 85 000 et 55 000 $ (`ottawa-family-subsidized-85000-55000`, `gatineau-family-subsidized-85000-55000`) ;
- `family-unsubsidized` : le même couple, ses enfants gardés dans des places non subventionnées (`ottawa-family-unsubsidized-85000-55000`, `gatineau-family-unsubsidized-85000-55000`) : à Gatineau, au tarif journalier d'une garderie privée non subventionnée de Gatineau (64 $ pour la pouponnière, 54 $ ensuite, `garderie-ami-calin-tarifs`) ; à Ottawa, une place en garderie agréée est au tarif plafonné de 22 $ par jour (décision du mainteneur du 2026-11-25, tâche 2.9), et le cas suit la même place que la garde subventionnée ;
- `family-school-age` : un couple à un seul revenu et ses enfants de 10 et 14 ans, sans garde, aux revenus 125 000 et 0 $ (`ottawa-family-school-age-125000-0`, `gatineau-family-school-age-125000-0`).

Les cas de Gatineau des familles n'ont pas encore de lignes de l'Allocation famille : ses montants de janvier à juin 2027 (`$.familyAllowance.periods[1]` de `data/2026/quebec/benefits.json`) ne sont pas publiés le 2026-11-25. Décision du mainteneur du 2026-11-25 (tâche 2.13) : ces cas gagneront leurs lignes quand Finances Québec publiera les paramètres de 2027, et repasseront alors à `captured`.

Puis les cas du logement (tâche 3.4), des deux côtés, chaque adulte qui travaille ayant un employeur du côté où le foyer habite, dans un logement loué de la moyenne de la ville ou d'un quartier au loyer au-dessus d'elle (Orléans (Est) à Ottawa, Le Plateau à Gatineau), dont l'identifiant porte le quartier, `<côté>-housing-<foyer>-<quartier>-<revenu1>[-<revenu2>]`, le quartier `city-average` pour la moyenne de la ville :

- `housing-single` : la personne seule de 55 000 $ de `single`, dans un logement d'une chambre, chauffage compris (`ottawa-housing-single-city-average-55000`, `ottawa-housing-single-orleans-est-55000`, `gatineau-housing-single-city-average-55000`, `gatineau-housing-single-le-plateau-55000`) ;
- `housing-family` : la famille de `family-subsidized`, ses enfants de 1 et 3 ans en garde subventionnée, dans un logement de trois chambres et plus, chauffage non compris (`ottawa-housing-family-city-average-85000-55000`, `ottawa-housing-family-orleans-est-85000-55000`, `gatineau-housing-family-city-average-85000-55000`, `gatineau-housing-family-le-plateau-85000-55000`).

Chacun reprend, ligne à ligne, les lignes d'impôt, de cotisations, de garde et de prestations du cas du même foyer (`ottawa-single-55000`, `gatineau-single-55000`, `ottawa-family-subsidized-85000-55000`, `gatineau-family-subsidized-85000-55000`), sauf celles que son loyer change : côté Ottawa, les lignes `benefits.ontario-energy-property.*` du CIOCEIF et `benefits.total` ; côté Gatineau, aucune. Il y ajoute les lignes du logement (`housing.*`, `electricity.*`, `natural-gas.*`).

Puis les cas du transport (tâches 3.13 et 4.1), des deux côtés, dans le logement d'un cas du logement à la moyenne de la ville, dont l'identifiant porte le foyer, `<côté>-transport-<foyer>-<revenu1>[-<revenu2>]` :

- `transport-commuter` : la personne seule de 55 000 $, dans le logement de `housing-single` à la moyenne de la ville, sans auto, dont l'employeur est de l'autre côté de la rivière (le cas inverse à Ottawa, `workplace` `gatineau` ; le navetteur à Gatineau, `workplace` `ottawa`) et qui va au bureau en transport en commun trois jours par semaine, télétravaillant les deux autres (`ottawa-transport-commuter-55000`, `gatineau-transport-commuter-55000`) ;
- `transport-family` : la famille de `housing-family` à la moyenne de la ville, chaque adulte ayant un employeur de son côté, avec deux autos de 15 000 km et de 8 000 km par an, sans transport en commun (`ottawa-transport-family-85000-55000`, `gatineau-transport-family-85000-55000`) ;
- `transport-couple` (tâche 4.1) : le couple de 55 000 $ et 55 000 $ de `couple`, chaque adulte ayant un employeur de son côté, dans un logement de deux chambres à la moyenne de la ville, chauffage non compris, avec une auto de 15 000 km par an, sans transport en commun (`ottawa-transport-couple-55000-55000`, `gatineau-transport-couple-55000-55000`) ;
- `transport-single` (tâche 4.1) : la personne seule de 55 000 $ de `housing-single`, dans son logement à la moyenne de la ville, sans auto, dont l'employeur est de son côté de la rivière (`workplace` `ottawa` à Ottawa, `gatineau` à Gatineau) et qui va au bureau en transport en commun trois jours par semaine, télétravaillant les deux autres (`ottawa-transport-single-55000`, `gatineau-transport-single-55000`).

Chacun reprend, ligne à ligne, les lignes d'un cas existant du même foyer et le dit dans sa feuille : `transport-commuter` celles d'impôt, de cotisations, de retenues, de solde, d'acomptes et de prestations du cas `commuter` de son côté (`ottawa-commuter-55000`, `gatineau-commuter-55000`), et celles du logement du cas `housing-single` de son côté à la moyenne de la ville, avec, côté Ottawa, le CIOCEIF au loyer du logement (celui de `ottawa-housing-single-city-average-55000`, dont le revenu net est celui du cas inverse) ; `transport-family` toutes celles du cas `housing-family` de son côté à la moyenne de la ville ; `transport-couple` celles du cas `couple` de son côté (`ottawa-couple-55000-55000`, `gatineau-couple-55000-55000`), sauf, côté Ottawa, les lignes du CIOCEIF que le loyer du logement change, et les lignes du logement du cas `housing-family` de son côté à la moyenne de la ville, la même consommation au loyer de deux chambres ; `transport-single` toutes celles du cas `housing-single` de son côté à la moyenne de la ville. Les taxes de vente sont celles de ces cas, le panier ne lisant que le revenu d'emploi et le type de ménage. Il y ajoute les lignes de l'auto (`car.*`) ou du transport en commun (`transit.*`).

Puis les propriétaires (tâche 5.19, décision du mainteneur du 2026-11-30, tâche 5.17), des deux côtés, chaque adulte qui travaille ayant un employeur du côté où le foyer habite, propriétaire d'une maison unifamiliale existante achetée dans l'année du cas, au prix que donne `household.home`, dont l'identifiant porte les revenus, `<côté>-owner-<foyer>-<revenu1>[-<revenu2>]` :

- `owner-family` : le foyer du mainteneur, un couple à un seul revenu de 120 000 $ et son enfant de 7 ans, sans garde, avec une auto de 15 000 km par an, dans une maison de 750 000 $ à Ottawa et de 475 000 $ à Gatineau, qui n'est pas son premier logement (`ottawa-owner-family-120000-0`, `gatineau-owner-family-120000-0`) ;
- `owner-single` : la personne seule de 55 000 $ de `single`, sans auto, qui achète son premier logement, une maison de 400 000 $ à Ottawa et de 500 000 $ à Gatineau, chacune à la limite d'une tranche des droits payés à l'achat (`ottawa-owner-single-55000`, `gatineau-owner-single-55000`) ;
- `owner-couple` : le couple de `transport-couple`, deux revenus de 55 000 $ et une auto de 15 000 km, dans une maison de 650 000 $ à Ottawa et de 550 000 $ à Gatineau, qui n'est pas son premier logement (`ottawa-owner-couple-55000-55000`, `gatineau-owner-couple-55000-55000`).

Chacun reprend, ligne à ligne, les lignes d'impôt, de cotisations, de prestations, de taxes de vente et de l'auto d'un cas existant du même foyer et le dit dans sa feuille : `owner-single` celles du cas `single` de son côté (`ottawa-single-55000`, `gatineau-single-55000`), `owner-couple` celles du cas `transport-couple` de son côté ; sauf, côté Ottawa, les lignes du CIOCEIF, que l'impôt foncier change. Le foyer du mainteneur n'a pas de cas existant au même revenu : ses lignes d'impôt, de cotisations, de prestations et de taxes de vente sont celles des cas `family-school-age` de son côté refaites à 120 000 $ et à un enfant, et celles de l'auto celles du cas `transport-couple`, chacune expliquée par sa feuille et relevée par ses propres oracles. Chacun y ajoute les lignes du propriétaire (`property.*`), l'électricité et le chauffage d'une maison (`electricity.*`, `natural-gas.*` à Ottawa, `housing.energy`) et ce que l'achat coûte une seule fois (`purchase.*`).

Puis les couples avec un enfant et avec trois enfants (tâche 5.28, décision du mainteneur du 2026-12-04), deux foyers types de plus autour de `famille-garderie`, le couple de 85 000 $ et 55 000 $ de `transport-family`, chaque adulte ayant un employeur de son côté, sans transport en commun, dont l'identifiant porte le foyer, `<côté>-transport-<foyer>-<revenu1>-<revenu2>` :

- `transport-family-one-child` : le couple et son enfant de 2 ans, gardé cinq jours par semaine dans une place subventionnée, dans le logement de deux chambres à la moyenne de la ville de `transport-couple`, chauffage non compris, avec une auto de 15 000 km par an (`ottawa-transport-family-one-child-85000-55000`, `gatineau-transport-family-one-child-85000-55000`) ;
- `transport-family-three-children` : le couple et ses enfants de 2, 7 et 9 ans, celui de 2 ans gardé comme ci-dessus, les deux autres à l'école sans frais de garde, dans le logement de trois chambres et plus de `transport-family`, avec ses deux autos (`ottawa-transport-family-three-children-85000-55000`, `gatineau-transport-family-three-children-85000-55000`).

Chacun reprend, ligne à ligne, les lignes du cas `transport-family` de son côté (les cotisations, l'impôt de l'adulte 1, les taxes de vente, dont le panier ne lit pas le nombre d'enfants, et, pour trois enfants, le logement et les autos) et, pour un enfant, celles du logement et de l'auto du cas `transport-couple` de son côté ; il refait, chacune avec son calcul dans sa feuille, les lignes que ses enfants changent : la déduction pour frais de garde de l'adulte 2, sur les frais du seul enfant gardé, et l'impôt qui en découle, la garde et les prestations. Ses relevés d'oracle sont pris sur ce cas.

L'adulte 1 est celui dont le revenu d'emploi est le plus élevé ; c'est lui qui demande le montant pour époux ou conjoint de fait (« Seul l'un des époux ou conjoints de fait peut demander le montant indiqué à la ligne 30300 pour l'autre », annexe 5 de la T1).

### Paires comparées

Une comparaison met en face deux cas de la même année et du même revenu, un de chaque côté, selon le lieu de travail du foyer :

| Lieu de travail | Ottawa | Gatineau |
|---|---|---|
| `ottawa` | `ottawa-single-<revenu>` | `gatineau-commuter-<revenu>` |
| `gatineau` | `ottawa-commuter-<revenu>` | `gatineau-single-<revenu>` |
| aucun | `ottawa-single-<revenu>` | `gatineau-single-<revenu>` |

Sans lieu de travail, la comparaison suppose un employeur du côté où le foyer habite, les deux cas `single`. Un couple se compare à lui-même de l'autre côté : `ottawa-couple-<revenu1>-<revenu2>` et `gatineau-couple-<revenu1>-<revenu2>` sans lieu de travail (chaque adulte a un employeur de son côté), `ottawa-commuter-couple-85000-55000` et `gatineau-commuter-couple-85000-55000` quand l'adulte 1 travaille à Ottawa et l'adulte 2 à Gatineau. Une famille se compare de même à elle-même de l'autre côté (`ottawa-family-subsidized-85000-55000` et `gatineau-family-subsidized-85000-55000`), sans lieu de travail. Un cas du logement se compare au cas du même foyer de l'autre côté, sans lieu de travail : la moyenne de la ville à la moyenne de la ville (`ottawa-housing-single-city-average-55000` et `gatineau-housing-single-city-average-55000`), le quartier au loyer au-dessus de la moyenne d'un côté à celui de l'autre (`ottawa-housing-single-orleans-est-55000` et `gatineau-housing-single-le-plateau-55000`). L'effet du lieu de travail se lit à l'intérieur d'un côté : `gatineau-commuter-<revenu>` contre `gatineau-single-<revenu>`, `ottawa-commuter-<revenu>` contre `ottawa-single-<revenu>`. Un cas `transport-family` se compare au cas du même foyer de l'autre côté, sans lieu de travail (`ottawa-transport-family-85000-55000` et `gatineau-transport-family-85000-55000`). Les deux cas `transport-commuter`, comme les cas `commuter`, n'ont pas le même lieu de travail : chacun se lit à l'intérieur de son côté, contre le cas `housing-single` du même logement, et les deux donnent le même transport en commun d'une rive à l'autre. Les cas de la tâche 4.1 complètent les foyers types de la phase 4, chacun comparé des deux côtés par une seule requête : un cas `transport-couple` au cas du même foyer de l'autre côté, sans lieu de travail (`ottawa-transport-couple-55000-55000` et `gatineau-transport-couple-55000-55000`) ; un cas `transport-single` au cas `transport-commuter` de l'autre côté, au même lieu de travail (`workplace` `ottawa` : `ottawa-transport-single-55000` et `gatineau-transport-commuter-55000` ; `workplace` `gatineau` : `ottawa-transport-commuter-55000` et `gatineau-transport-single-55000`). Un cas du propriétaire se compare au cas du même foyer de l'autre côté, sans lieu de travail, chacun au prix de sa maison de son côté (`ottawa-owner-family-120000-0` et `gatineau-owner-family-120000-0`). Les cas de la tâche 5.28 se comparent de même au cas du même foyer de l'autre côté, sans lieu de travail (`ottawa-transport-family-one-child-85000-55000` et `gatineau-transport-family-one-child-85000-55000`, `ottawa-transport-family-three-children-85000-55000` et `gatineau-transport-family-three-children-85000-55000`).

## Fichier de cas : `data/reference-cases/<année>/<cas>.json`

Un objet qui a exactement ces champs. Un champ inconnu ou absent est refusé, sauf ceux que le tableau dit facultatifs.

| Champ | Contenu |
|---|---|
| `id` | l'identifiant du cas, celui du nom du fichier |
| `year` | l'année d'imposition, celle du dossier |
| `side` | le côté calculé : `ottawa` ou `gatineau` |
| `household` | le foyer (ci-dessous) |
| `worksheet` | le chemin de la feuille de calcul dans le dépôt, `docs/reference-cases/<année>/<cas>.md` |
| `forms` | les formulaires officiels que les lignes suivent (ci-dessous) |
| `lines` | les valeurs attendues, une par ligne (ci-dessous) |
| `oracles` | les relevés des oracles (ci-dessous), un au moins |
| `verification` | la vérification du cas, sur la grille des citations (ci-dessous) |

### Foyer : `household`

| Champ | Contenu |
|---|---|
| `description` | le foyer en une phrase, celle de la feuille de calcul |
| `adults` | la liste des adultes, un ou deux, l'adulte 1 puis l'adulte 2 : `age` (`under-65` pour moins de 65 ans), `employmentIncome` (revenu d'emploi annuel brut, en dollars) et `workplace`, la ville de l'employeur où l'adulte se présente au travail : `ottawa` ou `gatineau` (sa province d'emploi, celle des retenues). Un adulte sans revenu d'emploi (`employmentIncome` à 0) n'a pas de lieu de travail : `workplace` est absent, et seulement alors. Facultatif, `transit` : le transport en commun de l'adulte (tâche 3.13, ci-dessous), présent pour un adulte qui va au travail en transport en commun, et seulement pour lui, dans un cas du transport (avec `cars`) |
| `children` | la liste des enfants, chacun avec son `age` au 31 décembre de l'année du cas (0 à 17) et, facultatif, sa garde `childcare` (ci-dessous), absente pour un enfant qui n'est pas gardé ; vide pour un foyer sans enfant |
| `livesAlone` | `true` si l'adulte vit seul (le montant pour personne vivant seule du Québec en dépend) : un parent seul qui n'habite qu'avec ses enfants mineurs y a droit (annexe B de la TP-1, ligne 20), et son cas a `true` ; toujours `false` pour un couple |
| `housing` | `tenant` (locataire) ou `owner` (propriétaire de sa maison, tâche 5.19) |
| `annualRent` | le loyer annuel du foyer, en dollars, au cent près, le même l'année de base des prestations (tâche 2.12) ; le crédit de l'Ontario pour les coûts d'énergie et les impôts fonciers le lit (`benefits.ontario-energy-property.occupancy-cost`), le côté Gatineau ne le lit pas. Sans `dwelling`, une hypothèse écrite du foyer, comme son revenu, et non un loyer du marché : 18 000,00 $ (1 500 $ par mois) dans les cas de 2026. Avec `dwelling`, le loyer de son logement : 12 fois le loyer mensuel de son quartier, ou de la moyenne de la ville, pour son nombre de chambres, dans `data/<année>/<côté>/rent.json` (tâche 3.4) ; facultatif sans `dwelling`, obligatoire avec |
| `dwelling` | facultatif : le logement loué du foyer (tâche 3.4, ci-dessous), présent dans les cas du logement et seulement dans eux ; le loyer et l'électricité et le chauffage le lisent (`housing.*`, `electricity.*`, `natural-gas.*`) |
| `home` | la maison d'un propriétaire (tâche 5.19, ci-dessous), présente si et seulement si `housing` est `owner`, jamais avec `annualRent` ni `dwelling` ; l'impôt foncier et les services municipaux (`property.*`), le CIOCEIF d'Ottawa (`benefits.ontario-energy-property.*`) et ce que l'achat coûte (`purchase.*`) la lisent |
| `cars` | facultatif : les autos du foyer (tâche 3.13, ci-dessous), une liste de 0, 1 ou 2 autos, présente dans les cas du transport et seulement dans eux, vide pour un foyer sans auto ; les lignes de l'auto la lisent (`car.*`) |

La garde d'un enfant, `childcare` (tâche 2.13), un objet qui a exactement ces champs :

| Champ | Contenu |
|---|---|
| `daysPerWeek` | les jours de garde par semaine, de 1 à 5, toute l'année : 261 jours de semaine en 2026 pour cinq jours (`spec.md`, section 3) |
| `subsidized` | `true` pour une place subventionnée : au Québec, une place à contribution réduite (CPE, garderie subventionnée ou milieu familial reconnu) ; en Ontario, une place d'un service agréé du système pancanadien, au tarif plafonné |
| `dailyRate` | le tarif journalier d'une place non subventionnée, en dollars, au cent près, positif ; présent si et seulement si `subsidized` est `false` (le tarif d'une place subventionnée est celui de son programme, une valeur citée de `data/`) |

Seul un enfant de 0 à 5 ans est gardé, l'âge d'une place en service de garde avant l'école ; un foyer dont un enfant est gardé a la ligne `childcare.total`, et un foyer dont aucun enfant ne l'est n'a aucune ligne `childcare.*`.

Le logement, `dwelling` (tâche 3.4), un objet qui a exactement ces champs :

| Champ | Contenu |
|---|---|
| `neighbourhood` | facultatif : le code du quartier du côté du cas, la clé camelCase de `$.neighbourhoods` de `data/<année>/<côté>/rent.json` écrite en kebab-case, comme l'API l'écrira (`orleans-est` pour `orleansEst`, `le-plateau` pour `lePlateau`, `data/README.md`, « Loyers et quartiers ») ; absent pour la moyenne de la ville (`$.cityAverage`), et seulement alors |
| `bedrooms` | le nombre de chambres : `studio`, `one-bedroom`, `two-bedrooms` ou `three-bedrooms-or-more` (les clés `studio`, `oneBedroom`, `twoBedrooms` et `threeBedroomsOrMore` de `rent.json`, en kebab-case) ; le quartier publie un loyer pour ce nombre de chambres |
| `heatingIncluded` | `true` si le loyer comprend le chauffage des locaux et de l'eau (la chaudière de l'immeuble) : le foyer ne paie alors que l'électricité de ses appareils, de son éclairage et de sa climatisation ; `false` s'il paie son chauffage (décisions du mainteneur du 2026-11-26, tâche 3.3) |
| `heating` | le mode de chauffage que le foyer paie, présent si et seulement si `heatingIncluded` est `false` : celui qui l'emporte de son côté, fixé en v1 (décision du mainteneur du 2026-11-26, tâche 3.3), `natural-gas` (le gaz naturel d'Enbridge Gas) à Ottawa, `electricity` (l'électricité d'Hydro-Québec) à Gatineau |

Le loyer ne change pas selon que le chauffage est compris (décision du mainteneur du 2026-11-26, tâche 3.1) : `annualRent` est le même dans les deux cas, et seul le poste « Électricité et chauffage » lit `heatingIncluded`.

La maison d'un propriétaire, `home` (tâche 5.19), un objet qui a exactement ces champs :

| Champ | Contenu |
|---|---|
| `price` | le prix de la maison du côté du cas, en dollars entiers, de 50 000 à 10 000 000 (les bornes que `GET /comparisons` accepte depuis la tâche 5.20) : une maison unifamiliale existante, achetée dans l'année du cas, sans TPS ni TVH |
| `firstHome` | `true` si le foyer achète son premier logement : le remboursement de l'Ontario, le crédit remboursable du Québec et les crédits non remboursables d'un premier achat en dépendent (`purchase.first-home-refund`, `purchase.federal-home-buyers-credit`, `purchase.quebec-home-buyers-credit`) |

La maison consomme l'énergie de la maison unifamiliale moyenne de sa province (`$.houseAverage` de `data/<année>/<côté>/energy-use.json`), chauffée au gaz naturel d'Enbridge Gas à Ottawa, à l'électricité d'Hydro-Québec à Gatineau (décision du mainteneur du 2026-11-30, tâche 5.17) : le cas n'a pas de champ de chauffage.

Une auto de `cars` (tâche 3.13), un objet qui a exactement ce champ :

| Champ | Contenu |
|---|---|
| `annualKilometres` | le kilométrage de l'auto dans l'année, un nombre entier de kilomètres, positif ; télétravail compris : les jours de télétravail ne le changent pas, et le même kilométrage vaut des deux côtés (règle proposée de la tâche 3.12) |

L'auto est une voiture à essence, la même des deux côtés (décision 2 du mainteneur du 2026-11-26, tâche 3.10) ; chaque conducteur est titulaire d'un permis sans point d'inaptitude, un permis par auto, au plus un par adulte (décision 4) : le foyer paie autant de permis que le plus petit de son nombre d'autos et de son nombre d'adultes.

Le transport en commun d'un adulte, `transit` (tâche 3.13), un objet qui a exactement ce champ :

| Champ | Contenu |
|---|---|
| `teleworkDaysPerWeek` | ses jours de télétravail par semaine, un nombre entier de 0 à 5 : il va au bureau les autres jours de la semaine de cinq jours, chacun un aller-retour en transport en commun. Les jours de télétravail ne changent ni l'impôt ni les cotisations (complément de D5), ni le kilométrage d'une auto : ils ne comptent que pour les trajets |

Seul un adulte qui a un lieu de travail (`workplace`) va au bureau : son lieu de travail dit la rive de son bureau, de son côté ou de l'autre (règle proposée de la tâche 3.12, `docs/research/transport-en-commun.md`, section 4).

Les champs du foyer s'ajoutent avec les postes qui en ont besoin, dans ce fichier d'abord.

### Formulaires : `forms`

Chaque formulaire : `id` (un nom court que les lignes reprennent, comme `t1` ou `on428`), `source` (son identifiant dans `data/sources.json`) et `capture` (son identifiant dans `data/captures/`). Tant que le formulaire de l'année n'est pas publié, le cas suit celui de l'année précédente, capturé, et sa feuille le dit.

### Lignes : `lines`

Chaque ligne :

| Champ | Contenu |
|---|---|
| `id` | son identifiant, un de ceux du tableau ci-dessous, une seule fois par cas |
| `amount` | le montant attendu, en dollars, au cent près (deux décimales au plus) |
| `form` | facultatif : l'`id` du formulaire qu'elle suit ; absent pour une somme propre au simulateur (`total.contributions`) ou un calcul qu'aucun formulaire du contribuable n'écrit, comme l'Allocation canadienne pour l'épicerie et les besoins essentiels que l'ARC calcule elle-même (`benefits.groceries.benefit`) : la feuille dit alors d'où vient le calcul |
| `formLine` | la ligne de ce formulaire, en texte (`30800`, `partie 3, ligne 11`) ; présent si et seulement si `form` l'est |
| `data` | les valeurs de `data/` que la ligne utilise, chacune `{ "file": "data/2026/federal/payroll.json", "path": "$.cpp.baseRate" }` (le fichier et le chemin JSON de la valeur citée, comme les écrit `GET /sources`) ; une liste vide pour une ligne qui ne fait que reprendre ou additionner des lignes précédentes |

Chaque cas a la ligne `total.taxes-and-contributions`, depuis la tâche 2.12 la ligne `benefits.total` et, depuis la tâche 3.8, les lignes des taxes de vente, dont `sales-tax.total`. Un cas du logement (avec `dwelling`) a en plus les lignes `housing.rent` et `housing.energy`. Un cas du transport dont le foyer a une auto a en plus la ligne `car.total`, et chaque adulte qui va au travail en transport en commun la ligne `transit.total` (tâche 3.13). Un cas du propriétaire (avec `home`) a en plus les lignes `property.total`, `housing.energy`, `purchase.transfer-tax` et `purchase.total`, jamais `housing.rent` (tâche 5.19).

#### Lignes des prestations : `benefits.*`

Les lignes `benefits.*` donnent les allocations et les crédits remboursables que le foyer reçoit pour la période de versement qui commence en juillet de l'année du cas (de juillet 2026 à juin 2027 pour 2026), calculés sur le revenu de l'année de base, pris égal à celui du cas (D6). Leur signe est l'inverse de celui des autres lignes : une prestation est un montant reçu, qui s'ajoute à ce qu'il reste, au lieu d'en être retranché. Chaque ligne `benefits.*` est positive ou nulle, une réduction comprise, que la prestation retranche dans son propre calcul, et ce qu'il reste au foyer est son revenu d'emploi moins `total.taxes-and-contributions`, plus `benefits.total`. Une prestation que le cas n'a pas n'a pas de ligne, et sa feuille dit pourquoi (l'ACT du Québec de 2026 au côté Gatineau, par exemple).

#### Lignes de la garde : `childcare.*`

Les lignes `childcare.*` (tâche 2.13) donnent ce que la garde des enfants coûte au foyer dans l'année : les frais payés (`childcare.fees`), le crédit remboursable de la province qui les réduit (`childcare.ontario-credit.*`, `childcare.quebec-credit.*`) et le coût net, `childcare.total`, les frais moins ce crédit. Elles sont du signe des autres lignes : un montant que le foyer paie, qui se retranche de ce qu'il reste (son revenu d'emploi moins `total.taxes-and-contributions` et `childcare.total`, plus `benefits.total`). Le crédit de la province est hors des impôts (`total.income-tax` ne le compte pas), comme les prestations : il réduit la garde dont il dépend. La déduction fédérale pour frais de garde (`federal.childcare-expense-deduction`, ligne 21400) est une ligne de l'adulte qui la demande, puisqu'elle réduit son revenu net.

#### Lignes du logement : `housing.*`, `electricity.*` et `natural-gas.*`

Les lignes du logement (tâche 3.4) donnent ce que le logement loué du foyer lui coûte dans l'année civile du cas, en deux postes : le loyer, `housing.rent`, 12 fois le loyer mensuel de son quartier (un prix courant de la SCHL, sans oracle : sa ligne se vérifie par sa feuille et sa citation), et l'électricité et le chauffage, `housing.energy`, la somme des factures de l'année, taxes comprises : celle d'électricité (`electricity.total`) et, à Ottawa quand le chauffage n'est pas compris, celle de gaz naturel (`natural-gas.total`). Elles sont du signe des autres lignes : un montant que le foyer paie, qui se retranche de ce qu'il reste (son revenu d'emploi moins `total.taxes-and-contributions`, `childcare.total`, `housing.rent` et `housing.energy`, plus `benefits.total`). Une remise ou un crédit de la facture (`electricity.ontario-rebate`) est positif et se retranche dans le calcul de sa facture ; un avenant de la facture de gaz qui est un crédit (`natural-gas.cost-adjustment`) est négatif, comme le tarif l'écrit. Les lignes de chaque facture suivent le tarif de son distributeur, sans formulaire : celles d'Hydro Ottawa (`electricity.energy` à `electricity.hst`) et d'Enbridge Gas (`natural-gas.*`) à Ottawa, celles du tarif D d'Hydro-Québec (`electricity.access-fee` à `electricity.qst`) à Gatineau, et `electricity.total` des deux côtés. La consommation, en kWh et en m³, n'est pas une ligne (une ligne est un montant en dollars) : la feuille l'écrit dans le calcul de chaque ligne qui la lit.

#### Lignes du propriétaire : `property.*` et `purchase.*`

Les lignes du propriétaire (tâche 5.19, décision du mainteneur du 2026-11-30, tâche 5.17) remplacent le loyer : le poste « Impôt foncier et services municipaux », `property.total`, la somme de ce que la maison paie dans l'année civile du cas à la Ville et pour l'école, eau, égouts et ordures compris des deux côtés. À Ottawa : la valeur imposable (`property.assessed-value`, le prix ramené au 1er janvier 2016, `docs/methods/valeur-imposable-ottawa.md`), l'impôt municipal (`property.municipal-tax`) et l'impôt scolaire (`property.school-tax`) sur elle, les frais des déchets solides du compte d'impôt (`property.waste`) et la facture d'eau, ses frais fixes (`property.water.fixed-charges`) et sa consommation estimée (`property.water.consumption-charges`, `docs/methods/eau-ottawa.md`). À Gatineau : la valeur au rôle (`property.assessed-value`, le prix divisé par le facteur comparatif), la taxe foncière générale au taux de base (`property.municipal-tax`), les taxes foncières spéciales du transport en commun (`property.transit-tax`) et de la dette (`property.debt-tax`), la taxe scolaire, la moitié de l'année à chaque taux de l'année scolaire (`property.school-tax`), et la compensation des matières résiduelles (`property.waste`) ; l'eau et l'égout y sont dans la taxe générale. `property.water.*` n'existe qu'à Ottawa, `property.transit-tax` et `property.debt-tax` qu'à Gatineau. L'électricité et le chauffage de la maison suivent les lignes du logement (`electricity.*`, `natural-gas.*` à Ottawa seulement, `housing.energy`), sur la consommation de la maison moyenne. `property.assessed-value` est une base et non un montant payé : `property.total` ne la compte pas.

Ce que l'achat coûte une seule fois (`purchase.*`) est une section à part, qui ne change jamais ce qu'il reste au foyer, comme la trésorerie d'un navetteur : les droits payés à l'achat (`purchase.transfer-tax`, les droits de cession immobilière de l'Ontario à Ottawa, les droits de mutation de Gatineau, sur les tranches du 25 février 2026), puis, pour un premier logement seulement (`home.firstHome`), le remboursement de l'Ontario ou le crédit remboursable du Québec pour l'accès à la propriété (`purchase.first-home-refund`), le crédit fédéral pour l'achat d'une première habitation (`purchase.federal-home-buyers-credit`, net de l'abattement du Québec qu'il réduit à Gatineau) et celui du Québec (`purchase.quebec-home-buyers-credit`, à Gatineau seulement), chacun positif ; `purchase.total` est les droits moins le remboursement et les crédits, négatif quand ils les dépassent. Les lignes du propriétaire sont celles du foyer, sans préfixe dans un couple. Aucun calculateur officiel ne les donne : chacune se vérifie par sa feuille et ses citations, et par les exemples officiels capturés que la feuille rapproche quand le prix du cas est le leur.

#### Lignes des taxes de vente : `sales-tax.*`

Les lignes `sales-tax.*` (tâche 3.8) donnent les taxes de vente que le foyer paie dans l'année civile du cas sur un panier de consommation estimé, le même des deux côtés de la rivière, selon la méthode de [`docs/methods/panier.md`](../../docs/methods/panier.md) (section 7) et les données de la tâche 3.7 (`data/<année>/federal/household-spending.json` et les trois `sales-tax.json`). Chaque cas les a, quel que soit son foyer : le revenu qui situe le foyer dans les quintiles (`sales-tax.reference-income`, le revenu d'emploi brut de ses adultes ramené en dollars de l'enquête par l'IPC), puis le panier, en dollars de l'année de l'IPC, une ligne par traitement (`sales-tax.basket.general`, `sales-tax.basket.childrens-clothing`, `sales-tax.basket.books`, `sales-tax.basket.other-paper-articles`) et leur somme (`sales-tax.basket.total`), puis les taxes de son côté : la TVH à Ottawa (`sales-tax.hst`), la TPS et la TVQ à Gatineau (`sales-tax.gst`, `sales-tax.qst`), selon la province de résidence, celle des achats (le cas inverse suit Ottawa, le navetteur Gatineau), et leur total, `sales-tax.total`. Le panier est le même des deux côtés pour le même foyer : seules les taxes changent. Elles sont du signe des autres lignes : un montant que le foyer paie, positif ou nul, et `sales-tax.total` se retranche de ce qu'il reste. Aucune ne suit un formulaire, et aucune n'a d'oracle : aucun calculateur ne calcule les taxes d'un panier, et la feuille de chaque cas le dit, avec le panier catégorie par catégorie. Chaque ligne du panier est la somme exacte des catégories de son traitement, interpolées entre les deux quintiles qui encadrent le foyer, multipliée par l'IPC et arrondie une fois au cent ; chaque taxe se calcule sur les lignes arrondies du panier et s'arrondit une fois au cent sur l'année.

#### Lignes du transport : `car.*` et `transit.*`

Les lignes du transport (tâche 3.13) donnent ce que le foyer dépense dans l'année civile du cas pour ses autos et pour le transport en commun de ses adultes, en deux postes, l'auto (`car.total`) et le transport en commun (`transit.total`), selon les données des tâches 3.11 (`data/<année>/ontario/vehicle.json`, `quebec/vehicle.json`, `gatineau/vehicle.json`, `federal/vehicle.json` et les deux `fuel.json`) et 3.12 (les deux `transit.json`). Elles sont du signe des autres lignes : un montant que le foyer paie, qui se retranche de ce qu'il reste. Aucune ne suit un formulaire, et aucune n'a d'oracle : le calculateur de permis de la SAAQ est sur un site qui refuse l'outil de capture, l'Ontario n'en a pas (ses droits sont fixes), aucun calculateur ne cote une prime ni le carburant, et ni OC Transpo ni la STO ne publient de calculateur de tarif (tâches 3.10 et 3.12). Chaque ligne se vérifie par la feuille de son cas et les citations de ses données, et la feuille le dit.

- **L'auto** (`car.*`) : les lignes du foyer, sans préfixe dans un couple, comme `housing.*`, présentes si et seulement si le foyer a au moins une auto. Chaque ligne est la somme, sur les autos du foyer, du montant d'une auto, arrondi une fois au cent, la moitié vers le haut (le permis, sur les permis du foyer). À Ottawa : la plaque (`car.registration`), le permis au cinquième de son droit de cinq ans par an (`car.drivers-licence`), la prime d'assurance estimée (`car.insurance`, la méthode de [`docs/methods/assurance-auto.md`](../../docs/methods/assurance-auto.md)) et le carburant (`car.fuel`, le kilométrage × la consommation ÷ 100 × le prix du litre). À Gatineau : l'immatriculation de la SAAQ avec sa contribution d'assurance (`car.registration`), la taxe de la Ville sur l'immatriculation (`car.registration-tax`), la réduction de l'immatriculation comptée au mois de sa période qui tombe dans l'année civile (`car.registration-reduction`, positive, retranchée du total, comme une remise de la facture d'électricité ; décision 3 du mainteneur du 2026-11-26), le permis payé chaque année (`car.drivers-licence`), la prime (`car.insurance`) et le carburant (`car.fuel`). `car.total` est leur somme, la réduction retranchée. `car.registration-tax` et `car.registration-reduction` n'existent qu'à Gatineau.
- **Le transport en commun** (`transit.*`) : les lignes d'un adulte, selon la règle de la tâche 3.12 (`docs/research/transport-en-commun.md`, section 4, validée telle qu'elle est par le mainteneur le 2026-11-27), présentes si et seulement si l'adulte a `transit`. Ses jours au bureau (5 moins `teleworkDaysPerWeek`), chacun un aller-retour, font 2 × jours × 52 passages par an ; `transit.passes`, 12 laissez-passer mensuels du réseau de sa rive, chacun au tarif de la période d'effet de son mois ; `transit.fares`, ses passages au tarif adulte, tous à son réseau quand son bureau est de son côté, la moitié à chaque réseau quand il est de l'autre ; `transit.total`, le moins cher des deux. Dans un couple, elles sont préfixées par leur adulte (`adult-1.transit.total`), et le couple a en plus `transit.total` sans préfixe, la somme de celles de ses adultes, comme `total.*`.
- **Hors des lignes** : les kilomètres, les litres et les passages ne sont pas des lignes (une ligne est un montant en dollars) : la feuille les écrit dans le calcul de chaque ligne qui les lit. Le poste ne compte ni l'achat de l'auto, ni son entretien, ni le stationnement, ni le transport en commun des enfants (tâches 3.10 et 3.12).

#### Lignes d'un couple

Un cas de deux adultes a les lignes de chaque adulte, chacune préfixée par son adulte, `adult-1.` ou `adult-2.`, devant un identifiant du tableau ci-dessous (`adult-1.federal.net-tax`, `adult-2.quebec.tax`), puis les lignes du couple, sans préfixe : `total.contributions`, `total.income-tax` et `total.taxes-and-contributions`, chacune la somme de la même ligne des deux adultes. Seules les lignes `total.*`, `benefits.*`, `childcare.*`, `housing.*`, `electricity.*`, `natural-gas.*`, `sales-tax.*`, `car.*`, `property.*`, `purchase.*` et `transit.total` (la somme des lignes `transit.total` de ses adultes) sont sans préfixe dans un cas de deux adultes, et aucune ligne n'en a dans un cas d'un adulte. Chaque adulte a ses propres totaux (`adult-1.total.taxes-and-contributions`, `adult-2.total.taxes-and-contributions`). Les prestations sont celles du foyer, calculées sur le revenu des deux conjoints et versées à l'un d'eux : leurs lignes `benefits.*` sont sans préfixe, une seule fois par cas, sans ligne d'adulte (jamais `adult-1.benefits.total`). La garde aussi est celle du foyer : ses lignes `childcare.*` sont sans préfixe, une seule fois par cas, comme le logement (`housing.*`, `electricity.*`, `natural-gas.*`). Les taxes de vente aussi : le panier est celui du foyer, situé par le revenu des deux adultes, et ses lignes `sales-tax.*` sont sans préfixe, une seule fois par cas.

Chaque adulte suit les lignes du cas d'une personne seule de son côté et de son lieu de travail (`single` ou `commuter`), un adulte sans revenu d'emploi celles d'un salarié de son côté, toutes nulles jusqu'aux crédits, sauf ce que le couple change :

- au fédéral, des deux côtés, `federal.spouse-amount` (ligne 30300, annexe 5) après le montant personnel de base et `federal.spouse-transfer` (ligne 32600, annexe 2) après le montant canadien pour emploi, chez les deux adultes ; l'adulte 2 a un montant pour conjoint nul, puisque l'adulte 1 le demande ;
- en Ontario, `ontario.spouse-amount` (ligne 58120) après le montant personnel de base de l'Ontario et `ontario.spouse-transfer` (ligne 58640, annexe ON(S2)) après les cotisations à l'assurance-emploi ; le CIPFR suit la partie B de l'ON428-A : `ontario.lift.family-adjusted-net-income` (ligne 35) après le revenu net rajusté, et `ontario.lift.reduction` et `ontario.lift.credit` suivent les lignes 40 et 41 de la partie B au lieu des lignes 19 et 20 de la partie A ;
- au Québec, le couple ne vit pas seul : `quebec.living-alone-amount` est nulle (annexe B, ligne 20) et `quebec.living-alone-reduction` absente ; `quebec.tax-before-transfer` (ligne 430, négative quand les crédits non remboursables dépassent l'impôt) et `quebec.spouse-transfer` (ligne 431) précèdent `quebec.tax-after-credits`, qui suit alors la ligne 432 (la ligne 430 moins la ligne 431, jamais négative). L'adulte qui transfère la partie inutilisée de ses crédits inscrit à la ligne 431 le négatif de sa ligne 430 ; l'adulte qui la reçoit l'inscrit en positif, pour la retrancher de son impôt.

### Relevés d'oracle : `oracles`

Un relevé au moins par cas (tâche 1.11). Un relevé est pris par un parcours scripté de `tools/capture/flows/` (`tools/capture/README.md`) : il remplit le calculateur avec le foyer du cas, capture ses pages de résultat dans `data/captures/<id>/` et y écrit les montants lus, dans `amounts.json`. Chaque relevé :

| Champ | Contenu |
|---|---|
| `source` | le calculateur, dans `data/sources.json` |
| `capture` | la capture que le parcours a prise sur ce cas : son `meta.json` nomme le parcours et le fichier du cas |
| `flow` | le nom du parcours, celui de son fichier dans `tools/capture/flows/` |
| `adult` | facultatif : pour un calculateur qui calcule un seul adulte (le CDRP), le numéro de l'adulte du cas dont le relevé saisit le revenu, 1 ou 2, celui que le parcours a reçu (`--adult`) et qu'écrit le `meta.json` de sa capture ; absent pour un relevé d'un cas d'un adulte ou d'un calculateur qui saisit tout le foyer |
| `lines` | les comparaisons, une par montant comparé (ci-dessous) |
| `counterCheck` | facultatif : le relevé refait par la seconde lecture, le mainteneur ou un agent autre que celui qui a écrit le cas, pour contre-vérifier le cas (ci-dessous) ; jamais écrit par la tâche qui a écrit le cas |

Chaque comparaison :

| Champ | Contenu |
|---|---|
| `label` | le libellé du montant sur la page de résultat, celui de `amounts.json` |
| `amount` | le montant de l'oracle, sans signe : la somme des montants de `from`, chacun sans son signe (le calculateur du Québec affiche les impôts en négatif), un montant absent (un tiret) valant zéro |
| `from` | les clés de `amounts.json` dont il est la somme |
| `add` et `subtract` | les lignes du cas auxquelles il se compare : la somme de `add`, moins celle de `subtract`, facultatif (l'impôt fédéral net de l'abattement du Québec) |
| `expected` | cette somme |
| `gap` | `amount` moins `expected` |
| `explanation` | obligatoire pour un écart de plus d'un dollar, facultatif sinon : la raison de l'écart, un arrondi de l'oracle, une hypothèse différente ou une erreur de la feuille (corrigée avant tout code, la feuille disant pourquoi) |

Un écart d'au plus un dollar est l'arrondi d'un oracle qui arrondit au dollar ou des paies d'un calcul de retenues ; un écart de plus d'un dollar sans explication fait échouer le test des cas. La feuille de calcul reprend chaque relevé dans un tableau d'écarts.

#### Relevé refait : `counterCheck`

La seconde lecture (le mainteneur, ou un agent autre que celui qui a écrit le cas, D3, complément du 2026-12-09) refait chaque relevé sans partir de la capture de l'agent, puis compare ses montants à ceux du cas ([`docs/sources/contre-verification.md`](../../docs/sources/contre-verification.md), « Contre-vérifier un cas de référence »). Elle écrit ce relevé dans le relevé de l'agent qu'il refait, à côté de `flow` :

| Champ | Contenu |
|---|---|
| `on` | la date du relevé refait, `aaaa-mm-jj` |
| `capture` | facultatif : la capture du relevé refait, prise par le même parcours sur le même cas, sous un identifiant du jour qui n'est jamais celle de l'agent (`capture` du relevé) ; son `amounts.json` a chaque clé des `from` du relevé |
| `note` | facultative avec `capture`, obligatoire sans : pour un calculateur que le parcours ne rejoue plus, rempli à la main dans un navigateur, ce qui a été saisi et lu |

```json
"counterCheck": { "on": "2026-11-25", "capture": "2026-11-25-cra-cdrp-ottawa-single-85000" }
```

```json
"counterCheck": { "on": "2026-11-25", "note": "Le parcours échoue (page changée). Rempli à la main le 2026-11-25 : Ontario, 2026, 85 000 $ ; lu : impôt fédéral 10 227 $, impôt de l'Ontario 5 324 $, total 21 321 $." }
```

Ses montants ne s'écrivent pas dans le cas : `amount`, `expected` et `gap` restent ceux du relevé de l'agent, et la capture du relevé refait garde les siens. Un cas `counter-checked` ou `reviewed` a un `counterCheck` à chacun de ses relevés. Un cas qui gagne des lignes repasse à `captured` et garde les `counterCheck` de ses anciens relevés ; ses nouveaux relevés n'en ont pas jusqu'à la contre-vérification suivante.

### Vérification : `verification`

La même grille que les citations (`data/README.md`, `docs/architecture.md`, D3) : `status` (`captured`, `counter-checked`, `reviewed`, `disputed`), `by` (`agent` ou `maintainer`), `on` (la date, `aaaa-mm-jj`) et `note` (facultative, obligatoire pour `disputed`). La tâche qui écrit un cas n'écrit que `captured` par `agent`, ni aucun `counterCheck` ; une seconde lecture, le mainteneur ou un autre agent qui se nomme dans la `note`, contre-vérifie les cas avec leurs relevés d'oracle, selon la procédure de [`docs/sources/contre-verification.md`](../../docs/sources/contre-verification.md), et un cas `counter-checked` ou `reviewed` a refait chacun de ses relevés (`counterCheck`). Un cas qui gagne des lignes, comme les lignes `benefits.*` de la tâche 2.12 ou `sales-tax.*` de la tâche 3.8, repasse à `captured` par `agent`, à la date de l'ajout, avec une `note` qui nomme les lignes ajoutées ; ses lignes précédentes et leurs relevés ne changent pas, et ses anciens relevés gardent leur `counterCheck` (« Relevé refait »). Un cas `disputed` arrête toute tâche qui le lit (`sidehub-cli task blocker`) jusqu'à ce qu'une tâche le corrige, en le disant dans sa feuille, et le remette à `captured`.

## Feuille de calcul : `docs/reference-cases/<année>/<cas>.md`

En français. Elle donne le foyer, les formulaires et leurs captures, la règle d'arrondi de chaque autorité, les hypothèses et les points d'interprétation (une donnée qui manque, une règle d'un formulaire qui ne se lit pas sans interprétation), puis un tableau par partie du calcul, une rangée par ligne du cas :

```text
| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
| `cpp.base` | Cotisation de base au RPC | Annexe 8, partie 3, ligne 11 | 26 500,00 $ × 0,0495 = 1 311,75 $ | `payroll $.cpp.baseRate` | 1 311,75 $ |
```

La rangée commence par l'identifiant de la ligne entre accents graves et finit par son montant au format canadien (`1 311,75 $`), le même que dans le fichier de cas. Chaque ligne du fichier a sa rangée, et chaque rangée sa ligne dans le fichier. La feuille donne le total « impôts et cotisations » et les relevés d'oracle, puis la partie « Allocations et crédits remboursables » : ses formulaires, ses hypothèses (le loyer de `household.annualRent`, la période de versement), le tableau des lignes `benefits.*` et leurs relevés d'oracle, chaque montant d'un oracle qu'aucune ligne ne reprend nommé avec sa raison.

## Règles d'arrondi

Chaque feuille écrit la règle de chaque autorité qu'elle suit. Pour les cas de 2026 :

- **Agence du revenu du Canada** (impôt fédéral, impôt de l'Ontario de l'ON428, RPC, AE) : des montants en dollars et en cents, jamais arrondis au dollar ; un produit ou un quotient de plus de deux décimales s'arrondit au cent, la moitié vers le haut (règle du T4127, page 9, et constantes des formulaires de 2025), sans arrondir la division qui précède ; l'impôt sur le revenu imposable se calcule par colonne, comme la partie A de la T1 et de l'ON428.
- **Revenu Québec** (impôt du Québec de la TP-1, cotisations au RRQ et au RQAP du relevé 1) : des montants en dollars et en cents, jamais arrondis au dollar (la TP-1, ses annexes et ses grilles ont une colonne des cents, et l'annexe U écrit ses maximums au cent) ; le guide de la TP-1 de 2025 n'écrit aucune règle d'arrondi, et les cas appliquent celle de l'ARC : un produit de plus de deux décimales s'arrondit au cent, la moitié vers le haut (une lecture, notée dans chaque feuille) ; l'impôt sur le revenu imposable se calcule par colonne, comme la grille de calcul 401 (constante de la ligne 7, l'impôt exact des tranches inférieures, plus l'excédent multiplié par le taux, arrondi au cent).
- Les pourcentages qu'un formulaire de 2025 dérive des taux de l'année (84,375 % de l'annexe 8 du Québec, 0,156250 de l'annexe U) se dérivent des taux de 2026 de la même façon, et chaque feuille le dit.

D5 demande la précision au cent sur les feuilles, au dollar face à un oracle qui arrondit.

## Identifiants de ligne

Les identifiants sont stables : le code les reprend dans sa trace (`docs/architecture.md`, D5), les tests comparent ligne par ligne. Un identifiant nouveau s'ajoute à ce tableau avant d'entrer dans un cas ; on ne renomme jamais un identifiant qu'un cas utilise. Les colonnes « Formulaire (Ottawa) » et « Formulaire (Gatineau) » donnent la ligne suivie par les cas `single` de 2026 de chaque côté (T1 5006-R et ON428 pour Ottawa, T1 5005-R et TP-1 pour Gatineau), les deux suivantes celle des cas `commuter`, « sans objet » pour une ligne que le cas n'a pas.

Les colonnes « Formulaire » donnent la ligne que suit chaque cas : d'Ottawa et de Gatineau (`single`), du navetteur de Gatineau (`gatineau-commuter`) et du cas inverse (`ottawa-commuter`). Les cas `commuter` suivent le RC381 au lieu de l'annexe 8, l'annexe 10 (navetteur) ou le T2204 (cas inverse) pour l'AE et le RQAP, et la TP-1 avec son annexe R et le LE-35 (navetteur) : `docs/research/navetteur.md`. Les identifiants marqués « (couples) » n'entrent que dans un cas de deux adultes, préfixés par leur adulte (voir « Lignes d'un couple ») : chaque colonne y donne la ligne que suit un adulte d'un couple de ce côté (`couple`), ou l'adulte navetteur et l'adulte du cas inverse d'un `commuter-couple`. Dans un couple, `ontario.lift.reduction` et `ontario.lift.credit` suivent les lignes 40 et 41 de la partie B de l'ON428-A, `quebec.tax-after-credits` la ligne 432 de la TP-1, et `quebec.living-alone-amount` la ligne 20 de l'annexe B, nulle. Les lignes `benefits.*` suivent le côté de résidence, quel que soit le lieu de travail : celles d'Ottawa (l'annexe 6 hors du Québec, 5000-S6, et la feuille du CIOCEIF des personnes seules sans enfants) pour les cas d'Ottawa et le cas inverse, celles de Gatineau (les annexes D et P de la TP-1) pour les cas de Gatineau et le navetteur ; un couple les a une fois, sans préfixe, avec la colonne 2 et la ligne 14 de l'annexe 6, la feuille du CIOCEIF des couples, la ligne 40 de l'annexe D et les lignes 29 et 49 de l'annexe P. Leurs totaux : `total.contributions` y est la somme des cotisations de l'année, une fois réglés les paiements en trop d'AE ; `total.income-tax`, l'impôt fédéral net (moins l'abattement du Québec pour le navetteur) plus l'impôt de la province de résidence, le RQAP de la ligne 439 de la TP-1 compté dans les cotisations.

| Identifiant | Libellé | Formulaire (Ottawa) | Formulaire (Gatineau) | Formulaire (navetteur de Gatineau) | Formulaire (cas inverse, résident d'Ottawa) |
|---|---|---|---|---|---|
| `cpp.contributory-earnings` | Gains soumis aux cotisations de base et aux premières cotisations supplémentaires au RPC | annexe 8, partie 3, ligne 7 | sans objet | RC381, partie 3, ligne 18 | sans objet |
| `cpp.second-contributory-earnings` | Gains soumis aux deuxièmes cotisations supplémentaires au RPC | annexe 8, partie 3, ligne 4 | sans objet | RC381, partie 3, ligne 15 | sans objet |
| `cpp.base` | Cotisation de base au RPC | annexe 8, partie 3, ligne 11 | sans objet | RC381, partie 3, ligne 22 | sans objet |
| `cpp.first-enhancement` | Première cotisation supplémentaire au RPC | annexe 8, partie 3, ligne 12 | sans objet | RC381, partie 3, ligne 23 | sans objet |
| `cpp.second-enhancement` | Deuxième cotisation supplémentaire au RPC | annexe 8, partie 3, ligne 22 | sans objet | RC381, partie 3, ligne 26 | sans objet |
| `qpp.contributory-earnings` | Gains soumis aux cotisations de base et aux premières cotisations supplémentaires au RRQ | sans objet | annexe 8 du Québec, partie 2, ligne 7 | sans objet | RC381, partie 3, ligne 38 |
| `qpp.second-contributory-earnings` | Gains soumis aux deuxièmes cotisations supplémentaires au RRQ | sans objet | annexe 8 du Québec, partie 2, ligne 4 | sans objet | RC381, partie 3, ligne 35 |
| `qpp.base` | Cotisation de base au RRQ | sans objet | annexe 8 du Québec, partie 2, ligne 11 | sans objet | RC381, partie 3, ligne 42 |
| `qpp.first-enhancement` | Première cotisation supplémentaire au RRQ | sans objet | annexe 8 du Québec, partie 2, ligne 12 | sans objet | RC381, partie 3, ligne 43 |
| `qpp.second-enhancement` | Deuxième cotisation supplémentaire au RRQ | sans objet | annexe 8 du Québec, partie 2, ligne 22 | sans objet | RC381, partie 3, ligne 46 |
| `ei.insurable-earnings` | Rémunération assurable | T1, ligne 31200 (case 24 du T4) | T1, ligne 31200 (case 24 du T4) | Annexe 10, partie C, ligne 18 (case 24 du T4) | T2204, ligne 1 (case 24 du T4) |
| `ei.premium` | Cotisation de l'employé à l'assurance-emploi | T1, ligne 31200 (case 18 du T4) | T1, ligne 31200 (case 18 du T4), au taux du Québec | Annexe 10, partie C, ligne 21 (case 18 du T4) | T2204, ligne 4 (case 18 du T4) |
| `qpip.insurable-earnings` | Gains assurables du RQAP | sans objet | T1, ligne 31205 (case 56 du T4) | sans objet | T2204, ligne 4 (case 56 du T4) |
| `qpip.premium` | Cotisation de l'employé au RQAP | sans objet | T1, ligne 31205 (case 55 du T4 ; TP-1, ligne 97) | sans objet | T2204, ligne 4 (case 55 du T4) |
| `ei.overpayment` | Paiement en trop d'assurance-emploi | sans objet | sans objet | Annexe 10, partie C, ligne 23 (puis T1, 45000) | T2204, ligne 15 (puis T1, 45000) |
| `ei.net-overpayment` | Paiement net en trop d'assurance-emploi | sans objet | sans objet | T1, ligne 45100 (lignes 157 à 159) | sans objet |
| `federal.employment-income` | Revenus d'emploi | T1, ligne 10100 | T1, ligne 10100 | T1, ligne 10100 | T1, ligne 10100 |
| `federal.cpp-enhanced-deduction` | Déduction pour les cotisations bonifiées au RPC | T1, ligne 22215 | sans objet | RC381, partie 3b, ligne 93 (puis T1, 22215) | sans objet |
| `federal.childcare-expense-deduction` | Déduction pour frais de garde d'enfants (familles), demandée par l'adulte au revenu net le plus bas | T778, partie B, lignes 4 à 9 (puis T1, ligne 21400) | T778, partie B, lignes 4 à 9 (puis T1, ligne 21400) | sans objet | sans objet |
| `federal.qpp-enhanced-deduction` | Déduction pour les cotisations bonifiées au RRQ | sans objet | annexe 8 du Québec, partie 2b, ligne 47 (puis T1, ligne 22215) | sans objet | RC381, partie 3b, ligne 93 (puis T1, 22215) |
| `federal.net-income` | Revenu net | T1, ligne 23600 | T1, ligne 23600 | T1, ligne 23600 | T1, ligne 23600 |
| `federal.taxable-income` | Revenu imposable | T1, ligne 26000 | T1, ligne 26000 | T1, ligne 26000 | T1, ligne 26000 |
| `federal.tax-on-taxable-income` | Impôt fédéral sur le revenu imposable | T1, étape 5, partie A, ligne 76 (puis 40400) | T1, étape 5, partie A, ligne 77 (puis 40400) | T1, étape 5, partie A, ligne 77 (puis 40400) | T1, étape 5, partie A, ligne 76 (puis 40400) |
| `federal.basic-personal-amount` | Montant personnel de base | T1, ligne 30000 (feuille de travail fédérale quand il se réduit) | T1, ligne 30000 (feuille de travail fédérale quand il se réduit) | T1, ligne 30000 | T1, ligne 30000 |
| `federal.spouse-amount` | Montant pour époux ou conjoint de fait (couples) | Annexe 5, lignes 1 à 5 (puis T1, ligne 30300) | Annexe 5, lignes 1 à 5 (puis T1, ligne 30300) | Annexe 5, lignes 1 à 5 (puis T1, ligne 30300) | Annexe 5, lignes 1 à 5 (puis T1, ligne 30300) |
| `federal.eligible-dependant-amount` | Montant pour une personne à charge admissible (familles : le parent seul, pour son premier enfant) | Annexe 5, ligne 30400, lignes 1 à 5 (puis T1, ligne 30400) | Annexe 5, ligne 30400, lignes 1 à 5 (puis T1, ligne 30400) | sans objet | sans objet |
| `federal.cpp-base-amount` | Cotisations de base au RPC pour les revenus d'emploi | T1, ligne 30800 | sans objet | RC381, partie 3b, ligne 81 (puis T1, 30800) | sans objet |
| `federal.qpp-base-amount` | Cotisations de base au RRQ pour les revenus d'emploi | sans objet | annexe 8 du Québec, partie 2b, ligne 35 (puis T1, ligne 30800) | sans objet | RC381, partie 3b, ligne 81 (puis T1, 30800) |
| `federal.ei-premium-amount` | Cotisations à l'assurance-emploi | T1, ligne 31200 | T1, ligne 31200 | Annexe 10, partie C, ligne 24 (puis T1, 31200) | T2204, ligne 16 (puis T1, 31200) |
| `federal.qpip-premium-amount` | Cotisations au régime provincial d'assurance parentale (RPAP) | sans objet | T1, ligne 31205 | sans objet | sans objet |
| `federal.qpip-outside-quebec-amount` | Cotisations au RPAP à payer sur le revenu d'emploi | sans objet | sans objet | Annexe 10, partie B, ligne 17 (puis T1, 31210) | sans objet |
| `federal.canada-employment-amount` | Montant canadien pour emploi | T1, ligne 31260 | T1, ligne 31260 | T1, ligne 31260 | T1, ligne 31260 |
| `federal.spouse-transfer` | Montants transférés de l'époux ou conjoint de fait (couples) | Annexe 2, lignes 1 à 13 (puis T1, ligne 32600) | Annexe 2, lignes 1 à 13 (puis T1, ligne 32600) | Annexe 2, lignes 1 à 13 (puis T1, ligne 32600) | Annexe 2, lignes 1 à 13 (puis T1, ligne 32600) |
| `federal.credit-amounts` | Total des montants des crédits non remboursables | T1, ligne 33500 | T1, ligne 33500 | T1, ligne 33500 | T1, ligne 33500 |
| `federal.non-refundable-credits` | Crédits d'impôt non remboursables fédéraux | T1, ligne 33800 (puis 35000) | T1, ligne 33800 (puis 35000) | T1, ligne 33800 (puis 35000) | T1, ligne 33800 (puis 35000) |
| `federal.basic-tax` | Impôt fédéral de base | T1, ligne 42900 | T1, ligne 42900 | T1, ligne 42900 | T1, ligne 42900 |
| `federal.net-tax` | Impôt fédéral net | T1, ligne 42000 | T1, ligne 42000 | T1, ligne 42000 | T1, ligne 42000 |
| `federal.quebec-abatement` | Abattement du Québec remboursable | sans objet | T1, ligne 44000 | T1, ligne 44000 | sans objet |
| `ontario.tax-on-taxable-income` | Impôt de l'Ontario sur le revenu imposable | ON428, partie A, ligne 8 | sans objet | sans objet | ON428, partie A, ligne 8 (puis 51) |
| `ontario.basic-personal-amount` | Montant personnel de base de l'Ontario | ON428, ligne 58040 | sans objet | sans objet | ON428, ligne 58040 (ligne 9) |
| `ontario.spouse-amount` | Montant pour époux ou conjoint de fait de l'Ontario (couples) | ON428, ligne 58120 (lignes 11 à 13) | sans objet | sans objet | ON428, ligne 58120 (lignes 11 à 13) |
| `ontario.eligible-dependant-amount` | Montant pour personne à charge admissible de l'Ontario (familles : le parent seul) | ON428, ligne 58160 (lignes 14 à 16) | sans objet | sans objet | sans objet |
| `ontario.cpp-base-amount` | Cotisations de base au RPC | ON428, ligne 58240 | sans objet | sans objet | sans objet |
| `ontario.qpp-base-amount` | Cotisations de base au RRQ | sans objet | sans objet | sans objet | ON428, ligne 58240 (ligne 19) |
| `ontario.ei-premium-amount` | Cotisations à l'assurance-emploi | ON428, ligne 58300 | sans objet | sans objet | ON428, ligne 58300 (ligne 21) |
| `ontario.spouse-transfer` | Montants transférés de l'époux ou conjoint de fait de l'Ontario (couples) | Annexe ON(S2), lignes 1 à 11 (puis ON428, ligne 58640, ligne 34) | sans objet | sans objet | Annexe ON(S2), lignes 1 à 11 (puis ON428, ligne 58640, ligne 34) |
| `ontario.credit-amounts` | Total des montants des crédits non remboursables de l'Ontario | ON428, ligne 58800 | sans objet | sans objet | ON428, ligne 58800 (ligne 44) |
| `ontario.non-refundable-credits` | Crédits d'impôt non remboursables de l'Ontario | ON428, ligne 58840 (puis 61500) | sans objet | sans objet | ON428, ligne 58840 (ligne 46), puis 61500 (ligne 50) |
| `ontario.basic-tax` | Impôt de l'Ontario après les crédits non remboursables | ON428, partie C, ligne 53 | sans objet | sans objet | ON428, partie C, ligne 53 (puis 61, 62 et 65) |
| `ontario.surtax` | Surtaxe de l'Ontario | ON428, partie C, lignes 66 à 68 | sans objet | sans objet | ON428, partie C, lignes 66 à 68 |
| `ontario.tax-before-reduction` | Impôt de l'Ontario avant la réduction | ON428, partie C, ligne 73 | sans objet | sans objet | ON428, partie C, ligne 69 (puis 71 et 73) |
| `ontario.tax-reduction` | Réduction de l'impôt de l'Ontario | ON428, partie C, ligne 80 | sans objet | sans objet | ON428, partie C, lignes 74 à 80 |
| `ontario.tax-after-reduction` | Impôt de l'Ontario après la réduction | ON428, partie C, ligne 84 | sans objet | sans objet | ON428, partie C, ligne 81 (puis 83 et 84) |
| `ontario.lift.maximum` | Crédit maximal admissible du CIPFR | ON428-A, ligne 5 | sans objet | sans objet | ON428-A, ligne 5 (puis 14) |
| `ontario.lift.adjusted-net-income` | Revenu net rajusté du CIPFR | ON428-A, ligne 13 | sans objet | sans objet | ON428-A, ligne 13 (puis 15) |
| `ontario.lift.family-adjusted-net-income` | Revenu net familial rajusté du CIPFR (couples) | ON428-A, partie B, ligne 35 | sans objet | sans objet | ON428-A, partie B, ligne 35 |
| `ontario.lift.reduction` | Réduction du CIPFR selon le revenu | ON428-A, partie A, ligne 19 | sans objet | sans objet | ON428-A, partie A, ligne 19 |
| `ontario.lift.credit` | Crédit d'impôt pour les personnes et les familles à faible revenu (CIPFR) | ON428-A, partie A, ligne 20 (puis ON428, ligne 62140) | sans objet | sans objet | ON428-A, partie A, ligne 20 (puis ON428, 62140, ligne 85) |
| `ontario.tax-after-lift` | Impôt de l'Ontario après le CIPFR | ON428, partie C, ligne 88 | sans objet | sans objet | ON428, partie C, ligne 86 (puis 88) |
| `ontario.health-premium` | Contribution-santé de l'Ontario | ON428, partie C, ligne 89 | sans objet | sans objet | ON428, partie C, ligne 89 et sa grille |
| `ontario.tax` | Impôt de l'Ontario | ON428, partie C, ligne 90 (puis T1, ligne 42800) | sans objet | sans objet | ON428, partie C, ligne 90 (puis T1, 42800) |
| `quebec.employment-income` | Revenus d'emploi du Québec | sans objet | TP-1, ligne 101 (case A du relevé 1) | TP-1, ligne 101 | sans objet |
| `quebec.worker-deduction` | Déduction pour travailleur | sans objet | grille de calcul 201, ligne 9 (puis TP-1, ligne 201) | Grilles, grille 201, lignes 1 à 9 (puis TP-1, 201) | sans objet |
| `quebec.qpp-deduction` | Déduction pour cotisation au RRQ | sans objet | annexe U, partie B, ligne 23 (puis TP-1, ligne 248) | sans objet | sans objet |
| `quebec.cpp-deduction` | Déduction pour les cotisations supplémentaires au RPC | sans objet | sans objet | LE-35, partie 1.4, ligne 79 (puis TP-1, 248) | sans objet |
| `quebec.net-income` | Revenu net du Québec | sans objet | TP-1, ligne 275 | TP-1, ligne 275 | sans objet |
| `quebec.taxable-income` | Revenu imposable du Québec | sans objet | TP-1, ligne 299 | TP-1, ligne 299 | sans objet |
| `quebec.tax-on-taxable-income` | Impôt du Québec sur le revenu imposable | sans objet | grille de calcul 401, ligne 8 (puis TP-1, ligne 401) | Grilles, grille 401, ligne 8 (puis TP-1, 401) | sans objet |
| `quebec.basic-personal-amount` | Montant personnel de base du Québec | sans objet | TP-1, ligne 350 | TP-1, ligne 350 | sans objet |
| `quebec.living-alone-reduction` | Réduction du montant pour personne vivant seule selon le revenu familial | sans objet | annexe B, partie B, ligne 31 | Annexe B, partie B, ligne 31 | sans objet |
| `quebec.living-alone-amount` | Montant pour personne vivant seule | sans objet | annexe B, partie B, ligne 32 (puis TP-1, ligne 361) | Annexe B, partie B, ligne 32 (puis 34 et TP-1, 361) | sans objet |
| `quebec.credit-amounts` | Total des montants des crédits non remboursables du Québec | sans objet | TP-1, ligne 377 | TP-1, ligne 377 | sans objet |
| `quebec.non-refundable-credits` | Crédits d'impôt non remboursables du Québec | sans objet | TP-1, ligne 377.1 (puis 399) | TP-1, ligne 377.1 (puis 399) | sans objet |
| `quebec.tax-before-transfer` | Impôt du Québec avant le transfert entre conjoints, négatif quand les crédits non remboursables le dépassent (couples) | sans objet | TP-1, ligne 430 (lignes 413 et 425) | TP-1, ligne 430 (lignes 413 et 425) | sans objet |
| `quebec.spouse-transfer` | Crédits transférés d'un conjoint à l'autre : le négatif de la ligne 430 chez l'adulte qui transfère, le montant reçu chez l'autre (couples) | sans objet | TP-1, ligne 431 | TP-1, ligne 431 | sans objet |
| `quebec.tax-after-credits` | Impôt du Québec après les crédits non remboursables | sans objet | TP-1, ligne 413 (puis 430 et 432) | TP-1, ligne 413 (puis 430 et 432) | sans objet |
| `qpip.outside-quebec-premium` | Cotisation au RQAP pour un emploi hors du Québec | sans objet | sans objet | Annexe R, partie B, ligne 44 (puis TP-1, 439) | sans objet |
| `quebec.health-services-fund` | Cotisation au Fonds des services de santé | sans objet | TP-1, ligne 446 | TP-1, ligne 446 | sans objet |
| `quebec.drug-insurance-premium` | Cotisation au régime d'assurance médicaments du Québec | sans objet | TP-1, ligne 447 | TP-1, ligne 447 | sans objet |
| `quebec.tax` | Impôt et cotisations du Québec | sans objet | TP-1, ligne 450 | TP-1, ligne 450 | sans objet |
| `total.contributions` | Cotisations retenues sur le salaire | aucun : somme propre au simulateur | aucun : somme propre au simulateur (RRQ, AE et RQAP) | aucun : somme propre au simulateur (RPC, AE retenue moins la ligne 45100, RQAP de la ligne 439 de la TP-1) | aucun : somme propre au simulateur (RRQ, AE et RQAP retenus, moins la ligne 45000) |
| `total.income-tax` | Impôts sur le revenu | T1, ligne 43500 | aucun : T1, ligne 43500 moins ligne 44000, plus TP-1, ligne 450 | aucun : T1, ligne 42000 moins ligne 44000, plus TP-1, ligne 450 moins ligne 439 | T1, ligne 43500 |
| `total.taxes-and-contributions` | Impôts et cotisations | aucun : somme propre au simulateur | aucun : somme propre au simulateur | aucun : somme propre au simulateur | aucun : somme propre au simulateur |
| `childcare.fees` | Frais de garde d'enfants payés dans l'année (familles) | T778, partie A, ligne 67950 (puis partie B, ligne 5) | T778, partie A, ligne 67950 (puis partie B, ligne 5) | sans objet | sans objet |
| `childcare.ontario-credit.family-income` | Revenu familial rajusté du crédit de l'Ontario pour l'accès aux services de garde d'enfants (CARE) | ON479-A, lignes 1 à 5 | sans objet | sans objet | sans objet |
| `childcare.ontario-credit.credit` | Crédit d'impôt de l'Ontario pour l'accès aux services de garde d'enfants et l'allègement des dépenses (CARE) | ON479-A, lignes 6 à 8 (puis ON479, ligne 63050) | sans objet | sans objet | sans objet |
| `childcare.quebec-credit.eligible-expenses` | Frais de garde admissibles au crédit d'impôt du Québec | sans objet | Annexe C, ligne 85 (lignes 39 à 50) | sans objet | sans objet |
| `childcare.quebec-credit.family-income` | Revenu familial du crédit d'impôt pour frais de garde d'enfants du Québec | sans objet | Annexe C, ligne 80 (lignes 76 et 78) | sans objet | sans objet |
| `childcare.quebec-credit.credit` | Crédit d'impôt remboursable pour frais de garde d'enfants du Québec | sans objet | Annexe C, lignes 92 à 98 (puis TP-1, ligne 455) | sans objet | sans objet |
| `childcare.total` | Coût net de la garde : les frais moins le crédit remboursable de la province | aucun : somme propre au simulateur | aucun : somme propre au simulateur | sans objet | sans objet |
| `benefits.adjusted-family-net-income` | Revenu familial net rajusté des prestations de l'ARC | aucun : T1, ligne 23600 | aucun : T1, ligne 23600 | aucun : T1, ligne 23600 | aucun : T1, ligne 23600 |
| `benefits.canada-child.base-amount` | Montant maximal de l'Allocation canadienne pour enfants (ACE), selon l'âge des enfants (familles) | aucun : calcul de l'ARC | aucun : calcul de l'ARC | sans objet | sans objet |
| `benefits.canada-child.reduction` | Réduction de l'ACE selon le revenu familial net rajusté et le nombre d'enfants | aucun : calcul de l'ARC | aucun : calcul de l'ARC | sans objet | sans objet |
| `benefits.canada-child.benefit` | Allocation canadienne pour enfants | aucun : calcul de l'ARC | aucun : calcul de l'ARC | sans objet | sans objet |
| `benefits.groceries.base-amount` | Montants de base de l'Allocation canadienne pour l'épicerie et les besoins essentiels (ACEBE) | aucun : calcul de l'ARC | aucun : calcul de l'ARC | aucun : calcul de l'ARC | aucun : calcul de l'ARC |
| `benefits.groceries.child-amount` | Montants pour enfants de l'ACEBE (familles ; le premier enfant d'un parent seul au montant d'un conjoint) | aucun : calcul de l'ARC | aucun : calcul de l'ARC | sans objet | sans objet |
| `benefits.groceries.single-supplement` | Supplément pour personne seule de l'ACEBE | aucun : calcul de l'ARC | aucun : calcul de l'ARC | aucun : calcul de l'ARC | aucun : calcul de l'ARC |
| `benefits.groceries.reduction` | Réduction de l'ACEBE selon le revenu familial net rajusté | aucun : calcul de l'ARC | aucun : calcul de l'ARC | aucun : calcul de l'ARC | aucun : calcul de l'ARC |
| `benefits.groceries.benefit` | Allocation canadienne pour l'épicerie et les besoins essentiels | aucun : calcul de l'ARC | aucun : calcul de l'ARC | aucun : calcul de l'ARC | aucun : calcul de l'ARC |
| `benefits.workers.working-income` | Revenu de travail familial de l'ACT | Annexe 6, étape 1, partie A, ligne 6 | sans objet | sans objet | Annexe 6, étape 1, partie A, ligne 6 |
| `benefits.workers.adjusted-net-income` | Revenu familial net rajusté de l'ACT | Annexe 6, étape 1, partie B, ligne 15 | sans objet | sans objet | Annexe 6, étape 1, partie B, ligne 15 |
| `benefits.workers.phase-in` | ACT de base avant la réduction | Annexe 6, étape 2, ligne 22 | sans objet | sans objet | Annexe 6, étape 2, ligne 22 |
| `benefits.workers.reduction` | Réduction de l'ACT selon le revenu familial net rajusté | Annexe 6, étape 2, ligne 27 | sans objet | sans objet | Annexe 6, étape 2, ligne 27 |
| `benefits.workers.benefit` | Allocation canadienne pour les travailleurs de base | Annexe 6, étape 2, ligne 28 (puis T1, ligne 45300) | sans objet | sans objet | Annexe 6, étape 2, ligne 28 (puis T1, ligne 45300) |
| `benefits.ontario-child.base-amount` | Montant maximal de la Prestation ontarienne pour enfants (POE) (familles) | aucun : calcul de l'ARC pour l'Ontario | sans objet | sans objet | sans objet |
| `benefits.ontario-child.reduction` | Réduction de la POE selon le revenu familial net rajusté | aucun : calcul de l'ARC pour l'Ontario | sans objet | sans objet | sans objet |
| `benefits.ontario-child.benefit` | Prestation ontarienne pour enfants | aucun : calcul de l'ARC pour l'Ontario | sans objet | sans objet | sans objet |
| `benefits.ontario-sales-tax.base-amount` | Crédit de taxe de vente de l'Ontario avant la réduction | aucun : calcul de l'ARC pour l'Ontario | sans objet | sans objet | aucun : calcul de l'ARC pour l'Ontario |
| `benefits.ontario-sales-tax.reduction` | Réduction du crédit de taxe de vente de l'Ontario | aucun : calcul de l'ARC pour l'Ontario | sans objet | sans objet | aucun : calcul de l'ARC pour l'Ontario |
| `benefits.ontario-sales-tax.credit` | Crédit de taxe de vente de l'Ontario | aucun : calcul de l'ARC pour l'Ontario | sans objet | sans objet | aucun : calcul de l'ARC pour l'Ontario |
| `benefits.ontario-energy-property.occupancy-cost` | Coût d'habitation du crédit de l'Ontario pour les coûts d'énergie et les impôts fonciers (CIOCEIF) | Feuille du CIOCEIF, étape 1 | sans objet | sans objet | Feuille du CIOCEIF, étape 1 |
| `benefits.ontario-energy-property.energy-component` | Composante coûts d'énergie du CIOCEIF | Feuille du CIOCEIF, étape 2 | sans objet | sans objet | Feuille du CIOCEIF, étape 2 |
| `benefits.ontario-energy-property.property-tax-component` | Composante impôts fonciers du CIOCEIF | Feuille du CIOCEIF, étape 3 | sans objet | sans objet | Feuille du CIOCEIF, étape 3 |
| `benefits.ontario-energy-property.reduction` | Réduction du CIOCEIF selon le revenu | Feuille du CIOCEIF, étape 4, lignes B et C | sans objet | sans objet | Feuille du CIOCEIF, étape 4, lignes B et C |
| `benefits.ontario-energy-property.credit` | Crédit d'impôt de l'Ontario pour les coûts d'énergie et les impôts fonciers | Feuille du CIOCEIF, étape 4, ligne D | sans objet | sans objet | Feuille du CIOCEIF, étape 4, ligne D |
| `benefits.quebec-family-income` | Revenu familial du Québec | sans objet | Annexe P, partie C, ligne 54 | Annexe P, partie C, ligne 54 | sans objet |
| `benefits.solidarity.qst-component` | Composante relative à la TVQ du crédit d'impôt pour solidarité | sans objet | Annexe D, partie A, ligne 12 | Annexe D, partie A, ligne 12 | sans objet |
| `benefits.solidarity.housing-component` | Composante relative au logement du crédit d'impôt pour solidarité | sans objet | Annexe D, partie A, lignes 32 et 33 | Annexe D, partie A, lignes 32 et 33 | sans objet |
| `benefits.solidarity.reduction` | Réduction du crédit d'impôt pour solidarité selon le revenu familial | sans objet | aucun : calcul de Revenu Québec | aucun : calcul de Revenu Québec | sans objet |
| `benefits.solidarity.credit` | Crédit d'impôt pour solidarité | sans objet | aucun : calcul de Revenu Québec | aucun : calcul de Revenu Québec | sans objet |
| `benefits.work-premium.work-income` | Revenu de travail de la prime au travail | sans objet | Annexe P, partie A, ligne 29 (puis partie E, ligne 64) | Annexe P, partie A, ligne 29 (puis partie E, ligne 64) | sans objet |
| `benefits.work-premium.before-reduction` | Prime au travail avant la réduction | sans objet | Annexe P, partie E, ligne 76 | Annexe P, partie E, ligne 76 | sans objet |
| `benefits.work-premium.reduction` | Réduction de la prime au travail selon le revenu familial | sans objet | Annexe P, partie E, ligne 83 | Annexe P, partie E, ligne 83 | sans objet |
| `benefits.work-premium.credit` | Crédit d'impôt relatif à la prime au travail | sans objet | Annexe P, partie E, ligne 84 (puis TP-1, ligne 456) | Annexe P, partie E, ligne 84 (puis TP-1, ligne 456) | sans objet |
| `benefits.school-supplies` | Supplément pour l'achat de fournitures scolaires (familles, enfants de 4 à 16 ans) | sans objet | aucun : calcul de Retraite Québec | sans objet | sans objet |
| `benefits.total` | Allocations et crédits remboursables reçus | aucun : somme propre au simulateur | aucun : somme propre au simulateur | aucun : somme propre au simulateur | aucun : somme propre au simulateur |
| `housing.rent` | Loyer annuel du logement : 12 fois le loyer mensuel moyen de son quartier, ou de la ville, pour son nombre de chambres (logement) | aucun : Enquête sur les logements locatifs de la SCHL | aucun : Enquête sur les logements locatifs de la SCHL | aucun : Enquête sur les logements locatifs de la SCHL | aucun : Enquête sur les logements locatifs de la SCHL |
| `electricity.energy` | Frais d'électricité de la grille tarifaire réglementée, plan par paliers (logement) | aucun : prix de la CEO, facture d'Hydro Ottawa | sans objet | sans objet | aucun : prix de la CEO, facture d'Hydro Ottawa |
| `electricity.delivery` | Frais de livraison d'Hydro Ottawa : frais de service, avenants, transport et pertes en ligne (logement) | aucun : barème de la CEO pour Hydro Ottawa | sans objet | sans objet | aucun : barème de la CEO pour Hydro Ottawa |
| `electricity.regulatory` | Frais réglementaires de la facture d'Hydro Ottawa (logement) | aucun : barème de la CEO pour Hydro Ottawa | sans objet | sans objet | aucun : barème de la CEO pour Hydro Ottawa |
| `electricity.ontario-rebate` | Remise de l'Ontario pour l'électricité, retranchée avant la TVH (logement) | aucun : Règlement de l'Ontario 363/16 | sans objet | sans objet | aucun : Règlement de l'Ontario 363/16 |
| `electricity.hst` | TVH sur la facture d'électricité (logement) | aucun : taux de l'ARC | sans objet | sans objet | aucun : taux de l'ARC |
| `electricity.access-fee` | Frais d'accès au réseau du tarif D d'Hydro-Québec (logement) | sans objet | aucun : tarif D d'Hydro-Québec | aucun : tarif D d'Hydro-Québec | sans objet |
| `electricity.first-block` | Énergie du tarif D jusqu'à 40 kWh par jour (logement) | sans objet | aucun : tarif D d'Hydro-Québec | aucun : tarif D d'Hydro-Québec | sans objet |
| `electricity.remaining-energy` | Reste de l'énergie du tarif D (logement) | sans objet | aucun : tarif D d'Hydro-Québec | aucun : tarif D d'Hydro-Québec | sans objet |
| `electricity.gst` | TPS sur la facture d'électricité (logement) | sans objet | aucun : taux de l'ARC | aucun : taux de l'ARC | sans objet |
| `electricity.qst` | TVQ sur la facture d'électricité (logement) | sans objet | aucun : taux cité par l'ARC | aucun : taux cité par l'ARC | sans objet |
| `electricity.total` | Facture d'électricité de l'année, taxes comprises (logement) | aucun : somme propre au simulateur | aucun : somme propre au simulateur | aucun : somme propre au simulateur | aucun : somme propre au simulateur |
| `natural-gas.customer-charge` | Frais mensuels du client du tarif 1 d'Enbridge Gas (logement chauffé au gaz) | aucun : tarif 1 d'Enbridge Gas approuvé par la CEO | sans objet | sans objet | aucun : tarif 1 d'Enbridge Gas approuvé par la CEO |
| `natural-gas.delivery` | Livraison du gaz naturel, par tranches mensuelles (logement chauffé au gaz) | aucun : tarif 1 d'Enbridge Gas approuvé par la CEO | sans objet | sans objet | aucun : tarif 1 d'Enbridge Gas approuvé par la CEO |
| `natural-gas.transportation` | Transport du gaz naturel vers Enbridge (logement chauffé au gaz) | aucun : tarif 1 d'Enbridge Gas approuvé par la CEO | sans objet | sans objet | aucun : tarif 1 d'Enbridge Gas approuvé par la CEO |
| `natural-gas.commodity` | Approvisionnement en gaz naturel (logement chauffé au gaz) | aucun : tarif 1 d'Enbridge Gas approuvé par la CEO | sans objet | sans objet | aucun : tarif 1 d'Enbridge Gas approuvé par la CEO |
| `natural-gas.cost-adjustment` | Ajustement des coûts du gaz naturel, négatif quand c'est un crédit (logement chauffé au gaz) | aucun : tarif 1 d'Enbridge Gas approuvé par la CEO | sans objet | sans objet | aucun : tarif 1 d'Enbridge Gas approuvé par la CEO |
| `natural-gas.hst` | TVH sur la facture de gaz naturel (logement chauffé au gaz) | aucun : taux de l'ARC | sans objet | sans objet | aucun : taux de l'ARC |
| `natural-gas.total` | Facture de gaz naturel de l'année, taxes comprises (logement chauffé au gaz) | aucun : somme propre au simulateur | sans objet | sans objet | aucun : somme propre au simulateur |
| `housing.energy` | Électricité et chauffage : les factures d'électricité et de gaz naturel de l'année, taxes comprises (logement) | aucun : somme propre au simulateur | aucun : somme propre au simulateur | aucun : somme propre au simulateur | aucun : somme propre au simulateur |
| `property.assessed-value` | Valeur imposable de la maison : à Ottawa, le prix ramené au 1er janvier 2016 par l'indice des prix des logements neufs ; à Gatineau, la valeur au rôle, le prix divisé par le facteur comparatif (propriétaire) | aucun : estimation de la valeur imposable (`docs/methods/valeur-imposable-ottawa.md`) | aucun : facteur comparatif du rôle de Gatineau publié par le MAMH | sans objet | sans objet |
| `property.municipal-tax` | Impôt foncier municipal : le taux municipal urbain implicite à Ottawa, le taux de base de la taxe foncière générale à Gatineau (propriétaire) | aucun : budget provisoire de 2026 de la Ville d'Ottawa | aucun : règlement 994-2025 de la Ville de Gatineau | sans objet | sans objet |
| `property.transit-tax` | Taxe foncière spéciale du transport en commun de Gatineau (propriétaire) | sans objet | aucun : règlement 994-2025 de la Ville de Gatineau | sans objet | sans objet |
| `property.debt-tax` | Taxe foncière spéciale du service de la dette de Gatineau (propriétaire) | sans objet | aucun : règlement 994-2025 de la Ville de Gatineau | sans objet | sans objet |
| `property.school-tax` | Impôt scolaire : le taux scolaire résidentiel de l'Ontario à Ottawa, la taxe scolaire du Québec à Gatineau (propriétaire) | aucun : Règlement de l'Ontario 400/98 | aucun : Loi sur l'instruction publique et taux fixé par le gouvernement du Québec | sans objet | sans objet |
| `property.waste` | Ordures : les frais des déchets solides du compte d'impôt d'Ottawa, la compensation des matières résiduelles de Gatineau (propriétaire) | aucun : compte d'impôt foncier de la Ville d'Ottawa | aucun : règlement 994-2025 de la Ville de Gatineau | sans objet | sans objet |
| `property.water.fixed-charges` | Frais fixes de la facture d'eau d'Ottawa : l'eau et les eaux usées au jour, les incendies et les eaux pluviales au prorata des jours (propriétaire) | aucun : budget adopté de 2026 de la Ville d'Ottawa | sans objet | sans objet | sans objet |
| `property.water.consumption-charges` | Eau et eaux usées consommées à Ottawa, par tranches mensuelles, sur la consommation estimée (propriétaire) | aucun : budget adopté de 2026 de la Ville d'Ottawa et méthode de l'eau (`docs/methods/eau-ottawa.md`) | sans objet | sans objet | sans objet |
| `property.total` | Impôt foncier et services municipaux de l'année (propriétaire) | aucun : somme propre au simulateur | aucun : somme propre au simulateur | sans objet | sans objet |
| `purchase.transfer-tax` | Droits payés à l'achat de la maison : les droits de cession immobilière de l'Ontario, les droits de mutation de Gatineau (achat) | aucun : droits de cession immobilière du ministère des Finances de l'Ontario | aucun : droits de mutation de la Ville de Gatineau | sans objet | sans objet |
| `purchase.first-home-refund` | Remboursement des droits de cession de l'Ontario, ou crédit d'impôt remboursable du Québec pour l'accès à la propriété, d'un premier logement (achat) | aucun : remboursement aux acheteurs d'un premier logement du ministère des Finances de l'Ontario | aucun : bulletin d'information 2026-2 du ministère des Finances du Québec | sans objet | sans objet |
| `purchase.federal-home-buyers-credit` | Crédit d'impôt fédéral pour l'achat d'une première habitation, net de l'abattement du Québec à Gatineau (achat) | aucun : Loi de l'impôt sur le revenu, article 118.05 (T1, ligne 31270) | aucun : Loi de l'impôt sur le revenu, article 118.05 (T1, ligne 31270) | sans objet | sans objet |
| `purchase.quebec-home-buyers-credit` | Crédit d'impôt du Québec pour l'achat d'une première habitation (achat) | sans objet | aucun : dépenses fiscales du ministère des Finances du Québec | sans objet | sans objet |
| `purchase.total` | Ce que l'achat coûte une seule fois : les droits, moins le remboursement et les crédits d'un premier logement (achat) | aucun : somme propre au simulateur | aucun : somme propre au simulateur | sans objet | sans objet |
| `sales-tax.reference-income` | Revenu du foyer qui situe son panier, en dollars de 2023 : le revenu d'emploi brut de ses adultes ramené par l'IPC (taxes de vente) | aucun : méthode du panier (`docs/methods/panier.md`) | aucun : méthode du panier (`docs/methods/panier.md`) | aucun : méthode du panier (`docs/methods/panier.md`) | aucun : méthode du panier (`docs/methods/panier.md`) |
| `sales-tax.basket.general` | Panier au taux général des deux côtés, en dollars de 2025 : les catégories taxables de l'EDM sans règle propre, dont la part taxable des aliments achetés au magasin (taxes de vente) | aucun : méthode du panier (`docs/methods/panier.md`) | aucun : méthode du panier (`docs/methods/panier.md`) | aucun : méthode du panier (`docs/methods/panier.md`) | aucun : méthode du panier (`docs/methods/panier.md`) |
| `sales-tax.basket.childrens-clothing` | Vêtements pour enfants du panier, en dollars de 2025 : remise de l'Ontario au point de vente (taxes de vente) | aucun : méthode du panier (`docs/methods/panier.md`) | aucun : méthode du panier (`docs/methods/panier.md`) | aucun : méthode du panier (`docs/methods/panier.md`) | aucun : méthode du panier (`docs/methods/panier.md`) |
| `sales-tax.basket.books` | Livres du panier, en dollars de 2025 : remise de l'Ontario au point de vente, sans TVQ (taxes de vente) | aucun : méthode du panier (`docs/methods/panier.md`) | aucun : méthode du panier (`docs/methods/panier.md`) | aucun : méthode du panier (`docs/methods/panier.md`) | aucun : méthode du panier (`docs/methods/panier.md`) |
| `sales-tax.basket.other-paper-articles` | Autres articles en papier du panier, en dollars de 2025 : sans TVQ à partir du 15 juillet 2026 (taxes de vente) | aucun : méthode du panier (`docs/methods/panier.md`) | aucun : méthode du panier (`docs/methods/panier.md`) | aucun : méthode du panier (`docs/methods/panier.md`) | aucun : méthode du panier (`docs/methods/panier.md`) |
| `sales-tax.basket.total` | Panier taxable d'au moins un côté, en dollars de 2025 (taxes de vente) | aucun : somme propre au simulateur | aucun : somme propre au simulateur | aucun : somme propre au simulateur | aucun : somme propre au simulateur |
| `sales-tax.hst` | TVH sur le panier, remises de l'Ontario au point de vente déduites (taxes de vente) | aucun : taux de l'ARC et remises au point de vente de l'Ontario | sans objet | sans objet | aucun : taux de l'ARC et remises au point de vente de l'Ontario |
| `sales-tax.gst` | TPS sur le panier (taxes de vente) | sans objet | aucun : taux de l'ARC | aucun : taux de l'ARC | sans objet |
| `sales-tax.qst` | TVQ sur le panier (taxes de vente) | sans objet | aucun : taux cité par l'ARC, règles du ministère des Finances du Québec | aucun : taux cité par l'ARC, règles du ministère des Finances du Québec | sans objet |
| `sales-tax.total` | Taxes de vente de l'année : la TVH à Ottawa, la TPS et la TVQ à Gatineau (taxes de vente) | aucun : somme propre au simulateur | aucun : somme propre au simulateur | aucun : somme propre au simulateur | aucun : somme propre au simulateur |
| `car.registration` | Immatriculation des autos du foyer : à Ottawa, le renouvellement de la plaque de l'Ontario ; à Gatineau, l'immatriculation de la SAAQ avec sa contribution d'assurance (auto) | aucun : droits de ServiceOntario | aucun : contributions d'assurance de la SAAQ | aucun : contributions d'assurance de la SAAQ | aucun : droits de ServiceOntario |
| `car.registration-tax` | Taxe de la Ville de Gatineau sur l'immatriculation des autos (auto) | sans objet | aucun : budget de la Ville de Gatineau | aucun : budget de la Ville de Gatineau | sans objet |
| `car.registration-reduction` | Réduction de l'immatriculation du Québec, comptée au mois de sa période qui tombe dans l'année, retranchée du total (auto) | sans objet | aucun : bulletin d'information du ministère des Finances du Québec | aucun : bulletin d'information du ministère des Finances du Québec | sans objet |
| `car.drivers-licence` | Permis de conduire, un par auto, au plus un par adulte (auto) | aucun : droits de ServiceOntario | aucun : contributions d'assurance de la SAAQ | aucun : contributions d'assurance de la SAAQ | aucun : droits de ServiceOntario |
| `car.insurance` | Assurance automobile estimée, la prime moyenne de la province par auto (auto) | aucun : méthode de l'assurance auto (`docs/methods/assurance-auto.md`) | aucun : méthode de l'assurance auto (`docs/methods/assurance-auto.md`) | aucun : méthode de l'assurance auto (`docs/methods/assurance-auto.md`) | aucun : méthode de l'assurance auto (`docs/methods/assurance-auto.md`) |
| `car.fuel` | Carburant des autos : le kilométrage de chacune, la consommation d'une voiture à essence et le prix du litre (auto) | aucun : prix de Statistique Canada, consommation de RNCan | aucun : prix de la Régie de l'énergie, consommation de RNCan | aucun : prix de la Régie de l'énergie, consommation de RNCan | aucun : prix de Statistique Canada, consommation de RNCan |
| `car.total` | Auto : ce que les autos du foyer coûtent dans l'année (auto) | aucun : somme propre au simulateur | aucun : somme propre au simulateur | aucun : somme propre au simulateur | aucun : somme propre au simulateur |
| `transit.passes` | Douze laissez-passer mensuels du réseau de la rive de l'adulte (transport en commun) | aucun : tarifs d'OC Transpo du budget de la Ville d'Ottawa | aucun : grille tarifaire de la STO | aucun : grille tarifaire de la STO | aucun : tarifs d'OC Transpo du budget de la Ville d'Ottawa |
| `transit.fares` | Passages de l'année au tarif adulte, un aller-retour par jour au bureau (transport en commun) | aucun : tarifs d'OC Transpo du budget de la Ville d'Ottawa | aucun : grille tarifaire de la STO | aucun : grille tarifaire de la STO et tarifs d'OC Transpo | aucun : tarifs d'OC Transpo et grille tarifaire de la STO |
| `transit.total` | Transport en commun : le moins cher des laissez-passer et des passages (transport en commun) | aucun : somme propre au simulateur | aucun : somme propre au simulateur | aucun : somme propre au simulateur | aucun : somme propre au simulateur |
| `withholding.federal-tax` | Impôt fédéral retenu sur la paie | sans objet | sans objet | T4127, étape 6, T = [(T1 + T2) / P] + L, formule générale de T1, 10 paies | T4127, étape 6, T = (T1 / P) + L des employés du Québec, 10 paies |
| `withholding.ontario-tax` | Impôt de l'Ontario retenu sur la paie | sans objet | sans objet | T4127, étape 6, T = [(T1 + T2) / P] + L, facteur T2 de l'Ontario, 10 paies | sans objet |
| `withholding.quebec-tax` | Impôt du Québec retenu sur la paie | sans objet | sans objet | sans objet | TP-1015.F, partie 2.1.1, étapes 1 à 3, A = (Y ÷ P) + L, 10 paies |
| `settlement.federal.tax-withheld` | Impôt total retenu | sans objet | sans objet | T1, ligne 43700 (case 22 du T4) | T1, ligne 43700 (case 22 du T4 et case E du relevé 1) |
| `settlement.federal.quebec-transfer` | Transfert d'impôt pour les résidents du Québec | sans objet | sans objet | T1, ligne 43800 | sans objet |
| `instalments.federal.quarterly` | Acompte provisionnel fédéral de chaque trimestre | sans objet | sans objet | Page de l'ARC sur les acomptes, « Impôt net à payer en 2026 » | Page de l'ARC sur les acomptes, « Impôt net à payer en 2026 » |
| `settlement.federal.balance` | Solde dû (positif) ou remboursement (négatif) de la déclaration fédérale | sans objet | sans objet | T1, ligne 172 (puis 48400 ou 48500) | T1, ligne 167 (puis 48400 ou 48500) |
| `settlement.quebec.transfer` | Partie transférable de l'impôt retenu pour une autre province | sans objet | sans objet | TP-1, ligne 454 | sans objet |
| `instalments.quebec.quarterly` | Acompte provisionnel du Québec de chaque trimestre | sans objet | sans objet | TP-1026, partie 3.1, ligne 52 | sans objet |
| `settlement.quebec.balance` | Solde à payer (positif) ou remboursement (négatif) de la déclaration du Québec | sans objet | sans objet | TP-1, ligne 470 (puis 474 ou 475) | sans objet |

## Vérification par les tests

`ReferenceCasesTests` (`tests/OttawaVsGatineau.Tests/Features/Sources/`) vérifie la forme de chaque cas, sans aucun calcul : le chemin du fichier, l'identifiant et l'année, les champs et leurs valeurs permises, le logement (son quartier, qui existe de son côté et publie un loyer pour son nombre de chambres, `annualRent` égal à 12 fois ce loyer, le mode de chauffage de son côté, donné si et seulement si le chauffage n'est pas compris, les lignes du logement présentes avec lui et seulement avec lui, celles du gaz naturel seulement pour un logement chauffé au gaz), les lignes des taxes de vente de chaque cas (`sales-tax.total`, la TVH à Ottawa, la TPS et la TVQ à Gatineau, jamais celles de l'autre côté, sans préfixe dans un couple), le propriétaire (sa maison, `home`, avec `housing` `owner` et seulement avec lui, jamais avec un loyer ni un logement loué, son prix en dollars entiers de 50 000 à 10 000 000 ; ses lignes `property.*` et `purchase.*` présentes avec lui et seulement avec lui, sans préfixe dans un couple, `property.total`, `housing.energy`, `purchase.transfer-tax` et `purchase.total` toujours, jamais `housing.rent`, l'eau d'Ottawa et les taxes spéciales de Gatineau de leur côté seulement, le gaz naturel à Ottawa seulement, les lignes d'un premier logement si et seulement si `home.firstHome`, celle du Québec à Gatineau seulement), le transport (au plus deux autos, chacune à un kilométrage entier et positif, seulement dans un cas du transport, et le transport en commun d'un adulte qui a un lieu de travail, de 0 à 5 jours de télétravail ; les lignes `car.*` présentes si et seulement si le foyer a une auto, sans préfixe dans un couple, celles de Gatineau jamais à Ottawa ; les lignes `transit.*` d'un adulte si et seulement s'il a son transport en commun, préfixées dans un couple, dont le `transit.total` sans préfixe est la somme de celles de ses adultes), les identifiants de ligne de ce tableau, des montants au cent, la feuille de calcul présente et ses rangées qui reprennent chaque ligne et son montant, chaque formulaire dont la source est au registre et la capture dans `data/captures/`, chaque valeur de `data/` qui existe, la vérification sur la grille des citations, et chaque relevé refait (`counterCheck`) : sa capture, prise par le même parcours sur le même cas et autre que celle de l'agent, ou sa note, et un relevé refait à chaque relevé d'un cas contre-vérifié. Il rassemble tous les écarts, chacun avec son fichier et son champ, et le check échoue tant qu'il en reste un.

Les tests du calcul (`tests/OttawaVsGatineau.Tests/Features/Taxation/`) lisent les lignes des cas et les comparent au cent, jamais aux oracles. `OttawaOntarioIncomeTaxCasesTests` compare en plus chaque relevé d'oracle des cas d'Ottawa au calcul, à un dollar près ; un écart expliqué (`explanation`) s'y compare au montant que l'oracle calcule selon son explication (sans le CIPFR pour le CDRP, le CIPFR utilisé pour TaxTips.ca), et un écart de plus d'un dollar qu'il ne sait pas expliquer le fait échouer.
