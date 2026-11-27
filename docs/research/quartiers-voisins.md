# Recherche : les quartiers qui se font face, d'un côté à l'autre de la rivière

Écrit le 27 novembre 2026 par la tâche 4.8 de [`../product/roadmap.md`](../product/roadmap.md). La tâche propose quatre paires de quartiers voisins (`centreVille`/`centreVille`, `westboroNord`/`lacDeschenes`, `basseVille`/`riviereGatineau`, `orleansEst`/`massonAngers`) et demande de vérifier chacune sur les cartes des quartiers de la SCHL : deux quartiers dont les limites se font face, de part et d'autre de la rivière des Outaouais. Une paire est un choix éditorial du mainteneur, écrit dans le contrat du module `Housing` comme `HousingNames`, jamais une valeur citée : cette note ne cite donc rien au sens de D3, elle dit comment chaque paire a été vérifiée.

**Statut** : deux paires tiennent, deux ne tiennent pas. La tâche s'est arrêtée une fois avec les paires proposées à leur place (section 4), sans en choisir aucune d'elle-même.

**Décision du mainteneur, le 2026-11-27** : les deux paires proposées sont retenues. Les quatre paires sont `centreVille` / `centreVille`, `westboroNord` / `lacDesFees`, `newEdinburgh` / `riviereGatineau` et `orleansEst` / `massonAngers`, écrites dans `HousingNames.AcrossPairs` (section 5).

## 1. La carte

Les quartiers du portail de l'information sur le marché de l'habitation (HMIP) de la SCHL, ceux dont les loyers sont dans `data/2026/ottawa/rent.json` et `data/2026/gatineau/rent.json` (tâche 3.1), ont leurs limites dans le service cartographique du portail :

- service : `https://geospatial.cmhc-schl.gc.ca/server/rest/services/CMHC_APPS/HMIP_CURRENT_CAWD/MapServer`, couche 1 (« Neighbourhood » ; 0 secteur de recensement, 2 zone d'enquête, 3 subdivision de recensement, 4 région métropolitaine) ;
- requête : `/1/query?f=geojson&outSR=4326&where=metropolitan_major_area_cde='1265'` pour la partie ontarienne de la RMR d'Ottawa-Gatineau, `'1264'` pour la partie québécoise, avec `outFields=neighbourhood_cde,neighbourhood_current_nm_fr,survey_zone_current_nm_fr,metropolitan_major_area_cde` ;
- relevée le 27 novembre 2026. Les noms français de la couche sont ceux du portail et de nos fichiers de loyers (`Centre-ville`, `Westboro Nord/Pré Tunney`, `Lac-des-Fées/Mont-Bleu/Hautes-Plaines`...).

La rivière n'est pas dans la couche : chaque côté s'arrête à la limite provinciale, au milieu de la rivière, si bien que deux quartiers qui se font face ont des limites qui se touchent sur cette ligne.

## 2. La méthode

Pour chaque quartier, son contour est découpé en segments de 50 m. Pour chaque segment, le quartier le plus proche de l'autre côté, à moins de 1,5 km, est relevé, et la longueur de ces segments additionnée par quartier d'en face : c'est la longueur de rive que les deux quartiers partagent. « Contact » compte la part de cette longueur à moins de 50 m de l'autre côté, c'est-à-dire sur la limite provinciale, où les deux contours se touchent. Une paire tient quand chacun des deux quartiers est, de son côté, un des quartiers d'en face de l'autre, avec un contact réel, et que nul autre ne lui fait face sur une longueur bien plus grande. Le calcul est un script de quelques dizaines de lignes, sur des coordonnées projetées en mètres autour du 45,4e parallèle ; il n'est pas dans le dépôt, la carte ci-dessous suffit à le refaire à l'œil.

![Les paires sur la carte des quartiers de la SCHL](quartiers-voisins-carte.png)

La carte : en gris les quartiers d'Ottawa, en beige ceux de Gatineau (sans les zones rurales ni Buckingham, Cantley et le reste de la RMR, hors des deux villes ou sans loyer publié). 1 et 4 : les paires qui tiennent ; 2 et 3 : les paires proposées à la place ; × : Basse-ville et Lac-Deschênes, les quartiers des paires qui ne tiennent pas.

## 3. Ce que montre la carte

D'Ottawa vers Gatineau (longueur de rive face à chaque quartier d'en face, dont le contact) :

| Quartier d'Ottawa | Quartiers de Gatineau en face |
|---|---|
| Centre-ville | Centre-ville 4,7 km (contact 1,4 km) |
| Basse-ville | Centre-ville 5,5 km (contact 1,7 km), et aucun autre |
| Westboro Nord/Pré Tunney | Lac-des-Fées/Mont-Bleu/Hautes-Plaines 5,7 km (contact 3,6 km), Les Golfs 4,4 km, Centre-ville 1,7 km |
| New Edinburgh/Manor Park/Rockcliffe Park | Du Moulin 3,7 km, Centre-ville 2,9 km, Rivière-Gatineau/Les Rapides 1,5 km (contact 1,5 km) |
| Britannia/Lincoln Heights | Les Golfs 4,3 km, Lac-Deschênes 2,3 km |
| Bayshore/Crystal Beach/West College | Lac-Deschênes 7,4 km (contact 3,3 km) |
| Orléans Est/Ottawa (zones rurales Est) | Masson-Angers 15,2 km (contact 15,2 km) |

