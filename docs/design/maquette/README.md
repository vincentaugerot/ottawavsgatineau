# Maquette du site : accueil et résultat

Statut : première maquette, faite le 25 novembre 2026 avec le skill Hallmark, pour anticiper le front de la phase 4 (`web/`, Astro). C'est une proposition sur laquelle le mainteneur itère, pas une décision : la spec ([`../../product/spec.md`](../../product/spec.md)) reste la source de vérité produit, et une maquette qui la contredit a tort.

- Canevas Claude où l'on itère (privé au mainteneur) : <https://claude.ai/artifact/3xgYYWiHdRhiUCssABtS1G>. La version de ce dossier est la même page en HTML statique, lisible sans le canevas.
- Ouvrir `index.html` dans un navigateur (les polices viennent de Google Fonts). Rendus : [`rendus/premier-ecran-1440x900.png`](rendus/premier-ecran-1440x900.png), [`rendus/accueil-1440.png`](rendus/accueil-1440.png), [`rendus/accueil-375.png`](rendus/accueil-375.png).

## Ce que montre la page

La page d'accueil de la spec (section 5) : le simulateur et son résultat sur la même page.

1. Une bande en haut avec la mention d'indépendance exigée sur chaque page (spec, section 6), puis la barre de navigation.
2. Le simulateur : adultes (« Un couple » grisé jusqu'à la phase 2) et revenu d'emploi brut. La maquette ne propose que les cinq revenus des cas de référence ; le site acceptera un montant libre.
3. La feuille de résultat, l'élément central : ce qu'il reste par an et par mois de chaque côté, l'écart en magenta, puis le tableau des postes (montant à Ottawa, à Gatineau, écart Gatineau moins Ottawa, niveau de confiance). Les postes pas encore calculés sont affichés sans montant, avec leur phase.
4. Le détail d'un poste : la trace du calcul, onglet Ottawa ou Gatineau, avec la ligne de formulaire de chaque montant (T1, ON428, TP-1) ; « Voir les 41 lignes » affiche la trace complète.
5. Les sources du poste, regroupées par éditeur, avec la grille de confiance (autorité, interprétation, vérification).
6. La liste d'attente du rapport détaillé (courriel, langue, consentement non coché), qui n'envoie rien.
7. « Au-delà de l'argent », puis le pied de page : date du calcul, édition et empreinte des données, « Estimation, pas un avis fiscal ».

## Les chiffres

`data.js` est la réponse réelle de `GET /comparisons?year=2026&income=<revenu>` pour les cinq revenus (30 000 $, 55 000 $, 85 000 $, 125 000 $ et 250 000 $), relevée le 25 novembre 2026 sur l'édition `d451c943`, réduite aux champs que la page affiche. Aucun chiffre n'est inventé. Les noms d'éditeurs et les titres des sources viennent de la même réponse. Si les données changent, la maquette ne suit pas : c'est une photo, pas un client de l'API.

## Le système visuel

Thème Hallmark « Almanac », ton éditorial (registre d'un ouvrage de référence) :

- `tokens.css` : couleurs (OKLCH), polices, espacements, tailles. Fond ardoise, encre bleu-noir, un seul accent magenta gardé sous 5 % de l'écran (le bouton principal, l'écart, les soulignés de liens).
- Polices : Hanken Grotesk pour les titres, Newsreader pour le texte, IBM Plex Mono pour les chiffres seulement (`tabular-nums`, alignés à droite).
- Pas de cartes ni d'ombres : deux épaisseurs de filet (1 px et 2 px) et une feuille plus claire (`--color-sheet`) pour ce qui vient du produit (résultat, trace, sources).
- `base.css` : les règles de base de Hallmark (focus visible, débordement, mouvement réduit). `page.css` : la page, avec en tête le tampon Hallmark (choix, exceptions notées).
- Mobile : sous 40rem, les tableaux passent en blocs empilés (libellé, puis Ottawa, Gatineau, écart).

## Questions tranchées

Décisions du mainteneur du 2026-11-27, à la validation de la phase 4 (« Avant de créer les tâches » de sa section de [`../../product/roadmap.md`](../../product/roadmap.md)) :

1. Les postes pas encore calculés : la question n'a plus d'objet, tous les postes sont calculés depuis la phase 3. Le résultat n'affiche que les postes qui s'appliquent au foyer, et une ligne « Non compté » nomme les autres et pourquoi (« Auto : aucune déclarée »).
2. Le titre nomme les deux villes : « Ce qu'il vous reste à Ottawa et à Gatineau ».
3. Le revenu est un champ libre ; les cinq revenus des cas de référence restent en suggestions.
4. Les écrans suivants : le formulaire complet du simulateur (un ou deux adultes et leur lieu de travail, les enfants et leur garde, le logement, les autos, le transport en commun et le télétravail), mobile d'abord, au début de la tâche 4.6 ; une page de foyer type au début de 4.7 ; une page de quartier et d'une paire de quartiers voisins au début de 4.8. Chacun dans ce dossier, sur ce système visuel et avec de vraies réponses de l'API, validé par le mainteneur avant la suite de sa tâche ; sa décision s'écrit ici. La page Méthode et sources reprend ce système sans maquette.

## Pour l'agent de la phase 4

Partir de cette maquette pour le front, sauf décision contraire du mainteneur notée ici : reprendre `tokens.css` comme jeu de variables du site, la structure de la feuille de résultat et le détail d'un poste, et les champs de l'API qu'ils lisent (`remaining`, `monthlyRemaining`, `lines[].confidence.level`, `lines[].trace`, `lines[].sources`, `edition`). Ne pas copier `data.js` : le site lit l'API au build ou dans le navigateur.

## Le simulateur complet (tâche 4.6)

Statut : maquette faite le 27 novembre 2026, au début de la tâche 4.6, validée par le mainteneur le 27 novembre 2026 avec toutes les recommandations ci-dessous (« Décision du mainteneur »).

- Ouvrir `simulateur.html` (servi par un serveur local, par exemple `python3 -m http.server` dans ce dossier, pour que l'adresse porte la requête). Styles : `page.css` puis `simulateur.css`, sur `tokens.css` ; script : `simulateur.js`.
- Rendus : [`rendus/simulateur-375.png`](rendus/simulateur-375.png) et [`rendus/simulateur-1440.png`](rendus/simulateur-1440.png) (le foyer par défaut, « Personne seule »), [`rendus/simulateur-premier-ecran-1440x900.png`](rendus/simulateur-premier-ecran-1440x900.png), [`rendus/simulateur-famille-375.png`](rendus/simulateur-famille-375.png) (un couple, deux enfants en garde, deux autos), [`rendus/simulateur-navetteur-1440.png`](rendus/simulateur-navetteur-1440.png) (le détail des impôts et la trésorerie du navetteur), [`rendus/simulateur-400-375.png`](rendus/simulateur-400-375.png) (un 400 de l'API, par champ).
- Les chiffres : `simulateur-data.js` tient les réponses réelles de `GET /comparisons/archetypes?year=2026`, `GET /housing/neighbourhoods?year=2026`, `GET /comparisons` de chacun des cinq foyers types et un 400, relevées le 27 novembre 2026 sur l'édition `bef07c6e`, entières. Aucun chiffre n'est inventé. Une requête qui n'est pas relevée affiche « Maquette : cette requête n'a pas été relevée » ; le site l'enverra à l'API depuis le navigateur.

### Ce que montre la page

1. **Mobile d'abord** : le formulaire, puis le résultat dessous. À partir de 1 200 px, le formulaire à gauche (4 colonnes sur 12), le résultat, le détail et la trésorerie à droite (8 sur 12).
2. **Partir d'un foyer type** : les cinq foyers types de l'API, en boutons ; chacun remplit le formulaire avec sa requête et affiche sa réponse. Le foyer par défaut, sans requête dans l'adresse, est le premier (« Personne seule »).
3. **Le formulaire**, en quatre groupes numérotés :
   - les adultes : une personne ou un couple ; pour chacun, le revenu d'emploi brut (un champ libre), le lieu de travail (« Du côté où j'habite », c'est-à-dire sans `workplace`, « À Ottawa », « À Gatineau »), et, seulement avec un lieu de travail, « Va au bureau en transport en commun » puis les jours de télétravail (0 à 5) ;
   - les enfants : « Ajouter un enfant » (dix au plus), l'âge au 31 décembre ; de 0 à 5 ans, « En service de garde », puis les jours par semaine (1 à 5), la place subventionnée ou non, et le tarif journalier d'une place qui ne l'est pas ;
   - le logement : « Pas de loyer compté » ou un nombre de chambres, puis un quartier de chaque côté parmi ceux qui publient ce nombre de chambres (`GET /housing/neighbourhoods`), « La moyenne de la ville » par défaut, et « Chauffage compris dans le loyer » ;
   - les autos : aucune, une ou deux, chacune avec son kilométrage annuel.
4. **L'adresse** : la requête de `GET /comparisons`, paramètre pour paramètre, dans l'ordre de `QueryOf` (celui des requêtes des foyers types) ; « Le lien de ce foyer » la montre avec un bouton « Copier ». Une adresse ouverte remplit le formulaire (aller et retour : la requête d'un foyer type relue puis réécrite est la même chaîne).
5. **Un 400** : un encadré en tête du formulaire (« La comparaison n'a pas pu se faire », un lien vers chaque champ), qui prend le focus, et le message de l'API sous son champ (`child[0]` sous l'enfant 1, `car[0]` sous l'auto 1), le champ marqué en rouge ; le résultat précédent reste, grisé.
6. **La feuille de résultat**, celle de la première maquette : le nom du foyer type (ou « Votre foyer »), le foyer relu dans la réponse (`adults`, `children`, `dwelling`, `cars`), ce qu'il reste par an et par mois de chaque côté, la phrase de l'écart, puis le revenu brut et les postes du plus gros écart au plus petit (en valeur absolue), chacun avec son sens (« Payé », « Reçu »), ses montants, son écart et son niveau de confiance, puis « Il vous reste ». Une ligne « Non compté » nomme les postes absents et pourquoi (« Auto (aucune déclarée) »).
7. **Le détail d'un poste** : un clic sur un poste l'ouvre sous la feuille (le plus gros écart par défaut) : son sens et son niveau, sa trace dans un onglet par côté, groupée par adulte (« Adulte 1 », « Adulte 2 », « Le foyer ») ; au-delà de dix lignes, les lignes `total` d'abord et « Voir toutes les lignes (96 à Ottawa, 94 à Gatineau) ». Puis ses hypothèses et ses sources (l'autorité, l'éditeur, le titre et son lien), avec la date la plus ancienne du poste.
8. **La trésorerie**, à part, pour chaque adulte qui travaille de l'autre côté : sa trace (retenues, transferts, acomptes, soldes), ses échéances, ses notes repliées, son niveau et ses sources. « Elle change le moment où l'argent sort, jamais ce qu'il vous reste. »
9. **Les hypothèses** de la réponse, repliées, puis l'édition (« Données de l'édition 2026, empreinte bef07c6e. Niveaux de confiance au 27 novembre 2026. »), reprise au pied de page.

### Questions pour le mainteneur

Ce que la page demande et que l'API ne donne pas aujourd'hui. La règle de la tâche : un tel champ s'ajoute par une tâche de l'API, jamais par un calcul du site.

1. **Les messages des 400 sont en anglais** (« The daily rate of a place must be... ») sur un site en français, et `income=abc` répond un 400 sans corps (l'échec de lecture d'ASP.NET avant le validateur), donc sans champ à marquer. Proposition : une tâche de l'API qui écrit ses messages de validation en français (l'anglais avec le site anglais), et un 400 par paramètre pour un nombre illisible. Sinon, le site affiche sous le champ un texte à lui, sans chiffre (« Vérifiez ce montant »), et le message de l'API tel quel.
2. **Le nom des formulaires** : la trace donne un code (`t1-schedule-8`, `on428-a`, `tp1015f`), la maquette affiche « T1 annexe 8 ». Ces noms ont des chiffres, que les textes du site refusent (test de 4.5). Proposition : une section des textes du site pour les noms de formulaires, seule exception au test des chiffres (ce sont des noms, pas des montants), et un test qui exige un nom pour chaque code des réponses des foyers types. Sinon, l'API sert le nom de chaque formulaire.
3. **Les hypothèses d'un poste** : `assumptions` est une liste de la réponse, sans lien vers ses postes. La maquette les relie par le préfixe de leur `id` (`housing.rent` au loyer, `benefits.` aux allocations), une table que le site écrirait et qui casserait sans bruit au prochain identifiant. Proposition : l'API dit, sur chaque hypothèse, les postes qu'elle touche (ou sur chaque poste, ses hypothèses).
4. **Les sources « avec leur date et leur grille »** : `lines[].sources` donne l'éditeur, le titre, l'adresse et l'autorité ; la date est celle du poste (`confidence.oldestRecordedOn`), et ni l'interprétation ni la vérification de chaque citation ne sont dans la réponse. Proposition : l'API sert, pour chaque poste, ses citations (source, date de relevé, interprétation, vérification, niveau). Sinon, la v1 affiche l'autorité de chaque source et la date du poste, et la grille complète vit sur la page Méthode et sources (4.10).
5. **Les cinq revenus en suggestions** (décision 3 ci-dessus) : l'API ne les sert pas, et le site n'écrit aucun montant. La maquette les remplace par les boutons des foyers types, dont la requête vient de l'API. À confirmer, ou une tâche de l'API qui les sert.
6. **Des choix de forme à valider** : le foyer par défaut (« Personne seule ») ; le formulaire à gauche et le résultat à droite sur grand écran ; le détail d'un poste sous la feuille plutôt que déplié dans le tableau ; la garde proposée seulement de 0 à 5 ans (la règle de l'API) ; l'écart d'un poste reçu, affiché tel que l'API le donne (Gatineau moins Ottawa), avec la note qui le dit.

Recommandation : une tâche de l'API, avant la suite de 4.6, pour les questions 1, 3 et 4 (des champs plats et facultatifs, les réponses existantes identiques sinon) ; la question 2 dans les textes du site ; la question 5 par les foyers types.

### Décision du mainteneur

Le 27 novembre 2026, le mainteneur valide la maquette et retient toutes les recommandations :

1. Les questions 1, 3 et 4 passent par une tâche de l'API, avant la suite de 4.6 : la tâche 4.6a de la feuille de route (les messages des 400 de `GET /comparisons` en français, un 400 par champ pour un paramètre illisible, les postes de chaque hypothèse, les citations de chaque source d'un poste).
2. Les noms des formulaires vont dans les textes du site, seule exception au test des chiffres, avec un test qui exige un nom pour chaque code des réponses des foyers types.
3. Les cinq revenus en suggestions sont remplacés par les boutons des foyers types, dont la requête vient de l'API (la décision 3 de « Questions tranchées » est corrigée d'autant).
4. Les choix de forme de la question 6 sont retenus tels que la maquette les montre : « Personne seule » par défaut, le formulaire à gauche et le résultat à droite sur grand écran, le détail d'un poste sous la feuille, la garde de 0 à 5 ans, l'écart d'un poste reçu tel que l'API le donne.

