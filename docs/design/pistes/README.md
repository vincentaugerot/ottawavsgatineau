# Trois pistes visuelles pour l'accueil

Statut : propositions du 7 décembre 2026, faites avec le skill Hallmark à la demande du mainteneur, qui trouve le site actuel terne (le fond ardoise `oklch(84% 0.012 245)` du thème Almanac, partout).

**Décision du mainteneur du 7 décembre 2026 : la piste [Sport](sport/index.html), « le match », est retenue.** Riso et Hedgerow restent ici pour mémoire. Elle est portée dans le site par la tâche 5.31 de la feuille de route (`web/src/styles/`), sauf la trésorerie en trois étapes et la liste d'attente avant les hypothèses, dont le « Résultat » de la tâche dit pourquoi. La maquette [`../maquette/`](../maquette/) reste la référence de la structure des pages (le résultat, la trace, les sources) jusqu'à ce que ses écrans soient refaits dans le système de Sport.

Ouvrir [`index.html`](index.html) dans un navigateur : il mène aux trois pages. Chacune est l'accueil (le résultat d'un foyer, les huit foyers types, les postes, la confiance, l'au-delà de l'argent) et se lit sans JavaScript ; avec, choisir un foyer met toute la page à jour.

## Les écrans de Sport

Après la décision, les autres écrans du site ont été refaits dans la piste Sport, sur la structure validée de [`../maquette/`](../maquette/) (le résultat refondu du 2 décembre 2026, les pages des foyers types et des quartiers) :

| Écran | Page | Ce qu'il montre | Rendus |
|---|---|---|---|
| Le résultat et le formulaire | [`sport/resultat.html`](sport/resultat.html) | Le navetteur vers Ottawa : le foyer en une phrase, « Modifier le foyer » qui ouvre le formulaire dans une fenêtre modale, les foyers types, le verdict et son tableau d'affichage, « D'où vient l'écart » sur la bande sombre (chaque poste s'ouvre sur ses trois onglets : le calcul, les sources, les hypothèses), la trésorerie en trois étapes (la paie, la déclaration fédérale, celle du Québec, son solde sur le vert), la liste d'attente, les hypothèses. La barre du verdict apparaît en bas de l'écran une fois le tableau d'affichage dépassé | [premier écran](rendus/sport-resultat-premier-ecran-1440x900.png), [page](rendus/sport-resultat-1440.png), [mobile](rendus/sport-resultat-375.png) |
| Un foyer type | [`sport/foyer-type.html`](sport/foyer-type.html) | La famille avec deux enfants en garderie : son nom en affiche, la même feuille, ses deux cas de référence, les autres foyers types et ce qu'il leur reste | [premier écran](rendus/sport-foyer-type-premier-ecran-1440x900.png), [page](rendus/sport-foyer-type-1440.png), [mobile](rendus/sport-foyer-type-375.png) |
| Les quartiers | [`sport/quartiers.html`](sport/quartiers.html) | Les quatre paires comme des affiches de match, les cotes de fiabilité de la SCHL, les loyers de chaque ville avec leur cote, la première colonne fixe sur mobile | [premier écran](rendus/sport-quartiers-premier-ecran-1440x900.png), [page](rendus/sport-quartiers-1440.png), [mobile](rendus/sport-quartiers-375.png) |
| Deux quartiers face à face | [`sport/face-a-face.html`](sport/face-a-face.html) | Centre-ville contre Centre-ville : les loyers par nombre de chambres et ce qu'il reste de plus par an, puis la feuille de la personne seule logée dans ces deux quartiers (ici, Ottawa devant, le loyer y étant plus bas pour une chambre) | [premier écran](rendus/sport-face-a-face-premier-ecran-1440x900.png), [page](rendus/sport-face-a-face-1440.png), [mobile](rendus/sport-face-a-face-375.png) |
| D'où vient l'écart, plus explicite | [`sport/ecart.html`](sport/ecart.html) | Recommandation du 7 décembre 2026, le mainteneur trouvant le tableau du site difficile à lire : il mélange les charges et les aides, et cumule des « plus » et des « moins ». Les postes en deux blocs, **ce que vous recevez** (le salaire, les allocations : le côté qui donne le plus l'emporte) puis **ce que vous payez** (le côté qui coûte le moins l'emporte) ; dans chaque bloc, le curseur part du centre vers le montant de la ville où le poste vous laisse plus, « +2 844 $ » au bout, Ottawa à gauche et Gatineau à droite, le montant gagnant en blanc et l'autre en retrait ; en bas, ce qu'il vous reste, la barre et le total gagnant sur le volt. Le site n'additionne rien : chaque barre est l'effet du poste, celle du bas l'écart de l'API. Puis le tableau du site aujourd'hui, pour comparer. Écartées le même jour : le montant gagnant cerclé de volt avec « … de moins à payer » ou « … de plus reçus », des barres en miroir façon résumé de match sur un seul tableau, et les deux blocs avec un « + » dans la colonne de chaque ville (les encadrés jaunes chargeaient le tableau). Le navetteur ou la famille en garderie, au choix. Retenue par le mainteneur et portée dans le site par la tâche 5.32 | [premier écran](rendus/sport-ecart-premier-ecran-1440x900.png), [page](rendus/sport-ecart-1440.png), [mobile](rendus/sport-ecart-375.png) |

