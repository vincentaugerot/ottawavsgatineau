# Méthode : l'assurance automobile

Écrit le 27 novembre 2026 par la tâche 3.11 de [`../product/roadmap.md`](../product/roadmap.md), selon la décision du mainteneur du 2026-11-26 sur la recommandation de [`../research/auto.md`](../research/auto.md) (section 2, et question ouverte 2 de la spec). Le poste « Auto » de la spec (section 3) compte, pour chaque auto du foyer, une assurance « estimée » : aucun assureur ne publie la prime d'un foyer donné, et ce document dit comment la comparaison l'obtient (D3 : une estimation, autorité D, a sa méthode écrite ici). C'est la première estimation D des données.

## 1. Ce qui est estimé

La prime annuelle d'assurance automobile **privée** d'une voiture de tourisme à essence, une par auto du foyer (0, 1 ou 2, spec section 3), de chaque côté de la rivière :

- **à Ottawa**, la prime d'un contrat de l'Ontario, toutes garanties : la responsabilité civile, les dommages au véhicule et les indemnités d'accident légales, que l'assureur privé couvre ;
- **à Gatineau**, la prime d'un contrat du Québec, dommages matériels seulement : la responsabilité civile et les dommages au véhicule. Le préjudice corporel relève de la SAAQ, et ses contributions d'assurance sont déjà payées avec l'immatriculation et le permis, que le poste compte à part.

Le total des deux côtés compare ainsi des garanties comparables : la prime de l'Ontario d'un côté, la prime privée du Québec plus les contributions de la SAAQ de l'autre ([`../research/auto.md`](../research/auto.md), section 2, « Les régimes »).

## 2. La règle

Pour chaque auto du foyer, la prime de son côté est **la prime moyenne publiée de la province**, telle quelle :

| Côté | Valeur | Ce qu'elle mesure | Source de la valeur retenue |
|---|---|---|---|
| Ottawa | 2 218 $, la prime moyenne annuelle de l'Ontario en date de juin 2026, la dernière que l'ARSF publie à la capture | toutes garanties, sur tous les véhicules de tourisme privés assurés au cours des 12 derniers mois | ARSF, « Votre prime moyenne d'assurance automobile » (`fsra-prime-moyenne-assurance-automobile`), page enregistrée en PDF par le mainteneur, capture `2026-11-27-fsra-prime-moyenne-texte` |
| Gatineau | 1 067 $, la prime moyenne de 2025 d'une voiture de tourisme au Québec | dommages matériels seulement | GAA, « Coût de l'assurance pour les voitures de tourisme » (`gaa-cout-voitures-tourisme`), capture `2026-11-26-gaa-cout-voitures-tourisme` |

- La même prime pour chaque auto du foyer, première ou deuxième.
- Aucune correction : ni par ville (Ottawa ou Gatineau plutôt que la province), ni par âge, sexe, dossier de conduite ou sinistres, ni par kilométrage, ni par modèle ou valeur de l'auto. Le foyer de la comparaison n'a aucune de ces caractéristiques.
- Aucune indexation : la moyenne publiée vaut pour l'année de la comparaison telle quelle, même si elle porte sur l'année d'avant (le GAA publie 2025 en 2026).
- Une auto électrique ou une camionnette ne change rien : la v1 suppose une voiture à essence (spec, section 3, et [`../research/auto.md`](../research/auto.md), section 3).

## 3. La forme dans les données

Chaque prime est une valeur citée (`data/README.md`, « Estimations ») :