## La page d'un foyer type (tâche 4.7)

Statut : maquette faite le 27 novembre 2026, au début de la tâche 4.7, validée par le mainteneur le 27 novembre 2026 avec toutes les recommandations ci-dessous (« Décision du mainteneur »).

- Ouvrir `foyer-type.html` (le foyer type `famille-garderie`) et `foyers-types.html` (la page qui liste les foyers types). Styles : `foyer-type.css`, les styles du site construit (`web/src/styles/layout.css`, `simulator.css` et `archetypes.css`, eux-mêmes repris de `tokens.css`, `page.css` et `simulateur.css`), sans leurs polices, qui viennent ici de Google Fonts.
- Rendus : [`rendus/foyer-type-premier-ecran-1440x900.png`](rendus/foyer-type-premier-ecran-1440x900.png), [`rendus/foyer-type-1440.png`](rendus/foyer-type-1440.png), [`rendus/foyer-type-375.png`](rendus/foyer-type-375.png), [`rendus/foyers-types-1440.png`](rendus/foyers-types-1440.png), [`rendus/foyers-types-375.png`](rendus/foyers-types-375.png).
- Les chiffres : ces deux pages sont celles que `web/` construit sur l'API du commit (`GET /comparisons/archetypes?year=2026`, `GET /housing/neighbourhoods?year=2026`, puis `GET /comparisons` de chaque foyer type), relevées le 27 novembre 2026 sur l'édition `bef07c6e`, ses liens internes ramenés aux fichiers de ce dossier. Aucun chiffre n'est écrit à la main. Le lien « Ouvrir ce foyer dans le simulateur » mène à `simulateur.html` avec la requête du foyer.

