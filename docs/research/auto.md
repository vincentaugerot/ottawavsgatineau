# Recherche : l'auto des deux côtés

Écrit le 26 novembre 2026 par la tâche 3.10 de [`../product/roadmap.md`](../product/roadmap.md). Il relève ce que coûte une année d'auto à un foyer établi de chaque côté de la rivière, l'immatriculation, le permis, l'assurance et le carburant (spec, section 3), et ce que paie un nouvel arrivant la première année (une note), avant d'écrire les fichiers de données (D1, D3) et sans écrire de calcul. Il propose la réponse à la question ouverte 2 de la spec, l'estimation de l'assurance. La tâche 3.11 (données), la tâche 3.13 (cas) et la tâche 3.14 (module `Transportation`) partent de ses deux dernières sections.

Méthode : comme [`electricite-chauffage.md`](electricite-chauffage.md), chaque règle cite sa source du registre (`data/sources.json`), le texte exact copié du `text.txt` de sa capture (`data/captures/<id>/`) et le niveau d'interprétation de D3 (1 : lue telle quelle, 2 : dérivée par un calcul simple et écrit, 3 : règle interprétée d'un texte). Dans les tableaux, les cellules séparées par des tabulations sont écrites ici par des espaces. Tout est capturé par un agent, donc « À confirmer » jusqu'à la contre-vérification du mainteneur. Trois sources refusent l'outil (la SAAQ, l'ARSF de l'Ontario et l'AMF du Québec) : leur liste, une seule pour le mainteneur, est à la section 6.

**Décision du mainteneur du 2026-11-26** : les quatre recommandations de la section 5, retenues telles quelles, dont la réponse proposée à la question ouverte 2. Les captures de la SAAQ et de l'ARSF (section 6) ont été faites par le mainteneur le 2026-11-27 (`2026-11-27-saaq-contributions-assurance-texte`, `2026-11-27-fsra-prime-moyenne-texte`), et la tâche 3.11 a écrit les valeurs de la fin du document (son « Résultat » dans la feuille de route en donne la table).

## Résumé

| Question | Réponse | Niveau |
|---|---|---|
| Ottawa, immatriculation | 0 $ par an pour la plaque d'une voiture de tourisme depuis le 13 mars 2022, renouvelée automatiquement si l'assurance est en vigueur | A, 1 |
| Ottawa, permis | 90 $ pour cinq ans, soit 18 $ par an et par titulaire | A, 2 |
| Gatineau, immatriculation | 247,41 $ par véhicule de promenade en 2026 (municipalité desservie par le transport en commun, dont 71,96 $ de contribution d'assurance de la SAAQ), plus la taxe sur l'immatriculation de la Ville de Gatineau, 90 $ : 337,41 $ ; moins la réduction de 50 $ des renouvellements du 1er septembre 2026 au 31 août 2027, comptée au mois | A, 1 à 3 (la page de la SAAQ refuse l'outil) |
| Gatineau, permis | 50,23 $ en 2026 par titulaire d'un permis de classe 5 sans point d'inaptitude, payé chaque année (contribution d'assurance réduite de 75 % en 2026) | A, 1 et 3 (la page de la SAAQ refuse l'outil) |
| Assurance, les régimes | Québec : régime mixte, le préjudice corporel par la SAAQ (déjà payé avec l'immatriculation et le permis), les dommages matériels par un assureur privé ; Ontario : tout chez un assureur privé, dont les indemnités d'accident, en partie facultatives depuis le 1er juillet 2026 | C, 1 |
| Assurance, la prime | Recommandation : une estimation D par auto, une par côté, sur la prime moyenne publiée de chaque province (Ontario : l'ARSF, toutes garanties ; Québec : le GAA, 1 067 $ en 2025, dommages matériels seulement), `validUntil` au 2026-12-31 | D, 3 (Estimation une fois revue) |
| Carburant, le prix | Ottawa : 163,3 ¢ le litre d'essence ordinaire, moyenne de janvier à octobre 2026 de Statistique Canada ; Gatineau : 170,3 ¢, moyenne cumulative de l'Outaouais de la Régie de l'énergie sur les mêmes mois ; `validUntil` au 2026-12-31 | B, 2 |
| Carburant, la consommation | RNCan, voitures à essence, consommation moyenne sur route en 2023 : 8,1 L/100 km au Québec, 7,5 en Ontario ; recommandation : une seule valeur des deux côtés, celle du Canada du même tableau | B, 1 |
| Carburant, les taxes | Le prix à la pompe comprend tout : la taxe d'accise fédérale (suspendue du 20 avril 2026 au 31 janvier 2027), la taxe provinciale sur l'essence (9,0 ¢ en Ontario ; 19,2 ¢ au Québec, réduite près de la frontière ontarienne) et la TVH ou la TPS et la TVQ ; plus aucune redevance fédérale sur le carbone depuis le 1er avril 2025. Le poste compte le prix tel quel, que le panier de 3.9 écarte déjà | A, 1 et 3 |
| Ce que le poste ne compte pas | L'achat et ses taxes, le financement, l'entretien et les pneus, le stationnement, les péages, la vérification mécanique : la réponse le dit par une hypothèse | |

## 1. L'immatriculation et le permis

### Ottawa (Ontario)

**La plaque.** L'Ontario a ramené à 0 $ le renouvellement de la plaque d'une voiture de tourisme :

> « Frais de renouvellement de plaque d’immatriculation (validation) en vigueur le 13 mars 2022 »
> « Permis pour une voiture de tourisme ou une habitation motorisée, si le titulaire du permis n’est pas un résident du Nord de l’Ontario  120 $  0 $ »
> (`ontario-droits-permis-immatriculation`, capture `2026-11-26-ontario-droits-permis-immatriculation`, tableau des frais de renouvellement, colonnes « Frais précédents » et « Frais actuels »)

> « Votre plaque d’immatriculation de véhicule particulier, de véhicule utilitaire léger, de motocycle ou de cyclomoteur sera renouvelée automatiquement si vous n’avez pas d’amende, de frais ou de péage non réglés et si vous avez une assurance automobile en cours de validité. »
> (même capture, section « Vérifiez si votre plaque d’immatriculation sera renouvelée automatiquement »)

Un foyer établi à Ottawa ne paie donc rien pour l'immatriculation de son auto (interprétation 1). Aucune source ne nomme de taxe municipale sur l'immatriculation à Ottawa.

**Le permis.** Il vaut cinq ans et coûte 90 $ :

> « Un permis de conduire de l’Ontario est valide pendant cinq ans. »
> « Un permis de conduire valide pendant cinq ans coûte 90 $. »
> (`ontario-renouveler-permis-conduire`, capture `2026-11-26-ontario-renouveler-permis-conduire`)

> « Renouveler un permis de conduire  90 $ »
> (`ontario-droits-permis-immatriculation`, même capture que plus haut, tableau des droits du permis)

Par an : 90 $ / 5 = 18 $ par titulaire (interprétation 2). Le permis se paie en une fois au renouvellement ; une année établie en porte le cinquième.

### Gatineau (Québec)

Au Québec, la SAAQ perçoit chaque année, avec l'immatriculation et avec le permis, la contribution d'assurance qui finance le régime public du préjudice corporel (section 2). Sa page « Contributions d'assurance » donne le coût total de 2026 et ce qui le compose, mais **le site de la SAAQ présente une vérification anti-robot à l'outil** (Chromium et `--http`) : la page est à la liste du mainteneur (section 6), et ses textes ci-dessous, lus le 26 novembre 2026 lors d'un essai en `--http` qui l'a servie une fois, restent à citer depuis sa capture.

**L'immatriculation.** Texte de la page de la SAAQ (`saaq-contributions-assurance`, capturé depuis par le mainteneur, `2026-11-27-saaq-contributions-assurance-texte`) :

> « En 2026, le coût total pour le renouvellement de l'immatriculation d'un véhicule de promenade est de 217,41 $ ou de 247,41 $ (si vous résidez dans une municipalité desservie par le transport en commun), ou encore de 400,86 $ pour un résident du territoire de la Communauté métropolitaine de Montréal, qui doit payer une taxe sur l'immatriculation des véhicule de promenade (TIV). »
> « Sur ces montants, une somme de 71,96 $ (incluant la taxe de vente de 9 % versée à Revenu Québec) est directement versée au Fonds d'assurance. »
> « La différence entre ces montants est liée aux frais d'administration (5,45 $), aux droits versés au ministère des Finances (140 $), à la contribution au transport en commun et la taxe sur l'immatriculation des véhicule de promenade (TIV), le cas échéant. »
> « Il est à noter que depuis le 1er janvier 2025, les propriétaires de véhicules de promenade de la MRC de la Rivière-du-Nord, de la ville de Sherbrooke, de la ville de Gatineau et de la ville de Québec doivent également payer une taxe sur l’immatriculation des véhicules (TIV). »

Gatineau est desservie par la Société de transport de l'Outaouais : son résident paie le montant de 247,41 $, qui comprend la contribution de 30 $ au transport en commun (247,41 $ moins 217,41 $), puis la TIV de sa ville (interprétation 3 : la page ne nomme pas Gatineau parmi les municipalités desservies). La Ville de Gatineau fixe sa TIV à 90 $ pour 2026 :

> « Société de transport de l’Outaouais (STO) de 4 % et la taxe sur l’immatriculation à 90 $. »
> (`gatineau-budget-2026`, capture `2026-11-26-gatineau-budget-2026`, page 5 du PDF, « Budget 2026 » ; la phrase commence à la ligne précédente : « La Ville poursuivra son soutien au transport en commun en augmentant sa quote-part versée à la »)

Le règlement de la Ville qui l'impose (R 957-2024) répond 404 à l'adresse qu'en donne la recherche : le budget suffit pour le montant (interprétation 1), le règlement serait la meilleure citation si le mainteneur en trouve l'adresse.

Coût de l'immatriculation d'un véhicule de promenade à Gatineau en 2026, avant la réduction : 247,41 $ + 90 $ = 337,41 $ (interprétation 2).

**La réduction de 50 $.** Le ministère des Finances du Québec l'annonce pour les renouvellements du 1er septembre 2026 au 31 août 2027, renouvellements qui s'étalent sur l'année selon le nom du propriétaire :

> « une réduction de 50 $ sera appliquée sur les renouvellements d’immatriculation effectués entre le 1er septembre 2026 et le 31 août 2027. Rappelons que les renouvellements sont traités mensuellement sur une année complète selon la première lettre du nom de famille du propriétaire du véhicule. »
> « Ce rabais sera appliqué automatiquement au moment du renouvellement de l’immatriculation pour les véhicules de promenade à essence, hybrides, hybrides rechargeables et au diesel. »
> (`finances-quebec-bulletin-2026-4-information-complementaire`, capture `2026-11-26-finances-quebec-bulletin-2026-4-information-complementaire`, section 3, page 7)

Le foyer de la comparaison n'a pas de nom : le mois de son renouvellement est inconnu, chaque mois également probable. Sur l'année civile 2026, quatre mois de renouvellement sur douze (septembre à décembre) tombent dans la période : la réduction attendue est 50 $ × 4/12 = 16,67 $ par véhicule (interprétation 3), et l'immatriculation 337,41 $ − 16,67 $ = 320,74 $. La feuille de route (travail E) dit de la compter « sur la période de juillet 2026 à juin 2027, au mois » : la période de la réduction est celle de septembre 2026 à août 2027, et l'année que la comparaison calcule pour le logement est l'année civile ; la décision 3 de la section 5 tranche. La justification de la source `finances-quebec-bulletin-2026-4-information-complementaire` dit qu'aucune valeur n'en est citée : 3.11 la met à jour en citant la réduction. Les véhicules électriques n'y ont pas droit ; la v1 suppose une auto à essence (section 3).

**Le permis.** Texte de la page de la SAAQ (`saaq-contributions-assurance`, capturé depuis par le mainteneur, `2026-11-27-saaq-contributions-assurance-texte`) :

> « En 2026, le coût total pour le renouvellement d'un permis de conduire de la classe 5 (véhicule de promenade) est de 120,67 $ (à condition de ne pas avoir de points d'inaptitude inscrits dans son dossier!). »
> « Sur ce montant de 120,67 $, une somme de 93,92 $ (incluant la taxe de vente de 9 % versée à Revenu Québec) représente la contribution d'assurance qui est directement versée au Fonds d'assurance. »
> « La différence entre ces deux montants est liée aux frais d'administration (5,45 $) et aux droits versés au ministère des Finances (21,30 $). »
> « Si vous n’avez pas de points d’inaptitude inscrits dans votre dossier, le coût du permis de conduire pour 2026 est de 50,23 $. »

La réduction de 75 % de 2026 se cite aussi depuis le communiqué de la SAAQ publié sur quebec.ca, qui accepte l'outil, mais il n'en donne qu'un montant arrondi :

> « La Société de l'assurance automobile du Québec (SAAQ) annonce que les Québécois et Québécoises bénéficieront d'une réduction de 75 % sur le coût de la contribution d'assurance associée à leur permis de conduire en 2026. »
> « Ainsi, en l'absence de points d'inaptitude, le coût du permis de conduire de classe 5 sera fixé à environ 50 $, plutôt qu'à 121 $, comme cela était initialement prévu. »
> (`quebec-saaq-permis-2026`, capture `2026-11-26-quebec-saaq-permis-2026`)

Le permis se paie chaque année : le règlement de la SAAQ fixe une contribution « annuelle » pour le permis comme pour l'immatriculation :

> « Contribution d’assurance annuelle en fonction du total »
> (`gazette-quebec-2024-contributions-assurance`, capture `2026-11-26-gazette-quebec-2024-contributions-assurance`, article 9 du règlement, en-tête du tableau de l'article 13 du Règlement sur les contributions d'assurance, contribution du titulaire d'un permis selon ses points d'inaptitude)

Par an : 50,23 $ par titulaire en 2026, sans point d'inaptitude (interprétation 1 pour le montant, 3 pour le paiement annuel, que la page de la SAAQ « Renouveler et payer le permis de conduire » dirait si elle acceptait l'outil). La v1 suppose un dossier sans point.

### Combien de permis

La spec donne au foyer 0, 1 ou 2 autos, pas de permis. Proposition : un permis par auto, au plus un par adulte (un couple à une auto paie un permis, un couple à deux autos en paie deux) ; l'hypothèse le dit (interprétation 3, décision 4 de la section 5).

### Le nouvel arrivant (note seulement)

La v1 calcule une année établie. Ce que paie en plus, la première année, un foyer qui arrive d'une autre province :

- **En Ontario** : l'échange du permis dans les 60 jours, et l'immatriculation de l'auto, avec ses droits et parfois une taxe :

  > « Quand vous vous installez en Ontario, vous pouvez utiliser un permis de conduire délivré par une autre province, un autre État ou un autre pays pendant 60 jours. Au bout de 60 jours, vous devez le remplacer par un permis de conduire de l’Ontario. »
  > (`ontario-echange-permis`, capture `2026-11-26-ontario-echange-permis`)

  > « Certificat d’immatriculation (tous les véhicules) : 32 $ »
  > « Plaque d’immatriculation (obtention ou remplacement), avec certificat : 59 $ »
  > (`ontario-immatriculer-vehicule`, capture `2026-11-26-ontario-immatriculer-vehicule`)

  > « Vous devrez peut-être payer une TVD de 13 % si vous avez acheté votre véhicule à un particulier dans une autre province canadienne. »
  > (`ontario-vehicule-exterieur`, capture `2026-11-26-ontario-vehicule-exterieur`, section « Payer la taxe de vente au détail (TVD) ou la taxe de vente harmonisée (TVH) » ; la page exige aussi un certificat de sécurité, fait par un garage à son prix)

- **Au Québec** : l'échange du permis et l'immatriculation d'un véhicule venu d'une autre province se font à la SAAQ, dont le site refuse l'outil ; aucun texte n'est capturé, la note reste « À confirmer ».

La réponse le dit par une hypothèse (« une année établie : ni l'échange du permis, ni la première immatriculation ») ; aucun montant n'en est calculé.

## 2. L'assurance (question ouverte 2)

### Les régimes : comparer des garanties comparables

Au Québec, le préjudice corporel relève de la SAAQ, déjà payé avec l'immatriculation et le permis ; l'assureur privé couvre les dommages matériels :

> « Le Québec possède un régime mixte d’assurance auto : les dommages matériels sont couverts par les assureurs privés, tandis que les dommages corporels sont couverts par la Société de l’assurance automobile du Québec (SAAQ). »
> (`gaa-regime-mixte`, capture `2026-11-26-gaa-regime-mixte`)

> « Au Québec, vous devez souscrire l’assurance des dommages corporels auprès de l’assureur public et l’assurance des dommages matériels auprès d’un assureur privé. »
> « En Alberta, en Ontario, en Nouvelle-Écosse, au Nouveau-Brunswick, à Terre-Neuve-et-Labrador, dans les Territoires du Nord-Ouest, au Nunavut, à l’Île-du-Prince-Édouard et au Yukon, on peut souscrire votre assurance auprès d’un assureur privé. »
> (`bac-assurance-obligatoire`, capture `2026-11-26-bac-assurance-obligatoire` ; le détail de chaque province est dans des onglets que le texte de la page ne garde pas)

> « Au Québec, la Loi sur l’assurance automobile oblige tous les propriétaires d’un véhicule automobile circulant au Québec à souscrire une assurance responsabilité civile d’au moins 50 000 $ (pour les voitures de tourisme). »
> « Bien que le minimum exigé soit de 50 000 $, la majorité des automobilistes souscrivent un montant de 1 ou de 2 millions de dollars. »
> (`gaa-dommages-materiels`, capture `2026-11-26-gaa-dommages-materiels` ; la collision et les dommages au véhicule y sont facultatifs)

En Ontario, le contrat de l'assureur privé couvre tout, dont les indemnités d'accident légales ; une partie devient facultative au 1er juillet 2026 :

> « Les indemnités régulières pour frais médicaux, réadaptation et soins auxiliaires demeurent incluses dans tous les contrats d’assurance automobile. »
> (`bac-modifications-assurance-ontario-2026`, capture `2026-11-26-bac-modifications-assurance-ontario-2026` ; la page liste les indemnités qui deviennent facultatives, dont le remplacement du revenu, et dit qu'un contrat se renouvelle avec ses garanties actuelles)

Le minimum de responsabilité civile de l'Ontario (200 000 $ selon des sources secondaires) est dans la Loi sur les assurances, dont la page de Lois-en-ligne exige JavaScript et dépasse le délai de l'outil : il n'est pas capturé, et la comparaison n'en a pas besoin.

**Conséquence pour la comparaison** : la prime ontarienne couvre ce que couvrent, au Québec, la prime privée des dommages matériels **plus** les contributions d'assurance de la SAAQ. Ces contributions sont déjà dans l'immatriculation et le permis de Gatineau (section 1) : la ligne de l'assurance de Gatineau ne compte que la prime privée, et le total des deux côtés compare des garanties comparables (interprétation 3).

### Les sources candidates de primes moyennes

| Source | Autorité | Date | Ce qu'elle mesure | Capture |
|---|---|---|---|---|
| ARSF (Autorité ontarienne de réglementation des services financiers), « Votre prime moyenne » | B (régulateur qui approuve les tarifs sans fixer les primes) | Mise à jour chaque trimestre | La prime moyenne d'une auto en Ontario, toutes garanties ; des moyennes par territoire selon des sources secondaires (environ 2 100 $ en 2025) | Refusée (403 à Chromium et à `--http`) : liste du mainteneur |
| GAA (Groupement des assureurs automobiles), « Coût de l'assurance pour les voitures de tourisme » | C (organisme privé qui tient le plan statistique des assureurs du Québec) | 2025 | La prime moyenne des dommages matériels d'une voiture de tourisme au Québec : 1 067 $ ; par garantie, chez ceux qui l'ont | `2026-11-26-gaa-cout-voitures-tourisme` |
| GAA, « Selon les régions » | C | 2025 | La même moyenne, toutes localisations : aucun tableau par région, donc rien pour l'Outaouais | `2026-11-26-gaa-tarification-regions` |
| AMF (Autorité des marchés financiers), « Tarification de l'assurance automobile 2025 » | B | 2025 | L'évolution des tarifs des dommages matériels au Québec | Refusée (403) : liste du mainteneur |
| Statistique Canada, Enquête sur les dépenses des ménages, tableau 11-10-0222 | B | 2023 | La dépense moyenne **par ménage**, avec ou sans auto, en primes d'assurance de véhicules : 1 643 $ en Ontario, 863 $ au Québec | `2026-11-26-statcan-depenses-menages-vehicules-2023` |
| GISA (Agence statistique d'assurance générale), statisticien des régulateurs dont l'Ontario | B | Annuelle | Les primes et sinistres par province | Tableaux payants : écartée |
| BAC (Bureau d'assurance du Canada) | C | | Aucune prime moyenne publiée par province ; les régimes seulement | `2026-11-26-bac-*` |

Le GAA :

> « La prime moyenne s’élève à 1067 $ en 2025. »
> « Responsabilité civile : 473 $ », « Collision : 429 $ », « Accident sans collision ni versement : 262 $ »
> « Rappelons que les primes indiquées sur cette page se rapportent à l’assurance pour les dommages matériels seulement. »
> « Source : GROUPEMENT DES ASSUREURS AUTOMOBILES, Plan statistique automobile, Résultats généraux, Voitures de tourisme, 2025 »
> (`gaa-cout-voitures-tourisme`, capture `2026-11-26-gaa-cout-voitures-tourisme`)

Les trois garanties font 1 164 $, plus que 1 067 $ : la moyenne de chacune porte sur les seules voitures qui l'ont, et 1 067 $ est la prime moyenne d'une voiture, garanties facultatives comprises. La même page, pour 2024, compare les provinces :

> « En combinant le coût de l’assurance privée pour les dommages matériels (1006 $) et le coût de l’assurance publique (66 $) pour les dommages corporels (SAAQ), la prime moyenne du Québec demeure l’une des plus basses au pays. »

> « En 2025, pour toutes les localisations confondues, la prime moyenne est de 1 067 $, le nombre de sinistres est de 580 020 et la fréquence de sinistres est de 10,24 %. »
> (`gaa-tarification-regions`, capture `2026-11-26-gaa-tarification-regions`)

Statistique Canada, dépense moyenne par ménage en 2023 (la ligne des frais d'immatriculation comprend, au Québec, les contributions de la SAAQ) :

> `"2023";"Québec";…;"Primes d'assurances publique et privée pour véhicules";…;"863";…`
> `"2023";"Ontario";…;"Primes d'assurances publique et privée pour véhicules";…;"1643";…`
> `"2023";"Québec";…;"Frais d'immatriculation pour automobiles, fourgonnettes et camions (inclut les primes d'assurance versées avec les frais d'immatriculation)";…;"229";…`
> `"2023";"Ontario";…;"Frais d'immatriculation pour automobiles, fourgonnettes et camions (inclut les primes d'assurance versées avec les frais d'immatriculation)";…;"60";…`
> (`statcan-edm-provinces-2023`, capture `2026-11-26-statcan-depenses-menages-vehicules-2023`, lignes citées du CSV, colonne `VALEUR`, en dollars)

Elle ne donne pas la prime d'une auto (elle divise par tous les ménages, avec ou sans auto, et ne compte pas les autos par ménage), mais elle mesure le même écart des deux côtés : un ménage ontarien paie environ 1,9 fois la prime d'un ménage québécois. Elle sert de contrôle, pas de valeur.

Aucun calculateur public ne cote une prime : les comparateurs des courtiers demandent un dossier de conducteur et rendent des soumissions, ni reproductibles ni capturables.

### Recommandation

**Une estimation D par auto et par côté**, sur la prime moyenne de la province publiée par l'organisme de référence de chaque côté, avec sa méthode dans `docs/methods/assurance-auto.md` (écrite par 3.11) :

- **Ottawa** : la prime moyenne d'une auto en Ontario de l'ARSF, la dernière publiée à la capture, toutes garanties (préjudice corporel et indemnités d'accident comprises), après le téléchargement du mainteneur ;
- **Gatineau** : la prime moyenne de 2025 du GAA, 1 067 $, dommages matériels seulement, le préjudice corporel étant les contributions de la SAAQ déjà comptées dans l'immatriculation et le permis ;
- la même prime pour chaque auto du foyer, sans correction par ville, âge, dossier ou kilométrage ; `validUntil` au 2026-12-31 ;
- une source D par côté au registre (« notre estimation ») dont la citation nomme la capture de la valeur retenue (ARSF ou GAA), ce qui garde la règle d'une capture par citation (forme à écrire dans `data/README.md` par 3.11, comme la feuille de route le demande à la première estimation D).

Niveau qu'elle donne : **Estimation** (autorité D) une fois la citation contre-vérifiée et son interprétation 3 revue ; « À confirmer » d'ici là, et après le 31 décembre 2026.

Pourquoi D plutôt que les sources telles quelles : la prime d'un foyer donné n'est publiée nulle part ; une moyenne provinciale appliquée à ce foyer est notre estimation, et la spec la dit « estimée ». L'ARSF est d'autorité B : citée directement, la ligne s'afficherait « Officiel », ce qu'une prime moyenne n'est pas. Le GAA est d'autorité C et donnerait déjà « Estimation » ; le passer par la même méthode garde les deux côtés sous une seule règle.

Ce que l'hypothèse de la réponse doit dire : la prime est une moyenne provinciale, pas une soumission ; elle compte les garanties facultatives que la moyenne compte ; à Gatineau, le préjudice corporel est déjà payé à la SAAQ ; en Ontario, la réforme du 1er juillet 2026 rend certaines indemnités facultatives, et la moyenne publiée peut ne pas la refléter encore.

Options écartées :

- **Statistique Canada par ménage** (B) : mesure un ménage, avec ou sans auto, en 2023 ; il faudrait diviser par un nombre d'autos par ménage qu'aucune source capturée ne donne.
- **Les soumissions des comparateurs en ligne** (C) : non reproductibles, dépendantes d'un dossier fictif, et non capturables par un parcours sans fournir de faux renseignements.
- **Le rapport de l'AMF** pour le Québec (B) : refusé par l'outil, et il décrit l'évolution des tarifs plutôt qu'une prime moyenne ; le GAA, qui tient le plan statistique que l'AMF utilise, donne la valeur directement.
- **Laisser l'assurance hors du poste** : la spec la compte, et c'est le plus gros écart du poste entre les deux côtés.

Si le mainteneur ne peut pas capturer la page de l'ARSF : la ligne d'Ottawa reste « À confirmer » sans valeur, ou bien une estimation D sur une autre source à trouver ; Statistique Canada ne la remplace pas.

## 3. Le carburant

### Le prix au litre

**Ottawa.** Statistique Canada publie chaque mois le prix moyen de l'essence ordinaire en libre-service, taxes comprises, de la partie ontarienne d'Ottawa-Gatineau :

> `"2026-01";"Ottawa-Gatineau, partie ontarienne, Ontario/Quebec";"2011S050535505";"Essence ordinaire sans plomb aux stations libre-service";"Cents par litre";…;"126.3";…`
> (`statcan-prix-detail-essence`, capture `2026-11-26-statcan-essence-ottawa-2026`, tableau 18-10-0001, lignes de janvier à octobre 2026)

| Mois de 2026 | janv. | févr. | mars | avr. | mai | juin | juil. | août | sept. | oct. |
|---|---|---|---|---|---|---|---|---|---|---|
| ¢ le litre | 126,3 | 131,5 | 161,0 | 176,0 | 186,2 | 164,7 | 170,8 | 165,0 | 178,4 | 172,8 |

Moyenne des dix mois : 1 632,7 / 10 = 163,27 ¢, soit 163,3 ¢ le litre (interprétation 2). Le tableau n'a pas la partie québécoise. L'Ontario publie aussi un relevé hebdomadaire par ville (`ontario.ca/v1/files/fuel-prices/fueltypesall.csv`, relevé par Kalibrate pour le ministère de l'Énergie), non capturé : Statistique Canada mesure la même ville au mois, comme la Régie.

**Gatineau.** La Régie de l'énergie publie le prix moyen de l'essence ordinaire, taxes comprises, de chaque région administrative :

> « 7. Outaouais »
> « Janvier Février Mars Avril Mai Juin Juillet Août Sept. Oct. Nov. Déc. Moyenne »
> « 133,4 136,1 164,4 181,9 192,0 169,8 178,3 176,7 187,8 182,9 170,3 »
> (`regie-energie-essence-ordinaire-2026`, capture `2026-11-26-regie-energie-essence-ordinaire-2026`, page 6 du PDF, « MENSUEL2026 », mis à jour le 2026-11-02, en ¢ le litre)

Le texte du PDF sépare les noms des régions de leurs chiffres : la septième ligne de chiffres est celle de la septième région, l'Outaouais (interprétation 2, lien par la position, qui se vérifie sur la capture). Sa « Moyenne cumulative » de janvier à octobre 2026 est 170,3 ¢ le litre, sur les mêmes mois qu'Ottawa (la moyenne des dix mois donne 170,33 ¢).

La région est plus chère que Gatineau : près de la frontière ontarienne, la taxe du Québec sur les carburants est réduite (plus bas), et le rapport annuel de la Régie le mesure pour 2025 :

> « Gatineau (00-15 km de l'Ontario) 1,50 1,44 1,43 1,39 1,41 1,38 1,37 1,39 1,47 1,36 1,45 1,37 1,42 »
> « Outaouais 1,50 1,49 1,46 1,44 1,46 1,45 1,43 1,43 1,51 1,42 1,47 1,41 1,46 »
> (`regie-energie-rapport-petrole-2025`, capture `2026-11-26-regie-energie-rapport-petrole-2025`, page 63 du PDF, tableau 9, prix mensuel moyen de l'essence ordinaire en 2025, en $ le litre, la dernière colonne le prix moyen annuel)

En 2025, Gatineau près de l'Ontario a payé 4 ¢ de moins que l'Outaouais. Pour 2026, seule la région est publiée au mois : la recommandation prend l'Outaouais tel quel (interprétation 2), et l'hypothèse dit que le prix de la région surestime celui de Gatineau (de 4 ¢ le litre en 2025). Corriger de cet écart serait une estimation D, écartée : il change d'une année à l'autre et la Régie publiera celui de 2026 à la fin de janvier 2027.

Les deux côtés mesurent le prix à la pompe taxes comprises, par deux organismes publics (B) et deux méthodes d'enquête ; `validUntil` au 2026-12-31 pour les deux.

### La consommation d'un véhicule type

Ressources naturelles Canada publie la consommation moyenne sur route des voitures en circulation :

> « Consommation moyenne de carburant sur route des voitures (L/100 km) »
> « Essence automobile1 9.4   8.2 8.4 8.4 8.4 8.3 8.3 8.2 8.2 8.1 8.1 »
> (`rncan-bdce-voitures-quebec`, capture `2026-11-26-rncan-bdce-voitures-quebec`, tableau 21, colonnes 2000, puis 2014 à 2023 ; note 1 : « L'éthanol a été inclus »)

> « Essence automobile1 8.8   7.5 7.9 7.9 7.8 7.7 7.7 7.6 7.6 7.5 7.5 »
> (`rncan-bdce-voitures-ontario`, capture `2026-11-26-rncan-bdce-voitures-ontario`, même tableau)

En 2023 : 8,1 L/100 km au Québec, 7,5 en Ontario (interprétation 1). Les mêmes tableaux donnent la distance moyenne annuelle d'une voiture, 12 829 km au Québec et 14 722 km en Ontario en 2023, si le site veut un kilométrage par défaut.

L'auto du foyer est la même des deux côtés de la rivière : deux consommations provinciales créeraient un écart de 8 % que la rivière ne cause pas. Recommandation : une seule consommation, la moyenne du Canada du même tableau, relevée par 3.11 (le serveur de RNCan a dépassé le délai sur la page du Canada pendant cette recherche). Le tableau ne compte que les voitures, pas les camions légers (VUS, fourgonnettes, camionnettes), qui consomment plus : la v1 suppose une voiture à essence, et l'hypothèse le dit.

Coût d'une année : kilométrage × consommation / 100 × prix. Exemple, 15 000 km à 8,1 L/100 km : 1 215 L, soit 1 984 $ à Ottawa (163,3 ¢) et 2 069 $ à Gatineau (170,3 ¢).

### Ce que le prix comprend déjà des taxes

Le prix à la pompe comprend toutes les taxes ; le poste le compte tel quel. Le panier des taxes de vente de 3.9 écarte déjà le carburant : rien n'est compté deux fois.

- **La taxe d'accise fédérale**, la même des deux côtés :

  > « La taxe d’accise fédérale s’élève actuellement à 10 cents le litre pour l’essence et l’essence d’aviation sans plomb et à 4 cents le litre pour le combustible diesel et le carburant d’aviation, autre que l’essence d’aviation. Elle est généralement payable par le fabricant ou le grossiste lors de la livraison au détaillant et est intégrée au prix du carburant »
  > (`finances-canada-suspension-accise-carburant-2026`, capture `2026-11-26-finances-canada-accise-carburant-avril-2026` ; la suspension « du 20 avril 2026 jusqu’à la fête du Travail, le 7 septembre 2026 (inclusivement) »)

  > « Grâce à la prolongation, la suspension de la taxe d'accise fédérale sur le carburant sera en vigueur jusqu'au 31 janvier 2027 (inclusivement). »
  > (`canada-prolongation-accise-carburant-2026`, capture `2026-11-26-canada-accise-carburant-prolongation-2026` ; puis 5 cents du 1er février au 31 mars 2027 et 10 cents à partir du 1er avril 2027 ; la page rappelle l'annulation de la tarification fédérale du carbone pour les consommateurs « à compter du 1er avril 2025 »)

  Les prix de 2026 relevés plus haut comprennent la taxe de janvier à avril, puis sa suspension : la moyenne la suit sans calcul. Pour 2027, le prix relevé de 2027 la suivra de même.

- **La taxe de l'Ontario sur l'essence** :

  > « essence sans plomb – 9,0 ¢ le litre »
  > (`ontario-taxe-essence`, capture `2026-11-26-ontario-taxe-essence`)

- **La taxe du Québec sur les carburants**, réduite près des frontières :

  > « 19,2 cents le litre »
  > « de 3 à 12 cents le litre dans les régions frontalières avec les États-Unis et de 2 à 8 cents le litre dans les régions frontalières avec l’Ontario et le Nouveau-Brunswick. »
  > (`finances-quebec-depenses-fiscales-2025`, capture `2026-11-26-finances-quebec-depenses-fiscales-2025-taxe-carburants`, page 491 du PDF, section 3.3.1.1 « Réduction du taux de la taxe dans certaines régions » ; la seconde phrase court sur trois lignes du texte, à partir de « le litre dans les régions frontalières avec les États-Unis »)

- **La TVH** (13 %) à Ottawa, **la TPS et la TVQ** (5 % et 9,975 %) à Gatineau, sur le prix taxes d'accise et provinciale comprises (`arc-taux-tps-tvh`, déjà au registre). Le système québécois de plafonnement et d'échange des émissions pèse aussi sur le prix sans être une taxe affichée ; aucune source n'est capturée pour lui, et le prix relevé le comprend.

Interprétation 1 pour chaque taux ; 3 pour « le prix à la pompe comprend tout », que la page de Finances Canada dit pour l'accise et que la Régie et Statistique Canada disent de leurs relevés (« taxes comprises » de leurs notes).

## 4. Ce que le poste ne compte pas

| Coût | Ce qui change d'un côté à l'autre | Source |
|---|---|---|
| L'achat de l'auto et ses taxes | TVH de 13 % en Ontario ; TPS et TVQ, 14,975 %, au Québec ; la TVD de 13 % pour une auto achetée d'un particulier d'une autre province et immatriculée en Ontario | `arc-taux-tps-tvh`, `ontario-vehicule-exterieur` |
| Le financement, la dépréciation | Rien de propre à la rivière | |
| L'entretien, les réparations, les pneus | Le Québec exige des pneus d'hiver l'hiver ; la page de la SAAQ refuse l'outil et la page de quebec.ca répond 404 : non capturé | À confirmer |
| La vérification mécanique, le certificat de sécurité | Une fois, à l'immatriculation d'une auto venue d'ailleurs (section 1) | `ontario-vehicule-exterieur` |
| Le stationnement | Au travail, au centre-ville d'Ottawa, et près du logement ; il dépend du lieu et de l'employeur | |
| Les péages | Aucune source capturée ne nomme de péage dans la région | |

La réponse dit, par une hypothèse du poste : « Le poste compte l'immatriculation, le permis, l'assurance estimée et le carburant d'une voiture à essence ; il ne compte ni l'achat, ni l'entretien, ni le stationnement. »

## 5. Les décisions attendues, et la recommandation

Retenues telles quelles par le mainteneur le 2026-11-26.

1. **L'assurance (question ouverte 2)** : une estimation D par auto et par côté, sur la prime moyenne de l'ARSF (Ontario, toutes garanties) et du GAA (Québec, 1 067 $ en 2025, dommages matériels, le préjudice corporel payé à la SAAQ avec l'immatriculation et le permis), la même pour chaque auto, `validUntil` au 2026-12-31, méthode dans `docs/methods/assurance-auto.md` (section 2). Elle attend la capture de la page de l'ARSF par le mainteneur (section 6).
2. **Le carburant** : Ottawa, la moyenne de janvier à octobre 2026 de Statistique Canada (163,3 ¢) ; Gatineau, la moyenne cumulative de l'Outaouais de la Régie (170,3 ¢), sans correction de l'écart de Gatineau, que l'hypothèse dit ; une seule consommation des deux côtés, celle des voitures à essence du Canada de RNCan (section 3).
3. **La réduction de 50 $ de l'immatriculation au Québec** : comptée au mois sur l'année civile de la comparaison, 4/12 en 2026 (16,67 $ par auto), plutôt que sur juillet 2026 à juin 2027 comme le dit le travail E (10/12, 41,67 $) : la comparaison calcule une année civile, comme l'électricité (section 1).
4. **Les permis** : un par auto, au plus un par adulte, chaque titulaire sans point d'inaptitude (section 1).

**Réponse proposée à la question ouverte 2 de la spec** (à reporter dans la spec par le mainteneur, cette tâche ne la modifie pas) : « L'assurance auto est une estimation (autorité D) par auto : la prime moyenne de la province publiée par l'organisme de référence, l'Autorité ontarienne de réglementation des services financiers pour Ottawa (toutes garanties) et le Groupement des assureurs automobiles pour Gatineau (dommages matériels, le préjudice corporel étant payé à la SAAQ avec l'immatriculation et le permis), valide jusqu'à la fin de l'année, sans correction par ville ni par profil. La réponse le dit. »

## 6. Les sources qui refusent l'outil : la liste au mainteneur

Trois pages refusent l'outil (vérification anti-robot ou HTTP 403, à Chromium comme à `--http`). Chacune s'ouvre dans un navigateur ordinaire : la télécharger, ou l'enregistrer en PDF depuis le navigateur pour une page HTML (`--file` n'accepte qu'un PDF), puis l'enregistrer avec l'outil, l'identifiant daté du jour du téléchargement. Les sources sont déjà au registre.

1. https://saaq.gouv.qc.ca/accident-route/regime-public-assurance-automobile/contributions-assurance (page HTML : l'enregistrer en PDF) : le coût de l'immatriculation et du permis de 2026 et leur composition (section 1).
2. https://www.fsrao.ca/fr/pour-les-consommateurs/assurance-automobile/tarification-de-votre-assurance-automobile/votre-prime-moyenne (page HTML : l'enregistrer en PDF) : la prime moyenne de l'Ontario (section 2).
3. https://lautorite.qc.ca/fileadmin/lautorite/grand_public/publications/organisation/rapports-annuels/autorite/Rapport-annuel-Tarification-assurance-automobile-2025.pdf (PDF) : l'évolution des primes au Québec, pour le contrôle de la section 2 (facultatif si la décision 1 retient le GAA).

```text
pnpm --dir tools/capture capture --url https://saaq.gouv.qc.ca/accident-route/regime-public-assurance-automobile/contributions-assurance --file <PDF enregistré> --id <aaaa-mm-jj>-saaq-contributions-assurance
pnpm --dir tools/capture capture --url https://www.fsrao.ca/fr/pour-les-consommateurs/assurance-automobile/tarification-de-votre-assurance-automobile/votre-prime-moyenne --file <PDF enregistré> --id <aaaa-mm-jj>-fsra-prime-moyenne-assurance-automobile
pnpm --dir tools/capture capture --url https://lautorite.qc.ca/fileadmin/lautorite/grand_public/publications/organisation/rapports-annuels/autorite/Rapport-annuel-Tarification-assurance-automobile-2025.pdf --file <PDF téléchargé> --id <aaaa-mm-jj>-amf-rapport-tarification-assurance-automobile-2025
```

## Pour la suite : les valeurs pour 3.11

Fichiers proposés (noms à confirmer par 3.11), chaque valeur avec sa source, sa capture et son interprétation :

| Fichier et chemin | Valeur | Source, capture | Interprétation | `validUntil` |
|---|---|---|---|---|
| `data/2026/ontario/vehicle.json`, `$.plateRenewal` | 0 $ | `ontario-droits-permis-immatriculation`, `2026-11-26-ontario-droits-permis-immatriculation` | 1 | |
| `data/2026/ontario/vehicle.json`, `$.driversLicence` (droit, durée) | 90 $, 5 ans | `ontario-renouveler-permis-conduire`, `2026-11-26-ontario-renouveler-permis-conduire` | 1 (18 $ par an : 2, dans le calcul) | |
| `data/2026/quebec/vehicle.json`, `$.registration` (véhicule de promenade, municipalité desservie par le transport en commun) | 247,41 $ | `saaq-contributions-assurance`, capture du mainteneur | 1 (Gatineau desservie : 3) | |
| `data/2026/gatineau/vehicle.json`, `$.registrationTax` | 90 $ | `gatineau-budget-2026`, `2026-11-26-gatineau-budget-2026` | 1 | |
| `data/2026/quebec/vehicle.json`, `$.registrationReduction` (montant, période de renouvellement) | 50 $, du 2026-09-01 au 2027-08-31 | `finances-quebec-bulletin-2026-4-information-complementaire`, capture du même nom | 1 (au mois : 3) | |
| `data/2026/quebec/vehicle.json`, `$.driversLicence` (classe 5, sans point, par an) | 50,23 $ | `saaq-contributions-assurance`, capture du mainteneur | 1 (annuel : 3) | |
| `data/2026/ontario/vehicle.json`, `$.insurancePremium` | prime moyenne de l'ARSF | source D de la méthode, capture de l'ARSF du mainteneur | 3 | 2026-12-31 |
| `data/2026/quebec/vehicle.json`, `$.insurancePremium` | 1 067 $ | source D de la méthode, `2026-11-26-gaa-cout-voitures-tourisme` | 3 | 2026-12-31 |
| `data/2026/ottawa/fuel.json`, `$.gasolinePrice` | 163,3 ¢ le litre (1,633 $) | `statcan-prix-detail-essence`, `2026-11-26-statcan-essence-ottawa-2026` | 2 | 2026-12-31 |
| `data/2026/gatineau/fuel.json`, `$.gasolinePrice` | 170,3 ¢ le litre (1,703 $) | `regie-energie-essence-ordinaire-2026`, `2026-11-26-regie-energie-essence-ordinaire-2026` | 2 | 2026-12-31 |
| `data/2026/federal/vehicle.json`, `$.fuelConsumption` | moyenne du Canada, L/100 km, voitures à essence, 2023 | RNCan, tableau des voitures du Canada, à capturer par 3.11 | 1 | |

**Écrit par 3.11 le 2026-11-27**, avec ces noms : `ontario/vehicle` (`plateRenewal`, `driversLicence.fee`, `driversLicence.validityYears`, `insurancePremium`, 2 218 $, la moyenne de l'Ontario en date de juin 2026), `quebec/vehicle` (`registration`, `driversLicence`, `registrationReduction.periods`, `insurancePremium`), `gatineau/vehicle` (`registrationTax`), `ottawa/fuel` et `gatineau/fuel` (`gasolinePricePerLitre`), `federal/vehicle` (`fuelConsumptionLitresPer100Kilometres`, 7,7 L/100 km, la moyenne du Canada de 2023, tableau 32 de RNCan). Ce que la recherche laissait à 3.11 : la méthode `docs/methods/assurance-auto.md` et la forme d'une source D (`data/README.md`) ; la mise à jour de la justification de `finances-quebec-bulletin-2026-4-information-complementaire`, désormais citée ; la capture du tableau des voitures du Canada de RNCan. Une citation dont le texte court sur plusieurs lignes de la capture (la TIV du budget de Gatineau, la réduction de la taxe sur les carburants) se cite par sa ligne.

**Les oracles pour 3.13** : la SAAQ a un « Outil de calcul – permis de conduire », sur son site qui refuse l'outil : aucun parcours ne peut le relever. L'Ontario n'a pas de calculateur (ses droits sont fixes). Aucun calculateur public ne cote une prime ni le carburant. Les lignes de l'auto se vérifieront par leur feuille et leurs citations, comme le loyer et le panier, sauf un oracle trouvé alors (les transporteurs du transport en commun de 3.12 en ont peut-être).

**Les cas proposés pour 3.13** (validés par le mainteneur le 2026-11-26) :

- une personne seule de 55 000 $, sans auto, en transport en commun, qui travaille de l'autre côté trois jours par semaine, chacun des deux côtés, dans le logement des cas `ottawa-housing-single-city-average-55000` et `gatineau-housing-single-city-average-55000` ; ses lignes de l'auto valent 0 ;
- un couple de 85 000 $ et 55 000 $ avec deux enfants et deux autos de 15 000 km et de 8 000 km, chacun des deux côtés, dans le logement des cas `ottawa-housing-family-city-average-85000-55000` et `gatineau-housing-family-city-average-85000-55000` : deux immatriculations, deux permis, deux primes et le carburant de 23 000 km.

## Ce qui reste à confirmer

- Chaque citation de ce document, capturée par un agent, jusqu'à la contre-vérification du mainteneur ; chaque interprétation 3 jusqu'à sa revue.
- Les textes de la SAAQ (immatriculation et permis de 2026) et la prime moyenne de l'ARSF, jusqu'aux captures du mainteneur (section 6).
- Que la contribution de 30 $ au transport en commun s'applique à Gatineau, que la page de la SAAQ ne nomme pas.
- Le paiement annuel du permis au Québec, qu'un règlement suppose et qu'une page de la SAAQ dirait.
- Le règlement R 957-2024 de la Ville de Gatineau (sa TIV), dont l'adresse trouvée répond 404.
- Le nouvel arrivant au Québec (l'échange du permis, l'immatriculation d'une auto venue d'ailleurs), sur le site de la SAAQ.
- Les pneus d'hiver obligatoires au Québec et l'absence de péage dans la région, que le poste ne compte pas.
- L'écart de prix de l'essence entre Gatineau et l'Outaouais en 2026, que la Régie publiera dans son rapport au 31 décembre 2026.