- `data/<année>/ontario/vehicle.json` `$.insurancePremium` et `data/<année>/quebec/vehicle.json` `$.insurancePremium`, en dollars par auto et par an ;
- leur source est une source D du registre, une par côté, `estimation-assurance-auto-ottawa` et `estimation-assurance-auto-gatineau`, « notre estimation », dont l'adresse est ce document ;
- leur citation nomme la capture de la valeur retenue (l'ARSF, le GAA) et copie le texte qui la donne : une citation n'a qu'une capture, et l'estimation n'en lit qu'une par côté ;
- son interprétation est de niveau 3 (une moyenne provinciale appliquée à un foyer est une règle interprétée), avec sa justification ;
- `validUntil` est le 31 décembre de l'année : une prime moyenne est un prix courant, et la ligne s'affiche « À confirmer » une fois la date passée (D3).

Niveau affiché : « Estimation » (autorité D) une fois la citation contre-vérifiée et son interprétation revue par le mainteneur ; « À confirmer » d'ici là, et après le 31 décembre.

## 4. Pourquoi cette règle

- **D plutôt que la source telle quelle.** L'ARSF est un organisme public (B) : citée directement, la prime d'Ottawa s'afficherait « Officiel », ce qu'une moyenne appliquée à un foyer n'est pas. Le GAA est une source privée reconnue (C) et donnerait déjà « Estimation » ; passer les deux côtés par la même méthode garde une seule règle.
- **Une moyenne provinciale plutôt qu'une soumission.** Les comparateurs des courtiers demandent un dossier de conducteur et rendent des soumissions ni reproductibles ni capturables ; aucun calculateur public ne cote une prime.
- **Pas Statistique Canada** : l'Enquête sur les dépenses des ménages mesure la dépense par ménage, avec ou sans auto (1 643 $ en Ontario, 863 $ au Québec en 2023, `statcan-edm-provinces-2023`) ; il faudrait la diviser par un nombre d'autos par ménage qu'aucune source capturée ne donne. Elle sert de contrôle : un ménage ontarien paie environ 1,9 fois la prime d'un ménage québécois.
- **Pas de moyenne régionale** : le GAA ne publie aucun tableau par région (`gaa-tarification-regions`). L'ARSF publie, sous la moyenne de l'Ontario, trois régions : la région du Grand Toronto (2 868 $ en juin 2026), les « Autres zones urbaines » (2 131 $) et le « Rural » (1 791 $), sans dire quelles villes chacune compte. Ottawa serait sans doute dans les autres zones urbaines, mais aucune source capturée ne le dit, et le Québec n'a pas de découpage à lui opposer : la décision du mainteneur du 2026-11-26 retient la moyenne de la province des deux côtés. Prendre la région serait une autre décision, qui baisserait la prime d'Ottawa de 87 $ par auto.

## 5. Ce que la réponse doit dire

Une hypothèse du poste, que le module `Transportation` (tâche 3.14) écrit :

- la prime est une moyenne provinciale, pas une soumission, la même pour chaque auto, sans correction par ville ni par profil ;
- elle compte les garanties facultatives que la moyenne compte ;
- à Gatineau, le préjudice corporel est déjà payé à la SAAQ, avec l'immatriculation et le permis ;
- en Ontario, la réforme du 1er juillet 2026 rend certaines indemnités d'accident facultatives, et la moyenne publiée peut ne pas la refléter encore.

## 6. Une année de plus

Relever, pour l'année N, la dernière prime moyenne de l'ARSF et celle du GAA publiées à la capture (le GAA publie l'année N−1 au printemps de l'année N), sous une capture du jour, et les écrire avec `validUntil` au 31 décembre de N. Le site de l'ARSF refuse l'outil : le mainteneur enregistre sa page en PDF (complément de D4, `--file`) par l'impression du navigateur, qui garde le texte (Safari, Fichier, Exporter au format PDF ; ou Chrome, Imprimer, « Enregistrer au format PDF », en navigation privée si une extension s'en mêle), puis vérifie que le `text.txt` de la capture contient le montant. Une extension qui enregistre la page en images (jsPDF) donne un `text.txt` vide, même si Aperçu y trouve le montant par sa reconnaissance de texte.

## Ce qui reste à confirmer

- La citation de chaque côté, capturée par un agent ou par le mainteneur, jusqu'à sa contre-vérification ; l'interprétation 3, jusqu'à sa revue.
- L'écart entre la moyenne de la province et la prime d'Ottawa ou de Gatineau, que ni l'ARSF ni le GAA ne publient.
