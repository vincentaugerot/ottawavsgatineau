# Méthode : la valeur imposable d'une maison à Ottawa

Écrit le 30 novembre 2026 par la tâche 5.18 de [`../product/roadmap.md`](../product/roadmap.md), selon la décision du mainteneur du 2026-11-30 sur la recommandation de [`../research/proprietaires.md`](../research/proprietaires.md) (section 1, et question ouverte 5 de la spec). Le poste « Impôt foncier et services municipaux » d'un foyer propriétaire part du prix de la maison que le foyer donne ; à Ottawa, l'impôt foncier se calcule sur une autre valeur, que personne ne publie pour une maison donnée, et ce document dit comment la comparaison l'obtient (D3 : une estimation, autorité D, a sa méthode écrite ici).

## 1. Ce qui est estimé

La **valeur imposable** de 2026 d'une maison d'Ottawa, celle sur laquelle la Ville applique ses taux municipaux et la Province son taux scolaire. C'est l'évaluation de la Société d'évaluation foncière des municipalités (SEFM) au 1er janvier 2016, la réévaluation restant reportée :

> « Les évaluations foncières pour l’année d’imposition foncière 2026 resteront fondées sur les valeurs du 1er janvier 2016, qui sont entièrement appliquées progressivement. »
> (`mpac-avis-evaluation-2026-exemple`, capture `2026-11-30-mpac-avis-evaluation-2026-exemple`)

Aucun facteur officiel ne relie un prix de 2026 à une valeur de 2016 : ni la SEFM, ni la Ville, ni la Province n'en publient ([`../research/proprietaires.md`](../research/proprietaires.md), section 1).

## 2. La règle

**Valeur imposable = prix × indice de janvier 2016 / indice du dernier mois publié**, l'indice étant l'Indice des prix des logements neufs de Statistique Canada (tableau 18-10-0205-01), partie ontarienne d'Ottawa-Gatineau, « Total (maison et terrain) » :

| Valeur | 2026 | Source de la valeur retenue |
|---|---|---|
| Indice de janvier 2016, le mois de la date d'évaluation | 99,0 | `statcan-ipln`, capture `2026-11-30-statcan-ipln-ottawa-gatineau`, ligne « 2016-01 » |
| Indice du dernier mois publié à la capture, octobre 2026 | 161,9 | même capture, ligne « 2026-10 » |

Pour 2026, le rapport est 99,0 / 161,9 = 0,6115 : une maison de 750 000 $ a une valeur imposable estimée de 458 616 $.

- Le prix donné par le foyer est supposé celui d'une maison achetée aujourd'hui, au dernier mois publié.
- Le calcul garde le rapport entier, sans l'arrondir, et arrondit la valeur imposable au cent, la moitié vers le haut, avant les taux (règle fixée par les cas de 5.19, calculée depuis 5.20 par `OttawaPropertyTax.AssessedValueOf`).
- Aucune correction par quartier, type de maison ou âge : l'indice est celui de toute la partie ontarienne de la région.

## 3. La forme dans les données

- `data/<année>/ottawa/property-tax.json` `$.assessmentIndex.valuationDate` (l'indice du mois de la date d'évaluation) et `$.assessmentIndex.comparison` (l'indice du dernier mois publié), chacun une valeur citée (`data/README.md`, « Estimations ») ;
- leur source est la source D du registre `estimation-valeur-imposable-ottawa`, « notre estimation », dont l'adresse est ce document ; chaque citation nomme la capture du tableau de Statistique Canada et copie sa ligne du CSV, telle quelle ;
- leur interprétation est de niveau 3 (un indice des maisons neuves appliqué à une maison revendue est une règle interprétée), avec sa justification ;
- `validUntil` est le 31 décembre de l'année sur `comparison` : l'indice vieillit chaque mois. L'indice de janvier 2016 n'en a pas.

Niveau affiché : « Estimation » (autorité D) une fois les citations contre-vérifiées et leur interprétation revue par le mainteneur ; « À confirmer » d'ici là, et après le 31 décembre.

## 4. Pourquoi cette règle

- **Un indice B, plutôt que la valeur demandée au foyer** : le foyer ne connaît pas toujours la valeur imposable de la maison visée, et le formulaire garderait un champ de plus. La décision du mainteneur du 2026-11-30 retient l'indice.
- **L'indice des logements neufs, plutôt qu'un indice de revente** : c'est le seul indice public qui couvre Ottawa de janvier 2016 à aujourd'hui et que l'outil de capture lit. L'indice MLS de l'ACI n'est publié qu'en fichiers Excel ; l'indice des prix des propriétés résidentielles de Statistique Canada s'est arrêté en 2021.
- **Le recoupement** : le rapport des évaluations de 2024 des maisons occupées par leur propriétaire (Statistique Canada, médiane 446 000 $) aux prix des maisons vendues en octobre 2026 (OREB, médiane 749 950 $) donne 0,595, soit une valeur imposable plus basse de 2,8 % ([`../research/proprietaires.md`](../research/proprietaires.md), section 1). L'indice surestime donc un peu l'impôt d'une maison revendue ; l'écart reste petit devant celui des taux d'un quartier à l'autre.

## 5. Ce que la réponse doit dire

Une hypothèse du poste, que la tâche du calcul (5.20) écrit (`home.assessed-value`) : la valeur imposable d'Ottawa est l'évaluation au 1er janvier 2016, que la comparaison estime depuis le prix par l'Indice des prix des logements neufs ; la valeur réelle de la maison est sur son avis d'évaluation de la SEFM, et l'annonce d'une maison la donne souvent.

## 6. Une année de plus

Relever, pour l'année N, la date d'évaluation que la SEFM retient pour N (le 1er janvier 2016 tant que la réévaluation reste reportée), puis le CSV du tableau 18-10-0205-01 sous une capture du jour (`tools/capture --http --csv-where`, comme 5.17) : la ligne du mois de la date d'évaluation et celle du dernier mois publié, écrites avec `validUntil` au 31 décembre de N sur le second. Une réévaluation qui change la date d'évaluation change la ligne de `valuationDate`, et le dit dans le « Résultat » de la tâche.

## Ce qui reste à confirmer

- Les deux citations, capturées par un agent, jusqu'à leur contre-vérification ; l'interprétation 3, jusqu'à sa revue.
- L'écart entre l'indice des logements neufs et l'évolution des prix de revente d'Ottawa depuis 2016, que la recherche recoupe sans le mesurer exactement.
