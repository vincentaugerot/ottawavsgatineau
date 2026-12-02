# Recherche : rendre le dépôt public, captures comprises

Écrit le 2 décembre 2026 pour la question 4 de la spec (« Les conditions de reproduction des captures de pages officielles dans un dépôt public : à vérifier avant le lancement ») et le prérequis P7 de [`../product/roadmap.md`](../product/roadmap.md) : vérifier ces conditions, choisir les licences du code et des données, rendre le dépôt public. La spec veut un dépôt public « données et captures comprises » (section 7, « Méthode publique »). Ce document relève ce que disent aujourd'hui les conditions d'utilisation de chaque éditeur dont le dépôt garde une capture, décrit ce que le dépôt contient, puis propose des options et une recommandation pour la décision du mainteneur.

Ce n'est pas un avis juridique. Le document rapporte ce que les textes disent, cite chacun avec son adresse, et dit ce qui reste incertain. Les deux questions qu'il ne tranche pas, et qu'un juriste trancherait mieux : si l'utilisation équitable (Loi sur le droit d'auteur, art. 29 à 29.2) couvre la publication des captures dans un dépôt public, et si un dépôt public d'un site qui pourrait se monétiser plus tard (spec, section 1 : « qui pourra se monétiser plus tard ») est une reproduction « non commerciale » au sens des conditions qui ne permettent que celle-là.

**Méthode.** Chaque page de conditions a été lue le 2 décembre 2026, avec l'outil de lecture web de l'agent (WebFetch) ou un petit client HTTP de l'agent (un script Python, sous un User-Agent de navigateur), hors de `tools/capture` : aucune de ces lectures n'est une capture du dépôt, et aucune ne sert de valeur citée. Les citations sont copiées du texte de la page lue, sans retouche. Quand l'outil WebFetch ne rend la page que par extraits (Zumper, GitHub), chaque extrait est cité seul. Les sites qui ont refusé la lecture automatisée sont nommés : pour trois d'entre eux (Ville d'Ottawa, Revenu Québec, SAAQ), le texte vient d'une copie de web.archive.org, datée. D4 écarte ces copies pour une **capture** (elles contournent le refus d'un site) ; ici, elles ne servent qu'à lire des conditions, et le mainteneur relira ces trois pages dans son navigateur avant de décider.

## Résumé

| Éditeurs | Captures | Ce que permettent leurs conditions | Exposition |
|---|---|---|---|
| Gouvernement du Canada (canada.ca, ARC, RNCan, Justice, Finances Canada) | 198 | La reproduction **non commerciale**, sans permission, à trois conditions (exactitude, titre et auteur, « reproduction de la version disponible au [URL] ») ; les lois fédérales librement, si exactes et non présentées comme officielles ; jamais les symboles officiels sans autorisation | Faible pour le texte ; à décider pour les captures d'écran, qui montrent le mot-symbole « Canada » |
| Statistique Canada | 15 | Tout, même commercial, avec la mention imposée | Très faible |
| SCHL | 11 | Copie pour usage personnel seulement ; ni redistribuer ni republier sans consentement écrit | Élevée sur le papier |
| Gouvernement du Québec et ses organismes | 127 | Rien sans autorisation préalable (Québec.ca, Revenu Québec, Retraite Québec, CSSPO), sous réserve des exceptions de la Loi (Revenu Québec, Retraite Québec) ; la SAAQ seule permet la reproduction non commerciale avec la source | Élevée sur le papier, et c'est le plus grand groupe après le fédéral |
| Ontario (ontario.ca et organismes) | 37 | La reproduction non commerciale avec la source, l'avis du droit d'auteur de la Couronne et sans modification ; jamais les symboles officiels | Faible pour le texte ; organismes non lus |
| Villes et sociétés municipales (Ottawa, Gatineau, STO, Hydro Ottawa) | 38 | Ottawa et Hydro Ottawa : rien sans autorisation ; Gatineau : un usage non commercial, mais rien « pour rediffusion à des tiers » ; STO : seul l'usage commercial demande une autorisation | Moyenne ; surtout des extraits de texte de PDF publics |
| Sites privés et organismes sans but lucratif | 48 | TaxTips : 3 000 caractères au plus sans permission écrite ; Centris, Zumper, OREB, APCIQ, Protégez-Vous, GAA, Enbridge : usage personnel seulement, reproduction et republication interdites, et pour Centris, Zumper et l'OREB, le grattage interdit | La plus élevée : 11 captures (Centris, Zumper, OREB, APCIQ, Protégez-Vous) qu'aucune donnée ne cite |

**Recommandation** (section 7) : le code sous licence MIT, comme HardSlice ; nos données et nos textes sous CC BY 4.0, les citations et les captures exclues ; un `data/captures/README.md` qui dit que les captures restent sous les conditions de leurs éditeurs. Ne pas publier telles quelles les 11 captures de sites privés qui l'interdisent et qu'aucune donnée ne cite ; demander une permission écrite à TaxTips (29 captures, toutes citées), et une autorisation au gouvernement du Québec avant le lancement. Retirer une capture engagée est interdit par `AGENTS.md` et réécrit l'historique : il faut une décision explicite du mainteneur (section 5).

**Décision du mainteneur du 2026-12-02** : les points 1 et 2 de la recommandation sont retenus. Le code est sous MIT (`LICENSE`), nos données, `docs/` et les textes du site sous CC BY 4.0 (`LICENSE-DATA`), les captures sous les conditions de leurs éditeurs (`data/captures/README.md`) ; les 11 captures de Centris, Zumper, l'OREB, l'APCIQ et Protégez-Vous sont retirées du dépôt et de son historique le jour même (tâche 5.24 de la feuille de route, complément de D4 du 2 décembre 2026). Le point 3, les permissions : la demande à TaxTips est envoyée par le mainteneur le 2026-12-02 (les 29 pages de résultats, texte et capture d'écran, gardées comme preuves dans le dépôt, aucune valeur du site n'en venant ; en repli, le texte seul ou les montants comparés seuls, sinon le retrait avant la publication) ; TaxTips a donné sa permission le jour même (section 3.6), et ses captures restent. Seconde décision du mainteneur, le même jour : aucune autre demande (gouvernement du Québec, Revenu Québec, villes, SCHL), ni purge des anciens commits chez GitHub, ni relecture de plus des conditions des sections 3 et 7. Le risque d'une copie d'un barème public, gardée pour vérifier un calcul gratuit, est un avis de retrait, que `data/captures/README.md` s'engage à suivre ; le seul risque réel, les 11 captures privées, est réglé.

## 1. Ce que le dépôt contient

474 captures dans `data/captures/`, 170 Mo ; le dossier `.git` pèse 168 Mo. 40 des 157 commits touchent `data/captures/`. Le décompte par domaine se refait avec `for d in data/captures/*/; do jq -r '.finalUrl // .requestedUrl // empty' $d/meta.json; done | sed -E 's#^https?://([^/]+).*#\1#' | sort | uniq -c | sort -rn`.

**Par forme :**

| Forme | Captures | Ce qui est gardé |
|---|---|---|
| Page HTML | 293 | `text.txt` (le texte visible de toute la page) et, pour 284 captures, `screenshot.png` (la page entière ou la zone citée) |
| PDF | 168 | `text.txt` d'une page ou du document entier, l'empreinte du fichier ; ni le PDF ni capture d'écran. 26 PDF téléchargés à la main (`manual-download` : Revenu Québec, SAAQ, ARSF, AMF) |
| CSV de Statistique Canada (`--http`) | 13 | l'en-tête et les lignes citées, telles que servies |
| Résultats de calculateurs (parcours `--flow`) | 139 (comptées dans les pages HTML) | `text.txt`, `screenshot.png` et `amounts.json` : ARC (CDRP et calculateur des prestations, 81), ministère des Finances du Québec (calculateur du revenu disponible, 29), TaxTips (29) |

Les 284 captures d'écran pèsent 153 Mo (90 % du dossier) ; tous les `text.txt` ensemble, 10 Mo.

**Ce qui en dépend :**

- Les tests lisent `text.txt` et `meta.json`, jamais `screenshot.png` : `ReferenceDataTests` (chaque citation se trouve dans le texte de sa capture, `CapturedCitations`), `BeyondMoney.cs` (les citations « au-delà de l'argent ») et `ReferenceCasesTests` (chaque capture nommée par un cas existe). Une capture réduite à son `meta.json` fait échouer le check dès qu'une donnée la cite.
- Le site renvoie chaque citation à sa capture sur GitHub (`captureUrl`, `web/src/method/render.ts` : `${repository}/tree/main/data/captures/<id>`). Ces liens ne s'ouvrent que si le dépôt est public.
- 328 captures sont citées par un fichier de `data/` (sources, cas de référence, « au-delà de l'argent ») ; 146 ne le sont par aucun, des relevés de recherche que seuls les documents de `docs/research/` nomment, ou personne. Parmi elles, **toutes** les captures de Centris (6), Zumper (2), l'APCIQ (1), l'OREB (1) et Protégez-Vous (1).
- Les citations elles-mêmes reproduisent un extrait de la page : le champ `quote` de chaque citation de `data/`, et les extraits cités dans `docs/research/` et `docs/reference-cases/`. Une licence de nos données ne peut pas les couvrir.

**Par éditeur :**

| Groupe | Domaines (captures) | Total | Avec capture d'écran | Poids |
|---|---|---|---|---|
| Gouvernement du Canada | www.canada.ca 97, apps.cra-arc.gc.ca 81, oee.nrcan.gc.ca 16, www150.statcan.gc.ca 15, laws-lois.justice.gc.ca 3, budget.canada.ca 1 | 213 | 141 | 73,4 Mo |
| SCHL | www03.cmhc-schl.gc.ca 8, www.cmhc-schl.gc.ca 3 | 11 | 11 | 1,8 Mo |
| Gouvernement du Québec et ses organismes | www.finances.gouv.qc.ca 29, www.quebec.ca 21, cdn-contenu.quebec.ca 17, www.revenuquebec.ca 16, www.budget.finances.gouv.qc.ca 15, www.publicationsduquebec.gouv.qc.ca 8, saaq.gouv.qc.ca 4, www.hydroquebec.com 3, centres de services scolaires 3, RAMQ, Retraite Québec, TAL, Régie de l'énergie 2 chacun, MAMH, CDPDJ, AMF 1 chacun | 127 | 56 | 19,8 Mo |
| Ontario | www.ontario.ca 27, www.rds.oeb.ca 4, www.fsrao.ca 3, MPAC 2, budget.ontario.ca 1 | 37 | 29 | 31,9 Mo |
| Villes et sociétés municipales | documents.ottawa.ca 16, docweb.gatineau.ca 11, www.sto.ca 5, www.gatineau.ca 4, hydroottawa.com 2 | 38 | 8 | 5,3 Mo |
| Privés et OSBL | www.taxtips.ca 29, www.centris.ca 6, gaa.qc.ca 4, www.zumper.com 2, bac.ibc.ca 2, APCIQ 1, OREB 1, Protégez-Vous 1, Garderie Ami Câlin 1, Enbridge 1 | 48 | 39 | 37,1 Mo |

Aucune capture ne garde de renseignement personnel du mainteneur ni d'un vrai foyer : les calculateurs ont reçu les foyers fictifs des cas de référence. La page de la Garderie Ami Câlin nomme sa directrice, comme le site de la garderie le publie.

## 2. Le cadre légal : ce que disent les textes

**Le droit d'auteur de la Couronne** (Loi sur le droit d'auteur, L.R.C. 1985, ch. C-42, lue sur https://laws-lois.justice.gc.ca/fra/lois/C-42/TexteComplet.html) :

> « 12 Sous réserve de tous les droits ou privilèges de la Couronne, le droit d’auteur sur les oeuvres préparées ou publiées par l’entremise, sous la direction ou la surveillance de Sa Majesté ou d’un ministère du gouvernement, appartient, sauf stipulation conclue avec l’auteur, à Sa Majesté et, dans ce cas, il subsiste jusqu’à la fin de la cinquantième année suivant celle de la première publication de l’oeuvre. »

Une page officielle est donc protégée, au fédéral comme au provincial ; c'est l'éditeur qui en permet, ou non, la reproduction.

**L'utilisation équitable** (même loi) :

> « 29 L’utilisation équitable d’une oeuvre ou de tout autre objet du droit d’auteur aux fins d’étude privée, de recherche, d’éducation, de parodie ou de satire ne constitue pas une violation du droit d’auteur. »

> « 29.1 L’utilisation équitable d’une oeuvre ou de tout autre objet du droit d’auteur aux fins de critique ou de compte rendu ne constitue pas une violation du droit d’auteur à la condition que soient mentionnés : a) d’une part, la source; »

> « 29.2 L’utilisation équitable d’une oeuvre ou de tout autre objet du droit d’auteur pour la communication des nouvelles ne constitue pas une violation du droit d’auteur à la condition que soient mentionnés : a) d’une part, la source; »

Les captures servent à vérifier un chiffre (recherche, compte rendu) et chacune nomme sa source (`meta.json`). Mais la loi dit « équitable » sans dire ce qui l'est : la jurisprudence l'apprécie au cas par cas (le but, la nature et l'ampleur de l'utilisation, ses solutions de rechange, son effet sur l'œuvre). Cette note ne l'a pas lue et ne dit pas si une copie de la page entière, publiée en ligne, l'est. Plusieurs éditeurs du Québec réservent eux-mêmes ces exceptions (Revenu Québec, Retraite Québec, section 3.3).

**Les lois fédérales** : le Décret sur la reproduction de la législation fédérale et des décisions des tribunaux de constitution fédérale (TR/97-5, https://laws-lois.justice.gc.ca/fra/reglements/TR-97-5/TexteComplet.html) :

> « Toute personne peut, sans frais ni demande d’autorisation, reproduire les textes législatifs fédéraux, ainsi que leur codification, et les dispositifs et motifs des décisions des tribunaux judiciaires et administratifs de constitution fédérale, pourvu que soient prises les précautions voulues pour que les reproductions soient exactes et ne soient pas présentées comme version officielle. »

Et la note importante du site de la législation (https://laws-lois.justice.gc.ca/fra/NoteImportante/) : « Le ministère de la Justice Canada n'assume aucune responsabilité en ce qui a trait à l'exactitude ou à la fiabilité de la reproduction provenant des documents législatifs sur ce site. »

**Une valeur n'est pas une page.** Cette note part de l'idée, courante mais qu'elle ne vérifie pas, qu'un taux ou un montant, que le site affiche et que nos fichiers de `data/` reprennent, est un fait ; ce que les conditions protègent, c'est la page, son texte, sa mise en forme et ses compilations (la SAAQ le dit expressément de ses compilations, section 3.3). La question 4 porte donc sur les captures et les citations, pas sur les valeurs.

**GitHub.** Rendre un dépôt public accorde aux autres utilisateurs un droit de le copier (conditions d'utilisation, section D.5, https://docs.github.com/en/site-policy/github-terms/github-terms-of-service, lues par extraits) :

> « By making a repository public, you grant other Users a nonexclusive, worldwide license to use, display, perform »
> « and reproduce (by forking) Your Content through the Service as permitted by GitHub's functionality. »
> « If you post Content you did not create or own, you are responsible for ensuring it is licensed »
> « under terms that permit these uses. »

Ce droit, le dépôt ne peut pas l'accorder pour une capture que son éditeur interdit de reproduire. Et un avis de retrait (politique DMCA, https://docs.github.com/en/site-policy/content-removal-policies/dmca-takedown-policy) qui vise une partie du dépôt laisse au propriétaire environ un jour ouvrable pour la changer, faute de quoi : « If they don't, we will disable the repository (as described in Step 6). » ; les copies (forks) restent : « GitHub will not automatically disable forks when disabling a parent repository. » L'avis d'un seul éditeur peut donc, faute d'un changement rapide, rendre tout le dépôt indisponible, et une capture publiée une fois reste dans les copies.

## 3. Éditeur par éditeur

### 3.1 Gouvernement du Canada (198 captures, plus Statistique Canada 15)

canada.ca, les calculateurs de l'ARC (apps.cra-arc.gc.ca), RNCan (oee.nrcan.gc.ca), Finances Canada (budget.canada.ca) et le site de la législation renvoient tous, au pied de leurs pages, à l'avis de canada.ca : **« Avis », https://www.canada.ca/fr/transparence/avis.html** (lu en direct par WebFetch, par extraits, et dans sa copie de web.archive.org du 30 novembre 2026 pour les phrases entières ; canada.ca ne répond pas à un client HTTP ordinaire) :

> « À moins d’avis contraire, vous pouvez reproduire le contenu en totalité ou en partie à des fins non commerciales, dans tout format, sans frais ni autre permission, à condition :
> de faire preuve de diligence raisonnable quant à l’exactitude du contenu reproduit
> d’indiquer le titre complet du contenu reproduit, ainsi que son auteur (s’il y a lieu)
> de préciser qu’il s’agit d’une reproduction de la version disponible au [adresse URL de l’emplacement du document original]. »

> « À moins d’avis contraire, il est interdit de reproduire le contenu de ce site, en totalité ou en partie, à des fins de diffusion commerciale sans avoir obtenu au préalable la permission écrite de l’administrateur du droit d’auteur. »

> « Une partie du contenu de ce site pourrait faire l’objet du droit d’auteur d’une tierce partie. »

> « La reproduction des symboles officiels du gouvernement du Canada, y compris le mot-symbole « Canada », les armoiries du Canada et le symbole du drapeau, à des fins commerciales ou non commerciales, est interdite sans autorisation écrite au préalable. »

Ce que cela donne pour le dépôt :

- **Le texte** : permis à des fins non commerciales. Les trois conditions sont à portée : la capture est exacte par construction (le texte tel que servi, son empreinte), `meta.json` donne le titre et l'URL, et une note (section 6) dira qu'il s'agit de reproductions des versions disponibles à ces URL, à la date de `capturedAt`. L'auteur (le ministère) se lit dans l'URL ; la note peut le nommer par domaine.
- **Le mot « commerciales »** : le dépôt ne vend rien, mais le site pourrait se monétiser plus tard (spec, section 1). Ce que l'avis entend par « fins de diffusion commerciale » n'est pas défini : incertain.
- **Les captures d'écran** (141 : canada.ca 40, calculateurs de l'ARC 81, RNCan 16, Justice 3, Finances Canada 1) montrent la page entière, donc le symbole du drapeau de l'en-tête (« Gouvernement du Canada ») et le mot-symbole « Canada » du pied de page. L'avis interdit leur reproduction « à des fins commerciales ou non commerciales » sans autorisation. Si une capture d'écran de page entière « reproduit » ces symboles au sens de l'avis, ou les montre seulement en passant, l'avis ne le dit pas : incertain.
- **Les lois** (3 captures de la Loi de l'impôt sur le revenu) : couvertes par le décret TR/97-5, à condition d'être exactes et non présentées comme officielles.

**La Licence du gouvernement ouvert – Canada ne s'applique pas aux pages** : elle ne vise que l'information publiée sous elle. Sa définition de l'« Information » (https://ouvert.canada.ca/fr/licence-du-gouvernement-ouvert-canada, version 2.0) : « S'entend des renseignements protégés par des droits d'auteur ou des autres renseignements qui sont offerts pour utilisation aux termes de la présente licence. » En pratique, les jeux de données d'ouvert.canada.ca. Aucune capture n'en vient.

**Statistique Canada** (15 captures, dont les 13 CSV) a sa propre licence, plus large, **Licence ouverte de Statistique Canada**, https://www.statcan.gc.ca/fr/avis/licence-ouverte (l'adresse https://www.statcan.gc.ca/fr/reference/licence y mène) :

> « d'utiliser, de reproduire, de publier, de diffuser gratuitement ou de vendre l'information; »
> « reproduire l'information avec exactitude; »
> « ne pas utiliser l'information d'une façon qui laisse croire que Statistique Canada vous appuie ou appuie l'utilisation que vous faites de l'information; »
> « Source : Statistique Canada, nom du produit, date de référence. Reproduit et diffusé « tel quel » avec la permission de Statistique Canada. »
> « Adapté de Statistique Canada, nom du produit, date de référence. Cela ne constitue pas une approbation de ce produit par Statistique Canada. »

Usage commercial compris. Il suffit d'écrire la mention pour chaque tableau (le nom du produit et la date de référence sont dans `meta.json` et `text.txt`). Un CSV réduit aux lignes citées (`--csv-where`) est-il « tel quel » ou « adapté » ? Les lignes sont telles que servies, mais c'est une sélection : la mention « Adapté de » est la plus prudente.

### 3.2 SCHL (11 captures)

La SCHL est une société d'État : ses pages ne relèvent pas de l'avis de canada.ca mais de ses propres conditions, **« Conditions d'utilisation »**, https://www.cmhc-schl.gc.ca/info-schl/conditions-dutilisation (le Portail de l'information sur le marché de l'habitation, www03, y renvoie aussi) :

> « Le contenu du présent site (y compris les documents accessibles par son intermédiaire) est protégé par des droits d’auteur, est confidentiel et appartient exclusivement à la SCHL. Vous avez le droit de copier, de télécharger ou d’imprimer tout contenu pour votre usage personnel, mais vous ne pouvez copier, modifier, louer, prêter, vendre, redistribuer, republier ni reproduire tout ou partie d’un tel contenu de quelque manière que ce soit, y compris la reproduction électronique par « téléversement » ou « téléchargement » ni créer des œuvres dérivés d’un tel contenu sans le consentement écrit préalable de la SCHL. »

Restrictif. Les pages de tableaux de la SCHL renvoient aussi à une entente de licence d'utilisation des données, que cette note n'a pas trouvée : incertain si les loyers de l'Enquête sur les logements locatifs sont offerts sous une licence plus large.

### 3.3 Gouvernement du Québec et ses organismes (127 captures)

**Québec.ca**, et par le lien « © Gouvernement du Québec » de leur pied de page, le ministère des Finances (www.finances.gouv.qc.ca, son calculateur du revenu disponible compris, et www.budget.finances.gouv.qc.ca), ses PDF de cdn-contenu.quebec.ca et le MAMH : **« Droit d’auteur et demande d’autorisation de reproduction »**, https://www.quebec.ca/droit-auteur :

> « Le gouvernement du Québec détient les droits exclusifs de propriété intellectuelle sur tous les documents, données, compilations et autres œuvres qu’il produit, publie ou diffuse, que ces documents soient des textes officiels ou administratifs, des lois et règlements, des rapports annuels, des brochures, etc. »
> « Il est interdit de reproduire, télécharger, stocker, traduire, adapter, publier ou représenter en public les contenus du gouvernement du Québec sans autorisation préalable. »
> « En général, vous obtiendrez une réponse à votre demande dans un délai de 15 jours ouvrables. »

Et les **« Conditions d’utilisation »**, https://www.quebec.ca/conditions-utilisation : « Les informations contenues dans Québec.ca sont la propriété du gouvernement du Québec, qui en détient les droits exclusifs de propriété intellectuelle. »

Aucune permission générale, ni même non commerciale : il faut une autorisation, par un formulaire en ligne. La page ne mentionne pas les exceptions de la Loi sur le droit d'auteur ; ce qu'elles permettent ici reste incertain.

**Revenu Québec** (16 captures, ses formulaires et guides téléchargés à la main, et 3 lettres d'interprétation sur le site des Publications du Québec) : **« Droits d'auteur – Utilisation ou reproduction de nos contenus »**, https://www.revenuquebec.ca/fr/politiques-et-consignes-dutilisation/droits-dauteur-utilisation-ou-reproduction-de-nos-contenus/ (le site refuse l'agent, 403 ; lu dans la copie de web.archive.org du 17 novembre 2026) :

> « Notre site Internet est conçu pour votre utilisation personnelle, uniquement à des fins éducatives ou informatives. »
> « À moins d'indication contraire ou d'exceptions prévues dans les lois relatives aux droits d'auteur, vous devez au préalable obtenir notre autorisation si vous souhaitez, entre autres, télécharger, publier, copier, reproduire, stocker, adapter, traduire, vendre, distribuer, modifier, indexer dans une base de données, communiquer ou diffuser des sons, du texte, des images, des documents, des marques officielles, des données, des noms, les logos de Revenu Québec ou tout autre contenu présent dans ce site ou dans notre bibliothèque fiscale diffusée sur le site des Publications du Québec, et ce, peu importe le support ou le procédé employé. »
> « Toute reproduction autorisée d'un contenu doit, en outre, inclure un avis indiquant que les droits d'auteur sur ce contenu nous appartiennent. »

Sur les lois et règlements du Québec, la même page : « Ces textes peuvent être reproduits, imprimés et utilisés à des fins personnelles et non commerciales sans frais ni autorisation de notre part. Tout autre type d'utilisation ou de reproduction de ces textes doit faire l'objet d'une autorisation écrite de la part des Publications du Québec. » Les lois du Québec capturées (3 pages de lois annuelles sur le site des Publications du Québec, et 2 lois ou règlements de la Gazette officielle) n'ont donc pas l'équivalent du décret fédéral, et leur publication dans un dépôt ne paraît pas un usage « personnel ». LégisQuébec et ses conditions (https://legisquebec.gouv.qc.ca/pdf/politique_fr.pdf) refusent l'agent (403) : non lues.

Les captures de Revenu Québec sont les plus complètes du groupe : le texte entier de formulaires (TP-1 et ses annexes, TP-1015.F, TP-1026, LE-35, IN-105).

**SAAQ** (4 captures) : **« Droits d'auteur »**, https://saaq.gouv.qc.ca/droits-auteur (le site arrête l'agent par une vérification anti-robot ; lu dans la copie de web.archive.org du 24 novembre 2026) :

> « Quiconque peut, sans autorisation ni frais, mais à la condition de mentionner la source, reproduire sur quelque support ou télécharger les documents, données, compilations et autres œuvres de ce site, sauf s'il le fait aux fins de commercialisation. Dans ce dernier cas, une autorisation préalable doit être obtenue de notre part. »
> « De plus, au moment de l'utilisation de ces œuvres, au sens large, quiconque ne peut ni en soustraire le nom de l'ayant droit ni en modifier le contenu, par addition, suppression ou autrement, sans porter atteinte à nos droits moraux. »

Permis, avec la source, hors commercialisation.

**Retraite Québec** (2 captures) : **« Droits d’auteur »**, https://www.retraitequebec.gouv.qc.ca/fr/droits-auteur :

> « Sous réserve des exceptions prévues à la Loi sur le droit d'auteur (L.R.C. 1985, c. C-42), il est notamment interdit de reproduire, de télécharger, de stocker, de traduire, d'adapter, de publier, de communiquer au public, de représenter en public, de vendre, de modifier ou d'indexer dans une base de données les œuvres qui appartiennent à Retraite Québec sans autorisation préalable. »

**Centre de services scolaire des Portages-de-l'Outaouais** (1 capture) : **« Conditions d’utilisation »**, https://www.csspo.gouv.qc.ca/conditions-dutilisation/ :

> « Toute autre utilisation est strictement interdite. Aux fins de précision, la modification, le téléchargement, la publication, la reproduction sur un autre site, la diffusion sur Internet ou l’utilisation à des fins publiques ou commerciales sont strictement prohibés sans l’accord préalable du CSSPO. »

**Non lus** : la RAMQ (2 captures, 403), l'AMF (1, 403), Hydro-Québec (3 ; sa page « Conditions d’utilisation des Plateformes numériques et politique de confidentialité », https://www.hydroquebec.com/conditions-confidentialite.html, ne charge son texte que par script : seul le pied de page se lit, « © Hydro-Québec, 1996-2026. Tous droits réservés. »), le TAL, la Régie de l'énergie, la CDPDJ, le Centre de services scolaire des Draveurs et celui de cssps.gouv.qc.ca (aucune page de conditions trouvée depuis leur page d'accueil). Hydro-Québec, société d'État, a ses propres droits, distincts de ceux du gouvernement.

### 3.4 Ontario (37 captures)

**« Droits d’auteur : © Imprimeur du Roi pour l’Ontario »**, https://www.ontario.ca/fr/page/droits-dauteur (mis à jour le 27 octobre 2022 ; budget.ontario.ca y renvoie aussi) :

> « Sauf indication contraire, le contenu du présent site Web est protégé par les droits d’auteur de la Couronne, dont l’Imprimeur du Roi pour l’Ontario est titulaire. »
> « La reproduction à des fins non commerciales est autorisée, à condition d’indiquer la source et de déclarer les droits d’auteur de la Couronne et à condition de n’apporter aucune modification au contenu original. »
> « Le contenu ne peut être reproduit à des fins commerciales qu’avec l’autorisation de l’Imprimeur du Roi pour l’Ontario, à l’exception des textes juridiques du gouvernement de l’Ontario (lois, règlements et décisions judiciaires) et du contenu visé par la Licence du gouvernement ouvert – Ontario. »
> « Toute reproduction d’une loi ou d’un règlement qui n’en constitue pas une copie officielle au sens de cette loi doit indiquer qu’il ne s’agit pas d’une version officielle. »

Les **« Conditions d’utilisation »**, https://www.ontario.ca/fr/page/conditions-dutilisation : « Il est interdit d’utiliser les symboles officiels du gouvernement de l’Ontario à quelque fin que ce soit sans notre autorisation écrite. » Les 27 captures de ontario.ca ont une capture d'écran, qui montre le logo de l'Ontario (le trille) dans l'en-tête : même incertitude qu'au fédéral.

La **Licence du gouvernement ouvert – Ontario** (https://www.ontario.ca/fr/page/licence-du-gouvernement-ouvert-ontario, version 1.0) permet l'usage commercial avec l'énoncé « Contient de l’information visée par la Licence du gouvernement ouvert – Ontario. », mais seulement pour le contenu qu'une page désigne, selon la page des droits d'auteur : « Tous les éléments du contenu visés par la Licence du gouvernement ouvert – Ontario sont clairement désignés comme tels dans la page. » Aucune des pages capturées ne l'est, à la connaissance de cette note.

Ce que cela donne : le texte, non commercial, avec la source et l'avis « © Imprimeur du Roi pour l’Ontario, <année> », sans modification. Un `text.txt` est le texte visible de la page, sans retouche ; une capture d'une zone (`--selector`) ou d'une page d'un PDF est-elle une « modification » ? Le texte ne le dit pas.

**Non lus** : l'ARSF (3 captures, 403 ; sa copie archivée ne charge pas le texte), la CEO (rds.oeb.ca, 4 captures de décisions et de demandes tarifaires ; oeb.ca refuse la connexion), la SEFM (2 ; aucune page de conditions trouvée). Ce sont des documents publics de régulation, mais leurs conditions restent à lire.

### 3.5 Villes et sociétés municipales (38 captures)

**Ville d'Ottawa** (16 captures, des pages de PDF du budget, de la facture d'eau, de l'impôt foncier et du plan des services à l'enfance, texte seulement) : **« Conditions d'utilisation »**, https://ottawa.ca/fr/conditions-dutilisation (ottawa.ca refuse l'agent, 403, comme il refuse `tools/capture` ; lu dans la copie de web.archive.org du 13 novembre 2025, la plus récente) :

> « Tous les renseignements contenus dans ce site sont protégés par la Loi canadienne sur le droit d'auteur. Nul ne peut, sans autorisation, copier, redistribuer, reproduire ou republier, sous quelque forme que ce soit, tout matériel fourni dans ce site Web. »

La Ville publie aussi des données ouvertes sous une licence ouverte (open.ottawa.ca, d'après une recherche web ; la licence n'a pas été lue), qui ne vise a priori que ses jeux de données, pas ses PDF de budget.

**Ville de Gatineau** (15 captures : 11 pages du règlement 994-2025 sur docweb.gatineau.ca, le budget 2026 et la page de l'évaluation foncière, plus 2 autres pages) : **« Conditions d'utilisation »**, https://www.gatineau.ca/portail/default.aspx?p=conditions_utilisation :

> « Vous devez tenir pour acquis que tout élément que vous visualisez ou lisez dans le présent site Web est, sauf mention contraire, protégé par droits d'auteur et ne peut être utilisé sans l'autorisation écrite de la Ville de Gatineau, sauf par vous à des fins non commerciales, pourvu que vous n'en modifiiez pas le contenu et que vous ne retiriez de celui-ci aucun avis relatif aux droits d'auteur ou autres droits de propriété intellectuelle. Il vous est interdit de copier ou de publier, pour rediffusion à des tiers ou à des fins commerciales, la moindre partie du contenu. »

La publication dans un dépôt public paraît relever de la « rediffusion à des tiers » que la page interdit. Un règlement municipal est un texte juridique ; aucun décret ne règle sa reproduction comme TR/97-5 le fait des lois fédérales.

**STO** (5 captures) : https://www.sto.ca/conditions-dutilisation/ mène, pour l'agent, à la page anglaise https://www.sto.ca/en/sto/terms-of-use/ :

> « The STO and its partners reserve all intellectual property rights to the information on this site. Any information and data appearing on this site may only be used for commercial or lucrative purposes with the express authorization of the STO and its partners. »

Seul l'usage commercial demande une autorisation.

**Hydro Ottawa** (2 captures) : **« Conditions d'utilisation »**, https://hydroottawa.com/fr/propos/politiques-et-conditions/conditions-dutilisation :

> « Sans l’autorisation écrite d’Hydro Ottawa, nul ne peut copier, redistribuer, reproduire ou republier, sous quelque forme que ce soit, les renseignements contenus dans ce site Web. Hydro Ottawa vous confère le doit [sic] limité d’imprimer et de copier ces renseignements exclusivement pour votre usage personnel à des fins non commerciales. »

### 3.6 Sites privés et organismes sans but lucratif (48 captures)

**TaxTips.ca** (29 captures, toutes citées : les contre-vérifications des cas de référence d'Ottawa, chacune la page de résultats entière du calculateur, environ 22 800 caractères de texte et une capture d'écran) : **« Reproduction of Copyrighted Information on TaxTips.ca »**, https://www.taxtips.ca/contact.htm#repro :

> « All content, tables and calculators on our website are protected by copyright. »
> « Chatbots or individuals may reproduce up to 3,000 characters of content from articles on our web site. The conditions are that you: »
> « do not modify the content »
> « reproduce the information accurately, including any hyperlinks and »
> « acknowledge TaxTips.ca as the source of the information, with a link to www.TaxTips.ca if the information is reproduced online. »
> « If you wish to reproduce a greater amount of content, then you must obtain written permission from TaxTips.ca, providing information about what content you want to use, and how and where it will be used. We normally reply within 2 business days »

(Une ligne par puce de la liste de la page.) Chaque capture dépasse les 3 000 caractères : il faut leur permission écrite, que le site dit donner d'ordinaire en deux jours ouvrables.

**Réponse de TaxTips.ca** (Boat Harbour Investments Ltd.), par courriel au mainteneur le 2026-12-02, le jour de la demande :

> « It sounds like you mean you’ll use the pdf of the results, that can be printed from the calculator. We’re fine with this, and with you sharing these pdf results publicly. »

La permission nomme le PDF que le bouton « Print » du calculateur imprime ; nos captures sont la page de résultats telle qu'elle s'affichait, sa capture d'écran et son texte, avec les mêmes résultats. Le mainteneur la tient pour valable pour elles (décision du 2026-12-02), sans écrire de nouveau à TaxTips : les 29 captures restent, et `data/captures/README.md` nomme TaxTips.ca comme leur source, avec un lien, comme ses conditions le demandent.

**Centris** (6 captures, statistiques de prix par secteur de Gatineau, texte seulement, aucune citée par une donnée) : **« Conditions d’utilisation »**, https://www.centris.ca/fr/politique-confidentialite-conditions-utilisation :

> « Par les présentes, Centris vous octroie une licence personnelle, limitée, révocable, non-transférable, incessible et non-exclusive afin d’accéder et d'utiliser le Contenu situé dans les portions publiquement accessibles du Site Web uniquement à des fins personnelles, non-commerciales et non-lucratives, et en conformité avec les objectifs du Site Web. »
> « Sauf pour ce qui est spécifiquement décrit ci-dessus, il est interdit de copier, d’imiter, de reproduire, de republier, de télécharger, d’afficher, de transmettre, de modifier, d’indexer, de cataloguer, de fusionner avec toute donnée, de prendre une copie image miroir, de distribuer ou redistribuer, de quelque façon que ce soit, le Site Web et son Contenu, en tout ou en partie, sans le consentement écrit exprès et préalable de Centris. Il est également interdit de procéder à du « grattage d’écran » ou du « grattage de données » et toute autre activité, automatisée ou non, destinée, directement ou indirectement, à collecter, stocker, copier, reproduire, réorganiser ou manipuler le Contenu, sous peine de constituer une violation du droit d'auteur et des présentes Conditions. »

Les conditions les plus fermes de toutes : elles interdisent la republication, et le relevé automatisé lui-même. Chaque capture porte « © Centris 2026. Tous droits réservés. »

**Zumper** (2 captures, loyers médians d'Ottawa et de Gatineau, avec capture d'écran, aucune citée) : **« Terms and Conditions »**, https://www.zumper.com/terms-and-conditions (lue par extraits ; le site ne sert son texte que par script) :

> « you may use the Services, and download, access and print the Site Content, only in reasonable limited quantities »
> « for your personal, non-commercial use; »
> « Except as expressly permitted above, modification, reproduction, redistribution, republication, »
> « is strictly prohibited without the prior written permission of Zumper. »
> « to "crawl", "scrape" or "spider" any page of the Website or Services »

(le dernier extrait est l'un des usages que les conditions interdisent).

**Chambre immobilière d'Ottawa (OREB)** (1 capture, l'activité du marché d'octobre 2026, texte seulement, non citée) : **« Terms of Use »**, https://www.oreb.ca/terms-of-use/ :

> « All materials on this site are protected by copyright laws. This website and database are owned by the Ottawa Real Estate Board (OREB). Listing content and other data available on this site are intended for the private, non-commercial use by individuals. Any commercial use of the listing content or data in whole or in part, directly or indirectly, is specifically forbidden. »
> « However, listing content may not be modified or altered in any respect, merged with other data, or published in any form, in whole or in part. The prohibited uses include “screen scraping”, “database scraping” and any other activity intended to collect, store, reorganize, or manipulate data on the pages produced by, or displayed on, this site. »

**APCIQ** (1 capture, le baromètre du marché de Gatineau du 3e trimestre 2026, le texte entier du PDF, non citée) : pas de page de conditions trouvée (apciq.ca ne répond pas à l'agent), mais le PDF capturé le dit lui-même (`data/captures/2026-11-30-apciq-barometre-gatineau-2026-t3/text.txt`, retirée du dépôt le 2026-12-02, encadré « Copyright, termes et conditions ») :

> « © 2025 Association professionnelle des courtiers immobiliers du Québec. Tous droits réservés. Le contenu de cette publication est protégé par le droit d'auteur et est la propriété de l’Association professionnelle des courtiers immobiliers du Québec. Toute reproduction de l’information qui s’y retrouve, en tout ou en partie, directement ou indirectement, est strictement interdite sans l’autorisation préalable écrite du titulaire du droit d'auteur. »

(Les retours à la ligne du PDF sont remplacés par des espaces.)

**Protégez-Vous** (1 capture, primes d'assurance habitation, avec capture d'écran, non citée) : **« Conditions d'utilisation et engagements »**, https://www.protegez-vous.ca/pv/conditions-d-utilisation-et-engagements :

> « Sauf pour une utilisation personnelle à des fins non commerciales, il est interdit d’utiliser, copier, modifier, distribuer, transmettre, diffuser, représenter, reproduire, transférer, publier, télécharger, traduire, de créer de nouvelle œuvre à partir de, vendre ou d’aucune manière exploiter toute information, logiciel, produit ou service offert sur les sites des Éditions Protégez-Vous. »

Une exception, pour le partage : « Il est permis de partager les titres, les images et les résumés des articles publiés ainsi que les communications de presse des Éditions Protégez-Vous. »

**Groupement des assureurs automobiles (GAA)** (4 captures, 2 citées) : **« Conditions d'utilisation »**, https://gaa.qc.ca/fr/conditions-dutilisation/ :

> « Vous pouvez copier, imprimer, télécharger, ou transmettre une partie du contenu, en mentionnant la source le cas échéant pour une utilisation personnelle seulement. »
> « Vous ne pouvez commercialiser, reproduire, modifier ou créer des œuvres dérivées, distribuer, vendre, transférer, présenter publiquement, communiquer au public ou mettre à la disposition de tiers le contenu ou une partie de ce contenu. »

**Bureau d'assurance du Canada (BAC)** (2 captures, citées) : aucune page de conditions trouvée (les adresses essayées mènent à l'accueil ou à une page 404). Les captures portent « © 2026 BUREAU D’ASSURANCE DU CANADA, TOUS DROITS RÉSERVÉS ». Incertain.

**Enbridge Gas** (1 capture, l'avis du tarif 1, texte seulement, citée) : **« Terms of Use »**, https://www.enbridgegas.com/terms-of-use :

> « Except as expressly permitted in these Terms of Use, no portion of the Website or its contents, including trademarks, logos and service marks, may be reproduced in any form, or by any means, without prior written permission from the Companies, or the applicable third party »

Le même tarif est publié par la CEO, dont Enbridge dépose les demandes (rds.oeb.ca, section 3.4).

**Garderie Ami Câlin** (1 capture, ses tarifs, avec capture d'écran, citée par `data/sources.json`) : aucune page de conditions ; le pied de page porte « © 2026 Garderie Ami Câlin · Aylmer, Gatineau QC · Tous droits réservés ». Une petite entreprise privée, et le seul exemple d'un tarif non subventionné : rien n'autorise la reproduction, rien d'autre ne l'interdit expressément. La page nomme sa directrice.

## 4. Les captures les plus exposées

Du plus exposé au moins exposé, selon ce que disent les textes :

1. **Les 11 captures de sites privés qui interdisent expressément la reproduction, et qu'aucune donnée ne cite** : Centris (6), Zumper (2), OREB (1), APCIQ (1), Protégez-Vous (1). Centris, Zumper et l'OREB interdisent en plus le relevé automatisé. Elles n'ont servi qu'à la recherche (`proprietaires.md` pour Centris, l'OREB, l'APCIQ et Protégez-Vous, `loyers.md` pour Zumper ; cinq des six captures de Centris ne sont nommées nulle part) : les retirer ne casse aucun test ni aucun lien du site.
2. **TaxTips (29)** : une limite chiffrée (3 000 caractères) que chaque capture dépasse, et une procédure de permission simple et rapide. Toutes sont citées par les cas de référence : les retirer casserait le check.
3. **Le gouvernement du Québec et ses organismes (127)** : l'interdiction générale de Québec.ca, de Revenu Québec, de Retraite Québec et du CSSPO, une procédure d'autorisation (15 jours ouvrables pour Québec.ca). La plupart sont citées. Les plus complètes : les formulaires entiers de Revenu Québec et les 29 pages de résultats du calculateur du ministère des Finances.
4. **La SCHL (11), la Ville d'Ottawa (16), la Ville de Gatineau (15), Hydro Ottawa (2), le GAA (4), Enbridge (1), le BAC (2), la Garderie Ami Câlin (1)** : des conditions générales qui interdisent la republication, sur des documents publics (budgets, règlements, avis de tarif, statistiques) dont le dépôt ne garde souvent qu'une page de texte.
5. **Les captures d'écran de canada.ca et d'ontario.ca** : le texte est permis à des fins non commerciales, mais les symboles officiels ne le sont jamais sans autorisation, et ces captures d'écran les montrent.
6. **Le fédéral, l'Ontario, la SAAQ et la STO pour le texte, Statistique Canada, les lois fédérales** : permis à des conditions que le dépôt peut remplir (la source, l'URL, l'exactitude, l'avis de la Couronne), sous la réserve du mot « commercial ».

## 5. Les options pour les captures

Une règle d'abord : `AGENTS.md` dit d'une capture « Never edit, replace or delete a committed capture: capture again under a new id, then point the citation to it. » Toute option qui retire une capture, ou un de ses fichiers (la capture d'écran), change une capture engagée : elle demande une décision explicite du mainteneur, écrite comme telle (dans `docs/architecture.md`, en complément de D4, et dans `AGENTS.md`), et aucun agent ne la prend seul. Et comme les captures sont engagées dans 40 commits, les retirer de l'arbre ne les retire pas du dépôt : l'historique les garde, et un dépôt public publie son historique.

**Option A : tout publier tel quel**, avec une note qui dit que les captures restent sous les conditions de leurs éditeurs (section 6) et qu'elles sont retirées sur demande. Ce que la spec prévoit, sans rien changer au check ni aux liens du site. Contre : contraire aux conditions écrites de Centris, Zumper, l'OREB, l'APCIQ, Protégez-Vous, TaxTips, du Québec et des villes ; l'avis d'un seul éditeur peut rendre tout le dépôt indisponible (section 2), et ce qui est publié reste dans les copies.

**Option B : retirer les captures les plus exposées avant la publication.** Pour les 11 captures non citées (section 4, point 1), rien d'autre ne change : aucun test, aucun lien. Pour les retirer aussi de l'historique, deux voies :
- *Réécrire l'historique* (`git filter-repo --path data/captures/<id> --invert-paths`, une fois, juste avant de rendre le dépôt public) : chaque commit depuis le premier qui touche une capture retirée (le 26 novembre, pour Zumper) change d'empreinte ; chaque clone (le VPS, les worktrees des agents, la file) doit être recloné ou remis sur le nouvel historique ; les empreintes de commit citées dans la documentation (une dizaine dans `roadmap.md`, une dans `hardslice-friction.md`) ne mènent plus nulle part. À faire une seule fois, avec toutes les autres retraites décidées, et jamais après la publication (les copies garderaient l'ancien historique).
- *Publier un nouvel historique* : un dépôt public qui part d'un seul commit, l'état du jour sans les captures retirées, le dépôt privé gardé comme archive. Plus simple et sans risque pour les clones, mais l'histoire du projet, construite tâche après tâche par les agents, disparaît du dépôt public, alors qu'elle fait partie de la vitrine de HardSlice.

**Option C : le texte seulement.** Retirer les 284 captures d'écran (153 Mo, 90 % du dossier) du dépôt public, garder `text.txt`, `meta.json` et `amounts.json`. Le check passe (aucun test ne lit une capture d'écran) ; le dossier des captures passe de 170 Mo à moins de 20 Mo, et le dépôt maigrit d'autant si l'historique est réécrit (depuis le premier commit de captures, le 24 novembre) ; les symboles officiels sortent du dépôt. Contre : la preuve visuelle (la page telle qu'elle s'affichait) n'est plus publique ; elle reste dans le dépôt privé ou une archive. Le texte reste une reproduction : C ne règle ni Québec, ni TaxTips, ni les privés. Même réécriture d'historique que B.

**Option D : l'URL et l'empreinte seulement** (`meta.json`) pour les captures à risque. Quiconque retélécharge la source vérifie l'empreinte ; mais le texte cité n'est plus dans le dépôt, la page a pu changer, et le check échoue pour toute capture citée (`CapturedCitations`). Ne vaut que pour les captures non citées, où B fait mieux.

**Option E : demander les autorisations avant le lancement** : TaxTips (deux jours ouvrables, d'après sa page), le gouvernement du Québec (formulaire en ligne, 15 jours ouvrables, pour toutes ses captures à la fois si possible, en expliquant le but de vérification et l'absence de fins commerciales), Revenu Québec (formulaire LE-421, une licence qui peut être payante d'après sa page), la Ville de Gatineau, la Ville d'Ottawa, la SCHL. Chaque réponse positive retire un risque sans rien retirer du dépôt ; chaque refus ramène à B, C ou D pour cet éditeur. Elle coûte du temps au mainteneur et peut retarder P7.

**Option F : les captures dans un dépôt à part** (un sous-module, public ou privé). Le dépôt du code se publie sans risque, mais un sous-module privé casse le check et les liens du site pour qui clone le dépôt public, et un sous-module public ne fait que déplacer la question.

## 6. Les licences

Rien n'est sous licence aujourd'hui : sans licence, un dépôt public se lit mais ne se réutilise pas. Trois choses distinctes à licencier, ou non :

1. **Le code** (`src/`, `tests/`, `tools/`, `web/`, `scripts/`, `.railway/`).
2. **Nos données et nos textes** : les fichiers de `data/` (hors `data/captures/`), leur structure, leurs interprétations et leurs justifications, les cas de référence, `docs/`, les textes du site (`web/src/i18n/`).
3. **Ce qui n'est pas à nous** : les captures, et les extraits cités (le champ `quote` de chaque citation, les citations de `docs/`). Aucune licence du dépôt ne peut les couvrir.

**Pour le code :**

| Licence | Ce qu'elle permet | Pour une vitrine de HardSlice |
|---|---|---|
| MIT | Tout usage, même commercial et fermé, à condition de garder l'avis du droit d'auteur et la licence | Celle de HardSlice lui-même (`LICENSE` de son dépôt, et `<license type="expression">MIT</license>` de son paquet NuGet) : quiconque copie un module, un test ou un script le fait sans friction ; la plus connue, la plus courte |
| Apache-2.0 | Comme MIT, plus une licence explicite des brevets et un fichier `NOTICE` que les redistributions gardent | Plus longue ; son `NOTICE` aiderait à porter la mention des captures, mais le README de `data/captures/` le fait aussi bien ; diffère de HardSlice |
| AGPL-3.0 | Usage libre, mais tout service en ligne bâti sur le code modifié doit publier ses sources | Empêche un clone fermé du site, si le mainteneur craint qu'un tiers monétise le calculateur avant lui ; décourage justement la réutilisation des motifs de code que la vitrine veut montrer, et beaucoup d'entreprises l'excluent |

**Pour nos données et nos textes :**

| Licence | Ce qu'elle permet | Pour ce projet |
|---|---|---|
| CC BY 4.0 | Tout usage, même commercial, en citant la source | La plus simple ; la même logique que les licences des gouvernements (attribuer, ne pas laisser croire à un appui) ; un tiers peut reprendre les valeurs et leurs citations en nommant Ottawa vs Gatineau |
| ODbL 1.0 | Une licence de base de données : attribution, et partage à l'identique de toute base dérivée publiée | Pensée pour une grande base comme OpenStreetMap ; lourde pour une quarantaine de fichiers JSON ; le partage à l'identique gêne la réutilisation dans un projet sous une autre licence |
| CC0 1.0 | Domaine public, sans condition | Réutilisation maximale, mais aucune attribution exigée, alors que la crédibilité du site tient à la traçabilité de ses chiffres |

**Comment dire que les captures restent sous les conditions de leurs éditeurs.** Un fichier `data/captures/README.md`, en français puis en anglais, qui dirait en substance (à relire par le mainteneur) :

- que chaque dossier est une copie d'une page ou d'un document publié par un tiers, prise à la date de `capturedAt` de son `meta.json`, à l'adresse de `requestedUrl` ou de `finalUrl`, pour vérifier les valeurs que le site cite (`data/sources.json`) ;
- que ces copies ne sont pas couvertes par les licences du dépôt et restent sous les droits et les conditions de leurs éditeurs, avec un tableau des éditeurs et de l'adresse de leurs conditions (celles de la section 3) ;
- qu'elles ne sont pas des versions officielles, que les textes officiels ont préséance, et que le site n'est affilié à aucun éditeur (la mention de la spec, section 6) ;
- les mentions que demandent les éditeurs qui permettent la reproduction : « Reproduction de la version disponible à <URL> » (canada.ca), « © Imprimeur du Roi pour l’Ontario, <année> » (ontario.ca), « Adapté de Statistique Canada, <produit>, <date de référence>. Cela ne constitue pas une approbation de ce produit par Statistique Canada. » (Statistique Canada), la source de chaque capture de la SAAQ ;
- une adresse pour demander le retrait d'une capture, et l'engagement de le faire.

Un fichier non capture dans `data/captures/` ne gêne aucun test : `ReferenceCasesTests` n'énumère que les fichiers d'une capture nommée, et l'empreinte de l'édition (`ReferenceEdition`) exclut `data/captures/`. Il ne change pas non plus le décompte de la section 1, qui ne parcourt que les dossiers.

À la racine : `LICENSE` (MIT, le code), `LICENSE-DATA` ou `data/LICENSE` (CC BY 4.0, nos données et `docs/`), et un paragraphe du `README.md` de la racine que la tâche 5.15 écrira, qui dit quelle licence couvre quel dossier et renvoie au README des captures pour ce qui n'est pas à nous.

## 7. Recommandation

1. **Licences** : le code sous **MIT**, comme HardSlice ; nos données (`data/` hors `data/captures/`), `docs/` et les textes du site sous **CC BY 4.0**, les extraits cités et les captures exclus ; un `data/captures/README.md` comme en section 6. Si le mainteneur veut empêcher un clone fermé et monétisé du site, AGPL-3.0 pour le code, au prix de la réutilisation que la vitrine recherche.
2. **Les 11 captures de Centris, Zumper, l'OREB, l'APCIQ et Protégez-Vous ne sont pas publiées** (option B) : leurs conditions l'interdisent en toutes lettres, et aucune donnée ne les cite. `proprietaires.md` et `loyers.md` gardent leurs courts extraits et l'adresse de chaque page ; le mainteneur dira s'il faut les réduire aussi. Cela demande la décision explicite du mainteneur (`AGENTS.md`), et une réécriture de l'historique, une seule, juste avant de rendre le dépôt public, après les réponses aux demandes du point 3.
3. **Demander les permissions avant le lancement** (option E) : TaxTips d'abord (29 captures citées, réponse rapide annoncée), puis le gouvernement du Québec (un seul formulaire pour toutes ses captures si possible, Revenu Québec à part), la Ville de Gatineau, la Ville d'Ottawa et la SCHL. Un refus de TaxTips se règle en remplaçant ses contre-vérifications par une autre (une tâche des cas, décision du mainteneur), un refus du Québec par l'option C ou D pour ses captures.
4. **Les captures d'écran** : les garder pour l'instant, la preuve visuelle étant le cœur de D4, mais savoir que l'avis de canada.ca et les conditions d'ontario.ca interdisent la reproduction des symboles officiels sans autorisation, et que l'option C les retire toutes d'un coup, si la réécriture du point 2 a lieu de toute façon. Décision du mainteneur.
5. **Ce qui reste à faire par le mainteneur** : relire dans son navigateur les trois pages lues ici dans une copie archivée (Ville d'Ottawa, Revenu Québec, SAAQ) et celles que l'agent n'a pas pu lire (RAMQ, AMF, LégisQuébec, Hydro-Québec, ARSF, CEO, SEFM, BAC, TAL, Régie de l'énergie, CDPDJ, centres de services scolaires) ; dire si le dépôt et le site sont « non commerciaux » au sens des conditions ; et, s'il le juge utile, demander à un juriste si l'utilisation équitable couvre la publication des captures.

## 8. Ce que la décision change

- **La spec** : la réponse à la question 4, et peut-être la phrase « données et captures comprises » de la section 7 si des captures restent privées.
- **`docs/architecture.md`** : un complément de D4 qui dit quelles captures le dépôt public garde, sous quelle forme (avec ou sans capture d'écran), et la règle pour une capture nouvelle d'un site dont les conditions interdisent la reproduction (ne pas la prendre, ou la garder hors du dépôt public).
- **`AGENTS.md`** : l'exception à « Never edit, replace or delete a committed capture » pour la publication, et, pour l'avenir, la consigne de lire les conditions d'un site avant d'y capturer une page qui servira de valeur citée.
- **La roadmap** : P7 et la tâche 5.15 (le `README.md` de la racine, les licences, la réponse à la question 4) ; une tâche de plus si une réécriture de l'historique est décidée (la faire, puis remettre chaque clone et chaque worktree des agents sur le nouvel historique), et une tâche des cas si des contre-vérifications de TaxTips doivent être remplacées.
- **Le site** : rien si toutes les captures citées restent ; les liens de `captureUrl` ne s'ouvrent qu'une fois le dépôt public.
