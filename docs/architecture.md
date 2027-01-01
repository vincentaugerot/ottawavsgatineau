# Ottawa vs Gatineau : architecture

Décisions prises avec le mainteneur le 24 novembre 2026, avant la première ligne de code. Chaque décision donne son pourquoi et les options écartées. Une décision ne change que par une nouvelle entrée datée dans ce fichier.

La spec produit est dans [`product/spec.md`](product/spec.md), la feuille de route dans [`product/roadmap.md`](product/roadmap.md), les frictions avec HardSlice dans [`hardslice-friction.md`](hardslice-friction.md).

## En bref

| Sujet | Décision |
|---|---|
| Données de référence (barèmes, tarifs, loyers) | Fichiers JSON versionnés dans le dépôt (`data/`), embarqués dans l'API et lus au démarrage. Aucune copie en base. |
| Base de données | PostgreSQL pour les écritures seulement (liste d'attente). Base `ottawavsgatineau` dans le PostgreSQL du projet Railway `canada`, en `us-east4`, créée par le mainteneur (complément de D2 du 30 novembre 2026). |
| Confiance | Chaque valeur cite sa source et porte trois mesures fixées par nous : autorité de la source, interprétation, vérification. Le niveau affiché en découle. |
| Capture des sources | Script Playwright du dépôt, lancé par les agents. Contre-vérification par le mainteneur avec codex, hors de la file. |
| Exactitude | Cas de référence écrits et relevés sur les oracles officiels avant le code, tests qui ne changent jamais leurs valeurs attendues. |
| Calcul | Dans l'API .NET (HardSlice), seule implémentation. `GET /comparisons`, l'état du foyer dans l'URL. |
| Front | Astro, prérendu statique, `/fr/` d'abord, `/en/` prévu dès la structure. |
| Hébergement | Projet Railway `ottawavsgatineau` : un service API, un service front. Cloudflare comme registraire et DNS. |
| Année | 2026 d'abord, puis 2027 ajoutée avant le lancement comme première mise à jour annuelle. |
| Coût | Environ 3 à 5 $ US par mois, domaines compris. |

## D1. Les données de référence sont des fichiers JSON du dépôt, lus par l'API

**Décision.** Les barèmes fiscaux, les taux de cotisation, les tarifs (garde, électricité, transport, immatriculation) et les loyers par quartier sont des fichiers JSON dans `data/`, un fichier par année, juridiction et sujet :

```text
data/
  sources.json                    registre des sources (une entrée par document cité)
  2026/federal/income-tax.json    barème fédéral 2026
  2026/federal/payroll.json       RPC, AE
  2026/ontario/income-tax.json
  2026/quebec/income-tax.json
  2026/quebec/payroll.json        RRQ, RQAP
  2026/gatineau/transit.json
  ...
  captures/<captureId>/           preuve de chaque relevé (voir D4)
  reference-cases/2026/           cas de référence (voir D5)
```

Le projet web les embarque comme ressources (`EmbeddedResource`) : le binaire déployé contient exactement les fichiers que les tests ont lus. Au démarrage, l'API les lit, vérifie chaque règle (une valeur sans citation, une tranche qui ne monte pas, un taux hors de [0, 1] arrêtent le démarrage avec le fichier et le chemin fautifs) et les garde en mémoire sous forme de value objects du domaine. Le calcul ne lit jamais la base.

Chaque nombre est une valeur citée, jamais un nombre nu :

```json
{
  "basicPersonalAmount": {
    "value": 12345,
    "citation": {
      "source": "cra-indexation-2026",
      "quote": "texte exact copié de la source",
      "location": "tableau 1, ligne « Montant personnel de base »",
      "capture": "2026-11-25-cra-indexation-2026",
      "interpretation": { "level": 1, "justification": "montant lu tel quel dans le tableau" },
      "verification": { "status": "captured", "by": "agent", "on": "2026-11-25" }
    }
  }
}
```

(Valeurs et identifiants d'illustration : la forme exacte est fixée par la tâche qui écrit le schéma.)

**Pourquoi.**
- Le chiffre testé est le chiffre servi : aucune étape entre les fichiers vérifiés et le calcul en production.
- La mise à jour annuelle est une modification de fichiers, relue dans un diff git qui sert de trace : copier `data/2026` vers `data/2027`, changer les valeurs avec leurs citations, ajouter les cas de référence 2027, faire passer le check.
- Les agents de la file travaillent dans le dépôt : ils écrivent les données là où l'API les lit, sans accès à une base de production.
- Le simulateur ne dépend pas d'une base : pas de démarrage à froid, pas de panne de base qui casse le site.

**Options écartées.**
- *Tout dans un PostgreSQL serverless qui s'éteint au repos (Neon).* Gratuit, mais le premier visiteur après 5 minutes sans trafic attend le réveil de la base (mauvais pour le mobile et le référencement), un trafic continu dépasse les 100 CU-heures gratuites par mois, et la base servirait des données copiées que les tests n'ont pas lues.
- *Tout dans un PostgreSQL managé classique (Railway), avec une copie des fichiers en base.* Choisie un temps, puis écartée le 24 novembre 2026 : une commande d'import, des tables et une migration à chaque changement de forme d'un barème, pour servir les mêmes valeurs que les fichiers, avec un risque d'écart entre ce qui est testé et ce qui est servi. Rien ne s'écrit dans ces données entre deux versions : la base n'apporte rien.
- *Les valeurs en code C#.* Vérifiées par le compilateur, mais la citation de chaque valeur y devient du bruit, les fichiers ne se publient pas tels quels comme données ouvertes, et la mise à jour mélange données et code.

**Coût.** 0 $.

## D2. PostgreSQL ne sert qu'aux écritures

**Décision.** HardSlice impose PostgreSQL et EF Core : on les garde, pour ce qui s'écrit vraiment. En v1, la liste d'attente du rapport détaillé (agrégat `WaitlistSignup`) ; plus tard, les scénarios enregistrés. La base `ottawavsgatineau`, avec un rôle à elle, vit dans le PostgreSQL (`pgvector`) du projet Railway `side-hub`. Le mainteneur la crée. Les services du projet `ottawavsgatineau` la joignent par son adresse publique (le réseau privé de Railway ne traverse pas les projets) : seules les inscriptions passent par là. L'API démarre et calcule sans base joignable. Les tests d'intégration gardent leur PostgreSQL de Testcontainers, comme tout projet HardSlice.

**Pourquoi.** Une instance existe déjà : ajouter une base ne coûte rien. Les services du site restent dans leur propre projet, séparés de SideHub.

**Options écartées.**
- *Neon Free.* Gratuit aussi, mais un compte et une plateforme de plus pour une table.
- *Un nouveau PostgreSQL dans le projet `ottawavsgatineau`.* Réseau privé, mais environ 1 $ par mois pour une seule table.
- *Les services du site dans le projet `side-hub`.* Réseau privé, mais le site et SideHub partageraient leurs déploiements et leurs incidents.

**Coût.** 0 $, plus quelques centimes de trafic sortant pour les inscriptions.

**Complément du 30 novembre 2026 (P4) : la base dans le projet `canada`.** Décision du mainteneur en faisant P4. Il remplace, pour la base, l'instance de `side-hub` ci-dessus :
- **La base `ottawavsgatineau`, avec un rôle à elle, vit dans le PostgreSQL du projet Railway `canada`**, une instance que le mainteneur partage entre ses projets canadiens, chacun avec sa base et son rôle. Elle est en `us-east4`, comme l'API. Les services du projet `ottawavsgatineau` la joignent toujours par son proxy TCP public (le réseau privé ne traverse pas les projets).
- **Pourquoi pas `side-hub`.** Son instance `pgvector` est en `europe-west4` : les courriels de la liste d'attente auraient été gardés aux Pays-Bas, et chaque inscription aurait traversé l'Atlantique. Surtout, son image (`pgvector/pgvector:pg18`) ne sert pas TLS : la connexion avec `SSL Mode=Require` est refusée (« No SSL enabled connection from this host is configured », relevé le 30 novembre 2026), et sans TLS les courriels passeraient en clair sur Internet. Activer TLS sur cette instance aurait touché la base de production de SideHub.
- **Le chiffrement.** L'instance de `canada` part de l'image `ghcr.io/railwayapp-templates/postgres-ssl:18`, qui sert TLS d'office (TLS 1.3 vérifié sur son proxy le 30 novembre 2026, certificat autosigné). La chaîne de connexion garde `SSL Mode=Require`, qui chiffre sans valider le certificat (Npgsql 10) : jamais `Prefer`, qui retombe en clair sur une base sans TLS.
- **Ce qui ne change pas.** Les courriels restent gardés hors du Québec (aux États-Unis) : l'évaluation des facteurs relatifs à la vie privée de la loi québécoise et la politique de confidentialité doivent le couvrir avant la première inscription réelle (4.11, 5.14).
- **Coût.** Celui de l'instance, partagé entre les projets du mainteneur au Canada ; aucun service de plus dans le projet `ottawavsgatineau`.

## D3. La confiance : une grille fixée par nous, sur chaque valeur

**Décision.** Chaque valeur qui sert au calcul cite sa source, et sa confiance se décompose en trois mesures que l'agent qui la relève doit justifier en une phrase chacune.

1. **Autorité de la source**, fixée une fois par source dans `data/sources.json` :
   - **A** : l'organisme qui fixe la valeur (loi, règlement, barème ou formulaire de l'ARC ou de Revenu Québec, ministère des Finances, grille d'Hydro-Québec, décision de la Commission de l'énergie de l'Ontario, tarifs d'OC Transpo, de la STO, de la SAAQ, d'un service de garde subventionné) ;
   - **B** : un organisme public qui mesure sans fixer (SCHL, Statistique Canada, Institut de la statistique du Québec) ;
   - **C** : une source privée reconnue (rapport de loyers affichés, Bureau d'assurance du Canada, CAA) ;
   - **D** : notre propre estimation, avec sa méthode écrite dans `docs/methods/`.
2. **Interprétation**, sur chaque citation :
   - **1** : la valeur est lue telle quelle (un taux, un seuil, un tarif) ;
   - **2** : elle est dérivée par un calcul simple et écrit (proratisation, mensuel vers annuel, indexation publiée) ;
   - **3** : c'est une règle interprétée d'un texte (par exemple le traitement d'un résident de Gatineau qui travaille à Ottawa).
3. **Vérification**, sur chaque citation :
   - **capturée** : relevée par un agent avec le script de capture (D4) ;
   - **contre-vérifiée** : retrouvée par le mainteneur, avec codex, depuis la source et sans partir de la première capture ;
   - **revue** : une interprétation 3 lue et acceptée par le mainteneur.
   - **contestée** : le mainteneur n'a pas retrouvé la valeur en contre-vérifiant ; elle reste « À confirmer » jusqu'à une nouvelle capture.

**Niveau affiché**, calculé par le domaine (jamais écrit à la main) :
- **À confirmer** : la citation n'est pas contre-vérifiée, ou elle est contestée, ou son interprétation est 3 sans revue, ou c'est un prix courant dont la durée de validité est passée ;
- sinon **Officiel** pour une autorité A ou B, **Estimation** pour C ou D.

Un poste du résultat prend le niveau le plus faible de ses valeurs (Officiel, puis Estimation, puis À confirmer) et la date de relevé la plus ancienne, et liste toutes ses sources. Les valeurs d'une année d'imposition ne vieillissent pas ; un prix courant (loyer affiché, essence, assurance) porte une durée de validité.

Le niveau de chaque valeur et la liste des citations à contre-vérifier (les interprétations 3 d'abord) se lisent dans l'API : le mainteneur sait toujours ce qui attend son œil.

**Pourquoi.** Le mainteneur veut la confiance la plus grande possible et la décider lui-même. Une étiquette seule (« officiel ») ne dit pas pourquoi ; la grille le dit, se vérifie par des tests et ne laisse aucune place au jugement non écrit d'un agent.

**Options écartées.**
- *Une étiquette unique par valeur* (officiel, à confirmer, estimation) écrite par l'agent : invérifiable, et rien ne distingue une source douteuse d'une lecture douteuse.
- *La contre-vérification par un second agent de la file.* Le mainteneur préfère la faire lui-même avec codex, qui part d'un autre modèle.

**Coût.** 0 $.

**Complément du 30 novembre 2026 : une contre-vérification allégée, qui ne bloque plus la publication.** Décision du mainteneur, la vérification de chaque valeur à la main lui paraissant démesurée pour l'enjeu. Il remplace, pour ce qu'il nomme, la règle de publication de la spec (section 4) :
- **La contre-vérification est celle de codex**, que le mainteneur lance sur la procédure de [`sources/contre-verification.md`](sources/contre-verification.md) : ce que codex retrouve depuis la source passe `counter-checked`, sans relecture. Le mainteneur ne lit que les exceptions : chaque citation `disputed`, qu'une tâche de la file reprend par une capture nouvelle, et chaque interprétation 3, qu'il passe `reviewed` ou laisse « À confirmer ».
- **La publication n'attend plus la contre-vérification** : chaque poste paraît avec le niveau que le domaine calcule, « À confirmer » tant que ses valeurs ne sont pas contre-vérifiées, et le site dit ce que ce niveau veut dire. Le niveau affiché dit déjà la vérité au lecteur, et cacher un poste fausserait « ce qu'il reste ». Le lancement (5.15) n'attend plus P3 ; la contre-vérification relève les niveaux au fil de l'eau, avant comme après lui.
- **La grille, les statuts et le calcul du niveau ne changent pas.**

**Complément du 9 décembre 2026 : la seconde lecture d'un autre agent suffit.** Décision du mainteneur. Le complément du 30 novembre confiait déjà la contre-vérification à codex, qui l'écrivait sous le nom du mainteneur ; deux causes laissaient pourtant la plupart des postes « À confirmer » : les sites qui refusent les outils (Revenu Québec, `ottawa.ca`), et les interprétations 3 qui attendaient la relecture du mainteneur. Un badge sur presque chaque ligne n'apprend plus rien au lecteur, et le site dit déjà qu'il est une simulation. Pour ce qu'il nomme, ce complément remplace celui du 30 novembre :
- **La contre-vérification est une seconde lecture** de la source en ligne, sans partir de la capture, par le mainteneur ou par un agent autre que celui qui a relevé la valeur (codex, Claude ou un autre, dans une session à part, jamais la tâche de la file qui a capturé). Un agent écrit `"by": "agent"` et se nomme dans la `note`, avec ce qu'il a retrouvé : le domaine refuse un autre statut que `captured` posé par un agent sans note (`Verification`).
- **L'agent qui contre-vérifie juge aussi les interprétations 3** : il passe `reviewed` celle dont il accepte la lecture, `disputed` celle qu'il refuse, avec sa note. Le mainteneur ne lit plus que les citations `disputed`.
- **« À confirmer » ne désigne plus que l'incertitude réelle** : une valeur pas encore relue, contestée, un prix courant périmé, ou une règle qui n'est pas encore en vigueur, comme une mesure annoncée sans loi adoptée (le crédit québécois pour l'accès à la propriété), que l'agent laisse `counter-checked` sans la passer `reviewed`, avec une note qui le dit.
- **La part du mainteneur** : télécharger, depuis son navigateur, les documents des sites qui refusent les outils, une fois par an (`docs/sources/telechargement-navigateur.md`), pour qu'un agent les relise ; et décider des citations `disputed`. Une valeur publiée aussi par une source qui accepte les outils peut citer celle-là.
- **Les cas de référence suivent la même règle** : un agent autre que celui qui a écrit le cas refait ses relevés d'oracle (`counterCheck`) sous une capture à lui.
- **Les statuts déjà posés ne changent pas** : `"by": "maintainer"` reste sur ce que codex a contre-vérifié jusqu'ici.

*Options écartées.* Garder la relecture humaine de chaque interprétation 3 : le mainteneur est le goulot, pour un enjeu de comparateur. Retirer « À confirmer » : le niveau resterait faux pour ce qui est vraiment incertain. Laisser l'agent qui a capturé la valeur la contre-vérifier lui-même : la seconde lecture n'en serait plus une.

## D4. Capture des sources : un script Playwright du dépôt

**Décision.** Un script Node de `tools/capture/` (Playwright, Chromium sans interface, `--no-sandbox` car les agents tournent en root sur le VPS) ouvre une URL et écrit dans `data/captures/<captureId>/` :
- la capture d'écran de la page (ou de la zone citée) ;
- le texte de la page ;
- `meta.json` : URL, instant du relevé, statut HTTP, titre, empreinte SHA-256 du texte.

Pour un PDF, il garde l'empreinte du fichier et le texte de la page citée. Les agents l'utilisent pour chaque relevé, y compris les résultats des calculateurs officiels qui servent d'oracles (D5). Une citation renvoie à sa capture ; un test vérifie que chaque capture citée existe et que sa citation se trouve dans son texte.

La contre-vérification se fait hors de la file : le mainteneur lance codex sur la procédure de `docs/sources/contre-verification.md`, et codex passe le statut à « contre-vérifiée » dans le fichier de données.

**Complément du 30 novembre 2026 : le navigateur du mainteneur, piloté par Claude Desktop.** Décision du mainteneur, que les téléchargements à la main des sites qui refusent l'outil (complément du 24 novembre plus bas) épuisaient. Un tel PDF peut être téléchargé, ou une telle page imprimée en PDF, par Claude Desktop dans le navigateur du mainteneur, sur son Mac, pendant qu'il le regarde : c'est son navigateur, à un rythme humain, sans rien déguiser. Un captcha ou une vérification arrête la ligne, que le mainteneur fait lui-même ; jamais depuis le VPS, jamais par un navigateur déguisé, un service de captchas ni une copie d'archive. Les PDF arrivent sur le VPS dans `/root/ovg-captures/`, et l'agent de la file les enregistre avec `--file` (`acquisition: manual-download`). La procédure et le texte pour Claude Desktop : [`sources/telechargement-navigateur.md`](sources/telechargement-navigateur.md).

**Pourquoi.** Une preuve reproductible pour chaque valeur, sans serveur MCP à approuver dans une session sans surveillance. Chromium de Playwright est déjà installé sur le VPS.

**Options écartées.**
- *Le serveur MCP Playwright pour les agents de la file* : demande une approbation interactive, et ne laisse pas de preuve normalisée.
- *Des citations sans capture* : invérifiables une fois la page changée.

**Coût.** 0 $. Les captures font grossir le dépôt d'environ 100 à 300 Ko chacune.

**Complément du 24 novembre 2026 : PDF téléchargé à la main.** Revenu Québec répond HTTP 403 à l'outil (Chromium sans interface), depuis le VPS comme depuis le Mac du mainteneur, alors que ses PDF s'ouvrent dans un navigateur ordinaire. Décision du mainteneur pendant la tâche 1.10 : pour une source qui refuse l'outil, le mainteneur télécharge le PDF dans son navigateur, et `tools/capture` l'enregistre avec `--file`, sous son URL officielle. `meta.json` le dit (`acquisition` à `manual-download`, nom et date du fichier) et garde l'empreinte du PDF, que quiconque peut comparer en retéléchargeant le document. L'outil ne contourne jamais le blocage d'un site.

*Options écartées.* Les copies de web.archive.org : elles contournent le blocage, et n'ont pas les formulaires 2025 de Revenu Québec, seulement ceux de 2024. Modifier l'outil pour se faire passer pour un navigateur ordinaire : c'est contourner le blocage. Un PDF enregistré à la main sans l'outil : pas de `meta.json`, donc ni empreinte ni URL officielle.

**Complément du 26 novembre 2026 : un client HTTP honnête (`--http`).** Statistique Canada arrête Chromium sans interface par une « Vérification de sécurité » qui doit s'exécuter dans un navigateur (et son visualiseur de tableaux ne s'affiche pas toujours, même dans celui du mainteneur), mais sert ses pages, ses PDF et les fichiers CSV officiels de ses tableaux à un client HTTP ordinaire. Décision du mainteneur pendant la tâche 3.7 : `tools/capture --http` télécharge la source sans navigateur, sous un User-Agent qui dit qui il est (`ottawavsgatineau-capture/<version> (+https://github.com/vincentaugerot/ottawavsgatineau)`), et `meta.json` le dit (`acquisition` à `http`, le User-Agent envoyé dans `request`). Il garde l'empreinte du fichier tel que servi (`fileSha256`, même pour une page) ; le texte d'une page est celui de son HTML, rendu hors ligne sans ses scripts, sans capture d'écran. Pour un tableau, l'archive ZIP officielle : `--zip-entry` choisit son fichier de données, et `--csv-where <colonne>=<valeur>` ne garde dans `text.txt` que l'en-tête et les lignes citées, chacune telle que servie, les conditions écrites dans `meta.json` : quiconque retélécharge l'archive vérifie son empreinte et refait l'extraction. Quand Chromium reçoit un 403, l'outil le dit et propose `--http`, sans basculer seul : chaque capture dit comment elle a été prise.

Ce complément ne change pas la règle : l'outil ne contourne jamais le refus d'un site. Un site qui refuse aussi ce client honnête (Revenu Québec, LégisQuébec, la RAMQ répondent 403 à `--http` comme à Chromium) se cite par une autre source officielle qui accepte l'outil (le rapport « Dépenses fiscales » du ministère des Finances du Québec pour les règles de la TVQ, tâche 3.7), sinon par le téléchargement du mainteneur (`--file`), ou en demandant au site d'accepter l'outil, que son User-Agent nomme.

*Options écartées.* Se faire passer pour un navigateur ordinaire (User-Agent de Chrome, Chromium « furtif »), résoudre le défi de la vérification, changer d'adresse IP : c'est contourner un refus. Le mainteneur qui imprime chaque vue de tableau en PDF : le visualiseur ne s'affiche pas toujours, l'impression d'un tableau de 299 lignes et six colonnes coupe ses colonnes, et chaque relevé coûte du temps au mainteneur pour un fichier que le site sert de lui-même. Garder le CSV entier : 56 Mo pour le seul tableau des quintiles.

**Complément du 2 décembre 2026 : ce que le dépôt public garde.** Décision du mainteneur, sur la note [`research/depot-public.md`](research/depot-public.md) (spec, question 4 ; P7). Les captures restent dans le dépôt public, sous les conditions de leurs éditeurs et hors de ses licences (`data/captures/README.md`), avec leurs captures d'écran pour l'instant (point 4 de la note, que le mainteneur n'a pas tranché). Le code est sous licence MIT (`LICENSE`) ; nos données (`data/` hors `data/captures/`), `docs/` et les textes du site (`web/src/i18n/`) sous CC BY 4.0 (`LICENSE-DATA`), les extraits cités exclus. Exception unique à l'immuabilité d'une capture : les 11 captures de sites privés dont les conditions interdisent la reproduction, et qu'aucune donnée ne citait (Centris 6, Zumper 2, OREB 1, APCIQ 1, Protégez-Vous 1), sont retirées du dépôt et de tout son historique avant qu'il devienne public (`git filter-repo`, tâche 5.24) ; les notes de recherche gardent leurs courts extraits et l'adresse de chaque page. Pour l'avenir : avant de capturer une page d'un site privé, l'agent lit ses conditions ; un site qui interdit la reproduction se cite par une autre source, ou le mainteneur lui demande la permission, et rien n'en est capturé dans le dépôt sans elle. Les captures des gouvernements et des organismes publics se publient sans autorisation demandée, malgré les conditions générales de certains (Québec, villes) : le dépôt en retire une à la demande de son éditeur ; seul TaxTips, un site privé à la limite chiffrée, est sollicité, et il a permis la publication le jour même (`research/depot-public.md`, section 3.6).

*Options écartées.* Tout publier tel quel : contraire aux conditions écrites de ces éditeurs, pour des captures qui ne servaient à aucune valeur. Les retirer par un simple commit : un dépôt public publie son historique. Publier un nouvel historique d'un seul commit : l'histoire du projet, tâche après tâche, fait partie de la vitrine de HardSlice. Retirer toutes les captures d'écran (option C de la note) : pas retenue à ce jour, la preuve visuelle étant le cœur de D4.

## D5. Exactitude : cas de référence, oracles officiels, tests avant le code

**Décision.**
1. Pour chaque poste et chaque année, une tâche de recherche écrit les **cas de référence** avant le code : des foyers types, chacun avec une feuille de calcul ligne à ligne dans `docs/reference-cases/<année>/` qui cite la ligne du formulaire officiel (T1, ON428, TP-1) et la valeur des données utilisée, et ses valeurs attendues dans `data/reference-cases/<année>/<cas>.json`.
2. Les cas sont **relevés sur les oracles officiels** quand il en existe, avec le script de capture : le calculateur du revenu disponible de Finances Québec pour un foyer de Gatineau, le calculateur en ligne des retenues sur la paie de l'ARC (PDOC) pour les cotisations, les calculateurs de prestations de l'ARC. Il n'existe pas d'oracle officiel complet de l'impôt de l'Ontario : son calcul se fait à la main sur le formulaire ON428, contrôlé par un second calculateur réputé, cité comme autorité C.
3. La tâche d'implémentation **traduit les cas en tests d'abord**, puis écrit le code. Elle ne change jamais une valeur attendue : si un cas lui semble faux, elle s'arrête avec `sidehub-cli task blocker`.
4. **Précision** : au cent près sur les feuilles de calcul, au dollar près face à un oracle qui arrondit. La règle d'arrondi de chaque autorité est écrite dans la feuille.
5. Chaque calcul rend aussi sa **trace** : la liste des étapes (libellé, ligne du formulaire, montant). Les tests comparent les lignes intermédiaires, pas seulement le total ; le site affiche la trace dans « Détail du calcul ».
6. Un cas porte le même statut de vérification qu'une valeur (D3) : le mainteneur contre-vérifie les relevés d'oracle avec codex avant le lancement.

**Le résident de Gatineau qui travaille à Ottawa.** C'est le cas type de la région. L'impôt dépend de la province de résidence au 31 décembre (le Québec), mais l'employeur ontarien retient selon les règles de l'Ontario. Ce que nous croyons savoir et qu'une tâche de recherche dédiée doit établir, source par source, avant tout code : RPC au lieu du RRQ, assurance-emploi au taux hors Québec, aucune cotisation au RQAP retenue (à payer dans la déclaration du Québec), aucun impôt du Québec retenu (solde à payer, acomptes provisionnels, transfert d'une partie de l'impôt retenu vers le Québec à la ligne 43800 de la T1). Le simulateur donne l'écart annuel et, à part, l'effet sur la trésorerie (retenues contre impôt dû). Tant qu'un mécanisme n'a pas sa citation, il reste « À confirmer » (interprétation 3). Le cas inverse (Ottawa, emploi à Gatineau) n'entre en v1 que si la même recherche le couvre.

**Pourquoi.** Un chiffre d'impôt faux tue la crédibilité du site. Des oracles officiels et des valeurs attendues écrites avant le code empêchent un agent de tester son code contre lui-même.

**Options écartées.**
- *Des tests écrits par la tâche qui écrit le code*, sans cas préalables : le code et ses attentes viendraient de la même lecture.
- *Un contrôle par un calculateur commercial seul* : utile en second, jamais comme référence.

**Complément du 24 novembre 2026 : le cas inverse et le lieu de travail.** Décision du mainteneur en validant la phase 2 de la feuille de route.
- Le cas inverse (résident d'Ottawa, employeur à Gatineau) est dans la v1 : sans lui, `GET /comparisons` refuserait tout foyer dont un adulte travaille à Gatineau, dont les fonctionnaires fédéraux de Portage et des Terrasses de la Chaudière, et le couple dont les deux adultes travaillent chacun d'un côté. La recherche du navetteur le couvre de la même façon ; si elle ne le source pas, la tâche s'arrête (`sidehub-cli task blocker`) au lieu de le sortir de la v1.
- Le lieu de travail d'un adulte est la ville de l'établissement de son employeur, `ottawa` ou `gatineau`, qui décide des retenues et des cotisations. Le télétravail ne change ni l'impôt ni les cotisations : il devient un champ à part (jours de télétravail) avec l'auto et le transport en commun (phase 3). Sans lieu de travail, chaque côté suppose un employeur de sa province, comme en phase 1, et la réponse le dit.

**Option écartée.** *Le cas inverse conditionnel, refusé par un 400 s'il sort de la v1* : il fermait le simulateur à une grande part de son public (spec, section 2).

## D6. Le modèle du domaine

**Principe.** Un barème publié par l'ARC est une valeur, pas un agrégat : il n'a ni identité ni cycle de vie dans l'application. Le domaine riche est fait de value objects et de services de domaine purs ; les agrégats sont réservés à ce que l'application modifie. Ghostline a éprouvé le chemin « données lourdes » de HardSlice ; ce projet éprouve le chemin « calcul ».

| Module | Domaine | Slices prévues |
|---|---|---|
| `Sources` | `SourceAuthority`, `InterpretationLevel`, `VerificationStatus`, `Citation`, `Source`, `Cited<T>` (une valeur et sa citation), `ConfidenceLevel` et sa règle de dérivation, `ReferenceEdition` (année, empreinte des fichiers) | `GetSources` (`GET /sources`, avec un filtre des citations à contre-vérifier) |
| `Taxation` | `Money`, `Rate`, `TaxYear`, `TaxBracket`, `BracketSchedule`, crédits non remboursables, calcul fédéral (abattement du Québec compris), de l'Ontario (surtaxe, contribution santé, réduction d'impôt), du Québec ; cotisations RPC, RRQ, AE (taux du Québec ou non), RQAP ; taxes de vente (TVH, ou TPS et TVQ, sur un panier estimé) | aucune en v1 : la comparaison les appelle par le domaine |
| `Benefits` | Allocation canadienne pour enfants, Allocation famille, Prestation ontarienne pour enfants, crédit pour la TPS/TVH, crédit d'impôt pour solidarité, Prestation Trillium, Allocation canadienne pour les travailleurs, prime au travail | aucune en v1 |
| `Childcare` | contribution réduite d'un service subventionné du Québec, ou garde non subventionnée et son crédit d'impôt ; tarif plafonné de l'Ontario, déduction pour frais de garde | aucune en v1 |
| `Housing` | `Neighbourhood` (côté, zone de la SCHL), loyer par nombre de chambres, électricité (Hydro Ottawa et ses périodes de tarifs, Hydro-Québec tarif D), chauffage | aucune en v1 |
| `Transportation` | auto (immatriculation, permis, assurance estimée, carburant), laissez-passer OC Transpo et STO, interprovincial | aucune en v1 |
| `Comparison` | `Household` (adultes, revenus d'emploi, lieu de travail, âges des enfants, besoins de garde, logement, autos, transport en commun), service `HouseholdBudget` qui enchaîne brut, cotisations, frais de garde, revenu net, impôts, prestations, puis coûts, et rend des `LineItem` (poste, montant de chaque côté, écart, niveau de confiance, sources, hypothèses, trace) | `CompareHouseholds` (`GET /comparisons?...`), `GetHouseholdArchetypes` |
| `Waitlist` | agrégat `WaitlistSignup` : courriel, langue, version du texte de consentement, instant | `JoinWaitlist` (`POST /waitlist`) |

- Le domaine n'appartient à aucun module (HS012) : `HouseholdBudget` compose les calculs de tous les modules, et la slice `CompareHouseholds` n'utilise que des contrats publics.
- Le catalogue des données (lecture des fichiers embarqués, validation, accès typé par année, juridiction et sujet) est le contrat public du module `Sources` (`Features/Sources/ReferenceCatalog`). Chaque module traduit ses fichiers en value objects dans son contrat public.
- **Les années.** L'année de comparaison est une année d'imposition N. Les prestations versées de juillet N à juin N+1 se calculent sur le revenu de N, en supposant un revenu stable (hypothèse affichée). Un tarif qui change en cours d'année porte sa période d'effet et se proratise au mois.
- **La v1 calcule une année complète de résidence**, pas l'année d'arrivée.
- Domain events : aucun en v1. Le premier viendra avec le courriel de confirmation de la liste d'attente, qui attend une solution d'outbox (limite connue de HardSlice).

**Exceptions à HardSlice, écrites ici et notées dans `hardslice-friction.md`.**
- `hardslice-query` exige un agrégat stocké (`--aggregate`) et génère une lecture EF Core. Les queries qui calculent à partir du domaine et du catalogue (`GetSources`, `CompareHouseholds`, `GetHouseholdArchetypes`) sont écrites à la main sur la forme exacte que génère `hardslice-query` (un fichier `<Slice>.cs` avec la query, son DTO, son handler `internal`, son validateur et son endpoint `TypedResults`, des tests au même chemin), et les règles HS004, HS006, HS015, HS016 et HS018 s'y appliquent comme ailleurs. Si HardSlice ajoute un template pour ce cas, les tâches suivantes l'utilisent.
- `hardslice-value-object` exige un module : les value objects communs (`Money`, `Rate`) naissent dans le module qui les utilise le premier (`Taxation`), et les autres modules les utilisent depuis le domaine.

**Options écartées.**
- *Les barèmes comme agrégats* : ils n'ont pas de cycle de vie chez nous, et il faudrait les stocker (voir D1).
- *Un module par juridiction* (`Federal`, `Ontario`, `Quebec`) : chaque poste traverserait trois modules ; le découpage par poste suit ce que l'utilisateur compare.

**Complément du 24 novembre 2026 : trois éléments écrits à la main, faute de template.** Décision du mainteneur après le bilan de la phase 1 ([`research/phase-1.md`](research/phase-1.md)). La phase 1 a écrit à la main, parce que ses tâches le demandaient, trois sortes d'éléments qu'aucun template de HardSlice `0.3.0-preview.1` ne génère : le service du domaine `HouseholdBudget`, les services des contrats publics (`ReferenceCatalog`, `PayrollReference`, `IncomeTaxReference`, `TaxationReference`, `ComparisonReference` et leurs types) et les énumérations du domaine (`SourceAuthority`, `Jurisdiction`...). Ils s'ajoutent aux deux exceptions ci-dessus, sur la forme que la phase 1 a fixée, et seulement elle :
- **Un service du domaine** : une `sealed class` (ou une `static class` sans état) de `src/OttawaVsGatineau.Domain/<Module>/`, pure (ni horloge, ni base, ni catalogue : elle reçoit des value objects déjà construits et le jour en paramètre, HS010), qui compose les calculs de plusieurs value objects ; ses tests unitaires dans `tests/OttawaVsGatineau.Tests/Domain/<Module>/`. Un calcul qui ne lit qu'un value object reste une méthode de ce value object. Exemple : `HouseholdBudget`.
- **Un service du contrat public d'un module** : un type de `src/OttawaVsGatineau/Features/<Module>/`, dans l'espace de noms du module (HS012), qui traduit des fichiers de `data/` en value objects du domaine ou expose ce que d'autres modules lisent. Il rassemble toutes les erreurs d'un fichier dans une `ReferenceDataException`, chacune avec son fichier et son chemin JSON ; il est construit dans `Add<Module>Module` pendant l'enregistrement des services, depuis l'instance qu'un module précédent a enregistrée, et lève une `InvalidOperationException` qui nomme ce module s'il manque. Ses lecteurs internes restent `internal`. Ses tests unitaires dans `tests/OttawaVsGatineau.Tests/Features/<Module>/`, avec ceux de l'enregistrement et de son refus. Exemples : `PayrollReference`, `TaxationReference`.
- **Une énumération du domaine** : dans son propre fichier, à côté des value objects de son module, avec des valeurs explicites à partir de 1 (la valeur par défaut `0` n'est jamais valide) ; chaque value object qui en reçoit une refuse une valeur non définie (`Enum.IsDefined`) et teste ce refus. Exemple : `SourceAuthority`.

Tout autre élément suit son template. Dès que HardSlice livre le template d'une de ces trois sortes (`hardslice-domain-service`, `hardslice-contract-service`, `hardslice-enum` ou leur équivalent, demandés dans `hardslice-friction.md`), les tâches suivantes l'utilisent, et ce complément cesse de valoir pour elle.

**Complément du 24 novembre 2026, tâche 2.H : HardSlice `0.3.0-preview.2`.** Le projet passe à `0.3.0-preview.2` (mise à niveau du 24 novembre 2026, tâche 2.H de la feuille de route), qui répond au bilan de la phase 1 par trois options de template et une consigne écrite dans les skills, sans template de service du domaine, d'énumération ni de service de contrat. Ce complément remplace, pour ce qu'il nomme, les exceptions ci-dessus et le complément précédent :
- **Les queries qui calculent** un seul DTO à partir des services de leur module et du domaine, sans agrégat stocké, se génèrent avec `hardslice-query --result computed` (sans `--aggregate`, filtres de `--parameters`, réponse `Ok` seule, `--dto` pour nommer le DTO). `CompareHouseholds` est régénérée ainsi. Seul ce que `--result computed` ne couvre pas reste écrit à la main sur la forme de `hardslice-query --result filtered` : une query qui rend une liste (`GetSources`, `GetHouseholdArchetypes`), son DTO d'élément nommé au singulier (`SourceDto`).
- **Un service du domaine, une énumération et un service de contrat** suivent la consigne des skills de `0.3.0-preview.2`, qui remplace la forme du complément précédent : une énumération et un calcul qui compose plusieurs value objects ou que deux value objects partagent, dans `add-aggregate` (« Enumerations of the domain », « A computation that composes several value objects » : une `static class` pure du domaine, ou un value object que les deux tiennent, jamais un record de base) ; un service de contrat, dans `add-module` (« The public contract of a module »). Un value object commun à plusieurs modules reste dans le premier qui l'a utilisé (`Money` et `Rate` dans `Taxation`), comme le dit aussi `add-aggregate` (« A value object that several modules use »).
- **Les services de contrat se construisent au démarrage** par `AddSingletonBuiltAtStart` (`Shared/Persistence`), dont la fabrique lit dans le fournisseur les services des autres modules : `ReferenceCatalog`, `TaxationReference` et `ComparisonReference`. L'ordre des modules dans `Program.cs` est libre, et une donnée invalide de `data/` arrête le démarrage, sous `AppFactory` aussi, avec son fichier et son chemin JSON. L'API démarre et calcule toujours sans base joignable (D2).
- **Ce qui ne suit pas encore la consigne**, gardé tel quel et noté au journal des frictions : `HouseholdBudget` reste une `sealed class` qui tient les paramètres d'une année, construite une fois au démarrage, plutôt qu'une `static class` qui recevrait à chaque comparaison les huit valeurs qu'elle compose ; et les calculs répétés de la phase 1 (le RRQ et le RPC, le RQAP et l'AE, l'impôt fédéral d'un résident du Québec) ne partagent pas encore leur calcul, puisque les value objects existants gardent leur forme. Une tâche de la phase 2 qui touche l'un d'eux applique la consigne, sans changer aucun résultat.
- **Les value objects suivants** naissent avec `hardslice-value-object --fields`, ceux de la phase 1 gardent leur forme.

**Complément du 26 novembre 2026, tâche 3.H : HardSlice `0.3.0-preview.3`.** Le projet passe à `0.3.0-preview.3` (mise à niveau du 26 novembre 2026, tâche 3.H de la feuille de route), qui répond au journal des frictions de la phase 2. Ce complément remplace, pour ce qu'il nomme, le complément précédent :
- **Les queries qui calculent une liste** sans agrégat stocké se génèrent avec `hardslice-query --result computed-many` (`--dto` pour nommer l'élément, réponse `Ok` de la liste seule). `GetSources` est régénérée ainsi, sa réponse HTTP identique ; `GetHouseholdArchetypes` (phase 4) et la liste des quartiers (3.6) naissent ainsi. Plus aucune query n'est écrite à la main.
- **Un value object à liste ou qui tient un type d'un autre module** naît de `--fields` : `<Nom>:<Type>[]` écrit la copie, le refus d'une liste absente ou qui tient une valeur manquante, et l'égalité élément par élément ; `<Module>.<Type>` écrit le `using` du module (`Taxation.Money`). `CanadaChildBenefit` est régénéré avec `Reductions:CanadaChildBenefitReduction[]` à la place de ses quatre champs nommés. Les autres value objects dont la liste ou le `using` ont été écrits à la main gardent leur forme.
- **Un service du domaine qui compose les paramètres de plusieurs modules** suit la troisième forme d'`add-aggregate` (« A computation that composes several value objects ») : une `sealed class` sans état construite une fois au démarrage, qui tient un value object de paramètres par module (comme `BenefitsParameters`), jamais des dizaines de valeurs éparses. `HouseholdBudget` y vient avec la tâche 3.5 ; jusque-là, il garde ses 33 paramètres.
- **Ce que la phase 2 a tranché seule** est désormais la consigne des skills : les records privés d'un service du domaine, un value object partagé qui porte les étapes d'une trace, un champ ajouté à un value object existant (`add-aggregate`) ; un filtre qui en exige un autre, un filtre répété et l'erreur `child[<index>]`, le filtre d'une énumération en chaîne vérifiée contre ses codes (`add-slice`) ; la classe des codes d'un module (`ReferenceNames`, `ComparisonNames`), le lecteur des fichiers de référence dans le contrat du module qui possède le stockage (`ReferenceReader` dans `Sources`), un module dont le calcul prend en paramètres les résultats des autres (`add-module`). Le code de la phase 2 a déjà ces formes.

**Complément du 26 novembre 2026, tâche 3.5 : la forme de `HouseholdBudget`.** Il remplace, pour `HouseholdBudget`, la dernière phrase du point « Ce qui ne suit pas encore la consigne » du complément de la tâche 2.H et celle du point « Un service du domaine qui compose les paramètres de plusieurs modules » du complément de la tâche 3.H :
- **`HouseholdBudget` suit la troisième forme d'`add-aggregate`** : une `sealed class` sans état, construite une fois par année au démarrage par `ComparisonReference`, dont le constructeur prend un value object par module qu'elle compose, `HouseholdBudget(CitedTaxation, CitedChildcare, CitedBenefits, ReferenceEdition)`, et non plus 33 paramètres passés dans l'ordre.
- **Les paramètres d'une année d'un module** sont un value object de ce module : `TaxationParameters` (nouveau, les onze parties des impôts et cotisations, toutes de la même année, que `TaxationReference.Parameters(year)` rend), `ChildcareParameters` et `BenefitsParameters` (déjà là).
- **Les valeurs citées qui accompagnent ces paramètres** (celles dont les citations donnent la confiance de chaque ligne) ne vont pas dans le domaine du module : ni `Taxation`, ni `Childcare`, ni `Benefits` ne dépendent de `Domain.Sources`, et la confiance est l'affaire de la comparaison. Elles vont dans un value object de `Comparison` par module composé, qui tient les paramètres du module et ses listes de valeurs citées, chacune non vide : `CitedTaxation` (onze listes, une par situation), `CitedChildcare` (trois), `CitedBenefits` (cinq), générés avec `hardslice-value-object --fields` (`Parameters:Taxation.TaxationParameters`, `<Situation>Values:Sources.CitedValue[]`).
- **Un nouveau poste de la phase 3** ajoute un champ au value object de son module (`TaxationParameters` et `CitedTaxation` pour les taxes de vente, 3.9) ou un value object de plus pour un nouveau module (`CitedHousing`, sur les paramètres de `Housing`, 3.6 ; `CitedTransportation`, 3.14), et le constructeur de `HouseholdBudget` gagne un paramètre par module, jamais un par valeur.

## D7. Le calcul tourne dans l'API .NET

**Décision.** L'API HardSlice est la seule implémentation du calcul, et le cœur de la vitrine. `GET /comparisons` prend le foyer dans la chaîne de requête et rend les postes des deux côtés, avec leur confiance, leurs sources et leur trace, et l'édition des données (année et empreinte). Une requête `GET` se met en cache et l'URL du simulateur suffit à partager un scénario, sans compte ni base. L'OpenAPI de .NET 10 décrit l'API ; le front en génère ses types TypeScript.

**Options écartées.**
- *Le calcul dans le navigateur* (portage TypeScript ou WebAssembly) : deux moteurs à tenir justes, ou plusieurs mégaoctets sur mobile, et l'API ne serait plus le cœur.
- *Une requête `POST`* : ni cache ni URL partageable.

## D8. Le front : Astro prérendu

**Décision.** Un site Astro statique dans `web/`, en français d'abord sous `/fr/`, avec la structure de `/en/` (routes, fichiers de traduction, `hreflang`) prévue dès le départ et remplie après le lancement. Le simulateur est un îlot léger qui appelle l'API. Les pages de référencement (foyers types, quartiers, « vivre à Gatineau ou à Ottawa ») sont prérendues au build en appelant l'API du même commit : leurs chiffres sortent du même moteur que le simulateur. La page Méthode se génère depuis `GET /sources`. pnpm (par corepack), Node 24.

**Options écartées.**
- *Angular SSR* : un serveur Node à faire tourner, plus de JavaScript à hydrater, moins adapté à un site de contenu.
- *Blazor* : WebAssembly trop lourd sur mobile ; en rendu serveur, de l'interface dans le projet HardSlice, hors des slices.
- *Next.js* : un runtime Node et React sans avantage ici.

## D9. Hébergement, CI et déploiement

**Décision.**
- Un seul dépôt `vincentaugerot/ottawavsgatineau` : la solution HardSlice à la racine, le front dans `web/`, l'outil de capture dans `tools/capture/`. Privé jusqu'au lancement, public ensuite (vitrine de HardSlice).
- **Railway, projet `ottawavsgatineau`** : un service API (image .NET de la solution, une instance toujours allumée, sans mise en veille, car un démarrage à froid de .NET coûte une à deux secondes) et un service front (Caddy qui sert les fichiers construits et redirige). Pas de région au Canada chez Railway : la plus proche est l'est des États-Unis, environ 25 ms d'Ottawa.
- **CI GitHub Actions** : `hardslice.yml` (généré, protégé) lance le check à chaque push et pull request ; un workflow `web.yml` à nous démarre PostgreSQL et l'API du commit, construit le front et ses pages prérendues, puis, sur `main`, le pousse sur le service front avec `railway up`. L'API se déploie par l'intégration GitHub de Railway après la CI. Les migrations (liste d'attente seulement) s'appliquent à la main, jamais au démarrage, comme le veut HardSlice.
- **Domaines** : `ottawavsgatineau.com` et `gatineauvsottawa.com` chez Cloudflare (registraire à prix coûtant). DNS chez Cloudflare (le domaine racine vers Railway demande un CNAME aplati, que Cloudflare fait), `api.ottawavsgatineau.com` vers le service API, `gatineauvsottawa.com` redirigé en 301 en gardant le chemin. Le `.ca` plus tard : l'ACEI exige une présence au Canada (citoyen, résident permanent, société canadienne), à vérifier pour le mainteneur en 2027.
- **Mesure d'audience** : Cloudflare Web Analytics, sans témoins, donc sans bandeau de consentement. La liste d'attente demande une politique de confidentialité et un consentement explicite (LPRPDE, Loi 25 du Québec).

**Options écartées.**
- *Le front sur Cloudflare Workers* : gratuit et plus proche des visiteurs, mais un déploiement et une plateforme de plus pour gagner moins d'un dollar par mois. Le cache de Cloudflare pourra se mettre devant Railway si le trafic grossit.
- *Le VPS des agents* : gratuit, mais la production sur la machine où tournent les agents.
- *Azure Container Apps, Cloud Run* : démarrages à froid, un compte de plus.

**Coût mensuel estimé** (dollars américains, tarifs relevés le 24 novembre 2026) :

| Poste | Coût |
|---|---|
| Service API (environ 150 Mo de mémoire, CPU au repos : 10 $ par Go-mois, 20 $ par vCPU-mois) | environ 2 $ |
| Service front (Caddy, environ 20 Mo) | 0,30 à 0,50 $ |
| Trafic sortant (0,05 $ par Go) | quelques centimes au départ |
| PostgreSQL (base dans l'instance de `side-hub`, puis du projet `canada` depuis le complément de D2 du 30 novembre 2026, son coût partagé) | 0 $ |
| Deux domaines `.com` (environ 10,50 $ par an chacun), un seul depuis le complément de D9 du 30 novembre 2026 | environ 1,75 $, puis 0,90 $ |
| Cloudflare DNS, redirection, Web Analytics | 0 $ |
| **Total** | **environ 3 à 5 $**, en partie couvert par l'usage inclus du forfait Railway |

GitHub Actions est gratuit dans la limite des minutes du forfait tant que le dépôt est privé, et sans limite une fois public.

**Complément du 28 novembre 2026 : aucune mesure d'audience en v1, le site fermé avant le lancement.** Décisions du mainteneur en validant la phase 5 de la feuille de route. Il remplace, pour ce qu'il nomme, le point « Mesure d'audience » ci-dessus :
- **Pas de Cloudflare Web Analytics en v1** : son script vient d'un tiers (`cloudflareinsights.com`), et le site n'en charge aucun (spec, section 7), ce que ses tests vérifient sur chaque page. Les tests ne reçoivent aucune exception, et la politique de confidentialité ne le nomme plus (tâche 5.14). Les journaux de Caddy suffisent pour compter les visites ; une mesure d'audience reviendrait par une nouvelle entrée datée ici.
- **Le site déployé avant le lancement est fermé par un mot de passe** (`basic_auth` de Caddy, son empreinte dans une variable de Railway, jamais dans le dépôt), en plus de l'indexation fermée : aucun poste ne se publie avant sa contre-vérification (spec, section 4). Le lancement retire le mot de passe dans le commit qui ouvre l'indexation (tâche 5.15).

**Complément du 28 novembre 2026 (tâche 5.14) : ce qui précède l'API, la configuration de Railway, les redirections.** Le mainteneur suit les recommandations de la tâche. Il précise D9 sur quatre points :
- **Le DNS seul chez Cloudflare**, jamais son mandataire, devant l'API comme devant le site. Seul le proxy de Railway précède l'API ; il réécrit `X-Forwarded-For` et ne publie aucune adresse, si bien que l'API croit cet en-tête par le chemin, sur Railway seulement (`ForwardedHeaders__RailwayEdge`), et jamais ailleurs. Aucun cache partagé ne se met devant l'API.
- **La configuration de Railway dans le dépôt**, en Infrastructure as Code (`.railway/railway.ts`), que le mainteneur applique à la main : Railway a retiré `railway.json` pour les services nouveaux (Config as Code, lu jusqu'au 2027-01-01 seulement). Les secrets n'y sont jamais (`preserve()`).
- **Les redirections par Caddy** : `www.ottawavsgatineau.com`, `gatineauvsottawa.com` et `www.gatineauvsottawa.com` sont des domaines du service du site, que Caddy redirige en 301 vers `https://ottawavsgatineau.com` en gardant le chemin, plutôt qu'une règle de Cloudflare qui demanderait son mandataire. Une règle de Cloudflare reste le repli si le forfait de Railway limite les domaines d'un service.
- **Un contrôle de santé** `GET /health` de l'API (hors du document OpenAPI) et `/health` du site (hors du mot de passe et des redirections), que Railway appelle avant de router un déploiement.

**Complément du 30 novembre 2026 (P5, P6) : un seul domaine, créé avant sa configuration.** Décisions du mainteneur en faisant P5 et P6. Il remplace, pour ce qu'il nomme, le point « Domaines » ci-dessus et les redirections du complément précédent :
- **Un seul domaine, `ottawavsgatineau.com`**, acheté chez Cloudflare : le projet ne justifie pas un second `.com`. `gatineauvsottawa.com` n'est pas acheté, et ses deux hôtes sortent de `.railway/railway.ts` et de la vérification d'un déploiement. Le site garde `www.ottawavsgatineau.com`, que Caddy redirige comme avant ; le `.ca` reste pour plus tard (P8).
- **Les domaines personnalisés ne se créent pas par `railway.ts`** : `railway config plan` refuse d'en enregistrer un (« Custom-domain registration is not supported by Railway configuration », CLI 5.77.0, relevé le 30 novembre 2026), et ne garde que ceux qui existent. La première application crée les services sans leurs domaines, `railway domain` crée chacun, puis `railway.ts` les déclare (`docs/operations/deploiement.md`, section 2).

**Complément du 4 décembre 2026 (P7) : le dépôt public, le site ouvert, l'indexation encore fermée.** Décision du mainteneur, qui a rendu le dépôt public le 4 décembre 2026, avant le lancement. Il remplace, pour ce qu'il nomme, le point « Un seul dépôt » de la décision et le mot de passe du complément du 28 novembre 2026 :
- **Le dépôt est public depuis le 4 décembre 2026**, son historique entier, sans réécriture : l'histoire du projet, tâche après tâche, fait partie de la vitrine de HardSlice, et un historique réécrit après sa publication n'effacerait rien des clones. Les conditions de reproduction des captures sont réglées par la tâche 5.24 et les décisions du 2 décembre 2026 (spec, question 4).
- **Le site n'a plus de mot de passe** : il gardait fermé ce que le dépôt public montre déjà, et la raison qu'en donnait le complément du 28 novembre 2026 (aucun poste publié avant sa contre-vérification) est tombée avec le complément de D3 du 30 novembre 2026. Le bloc `basic_auth` du `Caddyfile`, les variables `SITE_USER` et `SITE_PASSWORD_HASH` de Railway et les secrets `SITE_USER` et `SITE_PASSWORD` de GitHub sont retirés ; la vérification d'un déploiement contrôle le site ouvert.
- **L'indexation reste fermée jusqu'au lancement** (tâche 5.15) : chaque page dit `noindex` et `robots.txt` écarte les robots. Les feuilles des cas de référence, que les pages lient sur GitHub, sont lisibles de tous.

**Complément du 9 décembre 2026 (tâche 5.H) : ce que HardSlice `0.3.0-preview.4` et `0.3.0-preview.5` changent à l'API déployée.** Le mainteneur demande la mise à niveau le 9 décembre 2026. Elle précise D9 sur trois points, et D2 sur un :
- **La limite de requêtes par adresse est globale** : le limiteur du template couvre toute l'API, à la place de la politique que chaque module exigeait sur son groupe (tâche 4.3). Ses chiffres ne changent pas (120 par minute, 10 écritures par 10 minutes) ; une écriture passe désormais les deux limites. L'adresse du visiteur reste lue derrière la bordure de Railway par `ForwardedHeaders__RailwayEdge`, comme le dit le complément du 28 novembre 2026 : le template ne croit que des proxies ou des réseaux nommés, et Railway n'en publie aucun.
- **L'image** charge `libgssapi-krb5-2`, que Npgsql cherche à chaque connexion, et les journaux de production n'écrivent plus chaque requête d'ASP.NET Core ni le SQL d'EF Core (`Warning`, `appsettings.json`) ; une commande SQL en échec s'écrit toujours.
- **Le document OpenAPI** déclare le 400 de chaque endpoint qui a un validateur, ce que le site lisait déjà sans le trouver dans `schema.ts` (D7).
- **D2** : la base tient aussi la table `outbox_messages` de la boîte d'envoi de HardSlice (migration `AddOutbox`), vide tant qu'aucun module ne produit d'effet après la validation d'une commande ; la liste d'attente n'en produit aucun. `GET /health/outbox` la lit pour une surveillance, jamais pour Railway, dont le contrôle de santé reste `GET /health`.

**Complément du 29 décembre 2026 (tâche 5.15) : le lancement, l'indexation ouverte sur l'année 2026.** Décision du mainteneur. Il remplace, pour ce qu'il nomme, le point « L'indexation reste fermée jusqu'au lancement » du complément du 4 décembre 2026 :
- **Les pages françaises s'ouvrent aux moteurs de recherche** : sans `noindex`, `robots.txt` permet tout et nomme le plan du site. La vérification d'un déploiement l'exige.
- **Restent exclues** la page 404, la racine et les pages d'une langue pas encore publiée (l'anglais).
- **Le lancement n'attend pas les données de 2027** (tâches 5.3 à 5.12), au contraire de ce que disait D10 : le site montre 2026, et passe à 2027 quand l'année est complète (tâche 5.12).

**Complément du 1er janvier 2027 : les visites comptées par SideHub, sans témoin.** Décision du mainteneur. Il remplace, pour ce qu'il nomme, le point « Pas de Cloudflare Web Analytics en v1 » du complément du 28 novembre 2026 :
- **La mesure est celle de SideHub** (page Audience), un outil du mainteneur, hébergé chez Railway aux Pays-Bas. Les journaux de Caddy ne disaient ni les pages lues ni la provenance des visites. Cloudflare Web Analytics reste écarté.
- **Un script et un seul vient d'une autre origine**, `https://stats.sidehub.io/83p34mrdvk.js` (`web/src/seo/audience.ts`), sur chaque page. La politique de contenu nomme son origine, pour les scripts et les appels. Les tests des pages et la vérification d'un déploiement acceptent cette adresse exacte, et refusent toujours tout autre script d'un tiers.
- **Le foyer décrit ne part jamais** : le script retire de l'adresse, dans le navigateur, tout ce qui suit le « ? ». Il ne garde rien dans le navigateur et n'envoie que depuis les domaines du site. La vérification d'un déploiement arrête ses propres visites.
- **Ce qui est enregistré** : le moment, la page, le site de provenance, le type d'appareil et de navigateur, le pays, la région et la ville approximative déduits de l'adresse IP, sans cette adresse. La politique de confidentialité le dit, et l'évaluation des facteurs relatifs à la vie privée est mise à jour (`docs/operations/evaluation-vie-privee.md`, section 9).

## D10. L'année et les langues

- **2026 d'abord** : toutes ses sources sont publiées et les oracles officiels la couvrent. **2027**, l'année d'arrivée du mainteneur, s'ajoute avant le lancement comme première mise à jour annuelle : elle prouve le processus avant que le site soit public. Le modèle accepte plusieurs années dès le départ.
- **Français d'abord.** Le site public de la v1 est en français ; l'anglais vient après le lancement, dans la structure prévue. Formats canadiens : « 1 234 $ », « 18 h 42 ». Code, noms de types et messages de commit en anglais ; documentation produit et tâches en français.

## D11. Hors de la v1

- Le rapport détaillé payant et le paiement (la v1 n'a que la liste d'attente), les partenaires.
- Les comptes et les scénarios enregistrés en base (la v1 partage par URL).
- Les propriétaires : achat, taxe de bienvenue et droits de cession immobilière, impôt foncier.
- Les travailleurs autonomes, les revenus de placement, les retraités, les étudiants.
- L'année d'arrivée : résidence partielle, délai de carence de la RAMQ chiffré.
- Les courriels sortants (confirmation de la liste d'attente) : pas d'outbox dans HardSlice.
- L'anglais (après le lancement) et le `.ca`.

**Complément du 30 novembre 2026 : les propriétaires dans la v1.** Décision du mainteneur, sur le cas de son propre foyer : sans logement, la comparaison ne compte que ce qui ne dépend pas de l'endroit où l'on vit, et un foyer qui achète ne peut rien comparer de son logement. Il remplace, pour les propriétaires, le point ci-dessus :
- **Les propriétaires entrent dans la v1**, avant le lancement, pendant que les données de 2027 attendent leurs documents (tâches 5.17 à 5.21 de la feuille de route, avant 5.3). Le lancement reste après la contre-vérification (5.13) : il ne se fait pas sans eux.
- **Le foyer donne le prix de la maison visée de chaque côté**, et l'API en déduit l'impôt foncier et les autres frais d'un propriétaire, avec les taux cités de chaque ville et de chaque province (D1, D3), comme pour les autres postes. Le foyer ne saisit pas son impôt foncier : il ne le connaît que du côté où il habite déjà.
- **L'hypothèque reste hors du calcul** : elle dépend du prix et du prêt, pas de la rive. Le résultat le dit.
- **Ce qu'un propriétaire paie, ce que l'achat coûte une seule fois** (taxe de bienvenue, droits de cession immobilière) et ce qu'il change ailleurs (le CIOCEIF lit l'impôt foncier d'un propriétaire) : établis par une recherche sourcée avant le code (D5, tâche 5.17), qui s'arrête une fois pour la décision du mainteneur.
- **Une réponse sans propriété reste identique** : le test des réponses de 2026 (5.2) le garde.

**Complément du 30 novembre 2026 (tâche 5.17) : ce que compte le propriétaire.** Décision du mainteneur sur la recherche [`research/proprietaires.md`](research/proprietaires.md) (spec, question 5). Il précise le complément précédent sur trois points :
- **L'achat est montré à part**, comme la trésorerie du navetteur : une section de la réponse, de chaque côté, avec les droits payés une seule fois et ce qu'un premier achat en rend, qui ne change jamais ce qu'il reste d'une année établie.
- **L'assurance habitation reste hors du calcul**, comme l'hypothèque : aucune prime publique d'un propriétaire par province. Le résultat le dit.
- **La valeur imposable d'Ottawa est une estimation** (autorité D, une méthode de `docs/methods/`), aucun organisme ne publiant de facteur entre un prix de 2026 et l'évaluation de 2016 ; celle de Gatineau suit le facteur comparatif publié.