### Ce que montre la page

1. **La bannière** : « Tous les foyers types » (retour à la liste), le nom du foyer type et sa description, servis par `GET /comparisons/archetypes`, puis le bouton « Ouvrir ce foyer dans le simulateur », qui mène à `/fr/?<query>`, la requête du foyer telle que l'API l'écrit.
2. **La feuille de résultat**, celle du simulateur : le foyer relu dans la réponse, ce qu'il reste par an et par mois de chaque côté, la phrase de l'écart, les postes du plus gros écart au plus petit avec leur sens, leurs montants, leur écart et leur niveau. Son titre est celui de l'accueil (« Ce qu'il vous reste à Ottawa et à Gatineau »), le nom du foyer étant déjà le titre de la page. Chaque poste est un lien vers son détail.
3. **Le détail de chaque poste**, sans îlot : un bloc replié par poste, dans l'ordre de la feuille, son résumé disant son sens, son écart et son niveau ; le premier (le plus gros écart) ouvert. Dedans, la trace des deux côtés, côte à côte à partir de 60rem (l'une sous l'autre sur mobile), les lignes qui comptent d'abord pour une trace de plus de dix lignes, puis « Voir toutes les lignes (96 à Ottawa, 94 à Gatineau) » ; les hypothèses du poste (`assumptions[].lines`) et ses sources avec les valeurs lues de chacune, comme au simulateur. Un lien de la feuille ouvre son bloc (un script de quelques lignes, la seule ligne de JavaScript de la page).
4. **La trésorerie**, à part, pour un foyer dont un adulte travaille de l'autre côté (le navetteur, le cas inverse) ; aucune pour cette famille.
5. **Les cas de référence qui le vérifient** : le cas d'Ottawa et celui de Gatineau, leur identifiant, et « Lire la feuille du cas », qui mène à `docs/reference-cases/<année>/<cas>.md` dans le dépôt GitHub (l'adresse que les sources D des méthodes citent déjà).
6. **Les hypothèses** de la réponse, repliées, et l'édition ; puis **les autres foyers types**, chacun avec son nom et sa description.
7. **La page qui les liste** (`/fr/foyers-types/`) : le titre, une phrase, puis un tableau des foyers types dans l'ordre de l'API, chacun avec son nom (le lien vers sa page), sa description, ce qu'il lui reste par an à Ottawa et à Gatineau (dollars entiers) et l'écart. Sur mobile, les blocs empilés de la feuille.
8. **Le référencement** : le titre d'une page de foyer type est « <nom> : ce qu'il reste à Ottawa et à Gatineau », sa description « <nom> : il reste <montant> par an à Ottawa et <montant> à Gatineau. Chaque poste avec son calcul, sa source et son niveau de confiance. », les montants de la réponse de l'API au build. « Foyers types » entre dans la navigation.

