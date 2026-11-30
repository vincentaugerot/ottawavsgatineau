# Méthode : l'eau d'une maison à Ottawa

Écrit le 30 novembre 2026 par la tâche 5.18 de [`../product/roadmap.md`](../product/roadmap.md), selon la décision du mainteneur du 2026-11-30 sur la recommandation de [`../research/proprietaires.md`](../research/proprietaires.md) (section 3). À Gatineau, l'eau et l'égout d'une maison sont payés par la taxe foncière générale ; à Ottawa, par une facture à part, selon le compteur. Pour que le poste « Impôt foncier et services municipaux » compare des choses comparables, il compte la facture d'eau d'Ottawa, et ce document dit comment la comparaison estime la consommation qu'elle facture (D3 : une estimation, autorité D, a sa méthode écrite ici).

## 1. Ce qui est estimé

La **consommation d'eau** d'une maison d'Ottawa, en mètres cubes par mois, que la Ville ne publie pour aucune maison. Les tarifs, eux, sont cités tels quels du budget adopté de 2026 (`ottawa-budget-adopte-2026`, pages 175, 181 et 187), dans `data/<année>/ottawa/water.json` : les frais fixes au jour d'un compteur de 15 mm (eau, eaux usées), les redevances annuelles des incendies et des eaux pluviales d'une maison raccordée, et les prix du mètre cube par tranche de l'eau et des eaux usées, chacun par période d'effet (les tarifs changent le 1er avril).

## 2. La règle

**Consommation d'un mois = 184 litres × personnes du foyer × jours du mois / 1 000**, en mètres cubes :

| Valeur | 2026 | Source de la valeur retenue |
|---|---|---|
| Utilisation résidentielle quotidienne moyenne par personne de l'Ontario, 2024, la dernière publiée | 184 litres | `statcan-utilisation-eau-potable`, capture `2026-11-30-statcan-utilisation-eau-potable-2024`, tableau 38-10-0271-01 |

- Les personnes du foyer sont ses adultes et ses enfants, chacun compté entier.
- Chaque mois compte sa consommation à ses tranches (6, 25 et 180 m³), aux prix de la période d'effet du mois ; l'eau et les eaux usées ont chacune leurs prix, sur la même consommation.
- Les frais fixes comptent les jours de l'année à leur tarif du jour ; les redevances annuelles, au prorata des jours de chaque période, comme la facture (« Elles seront calculées au prorata sur votre facture des services d’eau en fonction du nombre de jours facturés », `ottawa-redevances-eau-2026`).
- Pour trois personnes, 16,8 m³ par mois : environ 1 190 $ par an, frais fixes compris ([`../research/proprietaires.md`](../research/proprietaires.md), section 3).

**La période des tranches**, le mois, est une interprétation : le budget ne la dit pas, et la page de la Ville qui la dit (`ottawa.ca/facturedeau`) refuse l'outil. Les seuils des tranches ont donc l'interprétation 3 dans les données, jusqu'à ce que le mainteneur télécharge cette page ([`../research/proprietaires.md`](../research/proprietaires.md), section 11).

## 3. La forme dans les données

- `data/<année>/ottawa/water.json` `$.residentialDailyUsePerPerson`, en litres par personne et par jour, une valeur citée (`data/README.md`, « Estimations ») ;
- sa source est la source D du registre `estimation-eau-ottawa`, « notre estimation », dont l'adresse est ce document ; sa citation nomme la capture du tableau de Statistique Canada et copie sa ligne du CSV, telle quelle ;
- son interprétation est de niveau 3 (une moyenne provinciale par personne appliquée à un foyer est une règle interprétée), avec sa justification ;
- pas de `validUntil` : l'enquête paraît aux deux ans, et la mesure ne vieillit pas dans l'année.

Niveau affiché : « Estimation » (autorité D) une fois la citation contre-vérifiée et son interprétation revue par le mainteneur ; « À confirmer » d'ici là.

## 4. Pourquoi cette règle

- **Une moyenne par personne, plutôt que par ménage** : la Ville ne publie pas la consommation d'une maison, et Statistique Canada ne mesure que l'utilisation par personne de la population desservie ; multipliée par les personnes du foyer, elle suit sa taille.
- **L'Ontario, plutôt qu'Ottawa** : le tableau ne descend pas sous la province.
- **Le contrôle** : l'Enquête sur les dépenses des ménages de 2023 donne 697 $ de services d'aqueduc et d'égouts par ménage en Ontario, tous ménages compris, locataires inclus (`statcan-edm-provinces-2023`) ; l'estimation d'une maison de trois personnes est plus haute, ce qu'une maison raccordée, avec ses eaux pluviales, explique.

## 5. Ce que la réponse doit dire

Une hypothèse du poste, que la tâche du calcul (5.20) écrit (`home.ottawa-water`) : la facture d'eau d'Ottawa est estimée sur la consommation moyenne d'une personne en Ontario ; à Gatineau, l'eau d'une maison raccordée et sans compteur est comprise dans la taxe foncière générale.

## 6. Une année de plus

Relever, pour l'année N, les tarifs du budget adopté de N de la Ville d'Ottawa (eau potable, eaux usées, eaux pluviales, en vigueur le 1er avril de N) et ceux de N−1 pour janvier à mars, et la dernière utilisation résidentielle quotidienne par personne de l'Ontario du tableau 38-10-0271-01 (une enquête aux deux ans), sous des captures du jour.

## Ce qui reste à confirmer

- La citation, capturée par un agent, jusqu'à sa contre-vérification ; l'interprétation 3, jusqu'à sa revue.
- La période des tranches de consommation, sur `ottawa.ca`, téléchargement du mainteneur.
- La consommation réelle d'une maison d'Ottawa, que ni la Ville ni Statistique Canada ne publient.