De Gatineau vers Ottawa :

| Quartier de Gatineau | Quartiers d'Ottawa en face |
|---|---|
| Centre-ville | New Edinburgh 2,9 km, Westboro Nord 2,8 km, Basse-ville 1,6 km, Centre-ville 1,3 km |
| Rivière-Gatineau/Les Rapides | New Edinburgh/Manor Park/Rockcliffe Park 5,0 km (contact 1,5 km), et aucun autre |
| Lac-des-Fées/Mont-Bleu/Hautes-Plaines | Westboro Nord/Pré Tunney 7,3 km (contact 3,6 km), et aucun autre |
| Lac-Deschênes | Kanata/Stittsville 3,6 km, Bayshore 3,3 km, Britannia 2,8 km |
| Masson-Angers | Orléans Est/Ottawa (zones rurales Est) |

Les paires de la tâche :

1. **`centreVille` / `centreVille` : tient.** Les deux centres-villes se font face sur 4,7 km et leurs limites se touchent sur 1,4 km (les ponts du Portage, Alexandra et Chaudière).
2. **`westboroNord` / `lacDeschenes` : ne tient pas.** Lac-Deschênes est à l'ouest, en face de Kanata, de Bayshore et de Britannia ; Westboro Nord fait face à Lac-des-Fées/Mont-Bleu/Hautes-Plaines (l'ancien Hull, au nord de l'île) et aux Golfs. Leurs limites ne se touchent nulle part.
3. **`basseVille` / `riviereGatineau` : ne tient pas.** La Basse-ville d'Ottawa ne fait face qu'au Centre-ville de Gatineau ; Rivière-Gatineau/Les Rapides, à l'embouchure de la Gatineau, ne fait face qu'à New Edinburgh/Manor Park/Rockcliffe Park, plus à l'est.
4. **`orleansEst` / `massonAngers` : tient.** Ils se font face sur 15,2 km, toute la rive, et se touchent sur toute sa longueur.

## 4. Les paires proposées à la place

La tâche ne choisit pas : elle propose, le mainteneur décide.

- **Au lieu de `westboroNord` / `lacDeschenes` : `westboroNord` / `lacDesFees`** (Westboro Nord/Pré Tunney et Lac-des-Fées/Mont-Bleu/Hautes-Plaines), chacun le premier quartier d'en face de l'autre, en contact sur 3,6 km. Loyers publiés des deux côtés : studio, une chambre, deux chambres (1 461 b, 1 625 b, 2 188 b à Ottawa ; 895 d, 1 153 b, 1 218 b à Gatineau, en dollars par mois, octobre 2025). Pour garder Lac-Deschênes : `bayshore` / `lacDeschenes` (contact 3,3 km), mais un seul nombre de chambres publié des deux côtés (trois chambres ou plus) ; ou `britannia` / `lacDeschenes`.
- **Au lieu de `basseVille` / `riviereGatineau` : `newEdinburgh` / `riviereGatineau`** (New Edinburgh/Manor Park/Rockcliffe Park et Rivière-Gatineau/Les Rapides), le seul quartier d'Ottawa en face de Rivière-Gatineau, en contact sur 1,5 km. Loyers publiés des deux côtés : une chambre, deux chambres, trois chambres ou plus (1 354, 1 650, 1 654 à Ottawa ; 956, 1 158, 1 198 à Gatineau). La Basse-ville n'a d'autre vis-à-vis que le Centre-ville de Gatineau, déjà pris par celui d'Ottawa.

Les nombres de chambres que publient les deux quartiers de chaque paire, ceux dont la page d'une paire montre l'écart : une chambre, deux chambres et trois chambres ou plus pour les centres-villes ; trois chambres ou plus seulement pour Orléans Est et Masson-Angers.

## 5. Décision du mainteneur

Le 27 novembre 2026, le mainteneur retient les deux paires proposées à la section 4, `westboroNord` / `lacDesFees` et `newEdinburgh` / `riviereGatineau`, à la place de `westboroNord` / `lacDeschenes` et `basseVille` / `riviereGatineau`. Les quatre paires sont écrites dans `src/OttawaVsGatineau/Features/Housing/HousingNames.cs` (`AcrossPairs`), servies par `GET /housing/neighbourhoods` (`across`) ; chaque page d'un quartier d'une paire et chaque page d'une paire disent qu'elle est un choix éditorial, jamais une donnée citée.
