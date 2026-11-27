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
