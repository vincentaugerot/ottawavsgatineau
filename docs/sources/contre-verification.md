# Contre-vérifier les citations et les cas de référence

La procédure que suit la seconde lecture, le mainteneur ou un agent autre que celui qui a relevé la valeur (codex, Claude ou un autre, dans une session à part), pour contre-vérifier les citations des données de référence (`docs/architecture.md`, D3 et D4), puis les cas de référence et leurs relevés d'oracle (D5, point 6) : [Contre-vérifier un cas de référence](#contre-vérifier-un-cas-de-référence). Un agent de la file relève chaque valeur avec l'outil de capture et la marque `captured` ; le niveau affiché reste « À confirmer » tant qu'une seconde lecture ne l'a pas retrouvée depuis la source, sans partir de la capture de l'agent. Cette procédure ne bloque ni la file ni la publication : un poste paraît avec son niveau, « À confirmer » tant que ses valeurs ne sont pas contre-vérifiées (complément de D3 du 30 novembre 2026). Depuis le complément de D3 du 9 décembre 2026, un agent qui n'a pas relevé la valeur suffit : ce qu'il retrouve passe `counter-checked`, il juge lui-même les interprétations 3 (`reviewed` ou `disputed`), et il se nomme dans la `note`. Le mainteneur ne lit plus que les citations `disputed`, et télécharge depuis son navigateur les documents des sites qui refusent les outils ([`telechargement-navigateur.md`](telechargement-navigateur.md)), pour qu'un agent les relise.