`sport/detail-data.js` tient les réponses réelles de l'API pour ces écrans (relevées le 7 décembre 2026, édition `21fb4b37`) : `GET /comparisons` du navetteur, de la famille en garderie et de la personne seule au Centre-ville des deux côtés (une fois par nombre de chambres, pour l'écart des loyers), `GET /comparisons/archetypes`, `GET /housing/neighbourhoods` et `GET /housing/cities`. `sport/screens.js` les met en forme comme le simulateur : postes triés par effet, « les lignes qui comptent » d'une trace (ses totaux et sa dernière ligne au-delà de dix), noms des formulaires de `web/src/i18n/fr.json`. Il ne calcule rien.

Ce que ces écrans proposent de changer, à valider :

1. **La trésorerie en trois étapes** : l'impôt retenu sur la paie, le solde de la déclaration fédérale, celui du Québec avec sa date. Le tableau complet, les notes et les sources sont repliés en dessous.
2. **Les onglets du détail** sont soulignés, pas remplis : le vert reste au solde à payer et à « Il vous reste ».
3. **Les paires de quartiers en affiches de match** : sous chaque nom, le loyer d'une chambre, sans désigner de gagnant ; c'est la page de la paire qui le fait, avec l'effet que sert l'API.
4. **Les textes raccourcis** : le chapeau des quartiers (« Les loyers de la SCHL, des deux côtés. »), la note des paires (« Paires choisies par le site, pas des données citées. »), le libellé « Toutes les lignes (41 et 43) » et le bouton « Ouvrir dans le simulateur » de la paire, pour tenir sur un téléphone.
5. **La liste d'attente avant les hypothèses**, pour que la page finisse sur le calcul.

Ce que le contrôle de Hallmark relève encore, sans que ce soit à corriger : les tirets « – » sont dans les vrais titres de sources (« Ottawa – Loyer moyen… »), servis par l'API ; et le compte des mots par écran inclut le texte des blocs repliés (Chrome leur donne une taille même fermés), d'où plusieurs centaines de mots comptés sur les écrans du calcul.

## Les chiffres

`data.js` tient les réponses réelles de `GET /comparisons` des huit foyers types (`api.ottawavsgatineau.com`, édition `21fb4b37`, relevées le 7 décembre 2026), réduites aux champs affichés. `lib.js` ne fait que les mettre en forme (formats canadiens) et les trier : aucun montant n'est calculé ni inventé. Les comptes de postes par niveau de confiance sont comptés sur ces réponses.

## Les pistes

| Piste | Matière | Ce qui la rend vivante | Rendus |
|---|---|---|---|
| [Riso](riso/index.html), deux encres | Papier crème, encre bleue pour Ottawa et tout le texte, rose fluo pour Gatineau, violet là où elles se croisent ; Cabinet Grotesk sur Literata, grain d'impression | Les deux montants imprimés l'un sur l'autre : la part commune sort violette, l'écart est l'encre seule. Une bande bleue pleine, un rail des treize points | [premier écran](rendus/riso-premier-ecran-1440x900.png), [page](rendus/riso-1440.png), [mobile](rendus/riso-375.png) |
| [Sport](sport/index.html), le match | Papier froid presque blanc, encre bleu nuit, Saira Condensed en capitales, chiffres en JetBrains Mono, un seul vert volt | Un tableau d'affichage géant (par an ou par mois), le côté en tête sur le volt ; le classement des huit foyers ; les postes sur une bande sombre | [premier écran](rendus/sport-premier-ecran-1440x900.png), [page](rendus/sport-1440.png), [mobile](rendus/sport-375.png) |
| [Hedgerow](hedgerow/index.html), vert profond | Fond vert feuille, encre crème, Prata sur Manrope, un chartreuse | Les trois chiffres en étiquette au-dessus du titre ; une bande crème où l'on choisit son foyer ; les postes en guide de terrain, l'éditeur de chaque source sous son nom | [premier écran](rendus/hedgerow-premier-ecran-1440x900.png), [page](rendus/hedgerow-1440.png), [mobile](rendus/hedgerow-375.png) |

Hallmark a tiré Studio, Hedgerow et Solstice. Studio (un papier d'épreuve gris clair) a été écarté parce qu'il refait le gris qu'on veut quitter, Solstice (crème, empattements, vermillon) parce qu'il reste dans le registre éditorial actuel. Riso et Sport ont été choisis à la main : Riso parce que deux encres disent deux villes, Sport parce que le « vs » du nom se lit comme un match.

## Ce que les maquettes changent au texte

Le titre « Ce qu'il vous reste à Ottawa et à Gatineau » (décision 2 de la maquette) est gardé. La phrase sous le titre est raccourcie à douze mots (« Poste par poste, des deux côtés de la rivière, chaque chiffre sourcé. » et ses variantes), et les définitions des trois niveaux de confiance sont résumées en une ligne chacune ; la page Méthode et sources garde le texte complet.

## Ce qu'il manque

Aucune photographie : la bibliothèque de Hallmark n'a ni Ottawa, ni Gatineau, ni la rivière, et une photo d'une autre ville présentée comme celle-ci tromperait. Hedgerow en profiterait le plus : une vraie photo de la rivière des Outaouais ou du parc de la Gatineau, prise par le mainteneur ou sous licence libre, irait dans le héros ou au-dessus de l'au-delà de l'argent.
