# Bilan de la phase 4 : site en français

Écrit le 27 novembre 2026, à la fin de la tâche 4.13 de [`../product/roadmap.md`](../product/roadmap.md), sur le modèle des bilans des phases [1](phase-1.md), [2](phase-2.md) et [3](phase-3.md). Il sert au mainteneur : ce que la chaîne a donné, ce qui attend sa contre-vérification et ses décisions avant la mise en ligne, et ce que la phase a appris de HardSlice. Le détail de chaque page et de chaque vérification est dans les « Résultat » des tâches 4.0 à 4.12 de la feuille de route et dans [`../../web/README.md`](../../web/README.md), les maquettes et les décisions qui les ont validées dans [`../design/maquette/README.md`](../design/maquette/README.md), les paires de quartiers dans [`quartiers-voisins.md`](quartiers-voisins.md) ; ce bilan en garde ce qui demande une décision ou un œil.

Le but de la phase était le site public de la v1, en français, construit et vérifié en local et en CI, sans être encore déployé : les foyers types d'abord, dans l'API, puis le front Astro de `web/` (le simulateur, son résultat et le détail de chaque poste, les pages des foyers types, des quartiers, d'« au-delà de l'argent » et de la méthode), avec la structure de l'anglais ; la liste d'attente et sa politique de confidentialité ; l'accessibilité, la performance sur mobile et le référencement. Il est atteint : `pnpm --dir web build` construit 104 pages contre l'API du même commit, que l'API sert de huit modules et de huit slices, et sept commandes de `web/` les vérifient, de bout en bout dans Chromium et par Lighthouse en mode mobile. La phase n'a ajouté aucune donnée de calcul : aucune valeur de `data/2026/` n'a changé, et chaque chiffre affiché vient de l'API (D7, D8). Rien n'est en ligne ni poussé, et rien n'est encore publiable : tout est « À confirmer » tant que le mainteneur n'a pas contre-vérifié, et la spec (section 4) ne publie un poste que si ses cas de référence sont contre-vérifiés, une règle que le site n'applique pas encore (section 2).

## 1. Ce que la chaîne a donné

### Le site