### Questions pour le mainteneur

1. **Le détail sans îlot** : la page n'a pas le simulateur, donc pas ses onglets ni son détail redessiné ; chaque poste y est un bloc replié (`<details>`), les deux côtés côte à côte, le premier ouvert. Sinon : tous repliés ; ou l'îlot du simulateur sur ces pages aussi (plus de JavaScript, la spec en veut très peu hors du simulateur). Recommandation : les blocs repliés, le premier ouvert.
2. **Le poids des valeurs lues** : la page `famille-garderie` pèse 346 ko (42 ko compressée), dont 221 ko pour les valeurs lues de chaque source (452 citations) et 48 ko pour les traces complètes. Les autres foyers : de 236 à 313 ko. Sinon : les sources sans leurs valeurs lues (autorité, éditeur, document), les valeurs au simulateur par le bouton. Recommandation : les garder, comme au simulateur (la tâche le demande), et fixer le budget en 4.12.
3. **Les feuilles des cas** : un lien vers le dépôt GitHub, qui doit donc être public au lancement. Sinon : l'identifiant seul, sans lien, la page Méthode et sources (4.10) expliquant les cas. Recommandation : le lien.
4. **Le titre de la feuille** : « Ce qu'il vous reste à Ottawa et à Gatineau », et « Il vous reste » de chaque côté, les textes du simulateur (le lecteur se met à la place du foyer). Sinon : « Ce qu'il reste à ce foyer », des textes propres à ces pages. Recommandation : les textes du simulateur.
5. **La liste** : ce qu'il reste à chaque foyer et l'écart, sans les postes, dans l'ordre de l'API. À confirmer.
6. **L'anglais** : `/en/household-types/` et `/en/household-types/<code>/` existent avec la mise en page seule et `noindex`, comme `/en/`, jusqu'après le lancement.

### Décision du mainteneur

Le 27 novembre 2026, le mainteneur valide la maquette et retient toutes les recommandations :

