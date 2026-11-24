# Contre-vérifier les citations

La procédure que suit le mainteneur, seul ou avec codex, pour contre-vérifier les citations des données de référence (`docs/architecture.md`, D3 et D4). Un agent de la file relève chaque valeur avec l'outil de capture et la marque `captured` ; le niveau affiché reste « À confirmer » tant que le mainteneur ne l'a pas retrouvée lui-même depuis la source, sans partir de la capture de l'agent. Cette procédure ne bloque pas la file : elle bloque la publication d'un poste (spec, section 4).

Le format des fichiers est celui de [`data/README.md`](../../data/README.md). Un texte prêt à donner à codex est à la fin : [Texte pour codex](#texte-pour-codex).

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

## 3. Contre-vérifier chaque citation

Pour chaque citation de la liste, dans son ordre :

1. **Ouvrir la source sans regarder la capture.** Ouvrir l'`url` de la source dans un navigateur. Ne pas ouvrir `data/captures/<capture>/` ni s'appuyer sur `quote` pour trouver la valeur : la contre-vérification doit retrouver la valeur par un autre chemin que celui de l'agent.
2. **Retrouver la valeur et son emplacement.** Avec `location` et le chemin de la valeur (`$.brackets[1].rate` : le taux de la deuxième tranche), chercher dans la page ou le document le tableau, la ligne ou la page qui donne la valeur. Pour une interprétation 2, refaire le calcul que dit la `justification`. Pour une interprétation 3, lire le texte qui fonde la règle et juger si la `justification` le lit correctement.
3. **Comparer.** La valeur trouvée doit être exactement `value`, une fois écrite au format des fichiers (un montant en dollars, un taux en fraction), et l'emplacement doit être celui que dit `location`. Ensuite seulement, relire `quote` : le texte doit se trouver à cet emplacement.
4. **Poser le statut dans le fichier de données.** Ouvrir `file` et, au `path` de la valeur, remplacer l'objet `verification` de sa citation, et rien d'autre :
   - la valeur est retrouvée, à son emplacement, et son interprétation est 1 ou 2 : `counter-checked` ;
   - la valeur est retrouvée et son interprétation est 3 : `counter-checked` si l'interprétation reste à juger, `reviewed` si le mainteneur l'a lue et l'accepte. Seul `reviewed` lève le « À confirmer » d'une interprétation 3 ;
   - la valeur n'est pas retrouvée, diffère, n'est pas à l'emplacement dit, ou l'interprétation 3 est refusée : `disputed`, avec une `note` d'une phrase qui dit ce qui n'a pas été retrouvé (la note est obligatoire pour `disputed` : sans elle, l'API refuse de démarrer).

   Avec `by` à `maintainer` et `on` à la date du jour de la contre-vérification, `aaaa-mm-jj` :

   ```json
   "verification": { "status": "counter-checked", "by": "maintainer", "on": "2026-11-25" }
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

Si l'API refuse de démarrer, son message nomme le fichier, le chemin JSON et l'erreur (un statut mal écrit, `disputed` sans note, `by` resté à `agent`) : corriger le fichier, puis relancer.

## 5. Lancer le check

```text
bash scripts/check.sh
```

(`pwsh scripts/check.ps1` sous Windows.) Il doit sortir avec le code 0. Il vérifie entre autres que chaque fichier de données se charge et que chaque citation se trouve toujours dans le texte de sa capture.

## 6. Commiter

Un commit par séance, qui ne contient que les fichiers de données modifiés, avec un message en anglais au format conventionnel :

```text
git add data/2026/
git commit -m "chore(data): counter-check the citations of the 2026 federal income tax"
```

## Texte pour codex

À copier tel quel dans une session codex lancée à la racine du clone. Codex suit la procédure jusqu'au commit, sans pousser ; le mainteneur garde la décision sur les interprétations 3 et relit le commit avant de le pousser.

```text
Tu contre-vérifies, pour le mainteneur, les citations des données de référence de ce dépôt. Lis d'abord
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
      - valeur retrouvée, interprétation 1 ou 2 : { "status": "counter-checked", "by": "maintainer", "on": "<date du jour>" } ;
      - valeur retrouvée, interprétation 3 : counter-checked, et ajoute la citation à la liste des interprétations
        à revoir par le mainteneur. N'écris "reviewed" que si le mainteneur te dit qu'il accepte cette interprétation ;
      - valeur non retrouvée, différente ou ailleurs que location dit : "disputed", avec une "note" d'une phrase qui
        dit ce que tu as trouvé à la place.
   Ne change jamais value, quote, location, capture, recordedOn ni interpretation, ne touche jamais à data/captures/,
   ne corrige jamais une valeur : une valeur fausse se marque disputed.
4. Relance l'API et vérifie que les citations traitées ont quitté ?status=captured.
5. Lance bash scripts/check.sh : il doit sortir avec le code 0. S'il échoue, corrige seulement ce que tu as écrit.
6. Commite seulement les fichiers de données modifiés, sans pousser :
   git commit -m "chore(data): counter-check the citations of <fichiers>"
   Puis rends au mainteneur : le nombre de citations traitées par statut, chaque citation disputed avec sa note, et
   chaque interprétation 3 à revoir avec ce que dit le texte de la source.
```