104 pages prérendues : 51 en français, leurs 51 en anglais (la mise en page seule, `noindex`, en attendant le lancement de l'anglais), la racine qui mène à `/fr/` et la page 404. Aucun îlot hors de l'accueil ; aucun chiffre, montant, taux, date de validité ni niveau écrit dans `web/` (les seuls textes à chiffres sont les noms des formulaires d'une trace, `forms`, décision du mainteneur du 2026-11-27).

| Sorte de page | Chemin français | Pages | Ce qu'elle montre | Tâche | HTML compressé, la plus lourde |
|---|---|---|---|---|---|
| Accueil | `/fr/` | 1 | Les foyers types en boutons, le formulaire complet (un ou deux adultes et leur lieu de travail, jusqu'à dix enfants et leur garde, le logement, les autos, le transport en commun et le télétravail), le résultat (ce qu'il reste par an et par mois, les postes du plus gros écart au plus petit, le détail de chaque poste avec sa trace, ses hypothèses et ses sources, la trésorerie à part), l'adresse qui est la requête de `GET /comparisons`, les 400 sous leur champ ; puis la liste d'attente (`#rapport`). Le seul JavaScript du site : 28,9 Kio compressés. | 4.6, 4.11 | 10,6 Kio |
| Foyers types | `/fr/foyers-types/` et `/fr/foyers-types/<code>/` | 1 + 5 | La liste avec ce qu'il reste de chaque côté ; une page par foyer type que l'API sert, sa feuille, le détail de chaque poste replié, ses deux cas de référence liés à leur feuille, le bouton vers le simulateur. | 4.7 | 41,8 Kio (`famille-garderie`) |
| Quartiers | `/fr/quartiers/`, `<ville>/`, `<ville>/<code>/`, `face-a-face/ottawa-<code>-gatineau-<code>/` | 1 + 2 + 34 + 4 | Les loyers de la SCHL avec leur cote et leur confiance, l'électricité et le chauffage (compris et non compris) et le transport en commun du foyer de la page, la paire d'en face ; les quatre paires d'une rive à l'autre, choix éditorial du mainteneur. | 4.8 | 28,7 Kio (une paire) |
| Au-delà de l'argent | `/fr/au-dela-de-l-argent/` | 1 | Les 13 points de `GET /sources/beyond-money`, chacun sous son ancre, la règle de chaque côté, ses 62 citations repliées avec leur niveau ; cinq hypothèses de la comparaison y mènent (`web/src/beyond-money/links.ts`). | 4.9 | 15,1 Kio |
| Méthode et sources | `/fr/methode/` | 1 | La grille de confiance et le compte des niveaux du jour ; chaque poste avec ses cas de référence de l'année, leurs oracles et les 250 écarts que les cas expliquent ; les trois méthodes d'autorité D ; l'édition et son empreinte ; ce que le site ne couvre pas ; les 189 sources par autorité et leurs 782 citations. | 4.10 | 117,7 Kio |
| Politique de confidentialité | `/fr/confidentialite/` | 1 | Huit sections (LPRPDE, Loi 25), la personne responsable, Vincent Augerot, et `vie-privee@ottawavsgatineau.com`, le texte de consentement du jour tel que l'API le sert. | 4.11 | 3,8 Kio |

- **Le référencement** (4.12) : une adresse propre, un titre et une description uniques par page (160 caractères au plus), Open Graph, `/sitemap.xml` (les 51 pages françaises et leurs `hreflang`), les données structurées (`WebSite` sur l'accueil, `BreadcrumbList` ailleurs), la page 404. **L'indexation est fermée** (`web/src/seo/indexing.ts`, D9) : chaque page dit `noindex` et `robots.txt` refuse tout le site ; le lancement l'ouvre en un commit.
- **L'accessibilité** (4.12) : axe (WCAG 2.0 à 2.2, A et AA) sur la page la plus lourde de chaque sorte, blocs fermés puis ouverts, à 375 et à 1 440 px ; le lien d'évitement, le focus visible des trente premiers éléments que Tab atteint, le mouvement réduit ; 26 paires de couleurs du thème calculées des jetons ; le HTML de chaque page (504 tableaux nommés, 1 551 en-têtes avec leur portée, chaque champ libellé, les niveaux de titres). La liste de contrôle à la main de `web/README.md`, relevée au clavier et dans l'arbre d'accessibilité de Chromium : conforme, deux points laissés au mainteneur (section 2).
- **La performance sur mobile** (4.12) : un budget de poids par sorte de page, vérifié sur chacune des 104 pages par `pnpm test`, et une mesure Lighthouse 13.6.0 en mode mobile, la médiane de trois mesures de la page la plus lourde de chaque sorte, par `pnpm lighthouse` : performance à 100 sur onze des douze sortes mesurées, 98 sur la méthode ; affichage du plus grand élément de 0,91 à 1,07 s (1,63 s sur la méthode) ; temps bloquant nul, sauf 127 ms sur la méthode pour un budget de 200 ; aucun décalage ; accessibilité, bonnes pratiques et référencement à 100 hors de `is-crawlable`, que l'indexation fermée fait échouer. Les polices du site (184,7 Kio, servies par lui, aucune requête à un tiers) en `font-display: optional`, préchargées.
- **Les défauts corrigés en route**, que les tests n'avaient pas vus : le sens « Reçu » d'un poste replié au contraste de 3,4 (Lighthouse, pas axe, dont les tests ouvraient tous les blocs), le texte qui bougeait à l'arrivée de chaque police (un décalage de 0,19 à 0,35 et un temps bloquant de 383 ms sur l'accueil), l'icône absente, 46 descriptions trop longues ; plus tôt, en 4.6, les messages sous un champ en rouge sur le papier et le résultat estompé après un 400, refaits pour le contraste.
- **La méthode est la page la plus proche de ses budgets** : 13 505 éléments, dont 9 400 pour les sources, et un temps bloquant qui variait de 115 à 211 ms d'une mesure isolée à l'autre. Elle lit toutes les sources de `GET /sources`, de toutes les années : les données de 2027 la doubleraient (section 2, et la phase 5).

### L'API du site

Huit modules (`Waitlist` de plus) et huit slices (cinq de plus), chacune née de son template :

| Slice | Route | Template | Tâche |
|---|---|---|---|
| `GetHouseholdArchetypes` | `GET /comparisons/archetypes?year=` | `hardslice-query --result computed-many --dto HouseholdArchetypeDto` | 4.2 |
| `GetBeyondMoney` | `GET /sources/beyond-money?year=` | `hardslice-query --result computed-many --dto BeyondMoneyPointDto` | 4.4 |
| `GetCities` | `GET /housing/cities?year=` | `hardslice-query --result computed-many --dto CityDto` | 4.8 |
| `GetWaitlistConsent` | `GET /waitlist/consent` | `hardslice-query --result computed` | 4.11 |
| `JoinWaitlist` | `POST /waitlist` | `hardslice-command --route / --response WaitlistReceiptDto` | 4.11 |

- **Les foyers types** (4.1, 4.2) : les cinq du mainteneur (`personne-seule`, `couple-sans-enfant`, `famille-garderie`, `navetteur`, `cas-inverse`), chacun un `Household` de l'année, sa requête de `GET /comparisons` écrite par une seule fonction du contrat (`ComparisonNames.QueryOf`, que le test relit par le validateur et le handler) et ses deux cas de référence ; leurs noms et leurs descriptions, des textes sans chiffre, attendent la validation du mainteneur (section 2).
- **Ce que le site demande à l'API** : le document OpenAPI à `/openapi/v1.json`, d'où `web/` génère ses types (4.3, trois corrections pour qu'il dise ce que l'API lit et écrit) ; la politique de CORS et deux limites de débit par adresse, des lectures (120 par minute) et des écritures (10 par 600 s), dans `Shared/Http` (4.3, 4.11) ; les 400 de `GET /comparisons` en français sous leur champ, un paramètre illisible compris (4.6a) ; les postes que touche chaque hypothèse, et les citations de chaque source d'un poste avec leur grille et leur niveau du jour (4.6a) ; les loyers et leurs citations dans `GET /housing/neighbourhoods` et le quartier d'en face (4.8) ; « au-delà de l'argent », validé et servi avec le niveau de chaque citation calculé par le domaine (4.4).
- **La liste d'attente** (4.11) : le premier agrégat du projet (`WaitlistSignup`), sa première migration (`AddWaitlistSignups`, la table et son index unique), sa première commande. Une adresse déjà inscrite reçoit la même réponse qu'une nouvelle, et sa première inscription ne change pas ; deux inscriptions de la même adresse en même temps s'attendent sur un verrou de transaction de cette adresse. Aucun courriel n'est envoyé (aucun mécanisme n'existe, journal). L'API démarre et calcule toujours sans base : seule une inscription valide la demande.
- **Les réponses existantes ont été gardées** à chaque changement de l'API, comparées octet pour octet avant et après (au `traceId` près pour un 400) : 75 en 4.3 et en 4.4, 82 en 4.6a (identiques une fois retirés les champs ajoutés), treize et les cinq foyers types en 4.8, 30 en 4.11, chaque fois par un script hors du dépôt (journal, entrée 64). Le poids d'une comparaison a triplé ou quadruplé avec les citations de 4.6a (le foyer `famille-garderie` de 81 à 255 ko, de 22 à 33 ko compressée).

### Les données et les cas de référence

- **Aucune donnée de calcul ajoutée.** Les 35 fichiers de `data/2026/` gardent leurs 782 valeurs citées. Une seule tâche les a touchés, sans changer une valeur : 4.0, qui fait citer aux 213 valeurs du panier (`federal/household-spending.json`) la source D `estimation-panier`, sur la méthode `docs/methods/panier.md`, chacune avec sa capture de Statistique Canada inchangée, leur interprétation passée de 1 à 3. Le poste « Taxes de vente » ne peut plus s'afficher « Officiel » : contre-vérifié et revu, il sera « Estimation » (décision du mainteneur du 2026-11-27). Les interprétations des données : 460 de niveau 1, 58 de niveau 2, 264 de niveau 3 (673, 58 et 51 à la fin de la phase 3) ; toujours 117 prix courants à `validUntil` 2026-12-31.
- Le registre compte 189 sources (188) : 141 d'autorité A, 36 de B, 9 de C, 3 de D. `data/captures/` en compte 370 (352) : les 12 relevés d'oracle de 4.1, et six téléchargements du mainteneur des essais de 3.11 (la SAAQ, l'ARSF, l'AMF), versés sur `main` avec la phase 3, qu'aucune valeur ne cite.
- **Quatre cas de plus** (4.1), 52 en tout (`data/reference-cases/2026/`), 5 104 lignes : le couple de 55 000 $ et 55 000 $ logé, avec une auto, des deux côtés (`<côté>-transport-couple-55000-55000`), et la personne seule qui va au bureau en transport en commun sur sa rive (`<côté>-transport-single-55000`), le chemin « même rive » du calcul de 3.14 qu'aucun cas ne couvrait. Ils complètent les foyers types et ont passé du premier coup, sans changer le code. 124 relevés d'oracle (112), 1 940 montants comparés à quatre calculateurs, 250 écarts de plus d'un dollar, tous expliqués et affichés sur la page de la méthode.
- **« Au-delà de l'argent »** : le fichier de 3.15 est désormais embarqué sous un nom logique à lui, validé au démarrage par `BeyondMoneyCatalog` (une donnée invalide arrête l'API avec son fichier et son chemin JSON), toujours hors du catalogue et de l'empreinte de l'édition ; ses captures restent vérifiées par les tests.

### Les décisions du mainteneur pendant la phase

Chacune est écrite dans la tâche qui l'a demandée, ou dans « Avant de créer les tâches » de la phase 4 :

- la phase validée le 2026-11-27, avec une tâche de plus (4.0) et 4.H non créée ; l'ordre de la file, 4.0 puis 4.1 à 4.13 ;
- **le niveau du poste « Taxes de vente »** : « Estimation », jamais « Officiel » (4.0) ;
- **la règle du transport en commun** de 3.12 validée telle quelle, le transport des enfants non compté en v1 ; la question 2 de la spec écrite ;
- **les cinq foyers types** et leurs cas (4.1, 4.2) ; **la lecture d'« au-delà de l'argent »** par une slice (4.4) ;
- **les trois maquettes**, chacune validée avec toutes ses recommandations : le simulateur complet (ce qu'il demandait à l'API est devenu la tâche 4.6a), la page d'un foyer type, les pages des quartiers ; la page de la méthode sans maquette ;
- **les quatre paires de quartiers** : deux des quatre proposées ne se faisaient pas face sur la carte de la SCHL ; le mainteneur a retenu `westboroNord` et `lacDesFees`, `newEdinburgh` et `riviereGatineau` (4.8) ;
- **la politique de confidentialité** : la personne responsable et son adresse (4.11) ; **les noms des formulaires**, seule exception au test des chiffres des textes du site (4.6).

### Les vérifications

| Commande | Fin de la phase 3 | Fin de la phase 4 |
|---|---|---|
| `bash scripts/check.sh`, tests unitaires | 2 833 | 3 068 |
| tests d'architecture | 91 | 91 |
| tests d'intégration | 185 | 267 |
| `pnpm --dir tools/capture test` | 114 | 114 |
| `pnpm --dir web test` (Vitest, 24 fichiers) | | 959 |
| `pnpm --dir web e2e` (Playwright, deux largeurs) | | 158 |
| `pnpm --dir web lighthouse` | | 12 sortes de page mesurées |

- `pnpm --dir web check` et `build` complètent les sept commandes de `web/`, que `bash scripts/check.sh` ne lance pas (journal, entrée 8) ; chaque tâche qui touchait `web/` les a lancées avant son commit, et `.github/workflows/web.yml` les lance sur chaque push sur `main` et chaque pull request. **Aucune n'a encore tourné sur GitHub** : rien n'est poussé (P2). Le premier passage de `web.yml` et de `hardslice.yml` sur GitHub reste à voir, Chromium et Lighthouse compris.
- Un couplage nouveau : une tâche .NET qui change un DTO réussit le check et casse `pnpm --dir web build` (les types de l'API en retard) ; seuls `web.yml` et les commandes écrites l'attrapent. C'est arrivé une fois, à l'envers : un type d'un test de bout en bout que `tsc` refusait depuis 4.11, trouvé au début de 4.12 (`pnpm check` échouait).

### Ce qui reste « À confirmer », et pourquoi

1. **Toutes les valeurs et tous les cas** : les 782 citations des données, les 62 d'« au-delà de l'argent » et les 52 cas sont `captured` par un agent ; aucun n'a été contre-vérifié. Le site affiche chaque niveau tel que l'API le sert : « À confirmer » partout.
2. **Les 264 interprétations 3 des données** (dont les 213 du panier depuis 4.0, une revue autant qu'une contre-vérification) et les 6 d'« au-delà de l'argent » demandent la revue du mainteneur ; les 58 interprétations 2, sa contre-vérification.
3. **Les prix courants vieillissent le 1er janvier 2027** : les 117 valeurs à `validUntil` 2026-12-31 s'afficheront « À confirmer » même contre-vérifiées. Les pages prérendues gardent le niveau du jour de leur build : une page construite le 31 décembre dira encore le niveau de ce jour-là jusqu'au build suivant (le simulateur, lui, redemande les niveaux à l'API).
4. **Les deux estimations D de l'auto et celle du panier** : même revues, « Auto » et « Taxes de vente » ne dépasseront pas « Estimation ».
5. **Ce que la comparaison ne calcule pas**, chaque fois dit dans les hypothèses de la réponse et sur la page de la méthode : l'Allocation famille, l'ACT à Gatineau et le supplément de l'ACEBE de 2027 (phase 2), le transport en commun des enfants, le plan de l'Ontario selon l'heure de consommation, l'achat, l'entretien et le stationnement de l'auto, le loyer affiché d'un nouvel arrivant (phase 3). La phase 4 n'en ajoute aucun.
6. **Les textes que le mainteneur n'a pas encore relus** : les noms et les descriptions des foyers types (4.2), le texte de consentement de la liste d'attente, version 1 (4.11), et la politique de confidentialité, qui dit des choses que la phase 5 doit rendre vraies (l'adresse de contact, Cloudflare Web Analytics, la base chez Railway).

## 2. Ce qui attend le mainteneur

### Contre-vérifier (P3) : sans elle, aucun poste ne se publie

La procédure est [`../sources/contre-verification.md`](../sources/contre-verification.md). La spec (section 4) ne publie un poste que si ses cas de référence sont contre-vérifiés : c'est le préalable du lancement, et la seule chose de la v1 qu'aucun agent ne peut faire. Dans l'ordre où elle sert :

1. **Les prix courants, avant le 31 décembre 2026** s'ils doivent servir encore : les 113 loyers dans quatre captures de la SCHL, les deux primes d'assurance, les deux prix de l'essence (bilan de la phase 3, section 2). Les données de 2027 les remplaceront de toute façon : si le lancement se fait sur 2027, cette contre-vérification de 2026 sert surtout à éprouver la procédure.
2. **Les 52 cas et leurs 124 relevés**, poste par poste, ceux des cinq foyers types d'abord (les dix cas de la table de 4.1, que les pages du site lient) : un cas contre-vérifié s'affiche comme tel sur la page de la méthode au build suivant. Les lignes du coût de la vie des seize cas des phases 3 et 4 n'ont aucun oracle : leur contre-vérification refait la feuille depuis les captures.
3. **Les 264 interprétations 3**, en groupes : les 213 du panier, une seule méthode (`estimation-panier`), à revoir d'un bloc sur `docs/methods/panier.md` ; les 51 autres dans les groupes des bilans des phases 1 à 3 ; puis les 58 interprétations 2 et les 460 autres citations.
4. **« Au-delà de l'argent »** : ses 62 citations, dont les 6 interprétations 3.
5. **Les recherches et les méthodes**, chacune avec sa section « Ce qui reste à confirmer », dans les bilans précédents.

Puis, sur l'année du lancement (phase 5) : les mêmes étapes sur les données et les cas de 2027, que les agents relèveront à nouveau.

### Les décisions de la mise en ligne

Chacune est proposée dans « Avant de créer les tâches » de la phase 5, avec sa recommandation :

1. **La règle de publication d'un poste** (spec, section 4). Le site affiche aujourd'hui chaque poste, quel que soit l'état de ses cas. Cacher un poste non contre-vérifié changerait « ce qu'il reste », que le site afficherait faux ; la recommandation est de ne pas lancer tant que chaque cas de l'année du site n'est pas contre-vérifié, et qu'un test refuse l'ouverture de l'indexation sinon.
2. **L'année du lancement** : 2027, comme D10 et la spec le disent, l'API servant toujours 2026 ; et ce que fait une donnée de 2027 qui n'est pas encore publiée quand sa tâche passe (les prix de la CEO du 1er novembre 2027, les trimestres d'Enbridge après janvier, les budgets de transport), sur le modèle des prix d'hiver de 2026 appliqués à l'été (3.3, interprétation 3).
3. **Les cas de 2027** : les 52, ou d'abord les dix des foyers types.
4. **La région de la base chez Railway**, et l'évaluation des facteurs relatifs à la vie privée qu'exige la loi québécoise pour une communication hors du Québec (4.11) : la politique le dira une fois choisie.
5. **Cloudflare Web Analytics** (D9) : la politique de confidentialité le nomme, mais son script vient d'un tiers (`cloudflareinsights.com`), que les tests du site refusent aujourd'hui sur chaque page (« aucune ressource d'un tiers », spec, section 6) ; le garder comme seule exception, écrite dans les tests et la politique, ou y renoncer.
6. **Ce qui précède l'API** : Cloudflare en mandataire devant `api.ottawavsgatineau.com`, ou le DNS seul. Il décide de l'adresse que voit la limite de débit (4.3 : `UseForwardedHeaders` avec les seuls mandataires réels) et du cache, qui devrait suivre `Origin`.
7. **Les licences** du code et des données, et la question 4 de la spec (les conditions de reproduction des captures de pages officielles dans un dépôt public), avant de rendre le dépôt public (P7).

### Valider, relire

- **Les noms et les descriptions des foyers types** (4.2 : « Personne seule », « Couple sans enfant », « Famille avec deux enfants en garderie », « Navetteur vers Ottawa », « Navetteur vers Gatineau ») : la tâche les attendait à la revue, et aucune validation n'est écrite dans le dépôt.
- **Le texte de consentement** (version 1, `WaitlistConsent`) et **la politique de confidentialité** : un texte publié ne change plus, une correction est une version nouvelle ; mieux vaut relire avant la mise en ligne.
- **Le passage avec un vrai lecteur d'écran** (VoiceOver sur iPhone, NVDA sur Windows) et le zoom à 200 % à 1 280 px puis 320 px de large, les deux points que la liste de contrôle de `web/README.md` lui laisse ; le reste de la liste est à refaire avant le lancement.

### Recapturer quand les documents paraîtront

- **Les travaux A à D de la phase 3** attendent toujours leurs documents (les paramètres de 2027 de Finances Québec pour l'Allocation famille, l'annexe 6 du Québec de 2026, les formulaires de 2026, la loi du supplément de l'ACEBE de 2027) ; ils passent avant la tâche suivante de la file dès qu'un document paraît. Le site affiche leurs lignes au build suivant, sans tâche du front.
- **Pour 2027** (phase 5) : la liste du bilan de la phase 3 (section 2, « Pour 2027 ») et les documents fiscaux de 2027 des phases 1 et 2 ; la tâche 5.1 en fait le calendrier.

### Prérequis encore ouverts

P1 (facultatif) ; **P2** (pousser `main` : aucune CI n'a encore tourné sur GitHub, ni `hardslice.yml` sur la phase 4, ni `web.yml`) ; **P3** (ci-dessus) ; **P4** (la base de production, qui ne sert qu'à la liste d'attente : sans elle, `POST /waitlist` répond 500, tout le reste marche) ; **P5, P6** (le projet Railway, son jeton, les domaines et `vie-privee@ottawavsgatineau.com`, qui doit répondre avant le lancement) ; **P7** (les conditions de reproduction des captures, le dépôt public, la branche protégée) ; P8 plus tard. P9 est rempli depuis la phase 3.

## 3. Bilan HardSlice

### En chiffres

- 14 tâches (4.0 à 4.12 et 4.6a) et 7 entrées au journal des frictions, numérotées ici 60 à 66 à la suite des 59 des phases 1 à 3 : une en 4.2, deux en 4.3, une en 4.4, une en 4.8, deux en 4.11. Les tâches de données, de cas et de front (4.0, 4.1, 4.5 à 4.7, 4.9, 4.10, 4.12) et 4.6a n'en ont ajouté aucune.
- **Les retours, comptés sur leur première entrée** : six, dans cinq tâches. L'entrée 5 (aucun mécanisme pour le courriel de la liste d'attente) en 4.11, où la limite connue a enfin son cas réel ; l'entrée 8 (un outil hors .NET ni vérifié ni épargné) en 4.5, avec le couplage des types de l'API ; l'entrée 53 (un champ requis d'un type du domaine que `--fields` ne refuse pas) en 4.2, sa cinquième tâche ; l'entrée 58 (les tests générés réécrits autour d'un échantillon) en 4.4 ; et deux entrées de la phase : 62 en 4.11 et 63 en 4.8.
- Aucune version de HardSlice n'a paru pendant la phase (NuGet.org, le 2026-11-27 : `0.3.0-preview.3`, du 26 novembre, reste la dernière), et 4.H n'a pas été créée. Le dépôt de HardSlice n'a pas encore d'arbitrage sur le bilan de la phase 3 : son dernier est le 30, qui a fait `0.3.0-preview.3`. Aucune règle affaiblie, aucun fichier protégé édité, aucune suppression de diagnostic, aucun `hardslice-justification`.
- Aucun faux positif d'un analyseur. Le diagnostic HS015 d'un endpoint pas encore mappé, avant l'enregistrement de la slice, a nommé le correctif chaque fois (4.2, 4.4, 4.8). HS016 a gardé chaque slice à part, au prix des DTO de citation répétés (entrée 63).
- **Le coût s'est déplacé une fois de plus**, du domaine vers le bord de l'API : la phase a écrit le premier agrégat, la première migration et la première commande sans une friction de forme, et ses sept entrées parlent de ce qui entoure les slices (le document OpenAPI, les politiques de `Shared/Http`, une route, une réponse qui ne doit rien révéler, une réponse publiée qu'on étend) ou du lien entre une slice et le domaine (une requête réécrite depuis le domaine). Et une moitié du travail de la phase, le front, est hors de HardSlice, que le check ignore (entrée 8).

### Les classes

Celles des bilans précédents :

- **Bloquante** : HardSlice n'offre aucun moyen de faire la chose dans ses règles ; la phase n'avance que par une exception écrite (D6).
- **À corriger avant la prochaine version** : la chose se fait, mais au prix d'un travail perdu à chaque tâche, d'un conflit avec une règle du projet, ou d'un coût qui revient à chaque mise à niveau.
- **À mettre dans ses issues** : un manque de documentation, une suggestion ou une limite connue, sans coût répété.

### Chaque entrée du journal de la phase 4

Les entrées sont dans l'ordre du journal ; leur titre est celui du journal, en anglais, abrégé.

| # | Entrée | Tâche, retours | Verdict du journal | Classe | Ce qu'il faudrait |
|---|---|---|---|---|---|
| 60 | add-slice and add-module, the contract of a module writes the query string of a slice of its own, which only a test keeps in step with the request | 4.2 | suggestion | Issues | Une forme pour le lien vers la requête d'une slice (`<Slice>Query.ToQueryString()` généré des noms que lie `[AsParameters]`, et le test de son aller-retour par le validateur), ou un mot d'`add-slice` sur où va une telle fonction. Un seul cas, résolu une fois et tenu par un test. |
| 61 | no skill nor template for the OpenAPI document, which comes out of `[AsParameters]` and the web JSON defaults with three faults | 4.3 | template ou skill manquant | **À corriger** | Le document enregistré dans `Shared/Http` par le template ou un skill, avec ses corrections : les paramètres en camelCase (ou `[FromQuery(Name = ...)]` généré par `--parameters`), les nombres sans `string`, les champs omis quand ils sont nuls hors de `required` ; et le 400 d'une requête qui a un validateur documenté (`ProducesValidationProblem()`). Les formes que les templates génèrent donnent un document faux à tout client qui en tire ses types, et chaque endpoint généré ensuite en hérite sans un mot. |
| 62 | HS015, a rate limiting policy on the group of each module, without a fallback that covers a module that forgets it | 4.3 ; 4.11 | suggestion, documentation | **À corriger** | L'équivalent de la `FallbackPolicy` pour la limite de débit (un `GlobalLimiter`, ou la politique écrite par `hardslice-module` sur le groupe d'une application qui en a une), le test de chaque endpoint que ce dépôt a écrit ; dire qu'une politique sur un endpoint remplace celle de son groupe (4.11), où s'applique CORS, et une aide d'`AppFactory` qui donne son adresse à une requête. Un module généré sort ouvert : un trou de sécurité qu'un test de ce dépôt est seul à fermer. |
| 63 | hardslice-query --result computed-many, a second slice that serves citations repeats the DTOs of the first, and the generated 400 names the property rather than the parameter | 4.4 ; 4.8 | suggestion | **À corriger** | Le validateur généré par `--parameters` qui nomme le paramètre (`'year'`, en camelCase), et non la propriété (`'Year' must not be empty.`, dans quatre slices de ce dépôt) ; un mot d'`add-slice` sur une forme de réponse que deux slices d'un module partagent (le contrat, ou une copie par slice comme HS016 l'implique). Trois slices répètent déjà les mêmes DTO de citation, et deux le même passage d'une valeur citée à eux. |
| 64 | add-slice, a field added to the DTO of a computed list: no guidance, and nothing that keeps the existing responses the same | 4.8 | suggestion | **À corriger** | Un mot d'`add-slice` sur le changement de la réponse d'une slice publiée (un champ facultatif, omis quand il est nul, le document OpenAPI régénéré), et une forme de test de contrat (un instantané des réponses, mis à jour exprès). Chaque tâche qui a changé l'API depuis 3.5 a comparé ses réponses par un script hors du dépôt, refait à chaque fois : le travail perdu le plus régulier des phases 3 et 4. |
| 65 | hardslice-command, `--route` of a command at the root of its module, which the task named after the module and which doubles the route | 4.11 | documentation | Issues | Dire dans `AGENTS.md` et `add-slice` que `--route` est relatif au groupe, et la forme d'une slice à sa racine (`--route /`). |
| 66 | add-slice, a creation under a unique key that must not reveal the duplicate: the 409 only, and a lock for every run | 4.11 | suggestion | Issues | Un troisième cas d'`add-slice`, « une création dont le doublon répond comme une création », le verrou pris sur la valeur unique (`pg_advisory_xact_lock(<classe>, hashtext(<valeur>))`) plutôt que sur une constante, son test, et pourquoi une réponse ne doit pas distinguer un doublon (une adresse, un compte). |

Bilan : aucune bloquante, 4 à corriger avant la prochaine version (61, 62, 63, 64), 3 à mettre dans ses issues (60, 65, 66). Trois des quatre touchent l'API vue de l'extérieur (son document, ses limites, ses messages) : la première fois qu'un client, le site, lisait l'API d'un projet HardSlice comme un contrat.

### Les entrées des phases 1 à 3 : ce que HardSlice a corrigé entre-temps

Rien : aucune version n'a paru depuis `0.3.0-preview.3`, que la tâche 3.H a prise, et aucun contournement n'a été retiré pendant la phase. Les entrées corrigées à la fin de la phase 3 le restent, et la phase s'est appuyée sur elles sans friction : la liste calculée de `--result computed-many` (2, 30) a donné trois slices de plus du premier coup, `AddSingletonBuiltAtStart` (12, 19, 31) deux services de plus construits au démarrage (`HouseholdArchetypes`, `BeyondMoneyCatalog`), la consigne des services de contrat (14) `WaitlistConsent` et `WaitlistNames`, celle des énumérations (10) `WaitlistLanguage`. L'état, à la fin de la phase 4, de chaque entrée encore ouverte ou en partie ouverte à la fin de la phase 3 :

| # | Entrée (abrégée) | Classe | État à la fin de la phase 3 | Ce que la phase 4 en a vu | État à la fin de la phase 4 |
|---|---|---|---|---|---|
| 1 | PostgreSQL exigé sans lecture en base | Issues | Ouverte (arbitrage 29) | La base a enfin son usage : une table, la liste d'attente (4.11). L'API démarre et calcule sans elle, testé. | Ouverte ; le cas réel est venu, une table d'écritures pour une application qui calcule. |
| 5 | Aucun mécanisme pour le courriel de la liste d'attente | Issues | Ouverte (limite connue) | Revenue en 4.11 : l'inscription enregistrée, rien d'envoyé, la confirmation de l'adresse (double opt-in) en attente. | Ouverte. L'annonce du rapport détaillé, après la v1, en aura besoin. |
| 8 | Un outil hors .NET ni vérifié ni épargné | Issues | Ouverte (arbitrage 29) | Revenue en 4.5, avec un couplage nouveau : un DTO changé réussit le check et casse le build du site. Sept commandes de `web/` lancées à la main par chaque tâche. | Ouverte, et la plus pressante pour la phase 5 (section suivante). |
| 13 | Le hook d'édition ne surveille pas les ressources embarquées | Issues | Ouverte (arbitrage 29) | Une ressource embarquée de plus, `data/beyond-money/` (4.4), vérifiée par le check de fin de tour seulement. | Ouverte. |
| 15 | Une query sans agrégat, ses filtres facultatifs | **Bloquante** | En partie | Rien de neuf : les trois slices de la phase ont un filtre requis (`year`). | En partie. |
| 22 | Le RRQ et le RQAP répètent le RPC et l'AE | **À corriger** | À ce dépôt | Aucune tâche ne les a touchés. | À ce dépôt. |
| 23 | Les surcharges de `CppTaxTreatment` | **À corriger** | À ce dépôt | Aucune tâche ne les a touchées. | À ce dépôt. |
| 29 | La query centrale régénérée, sans `--dry-run` | Issues | Ouverte (arbitrage 30) | Aucune slice régénérée. | Ouverte. |
| 52 | La mise à niveau refuse un fichier non suivi | **À corriger** | Ouverte | Aucune mise à niveau. | Ouverte. |
| 53 | Un champ requis d'un type du domaine non refusé | **À corriger** | Ouverte | Revenue en 4.2 (`HouseholdArchetype`, son `Household`), avec l'en-tête généré qui nomme un agrégat comme détenteur. | Ouverte ; cinq tâches en tout. |
| 54 | La troisième forme d'un service du domaine, les valeurs qui accompagnent les paramètres | Issues | Ouverte | Aucun module composé de plus. | Ouverte. |
| 55 | Une énumération non refusée | **À corriger** | Ouverte | `WaitlistLanguage` n'est tenue par aucun value object généré : l'agrégat la refuse lui-même. | Ouverte. |
| 56 | Les périodes d'effet, et leur lecteur recopié | **À corriger** | Ouverte | Aucune période nouvelle. | Ouverte ; les données de 2027 reliront chaque période. |
| 57 | Une partie de réponse omise, les codes d'un autre module | Issues | Ouverte | La forme a servi encore (`across` omis sans paire, 4.8) ; la documentation manque toujours, et l'entrée 64 en est la suite. | Ouverte. |
| 58 | Les tests générés réécrits autour d'un échantillon | **À corriger** | Ouverte | Revenue en 4.4 : les trois côtés facultatifs d'un point tous valides à la fois, ce que la règle refuse. | Ouverte. |
| 59 | Le contrat généré commence par une ligne vide | Issues | Ouverte | `WaitlistModule.cs` généré, sans `AddSingletonBuiltAtStart` cette fois. | Ouverte. |

En somme : aucune des 59 entrées des phases 1 à 3 n'a changé d'état chez HardSlice ; quatre sont revenues (5, 8, 53, 58), dont deux attendaient leur cas réel depuis la phase 1 (1 et 5, la base et le courriel, que la liste d'attente a enfin exercés) ; les trois copies que ce dépôt peut retirer lui-même (22, 23, 56) sont toujours là.

### Ce que HardSlice devrait faire d'abord

Les entrées à corriger, et celles qui restent ouvertes, se ramènent à six demandes, dans l'ordre où elles soulageraient la phase 5, qui relève les données de 2027 de chaque module, garde chaque réponse de 2026 identique, et déploie l'API et le site :

1. **Un outil hors .NET vérifié par le check** (8, et 13) : `extraChecks` dans `hardslice.json`, que le CI généré hérite, avec ses chemins (`web/`, `src/`, `tools/capture/`), ferait entrer le site et l'outil de capture sous la règle « pas fini tant que le check échoue », et le hook de fin de tour pourrait sauter la partie .NET après un tour qui n'a touché que `web/` ou `data/captures/`. Demandée depuis la phase 1 ; la phase 4 l'a rendue quotidienne.
2. **Garder les réponses publiées** (64, et 57) : la consigne d'un champ ajouté à une réponse et une forme de test de contrat. Chaque tâche de 2027 devra prouver que les réponses de 2026 n'ont pas bougé.
3. **Les refus que `--fields` peut tirer du type** (53, 55) et **les échantillons partagés des tests générés** (58), si 2027 change une règle et ajoute des value objects.
4. **Le bord de l'API** (61, 62, 63) : le document OpenAPI juste par défaut, une limite de débit qui couvre un module oublié, le message d'un 400 qui nomme le paramètre. Ce dépôt les a écrits une fois ; un projet suivant les retrouverait tous.
5. **Les périodes d'effet** (56) : la consigne d'`add-aggregate` et une forme partagée au mois et au jour, avant que 2027 ne relise les tarifs.
6. **La mise à niveau qui accepte un fichier non suivi d'un autre outil** (52), si une version paraît pendant la phase.

Puis la documentation (54, 60, 65, 66 : les valeurs qui accompagnent les paramètres d'un module, le lien vers la requête d'une slice, `--route` relatif au groupe, une création qui ne révèle pas son doublon), le contrat généré et l'option `--built-at-start` (59), le `--dry-run` d'une slice (29), et ce que la phase 1 laisse ouvert sur la plateforme (1, 5). Une chose que la phase 5 rencontrera sans que le journal en parle encore : **aucun skill ne dit comment déployer une solution générée** (son image, ses migrations appliquées à la main en production, ses mandataires devant les adresses distantes) ; la tâche du déploiement le notera si elle en souffre.

### Ce que ce dépôt peut faire lui-même

Sans HardSlice, et sans changer aucune réponse :

- **les réponses de 2026 gardées par un test** (entrée 64) : un instantané des réponses des 52 cas, avec et sans lieu de travail, et des listes de l'API, que la tâche qui les change exprès met à jour ; il remplacerait le script refait à la main par chaque tâche depuis 3.5, et c'est la condition de chaque tâche de 2027 ;
- **le lecteur d'une période d'effet** dans `ReferenceReader` (contrat de `Sources`), à côté du type du domaine qu'il construit, au lieu de la copie de `HousingReference` dans `TransportationReference` (entrée 56), avant que 2027 ne relise chaque période ;
- **le passage d'une valeur citée à ses DTO** dans `Housing`, écrit deux fois dans le même module (entrée 63) : une fonction du contrat du module, que les deux slices appellent, chacune gardant ses DTO ;
- le RRQ et le RQAP qui répètent le RPC et l'AE (22), les surcharges de `CppTaxTreatment` (23).

Les deux premières valent d'être faites avant les données de 2027 : la phase 5 les propose (5.2).

### Ce qui a bien marché

- **Le premier agrégat, sa migration et sa première commande** : `add-module`, `add-aggregate` et `add-slice` les ont donnés sans une friction de forme, le jeton `Version` sur `xmin` gardé tel que généré, la migration relue (la table et son index, rien d'autre), appliquée par les tests d'intégration au conteneur, le modèle sans changement manquant ; et l'API qui démarre toujours sans base (D2).
- **`--result computed-many`** : trois listes de plus (`GetHouseholdArchetypes`, `GetBeyondMoney`, `GetCities`) et une query calculée (`GetWaitlistConsent`), toutes sorties du template au premier essai, avec une route à côté de `/` sur le groupe d'un module existant.
- **`Shared/Http`** a reçu le document OpenAPI, CORS, deux limites de débit et le 400 d'un paramètre illisible sans un diagnostic (HS015, HS017) ; un paquet de l'application est entré comme `AGENTS.md` le dit.
- **`AddSingletonBuiltAtStart`** : un store hors du catalogue (`BeyondMoneyCatalog`) et un service construit depuis le contrat de son propre module (`HouseholdArchetypes`), chaque donnée invalide arrêtant le démarrage avec son fichier et son chemin JSON.
- **HS012 et HS016** ont tenu huit modules et cinq slices de plus sans un faux positif, et le diagnostic HS015 d'un endpoint non mappé a nommé le correctif chaque fois.
- **Le front hors de HardSlice** n'a jamais été gêné par lui : aucun hook n'a refusé un fichier de `web/`, et le build du site contre l'API du même commit a fait du document OpenAPI le contrat des deux.