1. Le détail de chaque poste en blocs repliés, sans îlot, le premier (le plus gros écart) ouvert.
2. Les valeurs lues de chaque source restent sur la page, comme au simulateur ; la tâche 4.12 fixe le budget de poids.
3. Chaque cas de référence mène à sa feuille dans le dépôt GitHub, public au lancement.
4. La feuille reprend les textes du simulateur (« Ce qu'il vous reste à Ottawa et à Gatineau », « Il vous reste »).
5. La liste montre ce qu'il reste à chaque foyer de chaque côté et l'écart, dans l'ordre de l'API.
6. L'anglais : `/en/household-types/` et une page par foyer type, la mise en page seule et `noindex`, jusqu'après le lancement.

## Les pages des quartiers (tâche 4.8)

Statut : maquette faite le 27 novembre 2026, au début de la tâche 4.8, avec la vérification des paires de quartiers voisins ([`../../research/quartiers-voisins.md`](../../research/quartiers-voisins.md)), validée par le mainteneur le 27 novembre 2026 avec toutes les recommandations ci-dessous (« Décision du mainteneur »).

- Ouvrir `quartier.html` (le Centre-ville d'Ottawa), `quartiers-face-a-face.html` (les deux centres-villes) et `quartiers.html` (la page qui liste les quartiers et les paires). Styles : `quartier.css`, les styles du site construit (`web/src/styles/layout.css`, `simulator.css`, `archetypes.css` et le nouveau `neighbourhoods.css`), sans leurs polices, qui viennent ici de Google Fonts.
- Rendus : [`rendus/quartier-premier-ecran-1440x900.png`](rendus/quartier-premier-ecran-1440x900.png), [`rendus/quartier-1440.png`](rendus/quartier-1440.png), [`rendus/quartier-375.png`](rendus/quartier-375.png), [`rendus/quartiers-face-a-face-1440.png`](rendus/quartiers-face-a-face-1440.png), [`rendus/quartiers-face-a-face-375.png`](rendus/quartiers-face-a-face-375.png), [`rendus/quartiers-1440.png`](rendus/quartiers-1440.png), [`rendus/quartiers-375.png`](rendus/quartiers-375.png).
- Les chiffres : ces pages sont celles que `web/` construit sur l'API de la tâche en cours (`GET /housing/neighbourhoods?year=2026`, qui sert désormais les loyers de chaque quartier et le quartier d'en face, `GET /housing/cities?year=2026`, nouveau, la moyenne de chaque ville, `GET /comparisons/archetypes`, puis `GET /comparisons` du foyer de chaque page), relevées le 27 novembre 2026 sur l'édition `bef07c6e`, leurs liens internes ramenés aux fichiers de ce dossier (les autres pages des quartiers, absentes ici, mènent à `#`). Aucun chiffre n'est écrit à la main.

### Ce que montrent les pages

1. **La page d'un quartier** (`/fr/quartiers/<ville>/<code>/`, une par quartier que sert l'API, 25 à Ottawa et 9 à Gatineau) : le fil (« Tous les quartiers / Ottawa, la moyenne de la ville »), le nom du quartier, puis le bouton « Ouvrir ce quartier dans le simulateur ».
   - **Les loyers** : un tableau des quatre nombres de chambres, chacun avec son loyer mensuel, sa cote de la SCHL (la lettre et son sens), sa confiance, et la moyenne de la ville en dernière colonne ; « Non publié » où la SCHL ne le publie pas, avec une phrase qui dit pourquoi et que le simulateur ne l'estime pas.
   - **Ce que mesure la SCHL** : les hypothèses de l'API sur la ligne « Loyer » (`assumptions[].lines` contient `rent`), telles quelles ; le sens des quatre cotes ; les sources des loyers avec leurs valeurs lues, comme au simulateur.
   - **Le foyer de la page**, dit en une phrase : le foyer type d'une personne seule dont l'employeur est dans la ville et qui y va en transport en commun (`navetteur` pour Ottawa, `cas-inverse` pour Gatineau, servis par `GET /comparisons/archetypes`), logé dans ce quartier, avec son nombre de chambres (une chambre) quand la SCHL le publie là, le premier publié sinon.
   - **L'électricité et le chauffage** : la ligne « Électricité et chauffage » de `GET /comparisons` de ce côté, chauffage compris dans le loyer et non compris, côte à côte, chacune avec son montant par an, sa confiance et son calcul replié (trace, hypothèses, sources). La phrase d'introduction dit que le montant est le même dans toute la ville, quel que soit le quartier : la consommation est celle de l'appartement moyen de la province.
   - **Le transport en commun** : la ligne « Transport en commun » du même foyer, du réseau de la ville (OC Transpo ou STO), le même dans toute la ville.
   - **En face, de l'autre côté de la rivière** (seulement pour un quartier d'une paire) : le quartier d'en face, le lien vers la page de la paire et la phrase qui dit que la paire est un choix éditorial, jamais une donnée citée.
   - **Les autres quartiers de la ville**, puis l'édition.
