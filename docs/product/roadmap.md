# Ottawa vs Gatineau : feuille de route

Ce fichier découpe [`spec.md`](spec.md) en phases jusqu'au site public de la v1, puis la phase en cours en tâches. Chaque tâche de la phase en cours est assez détaillée pour devenir une tâche SideHub telle quelle : son titre, puis sa description. Les phases suivantes seront détaillées quand la précédente aura donné ses résultats. Les décisions d'architecture sont dans [`../architecture.md`](../architecture.md).

Les tâches passent une par une, dans l'ordre, dans la file de l'agent de ce dépôt. Chacune est exécutée par un agent neuf, qui n'a ni la conversation qui l'a préparée ni le contexte des tâches précédentes, et personne ne relit entre deux tâches. Chaque tâche ne s'appuie donc que sur ce que les précédentes ont livré dans le dépôt.

## Règles communes à toutes les tâches

1. **Lire avant d'agir** : `AGENTS.md` (à partir de la tâche 1.2), [`../architecture.md`](../architecture.md), [`spec.md`](spec.md), la tâche elle-même, puis les sections « Résultat » des tâches déjà faites dans ce fichier. Un « Résultat » qui corrige la description d'une tâche suivante prime sur elle : suis-le et dis-le dans ton résumé.
2. **HardSlice** : chaque élément se construit avec son skill et son template (`add-module`, `add-aggregate`, `add-slice`, `add-domain-event`), jamais à la main. Seule exception : celles que [`../architecture.md`](../architecture.md) (D6) écrit, et que la tâche rappelle. Ne jamais modifier un fichier protégé (liste dans `AGENTS.md`, section « Forbidden »), ne jamais affaiblir une règle.
3. **Une tâche n'est finie que quand `bash scripts/check.sh` réussit** (code de sortie 0), et pour une tâche qui touche `web/` ou `tools/`, leurs commandes de vérification aussi. Puis un commit, sans pousser, message en anglais au format conventionnel (`feat(taxation): ...`). Puis `sidehub-cli task done --summary "..."`.
4. **Données de référence** : chaque nombre qui sert au calcul cite sa source selon la grille de confiance (architecture, D3) et renvoie à une capture faite avec `tools/capture` (D4). Jamais une valeur de mémoire, jamais une valeur inventée. Une valeur sans source officielle trouvée porte l'autorité et l'interprétation qu'elle mérite, avec sa justification, et le niveau « À confirmer » qui en découle. L'agent ne marque jamais une citation « contre-vérifiée » ni « revue » : c'est le mainteneur.
5. **Règle de calcul** : on part des cas de référence (`data/reference-cases/`, `docs/reference-cases/`), traduits en tests avant le code. On ne change jamais une valeur attendue pour faire passer un test. Si un cas semble faux, on s'arrête.
6. **S'arrêter plutôt qu'inventer** : `sidehub-cli task blocker --reason "..."`, avec une raison claire (ce qui manque, ce qui a été essayé, ce qu'il faut décider), plutôt que d'inventer une donnée, de contourner une règle ou de rendre une tâche à moitié faite.
7. **Frictions HardSlice** : toute friction (règle qui bloque un besoin légitime, diagnostic flou ou trompeur, template ou skill qui ne couvre pas le besoin, documentation qui manque) et toute suggestion, même petite, va dans [`../hardslice-friction.md`](../hardslice-friction.md) au moment où elle arrive, au format de son modèle. Le résumé de fin de tâche cite les entrées ajoutées, ou dit qu'il n'y en a aucune. Ne jamais corriger HardSlice depuis ce dépôt.
8. **Fin de tâche** : cocher la tâche ici (`- [x] Fait le <date>`), puis écrire sous elle « Résultat » (ce qui a été livré, chiffres compris) et « Ce qui change les tâches suivantes ».
9. **Écriture** : aucun tiret cadratin, nulle part (docs, code, commentaires, commits) : une virgule, deux-points, des parenthèses ou un point à la place. Documentation produit en français ; code, noms de types et messages de commit en anglais.
10. **Outils** : .NET 10 (`export PATH="$HOME/.dotnet:$PATH"`), Docker pour les tests d'intégration, Node 24 et pnpm par corepack (`corepack enable`). Jamais de clé ni de secret dans le dépôt.

## Prérequis humains

Ce que seul le mainteneur peut faire. Aucune tâche de la phase 1 n'en dépend ; chaque tâche qui en dépendra le dira.

- [ ] **P1. Hook pre-commit** (après la tâche 1.1) : `git config core.hooksPath .githooks`. Facultatif : le check tourne de toute façon dans chaque tâche et en CI.
- [ ] **P2. Pousser `main`** quand les tâches sont commitées (bouton « À pousser » de SideHub ou `git push`). La CI HardSlice (`.github/workflows/hardslice.yml`) tourne alors sur GitHub, dans la limite des minutes gratuites tant que le dépôt est privé.
- [ ] **P3. Contre-vérifier les citations avec codex**, au fil des tâches 1.6 à 1.11, selon la procédure que la tâche 1.5 écrit (`docs/sources/contre-verification.md`), et revoir les interprétations 3. Ne bloque pas la file : bloque la publication d'un poste (spec, section 4).
- [ ] **P4. Base de données** (avant la phase 4) : créer la base `ottawavsgatineau` et un rôle à elle dans le PostgreSQL `pgvector` du projet Railway `side-hub`, activer son proxy TCP public, garder la chaîne de connexion pour le service API.
- [ ] **P5. Projet Railway `ottawavsgatineau`** (avant la phase 5) : le créer, le relier au dépôt GitHub, créer un jeton de projet et le mettre dans les secrets GitHub Actions (`RAILWAY_TOKEN`).
- [ ] **P6. Domaines** (avant la phase 5) : vérifier la disponibilité puis acheter `ottawavsgatineau.com` et `gatineauvsottawa.com` chez Cloudflare ; activer Cloudflare Web Analytics.
- [ ] **P7. Avant le lancement** : vérifier les conditions de reproduction des captures de pages officielles dans un dépôt public (spec, question 4), rendre le dépôt public, protéger la branche `main` (checks requis).
- [ ] **P8. Plus tard** : vérifier l'éligibilité au `.ca` (présence au Canada exigée par l'ACEI).
- [ ] **P9. Facultatif, côté HardSlice** : un template de query qui calcule sans agrégat stocké (voir `../hardslice-friction.md`). Les tâches s'en passent, et l'utiliseront s'il existe.

## Phase 1 : fondations et premier poste vérifié

But : prouver toute la chaîne sur le poste qui compte le plus, l'impôt et les cotisations d'une personne seule salariée en 2026, des deux côtés. Données citées et capturées, cas de référence relevés sur les oracles officiels, calcul testé ligne à ligne, servi par `GET /comparisons`.

### 1.1 Générer la solution avec le template HardSlice

- [x] Fait le 2026-11-24.

Contexte : le dépôt ne contient que `docs/` (architecture, spec, feuille de route, journal des frictions) et des fichiers que SideHub génère pour ses agents : `AGENTS.md` et `GEMINI.md` à la racine (ignorés par git via `.git/info/exclude`), `.claude/commands/sidehub.md` et `.sidehub/`. Les templates HardSlice `0.3.0-preview.1` sont installés (`dotnet new list hardslice`), le SDK .NET 10 et Docker aussi.

À lire : `/root/Github/hardslice/docs/getting-started.md`, la section « Known limitations » de `/root/Github/hardslice/README.md`, `docs/architecture.md`, et `/root/Github/ghostline/AGENTS.md` (sa section « Ghostline » et « HardSlice preview » sont le modèle de la section à écrire).

Travail :
- Supprimer `AGENTS.md` et `GEMINI.md` générés par SideHub (ce ne sont pas des fichiers du projet), retirer leurs lignes `/AGENTS.md` et `/GEMINI.md` de `.git/info/exclude` (fichier local, jamais commité) et y ajouter `/AGENTS.override.md`, où SideHub écrira ses consignes une fois que `AGENTS.md` sera celui de HardSlice, comme dans Ghostline. Ne toucher à aucune autre ligne.
- Générer la solution à la racine : `dotnet new hardslice-api --name OttawaVsGatineau --no-sample --output .`. Si le template refuse un fichier existant, ne jamais forcer sur `docs/` : s'arrêter et le dire.
- Lancer `bash scripts/check.sh` sur la solution telle que générée.
- Compléter la partie de l'application d'`AGENTS.md` (le template la laisse à l'application) : une section « Ottawa vs Gatineau » qui dit ce qu'est le projet, renvoie à `docs/product/spec.md`, `docs/architecture.md` et `docs/product/roadmap.md` (à lire avant toute fonctionnalité), résume les règles des données (architecture D1, D3, D4 : chaque nombre cité et capturé, jamais de mémoire, jamais « contre-vérifiée » par un agent), les exceptions HardSlice de D6, les règles d'écriture (aucun tiret cadratin, docs en français, code en anglais), et une section « HardSlice preview » sur le modèle de Ghostline (template toujours, journal des frictions, résumé qui cite les entrées, ne jamais corriger HardSlice d'ici).
- Vérifier avec `git status --ignored` qu'aucun fichier de SideHub ni secret n'entre dans le commit.

Critères d'acceptation :
- `bash scripts/check.sh` sort avec 0.
- Le commit contient la solution générée (`OttawaVsGatineau.slnx`, `src/OttawaVsGatineau/`, `src/OttawaVsGatineau.Domain/`, `tests/`, `hardslice.json`, `scripts/`, `docs/rules/`, `.claude/CLAUDE.md`, `.claude/settings.json`, `.claude/skills/`, `.github/workflows/hardslice.yml`, `.githooks/`), et l'`AGENTS.md` de HardSlice avec la section « Ottawa vs Gatineau ».
- Ni `.sidehub/`, ni `AGENTS.override.md`, ni `.claude/commands/sidehub.md`, ni `.claude/settings.local.json` ne sont suivis par git ; `docs/` est inchangé, sauf ce fichier et le journal des frictions.

HardSlice à l'épreuve : la génération dans un dossier qui n'est pas vide (`--output .`, avec `docs/` et `.claude/` déjà là) et sa cohabitation avec les fichiers d'instructions d'un autre outil ; un premier check sur une solution sans le module d'exemple.

#### Résultat

- `AGENTS.md` et `GEMINI.md` de SideHub supprimés ; dans `.git/info/exclude`, les lignes `/AGENTS.md` et `/GEMINI.md` retirées et `/AGENTS.override.md` ajoutée, les autres lignes inchangées (`/.sidehub`, `/.claude/commands/sidehub.md`).
- `dotnet new hardslice-api --name OttawaVsGatineau --no-sample --output .` a réussi du premier coup, sans `--force` : aucun fichier de `docs/` ni de `.claude/commands/` touché. Essayé à part dans un dossier temporaire : avec un `AGENTS.md` déjà là, le template refuse (code 73) et n'écrit rien.
- Le template génère aussi `.agents/`, `.codex/`, `.config/`, `.github/hooks/`, `.github/copilot-instructions.md`, `.hardslice/generation/` (base des futures montées de version), `GEMINI.md` (celui de HardSlice, qui importe `AGENTS.md`), `global.json` et les `Directory.*.props/targets` : tous commités avec la solution.
- Premier `bash scripts/check.sh` sur la solution telle que générée : code 0 en 44 secondes, 61 tests unitaires, 91 tests d'architecture et 13 tests d'intégration (PostgreSQL par Testcontainers), aucun avertissement.
- `AGENTS.md` : section « Ottawa vs Gatineau » (le projet, les documents à lire, les règles des données D1 à D5, les deux exceptions de D6, l'écriture, les secrets) et « HardSlice preview » sur le modèle de Ghostline. Écrites en anglais comme le reste du fichier, qui est le kit des agents et non une documentation produit.
- `.gitignore` : `.claude/settings.local.json` ajouté. Il n'était ignoré que par le fichier d'exclusion global de git de cette machine.
- `git status --ignored` : seuls `.claude/commands/` (SideHub) et `.claude/settings.local.json` sont ignorés, aucun secret dans le commit.
- Deux entrées ajoutées au journal des frictions : le `.gitignore` généré qui laisse `.claude/settings.local.json`, et la génération dans un dépôt existant, non documentée, avec `.claude/` protégé en entier.

#### Ce qui change les tâches suivantes

- `AGENTS.md` existe : à lire en premier à partir de la tâche 1.2, comme le dit la règle 1. Les consignes de SideHub iront dans `AGENTS.override.md`, jamais dans `AGENTS.md`.
- Tout `.claude/` est protégé (section « Forbidden ») : une tâche ne crée ni ne modifie rien dedans.
- Les hooks de Claude Code (`.claude/settings.json`) sont actifs pour les sessions suivantes : ils lancent le check avant de rendre la main.

### 1.2 Outil de capture des sources

- [x] Fait le 2026-11-24.

Contexte : chaque valeur de référence doit renvoyer à une preuve reproductible de sa source (architecture, D4). Les agents tournent en root sur le VPS, sans interface graphique ; Chromium de Playwright est déjà installé (`~/.cache/ms-playwright`). `scripts/` est un dossier protégé par HardSlice : l'outil va dans `tools/capture/`.

À lire : `docs/architecture.md` (D3, D4), `AGENTS.md`.

Travail :
- Un petit paquet Node dans `tools/capture/` (pnpm, TypeScript exécuté directement par Node 24, sans étape de build), qui dépend de `playwright` à une version dont Chromium est déjà installé si possible.
- `pnpm --dir tools/capture capture --url <URL> --id <captureId> [--selector <css>] [--pdf-page <n>]` : ouvre l'URL dans Chromium sans interface (`--no-sandbox` en root), attend la fin du chargement (60 s au plus), et écrit dans `data/captures/<captureId>/` : `screenshot.png` (la page entière, ou la zone du sélecteur), `text.txt` (le texte visible), `meta.json` (URL demandée, URL finale, instant du relevé en UTC, statut HTTP, titre, type de contenu, empreinte SHA-256 de `text.txt`, version de l'outil).
- Un PDF : pas de capture d'écran, mais l'empreinte SHA-256 du fichier dans `meta.json` et le texte de la page `--pdf-page` (ou de tout le document) dans `text.txt`.
- Une capture est immuable : un identifiant qui existe déjà est refusé. Format de l'identifiant : `<aaaa-mm-jj>-<éditeur>-<sujet>` en minuscules et tirets (par exemple `2026-11-25-cra-taux-federaux`).
- Erreurs claires et code de sortie non nul : URL injoignable, statut 4xx ou 5xx, délai dépassé, sélecteur introuvable.
- Tests avec `node --test`, sans Internet : une page HTML et un PDF de test servis par un serveur local, l'identifiant déjà pris, le sélecteur introuvable.
- `tools/capture/README.md` en français, et une section « Capturing a source » dans `AGENTS.md`.
- Un essai réel, gardé et commité : la page des taux d'impôt fédéraux des particuliers sur canada.ca, en français.

Critères d'acceptation :
- `pnpm --dir tools/capture test` réussit, et `bash scripts/check.sh` aussi.
- L'essai réel a sa capture complète dans `data/captures/`, dont le texte contient les taux de la page.
- Une seconde capture avec le même identifiant est refusée sans rien écrire.

HardSlice à l'épreuve : un outil hors .NET dans une solution HardSlice. Noter si le check, les hooks (le check complet en fin de tour même quand seul du TypeScript a changé) ou les dossiers protégés gênent, et ce qu'il aurait fallu prévoir.

#### Résultat

- `tools/capture/` : paquet pnpm (`pnpm@12.23.0` par corepack), TypeScript exécuté directement par Node 24, sans build. Dépendances figées : `playwright` 1.58.1, dont Chromium (révision 1208, Chromium 145) était déjà dans `~/.cache/ms-playwright`, rien à télécharger ; `pdfjs-dist` 6.5.438 pour le texte des PDF ; `typescript` 7.0.2 et `@types/node` pour la vérification des types. `node_modules/` ignoré, `pnpm-lock.yaml` commité.
- `pnpm --dir tools/capture capture --url <URL> --id <captureId> [--selector <css>] [--pdf-page <n>]`, plus `--timeout <secondes>` (60 par défaut), `--locale` (`fr-CA` par défaut) et `--captures-dir` (pour les tests). Écrit `screenshot.png`, `text.txt` et `meta.json` comme demandé ; `meta.json` ajoute `kind`, `selector`, `pdfPage`, `pdfPageCount`, `fileSha256`, `locale` et la version de Chromium. Le délai de 60 s porte sur le chargement de la source, pas sur le démarrage du navigateur (qui a son propre délai et son erreur `browser-failed`).
- Une capture se prépare dans un dossier caché puis est renommée d'un coup : un identifiant pris est refusé avant d'ouvrir le navigateur, et une capture qui échoue n'écrit rien. Codes de sortie : 0, 1 (échec de capture, avec sa nature : `already-exists`, `unreachable`, `http-error`, `timeout`, `selector-not-found`, `pdf-page-out-of-range`), 2 (argument invalide, y compris un identifiant mal formé ou une date impossible).
- Un PDF : headless Chromium le télécharge au lieu de l'afficher ; l'outil le relit alors par l'API de requêtes du même contexte, garde son empreinte et le texte de la page demandée (ou de toutes, séparées par `\f`).
- `pnpm --dir tools/capture test` : `tsc --noEmit` puis 26 tests `node --test`, sans Internet, en 34 secondes (serveur local, PDF de deux pages généré par les tests) : page entière, zone d'un sélecteur, redirection, PDF entier et une page, identifiant déjà pris (deux cas), sélecteur introuvable ou caché ou invalide, 404, 500, délai dépassé, URL injoignable, `--selector` sur un PDF, `--pdf-page` sur une page, page hors du PDF, et sept arguments refusés. Chaque échec vérifie que rien n'est écrit.
- Essai réel gardé : `data/captures/2026-11-24-cra-taux-federaux/`, page de l'ARC « Taux d'imposition et tranches de revenu pour l'année en cours (2026) », `https://www.canada.ca/fr/agence-revenu/services/impot/particuliers/taux-imposition-tranches-revenu/annee-en-cours.html` (HTTP 200, page modifiée le 2026-06-25). Son `text.txt` contient le tableau des taux fédéraux de 2026 (14 %, 20,5 %, 26 %, 29 %, 33 %, avec leurs tranches). L'URL de l'ancienne page « taux d'impôt canadiens des particuliers » répond 404 en français : la page à jour est celle-ci. Une première capture de la page d'accueil de la section (sans les taux) a été supprimée avant tout commit. Une seconde capture avec le même identifiant est refusée (code 1) et laisse les trois fichiers identiques octet pour octet.
- `AGENTS.md` : section « Capturing a source ». `tools/capture/README.md` en français.
- `bash scripts/check.sh` : code 0 en 43 secondes, inchangé (aucun code .NET touché).
- Une entrée ajoutée au journal des frictions : le check et les hooks ne connaissent que la solution .NET (les tests de l'outil ne tournent ni dans le check ni dans la CI protégée, et le hook de fin de tour lance tout le check même quand seul du TypeScript a changé). Les dossiers protégés n'ont rien gêné.

#### Ce qui change les tâches suivantes

- Toute capture passe par `pnpm --dir tools/capture capture` (installer d'abord avec `pnpm --dir tools/capture install --frozen-lockfile`). Identifiant daté du jour du relevé. Une capture commitée ne se modifie jamais : recapturer sous un nouvel identifiant.
- `text.txt` garde les espaces insécables de la page (U+00A0 entre les chiffres et devant « $ » et « % » sur canada.ca) et les tabulations entre les cellules d'un tableau : le test des citations de la tâche 1.4 doit soit exiger le texte exact, soit comparer après une normalisation des espaces écrite et testée. À décider en 1.4.
- Le texte caché n'est pas capturé : sur la page de l'ARC, les taux provinciaux sont dans des `<details>` fermés et n'apparaissent pas dans `text.txt`. Les tâches 1.7 et 1.8 capturent donc l'Ontario et le Québec sur d'autres pages ou PDF (T4127, ministères des Finances).
- La tâche 1.6 peut citer `2026-11-24-cra-taux-federaux` pour les tranches et les taux fédéraux, ou recapturer sous un identifiant de son jour.
- La tâche 1.11 (parcours scriptés des oracles) part de `capture()` de `tools/capture/src/capture.ts` : il lui faudra une option pour agir sur la page (remplir le formulaire) entre le chargement et la capture, aujourd'hui absente. Les tests de l'outil ne tournent dans aucune CI : `web.yml` (phase 5) ou un workflow à part devra les lancer.

### 1.3 Module Sources : la grille de confiance

- [x] Fait le 2026-11-24.

Contexte : la grille de confiance (architecture, D3) est le cœur de la crédibilité du site. Elle se code une fois, dans le domaine, et tout le reste en dépend. Aucun agrégat ici : ce sont des value objects, sans base ni slice.

À lire : `docs/architecture.md` (D3, D6), `docs/product/spec.md` (section 4), les skills `add-module` et `add-aggregate` (section des value objects).

Travail :
- `add-module` : module `Sources` (route `/sources`), enregistré dans `Program.cs`.
- Avec `hardslice-value-object` (module `Sources`), un par un :
  - `Source` : identifiant (minuscules et tirets), éditeur, titre, URL absolue en `https`, autorité, justification de l'autorité (non vide), langue ;
  - `Interpretation` : niveau (1, 2 ou 3) et justification non vide ;
  - `Verification` : statut (`Captured`, `CounterChecked`, `Reviewed`, `Disputed`), qui (`agent` ou `maintainer`), date ; `CounterChecked`, `Reviewed` et `Disputed` exigent `maintainer` ;
  - `Citation` : source, texte exact (non vide), emplacement (non vide), capture, date du relevé, interprétation, vérification, date de fin de validité facultative (prix courants) ;
  - `CitedValue` : une valeur décimale et sa citation ;
  - `LineConfidence` : le niveau d'un poste, sa date de relevé la plus ancienne et ses sources, qui se construit à partir de plusieurs valeurs citées et prend la plus faible.
- Les énumérations (`SourceAuthority` A à D, `ConfidenceLevel` `Official`, `Estimate`, `ToConfirm`, les statuts) n'ont pas de template : les écrire à la main, chacune dans son fichier, et le noter dans le journal des frictions.
- La règle du niveau affiché, dans le domaine, qui reçoit la date du jour en paramètre (HS010) : `ToConfirm` si la citation n'est pas contre-vérifiée ni revue, si elle est contestée, si son interprétation est 3 sans revue, ou si sa validité est passée ; sinon `Official` pour une autorité A ou B, `Estimate` pour C ou D. Ordre du plus fort au plus faible : `Official`, `Estimate`, `ToConfirm`.

Critères d'acceptation :
- Les tests unitaires couvrent chaque ligne de la règle (chaque autorité, chaque niveau d'interprétation, chaque statut, une validité passée et une validité à venir) et chaque refus des constructeurs (`DomainException`).
- `LineConfidence` d'un poste qui mêle `Official` et `ToConfirm` donne `ToConfirm` et la date la plus ancienne.
- Le module est dans la carte d'`AGENTS.md`. Le check réussit, sans marqueur `TODO(hardslice):`.

HardSlice à l'épreuve : un premier module fait seulement de value objects, sans agrégat ni slice ; `hardslice-value-object` pour des valeurs à plusieurs champs (il génère un seul `decimal`) et des énumérations sans template.

#### Résultat

- Module `Sources` généré par `dotnet new hardslice-module --name Sources` (route `/sources`, constante `SourcesModule.Route`), enregistré dans `Program.cs` par les trois lignes imprimées, ajouté à la carte d'`AGENTS.md` (« no slice yet »).
- Six value objects générés un par un par `hardslice-value-object --module Sources`, puis complétés, dans `src/OttawaVsGatineau.Domain/Sources/` :
  - `Source(id, publisher, title, url, authority, authorityJustification, language)` : identifiant en mots de minuscules et chiffres séparés par un seul tiret (`cra-indexation-2026`), éditeur et titre non vides, `Uri` absolue en `https`, autorité définie, justification non vide, langue en code ISO 639-1 de deux minuscules (`fr`, `en`). `IsPublicAuthority` vaut vrai pour A et B.
  - `Interpretation(level, justification)` : niveau `InterpretationLevel` (1 `ReadAsIs`, 2 `Derived`, 3 `Interpreted`), justification non vide.
  - `Verification(status, by, on)` : `VerificationStatus` (`Captured`, `CounterChecked`, `Reviewed`, `Disputed`), `Verifier` (`Agent`, `Maintainer`), date `DateOnly`. Tout statut autre que `Captured` exige `Maintainer`. `IsConfirmedByMaintainer` vaut vrai pour `CounterChecked` et `Reviewed`.
  - `Citation(source, quote, location, capture, recordedOn, interpretation, verification, validUntil = null)` : tient l'objet `Source` (pas son identifiant), texte exact et emplacement non vides, identifiant de capture au format de `tools/capture` (`<aaaa-mm-jj>-<éditeur>-<sujet>`, au moins deux mots après une date réelle), dernier jour de validité facultatif, inclus, jamais avant la date du relevé.
  - `CitedValue(value, citation)` : un `decimal` et sa citation obligatoire.
  - `LineConfidence(values, today)` : au moins une valeur citée ; `Level` (le plus faible), `OldestRecordedOn` (la date de relevé la plus ancienne), `Sources` (chaque source une fois, triées par identifiant ; deux sources différentes sous le même identifiant sont refusées). Égalité par valeur, liste des sources comprise.
- Cinq énumérations écrites à la main, chacune dans son fichier, avec des valeurs explicites à partir de 1 (la valeur par défaut `0` n'est jamais valide) : `SourceAuthority` (A à D), `InterpretationLevel`, `VerificationStatus`, `Verifier`, `ConfidenceLevel` (`Official` = 1, `Estimate` = 2, `ToConfirm` = 3 : le plus faible est le plus grand). Chaque constructeur refuse une valeur non définie (`Enum.IsDefined`).
- La règle du niveau affiché est `Citation.ConfidenceOn(DateOnly today)` (et `CitedValue.ConfidenceOn`, qui la délègue) : `ToConfirm` si la citation n'est ni contre-vérifiée ni revue (donc capturée ou contestée), si son interprétation est 3 sans le statut `Reviewed`, ou si `validUntil` est avant `today` ; sinon `Official` pour A ou B, `Estimate` pour C ou D. Aucune lecture d'horloge (HS010).
- Tests unitaires : 139 nouveaux dans `tests/OttawaVsGatineau.Tests/Domain/Sources/` (200 en tout), avec des valeurs d'exemple partagées dans `SourcesSamples.cs` (date du jour tirée de `TestInstants`). Chaque autorité, chaque niveau d'interprétation croisé avec chaque statut (12 cas), une validité passée, une validité à venir et le dernier jour inclus ; chaque refus de chaque constructeur ; `LineConfidence` d'un poste qui mêle `Official` (relevé il y a 10 jours) et `ToConfirm` (il y a 40 jours) donne `ToConfirm` et la date d'il y a 40 jours.
- `bash scripts/check.sh` : code 0 en 21 secondes (200 tests unitaires, 91 d'architecture, 13 d'intégration), aucun marqueur `TODO(hardslice):`.
- Trois entrées ajoutées au journal des frictions : `hardslice-value-object` et son seul `decimal Value` (tout réécrit, tests générés qui cassent le build en cascade) ; aucune aide pour les énumérations du domaine ; un module fait seulement de value objects, qui marche, et l'étape finale d'`add-module` qui ne le prévoit pas.

#### Ce qui change les tâches suivantes

- D6 nomme `Cited<T>` : le domaine a `CitedValue`, une valeur `decimal`, comme le demandait cette tâche. Une valeur citée d'un autre type (un texte, une date) demandera un nouveau value object plutôt qu'un générique.
- Tâche 1.4 : le catalogue résout l'identifiant de source de chaque citation dans le registre avant de construire la `Citation`, qui tient la `Source` entière. Les valeurs JSON à traduire : `level` 1 à 3 vers `InterpretationLevel`, `status` (`captured`, `counter-checked`, `reviewed`, `disputed`) vers `VerificationStatus`, `by` (`agent`, `maintainer`) vers `Verifier`, `authority` (`A` à `D`) vers `SourceAuthority`, `on`, la date du relevé et `validUntil` en `aaaa-mm-jj`. Une `DomainException` d'un constructeur est une erreur de données à rapporter avec son fichier et son chemin JSON. Le format d'une capture est déjà vérifié par `Citation` ; son existence dans `data/captures/` reste à tester en 1.4.
- La date du relevé (`recordedOn`) est un champ de la citation : l'exemple de D1 ne l'a pas, le format de 1.4 doit l'ajouter (elle peut valoir la date de l'identifiant de capture, sans que le domaine l'exige).
- Tâche 1.5 : le niveau du jour d'une citation est `citation.ConfidenceOn(DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime))` ou le jour de la zone choisie ; le dire dans la slice.
- Un poste du résultat (1.17) construit `new LineConfidence(values, today)` à partir de toutes les valeurs citées qu'il utilise.

### 1.4 Fichiers de données : format, registre des sources et catalogue

- [x] Fait le 2026-11-24.

Contexte : les données de référence sont des fichiers JSON du dépôt, embarqués dans l'API et lus au démarrage (architecture, D1). Cette tâche fixe leur format, écrit le registre des sources et le catalogue qui les charge. Elle n'ajoute aucune donnée fiscale.

À lire : `docs/architecture.md` (D1, D3, D4, D6), les value objects du module `Sources` (tâche 1.3), `tools/capture/README.md`.

Travail :
- Format, documenté dans `data/README.md` (en français) avec un exemple complet :
  - `data/sources.json` : la liste des sources (les champs de `Source`) ;
  - `data/<année>/<juridiction>/<sujet>.json` : l'année, la juridiction (`federal`, `ontario`, `quebec`, `ottawa`, `gatineau`), le sujet, puis des valeurs nommées dont chaque feuille numérique est une valeur citée (`value` et `citation`), y compris dans les listes (une tranche d'imposition est un objet de valeurs citées). Une tranche sans plafond s'écrit sans plafond, jamais avec un nombre arbitraire.
- `data/sources.json` avec la source de l'essai réel de la tâche 1.2.
- Le projet web embarque `data/**/*.json` sauf `data/captures/` et `data/reference-cases/`, sous leur chemin relatif.
- `ReferenceCatalog`, contrat public du module `Sources` (architecture, D6) : lit les ressources au démarrage, refuse les champs inconnus, construit les value objects, vérifie que chaque citation nomme une source du registre, et rassemble toutes les erreurs avec leur fichier et leur chemin JSON (`data/2026/federal/income-tax.json: $.brackets[2].rate: citation missing`). L'application ne démarre pas avec des données invalides. Accès : la liste des années, un document par année, juridiction et sujet, une valeur citée par son chemin (erreur claire si elle manque).
- `ReferenceEdition` (`hardslice-value-object`) : les années présentes et l'empreinte SHA-256 de l'ensemble des fichiers embarqués, dans un ordre stable.
- Tests unitaires du catalogue sur des fichiers de test (valide, citation manquante, source inconnue, champ inconnu, tranche sans plafond, plusieurs erreurs rassemblées).
- Un test qui parcourt les vrais fichiers de `data/` : chaque citation renvoie à une capture qui existe dans `data/captures/`, et son texte exact se trouve dans le `text.txt` de la capture (espaces normalisés). Ce test protégera toutes les tâches de données suivantes.
- Un test d'intégration : l'API démarre avec les vraies données.

Critères d'acceptation :
- Chaque fichier invalide de test est refusé avec un message qui nomme le fichier et le chemin ; toutes les erreurs d'un fichier sont données en une fois.
- Une citation dont le texte n'est pas dans sa capture fait échouer le check.
- Le check réussit.

HardSlice à l'épreuve : où vit un store chargé au démarrage que plusieurs modules lisent (contrat public d'un module, ou `Shared/Persistence` qui accueille « les stores hors base que plusieurs modules utilisent ») ; des ressources embarquées depuis un dossier hors du projet. Noter la place choisie et pourquoi.

#### Résultat

- **Format**, documenté dans `data/README.md` (en français) avec un exemple complet (le registre et un barème fédéral abrégé à deux tranches, la dernière sans plafond, cités sur la capture de la tâche 1.2) : un test charge ces deux exemples avec le catalogue et vérifie leurs citations dans leur capture, la documentation ne peut donc pas dériver du code.
  - `data/sources.json` : un objet `{ "sources": [...] }`, chaque source avec exactement les champs de `Source` (`id`, `publisher`, `title`, `url`, `authority` `A` à `D`, `authorityJustification`, `language`).
  - `data/<année>/<juridiction>/<sujet>.json` : l'en-tête `year`, `jurisdiction`, `subject`, qui doit répéter le chemin du fichier, puis des valeurs nommées en camelCase : une valeur citée (`{ "value": <nombre>, "citation": {...} }`, exactement ces deux champs), un groupe de valeurs nommées ou une liste. Toute feuille est une valeur citée : un nombre nu, un texte, un booléen, `null`, un groupe ou une liste vide sont refusés. Une valeur absente s'omet (la dernière tranche n'a pas de `upTo`). Chaque valeur se lit par son chemin JSON (`$.brackets[1].rate`).
  - Citation : `source`, `quote`, `location`, `capture`, `recordedOn` (ajouté, comme le demandait la tâche 1.3), `interpretation { level, justification }`, `verification { status, by, on }` (`captured`, `counter-checked`, `reviewed`, `disputed` ; `agent`, `maintainer`), `validUntil` facultatif.
  - Conventions : montants en dollars, taux en fraction (`0.205`), une tranche `{ "upTo", "rate" }` dont le plancher est le plafond de la précédente.
- `data/sources.json` : une source, `cra-taux-imposition-2026` (ARC, page « Taux d’imposition et tranches de revenu pour l’année en cours (2026) » capturée en 1.2, autorité A). Aucune donnée fiscale.
- **Embarquement** : un `EmbeddedResource` du projet web, `../../data/**/*.json` sauf `data/captures/**` et `data/reference-cases/**`, nommé par son chemin dans le dépôt (`LogicalName="data/%(RecursiveDir)%(Filename)%(Extension)"`). Un nouveau fichier de données s'embarque sans toucher au projet.
- **`ReferenceCatalog`**, contrat public du module `Sources` (`src/OttawaVsGatineau/Features/Sources/`), avec `ReferenceDocument`, `ReferenceValue`, `ReferenceDataException` et le lecteur interne `ReferenceDataReader`. `AddSourcesModule` l'enregistre en singleton en le chargeant (`ReferenceCatalog.LoadEmbedded()`) : des données invalides lèvent une `ReferenceDataException` pendant l'enregistrement des services, et l'application ne démarre pas. Il refuse un JSON invalide, un fichier hors de l'arborescence, un registre absent, un champ inconnu ou en double à tous les niveaux, un champ obligatoire absent, un en-tête qui ne répète pas le chemin, une citation d'une source absente du registre, une source déclarée deux fois, et rapporte au chemin de l'objet chaque `DomainException` des value objects. Il rassemble toutes les erreurs de tous les fichiers en une fois : `data/2026/federal/income-tax.json: $.brackets[2].rate: citation missing.` Accès : `Years`, `Edition`, `Sources`, `Source(id)`, `Documents`, `Files`, `Document(année, juridiction, sujet)` et `FindDocument`, `Value(année, juridiction, sujet, chemin)`, et sur un document `Value(chemin)`, `FindValue(chemin)` (`null` pour une valeur omise) et `Count(chemin)` pour une liste ; un fichier, une valeur ou une liste absents lèvent une `KeyNotFoundException` qui nomme le fichier et le chemin.
- **Domaine** : `ReferenceEdition` généré par `hardslice-value-object` puis réécrit (les années, croissantes et distinctes entre 2000 et 2099, et l'empreinte SHA-256 en 64 chiffres hexadécimaux minuscules ; `FingerprintOf(fichiers)` hache la liste que `sha256sum` écrit pour les fichiers triés par chemin, recalculable par la commande de `data/README.md`). L'énumération `Jurisdiction` (`Federal` à `Gatineau`) écrite à la main. `Citation.IsQuotedIn(texte)` : la citation se trouve dans le texte d'une capture, mot pour mot une fois chaque suite d'espaces (insécables et tabulations comprises) ramenée à une espace ; rien d'autre n'est normalisé (casse, accents, apostrophes, virgules décimales). C'est la décision demandée par la tâche 1.2.
- **Tests** : 79 tests unitaires de plus (279 en tout), 1 test d'intégration de plus (14).
  - `ReferenceCatalogTests` (39 tests) sur des fichiers écrits par les tests : un fichier valide lu valeur par valeur, une tranche sans plafond, une citation manquante (le message de l'exemple de la tâche), une source inconnue, un champ inconnu à chacun des six niveaux, six erreurs de trois fichiers rassemblées, les règles du domaine rapportées à leur chemin, les feuilles refusées, les en-têtes, l'arborescence, le JSON invalide, le registre absent ou invalide, les fichiers et valeurs absents.
  - `ReferenceEditionTests` (21 tests), et 10 tests de `CitationTests` pour `IsQuotedIn`.
  - `ReferenceDataTests` (4 tests), sur les vrais fichiers : le projet embarque exactement les fichiers JSON de `data/` hors captures et cas, chaque citation renvoie à une capture de `data/captures/` dont le `text.txt` correspond encore au `textSha256` de son `meta.json` et contient sa citation, et les exemples de `data/README.md` sont valides. `CapturedCitationsTests` (5 tests) prouve chaque refus de ce contrôle sur des captures écrites par le test. Essai : un fichier `data/2026/federal/income-tax.json` dont une citation disait « 34 % » au lieu de « 33 % » a fait échouer le check avec son fichier et son chemin, puis a été supprimé.
  - Intégration : l'API démarre sur les vraies données et sert le catalogue, dont l'empreinte est celle des fichiers du clone.
- `bash scripts/check.sh` : code 0 en 27 secondes (279 unitaires, 91 d'architecture, 14 d'intégration).
- **Place choisie** : le contrat public du module `Sources`, comme le prévoyait D6, et non `Shared/Persistence` : le catalogue construit les value objects de `Domain/Sources`, applique la grille de confiance (chaque citation nomme une source du registre) et sert l'édition aux slices de `Sources` (1.5) et de `Comparison` (1.17) ; les autres modules l'atteignent par un contrat public, comme le veut HS012. Aucune règle HardSlice ne tranchait.
- Trois entrées ajoutées au journal des frictions : la place d'un store chargé au démarrage et la façon de refuser le démarrage sur des données invalides (un service hébergé ne tournerait pas sous `AppFactory`) ; les ressources embarquées hors du projet, qui marchent, mais que le hook d'édition ne surveille pas ; aucun template pour un service d'un contrat public.

#### Ce qui change les tâches suivantes

- Tâche 1.5 : `GetSources` lit `catalog.Sources` et, pour les citations, `catalog.Documents` puis `document.Values` (fichier `document.File`, chemin `value.Path`, valeur citée `value.Value`) ; l'année vient de `document.Year`. La procédure de contre-vérification veut une note pour une citation `disputed` : la vérification n'a pas de champ `note` ; 1.5 l'ajoute au format (`data/README.md`), au lecteur et à `Verification`, ou la met ailleurs.
- Tâches 1.6 à 1.8 : écrire les fichiers au format de `data/README.md`, sans toucher au projet web. La source `cra-taux-imposition-2026` existe pour la capture `2026-11-24-cra-taux-federaux`. Chaque `quote` se copie du `text.txt` de la capture : les espaces peuvent être ordinaires, mais les apostrophes (`’` sur canada.ca), les accents et les virgules restent ceux de la page. `ReferenceDataTests` fait échouer le check sur une citation absente de sa capture.
- Les règles propres à un sujet (des tranches qui montent, un taux dans [0, 1], que D1 veut voir arrêter le démarrage) ne sont pas dans le catalogue, qui est générique : le module qui traduit un fichier (`Taxation` en 1.12 à 1.16) les vérifie. Pour qu'elles arrêtent aussi le démarrage, son `Add<Module>Module` construit ses barèmes depuis le catalogue au moment de l'enregistrement, comme `AddSourcesModule`, et rapporte le fichier et le chemin de la valeur fautive.
- Une feuille non numérique (un texte, une date, un booléen) n'a pas encore de forme : la tâche qui en a besoin l'ajoute au format, au lecteur et à `data/README.md`, avec ses tests. Un fichier JSON de `data/` hors de `data/<année>/<juridiction>/<sujet>.json`, de `data/captures/` et de `data/reference-cases/` est refusé au démarrage : des données qui ne sont pas d'une année (les foyers types de `GetHouseholdArchetypes`, par exemple) demandent d'étendre l'arborescence.
- L'édition (`catalog.Edition`, années et empreinte) est prête pour la réponse de `GET /comparisons` (1.17).

### 1.5 Sources : lister les sources et les citations à contre-vérifier

- [x] Fait le 2026-11-24.

Contexte : le mainteneur contre-vérifie lui-même chaque citation avec codex, hors de la file (architecture, D3 et D4). Il lui faut la liste de ce qui l'attend, et une procédure que codex peut suivre seul. C'est aussi la première slice de l'API.

À lire : `docs/architecture.md` (D3, D4, D6, et l'exception sur les queries sans agrégat), `data/README.md`, le skill `add-slice`, la fiche `docs/rules/HS006.md`.

Travail :
- Slice `GetSources`, `GET /sources` avec deux filtres facultatifs, `year` et `status` (statut de vérification) : chaque source (identifiant, éditeur, titre, URL, autorité, justification) avec ses citations (fichier et chemin de la valeur, valeur, texte exact, emplacement, capture, date du relevé, interprétation et justification, vérification, niveau affiché du jour), les interprétations 3 d'abord. La date du jour vient de `TimeProvider`. Un filtre invalide répond 400 par son validateur.
- Pas de template pour une query sans agrégat stocké : écrire la slice à la main sur la forme exacte que génère `hardslice-query --result filtered` (un fichier `GetSources.cs` avec la query, son DTO, son validateur, son handler `internal` et son endpoint `TypedResults`, tests unitaires du validateur et tests d'intégration au même chemin), comme le prévoit D6. Noter la friction.
- `docs/sources/contre-verification.md` (en français), pour le mainteneur et codex : lancer l'API en local (`dotnet run`, sans base), lister ce qui attend (`curl "http://localhost:5080/sources?status=captured"`), puis pour chaque citation : ouvrir l'URL de la source sans regarder la capture, retrouver la valeur et son emplacement, comparer, puis poser dans le fichier de données `counter-checked` (ou `reviewed` pour une interprétation 3 acceptée, `disputed` si la valeur n'est pas retrouvée, avec une note), `maintainer` et la date ; lancer le check ; commiter. Avec un texte prêt à donner à codex.

Critères d'acceptation :
- Tests d'intégration : la liste complète, le filtre par statut, le filtre par année, le 400 d'un statut inconnu, et le niveau affiché qui suit la règle du domaine.
- La procédure se suit telle quelle, depuis un clone du dépôt.
- Le check réussit.

HardSlice à l'épreuve : une première query sans agrégat ni base, écrite à la main sur la forme du template ; HS004, HS006, HS015, HS016 et HS018 sur un handler qui ne lit pas EF Core.

#### Résultat

- **Slice `GetSources`**, `GET /sources` (`src/OttawaVsGatineau/Features/Sources/GetSources/GetSources.cs`), écrite à la main comme le prévoit D6, sur la forme copiée d'un `hardslice-query --result filtered --parameters Year:int,Status:string` généré contre un agrégat jetable dans une copie de la solution hors du dépôt : la query `GetSourcesQuery(int? Year, string? Status)`, ses DTO, son validateur, son handler `internal` et son endpoint `TypedResults`, enregistrés dans `SourcesModule` par les lignes que le template imprime. Le handler lit `ReferenceCatalog` et `TimeProvider`, jamais `AppDbContext`.
  - Réponse : la liste des `SourceDto` (`id`, `publisher`, `title`, `url`, `authority` `A` à `D`, `authorityJustification`, `language`, `citations`), chaque `CitationDto` avec `file`, `year`, `path`, `value`, `quote`, `location`, `capture`, `recordedOn`, `interpretation { level, justification }`, `verification { status, by, on, note }` (codes des fichiers : `counter-checked`, `maintainer`), `validUntil` et `confidence` (`official`, `estimate`, `to-confirm`), calculé par `Citation.ConfidenceOn`.
  - Ordre : dans chaque source, les citations par niveau d'interprétation décroissant (les 3 d'abord), puis dans l'ordre des fichiers et des valeurs ; les sources par le niveau le plus haut de leurs citations, puis dans l'ordre du registre.
  - Filtres facultatifs et cumulables : `year` (de 2000 à 2099, le format des fichiers ; une année sans fichier rend une liste vide) et `status` (`captured`, `counter-checked`, `reviewed`, `disputed`). Sans filtre, toutes les sources du registre, même sans citation ; avec un filtre, seules celles qui gardent au moins une citation. Un filtre invalide répond 400 par le validateur (`?status=verified`, `?status=`, `?year=1999`), une année qui n'est pas un nombre répond 400 au binding.
  - La date du jour est celle d'Ottawa (`America/Toronto`), tirée de `TimeProvider` : c'est elle qui décide si un prix courant vaut encore.
- **Note de vérification** (demandée par le Résultat de 1.4) : `verification.note`, facultatif, ajouté au format (`data/README.md`), au lecteur et à `Verification(status, by, on, note = null)`. Une note vide est refusée, et `disputed` exige une note (ce qui n'a pas été retrouvé dans la source).
- **Procédure** `docs/sources/contre-verification.md` (en français) : lancer l'API sans base, lister `?status=captured`, puis pour chaque citation ouvrir l'URL sans la capture, retrouver, comparer, poser `counter-checked`, `reviewed` (une interprétation 3 acceptée par le mainteneur) ou `disputed` avec sa note, `maintainer` et la date ; relancer l'API, lancer le check, commiter ; avec le texte à donner à codex, qui commite sans pousser et laisse au mainteneur la décision `reviewed`. Suivie telle quelle depuis cette copie : `dotnet run` sur une chaîne de connexion vers un port fermé démarre, `curl` sert la liste (une source, aucune citation), `?status=captured` rend `[]`, `?status=verified` et `?year=abc` répondent 400.
- **Tests** : 22 tests unitaires de plus (301 en tout) : `GetSourcesValidatorTests` (15), la note dans `VerificationTests` (7 cas de plus, moins celui d'une contestation sans note, désormais refusée) et dans `ReferenceCatalogTests` (1). 10 tests d'intégration de plus (24 en tout), dans `GetSourcesTests`, sur un catalogue de test (trois sources A, B et C, dont une sans citation ; huit citations de chaque niveau et de chaque statut, deux prix courants autour du jour) et une `FakeTimeProvider` : la liste complète et son ordre, le filtre par statut, le filtre par année et les deux filtres ensemble, quatre 400, le niveau de chaque citation comparé à la règle du domaine, le jour d'Ottawa plutôt que celui d'UTC, et la liste des vraies données embarquées.
- `bash scripts/check.sh` : code 0 en 26 secondes (301 unitaires, 91 d'architecture, 24 d'intégration), aucun marqueur `TODO(hardslice):`.
- HardSlice : HS004, HS015, HS016 et HS018 s'appliquent à la slice comme à une autre (le hook d'édition a signalé HS015 entre l'écriture de la slice et son enregistrement, puis plus rien). HS006 n'a rien à examiner dans un handler qui ne lit aucun `DbSet`. Deux entrées ajoutées au journal des frictions : la query sans agrégat écrite à la main (ce que les règles ont vu, aucun filtre facultatif ni filtre d'énumération dans le template) ; le DTO d'une liste nommé au pluriel pour chacun de ses éléments (`SourceDto` choisi plutôt que `SourcesDto`).

#### Ce qui change les tâches suivantes

- P3 peut commencer dès qu'une tâche de données (1.6 à 1.11) a commité ses citations : `GET /sources?status=captured` les liste.
- Une citation `disputed` porte une `note` ; un agent n'en écrit jamais (il n'écrit que `captured` par `agent`). Une citation recapturée repart de `captured`.
- Les codes des statuts, autorités et vérificateurs (`ReferenceDataReader.NameOf`, `StatusOf`, `StatusNames`) sont `internal` au module `Sources`, et les noms des niveaux (`official`, `estimate`, `to-confirm`) sont dans la slice `GetSources`. La tâche 1.17 (`CompareHouseholds`) qui affiche le niveau d'un poste ne peut pas utiliser un type d'une autre slice (HS016) ni l'interne d'un autre module (HS012) : elle met ces noms au contrat public de `Sources` et `GetSources` les y reprend. Elle prend aussi le jour d'Ottawa (`America/Toronto`) pour `LineConfidence`, comme `GetSources`.
- Sur le VPS des agents, le port 5080 est déjà pris par une autre application : y lancer l'API sur un autre port (`--urls http://localhost:5081`), comme le dit la procédure.

### 1.6 Données 2026 : impôt fédéral et cotisations hors Québec

- [x] Fait le 2026-11-24.

Contexte : premières données fiscales. Elles servent au calcul de l'impôt fédéral d'un salarié de moins de 65 ans dont le seul revenu est un revenu d'emploi, résident de l'Ontario ou du Québec, et à ses cotisations RPC et AE quand il ne réside pas au Québec. La tâche relève, cite et capture ; elle n'écrit aucun calcul.

À lire : `data/README.md`, `tools/capture/README.md`, `docs/architecture.md` (D1, D3, D4, D5).

Travail :
- Relever pour 2026, avec `tools/capture`, chaque valeur sur la source officielle qui la fixe (autorité A), en français de préférence : les tranches et les taux fédéraux ; le montant personnel de base et sa réduction pour les revenus élevés (montants et seuils) ; le montant canadien pour emploi ; le taux qui sert aux crédits non remboursables ; le taux de l'abattement du Québec ; pour le RPC, le maximum des gains ouvrant droit à pension, l'exemption de base, le taux de base et la part du premier supplément, le second plafond et le taux du second supplément, et ce qui se déduit ou donne un crédit ; pour l'AE, le maximum de la rémunération assurable et les taux de l'employé, hors Québec et au Québec.
- Sources à chercher en premier : les pages de l'ARC sur les taux d'impôt des particuliers et l'indexation 2026, le guide T4127 (formules pour le calcul des retenues sur la paie) en vigueur le 1er janvier 2026, les pages de l'ARC et d'Emploi et Développement social Canada sur les taux du RPC et de l'AE pour 2026.
- Écrire `data/2026/federal/income-tax.json` et `data/2026/federal/payroll.json`, et ajouter chaque source au registre avec son autorité et sa justification. Chaque citation : texte exact copié de la capture, emplacement précis, niveau d'interprétation justifié, statut `captured`.
- Un formulaire de l'année pas encore publié n'est pas une raison d'inventer : prendre la source officielle qui fixe déjà la valeur (le T4127, une page d'indexation) et le dire dans la justification. Une valeur qu'aucune source officielle ne donne reste « À confirmer », avec ce qui a été trouvé.

Critères d'acceptation :
- Chaque valeur listée ci-dessus est dans un des deux fichiers, citée et capturée ; le test des citations de la tâche 1.4 réussit (chaque texte exact est dans sa capture).
- Le « Résultat » de la tâche donne la table des valeurs relevées (valeur, source, interprétation) et la liste de celles qui restent « À confirmer » avec pourquoi.
- Le check réussit.

HardSlice à l'épreuve : peu de chose (des données). Noter si le format ou le catalogue empêchent d'écrire une donnée légitime (un seuil, une réduction progressive).

#### Résultat

- **Fichiers** : `data/2026/federal/income-tax.json` (16 valeurs citées) et `data/2026/federal/payroll.json` (12 valeurs citées), au format de `data/README.md`, sans toucher au projet web. Forme :
  - `income-tax` : `brackets` (cinq tranches `{ upTo, rate }`, la dernière sans `upTo`), `nonRefundableCreditRate`, `basicPersonalAmount { maximum, minimum, reductionStartsAbove, reductionEndsAt }` (seuils de revenu net), `canadaEmploymentAmount`, `quebecAbatementRate`.
  - `payroll` : `cpp { maximumPensionableEarnings, basicExemption, baseRate, firstEnhancementRate, additionalMaximumPensionableEarnings, secondEnhancementRate, taxTreatment { creditRate, deductionRate, secondEnhancementDeductedShare } }` et `ei { maximumInsurableEarnings, employeeRate, quebecEmployeeRate }`. Les taux sont ceux de l'employé, en fraction.
- **Registre** : cinq sources de plus, toutes de l'ARC, autorité A : `cra-indexation-montants-2026` (page d'indexation), `cra-t4127-122e-edition` (PDF du T4127 en vigueur le 1er janvier 2026), `cra-taux-rpc-maximums-exemptions`, `cra-taux-rpc2-maximums`, `cra-taux-ae-maximums`. La source `cra-taux-imposition-2026` de la tâche 1.2 sert aux tranches.
- **Captures** (10 nouvelles, toutes du 2026-11-24, en français) : `2026-11-24-cra-indexation-2026`, `2026-11-24-cra-taux-rpc`, `2026-11-24-cra-taux-rpc2`, `2026-11-24-cra-taux-ae`, et six pages du T4127, `2026-11-24-cra-t4127-2026-page-<n>` pour les pages 9, 14, 15, 16, 35 et 36 (`--pdf-page`, même empreinte de fichier `dd4da484...`). Les tranches citent `2026-11-24-cra-taux-federaux` (tâche 1.2).
- **T4127 de 2026** : la page « T4127-JAN » de l'ARC montre déjà la 124e édition, en vigueur le 1er janvier 2027. La 122e édition (en vigueur le 1er janvier 2026, « T4127(F) Rév. 26 (26/05) », révisée en mai 2026 pour l'Île-du-Prince-Édouard) reste servie à son adresse directe, `https://www.canada.ca/content/dam/cra-arc/formspubs/pub/t4127-jan/t4127-01-26f.pdf`, que le registre cite.

Valeurs relevées :

| Chemin | Valeur | Source (capture) | Interprétation |
|---|---|---|---|
| `income-tax` `$.brackets[0..3].upTo` | 58 523, 117 045, 181 440, 258 482 | `cra-taux-imposition-2026` (`cra-taux-federaux`) | 1 |
| `income-tax` `$.brackets[0..4].rate` | 0,14 ; 0,205 ; 0,26 ; 0,29 ; 0,33 | `cra-taux-imposition-2026` (`cra-taux-federaux`) | 1 |
| `income-tax` `$.nonRefundableCreditRate` | 0,14 | `cra-t4127-122e-edition` (page 15, formule K1) | 1 |
| `income-tax` `$.basicPersonalAmount.maximum` | 16 452 | `cra-indexation-montants-2026` | 1 |
| `income-tax` `$.basicPersonalAmount.minimum` | 14 829 | `cra-indexation-montants-2026` | 1 |
| `income-tax` `$.basicPersonalAmount.reductionStartsAbove` | 181 440 | `cra-t4127-122e-edition` (page 9, formule du MPBF) | 1 |
| `income-tax` `$.basicPersonalAmount.reductionEndsAt` | 258 482 | `cra-t4127-122e-edition` (page 9, formule du MPBF) | 1 |
| `income-tax` `$.canadaEmploymentAmount` | 1 501 | `cra-indexation-montants-2026` | 1 |
| `income-tax` `$.quebecAbatementRate` | 0,165 | `cra-t4127-122e-edition` (page 16, formule T1 du Québec) | 1 |
| `payroll` `$.cpp.maximumPensionableEarnings` | 74 600 | `cra-taux-rpc-maximums-exemptions` | 1 |
| `payroll` `$.cpp.basicExemption` | 3 500 | `cra-taux-rpc-maximums-exemptions` | 1 |
| `payroll` `$.cpp.baseRate` | 0,0495 | `cra-t4127-122e-edition` (page 35, tableau 8.4) | 1 |
| `payroll` `$.cpp.firstEnhancementRate` | 0,01 | `cra-t4127-122e-edition` (page 36, tableau 8.5) | 1 |
| `payroll` `$.cpp.additionalMaximumPensionableEarnings` | 85 000 | `cra-taux-rpc2-maximums` | 1 |
| `payroll` `$.cpp.secondEnhancementRate` | 0,04 | `cra-taux-rpc2-maximums` | 1 |
| `payroll` `$.cpp.taxTreatment.creditRate` | 0,0495 | `cra-t4127-122e-edition` (page 15, formule K2) | 3 |
| `payroll` `$.cpp.taxTreatment.deductionRate` | 0,01 | `cra-t4127-122e-edition` (page 14, formule F5) | 3 |
| `payroll` `$.cpp.taxTreatment.secondEnhancementDeductedShare` | 1 | `cra-t4127-122e-edition` (page 14, formule F5) | 3 |
| `payroll` `$.ei.maximumInsurableEarnings` | 68 900 | `cra-taux-ae-maximums` | 1 |
| `payroll` `$.ei.employeeRate` | 0,0163 | `cra-taux-ae-maximums` | 1 |
| `payroll` `$.ei.quebecEmployeeRate` | 0,013 | `cra-taux-ae-maximums` | 1 |

- **« À confirmer »** : aucune valeur n'est restée sans source officielle. Comme toute citation `captured`, les 28 s'affichent « À confirmer » jusqu'à la contre-vérification du mainteneur (P3). Les trois interprétations 3 (`cpp.taxTreatment`) demandent en plus sa revue : ce qui donne un crédit (la cotisation de base, part 0,0495/0,0595 dans la formule K2) et ce qui se déduit (le premier supplément, part 0,0100/0,0595, et tout le second supplément, terme `+ C2` de la formule F5) est lu dans les formules de paie du T4127, et appliqué à la déclaration annuelle (lignes 22215 et 30800) parce que la déclaration de 2026 et son guide (5000-G) ne sont pas encore publiés.
- **Contrôle** : chaque `quote` se trouve dans le `text.txt` de sa capture (test de la tâche 1.4). Les montants dérivés se recoupent : 258 482 − 181 440 = 77 042 et 16 452 − 14 829 = 1 623 (le dénominateur et le numérateur de la formule du MPBF), 68 900 × 0,0163 = 1 123,07 $ et 68 900 × 0,0130 = 895,70 $ (les cotisations maximales des pages de l'AE), (74 600 − 3 500) × 0,0595 = 4 230,45 $ et (85 000 − 74 600) × 0,04 = 416 $ (celles du RPC).
- **Test changé** : `ReferenceDataTests.The_example_registry_of_the_README_is_the_registry_of_data` exigeait que le registre d'exemple de `data/README.md` soit tout le registre, ce qui échoue dès la deuxième source. Il devient `Every_source_of_the_example_registry_of_the_README_is_in_the_registry_of_data` : l'exemple, abrégé à sa première source, doit être le début du registre, mot pour mot. Le README le dit, et ne dit plus que le barème fédéral n'est pas un fichier de `data/`.
- `bash scripts/check.sh` : code 0 (301 unitaires, 91 d'architecture, 24 d'intégration).
- HardSlice : aucune entrée ajoutée au journal des frictions, rien ne touchait HardSlice (des données JSON et un test). Le format de `data/` (propre au dépôt) a permis d'écrire un seuil et une réduction progressive (un groupe de quatre valeurs citées). Une règle (« tout le second supplément se déduit ») n'a pas d'autre forme qu'un nombre, `secondEnhancementDeductedShare` à 1 : acceptable, sans changement du format.

#### Ce qui change les tâches suivantes

- Tâches 1.7 et 1.8 : le T4127 de 2026 se cite par la source `cra-t4127-122e-edition`. Les captures de ses pages 35 et 36 contiennent déjà le tableau 8.2 (Ontario : montant de base 12 989, S2 300, seuils et taux de la surtaxe) et les tableaux 8.3 à 8.8 (RRQ, RQAP) : une citation peut les reprendre telles quelles. Le tableau 8.1 (tranches et taux de l'Ontario) est page 34, à capturer sous `2026-11-24-cra-t4127-2026-page-34` ou un identifiant du jour. Pour le RRQ et le RQAP, Retraite Québec et le Conseil de gestion de l'assurance parentale fixent la valeur : les préférer au T4127.
- Tâches 1.9 et 1.10 : les seuils du montant personnel de base sont ceux du revenu net (`RN` dans le T4127, ligne 23600 de la déclaration), et la réduction est linéaire entre `reductionStartsAbove` et `reductionEndsAt`, de `maximum` à `minimum` ; l'arrondi du MPBF est au cent (page 9). Le crédit des cotisations d'AE suit le même taux que les autres crédits (formule K2) : aucune valeur à part. Le montant canadien pour emploi est le moins élevé de `canadaEmploymentAmount` et du revenu d'emploi (formule K4). Les cotisations maximales (4 230,45 $, 416 $, 1 123,07 $, 895,70 $) ne sont pas dans les fichiers : elles se calculent des plafonds et des taux.
- Quand l'ARC publiera la déclaration de 2026 (annexe 1, guide 5000-G, RC381), recapturer sous un nouvel identifiant la règle des lignes 22215 et 30800 et pointer les trois citations de `cpp.taxTreatment` vers elle.
- La tâche 1.12 traduit `payroll.json` par ces chemins ; le taux de l'AE du Québec (`ei.quebecEmployeeRate`) sert à 1.10 et au calcul de Gatineau.

### 1.7 Données 2026 : impôt de l'Ontario

- [x] Fait le 2026-11-24.

Contexte : l'impôt de l'Ontario d'un salarié de moins de 65 ans, seul, dont le seul revenu est un revenu d'emploi. La tâche relève, cite et capture ; elle n'écrit aucun calcul.

À lire : `data/README.md`, `tools/capture/README.md`, `data/2026/federal/` (tâche 1.6, pour la forme), `docs/architecture.md` (D3, D4).

Travail :
- Relever pour 2026, avec `tools/capture` : les tranches et les taux de l'Ontario ; le montant personnel de base de l'Ontario ; le taux des crédits non remboursables de l'Ontario ; les seuils et les taux de la surtaxe ; le barème de la contribution-santé de l'Ontario ; le montant de base de la réduction d'impôt de l'Ontario ; les paramètres du crédit d'impôt pour les personnes et les familles à faible revenu (LIFT).
- Sources à chercher en premier : la partie Ontario du T4127 en vigueur le 1er janvier 2026, le formulaire ON428 et ses annexes pour 2026 s'ils sont publiés, les pages du ministère des Finances de l'Ontario.
- Écrire `data/2026/ontario/income-tax.json` et compléter le registre, comme en 1.6.

Critères d'acceptation : ceux de la tâche 1.6, pour ces valeurs.

HardSlice à l'épreuve : comme 1.6.

#### Résultat

- **Fichier** : `data/2026/ontario/income-tax.json` (41 valeurs citées), au format de `data/README.md`, sans toucher au projet web. Forme :
  - `brackets` : cinq tranches `{ upTo, rate }`, la dernière sans `upTo` ;
  - `nonRefundableCreditRate`, `basicPersonalAmount` ;
  - `surtax` : deux paliers `{ threshold, rate }`, sur l'impôt de base de l'Ontario (après crédits non remboursables), cumulatifs : 0,20 de la part qui dépasse 5 818 $, plus 0,36 de la part qui dépasse 7 446 $ ;
  - `healthPremium` : cinq paliers `{ threshold, base, rate, maximum }` sur le revenu imposable, le premier sans `base` : dans le palier dont le seuil est le plus haut sous le revenu, la contribution est le moins élevé de `maximum` et de `base + rate × (revenu − threshold)` ; nulle jusqu'à 20 000 $ ;
  - `taxReduction { basicAmount, multiplier }` : la réduction est le moins élevé de l'impôt de l'Ontario (impôt de base plus surtaxe) et de `multiplier × basicAmount` moins cet impôt, jamais négative (formule S, `Y` nul pour une personne seule) ;
  - `lowIncomeTaxCredit { maximum, employmentIncomeRate, reductionRate, individualThreshold, familyThreshold }` (le crédit LIFT).
- **Registre** : une source de plus, `ontario-credit-travailleurs-faible-revenu` (ministère des Finances de l'Ontario, autorité A, page en français). La justification d'autorité de `cra-t4127-122e-edition` dit désormais qu'elle couvre aussi les paramètres de l'impôt de l'Ontario, que l'ARC perçoit.
- **Captures** (4 nouvelles, du 2026-11-24, en français) : `2026-11-24-cra-t4127-2026-page-21` (règle K1P, citée par la justification du taux des crédits), `2026-11-24-cra-t4127-2026-page-23` (formules V1, V2 et S de l'Ontario), `2026-11-24-cra-t4127-2026-page-34` (tableau 8.1), même empreinte de fichier `dd4da484...` que les pages de 1.6, et `2026-11-24-ontario-credit-travailleurs-faible-revenu`. Le montant personnel de base cite la capture `2026-11-24-cra-t4127-2026-page-35` de 1.6 (tableau 8.2).
- **ON428 de 2026** : pas encore publié (`5006-c-26f.pdf` répond 404 ; le TD1ON de 2026 l'est, et donne aussi 12 989). Le T4127 fixe déjà les valeurs, comme en 1.6.

Valeurs relevées :

| Chemin | Valeur | Source (capture) | Interprétation |
|---|---|---|---|
| `$.brackets[0..3].upTo` | 53 891, 107 785, 150 000, 220 000 | `cra-t4127-122e-edition` (page 34, tableau 8.1, seuils A de la ligne ON) | 1 |
| `$.brackets[0..4].rate` | 0,0505 ; 0,0915 ; 0,1116 ; 0,1216 ; 0,1316 | `cra-t4127-122e-edition` (page 34, tableau 8.1, taux V) | 1 |
| `$.nonRefundableCreditRate` | 0,0505 | `cra-t4127-122e-edition` (page 34 ; règle K1P de la page 21) | 2 |
| `$.basicPersonalAmount` | 12 989 | `cra-t4127-122e-edition` (page 35, tableau 8.2) | 1 |
| `$.surtax[0..1].threshold` | 5 818, 7 446 | `cra-t4127-122e-edition` (page 23, formule V1) | 1 |
| `$.surtax[0..1].rate` | 0,20 ; 0,36 | `cra-t4127-122e-edition` (page 23, formule V1) | 1 |
| `$.healthPremium[0..4].threshold` | 20 000, 36 000, 48 000, 72 000, 200 000 | `cra-t4127-122e-edition` (page 23, formule V2) | 1 |
| `$.healthPremium[1..4].base` | 300, 450, 600, 750 | `cra-t4127-122e-edition` (page 23, formule V2) | 1 |
| `$.healthPremium[0..4].rate` | 0,06 ; 0,06 ; 0,25 ; 0,25 ; 0,25 | `cra-t4127-122e-edition` (page 23, formule V2) | 1 |
| `$.healthPremium[0..4].maximum` | 300, 450, 600, 750, 900 | `cra-t4127-122e-edition` (page 23, formule V2) | 1 |
| `$.taxReduction.basicAmount` | 300 | `cra-t4127-122e-edition` (page 23, formule S) | 1 |
| `$.taxReduction.multiplier` | 2 | `cra-t4127-122e-edition` (page 23, formule S) | 1 |
| `$.lowIncomeTaxCredit.maximum` | 875 | `ontario-credit-travailleurs-faible-revenu` | 1 |
| `$.lowIncomeTaxCredit.employmentIncomeRate` | 0,0505 | `ontario-credit-travailleurs-faible-revenu` | 1 |
| `$.lowIncomeTaxCredit.reductionRate` | 0,05 | `ontario-credit-travailleurs-faible-revenu` | 1 |
| `$.lowIncomeTaxCredit.individualThreshold` | 32 500 | `ontario-credit-travailleurs-faible-revenu` | 1 |
| `$.lowIncomeTaxCredit.familyThreshold` | 65 000 | `ontario-credit-travailleurs-faible-revenu` | 1 |

- **« À confirmer »** : aucune valeur n'est restée sans source officielle. Comme toute citation `captured`, les 41 s'affichent « À confirmer » jusqu'à la contre-vérification du mainteneur (P3). Aucune interprétation 3. Une interprétation 2 : le taux des crédits non remboursables, que le T4127 n'écrit pas en chiffres pour l'Ontario (« le taux d’impôt provincial ou territorial le moins élevé », formule K1P) et qui est donc le premier taux du tableau 8.1. Les valeurs du LIFT sont celles de la sous-section « 2022 et après » de la page du ministère (mise à jour le 15 juillet 2026), qui couvre 2026 ; la page appelle désormais ce crédit « crédit d’impôt pour les travailleurs à faible revenu ».
- **Contrôle** : chaque `quote` se trouve dans le `text.txt` de sa capture (test de la tâche 1.4). Les valeurs se recoupent : les constantes KP du tableau 8.1 (2 210 = (0,0915 − 0,0505) × 53 891, arrondi), le montant S2 de 300 du tableau 8.2 et le 300 de la formule S, et le fichier « Taux et crédits d’impôt sur le revenu des particuliers » de 2026 du ministère des Finances de l'Ontario (data.ontario.ca, XLSX publié le 2025-12-12), qui donne les mêmes tranches, taux, montant de base (12 989 $), surtaxe (« Plus de 7 446 $ (56 %) », soit 0,20 + 0,36), réduction de base (300 $) et paramètres du LIFT (875 $, 5 %, 32 500 $, 65 000 $). Ce fichier n'est pas cité : `tools/capture` ne lit que le HTML et le PDF.
- `bash scripts/check.sh` : code 0 (301 unitaires, 91 d'architecture, 24 d'intégration).
- HardSlice : aucune entrée ajoutée au journal des frictions, rien ne touchait HardSlice (des données JSON). Le format de `data/` a suffi pour un barème à paliers plafonnés (la contribution-santé) et pour une surtaxe cumulative.

#### Ce qui change les tâches suivantes

- Tâches 1.9 et 1.14 : la surtaxe se calcule sur l'impôt de base de l'Ontario après crédits non remboursables (`T4` dans le T4127), et la réduction d'impôt sur cet impôt plus la surtaxe (`T4 + V1`). La contribution-santé se calcule sur le revenu imposable, ne se réduit ni par la réduction d'impôt ni par le LIFT (« La contribution-santé de l’Ontario n’est pas réduite par la réduction de l’impôt de l’Ontario (facteur S) », page 23 ; le LIFT réduit l'impôt de l'Ontario « à l'exclusion de la Contribution-santé de l'Ontario »), et s'ajoute après eux. Le LIFT se réduit sur le revenu net rajusté (individuel ou familial, le plus grand excédent) ; pour une personne seule, les deux seuils donnent le même calcul tant que le revenu familial est le revenu individuel. L'ordre de la réduction d'impôt et du LIFT entre eux vient de l'ON428 : le relever dans le formulaire de 2025 (le plus récent publié) pour la feuille de calcul, en le disant.
- Les crédits non remboursables de l'Ontario d'un salarié seul : montant de base, cotisations RPC de base et AE au taux `nonRefundableCreditRate` (formule K2P, même part 0,0495/0,0595 qu'au fédéral) ; il n'y a pas de montant canadien pour emploi en Ontario.
- Quand l'ARC publiera l'ON428 de 2026, recapturer sous un nouvel identifiant et pointer vers lui les citations dont la règle vient d'une formule de paie (surtaxe, contribution-santé, réduction).

### 1.8 Données 2026 : impôt du Québec, RRQ et RQAP

- [x] Fait le 2026-11-24.

Contexte : l'impôt du Québec d'un salarié de moins de 65 ans, seul, qui vit seul, dont le seul revenu est un revenu d'emploi d'un employeur du Québec, et ses cotisations au RRQ et au RQAP. La tâche relève, cite et capture ; elle n'écrit aucun calcul.

À lire : `data/README.md`, `tools/capture/README.md`, `data/2026/federal/` (tâche 1.6), `docs/architecture.md` (D3, D4).

Travail :
- Relever pour 2026, avec `tools/capture` : les tranches et les taux du Québec ; le montant personnel de base ; le taux des crédits non remboursables ; la déduction pour travailleur ; le montant pour personne vivant seule et sa réduction selon le revenu ; pour le RRQ, le maximum des gains admissibles, l'exemption, les taux de base et du premier supplément, le second plafond et le taux du second supplément, et ce qui se déduit ou donne un crédit ; pour le RQAP, le maximum du revenu assurable et le taux de l'employé ; toute autre cotisation qu'un salarié de ce profil paie au Québec en 2026, ou la preuve qu'il n'y en a pas.
- Sources à chercher en premier : Revenu Québec (principaux changements 2026, guide TP-1015.F des formules de retenues en vigueur le 1er janvier 2026), Retraite Québec pour le RRQ, le Conseil de gestion de l'assurance parentale pour le RQAP, le ministère des Finances du Québec.
- Écrire `data/2026/quebec/income-tax.json` et `data/2026/quebec/payroll.json`, et compléter le registre, comme en 1.6.

Critères d'acceptation : ceux de la tâche 1.6, pour ces valeurs.

HardSlice à l'épreuve : comme 1.6.

#### Résultat

- **Fichiers** : `data/2026/quebec/income-tax.json` (14 valeurs citées) et `data/2026/quebec/payroll.json` (14 valeurs citées), au format de `data/README.md`, sans toucher au projet web. Forme :
  - `income-tax` : `brackets` (quatre tranches `{ upTo, rate }`, la dernière sans `upTo`), `nonRefundableCreditRate`, `basicPersonalAmount`, `workerDeduction { rate, maximum }` (le moins élevé de `maximum` et de `rate` × revenu d'emploi), `livingAloneAmount { amount, reductionThreshold, reductionRate }` (le montant se réduit de `reductionRate` × l'excédent du revenu familial sur `reductionThreshold`, sans devenir négatif, puis se convertit en crédit au taux `nonRefundableCreditRate`).
  - `payroll` : `qpp { maximumPensionableEarnings, basicExemption, baseRate, firstEnhancementRate, additionalMaximumPensionableEarnings, secondEnhancementRate, federalTaxTreatment { creditRate, deductionRate, secondEnhancementDeductedShare }, quebecTaxTreatment { deductionRate, secondEnhancementDeductedShare } }` et `qpip { maximumInsurableEarnings, employeeRate, federalTaxTreatment { creditShare } }`. Les noms suivent `cpp` et `ei` de `data/2026/federal/payroll.json` ; les taux sont ceux de l'employé. `quebecTaxTreatment` n'a pas de `creditRate` : pour l'impôt du Québec, la cotisation de base au RRQ ne donne aucun crédit (valeur omise, comme le veut `data/README.md`).
- **Registre** : six sources de plus, toutes d'autorité A et en français : `finances-quebec-parametres-imposition-2026` (paramètres indexés de 2026, ministère des Finances, novembre 2025), `finances-quebec-depenses-fiscales-2025` (dépenses fiscales, édition 2025, ministère des Finances avec Revenu Québec, mars 2026), `quebec-loi-2023-chapitre-19` (loi de 2023 qui fixe les taux, Éditeur officiel du Québec), `retraite-quebec-role-employeur-rrq`, `cgap-baisse-taux-rqap-2026` (communiqué du Conseil de gestion de l'assurance parentale) et `quebec-rqap-revenu-maximal-assurable` (Québec.ca). La source `cra-t4127-122e-edition` de 1.6 sert au traitement fiscal fédéral du RRQ et du RQAP (formules K2Q et F5Q).
- **Captures** (16 nouvelles, toutes du 2026-11-24, en français) : `2026-11-24-finances-quebec-parametres-2026-page-13` et `-page-14` ; `2026-11-24-finances-quebec-depenses-fiscales-2025-page-<n>` pour les pages 187, 220, 300, 301, 302 et 304 du PDF ; `2026-11-24-quebec-loi-2023-c19-page-20` et `-page-21` ; `2026-11-24-retraite-quebec-rrq-employeur` ; `2026-11-24-cgap-rqap-taux-2026` ; `2026-11-24-quebec-rqap-revenu-maximal-assurable`. Trois servent de preuve sans être citées : `2026-11-24-finances-quebec-bulletin-2025-8-page-10` et `-page-11` (cotisation au FSS) et `2026-11-24-ramq-tarifs-assurance-medicaments` (prime de l'assurance médicaments), voir plus bas. Les pages 14 et 15 du T4127 sont celles de 1.6.
- **Revenu Québec, LégisQuébec et la RAMQ refusent l'outil de capture** : leurs sites répondent HTTP 403 (protection Cloudflare) à Chromium sans interface comme à `curl`, pages et PDF compris (TP-1015.F, « Principaux changements pour l'année 2026 », taux d'imposition, Loi sur les impôts codifiée). Aucune valeur n'en est citée. Les taux viennent donc de la loi elle-même (texte de l'Éditeur officiel), les montants indexés du ministère des Finances, les règles des dépenses fiscales du même ministère. Aucune copie tierce de ces pages (Internet Archive) n'a été capturée à leur place.

Valeurs relevées :

| Chemin | Valeur | Source (capture) | Interprétation |
|---|---|---|---|
| `income-tax` `$.brackets[0..2].upTo` | 54 345, 108 680, 132 245 | `finances-quebec-parametres-imposition-2026` (page 13 du PDF, tableau 3) | 1 |
| `income-tax` `$.brackets[0..3].rate` | 0,14 ; 0,19 ; 0,24 ; 0,2575 | `quebec-loi-2023-chapitre-19` (page 20, article 48, article 750 de la Loi sur les impôts) | 3 |
| `income-tax` `$.nonRefundableCreditRate` | 0,14 | `quebec-loi-2023-chapitre-19` (page 21, article 49, article 750.1) | 3 |
| `income-tax` `$.basicPersonalAmount` | 18 952 | `finances-quebec-parametres-imposition-2026` (page 13) | 1 |
| `income-tax` `$.workerDeduction.rate` | 0,06 | `finances-quebec-depenses-fiscales-2025` (page C.140, mesure 1.1.9.6) | 1 |
| `income-tax` `$.workerDeduction.maximum` | 1 450 | `finances-quebec-parametres-imposition-2026` (page 13) | 1 |
| `income-tax` `$.livingAloneAmount.amount` | 2 172 | `finances-quebec-parametres-imposition-2026` (page 13) | 1 |
| `income-tax` `$.livingAloneAmount.reductionThreshold` | 42 955 | `finances-quebec-parametres-imposition-2026` (page 14) | 1 |
| `income-tax` `$.livingAloneAmount.reductionRate` | 0,1875 | `finances-quebec-depenses-fiscales-2025` (page C.107, mesure 1.1.6.6) | 1 |
| `payroll` `$.qpp.maximumPensionableEarnings` | 74 600 | `retraite-quebec-role-employeur-rrq` | 1 |
| `payroll` `$.qpp.basicExemption` | 3 500 | `retraite-quebec-role-employeur-rrq` | 1 |
| `payroll` `$.qpp.baseRate` | 0,053 | `retraite-quebec-role-employeur-rrq` | 1 |
| `payroll` `$.qpp.firstEnhancementRate` | 0,01 | `retraite-quebec-role-employeur-rrq` | 1 |
| `payroll` `$.qpp.additionalMaximumPensionableEarnings` | 85 000 | `retraite-quebec-role-employeur-rrq` | 1 |
| `payroll` `$.qpp.secondEnhancementRate` | 0,04 | `retraite-quebec-role-employeur-rrq` | 1 |
| `payroll` `$.qpp.federalTaxTreatment.creditRate` | 0,053 | `cra-t4127-122e-edition` (page 15, formule K2Q) | 3 |
| `payroll` `$.qpp.federalTaxTreatment.deductionRate` | 0,01 | `cra-t4127-122e-edition` (page 14, formule F5Q) | 3 |
| `payroll` `$.qpp.federalTaxTreatment.secondEnhancementDeductedShare` | 1 | `cra-t4127-122e-edition` (page 14, formule F5Q) | 3 |
| `payroll` `$.qpp.quebecTaxTreatment.deductionRate` | 0,01 | `finances-quebec-depenses-fiscales-2025` (page C.224, mesure 1.3.2.3) | 3 |
| `payroll` `$.qpp.quebecTaxTreatment.secondEnhancementDeductedShare` | 1 | `finances-quebec-depenses-fiscales-2025` (page C.224, mesure 1.3.2.3) | 3 |
| `payroll` `$.qpip.maximumInsurableEarnings` | 103 000 | `quebec-rqap-revenu-maximal-assurable` | 1 |
| `payroll` `$.qpip.employeeRate` | 0,0043 | `cgap-baisse-taux-rqap-2026` | 1 |
| `payroll` `$.qpip.federalTaxTreatment.creditShare` | 1 | `cra-t4127-122e-edition` (page 15, formule K2Q) | 3 |

- **Autres cotisations d'un salarié de ce profil** :
  - Cotisation des particuliers au Fonds des services de santé : aucune. Elle porte sur le revenu total moins, notamment, « la plupart des revenus provenant d’un emploi » (bulletin d'information 2025-8 du ministère des Finances, 25 novembre 2025, page 11 ; seuils de 2026, 18 500 $ et 64 355 $, page 10). Un salarié sans autre revenu n'en paie pas ; aucune valeur écrite.
  - Prime du régime public d'assurance médicaments : due par la personne assurée par le régime public, c'est-à-dire sans régime collectif qui offre la protection de base. Elle dépend donc de l'employeur, que le profil ne fixe pas. La RAMQ annonce une prime annuelle maximale de 766 $ du 1er juillet 2025 au 30 juin 2026 et de 789 $ du 1er juillet 2026 au 30 juin 2027, « en fonction du revenu » (communiqué du 30 juin 2026 sur Québec.ca). Le barème de l'année d'imposition 2026 (annexe K de la TP-1) est de Revenu Québec, pas encore publié et inaccessible à l'outil : aucune valeur écrite.
  - Les cotisations de l'employeur (FSS, CNESST) ne sont pas retenues sur le salaire. L'AE au taux du Québec est dans `data/2026/federal/payroll.json` (`ei.quebecEmployeeRate`, 1.6).
- **« À confirmer »** : aucune valeur n'est restée sans source officielle. Comme toute citation `captured`, les 28 s'affichent « À confirmer » jusqu'à la contre-vérification du mainteneur (P3). Onze interprétations 3 demandent en plus sa revue :
  - les quatre taux de la table d'impôt et le taux des crédits : lus dans la loi de 2023, qui les fixe « à compter de l’année d’imposition 2023 » (et « l’année 2023 ou une année subséquente » pour les crédits). Qu'ils valent encore en 2026 est une lecture : aucune modification trouvée dans les publications du ministère des Finances (paramètres de 2026, qui n'indexent que les seuils et les montants ; dépenses fiscales de mars 2026 : « soit 14 % à compter de 2023 » ; budget 2026-2027 sans changement des taux). La Loi codifiée et la page des taux de Revenu Québec, qui le diraient directement, sont à vérifier par le mainteneur dans un navigateur ;
  - le traitement fiscal du RRQ et du RQAP. Au fédéral, comme pour le RPC en 1.6, la règle vient des formules de paie du T4127 (K2Q, F5Q) : la cotisation de base au RRQ (part 0,0530/0,0630) et toute la cotisation au RQAP donnent le crédit, le premier supplément (part 0,0100/0,0630) et tout le second supplément se déduisent. Au Québec, les dépenses fiscales disent que les deux suppléments se déduisent et que la cotisation de base au RRQ, la cotisation au RQAP et celle à l'AE ne donnent « aucun allègement fiscal particulier » (pages C.221 à C.224), la TP-1 de 2026 n'étant pas publiée.
- **Contrôle** : chaque `quote` se trouve dans le `text.txt` de sa capture (test de la tâche 1.4). Les valeurs se recoupent : les tableaux 8.3 à 8.6 et 8.8 du T4127 (captures 35 et 36 de 1.6 : RRQ 74 600 $, 3 500 $, 0,0530, 0,0100, 85 000 $, 0,0400 ; RQAP 103 000 $, 0,00430) ; 71 100 × 0,053 = 3 768,30 $, 71 100 × 0,01 = 711 $, 10 400 × 0,04 = 416 $ (les cotisations maximales de Retraite Québec) et 103 000 × 0,0043 = 442,90 $ (celle du RQAP) ; les tableaux C.31, C.42 et C.48 des dépenses fiscales redonnent 2 172 $, 42 955 $, 1 450 $ et 18 952 $ ; la baisse du taux de base du RRQ de 5,4 % à 5,3 % pour 2026 est dans le bulletin 2025-8 (tableau 1).
- `bash scripts/check.sh` : code 0 (301 unitaires, 91 d'architecture, 24 d'intégration).
- HardSlice : aucune entrée ajoutée au journal des frictions, rien ne touchait HardSlice (des données JSON). Le refus de Revenu Québec est une limite de `tools/capture` et des sites, pas de HardSlice. Une citation ne peut pas contenir un caractère invisible sans l'écrire dans le JSON : la ligne « Exemption générale » de Retraite Québec porte une espace sans chasse (U+200B) devant « 3 500 », et le maximum des gains admissibles une marque d'ordre d'octet (U+FEFF) avant « $ », que `Citation.IsQuotedIn` ne normalise pas ; les citations s'arrêtent avant eux ou citent une autre ligne de la même page.

#### Ce qui change les tâches suivantes

- Tâche 1.10 : les crédits non remboursables du Québec d'un salarié seul sont le montant personnel de base et le montant pour personne vivant seule réduit, au taux `nonRefundableCreditRate` ; ni la cotisation de base au RRQ, ni le RQAP, ni l'AE n'en donnent (`quebecTaxTreatment`). Le revenu net du Québec retire la déduction pour les travailleurs et les deux suppléments du RRQ. Au fédéral, un résident du Québec suit `qpp.federalTaxTreatment` au lieu de `cpp.taxTreatment`, ajoute le crédit du RQAP (`qpip.federalTaxTreatment.creditShare`) et l'AE au taux `ei.quebecEmployeeRate`, puis l'abattement (`quebecAbatementRate`).
- Tâche 1.10, décision à prendre (spec ou mainteneur) : le profil a-t-il un régime collectif d'assurance médicaments par son employeur ? Sinon, la prime du régime public s'ajoute aux cotisations, et son barème de 2026 (annexe K de la TP-1, Revenu Québec) est à relever quand il sera publié, par une capture que le mainteneur fera dans un navigateur si le site refuse encore l'outil.
- Tâches 1.10 et 1.11 : les règles d'arrondi et l'ordre des lignes de la TP-1 ne sont dans aucune source capturée ici ; le guide de la TP-1 de 2025 et le calculateur du revenu disponible du ministère des Finances (oracle de 1.11) sont les pistes. Revenu Québec refuse l'outil de capture : pour toute valeur que seul Revenu Québec publie, prévoir une capture du mainteneur.
- Quand Revenu Québec publiera la TP-1 de 2026 et son guide, les recapturer (par le mainteneur si l'outil est toujours refusé) et pointer vers eux les interprétations 3 : les taux, le taux des crédits et `qpp.quebecTaxTreatment`.

### 1.9 Cas de référence 2026 : personne seule côté Ottawa

- [x] Fait le 2026-11-24.

Contexte : les cas de référence sont la vérité contre laquelle le code sera testé (architecture, D5). Ils s'écrivent avant le code, à la main, depuis les formulaires officiels et les données des tâches 1.6 et 1.7. Profil : résident d'Ottawa, moins de 65 ans, seul, sans enfant, locataire, un seul revenu d'emploi d'un employeur de l'Ontario, aucune autre déduction ni aucun autre crédit. Cinq revenus annuels bruts : 30 000 $, 55 000 $, 85 000 $, 125 000 $ et 250 000 $.

À lire : `docs/architecture.md` (D5), `data/README.md`, `data/2026/federal/`, `data/2026/ontario/`.

Travail :
- Fixer le format des cas, documenté dans `data/reference-cases/README.md` (en français) : identifiant, année, foyer, côté, valeurs attendues par ligne sous des identifiants de ligne stables (par exemple `cpp.base`, `cpp.first-enhancement`, `ei.premium`, `federal.taxable-income`, `federal.basic-tax`, `ontario.surtax`, `ontario.health-premium`, `total.taxes-and-contributions`), chemin de la feuille de calcul, relevés d'oracle (vides jusqu'à la tâche 1.11), vérification (même grille que les citations). Le code reprendra ces identifiants dans sa trace.
- Pour chaque revenu, une feuille de calcul `docs/reference-cases/2026/<cas>.md` : chaque ligne avec son calcul, la ligne du formulaire officiel qu'elle suit (T1 et son annexe 1, ON428 et ses annexes) et le chemin de la valeur de `data/` qu'elle utilise ; la règle d'arrondi de chaque autorité ; le total « impôts et cotisations ».
- Les valeurs attendues dans `data/reference-cases/2026/<cas>.json`, statut `captured`.
- Un test qui vérifie la forme de chaque cas (identifiants de ligne connus, feuille de calcul présente, chemins de `data/` qui existent), sans aucun calcul.
- Une valeur de donnée qui manque, ou une règle d'un formulaire qui ne se lit pas sans interprétation : la noter dans la feuille ; si elle empêche le calcul, s'arrêter.

Critères d'acceptation :
- Cinq feuilles et cinq fichiers de cas ; chaque ligne d'une feuille cite son formulaire et ses données.
- Le check réussit.

HardSlice à l'épreuve : rien de nouveau (documents et un test). Noter si les conventions de tests (HS018, chemins des tests) gênent un test de données qui ne suit aucune slice.

#### Résultat

- **Format**, documenté dans `data/reference-cases/README.md` (en français) : un fichier `data/reference-cases/<année>/<cas>.json` par cas, identifiant `<côté>-<foyer>-<revenu>` (`ottawa-single-30000`), avec `id`, `year`, `side` (`ottawa`, `gatineau`), `household` (`description`, `adults` avec `age`, `employmentIncome` et `workplace`, `children`, `livesAlone`, `housing`), `worksheet` (le chemin de la feuille), `forms` (chaque formulaire suivi : `id`, `source` du registre, `capture`), `lines` (chaque ligne : `id`, `amount` au cent, `form` et `formLine` facultatifs, `data`, la liste des `{ file, path }` des valeurs citées qu'elle utilise), `oracles` (vide jusqu'à 1.11 : `source`, `capture`, `lines` avec `id`, `amount` et `gap` facultatif, `explanation` facultative) et `verification` (la grille des citations). Le README tient aussi la table des **41 identifiants de ligne** stables (`cpp.*`, `ei.*`, `federal.*`, `ontario.*` dont `ontario.lift.*`, `total.*`), la forme des feuilles et la règle d'arrondi de l'ARC.
- **Cinq cas** (`data/reference-cases/2026/ottawa-single-<revenu>.json`, statut `captured`, 41 lignes chacun) et **cinq feuilles** (`docs/reference-cases/2026/ottawa-single-<revenu>.md`) : le foyer, les formulaires et leurs captures, la règle d'arrondi, les hypothèses, puis un tableau par partie (cotisations, impôt fédéral, impôt de l'Ontario, total), une rangée par ligne avec son libellé, la ligne du formulaire, le calcul en chiffres, les chemins de `data/` et le montant.

| Revenu brut | Impôt fédéral net (42000) | Impôt de l'Ontario (42800) | RPC et AE | Impôts et cotisations |
|---|---|---|---|---|
| 30 000 $ | 1 397,37 $ | 300,00 $ | 2 065,75 $ | 3 763,12 $ |
| 55 000 $ | 4 632,07 $ | 2 545,90 $ | 3 960,75 $ | 11 138,72 $ |
| 85 000 $ | 10 226,60 $ | 5 324,46 $ | 5 769,52 $ | 21 320,58 $ |
| 125 000 $ | 18 802,14 $ | 10 256,06 $ | 5 769,52 $ | 34 827,72 $ |
| 250 000 $ | 53 524,01 $ | 34 160,89 $ | 5 769,52 $ | 93 454,42 $ |

- Ce que les cas exercent : le CIPFR à 30 000 $ (875 $, qui annule l'impôt de l'Ontario avant la contribution-santé, 300 $) ; la surtaxe à 125 000 $ (948,23 $) et 250 000 $ (9 475,60 $) ; la contribution-santé à chacun de ses paliers plafonnés (300, 600, 750 et 900 $) ; le second supplément du RPC dès 85 000 $ ; la réduction du montant personnel de base fédéral à 250 000 $ (15 031,43 $, revenu net de 248 873 $) ; l'arrondi de la moitié vers le haut (crédits fédéraux de 2 765,525 $ à 30 000 $, arrondis à 2 765,53 $). La réduction de l'impôt de l'Ontario est nulle dans les cinq cas (l'impôt de base dépasse 600 $ dès 30 000 $) : aucun cas ne la rend positive.
- **Formulaires** : ceux de 2026 ne sont pas publiés. Les feuilles suivent ceux de 2025, capturés le 2026-11-24 en PDF entier et ajoutés au registre (autorité A, aucune valeur citée) : `cra-t1-ontario-2025` (T1 5006-R), `cra-t1-annexe-8-2025` (5000-S8), `cra-t1-feuille-travail-federale-2025` (5000-D1), `cra-on428-2025` (5006-C) et `cra-on428-a-2025` (5006-A), captures `2026-11-24-cra-<même nom>`. L'annexe 1 fédérale n'existe plus comme formulaire à part : les parties A à C de l'impôt fédéral sont dans l'étape 5 de la T1. L'ordre de la réduction d'impôt, du CIPFR et de la contribution-santé est celui de l'ON428 de 2025 (lignes 80, 85, 89), comme le demandait la tâche 1.7.
- **Règle d'arrondi** (ARC, la seule autorité de ces cas) : des montants en dollars et en cents ; un produit de plus de deux décimales arrondi au cent, la moitié vers le haut, sans arrondir une division intermédiaire (T4127, page 9 ; les constantes des colonnes des formulaires de 2025 la suivent toutes) ; l'impôt sur le revenu imposable par colonne, comme la partie A de la T1 et de l'ON428 (constante des tranches inférieures au cent, plus l'excédent au cent). C'est une lecture : aucun formulaire ne l'écrit pour toutes les lignes.
- **Points d'interprétation notés dans les feuilles**, aucun n'empêche le calcul : les numéros de ligne de 2025 supposés inchangés ; les retenues de l'employeur exactes (annexe 8, partie 3b, ligne 16 nulle, vérifié pour chaque cas) ; le traitement fiscal du RPC (interprétation 3 de `data/`) ; le crédit d'impôt compensatoire (ligne 34990) sans paramètre de 2026, pris nul parce que la ligne 33800 reste sous l'impôt de la première tranche dans les cinq cas ; la grille de la contribution-santé de l'ON428 et la formule V2 du T4127, équivalentes. Aucune valeur de donnée ne manquait.
- **Test** : `ReferenceCasesTests` et son contrôle `ReferenceCases` (`tests/OttawaVsGatineau.Tests/Features/Sources/`), 21 tests unitaires de plus (322 en tout). Sans aucun calcul, il vérifie pour chaque fichier de `data/reference-cases/` : le chemin, l'identifiant et l'année, les champs (un champ inconnu ou absent est refusé) et leurs valeurs permises, les identifiants de ligne de la table du README (lue dans le README), une ligne `total.taxes-and-contributions`, des montants au cent, les formulaires (source au registre, capture présente), chaque `{ file, path }` qui existe dans le catalogue pour l'année du cas, la vérification sur la grille des citations (règles de `Verification`), et la feuille : présente, une rangée par ligne qui finit par son montant au format canadien, aucune rangée sans ligne. Les refus sont prouvés sur des copies modifiées d'un vrai cas.
- `bash scripts/check.sh` : code 0 (322 unitaires, 91 d'architecture, 24 d'intégration).
- HardSlice : une entrée ajoutée au journal des frictions. HS018 n'accepte un dossier de tests que pour un module ou une slice qui existent : le test des cas, qui ne suit aucune slice et dont les modules (`Taxation`, `Comparison`) n'existent pas encore, va dans `Features/Sources/`, à côté de `ReferenceDataTests`, parce qu'il résout les chemins de `data/` par `ReferenceCatalog`. Rien n'a bloqué.

#### Ce qui change les tâches suivantes

- Tâche 1.10 : les cas de Gatineau suivent le même format, `gatineau-single-<revenu>`, avec leurs identifiants de ligne ajoutés d'abord à la table du README (`qpp.*`, `qpip.*`, `quebec.*`, `federal.quebec-abatement`, et des lignes fédérales propres au Québec si leur calcul diffère). Les identifiants `federal.*` et `ei.*` d'Ottawa se reprennent quand la ligne est la même (`ei.premium` au taux du Québec, `federal.basic-tax`). La règle d'arrondi de Revenu Québec est à écrire dans le README et les feuilles. Le test refuse un identifiant absent de la table et toute rangée de feuille sans sa ligne : l'écrire en même temps. Le générateur des feuilles n'est pas dans le dépôt : chaque feuille se relit comme un document.
- Tâche 1.11 : les relevés vont dans `oracles` de chaque cas (forme du README, à compléter si besoin, avec le test) et dans la section « Relevés d'oracle » de chaque feuille.
- Tâches 1.12 à 1.14 : la trace du calcul reprend les identifiants de `lines`, et les tests lisent les montants des fichiers de cas, au cent. L'impôt sur le revenu imposable se calcule par colonne comme les formulaires (le résultat est le même que l'impôt exact arrondi une fois dans les cinq cas, mais pas toujours). Les lignes qui ne font que reprendre une autre (`federal.cpp-base-amount`, `ontario.ei-premium-amount`) sont des étapes de la trace à part entière.
- Quand l'ARC publiera les formulaires de 2026, les recapturer, ajouter leurs sources, pointer `forms` des cas vers eux et relire les numéros de ligne et la ligne 34990.

### 1.10 Cas de référence 2026 : personne seule côté Gatineau

- [x] Fait le 2026-11-24.

Contexte : la même chose que 1.9, pour un résident de Gatineau qui travaille à Gatineau pour un employeur du Québec et vit seul. Mêmes cinq revenus. Le côté fédéral suit les règles d'un résident du Québec (abattement, AE au taux du Québec, crédits liés au RRQ et au RQAP).

À lire : `data/reference-cases/README.md` (tâche 1.9), une feuille de 1.9 pour la forme, `data/2026/federal/`, `data/2026/quebec/`, `docs/architecture.md` (D5).

Travail :
- Cinq feuilles de calcul (T1 et son annexe 1 pour un résident du Québec, TP-1 et ses annexes) et cinq fichiers de cas, au format de 1.9, avec les identifiants de ligne du Québec à ajouter au README (par exemple `qpp.base`, `qpip.premium`, `quebec.worker-deduction`, `federal.quebec-abatement`).
- Les mêmes règles qu'en 1.9 pour une donnée qui manque ou une règle qui demande une interprétation.

Critères d'acceptation : ceux de 1.9, pour ces cinq cas.

HardSlice à l'épreuve : comme 1.9.

#### Résultat

- **Cinq cas** (`data/reference-cases/2026/gatineau-single-<revenu>.json`, statut `captured`, 42 lignes chacun) et **cinq feuilles** (`docs/reference-cases/2026/gatineau-single-<revenu>.md`), au format de 1.9 : le foyer, les formulaires et leurs captures, les règles d'arrondi des deux autorités, les hypothèses, puis un tableau par partie (cotisations, impôt fédéral, impôt du Québec, total). Le salarié travaille à Gatineau pour un employeur du Québec (`workplace` à `gatineau`).

| Revenu brut | Impôt fédéral net (42000) | Abattement (44000) | Impôt du Québec (450) | RRQ, AE et RQAP | Impôts et cotisations |
|---|---|---|---|---|---|
| 30 000 $ | 1 380,19 $ | 227,73 $ | 1 002,54 $ | 2 188,50 $ | 4 343,50 $ |
| 55 000 $ | 4 599,14 $ | 758,86 $ | 4 732,14 $ | 4 196,00 $ | 12 768,42 $ |
| 85 000 $ | 10 172,42 $ | 1 678,45 $ | 10 289,84 $ | 6 156,50 $ | 24 940,31 $ |
| 125 000 $ | 18 737,12 $ | 3 091,62 $ | 18 576,99 $ | 6 233,90 $ | 40 456,39 $ |
| 250 000 $ | 53 458,99 $ | 8 820,73 $ | 50 592,61 $ | 6 233,90 $ | 101 464,77 $ |

- Ce que les cas exercent : le montant pour personne vivant seule entier à 30 000 $ (2 172 $) et réduit à 55 000 $ (282 $), nul au-delà ; la déduction pour travailleur à son maximum dans les cinq cas (1 450 $, atteint dès 24 166,67 $ de revenu) ; le second supplément du RRQ dès 85 000 $ ; le plafond du RQAP (103 000 $) à 125 000 $ et 250 000 $ ; les quatre colonnes de la grille 401 (A à 30 000 $ et 55 000 $, B, C et D ensuite) ; la réduction du montant personnel de base fédéral à 250 000 $ (15 031,43 $, comme à Ottawa) ; l'arrondi de la moitié vers le haut (impôt du Québec à 250 000 $, 29 658,335 $ arrondi à 29 658,34 $).
- **Identifiants de ligne** : 26 de plus dans la table du README (67 en tout), qui a maintenant une colonne de formulaire par côté : `qpp.*` (cinq, comme `cpp.*`), `qpip.insurable-earnings`, `qpip.premium`, `federal.qpp-enhanced-deduction` (22215), `federal.qpp-base-amount` (30800), `federal.qpip-premium-amount` (31205), `federal.quebec-abatement` (44000) et quinze `quebec.*`, de `quebec.employment-income` (ligne 101) à `quebec.tax` (ligne 450), dont `quebec.health-services-fund` (446) et `quebec.drug-insurance-premium` (447), nuls ici. Les cas reprennent `ei.*`, `federal.*` (même ligne de la T1) et `total.*` ; `total.income-tax` y est l'impôt fédéral net moins l'abattement, plus la ligne 450 de la TP-1, sans formulaire.
- **Formulaires** (2025, les plus récents ; sept sources ajoutées au registre, autorité A, aucune valeur citée) : `cra-t1-quebec-2025` (T1 5005-R) et `cra-t1-annexe-8-quebec-2025` (5005-S8), capturés par l'outil ; `revenu-quebec-tp1-2025`, `-annexe-b-2025`, `-annexe-u-2025`, `-grilles-2025` et `-guide-2025` (TP-1.D, TP-1.D.B, TP-1.D.U, TP-1.D.GR, TP-1.G), que Revenu Québec refuse à l'outil (HTTP 403, depuis le VPS comme depuis le Mac du mainteneur) : le mainteneur les a téléchargés dans son navigateur et enregistrés avec la nouvelle option `--file` de `tools/capture` (version 0.2.0, `acquisition` à `manual-download` dans `meta.json`), décision ajoutée en complément daté de D4 dans `docs/architecture.md`. La feuille de travail fédérale (5000-D1) de 1.9 sert aussi. La copie de web.archive.org a été écartée : elle contourne le blocage et n'a pas les formulaires de 2025.
- **Règle d'arrondi de Revenu Québec**, écrite dans le README et les feuilles : des montants en dollars et en cents ; le guide de 2025 n'écrit aucune règle d'arrondi, et les cas appliquent celle de l'ARC (produit au cent, la moitié vers le haut), une lecture ; l'impôt par colonne comme la grille 401, dont les constantes de 2025 sont l'impôt exact des tranches inférieures (celles de 2026 : 7 608,30 $, 17 931,95 $, 23 587,55 $).
- **Points d'interprétation notés dans les feuilles**, aucun n'empêche le calcul : les numéros de ligne de 2025 supposés inchangés ; les retenues exactes (annexe 8 du Québec, partie 2b, ligne 16 nulle dans les cinq cas) ; les pourcentages que les formulaires dérivent des taux du RRQ (84,375 % et 0,156250 en 2025) dérivés de ceux de 2026 (84,1270 % et 0,158730, sur 5,3 % et 6,3 %), sans effet au cent ; le traitement fiscal du RRQ (interprétation 3 de `data/`) ; le crédit d'impôt compensatoire (34990) nul, la ligne 33800 restant sous l'impôt de la première tranche ; le seuil d'exclusion de l'annexe B (64 699 $ en 2025) sans valeur de 2026, sans effet ; aucune cotisation au FSS sur un revenu d'emploi (bulletin 2025-8, tâche 1.8).
- **Décision du mainteneur** (2026-11-24) : le salarié a l'assurance médicaments de base du régime collectif de son employeur toute l'année (numéro 14 à la case 449 de la TP-1), donc aucune cotisation à la ligne 447. La description du foyer le dit.
- **Test** : `The_five_single_persons_of_Gatineau_of_2026_have_their_case` dans `ReferenceCasesTests`, et `Every_reference_case_has_the_shape_of_the_README` vérifie les dix cas ; aucun changement de `ReferenceCases`, qui acceptait déjà `gatineau`.
- `bash scripts/check.sh` : code 0 (323 unitaires, 91 d'architecture, 24 d'intégration). `pnpm --dir tools/capture test` : 34 tests, dont 8 pour `--file`.
- HardSlice : aucune entrée au journal des frictions. Le blocage venait du site de Revenu Québec et de l'outil de capture, pas de HardSlice.

#### Ce qui change les tâches suivantes

- Tâche 1.11 : les relevés du calculateur du revenu disponible du ministère des Finances du Québec vont dans `oracles` des cinq cas de Gatineau. Ce calculateur inclut des crédits remboursables (solidarité, prime au travail) absents des cas : comparer ligne à ligne, et expliquer chaque écart. Si le site du ministère refuse aussi l'outil, le mainteneur peut enregistrer une page HTML, mais `--file` n'accepte que des PDF : imprimer la page en PDF dans le navigateur, ou étendre l'option.
- Tâches 1.12 à 1.14 : un résident du Québec suit `qpp.federalTaxTreatment`, `qpip.federalTaxTreatment` et `ei.quebecEmployeeRate` au fédéral, puis l'abattement de 16,5 % sur la ligne 42900 ; l'impôt du Québec ne donne aucun crédit pour le RRQ, le RQAP ni l'AE, et retire de son revenu la déduction pour travailleur et les deux suppléments du RRQ. Les lignes nulles (`quebec.health-services-fund`, `quebec.drug-insurance-premium`) sont des étapes de la trace à part entière : la prime d'assurance médicaments deviendra un choix du profil (régime collectif ou non) quand une tâche l'ajoutera, avec le barème de l'annexe K de 2026.
- Toute source que Revenu Québec seul publie passe par un téléchargement du mainteneur et `tools/capture --file`. Quand Revenu Québec et l'ARC publieront les formulaires de 2026, les recapturer, ajouter leurs sources, pointer `forms` des cas vers eux et relire les numéros de ligne, les pourcentages dérivés et la ligne 34990.

### 1.11 Relever les oracles officiels des dix cas

- [x] Fait le 2026-11-24.

Contexte : les feuilles de 1.9 et 1.10 sont calculées à la main. Les oracles officiels les confrontent avant qu'aucun code n'existe (architecture, D5) : le calculateur du revenu disponible du ministère des Finances du Québec pour les cas de Gatineau, et le calculateur en ligne des retenues sur la paie de l'ARC (PDOC) pour les cotisations des dix cas et pour les retenues d'impôt sur une paie annuelle, qui approchent l'impôt annuel d'un salarié sans autre revenu. Il n'existe pas d'oracle officiel complet de l'impôt de l'Ontario : pour les cas d'Ottawa, ajouter un second calculateur réputé, cité comme autorité C.

À lire : `data/reference-cases/README.md`, les dix feuilles, `tools/capture/README.md`, `docs/architecture.md` (D3, D4, D5).

Travail :
- Ces calculateurs demandent de remplir un formulaire : ajouter à `tools/capture` des parcours scriptés (`tools/capture/flows/<oracle>.ts`) qui remplissent le formulaire avec les données d'un cas, capturent la page de résultat comme une capture ordinaire (`data/captures/<id>/`) et en extraient les montants. Tests du parcours sans Internet quand c'est possible, sinon un essai réel documenté.
- Relever chaque oracle pour chaque cas qu'il couvre, et ajouter les relevés aux fichiers de cas (capture, montants, écart avec la feuille).
- Chaque écart de plus d'un dollar s'explique : arrondi de l'oracle, hypothèse différente (un crédit que l'oracle applique), ou erreur de la feuille. Une erreur de la feuille se corrige avant tout code, en disant pourquoi dans la feuille. Un écart inexpliqué : s'arrêter avec `sidehub-cli task blocker` et la table des écarts.
- Si un oracle n'existe pas pour 2026 ou n'est plus en ligne, le dire, relever ce qui existe, et ne rien inventer.

Critères d'acceptation :
- Chaque cas a au moins un relevé d'oracle, capturé, et sa table d'écarts ; aucun écart de plus d'un dollar n'est sans explication.
- `pnpm --dir tools/capture test` et le check réussissent.

HardSlice à l'épreuve : rien (outillage et documents). Le dire dans le résumé.

#### Résultat

- **Trois parcours scriptés** dans `tools/capture/flows/` (version 0.3.0 de l'outil, options `--flow <nom> --case <cas.json>`) : chacun lit le foyer d'un cas, remplit son calculateur, enregistre ses pages de résultat comme une capture ordinaire et écrit les montants lus dans `amounts.json` ; `meta.json` nomme le parcours, le cas, les valeurs saisies et le nombre de pages (`flow`). `text.txt` écrit chaque champ du formulaire avec sa valeur, puisque les calculateurs affichent leurs résultats dans des champs que `innerText` omet. Les tests (`pnpm --dir tools/capture test`, 55 tests, 21 de plus) font tourner les trois parcours sur des cas réels contre des pages locales qui reproduisent la forme des calculateurs ; les vingt relevés réels du 2026-11-24 en sont l'essai documenté (`tools/capture/README.md`).
- **Les oracles retenus**, trois sources ajoutées au registre, aucune valeur citée :
  - `cra-cdrp`, le calculateur en direct de retenues sur la paie de l'ARC (autorité A, version du 2026-10-28), pour les dix cas. Il n'a pas de paie annuelle (dix paies par an au moins) et son mode « Vérifier les cotisations au RPC et à l'AE » ne couvre que 2025 : le parcours rejoue l'année en dix paies, avec le code de demande 1 et les cumuls des paies précédentes saisis à chaque paie (le CDRP ne les reporte pas et refuse un cumul nul). Au Québec, il ne calcule ni le RQAP ni l'impôt du Québec.
  - `finances-quebec-calculateur-revenu-disponible`, le calculateur du revenu disponible 2025 et 2026 du ministère des Finances du Québec (autorité A, mis à jour le 18 juin 2026), pour les cinq cas de Gatineau : impôt du Québec, impôt fédéral net de l'abattement, RRQ, AE, RQAP, au dollar.
  - `taxtips-calculateur-impot-canada`, le calculateur de TaxTips.ca (autorité C), pour les cinq cas d'Ottawa, ligne à ligne : 27 montants du fédéral et de l'Ontario, au dollar. Écartés : le calculateur d'EY (le revenu imposable seulement, le seul montant personnel de base, sans contribution-santé) et celui de Wealthsimple (HTTP 403 à l'outil).
- **Vingt relevés** (`data/captures/2026-11-24-cra-cdrp-<cas>`, `-finances-quebec-revenu-disponible-<cas>`, `-taxtips-impot-<cas>`), deux par cas, dans `oracles` des dix cas (255 comparaisons) et dans une table d'écarts à la fin de chaque feuille. Le format du README change : chaque comparaison donne le montant de l'oracle sans signe, les clés de `amounts.json` qu'il additionne, les lignes du cas qu'il couvre (`add`, `subtract`), le montant attendu, l'écart et son explication, obligatoire au-delà d'un dollar ; `ReferenceCases` vérifie chacun de ces champs contre la capture et le cas, et qu'un cas a au moins un relevé.

| Cas | Impôt fédéral (feuille) | CDRP | TaxTips ou Finances Québec | Plus grand des autres écarts |
|---|---|---|---|---|
| Ottawa 30 000 $ | 1 397,37 $ | 1 397,40 $ | 1 397 $ | 0,47 $ |
| Ottawa 55 000 $ | 4 632,07 $ | 4 632,10 $ | 4 632 $ | 0,50 $ |
| Ottawa 85 000 $ | 10 226,60 $ | 10 226,63 $ | 10 227 $ | 0,50 $ |
| Ottawa 125 000 $ | 18 802,14 $ | 18 802,58 $ | 18 802 $ | 0,49 $ |
| Ottawa 250 000 $ | 53 524,01 $ | 53 523,65 $ | 53 524 $ | 0,50 $ |
| Gatineau 30 000 $ (net de l'abattement) | 1 152,46 $ | 1 152,50 $ | 1 152 $ | 0,50 $ |
| Gatineau 55 000 $ | 3 840,28 $ | 3 840,30 $ | 3 840 $ | 1,00 $ (trois arrondis au dollar, expliqué) |
| Gatineau 85 000 $ | 8 493,97 $ | 8 493,99 $ | 8 494 $ | 0,50 $ |
| Gatineau 125 000 $ | 15 645,50 $ | 15 645,91 $ | 15 646 $ | 0,51 $ |
| Gatineau 250 000 $ | 44 638,26 $ | 44 638,01 $ | 44 638 $ | 0,39 $ |

- **Écarts de plus d'un dollar**, tous expliqués, aucune erreur de feuille :
  - Ottawa 30 000 $, CDRP : la retenue de l'Ontario (1 054,80 $ pour 300,00 $) n'a pas de terme pour le CIPFR (formule T2 du T4127 de 2026) : elle retient l'impôt de l'Ontario après la réduction (754,74 $) plus la contribution-santé, que la déclaration ramène à 300 $ par le CIPFR.
  - Ottawa 30 000 $, TaxTips.ca : le CIPFR affiché est le crédit utilisé (755 $, limité à l'impôt), la feuille donne le crédit calculé de l'ON428-A (875 $) ; l'impôt de l'Ontario est le même (300 $).
  - Gatineau, Finances Québec : la prime du régime public d'assurance médicaments (744 $ à 30 000 $, 766 $ au-delà), que le calculateur suppose sans option pour un régime collectif, alors que le cas a celui de l'employeur (décision du mainteneur de 1.10).
- Tous les autres écarts sont d'au plus un dollar : l'arrondi au dollar de TaxTips.ca et de Finances Québec (la moitié vers le haut), et l'arrondi au cent de chacune des dix paies du CDRP, qui annualise chaque paie. Les cotisations au RPC, au RRQ et à l'AE du CDRP égalent les feuilles à 0,05 $ près ; les maximums (RPC 4 230,45 $, RRQ 4 479,30 $, RPC2 et RRQ2 416,00 $, AE 1 123,07 $ et 895,70 $) sont exacts.
- `bash scripts/check.sh` : code 0 (328 unitaires, 91 d'architecture, 24 d'intégration). `pnpm --dir tools/capture test` : 55 tests.
- HardSlice : aucune entrée au journal des frictions. La tâche ne touche que l'outil de capture, les données et les documents.

#### Ce qui change les tâches suivantes

- Tâches 1.12 à 1.14, puis 1.15 et suivantes : les tests du calcul comparent au cent avec les lignes des cas, jamais avec les oracles ; les relevés d'oracle restent la contre-vérification des cas. Un test peut lire `oracles` pour vérifier à un dollar près (1.14), en reprenant les explications : la retenue du CDRP à 30 000 $ à Ottawa ne se compare pas à `ontario.tax`, et la prime d'assurance médicaments de Finances Québec ne se compare pas tant que le profil n'a pas de choix de régime.
- Tâche 1.14 : TaxTips.ca affiche le CIPFR utilisé, pas le crédit calculé ; la trace peut garder les deux, comme la feuille (`ontario.lift.credit` puis `ontario.tax-after-lift`).
- Un nouveau cas (couple, enfants, 65 ans et plus) demande d'étendre le parcours de chaque calculateur (`singleAdult` de `tools/capture/src/flow.ts` refuse tout autre foyer), puis un relevé par oracle. Un calculateur qui change de page casse son parcours : le relevé échoue sans rien écrire, et le parcours se corrige avec sa page de test.
- Quand le mode de vérification des cotisations du CDRP couvrira 2026, ou s'il gagne une paie annuelle, le parcours `cra-pdoc` peut le suivre sous un nouvel identifiant de capture.

### 1.12 Taxation : cotisations RPC et AE d'un salarié de l'Ontario

- [x] Fait le 2026-11-24.

Contexte : premier calcul. Il suit les cas de référence d'Ottawa (1.9 et 1.11) pour les lignes des cotisations. Le calcul est pur, dans le domaine ; les paramètres viennent du catalogue (tâche 1.4).

À lire : `docs/architecture.md` (D5, D6), `data/reference-cases/README.md`, les feuilles `docs/reference-cases/2026/` d'Ottawa, `data/2026/federal/payroll.json`, le skill `add-aggregate` (section des value objects).

Travail :
- `add-module` : module `Taxation` (route `/taxation`).
- Les tests d'abord : pour les cinq cas d'Ottawa, les lignes `cpp.*` et `ei.*` attendues, lues dans les fichiers de cas, au cent près.
- Avec `hardslice-value-object` (module `Taxation`) : `Money` (dollars canadiens, au cent, règles d'arrondi nommées), `Rate`, `ComputationStep` (identifiant de ligne, libellé, ligne du formulaire, montant) et `ComputationTrace`, puis les paramètres et le calcul des cotisations RPC (base, premier et second suppléments) et AE.
- Dans le contrat public du module, la traduction de `data/2026/federal/payroll.json` en paramètres du domaine, qui échoue clairement si une valeur manque.
- La trace reprend les identifiants de ligne des cas.

Critères d'acceptation :
- Les lignes de cotisations des cinq cas d'Ottawa sont exactes au cent.
- Aucune valeur attendue n'a changé (`git diff` sur `data/reference-cases/` vide).
- Le check réussit.

HardSlice à l'épreuve : des value objects de calcul, communs aux modules suivants (`Money`, `Rate`, la trace), qui naissent dans un module faute de noyau partagé (D6) ; un contrat public de module qui traduit des données de référence.

#### Résultat

- **Module `Taxation`** généré par `dotnet new hardslice-module --name Taxation` (route `/taxation`), enregistré dans `Program.cs` par les trois lignes imprimées, après `Sources`, et ajouté à la carte d'`AGENTS.md`. Aucune slice : la comparaison l'appellera par le domaine (D6).
- **Dix value objects** générés un par un par `hardslice-value-object --module Taxation`, puis réécrits, dans `src/OttawaVsGatineau.Domain/Taxation/` :
  - `Money(amount)` : des dollars et des cents, jamais plus de deux décimales (un produit passe par une règle d'arrondi nommée, jamais par le constructeur) ; un montant peut être négatif (l'écart d'une comparaison). La règle de l'ARC est `Money.RoundedToCentHalfUp(exact)` (au cent, la moitié vers le haut, symétrique pour un négatif). `+`, `-`, comparaisons, `Min`, `Max`, `AtLeastZero()` (« si négatif, inscrivez 0 »), `Zero`, `ToString()` au format canadien (`1 311,75 $`).
  - `Rate(fraction)` : une fraction dans [0, 1] ; `Of(money)` en donne la part arrondie par la règle de l'ARC.
  - `ComputationStep(lineId, label, form, formLine, amount)` : l'identifiant de ligne des cas (mots en minuscules et chiffres séparés par des points ou des tirets simples, au moins un point), le libellé, le formulaire facultatif (l'identifiant des `forms` d'un cas, `t1-schedule-8`), la ligne du formulaire facultative et jamais sans formulaire (`partie 3, ligne 11`), le montant.
  - `ComputationTrace(steps)` : les étapes dans l'ordre du calcul, chaque ligne une fois ; `Step(lineId)` (une `KeyNotFoundException` qui nomme la ligne), `FindStep`, `Then(trace)` pour enchaîner, `Empty`. Égalité par séquence.
  - `CppParameters` (maximum des gains, exemption de base, taux de base, taux du premier supplément, second plafond, taux du second supplément ; refuse une exemption négative, un maximum qui ne dépasse pas l'exemption, un second plafond sous le maximum) et sa méthode `ContributionsOn(gains)` ; `CppContributions` (les gains de chaque part, les trois cotisations, `Total`, `Trace` sur les lignes 7, 4, 11, 12 et 22 de la partie 3 de l'annexe 8).
  - `EiParameters` (maximum de la rémunération assurable, taux de l'employé) et `PremiumOn(gains)` ; `EiPremium` (rémunération assurable, cotisation, `Trace` sur la ligne 31200 de la T1, cases 24 et 18 du T4).
  - `FederalPayrollParameters(year, cpp, ei)` et `ContributionsOn(revenuDEmploi)`, qui rend `PayrollContributions` (RPC puis AE, `Total`, `Trace` des sept lignes dans l'ordre des cas).
- **Calcul** : celui des feuilles de 1.9 (annexe 8, partie 3) : gains cotisables = le moins élevé du revenu et du maximum, moins l'exemption, jamais négatif ; gains du second supplément = le moins élevé du revenu et du second plafond, moins le maximum, jamais négatif ; chaque cotisation, le taux de ces gains arrondi au cent ; l'AE, le taux du moins élevé du revenu et du maximum assurable. Pour une année complète d'un salarié dont tout le revenu d'emploi est ouvrant droit à pension et assurable.
- **Contrat public** (`src/OttawaVsGatineau/Features/Taxation/`) : `PayrollReference.Federal(document)` traduit `data/<année>/federal/payroll.json` (les huit chemins de `$.cpp` et `$.ei` que le calcul lit, constantes de la classe) et rassemble toutes les erreurs du fichier dans une `ReferenceDataException`, chacune avec le fichier et le chemin : `data/2026/federal/payroll.json: $.cpp.baseRate: value missing.`, une valeur que le domaine refuse au chemin de la valeur (un taux hors de [0, 1], un montant à trois décimales), une règle entre valeurs au chemin de leur groupe (`$.cpp: ...`). `TaxationReference.From(catalog)` traduit le fichier de chaque année qui l'a (`FederalPayrollYears`, `FederalPayroll(année)`, une `KeyNotFoundException` qui nomme le fichier d'une année sans lui). `AddTaxationModule` l'enregistre en singleton en le construisant pendant l'enregistrement des services, depuis l'instance de `ReferenceCatalog` qu'`AddSourcesModule` a enregistrée : des données refusées arrêtent le démarrage ; sans `AddSourcesModule` avant lui, il lève une `InvalidOperationException`.
- **Tests** : 133 tests unitaires de plus (461 en tout).
  - `OttawaPayrollCasesTests` (`tests/OttawaVsGatineau.Tests/Features/Taxation/`), écrit avant le code : pour chacun des cinq cas d'Ottawa, sur les vraies données embarquées, la trace a exactement les lignes `cpp.*` et `ei.*` du fichier de cas, dans son ordre, et chaque montant, formulaire et ligne de formulaire est celui du cas, au cent ; chaque libellé est celui de la table des identifiants du README des cas. Les cinq cas sont exacts au cent du premier coup.
  - `PayrollReferenceTests` (18) : la traduction d'un fichier écrit par le test, chaque valeur manquante (8 cas), une valeur refusée, un montant à trois décimales, une règle entre valeurs, deux erreurs rassemblées, un document qui n'est pas le fichier de paie, le vrai fichier de 2026, et `TaxationReference` (une année avec le fichier, sans lui, les erreurs). `TaxationModuleTests` (2) : l'enregistrement et son refus sans `AddSourcesModule`.
  - Les tests de chaque value object dans `tests/OttawaVsGatineau.Tests/Domain/Taxation/`, avec des paramètres d'exemple en nombres ronds (`TaxationSamples.cs`) : chaque refus de chaque constructeur, l'arrondi de la moitié vers le haut (2 765,525 $ donne 2 765,53 $), les gains sous l'exemption, entre les deux plafonds et au-dessus.
- **Valeurs attendues** : `git diff` sur `data/reference-cases/` vide.
- `bash scripts/check.sh` : code 0 (461 unitaires, 91 d'architecture, 24 d'intégration), aucun marqueur `TODO(hardslice):`.
- Deux entrées ajoutées au journal des frictions : les dix value objects générés puis réécrits en entier (le `decimal Value` du template, les tests générés qui cassent le build en cascade, aucune place reconnue pour des value objects communs à plusieurs modules) ; l'enregistrement d'un module qui traduit le store qu'un autre charge au démarrage (l'ordre des lignes de `Program.cs` devient une règle, aucun template pour le contrat).

#### Ce qui change les tâches suivantes

- Tâches 1.13 à 1.16 : chaque calcul rend un value object résultat avec sa `Trace` (un `ComputationTrace` sous les identifiants des cas, enchaîné par `Then`), et ses tests suivent `OttawaPayrollCasesTests` : lire les lignes du préfixe dans les fichiers de cas, comparer montant, `form` et `formLine` au cent, et le libellé à la table du README. Les montants passent par `Money` ; un produit s'arrondit par `Rate.Of` ou `Money.RoundedToCentHalfUp`, jamais par `new Money` (qui refuse plus de deux décimales).
- Tâche 1.13 : `PayrollReference` ne traduit pas encore `$.cpp.taxTreatment` (crédit, déduction) : l'ajouter à la traduction et au domaine avec les lignes `federal.cpp-enhanced-deduction` et `federal.cpp-base-amount`, sur `PayrollContributions.Cpp`. La traduction de `income-tax.json` suit la même forme (`PayrollReference`, une classe `Reader` qui rassemble les erreurs) et s'ajoute à `TaxationReference`, construit dans `AddTaxationModule`.
- Tâche 1.15 : `$.ei.quebecEmployeeRate` n'est pas encore traduit : un `EiParameters` au taux du Québec (même maximum) se construit de la même façon. Le RRQ et le RQAP (`data/2026/quebec/payroll.json`) demandent leurs paramètres, sur les mêmes `Money`, `Rate` et `ComputationTrace`.
- Tâche 1.17 : `Money`, `Rate`, `ComputationStep` et `ComputationTrace` sont dans `OttawaVsGatineau.Domain.Taxation` ; le module `Comparison` les utilise depuis le domaine (D6). Ses paramètres viennent de `TaxationReference`, singleton du contrat public de `Taxation`. `Program.cs` doit garder `AddSourcesModule` avant `AddTaxationModule`, et un `AddComparisonModule` qui lirait `TaxationReference` à l'enregistrement viendrait après les deux.

### 1.13 Taxation : impôt fédéral d'un résident de l'Ontario

- [x] Fait le 2026-11-24.

Contexte : l'impôt fédéral des cinq cas d'Ottawa, sur les cotisations de 1.12.

À lire : comme 1.12, plus `data/2026/federal/income-tax.json` et le code de 1.12.

Travail :
- Les tests d'abord : les lignes `federal.*` des cinq cas d'Ottawa.
- `TaxBracket` et `BracketSchedule` (impôt progressif, tranche sans plafond), les crédits non remboursables (montant personnel de base et sa réduction, montant canadien pour emploi, crédits liés aux cotisations), les déductions des suppléments du RPC, le revenu imposable, l'impôt fédéral de base, avec leur trace.
- La traduction de `income-tax.json` dans le contrat public.

Critères d'acceptation : les lignes fédérales des cinq cas exactes au cent ; aucune valeur attendue changée ; le check réussit.

HardSlice à l'épreuve : un service de domaine qui compose plusieurs value objects ; noter si les règles ou les skills poussent vers une autre forme.

#### Résultat

- **Six value objects** générés un par un par `hardslice-value-object --module Taxation`, puis réécrits, dans `src/OttawaVsGatineau.Domain/Taxation/` :
  - `TaxBracket(upTo, rate)` : le plafond facultatif (aucun pour la dernière tranche, « illimité »), positif, et le taux.
  - `BracketSchedule(brackets)` : les tranches dans l'ordre, une au moins, des plafonds strictement croissants, seule la dernière sans plafond (et elle n'en a jamais). `TaxOn(revenuImposable)` calcule comme la colonne de la partie A de la T1 et de l'ON428 : l'impôt exact des tranches inférieures arrondi au cent une seule fois (la constante de la colonne), plus l'excédent sur le plancher au taux de la tranche, arrondi au cent ; un revenu égal à un plafond est dans cette tranche. Il sert tel quel à l'ON428 (1.14) et à la grille 401 du Québec (1.16).
  - `BasicPersonalAmount(maximum, minimum, reductionStartsAbove, reductionEndsAt)` : `For(revenuNet)` rend le maximum jusqu'au premier seuil, le minimum à partir du second, et entre les deux le maximum moins la part de l'écart, la division jamais arrondie, le résultat arrondi au cent (T4127, page 9) ; `IsReducedFor(revenuNet)` dit si la feuille de travail fédérale le calcule.
  - `CppTaxTreatment(creditRate, deductionRate, secondEnhancementDeductedShare)` (`$.cpp.taxTreatment` de `payroll.json`) : `BaseAmountOf(cotisations)`, le taux du crédit des gains cotisables (ligne 30800), et `EnhancedDeductionOf(cotisations)`, le taux de la déduction des mêmes gains plus la part déduite du second supplément (ligne 22215).
  - `FederalIncomeTaxParameters(year, brackets, nonRefundableCreditRate, basicPersonalAmount, canadaEmploymentAmount)` et sa méthode `TaxOn(revenuDEmploi, cotisations)`, le calcul qui compose les autres (voir la friction ci-dessous) ; `FederalIncomeTax`, le résultat : les montants de la T1, `NetIncome`, `TaxableIncome`, `CreditAmounts`, `BasicTax` (jamais négatif) et `NetTax` calculés, et sa `Trace` des treize lignes `federal.*` dans l'ordre des cas, le montant personnel de base sur `t1-federal-worksheet` quand il se réduit, sur `t1` sinon.
- **Changements de 1.12** : `CppParameters` prend son `CppTaxTreatment` (septième paramètre) et refuse un traitement dont le taux du crédit plus celui de la déduction ne font pas le taux de base plus celui du premier supplément ; `CppContributions` le porte, avec `BaseAmount` et `EnhancedDeduction`, ce qui donne à `TaxOn` tout ce qu'il lui faut dans `PayrollContributions.Cpp`, comme le Résultat de 1.12 le demandait.
- **Calcul** : celui des feuilles de 1.9 : revenu net = revenu d'emploi moins la déduction 22215, revenu imposable = revenu net ; impôt par la colonne de la tranche ; montant personnel de base sur le revenu net ; montant canadien pour emploi, le moins élevé du maximum et du revenu d'emploi ; total des montants (33500) au taux des crédits, arrondi au cent ; impôt de base (42900) et impôt net (42000), l'impôt moins les crédits, jamais négatif.
- **Contrat public** (`src/OttawaVsGatineau/Features/Taxation/`) : `IncomeTaxReference.Federal(document)` traduit `data/<année>/federal/income-tax.json` (les tranches de `$.brackets`, autant qu'en compte la liste, `$.nonRefundableCreditRate`, les quatre valeurs de `$.basicPersonalAmount`, `$.canadaEmploymentAmount`) ; `PayrollReference` lit en plus les trois chemins de `$.cpp.taxTreatment`. La classe `Reader` privée de `PayrollReference` devient `ReferenceReader`, `internal`, commune aux deux traductions (avec `OptionalMoney` pour le plafond absent de la dernière tranche, `Count` pour une liste, `list missing.` si elle manque). Une règle des tranches est rapportée à `$.brackets`, une du montant de base à `$.basicPersonalAmount`. `TaxationReference` ajoute `FederalIncomeTaxYears` et `FederalIncomeTax(année)` et rassemble les erreurs de tous les fichiers des deux sujets. `$.quebecAbatementRate` n'est pas encore lu (1.16).
- **Tests** : 107 tests unitaires de plus (568 en tout).
  - `OttawaFederalIncomeTaxCasesTests` (`tests/OttawaVsGatineau.Tests/Features/Taxation/`), écrit avant le code : pour chacun des cinq cas d'Ottawa, sur les vraies données embarquées et les cotisations du cas, la trace a exactement les lignes `federal.*` du fichier de cas, dans son ordre, avec chaque montant, formulaire et ligne de formulaire au cent ; chaque libellé est celui du README des cas. Les cinq cas sont exacts au cent du premier coup.
  - La lecture des cas et des libellés passe dans `ReferenceCase.cs`, commun à `OttawaPayrollCasesTests` et aux tests des calculs suivants (`ReferenceCase.Read(id, "ontario.", "total.")`, puis `ShouldMatch(trace)`). Les fichiers de test de `payroll.json` et `income-tax.json` passent dans `TaxationFiles.cs` (une valeur retirée ou changée par son chemin, `brackets[1].upTo` compris).
  - `IncomeTaxReferenceTests` (21) et `PayrollReferenceTests` (22, dont les trois valeurs du traitement fiscal et sa règle) ; les tests de chaque value object, avec des paramètres d'exemple en nombres ronds (`TaxationSamples`) : chaque refus, l'arrondi unique de la constante d'une colonne (1,42 $ et non 1,43 $), la division non arrondie du montant de base (15 031,43 $ et non 15 023,76 $), un impôt jamais négatif.
- **Valeurs attendues** : `git diff` sur `data/reference-cases/` vide.
- `bash scripts/check.sh` : code 0 (568 unitaires, 91 d'architecture, 24 d'intégration), aucun marqueur `TODO(hardslice):`.
- Une entrée ajoutée au journal des frictions : un service de domaine qui compose plusieurs value objects n'a aucune forme dans HardSlice ; les règles et le skill `add-aggregate` poussent le calcul dans une méthode d'un value object, ici `FederalIncomeTaxParameters.TaxOn`, et les instructions imprimées par `hardslice-value-object` supposent une requête (« answered with 400 ») pour des valeurs construites depuis les données au démarrage.

#### Ce qui change les tâches suivantes

- Tâche 1.14 : `BracketSchedule` et `TaxBracket` servent tels quels aux tranches de l'ON428. L'impôt de l'Ontario part de `FederalIncomeTax` (`NetIncome` et `TaxableIncome` pour l'ON428 et l'ON428-A, `CppBaseAmount` et `EiPremiumAmount` pour les lignes 58240 et 58300) et suit la même forme : des paramètres (`OntarioIncomeTaxParameters`, traduits par une méthode `Ontario` de `IncomeTaxReference` ou une classe sœur, avec `ReferenceReader`), une méthode `TaxOn(...)` qui rend un résultat avec sa `Trace`, testé par `ReferenceCase.Read(id, "ontario.", "total.").ShouldMatch(...)`. Le total `total.taxes-and-contributions` enchaîne `PayrollContributions.Trace`, `FederalIncomeTax.Trace` et celle de l'Ontario par `Then`, plus les lignes `total.*`. Le crédit d'impôt compensatoire fédéral (ligne 34990) n'est pas calculé : nul pour les cinq cas (feuilles de 1.9).
- Tâche 1.16 : `$.quebecAbatementRate` reste à traduire, et la ligne `federal.tax-on-taxable-income` d'un résident du Québec suit la ligne 77 de la T1 5005-R : `FederalIncomeTax.Trace` écrit la ligne 76 de la 5006-R ; un résident du Québec demande sa propre trace (ou un formulaire en paramètre). Le RRQ demande son traitement fiscal (lignes `federal.qpp-*`), sur le modèle de `CppTaxTreatment`.
- Tâche 1.17 : `HouseholdBudget` compose `FederalPayrollParameters.ContributionsOn`, puis `FederalIncomeTaxParameters.TaxOn` sur ces cotisations, depuis `TaxationReference.FederalPayroll(année)` et `FederalIncomeTax(année)`.

### 1.14 Taxation : impôt de l'Ontario

- [x] Fait le 2026-11-24.

Contexte : l'impôt de l'Ontario des cinq cas d'Ottawa, qui complète leur total « impôts et cotisations ».

À lire : comme 1.13, plus `data/2026/ontario/income-tax.json`.

Travail :
- Les tests d'abord : les lignes `ontario.*` et `total.taxes-and-contributions` des cinq cas d'Ottawa.
- L'impôt de l'Ontario : barème, crédits non remboursables, surtaxe, réduction d'impôt, crédit LIFT, contribution-santé, avec leur trace ; la traduction des données dans le contrat public.

Critères d'acceptation : toutes les lignes et le total des cinq cas d'Ottawa exacts au cent, et à un dollar près de leurs relevés d'oracle selon les explications de 1.11 ; aucune valeur attendue changée ; le check réussit.

HardSlice à l'épreuve : comme 1.13.

#### Résultat

- **Neuf value objects** générés un par un par `hardslice-value-object --module Taxation`, puis réécrits, dans `src/OttawaVsGatineau.Domain/Taxation/` :
  - `SurtaxTier(threshold, rate)` et `OntarioSurtax(tiers)` (`$.surtax`) : des seuils strictement croissants, cumulatifs ; `On(impôtDeBase)` additionne le taux de la part de l'impôt au-dessus de chaque seuil, chaque palier arrondi au cent comme les lignes 66 et 67 de l'ON428 (547,97 $ + 400,26 $ = 948,23 $ à 125 000 $, et non 948,22 $).
  - `HealthPremiumTier(threshold, base, rate, maximum)` et `OntarioHealthPremium(tiers)` (`$.healthPremium`) : des seuils strictement croissants, un maximum jamais sous la base ; `On(revenuImposable)` prend le palier le plus haut dont le revenu dépasse strictement le seuil (« plus de »), le moins élevé du maximum et de la base plus le taux de l'excédent, arrondi au cent ; nul jusqu'au premier seuil.
  - `OntarioTaxReduction(basicAmount, multiplier)` (`$.taxReduction`) : `Amount`, le montant multiplié de la ligne 78 ; `For(impôtAvantRéduction)`, ce montant moins l'impôt, jamais négatif ni au-dessus de l'impôt (lignes 79 et 80). Le multiplicateur est un `decimal` positif : ni un montant ni un taux.
  - `LowIncomeTaxCredit(maximum, employmentIncomeRate, reductionRate, individualThreshold, familyThreshold)` (`$.lowIncomeTaxCredit`) : `MaximumFor(revenuDEmploi)` (lignes 1 à 5 de l'ON428-A) et `ReductionFor(revenuNetRajusté)` (partie A, lignes 15 à 19, sur le seuil individuel) ; le seuil familial, celui de la partie B d'un couple, est lu et vérifié (jamais sous le seuil individuel) mais ne sert pas à une personne seule.
  - `OntarioIncomeTaxParameters(year, brackets, nonRefundableCreditRate, basicPersonalAmount, surtax, healthPremium, taxReduction, lowIncomeTaxCredit)` et sa méthode `TaxOn(federal)`, qui part de `FederalIncomeTax` (revenu d'emploi, revenu net, revenu imposable, lignes 30800 et 31200) comme le Résultat de 1.13 le demandait ; `OntarioIncomeTax`, le résultat : les montants de l'ON428 et de l'ON428-A, ceux qui se calculent (`CreditAmounts`, `BasicTax`, `TaxBeforeReduction`, `TaxAfterReduction`, `LowIncomeTaxCredit`, `TaxAfterLowIncomeTaxCredit`, `Tax`), `LowIncomeTaxCreditUsed` (le CIPFR qui réduit vraiment l'impôt, celui qu'affiche TaxTips.ca) et sa `Trace` des dix-huit lignes `ontario.*` dans l'ordre des cas.
  - `OntarioTaxesAndContributions(contributions, federal, ontario)` : le total d'un résident de l'Ontario, `IncomeTax` (ligne 43500 de la T1) et `Total`, et sa `Trace` qui enchaîne par `Then` celles des cotisations, de l'impôt fédéral et de l'impôt de l'Ontario, puis les trois lignes `total.*`. Il refuse un impôt fédéral calculé sur d'autres cotisations, ou un impôt de l'Ontario sur un autre impôt fédéral.
- **Calcul** : celui des feuilles de 1.9 et de l'ON428 de 2025 : l'impôt sur le revenu imposable fédéral par la colonne de la tranche (`BracketSchedule` de 1.13, tel quel) ; les crédits (montant de base, lignes 30800 et 31200 de la T1) au taux `nonRefundableCreditRate`, arrondis au cent ; l'impôt de base, jamais négatif ; la surtaxe sur lui ; la réduction sur l'impôt de base plus la surtaxe ; le CIPFR calculé (maximum moins réduction, jamais négatif), qui ramène l'impôt après la réduction à zéro au plus ; la contribution-santé, sur le revenu imposable, ajoutée en dernier.
- **Contrat public** : `IncomeTaxReference.Ontario(document)` traduit `data/<année>/ontario/income-tax.json` (les tranches, autant qu'en compte la liste, `$.nonRefundableCreditRate`, `$.basicPersonalAmount`, chaque palier de `$.surtax` et de `$.healthPremium`, la base du premier palier de la contribution-santé facultative et nulle, celle des autres obligatoire, les deux valeurs de `$.taxReduction`, les cinq de `$.lowIncomeTaxCredit`). La lecture et la construction des tranches sont communes à `Federal` et `Ontario`. Une règle d'un groupe est rapportée à son chemin (`$.surtax`, `$.healthPremium`, `$.taxReduction`, `$.lowIncomeTaxCredit`). `ReferenceReader` gagne `Number(chemin)` pour un nombre qui n'est ni un montant ni un taux. `TaxationReference` ajoute `OntarioIncomeTaxYears` et `OntarioIncomeTax(année)` et rassemble les erreurs des trois fichiers.
- **Tests** : 137 tests unitaires de plus (705 en tout).
  - `OttawaOntarioIncomeTaxCasesTests` (`tests/OttawaVsGatineau.Tests/Features/Taxation/`), écrit avant le code : pour chacun des cinq cas d'Ottawa, sur les vraies données embarquées, la trace de l'impôt de l'Ontario a exactement les lignes `ontario.*` du cas ; la trace complète (`cpp.*`, `ei.*`, `federal.*`, `ontario.*`, `total.*`) a exactement les 41 lignes du cas, dans son ordre, chaque montant, formulaire et ligne de formulaire au cent ; chaque libellé est celui du README. Les cinq cas sont exacts au cent du premier coup.
  - Le même test compare chacune des 180 comparaisons d'oracle des cinq cas au calcul : la somme des lignes qu'elle couvre égale son `expected`, et le montant de l'oracle est à un dollar près. Les trois écarts expliqués en 1.11, tous à 30 000 $ et tous dus au CIPFR, se comparent au montant que l'oracle calcule selon son explication : la retenue du CDRP sans le CIPFR (`ontario.tax` plus le CIPFR utilisé, 1 054,74 $ pour 1 054,80 $, et 2 452,11 $ pour 2 452,20 $), et le CIPFR utilisé pour TaxTips.ca (754,74 $ pour 755 $). Un autre écart de plus d'un dollar fait échouer le test. `ReferenceCase` lit désormais les `oracles` des cas.
  - `IncomeTaxReferenceTests` (37 de plus pour l'Ontario : la traduction d'un fichier écrit par le test, chaque valeur manquante, chaque liste manquante, une règle de chaque groupe, deux erreurs rassemblées, un document de l'autre juridiction, le vrai fichier de 2026 et `TaxationReference`). `TaxationFiles` écrit aussi le fichier de l'Ontario.
  - Les tests de chaque value object, avec des paramètres d'exemple en nombres ronds (`TaxationSamples`) : chaque refus, l'arrondi de chaque palier de la surtaxe, la contribution-santé à chaque palier et à chaque seuil, la réduction qui annule un petit impôt, un CIPFR limité par le revenu d'emploi, partiellement réduit, ou qui dépasse l'impôt.
- **Valeurs attendues** : `git diff` sur `data/reference-cases/2026/` et `docs/reference-cases/` vide. Une seule phrase ajoutée au README des cas (section « Vérification par les tests ») sur la comparaison aux oracles.
- `bash scripts/check.sh` : code 0 (705 unitaires, 91 d'architecture, 24 d'intégration), aucun marqueur `TODO(hardslice):`.
- Une entrée ajoutée au journal des frictions : les tests générés par `hardslice-value-object` cessent de compiler dès que le value object prend sa vraie forme, ce qui empêche de faire tourner les tests des cas écrits d'abord tant que les neuf ne sont pas réécrits ; et, comme en 1.13, un calcul qui compose des résultats (`TaxOn(federal)`, le total) sans forme de service de domaine.

#### Ce qui change les tâches suivantes

- Tâche 1.16 : la forme de l'Ontario sert au Québec : des paramètres traduits par une méthode `Quebec` de `IncomeTaxReference` (avec `ReadBrackets` et `BuildBrackets`), une méthode `TaxOn(...)` qui rend un résultat avec sa `Trace`, et un total propre à un résident du Québec, sur le modèle de `OntarioTaxesAndContributions` (ses lignes `total.*` n'ont pas le même formulaire : `total.income-tax` n'en a aucun au Québec). `OttawaOntarioIncomeTaxCasesTests` montre la comparaison aux oracles, à reprendre pour Gatineau, avec l'explication de la prime d'assurance médicaments de Finances Québec.
- Tâche 1.17 : `HouseholdBudget` compose `FederalPayrollParameters.ContributionsOn`, `FederalIncomeTaxParameters.TaxOn`, `OntarioIncomeTaxParameters.TaxOn` sur ce résultat, puis `new OntarioTaxesAndContributions(...)`, depuis `TaxationReference.FederalPayroll(année)`, `FederalIncomeTax(année)` et `OntarioIncomeTax(année)`. Le total « impôts et cotisations » d'Ottawa est `OntarioTaxesAndContributions.Total`, et sa trace complète celle du « Détail du calcul ».
- Le calcul de l'Ontario couvre une personne seule sans personne à charge : le seuil familial du CIPFR (partie B de l'ON428-A) et les montants `Y` de la réduction (personnes à charge) attendent un foyer qui les demande. Le crédit d'impôt compensatoire fédéral (ligne 34990) n'est toujours pas calculé.

### 1.15 Taxation : cotisations RRQ, RQAP et AE d'un salarié du Québec

- [x] Fait le 2026-11-24.

Contexte : les cotisations des cinq cas de Gatineau (1.10 et 1.11).

À lire : comme 1.12, plus les feuilles de Gatineau et `data/2026/quebec/payroll.json`.

Travail :
- Les tests d'abord : les lignes `qpp.*`, `qpip.*` et `ei.*` des cinq cas de Gatineau.
- Le calcul du RRQ (base, premier et second suppléments), du RQAP et de l'AE au taux du Québec, sur les value objects de 1.12, avec leur trace ; la traduction des données dans le contrat public.

Critères d'acceptation : les lignes de cotisations des cinq cas de Gatineau exactes au cent ; les cas d'Ottawa toujours verts ; aucune valeur attendue changée ; le check réussit.

HardSlice à l'épreuve : comme 1.12.

#### Résultat

- **Six value objects** générés un par un par `hardslice-value-object --module Taxation`, puis réécrits, dans `src/OttawaVsGatineau.Domain/Taxation/` :
  - `QppParameters` (maximum des gains, exemption de base, taux de base, taux du premier supplément, second plafond, taux du second supplément ; mêmes refus que `CppParameters`) et sa méthode `ContributionsOn(gains)` ; `QppContributions` (les gains de chaque part, les trois cotisations, `Total`, `Trace` sur les lignes 7, 4, 11, 12 et 22 de la partie 2 de l'annexe 8 du Québec, formulaire `t1-schedule-8` comme dans les cas). Le traitement fiscal du RRQ (`$.qpp.federalTaxTreatment`, `$.qpp.quebecTaxTreatment`) n'est pas encore porté : c'est l'impôt (1.16).
  - `QpipParameters` (maximum des gains assurables, taux de l'employé) et `PremiumOn(gains)` ; `QpipPremium` (gains assurables, cotisation, `Trace` sur la ligne 31205 de la T1, cases 56 et 55 du T4).
  - `QuebecPayrollParameters(year, qpp, qpip, ei)` et `ContributionsOn(revenuDEmploi)`, qui rend `QuebecPayrollContributions` (RRQ, AE puis RQAP, `Total`, `Trace` des neuf lignes dans l'ordre des cas).
  - L'AE au taux du Québec réutilise `EiParameters` et `EiPremium` de 1.12 tels quels (même maximum, taux `$.ei.quebecEmployeeRate`, mêmes lignes `ei.*`).
- **Calcul** : celui des feuilles de 1.10 : gains cotisables = le moins élevé du revenu et du maximum, moins l'exemption, jamais négatif ; gains du second supplément = le moins élevé du revenu et du second plafond, moins le maximum, jamais négatif ; chaque cotisation, le taux de ces gains arrondi au cent ; l'AE et le RQAP, le taux du moins élevé du revenu et de leur maximum assurable. Pour une année complète d'un salarié dont tout le revenu d'emploi est ouvrant droit à pension et assurable.
- **Contrat public** : `PayrollReference.Quebec(quebec, federal)` traduit les huit chemins de `$.qpp` et `$.qpip` de `data/<année>/quebec/payroll.json` (constantes `Qpp*` et `Qpip*`) et `$.ei.maximumInsurableEarnings` et `$.ei.quebecEmployeeRate` de `data/<année>/federal/payroll.json` de la même année ; il rassemble les erreurs des deux fichiers, chacune avec son fichier, et refuse des documents qui ne sont pas les deux fichiers de paie d'une même année. `PayrollReference.Federal` ne lit toujours pas le taux du Québec. `TaxationReference` ajoute `QuebecPayrollYears` et `QuebecPayroll(année)` ; un fichier du Québec sans le fichier fédéral de son année est une erreur qui les nomme, et une erreur de `$.ei` que les deux traductions lisent n'est rapportée qu'une fois.
- **Tests** : 79 tests unitaires de plus (784 en tout).
  - `GatineauPayrollCasesTests` (`tests/OttawaVsGatineau.Tests/Features/Taxation/`), écrit avant le code : pour chacun des cinq cas de Gatineau, sur les vraies données embarquées, la trace a exactement les lignes `qpp.*`, `ei.*` et `qpip.*` du fichier de cas, dans son ordre, et chaque montant, formulaire et ligne de formulaire est celui du cas, au cent ; chaque libellé est celui de la table du README des cas. Les cinq cas sont exacts au cent du premier coup. `ReferenceCase.Gatineau()` liste les cinq cas.
  - `PayrollReferenceTests` (25 de plus) : la traduction de deux fichiers écrits par le test, chaque valeur manquante du fichier du Québec (8) et de l'AE du fichier fédéral (2), une valeur refusée, un montant à trois décimales, les règles de `$.qpp` et `$.qpip`, les erreurs des deux fichiers rassemblées, des documents de la mauvaise juridiction ou d'une autre année, les vrais fichiers de 2026 et `TaxationReference` (une année avec le fichier, sans lui, sans le fichier fédéral, une erreur rapportée une fois). `TaxationFiles` écrit aussi le fichier de paie du Québec, et celui de l'ARC porte `ei.quebecEmployeeRate`.
  - Les tests de chaque value object, avec des paramètres d'exemple en nombres ronds (`TaxationSamples`) : chaque refus, l'arrondi de la moitié vers le haut (0,50 $ à 0,053 donne 0,03 $, 101 $ à 0,005 donne 0,51 $), les gains sous l'exemption, entre les deux plafonds et au-dessus.
- **Valeurs attendues** : `git diff` sur `data/reference-cases/` et `docs/reference-cases/` vide ; les cas d'Ottawa toujours verts.
- `bash scripts/check.sh` : code 0 (784 unitaires, 91 d'architecture, 24 d'intégration), aucun marqueur `TODO(hardslice):`.
- Une entrée ajoutée au journal des frictions : le RRQ se calcule comme le RPC et le RQAP comme l'AE, mais deux value objects d'un module n'ont aucune forme pour partager un calcul (un `sealed record` ne se dérive pas, une base abstraite ou un service n'ont pas de template) : le calcul est répété, une quarantaine de lignes ; et, comme avant, les six fichiers générés réécrits en entier et des instructions imprimées qui supposent une requête.

#### Ce qui change les tâches suivantes

- Tâche 1.16 : l'impôt d'un résident du Québec part de `QuebecPayrollContributions` (`Qpp`, `Ei`, `Qpip`), comme celui de l'Ontario part de `PayrollContributions`. Le traitement fiscal du RRQ reste à traduire et à porter : `$.qpp.federalTaxTreatment` a la forme de `$.cpp.taxTreatment` (`CppTaxTreatment` peut servir tel quel, sa règle « crédit plus déduction égalent le taux de base plus le premier supplément » tient pour le RRQ), `$.qpp.quebecTaxTreatment` n'a pas de crédit (déduction et part du second supplément seulement), et `$.qpip.federalTaxTreatment.creditShare` donne la ligne 31205. `FederalIncomeTaxParameters.TaxOn` prend aujourd'hui des `PayrollContributions` : un résident du Québec demande une autre entrée (ou une méthode sœur) qui lit `federal.qpp-base-amount`, `federal.qpp-enhanced-deduction`, `federal.ei-premium-amount` et `federal.qpip-premium-amount`.
- Tâche 1.17 : `HouseholdBudget` compose, côté Gatineau, `TaxationReference.QuebecPayroll(année).ContributionsOn(revenu)`. `TaxationReference.QuebecPayrollYears` n'a que les années qui ont aussi le fichier fédéral : sans lui, le démarrage s'arrête.

### 1.16 Taxation : impôt du Québec et impôt fédéral d'un résident du Québec

- [x] Fait le 2026-11-24.

Contexte : l'impôt des cinq cas de Gatineau, qui complète leur total « impôts et cotisations ».

À lire : comme 1.15, plus `data/2026/quebec/income-tax.json` et le code de 1.13.

Travail :
- Les tests d'abord : les lignes `quebec.*`, les lignes `federal.*` de Gatineau et `total.taxes-and-contributions` des cinq cas.
- L'impôt du Québec (barème, déduction pour travailleur, crédits non remboursables, montant pour personne vivant seule) et l'impôt fédéral d'un résident du Québec (crédits liés au RRQ et au RQAP, abattement), avec leur trace ; la traduction des données dans le contrat public.

Critères d'acceptation : toutes les lignes et le total des cinq cas de Gatineau exacts au cent, et à un dollar près de leurs relevés d'oracle ; les cas d'Ottawa toujours verts ; aucune valeur attendue changée ; le check réussit.

HardSlice à l'épreuve : comme 1.13.

#### Résultat

- **Sept value objects** générés un par un par `hardslice-value-object --module Taxation`, puis réécrits, dans `src/OttawaVsGatineau.Domain/Taxation/` :
  - `QppQuebecTaxTreatment(deductionRate, secondEnhancementDeductedShare)` (`$.qpp.quebecTaxTreatment`) : `DeductionOf(cotisations)`, le taux de la déduction des gains cotisables plus la part déduite du second supplément (annexe U, partie B, ligne 23, puis ligne 248 de la TP-1). Aucun crédit : la TP-1 n'en a pas pour le RRQ.
  - `WorkerDeduction(rate, maximum)` (`$.workerDeduction`) : `For(revenuDeTravail)`, le moins élevé du taux du revenu, arrondi au cent, et du maximum (grille 201).
  - `LivingAloneAmount(amount, reductionThreshold, reductionRate)` (`$.livingAloneAmount`) : `ReductionFor(revenuFamilial)`, le taux de l'excédent sur le seuil, jamais négatif et non plafonné (ligne 31 de l'annexe B, 38 337,75 $ à 250 000 $), et `For(revenuFamilial)`, le montant moins la réduction, jamais négatif (ligne 32).
  - `QuebecIncomeTaxParameters(year, brackets, nonRefundableCreditRate, basicPersonalAmount, workerDeduction, livingAloneAmount)` et sa méthode `TaxOn(revenuDEmploi, cotisations)`, qui part de `QuebecPayrollContributions` comme le Résultat de 1.15 le demandait ; `QuebecIncomeTax`, le résultat : les montants de la TP-1 et de ses annexes, ceux qui se calculent (`NetIncome`, `TaxableIncome`, `CreditAmounts`, `TaxAfterCredits`, `Tax`) et sa `Trace` des quinze lignes `quebec.*` dans l'ordre des cas.
  - `QuebecResidentFederalIncomeTax`, le résultat de la nouvelle méthode `FederalIncomeTaxParameters.TaxOnQuebecResident(revenuDEmploi, cotisations)` : le calcul de `TaxOn` avec le RRQ à la place du RPC (lignes 22215 et 30800 sur l'annexe 8 du Québec, partie 2b), le RQAP parmi les crédits (ligne 31205), l'impôt sur la ligne 77 de la partie A de la 5005-R (et non 76), puis l'abattement du Québec (ligne 44000), le taux de l'abattement de l'impôt fédéral de base, au cent ; `TaxAfterAbatement`, l'impôt net moins l'abattement. Sa `Trace` a les quinze lignes `federal.*` des cas de Gatineau.
  - `QuebecTaxesAndContributions(contributions, federal, quebec)` : le total d'un résident du Québec, `IncomeTax` (l'impôt fédéral net moins l'abattement, plus la ligne 450 de la TP-1) et `Total`, et sa `Trace` qui enchaîne par `Then` celles des cotisations, de l'impôt fédéral et de l'impôt du Québec, puis les trois lignes `total.*`, sans formulaire (`total.income-tax` n'en a aucun au Québec). Il refuse un impôt calculé sur d'autres cotisations ou sur un autre revenu d'emploi.
- **Changements de 1.13 et 1.15** : le traitement fiscal du RRQ et du RQAP suit la forme de celui du RPC (1.13), porté par les paramètres de la paie pour que les cotisations donnent à l'impôt tout ce qu'il lui faut. `QppParameters` prend son traitement fédéral (`CppTaxTreatment`, tel quel, avec deux surcharges pour `QppContributions`) et son traitement du Québec (`QppQuebecTaxTreatment`), et refuse un traitement fédéral dont le crédit plus la déduction ne font pas le taux de base plus celui du premier supplément, ou une déduction du Québec au-dessus de ce taux ; `QppContributions` les porte, avec `FederalBaseAmount`, `FederalEnhancedDeduction` et `QuebecDeduction`. `QpipParameters` prend `FederalCreditShare` et `QpipPremium` donne `FederalCreditAmount` (ligne 31205). `FederalIncomeTaxParameters` prend `QuebecAbatementRate` (sixième paramètre).
- **Calcul** : celui des feuilles de 1.10. Au fédéral, comme en 1.13 avec les différences ci-dessus. Au Québec : déduction pour travailleur sur le revenu d'emploi, déduction du RRQ, revenu net (275) = revenu imposable (299) ; impôt par la colonne de la tranche (`BracketSchedule` de 1.13, tel quel, constantes de 7 608,30 $, 17 931,95 $ et 23 587,55 $ comme la feuille) ; montant personnel de base et montant pour personne vivant seule réduit sur le revenu net, au taux des crédits, arrondis au cent ; impôt après les crédits, jamais négatif. La cotisation au Fonds des services de santé (446) et la cotisation au régime d'assurance médicaments (447) sont nulles, hypothèses des cas : aucun revenu autre que d'emploi, régime collectif de l'employeur toute l'année (décision du mainteneur, 1.10).
- **Contrat public** : `IncomeTaxReference.Quebec(document)` traduit `data/<année>/quebec/income-tax.json` (les tranches, autant qu'en compte la liste, `$.nonRefundableCreditRate`, `$.basicPersonalAmount`, les deux valeurs de `$.workerDeduction`, les trois de `$.livingAloneAmount`), une règle d'un groupe rapportée à son chemin ; `IncomeTaxReference.Federal` lit en plus `$.quebecAbatementRate` ; `PayrollReference.Quebec` lit en plus les six chemins de `$.qpp.federalTaxTreatment`, `$.qpp.quebecTaxTreatment` et `$.qpip.federalTaxTreatment` (une règle du traitement rapportée à `$.qpp`). `TaxationReference` ajoute `QuebecIncomeTaxYears` et `QuebecIncomeTax(année)` et rassemble les erreurs des cinq fichiers.
- **Tests** : 134 tests unitaires de plus (918 en tout).
  - `GatineauIncomeTaxCasesTests` (`tests/OttawaVsGatineau.Tests/Features/Taxation/`), écrit avant le code : pour chacun des cinq cas de Gatineau, sur les vraies données embarquées, la trace de l'impôt fédéral a exactement les lignes `federal.*` du cas, celle de l'impôt du Québec les lignes `quebec.*`, et la trace complète (`qpp.*`, `ei.*`, `qpip.*`, `federal.*`, `quebec.*`, `total.*`) les 42 lignes du cas, dans son ordre, chaque montant, formulaire et ligne de formulaire au cent ; chaque libellé est celui du README. Les cinq cas sont exacts au cent du premier coup.
  - Le même test compare chacune des 75 comparaisons d'oracle des cinq cas au calcul : la somme des lignes qu'elle couvre égale son `expected`, et le montant de l'oracle est à un dollar près. Le seul écart de plus d'un dollar expliqué en 1.11, la prime du régime public d'assurance médicaments que compte le calculateur de Finances Québec (744 $ à 30 000 $, 766 $ au-delà), est accepté s'il porte sur la seule ligne `quebec.drug-insurance-premium`, nulle par hypothèse ; un autre écart fait échouer le test.
  - Les tests de chaque value object, avec des paramètres d'exemple en nombres ronds (`TaxationSamples`, qui gagne `QuebecIncomeTax()` et les traitements du RRQ et du RQAP) : chaque refus, la déduction pour travailleur sous et au maximum, la réduction du montant pour personne vivant seule sous le seuil, entre les deux et au-delà du montant, un impôt du Québec jamais négatif, l'abattement arrondi au cent, nul sans impôt de base, et le montant personnel fédéral réduit d'un résident du Québec. `IncomeTaxReferenceTests` (22 de plus pour le Québec et l'abattement) et `PayrollReferenceTests` (les six chemins des traitements, leurs règles, le vrai fichier de 2026). `TaxationFiles` écrit aussi le fichier de l'impôt du Québec.
- **Valeurs attendues** : `git diff` sur `data/reference-cases/` et `docs/reference-cases/` vide ; les cas d'Ottawa toujours verts.
- `bash scripts/check.sh` : code 0 (918 unitaires, 91 d'architecture, 24 d'intégration), aucun marqueur `TODO(hardslice):`.
- Une entrée ajoutée au journal des frictions : l'impôt fédéral d'un résident du Québec répète celui de l'Ontario (environ 150 lignes) faute de forme pour partager un calcul entre deux value objects ; `CppTaxTreatment` sert au RRQ par une surcharge par régime, faute d'interface commune que les templates connaissent ; et, comme en 1.14, les sept tests générés cessent de compiler dès que leur value object prend sa forme, ce qui a demandé de les écarter du projet le temps de lancer les tests des cas écrits d'abord.

#### Ce qui change les tâches suivantes

- Tâche 1.17 : `HouseholdBudget` compose, côté Gatineau, `TaxationReference.QuebecPayroll(année).ContributionsOn(revenu)`, puis `FederalIncomeTax(année).TaxOnQuebecResident(revenu, cotisations)` et `QuebecIncomeTax(année).TaxOn(revenu, cotisations)`, puis `new QuebecTaxesAndContributions(...)`. Le total « impôts et cotisations » de Gatineau est `QuebecTaxesAndContributions.Total`, et sa trace complète celle du « Détail du calcul ». `TaxationReference.QuebecIncomeTaxYears` donne les années du fichier du Québec ; une année de comparaison demande les cinq fichiers.
- Le calcul du Québec couvre une personne de moins de 65 ans, sans conjoint, qui vit seule, sans autre revenu que d'emploi, couverte par le régime collectif d'assurance médicaments de son employeur : le montant pour personne vivant seule est toujours accordé (un foyer qui ne vit pas seul le demande nul), la cotisation au Fonds des services de santé et la prime du régime public d'assurance médicaments sont nulles (cette prime n'a ni donnée dans `data/` ni ligne de calcul, et attend un profil sans régime collectif). Le seuil de 64 699 $ de l'annexe B (pas de montant pour personne vivant seule au-delà), absent de `data/`, ne change rien pour une personne seule : la réduction annule le montant dès 11 584 $ au-dessus du seuil de réduction. Le crédit d'impôt compensatoire fédéral (ligne 34990) n'est toujours pas calculé, nul pour les dix cas.

### 1.17 Comparison : comparer une personne seule des deux côtés

- [x] Fait le 2026-11-24.

Contexte : la première réponse de l'API au cœur du produit : pour une personne seule salariée, l'impôt et les cotisations de chaque côté, ce qu'il reste, l'écart, le niveau de confiance, les sources et la trace. Les autres postes viendront dans les phases suivantes.

À lire : `docs/architecture.md` (D3, D6, D7, et l'exception sur les queries sans agrégat), `docs/product/spec.md` (section 3), le code des modules `Sources` et `Taxation`, la slice `GetSources` (tâche 1.5) pour la forme.

Travail :
- `add-module` : module `Comparison` (route `/comparisons`).
- Avec `hardslice-value-object` (module `Comparison`) : `Household` (pour cette phase, un adulte, son revenu d'emploi annuel brut, l'année ; les autres champs de la spec viendront avec leurs postes), `LineItem` (poste, montant de chaque côté, écart, `LineConfidence`, sources, trace de chaque côté), `ComparisonResult` (revenu brut, postes, ce qu'il reste par an et par mois de chaque côté, édition des données). `HouseholdBudget`, service du domaine, enchaîne les calculs de `Taxation`.
- Slice `CompareHouseholds`, `GET /comparisons?year=2026&income=85000`, écrite à la main sur la forme de `hardslice-query --result summary` (exception D6) : validateur (année présente dans les données, revenu entre 0 et 1 000 000 $), 400 nommant le champ, réponse avec l'édition des données. Le niveau de confiance se calcule à la date du jour (`TimeProvider`).
- Les tests d'abord : un test d'intégration par cas de référence (cinq revenus), qui retrouve par HTTP le total de chaque côté et l'écart ; le 400 de chaque filtre invalide ; un poste dont une valeur n'est pas contre-vérifiée est « À confirmer ».

Critères d'acceptation : les cinq cas de chaque côté exacts au cent par HTTP ; la réponse contient la trace, les sources et l'édition ; le check réussit.

HardSlice à l'épreuve : la query centrale du produit, sans agrégat, qui compose plusieurs modules par le domaine et leurs contrats publics (HS012) ; noter si HS012 ou HS016 gênent cette composition.

#### Résultat

- **Module `Comparison`** généré par `dotnet new hardslice-module --name Comparison --route comparisons` (constante `ComparisonModule.Route`), enregistré dans `Program.cs` par les trois lignes imprimées, après `Sources` et `Taxation`, et ajouté à la carte d'`AGENTS.md`.
- **Domaine** (`src/OttawaVsGatineau.Domain/Comparison/`), trois value objects générés par `hardslice-value-object --module Comparison` puis réécrits, et un service écrit à la main (aucun template) :
  - `Household(year, employmentIncome)` : un adulte de moins de 65 ans qui vit seul, son revenu d'emploi annuel brut en `Money`, entre 0 $ et `Household.MaximumEmploymentIncome` (1 000 000 $), et l'année entre 2000 et 2099.
  - `LineItem(id, label, ottawa, gatineau, confidence, ottawaTrace, gatineauTrace)` : identifiant en mots de minuscules joints par des tirets (`taxes-and-contributions`), libellé, montant de chaque côté, `Gap` (Gatineau moins Ottawa : positif quand le poste coûte plus à Gatineau), un seul `LineConfidence` pour le poste, construit sur les valeurs citées des deux côtés, `Sources` (celles de la confiance), et la trace de chaque côté.
  - `ComparisonResult(household, lines, edition)` : au moins un poste, chaque identifiant une fois, une édition qui contient l'année du foyer ; `GrossIncome`, `OttawaRemaining` et `GatineauRemaining` (le revenu brut moins chaque poste), `RemainingGap` (Gatineau moins Ottawa), et par mois `OttawaMonthlyRemaining`, `GatineauMonthlyRemaining` (l'année divisée par 12, arrondie au cent, la moitié vers le haut, `Money.RoundedToCentHalfUp`) et `MonthlyRemainingGap` (l'écart des deux montants mensuels arrondis, pour que la page s'additionne).
  - `HouseholdBudget`, service du domaine (`sealed class`) : les paramètres d'une année (`FederalPayrollParameters`, `FederalIncomeTaxParameters`, `OntarioIncomeTaxParameters`, `QuebecPayrollParameters`, `QuebecIncomeTaxParameters`, tous de la même année), les valeurs citées de chaque côté et l'édition. `OttawaTaxesAndContributions(revenu)` enchaîne `ContributionsOn`, `TaxOn` puis `OntarioIncomeTaxParameters.TaxOn` dans `OntarioTaxesAndContributions` ; `GatineauTaxesAndContributions(revenu)` enchaîne `QuebecPayrollParameters.ContributionsOn`, `TaxOnQuebecResident` et `QuebecIncomeTaxParameters.TaxOn` dans `QuebecTaxesAndContributions`, comme les Résultats de 1.14 à 1.16 le prévoyaient. `Compare(foyer, jour)` rend un `ComparisonResult` d'un poste, « Impôts et cotisations », dont la confiance se calcule ce jour-là.
- **Valeurs citées d'un poste** : les paramètres du domaine tiennent des `Money` et des `Rate`, pas leurs citations. Le lecteur interne `ReferenceReader` de `Taxation` note désormais chaque valeur qu'il lit (paramètre facultatif `read` des méthodes de `PayrollReference` et `IncomeTaxReference`), et `TaxationReference` les garde par fichier et par année : `OntarioResidentValues(année)` (la paie fédérale sans `$.ei.quebecEmployeeRate`, l'impôt fédéral sans `$.quebecAbatementRate`, tout le fichier de l'Ontario) et `QuebecResidentValues(année)` (la paie du Québec avec `$.ei.maximumInsurableEarnings` et `$.ei.quebecEmployeeRate` du fichier fédéral, tout l'impôt fédéral, tout le fichier du Québec). Un test prouve, fichier par fichier, que chaque valeur des cinq fichiers de 2026 est lue par l'un des deux côtés et qu'aucune autre ne l'est. `TaxationReference.TaxesAndContributionsYears` donne les années qui ont les cinq fichiers.
- **Contrat public** : `ComparisonReference`, le `HouseholdBudget` de chaque année couverte (`Years`, `Budget(année)`), construit par `AddComparisonModule` depuis les instances de `TaxationReference` et de `ReferenceCatalog` (son `Edition`) déjà enregistrées ; sans `AddTaxationModule` avant lui, il refuse avec `call AddTaxationModule first`. Au contrat de `Sources`, comme le demandait le Résultat de 1.5 : `ReferenceNames` (les codes `official`, `estimate`, `to-confirm` et les autorités `A` à `D`) et `ConfidenceDay.Of(TimeProvider)` (le jour à Ottawa, `America/Toronto`), que `GetSources` reprend.
- **Slice `CompareHouseholds`**, `GET /comparisons?year=2026&income=85000` (`src/OttawaVsGatineau/Features/Comparison/CompareHouseholds/CompareHouseholds.cs`), écrite à la main comme le prévoit D6, sur la forme copiée d'un `hardslice-query --result summary --parameters Year:int,Income:decimal --route /` généré contre un agrégat jetable dans une copie de la solution hors du dépôt, enregistrée dans `ComparisonModule` par les lignes que le template imprime. Trois écarts à la forme : la réponse n'est jamais `null` (le validateur connaît les années couvertes, donc ni 404 ni `NotFound`), le validateur reçoit `ComparisonReference`, et la route est le groupe du module.
  - Validateur : `year` présent et couvert par les données (« 'year' must be a year of the reference data: 2026. »), `income` présent, entre 0 et 1 000 000 $, et en dollars et cents (deux décimales au plus). Chaque échec répond 400 en nommant son champ ; un filtre qui n'est pas un nombre répond 400 au binding.
  - Réponse `ComparisonDto` : `year`, `grossIncome`, `lines` (chaque `LineItemDto` avec `id`, `label`, `ottawa`, `gatineau`, `gap`, `confidence { level, oldestRecordedOn }`, `sources` (`id`, `publisher`, `title`, `url`, `authority`) et `trace { ottawa, gatineau }`, chaque étape avec `lineId`, `label`, `form`, `formLine`, `amount`), `remaining` et `monthlyRemaining` (`ottawa`, `gatineau`, `gap`), `edition { years, fingerprint }` et `confidenceOn`, le jour à Ottawa tiré de `TimeProvider`.
- **Les cinq cas par HTTP**, exacts au cent (impôts et cotisations, écart Gatineau moins Ottawa, ce qu'il reste par an) ; chaque trace a les 41 lignes du cas d'Ottawa et les 42 du cas de Gatineau, dans leur ordre :

| Revenu | Ottawa | Gatineau | Écart | Reste à Ottawa | Reste à Gatineau |
|---|---|---|---|---|---|
| 30 000 $ | 3 763,12 $ | 4 343,50 $ | 580,38 $ | 26 236,88 $ | 25 656,50 $ |
| 55 000 $ | 11 138,72 $ | 12 768,42 $ | 1 629,70 $ | 43 861,28 $ | 42 231,58 $ |
| 85 000 $ | 21 320,58 $ | 24 940,31 $ | 3 619,73 $ | 63 679,42 $ | 60 059,69 $ |
| 125 000 $ | 34 827,72 $ | 40 456,39 $ | 5 628,67 $ | 90 172,28 $ | 84 543,61 $ |
| 250 000 $ | 93 454,42 $ | 101 464,77 $ | 8 010,35 $ | 156 545,58 $ | 148 535,23 $ |

- **Confiance** : sur les vraies données, toutes `captured`, le poste est « À confirmer » (`to-confirm`) ; il cite 13 sources. Un test d'intégration sert les mêmes données, chaque citation passée `counter-checked` (ou `reviewed` pour une interprétation 3) par `maintainer` : le poste devient `official` ; la même chose sauf `$.livingAloneAmount.amount` du Québec laissée `captured` : `to-confirm`.
- **Tests** : 75 tests unitaires de plus (993 en tout) : `HouseholdTests`, `LineItemTests`, `ComparisonResultTests`, `HouseholdBudgetTests` (sur `ComparisonSamples` et `TaxationSamples`), `ComparisonReferenceTests` (les cinq paires de cas, ligne à ligne, sur les données embarquées), `ComparisonModuleTests`, `CompareHouseholdsValidatorTests`, `TaxationReferenceTests`, `ConfidenceDayTests` et `ReferenceNamesTests`. 17 tests d'intégration de plus (41 en tout), dans `CompareHouseholdsTests` : un par cas (cinq revenus), la trace, les sources et l'édition, la confiance `official` puis `to-confirm`, le 400 sans filtre, sept 400 d'un filtre invalide et deux 400 de binding.
- `bash scripts/check.sh` : code 0 (993 unitaires, 91 d'architecture, 41 d'intégration), aucun marqueur `TODO(hardslice):`.
- HardSlice : ni HS012 ni HS016 n'ont gêné la composition ; deux choses sont passées au contrat d'un module avant tout diagnostic (les codes et le jour de la confiance de `GetSources`, les valeurs citées que lit `Taxation`). Deux entrées ajoutées au journal des frictions : la query centrale écrite à la main sur la forme de `--result summary` (un 404 sans cas, un validateur qui lit un service, `--route /` non documenté) ; la composition de trois modules par leurs contrats publics (rien de bloquant, l'ordre de trois modules dans `Program.cs`, `HouseholdBudget` écrit à la main faute de template de service du domaine).

#### Ce qui change les tâches suivantes

- Tâche 1.18 : le bilan reprend les deux entrées de cette tâche. La chaîne de la phase 1 est complète : `GET /comparisons?year=2026&income=<revenu>` sert les cinq cas au cent, et tout reste « À confirmer » tant que le mainteneur n'a pas contre-vérifié les citations (P3).
- Un nouveau poste (phase 2 et suivantes) : un `LineItem` de plus, que `HouseholdBudget.Compare` ajoute à la liste, avec son identifiant, son libellé, ses deux traces et sa confiance construite sur les valeurs citées qu'il lit, exposées par le contrat de son module comme `TaxationReference.OntarioResidentValues`. Un poste qui rapporte (une prestation) devra fixer son signe : aujourd'hui chaque poste est un montant payé, retiré du revenu brut.
- Les années couvertes sont celles de `TaxationReference.TaxesAndContributionsYears` ; un module qui ajoute un poste ajoute ses fichiers à la condition de `ComparisonReference.From`. 2027 ne sera couverte qu'avec ses cinq fichiers.
- Le foyer n'a qu'un adulte et son revenu : les autres champs de la spec (deuxième adulte, lieu de travail, enfants, logement, autos) s'ajoutent à `Household`, à la query et au validateur avec les postes qui les demandent. `HouseholdBudget` suppose un salarié de l'Ontario à Ottawa et du Québec à Gatineau : le navetteur (phase 2) changera ce choix.
- Le front (phase 4) lit `confidence.level`, `sources` et `trace` de chaque poste, et `edition` ; l'OpenAPI de .NET 10 n'est pas encore ajoutée (D7).

### 1.18 Bilan de la phase 1 et détail de la phase 2

- [x] Fait le 2026-11-24.

Contexte : la phase 1 a éprouvé toute la chaîne sur un poste. Ce bilan sert au mainteneur et prépare la phase suivante.

À lire : ce fichier en entier (les « Résultat »), `docs/hardslice-friction.md`, `docs/architecture.md`, `docs/product/spec.md`.

Travail :
- `docs/research/phase-1.md` (en français) : ce que la chaîne a donné (valeurs relevées, cas, écarts avec les oracles et leurs explications, ce qui reste « À confirmer » et pourquoi), ce qui attend la contre-vérification du mainteneur, et un bilan HardSlice qui reprend chaque entrée du journal des frictions de la phase et la classe (bloquante, à corriger avant la prochaine version de HardSlice, à mettre dans ses issues).
- Détailler la phase 2 dans ce fichier, au même niveau que la phase 1 (titre, contexte, à lire, travail, critères d'acceptation, HardSlice à l'épreuve), dans l'ordre des dépendances, en commençant par la recherche du cas du navetteur. Ne créer aucune tâche SideHub : le mainteneur les valide d'abord.

Critères d'acceptation : le bilan cite chaque entrée du journal des frictions de la phase 1 ; la phase 2 est détaillée ; le check réussit.

HardSlice à l'épreuve : le bilan lui-même.

#### Résultat

- **Bilan** : [`../research/phase-1.md`](../research/phase-1.md), en français. Ce que la chaîne a donné : 97 valeurs citées dans cinq fichiers (82 d'interprétation 1, 1 d'interprétation 2, 14 d'interprétation 3), 13 sources citées sur 28 au registre, 63 captures (43 de sources, 20 relevés d'oracle) ; dix cas de référence exacts au cent par `GET /comparisons`, 255 comparaisons d'oracle dont trois écarts de plus d'un dollar, tous expliqués (le CIPFR à Ottawa 30 000 $ pour le CDRP et TaxTips.ca, la prime d'assurance médicaments pour Finances Québec). Tout reste « À confirmer » : les 97 citations et les dix cas sont `captured`, quatorze interprétations 3 attendent une revue, les formulaires de 2026 ne sont pas publiés, les règles d'arrondi sont des lectures, Revenu Québec refuse l'outil.
- **Ce qui attend le mainteneur** : la contre-vérification des 97 citations (les quatorze interprétations 3 en trois groupes, le T4127 qui porte 49 valeurs), celle des dix cas et de leurs relevés (dont la procédure reste à écrire), les recaptures quand les formulaires de 2026 paraîtront, et quatre décisions avant la phase 2 (les éléments écrits à la main faute de template, les prestations qui dépendent du loyer, la procédure de contre-vérification d'un cas, le lieu de travail par défaut de la comparaison).
- **Bilan HardSlice** : les 25 entrées du journal des frictions de la phase, chacune citée et classée : 5 bloquantes (la query qui calcule sans agrégat, entrées 2, 15 et 24 ; le service du domaine, 20 ; le service d'un contrat public, 14), 8 à corriger avant la prochaine version (`hardslice-value-object` et ses tests générés, 9, 18 et 21 ; le partage d'un calcul, 22 et 23 ; l'ordre des modules au démarrage, 19 ; le nom des DTO d'une liste, 16 ; les énumérations, 10), 12 à mettre dans ses issues. Elles se ramènent à huit demandes, dans l'ordre où elles soulageraient la phase 2. Aucune tâche arrêtée, aucune règle affaiblie, aucun faux positif d'un analyseur.
- **Phase 2 détaillée** ci-dessous, dix-sept tâches dans l'ordre des dépendances : le navetteur (recherche, données, cas et oracles, impôt annuel, trésorerie : 2.1 à 2.5), les couples (données, cas et oracles, calcul : 2.6 à 2.8), les familles (données de la garde, des prestations fédérales et de l'Ontario, des prestations du Québec, cas des foyers sans enfant puis des familles, modules `Childcare` et `Benefits` : 2.9 à 2.15), les foyers types (2.16) et le bilan de la phase (2.17). Aucune tâche SideHub créée. Ajoutée ensuite, sur décision du mainteneur : 2.0, la procédure de contre-vérification d'un cas de référence.
- `bash scripts/check.sh` : code 0 (993 unitaires, 91 d'architecture, 41 d'intégration), aucun code touché.
- HardSlice : aucune entrée ajoutée au journal des frictions ; la tâche n'a écrit que des documents.

#### Ce qui change les tâches suivantes

- Avant de créer les tâches de la phase 2, le mainteneur les valide et prend les décisions de la section « Avant de créer les tâches » de la phase 2 ; les profils des cas des couples (2.7) et des familles (2.13) sont des propositions à confirmer.
- La phase 2 rassemble au début ce que la phase 1 apprend à toutes ses tâches (Revenu Québec, la liste des valeurs pas encore lues de `TaxationReferenceTests`, un relevé d'oracle par cas, les cas existants qui ne changent jamais) : chaque tâche s'y appuie.

## Phase 2 : couples, familles et navetteur

But : étendre le foyer de la phase 1 aux trois situations qui font la région. Le navetteur (résident de Gatineau, emploi à Ottawa), son impôt annuel et l'effet sur sa trésorerie ; les couples et leurs transferts entre conjoints ; les familles, leurs frais de garde et les allocations et crédits remboursables des deux côtés. Chaque poste suit le chemin de la phase 1 : recherche ou données citées et capturées, cas de référence relevés sur les oracles, calcul testé ligne à ligne, servi par `GET /comparisons`.

Bilan de la phase 1 : [`../research/phase-1.md`](../research/phase-1.md).

### Avant de créer les tâches

Tâches validées par le mainteneur le 2026-11-24, après une relecture qui les a corrigées. Décisions prises, chacune reprise dans la tâche qu'elle touche :

- **HardSlice `0.3.0-preview.2`** : la tâche 2.H, en premier, met le dépôt à niveau et retire les contournements de la phase 1. Un agent peut lancer `dotnet hardslice upgrade` quand une tâche de ce fichier le demande, sous les conditions de `AGENTS.md` (Forbidden).
- **Les éléments écrits à la main** : complément daté de D6 (`docs/architecture.md`, repris dans `AGENTS.md`), que 2.H revoit selon la consigne de `0.3.0-preview.2`. Un service du domaine, un service du contrat public d'un module et une énumération du domaine s'écrivent à la main, sur la forme que D6 décrit. Les tâches 2.4, 2.8, 2.14 et 2.15 s'y appuient. Revu par 2.H : ils suivent la consigne des skills de `0.3.0-preview.2` (complément de D6 de la tâche 2.H).
- **La procédure de contre-vérification d'un cas de référence** : tâche 2.0.
- **Le cas inverse** (résident d'Ottawa, employeur à Gatineau) est dans la v1, et **le lieu de travail** est la ville de l'employeur, `ottawa` ou `gatineau`, sans `remote` : complément daté de D5 et spec, section 3. Le télétravail arrive en phase 3 avec le transport. Tâches 2.1, 2.3, 2.4, 2.5, 2.7.
- **Le lieu de travail par défaut de `GET /comparisons`** : absent, chaque côté suppose un employeur de sa province, comme en phase 1, et la réponse le dit (tâche 2.4).
- **La trésorerie du navetteur** : une situation établie depuis plusieurs années (acomptes exigés quand les seuils le demandent), aucune retenue volontaire par défaut, sauf si 2.1 montre qu'un grand employeur retient d'office l'impôt de la province de résidence (tâche 2.5).
- **Les prestations qui dépendent du loyer** : la proposition de 2.10 est retenue.
- **Une prestation indexée en janvier** (l'Allocation famille, et toute autre) se répartit au mois sur juillet 2026 à juin 2027 (tâche 2.11).
- **Un cas qui gagne des lignes** repasse à `captured` (ci-dessous et tâche 2.12).
- **Les montants d'impôt liés aux enfants** (personne à charge admissible, réduction de l'Ontario par enfant, famille monoparentale du Québec) sont relevés en 2.9 et calculés en 2.14 ; le crédit de l'Ontario pour frais de garde, s'il s'applique, va dans le poste « Garde des enfants » (spec, section 3).
- **Les profils des cas** : 2.7 et 2.13 corrigés (un second revenu qui exerce le montant pour conjoint, une famille avec deux enfants en garderie, foyer type de la spec).
- **Le sens de l'écart d'un poste reçu** : l'écart reste « Gatineau moins Ottawa » du montant affiché, et chaque poste dit s'il est payé ou reçu (tâche 2.15).
- **Le prix d'une place non subventionnée** (décision du 2026-11-25, après le relevé de 2.9) : aucune source publique ne le donne. À Gatineau, le foyer donne le tarif journalier de sa place non subventionnée, comme le loyer de 2.10 : le calcul le reçoit en paramètre, et chaque cas le fixe en hypothèse écrite, cité sur sa capture. À Ottawa, une place est au tarif plafonné du système pancanadien (22 $ par jour au plus) : le cas « garde non subventionnée » compare une famille de Gatineau sans place subventionnée à la même famille à Ottawa au plafond, et le dit dans ses hypothèses. Spec, section 3, modifiée ; tâches 2.9, 2.13 et 2.14.
- **L'ACT propre au Québec de 2026** (décision du 2026-11-25, après le relevé de 2.10) : ses paramètres ne sont pas publiés avant l'annexe 6 du Québec de 2026 (janvier 2027). D'ici là, le côté Gatineau n'a pas d'ACT, le poste le dit dans ses hypothèses, et les cas de Gatineau n'ont pas cette ligne. Le supplément de l'ACEBE de 2027, proposé par le Budget de 2026, n'est servi qu'une fois adopté. Tâches 2.10, 2.12 et 2.15.
- **Les montants de 2027 de l'Allocation famille et la composante logement du crédit pour solidarité** (décision du 2026-11-25, après le relevé de 2.11) : les montants de janvier à juin 2027 ne sont pas publiés avant les paramètres de 2027 de Finances Québec (fin novembre ou décembre 2026). 2.11 est close sans eux et 2.12, dont les foyers n'ont pas d'enfant, n'en a pas besoin : 2.13 commence par les relever (`$.familyAllowance.periods[1]`), ou s'arrête sur eux s'ils ne sont toujours pas publiés. La composante logement ne dépend pas du loyer, seulement de l'occupation d'un logement admissible : la comparaison la sert dès 2.15, et chaque cas de Gatineau suppose, en hypothèse écrite, un foyer locataire d'un logement admissible. Tâches 2.11, 2.12, 2.13 et 2.15.
- **Les foyers types** passent en phase 4 : un foyer type complet a un logement, des autos et le transport, qui arrivent en phase 3. L'ancienne tâche 2.16 est retirée, le bilan devient 2.16.

### Ce que la phase 1 apprend à toutes les tâches de la phase 2

- **Revenu Québec refuse l'outil de capture** (HTTP 403). Toute source de Revenu Québec passe par un téléchargement du mainteneur et `tools/capture --file` (complément de D4) : la tâche écrit la liste des PDF (URL officielle, identifiant de capture, commande), puis s'arrête une seule fois avec `sidehub-cli task blocker`. La tâche 2.1 demande en une fois les documents de toute la phase (ceux de 2.6, 2.9 et 2.11 compris) ; une tâche suivante ne s'arrête que pour un document que cette liste a manqué.
- **Une valeur ajoutée à un fichier existant de `data/2026/`** fait échouer `TaxationReferenceTests`, qui exige que chaque valeur des cinq fichiers de l'impôt et des cotisations soit lue par un côté. Une tâche de données qui en ajoute une y liste son chemin parmi les valeurs pas encore lues, avec la tâche qui la lira ; cette tâche-là l'en retire. Une valeur d'un nouveau sujet (`data/2026/<juridiction>/<sujet>.json`) ne touche pas ce test.
- **Un cas de référence exige un relevé d'oracle** (`ReferenceCases`) : les cas et leurs oracles s'écrivent dans la même tâche. Les parcours de `tools/capture/flows/` refusent tout foyer autre qu'une personne seule qui travaille de son côté (`singleAdult` de `tools/capture/src/flow.ts`) : chaque tâche de cas les étend, avec leurs pages de test.
- **Les cas existants ne changent jamais.** Une tâche qui ajoute un poste à un cas ajoute des lignes et des relevés, et `git diff` sur ce cas ne montre que des ajouts, à une exception : un cas qui gagne des lignes repasse à `captured` par `agent` à la date du jour, avec une note qui nomme les lignes ajoutées, même s'il était `counter-checked`. Le mainteneur ne contre-vérifie alors que ces lignes (procédure de 2.0). Chaque nouvel identifiant de ligne entre d'abord dans la table de `data/reference-cases/README.md`.
- **Les value objects générés** naissent avec leurs champs : `hardslice-value-object --fields <Nom>:<Type>[,...]` (HardSlice `0.3.0-preview.2`, tâche 2.H) écrit le constructeur, les propriétés, le refus d'une chaîne requise vide et des tests qui compilent tels que générés, si bien que les tests des cas écrits d'abord tournent à côté d'eux. Restent à la main les règles propres aux valeurs (le marqueur `TODO(hardslice):`), `Enum.IsDefined` pour une énumération, et l'égalité d'une liste (`Equals` et `GetHashCode`, exemple dans `add-aggregate`) ; un value object qui change de champs après sa génération change ses tests dans la même édition. Les value objects de la phase 1 gardent leur forme.
- **L'ordre des modules dans `Program.cs`** est libre : chaque `Add<Module>Module` enregistre les services de son contrat par `AddSingletonBuiltAtStart` (tâche 2.H, skill `add-module`), dont la fabrique lit dans le fournisseur ceux des autres modules, et l'hôte les construit au démarrage. Une donnée de `data/` que le domaine refuse arrête le démarrage, sous `AppFactory` aussi, avec son fichier et son chemin JSON. Un test qui remplace le catalogue reconstruit au démarrage tout ce qui en est construit : ses données doivent être valides pour chaque module qui les lit, ou il enregistre aussi leurs services (`GetSourcesTests`).
- **Les queries qui calculent** un seul DTO se génèrent avec `hardslice-query --result computed` (`CompareHouseholds`, régénérée en 2.H) ; seule une query sans agrégat qui rend une liste reste écrite à la main sur la forme de `--result filtered` (`GetSources`). Un service du domaine, une énumération et un service de contrat suivent la consigne des skills `add-aggregate` et `add-module` (complément de D6 de la tâche 2.H). Les templates de `HardSlice.Templates` s'installent à la version de l'outil : `dotnet new install HardSlice.Templates@0.3.0-preview.2`.
- Le check de fin de phase 1 : 993 tests unitaires, 91 d'architecture, 41 d'intégration ; `pnpm --dir tools/capture test` : 55 tests. Après 2.H : 995 tests unitaires, 91 d'architecture, 47 d'intégration.

### 2.H HardSlice 0.3.0-preview.2 : mise à niveau et retrait des contournements

- [x] Fait le 2026-11-24. En premier, avant 2.0.

Contexte : HardSlice `0.3.0-preview.2` est publié sur NuGet.org depuis le 2026-11-24. Il répond au bilan HardSlice de la phase 1 (`docs/research/phase-1.md`, section 3) : `hardslice-value-object --fields`, `hardslice-query --result computed` et `--dto`, `AddSingletonBuiltAtStart` dans `Shared/Persistence`, le `.gitignore` qui ignore `.claude/settings.local.json`, et la consigne des skills sur les énumérations, les services du domaine, le partage d'un calcul entre value objects, le contrat public d'un module, le module sans agrégat et les tests de données. HardSlice n'a pas fait de template de service du domaine, d'énumération ni de service de contrat : il a choisi d'écrire leur forme dans la consigne. Il a essayé la mise à niveau sur un clone jetable de ce dépôt (commit `0cfa2ab`) : 10 fichiers HardSlice réécrits, 3 ajoutés (`BuiltAtStartServiceCollectionExtensions.cs` et ses deux tests), `AGENTS.md` fusionné sans conflit, un conflit dans `.gitignore`, et le check vert (996 tests unitaires, 91 d'architecture, 43 d'intégration). Décision du mainteneur (2026-11-24) : la tâche lance elle-même la mise à niveau, sous les conditions de `AGENTS.md` (Forbidden).

À lire : `AGENTS.md` (Forbidden, les conditions de `dotnet hardslice upgrade`), la section `0.3.0-preview.2` de `../hardslice/CHANGELOG.md` (le dépôt HardSlice, à côté de celui-ci sur la machine de l'agent : le lire, ne jamais le modifier) et les statuts de PB-114 à PB-119 dans `../hardslice/docs/design/product-backlog.md`, qui nomment chacun le contournement que ce dépôt peut retirer, `docs/hardslice-friction.md`, `docs/research/phase-1.md` (section 3), `docs/architecture.md` (D6 et son complément), puis, après la mise à niveau, les skills `add-aggregate`, `add-module` et `add-slice`, `docs/rules/HS017.md` et `HS018.md`.

Travail :
1. **La mise à niveau, seule dans son commit.** Depuis un arbre git sans changement : `dotnet tool restore`, `dotnet tool update hardslice.tool --local --version 0.3.0-preview.2`, puis `dotnet hardslice upgrade` (code 3 attendu : un conflit). Résoudre les conflits dans les fichiers de l'application seulement : dans `.gitignore`, garder la ligne `.claude/settings.local.json` du template et retirer celle du dépôt ; dans `AGENTS.md`, garder la règle de la mise à niveau qu'a posée le mainteneur. Un conflit dans un fichier protégé, ou un fichier protégé à éditer à la main, arrête la tâche (`sidehub-cli task blocker`) avec le diff. Puis `bash scripts/check.sh`, et un commit `build: upgrade HardSlice to 0.3.0-preview.2` dont le message liste chaque fichier protégé changé.
2. **`AddSingletonBuiltAtStart`.** `AddSourcesModule`, `AddTaxationModule` et `AddComparisonModule` construisent leurs services de contrat (`ReferenceCatalog`, `TaxationReference`, `ComparisonReference` et ce qu'ils exposent) par `AddSingletonBuiltAtStart`, chaque fabrique lisant dans le fournisseur les services des autres modules. Retirer la relecture de l'`IServiceCollection`, les `InvalidOperationException` d'un module manquant et leurs tests, et l'ordre imposé de `Program.cs` ; les remplacer par les tests du template : une donnée invalide de `data/` arrête le démarrage, sous `AppFactory` aussi, avec son fichier et son chemin JSON. L'API démarre et calcule toujours sans base joignable.
3. **Les queries calculées.** Régénérer `CompareHouseholds` avec `dotnet new hardslice-query --module Comparison --name CompareHouseholds --result computed --parameters Year:int,Income:decimal --route / --dto ComparisonDto` : la template refuse une slice qui existe, donc déplacer d'abord la slice et ses tests hors du projet, générer, y reporter la logique, les DTO et les tests, puis supprimer l'ancienne copie. La réponse HTTP ne change pas (mêmes champs, mêmes codes) : un écart que la forme générée impose se dit dans le « Résultat » et au journal. `GetSources` rend une liste, que `--result computed` (un seul DTO) ne couvre pas : la garder écrite à la main, ou la régénérer si une forme convient, et dire au journal ce qui manque. Renommer au singulier un DTO d'élément de liste (`--dto`, entrée du journal de 1.5), en le disant, puisqu'aucun client n'existe encore.
4. **Les compléments de D6.** Une entrée datée de `docs/architecture.md` : les queries qui calculent suivent `--result computed`, et seul ce qu'il ne couvre pas (une liste, `GetSources`, `GetHouseholdArchetypes`) reste écrit à la main sur la forme de D6 ; un service du domaine, une énumération et un service de contrat suivent la consigne des skills de `0.3.0-preview.2`, qui remplace la forme du complément de D6. Comparer cette consigne au code (par exemple `HouseholdBudget`, `sealed class`, quand la consigne parle d'une `static class` pure ou d'un value object que deux autres tiennent) : aligner le code quand la consigne le demande sans changer aucun résultat, sinon garder et le dire au journal. Reporter le tout dans la section « Ottawa vs Gatineau » de `AGENTS.md` (exceptions, version de la préversion, ordre des modules).
5. **Les value objects.** Ceux qui existent gardent leur forme ; les suivants naissent avec `--fields`. Vérifier qu'aucun test généré n'est encore écarté d'un projet (contournement de 1.16), et le retirer sinon.
6. **Ce fichier.** Réécrire les règles de la phase 2 que la mise à niveau rend fausses (« Les value objects générés », « L'ordre des modules dans `Program.cs` ») et ce que les tâches de la phase 2 en reprennent (2.4, 2.8, 2.14, 2.15 : `--fields`, `AddSingletonBuiltAtStart`, ordre libre des modules).
7. **Le journal des frictions.** L'en-tête dit que le projet passe à `0.3.0-preview.2` le jour de la tâche. Chaque entrée reçoit son statut à jour : fermée par le ticket HardSlice qui la corrige (PB-114 à PB-118), avec le contournement retiré par cette tâche, en partie, ou encore ouverte, et pourquoi. Une entrée nouvelle pour chaque friction de la mise à niveau elle-même, de la régénération ou de `AddSingletonBuiltAtStart`.

Critères d'acceptation :
- `Directory.HardSlice.props` et `.config/dotnet-tools.json` à `0.3.0-preview.2`, la mise à niveau dans un commit à elle, aucun fichier protégé édité à la main.
- Plus aucune relecture de l'`IServiceCollection` ni d'ordre imposé dans `Program.cs` ; un test qui change l'ordre des trois modules démarre quand même.
- Les dix cas de la phase 1 identiques par HTTP, aucun cas ni aucune valeur attendue changés.
- Chaque entrée du journal a son statut à jour ; le résumé cite les entrées fermées et les nouvelles.
- Le check réussit.

HardSlice à l'épreuve : la première mise à niveau d'un projet réel sur les paquets publiés, lancée par un agent ; `--result computed` sur la query centrale ; `AddSingletonBuiltAtStart` entre trois modules.

#### Résultat

- **La mise à niveau**, seule dans le commit `build: upgrade HardSlice to 0.3.0-preview.2`, depuis un arbre sans changement : `dotnet tool restore`, `dotnet tool update hardslice.tool --local --version 0.3.0-preview.2`, puis `dotnet hardslice upgrade`, code 3. 10 fichiers HardSlice réécrits (les skills `add-aggregate`, `add-module` et `add-slice` dans `.claude/` et `.agents/`, `.config/dotnet-tools.json`, `Directory.HardSlice.props`, `docs/rules/HS017.md` et `HS018.md`), 3 ajoutés (`Shared/Persistence/BuiltAtStartServiceCollectionExtensions.cs` et ses tests unitaire et d'intégration), `AppFactory.cs` mis à jour (l'hôte démarre avant que son logger soit lu), `.hardslice/generation/` enregistré. Deux conflits, et non un comme l'essai de PB-119 sur `0cfa2ab` : `.gitignore` (la ligne du template gardée, celle du dépôt retirée) et `AGENTS.md`, parce que le mainteneur avait changé depuis la phrase de la mise à niveau du paragraphe des fichiers protégés, où le template ajoutait une phrase sur `.git/info/exclude` : la règle du mainteneur gardée, la phrase du template ajoutée. Aucun fichier protégé édité à la main ; le message du commit liste ceux que la mise à niveau a changés. Check juste après : 996 tests unitaires, 91 d'architecture, 43 d'intégration.
- **Les templates** : la mise à niveau n'installe pas `HardSlice.Templates`, resté à `0.3.0-preview.1` sur la machine (`--result computed` refusé, code 127) : `dotnet new install HardSlice.Templates@0.3.0-preview.2`, désormais écrit dans `AGENTS.md`.
- **`AddSingletonBuiltAtStart`** : `AddSourcesModule` construit `ReferenceCatalog`, `AddTaxationModule` `TaxationReference` et `AddComparisonModule` `ComparisonReference` au démarrage de l'hôte, chaque fabrique lisant dans le fournisseur le contrat des autres modules. La relecture de l'`IServiceCollection`, ses deux `InvalidOperationException` et leurs deux tests sont retirés. Tests nouveaux : `TaxationModuleTests` et `ComparisonModuleTests` (unitaires) enregistrent les modules dans l'ordre inverse de `Program.cs` et les construisent comme le serveur (ses `IStartupFilter`) ; une valeur que le domaine refuse arrête le démarrage avec son fichier et son chemin JSON, en unitaire (`TaxationModuleTests`) et sous `AppFactory` (`Features/Taxation/TaxationReferenceTests`, `$.ei.employeeRate` à 1,63 ; `Features/Sources/ReferenceCatalogTests`, un registre qui est une liste) ; `Features/Comparison/ComparisonModuleTests` démarre un vrai hôte avec les trois modules dans l'ordre inverse et une chaîne de connexion vers aucun serveur, et calcule une comparaison ; `CompareHouseholdsTests` prouve que l'API démarre et calcule sans base joignable. `StartFailure` (racine des tests d'intégration) lit l'exception d'un démarrage manqué dans les journaux de l'hôte, comme le test du template. Les tests de `GetSources`, qui donnent à l'application un petit catalogue que `Taxation` refuse désormais au démarrage, enregistrent aussi les paramètres et les budgets des données réelles.
- **`CompareHouseholds` régénérée** par `dotnet new hardslice-query --module Comparison --name CompareHouseholds --result computed --parameters Year:int,Income:decimal --route / --dto ComparisonDto`, après avoir sorti la slice et ses tests du projet ; logique, DTO et tests reportés, ancienne copie supprimée. Seul écart de forme : le lambda de l'endpoint ne déclare plus son type de retour (`Ok<ComparisonDto>` inféré). La réponse HTTP est identique, comparée entre l'API du commit de mise à niveau et la nouvelle : les cinq comparaisons des cas et `GET /sources` octet pour octet, les 400 au `traceId` près. Les dix cas de la phase 1 passent par HTTP ; aucun cas ni aucune valeur attendue changés.
- **`GetSources`** reste écrite à la main : elle rend une liste, que `--result computed` (un seul DTO) ne couvre pas ; son commentaire le dit. Aucun DTO à renommer : `SourceDto` et les DTO imbriqués des deux slices sont déjà au singulier.
- **Compléments de D6** : une entrée datée dans `docs/architecture.md` (queries calculées par `--result computed`, liste à la main, consigne des skills pour un service du domaine, une énumération et un service de contrat, construction au démarrage, ordre libre des modules). Comparaison de la consigne au code : les énumérations et les services de contrat ont déjà la forme ; `HouseholdBudget` reste une `sealed class` qui tient les paramètres d'une année (ni la `static class` ni le value object de la consigne ne la portent sans changer le code, noté au journal) ; les calculs répétés de la phase 1 (RRQ et RPC, RQAP et AE, impôt fédéral d'un résident du Québec) restent tels quels, puisque les value objects existants gardent leur forme. `AGENTS.md` (section « Ottawa vs Gatineau ») : les exceptions, la version `0.3.0-preview.2` et l'installation des templates, l'ordre libre des modules, la carte des modules.
- **Value objects** : aucun test généré n'est écarté d'un projet (aucun `Compile Remove`) ; les suivants naissent avec `--fields`.
- **Ce fichier** : les règles « Les value objects générés » et « L'ordre des modules dans `Program.cs` » réécrites, une règle sur les queries calculées ajoutée, et les tâches 2.4, 2.8, 2.14 et 2.15 reprises (`--fields`, `AddSingletonBuiltAtStart`, ordre libre, `--result computed`).
- **Journal des frictions** : l'en-tête dit le passage à `0.3.0-preview.2` ; chacune des 26 entrées a son statut à jour. Fermées par un ticket, contournement retiré : `.gitignore` (PB-118), la query sans agrégat de l'architecture et la query centrale de 1.17 (PB-116, `CompareHouseholds`), les value objects d'un seul `decimal Value`, les dix value objects réécrits et les tests générés qui ne compilaient pas (PB-114, pour les suivants), le catalogue chargé à l'enregistrement, le module qui relit l'`IServiceCollection` et l'ordre des modules de 1.17 (PB-115). Fermées par la consigne, sans contournement à retirer : la place des données de référence, le noyau partagé, les énumérations, le module sans agrégat, le service de contrat, le test des données (PB-117), la génération dans un dépôt existant (PB-118), le nom au singulier (PB-116). En partie : la query à la main de 1.5 (`GetSources` reste à la main), le service du domaine de 1.13 (`HouseholdBudget`), les calculs répétés de 1.15 et 1.16 (consigne écrite, code inchangé). Encore ouvertes, sans ticket : PostgreSQL exigé, le courriel sans outbox, l'outil hors .NET, le hook des ressources embarquées, la mise à niveau réservée au mainteneur. Six entrées nouvelles : le conflit d'`AGENTS.md` à la mise à niveau, les templates restés à l'ancienne version, la régénération de `CompareHouseholds`, la liste calculée de `GetSources`, `AddSingletonBuiltAtStart` entre trois modules (un test qui remplace un store reconstruit ce qui en dépend), `HouseholdBudget` hors des deux formes de la consigne.
- Check : 995 tests unitaires (996 moins les deux tests de refus retirés, plus un), 91 d'architecture, 47 d'intégration (43 plus quatre).

#### Ce qui change les tâches suivantes

- Un module qui lit le contrat d'un autre (`Childcare`, `Benefits`) enregistre ses services par `AddSingletonBuiltAtStart` et les lit dans le fournisseur ; sa ligne dans `Program.cs` va où l'on veut. Un test qui remplace le catalogue doit lui donner des données valides pour chaque module qui le lit, ou enregistrer aussi leurs services, comme `GetSourcesTests`.
- Les nouveaux value objects naissent avec `--fields`, et leurs tests générés compilent : les tests des cas écrits d'abord tournent à côté d'eux.
- `GET /comparisons` est la forme générée par `--result computed` : 2.4 (`workplace`) et 2.8 (le second adulte) y ajoutent des filtres facultatifs selon `add-slice`, leur validateur recevant `ComparisonReference`.
- 2.4 partage l'impôt fédéral des deux côtés selon `add-aggregate` (un value object que les calculs tiennent, ou une `static class`), au lieu d'en écrire une troisième copie ; une tâche qui touche le RRQ ou le RQAP peut de même partager leur calcul avec celui du RPC et de l'AE, sans changer aucun résultat.
- Après chaque mise à niveau de HardSlice : `dotnet new install HardSlice.Templates@<version>`.

### 2.0 Sources : la procédure de contre-vérification d'un cas de référence

- [x] Fait le 2026-11-24.

Contexte : la spec (section 4) ne publie un poste que si ses cas de référence ont été contre-vérifiés par le mainteneur, et D5 (point 6) veut qu'il contre-vérifie leurs relevés d'oracle avec codex. Les cas ont un champ `verification` sur la grille des citations, mais `docs/sources/contre-verification.md` ne couvre que les citations. Indépendante du reste de la phase : elle peut passer en premier, et doit être faite avant que le mainteneur contre-vérifie un cas.

À lire : `docs/sources/contre-verification.md`, `data/reference-cases/README.md`, une feuille de chaque côté (`docs/reference-cases/2026/ottawa-single-85000.md`, `gatineau-single-85000.md`), `tools/capture/README.md` (parcours scriptés), `docs/architecture.md` (D3, D4, D5), `docs/research/phase-1.md`.

Travail :
- Une section « Contre-vérifier un cas de référence » dans `docs/sources/contre-verification.md` (en français), pour le mainteneur et codex, depuis un clone du dépôt :
  1. lister les cas qui attendent (`verification.status` à `captured`), par une commande qui se copie telle quelle ;
  2. pour chaque cas, relire la feuille : le foyer et ses hypothèses, chaque ligne avec son formulaire et ses chemins de `data/` (les citations elles-mêmes suivent la procédure des citations) ;
  3. refaire chaque relevé d'oracle sans partir de la capture de l'agent : le même parcours (`pnpm --dir tools/capture capture --flow <nom> --case <cas.json> --id <nouvel identifiant>`), sous un nouvel identifiant du jour, puis comparer ses montants à ceux du cas, à un dollar près selon les explications du cas ; si un calculateur ne se rejoue pas (page changée, site qui refuse l'outil), le remplir à la main dans un navigateur et noter ce qui a été lu ;
  4. poser `counter-checked`, `maintainer` et la date dans `verification` du cas, ou `disputed` avec sa note (quelle ligne, quel écart) ; ne jamais changer une valeur attendue : un cas contesté arrête toute tâche qui le lit ;
  5. lancer le check, commiter.
  Un cas déjà contre-vérifié qui a gagné des lignes repasse à `captured`, avec une note qui les nomme (règle de la phase 2, plus haut) : la procédure dit comment ne contre-vérifier que ces lignes et leurs relevés, en retrouvant dans `git log` la version contre-vérifiée.
- Le texte prêt à donner à codex, sur le modèle de celui des citations, qui laisse au mainteneur la décision finale et ne pousse pas.
- Si le format d'un cas ne permet pas d'écrire ce que la procédure demande (le nouvel identifiant de capture du relevé refait, par exemple), l'ajouter au README des cas et à `ReferenceCases`, avec ses tests.
- Suivre la procédure une fois sur un cas, dans une copie de travail, jusqu'à l'étape 3 comprise, sans rien commiter de la vérification (un agent ne pose jamais `counter-checked`), et dire dans le « Résultat » ce qui a été relevé.

Critères d'acceptation : la procédure se suit telle quelle depuis un clone ; l'essai de l'étape 3 est décrit ; aucun cas ni capture existants modifiés ; `pnpm --dir tools/capture test` (si l'outil change) et le check réussissent.

HardSlice à l'épreuve : rien (documentation). Le dire dans le résumé.

#### Résultat

- **Procédure** : section « Contre-vérifier un cas de référence » de `docs/sources/contre-verification.md` (titre du fichier élargi aux cas), en cinq étapes : 1. lister les cas qui attendent, par une commande `node -e` qui se copie telle quelle depuis la racine (le statut en argument, `captured` par défaut ; chaque cas avec sa note et chacun de ses relevés, `à refaire` ou refait) ; 2. relire la feuille (foyer contre `household`, formulaires et lignes de formulaire depuis l'`url` de leur source, chaque calcul refait au cent, chaque chemin de `data/`, hypothèses à juger, explications des écarts) ; 3. refaire chaque relevé par `capture --flow` sous l'identifiant de l'agent daté du jour (`id="$(date +%F)-${agent#????-??-??-}"`, suffixe `-contre-verification` le même jour), vérifier `flow.inputs`, puis comparer par `compare` ; un calculateur qui ne se rejoue pas se remplit à la main et sa note dit ce qui a été lu ; 4. un `counterCheck` à chaque relevé refait, puis `counter-checked`, `reviewed` (hypothèses de la feuille acceptées) ou `disputed` avec sa note (quelle ligne ou quel relevé, quel écart), jamais une valeur attendue changée, un cas contesté arrêtant toute tâche qui le lit ; 5. le check et un commit des cas et des nouvelles captures. Une partie « Un cas qui a gagné des lignes » retrouve la dernière version contre-vérifiée par une boucle sur `git log` (la plus récente dont le statut est `counter-checked` ou `reviewed`), lit `git diff` depuis elle (que des ajouts hors de `verification`), puis ne relit que les rangées ajoutées et ne refait que les relevés sans `counterCheck`. Le texte pour codex suit, sur le modèle de celui des citations : codex ne remplit rien à la main (un parcours qui échoue laisse le cas `captured` et se rend au mainteneur), n'écrit `reviewed` que sur décision du mainteneur, commite sans pousser.
- **Format des cas** : le cas ne pouvait pas nommer le relevé refait. Champ facultatif `counterCheck` de chaque relevé (`on`, `capture` facultative, `note` obligatoire sans capture), écrit dans `data/reference-cases/README.md` (« Relevé refait ») et vérifié par `ReferenceCases` : sa capture existe, prise par le même parcours sur le même cas, n'est pas celle de l'agent et a chaque clé des `from` du relevé ; sans capture, une note ; un cas `counter-checked` ou `reviewed` a un `counterCheck` à chacun de ses relevés. Quatre tests nouveaux dans `ReferenceCasesTests` (un relevé refait sous sa capture et un à la main acceptés, un cas contre-vérifié dont un relevé n'est pas refait, la capture de l'agent, une note manquante, une capture d'un autre cas, une capture absente ou à qui manque un montant), sur un dossier de captures copié dans le dossier du test.
- **Outil de capture, version 0.4.0** : commande `pnpm --dir tools/capture compare --case <cas> --capture <id> [--captures-dir]`, qui relit chaque montant comparé du relevé du même parcours dans le nouvel `amounts.json` comme le cas le lit, et écrit le montant refait, celui de l'agent, celui du cas et l'écart, avec un verdict (`ok` à un dollar ou moins ; `EXPLAINED` pour un écart que le cas explique et que l'oracle redonne ; `GAP` ; `MISSING`) ; code 0, 1 ou 2, et refus de la capture de l'agent. `src/repository.ts` partagé par les deux commandes. `pnpm --dir tools/capture test` : 62 tests (55 plus 7). README de l'outil : section « Comparer un relevé refait ».
- **Essai de la procédure, étapes 1 à 3**, dans le dossier temporaire de la session (`--captures-dir`), rien d'écrit dans `data/captures/` ni dans les cas, rien commité. Étape 1 : la commande liste les dix cas, tous `captured` par `agent` le 2026-11-24, leurs vingt relevés `à refaire`. Étape 2 sur `ottawa-single-85000` : le foyer de la feuille, la `description` et `household` concordent ; les 41 rangées refaites au cent par un script (chaîne du RPC, de l'AE, de l'impôt fédéral, de l'impôt de l'Ontario, de la contribution-santé et du CIPFR jusqu'à 21 320,58 $) donnent toutes le montant de la feuille ; les lignes de formulaire n'ont pas été relues contre les formulaires officiels (relecture du mainteneur). Étape 3, le 2026-11-24 vers 22 h 15 UTC, sous `<identifiant de l'agent>-contre-verification` (même jour que l'agent) : `ottawa-single-85000`, CDRP (saisie `ONTARIO`, 10 paies de 8 500,00 $, code de demande 1) 9 montants `ok`, et TaxTips.ca (`ON`, 2026, né en 1986, sans ACT, 85 000 $) 27 montants `ok` ; `gatineau-single-85000`, calculateur de Finances Québec (`Personne vivant seule`, 85 000 $, 40 ans) 8 `ok` et 1 `EXPLAINED` (la prime d'assurance médicaments de 766 $, hypothèse du régime collectif de l'employeur, qui tient), et CDRP 6 `ok`. Les quatre relevés refaits ont le même `textSha256` que ceux de l'agent : les calculateurs n'ont pas changé dans la journée. Aucun parcours n'a échoué ; le remplissage à la main n'a pas été essayé. La recherche dans `git log` et le `git diff` de « Un cas qui a gagné des lignes » ont été essayés sur un clone jetable, avec une contre-vérification puis un retour à `captured` simulés.
- Aucun cas, aucune feuille ni aucune capture existants modifiés. `bash scripts/check.sh` : code 0 (999 tests unitaires, 91 d'architecture, 47 d'intégration).
- HardSlice : rien à l'épreuve (documentation, outil Node et tests du format des cas) ; aucune entrée ajoutée au journal des frictions.

#### Ce qui change les tâches suivantes

- Un agent n'écrit jamais de `counterCheck`. Une tâche qui ajoute des lignes ou des relevés à un cas contre-vérifié le remet à `captured` par `agent` avec sa note, et garde ses `counterCheck` tels quels : le test des cas les vérifie encore, et la procédure s'en sert pour ne refaire que les nouveaux relevés.
- Une tâche qui ajoute des comparaisons à un relevé existant ne lit que des clés de son `amounts.json` (sa capture est immuable) ; un montant que le parcours ne lisait pas exige un nouveau relevé, sous une nouvelle capture.
- Une tâche qui change un parcours de `tools/capture/flows/` garde ses clés de montants : `compare` et le test des `counterCheck` relisent les captures refaites par ces clés.
- Un cas `disputed` arrête toute tâche qui le lit (`sidehub-cli task blocker`), jusqu'à une tâche qui le corrige.

### 2.1 Recherche : le navetteur, résident de Gatineau qui travaille à Ottawa, et le cas inverse

- [x] Fait le 2026-11-24.

Contexte : un résident de Gatineau qui travaille à Ottawa paie l'impôt du Québec, mais son employeur retient selon les règles de l'Ontario (spec, section 3, et question ouverte 3). D5 liste ce que nous croyons savoir et exige une recherche sourcée, mécanisme par mécanisme, avant tout code. Profil : résident du Québec toute l'année (donc au 31 décembre), moins de 65 ans, seul, un seul revenu d'emploi, d'un employeur dont l'établissement est à Ottawa. La tâche établit les règles et capture leurs sources ; elle n'écrit ni donnée de calcul ni code.

À lire : `docs/product/spec.md` (sections 3, 4 et 9), `docs/architecture.md` (D3, D4 et son complément, D5), `docs/research/phase-1.md`, les feuilles `docs/reference-cases/2026/ottawa-single-85000.md` et `gatineau-single-85000.md`, `data/README.md`, `tools/capture/README.md`.

Travail :
- `docs/research/navetteur.md` (en français) : pour chaque mécanisme, la règle, la source (au registre), le texte exact et sa capture, le niveau d'interprétation justifié, et ce qui reste à confirmer. Au moins ces questions :
  1. L'impôt : la résidence au 31 décembre fixe la province (T1 d'un résident du Québec, abattement, TP-1), et aucun impôt de l'Ontario ne reste dû.
  2. Les cotisations que retient l'employeur : RPC ou RRQ (et ce qui en décide : la province de l'établissement de l'employeur, la résidence), AE au taux hors Québec ou à celui du Québec, RQAP retenu ou non.
  3. Ce que les déclarations rattrapent : le RQAP dû sur la TP-1 pour un revenu d'emploi hors Québec (formulaire, ligne, taux, plafond) ; le traitement des cotisations au RPC dans la TP-1 et dans la T1 d'un résident du Québec (crédits, déduction des suppléments) ; tout trop-payé d'AE, de RPC ou de RQAP que rend une déclaration.
  4. Les retenues d'impôt : ce que retient un employeur de l'Ontario pour un résident du Québec (l'impôt fédéral, avec ou sans l'abattement, et l'impôt de l'Ontario) ; le transfert d'une partie de l'impôt retenu vers le Québec (ligne 43800 de la T1 et sa contrepartie de la TP-1 : taux, plafond, conditions) ; les retenues supplémentaires qu'un salarié peut demander (TD1, ou tout formulaire du Québec). Et si un employeur de l'Ontario peut retenir, ou retient d'office, l'impôt du Québec d'un salarié qui y réside (à chercher en premier pour l'administration fédérale, employeur d'une grande part des navetteurs) : la règle, ses sources, et quels employeurs le font, sans rien supposer.
  5. Le solde et les acomptes : le solde dû à chaque autorité, et les acomptes provisionnels (seuils, échéances, intérêts) au Québec et au fédéral, dans une situation établie depuis plusieurs années (décision du mainteneur : les seuils des années précédentes sont ceux de la même situation, au même revenu), et ce qui change la première année, pour une note de la réponse.
  6. Ce qui décide des retenues et des cotisations : la province de l'établissement de l'employeur où le salarié se présente, la résidence, ou autre chose. Le lieu de travail du foyer est cette ville, `ottawa` ou `gatineau` (complément de D5) ; dire ce qu'il devient pour un salarié en télétravail rattaché à un établissement (à Ottawa ou à Gatineau, ou ailleurs dans la même province), pour que le site pose la bonne question.
  7. Le cas inverse, résident d'Ottawa qui travaille pour un employeur de Gatineau : la même recherche, mécanisme par mécanisme (RRQ ou RPC, AE, RQAP, retenues de l'impôt du Québec, ce que la T1 de l'Ontario rattrape). Il est dans la v1 (complément de D5) : un mécanisme sans source reste une interprétation 3, « À confirmer », et la recherche s'arrête avec `sidehub-cli task blocker` si le cas inverse ne peut pas se calculer.
- Sources à chercher en premier : le T4127 (122e édition, déjà au registre) et les pages de l'ARC sur l'employé qui réside dans une autre province que celle de son emploi, le guide 5000-G et la T1 5005-R de 2025 (ligne 43800), le guide de la TP-1 de 2025 et ses annexes (RQAP, cotisations au RPC), les pages de Revenu Québec sur les acomptes provisionnels, Retraite Québec, Emploi et Développement social Canada.
- Capturer chaque source avec `tools/capture`, en français d'abord, et l'ajouter au registre. Pour Revenu Québec, une seule demande au mainteneur pour toute la phase (voir plus haut) : la liste des PDF du navetteur, et ceux que 2.6, 2.9 et 2.11 liront, sans les lire ici (au moins le guide et les annexes de la TP-1 de 2025 sur les personnes à charge et la famille monoparentale, les frais de garde, le crédit pour solidarité et la prime au travail, s'ils ne sont pas déjà dans `data/captures/`).
- La fin du document, pour les tâches suivantes : les valeurs nouvelles à écrire dans `data/2026/` (chemin proposé, valeur, source, capture, interprétation) ; les oracles qui couvrent le navetteur et le cas inverse et ce qu'ils couvrent (le CDRP avec une province d'emploi de l'Ontario ou du Québec pour les retenues et les cotisations, le calculateur de Finances Québec s'il prend un emploi hors Québec, d'autres) ; les cas de référence proposés (revenus, lignes nouvelles, fréquence de paie des retenues) ; le périmètre de la trésorerie dans la v1 ; la réponse proposée à la question ouverte 3 de la spec, sans modifier la spec.
- Une règle qu'aucune source ne donne sans lecture reste une interprétation 3, « À confirmer », avec ce qui a été trouvé. Rien de mémoire.

Critères d'acceptation :
- Chaque mécanisme a sa citation capturée, ou dit pourquoi il n'en a pas et reste « À confirmer ».
- Le cas inverse a sa recherche, mécanisme par mécanisme ; les valeurs, les oracles et les cas proposés des deux sens sont prêts pour 2.2 et 2.3.
- La liste des documents de Revenu Québec de toute la phase est demandée au mainteneur en une fois.
- Le check réussit (le registre est valide).

HardSlice à l'épreuve : rien (recherche et documents). Le dire dans le résumé.

#### Résultat

- **Recherche** : [`../research/navetteur.md`](../research/navetteur.md), en français, 71 citations, chacune retrouvée mot pour mot dans le `text.txt` de sa capture par un script (les pages citées sont celles du PDF). Le principe : l'impôt suit la résidence au 31 décembre, les retenues et les cotisations suivent la province de l'établissement de l'employeur où le salarié se présente, ou auquel il est rattaché en télétravail (T4001, page de l'ARC sur la province d'emploi, lettre de Revenu Québec de 2022), sans durée minimale ; les déclarations rattrapent l'écart, sauf le régime de retraite.
- **Navetteur** : l'employeur d'Ottawa retient le RPC, l'AE à 1,63 %, aucun RQAP, l'impôt fédéral sans abattement et l'impôt de l'Ontario. La T1 d'un résident du Québec (5005-R) applique l'abattement de 16,5 %, le RC381 pour le RPC (mêmes crédit et déduction que l'annexe 8 de l'Ontario avec un seul employeur), l'annexe 10 (RQAP à payer sur un emploi hors Québec, ligne 31210, et trop-payé d'AE au taux du Québec, ligne 45000, réduit de ce RQAP que l'ARC transfère à Revenu Québec) et le transfert d'au plus 45 % de l'impôt retenu (ligne 43800, contrepartie à la ligne 454 de la TP-1). Sur l'année, l'impôt, l'AE et le RQAP sont ceux d'un résident de Gatineau (à 85 000 $, AE et RQAP 1 261,20 $ des deux façons) ; le RPC remplace le RRQ sans rattrapage. Aucun employeur ne retient d'office l'impôt du Québec (lettre de Revenu Québec de 2016, paye de la fonction publique) ; la paye fédérale offre une retenue supplémentaire (TD1, TP-1015.3).
- **Trésorerie du navetteur**, ordre de grandeur dérivé des relevés du CDRP et des cas de la phase 1 : remboursement fédéral de 59 $ à 3 589 $ ; solde du Québec de 30 $ à 30 000 $, 1 557 $ à 55 000 $, 3 430 $ à 85 000 $, 5 716 $ à 125 000 $ et 11 350 $ à 250 000 $. Les acomptes du Québec (seuil de 1 800 $ en 2026 et en 2025 ou 2024, échéances des 15 mars, juin, septembre et décembre) sont dus dès 85 000 $ dans une situation établie ; jamais d'acompte fédéral (seuil de 1 800 $ d'un résident du Québec). La première année, aucun acompte, tout le solde au 30 avril 2027. Le budget fédéral de 2026 propose des seuils de 4 500 $ et 7 500 $ à partir de 2028 seulement.
- **Cas inverse** : il se calcule. L'employeur de Gatineau retient le RRQ, l'AE à 1,30 %, le RQAP, l'impôt fédéral avec abattement et l'impôt du Québec (l'« indicateur interprovincial » de la paye fédérale, sur demande seulement, n'est pas le défaut). La T1 de l'Ontario compte l'impôt du Québec retenu à la ligne 43700, le RC381 pour le RRQ (crédit sur la cotisation de base du RRQ, aucun remboursement du surcoût du RRQ sur le RPC) et le T2204, qui compte l'AE et le RQAP ensemble contre l'AE d'un résident hors Québec (à 85 000 $, 138,13 $ rendus) ; aucune TP-1. Seule sa retenue de l'impôt du Québec attend la TP-1015.F de Revenu Québec.
- **Niveaux** : interprétation 1 pour les taux, seuils, échéances et règles écrites telles quelles ; 2 pour les effets calculés sur les formulaires de 2025 ; 3 pour tout ce qui applique un formulaire de 2025 à 2026, pour le RPC du navetteur (lu a contrario), pour l'absence de TP-1 du cas inverse, et pour deux hypothèses proposées au mainteneur : le montant transféré (le plus petit de 45 % de l'impôt retenu, de l'excédent de l'impôt retenu sur l'impôt fédéral net après abattement et de l'impôt du Québec à payer) et quatre acomptes égaux du quart de l'impôt net du Québec.
- **Registre** : 16 sources de plus (44), toutes d'autorité A et en français : `cra-guide-5000-g-2025`, `cra-t1-annexe-10-quebec-2025`, `cra-rc381-2025`, `cra-t2204-2025`, `cra-t4001-2025`, `cra-province-emploi`, `cra-retenue-rpc`, `cra-ligne-43800`, `cra-acomptes-qui-paie`, `cra-acomptes-dates-limites`, `cra-acomptes-interets-penalites`, `finances-canada-budget-2026-mesures-fiscales`, `spac-paye-fonction-publique` et trois lettres d'interprétation de Revenu Québec (`revenu-quebec-interpretation-07-010276-001`, `-16-033642-001`, `-22-061558-001`), que les Publications du Québec servent et que l'outil capture. Aucune valeur citée n'est écrite : la tâche n'écrit pas de données.
- **Captures** : 32 de plus (95 en tout), dont trois pages de plus du T4127 (11, 24, 33). Revenu Québec refuse toujours l'outil (HTTP 403) : ses documents de toute la phase sont demandés au mainteneur en une fois, à la dernière section de la recherche (annexe R, LE-35, TP-1015.F, TP-1015.G, TP-1015.3, IN-105, TP-1026 pour le navetteur ; annexes A, C, D et P de la TP-1 de 2025 pour 2.6, 2.9 et 2.11), par `sidehub-cli task blocker`. Le mainteneur les a enregistrés le 2026-11-25 avec `--file` : 11 captures de plus (106 en tout), `2026-11-25-revenu-quebec-*`, et 11 sources de plus au registre (55 en tout), d'autorité A, sans citation encore. La LE-35 publiée est celle d'octobre 2026, pour l'année 2026 : sa source est `revenu-quebec-le35-2026`, sa capture garde l'identifiant `2026-11-25-revenu-quebec-le35-2025`.
- **Outil de capture, version 0.5.0** : option `--open-details`, qui ouvre chaque `<details>` fermé avant le texte et la capture d'écran (la page de l'ARC sur la province d'emploi, les pages des acomptes et la paye de la fonction publique cachaient leurs règles dans des sections repliées) ; refusée avec `--file`, `--flow` et sur un PDF ; `meta.json` dit `openDetails`. README de l'outil mis à jour. `pnpm --dir tools/capture test` : 66 tests (62 plus 4).
- `bash scripts/check.sh` : code 0 (999 tests unitaires, 91 d'architecture, 47 d'intégration).
- HardSlice : rien à l'épreuve (recherche, registre et outil Node) ; aucune entrée ajoutée au journal des frictions.

#### Ce qui change les tâches suivantes

- 2.2 écrit les valeurs de la section « Valeurs nouvelles » de la recherche dans de nouveaux sujets (`data/2026/federal/settlement.json`, `data/2026/quebec/settlement.json`, `data/2026/quebec/withholding.json`), sans toucher `TaxationReferenceTests`. Une date d'échéance n'est pas un nombre : 2.2 choisit le format (deux valeurs citées, mois et jour, ou un champ de date dans `data/README.md` et son lecteur). Tout le reste du navetteur et du cas inverse lit des valeurs déjà citées.
- Les documents de Revenu Québec de la liste sont capturés et au registre : 2.2 y lit d'abord l'annexe R, la LE-35, la TP-1015.F, la TP-1015.G, la TP-1015.3, l'IN-105 et la TP-1026, et fait passer à leur texte les règles d'interprétation 3 qu'ils couvrent ; 2.6, 2.9 et 2.11 lisent les annexes A, C, D et P. 2.2 et 2.3 attendent encore la décision du mainteneur sur les deux hypothèses (montant transféré, acomptes égaux), sauf si l'IN-105 et la TP-1026 les tranchent ; elles s'appliquent telles que proposées s'il les accepte.
- 2.3 : cas `gatineau-commuter-<revenu>` et `ottawa-commuter-<revenu>` aux cinq revenus, lignes nouvelles de la table de la recherche (`withholding.*`, `settlement.*`, `instalments.*`, `qpip.outside-quebec-premium`, `ei.overpayment`, `ei.net-overpayment`) ajoutées d'abord au README des cas, dix paies comme le parcours `cra-pdoc`. Le CDRP ne connaît pas la résidence : ses relevés d'un emploi en Ontario sont ceux des cas d'Ottawa, ceux d'un emploi au Québec ceux des cas de Gatineau ; le parcours étend `singleAdult` aux deux cas. Aucun oracle ne calcule les déclarations annuelles du navetteur : les lignes `settlement.*` ne se vérifient que par leur feuille.
- Le site (phase 4) pose la question du lieu de travail ainsi : l'établissement de l'employeur où l'on se présente, ou auquel on est rattaché en télétravail, « Ottawa (ou ailleurs en Ontario) » ou « Gatineau (ou ailleurs au Québec) ».
- La réponse proposée à la question ouverte 3 de la spec est dans la recherche : la spec ne change que par une décision du mainteneur.
- Quand l'ARC et Revenu Québec publieront les formulaires de 2026 (5005-R, annexe 10, RC381, T2204, TP-1 et son guide, annexe R), les recapturer et faire passer à leur texte les règles d'interprétation 3.

### 2.2 Données 2026 : le navetteur

- [x] Fait le 2026-11-25.

Contexte : les valeurs que la recherche de 2.1 a listées, pour le navetteur et le cas inverse. La tâche relève, cite et capture ; elle n'écrit aucun calcul.

À lire : `docs/research/navetteur.md`, `data/README.md`, `tools/capture/README.md`, `data/2026/`, `docs/architecture.md` (D3, D4).

Travail :
- Écrire chaque valeur de la liste de 2.1, au format de `data/README.md`, dans le fichier de son sujet : un fichier existant (avec la liste des valeurs pas encore lues de `TaxationReferenceTests`, voir plus haut) ou un nouveau sujet. Les retenues d'un employeur de l'Ontario suivent les formules du T4127, dont `data/2026/` a déjà les tranches, les taux et la plupart des montants : n'écrire que ce qui manque, chaque valeur citée.
- Compléter le registre, comme en 1.6. Recapturer sous un nouvel identifiant toute page de 2.1 dont la citation demande une autre zone.
- Une valeur qu'aucune source officielle ne donne reste « À confirmer », avec sa justification.

Critères d'acceptation : ceux de la tâche 1.6, pour ces valeurs ; le « Résultat » donne leur table (chemin, valeur, source, interprétation).

HardSlice à l'épreuve : comme 1.6. Noter si le format manque d'une forme (un plafond de transfert, un seuil d'acomptes sur deux années).

#### Résultat

- **Fichiers** : cinq nouveaux sujets et deux valeurs de plus dans un fichier existant, 40 valeurs citées en tout, au format de `data/README.md`, sans toucher au calcul :
  - `data/2026/federal/withholding.json`, `ontario/withholding.json` et `quebec/withholding.json` : `taxConstants`, la liste des constantes K (fédéral et Québec) et KP (Ontario) des formules de retenue, une par tranche, dans l'ordre des `$.brackets` du fichier `income-tax` de la même juridiction. Tout le reste des formules du T4127 (navetteur) et du TP-1015.F (cas inverse) était déjà cité : tranches, taux, montants personnels, crédit canadien pour emploi, cotisations, abattement, surtaxe, contribution-santé, réduction de l'Ontario, déduction pour travailleur. Les constantes, arrondies au dollar par l'ARC et Revenu Québec, ne se recalculent pas exactement des tranches (fédéral : 3 803,995 $ pour 3 804 $).
  - `data/2026/federal/settlement.json` : `quebecTaxTransfer.maximumShare`, `instalments { quebecResidentThreshold, otherResidentThreshold, dueDates[0..3] { month, day } }`, `eiOverpayment.minimumInsurableEarnings`.
  - `data/2026/quebec/settlement.json` : `instalments { threshold, dueDates[0..3] { month, day } }`, `balanceDueDate { month, day }` (le solde de l'année, payable l'année suivante), `qpipOutsideQuebec.minimumWorkIncome`.
  - `data/2026/federal/payroll.json` gagne `$.cpp.quebecTaxTreatment { deductionRate, secondEnhancementDeductedShare }` : la déduction des suppléments du RPC à la ligne 248 de la TP-1 (LE-35), rangée avec le RPC comme `$.qpp.federalTaxTreatment` l'est avec le RRQ. `TaxationReferenceTests` a désormais sa liste des valeurs pas encore lues (`NotYetRead`, chacune avec la tâche qui la lira, 2.4 pour ces deux-là) et un test qui vérifie que chacune est dans son fichier et qu'aucun côté ne la lit.
- **Registre et captures** : rien à ajouter. Les sources sont toutes au registre (55) depuis 2.1 et la réception des documents de Revenu Québec ; la page 34 du T4127 (tableau 8.1, constantes K et KP) était déjà capturée, et les documents de Revenu Québec le sont en entier : aucune recapture. 106 captures, inchangées.
- **Format** : une date n'est pas un nombre ; elle s'écrit en un groupe de deux valeurs citées, `{ month, day }`, le mois de 1 à 12 (`data/README.md`, conventions communes, qui disent aussi qu'une liste qui va avec les tranches d'un autre fichier a un élément par tranche). Un plafond de transfert est un taux (0,45) ; un seuil d'acomptes sur deux années est une seule valeur, la règle (l'année courante et l'une des deux précédentes) étant celle du calcul. Le format n'a manqué d'aucune autre forme.

Valeurs relevées :

| Chemin | Valeur | Source (capture) | Interprétation |
|---|---|---|---|
| `federal/withholding` `$.taxConstants[0..4]` | 0, 3 804, 10 241, 15 685, 26 024 | `cra-t4127-122e-edition` (`cra-t4127-2026-page-34`, tableau 8.1) | 1 |
| `ontario/withholding` `$.taxConstants[0..4]` | 0, 2 210, 4 376, 5 876, 8 076 | `cra-t4127-122e-edition` (`cra-t4127-2026-page-34`, tableau 8.1) | 1 |
| `quebec/withholding` `$.taxConstants[0..3]` | 0, 2 717, 8 151, 10 465 | `revenu-quebec-tp1015f-2026` (`revenu-quebec-tp1015f-2026`, partie 2.1.1, page 15) | 1 |
| `federal/settlement` `$.quebecTaxTransfer.maximumShare` | 0,45 | `cra-ligne-43800` (`cra-ligne-43800`) | 1 |
| `federal/settlement` `$.instalments.quebecResidentThreshold` | 1 800 | `cra-acomptes-qui-paie` (`cra-acomptes-qui-paie`) | 1 |
| `federal/settlement` `$.instalments.otherResidentThreshold` | 3 000 | `cra-acomptes-qui-paie` (`cra-acomptes-qui-paie`) | 1 |
| `federal/settlement` `$.instalments.dueDates[0..3]` (`month`, `day`) | 3 et 15, 6 et 15, 9 et 15, 12 et 15 | `cra-acomptes-dates-limites` (`cra-acomptes-dates-limites`) | 1 |
| `federal/settlement` `$.eiOverpayment.minimumInsurableEarnings` | 2 000 | `cra-guide-5000-g-2025` (`cra-guide-5000-g-2025-page-42`, ligne 31200) | 3 |
| `quebec/settlement` `$.instalments.threshold` | 1 800 | `revenu-quebec-tp1026-2026` (`revenu-quebec-tp1026-2026`, « Modalités », page 3) | 1 |
| `quebec/settlement` `$.instalments.dueDates[0..3]` (`month`, `day`) | 3 et 15, 6 et 15, 9 et 15, 12 et 15 | `revenu-quebec-tp1026-2026` (ligne 52, page 2) | 1 |
| `quebec/settlement` `$.balanceDueDate` (`month`, `day`) | 4 et 30 | `revenu-quebec-tp1-guide-2025` (`revenu-quebec-tp1-guide-2025`, « Date limite », page 8) | 3 |
| `quebec/settlement` `$.qpipOutsideQuebec.minimumWorkIncome` | 2 000 | `revenu-quebec-tp1-annexe-r-2025` (`revenu-quebec-tp1-annexe-r-2025`, en tête) | 3 |
| `federal/payroll` `$.cpp.quebecTaxTreatment.deductionRate` | 0,01 | `revenu-quebec-le35-2026` (`revenu-quebec-le35-2025`, lignes 22 et 70) | 2 |
| `federal/payroll` `$.cpp.quebecTaxTreatment.secondEnhancementDeductedShare` | 1 | `revenu-quebec-le35-2026` (`revenu-quebec-le35-2025`, lignes 78.1 et 79) | 2 |

- **Changements par rapport à la liste de 2.1** : le seuil et les échéances du Québec citent le TP-1026 de 2026 plutôt que le guide de la TP-1 de 2025 (niveau 1 sur un document de l'année) ; le seuil du RQAP cite l'annexe R de 2025 plutôt que la lettre de 2010 ; `balanceDueDate`, les constantes K et KP du T4127 et `cpp.quebecTaxTreatment` s'ajoutent, que la liste de 2.1 n'avait pas vus (la date du solde sert au périmètre de la trésorerie, point 3).
- **« À confirmer »** : aucune valeur n'est restée sans source officielle ; comme toute citation `captured`, les 40 s'affichent « À confirmer » jusqu'à la contre-vérification du mainteneur (P3). Les quatre interprétations 3 demandent sa revue : trois règles écrites pour 2025 appliquées à 2026 (seuil de 2 000 $ de l'AE, du RQAP, date du solde au 30 avril), faute du guide, de la TP-1 et de l'annexe R de 2026 ; les deux interprétations 2 combinent des lignes du LE-35 de 2026 pour un seul employeur.
- **Lecture des documents de Revenu Québec** (nouvelle section de [`../research/navetteur.md`](../research/navetteur.md), citations retrouvées mot pour mot par un script) : l'annexe R retranche du RQAP le trop-payé d'AE transféré par l'ARC (pas de double paiement) ; le LE-35 déduit les suppléments du RPC à la ligne 248 ; le TP-1015.F donne la retenue du Québec du cas inverse, et sans TP-1015.3 l'employeur ne tient compte que du montant personnel de base ; le TP-1015.G de 2026 écrit la règle de l'établissement (niveau 1 désormais) et ne dit rien d'une retenue de l'impôt du Québec par un employeur hors du Québec ; le TP-1026 tranche l'hypothèse des acomptes égaux (ligne 52, « divisé par 4 »). **Correction** : le TP-1026 ne compte pas le RQAP de l'annexe R dans les acomptes, qui sont le quart de l'impôt de la ligne 432 moins le transfert de la ligne 454 ; à 85 000 $, l'ordre de grandeur de 2.1 donne quatre acomptes de 823,02 $, et non environ 858 $.
- `bash scripts/check.sh` : code 0 (1 000 tests unitaires, 91 d'architecture, 47 d'intégration).
- HardSlice : rien à l'épreuve (des données JSON, leur README et un test) ; aucune entrée ajoutée au journal des frictions. Le format de `data/` est propre au dépôt : ce qu'il a demandé (une date en deux valeurs) est écrit ci-dessus et dans `data/README.md`.

#### Ce qui change les tâches suivantes

- 2.3 : les feuilles citent ces chemins. Le montant transféré à la ligne 43800 attend toujours la décision du mainteneur (aucun document de Revenu Québec ne le fixe) ; les acomptes égaux sont tranchés par le TP-1026. L'acompte du navetteur est le quart de l'impôt de la ligne 432 moins la ligne 454, sans le RQAP de la ligne 439, payé avec le solde au 30 avril 2027 (`$.balanceDueDate`) ; le seuil de 1 800 $ se compare à cet impôt net (niveau 3). La retenue du Québec du cas inverse suit le TP-1015.F (partie 2.1.1) avec E au seul montant personnel de base, sans TP-1015.3 (hypothèse proposée dans la recherche, à écrire dans chaque feuille), à dix paies. La TP-1 du navetteur déduit les suppléments du RPC à la ligne 248 (`$.cpp.quebecTaxTreatment`).
- 2.4 : lit `$.cpp.quebecTaxTreatment` de `federal/payroll.json` pour l'impôt du Québec du navetteur et retire ses deux chemins de `NotYetRead` dans `TaxationReferenceTests` ; une tâche qui ajoute une valeur à un des cinq fichiers l'y ajoute, avec la tâche qui la lira.
- 2.5 : traduit les cinq nouveaux sujets (`withholding` des trois juridictions, `settlement` fédéral et du Québec) dans le contrat de `Taxation` ; ils ne touchent pas `TaxationReferenceTests`. La traduction de `taxConstants` vérifie qu'il y a une constante par tranche du fichier `income-tax` de la même juridiction. Le crédit « 0,14 × E » du TP-1015.F est `$.nonRefundableCreditRate` de `quebec/income-tax.json`, la déduction pour travailleur `$.workerDeduction`, la déduction des suppléments du RRQ (`CSA`) les taux de `quebec/payroll.json`. Le diviseur des acomptes est le nombre de `dueDates` (quatre).
- Une tâche qui touche ces fichiers peut faire passer à un document de l'année deux groupes de citations d'interprétation 3 de la phase 1, sans changer leurs valeurs : les taux de `quebec/income-tax.json` (`$.brackets[*].rate`, le TP-1015.F de 2026 les écrit, page 5) et `$.qpp.quebecTaxTreatment` de `quebec/payroll.json` (le LE-35 de 2026, partie 1.4). 2.2 ne les a pas changées.

### 2.3 Cas de référence et oracles 2026 : le navetteur

- [x] Fait le 2026-11-25.

Contexte : la vérité contre laquelle le calcul du navetteur sera testé (D5), écrite à la main depuis les formulaires et les données de 2.2, puis confrontée aux oracles. Mêmes cinq revenus qu'en phase 1 (30 000 $, 55 000 $, 85 000 $, 125 000 $ et 250 000 $), pour lire l'écart avec les cas `gatineau-single-*` directement.

À lire : `docs/research/navetteur.md`, `data/reference-cases/README.md`, les feuilles de Gatineau, `tools/capture/README.md` et `tools/capture/flows/`, `docs/architecture.md` (D5).

Travail :
- Le lieu de travail d'abord (complément de D5) : `workplace` ne prend plus que `ottawa` ou `gatineau`, la ville de l'employeur. Retirer `remote` de `data/reference-cases/README.md` et de `ReferenceCases` (aucun cas ne l'utilise), avec le test de son refus.
- Les nouveaux identifiants de ligne dans la table du README : les lignes annuelles propres au navetteur (le RPC et l'AE d'un résident du Québec, le RQAP dû sur la TP-1, le transfert de la ligne 43800 et sa contrepartie) et au cas inverse (celles que 2.1 a établies), et les lignes de trésorerie (par exemple `withholding.*` pour les retenues de l'employeur, `settlement.*` pour le solde de chaque déclaration et les acomptes), avec la forme de leurs formulaires.
- Cinq cas `gatineau-commuter-<revenu>` (`workplace` à `ottawa`) et cinq cas `ottawa-commuter-<revenu>` (`workplace` à `gatineau`), ou l'identifiant que le README permet, et leurs feuilles, au format de 1.10 : chaque ligne avec son calcul, sa ligne de formulaire et ses chemins de `data/`. Les retenues suivent la fréquence de paie que 2.1 a fixée, écrite dans le foyer et la feuille, et les acomptes une situation établie depuis plusieurs années (décision du mainteneur).
- Le README dit quels cas une comparaison met en face : pour un même revenu, `workplace=ottawa` compare `ottawa-single-<revenu>` et `gatineau-commuter-<revenu>`, `workplace=gatineau` compare `ottawa-commuter-<revenu>` et `gatineau-single-<revenu>`, et sans lieu de travail les deux cas `single` comme en phase 1.
- Les oracles : étendre les parcours de `tools/capture/flows/` aux deux sens (le CDRP avec une province d'emploi de l'Ontario ou du Québec, et ce que 2.1 a retenu), avec leurs pages de test, puis relever chaque cas. Chaque écart de plus d'un dollar s'explique ; une erreur de feuille se corrige avant tout code, en le disant ; un écart inexpliqué arrête la tâche avec la table des écarts.

Critères d'acceptation :
- Dix cas et leurs feuilles, chaque ligne avec son formulaire et ses données ; chaque cas a au moins un relevé d'oracle capturé, et aucun écart de plus d'un dollar n'est sans explication.
- `remote` refusé par `ReferenceCases`.
- `git diff` sur les dix cas de la phase 1 vide.
- `pnpm --dir tools/capture test` et le check réussissent.

HardSlice à l'épreuve : rien (outillage et documents). Le dire dans le résumé.

#### Résultat

- **Lieu de travail** : `workplace` ne prend plus que `ottawa` ou `gatineau`, la ville de l'employeur, sa province d'emploi (`data/reference-cases/README.md`, `ReferenceCases`) ; `remote` est refusé (`Reports_a_workplace_other_than_the_city_of_the_employer`).
- **Dix cas et leurs feuilles** : `gatineau-commuter-<revenu>` (le navetteur, `workplace` `ottawa`) et `ottawa-commuter-<revenu>` (le cas inverse, `workplace` `gatineau`), aux cinq revenus de la phase 1, au format de 1.10, statut `captured`. Dix paies égales du 15 mars au 15 décembre, une situation établie, aucune retenue volontaire. Chaque feuille a, en plus des lignes annuelles, un tableau des retenues de chaque paie (T4127 option 1, TP-1015.F partie 2.1.1). Les lignes reprises telles quelles d'un cas `single` (l'impôt du Québec du navetteur, le revenu net et l'impôt sur le revenu imposable du cas inverse) le sont au cent, vérifiées par le générateur des feuilles.
- **Formulaires suivis** : le RC381 (pages 3 à 9) au lieu de l'annexe 8 ; l'annexe 10 (navetteur) et le T2204 (cas inverse) pour l'AE et le RQAP ; la TP-1 avec son annexe R (ligne 439) et le LE-35 (ligne 248) pour le navetteur ; la T1 jusqu'au solde (ligne 172 de la 5005-R, 167 de la 5006-R) ; le TP-1026 pour les acomptes du Québec. Captures ajoutées : pages 13, 22, 29, 30 et 32 du T4127, pages 3, 4 et 9 du RC381.
- **README** : 16 identifiants nouveaux (`ei.overpayment`, `ei.net-overpayment`, `federal.qpip-outside-quebec-amount`, `qpip.outside-quebec-premium`, `quebec.cpp-deduction`, `ontario.qpp-base-amount`, `withholding.federal-tax`, `withholding.ontario-tax`, `withholding.quebec-tax`, `settlement.federal.tax-withheld`, `settlement.federal.quebec-transfer`, `settlement.federal.balance`, `settlement.quebec.transfer`, `settlement.quebec.balance`, `instalments.federal.quarterly`, `instalments.quebec.quarterly`) ; deux colonnes de formulaire de plus, une par sorte de cas `commuter` ; les paires comparées selon le lieu de travail, et les totaux des cas `commuter`. Un solde négatif est un remboursement (`-29,76 $` dans la colonne du montant, au format du test).
- **Transfert de la ligne 43800** : décision du mainteneur du 2026-11-25, le plus petit de 45 % de l'impôt retenu, de l'excédent de l'impôt retenu sur l'impôt fédéral net après l'abattement, et de la ligne 450 de la TP-1 (RQAP compris). La ligne 432 n'aurait changé que le cas à 30 000 $.
- **Ce que donnent les cas** (`docs/research/navetteur.md`, « Les cas de référence ») : l'effet annuel du lieu de travail est celui du régime de pension, de −81,91 $ à −219,76 $ pour le navetteur contre `gatineau-single`, de +79,77 $ à +201,44 $ pour le cas inverse contre `ottawa-single`. La trésorerie change : le navetteur reçoit un remboursement fédéral (29,76 $ à 3 559,16 $), verse dès 85 000 $ quatre acomptes au Québec (823,02 $ à 2 783,64 $) et lui doit le RQAP de la ligne 439 au 30 avril (le solde, de 0,00 $ à 1 557,26 $) ; le cas inverse ne doit aucun acompte et reçoit un remboursement fédéral de 804,71 $ à 7 816,27 $.
- **Oracles** : deux relevés par cas, 20 captures du 2026-11-25. Le CDRP (parcours `cra-pdoc`, province d'emploi lue dans `workplace`) contrôle les retenues et les cotisations au cent près, à 0,10 $ au plus : il calcule en virgule flottante, et un demi-cent exact (0,0595 × 2 650,00 $ = 157,675 $) y est arrondi vers le bas, contre la règle du T4127 que suivent les feuilles. Le calculateur du ministère des Finances du Québec (navetteur) et TaxTips.ca (cas inverse) ne demandent pas le lieu de travail : ils calculent le cas `single` du côté de la résidence, et chaque écart de plus d'un dollar s'explique par la cotisation de base au RPC ou au RRQ, plus l'écart déjà expliqué du cas `single` (assurance médicaments, CIPFR affiché) ou l'arrondi au dollar. Aucun écart inexpliqué ; aucune erreur de feuille. Aucun oracle ne couvre `settlement.*` ni `instalments.*`.
- **`tools/capture`** : les parcours prenaient déjà la province d'emploi du lieu de travail ; aucun code ne change (version 0.5.0, celle des relevés). Tests ajoutés : `cra-pdoc` paie le navetteur en Ontario et le cas inverse au Québec, les deux calculateurs refusent le cas `commuter` qu'ils ne couvrent pas et saisissent l'autre comme le cas `single` du même revenu. `pnpm --dir tools/capture test` : 70 tests réussis. README du parcours à jour.
- `git diff` sur les dix cas de la phase 1 : vide. `bash scripts/check.sh` : code 0 (1 003 tests unitaires, 91 d'architecture, 47 d'intégration).
- HardSlice : rien à l'épreuve (outillage et documents) ; aucune entrée ajoutée au journal des frictions.

#### Ce qui change les tâches suivantes

- 2.4 : les lignes annuelles des dix cas sont celles des tableaux « Cotisations » à « Total » de leurs feuilles. Le navetteur reprend l'impôt du Québec de `gatineau-single` (le LE-35 déduit les mêmes suppléments que l'annexe U) ; son fédéral est celui d'un résident du Québec avec la base du RPC (ligne 30800), l'AE au taux du Québec (ligne 31200, annexe 10 ligne 24) et le RQAP à payer (ligne 31210). Le cas inverse a le fédéral et l'impôt de l'Ontario d'un résident de l'Ontario avec la base du RRQ (lignes 30800 et 58240) et l'AE hors Québec (T2204 ligne 16). Les totaux : voir le README. Les comparaisons d'oracle se lisent contre les cas `single` du côté de la résidence, selon leurs explications.
- 2.4 : les paires comparées par `GET /comparisons?workplace=` sont celles du README (`workplace=ottawa` : `ottawa-single` et `gatineau-commuter` ; `workplace=gatineau` : `ottawa-commuter` et `gatineau-single`).
- 2.5 : les lignes `withholding.*`, `settlement.*` et `instalments.*`, et le tableau des paies de chaque feuille (facteurs au cent, la moitié vers le haut). Comparé au CDRP, un écart de quelques cents vient de l'arrondi du CDRP, pas du calcul. Le transfert suit la décision ci-dessus ; les acomptes du Québec sont le quart de la ligne 432 moins la ligne 454 quand il dépasse 1 800 $.

### 2.4 Taxation et Comparison : l'impôt et les cotisations du navetteur

- [x] Fait le 2026-11-25.

Contexte : l'impôt annuel et les cotisations des dix cas de 2.3, le navetteur et le cas inverse (sans la trésorerie, qui est 2.5), et le lieu de travail dans le foyer et la comparaison.

À lire : comme 1.16, plus `docs/research/navetteur.md`, les cas et feuilles de 2.3, le code des modules `Taxation` et `Comparison`, et les entrées du journal des frictions sur le partage d'un calcul (1.15, 1.16) et le service du domaine (1.13).

Travail :
- Les tests d'abord : les lignes annuelles des dix cas de 2.3, au cent, et leurs comparaisons d'oracle à un dollar, sur le modèle de `GatineauIncomeTaxCasesTests`.
- Le calcul d'un résident du Québec qui cotise au RPC et à l'AE hors Québec : les cotisations de `FederalPayrollParameters` (réutilisées), le RQAP dû, le traitement des cotisations au RPC dans les deux impôts, et le reste que 2.1 a établi. Le calcul d'un résident de l'Ontario dont l'employeur est au Québec, de la même façon, selon 2.1. Ne pas copier une troisième fois l'impôt fédéral (`TaxOn`, `TaxOnQuebecResident`) : lui faire lire une forme commune des montants qu'il reprend des cotisations (la base, la déduction des suppléments, l'AE, le RQAP), et noter la forme choisie au journal des frictions.
- `Household` gagne le lieu de travail de son adulte : une énumération `Workplace` (`Ottawa`, `Gatineau`), la ville de l'établissement de l'employeur (complément de D5), et son absence. `HouseholdBudget` choisit le calcul de chaque côté selon le lieu de travail : sur le côté où l'adulte travaille, le calcul de la phase 1 ; de l'autre côté, celui du navetteur ou du cas inverse.
- `GET /comparisons?year=2026&income=85000&workplace=ottawa` : `workplace` facultatif, `ottawa` ou `gatineau`, validé (400 qui nomme le champ, `remote` compris). Décision du mainteneur : absent, chaque côté suppose un employeur de sa province, comme en phase 1, et la réponse le dit dans ses hypothèses (le nouvel arrivant qui n'a pas encore d'emploi).
- Les traductions des nouvelles valeurs dans le contrat de `Taxation`, construit au démarrage par `AddSingletonBuiltAtStart`, et leur retrait de la liste des valeurs pas encore lues ; les valeurs citées du navetteur et du cas inverse dans la confiance de leur poste. Chaque nouveau value object naît avec `hardslice-value-object --fields`, et la forme commune de l'impôt fédéral suit `add-aggregate` (« A computation that composes several value objects » : un value object que les calculs tiennent, ou une `static class` du domaine).

Critères d'acceptation : les lignes annuelles des dix cas de 2.3 exactes au cent et à un dollar de leurs oracles ; ces dix cas par HTTP, chacun en face du cas que le README de 2.3 lui associe ; les dix cas de la phase 1 toujours verts, par les tests et par HTTP sans `workplace` ; aucune valeur attendue changée ; le check réussit.

HardSlice à l'épreuve : un filtre facultatif et d'énumération dans la query générée par `--result computed` (entrée de 1.5, consigne d'`add-slice` sur un filtre facultatif) ; un value object de la phase 1 qui gagne un champ (`Household`) ; une troisième variante d'un calcul et la forme qui la partage, selon la consigne d'`add-aggregate` (entrées de 1.13 à 1.16).

#### Résultat

- **Les tests d'abord** : `GatineauCommuterCasesTests` et `OttawaCommuterCasesTests`, sur le modèle de `GatineauIncomeTaxCasesTests`, écrits avant le code. Les lignes annuelles des dix cas de 2.3 (cotisations, fédéral, Ontario ou Québec, totaux) sont exactes au cent ; chaque relevé d'oracle qui ne lit pas la trésorerie est à un dollar, ou son écart est celui que 2.3 explique (le calculateur ne demande pas le lieu de travail : l'écart se relit, à un dollar, contre le cas `single` de la résidence). `ReferenceCase` sait lire les cas `commuter` et écarte les lignes de trésorerie (`withholding.*`, `settlement.*`, `instalments.*`), qui sont 2.5.
- **La forme commune de l'impôt fédéral** (consigne d'`add-aggregate`, un value object que les calculs tiennent) : `FederalContributionAmounts`, les montants que la T1 reprend des cotisations (le régime, `PensionPlan`, et les étapes de la déduction des suppléments, de la base, de l'AE et du RQAP), chacun avec la ligne de son formulaire (annexe 8, RC381, annexe 10 ou T2204). Chaque résultat de cotisations construit les siens (`FederalAmounts`) ; `FederalIncomeTaxParameters` calcule une seule fois, pour une `Province` de résidence (ligne 76 ou 77 de la partie A), et `QuebecResidentFederalIncomeTax` tient un `FederalIncomeTax` et n'ajoute que l'abattement : la copie de 1.16 a disparu. De même pour l'impôt du Québec, `QuebecContributionAmounts` (la déduction de la ligne 248, de l'annexe U ou du LE-35, et le RQAP de la ligne 439), et pour l'impôt de l'Ontario, qui lit le régime des montants fédéraux (ligne 58240 du RRQ pour le cas inverse). Les anciennes signatures (`TaxOn(revenu, PayrollContributions)`...) délèguent à la nouvelle.
- **Le navetteur** : `QuebecCommuterPayrollParameters.ContributionsOn` reprend le RPC de `FederalPayrollParameters` et l'AE hors Québec, calcule l'AE au taux du Québec, le paiement en trop de l'annexe 10 (lignes 18 à 24), le RQAP à payer (ligne 31210, nul sous le revenu minimum de l'annexe R) et ce qu'il en reste à la ligne 439 une fois le trop-payé transféré ; `QuebecCommuterTaxesAndContributions` compte la ligne 439 avec les cotisations, non avec l'impôt, comme le README des cas. Le RPC est tracé sur le RC381 (page 5) ; sa déduction au Québec lit `$.cpp.quebecTaxTreatment`.
- **Le cas inverse** : `OntarioCommuterPayrollParameters.ContributionsOn` reprend le RRQ, l'AE au taux du Québec et le RQAP de `QuebecPayrollParameters`, et le T2204 (lignes 1 à 16) contre l'AE hors Québec ; `OntarioCommuterTaxesAndContributions`, l'impôt fédéral et l'impôt de l'Ontario d'un résident de l'Ontario. **Non appliqué** : la condition « plus de 1 $ » de la ligne 15 du T2204, que les feuilles notent : ce n'est pas une valeur citée, et aucun des cinq cas n'en est près (30 $ au moins). Une tâche qui la cite l'ajoute au domaine.
- **Le foyer et la comparaison** : `Household` gagne `Workplace` (`Ottawa`, `Gatineau`, énumération écrite à la main, refusée par `Enum.IsDefined`), facultatif ; `HouseholdBudget` prend le calcul de la phase 1 du côté où l'adulte travaille et celui du navetteur ou du cas inverse de l'autre, et donne au poste la confiance des valeurs citées des deux calculs utilisés. Sans lieu de travail, chaque côté suppose un employeur de sa province et `ComparisonResult` porte l'hypothèse `workplace.employer-on-each-side` (`Assumption`, généré par `hardslice-value-object`), dont le texte cite le nouvel arrivant qui n'a pas encore d'emploi.
- **`GET /comparisons?year=2026&income=85000&workplace=ottawa`** : `workplace` facultatif, `ottawa` ou `gatineau` exactement (`ComparisonNames`, les codes du contrat de `Comparison`) ; toute autre valeur, `remote`, `Ottawa` et une chaîne vide compris, donne un 400 qui nomme `workplace`. La réponse gagne `workplace` (le code, ou `null`) et `assumptions` (`id`, `text`). Par HTTP, les dix cas de 2.3 sont trouvés au cent, chacun en face du cas que le README lui associe, et les dix cas de la phase 1 sans `workplace`, inchangés.
- **Le contrat de `Taxation`** : `PayrollReference.QuebecCommuter` (les deux fichiers `payroll` et les deux fichiers `settlement`) et `OntarioCommuter` (les deux `payroll` et `federal/settlement`), traduits au démarrage dans `TaxationReference`, qui expose `QuebecCommuterValues` et `OntarioCommuterValues`. `TaxesAndContributionsYears` demande désormais les sept fichiers. Les deux chemins `$.cpp.quebecTaxTreatment.*` sont sortis de `NotYetRead`, qui garde, par préfixe, les valeurs de trésorerie des fichiers `settlement` pour 2.5 ; un test vérifie que chaque autre valeur des sept fichiers est lue par une situation au moins.
- Aucune valeur attendue changée ; `git diff` sur `data/` vide. `bash scripts/check.sh` : code 0 (1 160 tests unitaires, 91 d'architecture, 63 d'intégration).
- HardSlice : trois entrées ajoutées au journal des frictions (la forme commune de l'impôt fédéral, `FederalContributionAmounts` ; le filtre facultatif d'énumération resté une chaîne vérifiée contre ses codes ; le champ facultatif ajouté à `Household` et la liste ajoutée à `ComparisonResult`), et le statut de l'entrée de 1.16 mis à jour (la copie de l'impôt fédéral est retirée, les surcharges de `CppTaxTreatment` restent).

#### Ce qui change les tâches suivantes

- 2.5 : la trésorerie part de `QuebecCommuterContributions` et `OntarioCommuterContributions` (paiements en trop, RQAP de la ligne 439) et des impôts qu'ils donnent ; elle lit les valeurs des fichiers `settlement` que `NotYetRead` garde (`$.quebecTaxTransfer.`, `$.instalments.`, `$.balanceDueDate.`) et les en retire. `HouseholdBudget` choisit déjà la situation de chaque côté ; la section de trésorerie suit le même choix, absente sans `workplace` et du côté où l'adulte travaille. `TaxationFiles.AllFiles` donne les sept fichiers valides d'une année aux tests qui en remplacent un.
- 2.8 : chaque adulte a son `Workplace` ; le second adulte passe par la même forme commune (`FederalContributionAmounts`, `QuebecContributionAmounts`) sans nouvelle copie de l'impôt. L'hypothèse de l'employeur de chaque côté se dit par adulte. `HouseholdBudget` tient douze paramètres : l'entrée de 2.H sur sa forme reste ouverte et grandit avec chaque situation.
- Une tâche qui touche le RRQ ou le RQAP peut encore partager leur calcul avec celui du RPC et de l'AE (entrée de 1.15, toujours ouverte), sans changer aucun résultat.

### 2.5 Taxation et Comparison : la trésorerie du navetteur

- [x] Fait le 2026-11-25.

Contexte : la spec montre, à part de l'écart annuel, l'effet sur la trésorerie : retenues à la source, impôt dû au Québec, acomptes, transfert d'une partie de l'impôt retenu. Ce sont les lignes de trésorerie des cas de 2.3.

À lire : comme 2.4, plus le code de 2.4 et le T4127 (formules des retenues, captures de `data/captures/`).

Travail :
- Les tests d'abord : les lignes `withholding.*` et `settlement.*` (ou celles que 2.3 a fixées) des dix cas, au cent, et leurs comparaisons au CDRP à un dollar, selon les explications de 2.3.
- Le calcul des retenues d'un employeur de l'Ontario pour le navetteur et d'un employeur du Québec pour le cas inverse (formules du T4127, et celles du Québec que 2.1 a établies, à la fréquence de paie des cas) et du solde (chaque déclaration, le transfert, les acomptes), avec leur trace, dans le domaine de `Taxation`. Décision du mainteneur : une situation établie depuis plusieurs années, acomptes exigés quand les seuils le demandent, la première année dite dans une note ; aucune retenue volontaire, sauf si 2.1 a montré qu'un employeur retient d'office l'impôt de la province de résidence, alors en hypothèse écrite et dite par la réponse.
- La réponse de `GET /comparisons` gagne une section de trésorerie à part des postes (elle ne change pas ce qu'il reste par an), présente seulement quand un adulte travaille de l'autre côté de sa résidence, avec sa trace, ses sources et sa confiance (les mécanismes interprétés de 2.1 restent « À confirmer »). Une autre forme (une slice à part) se justifie dans le « Résultat » ; deux slices qui partagent le calcul passent par le contrat de `Comparison` (skill `add-slice`).

Critères d'acceptation : les lignes de trésorerie des dix cas exactes au cent ; la section servie par HTTP pour le navetteur et le cas inverse, absente pour les cas de la phase 1 ; aucune valeur attendue changée ; le check réussit.

HardSlice à l'épreuve : une partie de réponse qui n'est pas un poste ; un calcul de plus qui reprend les paramètres de l'impôt (les formules de paie) sans les copier.

#### Résultat

- **Les tests d'abord** : `GatineauCommuterCasesTests` et `OttawaCommuterCasesTests` gagnent trois théories, écrites avant le code : les lignes `withholding.*`, `settlement.*` et `instalments.*` des dix cas de 2.3, exactes au cent, dans l'ordre des cas ; chaque relevé du CDRP qui lit la trésorerie à un dollar, sur la trace des impôts suivie de celle de la trésorerie ; et le libellé de chaque étape, celui de sa ligne dans le README des cas.
- **Les retenues** (domaine de `Taxation`) : `PayWithholding`, service du domaine statique écrit à la main (D6), calcule paie par paie, dix paies égales comme les cas. `ByOntarioEmployer` suit l'option 1 du T4127 (C et C2 jusqu'à leur maximum cumulé, l'AE sur la rémunération assurable qui reste, F5, A, K1, K2, K4, puis le facteur T2 de l'Ontario avec la surtaxe, la contribution-santé et la réduction) ; `ByQuebecEmployer`, le T4127 des employés du Québec (T1 après l'abattement) et la partie 2.1.1 du TP-1015.F (H, I, Y). Les paramètres (`OntarioEmployerWithholdingParameters`, `QuebecEmployerWithholdingParameters`, générés) tiennent ceux de la paie et de l'impôt tels quels ; `WithholdingBrackets` tient le `BracketSchedule` de l'impôt et les constantes de `withholding.json`, sans copier les tranches, et une règle refuse des tranches autres que celles de l'impôt de l'année. Le résultat, `PayrollWithholdings`, porte sa trace (`withholding.federal-tax`, `withholding.ontario-tax` ou `withholding.quebec-tax`).
- **Le solde** : `QuebecCommuterCashFlow` (l'impôt retenu de la ligne 43700, le transfert de la ligne 43800 et de la ligne 454 au plus petit de 45 % de l'impôt retenu, de ce qui dépasse l'impôt fédéral et de l'impôt du Québec, les acomptes et le solde de chaque déclaration, la date du solde du Québec) et `OntarioCommuterCashFlow` (la T1 qui rend l'impôt du Québec retenu et le paiement en trop du T2204, ses acomptes et son solde). `InstalmentSchedule` (le seuil et les échéances) donne chaque acompte, le quart de l'impôt net à payer quand il dépasse le seuil (1 800 $ pour un résident du Québec, 3 000 $ sinon, et 1 800 $ au Québec).
- **Décisions du mainteneur appliquées** : une situation établie, les acomptes exigés dès que le seuil le demande ; la première année dite dans une note (`cash-flow.first-year`), jamais calculée ; aucune retenue volontaire, dite aussi (`cash-flow.no-additional-withholding`, formulaires TD1 et TP-1015.3). 2.1 n'a montré aucun employeur qui retienne d'office l'impôt de la province de résidence : la note `cash-flow.interprovincial-indicator` du cas inverse dit seulement que l'indicateur interprovincial de Phénix se demande.
- **Le contrat de `Taxation`** : `WithholdingReference` traduit les trois fichiers `withholding.json` et les valeurs des fichiers `settlement` que la trésorerie lit (part du transfert, seuils, échéances, date du solde) en réutilisant les traductions de `IncomeTaxReference` et de `PayrollReference` ; `TaxationReference` expose `QuebecCommuterCashFlow`, `OntarioCommuterCashFlow`, leurs valeurs citées et `CommuterCashFlowYears`. `NotYetRead` a disparu : un test vérifie que chaque valeur des dix fichiers est lue par une situation ou une trésorerie au moins.
- **La section de trésorerie** : `CashFlow` (généré dans `Comparison`) tient le côté de résidence, la trace, la confiance des valeurs citées de la trésorerie, les échéances des acomptes, la date du solde du Québec et les notes (`cash-flow.pay-periods`, `cash-flow.no-additional-withholding`, `cash-flow.established-situation`, `cash-flow.first-year`, puis `cash-flow.quebec-tax-transfer` ou `cash-flow.interprovincial-indicator`). `ComparisonResult` la porte en dernier paramètre facultatif et la refuse sans lieu de travail ; `HouseholdBudget` la construit du côté du navetteur ou du cas inverse, et ce qu'il reste par an ne la lit pas. `ComparisonReference` ne couvre que les années qui ont aussi les trois fichiers de retenues.
- **`GET /comparisons`** : la réponse gagne `cashFlow` (`side`, `trace`, `confidence`, `sources`, `instalmentDueDates`, `balanceDueDate`, `notes`), à part des postes, servie pour `workplace=ottawa` (côté Gatineau) et `workplace=gatineau` (côté Ottawa), `null` sans `workplace`. Les dix cas par HTTP : la trésorerie au cent, ce qu'il reste inchangé ; les dix cas de la phase 1, `cashFlow` nul. La confiance est « À confirmer », comme toute valeur `captured`, et les mécanismes interprétés (interprétation 3) le restent après la contre-vérification, jusqu'à la revue du mainteneur (`Citation`). Une slice à part n'a pas été retenue : elle aurait recalculé les impôts ou les aurait partagés par le contrat pour une section que la tâche demande dans la même réponse.
- Aucune valeur attendue changée ; `git diff` sur `data/` vide. `bash scripts/check.sh` : code 0 (1 274 tests unitaires, 91 d'architecture, 74 d'intégration).
- HardSlice : trois entrées ajoutées au journal des frictions (la liste refusée par `--fields`, une troisième fois ; le service du domaine des retenues, `PayWithholding`, et les paramètres qui reprennent ceux de l'impôt ; la section de réponse qui n'est pas un poste).

#### Ce qui change les tâches suivantes

- 2.8 : chaque adulte d'un couple qui travaille de l'autre côté a sa trésorerie ; `CashFlow` est par foyer aujourd'hui (un côté, une trace) et devra dire l'adulte de chaque étape, ou devenir une liste. `HouseholdBudget` tient seize paramètres : l'entrée de 2.H sur sa forme reste ouverte.
- Une autre fréquence de paie que les dix paies des cas est un paramètre de `PayWithholding` (`payPeriods`) : seule la constante `HouseholdBudget.PayPeriods` la fixe, et la note `cash-flow.pay-periods` la dit.
- Les valeurs de trésorerie de 2027 demandent les trois fichiers `withholding.json` de l'année, sans quoi `ComparisonReference` ne couvre pas l'année (`CommuterCashFlowYears`).

### 2.6 Données 2026 : les couples

- [x] Fait le 2026-11-25.

Contexte : deux adultes mariés ou conjoints de fait, sans enfant, qui vivent ensemble toute l'année, chacun salarié de moins de 65 ans. Ce qui change pour eux par rapport à deux personnes seules : les montants pour conjoint, les transferts de crédits entre conjoints, les seuils familiaux, et la fin du montant pour personne vivant seule. La tâche relève, cite et capture ; elle n'écrit aucun calcul.

À lire : `data/README.md`, `tools/capture/README.md`, `data/2026/`, les feuilles de la phase 1, `docs/architecture.md` (D3, D4).

Travail :
- Relever pour 2026, avec `tools/capture` : au fédéral, le montant pour époux ou conjoint de fait et sa réduction selon le revenu net du conjoint, et ce qu'un salarié de ce profil peut transférer à son conjoint (annexe 2), ou la preuve qu'il n'a rien à transférer ; pour l'Ontario, le montant pour conjoint, le seuil familial du CIPFR (déjà dans `data/`), et tout ce que l'ON428 calcule sur le couple (réduction d'impôt, contribution-santé) ; pour le Québec, le transfert de la partie inutilisée des crédits non remboursables entre conjoints et tout ce que la TP-1 calcule sur le revenu familial.
- Sources à chercher en premier : le T4127 et la page d'indexation de 2026 de l'ARC, les formulaires de 2025 (T1, ON428, TP-1 et leurs guides) pour les règles, les paramètres de 2026 du ministère des Finances du Québec. Revenu Québec : voir plus haut.
- Écrire les valeurs et compléter le registre, comme en 1.6 ; la liste des valeurs pas encore lues de `TaxationReferenceTests` si l'une va dans un fichier existant.

Critères d'acceptation : ceux de la tâche 1.6, pour ces valeurs.

HardSlice à l'épreuve : comme 1.6.

#### Résultat

- **Valeurs** : quatre valeurs citées, dans deux fichiers existants, au format de `data/README.md`, sans toucher au calcul. Seuls les montants pour conjoint sont des nombres nouveaux ; tout le reste de ce que le couple change est une règle des formulaires, sans paramètre de plus, relevée plus bas avec sa capture.
  - `data/2026/federal/income-tax.json` gagne `$.spouseAmount { maximum, minimum }`, rangé après `$.basicPersonalAmount` : le montant de la ligne 30300 est le montant personnel de base du particulier (16 452 $, ramené en ligne droite à 14 829 $ entre les seuils `reductionStartsAbove` et `reductionEndsAt` de `$.basicPersonalAmount`, selon le revenu net du particulier et non celui du conjoint) moins le revenu net du conjoint (ligne 23600), jamais négatif. La page d'indexation publie ce maximum à part du montant personnel de base : il a sa citation à lui, même s'il a les mêmes valeurs.
  - `data/2026/ontario/income-tax.json` gagne `$.spouseAmount { baseAmount, maximum }`, rangé après `$.basicPersonalAmount` : le montant de la ligne 58120 est le moins élevé de `maximum` et de `baseAmount` moins le revenu net du conjoint, jamais négatif (lignes 11 à 13 de l'ON428).
- **Registre** : six sources de plus (61), toutes de l'ARC, autorité A, en français : `cra-td1on-ws-2026` (citée) et cinq formulaires qui servent de preuve sans valeur citée, comme les formulaires de 2025 de 1.9 : `cra-td1on-2026`, `cra-td1-2026`, `cra-t1-annexe-5-2025`, `cra-t1-annexe-2-2025`, `cra-on-s2-2025`. Le guide 5000-G de 2025 était déjà au registre.
- **Captures** (8 nouvelles, du 2026-11-25) : `2026-11-25-cra-td1on-ws-2026`, `2026-11-25-cra-td1on-2026`, `2026-11-25-cra-td1-2026`, `2026-11-25-cra-t1-annexe-5-2025`, `2026-11-25-cra-t1-annexe-2-2025`, `2026-11-25-cra-on-s2-2025`, et les pages 36 (ligne 30300) et 50 (ligne 32600) du guide 5000-G, `2026-11-25-cra-guide-5000-g-2025-page-36` et `-page-50` (même empreinte de fichier `1fb4ac9c...`). 142 captures en tout. Le montant fédéral cite la capture `2026-11-24-cra-indexation-2026` de 1.6. Les formulaires annuels de 2026 (annexes 2 et 5, ON428, ON(S2)) ne sont pas publiés : les TD1 et TD1ON de 2026 fixent déjà les montants et la règle de l'année, les formulaires de 2025 l'ordre des lignes.
- **Revenu Québec** : aucun document de plus à demander. Le transfert entre conjoints est dans la TP-1 et son guide de 2025, l'annexe B dans sa capture de la phase 1, et les annexes D et P, qui calculent sur le revenu familial, sont capturées depuis 2.1.

Valeurs relevées :

| Chemin | Valeur | Source (capture) | Interprétation |
|---|---|---|---|
| `federal/income-tax` `$.spouseAmount.maximum` | 16 452 | `cra-indexation-montants-2026` (`cra-indexation-2026`, ligne « Montant pour époux ou conjoint de fait (maximum) [...] 29 % ») | 1 |
| `federal/income-tax` `$.spouseAmount.minimum` | 14 829 | `cra-indexation-montants-2026` (`cra-indexation-2026`, ligne « Montant pour époux ou conjoint de fait (maximum) [...] 33 % ») | 1 |
| `ontario/income-tax` `$.spouseAmount.baseAmount` | 12 132 | `cra-td1on-ws-2026` (`cra-td1on-ws-2026`, section de la ligne 5, ligne 1) | 2 |
| `ontario/income-tax` `$.spouseAmount.maximum` | 11 029 | `cra-td1on-ws-2026` (`cra-td1on-ws-2026`, section de la ligne 5, ligne 3) | 1 |

- **L'interprétation 2** : la feuille TD1ON-WS n'écrit pas le montant de base en toutes lettres à côté de sa ligne ; il se déduit de l'intervalle qu'elle donne (« entre 1 103 $ et 12 132 $ » : 12 132 − 1 103 = 11 029, le plafond) et c'est la valeur qu'elle préremplit à la ligne 1 (« 12 132,00 »), comme la ligne 11 de l'ON428 de 2025 (11 905 $, plafond 10 823 $).
- **Ce que le couple change, règle par règle** (pour les feuilles de 2.7) :
  - **Fédéral, montant pour conjoint** (ligne 30300) : annexe 5 de 2025, lignes 1 à 5 (« Montant personnel de base de la ligne 30000 de votre déclaration », moins le « Revenu net de votre époux ou conjoint de fait de la ligne 23600 de sa déclaration », « si négatif, inscrivez « 0 » »), et la règle de 2026 du TD1 (ligne 7 : « la différence entre le montant de la ligne 1 [...] et le revenu net estimatif de votre époux ou conjoint de fait »). Un seul des deux le demande pour l'autre (annexe 5 ; guide 5000-G, page 36). Il vaut au crédit au taux `$.nonRefundableCreditRate`, pour un résident de l'Ontario comme du Québec (ligne 30300 de la 5006-R et de la 5005-R).
  - **Fédéral, transferts** (ligne 32600, annexe 2) : seuls se transfèrent le montant en raison de l'âge, le montant canadien pour aidant naturel pour enfants de moins de 18 ans, le montant pour revenu de pension, le montant pour personnes handicapées et les frais de scolarité de l'année (annexe 2 de 2025, lignes 1 à 5 ; guide, page 50 ; TD1 de 2026, ligne 11). Un salarié de moins de 65 ans sans autre revenu, sans déficience ni études, n'en a aucun : **rien à transférer**, la ligne 32600 est nulle. Le montant personnel de base, le RPC, l'AE et le montant canadien pour emploi ne se transfèrent pas.
  - **Ontario, transferts** (ligne 58640, annexe ON(S2)) : l'âge, le revenu de pension et les personnes handicapées seulement (ON(S2) de 2025, lignes 1 à 3 ; TD1ON de 2026, ligne 8) : **rien à transférer** non plus.
  - **Ontario, réduction d'impôt** : chaque conjoint demande sa réduction de base (300 $, `$.taxReduction.basicAmount`) sur son propre impôt ; seul celui qui a le revenu net le plus élevé demande les montants par enfant ou par personne à charge handicapée (ON428 de 2025, lignes 74 à 76, « seule la personne ayant le revenu net le plus élevé peut demander les montants aux lignes 75 et 76 »), que 2.9 relève. Sans enfant, le couple ne change rien à la réduction.
  - **Ontario, contribution-santé** : sur le revenu imposable de chacun (ON428 de 2025, ligne 89, grille de la ligne 1, « votre revenu imposable selon la ligne 26000 ») : rien de familial.
  - **Ontario, CIPFR** : chaque conjoint calcule son crédit (maximum 875 $), réduit de 5 % du plus élevé de l'excédent de son revenu net rajusté sur 32 500 $ et de l'excédent du revenu net familial rajusté (les deux conjoints) sur 65 000 $ (ON428-A de 2025, partie B, lignes 29 à 41). Les valeurs sont déjà dans `$.lowIncomeTaxCredit` (1.7) ; rien de plus.
  - **Québec, transfert de la partie inutilisée des crédits non remboursables** (ligne 431) : la ligne 413 de la TP-1 (impôt moins crédits non remboursables, ligne 401 moins ligne 406) et la ligne 430 (moins les crédits des lignes 414 à 424) peuvent être négatives ; ce négatif est la partie inutilisée, que le conjoint inscrit à la ligne 431 de sa déclaration (TP-1 de 2025, lignes 430 à 432 ; guide de 2025, ligne 431, pages 62 et 63 : « vous pouvez transférer ce montant à votre conjoint(e) au 31 décembre 2025 »), et celui qui la transfère inscrit 0 à la ligne 432. Aucun paramètre : la règle reprend les crédits et l'impôt déjà calculés. Le Québec n'a pas de montant pour conjoint.
  - **Québec, ce que la TP-1 calcule sur le revenu familial** (ligne 275 des deux conjoints) : la ligne 361 de l'annexe B (âge, personne vivant seule, revenus de retraite, réduits de 18,75 % de l'excédent du revenu familial) : nulle pour ce couple, qui ne vit pas seul (annexe B, ligne 20, « vous viviez seul(e) »), a moins de 65 ans et n'a pas de revenu de retraite ; les frais médicaux (ligne 381, sans objet) ; la prime d'assurance médicaments (ligne 447, annexe K), nulle par l'hypothèse des cas (régime collectif de l'employeur d'un des deux, 2.7) ; et des crédits remboursables : le crédit pour solidarité (annexe D) et la prime au travail (annexe P, colonnes « Vous » et « Votre conjoint(e) », revenu familial de la ligne 54), relevés par 2.11. **Fin du montant pour personne vivant seule** : `$.livingAloneAmount` ne s'applique plus, sans valeur de plus.
  - **Côté fédéral et Ontario**, les crédits remboursables qui dépendent du revenu familial (crédit pour la TPS/TVH, Allocation canadienne pour les travailleurs, Prestation Trillium) sont relevés par 2.10.
- **Les profils de 2.7, sur les seuils de 2026** (ordre de grandeur, que 2.7 refait au cent) : un second revenu de 12 000 $ a un revenu net d'environ 11 915 $ (moins le premier supplément du RPC ou du RRQ, 85 $). Le montant pour conjoint fédéral de l'adulte à 125 000 $ se réduit alors en partie (16 452 − 11 915 ≈ 4 537 $), celui de l'Ontario aussi, de peu (12 132 − 11 915 ≈ 217 $) ; au Québec, le second adulte a environ 2 653 $ de crédits (18 952 $ × 14 %) pour environ 1 567 $ d'impôt (14 % d'environ 11 195 $, après la déduction pour travailleur), soit environ 1 086 $ à transférer. Les 12 000 $ proposés exercent donc les deux règles : 2.7 peut les garder. À 0 $, le montant pour conjoint est entier (16 452 $ et 11 029 $) et tous les crédits du Québec du second adulte se transfèrent.
- **`TaxationReferenceTests`** : la liste des valeurs pas encore lues revient (`NotYetRead`, chacune avec la tâche qui la lira) avec les deux préfixes `$.spouseAmount.` (fédéral et Ontario, tâche 2.8), et un test vérifie que chacune est dans son fichier et qu'aucune situation ni trésorerie ne la lit. Le test de la traduction fédérale compare désormais aux valeurs que lisent les situations.
- **« À confirmer »** : aucune valeur n'est restée sans source officielle ; comme toute citation `captured`, les quatre s'affichent « À confirmer » jusqu'à la contre-vérification du mainteneur (P3). Aucune interprétation 3. Quand l'ARC publiera l'annexe 5 et l'ON428 de 2026, recapturer sous un nouvel identifiant et pointer vers eux les citations des montants de l'Ontario.
- **Contrôle** : chaque `quote` se trouve dans le `text.txt` de sa capture (test de la tâche 1.4). Les valeurs se recoupent : 16 452 $ et 14 829 $ sont aussi le montant personnel de base (même page, et ligne 1 du TD1 de 2026) ; 11 029 $ est la ligne 5 du TD1ON de 2026 (« Inscrivez 11 029 $ ») avec l'intervalle de 1 103 $ à 12 132 $ ; 10 823 $ × 1,019 = 11 028,64 $ et 11 905 $ × 1,019 = 12 131,20 $ (le taux d'indexation de l'Ontario du tableau 8.2 du T4127), arrondis par l'ARC à 11 029 $ et 12 132 $.
- `bash scripts/check.sh` : code 0 (1 275 tests unitaires, 91 d'architecture, 74 d'intégration).
- HardSlice : rien à l'épreuve (des données JSON et un test) ; aucune entrée ajoutée au journal des frictions. Le format de `data/` a suffi : un montant qui se réduit du revenu d'une autre personne est un groupe de deux valeurs citées, la règle étant celle du calcul.

#### Ce qui change les tâches suivantes

- 2.7 : les feuilles des couples suivent les règles ci-dessus, chacune avec sa ligne de formulaire : la ligne 30300 (annexe 5) et la ligne 58120 (ON428, lignes 11 à 13) chez l'adulte qui la demande, une ligne 32600 et une ligne 58640 nulles, la ligne 431 de la TP-1 des deux conjoints (le négatif de la ligne 430 de l'un, inscrit chez l'autre), la ligne 361 nulle. Les 12 000 $ du couple inégal exercent le montant pour conjoint en partie et le transfert du Québec : ils peuvent rester. Qui demande le montant pour conjoint (un seul des deux) et qui reçoit le transfert du Québec est une hypothèse à écrire dans chaque cas : l'adulte au revenu le plus élevé est le choix évident.
- 2.8 : traduit `$.spouseAmount` des deux fichiers dans le contrat de `Taxation` et retire ses deux préfixes de `NotYetRead` ; la réduction du montant fédéral selon le revenu du particulier reprend les seuils de `$.basicPersonalAmount`. Le transfert du Québec n'a pas de valeur citée : sa confiance est celle des crédits et de l'impôt qu'il reprend.
- 2.9 : la règle des montants par enfant de la réduction d'impôt de l'Ontario (seul le conjoint au revenu net le plus élevé les demande) est déjà dans la capture de l'ON428 de 2025 ; la feuille TD1ON-WS de 2026 (`2026-11-25-cra-td1on-ws-2026`) donne aussi le montant pour une personne à charge admissible de l'Ontario (ligne 6, mêmes 12 132 $ et 11 029 $) et le TD1 de 2026 (`2026-11-25-cra-td1-2026`) celui du fédéral (ligne 8).
- 2.10 et 2.11 : les crédits remboursables sur le revenu familial des couples (TPS/TVH, ACT, Trillium, solidarité, prime au travail) restent à relever par elles, comme prévu.

### 2.7 Cas de référence et oracles 2026 : les couples sans enfant

- [x] Fait le 2026-11-25.

Contexte : les cas des couples, des deux côtés, sur le modèle de 1.9 à 1.11 et de 2.3.

À lire : `data/reference-cases/README.md`, les feuilles de la phase 1 et de 2.3, `data/2026/`, `tools/capture/flows/`, `docs/architecture.md` (D5).

Travail :
- Le format d'abord : un identifiant de cas pour deux revenus (par exemple `<côté>-couple-<revenu1>-<revenu2>`), des lignes par adulte (un préfixe par adulte devant les identifiants existants, ou la forme que le README choisit) et des lignes du couple, dans le README et dans `ReferenceCases` avec ses tests.
- Quatre couples, chacun des deux côtés (huit cas), validés par le mainteneur : deux revenus égaux (55 000 $ et 55 000 $), un seul revenu (85 000 $ et 0 $), deux revenus inégaux dont le second est assez bas pour que le montant pour conjoint ne se réduise qu'en partie et que des crédits non remboursables du Québec restent à transférer (125 000 $ et 12 000 $ proposés : la tâche vérifie sur les seuils de 2026 que ce second revenu exerce les deux, et le choisit autrement en le disant sinon), et un couple dont un adulte travaille à Ottawa et l'autre à Gatineau (85 000 $ et 55 000 $), qui reprend le navetteur côté Gatineau et le cas inverse côté Ottawa. Les couples sans lieu de travail en commun mis à part, chaque adulte a un employeur de son côté.
- Les hypothèses du foyer, écrites dans chaque cas : l'adulte sans revenu d'emploi n'a pas de lieu de travail (`workplace` absent, ce que le format accepte alors seulement) ; au Québec, chaque adulte est couvert par l'assurance médicaments du régime collectif de l'employeur d'un des deux (celui de l'adulte qui travaille quand l'autre n'a pas de revenu), donc aucune cotisation à la ligne 447.
- Les feuilles et les fichiers de cas, puis les oracles : étendre les parcours aux couples (un relevé par adulte pour le CDRP, le couple entier pour Finances Québec, ce que permet TaxTips.ca), chaque écart de plus d'un dollar expliqué.

Critères d'acceptation : huit cas et leurs feuilles, chacun avec au moins un relevé d'oracle et aucun écart inexpliqué ; `git diff` sur les cas existants vide ; `pnpm --dir tools/capture test` et le check réussissent.

HardSlice à l'épreuve : rien (outillage et documents).

#### Résultat

- **Format** (`data/reference-cases/README.md`, section « Lignes d'un couple », et `ReferenceCases` avec ses tests) :
  - identifiant `<côté>-couple-<revenu1>-<revenu2>`, et `<côté>-commuter-couple-<revenu1>-<revenu2>` pour le couple dont un adulte travaille de l'autre côté ; l'adulte 1 est celui au revenu le plus élevé ;
  - `household.adults` tient deux adultes, `workplace` absent seulement pour un adulte sans revenu d'emploi (refusé sinon, et refusé quand il manque à un adulte qui en a un), `livesAlone` toujours `false` pour deux adultes ;
  - les lignes de chaque adulte portent le préfixe `adult-1.` ou `adult-2.` devant les identifiants existants ; les lignes du couple, sans préfixe, sont les trois `total.*`, chacune vérifiée comme la somme de la même ligne des deux adultes ; une ligne sans adulte, un `adult-3.` ou un préfixe dans un cas d'un adulte sont refusés ;
  - sept identifiants de plus, propres aux couples : `federal.spouse-amount`, `federal.spouse-transfer`, `ontario.spouse-amount`, `ontario.spouse-transfer`, `ontario.lift.family-adjusted-net-income`, `quebec.tax-before-transfer`, `quebec.spouse-transfer` ;
  - un relevé d'oracle d'un seul adulte d'un couple porte `adult` (1 ou 2), vérifié contre `flow.adult` du `meta.json` de sa capture.
- **Huit cas et leurs feuilles** (`data/reference-cases/2026/`, `docs/reference-cases/2026/`), `captured` par `agent` :

  | Cas | Impôts et cotisations du couple |
  |---|---|
  | `ottawa-couple-55000-55000` | 22 277,44 $ |
  | `ottawa-couple-85000-0` | 18 460,33 $ |
  | `ottawa-couple-125000-12000` | 34 876,78 $ |
  | `ottawa-commuter-couple-85000-55000` | 32 605,21 $ |
  | `gatineau-couple-55000-55000` | 25 615,80 $ |
  | `gatineau-couple-85000-0` | 20 363,79 $ |
  | `gatineau-couple-125000-12000` | 39 583,13 $ |
  | `gatineau-commuter-couple-85000-55000` | 37 528,45 $ |

- **Les 12 000 $ proposés sont gardés** : sur les seuils de 2026, le montant pour conjoint de l'adulte à 125 000 $ ne se réduit qu'en partie (4 537 $ au fédéral, 217 $ en Ontario, sur un revenu net du conjoint de 11 915 $), et l'adulte 2 de Gatineau a 1 085,98 $ de crédits du Québec inutilisés, transférés à l'adulte 1. À 85 000 $ et 0 $, les montants pour conjoint sont entiers (16 452 $ et 11 029 $) et le transfert du Québec vaut 2 653,28 $. À 55 000 $ et 55 000 $, aucun montant pour conjoint ni transfert, et le CIPFR de chaque adulte d'Ottawa se réduit sur le revenu familial (108 970 $, réduction de 2 198,50 $, crédit nul).
- **Hypothèses écrites dans chaque cas** : l'adulte 1 demande le montant pour conjoint et reçoit le transfert du Québec ; l'adulte sans revenu d'emploi n'a pas de lieu de travail et produit sa déclaration ; au Québec, chaque adulte est couvert par le régime collectif d'assurance médicaments de l'employeur d'un des deux (numéro 14 à la case 449 pour son propre régime, 16 pour celui du conjoint, guide de la TP-1, page 67), ligne 447 nulle. Les couples du navetteur et du cas inverse reprennent ligne à ligne `gatineau-commuter-85000` et `ottawa-commuter-55000`, dont le couple ne change ni l'impôt ni la trésorerie.
- **Deux points d'interprétation** :
  - le transfert du Québec : celui qui transfère reporte sa ligne 430 négative à la ligne 431 et inscrit 0 à la ligne 432, celui qui reçoit inscrit le même montant à sa ligne 431, que sa ligne 432 retranche (guide de la TP-1, ligne 431, pages 62 et 63) ;
  - la réduction d'impôt de l'Ontario d'un adulte sans impôt avant réduction est nulle : l'ON428 fait inscrire 0 à la ligne 80 quand la ligne 73 vaut 0. Les cas d'une personne seule n'ont jamais une ligne 73 nulle et ne changent pas ; TaxTips.ca, qui donne aussi 0, a révélé l'erreur de la première version des feuilles (600 $).
- **Oracles** (22 captures du 2026-11-25, 164 en tout) :
  - les parcours de `tools/capture` couvrent les couples : `--adult <n>` choisit l'adulte que `cra-pdoc` saisit, écrit dans `meta.flow.adult` et `amounts.json` ; `finances-quebec-revenu-disponible` saisit le couple entier ; `taxtips-ontario` saisit le conjoint (« N » à « Are you single? ») et relève ses colonnes, avec les montants pour conjoint et les transferts ;
  - un relevé du CDRP par adulte qui a un revenu d'emploi (14), un relevé de TaxTips.ca par couple d'Ottawa (4), un relevé de Finances Québec par couple de Gatineau (4) ;
  - outil 0.6.0, puis 0.6.1 : le parcours du Québec attendait un champ non vide, et le calculateur écrit un instant 0 dans chaque champ quand on choisit le nombre d'enfants d'un couple. Le premier relevé de `gatineau-couple-125000-12000` (tout à 0) a été supprimé avant tout commit et repris ; le parcours attend désormais un revenu disponible autre que 0, et la page de test reproduit la course.
- **Écarts de plus d'un dollar, tous expliqués** :
  - le CDRP retient au code de demande 1, sans le montant pour conjoint : l'écart sur l'impôt de l'adulte 1 qui le demande est exactement ce montant au taux du crédit (moins l'abattement du Québec à Gatineau ; en Ontario, plus la baisse de la surtaxe qu'il entraîne à 125 000 $), le reste étant l'écart du relevé de la personne seule de même revenu ;
  - Finances Québec compte la prime du régime public d'assurance médicaments des deux adultes (1 532 $), une hypothèse différente ;
  - TaxTips.ca affiche négatif le sous-total de l'impôt de l'Ontario d'un adulte aux crédits supérieurs à l'impôt, que l'ON428 ramène à 0 ;
  - les couples du navetteur et du cas inverse reprennent les écarts de 2.3 (le calculateur ignore le lieu de travail), plus l'arrondi au dollar.
- **Contrôle** : `git diff` sur les cas existants vide ; `pnpm --dir tools/capture test` : 82 tests réussis ; `bash scripts/check.sh` : code 0 (1 284 tests unitaires, 91 d'architecture, 74 d'intégration).
- HardSlice : rien à l'épreuve (outillage et documents) ; aucune entrée ajoutée au journal des frictions.

#### Ce qui change les tâches suivantes

- 2.8 : les tests reprennent les lignes préfixées des huit cas : chaque adulte se calcule comme en phase 1 et en 2.4, avec les sept lignes propres aux couples, et ses propres `total.*` ; les `total.*` sans préfixe sont leurs sommes. La trace par adulte peut garder ces préfixes. La réduction d'impôt de l'Ontario est nulle quand l'impôt avant réduction l'est (ON428, ligne 80), ce que le calcul de la phase 1 n'a jamais eu à faire. Le transfert du Québec suit l'interprétation ci-dessus (ligne 430 sans plancher, 431 et 432) ; l'adulte 1 demande le montant pour conjoint et reçoit le transfert.
- 2.9 et après : un cas d'un couple avec enfants garde le même format (préfixes, totaux du couple, `adult` sur un relevé d'un adulte) ; les parcours de Finances Québec et de TaxTips.ca saisissent déjà le second adulte, le nombre d'enfants restant à « Aucun enfant ».

### 2.8 Taxation et Comparison : les couples

- [x] Fait le 2026-11-25.

Contexte : l'impôt et les cotisations des couples de 2.7, et un foyer de deux adultes dans la comparaison.

À lire : comme 2.4, plus les cas et feuilles de 2.7 et le code de 2.4.

Travail :
- Les tests d'abord : toutes les lignes des huit cas, au cent, et leurs oracles à un dollar.
- Le calcul : chaque adulte comme en phase 1 et en 2.4, puis les montants pour conjoint et les transferts, le CIPFR familial, le transfert du Québec, sur le revenu de chacun et le revenu familial, avec leur trace par adulte et pour le couple.
- `Household` : un ou deux adultes, chacun avec son revenu et son lieu de travail. `HouseholdBudget` compose chaque adulte puis le couple.
- `GET /comparisons` : le second adulte dans la chaîne de requête, sous une forme que le site pourra garder dans son URL (spec, section 5), validée champ par champ (un second lieu de travail sans second revenu est un 400 qui le nomme). Justifier la forme choisie dans le « Résultat ».
- Les cas de personne seule et du navetteur toujours verts, par les tests et par HTTP.

Critères d'acceptation : les huit cas exacts au cent par les tests et par HTTP ; aucune valeur attendue changée ; le check réussit.

HardSlice à l'épreuve : une query `--result computed` aux paramètres facultatifs liés entre eux et leur validateur (entrée de 1.5) ; un value object qui tient une liste, né de `--fields` (égalité écrite à la main, exemple d'`add-aggregate`, entrée de 1.3) ; la croissance du service du domaine (entrée de 2.H sur `HouseholdBudget`).

#### Résultat

- **Les tests d'abord** : `CoupleCasesTests` (`tests/OttawaVsGatineau.Tests/Features/Comparison/`), écrit sur `ComparisonReference` des données réelles, prend chaque cas de 2.7 sur son côté : toutes ses lignes préfixées (`adult-1.*`, `adult-2.*`) et les `total.*` du couple, au cent, dans l'ordre du cas, avec leur formulaire et leur ligne ; la trésorerie de chaque adulte qui travaille de l'autre côté de sa résidence, au cent ; le libellé de chaque étape, celui du README des cas sans la mention « (couples) » ; et chaque relevé d'oracle à un dollar, ou expliqué comme 2.7 l'écrit : le CDRP au code de demande 1 (le relevé est à un dollar de la même ligne de l'adulte seul), la prime du régime public d'assurance médicaments du calculateur de Finances Québec (ligne 447 nulle), le sous-total négatif de l'ON428 que TaxTips.ca affiche sans son signe (à un dollar de la ligne 51 moins la ligne 52), et le lieu de travail que les calculateurs ne demandent pas (à un dollar du couple dont les deux adultes travaillent du côté du calculateur, le RPC lu pour le RRQ et l'inverse). `ReferenceCase` lit les adultes d'un cas (`AdultsOf`) et `Couples()`.
- **Le calcul** (domaine de `Taxation`) : chaque adulte se calcule comme en phase 1 et en 2.4, par son propre lieu de travail, avec ce que le couple change. Quatre value objects générés avec `--fields` : `FederalSpouseAmount` (`Base:BasicPersonalAmount` : 16 452 $ ramenés à 14 829 $ entre les seuils de `$.basicPersonalAmount` selon le revenu net du demandeur, moins le revenu net du conjoint, jamais négatif), `OntarioSpouseAmount` (`BaseAmount:Money,Maximum:Money` : le moins élevé du maximum et de 12 132 $ moins le revenu net du conjoint), `CoupleParameters` (l'année et ces deux montants ; l'adulte au revenu net le plus élevé, l'adulte 1 à égalité, demande le montant, l'autre a 0) et `CoupleTaxesAndContributions` (`First:ComputationTrace,Second:ComputationTrace` : la trace de chaque adulte sous son préfixe, puis les trois `total.*` du couple, sommes de ceux des adultes). `FederalIncomeTax` gagne la ligne 30300 (annexe 5) et la ligne 32600 nulle (annexe 2) ; `OntarioIncomeTax`, la ligne 58120, la ligne 58640 nulle (ON(S2)) et la partie B de l'ON428-A, dont `LowIncomeTaxCredit.ReductionFor(revenu, revenu familial)` réduit le CIPFR sur le plus grand des deux excédents ; `QuebecIncomeTax`, le montant pour personne vivant seule nul sans sa réduction, la ligne 430 sans plancher, la ligne 431 et la ligne 432 (`WithSpouseTransfers` : quand la ligne 430 de l'un est négative et celle de l'autre positive, le premier la reporte, l'autre en inscrit l'opposé). Chacun prend ces lignes par un paramètre facultatif : la trace d'un adulte seul ne change pas. La réduction d'impôt de l'Ontario était déjà nulle quand l'impôt avant réduction l'est (`Money.Min`).
- **`Household`** : un ou deux `Adult` (généré dans `Comparison`, `--fields EmploymentIncome:Money,Workplace:Workplace?`, revenu de 0 à 1 000 000 $, lieu de travail facultatif), l'adulte 1 d'abord ; son revenu d'emploi est celui des adultes, et son égalité, écrite à la main pour la liste. Le constructeur de la phase 1 reste et bâtit un foyer d'un adulte ; le lieu de travail est passé à `Adult`. `CashFlow` dit son adulte, 1 ou 2, et `ComparisonResult` tient une liste de trésoreries, une par adulte qui donne un lieu de travail, refusée pour un adulte qui n'en donne pas.
- **`HouseholdBudget`** compose chaque adulte puis le couple : à Ottawa, le revenu net de chaque adulte (ligne 23600) donne les montants pour conjoint et le revenu net familial rajusté, sur lesquels chacun calcule son impôt, comme le cas inverse s'il travaille à Gatineau ; à Gatineau, de même pour le montant fédéral, puis le transfert du Québec. La confiance du poste est celle des valeurs de la situation de chaque adulte et de celles du couple (les deux montants pour conjoint à Ottawa, le montant fédéral à Gatineau ; le transfert du Québec n'a pas de valeur citée et prend la confiance des crédits et de l'impôt qu'il reprend). Au Québec, les valeurs citées de la situation gardent celles du montant pour personne vivant seule, que le couple lit à zéro sans les lire : de mêmes sources, déjà « À confirmer », elles ne changent ni le niveau ni les sources du poste. Les hypothèses : `adult-<n>.workplace.employer-on-each-side` pour un adulte qui gagne un revenu d'emploi sans lieu de travail, et `couple.spouse-amount-and-transfer`. Le constructeur prend 19 paramètres (16 en 2.5).
- **Le contrat de `Taxation`** : `IncomeTaxReference.Couple` traduit `$.spouseAmount` des fichiers fédéral et de l'Ontario, avec les seuils de `$.basicPersonalAmount` ; `TaxationReference` expose `Couple`, `CoupleYears` (les années qui ont les deux fichiers), `OntarioCoupleValues` et `QuebecCoupleValues`. `NotYetRead` a disparu de `TaxationReferenceTests` : chaque valeur des dix fichiers est lue par une situation, une trésorerie ou un couple. `ComparisonReference` ne couvre que les années de `CoupleYears` aussi.
- **`GET /comparisons`** : le second adulte passe par deux paramètres plats et facultatifs, `secondIncome` et `secondWorkplace`, comme `income` et `workplace` du premier : `?year=2026&income=85000&workplace=ottawa&secondIncome=55000&secondWorkplace=gatineau`. Forme choisie : l'URL d'une personne seule reste la même ; chaque champ a son nom, que le 400 donne (`secondIncome` hors de 0 à 1 000 000 $ ou à plus de deux décimales, `secondWorkplace` hors des codes, et `secondWorkplace` sans `secondIncome`, « 'secondWorkplace' needs 'secondIncome' ») ; `[AsParameters]` lie ces scalaires sans liant à écrire ; le site garde le foyer dans une URL lisible et courte, sans crochets à encoder ni clés répétées dont l'ordre porterait le sens. Une liste (`adults[0].income=`, ou `income` répété) n'aurait servi que deux adultes au plus (spec, section 3), et aurait perdu le nom du champ dans le 400 d'une liaison ratée. `secondIncome=0` est un conjoint sans revenu d'emploi. La réponse remplace `workplace` par `adults` (`number`, `employmentIncome`, `workplace`) et `cashFlow` par `cashFlows`, une par adulte (`adult` en tête) ; le site n'existe pas encore, aucun client à garder.
- **Les huit cas exacts au cent, par les tests et par HTTP** : les totaux des cas (22 277,44 $, 18 460,33 $, 34 876,78 $ et 32 605,21 $ à Ottawa ; 25 615,80 $, 20 363,79 $, 39 583,13 $ et 37 528,45 $ à Gatineau), leurs traces ligne à ligne, et les deux trésoreries du couple dont l'adulte 1 travaille à Ottawa et l'adulte 2 à Gatineau (`adult-1.withholding.*` côté Gatineau, `adult-2.withholding.*` côté Ottawa). Les cas de personne seule et du navetteur restent verts, par les tests et par HTTP.
- Aucune valeur attendue changée ; `git diff` sur `data/` vide. `bash scripts/check.sh` : code 0 (1 404 tests unitaires, 91 d'architecture, 87 d'intégration).
- HardSlice : quatre entrées ajoutées au journal des frictions (le `using` qu'un champ d'un type d'un autre module ne génère pas, et le value object qui ne compile pas ; deux paramètres facultatifs liés d'une query `--result computed` ; la liste refusée par `--fields`, une quatrième fois, pour `Household` ; la croissance de `HouseholdBudget` à 19 paramètres).

#### Ce qui change les tâches suivantes

- 2.13 et 2.14 : une famille est un `Household` d'un ou deux adultes qui gagne ses enfants ; le calcul d'un adulte de couple reste celui de 2.8 (`CoupleParameters`, préfixes `adult-<n>.`). Les enfants iront dans la chaîne de requête sous une autre forme que les adultes, une liste d'âges que `[AsParameters]` ne lie pas seul : `secondIncome` et `secondWorkplace` restent tels quels.
- 2.14 et 2.15 : `HouseholdBudget` compose déjà deux chemins (un adulte, un couple) ; la garde et les prestations se calculent sur le revenu familial que le couple donne (la somme des lignes 23600). Les paramètres d'un côté grouperaient utilement les 19 paramètres du constructeur (entrée du journal).
- Le site (`web/`) lit `adults` et `cashFlows`, et garde dans son URL `income`, `workplace`, `secondIncome` et `secondWorkplace`.

### 2.9 Données 2026 : la garde des enfants et les montants d'impôt pour enfants

- [x] Fait le 2026-11-25.

Contexte : le poste « Garde des enfants » de la spec, pour les enfants de 0 à 5 ans : du côté d'Ottawa, le tarif plafonné des services de garde de l'Ontario, la déduction pour frais de garde et le crédit de l'Ontario pour frais de garde s'il s'applique ; du côté de Gatineau, la contribution réduite d'un service subventionné, ou la garde non subventionnée et son crédit d'impôt, et la déduction fédérale. Et ce que les enfants changent à l'impôt sans être de la garde, qu'aucune autre tâche ne relève : sans eux, les lignes d'impôt des familles de 2.13 ne se calculent pas. La tâche relève, cite et capture ; elle n'écrit aucun calcul.

À lire : `data/README.md`, `tools/capture/README.md`, `docs/product/spec.md` (section 3, le foyer et les postes), `docs/architecture.md` (D1, D3, D6 sur les années et les tarifs qui changent en cours d'année).

Travail :
- Relever pour 2026 : le tarif plafonné des services de garde agréés de l'Ontario (et ses périodes d'effet) ; la contribution réduite du Québec ; le coût d'une place non subventionnée de chaque côté, s'il faut l'estimer (un prix courant avec sa date de fin de validité, son autorité, et sa méthode écrite dans `docs/methods/` pour une estimation D) ; la déduction fédérale pour frais de garde (plafonds par enfant, qui la demande dans un couple) ; le crédit d'impôt du Québec pour frais de garde (taux selon le revenu familial, plafonds) ; tout crédit de l'Ontario pour frais de garde, s'il s'applique en 2026 (décision du mainteneur : il entrera dans le poste « Garde des enfants », comme celui du Québec).
- Relever aussi les montants d'impôt pour enfants de 2026, chacun pour un couple et pour un parent seul : au fédéral, le montant pour une personne à charge admissible (ligne 30400) et tout autre montant pour un enfant de moins de 18 ans ; pour l'Ontario, le montant pour une personne à charge admissible et la part de la réduction d'impôt de l'Ontario par enfant à charge (ON428), et ce que les enfants changent au CIPFR et à la contribution-santé ; pour le Québec, le supplément pour famille monoparentale du montant pour personne vivant seule (annexe B) et tout montant de la TP-1 pour un enfant mineur. Ces valeurs vont dans les fichiers de l'impôt existants (`federal/income-tax.json`, `ontario/income-tax.json`, `quebec/income-tax.json`) : les inscrire dans la liste des valeurs pas encore lues de `TaxationReferenceTests`, avec la tâche 2.14 qui les lira.
- Un tarif qui change en cours d'année porte sa période d'effet et se proratise au mois (D6) : le format de `data/` n'a pas encore de période d'effet. Si une valeur le demande, l'ajouter au format, au lecteur et à `data/README.md`, avec ses tests.
- Écrire les fichiers (par exemple `data/2026/ontario/childcare.json`, `data/2026/quebec/childcare.json`, `data/2026/federal/childcare.json`) et compléter le registre. Revenu Québec et le ministère de la Famille : voir plus haut si l'outil est refusé.

Critères d'acceptation : ceux de la tâche 1.6, pour ces valeurs ; chaque prix courant a sa date de fin de validité ; le « Résultat » donne la table des montants d'impôt pour enfants, et dit ceux qui n'existent pas d'un côté.

HardSlice à l'épreuve : comme 1.6. Noter si le format ou le catalogue empêchent d'écrire un tarif légitime.

#### Résultat

- **Fichiers** : trois nouveaux sujets et cinq valeurs de plus dans deux fichiers existants, 42 valeurs citées en tout, au format de `data/README.md`, sans toucher au calcul :
  - `data/2026/federal/childcare.json` : `childcareExpenseDeduction { annualLimitUnder7, earnedIncomeLimit { numerator, denominator } }`, la déduction de la ligne 21400 (article 63 de la Loi de l'impôt sur le revenu).
  - `data/2026/ontario/childcare.json` : `cwelccBaseFee.dailyMaximum`, le plafond des frais de base d'un programme inscrit au système pancanadien (Règl. de l'Ont. 137/15, art. 77.2), et `childcareTaxCredit.rates`, le barème du crédit ASGE de l'Ontario (cinq tranches, dont trois à taux qui baisse par paliers).
  - `data/2026/quebec/childcare.json` : `reducedContribution { dailyRate, maximumDaysPerYear }` et `childcareTaxCredit { expenseLimitUnder7, rates }` (huit tranches de revenu familial de 2026).
  - `data/2026/federal/income-tax.json` gagne `$.eligibleDependantAmount { maximum, minimum }` ; `data/2026/ontario/income-tax.json`, `$.eligibleDependantAmount { baseAmount, maximum }` et `$.taxReduction.dependantChildAmount`. `TaxationReferenceTests` retrouve sa liste `NotYetRead` (ces trois préfixes, tâche 2.14) et le test qui vérifie que chacun est dans son fichier et qu'aucune situation, trésorerie ni couple ne le lit.
- **Format** : deux formes de plus dans les conventions de `data/README.md` : une tranche dont le taux baisse par paliers (`{ upTo, rate, reductionPerStep, stepSize }`) et une fraction sans écriture décimale exacte (`{ numerator, denominator }`, les deux tiers du revenu gagné). **Aucune période d'effet n'est nécessaire en 2026** : le plafond de 22 $ de l'Ontario est en vigueur depuis le 1er janvier 2025 (Règl. de l'Ont. 488/24) sans modification depuis, et la contribution réduite du Québec, indexée au 1er janvier, vaut toute l'année civile. Le format et le lecteur restent tels quels ; la tâche 2.11, qui a deux jeux de montants sur juillet 2026 à juin 2027, ajoutera la période d'effet.
- **Registre** : six sources de plus (67), autorité A, en français : `justice-loi-impot-revenu-article-63`, `ontario-reglement-137-15`, `ontario-credit-impot-garde-enfants`, `quebec-tarifs-services-garde` (citées) et deux formulaires qui servent de preuve sans valeur citée, `cra-t778-2025` (qui demande la déduction) et `cra-on479-a-2025` (revenu familial rajusté, barème tranche par tranche qui recoupe celui de la page de l'Ontario). Les paramètres de 2026 de Finances Québec étaient déjà au registre.
- **Captures** (7 nouvelles, du 2026-11-25, 171 en tout) : `2026-11-25-justice-lir-article-63`, `2026-11-25-cra-t778-2025`, `2026-11-25-ontario-reglement-137-15`, `2026-11-25-ontario-credit-impot-garde-enfants`, `2026-11-25-cra-on479-a-2025`, `2026-11-25-quebec-tarifs-services-garde`, `2026-11-25-finances-quebec-parametres-2026-page-17`. Aucun document de Revenu Québec à demander : l'annexe C de 2025 et le guide de la TP-1 sont capturés depuis 2.1, et les paramètres de 2026 viennent de Finances Québec.

Valeurs de la garde :

| Chemin | Valeur | Source (capture) | Interprétation |
|---|---|---|---|
| `federal/childcare` `$.childcareExpenseDeduction.annualLimitUnder7` | 8 000 | `justice-loi-impot-revenu-article-63` (`2026-11-25-justice-lir-article-63`, par. 63(3)) | 1 |
| `federal/childcare` `$.childcareExpenseDeduction.earnedIncomeLimit` (`numerator`, `denominator`) | 2 et 3 | `justice-loi-impot-revenu-article-63` (al. 63(1)e)) | 1 |
| `ontario/childcare` `$.cwelccBaseFee.dailyMaximum` | 22 | `ontario-reglement-137-15` (`2026-11-25-ontario-reglement-137-15`, art. 77.2 (2)) | 1 |
| `ontario/childcare` `$.childcareTaxCredit.rates[0..4]` | 75 % jusqu'à 20 000 $ ; 75 % moins 2 points par 2 500 $ jusqu'à 40 000 $ ; 59 % moins 2 points par 5 000 $ jusqu'à 60 000 $ ; 51 % moins 2 points par 3 600 $ jusqu'à 150 000 $ ; 0 au-delà | `ontario-credit-impot-garde-enfants` (`2026-11-25-ontario-credit-impot-garde-enfants`) | 1 |
| `quebec/childcare` `$.reducedContribution.dailyRate` | 9,65 | `quebec-tarifs-services-garde` (`2026-11-25-quebec-tarifs-services-garde`) | 1 |
| `quebec/childcare` `$.reducedContribution.maximumDaysPerYear` | 261 | `quebec-tarifs-services-garde` (même capture) | 1 |
| `quebec/childcare` `$.childcareTaxCredit.expenseLimitUnder7` | 12 525 | `finances-quebec-parametres-imposition-2026` (`2026-11-24-finances-quebec-parametres-2026-page-14`) | 1 |
| `quebec/childcare` `$.childcareTaxCredit.rates[0..7]` | 78 % jusqu'à 25 305 $, 75 % jusqu'à 44 620 $, 74 %, 73 %, 72 %, 71 % jusqu'à 51 225 $, 70 % jusqu'à 122 290 $, 67 % au-delà | `finances-quebec-parametres-imposition-2026` (`2026-11-25-finances-quebec-parametres-2026-page-17`, tableau 5) | 1 |

- **Règles de la garde, pour 2.13 et 2.14** (chacune dans une capture) :
  - **Fédéral** : la déduction est la moins élevée des frais payés, de 8 000 $ par enfant de moins de 7 ans à la fin de l'année et des deux tiers du revenu gagné ; dans un couple, la personne au revenu net le moins élevé la demande (T778, page 1 ; par. 63(2)). Elle vaut des deux côtés et pour une place subventionnée aussi : la contribution réduite du Québec et les frais plafonnés de l'Ontario se déduisent (page de quebec.ca : « que celui-ci fréquente un service de garde subventionné ou un service de garde privé »). Elle baisse le revenu net, donc l'impôt, la contribution-santé de l'Ontario (sur le revenu imposable) et le CIPFR (sur le revenu net rajusté).
  - **Ontario** : un programme inscrit facture au plus 22 $ par jour pour un enfant jusqu'au dernier jour du mois de ses six ans (moins s'il facturait moins le 31 décembre 2024). Le crédit ASGE est le taux du barème, selon le revenu familial rajusté (revenu net des deux conjoints plus la déduction pour frais de garde, ON479-A, lignes 1 à 5), multiplié par la déduction de la ligne 21400 ; il entre dans le poste « Garde des enfants » (décision du mainteneur). Page de l'Ontario mise à jour le 27 janvier 2026, sans année qui la borne : niveau 1 pour 2026.
  - **Québec** : la contribution réduite de 9,65 $ par jour, pour 261 journées par enfant et par année au plus ; elle ne donne pas droit au crédit (guide de la TP-1 de 2025, ligne 455). Le crédit remboursable est le taux du barème, selon le revenu familial (ligne 275 des deux conjoints), multiplié par le moins élevé des frais payés et de 12 525 $ par enfant de moins de 7 ans ; les conjoints le partagent à leur gré (annexe C, ligne 96). Le Québec n'a pas de déduction pour frais de garde.
  - Seuls les plafonds des enfants de moins de 7 ans sont écrits : la garde de la v1 est celle des 0 à 5 ans (spec, section 3). Les plafonds des enfants de 7 à 16 ans (5 000 $ au fédéral, 6 305 $ au Québec) et des enfants handicapés restent dans leurs captures.
- **Le prix d'une place non subventionnée n'est pas une valeur de `data/`** : aucune source publique ne le donne : ni moyenne ni médiane du ministère de la Famille, de Finances Québec (son calculateur prend 40 $ par jour en exemple) ou de l'Ontario, et le CCPA ne relève que les places subventionnées. Décision du mainteneur du 2026-11-25 : une estimation D par relevé des tarifs affichés, et un arrêt sur un côté qui en a moins de cinq. Le relevé du 2026-11-25 :
  - **Gatineau** : 36 permis non subventionnés ; trois tarifs journaliers seulement se capturent (Garderie Ami Câlin, 54 $ de 23 mois à 5 ans et 64 $ pour un poupon ; Garderie Planète Kids, 50 $ et 52 $ ; Petite école Vision, 79,50 $ et 84 $, grille de 2026-2027 en PDF). Les autres sites ne publient pas de tarif, ou refusent l'outil de capture (Maison d'enfants Montessori, Le Petit Caneton). Moins de cinq : arrêt.
  - **Ottawa** : huit centres agréés affichent un prix, mais ce sont des écoles Montessori ou privées (Riverside, Leitrim, Glebe, Elmwood, Kanata Academy, Lycée Claudel, Fern Hill, The Imagination Station), aux frais annuels sur une année scolaire de 10 mois ou une année de 12 mois, sans tarif journalier ; leur sortie du système pancanadien repose souvent sur un annuaire privé (Montimo, qui se trompe sur au moins un centre) ou sur un prix au-dessus du plafond. Une médiane de ces frais ne décrit pas une place en garderie : aucune estimation n'est écrite non plus.
  - **Décision du mainteneur du 2026-11-25**, sur la recommandation de la tâche : à Gatineau, le foyer donne le tarif journalier de sa place non subventionnée (le calcul le reçoit en paramètre, comme le loyer de 2.10) ; à Ottawa, une place est au tarif plafonné de 22 $. La spec (section 3) le dit, et la décision est reprise dans « Avant de créer les tâches ».
  - Le format a aussi une limite pour une estimation D : une citation nomme une seule capture et y retrouve sa citation, alors qu'une médiane vient de plusieurs captures. Une estimation D faite d'un relevé demandera une forme (une source D par méthode, la capture de la valeur médiane, ou un champ qui liste les captures du relevé).
- **« À confirmer »** : aucune valeur sans source officielle ; comme toute citation `captured`, les 42 s’affichent « À confirmer » jusqu'à la contre-vérification du mainteneur (P3). Aucune interprétation 3 ; une seule interprétation 2 (`ontario` `$.eligibleDependantAmount.baseAmount`, déduite de l'intervalle de la TD1ON-WS, comme le montant pour conjoint de 2.6).
- `bash scripts/check.sh` : code 0 (1 405 tests unitaires, 91 d'architecture, 87 d'intégration).
- HardSlice : rien à l'épreuve (des données JSON, leur README et un test) ; aucune entrée ajoutée au journal des frictions. Le format de `data/` est propre au dépôt : ses deux formes nouvelles et sa limite pour une estimation D sont écrites ci-dessus.

Montants d'impôt pour enfants de 2026 :

| Montant | Parent seul | Couple | Chemin, valeur (source, capture, interprétation) |
|---|---|---|---|
| Fédéral, montant pour une personne à charge admissible (ligne 30400) | oui : un enfant, montant personnel de base moins le revenu net de l'enfant (TD1 de 2026, ligne 8) | **n'existe pas** (réservé à qui n'a pas de conjoint, TD1 de 2026, ligne 8) | `federal/income-tax` `$.eligibleDependantAmount.maximum` 16 452 et `.minimum` 14 829, ramené entre les seuils de `$.basicPersonalAmount` selon le revenu du parent (`cra-indexation-montants-2026`, `2026-11-24-cra-indexation-2026`, 1) |
| Fédéral, autre montant pour un enfant de moins de 18 ans | **n'existe pas** pour un enfant sans déficience : le montant canadien pour aidant naturel (2 740 $) exige une déficience, hors de la v1 ; le montant pour enfants a disparu | idem | aucun |
| Ontario, montant pour une personne à charge admissible (ligne 58160) | oui : le moins élevé de 11 029 $ et de 12 132 $ moins le revenu net de l'enfant | **n'existe pas** (même règle) | `ontario/income-tax` `$.eligibleDependantAmount.baseAmount` 12 132 (2) et `.maximum` 11 029 (1) (`cra-td1on-ws-2026`, `2026-11-25-cra-td1on-ws-2026`, ligne 6) |
| Ontario, réduction d'impôt par enfant à charge de moins de 19 ans (ON428, ligne 75) | oui : 554 $ par enfant, ajoutés aux 300 $ de base avant le facteur 2 | oui, demandée par le seul conjoint au revenu net le plus élevé (ON428 de 2025, lignes 74 à 76) | `ontario/income-tax` `$.taxReduction.dependantChildAmount` 554 (`cra-t4127-122e-edition`, `2026-11-24-cra-t4127-2026-page-23`, facteur Y, 1) |
| Ontario, CIPFR et contribution-santé | les enfants ne changent rien : le CIPFR se calcule sur le revenu net rajusté et le revenu familial des conjoints (ON428-A de 2025, lignes 24 à 38), la contribution-santé sur le revenu imposable (ON428, ligne 1 de la grille) ; seule la déduction pour frais de garde les baisse | idem | aucun |
| Québec, montant pour personne vivant seule (annexe B, ligne 20) | oui : un parent qui vit « uniquement avec une ou des personnes mineures » le garde | non (couple) | déjà `quebec/income-tax` `$.livingAloneAmount` |
| Québec, supplément pour famille monoparentale (annexe B, ligne 21) | **n'existe pas pour la v1** : il exige un enfant majeur aux études postsecondaires qui vit avec le parent, et se réduit de 1/12 par mois d'Allocation famille (guide de la TP-1 de 2025, ligne 361) ; un foyer aux enfants de 0 à 17 ans n'y a jamais droit (2 681 $ en 2026, paramètres de Finances Québec, page 13, non écrit) | non | aucun |
| Québec, montant pour un enfant mineur (annexe A, ligne 367) | seulement un enfant mineur aux études secondaires à la formation professionnelle ou postsecondaires (3 901 $ par session, paramètres de 2026, page 13, non écrit) : le foyer de la v1 ne dit pas les études d'un enfant | idem | aucun |

#### Ce qui change les tâches suivantes

- 2.13 : le cas « le même couple en garde non subventionnée » fixe à Gatineau le tarif journalier de ses deux places en hypothèse écrite, un tarif affiché par une garderie non subventionnée de Gatineau et capturé par la tâche (relevé de 2.9 : Garderie Ami Câlin, 54 $ de 23 mois à 5 ans et 64 $ pour un poupon, `https://www.amicalin.ca/tarif` ; Garderie Planète Kids, 50 $ et 52 $ ; Petite école Vision, 79,50 $ et 84 $) ; côté Ottawa, les deux places sont au plafond de 22 $, et le cas le dit. Les oracles du crédit du Québec reçoivent le même tarif.
- 2.14 : `Household` et `GET /comparisons` reçoivent ce tarif journalier par enfant, obligatoire pour un enfant en place non subventionnée et refusé sinon (un 400 qui nomme le champ) ; il ne sert que du côté de Gatineau. Sa confiance est celle d'une donnée du foyer : le poste dit, dans ses hypothèses, que le tarif vient du foyer, et ne prend la confiance que de ses valeurs citées.
- 2.13 : les feuilles des familles suivent les règles ci-dessus ; le nombre de jours facturés d'une place à 22 $ en Ontario n'est fixé par aucun texte (261 jours de semaine en 2026, ou les jours d'ouverture du centre) : c'est une hypothèse à écrire dans chaque cas. Au Québec, 261 journées au plus. Le parent seul de 55 000 $ a, des deux côtés, le montant pour une personne à charge admissible (fédéral, et Ontario à Ottawa) ; à Gatineau, le montant pour personne vivant seule, sans supplément pour famille monoparentale.
- 2.14 : traduit les trois sujets `childcare` dans le contrat de `Childcare` (ils ne touchent pas `TaxationReferenceTests`), lit `$.eligibleDependantAmount` (fédéral et Ontario) et `$.taxReduction.dependantChildAmount` et les retire de `NotYetRead`. Le taux de l'Ontario d'une tranche à paliers est `rate − reductionPerStep × ⌈(revenu − plancher) / stepSize⌉` (une partie de palier compte pour un palier, ce que vérifie le barème de l'ON479-A de 2025 : 73 % de 20 000 $ à 22 500 $) ; la limite des deux tiers est `numerator / denominator` du revenu gagné.
- 2.11 : ajoute la période d'effet au format, au lecteur et à `data/README.md`, que 2.9 n'a pas eu à ajouter.

### 2.10 Données 2026 : allocations et crédits remboursables, fédéral et Ontario

- [x] Fait le 2026-11-25.

Contexte : le poste « Allocations et crédits remboursables » côté fédéral (les deux côtés) et côté Ontario : l'Allocation canadienne pour enfants, le crédit pour la TPS/TVH, l'Allocation canadienne pour les travailleurs (et ses paramètres propres au Québec s'il en a), la Prestation ontarienne pour enfants, la Prestation Trillium de l'Ontario. D6 : les prestations versées de juillet N à juin N+1 se calculent sur le revenu de N, en supposant un revenu stable. La tâche relève, cite et capture ; elle n'écrit aucun calcul.

À lire : `data/README.md`, `tools/capture/README.md`, `docs/product/spec.md` (section 3), `docs/architecture.md` (D3, D6).

Travail :
- Relever les paramètres des prestations versées de juillet 2026 à juin 2027 et de l'Allocation canadienne pour les travailleurs de l'année 2026 : montants par enfant et par âge, seuils et taux de réduction selon le revenu familial net rajusté et le nombre d'enfants, montants pour adulte et pour enfant, composantes de la Prestation Trillium.
- Les composantes qui dépendent du loyer (la part impôts fonciers de la Prestation Trillium, et toute autre trouvée), alors que le loyer n'arrive qu'en phase 3. Décision du mainteneur : la tâche relève leurs paramètres ; les cas (2.12, 2.13) fixent un loyer annuel en hypothèse écrite dans le foyer ; le calcul reçoit le loyer en paramètre ; la comparaison ne sert ces composantes qu'avec le poste loyer de la phase 3, et d'ici là le poste le dit dans ses hypothèses.
- Toute bonification ou tout versement ponctuel annoncé pour la période (le crédit pour la TPS/TVH en particulier) : partir des paramètres que l'ARC publie pour juillet 2026, et vérifier les annonces du gouvernement fédéral de 2026 qui les changent.
- Sources : l'ARC (pages des prestations et leurs tableaux de calcul de 2026-2027, guide T4114), le ministère des Finances de l'Ontario.
- Écrire les fichiers (par exemple `data/2026/federal/benefits.json` et `data/2026/ontario/benefits.json`) et compléter le registre.

Critères d'acceptation : ceux de la tâche 1.6, pour ces valeurs ; le « Résultat » dit quelles composantes dépendent du loyer.

HardSlice à l'épreuve : comme 1.6.

#### Résultat

- **Fichiers** : deux nouveaux sujets, 53 valeurs citées, au format de `data/README.md`, sans toucher au calcul ni à `TaxationReferenceTests` (un nouveau sujet n'y entre pas) :
  - `data/2026/federal/benefits.json` (38 valeurs) : `canadaChildBenefit { maximumPerChildUnder6, maximumPerChild6To17, firstReductionThreshold, secondReductionThreshold, reductions[0..3] { firstRate, secondBaseAmount, secondRate } }` (un élément par nombre d'enfants : 1, 2, 3, puis 4 ou plus) ; `groceriesAndEssentialsBenefit { adultAmount, spouseAmount, childAmount, singleParentFirstChildAmount, singleSupplement { maximum, phaseInThreshold, phaseInRate }, reductionThreshold, reductionRate, oneTimeSupplement2027 { adultAmount, childAmount, singleSupplementMaximum, phaseInRate, reductionRate } }` (l'Allocation canadienne pour l'épicerie et les besoins essentiels, ACEBE, nouveau nom du crédit pour la TPS/TVH depuis juillet 2026) ; `canadaWorkersBenefit { workingIncomeThreshold, phaseInRate, single { maximum, reductionThreshold }, family { maximum, reductionThreshold }, reductionRate, secondEarnerExemption }` (l'ACT de base de 2026 hors Québec, Alberta et Nunavut).
  - `data/2026/ontario/benefits.json` (15 valeurs) : `ontarioChildBenefit { maximumPerChild, reductionThreshold, reductionRate }` ; `salesTaxCredit { amountPerPerson, singleReductionThreshold, familyReductionThreshold, reductionRate }` (le CTVO) ; `energyAndPropertyTaxCredit { rentOccupancyCostRate, energyComponentMaximum, propertyTaxComponent { occupancyCostRate, occupancyCostRateMaximum, baseAmount }, singleReductionThreshold, familyReductionThreshold, reductionRate }` (le CIOCEIF). Le CTVO et le CIOCEIF forment, avec le crédit du Nord, la Prestation Trillium.
- **Registre** : onze sources de plus (78), autorité A, en français : `cra-ace-combien-recevoir`, `cra-acebe-montants-versements`, `justice-loi-impot-revenu-article-122-7`, `cra-programmes-ontario`, `ontario-prestation-ontarienne-enfants`, `ontario-loi-2007-impots`, `cra-cioceif-feuille-seules-2026`, `cra-cioceif-feuille-couples-2026` (citées) et trois qui servent de preuve sans valeur citée : `cra-cioceif-feuille-monoparentale-2026` (un parent seul suit le seuil familial), `ontario-prestation-trillium` (maximums, composition et districts du Nord) et `cra-t1-annexe-6-quebec-2025` (l'ACT propre au Québec de 2025, plus bas). Les montants de l'ACT de 2026 citent la page d'indexation de 1.6, les taux de l'ACEBE et le supplément de 2027 le Budget de 2026 de 2.1.
- **Captures** (11 nouvelles, du 2026-11-25, 182 en tout) : `2026-11-25-cra-ace-combien-recevoir` et `2026-11-25-cra-programmes-ontario` (avec `--open-details`, les calculs par nombre d'enfants sont dans des sections repliées), `2026-11-25-cra-acebe-montants-versements`, `2026-11-25-justice-lir-article-122-7`, `2026-11-25-ontario-prestation-ontarienne-enfants`, `2026-11-25-ontario-prestation-trillium`, `2026-11-25-ontario-loi-2007-impots`, `2026-11-25-cra-cioceif-feuille-seules-2026`, `-couples-2026`, `-monoparentale-2026` et `2026-11-25-cra-t1-annexe-6-quebec-2025`. La Loi de 2007 sur les impôts est une seule page de Lois-en-ligne, trop longue pour une capture d'écran entière : elle est prise avec `--selector h1` (le texte reste celui de toute la page, 1,4 Mo).

Valeurs relevées (prestations versées de juillet 2026 à juin 2027 sur le revenu de 2025, sauf l'ACT, de l'année 2026) :

| Chemin | Valeur | Source (capture) | Interprétation |
|---|---|---|---|
| `federal` `$.canadaChildBenefit.maximumPerChildUnder6`, `.maximumPerChild6To17` | 8 157, 6 883 | `cra-ace-combien-recevoir` | 1 |
| `federal` `$.canadaChildBenefit.firstReductionThreshold`, `.secondReductionThreshold` | 38 237, 82 847 | `cra-ace-combien-recevoir` | 1 |
| `federal` `$.canadaChildBenefit.reductions[0..3].firstRate` | 0,07 ; 0,135 ; 0,19 ; 0,23 | `cra-ace-combien-recevoir` | 1 |
| `federal` `$.canadaChildBenefit.reductions[0..3].secondBaseAmount` | 3 123, 6 022, 8 476, 10 260 | `cra-ace-combien-recevoir` | 1 |
| `federal` `$.canadaChildBenefit.reductions[0..3].secondRate` | 0,032 ; 0,057 ; 0,08 ; 0,095 | `cra-ace-combien-recevoir` | 1 |
| `federal` `$.groceriesAndEssentialsBenefit.adultAmount`, `.spouseAmount`, `.childAmount`, `.singleParentFirstChildAmount` | 445, 445, 234, 445 | `cra-acebe-montants-versements` | 1 |
| `federal` `$.groceriesAndEssentialsBenefit.singleSupplement.maximum`, `.phaseInThreshold` | 234, 11 564 | `cra-acebe-montants-versements` | 1 |
| `federal` `$.groceriesAndEssentialsBenefit.singleSupplement.phaseInRate` | 0,02 | `finances-canada-budget-2026-mesures-fiscales` (`2026-11-24-finances-canada-budget-2026-mesures-fiscales`) | 1 |
| `federal` `$.groceriesAndEssentialsBenefit.reductionThreshold` | 46 432 | `cra-acebe-montants-versements` | 1 |
| `federal` `$.groceriesAndEssentialsBenefit.reductionRate` | 0,05 | `finances-canada-budget-2026-mesures-fiscales` | 1 |
| `federal` `$.groceriesAndEssentialsBenefit.oneTimeSupplement2027.adultAmount`, `.childAmount`, `.singleSupplementMaximum` | 223, 117, 117 | `finances-canada-budget-2026-mesures-fiscales` | 3 |
| `federal` `$.groceriesAndEssentialsBenefit.oneTimeSupplement2027.phaseInRate`, `.reductionRate` | 0,06 ; 0,15 | `finances-canada-budget-2026-mesures-fiscales` | 3 |
| `federal` `$.canadaWorkersBenefit.workingIncomeThreshold` | 3 000 | `cra-indexation-montants-2026` (`2026-11-24-cra-indexation-2026`) | 1 |
| `federal` `$.canadaWorkersBenefit.phaseInRate`, `.reductionRate` | 0,27 ; 0,15 | `justice-loi-impot-revenu-article-122-7` (par. 122.7(2)) | 1 |
| `federal` `$.canadaWorkersBenefit.single.maximum`, `.single.reductionThreshold` | 1 665, 27 392 | `cra-indexation-montants-2026` | 1 |
| `federal` `$.canadaWorkersBenefit.family.maximum`, `.family.reductionThreshold` | 2 869, 31 251 | `cra-indexation-montants-2026` | 1 |
| `federal` `$.canadaWorkersBenefit.secondEarnerExemption` | 16 714 | `cra-indexation-montants-2026` | 1 |
| `ontario` `$.ontarioChildBenefit.maximumPerChild` | 1 760 | `ontario-prestation-ontarienne-enfants` | 1 |
| `ontario` `$.ontarioChildBenefit.reductionThreshold` | 26 865 | `cra-programmes-ontario` | 1 |
| `ontario` `$.ontarioChildBenefit.reductionRate` | 0,08 | `ontario-loi-2007-impots` (art. 104 (5)) | 1 |
| `ontario` `$.salesTaxCredit.amountPerPerson` | 378 | `cra-programmes-ontario` | 1 |
| `ontario` `$.salesTaxCredit.singleReductionThreshold`, `.familyReductionThreshold`, `.reductionRate` | 29 047, 36 309, 0,04 | `cra-programmes-ontario` | 1 |
| `ontario` `$.energyAndPropertyTaxCredit.rentOccupancyCostRate`, `.energyComponentMaximum` | 0,2 ; 290 | `cra-cioceif-feuille-seules-2026` | 1 |
| `ontario` `$.energyAndPropertyTaxCredit.propertyTaxComponent.occupancyCostRate`, `.occupancyCostRateMaximum`, `.baseAmount` | 0,1 ; 944 ; 73 | `cra-cioceif-feuille-seules-2026` | 1 |
| `ontario` `$.energyAndPropertyTaxCredit.singleReductionThreshold`, `.reductionRate` | 29 047 ; 0,02 | `cra-cioceif-feuille-seules-2026` | 1 |
| `ontario` `$.energyAndPropertyTaxCredit.familyReductionThreshold` | 36 309 | `cra-cioceif-feuille-couples-2026` | 1 |

- **Règles, pour 2.12, 2.13 et 2.15** (chacune dans une capture) :
  - **ACE** : par enfant, le maximum de son âge ; moins le premier taux (selon le nombre d'enfants) sur la partie du revenu familial net rajusté entre 38 237 $ et 82 847 $, puis, au-delà, le montant fixe plus le second taux sur la partie au-dessus de 82 847 $. Le montant fixe est la réduction entière de la première tranche (0,07 × 44 610 = 3 122,70, arrondi par l'ARC à 3 123 $). La même ACE vaut à Ottawa et à Gatineau.
  - **ACEBE** : 445 $ par adulte et pour le conjoint, 234 $ par enfant de moins de 19 ans ; un parent seul reçoit 445 $ pour son premier enfant au lieu de 234 $, et le supplément pour personne seule entier (234 $) ; une personne seule sans enfants reçoit le supplément à 2 % de son revenu net au-delà de 11 564 $, jusqu'à 234 $ ; le total diminue de 5 % du revenu familial net rajusté au-delà de 46 432 $ (page de l'ARC et Budget de 2026, « selon les règles actuelles »). Maximums : 679 $ pour une personne seule (445 + 234), 890 $ pour un couple (2 × 445), comme l'ARC les écrit. Versée en quatre versements (juillet, octobre, janvier, avril).
  - **ACT de 2026, hors Québec** : 27 % du revenu de travail (du couple, pour une famille) au-delà de 3 000 $, jusqu'au maximum (1 665 $ seul, 2 869 $ famille : un couple ou un parent seul) ; moins 15 % du revenu net rajusté (familial) au-delà du seuil (27 392 $ ou 31 251 $) ; dans un couple, le conjoint au revenu de travail le moins élevé retranche de son revenu net rajusté le moins élevé de son revenu de travail et de 16 714 $ (par. 122.7(1.3)). Une seule allocation de base par famille. Elle s'annule vers 38 492 $ seul (27 392 + 1 665 / 0,15) et 50 378 $ en famille. Le supplément pour personnes handicapées est hors de la v1.
  - **POE** : 1 760 $ par enfant de moins de 18 ans, moins 8 % du revenu familial net rajusté au-delà de 26 865 $, quel que soit le nombre d'enfants (art. 104 (5) de la Loi de 2007 sur les impôts, seuil de base de 20 000 $ indexé). L'ARC la verse avec l'ACE, 146,66 $ par mois (1 760 / 12, tronqué au cent).
  - **CTVO** : 378 $ par adulte, pour le conjoint et par enfant ; moins 4 % du revenu net rajusté au-delà de 29 047 $ pour une personne seule sans enfants, du revenu familial net rajusté au-delà de 36 309 $ pour un parent seul ou un couple. Il ne dépend pas du loyer.
  - **CIOCEIF** (moins de 64 ans, logement ordinaire) : coût d'habitation = 20 % du loyer de 2025 (plus l'impôt foncier d'un propriétaire) ; composante énergie = le moins élevé du coût d'habitation et de 290 $ ; composante impôts fonciers = le moins élevé du coût d'habitation et de 73 $ plus le moins élevé de 10 % du coût d'habitation et de 944 $ ; la somme (au plus 1 307 $, le maximum de la page de l'Ontario) diminue de 2 % du revenu (net rajusté seul, familial net rajusté pour un couple ou un parent seul) au-delà de 29 047 $ ou de 36 309 $.
  - **Prestation Trillium** : CTVO plus CIOCEIF, versée chaque mois à partir de juillet 2026, ou en un versement unique en juillet si le total de l'année est de 500 $ ou moins (Règl. de l'Ont. 160/26, qui ne change que le moment du versement). Le crédit pour les coûts d'énergie dans le Nord de l'Ontario ne s'applique pas à Ottawa (districts d'Algoma à Timiskaming, page de l'Ontario) : aucune valeur.
- **Composantes qui dépendent du loyer** : seul le **CIOCEIF**, et ses **deux composantes** : la composante impôts fonciers (73 $ plus 10 % du coût d'habitation, plafonnés) et aussi la composante énergie, plafonnée au coût d'habitation (elle n'est entière qu'à partir d'un loyer annuel de 1 450 $, 290 / 0,20), toutes deux sur un coût d'habitation de 20 % du loyer, et nulles sans loyer ni impôt foncier. Aucune autre prestation fédérale ou de l'Ontario ne dépend du loyer (l'ACE, l'ACEBE, l'ACT, la POE et le CTVO ne demandent que le revenu et la famille). Selon la décision du mainteneur, 2.12 et 2.13 fixent un loyer annuel en hypothèse écrite du foyer, le calcul de 2.15 reçoit le loyer en paramètre, et la comparaison ne sert le CIOCEIF qu'avec le poste loyer de la phase 3, en le disant d'ici là dans ses hypothèses.
- **Annonces de 2026 qui changent la période** :
  - La hausse de 25 % pendant cinq ans de l'ACEBE à partir de juillet 2026 (note 4 de la page d'indexation) est déjà dans les montants de l'ARC (445 $ = 349 $ × 1,02 × 1,25).
  - Le versement unique de juin 2026 (50 % de l'ACEBE de 2025-2026) tombe avant la période : rien à relever.
  - **Le supplément unique de l'ACEBE de 2027** (Budget de 2026, 5 novembre 2026) tombe dans la période : la moitié des maximums de 2026-2027 (223 $ par adulte, 117 $ par enfant et pour le supplément pour célibataire), mis en œuvre à 6 % et éliminé à 15 %, « afin que ce supplément soit entièrement mis en œuvre et éliminé aux mêmes niveaux de revenu que selon les règles actuelles ». C'est une mesure proposée, pas encore adoptée, dont les seuils ne sont pas publiés : ses cinq valeurs ont l'interprétation 3 et restent « À confirmer » jusqu'à la revue du mainteneur. Les seuils se déduisent de la règle : la mise en œuvre finit au même revenu que celle du supplément pour célibataire (11 564 + 234 / 0,02 = 23 264 $, d'où un départ à 23 264 − 117 / 0,06 = 21 314 $), et l'élimination finit au même revenu que l'ACEBE de la famille, ce qui donne un seuil propre à chaque famille. Le montant du premier enfant d'un parent seul n'y est pas dit. 2.15 décide de servir ce supplément, ou non, selon son adoption.
  - Le Budget de 2026 change l'ACT à partir de 2027 (Allocation aux travailleurs pour bâtir le Canada) et les seuils des paiements forfaitaires : hors de l'année 2026. L'énoncé économique de l'automne 2026 de l'Ontario ne change ni la POE ni la Prestation Trillium.
- **L'ACT propre au Québec : non relevée, la tâche s'arrête sur elle.** L'ACT d'un résident du Québec a ses propres montants, seuils et taux (accord de reconfiguration, note 8 de la page d'indexation ; « Le montant de base maximal de l'ACT est différent pour les résidents du Québec » sur la page de l'ARC). Ceux de 2025 sont à l'annexe 6 du Québec (5005-S6 de 2025, capturée : 37,3 % au-delà de 2 400 $ jusqu'à 3 812,06 $ pour une personne seule, moins 20 % au-delà de 14 170,05 $, et trois autres situations), mais ceux de 2026 ne sont publiés nulle part : ni la page d'indexation (montants fédéraux seulement), ni les pages de l'ARC (année d'imposition 2025), ni les paramètres de 2026 de Finances Québec ne les donnent, et l'annexe 6 du Québec de 2026 ne paraîtra qu'avec la trousse de 2026, en janvier 2027. Le calculateur du revenu disponible de Finances Québec calcule pourtant une ACT de 2026 (832 $ pour la personne seule de Gatineau à 30 000 $, contre 699 $ en 2025, relevé de 1.11) : les paramètres existent, mais sans source à citer. Les montants de 2025 ne sont jamais indexés par un agent. **Décision du mainteneur du 2026-11-25**, sur la recommandation de la tâche : attendre l'annexe 6 du Québec de 2026 (janvier 2027) ; d'ici là, le côté Gatineau n'a pas d'ACT, et le poste le dit dans ses hypothèses.
- **Le supplément de l'ACEBE de 2027** : décision du mainteneur du même jour, sur la recommandation de la tâche : la comparaison ne le sert qu'une fois la mesure adoptée. Ses valeurs restent dans le fichier, en interprétation 3.
- **« À confirmer »** : hors l'ACT du Québec, aucune valeur n'est restée sans source officielle ; comme toute citation `captured`, les 53 s'affichent « À confirmer » jusqu'à la contre-vérification du mainteneur (P3), et les cinq interprétations 3 du supplément de 2027 demandent en plus sa revue.
- **Contrôle** : chaque `quote` se trouve dans le `text.txt` de sa capture (test de la tâche 1.4, et le générateur l'a vérifié avant d'écrire). Les valeurs se recoupent : les montants de l'ACE et le seuil de l'ACEBE sont aussi dans la page d'indexation (colonne 2026) ; 3 123, 6 022, 8 476 et 10 260 sont les taux de la première tranche multipliés par 44 610 $ ; 679 $ et 890 $ (pages de l'ARC) sont 445 + 234 et 2 × 445 ; 290 + 73 + 944 = 1 307 $, le maximum du CIOCEIF de la page de l'Ontario ; 1 760 / 12 = 146,67, que l'ARC tronque à 146,66 $.
- `bash scripts/check.sh` : code 0 (1 405 tests unitaires, 91 d'architecture, 87 d'intégration).
- HardSlice : rien à l'épreuve (des données JSON) ; aucune entrée ajoutée au journal des frictions. Le format de `data/` a suffi : une réduction qui dépend du nombre d'enfants est une liste d'un groupe par nombre d'enfants, et le plafond d'une composante par une autre valeur (le coût d'habitation) est une règle du calcul, sans valeur de plus.

#### Ce qui change les tâches suivantes

- 2.12 : les prestations des foyers sans enfant sont l'ACEBE, l'ACT et, à Ottawa, la Prestation Trillium (CTVO et CIOCEIF) ; à Gatineau, l'ACEBE et les prestations du Québec de 2.11, sans ACT (décision du 2026-11-25 : les cas de Gatineau n'ont pas de ligne d'ACT tant que ses paramètres de 2026 ne sont pas publiés, et la feuille le dit ; un oracle qui en calcule une, comme celui de Finances Québec, l'écarte avec cette explication). Le CIOCEIF demande un loyer annuel en hypothèse écrite dans chaque cas d'Ottawa, et un relevé d'oracle qui le calcule reçoit le même loyer. Le supplément de l'ACEBE de 2027 n'entre dans aucun cas tant qu'il n'est pas adopté.
- 2.13 : les familles ajoutent l'ACE (même calcul des deux côtés), la POE à Ottawa et, dans l'ACEBE, le montant pour enfant et le montant du premier enfant d'un parent seul ; le parent seul suit le seuil familial du CTVO et du CIOCEIF.
- 2.15 : traduit les deux sujets `benefits` dans le contrat de `Benefits` (ils ne touchent pas `TaxationReferenceTests`) ; `$.canadaChildBenefit.reductions` a quatre éléments (1, 2, 3, puis 4 enfants ou plus) ; le revenu de chaque prestation est celui de l'année de comparaison (D6), le revenu net des deux conjoints pour un revenu familial. Le loyer entre en paramètre du CIOCEIF seulement. À Gatineau, aucune ACT : le poste le dit dans ses hypothèses (paramètres du Québec de 2026 non publiés). Le supplément de l'ACEBE de 2027 n'est pas servi tant qu'il n'est pas adopté.
- Quand l'ARC publiera l'annexe 6 du Québec de 2026 (janvier 2027), une tâche de données relève l'ACT propre au Québec dans `federal/benefits.json` sous un groupe à part (par exemple `$.canadaWorkersBenefit.quebec`), avec sa capture, puis les cas de Gatineau gagnent leur ligne d'ACT (règle des cas qui gagnent des lignes). De même, quand le supplément de 2027 sera adopté, recapturer la loi et pointer ses citations vers elle.

### 2.11 Données 2026 : allocations et crédits remboursables, Québec

- [x] Fait le 2026-11-25, sans les montants de 2027 de l'Allocation famille, relevés au début de 2.13 (décision du mainteneur, voir « Résultat »).

Contexte : le même poste côté Gatineau : l'Allocation famille (avec le supplément pour l'achat de fournitures scolaires), le crédit d'impôt pour solidarité et la prime au travail. Les prestations fédérales sont dans 2.10. La tâche relève, cite et capture ; elle n'écrit aucun calcul.

À lire : comme 2.10, plus `data/2026/quebec/`.

Travail :
- Relever les paramètres de l'Allocation famille versée de juillet 2026 à juin 2027, du crédit d'impôt pour solidarité de la même période (ses composantes, ce que la composante logement demande à un locataire, et si elle dépend du montant du loyer ou seulement d'être locataire) et de la prime au travail de 2026 : montants, seuils, taux, selon la situation familiale.
- Une prestation indexée en janvier (l'Allocation famille, et toute autre trouvée) a deux jeux de montants sur juillet 2026 à juin 2027. Décision du mainteneur : relever les deux, chacun avec sa période d'effet (ajoutée au format par 2.9, ou par cette tâche de la même façon si 2.9 n'en a pas eu besoin), pour que le calcul les répartisse au mois (D6). Si les montants de 2027 ne sont pas publiés, ne jamais les indexer soi-même : s'arrêter pour ces valeurs avec `sidehub-cli task blocker`, en disant où et quand l'organisme les publie.
- Sources : Retraite Québec (Allocation famille), Revenu Québec (solidarité, prime au travail : téléchargement du mainteneur), les paramètres de 2026 et les dépenses fiscales du ministère des Finances du Québec (déjà au registre).
- Écrire `data/2026/quebec/benefits.json` (ou les sujets choisis) et compléter le registre.

Critères d'acceptation : ceux de la tâche 1.6, pour ces valeurs.

HardSlice à l'épreuve : comme 1.6.

#### Résultat

- **Fichier** : un nouveau sujet, `data/2026/quebec/benefits.json`, 38 valeurs citées, au format de `data/README.md`, sans toucher au calcul ni à `TaxationReferenceTests` (un nouveau sujet n'y entre pas) : `familyAllowance { reductionRate, periods[0] { effectiveFrom { year, month }, effectiveUntil { year, month }, maximumPerChild, minimumPerChild, singleParentMaximum, singleParentMinimum, singleParentReductionThreshold, coupleReductionThreshold } }` ; `schoolSuppliesSupplement { amount, minimumAge, maximumAge, ageDate { month, day } }` ; `solidarityCredit { qstComponent { baseAmount, spouseAmount, livingAloneAmount }, housingComponent { coupleAmount, singleOrSingleParentAmount, amountPerChild }, reductionThreshold, reductionRate, singleComponentReductionRate }` ; `workPremium { oneAdult { workIncomeExclusion, reductionThreshold, rateWithoutChild, rateWithChild, maximumWithoutChild, maximumWithChild }, couple { ...les mêmes }, reductionRate }`.
- **La période d'effet**, que 2.9 n'a pas eu à ajouter : une convention de plus dans `data/README.md`. Des montants qui changent en cours de période sont une liste `periods` d'un groupe par période d'effet, bornée par `effectiveFrom` et `effectiveUntil`, deux groupes `{ year, month }` de valeurs citées (premier et dernier mois inclus) ; les périodes se suivent dans l'ordre, sans trou ni chevauchement ; une valeur qui ne change pas (un taux) reste hors de la liste. Le lecteur (`ReferenceCatalog`) n'a pas à changer : la forme n'est faite que de groupes, de listes et de valeurs citées, comme les dates `{ month, day }`. Un contrôle de test, `EffectivePeriods` (tests unitaires, `Features/Sources/`, à côté de `CapturedCitations`), vérifie la forme dans tous les fichiers embarqués (`ReferenceDataTests`) ; ses huit tests (`EffectivePeriodsTests`) couvrent une borne absente, un mois hors de 1 à 12, une période qui finit avant de commencer, un trou, un chevauchement et une borne hors d'une liste `periods`. Le module qui traduira le fichier (2.15) vérifie que les périodes couvrent juillet 2026 à juin 2027.
- **Registre** : une source de plus (79), `retraite-quebec-mesure-allocation-famille`, autorité A, en français. Les paramètres de 2026 et les dépenses fiscales de Finances Québec, et l'annexe P de 2025 (téléchargée par le mainteneur en 2.1), étaient déjà au registre.
- **Captures** (8 nouvelles, du 2026-11-25, 190 en tout) : `2026-11-25-finances-quebec-parametres-2026-page-9`, `-page-15`, `-page-16` (le même PDF que les captures de 1.6 et 2.9, même empreinte), `2026-11-25-finances-quebec-depenses-fiscales-2025-page-109`, `-page-110`, `-page-171`, `-page-172` (même PDF que celles de 1.6) et `2026-11-25-retraite-quebec-mesure-allocation-famille`. Les pages 109 et 172 servent de preuve sans valeur citée (la composante logement et le montant minimal de l'Allocation famille). Aucun document de Revenu Québec à demander : les annexes D et P de 2025 et le guide de la TP-1 sont capturés depuis 2.1.

Valeurs relevées :

| Chemin | Valeur | Source (capture) | Interprétation |
|---|---|---|---|
| `$.familyAllowance.reductionRate` | 0,04 | `finances-quebec-depenses-fiscales-2025` (`...-page-171`, p. C.91) | 1 |
| `$.familyAllowance.periods[0].effectiveFrom` (`year`, `month`) | 2026, 1 | paramètres de 2026 (`...-parametres-2026-page-15`, en-tête des colonnes) ; Retraite Québec (« rajustés au coût de la vie chaque année en janvier ») | 1 |
| `$.familyAllowance.periods[0].effectiveUntil` (`year`, `month`) | 2026, 12 | Retraite Québec (même phrase) | 2 |
| `$.familyAllowance.periods[0].maximumPerChild`, `.minimumPerChild` | 3 068, 1 221 | `finances-quebec-parametres-imposition-2026` (`...-page-15`, tableau 3) | 1 |
| `$.familyAllowance.periods[0].singleParentMaximum`, `.singleParentMinimum` | 1 077, 430 | idem | 1 |
| `$.familyAllowance.periods[0].singleParentReductionThreshold`, `.coupleReductionThreshold` | 44 032, 60 398 | idem | 1 |
| `$.schoolSuppliesSupplement.amount` | 127 | `retraite-quebec-mesure-allocation-famille` (année scolaire 2026-2027 ; aussi au tableau 3) | 1 |
| `$.schoolSuppliesSupplement.minimumAge`, `.maximumAge`, `.ageDate` | 4, 16, 30 septembre | idem | 1 |
| `$.solidarityCredit.qstComponent.baseAmount`, `.spouseAmount`, `.livingAloneAmount` | 363, 363, 172 | paramètres de 2026 (`...-page-16`, tableau 4, colonne « De juillet 2026 à juin 2027 ») | 1 |
| `$.solidarityCredit.housingComponent.coupleAmount`, `.singleOrSingleParentAmount`, `.amountPerChild` | 906, 746, 158 | idem | 1 |
| `$.solidarityCredit.reductionThreshold` | 43 195 | idem | 1 |
| `$.solidarityCredit.reductionRate`, `.singleComponentReductionRate` | 0,06 ; 0,03 | dépenses fiscales (`...-page-110`, p. C.30) | 1 |
| `$.workPremium.oneAdult.workIncomeExclusion`, `.couple.workIncomeExclusion` | 2 400, 3 600 | paramètres de 2026 (`...-page-9`, section 3) | 1 |
| `$.workPremium.oneAdult.reductionThreshold`, `.couple.reductionThreshold` | 12 808, 19 828 | paramètres de 2026 (`...-page-15`, tableau 3) | 1 |
| `$.workPremium.oneAdult.rateWithoutChild`, `.rateWithChild` | 0,116 ; 0,30 | `revenu-quebec-tp1-annexe-p-2025` (ligne 74, sans conjoint) | 2 |
| `$.workPremium.couple.rateWithoutChild`, `.rateWithChild` | 0,116 ; 0,25 | idem (ligne 74, avec conjoint) | 2 |
| `$.workPremium.reductionRate` | 0,10 | idem (ligne 83) | 2 |
| `$.workPremium.oneAdult.maximumWithoutChild`, `.maximumWithChild` | 1 207,33 ; 3 122,40 | paramètres de 2026 (`...-page-15`, tableau 3) | 1 |
| `$.workPremium.couple.maximumWithoutChild`, `.maximumWithChild` | 1 882,45 ; 4 057,00 | idem | 1 |

- **Règles, pour 2.12, 2.13 et 2.15** (chacune dans une capture) :
  - **Allocation famille** : par enfant de moins de 18 ans, 3 068 $, plus 1 077 $ pour une famille monoparentale ; le total diminue de 4 % du revenu familial (ligne 275 des deux conjoints) au-delà de 60 398 $ pour un couple ou de 44 032 $ pour une famille monoparentale, sans descendre sous le total des minimums (1 221 $ par enfant, plus 430 $ pour une famille monoparentale). Retraite Québec la recalcule en juillet sur le revenu de l'année précédente et rajuste ses montants chaque janvier : sur juillet 2026 à juin 2027, juillet à décembre 2026 prennent les montants de 2026 (`periods[0]`) et janvier à juin 2027 ceux de 2027 (`periods[1]`, pas encore publiés, ci-dessous). Versée chaque mois ou chaque trimestre.
  - **Supplément pour l'achat de fournitures scolaires** : 127 $ par enfant de 4 à 16 ans au 30 septembre 2026, versé une fois en juillet 2026, quel que soit le revenu. Seul montant de l'année scolaire 2026-2027 : aucune période.
  - **Crédit d'impôt pour solidarité** (versé de juillet 2026 à juin 2027, sur la situation au 31 décembre 2025 et le revenu familial de 2025) : composante TVQ, 363 $ plus 363 $ pour le conjoint ou 172 $ pour une personne qui a vécu seule toute l'année (un parent qui n'habite qu'avec des enfants de moins de 18 ans compte comme vivant seul, annexe D, ligne 12) ; composante logement, 906 $ pour un couple ou 746 $ pour une personne seule ou une famille monoparentale, plus 158 $ par enfant pour qui le foyer reçoit l'Allocation famille en décembre 2025 ; le total diminue de 6 % du revenu familial au-delà de 43 195 $ (3 % pour un particulier qui n'a qu'une composante), sans descendre sous ce que la composante TVQ seule donnerait. Un seul des conjoints le demande. Indexé en juillet, il ne change pas sur la période : aucune période d'effet.
  - **La composante logement ne dépend pas du loyer** : elle demande seulement que le particulier ou son conjoint soit propriétaire, locataire ou sous-locataire, au 31 décembre 2025, d'un logement admissible qui est son lieu principal de résidence (dépenses fiscales, p. C.29 et C.30 ; annexe D, lignes 32 à 36 : le numéro de logement du relevé 31 pour un locataire, le matricule du compte de taxes pour un propriétaire). Le montant est le même pour un locataire et un propriétaire, quel que soit le loyer ; un HLM, un CHSLD public ou une chambre dans la résidence du locateur (sauf exceptions) ne sont pas des logements admissibles.
  - **Prime au travail de 2026** : revenu de travail (revenu d'emploi, annexe P, partie A) d'un adulte seul plafonné à 12 808 $, moins 2 400 $, multiplié par 11,6 % (30 % avec un enfant à charge désigné) ; pour un couple, revenu de travail des deux plafonné à 19 828 $, moins 3 600 $, multiplié par 11,6 % (25 % avec un enfant) ; moins 10 % du revenu familial au-delà du même seuil (12 808 $ ou 19 828 $) ; rien si le revenu de travail ne dépasse pas l'exclusion. Un des conjoints la demande, ou ils la partagent (annexe P, lignes 85 à 87). Elle s’annule à un revenu familial de 24 881,30 $ seul, 38 652,50 $ en couple sans enfants, 44 032 $ et 60 398 $ avec enfants, les seuils de l'Allocation famille (page 5 des paramètres). Les taux sont ceux de l'annexe P de 2025, la plus récente publiée : chaque maximum de 2026 des paramètres s'en déduit exactement (11,6 % × 10 408 = 1 207,33 ; 30 % × 10 408 = 3 122,40 ; 11,6 % × 16 228 = 1 882,45 ; 25 % × 16 228 = 4 057), d'où l'interprétation 2. La prime au travail adaptée et le supplément à la prime au travail (contraintes sévères à l'emploi, sortie de l'aide sociale) sont hors de la v1.
  - Hors de la v1 et non écrits : les suppléments pour enfant handicapé (241 $ par mois, SEHNSE 1 215 $ et 808 $), la composante des villages nordiques (2 134 $ et 461 $), le seuil de 26 190 $ qui limite l'affectation du crédit à une dette.
- **Annonces de 2026 qui changent la période** : aucune. Le Budget 2026-2027 du Québec (mars 2026) ne change ni l'Allocation famille, ni le crédit pour solidarité, ni la prime au travail (la bonification de la composante logement qu'il rappelle est déjà dans les montants) ; les paramètres de novembre 2025 donnent déjà le crédit pour solidarité de juillet 2026 à juin 2027.
- **Les montants de 2027 de l'Allocation famille : non relevés, la tâche s'arrête sur eux.** Les six montants et seuils de janvier à juin 2027 (`periods[1]`) ne sont publiés nulle part le 2026-11-25 : les paramètres de 2027 de Finances Québec (`AUTFR_RegimeImpot2027.pdf`, au même endroit que ceux de 2026, répondent 404 ; ceux de 2026 ont paru le 21 novembre 2025, dépôt légal de novembre) ni la page « Montants des prestations et données de base 2027 » de Retraite Québec (404, celle de 2026 existe). Retraite Québec ne publie les montants de l'année qu'en janvier, et l'avis annuel des familles à la mi-juin. Jamais indexés par un agent : `sidehub-cli task blocker`. **Décision du mainteneur du 2026-11-25**, sur la recommandation de la tâche : 2.11 est close sans eux, 2.12 avance, et 2.13 les relève avant ses cas.
- **La composante logement** : décision du mainteneur du même jour, sur la proposition de la tâche : la comparaison la sert dès 2.15, avec, dans chaque cas de Gatineau, l'hypothèse écrite d'un foyer locataire d'un logement admissible au 31 décembre 2025. La décision de 2.10 ne vise que les composantes qui dépendent du montant du loyer.
- **« À confirmer »** : aucune valeur sans source officielle ; comme toute citation `captured`, les 38 s'affichent « À confirmer » jusqu'à la contre-vérification du mainteneur (P3). Aucune interprétation 3 ; sept interprétations 2 (les deux bornes de fin de période et les cinq taux de la prime au travail lus dans l'annexe P de 2025).
- **Contrôle** : chaque `quote` se trouve dans le `text.txt` de sa capture (le générateur l'a vérifié avant d'écrire, puis `ReferenceDataTests`). Les valeurs se recoupent : les montants de l'Allocation famille et le supplément de 127 $ sont aussi aux tableaux C.16 à C.21 des dépenses fiscales (colonne 2026) ; les seuils de l'Allocation famille sont les seuils de sortie de la prime au travail (12 808 + 3 122,40 / 0,10 = 44 032 ; 19 828 + 4 057 / 0,10 = 60 398) ; chaque maximum de la prime se déduit de son taux, de son seuil et de son exclusion.
- **Outil de capture** : les pages des citoyens de Retraite Québec (montants selon le revenu familial, pages de l'Allocation famille, « Montants des prestations et données de base 2026 ») replient leur contenu dans des accordéons « Tout afficher » qui ne sont pas des `<details>` : `--open-details` ne les ouvre pas, et `text.txt` n'a que les titres. La page du programme, sans accordéon, a suffi ; un relevé futur qui en aurait besoin demandera d'étendre `--open-details`.
- `bash scripts/check.sh` : code 0 (1 414 tests unitaires, 91 d'architecture, 87 d'intégration).
- HardSlice : rien à l'épreuve (des données JSON, leur README et un contrôle de test) ; aucune entrée ajoutée au journal des frictions.

#### Ce qui change les tâches suivantes

- 2.12 : à Gatineau, les foyers sans enfant reçoivent le crédit pour solidarité (composantes TVQ et logement) et la prime au travail de 2026 ; sans enfant, l'Allocation famille et le supplément pour fournitures scolaires sont nuls. Le crédit pour solidarité se calcule sur le revenu de l'année de comparaison (D6). La composante logement entre dans chaque cas de Gatineau avec l'hypothèse écrite d'un foyer locataire d'un logement admissible au 31 décembre 2025, pas un loyer (décision du 2026-11-25) ; un oracle qui la calcule reçoit la même occupation.
- 2.13 : les familles de Gatineau ajoutent l'Allocation famille (répartie au mois, juillet à décembre 2026 sur `periods[0]` et janvier à juin 2027 sur `periods[1]`), le supplément pour fournitures scolaires pour un enfant de 4 à 16 ans au 30 septembre, le supplément de 158 $ par enfant du crédit pour solidarité et le taux de la prime au travail avec un enfant ; le parent seul suit les seuils de la famille monoparentale et le montant pour personne vivant seule du crédit pour solidarité.
- 2.13 commence par les montants de 2027 de l'Allocation famille (décision du 2026-11-25) : capturer les pages des paramètres de 2027 de Finances Québec qui les donnent et ajouter `periods[1]` (`effectiveFrom` 2027-01, `effectiveUntil` 2027-12) à `data/2026/quebec/benefits.json`, au même format que `periods[0]` ; s'ils ne sont toujours pas publiés, s'arrêter sur eux avec `sidehub-cli task blocker`, sans jamais les indexer.
- 2.15 : traduit `quebec/benefits` dans le contrat de `Benefits` ; sert la composante logement du crédit pour solidarité à un foyer locataire d'un logement admissible, et le dit dans les hypothèses du poste ; vérifie que `$.familyAllowance.periods` couvre juillet 2026 à juin 2027 et répartit chaque montant au mois sur sa période ; la prime au travail lit le revenu de travail (revenu d'emploi) et le revenu familial de l'année.

### 2.12 Cas de référence et oracles 2026 : prestations des foyers sans enfant

- [x] Fait le 2026-11-25.

Contexte : les personnes seules et les couples sans enfant touchent déjà des prestations (crédit pour la TPS/TVH, Allocation canadienne pour les travailleurs, Prestation Trillium, crédit pour solidarité, prime au travail) que les cas n'ont pas encore. Les relevés de Finances Québec de 1.11 les comptent peut-être déjà.

À lire : `data/reference-cases/README.md`, les cas et feuilles de la phase 1, de 2.3 et de 2.7, les données de 2.10 et 2.11, `tools/capture/flows/`.

Travail :
- Les identifiants des lignes des prestations dans la table du README (par exemple `benefits.*`), avec leur signe : un montant reçu, qui s'ajoute à ce qu'il reste.
- Ajouter ces lignes aux cas de personne seule (dix), du navetteur et du cas inverse (dix, 2.3) et des couples (huit, 2.7), et une partie à leurs feuilles, sans changer aucune ligne existante ; le loyer en hypothèse, comme la décision de 2.10 le demande.
- Chaque cas qui gagne des lignes repasse à `captured` par `agent`, à la date du jour, avec une note qui nomme les lignes ajoutées (règle de la phase 2, plus haut). L'écrire dans la section « Vérification » du README des cas.
- Les oracles des prestations : réutiliser les montants des relevés existants quand leur `amounts.json` les a, sinon relever les calculateurs (celui de Finances Québec, et un calculateur de prestations de l'ARC s'il couvre ces foyers), en étendant les parcours.

Critères d'acceptation : chaque cas sans enfant a ses lignes de prestations, chacune couverte par au moins une comparaison d'oracle ou par l'explication de son absence ; `git diff` sur les cas existants ne montre que des ajouts, et la `verification` de chaque cas qui en a gagné ; `pnpm --dir tools/capture test` et le check réussissent.

HardSlice à l'épreuve : rien (outillage et documents).

#### Résultat

- **Identifiants** : 28 identifiants `benefits.*` dans la table de `data/reference-cases/README.md`, avec leurs quatre colonnes de formulaire, et une section « Lignes des prestations » qui donne leur signe : chaque ligne `benefits.*` est un montant reçu, positif ou nul (une réduction se retranche dans le calcul de sa prestation), et ce qu'il reste au foyer est son revenu d'emploi moins `total.taxes-and-contributions`, plus `benefits.total`. Côté Ottawa : `benefits.adjusted-family-net-income`, `benefits.groceries.{base-amount, single-supplement, reduction, benefit}` (ACEBE), `benefits.workers.{working-income, adjusted-net-income, phase-in, reduction, benefit}` (ACT de base, annexe 6 hors du Québec), `benefits.ontario-sales-tax.{base-amount, reduction, credit}` (CTVO), `benefits.ontario-energy-property.{occupancy-cost, energy-component, property-tax-component, reduction, credit}` (CIOCEIF) et `benefits.total`, 19 lignes. Côté Gatineau : le revenu familial net rajusté et l'ACEBE, `benefits.quebec-family-income` (annexe P, ligne 54), `benefits.solidarity.{qst-component, housing-component, reduction, credit}`, `benefits.work-premium.{work-income, before-reduction, reduction, credit}` et `benefits.total`, 15 lignes. Les lignes suivent le côté de résidence : le cas inverse suit Ottawa, le navetteur Gatineau.
- **Couples** : les prestations sont celles du foyer, calculées sur le revenu des deux conjoints : leurs lignes `benefits.*` sont sans préfixe d'adulte, une fois par cas, comme les `total.*` du couple mais sans ligne par adulte (le total s'appelle donc `benefits.total`, pas `total.benefits`, que la règle des totaux d'un couple demanderait par adulte). `ReferenceCasesTests` l'accepte et refuse `adult-1.benefits.*`.
- **Cas** : 476 lignes ajoutées aux 28 cas sans enfant (14 d'Ottawa × 19, 14 de Gatineau × 15), deux formulaires par cas (`t1-schedule-6` et `oeptc-worksheet`, la feuille du CIOCEIF des personnes seules ou des couples, ou `tp1-schedule-d` et `tp1-schedule-p`), et une partie « Allocations et crédits remboursables » à chaque feuille : formulaires, hypothèses, tableau des lignes, relevés d'oracle et explication de chaque montant d'un oracle qu'aucune ligne ne reprend. `git diff` sur les cas ne montre que des ajouts, plus `verification.on` de chaque cas : chacun repasse à `captured` par `agent` le 2026-11-25, avec une `note` qui nomme les lignes ajoutées. La règle est écrite dans la section « Vérification » du README des cas.
- **Loyer** (décision de 2.10) : `household.annualRent`, un nouveau champ du foyer, 18 000,00 $ (1 500 $ par mois) dans les 28 cas, le même en 2025. C'est une hypothèse écrite du foyer, pas un loyer du marché (phase 3) : son coût d'habitation, 3 600 $, rend la composante énergie du CIOCEIF entière et laisse la composante impôts fonciers sous son plafond. Seul le CIOCEIF le lit ; `ReferenceCasesTests` refuse une ligne `benefits.ontario-energy-property.*` sans lui, et un loyer qui n'est pas au cent.
- **Montants** : seuls les revenus de 30 000 $ et de 55 000 $ d'une personne seule touchent des prestations. Ottawa, 30 000 $ (seul et cas inverse) : ACEBE 679,00 $, ACT 1 313,55 $, CTVO 350,48 $, CIOCEIF 709,24 $, total 3 052,27 $ ; 55 000 $ : ACEBE 276,35 $, CIOCEIF 214,24 $, total 490,59 $. Gatineau, 30 000 $ (seul et navetteur) : ACEBE 679,00 $, crédit pour solidarité 1 281,00 $, prime au travail nulle (1 207,33 $ moins 1 547,70 $), total 1 960,00 $ ; 55 000 $ : 276,35 $ et 690,60 $, total 966,95 $. Les couples et chaque revenu de 85 000 $ ou plus : toutes les prestations nulles, chaque ligne écrite quand même, avec ses réductions.
- **ACT, couples** : l'exemption pour le second titulaire de revenu (annexe 6, ligne 14, 16 714 $ en 2026) se retranche du revenu familial net, celle de la colonne de l'adulte au revenu de travail le moins élevé (la colonne 2 en cas d'égalité, l'adulte 1 demandant l'ACT).
- **Oracle de l'ARC** : un nouveau parcours `cra-cfbc` (version 0.7.0 de `tools/capture`) remplit le calculateur de prestations pour enfants et familles de l'ARC, ouvert depuis sa page de canada.ca (l'application refuse d'être ouverte directement), pour l'année de base 2025 (versements de juillet 2026 à juin 2027), avec le revenu net de `federal.net-income` de chaque adulte et le loyer du cas. Le parcours lit désormais `household.annualRent` et les lignes du cas (`src/flow.ts`). 14 relevés, un par cas d'Ottawa, comparés à l'ACEBE, au CTVO, au CIOCEIF, à la Prestation Trillium (leur somme) et à l'ACT : écarts de 0,00 $ à 0,12 $, expliqués par des versements trimestriels ou mensuels tronqués au cent (29,20 $ × 12 = 350,40 $ pour 350,48 $), et un écart expliqué au cent sur l'ACT de 30 000 $ : le calculateur donne l'avance de l'ACT (AACT, 600,50 $), la moitié de l'ACT estimée sur les montants de 2025 (1 633 $, 26 855 $), pas l'ACT de l'année 2026 que le cas suit. Le total du calculateur n'est pas comparé : il n'est pas la somme de ses rangées (2 038,85 $ à 30 000 $, pour 679,00 $ + 1 059,60 $ + 600,50 $ : il manque 300,25 $, la moitié de l'AACT, sans que la page dise pourquoi), et le cas n'a pas d'AACT.
- **Oracle du Québec** : les relevés existants de Finances Québec (1.11, 2.3, 2.7) ont déjà les montants : leurs comparaisons s'ajoutent au relevé de chaque cas de Gatineau, sans nouvelle capture. Crédit pour solidarité : 0,00 $ et 0,40 $ d'écart (arrondi au dollar). Prime au travail : nulle des deux côtés. ACEBE : 946 $ et 319 $ pour 679,00 $ et 276,35 $, des écarts de 267 $ et de 42,65 $ expliqués : le calculateur compte dans son année 2026 le versement unique de juin 2026 (la moitié de sa colonne 2025, 533 $ et 85 $), avant la période du cas. Chaque prestation a sa comparaison ; les lignes qui la composent (revenus, montants de base, composantes, réductions), qu'aucun oracle n'affiche, sont couvertes par celle de leur prestation, et chaque feuille le dit.
- **Montants des oracles sans ligne**, nommés dans les feuilles : l'ACT de Finances Québec (832 $ à 30 000 $), puisque le côté Gatineau n'a pas d'ACT (décision de 2.10) ; et un « Versement spécial pour l'épicerie et l'énergie » de 100 $, en 2026, à 30 000 $ et à 55 000 $, que les données de 2.11 n'ont pas relevé (voir plus bas).
- **Registre et captures** : deux sources de plus (81), `cra-t1-annexe-6-2025` (5000-S6, autorité A) et `cra-calculateur-prestations-enfants-familles` (oracle, autorité A, aucune valeur citée) ; 15 captures du 2026-11-25 (205 en tout) : l'annexe 6 de 2025 et les 14 relevés `2026-11-25-cra-cfbc-<cas>`. Les formulaires du CIOCEIF et les annexes D et P de 2025 étaient déjà capturés (2.10, 2.11).
- **Tests** : `ReferenceCasesTests` (le loyer, les prestations d'un couple sans préfixe, deux nouveaux tests) ; les tests du calcul et `CompareHouseholdsTests` ignorent les lignes `benefits.*` et leurs comparaisons (`ReferenceCase.BenefitsPrefix`, `OracleLine.ReadsTheBenefits`) jusqu'à 2.15. `pnpm --dir tools/capture test` : 88 tests, dont le parcours `cra-cfbc` sur une page de test (personne seule, couple, sommaire sans rangée, note du sommaire sans colonnes) et ses refus (un cas de Gatineau, `--adult`). `bash scripts/check.sh` : code 0 (1 416 tests unitaires, 91 d'architecture, 87 d'intégration).
- HardSlice : rien à l'épreuve (des cas JSON, leurs feuilles, l'outil de capture et des tests) ; aucune entrée ajoutée au journal des frictions.

#### Ce qui change les tâches suivantes

- 2.13 : chaque famille donne son `household.annualRent` (le même loyer de 18 000 $, ou un autre écrit en hypothèse) et ses lignes `benefits.*`, avec les identifiants de la table, sans préfixe dans un couple. Le parcours `cra-cfbc` saisit toujours « 0 » enfant : il faut l'étendre aux enfants (leur nombre et leur date de naissance, l'ACE et le supplément pour enfant de l'ACEBE) avant de relever les familles d'Ottawa.
- 2.15 : `Benefits` calcule ces lignes, avec ces identifiants, dans cet ordre, et la comparaison les sert ; retirer alors le filtre `ReadsTheBenefits` des tests du calcul et celui de `CompareHouseholdsTests`. Le CIOCEIF lit le loyer du foyer : tant que le poste loyer de la phase 3 n'existe pas, la comparaison doit soit demander un loyer, soit ne pas servir le CIOCEIF ; à décider avec le mainteneur. Les relevés `cra-cfbc` donnent l'AACT, pas l'ACT : un écart expliqué, que le test des oracles doit reconnaître, comme ceux de 1.11.
- **Versement spécial pour l'épicerie et l'énergie** (Québec, 100 $ en 2026 pour une personne seule de 30 000 $ ou de 55 000 $ selon le calculateur de Finances Québec) : ni dans `data/2026/quebec/benefits.json` ni dans aucun cas. À relever par une tâche de données avant 2.15, ou à écarter par une décision du mainteneur s'il tombe hors de la période de juillet 2026 à juin 2027.
- L'ACT propre au Québec reste sans ligne au côté Gatineau jusqu'à la publication de l'annexe 6 du Québec de 2026 (décision de 2.10) ; elle ajoutera alors ses lignes aux cas de Gatineau, qui repasseront à `captured`.

### 2.13 Cas de référence et oracles 2026 : les familles

- [x] Fait le 2026-11-25, sans les lignes de l'Allocation famille des quatre familles de Gatineau (décision du mainteneur, voir « Résultat »).

Contexte : les foyers avec enfants, des deux côtés : impôts et cotisations (avec la déduction pour frais de garde), garde des enfants et prestations.

À lire : comme 2.12, plus les données de 2.9.

Travail :
- D'abord, les montants de janvier à juin 2027 de l'Allocation famille, que 2.11 n'a pas pu relever (décision du 2026-11-25) : `$.familyAllowance.periods[1]` de `data/2026/quebec/benefits.json`, cité sur une capture des paramètres de 2027 de Finances Québec, comme le Résultat de 2.11 le dit. S'ils ne sont pas publiés, s'arrêter sur eux avec `sidehub-cli task blocker`, sans jamais les indexer.
- Les identifiants des lignes de la garde (par exemple `childcare.*`), des montants d'impôt pour enfants de 2.9 et des prestations pour enfants dans la table du README, et les enfants et leurs besoins de garde dans le foyer des cas (jours par semaine, place subventionnée ou non, spec, section 3).
- Quatre familles, chacune des deux côtés (huit cas), validées par le mainteneur : un parent seul, 55 000 $, un enfant de 3 ans en garde subventionnée cinq jours ; un couple, 85 000 $ et 55 000 $, deux enfants de 1 et 3 ans, tous deux en garde subventionnée cinq jours (le foyer type « famille avec deux enfants en garderie » de la spec, section 5) ; le même couple en garde non subventionnée ; un couple, 125 000 $ et 0 $, deux enfants de 10 et 14 ans, sans garde. Chaque adulte qui travaille a un employeur de son côté, pour isoler la garde et les prestations du navetteur.
- Les feuilles et les fichiers de cas, puis les oracles (Finances Québec, le calculateur de prestations de l'ARC, TaxTips.ca), chaque écart de plus d'un dollar expliqué.

Critères d'acceptation : huit cas et leurs feuilles, chacun avec au moins un relevé d'oracle et aucun écart inexpliqué ; `git diff` sur les cas existants vide ; `pnpm --dir tools/capture test` et le check réussissent.

HardSlice à l'épreuve : rien (outillage et documents).

#### Résultat

- **Allocation famille de 2027 : pas relevée, décision du mainteneur du 2026-11-25.** Les montants de janvier à juin 2027 (`$.familyAllowance.periods[1]`) ne sont toujours pas publiés le 2026-11-25 (ni les paramètres de 2027 de Finances Québec ni la page de 2027 de Retraite Québec). Le mainteneur a décidé, sur la question de la tâche, de faire les huit cas sans attendre : les quatre familles de Gatineau n'ont pas de lignes de l'Allocation famille, et `benefits.total` ne la compte pas ; elles les gagneront quand Finances Québec publiera les paramètres de 2027, et repasseront alors à `captured` (précédent de 2.11). Chaque cas de Gatineau le dit dans sa `verification.note`, sa feuille et le README des cas ; aucune valeur n'a été indexée.
- **Foyer** : `household.children[].childcare`, facultatif, `{ daysPerWeek, subsidized, dailyRate }` (le tarif journalier présent si et seulement si la place n'est pas subventionnée) ; un enfant gardé a de 0 à 5 ans. Le parent seul a `livesAlone` à `true` (annexe B, ligne 20). `ReferenceCasesTests` vérifie ce format, refuse une ligne `childcare.*` sans enfant gardé et exige `childcare.total` avec un enfant gardé (sept tests de plus, dont deux tests de cas : les quatre familles de chaque côté).
- **Identifiants** : 21 identifiants de plus dans la table du README, avec leurs quatre colonnes de formulaire : `federal.childcare-expense-deduction` (T778, ligne 21400), `federal.eligible-dependant-amount` (ligne 30400), `ontario.eligible-dependant-amount` (ligne 58160), la garde `childcare.{fees, ontario-credit.family-income, ontario-credit.credit, quebec-credit.eligible-expenses, quebec-credit.family-income, quebec-credit.credit, total}` (T778 partie A, ON479-A, annexe C), et les prestations `benefits.canada-child.{base-amount, reduction, benefit}` (ACE), `benefits.groceries.child-amount`, `benefits.ontario-child.{base-amount, reduction, benefit}` (POE) et `benefits.school-supplies`. Une section « Lignes de la garde » du README : `childcare.*` est du signe des impôts, sans préfixe dans un couple (la garde du foyer), et le crédit remboursable de la province y entre, hors de `total.income-tax` ; ce qu'il reste au foyer est son revenu d'emploi moins `total.taxes-and-contributions` et `childcare.total`, plus `benefits.total`.
- **Cas** : huit familles, chacune des deux côtés, chaque adulte qui travaille avec un employeur de son côté : `<côté>-single-parent-55000`, `<côté>-family-subsidized-85000-55000`, `<côté>-family-unsubsidized-85000-55000` et `<côté>-family-school-age-125000-0`, de 68 à 126 lignes, et leurs feuilles. Impôts et cotisations, coût net de la garde et prestations (Ottawa, Gatineau) : parent seul 6 464,01 $ et 10 550,75 $, garde 2 698,74 $ et 2 518,65 $, prestations 9 417,95 $ et 8 891,83 $ ; couple en garde subventionnée 30 097,24 $ et 37 159,35 $, garde 10 680,12 $ et 5 037,30 $, prestations 7 782,46 $ et 7 415,00 $ ; en garde non subventionnée, à Gatineau, 35 877,81 $, garde 14 014,50 $, prestations 8 039,87 $ (Ottawa : les montants de la garde subventionnée, la place au tarif plafonné de 22 $, décision de 2.9) ; couple à un revenu et enfants de 10 et 14 ans 31 655,56 $ et 35 879,87 $, sans garde, prestations 5 405,52 $ et 5 659,52 $ (l'ACE, plus 254 $ de fournitures scolaires à Gatineau). `git diff` sur les cas existants est vide : aucun cas existant ne change.
- **Hypothèses écrites** : 261 jours de garde en 2026 (cinq jours par semaine toute l'année, sans fermeture), à Ottawa comme à Gatineau ; à Gatineau, les places non subventionnées aux tarifs de la Garderie Ami Câlin (64 $ par jour pour le poupon de 1 an, 54 $ pour l'enfant de 3 ans), une nouvelle source `garderie-ami-calin-tarifs` (autorité A, le tarif que l'établissement affiche) et sa capture : une donnée du foyer, pas une valeur de `data/`. La déduction de la ligne 21400 est demandée par l'adulte au revenu net le plus bas ; la réduction de l'Ontario pour enfants (ON428, ligne 75) par l'adulte au revenu net le plus élevé ; le crédit du Québec est gardé pour le foyer.
- **Outil de capture, version 0.8.0** : les parcours lisent les enfants du cas (`ReferenceCase.children`, `householdAdults` pour un ou deux adultes). `finances-quebec-revenu-disponible` saisit « Famille monoparentale », le nombre d'enfants, l'âge, les frais (au plus 15 000 $ par enfant, en dollars) et le type de place de chacun, et attend un revenu disponible stable ; `taxtips-ontario` saisit les enfants par groupe d'âge dans l'onglet « Dependants », la personne à charge admissible d'un parent seul et la déduction de la ligne 21400, et lit la déduction, le crédit CARE de l'Ontario et les montants pour personne à charge admissible ; `cra-cfbc` ajoute chaque enfant (né le 1er janvier de l'année du cas moins son âge) et lit l'ACE et la POE mensuelles. `pnpm --dir tools/capture test` : 95 tests.
- **Oracles** : douze relevés du 2026-11-25 (TaxTips.ca et le calculateur de prestations de l'ARC pour les quatre familles d'Ottawa, Finances Québec pour les quatre de Gatineau), de 14 à 72 comparaisons par cas. À Ottawa, TaxTips.ca concorde au dollar sur chaque ligne d'impôt, la déduction, le crédit CARE et les montants pour personne à charge admissible ; il retranche le crédit CARE de ses totaux, que les comparaisons retranchent aussi. Le calculateur de l'ARC concorde au cent près (versements tronqués), sauf l'avance de l'ACT du parent seul (48,70 $ pour 245,20 $), expliquée au cent par les montants de 2025 des familles. À Gatineau, Finances Québec concorde au dollar sur l'impôt du Québec, les cotisations, l'ACE, le crédit pour solidarité, les fournitures scolaires et le crédit pour frais de garde ; écarts expliqués : l'assurance médicaments publique, le versement de juin 2026 de l'ACEBE du parent seul, le plafond de 15 000 $ de frais par enfant du calculateur, et l'impôt fédéral des deux couples en garde (5,39 $ et 43,85 $ de moins que la feuille).
- **Écart de l'impôt fédéral de Finances Québec, à contre-vérifier** : avec la déduction pour frais de garde de l'adulte 2, le calculateur réduit l'impôt fédéral d'environ 12,04 % de la déduction, au lieu des 11,69 % de la feuille (14 % net de l'abattement du Québec) ; sans déduction ou avec la petite déduction du parent seul, il concorde, et TaxTips.ca calcule la même déduction comme la feuille à Ottawa. Ses pages ne détaillent pas son calcul : l'explication décrit l'écart mesuré entre les deux couples, sans en trouver la cause, et le mainteneur la contre-vérifiera.
- **Registre et captures** : une source de plus (82), `garderie-ami-calin-tarifs` ; treize captures du 2026-11-25 (218 en tout) : les tarifs de la garderie et les douze relevés.
- `bash scripts/check.sh` : code 0 (1 423 tests unitaires, 91 d'architecture, 87 d'intégration).
- HardSlice : rien à l'épreuve (des cas JSON, leurs feuilles, l'outil de capture et des tests) ; aucune entrée ajoutée au journal des frictions.

#### Ce qui change les tâches suivantes

- 2.14 : les lignes de la garde et d'impôt des huit familles sont celles de ces cas, avec ces identifiants, dans cet ordre ; `childcare.*` est sans préfixe dans un couple, et la déduction de la ligne 21400 est une ligne de l'adulte qui la demande. Le crédit CARE de l'Ontario et le crédit du Québec sont dans `childcare.*`, pas dans les impôts. Le tarif journalier d'une place non subventionnée est une donnée du foyer, présente si et seulement si la place ne l'est pas ; à Ottawa le cas suit 22 $. Les tests du calcul ignorent jusqu'ici les familles (leurs listes de cas sont explicites) : 2.14 les ajoute, et l'écart expliqué de l'impôt fédéral de Finances Québec (couples en garde) devra être reconnu par le test des oracles, comme ceux de 1.11.
- 2.15 : les lignes `benefits.*` des familles (ACE, ACEBE avec enfants, POE, ACT d'une famille, CTVO et CIOCEIF du parent seul, crédit pour solidarité et prime au travail avec enfants, fournitures scolaires) sont dans les cas ; l'Allocation famille n'y est pas encore.
- **Allocation famille de 2027** : quand Finances Québec publiera ses paramètres de 2027, une tâche relève `$.familyAllowance.periods[1]`, ajoute les lignes de l'Allocation famille aux quatre familles de Gatineau (avec leurs identifiants dans la table) et les repasse à `captured` ; le relevé de Finances Québec de chacune la compare alors (3 785 $, 3 134 $, 3 134 $ et 3 655 $ dans sa colonne 2026, qui couvre l'année civile et non la période de juillet à juin).
- **Versement spécial pour l'épicerie et l'énergie** : 150 $ au parent seul de Gatineau selon Finances Québec, toujours sans donnée (2.12).

### 2.14 Childcare : la garde des enfants des deux côtés et les montants d'impôt pour enfants

- [x] Fait le 2026-11-25.

Contexte : le poste « Garde des enfants » des familles de 2.13, la déduction pour frais de garde qui change leur revenu net, donc leur impôt, et les montants d'impôt pour enfants de 2.9.

À lire : comme 2.8, plus les données de 2.9, les cas et feuilles de 2.13, le skill `add-module`, `docs/architecture.md` (D6 : `HouseholdBudget` enchaîne brut, cotisations, frais de garde, revenu net, impôts, prestations, puis coûts).

Travail :
- `add-module` : module `Childcare` (route `/childcare`), enregistré dans `Program.cs` à la suite des autres (l'ordre est libre : chaque contrat se construit au démarrage par `AddSingletonBuiltAtStart`), ajouté à la carte d'`AGENTS.md`.
- Les tests d'abord : les lignes de la garde et les lignes d'impôt des huit familles, au cent, et leurs oracles à un dollar.
- Avec `hardslice-value-object --fields` (module `Childcare`) : les tarifs, le coût d'une année de garde, la déduction fédérale, le crédit du Québec et celui de l'Ontario s'il s'applique, avec leur trace ; la traduction des fichiers de 2.9 dans le contrat du module, construite au démarrage par `AddSingletonBuiltAtStart` depuis le catalogue du fournisseur. L'impôt de `Taxation` reçoit la déduction (son revenu net) sans que les cas existants changent.
- Avec `hardslice-value-object --fields` (module `Taxation`) : les montants d'impôt pour enfants de 2.9 (personne à charge admissible, réduction de l'impôt de l'Ontario par enfant, supplément pour famille monoparentale du Québec, et les autres que 2.9 a relevés), lus par l'impôt de chaque côté sans que les cas existants changent ; leur traduction dans le contrat de `Taxation`, et leur retrait de la liste des valeurs pas encore lues.
- `Household` gagne les enfants (âges) et leurs besoins de garde ; `GET /comparisons` aussi, validés (un âge hors de 0 à 17, des jours de garde pour un enfant de 6 ans et plus sont des 400 qui nomment le champ). Un poste « Garde des enfants », présent seulement quand le foyer en a ; les crédits pour frais de garde du Québec et de l'Ontario y entrent, comme la spec les place.

Critères d'acceptation : les lignes de la garde et d'impôt des huit familles exactes au cent, par les tests et par HTTP ; tous les cas précédents toujours verts ; aucune valeur attendue changée ; le check réussit.

HardSlice à l'épreuve : un deuxième module né d'`add-module` qui nourrit le calcul d'un autre module par le domaine ; une liste dans la chaîne de requête de la query générée par `--result computed` ; quatre modules construits au démarrage par `AddSingletonBuiltAtStart`, dans un ordre libre (entrées de 1.12 et de 2.H).

#### Résultat

- **Module `Childcare`** (`add-module`, route `/childcare`), sans slice : la comparaison l'appelle par le domaine (D6). Son contrat, `ChildcareReference`, traduit les trois fichiers `childcare.json` de 2.9 (fédéral, Ontario, Québec) et rassemble les erreurs des trois avec leur fichier et leur chemin JSON ; `AddChildcareModule` le construit au démarrage par `AddSingletonBuiltAtStart` depuis le catalogue du fournisseur. Il garde les valeurs citées de chaque côté (`FederalValues`, `OttawaValues`, `GatineauValues`) et les années qui ont les trois fichiers (`Years`). `Program.cs` enregistre quatre modules, dans un ordre libre : un test d'intégration les enregistre dans l'ordre inverse et compare une famille.
- **`ReferenceReader` passe de `Taxation` au contrat de `Sources`**, public : le lecteur d'un fichier, qui note chaque valeur lue et rassemble les erreurs, sert désormais aux traductions de deux modules (HS012 interdit à `Childcare` de lire un type interne de `Taxation`). Il gagne `OptionalRate`.
- **Domaine de `Childcare`** (`hardslice-value-object --fields`) : `ChildcareNeed` (jours par semaine, place subventionnée ou non, tarif journalier d'une place qui ne l'est pas ; ses jours de garde d'une année, les N premiers jours ouvrables de chaque semaine, 261 pour cinq jours en 2026), `OntarioChildcareFee` (le tarif plafonné de 22 $), `QuebecReducedContribution` (9,65 $ par jour, au plus 261 jours), `ChildcareExpenseDeduction` (T778 : le moins élevé des frais, de 8 000 $ par enfant de moins de 7 ans et des 2/3 du revenu gagné), `CreditRateTier` et `CreditRateSchedule` (les taux d'un crédit par palier de revenu familial, avec la réduction par tranche de l'Ontario), `OntarioChildcareTaxCredit` (CARE, ON479-A, sur la déduction) et `QuebecChildcareTaxCredit` (annexe C, sur les frais des places non subventionnées, au plus 12 525 $ par enfant), `OntarioChildcareCost` et `QuebecChildcareCost` (le coût net d'une année et sa trace `childcare.*`), et les paramètres d'une année, `ChildcareParameters`.
- **Montants d'impôt pour enfants** (`hardslice-value-object --fields`, module `Taxation`) : `FederalEligibleDependantAmount` (ligne 30400, sur les seuils du montant personnel de base), `OntarioEligibleDependantAmount` (ligne 58160), `OntarioDependantChildReduction` (le montant par enfant à charge de la réduction de l'impôt de l'Ontario, ON428, ligne 75 ; `OntarioTaxReduction.For` le prend en plus du montant de base), et `DependantParameters`, les paramètres d'une année, qui disent qui demande la réduction pour enfants dans un couple. Ce qu'un adulte demande devient `FederalClaims` (montant pour conjoint, déduction pour frais de garde, montant pour personne à charge admissible, ce dernier refusé avec le premier) et `OntarioClaims` (montant pour conjoint et revenu familial, personne à charge admissible, réduction pour enfants), reçus par de nouvelles surcharges de `FederalIncomeTaxParameters.TaxOn`, `TaxOnQuebecResident` et `OntarioIncomeTaxParameters.TaxOn` ; les surcharges de 2.8 y renvoient et la trace d'un foyer sans enfant ne change pas. La déduction de la ligne 21400 réduit le revenu net avant le montant personnel de base et les tranches ; sa ligne `federal.childcare-expense-deduction` suit le revenu d'emploi dans la trace. `IncomeTaxReference.Dependants` traduit `$.eligibleDependantAmount` des fichiers fédéral et de l'Ontario et `$.taxReduction.dependantChildAmount` de l'Ontario ; `TaxationReference` ajoute `Dependants(année)`, `DependantYears` et leurs valeurs citées (`OntarioSingleParentValues`, `QuebecSingleParentValues`, `OntarioChildrenValues`). Dans `TaxationReferenceTests`, la liste des valeurs pas encore lues devient celle des valeurs propres aux familles (`FamilyOnly`), et un test prouve que chacune est lue pour une famille et pour elle seule.
- **Supplément pour famille monoparentale du Québec : pas calculé**, comme les feuilles de 2.13 le disent : il demande un enfant majeur aux études postsecondaires (guide de la TP-1, ligne 361). Le parent seul de Gatineau garde le montant pour personne vivant seule, et son impôt du Québec est celui de 1.16. Aucune autre valeur de 2.9 n'est lue par le calcul.
- **`Household` gagne ses enfants** : jusqu'à dix `Child` (l'âge au 31 décembre, de 0 à 17 ans, et un `ChildcareNeed` facultatif, refusé à partir de 6 ans), dans l'ordre donné, comptés dans son égalité. `HouseholdBudget` reçoit 27 paramètres (8 de plus : les paramètres des enfants et de la garde et leurs valeurs citées de chaque côté). Pour une famille, la déduction pour frais de garde est demandée par l'adulte au revenu net le moins élevé avant la déduction (l'adulte 2 à égalité) ; le montant pour conjoint, le revenu familial de 2.8 et le demandeur de la réduction pour enfants de l'Ontario (l'adulte au revenu net le plus élevé) se calculent sur les revenus nets après elle. Le crédit CARE se calcule sur le revenu familial d'Ottawa plus la déduction (ON479-A), celui du Québec sur la somme des revenus nets du Québec. Le parent seul demande le montant pour personne à charge admissible au fédéral et en Ontario et la réduction pour enfants de l'Ontario.
- **Poste « Garde des enfants »** (`LineItem.Childcare`, `childcare`), après « Impôts et cotisations », présent seulement quand un enfant est gardé : les frais de l'année moins le crédit remboursable de la province, sa trace `childcare.*` de chaque côté, sa confiance sur les valeurs citées de la garde. Ce qu'il reste au foyer retranche les deux postes. Hypothèses nouvelles : `children.single-parent-claims`, `children.couple-claims`, `childcare.days` (toute l'année, sans fermeture ; seule la limite des enfants de moins de 7 ans de la déduction est comptée, celle des enfants de 7 à 16 ans n'étant pas dans `data/`), `childcare.ottawa-capped-fee` (à Ottawa, chaque place au tarif plafonné, décision de 2.9) et `childcare.gatineau-daily-rate`.
- **`GET /comparisons` gagne `child`**, répété, un par enfant : `age[,jours[,tarif journalier]]` (`child=8`, `child=1,5`, `child=3,5,54`). La forme garde le foyer entier dans une URL que le site peut partager, comme 2.8 l'a voulu pour le second adulte ; `[AsParameters]` lie `string[]? Child` des clés répétées, et le validateur lit chaque enfant (`RuleForEach(...).Custom`), son erreur nommée `child[<index>]` : un âge hors de 0 à 17, des jours de garde pour un enfant de 6 ans ou plus, des jours hors de 1 à 5, un tarif nul, de plus de deux décimales ou de plus de 1 000 $, un champ de trop ; plus de dix enfants est un 400 sous `child`. La réponse gagne `children` (numéro, âge, garde).
- **Tests** : `FamilyCasesTests` sur les huit familles (lignes d'impôt de chaque adulte et totaux au cent, lignes de la garde au cent ou absentes sans enfant gardé, ce qu'il reste, libellés du README, relevés d'oracle à un dollar hors prestations, avec les explications de 2.13 reconnues : assurance médicaments, impôt fédéral des couples en garde de Finances Québec, son total, le plafond de 15 000 $ de frais par enfant, le sous-total négatif de TaxTips.ca), et par HTTP les quatre paires de familles au cent et les 400 des enfants. Coût net de la garde (Ottawa, Gatineau) : parent seul 2 698,74 $ et 2 518,65 $, couple en garde subventionnée 10 680,12 $ et 5 037,30 $, en garde non subventionnée 10 680,12 $ et 14 014,50 $. Les fichiers de cas des trois couples d'Ottawa gagnent `form` et `formLine` (T1, 43500) sur `adult-<n>.total.income-tax`, comme leurs feuilles et les couples de 2.7 : aucun montant ne change. Aucun cas précédent ne change.
- `bash scripts/check.sh` : code 0 (1 643 tests unitaires, 91 d'architecture, 98 d'intégration).
- HardSlice : cinq entrées ajoutées au journal des frictions (voir ci-dessous).

#### Ce qui change les tâches suivantes

- 2.15 : `HouseholdBudget` sait déjà les enfants et le revenu net de chaque adulte après la déduction pour frais de garde, dont les prestations ont besoin (le revenu familial net rajusté des cas). Ses 27 paramètres en gagneront encore : l'entrée du journal sur les paramètres d'un côté devient pressante. Les prestations seront un troisième poste, après la garde, et les tests de familles retireront `ReadsTheBenefits` de leur filtre.
- Une tâche qui lit une valeur de `data/` dans un nouveau module se sert de `ReferenceReader` du contrat de `Sources`, comme `ChildcareReference`.
- La limite de la déduction des enfants de 7 à 16 ans et le supplément pour famille monoparentale du Québec restent à relever et à calculer quand un cas les demandera.
- Le site (phase 3) écrit les enfants dans l'URL par `child`, un par enfant.

### 2.15 Benefits : allocations et crédits remboursables

- [x] Fait le 2026-11-25.

Contexte : le poste « Allocations et crédits remboursables » de tous les cas (2.12 et 2.13), le premier qui rapporte au lieu de coûter.

À lire : comme 2.14, plus les données de 2.10 et 2.11 et le code de 2.14.

Travail :
- `add-module` : module `Benefits` (route `/benefits`), enregistré dans `Program.cs` à la suite des autres (ordre libre, `AddSingletonBuiltAtStart`), ajouté à la carte d'`AGENTS.md`.
- Les tests d'abord : les lignes des prestations de tous les cas, au cent, et leurs oracles à un dollar.
- Avec `hardslice-value-object --fields` (module `Benefits`) : chaque prestation et sa réduction selon le revenu familial, avec leur trace ; la traduction des fichiers de 2.10 et 2.11 dans le contrat du module, construite au démarrage par `AddSingletonBuiltAtStart`. L'énumération du sens d'un poste suit `add-aggregate` (« Enumerations of the domain »). Les composantes qui dépendent du loyer suivent la décision de 2.10.
- Le signe d'un poste (Résultat de 1.17) : `LineItem` et `ComparisonResult` distinguent un montant payé d'un montant reçu, et ce qu'il reste par an et par mois les compte chacun dans son sens. Décision du mainteneur : l'écart d'un poste garde sa définition, Gatineau moins Ottawa du montant affiché, et chaque poste de la réponse dit s'il est payé ou reçu (une énumération du domaine), pour que le site en déduise qui y gagne ; `remainingGap` reste le résultat final.
- Le poste « Allocations et crédits remboursables » dans `GET /comparisons`.

Critères d'acceptation : les lignes des prestations de tous les cas exactes au cent, par les tests et par HTTP ; ce qu'il reste à chaque cas est le revenu brut moins les postes payés plus les postes reçus ; aucune valeur attendue changée ; le check réussit.

HardSlice à l'épreuve : le plus grand ensemble de value objects d'un module depuis `Taxation`, tous nés de `--fields` (entrées sur `hardslice-value-object`) ; un module qui dépend de deux autres (`Taxation` pour le revenu net, `Childcare`), lus dans le fournisseur au démarrage ; la croissance du service du domaine.

#### Résultat

- **Module `Benefits`** (`add-module`, route `/benefits`), sans slice : la comparaison l'appelle par le domaine (D6). Son contrat, `BenefitsReference`, traduit les trois fichiers `benefits.json` de 2.10 et 2.11 (fédéral, Ontario, Québec) et rassemble les erreurs des trois avec leur fichier et leur chemin JSON ; `AddBenefitsModule` le construit au démarrage par `AddSingletonBuiltAtStart` depuis le catalogue du fournisseur. Il garde les valeurs citées de chaque situation (`OttawaValues`, `OttawaChildrenValues`, `OttawaRentValues`, `GatineauValues`, `GatineauChildrenValues`) et les années qui ont les trois fichiers (`Years`). Il ne lit jamais `$.groceriesAndEssentialsBenefit.oneTimeSupplement2027` ni `$.familyAllowance` (voir ci-dessous) : un test liste ce qui n'est pas lu. `$.canadaChildBenefit.reductions` doit avoir quatre éléments. `Program.cs` enregistre cinq modules, dans un ordre libre : le test d'intégration les enregistre dans l'ordre inverse.
- **Le module ne dépend d'aucun autre au démarrage** : les prestations demandent le revenu net de chaque adulte après la déduction pour frais de garde, que seule la composition d'un foyer calcule. Le domaine de `Benefits` reçoit donc les revenus en paramètres, et `HouseholdBudget`, dans `Comparison`, lui passe les résultats de `Taxation` et de `Childcare` (entrée du journal).
- **Domaine de `Benefits`** (`hardslice-value-object --fields`, 23 value objects) : pour chaque prestation, les paramètres d'une année et le résultat avec sa trace `benefits.*` sous les identifiants des cas. L'ACE (`CanadaChildBenefit`, ses quatre réductions selon le nombre d'enfants `CanadaChildBenefitReduction`, `CanadaChildBenefitAmount`), l'ACEBE (`GroceriesAndEssentialsBenefit`, `GroceriesBenefitAmount`), l'ACT (`CanadaWorkersBenefit`, `CanadaWorkersBenefitAmounts`, `CanadaWorkersBenefitAmount`, annexe 6 ; pour un couple, l'exemption du deuxième soutien sur le revenu de travail le moins élevé), la POE (`OntarioChildBenefit`), le CTVO (`OntarioSalesTaxCredit`), le CIOCEIF (`OntarioEnergyAndPropertyTaxCredit`, sur un loyer), le supplément pour fournitures scolaires (`SchoolSuppliesSupplement`, l'âge au 30 septembre), le crédit pour solidarité (`SolidarityCredit`, annexe D : composante TVQ, composante logement, réduction, et la réduction propre au célibataire) et la prime au travail (`WorkPremium`, `WorkPremiumSchedule`, annexe P). Puis ce qu'un foyer reçoit de chaque côté (`OttawaBenefits`, `GatineauBenefits` : le revenu familial net rajusté, ou le revenu familial du Québec, chaque prestation dans l'ordre des cas, puis `benefits.total`) et les paramètres d'une année (`BenefitsParameters`, `InOttawa` et `InGatineau`).
- **Le sens d'un poste** : `LineDirection` (`Paid = 1`, `Received = 2`), énumération du domaine écrite à la main (`add-aggregate`, « Enumerations of the domain »). `LineItem` a son sens ; un poste reçu refuse un montant négatif. `ComparisonResult` compte ce qu'il reste comme le revenu brut, moins chaque poste payé, plus chaque poste reçu, par an et par mois. L'écart d'un poste reste Gatineau moins Ottawa du montant affiché, et `remainingGap` reste le résultat final. La réponse donne à chaque poste son `direction`, `paid` ou `received` (`ComparisonNames`).
- **Poste « Allocations et crédits remboursables »** (`LineItem.Benefits`, `benefits`), reçu, toujours présent, après les impôts et la garde. Il a sa trace `benefits.*` de chaque côté. Sa confiance porte sur les valeurs citées que le foyer lit : celles des enfants avec des enfants, celles du loyer avec le CIOCEIF. `HouseholdBudget` reçoit 33 paramètres (6 de plus : les paramètres des prestations et leurs valeurs citées de chaque situation).
- **Le loyer, selon la décision de 2.10** : `Household` gagne un loyer annuel facultatif, et le CIOCEIF n'est calculé qu'avec lui. `GET /comparisons` ne demande pas de loyer : la réponse ne sert jamais le CIOCEIF et le dit dans l'hypothèse `benefits.ontario-energy-property-rent`. Les tests du domaine donnent à chaque cas le loyer de son hypothèse écrite (18 000 $), et trouvent ses lignes au cent. Par HTTP, le poste d'Ottawa est celui du cas sans les lignes `benefits.ontario-energy-property.*` ; par exemple, la personne seule de 30 000 $ a 3 052,27 $ avec le loyer, et 2 343,03 $ sans les 709,24 $ du CIOCEIF.
- **Hypothèses du poste** : `benefits.payment-period` (les versements de juillet 2026 à juin 2027, sur le revenu de l'année de la comparaison), `benefits.ontario-energy-property-rent`, `benefits.solidarity-housing` (un foyer locataire d'un logement admissible, décision de 2.11), `benefits.gatineau-no-workers-benefit` (pas d'ACT à Gatineau, ses paramètres du Québec de 2026 n'étant pas publiés), `benefits.groceries-2027-supplement` (le supplément de l'ACEBE de 2027, proposé, pas servi tant qu'il n'est pas adopté), puis, avec des enfants, `benefits.child-ages` et `benefits.family-allowance` (l'Allocation famille pas encore calculée, comme 2.13 l'a laissée hors des cas).
- **Tests** : `BenefitsCasesTests` sur les 36 cas : chaque ligne `benefits.*` au cent, libellés du README, poste reçu, ce qu'il reste égal au revenu brut moins les impôts et la garde plus les prestations, confiance, et le CIOCEIF absent sans loyer. Chaque relevé d'oracle d'une prestation est à un dollar près, ou expliqué comme 2.12 l'a écrit, et le test refait chaque explication. Pour l'AACT du calculateur de l'ARC, la formule de l'explication, sur le revenu net rajusté du cas, donne le relevé au cent. Pour le versement de juin 2026 que compte le calculateur de Finances Québec, l'ACEBE du cas plus ce versement donne le relevé, à un dollar près. Les tests du calcul de l'impôt gardent leur filtre `ReadsTheBenefits`, puisque `BenefitsCasesTests` compare ces relevés. Par HTTP, le poste des prestations des 23 paires de cas est au cent, sans le CIOCEIF, et ce qu'il reste est le brut moins les postes payés plus le poste reçu. Les tests du contrat (`BenefitsReferenceTests`, `BenefitsModuleTests`) et ceux du domaine (un par value object, sur des valeurs rondes) complètent. Aucune valeur attendue ne change.
- `bash scripts/check.sh` : code 0 (1 951 tests unitaires, 91 d'architecture, 122 d'intégration).
- HardSlice : quatre entrées ajoutées au journal des frictions. Les vingt-trois value objects ont été générés sans le `using` de `Taxation`, puis réécrits. `--fields` refuse une liste : les quatre réductions de l'ACE sont devenues quatre champs nommés. `HouseholdBudget` passe à 33 paramètres. Enfin, un module que la feuille de route voyait dépendre de deux autres ne dépend d'aucun au démarrage.

#### Ce qui change les tâches suivantes

- Le poste loyer de la phase 3 donne son loyer à `Household` (`AnnualRent`) : le CIOCEIF sera alors servi par HTTP, et l'hypothèse `benefits.ontario-energy-property-rent` disparaîtra. D'ici là, `GET /comparisons` n'a pas de paramètre de loyer.
- La tâche qui relèvera les montants de 2027 de l'Allocation famille (`$.familyAllowance.periods[1]`) la calculera, avec le contrôle que les périodes couvrent juillet 2026 à juin 2027, et ajoutera ses lignes aux familles de Gatineau. `benefits.family-allowance` disparaîtra alors.
- L'ACT du Québec (annexe 6 de 2026, janvier 2027) et le supplément de l'ACEBE de 2027, une fois adopté, restent à servir, chacun avec sa citation. Le versement spécial pour l'épicerie et l'énergie du Québec (2.12) reste hors des données.
- Tout nouveau poste choisit son `LineDirection`. Le site (phase 3) lit `direction` pour dire qui y gagne : pour un poste reçu, un écart positif favorise Gatineau ; pour un poste payé, il favorise Ottawa.
- `HouseholdBudget` a 33 paramètres : avant d'en ajouter, la phase 3 gagnerait à grouper ses paramètres par module, comme `BenefitsParameters` le fait déjà (entrée du journal).

### 2.16 Bilan de la phase 2 et détail de la phase 3

- [x] Fait le 2026-11-25.

Contexte : comme 1.18, pour la phase 2.

À lire : ce fichier en entier (les « Résultat »), `docs/research/phase-1.md`, `docs/research/navetteur.md`, `docs/hardslice-friction.md`, `docs/architecture.md`, `docs/product/spec.md`.

Travail :
- `docs/research/phase-2.md` (en français), sur le modèle de `phase-1.md` : ce que la chaîne a donné, ce qui attend la contre-vérification du mainteneur, et un bilan HardSlice qui reprend chaque entrée du journal des frictions de la phase 2, la classe, et dit lesquelles de la phase 1 HardSlice a corrigées entre-temps.
- Détailler la phase 3 dans ce fichier, au même niveau, dans l'ordre des dépendances, en commençant par la recherche des loyers par quartier (spec, question 1). Ne créer aucune tâche SideHub.

Critères d'acceptation : le bilan cite chaque entrée du journal des frictions de la phase 2 ; la phase 3 est détaillée ; le check réussit.

HardSlice à l'épreuve : le bilan lui-même.

#### Résultat

- **Bilan** : [`../research/phase-2.md`](../research/phase-2.md), en français, sur le modèle de celui de la phase 1. Ce que la chaîne a donné : 177 valeurs citées de plus dans onze nouveaux sujets et quatre fichiers existants (274 en tout dans seize fichiers : 239 d'interprétation 1, 12 d'interprétation 2, 23 d'interprétation 3), 82 sources au registre (28), 218 captures (63 : 130 de sources, 88 relevés d'oracle), seize valeurs lues par aucun calcul (le supplément de l'ACEBE de 2027, l'Allocation famille) ; 26 cas de plus (36 en tout, 3 030 lignes, 139 identifiants), tous exacts au cent par `GET /comparisons`, 88 relevés de quatre oracles (le calculateur de prestations de l'ARC nouveau), 1 332 comparaisons, 156 écarts de plus d'un dollar tous expliqués, dont un seul mesuré sans cause trouvée (l'impôt fédéral des couples en garde chez Finances Québec, à contre-vérifier en premier). Le plus gros manque connu de la comparaison : l'Allocation famille des familles de Gatineau, de 3 134 $ à 3 785 $ par an selon Finances Québec.
- **Ce qui attend le mainteneur** : la contre-vérification des 274 citations (les neuf interprétations 3 de la phase en deux groupes, les quatorze de la phase 1) et des 36 cas et de leurs 88 relevés, aucun n'étant encore contre-vérifié ; la question ouverte 3 de la spec, que la recherche du navetteur propose de trancher ; les documents à recapturer quand ils paraîtront (paramètres de 2027 de Finances Québec, formulaires de 2026, annexe 6 du Québec de 2026, loi du supplément de l'ACEBE) ; six décisions avant la phase 3.
- **Bilan HardSlice** : les 26 entrées du journal de la phase (numérotées 26 à 51 à la suite de la phase 1 : une à la préparation de la phase, six en 2.H, trois en 2.4, trois en 2.5, quatre en 2.8, cinq en 2.14, quatre en 2.15), chacune citée et classée : 1 bloquante (la liste calculée sans agrégat, 30), 18 à corriger avant la prochaine version (le type de liste de `--fields`, demandé six fois ; le `using` qu'il ne génère pas, trois modules touchés ; `HouseholdBudget` passé à 33 paramètres, quatre entrées ; les types de paramètres de la query calculée ; la mise à niveau par un agent et ses templates), 7 à mettre dans ses issues. Elles se ramènent à six demandes, dans l'ordre où elles soulageraient la phase 3. Des 25 entrées de la phase 1, `0.3.0-preview.2` en a corrigé 21 en tout ou en partie (PB-114 à PB-118), dont les cinq bloquantes (trois par `--result computed`, deux par la consigne, sans template) ; quatre restent ouvertes (PostgreSQL, l'outbox, l'outil hors .NET, le hook des ressources embarquées). Aucune version de HardSlice n'a paru depuis.
- **Phase 3 détaillée** ci-dessous, seize tâches dans l'ordre des dépendances : le logement (recherche des loyers par quartier, spec question 1, données des loyers, de l'électricité et du chauffage, cas, regroupement des paramètres de `HouseholdBudget`, module `Housing` : 3.1 à 3.6), les taxes de vente (méthode du panier et données, cas, calcul : 3.7 à 3.9), le transport (recherche de l'auto, spec question 2, données, transport en commun et télétravail, cas, module `Transportation` : 3.10 à 3.14), « au-delà de l'argent » (3.15) et le bilan (3.16) ; puis cinq travaux qui attendent une publication ou une décision (l'Allocation famille de 2027, l'ACT du Québec de 2026, les formulaires de 2026, le supplément de l'ACEBE de 2027, le versement spécial du Québec). Aucune tâche SideHub créée.
- `bash scripts/check.sh` : code 0 (1 951 tests unitaires, 91 d'architecture, 122 d'intégration), aucun code touché.
- HardSlice : aucune entrée ajoutée au journal des frictions ; la tâche n'a écrit que des documents.

#### Ce qui change les tâches suivantes

- Avant de créer les tâches de la phase 3, le mainteneur les valide et prend les décisions de sa section « Avant de créer les tâches » ; les profils des cas (3.4, 3.13) et la place des taxes de vente dans les 36 cas existants (3.8) sont des propositions à confirmer.
- La phase 3 rassemble au début ce que les phases 1 et 2 apprennent à toutes ses tâches (Revenu Québec, les prix courants et leur validité, la première estimation D, le nom d'un quartier que le format refuse, les défauts connus de `--fields`, les formes de la chaîne de requête) : chaque tâche s'y appuie.
- Les « Ce qui change les tâches suivantes » de 2.14 et 2.15 qui nomment « le site (phase 3) » parlent du site de la phase 4 : la phase 3 ne touche pas `web/`.

## Phase 3 : coût de la vie

But : ajouter à la comparaison ce que le foyer dépense de chaque côté de la rivière : le loyer de son quartier, l'électricité et le chauffage, les taxes de vente sur un panier estimé, l'auto, le transport en commun et les jours de télétravail de chaque adulte ; puis « au-delà de l'argent », sourcé. Chaque poste suit le chemin des phases 1 et 2 : recherche ou données citées et capturées, cas de référence relevés sur les oracles quand il en existe, calcul testé ligne à ligne, servi par `GET /comparisons`. Ce qui change : la plupart des valeurs sont des prix courants (un loyer, un tarif, le prix de l'essence, une prime d'assurance), avec leur durée de validité (D3), et certaines ne se lisent nulle part et s'estiment (autorité D, méthode dans `docs/methods/`).

Bilan de la phase 2 : [`../research/phase-2.md`](../research/phase-2.md).

### Avant de créer les tâches

Tâches proposées le 2026-11-25 par la tâche 2.16, validées par le mainteneur le 2026-11-26. Décisions prises, chacune reprise dans la tâche qu'elle touche :

- **HardSlice** : `0.3.0-preview.3` a paru avant la phase ; la tâche 3.H l'a mise à niveau et a retiré les contournements qu'elle rend inutiles (fait le 2026-11-26).
- **L'ordre de la file** : E, 3.5, puis 3.1, 3.2, 3.3, 3.4 et 3.6, le logement de bout en bout. 3.5 passe avant 3.1 : elle ne dépend d'aucune donnée, la consigne de `0.3.0-preview.3` en donne la forme, et 3.6 et 3.9 ajoutent alors leurs paramètres à un service déjà groupé. 3.7 et la suite entrent dans la file après 3.6, quand 3.3 aura dit ce que la facture d'électricité compte des taxes.
- **La source des loyers** (spec, question 1) : tranchée par le mainteneur le 2026-11-26, à la fin de 3.1, sur sa recommandation ([`../research/loyers.md`](../research/loyers.md)) : le loyer moyen de l'Enquête sur les logements locatifs de la SCHL, sans correction, par quartier du portail de la SCHL dans la ville (25 à Ottawa, 9 à Gatineau) et par nombre de chambres, et la ville entière par sa subdivision de recensement ; pour 2026, l'enquête d'octobre 2025. Le loyer ne change pas selon que le chauffage est compris ; les cellules de cote « d » s'écrivent, et l'hypothèse le dit.
- **L'assurance auto** (spec, question 2) : tranchée par le mainteneur à la fin de 3.10, sur sa recommandation.
- **Les cas du coût de la vie** : de nouveaux cas pour le logement (3.4) et pour le transport (3.13) ; les taxes de vente ajoutées aux 36 cas existants et aux cas du logement (3.8), comme les prestations en 2.12, puisque le panier dépend du revenu et de la famille. Les 36 cas gardent le loyer de 18 000 $ de leur hypothèse ; le CIOCEIF d'un cas du logement lit le loyer de son quartier. Pour le logement, deux quartiers par côté, la moyenne de la ville et un quartier au loyer au-dessus, et non trois : un loyer n'a pas d'oracle, et le quartier ne change que la ligne du loyer et, côté Ottawa, le CIOCEIF (3.4). Les cas du transport de 3.13 sont retenus tels qu'ils sont proposés.
- **La forme de `HouseholdBudget`** : grouper ses 33 paramètres, sans changer aucun résultat, avant que le logement et le transport en ajoutent (3.5, en tête de la file).
- **La liste des quartiers** : retenue. `GetNeighbourhoods`, une slice de `Housing` qui rend les quartiers et leurs codes pour le formulaire du site, générée avec `hardslice-query --result computed-many` (3.6).
- **Le « Versement spécial pour l'épicerie et l'énergie » du Québec** (2.12, 2.13) : écarté. Il a été versé du 4 au 12 juin 2026, avant la période de juillet 2026 à juin 2027, à qui remplissait les conditions du crédit d'impôt pour solidarité de juillet 2025 à juin 2026 (sa situation au 31 décembre 2024) : un foyer qui s'installe en 2026 n'y a pas droit. Le travail E l'écrit, sourcé, dans les feuilles qui le nomment.
- **La question ouverte 3 de la spec** : tranchée le 2026-11-26 sur la réponse proposée de [`../research/navetteur.md`](../research/navetteur.md), reprise dans la section 3 de la spec. Ses règles restent « À confirmer » jusqu'à la contre-vérification. Aucune tâche n'en dépend.

### Ce que les phases 1 et 2 apprennent à toutes les tâches de la phase 3

- **Revenu Québec refuse l'outil de capture** (HTTP 403), comme LégisQuébec et la RAMQ. Toute source qui refuse l'outil passe par un téléchargement du mainteneur et `tools/capture --file` (complément de D4) : chaque tâche de recherche ou de données qui en a besoin écrit d'abord la liste de ses documents (URL officielle, identifiant de capture, commande), puis s'arrête une seule fois avec `sidehub-cli task blocker`. L'outil ne contourne jamais le blocage d'un site.
- **L'outil de capture** : `--open-details` n'ouvre que les `<details>`, pas les accordéons de scripts (pages de Retraite Québec, 2.11) ; une page trop longue pour une capture d'écran entière se prend avec `--selector` (2.10, le texte reste celui de toute la page). Une tâche qui change l'outil lance `pnpm --dir tools/capture test` (95 tests à la fin de la phase 2) et garde les clés de montants des parcours (2.0).
- **Les prix courants** : un loyer, un tarif, le prix de l'essence, une prime d'assurance portent `validUntil` (`data/README.md`, champ de la citation) ; une fois la date passée, la citation s'affiche « À confirmer » (D3, `Citation`). Un tarif qui change en cours d'année suit la période d'effet de 2.11 (`periods`, `effectiveFrom`, `effectiveUntil`), et le calcul le répartit au mois (D6).
- **Une estimation D** a sa méthode dans `docs/methods/<sujet>.md` (le dossier n'existe pas encore) et une source d'autorité D au registre. Une citation ne nomme qu'une capture (limite relevée en 2.9) : la première tâche qui écrit une estimation faite de plusieurs captures choisit la forme (une source D par méthode, la capture de la valeur retenue, ou un champ qui liste les captures du relevé), l'écrit dans `data/README.md` et la fait vérifier par les tests des citations.
- **Le format de `data/` refuse un texte** : chaque feuille est une valeur citée. Le nom affiché d'un quartier, d'un mode de chauffage ou d'un point d'« au-delà de l'argent » n'en est pas une : la tâche qui en a besoin choisit sa forme et l'écrit dans `data/README.md`.
- **Les juridictions municipales** existent déjà : `Jurisdiction` a `ottawa` et `gatineau` (`data/2026/ottawa/`, `data/2026/gatineau/`), qu'aucun fichier n'utilise encore.
- **Les cas** : les 36 cas sont `captured` par `agent`, aucun n'est contre-vérifié. Un cas qui gagne des lignes repasse à `captured` à la date du jour, avec une note qui les nomme, et `git diff` sur lui ne montre que des ajouts et sa `verification`. Chaque nouvel identifiant de ligne entre d'abord dans la table de `data/reference-cases/README.md`, chaque nouveau champ du foyer dans le README et dans `ReferenceCasesTests` avec ses refus. Un cas a au moins un relevé d'oracle ; une ligne qu'aucun oracle ne calcule (un loyer, un panier) se vérifie par sa feuille et sa citation, et la feuille le dit, comme 2.12 l'a fait pour les lignes intermédiaires des prestations. Les parcours de `tools/capture/flows/` refusent tout foyer qu'ils ne couvrent pas : une tâche de cas les étend, avec leurs pages de test.
- **`hardslice-value-object --fields`** (`0.3.0-preview.3`, tâche 3.H) : un type d'un autre module se nomme par son module, `Taxation.Money`, `Taxation.Rate`, `Taxation.ComputationTrace`, et le template écrit son `using` dans le value object et ses tests ; une liste s'écrit `<Nom>:<Type>[]`, et le template écrit sa copie, ses refus et l'égalité élément par élément (`CanadaChildBenefit`, `Reductions:CanadaChildBenefitReduction[]`). Ne jamais aplatir une liste en champs nommés. Ses valeurs valides générées ne suivent pas les règles d'un type (une année, une énumération) : réécrire les tests sur des échantillons partagés du module (`ChildcareSamples`, `BenefitsSamples`). Il ne change pas les champs d'un value object existant : `add-aggregate` (« A field added to an existing value object ») dit comment en ajouter un.
- **Un nouveau module** (`Housing`, `Transportation`) naît d'`add-module`, sans slice si la comparaison l'appelle par le domaine (D6) ; son contrat traduit ses fichiers par `ReferenceReader` (contrat de `Sources`) et se construit au démarrage par `AddSingletonBuiltAtStart` depuis le catalogue du fournisseur ; sa ligne de `Program.cs` va où l'on veut ; un test qui remplace le catalogue lui donne des données valides pour chaque module qui le lit. Un calcul qui demande le résultat d'un autre module (le revenu net, la taille du foyer) le reçoit en paramètre, et `HouseholdBudget` les enchaîne (`Benefits`, entrée 51).
- **Un nouveau poste** choisit son sens (`LineDirection`, `Paid` pour chaque coût de la phase), entre dans `LineItem` et `ComparisonNames` après les postes existants, et ce qu'il reste par an et par mois le compte. Ses hypothèses vont dans `Assumption`, une par choix que la réponse doit dire.
- **`GET /comparisons`** : un nouveau paramètre garde inchangée l'URL des foyers existants (les 36 cas, identiques par HTTP sans lui). Les formes déjà prises : des scalaires plats et facultatifs (`secondIncome`, `secondWorkplace`), un jeton répété (`child`) dont l'erreur se nomme `child[<index>]`, des codes écrits dans `ComparisonNames` et vérifiés par le validateur. Une forme nouvelle se justifie dans le « Résultat ».
- **Les valeurs des fichiers de l'impôt** : `TaxationReferenceTests` vérifie que chaque valeur des dix fichiers de l'impôt et des cotisations est lue (sa liste `FamilyOnly` pour celles des familles) ; un nouveau sujet de `Taxation` (les taxes de vente) dit s'il y entre.
- **Le site est la phase 4** : la phase 3 ne touche pas `web/`. Les « Ce qui change » de 2.14 et 2.15 qui nomment « le site (phase 3) » parlent de la phase 4.
- Le check de fin de phase 2 : 1 951 tests unitaires, 91 d'architecture, 122 d'intégration ; `pnpm --dir tools/capture test` : 95 tests.

### 3.H HardSlice 0.3.0-preview.3 : mise à niveau et retrait des contournements

- [x] Fait le 2026-11-26. En premier, avant 3.1 (demandée par le mainteneur le 2026-11-26).

Contexte : HardSlice `0.3.0-preview.3` est publié sur NuGet.org depuis le 2026-11-26. Il répond au journal des frictions de la phase 2 (arbitrage 30 du backlog HardSlice, PB-121 à PB-128) : `hardslice-value-object --fields` prend une liste (`<Type>[]`) et un type d'un autre module (`<Module>.<Type>`, qui écrit son `using`), `hardslice-query --result computed-many` calcule une liste sans agrégat, `app.StartFailure<TException>()` dans `AppFactory`, la ligne `dotnet new install` à la fin de `dotnet hardslice upgrade` et l'avertissement du check, un `AGENTS.md` généré qui laisse un agent lancer la mise à niveau quand sa tâche le demande (paragraphe des fichiers protégés écrit une phrase par ligne), et la consigne des skills sur la troisième forme d'un service du domaine et les cas tranchés seuls en phase 2. Son essai sur un clone jetable de ce dépôt (commit `90d5f1b`, PB-127) : 8 fichiers HardSlice réécrits, `AppFactory.cs` et `BuiltAtStartTests.cs` mis à jour, un seul conflit, dans `AGENTS.md`.

À lire : `AGENTS.md` (Forbidden), la section `0.3.0-preview.3` de `../hardslice/CHANGELOG.md` et les statuts de PB-121 à PB-127 dans `../hardslice/docs/design/product-backlog.md` (le lire, ne jamais le modifier), `docs/hardslice-friction.md`, puis, après la mise à niveau, les skills `add-aggregate`, `add-module` et `add-slice`.

Travail :
1. **La mise à niveau, seule dans son commit**, comme 2.H : depuis un arbre sans changement, `dotnet tool update hardslice.tool --local --version 0.3.0-preview.3`, `dotnet hardslice upgrade`, puis la ligne `dotnet new install` qu'il imprime. Dans le conflit d'`AGENTS.md`, garder les lignes du template et écrire sur sa propre ligne la précision du mainteneur (la tâche qui demande la mise à niveau est une tâche de ce fichier). Un conflit dans un fichier protégé arrête la tâche. Puis `bash scripts/check.sh`, et un commit `build: upgrade HardSlice to 0.3.0-preview.3` qui liste chaque fichier protégé changé.
2. **`StartFailure`** : le retirer au profit d'`app.StartFailure<ReferenceDataException>()` (PB-123).
3. **`GetSources`** : la régénérer avec `--result computed-many --dto SourceDto` (PB-122), comme 2.H l'a fait pour `CompareHouseholds`, sa réponse HTTP identique.
4. **Les quatre réductions de l'allocation canadienne pour enfants** : `CanadaChildBenefit` redevient une liste (`Reductions:CanadaChildBenefitReduction[]`, PB-121), généré à nouveau, aucun résultat changé. Les autres value objects à liste ou à `using` écrits à la main gardent leur forme (PB-127).
5. **`AGENTS.md`, `docs/architecture.md` et ce fichier** : la version, les exceptions de D6 (une liste sans agrégat n'en est plus une), la phrase de `dotnet new install` que l'outil dit désormais, et ce que les tâches de la phase 3 reprennent (`--fields`, 3.5, 3.6).
6. **Le journal des frictions** : l'en-tête et le statut de chaque entrée, avec le ticket qui la ferme et le contournement retiré, ou pourquoi elle reste ouverte ; une entrée nouvelle pour chaque friction de cette mise à niveau.

Critères d'acceptation : `Directory.HardSlice.props` et `.config/dotnet-tools.json` à `0.3.0-preview.3`, la mise à niveau dans un commit à elle, aucun fichier protégé édité à la main ; les réponses de `GET /sources` et de `GET /comparisons` des 36 cas identiques ; aucune valeur attendue changée ; chaque entrée du journal a son statut à jour ; le check réussit.

#### Résultat

- **La mise à niveau**, seule dans le commit `build: upgrade HardSlice to 0.3.0-preview.3` : `dotnet tool update hardslice.tool --local --version 0.3.0-preview.3`, `dotnet hardslice upgrade` (code 3), puis `dotnet new install HardSlice.Templates@0.3.0-preview.3`, la ligne qu'il imprime. Comme l'essai de PB-127 : 8 fichiers HardSlice réécrits (les skills `add-aggregate`, `add-module` et `add-slice` dans `.claude/` et `.agents/`, `.config/dotnet-tools.json`, `Directory.HardSlice.props`), `AppFactory.cs` (`StartFailure`) et `BuiltAtStartTests.cs` mis à jour sans fusion, un seul conflit, dans `AGENTS.md` : le paragraphe des fichiers protégés, désormais une phrase par ligne, dont les lignes du template sont gardées et la précision du mainteneur réécrite sur sa ligne. Aucun fichier protégé édité à la main. Le dossier non suivi `.hallmark/` (un outil de maquette du mainteneur) a été mis de côté par `git stash` le temps de la mise à niveau, qui refuse tout fichier non suivi (journal). Check juste après : 1 951 tests unitaires, 91 d'architecture, 124 d'intégration (122 plus les deux de `BuiltAtStartTests`).
- **`StartFailure`** supprimé : `ReferenceCatalogTests` et `TaxationReferenceTests` lisent `app.StartFailure<ReferenceDataException>()`.
- **`GetSources` régénérée** par `dotnet new hardslice-query --module Sources --name GetSources --route / --result computed-many --parameters Year:int,Status:string --dto SourceDto`, après avoir sorti la slice et ses tests du projet. La forme générée est celle qu'elle avait à la main ; seul son commentaire d'en-tête change, ses filtres restent facultatifs (`--parameters` n'en génère que d'obligatoires) et ses tests sont repris.
- **`CanadaChildBenefit` régénéré** avec `--fields ...,Reductions:CanadaChildBenefitReduction[]` et `Taxation.Money` : ses quatre champs nommés redeviennent une liste, dont la dernière réduction vaut pour son nombre d'enfants ou plus ; la traduction refuse toujours un fichier qui n'en a pas quatre. Les autres value objects à liste ou à `using` écrits à la main gardent leur forme (PB-127).
- **Réponses identiques** : les 51 réponses de l'API (les comparaisons des 36 cas, avec et sans lieu de travail, `GET /sources` et ses filtres, les 400), comparées octet pour octet avant et après, au `traceId` près. Aucun cas ni aucune valeur attendue changés.
- **`docs/architecture.md`** : complément de D6 du 2026-11-26 (liste calculée générée, listes et types d'un autre module dans `--fields`, troisième forme d'un service du domaine, consigne des cas de la phase 2). **`AGENTS.md`** : la version `0.3.0-preview.3`, les exceptions de D6 (plus aucune query écrite à la main), la ligne `dotnet new install` que l'outil imprime désormais, la carte de `Sources`. **Ce fichier** : la règle de `--fields` de la phase 3, les tâches 3.5 et 3.6.
- **Journal des frictions** : l'en-tête dit le passage à `0.3.0-preview.3`, et qu'une friction qui revient se compte sur sa première entrée. 38 statuts mis à jour. Fermées, contournement retiré par cette tâche : la mise à niveau réservée au mainteneur et le conflit d'`AGENTS.md` (PB-125), les templates restés à l'ancienne version (PB-124), `AddSingletonBuiltAtStart` et `StartFailure` (PB-123), la liste calculée de `GetSources` (PB-122), les quatre réductions de l'allocation canadienne pour enfants (PB-121). Fermées pour les suivants, le code gardé tel quel : les listes et les `using` de `--fields` (PB-121, sept entrées). Fermées par la consigne (PB-126) : les records privés d'un service, le value object qui porte les étapes d'une trace, le champ ajouté, le filtre qui en exige un autre, le filtre répété, le filtre d'une énumération, la classe des codes, le lecteur partagé, le module qui prend les résultats des autres, et la forme de `HouseholdBudget`, que 3.5 applique. Fermée sans changement : la section de trésorerie (règle qui marche). Encore ouvertes : PostgreSQL exigé, le courriel sans outbox, l'outil hors .NET, le hook des ressources embarquées, la comparaison d'une slice à son template, le filtre facultatif de `--parameters` (revenu en 3.H, compté sur son entrée de 1.5). Deux entrées nouvelles : la mise à niveau qui refuse un fichier non suivi d'un autre outil, et un champ requis d'un type du domaine que `--fields` ne refuse pas absent.
- Check : 1 956 tests unitaires (cinq de plus pour `CanadaChildBenefit`), 91 d'architecture, 124 d'intégration.

#### Ce qui change les tâches suivantes

- Un value object qui tient une liste ou un type d'un autre module naît de `--fields <Nom>:<Type>[]` et `<Module>.<Type>` ; ne jamais aplatir une liste ni ajouter son `using` à la main.
- Une query qui rend une liste sans agrégat naît de `--result computed-many` (3.6, `GetNeighbourhoods` ; phase 4, `GetHouseholdArchetypes`) ; ses filtres facultatifs se reprennent à la main selon `add-slice`.
- 3.5 suit la troisième forme d'`add-aggregate` : un value object de paramètres par module que `HouseholdBudget` tient.
- Après chaque mise à niveau : la ligne `dotnet new install` qu'imprime `dotnet hardslice upgrade` ; le check avertit si elle est oubliée.

### 3.1 Recherche : les loyers par quartier des deux villes

- [x] Fait le 2026-11-26.

Contexte : la spec (question ouverte 1) laisse à cette recherche le choix de la source des loyers par quartier. La SCHL publie des moyennes par zone (autorité B), sur tous les logements loués, en dessous des loyers affichés que paie un nouvel arrivant ; les rapports de loyers affichés sont privés (autorité C). Le foyer choisit un quartier de chaque côté, ou la moyenne de la ville, un nombre de chambres et si le chauffage est compris (spec, section 3), et le site aura une page par quartier (spec, section 5). D6 prévoit `Neighbourhood` (côté, zone de la SCHL). La tâche établit les règles et capture leurs sources ; elle n'écrit ni donnée de calcul ni code.

À lire : `docs/product/spec.md` (sections 3, 5 et 9), `docs/architecture.md` (D1, D3, D4 et son complément, D6), `data/README.md`, `tools/capture/README.md`, `docs/research/navetteur.md` (le modèle d'une recherche), le « Résultat » de 2.10 (le CIOCEIF et le loyer).

Travail :
- `docs/research/loyers.md` (en français) : pour chaque question, ce que disent les sources (au registre), le texte exact et sa capture, le niveau d'interprétation justifié, et ce qui reste à confirmer. Au moins :
  1. **Les sources candidates**, chacune avec son autorité, ce qu'elle mesure (tous les logements loués, les loyers affichés, les nouveaux baux), son découpage géographique, ses nombres de chambres, la date de son relevé et de sa publication, sa fiabilité publiée (une donnée supprimée, une cote de qualité), ses conditions de reproduction, et le loyer qu'elle donnerait pour 2026 (l'enquête d'octobre 2025, celle d'octobre 2026, un relevé mensuel). À chercher en premier : l'Enquête sur les logements locatifs de la SCHL et son portail de l'information sur le marché de l'habitation (zones et sous-zones de la RMR d'Ottawa-Gatineau, partie de l'Ontario et partie du Québec) ; les données de loyers de Statistique Canada ; au moins deux rapports de loyers affichés publiés, avec leur méthode ; ce que publient la Ville d'Ottawa et la Ville de Gatineau.
  2. **Le découpage en quartiers** : la liste que le site proposera de chaque côté, le lien de chaque quartier avec les zones de la source retenue, et ce que vaut « la moyenne de la ville ».
  3. **Le chauffage et l'électricité compris ou non** dans le loyer : ce que chaque source distingue, pour que le poste « Électricité et chauffage » (3.3) ne compte rien deux fois.
  4. **L'écart entre une moyenne de tous les logements loués et le loyer d'un nouvel arrivant** : ce que les sources en mesurent, de chaque côté. L'encadrement des loyers du Québec et les règles de l'Ontario sur les hausses de loyer le font varier différemment : les relever, sourcés, pour « au-delà de l'argent » (3.15).
  5. **Ce que le loyer change ailleurs** : le CIOCEIF de l'Ontario (sur le loyer de 2025, que la comparaison suppose égal à celui de l'année, D6), et toute prestation ou tout crédit de chaque côté qui dépend du loyer, trouvé par la recherche, avec ce que 2.10 et 2.11 en ont dit.
  6. **Une recommandation**, et ce qu'elle donnerait comme autorité, interprétation et niveau affiché : une source B seule, une source C seule, ou la source B corrigée par un écart publié (interprétation 2, ou estimation D avec sa méthode).
- Capturer chaque source avec `tools/capture`, en français d'abord, et l'ajouter au registre. Une source qui refuse l'outil : la liste au mainteneur, une seule fois (plus haut).
- La fin du document, pour 3.2 : les valeurs à écrire (chemins proposés, sources, captures, interprétations, `validUntil`), la forme proposée du nom d'un quartier, les cas proposés pour 3.4, et la réponse proposée à la question ouverte 1 de la spec, sans modifier la spec.
- La recherche finit par sa recommandation et s'arrête une fois avec `sidehub-cli task blocker` pour la décision du mainteneur (la source, le découpage, le chauffage). Sa décision s'écrit ensuite dans le « Résultat », dans « Avant de créer les tâches », et dans la spec s'il tranche la question 1.

Critères d'acceptation :
- Chaque source candidate a sa capture, ou dit pourquoi elle n'en a pas.
- Le découpage en quartiers est proposé des deux côtés, chaque quartier relié à la source.
- La recommandation est prête pour la décision, et la décision du mainteneur est écrite.
- Le check réussit (le registre est valide).

HardSlice à l'épreuve : rien (recherche et documents). Le dire dans le résumé.

#### Résultat

- **[`../research/loyers.md`](../research/loyers.md)** répond aux six questions, avec 17 captures du 2026-11-26 et 17 sources nouvelles au registre (101 en tout) : les six tableaux du portail de la SCHL (quartiers, subdivisions de recensement et zones, de chaque côté), sa méthode d'enquête, son Rapport sur le marché locatif 2025 et sa mise à jour de mi-année 2026 (B) ; Zumper à Ottawa et à Gatineau (C, en anglais, aucune page française) ; les règles de hausse de l'Ontario, l'avis au nouveau locataire et les pourcentages 2026 du TAL, le programme Allocation-logement et son cadre normatif (PDF), les questions et réponses de l'ARC sur le CIOCEIF (A). Chaque citation du document a été comparée au `text.txt` de sa capture.
- **Ce qui refuse l'outil ou qu'il ne lit pas**, sans contournement : Statistique Canada (HTTP 403, le tableau 46-10-0092-01 des loyers demandés n'existe qu'en CSV, et le PDF du Quotidien ne porte pas les montants d'Ottawa-Gatineau), Rentals.ca (403), liv.rent (405), les classeurs Excel de la SCHL (le loyer des logements vacants, l'univers) et l'onglet de chaque marché de son rapport 2025. Leurs chiffres éclairent la section 4 avec leur adresse, sans entrer dans aucune donnée. Le site principal de la SCHL n'affiche son texte qu'avec `--selector h1`. Les deux villes ne publient aucune mesure des loyers à elles.
- **Décision du mainteneur, le 2026-11-26**, sur la recommandation :
  1. **La source** : le loyer moyen de l'Enquête sur les logements locatifs de la SCHL (B, interprétation 1, « Officiel » après contre-vérification), sans correction ; pour 2026, l'enquête d'octobre 2025, `validUntil` 2026-12-31 ; celle d'octobre 2026 servira 2027. C'est le loyer de tous les logements loués des immeubles locatifs privés de 3 logements ou plus ; un nouvel arrivant paie le plus souvent de 15 % à 30 % de plus, des deux côtés, mais les sources (logements vacants de la SCHL, loyers demandés de Statistique Canada, Zumper) ne s'accordent pas sur le côté où l'écart est le plus grand : aucune correction n'est robuste. L'hypothèse du poste le dit, et 3.15 donne l'écart mesuré et les règles de hausse.
  2. **Le découpage** : les quartiers du portail de la SCHL qui sont dans la ville et publient au moins un loyer, 25 à Ottawa et 9 à Gatineau (tables de la section 2), plus la moyenne de la ville, lue dans sa subdivision de recensement (Ottawa (CV), Gatineau (V)), et non dans le total de la partie de la RMR. Pas de zones : leur lien avec les quartiers n'est plus utile.
  3. **Le chauffage** : aucune source ne distingue un loyer chauffage compris (la SCHL ne fait aucun rajustement) ; le loyer ne change pas selon le choix du foyer, seul le poste « Électricité et chauffage » le lit.
  4. **Les cotes « d »** (5 cellules, une à Ottawa, quatre à Gatineau) : écrites comme les autres, et l'hypothèse du poste le dit. Une cellule supprimée (`**`) manque.
- **La question ouverte 1 de la spec** est tranchée, et la spec le dit.
- **Ce que le loyer change ailleurs** : seulement le CIOCEIF de l'Ontario. Tous les loyers d'Ottawa de la section 2 tombent dans la même branche de son calcul : aucun cas sous la moyenne n'est ajouté en 3.4. Le couple de 3.4 n'en a pas, quel que soit le quartier. L'Allocation-logement du Québec dépend du loyer, mais sous des revenus de 24 800 $ à 48 840 $ : hors de la v1, aucun cas n'y a droit.

#### Ce qui change les tâches suivantes

- **3.2** suit la section « Pour 3.2 » de `loyers.md` : `data/2026/ottawa/rent.json` et `data/2026/gatineau/rent.json`, en dollars par mois, `cityAverage` et `neighbourhoods.<code>` par nombre de chambres (`studio`, `oneBedroom`, `twoBedrooms`, `threeBedroomsOrMore`), cités sur les captures de 3.1 (`schl-loyers-subdivisions-*`, `schl-loyers-quartiers-*`), interprétation 1, `validUntil` 2026-12-31 ; 84 loyers à Ottawa, 21 à Gatineau, plus les moyennes. Aucune estimation D, aucune méthode dans `docs/methods/`. Le nom d'un quartier : sa clé camelCase dans `data/`, son code kebab-case dans l'API, son nom affiché et son nom de la SCHL dans le contrat de `Housing`, avec le test qui les rapproche ; 3.2 l'écrit dans `data/README.md`.
- **3.3** ne retranche rien du loyer quand le chauffage est compris : le poste ne compte alors que l'électricité hors chauffage. Il cherche la part des logements loués chauffage compris de chaque côté (source B), pour l'hypothèse.
- **3.4** : Orléans (Es)t/Ottawa (zones rurales Est) (nom écrit tel quel par la SCHL) et Le Plateau sont les quartiers au-dessus de la moyenne ; les loyers des huit cas sont dans la section « Pour 3.4 » de `loyers.md`.
- **3.6** : `Neighbourhood` tient son côté, son code et son nom, sans zone de la SCHL. Un quartier sans loyer publié pour le nombre de chambres du foyer suit la règle de 3.2 et 3.6. Les hypothèses du poste « Loyer » : ce que mesure la SCHL (tous les logements loués, en dessous d'un loyer affiché), le chauffage mêlé dans la moyenne, une cote « d ».
- **3.15** reprend la section 4 de `loyers.md` : l'écart mesuré, le taux légal de l'Ontario et ses exemptions, l'avis au nouveau locataire et les pourcentages du TAL.

### 3.2 Données 2026 : les quartiers et leurs loyers

- [x] Fait le 2026-11-26.

Contexte : les loyers de la source retenue en 3.1, par quartier et par nombre de chambres, des deux côtés, et la moyenne de chaque ville. La tâche relève, cite et capture ; elle n'écrit aucun calcul.

À lire : `docs/research/loyers.md` et la décision du mainteneur, `data/README.md`, `tools/capture/README.md`, `docs/architecture.md` (D1, D3, D4).

Travail :
- Écrire les loyers dans les fichiers de leur sujet, par exemple `data/2026/ottawa/rent.json` et `data/2026/gatineau/rent.json` (ou le sujet que 3.1 propose) : par quartier, puis par nombre de chambres, et la moyenne de la ville, chaque loyer avec sa citation et sa `validUntil` si c'est un prix courant.
- Le nom d'un quartier : la forme proposée par 3.1 (par exemple sa clé camelCase dans `data/`, et son nom affiché dans le domaine de `Housing` ou dans un fichier à part), écrite dans `data/README.md` avec le contrôle de test qu'elle demande.
- Une estimation D, si la décision de 3.1 en demande une : sa méthode dans `docs/methods/`, sa source D au registre, et la forme de ses captures (plus haut), avec ses tests.
- Un quartier sans loyer publié pour un nombre de chambres (donnée supprimée par la source, fiabilité trop faible) n'est jamais estimé par l'agent : il manque, et le « Résultat » dit comment le calcul devra le traiter (la moyenne de la ville en hypothèse dite, ou un 400), à décider en 3.6.
- Compléter le registre ; recapturer sous un nouvel identifiant toute page de 3.1 dont la citation demande une autre zone.

Critères d'acceptation : ceux de la tâche 1.6, pour ces valeurs ; chaque prix courant a sa date de fin de validité ; le « Résultat » donne la table des loyers et la liste des quartiers sans loyer.

HardSlice à l'épreuve : comme 1.6. Noter si le format ou le catalogue empêchent d'écrire une valeur légitime (le nom d'un quartier, une estimation de plusieurs captures).

#### Résultat

- **Fichiers** : `data/2026/ottawa/rent.json` et `data/2026/gatineau/rent.json`, les premiers des juridictions municipales, selon la section « Pour 3.2 » de [`../research/loyers.md`](../research/loyers.md) et la décision du mainteneur : `cityAverage` et `neighbourhoods.<clé>`, chacun par nombre de chambres (`studio`, `oneBedroom`, `twoBedrooms`, `threeBedroomsOrMore`), en dollars par mois. 84 loyers de 25 quartiers à Ottawa, 21 de 9 quartiers à Gatineau, et les 4 loyers de la moyenne de chaque ville : 113 valeurs citées, comme 3.1 les comptait. Les fichiers sont écrits depuis le `text.txt` des captures, ligne par ligne, et non recopiés à la main.
- **Citations** : les quatre sources et captures de 3.1 (`schl-loyers-subdivisions-ottawa`, `schl-loyers-subdivisions-gatineau`, `schl-loyers-quartiers-ottawa`, `schl-loyers-quartiers-gatineau`, capturées le 2026-11-26), autorité B, interprétation 1, `recordedOn` 2026-11-26, statut `captured` par `agent`, et `validUntil` 2026-12-31 sur chaque loyer (un prix courant, D3). La citation copie la ligne du tableau depuis son nom jusqu'à la colonne du loyer (`"Alta Vista 1 292 a 1 605 b"`), la moyenne de la ville comprise : une précision de la citation type de 3.1, qui donnait toute la ligne de la ville à ses quatre loyers, pour que la dernière cellule de chaque citation soit son loyer. La justification nomme la cote de chaque loyer, et pour les cinq cotes « d » la décision du mainteneur. Aucune page n'a eu à être recapturée : chaque citation est dans le texte de sa capture. Aucune source nouvelle au registre (101).
- **Aucune estimation D**, aucune méthode dans `docs/methods/` : la décision de 3.1 n'en demande pas.
- **Le nom d'un quartier**, écrit dans `data/README.md` (« Loyers et quartiers ») : la clé dans `data/` dérive mécaniquement du nom de la ligne de la SCHL (sa partie avant la première barre oblique, sans parenthèses ni accents, en camelCase : `orleansEst`, `quartierChinois`, `lacDesFees`) ; le nom de la SCHL est au début de la `quote` de chaque loyer ; le code de l'API est la clé en kebab-case, et le nom affiché ira dans le contrat de `Housing` (3.6). La règle de dérivation remplace les clés libres que 3.1 proposait (`quartierChinoisHintonburg` y devient `quartierChinois`) : elle se vérifie sans table à tenir.
- **Le contrôle de test** : `RentTables` (tests unitaires, à côté d'`EffectivePeriods`), que `ReferenceDataTests` lance sur les vraies données, vérifie chaque fichier `rent` : sa forme, `validUntil` sur chaque loyer, la citation qui s'arrête à la colonne du loyer et dont la dernière cellule est la valeur, les loyers d'une ligne cités sur la même ligne, source et capture, la clé dérivée du nom de la ligne, la moyenne de la ville présente ; `RentTablesTests` couvre sa règle de clé et chacun de ses refus (20 tests). Le test des vraies données compte aussi les quartiers (25 et 9), les loyers (84 et 21), les cotes « d » (5) et les moyennes des villes.

Loyers mensuels moyens d'octobre 2025, avec leur cote ; `**` : supprimé par la SCHL, absent du fichier.

| Ottawa : clé | Nom de la SCHL | Studio | 1 ch. | 2 ch. | 3 ch. + |
|---|---|---|---|---|---|
| `cityAverage` | Ottawa (CV) | 1 332 a | 1 597 a | 1 918 a | 2 078 a |
| `altaVista` | Alta Vista | 1 292 a | 1 605 b | 1 907 b | ** |
| `barrhaven` | Barrhaven/Nepean (zones rurales) | ** | ** | ** | 1 997 a |
| `basseVille` | Basse-ville | 1 402 b | 1 780 b | 2 067 c | ** |
| `bayshore` | Bayshore/Crystal Beach/West College | ** | 1 629 c | 1 799 c | 2 029 c |
| `beaconHill` | Beacon Hill/Cyrville | ** | 1 713 a | 1 847 c | 1 795 b |
| `britannia` | Britannia/Lincoln Heights | 1 237 b | 1 420 a | 1 679 a | 2 056 b |
| `carlington` | Carlington | 1 160 a | 1 367 a | 1 556 a | 2 068 b |
| `centreVille` | Centre-ville | 1 358 a | 1 601 a | 2 021 a | 2 413 b |
| `centreVilleOuest` | Centre-ville Ouest/Fisher Park | 1 327 c | 1 692 d | 2 028 c | ** |
| `coteDeSable` | Côte-de-Sable | 1 342 a | 1 611 a | 2 158 b | 2 824 b |
| `glebe` | Glebe | 1 357 b | 1 770 b | 1 992 b | 2 440 c |
| `gloucester` | Gloucester/Orléans (Ouest) | 1 179 a | 1 494 b | 1 921 b | 1 814 b |
| `hamptonPark` | Hampton Park | ** | ** | 1 983 c | ** |
| `huntClub` | Hunt Club/South Keys | 1 007 a | 1 440 a | 1 768 b | 2 284 a |
| `iris` | Iris/Queensway Terrace/Whitehaven | 1 142 a | 1 370 a | 1 635 a | 1 928 b |
| `kanata` | Kanata/Stittsville | 1 847 a | 2 109 a | 2 527 a | ** |
| `knoxdale` | Knoxdale/Merivale/East College | 1 392 a | 1 517 a | 1 800 a | 2 123 a |
| `newEdinburgh` | New Edinburgh/Manor Park/Rockcliffe Park | 1 132 a | 1 354 b | 1 650 b | 1 654 b |
| `orleansEst` | Orléans (Es)t/Ottawa (zones rurales Est) | ** | 2 004 a | 2 465 a | 2 766 a |
| `overbrook` | Overbrook/Castle Heights | 1 168 a | 1 687 b | 2 108 c | 1 608 b |
| `quartierChinois` | Quartier chinois/Hintonburg | 1 341 b | 1 726 a | 2 213 b | ** |
| `vanier` | Vanier | 1 122 b | 1 407 a | 1 518 b | 1 721 c |
| `vieilOttawaSud` | Vieil Ottawa-Sud | 1 319 c | 1 784 b | 2 123 b | 2 077 c |
| `westboroNord` | Westboro Nord/Pré Tunney | 1 461 b | 1 625 b | 2 188 b | ** |
| `westboroSud` | Westboro Sud | 1 196 a | 1 384 a | 1 649 b | ** |

| Gatineau : clé | Nom de la SCHL | Studio | 1 ch. | 2 ch. | 3 ch. + |
|---|---|---|---|---|---|
| `cityAverage` | Gatineau (V) | 1 046 c | 1 360 a | 1 450 a | 1 506 b |
| `centreVille` | Centre-ville | ** | 1 737 b | 1 893 c | 2 302 d |
| `duMoulin` | Du Moulin | ** | ** | 1 303 c | 1 233 c |
| `lacDeschenes` | Lac-Deschênes | 1 282 b | ** | ** | 1 927 d |
| `lacDesFees` | Lac-des-Fées/Mont-Bleu/Hautes-Plaines | 895 d | 1 153 b | 1 218 b | ** |
| `lePlateau` | Le Plateau | 1 598 a | 1 658 a | 1 771 a | 2 007 b |
| `lesGolfs` | Les Golfs | ** | 1 746 a | 2 169 b | ** |
| `massonAngers` | Masson-Angers | ** | ** | ** | 1 830 a |
| `riviereBlanche` | Rivière-Blanche | ** | ** | 1 448 c | ** |
| `riviereGatineau` | Rivière-Gatineau/Les Rapides | ** | 956 b | 1 158 b | 1 198 d |

**Les quartiers sans loyer publié**, par nombre de chambres (16 cellules à Ottawa, 15 à Gatineau, jamais estimées) :

| Nombre de chambres | Ottawa | Gatineau |
|---|---|---|
| Studio | `barrhaven`, `bayshore`, `beaconHill`, `hamptonPark`, `orleansEst` | `centreVille`, `duMoulin`, `lesGolfs`, `massonAngers`, `riviereBlanche`, `riviereGatineau` |
| 1 chambre | `barrhaven`, `hamptonPark` | `duMoulin`, `lacDeschenes`, `massonAngers`, `riviereBlanche` |
| 2 chambres | `barrhaven` | `lacDeschenes`, `massonAngers` |
| 3 chambres et plus | `altaVista`, `basseVille`, `centreVilleOuest`, `hamptonPark`, `kanata`, `quartierChinois`, `westboroNord`, `westboroSud` | `lacDesFees`, `lesGolfs`, `riviereBlanche` |

Les moyennes des deux villes sont complètes. Les quartiers des huit cas de 3.4 publient les deux loyers dont ils ont besoin (`orleansEst` : 2 004 $ et 2 766 $ ; `lePlateau` : 1 658 $ et 2 007 $).

- **Comment le calcul devra traiter une cellule absente** (à décider en 3.6) : la recommandation est un 400 qui nomme le champ du quartier, comme la description de 3.6 le prévoit déjà, et non la moyenne de la ville en hypothèse : la moyenne de la ville n'est pas le loyer du quartier, et la mettre à sa place changerait l'écart entre les deux côtés sans que le foyer l'ait choisi. Pour que le site n'offre jamais ce choix, `GetNeighbourhoods` rend avec chaque quartier les nombres de chambres qu'il publie. L'autre choix reste possible : la moyenne de la ville, avec une hypothèse qui le dit.
- `bash scripts/check.sh` : code 0 (2 046 tests unitaires, 21 de plus : `RentTablesTests` et le test des vraies données ; 91 d'architecture, 124 d'intégration). L'empreinte de l'édition change avec les deux fichiers, comme à chaque tâche de données ; aucun calcul ni aucune valeur attendue ne change.
- HardSlice : aucune entrée ajoutée au journal des frictions, rien ne touchait HardSlice (des données JSON et un test de données). Le format de `data/` (propre au dépôt) a permis d'écrire chaque loyer légitime ; le nom d'un quartier, un texte qu'il refuse, n'en a pas eu besoin : la clé se dérive du nom de la SCHL, que la citation porte déjà. Aucune estimation de plusieurs captures n'était à écrire.

#### Ce qui change les tâches suivantes

- **3.4** : `household.annualRent` d'un cas du logement vaut 12 fois `$.neighbourhoods.<clé>.<chambres>` ou `$.cityAverage.<chambres>` de son côté ; les clés des quartiers des cas sont `orleansEst` et `lePlateau`, et le format du logement d'un cas les reprend (en kebab-case si le cas suit l'API).
- **3.6** : `HousingReference` lit `data/<année>/<ville>/rent.json` par ses chemins ; le nom affiché de chaque quartier entre dans le contrat de `Housing`, avec le test qui rapproche chaque clé de son nom, de chaque côté (le nom de la SCHL se lit au début de la `quote`, et `RentTables.KeyOf` en donne la clé). Une cellule absente est la décision de 3.6 (plus haut). La confiance d'un loyer passe à « À confirmer » après le 2026-12-31 (`validUntil`), même contre-vérifié. Les hypothèses du poste nomment les cotes « d » (cinq cellules) et la cote du loyer servi.
- **2027** : l'enquête d'octobre 2026 de la SCHL (décembre 2026) se capture sous de nouveaux identifiants pour `data/2027/<ville>/rent.json`, `validUntil` 2027-12-31 ; un quartier renommé par la SCHL change de clé, et la tâche le dit pour les URL du site.

### 3.3 Données 2026 : l'électricité et le chauffage

- [x] Fait le 2026-11-26.

Contexte : le poste « Électricité et chauffage » de la spec : Hydro Ottawa aux tarifs de la Commission de l'énergie de l'Ontario, et le chauffage, à Ottawa ; Hydro-Québec au tarif D, et le chauffage, à Gatineau. Un tarif fixé par l'organisme est d'autorité A ; la consommation d'un logement ne l'est pas : elle se mesure (B) ou s'estime (D). Le loyer peut comprendre le chauffage (3.1). La tâche relève, cite et capture ; elle n'écrit aucun calcul.

À lire : `data/README.md` (la période d'effet), `docs/research/loyers.md` (chauffage compris ou non), `docs/product/spec.md` (section 3), `docs/architecture.md` (D1, D3, D6 : un tarif qui change en cours d'année porte sa période d'effet et se proratise au mois).

Travail :
- Relever pour 2026 : les tarifs d'électricité résidentiels d'Ottawa (prix de l'électricité, frais de livraison d'Hydro Ottawa, frais fixes, et ce que la facture retranche ou ajoute, un rabais de l'Ontario compris s'il s'applique) et le tarif D d'Hydro-Québec (redevance d'abonnement, prix par tranche), chacun avec ses périodes d'effet ; les modes de chauffage courants des logements loués de chaque côté (source B), et le tarif de l'énergie de chauffage qui l'emporte de chaque côté s'il n'est pas l'électricité.
- La consommation d'un logement loué, par nombre de chambres et mode de chauffage : chercher une source B (Hydro-Québec, Ressources naturelles Canada, Statistique Canada, la Commission de l'énergie de l'Ontario) ; à défaut, une estimation D, avec sa méthode dans `docs/methods/`.
- Les taxes de vente de la facture (TVH à Ottawa, TPS et TVQ à Gatineau) : dire si le poste les compte, pour que le panier de 3.7 ne les compte pas une seconde fois.
- Écrire les fichiers (par exemple `data/2026/ottawa/electricity.json` et `data/2026/gatineau/electricity.json`) et compléter le registre.

Critères d'acceptation : ceux de la tâche 1.6, pour ces valeurs ; les périodes d'effet couvrent l'année 2026 ; le « Résultat » dit quelle part du poste est un tarif (A) et quelle part une consommation mesurée ou estimée, et ce que le poste compte des taxes.

HardSlice à l'épreuve : comme 1.6. Noter si le format manque d'une forme (une tranche de consommation, une période d'effet qui ne suit pas l'année civile).

#### Résultat

- **Recherche** : [`../research/electricite-chauffage.md`](../research/electricite-chauffage.md), et la décision du mainteneur du 2026-11-26 : les six recommandations de sa section 7, retenues telles quelles.
- **Fichiers**, chaque montant en dollars et chaque prix par unité (kWh, m³) en dollars :
  - `data/2026/ottawa/electricity.json` : `periods`, trois périodes (novembre 2025 à avril 2026, mai à octobre 2026, novembre 2026 à avril 2027), chacune avec `tierOneThreshold` (kWh par mois : 1 000 l'hiver, 600 l'été), `tierOnePrice`, `tierTwoPrice` et `ontarioElectricityRebateRate` (0,235 puis 0,157) ; `delivery` (frais de service mensuels de 39,20 $, avenants des comptes d'écart, compteurs intelligents, basse tension, transport réseau et raccordement) ; `regulatory` (marché de gros, recouvrement de capacité, protection des tarifs ruraux, frais mensuels de 0,25 $ du service d'approvisionnement standard) ; `totalLossFactor` (1,0332). Le barème d'Hydro Ottawa de 2026 vaut toute l'année, sans l'avenant du revenu perdu ni celui de l'ajustement global (clients hors de la grille tarifaire réglementée).
  - `data/2026/gatineau/electricity.json` : `firstBlockDailyKwh` (40) et `periods`, deux périodes (avril 2025 à mars 2026, avril 2026 à mars 2027), chacune avec `dailyAccessFee` (0,46154 $), `firstBlockPrice` et `remainingPrice`.
  - `data/2026/ottawa/natural-gas.json` : le tarif 1 d'Enbridge Gas (zone EGD), `periods`, les quatre trimestres de 2026, chacun avec `monthlyCustomerCharge` (27,69 $), `deliveryBlocks` (tranches `{ upTo, price }` en m³ par mois : 30, 85, 170, puis le reste), `transportationCharge`, `commodityCharge` et `costAdjustment` (l'avenant C, un crédit au premier semestre) ; `heatingValueMegajoulesPerCubicMetre` (39,08, celui que la CEO prend pour passer du m³ au GJ). Les trois premiers trimestres viennent des décisions de la CEO, trouvées dans son répertoire de documents réglementaires (`rds.oeb.ca`, qui répond à l'outil), le dernier de l'avis d'Enbridge d'octobre 2026.
  - `data/2026/ottawa/energy-use.json` et `data/2026/gatineau/energy-use.json` : `apartmentAverage`, la consommation moyenne d'énergie d'un appartement de la province en 2023, toutes sources, en GJ par an, par utilisation finale (`spaceHeating`, `waterHeating`, `appliances`, `lighting`, `spaceCooling`) : Ontario 25,07, 12,74, 8,10, 2,02 et 0,89 ; Québec 36,65, 10,57, 14,03, 3,28 et 0,84.
  - `data/2026/federal/sales-tax.json` (`gstRate`, 0,05), `data/2026/ontario/sales-tax.json` (`hstRate`, 0,13) et `data/2026/quebec/sales-tax.json` (`qstRate`, 0,09975), tous trois cités de la page de l'ARC.
- **Registre** : 20 sources de plus (121), dont les trois décisions trimestrielles de la CEO pour Enbridge (`oeb-enbridge-qram-2026-01`, `-04`, `-07`, autorité A, en anglais) ; 20 captures du 2026-11-26. 126 valeurs citées, statut `captured` par `agent`, sans `validUntil` : un tarif porte sa période d'effet et ne vieillit pas dans sa période (seul un prix affiché, comme un loyer, a une fin de validité).
- **Ce qui est un tarif (A)** : tous les prix, frais, seuils, remises et taux de taxe, fixés par la CEO, Hydro-Québec, le règlement 363/16 de l'Ontario ou l'ARC. Hydro Ottawa et Enbridge sont d'autorité A (décision 5) : ils facturent ce que la CEO fixe ou leur approuve. **Ce qui est une consommation mesurée (B)** : `apartmentAverage`, de la Base de données complète sur la consommation d'énergie de RNCan (2023), interprétation 2 (l'énergie de l'année divisée par le nombre de ménages). Aucune estimation D, aucune méthode dans `docs/methods/` : la même consommation vaut pour tout nombre de chambres (décision 1), et l'hypothèse du poste le dira.
- **Ce que le poste compte des taxes** : la TVH à Ottawa, sur toute la facture d'électricité après la remise de l'Ontario, et sur la facture de gaz ; la TPS et la TVQ sur la facture d'Hydro-Québec. Le panier de 3.7 écarte donc l'électricité et le chauffage.
- **Interprétations 3** : le seuil d'été de 600 kWh, lu sur la page d'Hydro Ottawa sans année ; les prix de l'hiver 2025-2026 appliqués à l'été 2026 (la CEO ne change ses prix que le 1er novembre) ; le frais de transport à Dawn exclu (il ne vise pas un client qui achète son gaz à Enbridge, comme l'avis d'octobre le montre) ; la fin de la période d'octobre 2026 en décembre (mécanisme trimestriel) ; le pouvoir calorifique de 39,08 MJ/m³ ; les frais du service d'approvisionnement standard.
- **Écartés** : le prix selon l'heure de consommation et celui de nuit très bas (décision 3, le plan par palier) ; les ajustements uniques d'Enbridge de juillet et d'octobre 2026 (comptes d'écart de 2024 et bénéfices de 2025), qui soldent des années passées, comme l'avenant du revenu perdu d'Hydro Ottawa.
- **Le format de `data/` suffit**, rien de nouveau : une tranche par jour (`firstBlockDailyKwh`), des seuils qui changent selon la saison et des périodes qui ne suivent pas l'année civile (novembre à avril, avril à mars) s'écrivent avec `periods` ; les tranches de gaz par mois s'écrivent `{ upTo, price }` comme celles de l'impôt.
- `bash scripts/check.sh` : code 0 (2 046 tests unitaires, 91 d'architecture, 124 d'intégration, aucun de plus : aucun module ne lit encore ces fichiers). L'empreinte de l'édition change avec les huit fichiers ; aucun calcul ni aucune valeur attendue ne change.
- HardSlice : aucune entrée ajoutée au journal des frictions, rien ne touchait HardSlice (des données JSON et un document de recherche).

#### Ce qui change les tâches suivantes

- **3.4** : le mode de chauffage d'un cas sans chauffage compris est fixé de chaque côté (décision 2) : le gaz naturel d'Enbridge à Ottawa, l'électricité d'Hydro-Québec à Gatineau, pour le chauffage des locaux et de l'eau. Avec chauffage compris, le poste ne compte que `appliances`, `lighting` et `spaceCooling`, à l'électricité. La consommation ne dépend pas du nombre de chambres. Aucun calculateur de facture n'a répondu à l'outil (celui de la CEO est sur `oeb.ca`, celui d'Hydro-Québec demande une adresse) : les lignes de l'électricité et du gaz se vérifient par leur feuille et leurs citations, sauf un oracle trouvé alors.
- **3.6** : `HousingReference` lit ces fichiers par leurs chemins et vérifie que leurs périodes couvrent l'année. Le calcul passe des GJ aux kWh par la définition du kWh (3,6 MJ) et aux m³ par `heatingValueMegajoulesPerCubicMetre` ; il répartit la consommation de l'année par mois pour les tranches mensuelles de l'Ontario et d'Enbridge, et par jour pour la tranche de 40 kWh du tarif D (une répartition à décider et à dire dans les hypothèses, par exemple uniforme sur l'année). La facture d'Hydro Ottawa applique le facteur de perte à l'électricité et à une partie des frais par kWh (à confirmer sur l'exemple de facture d'Hydro Ottawa, à capturer) ; la remise de l'Ontario se retranche avant la TVH. Les hypothèses du poste disent que la consommation est celle d'un appartement moyen de la province, toutes sources, et que le plan par défaut de l'Ontario est selon l'heure de consommation.
- **3.7** : `sales-tax.json` existe pour les trois juridictions ; le panier y ajoute ses valeurs, et n'y compte ni l'électricité ni le chauffage.
- **2027** : les prix de la CEO du 1er novembre 2027, le tarif D du 1er avril 2027, les quatre trimestres d'Enbridge de 2027 (les décisions dans `rds.oeb.ca`, recherche `CaseNumber:<dossier>`), et la base de RNCan de l'année la plus récente, sous de nouvelles captures.

### 3.4 Cas de référence et oracles 2026 : le logement

- [ ] À faire.

Contexte : la vérité contre laquelle le calcul du logement sera testé (D5) : le loyer d'un quartier, l'électricité et le chauffage, et le CIOCEIF qui lit ce loyer.

À lire : `data/reference-cases/README.md`, les feuilles de la phase 2, les données de 3.2 et 3.3, `tools/capture/README.md` et `tools/capture/flows/`, `docs/architecture.md` (D5).

Travail :
- Le format d'abord : le logement dans le foyer d'un cas (le quartier de son côté, ou la moyenne de la ville, le nombre de chambres, le chauffage compris ou non, le mode de chauffage), avec ses refus dans `ReferenceCasesTests` ; les identifiants des lignes du logement (par exemple `housing.*` et `electricity.*`) dans la table du README, avec leurs sources ou leurs formulaires, sans préfixe dans un couple (le logement du foyer, comme `childcare.*`) ; `household.annualRent` d'un cas du logement est le loyer de son quartier, que le CIOCEIF lit.
- Des cas, validés par le mainteneur le 2026-11-26 : une personne seule de 55 000 $ dans un logement d'une chambre, chauffage compris ; un couple de 85 000 $ et 55 000 $ avec deux enfants de 1 et 3 ans en garde subventionnée, dans un logement de trois chambres, chauffage non compris ; chacun des deux côtés, à la moyenne de la ville et dans un quartier au loyer au-dessus, parmi ceux de 3.2 : huit cas (décision du mainteneur du 2026-11-26). Si un quartier au loyer en dessous de la moyenne fait passer le CIOCEIF de la personne seule d'Ottawa dans une autre branche de son calcul (le loyer qui le limite), ajouter ce cas côté Ottawa et le justifier dans la feuille ; sinon, le dire dans le « Résultat ». Chaque cas reprend ses lignes d'impôt, de garde et de prestations du cas existant du même foyer, ligne à ligne, sauf celles que le loyer change (le CIOCEIF), et le dit. Chaque adulte qui travaille a un employeur de son côté.
- Les feuilles et les fichiers de cas, puis les oracles : les calculateurs de facture d'électricité des distributeurs, de la Commission de l'énergie de l'Ontario ou d'Hydro-Québec s'ils couvrent ces logements, et le calculateur de prestations de l'ARC au loyer du cas pour le CIOCEIF, en étendant les parcours. Un loyer n'a pas d'oracle : sa ligne se vérifie par sa feuille et sa citation, et la feuille le dit. Chaque écart de plus d'un dollar s'explique ; une erreur de feuille se corrige avant tout code, en le disant ; un écart inexpliqué arrête la tâche avec la table des écarts.

Critères d'acceptation : les cas et leurs feuilles, chacun avec au moins un relevé d'oracle, chaque ligne couverte par une comparaison d'oracle ou par l'explication de son absence, et aucun écart inexpliqué ; `git diff` sur les cas existants vide ; `pnpm --dir tools/capture test` et le check réussissent.

HardSlice à l'épreuve : rien (outillage et documents).

### 3.5 Comparison : les paramètres de `HouseholdBudget` groupés

- [x] Fait le 2026-11-26.

Contexte : `HouseholdBudget` prend 33 paramètres, passés dans l'ordre par `ComparisonReference` (journal des frictions, entrées de 2.H, 2.8, 2.14 et 2.15 ; bilan de la phase 2, section 3). Le logement et le transport en ajouteraient chacun plusieurs. Le bilan recommande de les grouper d'abord, sans changer aucun résultat, et `BenefitsParameters` montre une forme : un value object des paramètres d'un module pour une année.

À lire : le code de `Comparison` (`HouseholdBudget`, `ComparisonReference`, leurs tests), les entrées du journal citées, le skill `add-aggregate` (« A computation that composes several value objects »), `docs/architecture.md` (D6 et ses compléments).

Travail :
- Choisir la forme selon la consigne d'`add-aggregate`, dont `0.3.0-preview.3` (tâche 3.H) écrit la troisième forme pour ce cas : une `sealed class` sans état construite une fois au démarrage, qui tient un value object de paramètres par module qu'elle compose (`BenefitsParameters`). Par exemple un value object des paramètres d'une année et de leurs valeurs citées par côté ou par module, généré avec `hardslice-value-object --fields`, que `HouseholdBudget` tient à la place de ses paramètres, ou une `static class` qui les reçoit. Justifier le choix dans le « Résultat », et au journal des frictions ce que la consigne a donné ou n'a pas donné.
- Aucun résultat ne change : tous les cas par les tests, et les réponses de `GET /comparisons` des 36 cas comparées octet pour octet avant et après (au `traceId` près pour un 400).
- Si la forme change ce que le complément de D6 de la tâche 2.H dit de `HouseholdBudget`, une entrée datée de `docs/architecture.md`, reprise dans `AGENTS.md`.

Critères d'acceptation : le constructeur de `HouseholdBudget` prend un paramètre par module ou par côté au plus ; les réponses identiques ; aucune valeur attendue changée ; le check réussit.

HardSlice à l'épreuve : la consigne d'`add-aggregate` sur un service construit une fois des valeurs qu'il compose (entrée de 2.H sur `HouseholdBudget`) ; des value objects qui tiennent d'autres value objects et des listes de valeurs citées, nés de `--fields`.

#### Résultat

- **La forme**, la troisième d'`add-aggregate` (« A computation that composes several value objects ») : `HouseholdBudget` reste une `sealed class` sans état, construite une fois par année au démarrage par `ComparisonReference`, et son constructeur prend un value object par module qu'il compose, quatre en tout au lieu de 33 : `HouseholdBudget(CitedTaxation taxation, CitedChildcare childcare, CitedBenefits benefits, ReferenceEdition edition)`. Le critère « un paramètre par module ou par côté au plus » est tenu par module (`Taxation`, `Childcare`, `Benefits`, `Sources` pour l'édition).
- **Pourquoi ce découpage** : les paramètres d'une année sont un value object de leur module, comme le skill le montre (`TaxationParameters`, `ChildcareParameters`, `BenefitsParameters`). Mais le service lit aussi, à côté d'eux, 19 listes de valeurs citées, dont les citations donnent la confiance de chaque ligne, et aucun domaine de `Taxation`, `Childcare` ou `Benefits` ne dépend de `Domain.Sources` : les y ajouter ferait dépendre trois domaines de `Sources` pour une affaire de la comparaison, et un value object de valeurs citées de plus par module donnerait deux paramètres par module. Elles vont donc dans un value object de `Comparison` par module composé, qui tient les paramètres du module et ses listes : `CitedTaxation` (onze listes, une par situation : résident de chaque côté, navetteur, cas inverse, trésorerie de chacun, couple de chaque côté, parent seul de chaque côté, enfants à Ottawa), `CitedChildcare` (trois) et `CitedBenefits` (cinq). Un découpage par côté a été écarté : l'impôt fédéral, les paramètres d'un couple et ceux des enfants servent aux deux côtés, et un nouveau module (`Housing`, `Transportation`) y ajouterait de toute façon ses paramètres des deux côtés. Une `static class` aussi : chaque comparaison recevrait les mêmes valeurs, construites une fois.
- **Nés de `hardslice-value-object --fields`** : `TaxationParameters` dans `Taxation` (`--fields Year:int,FederalPayroll:FederalPayrollParameters,...`, ses onze parties, toutes de la même année, que `TaxationReference.Parameters(year)` rend), et les trois de `Comparison` (`--fields Parameters:Taxation.TaxationParameters,OntarioResidentValues:Sources.CitedValue[],...`, de même `Childcare.ChildcareParameters` et `Benefits.BenefitsParameters`). Les types de trois autres modules, les listes d'un autre module et leur égalité élément par élément sont sortis du template du premier coup. Écrit à la main, comme le marqueur le demande : le refus d'une partie absente (que `--fields` ne génère pas pour un type du domaine, entrée de 3.H), le refus d'une liste vide de valeurs citées (règle déjà tenue par l'ancien constructeur), l'année commune, l'en-tête de chaque type, et leurs tests sur les échantillons partagés (`TaxationSamples.Parameters()`, `ChildcareSamples`, `BenefitsSamples`, `SourcesSamples`).
- **Le corps de `HouseholdBudget`** ne change pas de calcul : il lit les paramètres par `_taxation.Parameters`, `_childcare.Parameters` et `_benefits.Parameters`, et les valeurs citées par leur nom de situation ; ses 33 champs deviennent trois, et ses records privés gardent leur forme. Ses refus vont là où vit la règle : une partie absente ou d'une autre année des impôts dans `TaxationParameters`, une liste vide ou une valeur absente dans le `Cited<Module>` de sa ligne, une année différente entre modules et l'édition sans l'année dans `HouseholdBudget`, chacun avec son message et son test.
- **Aucun résultat ne change** : aucune valeur attendue modifiée, aucun cas touché ; les tests de `HouseholdBudget` construisent le budget par le même `Build(...)`, dont seul le corps change. Les réponses de `GET /comparisons` des 36 cas, avec et sans lieu de travail, et quatre 400 (année, enfant, `secondWorkplace` sans `secondIncome`, revenu négatif), 76 réponses en tout, comparées octet pour octet avant et après (au `traceId` près pour un 400) : identiques.
- **`docs/architecture.md`** : complément de D6 du 2026-11-26, tâche 3.5 (la forme de `HouseholdBudget`, la place des valeurs citées, ce qu'un nouveau poste ajoute) ; **`AGENTS.md`** : l'exception de D6 sur `HouseholdBudget` remplacée par sa forme, `TaxationParameters` et `TaxationReference.Parameters` dans la carte de `Taxation`, les `Cited<Module>` dans celle de `Comparison`.
- Check : 2 025 tests unitaires (69 de plus : `TaxationParameters`, `CitedTaxation`, `CitedChildcare`, `CitedBenefits` et `TaxationReference.Parameters`), 91 d'architecture, 124 d'intégration.
- HardSlice : une entrée nouvelle au journal (la troisième forme dit où vont les paramètres d'un module, pas les valeurs qui les accompagnent ; l'en-tête et la troisième consigne du template qui ne nomment qu'un agrégat comme porteur ; une liste vide refusée à la main ; le constructeur généré sur une ligne) ; l'entrée de 3.H sur le champ requis d'un type du domaine, revenue ici, le note ; les quatre entrées sur `HouseholdBudget` (2.H, 2.8, 2.14, 2.15) passent à « contournement retiré par la tâche 3.5 ».

#### Ce qui change les tâches suivantes

- 3.6 (`Housing`) : les paramètres d'une année du logement sont un value object de `Housing`, et `HouseholdBudget` gagne un paramètre `CitedHousing` (ses paramètres et les valeurs citées de ses lignes, par côté ou par situation), construit par `ComparisonReference` depuis `HousingReference`. Le constructeur reste à un paramètre par module.
- 3.9 (taxes de vente, dans `Taxation`) : un champ de plus dans `TaxationParameters` et ses listes de valeurs citées dans `CitedTaxation`, selon `add-aggregate` (« A field added to an existing value object ») ; le constructeur de `HouseholdBudget` ne change pas.
- 3.14 (`Transportation`) : comme 3.6, un `CitedTransportation`.
- Les tests de `HouseholdBudget` construisent les `Cited<Module>` par `Taxation(...)`, `Childcare()` et `Benefits(...)` : un nouveau module y ajoute le sien.

### 3.6 Housing : le loyer, l'électricité et le chauffage des deux côtés

- [ ] À faire.

Contexte : les postes « Loyer par quartier » et « Électricité et chauffage » des cas de 3.4, et le CIOCEIF enfin servi par HTTP (2.15).

À lire : comme 2.15, plus les données de 3.2 et 3.3, les cas et feuilles de 3.4, le code de 3.5, le skill `add-module`.

Travail :
- `add-module` : module `Housing` (route `/housing`), enregistré dans `Program.cs` où l'on veut, ajouté à la carte d'`AGENTS.md`.
- Les tests d'abord : les lignes du logement des cas de 3.4, au cent, et leurs oracles à un dollar.
- Avec `hardslice-value-object --fields` (module `Housing`) : le quartier (`Neighbourhood` : son côté, sa zone, son nom), les loyers par nombre de chambres, les tarifs d'électricité et leurs périodes d'effet, la consommation, le coût d'une année et sa trace ; la traduction des fichiers de 3.2 et 3.3 dans le contrat du module, construite au démarrage par `AddSingletonBuiltAtStart` depuis le catalogue du fournisseur.
- `Household` gagne son logement (le nombre de chambres, le quartier de chaque côté ou la moyenne de la ville, le chauffage compris ou non) ; son loyer annuel est celui de son quartier, que le CIOCEIF lit (`AnnualRent`, 2.15). `GET /comparisons` aussi, validés (un quartier inconnu, un nombre de chambres que les données ne couvrent pas : un 400 qui nomme le champ), sous une forme que le site garde dans son URL, justifiée dans le « Résultat ». Sans logement, la réponse reste celle de la phase 2 (les 36 cas identiques par HTTP), le CIOCEIF toujours non servi.
- Deux postes payés, « Loyer » et « Électricité et chauffage », présents seulement avec un logement, chacun avec sa trace, sa confiance et ses hypothèses (la source des loyers et ce qu'elle mesure, la consommation estimée, un quartier sans loyer publié selon la décision de 3.2). L'hypothèse `benefits.ontario-energy-property-rent` disparaît avec un logement.
- Retenue par le mainteneur (2026-11-26) : `GetNeighbourhoods` (`GET /housing/neighbourhoods?year=`), les quartiers de chaque côté et leurs codes, générée avec `hardslice-query --result computed-many --dto NeighbourhoodDto` (complément de D6 de la tâche 3.H).

Critères d'acceptation : les lignes du logement des cas de 3.4 exactes au cent, par les tests et par HTTP ; le CIOCEIF servi avec un logement ; tous les cas précédents toujours verts ; aucune valeur attendue changée ; le check réussit.

HardSlice à l'épreuve : un troisième module né d'`add-module` pendant ce projet, le premier aux données municipales ; des tarifs à périodes d'effet dans des value objects nés de `--fields` (une liste) ; un paramètre d'énumération et des paramètres liés dans la query calculée (entrées de 2.4 et 2.8) ; une deuxième liste générée par `--result computed-many` après `GetSources` (tâche 3.H), si la slice est retenue.

### 3.7 Méthode et données 2026 : les taxes de vente sur un panier estimé

- [ ] À faire.

Contexte : le poste « Taxes de vente » de la spec : la TVH à Ottawa, la TPS et la TVQ à Gatineau, sur un même panier de consommation estimé, avec sa méthode (D3 : une estimation D a sa méthode écrite dans `docs/methods/`). Les taux sont d'autorité A ; le panier se mesure (Statistique Canada, B) ou s'estime. D6 range les taxes de vente dans `Taxation`. Le crédit pour la TPS/TVH, devenu l'ACEBE, est déjà dans les prestations (2.15).

À lire : `data/README.md`, `tools/capture/README.md`, `docs/product/spec.md` (section 3), `docs/architecture.md` (D1, D3, D6), les « Résultat » de 3.3 (ce que le poste électricité compte des taxes).

Travail :
- `docs/methods/panier.md` (en français) : le panier d'un foyer selon son revenu et sa composition, depuis une source B (l'Enquête sur les dépenses des ménages de Statistique Canada, ou mieux trouvé, avec la région la plus proche qu'elle publie) ; les catégories taxables, détaxées et exonérées de chaque côté, et les remboursements au point de vente de la part de l'Ontario de la TVH ; ce qu'un autre poste compte déjà et que le panier écarte (le loyer, l'électricité et le chauffage de 3.3, l'auto et l'essence, le transport en commun, la garde) ; ce que la méthode suppose, et l'indexation d'une enquête d'une autre année si elle en demande une (une indexation publiée, interprétation 2).
- Relever les taux, les règles de chaque catégorie et les parts du panier, chacun cité et capturé, dans les fichiers de leur sujet (par exemple `data/2026/federal/sales-tax.json`, `ontario/sales-tax.json`, `quebec/sales-tax.json`, et le panier dans un sujet à lui). Revenu Québec : téléchargement du mainteneur (plus haut).
- Un panier que la source ne donne pas pour un foyer de la v1 (un revenu, une composition) : la méthode dit comment l'obtenir des valeurs publiées, jamais une valeur inventée.

Critères d'acceptation : ceux de la tâche 1.6, pour ces valeurs ; la méthode est écrite et chaque part du panier citée ; le « Résultat » dit ce que chaque autre poste compte déjà.

HardSlice à l'épreuve : comme 1.6.

### 3.8 Cas de référence 2026 : les taxes de vente

- [ ] À faire.

Contexte : le panier dépend du revenu et de la famille, comme les prestations : ses lignes s'ajoutent aux 36 cas existants et aux cas du logement de 3.4, comme 2.12 l'a fait pour les prestations (proposition, « Avant de créer les tâches »).

À lire : `data/reference-cases/README.md`, `docs/methods/panier.md`, les données de 3.7, le « Résultat » de 2.12.

Travail :
- Les identifiants des lignes des taxes de vente (par exemple `sales-tax.*`) dans la table du README, sans préfixe dans un couple (le panier du foyer), avec leur signe.
- Les lignes dans chaque cas, et une partie à sa feuille (le panier, chaque catégorie, chaque taxe), sans changer aucune ligne existante ; chaque cas qui gagne des lignes repasse à `captured` avec sa note.
- Les oracles : aucun calculateur officiel ne calcule les taxes d'un panier ; chaque ligne se vérifie par la méthode et ses citations, et la feuille le dit. Un calculateur public qui en couvre une part se relève, en étendant les parcours.

Critères d'acceptation : chaque cas a ses lignes de taxes de vente, chacune couverte par une comparaison d'oracle ou par l'explication de son absence ; `git diff` sur les cas existants ne montre que des ajouts, et la `verification` de chaque cas qui en a gagné ; le check réussit.

HardSlice à l'épreuve : rien (documents et cas).

### 3.9 Taxation : les taxes de vente

- [ ] À faire.

Contexte : le poste « Taxes de vente » de tous les cas (3.8), le premier poste fait d'une estimation (D3 : « Estimation » une fois contre-vérifié, jamais « Officiel »).

À lire : comme 2.15, plus `docs/methods/panier.md`, les données de 3.7, les cas de 3.8 et le code de 3.5.

Travail :
- Les tests d'abord : les lignes des taxes de vente de tous les cas, au cent.
- Avec `hardslice-value-object --fields` (module `Taxation`) : les taux et leurs règles, le panier, les taxes d'une année et leur trace ; la traduction des fichiers de 3.7 dans le contrat de `Taxation`, construite au démarrage, et la place des nouveaux sujets dans `TaxationReferenceTests`, dite dans le « Résultat ».
- Un poste payé « Taxes de vente », toujours présent, avec ses hypothèses (le panier estimé, sa méthode, ce qu'il écarte), sa confiance sur ses valeurs citées.

Critères d'acceptation : les lignes des taxes de vente de tous les cas exactes au cent, par les tests et par HTTP ; ce qu'il reste à chaque cas est le revenu brut moins les postes payés plus les postes reçus ; aucune valeur attendue changée ; le check réussit.

HardSlice à l'épreuve : un poste de plus dans un module existant, sur des sujets nouveaux ; la croissance du service du domaine après 3.5.

### 3.10 Recherche : l'auto

- [ ] À faire.

Contexte : le poste « Auto » de la spec : à Ottawa, l'immatriculation, le permis, l'assurance estimée et le carburant ; à Gatineau, l'immatriculation avec la contribution d'assurance de la SAAQ, le permis, l'assurance estimée et le carburant. Le foyer a 0, 1 ou 2 autos et leur kilométrage annuel (spec, section 3). La spec (question ouverte 2) laisse à cette recherche l'estimation de l'assurance, faute de tarif public des assureurs privés. La tâche établit les règles et capture leurs sources ; elle n'écrit ni donnée de calcul ni code.

À lire : `docs/product/spec.md` (sections 3 et 9), `docs/architecture.md` (D3, D4 et son complément), `data/README.md`, `tools/capture/README.md`.

Travail :
- `docs/research/auto.md` (en français), question par question, chacune avec ses sources, ses textes exacts, ses captures et son niveau d'interprétation :
  1. **L'immatriculation et le permis** de chaque côté : les droits, les contributions d'assurance de la SAAQ (selon le véhicule et le lieu de résidence), ce que l'Ontario fait payer chaque année, et ce que paie un nouvel arrivant d'une autre province la première année (pour une note, la v1 calculant une année établie).
  2. **L'assurance** (question 2) : les régimes des deux côtés (le régime public de la SAAQ pour le préjudice corporel au Québec, l'assurance privée de l'Ontario), pour comparer des garanties comparables ; les sources candidates de primes moyennes (les autorités de réglementation de chaque province, les organismes statistiques des assureurs, le Bureau d'assurance du Canada, Statistique Canada), avec leur autorité, leur date et ce qu'elles mesurent ; une recommandation et le niveau qu'elle donnerait (C ou D, avec `validUntil`).
  3. **Le carburant** : le prix au litre de chaque côté (une source B, avec `validUntil`), la consommation d'un véhicule type à supposer (une source A ou B), et ce que le prix comprend déjà des taxes.
  4. **Ce que le poste ne compte pas** (l'achat, l'entretien, le stationnement, les péages s'il y en a) : ce qui change d'un côté à l'autre, et ce que la réponse doit le dire.
- Capturer chaque source, l'ajouter au registre ; une source qui refuse l'outil : la liste au mainteneur, une seule fois.
- La fin du document : les valeurs pour 3.11 (chemins, sources, captures, interprétations, `validUntil`), les oracles (un calculateur de la SAAQ ou de l'Ontario s'il en existe), les cas proposés pour 3.13, et la réponse proposée à la question ouverte 2, sans modifier la spec. La recherche s'arrête une fois avec `sidehub-cli task blocker` pour la décision du mainteneur sur l'assurance.

Critères d'acceptation : chaque mécanisme a sa citation capturée, ou dit pourquoi il n'en a pas et reste « À confirmer » ; la recommandation sur l'assurance est prête pour la décision, et la décision est écrite ; le check réussit (le registre est valide).

HardSlice à l'épreuve : rien (recherche et documents). Le dire dans le résumé.

### 3.11 Données 2026 : l'auto

- [ ] À faire.

Contexte : les valeurs que 3.10 a listées, selon la décision du mainteneur sur l'assurance. La tâche relève, cite et capture ; elle n'écrit aucun calcul.

À lire : `docs/research/auto.md` et la décision du mainteneur, `data/README.md`, `tools/capture/README.md`, `docs/architecture.md` (D3, D4).

Travail :
- Écrire chaque valeur dans le fichier de son sujet (par exemple `data/2026/ontario/vehicle.json`, `data/2026/quebec/vehicle.json`, et le carburant de chaque ville), chaque prix courant avec sa `validUntil` ; une estimation D avec sa méthode dans `docs/methods/` et la forme de ses captures (plus haut).
- Compléter le registre, comme en 1.6.

Critères d'acceptation : ceux de la tâche 1.6, pour ces valeurs ; chaque prix courant a sa date de fin de validité ; le « Résultat » donne leur table.

HardSlice à l'épreuve : comme 1.6.

### 3.12 Données 2026 : le transport en commun et le télétravail

- [ ] À faire.

Contexte : le poste « Transport en commun » de la spec : OC Transpo et le passage vers Gatineau, la STO et le passage vers Ottawa. Les jours de télétravail de chaque adulte ne changent ni l'impôt ni les cotisations (complément de D5) : ils comptent pour les trajets. La tâche relève, cite et capture ; elle n'écrit aucun calcul.

À lire : `data/README.md`, `tools/capture/README.md`, `docs/product/spec.md` (section 3), `docs/architecture.md` (D3, D5 et son complément), `docs/research/navetteur.md` (le lieu de travail).

Travail :
- Relever pour 2026, avec leurs périodes d'effet : les titres d'OC Transpo et de la STO (laissez-passer mensuel ou annuel, passage simple, tarifs selon l'âge, ce qu'un enfant paie), et ce qui vaut entre les deux réseaux (un titre d'un réseau accepté par l'autre, un supplément, une entente de tarif).
- Établir, sourcé, comment le transport en commun se calcule pour un adulte selon son lieu de travail et ses jours au bureau (un laissez-passer, ou des passages simples quand ils coûtent moins), et ce que les jours de télétravail changent au kilométrage d'une auto (le foyer donne son kilométrage, spec, section 3) : une règle de la comparaison, écrite dans le « Résultat » comme une hypothèse à faire valider, jamais une valeur inventée.
- Écrire les fichiers (par exemple `data/2026/ottawa/transit.json` et `data/2026/gatineau/transit.json`) et compléter le registre.

Critères d'acceptation : ceux de la tâche 1.6, pour ces valeurs ; le « Résultat » donne leur table et la règle proposée du télétravail.

HardSlice à l'épreuve : comme 1.6.

### 3.13 Cas de référence et oracles 2026 : l'auto et le transport en commun

- [ ] À faire.

Contexte : la vérité contre laquelle le calcul du transport sera testé (D5).

À lire : `data/reference-cases/README.md`, les feuilles de la phase 2 et de 3.4, les données de 3.11 et 3.12, `tools/capture/flows/`.

Travail :
- Le format d'abord : dans le foyer, les autos (0, 1 ou 2, chacune avec son kilométrage annuel), le transport en commun de chaque adulte et ses jours de télétravail, avec leurs refus dans `ReferenceCasesTests` ; les identifiants des lignes (par exemple `car.*` et `transit.*`) dans la table du README, sans préfixe dans un couple pour les autos du foyer, avec le préfixe `adult-<n>.` pour le transport d'un adulte si le README le choisit.
- Des cas, validés par le mainteneur le 2026-11-26 : une personne seule de 55 000 $ sans auto, en transport en commun, qui travaille de l'autre côté trois jours par semaine ; un couple de 85 000 $ et 55 000 $ avec deux enfants et deux autos de 15 000 km et de 8 000 km ; chacun des deux côtés, avec le logement d'un cas de 3.4. Chaque cas reprend ses autres lignes d'un cas existant du même foyer, et le dit.
- Les feuilles et les fichiers de cas, puis les oracles : un calculateur de la SAAQ ou de l'Ontario, ou des transporteurs, s'il en existe, en étendant les parcours ; une ligne sans oracle se vérifie par sa feuille et sa citation. Chaque écart de plus d'un dollar s'explique.

Critères d'acceptation : les cas et leurs feuilles, chacun avec au moins un relevé d'oracle, chaque ligne couverte par une comparaison d'oracle ou par l'explication de son absence, aucun écart inexpliqué ; `git diff` sur les cas existants vide ; `pnpm --dir tools/capture test` et le check réussissent.

HardSlice à l'épreuve : rien (outillage et documents).

### 3.14 Transportation : l'auto et le transport en commun

- [ ] À faire.

Contexte : les postes « Auto » et « Transport en commun » des cas de 3.13.

À lire : comme 3.6, plus les données de 3.11 et 3.12, les cas et feuilles de 3.13 et le code de 3.6.

Travail :
- `add-module` : module `Transportation` (route `/transportation`), enregistré dans `Program.cs` où l'on veut, ajouté à la carte d'`AGENTS.md`.
- Les tests d'abord : les lignes du transport des cas de 3.13, au cent, et leurs oracles à un dollar.
- Avec `hardslice-value-object --fields` (module `Transportation`) : l'immatriculation, le permis, l'assurance, le carburant, les titres de transport, le coût d'une année de chaque auto et de chaque adulte, avec leur trace ; la traduction des fichiers de 3.11 et 3.12 dans le contrat du module, construite au démarrage.
- `Household` gagne ses autos et, pour chaque adulte, son transport en commun et ses jours de télétravail ; `GET /comparisons` aussi, validés (plus de deux autos, un kilométrage hors des bornes, des jours de télétravail sans lieu de travail ou hors de 0 à 5 : un 400 qui nomme le champ), sous une forme que le site garde dans son URL, justifiée dans le « Résultat » (une auto répétée comme `child`, les jours d'un adulte liés à cet adulte comme `secondWorkplace`). Sans ces champs, la réponse reste celle de 3.9.
- Deux postes payés, « Auto » et « Transport en commun », présents seulement quand le foyer en a, avec leurs hypothèses (l'assurance estimée, le véhicule type, la règle du télétravail).

Critères d'acceptation : les lignes du transport des cas de 3.13 exactes au cent, par les tests et par HTTP ; tous les cas précédents toujours verts ; aucune valeur attendue changée ; le check réussit.

HardSlice à l'épreuve : un quatrième module né d'`add-module` ; une liste dans la chaîne de requête et des paramètres liés à un adulte (entrées de 2.8 et 2.14) ; des listes dans des value objects nés de `--fields` (entrées de 2.5 à 2.15).

### 3.15 Recherche : au-delà de l'argent

- [ ] À faire.

Contexte : la page « Au-delà de l'argent » de la spec (section 5) : ce qui change sans être un montant, chaque point sourcé. Par exemple la langue de l'école, le délai de carence de l'assurance maladie du Québec pour un nouvel arrivant, l'encadrement des loyers, le régime d'assurance auto, la rareté des places en garderie subventionnée, les ponts et le trajet. Ces points ne servent pas au calcul, et le format de `data/` n'accepte que des nombres. Les recherches de 3.1 et 3.10 en ont relevé une part.

À lire : `docs/product/spec.md` (sections 4, 5 et 6), `docs/architecture.md` (D3, D4), `docs/research/loyers.md`, `docs/research/auto.md`, `tools/capture/README.md`.

Travail :
- `docs/research/au-dela-de-l-argent.md` (en français) : pour chaque point, la règle de chaque côté, sa source (au registre), son texte exact et sa capture, ce qu'elle change pour un nouvel arrivant, et sa date. Un point sans source n'entre pas : il se dit, avec ce qui a été cherché.
- La forme que le site (phase 4) lira : un fichier de points cités, hors des fichiers que lit le catalogue ou dans un sujet qu'il accepte, dont un test vérifie que chaque citation est dans sa capture ; ou le document lui-même. La tâche choisit, l'écrit dans `data/README.md` si c'est un fichier, et le dit dans le « Résultat ». Aucune slice : la phase 4 décide comment le site le lit.

Critères d'acceptation : chaque point a sa citation capturée, ou il est écarté avec sa raison ; la forme est choisie et testée si c'est un fichier ; le check réussit.

HardSlice à l'épreuve : rien (recherche et documents), sauf si la forme choisie touche le catalogue. Le dire dans le résumé.

### 3.16 Bilan de la phase 3 et détail de la phase 4

- [ ] À faire.

Contexte : comme 2.16, pour la phase 3.

À lire : ce fichier en entier (les « Résultat »), `docs/research/phase-1.md`, `docs/research/phase-2.md`, les recherches de la phase 3, `docs/hardslice-friction.md`, `docs/architecture.md`, `docs/product/spec.md`.

Travail :
- `docs/research/phase-3.md` (en français), sur le modèle de `phase-2.md` : ce que la chaîne a donné, ce qui attend la contre-vérification du mainteneur (les prix courants et leurs dates de validité d'abord), et un bilan HardSlice qui reprend chaque entrée du journal des frictions de la phase 3, la classe, et dit lesquelles des phases 1 et 2 HardSlice a corrigées entre-temps.
- Détailler la phase 4 dans ce fichier, au même niveau, dans l'ordre des dépendances, en commençant par les foyers types (`GetHouseholdArchetypes`, voir « Phases suivantes »). Ne créer aucune tâche SideHub.

Critères d'acceptation : le bilan cite chaque entrée du journal des frictions de la phase 3 ; la phase 4 est détaillée ; le check réussit.

HardSlice à l'épreuve : le bilan lui-même.

### Les travaux qui attendent une publication ou une décision

Hors de l'ordre de la file : chacun devient une tâche quand son document paraît, ou quand le mainteneur a décidé, et passe avant la tâche suivante de la file. Chacun suit les règles de la phase (les cas qui gagnent des lignes, jamais une valeur indexée par un agent).

- **A. L'Allocation famille de 2027** (paramètres de 2027 de Finances Québec, attendus fin novembre ou en décembre 2026). Relever `$.familyAllowance.periods[1]` de `data/2026/quebec/benefits.json` (`effectiveFrom` 2027-01, `effectiveUntil` 2027-12), au format de `periods[0]` (2.11) ; ajouter ses identifiants à la table du README, puis ses lignes aux quatre familles de Gatineau, qui repassent à `captured`, et les comparer au relevé de Finances Québec de chacune (sa colonne 2026 couvre l'année civile, pas juillet à juin : un nouveau relevé, ou un écart expliqué) ; la calculer dans `Benefits`, répartie au mois sur juillet 2026 à juin 2027, avec le contrôle que les périodes couvrent la période (2.15) ; retirer l'hypothèse `benefits.family-allowance`. Critères : les lignes exactes au cent par les tests et par HTTP, le check. HardSlice à l'épreuve : la première période d'effet traduite et répartie au mois (D6).
- **B. L'ACT propre au Québec de 2026** (annexe 6 du Québec de 2026, janvier 2027). La relever sous un groupe à part de `federal/benefits.json` (par exemple `$.canadaWorkersBenefit.quebec`, 2.10) ; ajouter ses lignes aux cas de Gatineau, qui repassent à `captured`, et les comparer à l'ACT de Finances Québec que leurs feuilles écartaient (832 $ à 30 000 $) ; la calculer dans `Benefits` ; retirer l'hypothèse `benefits.gatineau-no-workers-benefit`.
- **C. Les formulaires de 2026** (ARC et Revenu Québec, début 2027 ; Revenu Québec par téléchargement du mainteneur). Les recapturer sous de nouveaux identifiants, pointer vers eux `forms` des cas et les citations qu'ils couvrent, et faire passer à leur texte les interprétations 3 qu'ils écrivent, sans changer aucune valeur : un formulaire qui contredit une valeur ou une ligne d'un cas arrête la tâche (`sidehub-cli task blocker`) avec l'écart.
- **D. Le supplément de l'ACEBE de 2027**, s'il est adopté : recapturer la loi, pointer vers elle ses cinq citations, puis le servir (décision de 2.10), avec ses lignes dans les cas qu'il touche et le retrait de l'hypothèse `benefits.groceries-2027-supplement`.
- **E. Le « Versement spécial pour l'épicerie et l'énergie » du Québec : l'écarter, sourcé** (décision du mainteneur du 2026-11-26, « Avant de créer les tâches »), en tête de la file. Capturer avec `tools/capture` le bulletin 2026-4 du ministère des Finances du Québec du 25 mai 2026 (`https://cdn-contenu.quebec.ca/cdn-contenu/adm/min/finances/publications-adm/Bulletins/FR/BULFR_2026-4.pdf`, et son document explicatif `BULFR_2026-4_Information_complementaire.pdf`), et l'ajouter au registre ; un site qui refuse l'outil passe par le mainteneur (plus haut). Dans chaque feuille de `docs/reference-cases/2026/` qui le nomme, remplacer « à relever » par la raison de l'écarter, citée et capturée : sa date de versement, ses conditions d'admissibilité, et la période de juillet 2026 à juin 2027 qu'il ne touche pas ; et, dans la feuille, l'écart qu'il explique avec le relevé de Finances Québec, qui le compte dans son année 2026. Les fichiers de cas ne le nomment pas (18 feuilles le nomment, aucun fichier de `data/reference-cases/`) : aucune valeur dans `data/2026/`, aucune ligne de cas, aucun code. Critères : chaque feuille qui le nomme dit pourquoi il est écarté, avec sa capture ; `git diff` sur `data/reference-cases/` vide ; le check réussit. HardSlice à l'épreuve : rien (documents).

  - [x] Fait le 2026-11-26.

  **Résultat**

  - **Captures et registre** : le bulletin 2026-4 et son document explicatif se sont capturés avec l'outil, sans passer par le mainteneur (`cdn-contenu.quebec.ca` répond 200) : `2026-11-26-finances-quebec-bulletin-2026-4` (11 pages) et `2026-11-26-finances-quebec-bulletin-2026-4-information-complementaire` (10 pages), 220 captures en tout. Deux sources de plus au registre (84), d'autorité A, qu'aucune valeur ne cite : `finances-quebec-bulletin-2026-4` et `finances-quebec-bulletin-2026-4-information-complementaire`.
  - **Ce que disent les captures** : un crédit d'impôt remboursable « pour l’année d’imposition 2025 », 100 $ pour une personne seule ou 150 $ pour un couple, plus 50 $ par ménage qui a des enfants mineurs au 1er avril 2026, non réductible selon le revenu ; versé « à compter du 4 juin 2026 », sans demande ; au particulier admissible au crédit d'impôt pour la solidarité de la période de juillet 2025 à juin 2026, celle de l'année de référence terminée le 31 décembre 2024 (qui devait donc résider au Québec à la fin de 2024), et refusé à qui a cessé de résider au Québec avant le 1er avril 2026. La fin du versement (« du 4 au 12 juin 2026 » dans « Avant de créer les tâches ») n'est dans aucune des deux captures : les feuilles disent « à compter du 4 juin 2026 », la date que le bulletin donne. La raison d'écarter le versement n'en dépend pas : il est dû au titre de 2025, à qui résidait au Québec à la fin de 2024.
  - **Les 18 feuilles** de `docs/reference-cases/2026/` qui le nomment : la puce « Versement spécial pour l'épicerie et l'énergie » de leurs hypothèses dit pourquoi il est écarté, avec ses deux captures, ses pages et ses citations exactes (vérifiées dans `text.txt`), à la place de « Il reste à relever ». Dans les relevés d'oracle des prestations, l'écart avec Finances Québec, qui le compte dans son année 2026 : 100,00 $ pour les personnes seules et les navetteurs de 30 000 $ et de 55 000 $, 150,00 $ pour le parent seul de 55 000 $ (100 $ et 50 $ pour ses enfants), expliqués ; un tiret, aucun écart, pour les 13 autres foyers. `git diff` sur `data/reference-cases/` vide : aucune valeur dans `data/2026/`, aucune ligne de cas, aucun code.
  - Aucune entrée au journal des frictions (documents seulement).
  - Check : 1 956 tests unitaires, 91 d'architecture, 124 d'intégration, inchangés.

  **Ce qui change les tâches suivantes**

  - Le versement n'appelle plus de travail : aucune hypothèse dans la réponse (comme en phase 2), ni ligne dans un cas.
  - Le même bulletin annonce deux mesures qui touchent la phase 3, et ses captures servent déjà : la détaxation à la TVQ de certains aliments et produits d'hygiène à compter du 15 juillet 2026 (section 2 du bulletin, pages 8 et 9), que le panier des taxes de vente (3.7 et 3.8) doit suivre ; et la réduction de 50 $ des droits d'immatriculation des véhicules de promenade renouvelés du 1er septembre 2026 au 31 août 2027 (document explicatif, section 3), que les coûts de l'auto côté Gatineau (3.10 et la suite) doivent compter sur la période de juillet 2026 à juin 2027, au mois si elle ne la couvre pas tout entière. Chacune se cite à son tour depuis ces captures, qu'aucune citation ne nomme encore.

## Phases suivantes

2. **Couples, familles et navetteur.** Détaillée plus haut (« Phase 2 : couples, familles et navetteur »).
3. **Coût de la vie.** Détaillée plus haut (« Phase 3 : coût de la vie »).
4. **Site en français.** Les foyers types d'abord, retirés de la phase 2 (décision du mainteneur du 2026-11-24 : un foyer type complet a un logement, des autos et le transport de la phase 3) : dans le domaine de `Comparison`, chacun relié aux cas de référence qui le vérifient, et la slice `GetHouseholdArchetypes` écrite à la main sur la forme de `hardslice-query --result many` (exception D6), qui donne la chaîne de requête de `GET /comparisons` de chacun. Puis le front Astro dans `web/` (simulateur, résultat, détail de chaque poste, pages des foyers types et des quartiers, « au-delà de l'argent », Méthode et sources), avec la structure de l'anglais ; la liste d'attente (module `Waitlist`, premier agrégat et première migration, prérequis P4) et la politique de confidentialité ; accessibilité et performance sur mobile. Le front part de la maquette [`../design/maquette/`](../design/maquette/README.md) (accueil et résultat, 2026-11-25), sauf décision contraire du mainteneur notée dans son `README.md`.
5. **Mise à jour 2027 et lancement.** Les données et les cas de référence 2027, première mise à jour annuelle, en suivant une procédure écrite pour les suivantes ; la contre-vérification complète par le mainteneur ; le déploiement sur Railway et les domaines (prérequis P5 et P6), d'abord sans indexation ; puis le lancement public (prérequis P7).
6. **Après la v1.** L'anglais, puis, selon les retours : le rapport détaillé, les scénarios enregistrés, les propriétaires.