Le format des fichiers est celui de [`data/README.md`](../../data/README.md), et celui des cas de [`data/reference-cases/README.md`](../../data/reference-cases/README.md). Un texte prêt à donner à codex suit chaque procédure : [Texte pour codex](#texte-pour-codex) pour les citations, [Texte pour codex : les cas de référence](#texte-pour-codex--les-cas-de-référence) pour les cas.

## Ce qu'il faut

- Un clone du dépôt, à jour de `main`.
- Le SDK .NET 10 (`dotnet --version` donne `10.x` ; s'il est installé dans `~/.dotnet`, `export PATH="$HOME/.dotnet:$PATH"`).
- Docker, pour le check de l'étape 5 (ses tests d'intégration). L'API, elle, n'en a pas besoin.
- Facultatif : `jq`, pour lire la liste plus facilement.

## 1. Lancer l'API en local, sans base

Depuis la racine du clone :

```text
dotnet run --project src/OttawaVsGatineau -- --environment Development --urls http://localhost:5080
```

L'API lit les données de `data/`, embarquées au build, et démarre sans base de données : `GET /sources` ne lit que ces fichiers. Le premier lancement construit la solution (une minute environ) ; l'API est prête quand le terminal écrit `Now listening on: http://localhost:5080`. Si le port 5080 est pris, prendre un autre port (`--urls http://localhost:5081`) et le reporter dans les commandes qui suivent. Laisser ce terminal ouvert et travailler dans un second.

## 2. Lister ce qui attend

```text
curl "http://localhost:5080/sources?status=captured"
```

La réponse est la liste des sources dont au moins une citation est `captured`, chacune avec ces seules citations. Les sources viennent dans l'ordre de leurs citations les plus délicates, et les citations de chaque source aussi : les interprétations 3 d'abord, puis 2, puis 1. Deux filtres facultatifs, cumulables :

- `status` : `captured`, `counter-checked`, `reviewed` ou `disputed` ;
- `year` : l'année d'imposition des fichiers, comme `2026`.

Sans filtre, `GET /sources` rend toutes les sources du registre, même celles qu'aucune citation ne nomme encore. Un filtre invalide répond 400 et nomme le champ fautif.

Chaque source donne `id`, `publisher`, `title`, `url` (l'adresse à ouvrir), `authority` (A à D) et `authorityJustification`. Chaque citation donne :

| Champ | Contenu |
|---|---|
| `file`, `path` | le fichier de données et le chemin JSON de la valeur, comme `data/2026/federal/income-tax.json` et `$.brackets[1].rate` |
| `year` | l'année d'imposition du fichier |
| `value` | la valeur que le calcul utilise (un taux en fraction : `0.205` pour 20,5 %) |
| `quote`, `location` | le texte exact relevé par l'agent et son emplacement dans la source |
| `capture`, `recordedOn` | la capture de l'agent dans `data/captures/` et la date du relevé |
| `interpretation` | `level` (1 lue telle quelle, 2 dérivée par un calcul écrit, 3 règle interprétée d'un texte) et `justification` |
| `verification` | `status`, `by`, `on` et `note` (souvent absente) |
| `validUntil` | le dernier jour d'un prix courant, absent pour une valeur d'une année d'imposition |
| `confidence` | le niveau affiché aujourd'hui, calculé par le domaine : `official`, `estimate` ou `to-confirm` |

Une ligne par citation, avec `jq` :

```text
curl -s "http://localhost:5080/sources?status=captured" | jq -r '.[] | .url as $url | .citations[] | [.interpretation.level, .file, .path, .value, .location, $url] | @tsv'
```

Ce qui reste, par poste du résultat (tâche 5.13) : pour chaque poste, ses citations, leur statut, les interprétations 3 sans revue et le niveau du jour, puis le total. Le poste d'une citation est celui de son fichier, par son sujet ([`etat-par-poste.jq`](etat-par-poste.jq) le dit) :

```text
curl -s "http://localhost:5080/sources?year=2026" | jq -r -f docs/sources/etat-par-poste.jq
curl -s "http://localhost:5080/sources?year=2026&status=disputed" | jq -r -f docs/sources/etat-par-poste.jq
```

## 3. Contre-vérifier chaque citation

Pour chaque citation de la liste, dans son ordre :

1. **Ouvrir la source sans regarder la capture.** Ouvrir l'`url` de la source dans un navigateur. Ne pas ouvrir `data/captures/<capture>/` ni s'appuyer sur `quote` pour trouver la valeur : la contre-vérification doit retrouver la valeur par un autre chemin que celui de l'agent.
2. **Retrouver la valeur et son emplacement.** Avec `location` et le chemin de la valeur (`$.brackets[1].rate` : le taux de la deuxième tranche), chercher dans la page ou le document le tableau, la ligne ou la page qui donne la valeur. Pour une interprétation 2, refaire le calcul que dit la `justification`. Pour une interprétation 3, lire le texte qui fonde la règle et juger si la `justification` le lit correctement.
3. **Comparer.** La valeur trouvée doit être exactement `value`, une fois écrite au format des fichiers (un montant en dollars, un taux en fraction), et l'emplacement doit être celui que dit `location`. Ensuite seulement, relire `quote` : le texte doit se trouver à cet emplacement.
4. **Poser le statut dans le fichier de données.** Ouvrir `file` et, au `path` de la valeur, remplacer l'objet `verification` de sa citation, et rien d'autre :
   - la valeur est retrouvée, à son emplacement, et son interprétation est 1 ou 2 : `counter-checked` ;
   - la valeur est retrouvée et son interprétation est 3 : `reviewed` si la seconde lecture accepte la lecture que fait la `justification`, `counter-checked` si la règle n'est pas encore en vigueur (une mesure annoncée sans loi adoptée), avec une `note` qui le dit. Seul `reviewed` lève le « À confirmer » d'une interprétation 3 ;
   - la valeur n'est pas retrouvée, diffère, n'est pas à l'emplacement dit, ou l'interprétation 3 est refusée : `disputed`, avec une `note` d'une phrase qui dit ce qui n'a pas été retrouvé (la note est obligatoire pour `disputed` : sans elle, l'API refuse de démarrer).

   Avec `by` à `maintainer` pour le mainteneur, ou `agent` pour un agent, qui se nomme alors dans la `note` avec ce qu'il a retrouvé (le domaine refuse sinon), et `on` à la date du jour de la contre-vérification, `aaaa-mm-jj` :

   ```json
   "verification": { "status": "counter-checked", "by": "agent", "on": "2026-12-09", "note": "Seconde lecture de Claude (Opus 5.5), sur la source en ligne et sans partir de la capture : retrouvé au tableau 1 de la page." }
   ```

   ```json
   "verification": { "status": "disputed", "by": "maintainer", "on": "2026-11-25", "note": "Le tableau de la page donne 20,5 % pour cette tranche, pas 20 %." }
   ```

   Une `note` facultative peut accompagner les autres statuts, par exemple une remarque sur une revue.

Ne jamais changer `value`, `quote`, `location`, `capture`, `recordedOn` ni `interpretation`, ne jamais toucher à `data/captures/`, ne jamais corriger une valeur fausse : la marquer `disputed`. Une nouvelle capture, par une tâche de la file, la corrigera ; sa citation repartira de `captured`.

## 4. Revoir la liste

L'API sert les fichiers embarqués au moment du build : arrêter l'API (Ctrl+C), la relancer (étape 1), puis vérifier que les citations traitées ne sont plus dans `?status=captured` et que leur niveau est celui attendu :

```text
curl "http://localhost:5080/sources?status=counter-checked"
curl "http://localhost:5080/sources?status=disputed"
```

Si l'API refuse de démarrer, son message nomme le fichier, le chemin JSON et l'erreur (un statut mal écrit, `disputed` sans note, un statut posé par `agent` sans note qui le nomme) : corriger le fichier, puis relancer.

## 5. Lancer le check

```text
bash scripts/check.sh
```

(`pwsh scripts/check.ps1` sous Windows.) Il doit sortir avec le code 0. Il vérifie entre autres que chaque fichier de données se charge et que chaque citation se trouve toujours dans le texte de sa capture.

Depuis la tâche 5.2, les réponses de l'API pour 2026 sont gardées octet pour octet (`tests/OttawaVsGatineau.IntegrationTests/**/Responses/`), et elles contiennent la vérification et le niveau de chaque citation : chaque statut posé fait échouer `GetSourcesResponsesTests` et `CompareHouseholdsResponsesTests`. C'est attendu : ne jamais annuler un statut pour faire passer le check. Régénérer les réponses gardées, puis vérifier qu'elles ne changent que sur `verification` (`status`, `by`, `on`, `note`) et `confidence` (un montant ou une ligne qui change arrête la séance), et relancer le check :

```text
OTTAWAVSGATINEAU_UPDATE_RESPONSES=1 dotnet test tests/OttawaVsGatineau.IntegrationTests --filter "FullyQualifiedName~ResponsesTests"
git diff tests/
bash scripts/check.sh
```

## 6. Commiter

Un commit par séance, qui ne contient que les fichiers de données modifiés, avec un message en anglais au format conventionnel :

```text
git add data/2026/ tests/OttawaVsGatineau.IntegrationTests/
git commit -m "chore(data): counter-check the citations of the 2026 federal income tax"
```

## Texte pour codex

À copier tel quel dans une session codex, ou de tout autre agent qui n'a pas relevé les valeurs, lancée à la racine du clone. L'agent suit la procédure jusqu'au commit, sans pousser, et juge lui-même les interprétations 3 ; le mainteneur ne lit que ce qu'il conteste.

```text
Tu contre-vérifies, en seconde lecture, les citations des données de référence de ce dépôt. Lis d'abord
docs/sources/contre-verification.md et data/README.md, puis suis la procédure à la lettre :

1. Lance l'API en local, sans base : dotnet run --project src/OttawaVsGatineau -- --environment Development --urls http://localhost:5080
   (un autre port si 5080 est pris), dans un processus à part, et attends "Now listening on".
2. Liste ce qui attend : curl -s "http://localhost:5080/sources?status=captured".
3. Pour chaque citation, dans l'ordre de la réponse (les interprétations 3 d'abord) :
   a. ouvre l'url de sa source sur le web. N'ouvre jamais data/captures/ et ne pars pas du champ quote pour chercher :
      retrouve la valeur par toi-même, avec location et le chemin JSON de la valeur ;
   b. compare la valeur trouvée à value (montant en dollars, taux en fraction : 0.205 pour 20,5 %) et son emplacement
      à location, puis vérifie que quote se trouve bien à cet emplacement ; pour une interprétation 2, refais le
      calcul de la justification ;
   c. dans le fichier file, au chemin path, remplace seulement l'objet verification de la citation :
      - valeur retrouvée, interprétation 1 ou 2 : { "status": "counter-checked", "by": "agent", "on": "<date du jour>",
        "note": "Seconde lecture de <ton nom et modèle>, sur la source en ligne et sans partir de la capture : <où tu l'as
        retrouvée>." } ;
      - valeur retrouvée, interprétation 3 : lis le texte qui fonde la règle ; "reviewed" si tu acceptes la lecture de la
        justification, avec une note qui te nomme et dit pourquoi ; "counter-checked" si la règle n'est pas encore en
        vigueur (mesure annoncée sans loi adoptée), avec une note qui le dit ; "disputed" si tu refuses la lecture ;
      - valeur non retrouvée, différente ou ailleurs que location dit : "disputed", avec une "note" d'une phrase qui
        dit ce que tu as trouvé à la place.
   Ne change jamais value, quote, location, capture, recordedOn ni interpretation, ne touche jamais à data/captures/,
   ne corrige jamais une valeur : une valeur fausse se marque disputed.
4. Relance l'API et vérifie que les citations traitées ont quitté ?status=captured.
5. Lance bash scripts/check.sh. GetSourcesResponsesTests et CompareHouseholdsResponsesTests échouent : les réponses
   gardées contiennent les statuts. N'annule jamais tes statuts : régénère-les (OTTAWAVSGATINEAU_UPDATE_RESPONSES=1
   dotnet test tests/OttawaVsGatineau.IntegrationTests --filter "FullyQualifiedName~ResponsesTests"), vérifie avec
   git diff tests/ qu'elles ne changent que sur verification et confidence (sinon arrête-toi et dis-le), puis relance
   le check, qui doit sortir avec le code 0. S'il échoue encore, corrige seulement ce que tu as écrit.
6. Commite seulement les fichiers de données modifiés et les réponses gardées régénérées, sans pousser :
   git commit -m "chore(data): counter-check the citations of <fichiers>"
   Puis rends au mainteneur : le nombre de citations traitées par statut, chaque citation disputed avec sa note, et
   chaque source que tu n'as pas pu ouvrir (un site qui refuse les outils), qu'il téléchargera depuis son navigateur.
```

## Contre-vérifier un cas de référence

Un cas de référence (`data/reference-cases/<année>/<cas>.json`, avec sa feuille de calcul `docs/reference-cases/<année>/<cas>.md`) donne les montants que le calcul doit trouver, ligne à ligne, et les relevés d'au moins un oracle, un calculateur officiel ou réputé rempli avec le foyer du cas par un parcours scripté de `tools/capture/flows/`. L'agent qui l'écrit le marque `captured`. Le mainteneur le contre-vérifie en relisant sa feuille, puis en refaisant chaque relevé lui-même, sans partir de la capture de l'agent : le relevé refait est une capture nouvelle, commitée avec le cas, que le cas nomme dans le champ `counterCheck` de chaque relevé.

Contre-vérifier un cas ne contre-vérifie pas ses citations, ni l'inverse : les valeurs de `data/` que ses lignes nomment suivent la procédure des citations, plus haut. Les deux se font dans l'ordre que l'on veut.

### Ce qu'il faut, en plus

- Node 24 et pnpm par corepack, puis les dépendances de l'outil de capture, depuis la racine du clone :

  ```text
  corepack enable
  pnpm --dir tools/capture install --frozen-lockfile
  pnpm --dir tools/capture exec playwright install chromium
  ```

  (La troisième commande télécharge le Chromium de Playwright, une fois par machine ; le VPS des agents l'a déjà.)
- Un accès à Internet : les parcours ouvrent les vrais calculateurs. L'API n'est pas nécessaire.

### 1. Lister les cas qui attendent

Depuis la racine du clone :

```text
node -e '
const fs = require("node:fs");
const status = process.argv[1] ?? "captured";
for (const file of fs.globSync("data/reference-cases/*/*.json").sort()) {
  const { verification: v, oracles } = JSON.parse(fs.readFileSync(file, "utf8"));
  if (v.status !== status) continue;
  console.log(`${file}  ${v.status} par ${v.by} le ${v.on}${v.note ? " : " + v.note : ""}`);
  for (const o of oracles)
    console.log(`  ${o.flow}  ${o.capture}  ${o.counterCheck ? "refait le " + o.counterCheck.on : "à refaire"}`);
}'
```

La commande liste les cas dont `verification.status` est `captured`, chacun avec sa note s'il en a une, puis chacun de ses relevés : son parcours, la capture de l'agent, et `à refaire` ou la date où le mainteneur l'a refait. Un autre statut s'ajoute après la dernière apostrophe, séparé par une espace : `' disputed` liste les cas contestés, `' counter-checked` les cas contre-vérifiés.

Un cas `captured` qui a une note et des relevés déjà refaits est un cas contre-vérifié qui a gagné des lignes : voir [Un cas qui a gagné des lignes](#un-cas-qui-a-gagné-des-lignes) avant l'étape 2.

### 2. Relire la feuille de calcul

Pour chaque cas, ouvrir la feuille que nomme son champ `worksheet` et la relire en entier, le fichier du cas à côté :

1. **Le foyer.** La section « Foyer » de la feuille, la `description` du cas et ses champs (`household` : âge, revenu d'emploi et lieu de travail de chaque adulte, enfants, `livesAlone`, `housing`) disent la même chose. C'est ce que les parcours saisissent dans les calculateurs : un foyer mal écrit fausse aussi les relevés.
2. **Les formulaires.** Chaque formulaire de la table « Formulaires et données » (`forms` du cas) est celui que les lignes suivent. Ouvrir le formulaire officiel depuis l'`url` de sa source (son `source` dans `data/sources.json`), sans ouvrir sa capture.
3. **Les hypothèses et points d'interprétation.** Chacun est une lecture de l'agent (une règle d'arrondi, un pourcentage dérivé, une ligne prise nulle, une décision du mainteneur). Le lire contre le formulaire ou le guide qu'il cite, et noter ceux qui restent à juger : ils décident entre `counter-checked` et `reviewed` à l'étape 4.
4. **Chaque ligne.** Pour chaque rangée des tableaux (une par ligne du cas, de la colonne « Ligne » à la colonne « Montant ») :
   - la colonne « Formulaire » nomme la bonne ligne du formulaire officiel, et le libellé est le sien ;
   - la colonne « Calcul » se refait à la main ou à la calculatrice, au cent, avec la règle d'arrondi de la section « Règles d'arrondi » de la feuille, et donne le montant de la rangée ;
   - la colonne « Données » nomme les valeurs de `data/` que le calcul utilise, et elles seules : le préfixe de chaque chemin est le fichier que la section « Formulaires et données » lui associe, et la valeur à ce chemin est celle que le calcul prend. Que cette valeur soit la bonne est l'affaire de sa citation (procédure plus haut) ; `curl "http://localhost:5080/sources?status=captured"` dit lesquelles attendent encore ;
   - une ligne qui reprend ou additionne des lignes précédentes reprend leurs montants.

   Le check vérifie déjà que chaque rangée finit par le montant du fichier du cas, que chaque chemin de `data/` existe et que chaque formulaire a sa capture : la relecture vérifie le reste, que le calcul et la ligne de formulaire sont justes.
5. **Les relevés d'oracle.** La section « Relevés d'oracle » décrit chaque calculateur, ce que son parcours saisit et ses tableaux d'écarts. Relire chaque explication d'un écart de plus d'un dollar (`explanation` du cas, note sous le tableau) : l'étape 3 la mettra à l'épreuve.

Une ligne fausse, une ligne de formulaire qui n'est pas la bonne ou une hypothèse refusée suffit à contester le cas (étape 4) ; noter laquelle, et ce qui a été trouvé.

### 3. Refaire chaque relevé d'oracle

Pour chaque relevé du cas (les lignes de l'étape 1), sans ouvrir la capture de l'agent (`data/captures/<capture>/`) ni partir des montants du cas pour remplir le calculateur :

1. **Refaire le relevé** avec le même parcours, sur le même cas, sous un identifiant de capture du jour : celui de l'agent, sa date remplacée par celle du jour. Depuis la racine du clone, les trois premières lignes recopiées de la liste de l'étape 1 :

   ```text
   cas=data/reference-cases/2026/ottawa-single-85000.json
   flow=cra-pdoc
   agent=2026-11-24-cra-cdrp-ottawa-single-85000
   id="$(date +%F)-${agent#????-??-??-}"
   pnpm --dir tools/capture capture --flow "$flow" --case "$cas" --id "$id"
   ```

   L'outil remplit le calculateur avec le foyer du cas et écrit la capture dans `data/captures/$id/`, avec les montants lus dans `amounts.json` (`tools/capture/README.md`, « Relever un oracle »). Si l'identifiant existe déjà (un relevé de l'agent du même jour : l'outil répond `already-exists` et n'écrit rien), ajouter `-contre-verification` à la fin : `id="$id-contre-verification"`, puis relancer la dernière commande. Un parcours dure de quelques secondes à une minute.
2. **Vérifier la saisie.** Le `meta.json` de la nouvelle capture donne dans `flow.inputs` ce que le parcours a saisi (province, revenu ou salaire par paie, nombre de paies, situation) : ce doit être le foyer relu à l'étape 2. Sa `screenshot.png` montre la dernière page de résultat.
3. **Comparer ses montants à ceux du cas** :

   ```text
   pnpm --dir tools/capture compare --case "$cas" --capture "$id"
   ```

   Pour chaque montant que le relevé de l'agent compare, l'outil relit la nouvelle capture comme le cas la lit (la somme des montants de `from`, chacun sans son signe, un tiret valant zéro) et écrit, sur une ligne, le montant refait, celui que l'agent a lu, celui du cas (`expected`) et l'écart au cas, précédés d'un verdict :
   - `ok` : à un dollar ou moins du cas, l'arrondi d'un oracle qui arrondit au dollar ou des paies d'un calcul de retenues ;
   - `EXPLAINED` : à plus d'un dollar du cas, mais l'oracle redonne, à un dollar près, ce que l'agent a lu, et le cas explique cet écart. L'explication suit la ligne : la relire et juger si elle tient (une hypothèse différente de l'oracle, un arrondi, une erreur de la feuille corrigée) ;
   - `GAP` : à plus d'un dollar du cas sans explication, ou l'oracle ne redonne plus ce que l'agent a lu ;
   - `MISSING` : un montant de `from` manque dans la nouvelle capture.

   Il finit par le décompte, et sort avec le code 0 si chaque montant est `ok` ou `EXPLAINED`, 1 s'il reste un `GAP` ou un `MISSING`, 2 pour un argument invalide : une capture absente, prise sur un autre cas, par un parcours que le cas n'a pas, ou la capture de l'agent elle-même, que l'outil refuse.

Un écart d'un `GAP` n'est pas à corriger : il se note pour l'étape 4 (quel relevé, quel montant, l'écart refait). Un calculateur mis à jour depuis le relevé de l'agent (sa version, souvent affichée sur ses pages) peut l'expliquer : la note le dit, et c'est une tâche de la file qui reprendra le cas.

**Un calculateur qui ne se rejoue pas.** Le parcours échoue (code 1 : `navigation-failed` ou `timeout` pour une page qui a changé, `http-error` pour un site qui refuse l'outil) et n'écrit rien. Remplir alors le calculateur à la main dans un navigateur ordinaire : son URL est dans la table des parcours de `tools/capture/README.md`, avec ce que le parcours saisit (le CDRP, par exemple, en dix paies du 15 mars au 15 décembre). Noter ce qui a été saisi et chaque montant lu, avec son libellé, puis comparer chaque montant à l'`expected` de sa comparaison dans le cas, à un dollar près ou selon son `explanation`. Cette note va dans le `counterCheck` du relevé à l'étape 4, sans capture. Un calculateur qui ne couvre plus l'année du cas ne se refait pas : le cas reste `captured`, avec une note de l'étape 4 qui le dit, et une tâche de la file choisit un autre oracle.

### 4. Poser le statut dans le fichier du cas

Ouvrir le fichier du cas et changer seulement ceci :

1. **Chaque relevé refait** reçoit son `counterCheck`, à côté de son `flow` : la date du relevé refait, et sa capture, ou la note d'un relevé refait à la main (format dans `data/reference-cases/README.md`, « Relevé refait ») :

   ```json
   "flow": "cra-pdoc",
   "counterCheck": { "on": "2026-11-25", "capture": "2026-11-25-cra-cdrp-ottawa-single-85000" },
   ```

   ```json
   "counterCheck": { "on": "2026-11-25", "note": "Le parcours échoue (page changée). Rempli à la main : Ontario, 2026, dix paies de 8 500,00 $ du 15 mars au 15 décembre ; lu : impôt fédéral 10 226,63 $, impôt provincial 5 323,96 $, RPC 4 230,45 $, RPC2 416,00 $, AE 1 123,07 $." }
   ```

2. **`verification`** du cas, remplacée en entier, avec `by` à `maintainer`, ou à `agent` avec une `note` où l'agent se nomme, et `on` à la date du jour :
   - la feuille est juste (étape 2) et chaque relevé refait donne `ok`, ou `EXPLAINED` avec une explication qui tient : `counter-checked` ;
   - de même, et la seconde lecture a lu et accepte chaque hypothèse et point d'interprétation de la feuille : `reviewed` ;
   - une ligne fausse, une hypothèse refusée, un `GAP` ou une explication qui ne tient plus : `disputed`, avec une `note` qui dit quelle ligne ou quel relevé, et quel écart :

   ```json
   "verification": { "status": "counter-checked", "by": "maintainer", "on": "2026-11-25" }
   ```

   ```json
   "verification": { "status": "disputed", "by": "maintainer", "on": "2026-11-25", "note": "Relevé cra-pdoc refait (capture 2026-11-25-cra-cdrp-ottawa-single-85000) : « Retenue d'impôt fédéral, somme des 10 paies » 10 231,63 $, contre 10 226,63 $ lus par l'agent et 10 226,60 $ au cas (federal.net-tax), écart de 5,03 $." }
   ```

   Un relevé qui n'a pas pu être refait (un calculateur qui ne couvre plus l'année) laisse le cas `captured` : remplacer seulement la `note` de sa `verification`, qui dit lequel et pourquoi, et garder `by` à `agent`.

Ne jamais changer une valeur attendue (`amount` d'une ligne), ni les lignes, les relevés de l'agent (`capture`, `lines`, `amount`, `expected`, `gap`, `explanation`), le foyer, les formulaires ou la feuille de calcul ; ne jamais toucher aux captures de l'agent. Un cas faux se marque `disputed` : c'est une tâche de la file qui le corrige, en le disant dans sa feuille, et il repart de `captured`. Un cas contesté arrête toute tâche qui le lit (`sidehub-cli task blocker`), jusqu'à cette correction.

### 5. Lancer le check, commiter

```text
bash scripts/check.sh
```

Il doit sortir avec le code 0. Il vérifie entre autres que chaque `counterCheck` nomme une capture prise par le même parcours sur le même cas, autre que celle de l'agent, et qui a chaque montant que le relevé compare, ou une note, et qu'un cas `counter-checked` ou `reviewed` a refait chacun de ses relevés. Puis un commit par séance, qui ne contient que les cas contre-vérifiés et les captures des relevés refaits :

```text
git add data/reference-cases/ data/captures/
git commit -m "chore(reference-cases): counter-check the 2026 cases of a single person in Ottawa"
```

Une capture commitée ne se modifie ni ne se supprime plus. Une capture prise par erreur, avant le commit, se supprime : `rm -r data/captures/<id>`.

### Un cas qui a gagné des lignes

Un cas déjà contre-vérifié auquel une tâche de la file ajoute un poste gagne des lignes et des relevés, et rien d'autre ne change : il repasse à `captured` par `agent`, avec une note qui nomme les lignes ajoutées (règle de la phase 2 de `docs/product/roadmap.md`). Ses anciens relevés gardent leur `counterCheck` ; les nouveaux n'en ont pas. Ne contre-vérifier que ce qui a été ajouté :

1. **Retrouver la dernière version contre-vérifiée** dans l'historique du cas, la plus récente dont le statut est `counter-checked` ou `reviewed`, puis ce qui a changé depuis :

   ```text
   cas=data/reference-cases/2026/ottawa-single-85000.json
   for c in $(git log --format=%H -- "$cas"); do git show "$c:$cas" | grep -Eq '"status": "(counter-checked|reviewed)"' && { echo "$c"; break; }; done
   ```

   La commande écrit l'empreinte du commit de cette version ; puis, avec elle :

   ```text
   git diff <commit> -- "$cas" docs/reference-cases/2026/ottawa-single-85000.md
   ```

   Dans le fichier du cas, le diff ne doit montrer que des ajouts (lignes en `+`), à une exception : l'objet `verification`. Une ligne retirée ou changée ailleurs (un montant, un relevé de l'agent, le foyer) suffit à contester le cas : un cas contre-vérifié ne change jamais. Dans la feuille, le diff montre les rangées ajoutées et le texte qui les décrit.
2. **Relire seulement les rangées ajoutées** (étape 2), avec les hypothèses et le texte nouveaux de la feuille.
3. **Refaire seulement les relevés `à refaire`** de la liste de l'étape 1 (étape 3). Un ancien relevé qui a gagné des comparaisons (des objets ajoutés à ses `lines`) se compare de nouveau sur la capture du relevé refait la première fois, son `counterCheck.capture` : `pnpm --dir tools/capture compare --case "$cas" --capture <counterCheck.capture>`. Si cette capture n'a pas un montant (`MISSING`), refaire le relevé sous une nouvelle capture et remplacer son `counterCheck` par le nouveau.
4. **Poser le statut** (étape 4) : un `counterCheck` à chaque nouveau relevé, puis `verification` à `counter-checked`, `reviewed` ou `disputed`, avec `maintainer` ou `agent` (et sa note) et la date du jour.
5. **Lancer le check, commiter** (étape 5).

## Texte pour codex : les cas de référence

À copier tel quel dans une session codex, ou de tout autre agent qui n'a pas écrit les cas, lancée à la racine du clone. L'agent suit la procédure jusqu'au commit, sans pousser, et juge lui-même les hypothèses des feuilles ; le mainteneur refait à la main les relevés qu'un parcours ne rejoue plus.

```text
Tu contre-vérifies, en seconde lecture, les cas de référence de ce dépôt et leurs relevés d'oracle. Lis d'abord la
section "Contre-vérifier un cas de référence" de docs/sources/contre-verification.md, data/reference-cases/README.md
et tools/capture/README.md (section "Relever un oracle"), puis suis la procédure à la lettre :

1. Installe l'outil de capture : corepack enable, puis pnpm --dir tools/capture install --frozen-lockfile (et
   pnpm --dir tools/capture exec playwright install chromium si Chromium manque). Liste les cas qui attendent avec la
   commande node de l'étape 1. Un cas qui a une note et des relevés déjà refaits a gagné des lignes : suis la partie
   "Un cas qui a gagné des lignes", qui ne contre-vérifie que ce qui a été ajouté depuis la version contre-vérifiée.
2. Pour chaque cas, relis sa feuille (champ worksheet) : le foyer contre le champ household, chaque formulaire et
   chaque ligne de formulaire depuis l'url de sa source dans data/sources.json (jamais sa capture), chaque calcul refait
   au cent avec la règle d'arrondi de la feuille, chaque chemin de data/ qui doit être une valeur que le calcul utilise.
   Ne contre-vérifie pas les citations elles-mêmes. Note chaque hypothèse ou point d'interprétation à juger.
3. Refais chaque relevé sans ouvrir data/captures/<capture de l'agent>/ : la commande capture --flow de l'étape 3, sous
   l'identifiant de l'agent daté du jour (suffixe -contre-verification s'il existe), vérifie flow.inputs dans son
   meta.json contre le foyer, puis lance la commande compare de l'étape 3 et garde sa sortie.
   Si un parcours échoue (code 1), ne remplis rien à la main et n'écris aucun counterCheck pour ce relevé : note-le
   pour le mainteneur, et le cas reste captured.
4. Dans le fichier du cas, change seulement ceci :
   - un "counterCheck": { "on": "<date du jour>", "capture": "<ta capture>" } à côté du flow de chaque relevé refait ;
   - si chaque relevé est refait et donne ok ou EXPLAINED avec une explication qui tient, et que la feuille est juste :
     "verification": { "status": "counter-checked", "by": "agent", "on": "<date du jour>", "note": "<ton nom et
     modèle> : ..." }, ou "reviewed" si tu acceptes aussi chaque hypothèse de la feuille ;
   - une ligne fausse, une ligne de formulaire qui n'est pas la bonne, un GAP, un MISSING ou une explication qui ne
     tient plus : "disputed", avec une "note" qui dit quelle ligne ou quel relevé, et quel écart ;
   - un relevé que tu n'as pas pu refaire : laisse verification à captured par agent.
   Ne change jamais une valeur attendue, les lignes, les relevés de l'agent (capture, lines, amount, expected, gap,
   explanation), le foyer, les formulaires ni la feuille ; ne touche jamais aux captures de l'agent.
5. Lance bash scripts/check.sh : il doit sortir avec le code 0. S'il échoue, corrige seulement ce que tu as écrit.
6. Commite seulement les cas modifiés et tes nouvelles captures, sans pousser :
   git add data/reference-cases/ data/captures/
   git commit -m "chore(reference-cases): counter-check <cas>"
   Puis rends au mainteneur : le statut posé sur chaque cas, chaque cas disputed avec sa note, chaque écart EXPLAINED
   avec son explication et ton avis, chaque hypothèse de feuille à juger, et chaque relevé qu'un parcours n'a pas
   rejoué, à refaire à la main.
```