2. **La page de la moyenne d'une ville** (`/fr/quartiers/ottawa/`, `/fr/quartiers/gatineau/`) : la même page, les loyers de la ville seuls (sans colonne de moyenne), le foyer logé « moyenne de la ville », puis le tableau de ses quartiers et de leurs loyers.
3. **La page d'une paire** (`/fr/quartiers/face-a-face/ottawa-<code>-gatineau-<code>/`) : le nom des deux quartiers, la phrase éditoriale en encadré, puis un tableau des loyers des deux quartiers par nombre de chambres, chacun avec sa cote et sa confiance, et l'écart par an du poste « Loyer » que `GET /comparisons` calcule pour chaque nombre de chambres que les deux publient (dollars entiers). Puis le premier foyer type (`personne-seule`, celui de l'accueil) logé dans ces deux quartiers : la feuille du simulateur et le détail de chaque poste replié, comme sur la page d'un foyer type (tâche 4.7), ses hypothèses, et les liens vers les pages des deux quartiers.
4. **La page qui les liste** (`/fr/quartiers/`) : les paires d'abord, chacune un lien, avec la phrase éditoriale ; puis, pour chaque ville, un tableau de la moyenne et de ses quartiers, une colonne par nombre de chambres, chaque loyer avec la lettre de sa cote, un point où il n'est pas publié. « Quartiers » entre dans la navigation.
5. **Le référencement** : « <quartier>, <ville> : loyer, électricité et transport », « <ville>, la moyenne de la ville : ... », « <quartier> à Ottawa, <quartier> à Gatineau : les quartiers face à face », et une description sans chiffre ; l'anglais (`/en/neighbourhoods/...`, `face-to-face`) avec la mise en page seule et `noindex`, comme les pages des foyers types.

### Questions pour le mainteneur

1. **Les paires** : deux des quatre paires de la tâche ne tiennent pas sur la carte des quartiers de la SCHL ([`quartiers-voisins.md`](../../research/quartiers-voisins.md), avec la carte). `westboroNord` / `lacDeschenes` : Lac-Deschênes fait face à Kanata, Bayshore et Britannia, Westboro Nord à Lac-des-Fées/Mont-Bleu/Hautes-Plaines. `basseVille` / `riviereGatineau` : la Basse-ville ne fait face qu'au Centre-ville de Gatineau, Rivière-Gatineau qu'à New Edinburgh/Manor Park/Rockcliffe Park. Proposé à la place : `westboroNord` / `lacDesFees` et `newEdinburgh` / `riviereGatineau`, chacune réciproque et en contact sur la limite provinciale. Les pages de la maquette sont construites avec ces deux propositions (l'API les sert déjà) ; rien n'est commité côté API avant la décision.
2. **Le foyer d'un quartier** : le foyer type `navetteur` (Ottawa) ou `cas-inverse` (Gatineau), le seul d'un adulte qui va au travail en transport en commun, pour que la page ait son poste « Transport en commun ». Sinon : `personne-seule` sans transport (la section du transport disparaît). Recommandation : `navetteur` et `cas-inverse`.
3. **Chauffage compris et non compris côte à côte** : les deux montants de l'électricité et du chauffage, chacun avec son calcul replié. Sinon : un seul, celui du foyer type (chauffage compris), l'autre au simulateur. Recommandation : les deux, la tâche le demande.
4. **La page d'une paire** : le tableau des loyers avec l'écart par an, puis la feuille complète du foyer `personne-seule` dans les deux quartiers (237 ko, 28 ko compressée, pour les valeurs lues des sources de chaque poste). Sinon : le tableau des loyers seul et le lien vers le simulateur. Recommandation : la feuille complète, comme pour un foyer type.
5. **L'API** : chaque loyer d'un quartier (`NeighbourhoodDto.rents`) porte son nombre de chambres, son loyer mensuel, sa cote, sa confiance et sa source avec ses citations, la forme des sources d'une ligne de `GET /comparisons` ; la moyenne de chaque ville est une nouvelle liste, `GET /housing/cities?year=` (une tranche `hardslice-query --result computed-many`), plutôt qu'un faux quartier dans la liste existante ; le quartier d'en face est un champ optionnel `across`, absent hors d'une paire. Sinon : la paire dans un champ à part, ou servie par sa propre route. Recommandation : `across`.
6. **Les adresses** : `/fr/quartiers/<ville>/<code>/` (le code de l'API) et `/fr/quartiers/face-a-face/ottawa-<code>-gatineau-<code>/`. À confirmer.

### Décision du mainteneur

Le 27 novembre 2026, le mainteneur valide la maquette et retient toutes les recommandations :

1. Les paires : `centreVille` / `centreVille`, `westboroNord` / `lacDesFees`, `newEdinburgh` / `riviereGatineau` et `orleansEst` / `massonAngers`, les deux du milieu à la place de `westboroNord` / `lacDeschenes` et `basseVille` / `riviereGatineau`, qui ne tiennent pas sur la carte de la SCHL.
2. Le foyer d'un quartier : `navetteur` à Ottawa, `cas-inverse` à Gatineau, pour le poste « Transport en commun ».
3. L'électricité et le chauffage, chauffage compris et non compris, côte à côte, chacun avec son calcul replié.
4. La page d'une paire : le tableau des loyers avec l'écart par an, puis la feuille complète du foyer `personne-seule` dans les deux quartiers.
5. L'API : `NeighbourhoodDto.rents`, `GET /housing/cities` pour la moyenne de chaque ville, le champ optionnel `across` pour le quartier d'en face.
6. Les adresses `/fr/quartiers/<ville>/<code>/` et `/fr/quartiers/face-a-face/ottawa-<code>-gatineau-<code>/`.

## Le propriétaire dans le simulateur (tâche 5.21)

Statut : maquette faite le 30 novembre 2026, au début de la tâche 5.21, en attente de la décision du mainteneur.

- Ouvrir `simulateur-proprietaire.html` : la page d'accueil que `web/` construit sur l'API du commit, une fois l'îlot dessiné pour le foyer `year=2026&income=55000&workplace=ottawa&ottawaHomePrice=400000&gatineauHomePrice=500000&firstHome=true` (la personne seule des cas `ottawa-owner-single-55000` et `gatineau-owner-single-55000`), le poste « Impôt foncier et services municipaux » ouvert ; ses scripts retirés, c'est une photo. Styles : `simulateur-proprietaire.css`, ceux du site construit, sans leurs polices, qui viennent ici de Google Fonts.
- Rendus : [`rendus/simulateur-proprietaire-premier-ecran-1440x900.png`](rendus/simulateur-proprietaire-premier-ecran-1440x900.png), [`rendus/simulateur-proprietaire-1440.png`](rendus/simulateur-proprietaire-1440.png), [`rendus/simulateur-proprietaire-375.png`](rendus/simulateur-proprietaire-375.png) (la personne seule, premier achat), [`rendus/simulateur-proprietaire-famille-1440.png`](rendus/simulateur-proprietaire-famille-1440.png) (le foyer du mainteneur, 750 000 $ et 475 000 $, pas un premier achat), [`rendus/simulateur-proprietaire-400-375.png`](rendus/simulateur-proprietaire-400-375.png) (deux prix hors de leurs bornes, un 400 de l'API sous chaque champ). La bande d'en-tête collante apparaît au milieu des rendus pleine page : un effet de la capture, pas de la page.
- Les chiffres : les réponses de `GET /comparisons` de l'API de 5.20, relevées le 30 novembre 2026 sur l'édition `d144b718`. Aucun chiffre n'est écrit à la main.

### Ce que montre la page

1. **Le formulaire, groupe 3 « Le logement »** : un choix « Votre logement » en trois : « Non compté », « Locataire », « Propriétaire ».
   - « Locataire » montre le formulaire de 4.6 (le nombre de chambres, « Une chambre » choisi d'office comme les deux jours de télétravail, les quartiers, le chauffage) ; « Pas de loyer compté », qui était un des nombres de chambres, devient « Non compté » du choix.
   - « Propriétaire » montre le prix de la maison à Ottawa et à Gatineau, deux champs vides (aucun prix par défaut, décision de 5.17), une aide qui dit que l'hypothèque et l'assurance habitation ne sont pas comptées, puis la case « Premier achat d'un logement », non cochée, avec son aide.
   - Changer de choix efface les champs de l'autre : l'API refuse un loyer et une maison ensemble. Une adresse qui donne les deux montre les deux, pour son 400.
2. **L'adresse** : `ottawaHomePrice`, `gatineauHomePrice` et `firstHome` en dernier, dans l'ordre de `QueryOf`, écrits tels que saisis : un prix vide part à l'API, qui répond « Ce champ est vide : écrivez un nombre entier. » sous son champ.
3. **La feuille** : le foyer relu dans la réponse (« Une maison achetée 400 000 $ à Ottawa ou 500 000 $ à Gatineau, premier logement. »), puis le poste « Impôt foncier et services municipaux » parmi les autres, du plus gros écart au plus petit, et « Électricité et chauffage » d'une maison. « Non compté » ne nomme plus le loyer d'un propriétaire ; sans logement, il dit « Loyer ou impôt foncier (aucun logement déclaré) ».
4. **Le détail du poste** : sa trace par côté (valeur imposable, impôt municipal, scolaire, ordures, eau d'Ottawa), ses hypothèses (`home.*`, le CIOCEIF d'un propriétaire) et ses sources, comme tout poste.
5. **L'achat, à part**, sous la trésorerie et avant les hypothèses : son titre est le libellé de l'API (« Achat de la maison »), puis « Une seule fois, l'année de l'achat », ce que l'achat coûte de chaque côté en dollars entiers (comme « Il vous reste ») avec son niveau, une phrase pour un montant négatif (le remboursement et les crédits dépassent les droits), les deux traces côte à côte à partir de 60rem, puis ses hypothèses et ses sources repliées. Il ne change jamais ce qu'il reste, et le dit.

### Questions pour le mainteneur

1. **Le choix du logement** : les trois boutons « Non compté », « Locataire », « Propriétaire », le locataire avec une chambre d'office. Sinon : garder les nombres de chambres tels quels et ajouter une case « Je suis propriétaire » ; ou aucun nombre de chambres d'office, le 400 de l'API (qui liste les codes) demandant d'en choisir un. Recommandation : les trois boutons, une chambre d'office.
2. **L'achat à part** : sa section sous la trésorerie, ses deux montants en dollars entiers et ses traces côte à côte. Sinon : une ligne sous « Il vous reste » dans la feuille, séparée par un filet. Recommandation : la section à part, comme la trésorerie (décision de 5.17).
3. **Un foyer type propriétaire** : aucun des cinq foyers types n'est propriétaire. Or la page Méthode et sources nomme chaque poste par la réponse des foyers types (`checkPostes`) : sans foyer propriétaire, elle ne peut pas nommer « Impôt foncier et services municipaux » ni « Achat de la maison », et le simulateur n'a aucun bouton qui montre un propriétaire. Proposition : un sixième foyer type servi par `GET /comparisons/archetypes`, le foyer du mainteneur en propriétaire (les cas `ottawa-owner-family-120000-0` et `gatineau-owner-family-120000-0`, sa requête celle de `QueryOf`, son nom et sa description sans chiffre dans `ComparisonNames`, par exemple « Famille propriétaire »), fait dans 5.21 : son bouton, sa page `/fr/foyers-types/<code>/` avec l'achat à part, et les deux postes nommés sur la page de la méthode ; les réponses gardées des foyers types régénérées et nommées dans le « Résultat ». Sinon : pas de foyer type, et la page de la méthode demande la comparaison de chaque paire de cas des propriétaires, le site écrivant leur requête à partir des fichiers des cas (une seconde écriture de `QueryOf`, que 4.6 a voulu unique). Recommandation : le sixième foyer type.
4. **Un point au-delà de l'argent** : aucun point de `GET /sources/beyond-money` ne concerne un propriétaire (les loyers, l'auto, la garde, le transport des enfants...), et la tâche demande une hypothèse nouvelle qui mène à un point. Sinon : un point nouveau, par exemple l'assurance habitation ou les délais d'un achat, par une tâche de données (ses citations capturées), avant ou après le lancement. Recommandation : aucun lien dans 5.21, `assumptionPoints` inchangé et le « Résultat » le dit ; un point nouveau, s'il en faut un, par sa propre tâche.
5. **La méthode** (sans maquette, comme 4.10) : « Impôt foncier et services municipaux » et « Achat de la maison » deux postes de la page, chacun avec ses six cas, leurs feuilles et leurs oracles fixes ; l'achat rangé à part comme la trésorerie ; « Ce que le site ne couvre pas » nomme l'hypothèque et l'assurance habitation, plus les propriétaires. À confirmer.
6. **L'anglais** : les textes dans `en.json`, `/en/` toujours la mise en page seule et `noindex`, comme avant.

### Décision du mainteneur

Le 30 novembre 2026, le mainteneur valide la maquette et retient toutes les recommandations :

1. Le choix « Non compté », « Locataire », « Propriétaire », le locataire avec une chambre d'office.
2. L'achat dans sa section à part, sous la trésorerie, ses deux montants en dollars entiers et ses traces côte à côte.
3. Un sixième foyer type, le foyer du mainteneur en propriétaire (les cas `ottawa-owner-family-120000-0` et `gatineau-owner-family-120000-0`), servi par `GET /comparisons/archetypes` et fait dans 5.21 : son bouton au simulateur, sa page, et les deux postes du propriétaire nommés sur la page de la méthode.
4. Aucun lien nouveau dans `assumptionPoints` : aucun point au-delà de l'argent ne concerne un propriétaire ; un point nouveau, s'il en faut un, par sa propre tâche.
5. La méthode : « Impôt foncier et services municipaux » et « Achat de la maison », chacun avec ses cas, l'achat à part comme la trésorerie ; « Ce que le site ne couvre pas » nomme l'hypothèque et l'assurance habitation, plus les propriétaires.
6. L'anglais comme avant : les textes dans `en.json`, la mise en page seule et `noindex`.

## Le résultat, refondu (proposition du 2 décembre 2026)

Statut : proposition faite le 2 décembre 2026 à la demande du mainteneur, qui trouve le résultat actuel « tout en longueur, pas très compréhensible ». Pas encore validée : rien n'est changé dans `web/`.

- Ouvrir `resultat.html` (servi par un serveur local ; `?foyer=<code>` ou `#<code>` choisit le foyer type, `&poste=<id>` ouvre un poste). Styles : `resultat.css`, sur `tokens.css` et `base.css` ; script : `resultat.js`. Canevas Claude (privé au mainteneur) : <https://claude.ai/artifact/5iqaRkSDu2MLLH9f5z5fRt>.
- Rendus : [`rendus/resultat-premier-ecran-1440x900.png`](rendus/resultat-premier-ecran-1440x900.png), [`rendus/resultat-1440.png`](rendus/resultat-1440.png) (famille en garderie, impôts ouverts), [`rendus/resultat-proprietaire-1440.png`](rendus/resultat-proprietaire-1440.png), [`rendus/resultat-navetteur-1440.png`](rendus/resultat-navetteur-1440.png) (la trésorerie), [`rendus/resultat-375.png`](rendus/resultat-375.png), [`rendus/resultat-tiroir-1440x900.png`](rendus/resultat-tiroir-1440x900.png).
- Les chiffres : `resultat-data.js` tient les réponses réelles de `GET /comparisons` des six foyers types (édition `21fb4b37`, relevées le 2 décembre 2026), réduites aux champs que la page lit. Aucun chiffre n'est écrit à la main.

### Ce qui change, et pourquoi

1. **Le foyer en une phrase, le formulaire dans un panneau.** Une fois le résultat affiché, le formulaire n'occupe plus la colonne de gauche sur toute la hauteur : le foyer est relu en une phrase, avec les foyers types et « Modifier le foyer », qui ouvre le formulaire actuel dans un panneau latéral, ses quatre groupes repliés avec leur résumé. Le résultat prend toute la largeur.
2. **Le verdict d'abord.** Le titre est la réponse : « À Gatineau, il vous reste 5 566 $ de plus par année », puis le montant par mois. À côté, ce qu'il reste de chaque côté, avec une barre : la part du revenu brut qu'il vous reste. Le verdict reste dans la barre du haut quand on descend.
3. **D'où vient l'écart.** La feuille devient un graphique divergent : une rangée par poste, du plus gros écart au plus petit, ses montants à Ottawa et à Gatineau (le côté avantageux en gras), et une barre qui part du centre vers le côté où le poste vous laisse plus d'argent. La dernière rangée, « Ce qu'il vous reste », en magenta, est la somme de ces barres. On voit d'un coup d'œil que le loyer et la garderie tirent vers Gatineau et que les impôts tirent vers Ottawa.
4. **Le détail sur place.** Un clic ouvre le poste sous sa rangée, plus 30 lignes plus bas : une phrase (« Sur ce poste, il vous reste 7 062 $ de plus à Ottawa : vous y payez moins »), puis trois onglets, « Le calcul » (les deux traces côte à côte, totaux d'abord), « Les sources (15) » (une ligne par source, son autorité, son éditeur, ses valeurs lues et leur date) et « Les hypothèses (5) ». La longue colonne de sources disparaît.
5. **À savoir aussi.** L'achat de la maison et la trésorerie du navetteur, en cartes côte à côte : ils ne changent pas ce qu'il reste chaque année, ils ne sont donc plus empilés dans le fil du résultat.
6. **La fin** : les trois niveaux de confiance expliqués une fois, toutes les hypothèses repliées, l'édition.
7. **Mobile** : chaque rangée devient libellé, barre, puis « Ottawa … Gatineau … » ; le sens de l'axe est rappelé en tête de la feuille.

### Questions pour le mainteneur

1. **Le sens de chaque barre.** L'écart d'un poste (`gap`, Gatineau moins Ottawa) n'a pas le même sens pour un poste payé et un poste reçu ; la maquette retourne celui d'un poste payé pour savoir de quel côté pousse la barre. C'est un calcul du site, même minime (D7). Proposition : l'API sert sur chaque poste son effet sur ce qu'il reste (`effect`, Gatineau moins Ottawa, positif quand Gatineau laisse plus), dont la somme est `remaining.gap`. Sinon : le site retourne le signe selon `direction`, une règle écrite et testée.
2. **La barre de la part qui reste** (ce qu'il reste sur le revenu brut) : une proportion pour dessiner, sans chiffre écrit. À garder, ou à retirer si elle compte comme un calcul.
3. **Le formulaire dans un panneau** une fois le premier résultat affiché (sur grand écran comme sur mobile), plutôt qu'à gauche en permanence : c'est un changement de la décision du 27 novembre (« le formulaire à gauche et le résultat à droite sur grand écran »). Au premier chargement sans requête, le formulaire resterait ouvert.
4. **Les foyers types en boutons** sous la phrase du foyer, pour comparer d'un clic.
5. **Une seule page à revoir ?** La feuille des pages des foyers types et des paires de quartiers reprend celle du simulateur : la refonte s'y appliquerait aussi, leurs blocs repliés devenant les rangées dépliables.

### Décision du mainteneur

Le 2 décembre 2026, le mainteneur valide la maquette et retient toutes les recommandations :

1. L'API sert sur chaque poste son effet sur ce qu'il reste (`effect`, Gatineau moins Ottawa, positif quand Gatineau laisse plus), dont la somme est `remaining.gap` ; le site ne retourne aucun signe.
2. La barre de la part du revenu brut qui reste est gardée : une proportion pour dessiner, sans chiffre écrit.
3. Une fois le premier résultat affiché, le formulaire passe dans un panneau, sur grand écran comme sur mobile ; sans requête, au premier chargement, il reste ouvert. Cela remplace la décision du 27 novembre 2026 (le formulaire à gauche et le résultat à droite sur grand écran).
4. Les foyers types restent en boutons sous la phrase du foyer.
5. La refonte s'applique aussi à la feuille des pages des foyers types et des paires de quartiers.

Mise en œuvre après la tâche 5.25 (les simulations récentes), qui touche les mêmes fichiers du simulateur.

Le 3 décembre 2026, le mainteneur précise le point 3 : une fois le premier résultat affiché, « Modifier le foyer », au-dessus du résultat comme dans la barre du verdict en bas de l'écran, ouvre le formulaire dans une fenêtre modale par-dessus le résultat, plutôt que de le déplier dans la page (tâche 5.27). Sans requête, au premier chargement, il reste ouvert dans la page.

Le 4 décembre 2026, le mainteneur retire cette exception (tâche 5.29) : le formulaire n'est plus jamais dans la page, au premier chargement non plus. La page s'ouvre toujours sur le foyer en une phrase, « Modifier le foyer » et le résultat sur toute la largeur, et « Modifier le foyer » ouvre toujours la fenêtre modale. Il n'y a plus de bouton « Masquer le formulaire » ni de mise en page en deux colonnes.
