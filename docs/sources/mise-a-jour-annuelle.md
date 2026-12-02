# La mise à jour annuelle des données

Chaque année N, Ottawa vs Gatineau relit chaque valeur citée dans son document de l'année N (D1, D10) : les 35 fichiers de `data/<année>/<juridiction>/<sujet>.json`, les points de `data/beyond-money/<année>.json`, puis les cas de référence, le calcul et le site. Ce document dit comment, pour toute année : d'où vient chaque fichier, dans quel ordre travailler, ce que le code lit d'une année, ce que chaque tâche vérifie et ce que le mainteneur contre-vérifie. Sa dernière section est le calendrier de l'année suivante, 2027 aujourd'hui : chaque document attendu et son état le jour où il a été relevé.

Il a été écrit par la tâche 5.1 le 2026-11-28, sur les fichiers de 2026, leurs captures et leurs documents relus en ligne ce jour-là (aucune valeur n'en a été relevée). La tâche de chaque année suivante le tient à jour : un document qui change d'adresse, de date ou de forme, un site qui se met à refuser l'outil, une règle qui change.

## Ce qui ne change jamais

- **Jamais une valeur indexée par un agent, jamais une valeur de l'année d'avant recopiée, jamais une valeur de mémoire.** Chaque valeur de l'année N se lit dans son document de l'année N, capturé le jour de la tâche sous un identifiant nouveau (`tools/capture`, D4). Une valeur qui ne change pas d'une année à l'autre se cite quand même dans son document de l'année N : le fichier de l'année d'avant n'est qu'un squelette, ses chemins et ses sources.
- **Les mêmes chemins JSON que l'année d'avant**, sauf une règle qui change : `pnpm --dir tools/capture year-paths --year <N>` liste les chemins d'une année absents de l'autre, et l'inverse ; la tâche explique chaque ligne dans son « Résultat » (plus bas, « L'aide à la comparaison des années »).
- **Une capture ne se modifie jamais.** Une page déjà capturée en N-1 qui n'a pas changé se capture de nouveau en N sous un identifiant daté du jour : la citation de N pointe vers la capture de N.
- **Un agent ne pose que `captured` par `agent`** : jamais `counter-checked`, `reviewed` ni `disputed`, que le mainteneur pose (D3, [`contre-verification.md`](contre-verification.md)).
- **Une valeur sans source officielle trouvée** garde l'autorité et l'interprétation qu'elle mérite, avec sa justification, et s'affiche « À confirmer » ; une valeur qui ne se source pas arrête la tâche (`sidehub-cli task blocker`), plutôt que d'être inventée.
- **Un prix courant** (un loyer, une prime, un prix de l'essence) porte `validUntil` au 31 décembre de l'année N ; un tarif porte sa période d'effet et pas de `validUntil` (D3, `data/README.md`). **Une estimation** reste d'autorité D et d'interprétation 3 (`estimation-panier`, `estimation-assurance-auto-ottawa`, `estimation-assurance-auto-gatineau`) et suit sa méthode de `docs/methods/`.
- **Les cas d'abord** (D5) : une règle qui change entre par ses cas, puis par son code ; jamais une valeur attendue changée pour faire passer un test.
- **Les réponses de l'année N-1 restent identiques**, hors de `edition.fingerprint`, qui suit tout changement de `data/` : les tests `*ResponsesTests` les gardent octet pour octet (tâche 5.2, `ApiResponses` des tests d'intégration). Une réponse qui change exprès se régénère (`OTTAWAVSGATINEAU_UPDATE_RESPONSES=1 dotnet test tests/OttawaVsGatineau.IntegrationTests --filter "FullyQualifiedName~ResponsesTests"`) et la tâche dit dans son « Résultat » lesquelles et pourquoi. **Ce qui change exprès avec N** : `edition.years` de chaque comparaison de N-1 dès le premier fichier de `data/<N>/` (`[2026, 2027]`), et, dès que la comparaison couvre N, les messages des 400 qui nomment les années (`GET /comparisons`, `/comparisons/archetypes`, `/housing/*`, `/sources/beyond-money`) ; rien d'autre d'une réponse de N-1.

## 1. L'ordre du travail

Chaque étape est une tâche de la feuille de route (pour 2027, les tâches 5.3 à 5.12), créée quand ses documents ont paru selon le calendrier (section 7).

1. **Les sources et les captures.** Pour chaque fichier de la tâche, ouvrir chaque source de sa fiche (section 6), trouver son document de l'année N et le capturer : la page qui montre la valeur, en français d'abord, sinon le PDF du même document ; `--http` pour Statistique Canada ; `--file` pour un PDF que le mainteneur a imprimé ou téléchargé, quand le site refuse l'outil (plus bas). Vérifier que `text.txt` contient chaque citation avant de l'écrire. Une source nouvelle (un document d'une autre adresse, d'un autre éditeur) entre au registre `data/sources.json` sous un identifiant nouveau ; celle de l'année d'avant y reste, puisque les citations de N-1 la nomment.
2. **Les fichiers.** Copier le squelette de `data/<N-1>/<juridiction>/<sujet>.json` vers `data/<N>/`, changer `year`, puis réécrire chaque valeur et sa citation : `quote`, `location`, `capture`, `recordedOn` du jour, `interpretation` (avec sa justification relue pour N) et `verification` `captured` par `agent` ; chaque période d'effet relue (section 6). Lancer `year-paths` sur les fichiers de la tâche, et le check (`bash scripts/check.sh`) : un fichier de l'année N invalide arrête le démarrage de l'API dès qu'il est là, quelle que soit l'année des autres.
3. **Les points « au-delà de l'argent ».** `data/beyond-money/<N>.json`, les mêmes identifiants de points, que le site nomme (`web/src/beyond-money/links.ts`), chaque point relevé de nouveau sur ses documents de N. Un point qui ne tient plus, ou un point nouveau, attend la décision du mainteneur.
4. **Les cas de référence et les oracles.** `data/reference-cases/<N>/` et `docs/reference-cases/<N>/`, sur les données de N, les mêmes identifiants de cas et de lignes (`data/reference-cases/README.md`), après les données de leurs lignes ; au moins un relevé d'oracle par cas, par les parcours de `tools/capture/flows/`, qui saisissent l'année du cas et échouent tant que le calculateur ne la propose pas (section 7, « Les oracles »). Pour 2027, les 52 cas de 2026, tous (décision du mainteneur du 2026-11-28).
5. **Le code d'une règle qui change.** Les tests du calcul lisent les cas de l'année N ; une règle nouvelle (une tranche de plus, un crédit nouveau, un taux de base qui baisse) devient un champ des paramètres de l'année qui l'a, avec ses tests (consigne de PB-126, skill `add-aggregate`), sans changer aucune réponse de N-1.
6. **Le site.** Il passe sur l'année N quand elle a ses foyers types, ses cas et ses points (section 3) : un formulaire nouveau d'une trace dans `forms`, un préfixe de ligne nouveau dans `web/src/method/postes.ts`, une hypothèse nouvelle vers un point dans `assumptionPoints`, le budget de chaque sorte de page tenu.
7. **La contre-vérification** du mainteneur (section 5), sans laquelle aucun poste ne se publie (spec, section 4).

Les tâches de données se suivent dans l'ordre de la file (5.3 à 5.8 pour 2027) quand plusieurs ont leurs documents ; une tâche dont les documents ne sont pas tous parus attend, sauf la décision de la section 2.

## 2. Une valeur pas encore publiée quand sa tâche passe

Certaines valeurs de l'année N ne paraissent qu'en cours d'année : les prix de la CEO du 1er novembre, les trimestres d'Enbridge après le premier, le tarif D d'Hydro-Québec du 1er avril, une moyenne annuelle de l'essence, la part d'une période de versement des prestations qui tombe en N+1 (juillet N à juin N+1), les tarifs de la RAMQ du 1er juillet.

**Décision du mainteneur du 2026-11-28** (la recommandation du bilan de la phase 4, retenue telle quelle) :

- la valeur publiée la plus récente, d'interprétation 3, sa justification disant qu'elle tient jusqu'à la publication suivante, comme les prix d'hiver de 2025-2026 appliqués à l'été 2026 (tâche 3.3) ;
- puis un travail hors de la file, comme les travaux A à D de la phase 3 : la recapture à la publication, sous un identifiant nouveau, qui remet la citation à `captured`.

La tâche de données qui en a besoin applique cette règle sans s'arrêter, et nomme chaque valeur ainsi prise dans son « Résultat », avec la publication qui la remplacera. Attendre la publication pour lancer plus tard reste possible, par une nouvelle décision datée ici.

## 3. Ce que le code lit d'une année

Rien dans le code ne nomme une année des données : chaque module lit les années que le catalogue lui donne, et une année n'est servie que si tous ses fichiers sont là.

- **Le catalogue** (`ReferenceCatalog`, contrat de `Sources`) lit chaque `data/<année>/**/*.json` embarqué et le valide au démarrage, avec son fichier et son chemin JSON en cas d'erreur ; `Years` et `Edition` (les années présentes et l'empreinte de tous les fichiers). Un fichier invalide d'une année arrête l'API, même si l'année n'est pas complète.
- **Les `Years` de chaque contrat**, les années dont tous les fichiers de ses lignes existent :
  - `TaxationReference` : `TaxesAndContributionsYears` (les deux `payroll`, les trois `income-tax`, les deux `settlement`), `CommuterCashFlowYears` (avec les trois `withholding`), `CoupleYears` et `DependantYears` (les fichiers d'impôt fédéral et de l'Ontario), `SalesTaxYears` (`federal/household-spending` et les trois `sales-tax`) ;
  - `ChildcareReference.Years` : les trois `childcare` ;
  - `BenefitsReference.Years` : les trois `benefits` ;
  - `HousingReference.Years` : les deux `rent`, les deux `energy-use`, les deux `electricity`, `ottawa/natural-gas` et les trois `sales-tax` (dix fichiers) ;
  - `TransportationReference.Years` : les quatre `vehicle`, les deux `fuel` et les deux `transit` ;
  - `BeyondMoneyCatalog.Years` : chaque `data/beyond-money/<année>.json`.
- **`ComparisonReference.Years`** est l'intersection de toutes celles des cinq modules qu'elle compose : `GET /comparisons?year=N` répond dès que le dernier des 35 fichiers de N existe, et refuse N (400) avant. **`HouseholdArchetypes`** a les mêmes années : `GET /comparisons/archetypes?year=N` répond avec elle. `GET /housing/neighbourhoods` et `GET /housing/cities` suivent `HousingReference.Years`, `GET /sources/beyond-money` `BeyondMoneyCatalog.Years`, `GET /sources?year=` les années du catalogue.
- **Les tests du calcul et par HTTP** lisent aujourd'hui les cas de `data/reference-cases/2026/` par leur chemin (`ReferenceCase` des tests de `Taxation`, les tests de `Comparison` sur le budget de 2026, `CompareHouseholds*Tests`), et `ReferenceCasesTests` vérifie la forme de chaque cas de toutes les années et la présence de ceux de 2026 : la tâche du calcul de l'année N (5.11 pour 2027) les fait lire par année.
- **Le site** lit son année au build (`web/src/api/edition.ts`) : l'année la plus récente dont l'API sert les foyers types, dont `data/reference-cases/<année>/` tient des cas et dont `GET /sources/beyond-money?year=` répond 200, sinon l'année d'avant (tâche 5.2). La page de la méthode ne montre que les sources et les citations de son année (`GET /sources?year=`, `web/src/method/sources.ts`), et garde son poids quand N arrive. La page de la méthode lit les cas de son année depuis `data/reference-cases/<année>/` (`web/src/method/cases.ts`) et s'arrête sans eux ; la page « au-delà de l'argent » s'arrête sans les points de son année ; le build s'arrête sur un préfixe de ligne ou une étape d'une trace que `postes.ts` ne nomme pas, et sur un point d'une hypothèse que l'API ne sert pas. Le site ne passe donc sur N qu'avec ses cas et ses points.

## 4. Ce que chaque tâche vérifie

- **Le check** (`bash scripts/check.sh`, code 0), qui lance sur les vrais fichiers :
  - `ReferenceDataTests` : chaque fichier de `data/` embarqué, chaque citation retrouvée dans le `text.txt` de sa capture, intacte (son empreinte), chaque période d'effet bien formée (`EffectivePeriods` : au mois ou au jour, sans trou ni chevauchement), chaque loyer à sa cellule sous la clé de son quartier (`RentTables`), chaque estimation qui nomme sa méthode et applique sa règle (`Estimates`) ;
  - le démarrage de l'API sous `AppFactory`, qui traduit chaque fichier par son module : une valeur absente ou une période qui ne couvre pas l'année arrête le démarrage, avec son fichier et son chemin ;
  - `BeyondMoneyTests` : chaque point de chaque année, ses citations dans leurs captures ;
  - `ReferenceCasesTests` : la forme de chaque cas, ses lignes sous les identifiants du README, ses chemins de `data/` qui existent ;
  - les tests des réponses de l'année d'avant (`*ResponsesTests`, tâche 5.2, pour 2026) : chaque réponse gardée octet pour octet, hors de l'empreinte de l'édition et du `traceId` ; un changement exprès se régénère et se dit (plus haut, « Ce qui ne change jamais »).
- **`pnpm --dir tools/capture year-paths --year <N> [--file ...]`** sur les fichiers de la tâche : code 0, ou chaque ligne expliquée dans le « Résultat ».
- **`pnpm --dir tools/capture test`** après tout changement de l'outil ou d'un parcours.
- **Les commandes de `web/`** (`AGENTS.md`, « The site ») pour une tâche qui touche l'API ou le site.
- **Le « Résultat » de la tâche de données** donne la table de ses valeurs (chemin, valeur de N-1, valeur de N, source, capture, interprétation), comme la tâche 1.6, chaque écart de chemin et sa raison, chaque valeur restée « À confirmer » et pourquoi.

### L'aide à la comparaison des années

```text
pnpm --dir tools/capture year-paths --year 2027 [--previous 2026] [--file federal/payroll ...] [--data-dir <chemin>]
```

Elle compare la forme, jamais les valeurs : pour chaque fichier des deux années, les chemins des valeurs citées tels que `GET /sources` les écrit (`$.brackets[1].rate`), sans entrer dans leurs citations ; pour les points, chaque point par son identifiant et chacun de ses côtés (`$.points[school-language].ottawa`). Elle écrit `+ <chemin>  only in 2027` et `- <chemin>  only in 2026` sous chaque fichier qui diffère, une ligne pour un fichier qu'une seule année a, puis le décompte ; code 0 pour les mêmes chemins, 1 pour un écart, 2 pour un argument invalide (`tools/capture/README.md`). Un écart attendu en 2027 : le taux de base du RPC, qui baisse le 1er janvier 2027 (section 7, 5.3), ou une période d'effet de plus ou de moins (les autres articles en papier du Québec).

## 5. Ce que le mainteneur contre-vérifie

La procédure est [`contre-verification.md`](contre-verification.md), pour l'année N comme pour 2026 : `GET /sources?year=N&status=captured` liste ce qui attend, les interprétations 3 d'abord.

- **Chaque citation de N**, posée `counter-checked` (ou `disputed` avec sa note) sur sa capture et son document ; **chaque interprétation 3**, posée `reviewed`, dont les estimations D et les valeurs de la section 2 qui tiennent jusqu'à la publication suivante.
- **Les prix courants avant leur `validUntil`** : passé le 31 décembre de N, ils s'affichent « À confirmer » même contre-vérifiés, jusqu'aux données de N+1.
- **Chaque cas de N et ses relevés** (« Contre-vérifier un cas de référence ») : relire la feuille, refaire chaque relevé sous sa propre capture, comparer par `pnpm --dir tools/capture compare`. La spec ne publie un poste que si ses cas sont contre-vérifiés.
- **Une recapture** (un document paru après la tâche, section 2) remet sa citation à `captured` : sa contre-vérification est à refaire.
- **Les choix qui lui reviennent** : un quartier que la SCHL ne publie plus ou qui change de nom (sa clé, son nom affiché et sa paire d'une rive à l'autre, `HousingNames`), un point « au-delà de l'argent » qui ne tient plus ou qui s'ajoute, une estimation dont la méthode change, la décision de la section 2.
- **Les documents des sites qui refusent l'outil** (section 6, « Les sites qui refusent l'outil ») : il les imprime ou les télécharge, en PDF avec leur texte, pour `--file`.

## 6. Fichier par fichier

Pour chaque fichier : ses sources au registre (identifiant de 2026, autorité), qui les publie et quand (la date lue sur le document de 2026 ou dans sa capture, « à relever » quand ni l'un ni l'autre n'en porte), ce qui change dans l'année, ses prix courants et ses estimations, le chemin pris en 2026 quand le site refuse l'outil, et la tâche de 2026 qui l'a relevé. Une page « continue » n'a pas d'édition annuelle : elle se recapture telle quelle si elle dit encore ce que le fichier cite. Sur canada.ca, la date de modification est la ligne `AAAA-MM-JJ` qui suit « Avez-vous trouvé ce que vous cherchiez? » dans `text.txt`.

### Les sites qui refusent l'outil, et le chemin pris en 2026

| Site | Refus | Chemin |
|---|---|---|
| Revenu Québec (`revenuquebec.ca`) | HTTP 403 à Chromium et à `curl`, pages et PDF | le PDF téléchargé par le mainteneur, `--file` (LE-35, TP-1015.F, TP-1026, TP-1.G, annexes P et R) ; une autre source officielle quand il y en a une (les paramètres de Finances Québec, la loi) |
| LégisQuébec, RAMQ (`ramq.gouv.qc.ca`) | HTTP 403 | la loi publiée par les Publications du Québec (PDF de la Gazette) ; la nouvelle de la RAMQ sur `quebec.ca` |
| SAAQ (`saaq.gouv.qc.ca`) | Radware, captcha | la page imprimée en PDF par le mainteneur, `--file` ; le document cadre `contribution-assurance-2025-2027.pdf` est servi à `curl` |
| ARSF (`fsrao.ca`) | Cloudflare, HTTP 403 | la page imprimée en PDF par le mainteneur, `--file` |
| OC Transpo (`octranspo.com`) et `ottawa.ca` | HTTP 403 | le budget adopté de la Ville sur `documents.ottawa.ca`, qui sert l'outil |
| Statistique Canada (`www150.statcan.gc.ca`) | refuse Chromium | `--http` (le CSV ou le ZIP officiel, un User-Agent qui nomme l'outil) ; le PDF des dates de diffusion répond 403 à `curl` |
| `oeb.ca` (la CEO) | délai dépassé à `curl`, à Chromium et à WebFetch le 2026-11-28 | les décisions sur `rds.oeb.ca`, qui sert l'outil ; les prix de la grille sur le PDF ou la page d'Hydro Ottawa |
| canada.ca | coupe `curl` (HTTP/2) | Chromium, l'outil par défaut, sert chaque page ; `--open-details` pour un `<details>` replié |

Un PDF imprimé par le mainteneur est une capture `manual-download` (`--file`), jamais une extension du navigateur (« Résultat » de la tâche 3.11, ses essais des PDF du mainteneur) ; il garde son texte, que la citation doit contenir.

### Impôts et cotisations (tâche 5.3 pour 2027)

**`federal/payroll.json`** (14 valeurs, relevées par 1.6, le RRQ hors Québec par 2.2)
- Sources : `cra-taux-rpc-maximums-exemptions` (A), `cra-taux-rpc2-maximums` (A), `cra-taux-ae-maximums` (A), `cra-t4127-122e-edition` (A), `revenu-quebec-le35-2026` (A).
- Publication (dates lues, pas une règle) : les trois pages des taux de l'ARC portaient la ligne « Nouveau 2027 » dès la capture du 2026-11-24 (modifiées le 2026-11-09 pour le RPC et le RPC2, le 2026-09-17 pour l'AE) ; le T4127 de janvier 2027 est la « T4127(F) Rév. 27 (26/11) », celui de 2026 cité la révision de mai 2026, « Rév. 26 (26/05) » ; le LE-35 de 2026 est l'édition « (2026-10) ».
- Dans l'année : rien (les taux et maximums valent pour l'année civile).
- Outil : Revenu Québec refuse ; le LE-35 est un téléchargement du mainteneur (la capture `2026-11-25-revenu-quebec-le35-2025` contient l'édition 2026-10, malgré son identifiant).

**`federal/income-tax.json`** (20 valeurs, 1.6 ; le montant pour conjoint 2.6, les montants pour enfants 2.9)
- Sources : `cra-taux-imposition-2026` (A, « Taux d'imposition et tranches de revenu pour l'année en cours », modifiée le 2026-06-25), `cra-indexation-montants-2026` (A, la page d'indexation, modifiée le 2026-06-22 à la capture), `cra-t4127-122e-edition` (A).
- Publication : la page d'indexation a reçu sa colonne 2027 le 2026-11-26 (ses colonnes décalées : une capture nouvelle est nécessaire) ; la page « année en cours » s'intitulait encore « (2026) » le 2026-11-28 ; le T4127, comme plus haut.
- Dans l'année : rien.

**`federal/settlement.json`** (12 valeurs, 2.2)
- Sources : `cra-ligne-43800` (A, modifiée le 2026-01-20), `cra-acomptes-qui-paie` et `cra-acomptes-dates-limites` (A, modifiées le 2026-01-20, rédigées pour l'année), `cra-guide-5000-g-2025` (A, le guide 5000-G de l'année N-1, PDF créé le 2026-01-27).
- Publication : les pages des acomptes, rédigées pour 2026, ont été modifiées le 2026-01-20 ; le guide 5000-G de 2025 a été créé le 2026-01-27.
- Interprétation 3 : le seuil de 2 000 $ de l'AE, une règle du guide de N-1 appliquée à N.

**`federal/withholding.json`** et **`ontario/withholding.json`** (5 valeurs chacun, 2.2)
- Source : `cra-t4127-122e-edition` (A), les constantes des tranches de retenue de l'édition de janvier.
- Publication : l'édition de janvier 2027, « Rév. 27 (26/11) ». C'est la 124e, et non la 123e qu'on attendrait après la 122e : l'identifiant de la source nouvelle suit le numéro lu sur le document.

**`ontario/income-tax.json`** (46 valeurs, 1.7 ; 2.6, 2.9)
- Sources : `cra-t4127-122e-edition` (A, 37 valeurs), `cra-td1on-ws-2026` (A, « TD1ON-WS F (26) », PDF créé le 2025-12-03), `ontario-credit-travailleurs-faible-revenu` (A, page continue, « Mis à jour : 15 juillet 2026 »).
- Publication : le T4127, comme plus haut ; le TD1ON-WS de 2026 a été créé le 2025-12-03 (`td1on-ws-<aa>f.pdf`).
- À recapturer quand l'ARC publiera l'ON428 de N-1 : les citations dont la règle vient d'une formule de paie (surtaxe, contribution-santé, réduction).

**`quebec/payroll.json`** (14 valeurs, 1.8 ; 2.2)
- Sources : `retraite-quebec-role-employeur-rrq` (A, « Données de base pour l'année 2026 », date à relever : la page n'en porte aucune), `cra-t4127-122e-edition` (A), `finances-quebec-depenses-fiscales-2025` (A, « Dépôt légal – Mars 2026 »), `quebec-rqap-revenu-maximal-assurable` (A, « Dernière mise à jour : 26 février 2026 »), `cgap-baisse-taux-rqap-2026` (A, communiqué du 16 décembre 2025).
- Publication : les taux du RQAP de 2026 par le communiqué du 2025-12-16, le revenu maximal assurable de 2026 sur la page mise à jour le 2026-02-26, les données de base du RRQ sans date. Le T4127 de janvier 2027 publie déjà des tableaux du RRQ et du RQAP de 2027, une source fédérale secondaire pour des paramètres du Québec : la source québécoise d'abord.
- Interprétation 3 : le traitement fiscal du RRQ et du RQAP (six valeurs).

**`quebec/income-tax.json`** (14 valeurs, 1.8)
- Sources : `finances-quebec-parametres-imposition-2026` (A, « Paramètres du régime d'imposition des particuliers », couverture « Novembre 2025 », publiés avec la mise à jour économique du 2025-11-25), `quebec-loi-2023-chapitre-19` (A, sanctionnée le 26 septembre 2023 : les taux de la table), `finances-quebec-depenses-fiscales-2025` (A).
- Publication : les paramètres de 2026 en novembre 2025, avec la mise à jour économique du 2025-11-25 (`AUTFR_RegimeImpot<N>.pdf`) ; les dépenses fiscales, édition 2025, en mars 2026.
- Interprétation 3 : les quatre taux de la table et le taux des crédits (la loi de 2023, valable « pour une année subséquente »).

**`quebec/settlement.json`** (12 valeurs, 2.2) et **`quebec/withholding.json`** (4 valeurs, 2.2)
- Sources : `revenu-quebec-tp1026-2026` (A, « TP-1026 (2026-02) »), `revenu-quebec-tp1-guide-2025` (A, « TP-1.G (2025-12) »), `revenu-quebec-tp1-annexe-r-2025` (A, « TP-1.D.R (2025-12) ») ; `revenu-quebec-tp1015f-2026` (A, « TP-1015.F (2026-01) »).
- Publication : le code d'édition de chaque document est dans son URL, `<aaaa>-<mm>` : TP-1015.F (2026-01), TP-1026 (2026-02), guide et annexe R de 2025 (2025-12).
- Outil : Revenu Québec refuse ; chaque document est un téléchargement du mainteneur (`--file`).
- Interprétation 3 : le seuil du RQAP hors Québec et la date du solde au 30 avril, des règles de N-1 appliquées à N.

### Garde des enfants et prestations (tâche 5.4 pour 2027)

Les prestations de l'année N se versent de juillet N à juin N+1, sur le revenu de N-1 (tâches 2.10 et 2.11), sauf l'Allocation canadienne pour les travailleurs, de l'année N. Une prestation indexée en janvier, comme l'Allocation famille, a deux jeux de montants sur cette période, chacun dans sa période d'effet : ceux de janvier à juin N+1 ne paraissent qu'avec les paramètres de N+1.

**`federal/childcare.json`** (3 valeurs, 2.9)
- Source : `justice-loi-impot-revenu-article-63` (A, la Loi de l'impôt sur le revenu, « Date de modification : 2026-11-16 »). Une loi : à recapturer telle quelle si l'article n'a pas changé.

**`ontario/childcare.json`** (16 valeurs, 2.9)
- Sources : `ontario-reglement-137-15` (A, le règlement sur la garde d'enfants, codifié à jour au 20 novembre 2026 ; Lois-en-ligne se remplit tard, attendre que la page ne charge plus), `ontario-credit-impot-garde-enfants` (A, page continue sans année, « Mis à jour : 27 janvier 2026 »).
- Dans l'année : le plafond quotidien de la garde (le règlement) peut changer par un règlement modificatif daté.

**`quebec/childcare.json`** (18 valeurs, 2.9)
- Sources : `quebec-tarifs-services-garde` (A, « Dernière mise à jour : 3 novembre 2025 » : la contribution réduite, indexée le 1er janvier par un avis de la Gazette officielle), `finances-quebec-parametres-imposition-2026` (A, le crédit pour frais de garde).
- Le tarif journalier d'une place non subventionnée n'est pas une valeur de `data/` (décision du mainteneur du 2026-11-25, tâche 2.9) : il vient du foyer.

**`federal/benefits.json`** (38 valeurs, 2.10)
- Sources : `cra-ace-combien-recevoir` (A, modifiée le 2026-10-22 ; `--open-details`), `cra-acebe-montants-versements` (A, modifiée le 2026-06-08), `cra-indexation-montants-2026` (A), `finances-canada-budget-2026-mesures-fiscales` (A, budget du 2026-11-05), `justice-loi-impot-revenu-article-122-7` (A, l'Allocation canadienne pour les travailleurs).
- Publication : la page d'indexation a reçu les montants de 2027 le 2026-11-26, et dit que les hausses de l'ACE et de l'ACEBE entrent en vigueur le 1er juillet ; la page de l'ACE n'avait pas encore la période de juillet 2027 à juin 2028 le 2026-11-28 (sa date, à relever) ; les taux de réduction de l'ACE ne sont que sur sa page.
- Interprétation 3 : les cinq valeurs du supplément de l'ACEBE de 2027, proposé par le budget de 2026, pas adopté (`oneTimeSupplement2027`, jamais lu par le calcul).

**`ontario/benefits.json`** (15 valeurs, 2.10)
- Sources : `ontario-prestation-ontarienne-enfants` (A, « Mis à jour : 30 juin 2026 »), `cra-programmes-ontario` (A, modifiée le 2026-07-30), `ontario-loi-2007-impots` (A), `cra-cioceif-feuille-seules-2026` et `cra-cioceif-feuille-couples-2026` (A, les feuilles de calcul du crédit pour les coûts d'énergie et les impôts fonciers, modifiées le 2026-07-30).
- Publication : les feuilles de 2026 modifiées le 2026-07-30 (premier versement de 2026 de la Prestation Trillium le 10 juillet 2026), sur la déclaration de 2025.

**`quebec/benefits.json`** (38 valeurs, 2.11)
- Sources : `finances-quebec-parametres-imposition-2026` (A, 22 valeurs : la prime au travail, le crédit pour solidarité, l'Allocation famille), `retraite-quebec-mesure-allocation-famille` (A, l'Allocation famille et le supplément pour fournitures scolaires, date à relever ; la page écrit que les nouveaux montants des versements se voient « chaque année à la mi-juin » dans l'avis annuel), `finances-quebec-depenses-fiscales-2025` (A), `revenu-quebec-tp1-annexe-p-2025` (A, l'annexe P de N-1).
- Publication : les paramètres, comme `quebec/income-tax.json` ; l'annexe P de 2025, édition (2025-12).
- Dans l'année : `$.familyAllowance.periods`, l'Allocation famille par période d'effet (janvier à décembre 2026 en 2026 ; la période de janvier à juin 2027 manque), jamais lue par le calcul tant qu'elle manque (travail A de la phase 3) ; le crédit pour solidarité de juillet N à juin N+1.
- Outil : Revenu Québec refuse ; l'annexe P est un téléchargement du mainteneur.

### Le logement (tâche 5.5 pour 2027)

**`ottawa/rent.json`** (88 loyers) et **`gatineau/rent.json`** (25 loyers) (3.1, 3.2 ; les paires de quartiers, 4.8)
- Sources : `schl-loyers-quartiers-ottawa`, `schl-loyers-subdivisions-ottawa`, `schl-loyers-quartiers-gatineau`, `schl-loyers-subdivisions-gatineau` (B, les tableaux du Portail de l'information sur le marché de l'habitation de la SCHL, loyer moyen par nombre de chambres, par quartier et par subdivision) : l'Enquête sur les logements locatifs d'octobre N-1 sert l'année N (spec, question 1 ; celle d'octobre 2025 pour 2026, publiée le 11 décembre 2025 selon le calendrier des rapports de la SCHL). Les adresses du portail restent les mêmes et montrent toujours la période la plus récente : une capture prise après la parution montre l'enquête nouvelle.
- Prix courants : chaque loyer, avec sa cote de fiabilité de la SCHL, `validUntil` au 31 décembre de N ; une cellule que la SCHL supprime n'est jamais estimée.
- Un quartier que la SCHL ne publie plus, ou dont le nom change, arrête la tâche : sa clé, son nom affiché (`HousingNames`) et sa paire d'une rive à l'autre (`AcrossPairs`, `docs/research/quartiers-voisins.md`) sont des choix du mainteneur. Le test `RentTables` vérifie chaque loyer à sa cellule.

**`ottawa/electricity.json`** (37 valeurs, 3.3)
- Sources : `oeb-prix-electricite-2025-11` (A, les prix de la grille réglementée de la CEO « En vigueur le 1er novembre 2025 », le PDF d'Hydro Ottawa), `hydro-ottawa-facture-tarifs` (A, la page des tarifs d'Hydro Ottawa, « En vigueur à compter du 1er novembre 2026 » à la capture), `oeb-hydro-ottawa-tarifs-2026` (A, la décision et l'ordonnance tarifaire de la CEO, EB-2024-0115, datée du 4 juin 2026, en vigueur le 1er janvier 2026), `ontario-reglement-230-25` et `ontario-reglement-328-26` (A, le remboursement de l'électricité de l'Ontario, publiés sur Lois-en-ligne le 10 octobre 2025 et le 9 octobre 2026).
- Dans l'année : `$.periods`, trois périodes de la grille de la CEO (novembre à avril, mai à octobre, novembre à avril) : ses prix sont « mis à jour le 1er novembre de chaque année » (page d'Hydro Ottawa), ses heures et ses seuils le 1er mai et le 1er novembre, si bien que l'année N lit les prix du 1er novembre N-1 et ceux du 1er novembre N ; le taux du remboursement change par règlement ; la livraison d'Hydro Ottawa par la décision annuelle de la CEO (les décisions dans `rds.oeb.ca`, recherche `CaseNumber:<dossier>`), qui peut avoir deux périodes dans l'année.
- Interprétation 3 : le seuil d'été de 600 kWh, les prix d'hiver appliqués à l'été, les frais du service d'approvisionnement standard.

**`gatineau/electricity.json`** (15 valeurs, 3.3)
- Sources : `hydro-quebec-tarifs-electricite-2026` (A, le texte des tarifs), `hydro-quebec-grille-tarifaire-2026` (A, la grille des tarifs). La fin de la période, en mars de l'année suivante, se cite à l'article 2.6 du texte des tarifs (« le 1er avril de chaque année ») : la page « Prix de l'électricité », qui décrit le processus triennal, ne dit pas que les tarifs changent chaque année (décision du mainteneur du 2026-11-30). Les PDF d'Hydro-Québec gardent la même adresse d'une année à l'autre (le texte de 2026 : « En vigueur le 1er avril 2026 », dépôt légal du 2e trimestre 2026 ; la grille, créée le 2026-03-31). Le tarif de l'année suivante est fixé d'avance par la Régie de l'énergie (dossier R-4307-2025 pour 2026 à 2028) et déposé à son dossier avant qu'Hydro-Québec ne le publie.
- Dans l'année : `$.periods`, deux périodes du tarif D (avril 2025 à mars 2026, avril 2026 à mars 2027) : le tarif change le 1er avril, si bien que l'année N lit celui d'avril N-1 et celui d'avril N.

**`ottawa/natural-gas.json`** (61 valeurs, 3.3)
- Sources : `oeb-enbridge-qram-2026-01`, `-04`, `-07` (A, les décisions trimestrielles de la CEO pour Enbridge Gas, EB-2025-0308, EB-2026-0091 et EB-2026-0156, datées du 19 décembre 2025, du 24 mars 2026 et du 23 juin 2026, en anglais), `enbridge-tarif-1-octobre-2026` (A, l'avis du tarif 1 d'Enbridge, « en vigueur à compter du 1er octobre 2026 »).
- Dans l'année : `$.periods`, les quatre trimestres, chacun relu sur sa décision, datée en 2026 de huit à treize jours avant son entrée en vigueur ; le trimestre d'octobre 2026 vient de l'avis d'Enbridge (PDF du 2026-09-22, à une adresse fixe que l'avis suivant remplace : le capturer pendant qu'il est en ligne ; la décision de la CEO du même trimestre, EB-2026-0221, est du 2026-09-24).
- Interprétation 3 : le frais de transport à Dawn exclu, la fin du trimestre d'octobre, le pouvoir calorifique.

**`ottawa/energy-use.json`** et **`gatineau/energy-use.json`** (10 valeurs chacun : `apartmentAverage`, 3.3, et `houseAverage`, 5.18)
- Sources : `rncan-bdce-appartements-utilisation-ontario` et `-quebec` (B, la Base de données complète sur la consommation d'énergie de RNCan, secteur résidentiel, appartements, par utilisation finale, année de données 2023, tableau 39), et `rncan-bdce-maisons-utilisation-ontario` et `-quebec` (les maisons unifamiliales, tableau 35, même année).
- Interprétation 2 : une division de deux nombres publiés ; l'année de données la plus récente que RNCan publie, la même pour les appartements et les maisons.

Le logement lit aussi les taux généraux des trois `sales-tax.json` (plus bas, 5.6) pour les taxes sur les factures d'énergie.

#### Les propriétaires (5.18 ; leurs fichiers de 2027 passent avec 5.5)

Décision du mainteneur du 2026-11-30 ([`../research/proprietaires.md`](../research/proprietaires.md)). Chaque fichier se relit sous des captures du jour ; le format est dans [`../../data/README.md`](../../data/README.md), « Les propriétaires ».

**`ottawa/property-tax.json`** (5 valeurs, 5.18)
- Sources : `estimation-valeur-imposable-ottawa` (D, [`../methods/valeur-imposable-ottawa.md`](../methods/valeur-imposable-ottawa.md)), qui cite le CSV de l'Indice des prix des logements neufs de Statistique Canada (18-10-0205-01, `--http --csv-where`, comme `statcan-ipln`) : l'indice du mois de la date d'évaluation de la SEFM (janvier 2016 tant que la réévaluation reste reportée : la page des avis de la SEFM dit la date de l'année suivante, `mpac-avis-notifications`) et celui du dernier mois publié, avec `validUntil` au 31 décembre de N ; `ottawa-budget-provisoire-2026` (A, le taux implicite de la maison urbaine moyenne, page 24 du budget provisoire, publié en novembre de N-1) ; `ontario-reglement-400-98` (A, le taux scolaire de N, Lois-en-ligne, version en vigueur au 1er janvier de N) ; `ottawa-facture-finale-impots-fonciers-2026` (A, les frais des déchets, le feuillet de la facture finale de mai de N ; à défaut, le budget adopté, `ottawa-budget-adopte-2026`, « Services des déchets solides – Frais d'utilisation »).
- Le site refuse l'outil : les taux municipaux de N du règlement de la Ville (ville entière, police, incendie, transport en commun de la zone urbaine) sont sur `ottawa.ca` et `pub-ottawa.escribemeetings.com` (HTTP 403). Le mainteneur les télécharge dans son navigateur ([`telechargement-navigateur.md`](telechargement-navigateur.md)) ; la tâche les capture alors avec `--file` et écrit les taux du règlement à la place de `municipalRate`, sinon le taux implicite du budget, sans redemander.
- Prix courant et estimation : `assessmentIndex.comparison` (un indice qui vieillit chaque mois). Interprétation 3 : les deux indices (une estimation D).

**`ottawa/water.json`** (45 valeurs, 5.18)
- Sources : `ottawa-budget-adopte-2026` (A, le budget adopté de N de la Ville, pages « Services de gestion de l'eau potable », « Services des eaux usées » et « Services des eaux pluviales – Frais d'utilisation », adopté en décembre de N-1, sur `documents.ottawa.ca`, qui sert l'outil) ; `estimation-eau-ottawa` (D, [`../methods/eau-ottawa.md`](../methods/eau-ottawa.md)), qui cite l'utilisation résidentielle quotidienne par personne de l'Ontario (Statistique Canada, 38-10-0271-01, une enquête aux deux ans).
- Dans l'année : `$.periods`, deux périodes (avril N-1 à mars N, avril N à mars N+1) : les tarifs changent le 1er avril, si bien que l'année N lit les colonnes N-1 et N du budget adopté de N.
- Interprétation 3 : les seuils des tranches comptés par mois (la page `ottawa.ca/facturedeau` qui le dirait refuse l'outil), le début de la période de N-1, la fin de celle de N, la consommation estimée.

**`ontario/land-transfer-tax.json`** (10 valeurs, 5.18)
- Sources : `ontario-calcul-droits-cession-immobiliere` et `ontario-remboursement-droits-cession-premier-logement` (A, les pages continues du ministère des Finances de l'Ontario) : des taux fixés par la loi, sans indexation, qui se recapturent telles quelles.

**`gatineau/property-tax.json`** (6 valeurs, 5.18)
- Sources : `gatineau-reglement-994-2025` (A, le règlement de taxation de N de la Ville, adopté en décembre de N-1, un PDF par page utile sur `docweb.gatineau.ca`) ; `mamh-proportions-medianes` (A, le fichier de données du MAMH, la ligne de Gatineau, code 81017, de l'exercice N) ; `gatineau-droits-mutation` (A, la page de la Ville, les facteurs comparatifs de chaque année du rôle).
- Interprétation 3 : le taux de base pour toute maison (aucune unité de voisinage) ; le facteur scolaire, celui de la première année du rôle. **Un rôle nouveau** entre en vigueur en 2027 (2027 à 2029, marché du 1er juillet 2025) : le facteur scolaire de 2027-2028 est celui de sa première année, et la tâche le dit.

**`quebec/school-tax.json`** (11 valeurs, 5.18)
- Sources : `quebec-loi-2019-c5` (A, l'exemption de 25 000 $, une loi), `cssps-feuillet-taxe-scolaire-2026-2027` (A, le taux de l'année scolaire en cours et celui de la précédente) et `cssd-taxe-scolaire` (A, l'année scolaire du 1er juillet au 30 juin). Le taux de l'année scolaire N-N+1 est fixé par le gouvernement et publié à la Gazette officielle au plus tard le 15 juin de N ; les centres de services scolaires le reprennent dans leurs feuillets de l'été.
- Dans l'année : `$.periods`, deux années scolaires (juillet N-1 à juin N, juillet N à juin N+1).

**`gatineau/transfer-duties.json`** (7 valeurs, 5.18)
- Sources : `gatineau-droits-mutation` (A, la page de la Ville). Les tranches du Québec sont indexées chaque année et publiées à la Gazette officielle (`quebec-tranches-droits-mutation-2027`, celles de 2027 parues le 31 juillet 2026) ; la Ville fixe son taux au-delà de 500 000 $ par règlement.
- Interprétation 1, mais une hypothèse : un achat fait sous les tranches en vigueur à la fin de l'année (en 2026, depuis le 25 février).

**`quebec/home-buyers.json`** (6 valeurs, 5.18)
- Sources : `finances-quebec-depenses-fiscales-2025` (A, le montant du crédit pour l'achat d'une première habitation, une mesure permanente) et `finances-quebec-bulletin-2026-2` (A, le crédit remboursable pour l'accès à la propriété, annoncé le 17 avril 2026).
- Interprétation 3 : le crédit remboursable, tant que sa loi n'est pas trouvée (Revenu Québec et LégisQuébec refusent l'outil ; la loi annuelle des Publications du Québec, une fois adoptée, le remplace).

**`federal/income-tax.json` `$.homeBuyersAmount`** (5.18)
- Source : `justice-lir-article-118-05` (A, la Loi de l'impôt sur le revenu, à recapturer telle quelle ; le taux est `nonRefundableCreditRate`, plus haut, 5.3).

### Les taxes de vente et le panier (tâche 5.6 pour 2027)

**`federal/sales-tax.json`** (7 valeurs, 3.3 pour les taux, 3.7 pour le panier)
- Sources : `arc-taux-tps-tvh` (A, le tableau des taux de l'ARC, « Date de modification : 2025-04-01 »), `cra-rc4022` (A, le guide RC4022, « RC4022(F) Rév. 25 », page du 2026-01-07). Deux pages continues, sans édition annuelle : à recapturer telles quelles si elles disent encore ce que le fichier cite.
- Interprétation 3 : les six catégories d'aliments taxables lues dans le RC4022.

**`ontario/sales-tax.json`** (3 valeurs, 3.3, 3.7)
- Sources : `arc-taux-tps-tvh` (A), `ontario-remises-point-de-vente` (A, page continue, « Mis à jour : 19 mars 2025 »).

**`quebec/sales-tax.json`** (14 valeurs, 3.3, 3.7, 4.0)
- Sources : `arc-taux-tps-tvh` (A), `finances-quebec-depenses-fiscales-2025` (A, les livres sans TVQ, « Dépôt légal – Mars 2026 »), `finances-quebec-bulletin-2026-4` (A, bulletin du 25 mai 2026, la détaxation de certains articles à compter du 15 juillet 2026).
- Dans l'année : `$.basketRates.otherPaperArticles.periods`, deux périodes bornées au jour en 2026 (janvier au 14 juillet, puis du 15 juillet à décembre) ; une mesure qui entre en vigueur en cours d'année ajoute une période. Relire chaque bulletin d'information de Finances Québec paru depuis (ceux de 2026 : 2026-5 du 26 juin, 2026-6 du 12 août, 2026-7 du 5 novembre) et la mise à jour économique de l'automne.

**`federal/household-spending.json`** (213 valeurs, 3.7 ; le niveau du poste, 4.0)
- Source : `estimation-panier` (D, la méthode [`../methods/panier.md`](../methods/panier.md)), chaque valeur citant la capture de son tableau de Statistique Canada, prise par `--http` : l'Enquête sur les dépenses des ménages (EDM 2023 : tableaux 11-10-0223, 11-10-0224 et 11-10-0125, diffusés le 2026-09-18 après une première diffusion le 2025-05-21), l'Enquête canadienne sur le revenu (11-10-0192, l'année 2023 retenue pour l'accorder à l'EDM, l'année 2024 diffusée le 2026-04-29) et l'IPC annuel (18-10-0005, la moyenne de 2025 diffusée le 2026-01-19).
- Publication : l'EDM tous les deux ans (sa page de Statistique Canada) ; la moyenne annuelle de 2025 de l'IPC diffusée le 2026-01-19 ; les dates officielles sont dans le calendrier des diffusions de Statistique Canada, à relever (son PDF répond 403 à `curl`).
- Estimation : chaque valeur d'interprétation 3 ; une EDM nouvelle change le panier, et la méthode le dit.

### L'auto et le transport en commun (tâche 5.7 pour 2027)

**`ontario/vehicle.json`** (4 valeurs, 3.11)
- Sources : `ontario-droits-permis-immatriculation` (A, page continue, « Mis à jour : 25 juillet 2024 », la plaque « en vigueur le 13 mars 2022 »), `ontario-renouveler-permis-conduire` (A, page continue, « Mis à jour : 14 septembre 2026 »), `estimation-assurance-auto-ottawa` (D, [`../methods/assurance-auto.md`](../methods/assurance-auto.md), sur la prime moyenne de l'ARSF, colonne « En date de juin 2026 » ; la page se met à jour plusieurs fois par an).
- Prix courant : la prime, `validUntil` au 31 décembre de N.
- Outil : l'ARSF refuse ; sa page est imprimée en PDF par le mainteneur (`2026-11-27-fsra-prime-moyenne-texte`).

**`quebec/vehicle.json`** (8 valeurs, 3.11)
- Sources : `saaq-contributions-assurance` (A, « Dernière modification : 21 mai 2026 » ; les contributions de la période 2025 à 2027, celles de 2026 et 2027 indexées), `finances-quebec-bulletin-2026-4-information-complementaire` (A, du 25 mai 2026 : la réduction de l'immatriculation de septembre 2026 à août 2027), `estimation-assurance-auto-gatineau` (D, sur le coût moyen du GAA, « Plan statistique automobile ... 2025 », date à relever).
- Dans l'année : `$.registrationReduction.periods`, la réduction comptée au mois de sa période qui tombe dans l'année (septembre 2026 à août 2027 : quatre mois en 2026, huit en 2027).
- Prix courant : la prime, `validUntil` au 31 décembre de N.
- Outil : la SAAQ refuse ; sa page est imprimée en PDF par le mainteneur (`2026-11-27-saaq-contributions-assurance-texte`). L'annonce de 2026 (la remise sur le permis) était un communiqué de la SAAQ du 2025-11-20 sur `quebec.ca`.

**`gatineau/vehicle.json`** (1 valeur, 3.11)
- Source : `gatineau-budget-2026` (A, le budget de la Ville de Gatineau, adopté au conseil du 18 décembre 2025, résolution CM-2025-794 : la taxe sur l'immatriculation).
- Publication : le budget de 2026 adopté le 2025-12-18 ; l'étude du budget de 2027 du 2 au 6 novembre 2026 (`budget_<N>/budget.fr-CA.pdf`). Une proposition budgétaire n'est pas le budget adopté.

**`federal/vehicle.json`** (1 valeur, 3.11)
- Source : `rncan-bdce-voitures-canada` (B, la Base de données complète sur la consommation d'énergie de RNCan, tableau 2014 à 2023, page modifiée le 2026-03-10 ; le site est instable, réessayer).
- Interprétation 1 : la consommation moyenne de l'année de données la plus récente.

**`ottawa/fuel.json`** (1 valeur, 3.11) et **`gatineau/fuel.json`** (1 valeur, 3.11)
- Sources : `statcan-prix-detail-essence` (B, le tableau 18-10-0001, mensuel, par `--http` ; en 2026, janvier à octobre, diffusé le 2026-11-16), `regie-energie-essence-ordinaire-2026` (B, le prix moyen de l'essence ordinaire par région de la Régie de l'énergie, PDF de l'année, `ordinaire_moyen<N>.pdf`, pied de page « 2026-11-02 »).
- Dans l'année : une moyenne des mois publiés le jour de la tâche (section 2), d'interprétation 2.
- Prix courant : `validUntil` au 31 décembre de N.

**`ottawa/transit.json`** (9 valeurs, 3.12)
- Source : `ottawa-budget-adopte-2026` (A, le budget adopté de la Ville d'Ottawa, « Adopté le 10 décembre 2025 », PDF de 416 pages sur `documents.ottawa.ca`, pages 411 à 413 par `--pdf-page`, tableau « Date d'entrée en vigueur 1 janv. 2026 »).
- Publication : le budget de 2026 adopté le 2025-12-10, son PDF publié le 2026-04-10.
- Dans l'année : `$.periods`, janvier à décembre en 2026 ; une hausse en cours d'année ajoute une période.
- Outil : OC Transpo et `ottawa.ca` refusent ; le budget sur `documents.ottawa.ca`, qui sert l'outil.

**`gatineau/transit.json`** (10 valeurs, 3.12)
- Sources : `sto-grille-tarifaire-2026` (A, la grille tarifaire de la STO, « En vigueur du 1er janvier au 31 décembre », PDF du 2025-12-09), `sto-tarifs-reguliers` et `sto-tarifs-etudiants` (A, pages sans date, à relever).
- Publication : la grille de 2027 créée le 2026-10-28, avec le communiqué du budget de la STO du 2026-10-29 ; celle de 2026, PDF du 2025-12-09.
- Dans l'année : `$.periods`, comme Ottawa.

### Au-delà de l'argent (tâche 5.8 pour 2027)

**`data/beyond-money/2026.json`** (13 points, 37 sources, 62 citations, 3.15 ; servi par 4.4)
- Sources : surtout des pages continues des gouvernements (« Mis à jour » ou « Dernière mise à jour » lu sur chacune), des lois et des documents datés, et quelques chiffres datés (la liste d'attente des services de garde du Québec « Au 31 mai 2025 », les places de l'Outaouais, série mensuelle, la circulation de 2017 sur les ponts). Les points qui suivent l'année : `rent-increases` (le taux légal de l'Ontario, publié en juin pour l'année suivante, et les pourcentages du Tribunal administratif du logement, publiés en janvier : le 19 janvier 2026), `prescription-drug-insurance` (les tarifs de la RAMQ du 1er juillet au 30 juin, annoncés fin juin : le 30 juin 2026), `parental-leave` (le maximum de l'AE, publié en octobre de N-1, et le revenu maximal assurable du RQAP, en février en 2026), `children-transit` et `bridges-and-commute` (les grilles d'OC Transpo et de la STO).
- Outil : la RAMQ refuse ; la nouvelle de `quebec.ca`. Les pages d'Ontario ont « Mis à jour » et « Date de publication » ; celles de `quebec.ca`, « Dernière mise à jour ».
- Les mêmes identifiants de points, que le site nomme ; un point qui ne tient plus, ou un point nouveau, attend le mainteneur.

## 7. Le calendrier de 2027

État relevé le **2026-12-02** (premier relevé le 2026-11-28 par la tâche 5.1, quelques lignes le 2026-11-30) : chaque document de 2027 avec sa date de parution connue et son état ce jour-là, « paru » avec son adresse, ou « attendu ». Aucune valeur n'en a été relevée : chaque tâche de 2027 la lit le jour où elle passe, sous sa propre capture. Une date de parution n'est écrite que si elle a été lue sur un document officiel ; sinon, la date de l'édition de 2026 est donnée pour repère, sans prédire celle de 2027.

En bref, au 2026-12-02 : les documents fédéraux de la paie et de l'indexation de 2027 ont paru (le T4127 de janvier 2027, les taux du RPC, du RPC2 et de l'AE, la page d'indexation), avec la grille de 2027 de la STO, le maximum de 2027 de l'AE, les prix de la CEO du 1er novembre 2026, le tarif D d'Hydro-Québec du 1er avril 2027 (au dossier de la Régie) et les tarifs de base de 2027 d'Enbridge (provisoires) ; depuis le 2026-11-28, s'y ajoutent les données de base de 2027 du RRQ, sur la page « Montants des prestations et données de base 2027 » de Retraite Québec. Restent attendus : les autres documents du Québec (les paramètres de 2027 de Finances Québec, aucune mise à jour économique de l'automne 2026 parue ; les formulaires de Revenu Québec, qui refuse l'outil ; les taux et le revenu maximal assurable du RQAP ; la contribution réduite des services de garde), les pages de l'ARC de l'année en cours, des acomptes et des prestations de juillet 2027, l'enquête d'octobre 2026 de la SCHL (toujours annoncée pour le 8 décembre 2026), la décision de la CEO sur les tarifs de 2027 d'Hydro Ottawa (réplique attendue le 2026-12-11), les trimestres d'Enbridge de 2027 (aucune demande de QRAM de janvier 2027 au registre de la CEO), le panier, l'essence, les budgets des deux villes, les données de 2024 de RNCan et les tarifs de la RAMQ et du TAL. **Une règle change en 2027** : le taux de cotisation de base au RPC baisse le 1er janvier 2027, les taux des cotisations supplémentaires ne changeant pas (T4127 de 2027, page 5, « Changements fédéraux » : « Le 28 avril 2026, le gouvernement du Canada a annoncé la réduction du taux de cotisation de base au RPC [...] à compter du 1er janvier 2027 ») ; elle touche `federal/payroll.json`, le crédit et la déduction du RPC, le navetteur et le cas inverse, et passe par ses cas puis son code (5.9, 5.11).

### 5.3 Impôts et cotisations

| Document de 2027 | Fichiers | Parution connue | État au 2026-12-02 |
|---|---|---|---|
| T4127, Formules pour le calcul des retenues sur la paie, 124e édition, en vigueur le 1er janvier 2027 (ARC) | `federal/payroll`, `federal/income-tax`, `federal/withholding`, `ontario/income-tax`, `ontario/withholding`, `quebec/payroll` | « T4127(F) Rév. 27 (26/11) » ; page d'accueil modifiée le 2026-11-19 | **Paru** : https://www.canada.ca/content/dam/cra-arc/formspubs/pub/t4127-jan/t4127-01-27f.pdf |
| Taux de cotisations au RPC, les maximums et les exemptions (ARC) | `federal/payroll` | ligne « Nouveau 2027 », page modifiée le 2026-11-09 | **Paru** : https://www.canada.ca/fr/agence-revenu/services/impot/entreprises/sujets/retenues-paie/retenues-paie-cotisations/regime-pensions-canada-rpc/taux-cotisations-rpc-maximums-exemptions.html |
| Taux de la deuxième cotisation supplémentaire au RPC (RPC2) et maximums (ARC) | `federal/payroll` | ligne « Nouveau 2027 », page modifiée le 2026-11-09 | **Paru** : https://www.canada.ca/fr/agence-revenu/services/impot/entreprises/sujets/retenues-paie/calculer-retenues/preparer-deductions/deuxieme-taux-maximums-cotisation-supplementaires-rpc.html |
| Taux de cotisation à l'AE et maximums (ARC) | `federal/payroll` | lignes « Nouveau 2027 », hors Québec et Québec, page modifiée le 2026-09-17 | **Paru** : https://www.canada.ca/fr/agence-revenu/services/impot/entreprises/sujets/retenues-paie/retenues-paie-cotisations/assurance-emploi-ae/taux-cotisation-a-ae-maximums.html |
| Rajustement de montants en fonction de l'indexation (ARC), colonne 2027 | `federal/income-tax`, `federal/benefits` | page modifiée le 2026-11-26, deux jours après sa capture de 2026 : ses colonnes se sont décalées | **Paru** : https://www.canada.ca/fr/agence-revenu/services/impot/particuliers/foire-questions-particuliers/rajustement-montants-fonction-indexation-impot-particuliers-prestations.html |
| Taux d'imposition et tranches de revenu pour l'année en cours (2027) (ARC) | `federal/income-tax` | celle de 2026 modifiée le 2026-06-25 | Attendu : la page s'intitule encore « (2026) », modifiée le 2026-06-25 (les seuils de 2027 sont sur la page d'indexation) |
| TD1ON-WS de 2027 (ARC) | `ontario/income-tax` | celui de 2026 créé le 2025-12-03, page des TD1 modifiée le 2025-12-08 | Attendu : `td1on-ws-27f.pdf` répond 404 (`td1on-ws-26f.pdf` répond 200) |
| Acomptes provisionnels, qui paie et dates limites, pour 2027 (ARC) | `federal/settlement` | celles de 2026 modifiées le 2026-01-20 | Attendu : les deux pages disent encore « pour 2026 », modifiées le 2026-01-20 |
| Ligne 43800, pour les résidents du Québec au 31 décembre 2026 (ARC) | `federal/settlement` | modifiée le 2026-01-20 | Attendu : la page vise encore les « Résidents du Québec le 31 décembre 2025 », modifiée le 2026-01-20 |
| Guide 5000-G de 2026 (ARC) | `federal/settlement` | celui de 2025 créé le 2026-01-27 | Attendu : `5000-g-26f.pdf` répond 404 |
| Données de base de 2027 du RRQ (Retraite Québec) | `quebec/payroll` | à relever (la page n'a pas de date) | **Paru** : https://www.retraitequebec.gouv.qc.ca/fr/montants-prestations-et-donnees-base, « Montants des prestations et données de base 2027 », section « Données de base pour l'année 2027 » ; la page du rôle de l'employeur (`retraite-quebec-role-employeur-rrq`) affiche encore « Données de base pour l'année 2026 » |
| Taux de cotisation au RQAP de 2027 (Conseil de gestion de l'assurance parentale) | `quebec/payroll` | celui de 2026, communiqué du 2025-12-16 | Attendu : aucun communiqué de 2027 trouvé ; la page des taux de `quebec.ca` (`.../assurance-parentale/taux-cotisations`, « Dernière mise à jour : 19 mars 2026 ») compare 2025 et 2026, sans nommer 2027 |
| Revenu maximal assurable du RQAP de 2027 (`quebec.ca`) | `quebec/payroll`, `beyond-money` | celui de 2026, « Dernière mise à jour : 26 février 2026 » | Attendu : la page nomme 2025 et 2026, « Dernière mise à jour : 26 février 2026 » |
| Paramètres du régime d'imposition des particuliers de 2027 (Finances Québec) | `quebec/income-tax`, `quebec/childcare`, `quebec/benefits` | ceux de 2026 : couverture « Novembre 2025 », publiés avec la mise à jour économique du 2025-11-25 ; aucune date annoncée pour 2027 | Attendu : `AUTFR_RegimeImpot2027.pdf` répond 404 (celui de 2026, 200) ; la page des publications (« Dernière mise à jour : 5 novembre 2026 ») s'arrête aux paramètres de 2026 et ne compte aucune mise à jour économique de l'automne 2026 |
| Dépenses fiscales, édition 2026 (Finances Québec) | `quebec/payroll`, `quebec/income-tax`, `quebec/benefits`, `quebec/sales-tax` | l'édition 2025 : « Dépôt légal – Mars 2026 » | Attendu : `AUTFR_Depenses_fiscales_2026.pdf` répond 404 (l'édition 2025, 200) ; l'édition 2025 reste citable pour une mesure permanente |
| LE-35 de 2027, TP-1015.F (2027-01), TP-1026 de 2027 (Revenu Québec) | `federal/payroll`, `quebec/withholding`, `quebec/settlement` | éditions de 2026 : « LE-35 (2026-10) », « TP-1015.F (2026-01) », « TP-1026 (2026-02) » | À vérifier par le mainteneur dans un navigateur : Revenu Québec répond encore 403 le 2026-12-02 |
| Guide de la TP-1 et annexe R de 2026 (Revenu Québec) | `quebec/settlement` | éditions de 2025 : « TP-1.G (2025-12) », « TP-1.D.R (2025-12) » | À vérifier par le mainteneur : Revenu Québec répond encore 403 le 2026-12-02 |

Les pages continues de ce groupe (le crédit pour les travailleurs à faible revenu de l'Ontario, « Mis à jour : 15 juillet 2026 » ; la loi de 2023 du Québec) se recapturent telles quelles.

### 5.4 Garde des enfants et prestations

| Document de 2027 | Fichiers | Parution connue | État au 2026-12-02 |
|---|---|---|---|
| Rajustement de montants en fonction de l'indexation (ARC), colonne 2027 : ACE, ACEBE, ACT | `federal/benefits` | page modifiée le 2026-11-26 ; les hausses de l'ACE et de l'ACEBE entrent en vigueur le 1er juillet | **Paru** (adresse plus haut, 5.3) |
| ACE, combien vous pourriez recevoir, période de juillet 2027 à juin 2028 (ARC) | `federal/benefits` | celle de 2026 modifiée le 2026-10-22 ; seule source des taux de réduction | Attendu : la page n'a encore que juillet 2026 à juin 2027 (et juillet 2025 à juin 2026), modifiée le 2026-10-22 |
| ACEBE, montants des versements, ligne « 2026 (juillet 2027 à juin 2028) » (ARC) | `federal/benefits` | modifiée le 2026-06-08 | Attendu : la ligne la plus récente est encore « 2025 (juillet 2026 à juin 2027) », page modifiée le 2026-06-08 |
| Budget fédéral 2026 : l'ACT renommée « Allocation aux travailleurs pour bâtir le Canada » en 2027, son avance réduite, le supplément de l'ACEBE de 2027 | `federal/benefits` | budget déposé le 2026-11-05 : https://budget.canada.ca/2026/report-rapport/tm-mf-fr.html | Paru, **proposé, pas adopté** : il entrerait en vigueur à la sanction royale ; aucune loi d'exécution du budget de 2026 trouvée le 2026-12-02 ; la loi est à relever avant de compter ces mesures |
| Prestation ontarienne pour enfants, programmes de l'Ontario administrés par l'ARC, feuilles du CIOCEIF de 2027 | `ontario/benefits` | celles de 2026 : « Mis à jour : 30 juin 2026 », modifiées le 2026-07-30 (premier versement de 2026 le 10 juillet 2026) | Attendu : la page des feuilles du CIOCEIF n'offre que 2026, 2025, 2024 et 2023 ; la page des programmes de l'Ontario (modifiée le 2026-07-30) décrit encore juillet 2026 à juin 2027 |
| Contribution réduite du 1er janvier 2027 (ministère de la Famille, avis de la Gazette officielle) | `quebec/childcare` | page des tarifs « Dernière mise à jour : 3 novembre 2025 » ; les règles budgétaires 2026-2027 (PDF du 2026-11-24) annoncent qu'elle « pourra être modifiée le 1er janvier 2027 » par un avis de la Gazette | Attendu : ni l'avis ni la page des tarifs de 2027 trouvés ; la page des tarifs dit encore « Pour 2026 », « Dernière mise à jour : 3 novembre 2025 » |
| Paramètres de 2027 de Finances Québec : la prime au travail, le crédit pour solidarité, l'Allocation famille de janvier 2027 | `quebec/childcare`, `quebec/benefits` | voir 5.3 | Attendu : `AUTFR_RegimeImpot2027.pdf` répond encore 404 ; la page « Montants des prestations et données de base 2027 » de Retraite Québec écrit toujours pour l'Allocation famille « Données à venir », avec les montants de 2026 (https://www.retraitequebec.gouv.qc.ca/fr/montants-prestations-et-donnees-base) |
| Annexe P de 2026, TP-1.D.P (2026-12) (Revenu Québec) | `quebec/benefits` | celle de 2025, « (2025-12) » | À vérifier par le mainteneur : Revenu Québec répond encore 403 le 2026-12-02 |
| Supplément pour fournitures scolaires de l'année scolaire 2027-2028 (Retraite Québec) | `quebec/benefits` | à relever | Attendu : la page de la mesure et celle des montants de 2027 ne portent encore que sur l'année scolaire 2026-2027 |

Sans objet, à recapturer telles quelles : la Loi de l'impôt sur le revenu (articles 63 et 122.7, modifiés le 2026-11-26 sans changer les citations), le Règl. de l'Ont. 137/15 (modifié le 1er janvier 2027 par le Règl. 197/26, qui ne touche pas l'article 77.2 cité), la Loi de 2007 sur les impôts de l'Ontario, la page du crédit pour la garde d'enfants de l'Ontario (sans année). Le « Versement spécial pour l'épicerie et l'énergie » du Québec (bulletin 2026-4) est ponctuel, pour juillet 2025 à juin 2026 : sans effet sur 2027.

### 5.5 Le logement

| Document de 2027 | Fichiers | Parution connue | État au 2026-12-02 |
|---|---|---|---|
| Enquête sur les logements locatifs d'octobre 2026 (SCHL), les quatre tableaux du portail | `ottawa/rent`, `gatineau/rent` | annoncée pour le **8 décembre 2026** par le calendrier des rapports de la SCHL (https://www.cmhc-schl.gc.ca/professionnels/marche-du-logement-donnees-et-recherche/calendrier-des-rapports, « Les dates de diffusion peuvent changer ») ; celle d'octobre 2025, le 2025-12-11 | Attendu : le calendrier des rapports annonce toujours le « Rapport sur le marché locatif » pour le 8 décembre 2026 ; le portail n'offre encore que jusqu'à « octobre 2025 » ; les quartiers et les cotes publiés peuvent changer |
| Prix de la grille réglementée de la CEO du 1er novembre 2026 (janvier à octobre 2027) | `ottawa/electricity` | en vigueur le 2026-11-01 | **Paru** sur la page d'Hydro Ottawa (https://hydroottawa.com/fr/residentiel/tarifs-et-facturation/votre-facture-et-vos-tarifs-expliques, « En vigueur à compter du 1er novembre 2026 ») ; la fiche PDF française d'Hydro Ottawa n'est pas trouvée sous son nom habituel (`2026-11/HOL-RPP-RATES-2026-11-F.pdf` répond 404 le 2026-12-02, et la page n'en donne pas le lien), et le document de la CEO est à vérifier par le mainteneur (`oeb.ca` ne répond pas à l'outil) |
| Prix de la grille de la CEO du 1er novembre 2027 (novembre et décembre 2027) | `ottawa/electricity` | « mis à jour le 1er novembre de chaque année » | Attendu (section 2) |
| Remboursement de l'électricité de l'Ontario (Règl. de l'Ont. 363/16) | `ottawa/electricity` | le Règl. 328/26, publié le 2026-10-09, en vigueur le 2026-11-01 ; le règlement refondu est à jour au 2026-11-25 sans modification postérieure | Paru pour novembre 2026 ; un changement au 1er novembre 2027 demanderait un règlement nouveau |
| Tarifs de distribution de 2027 d'Hydro Ottawa (CEO, dossier EB-2026-0051) | `ottawa/electricity` | demande déposée le 2026-08-14 ; ordonnance de procédure du 2026-10-20 : observations au 2026-11-30, réplique au 2026-12-11 | Attendu : aucune décision le 2026-12-02 ; les observations du personnel de la CEO et des intervenants ont été déposées le 2026-11-30, la réplique est attendue le 2026-12-11 ; les pièces annoncent deux périodes, janvier à mai et juin à décembre 2027 |
| Tarif D d'Hydro-Québec au 1er avril 2027 | `gatineau/electricity` | fixé par la Régie de l'énergie, décision D-2026-081 du 2026-07-30, qui ordonne de le publier au plus tard 60 jours avant son entrée en vigueur ; texte déposé au dossier (pièce B-0254, « Texte des Tarifs d'électricité en vigueur le 1er avril 2027 », 2026-08-14) : https://www.regie-energie.qc.ca/fr/participants/dossiers/R-4307-2025/doc/R-4307-2025-B-0254-Dem-Piece-2026_08_14.pdf | **Paru à la Régie**, pas encore chez Hydro-Québec (le 2026-12-02, ses adresses servent encore l'édition de 2026 : texte « En vigueur le 1er avril 2026 », grille créée le 2026-03-31). Les articles que modifie la décision D-2026-123 du 2026-11-03 (rectifiée le 2026-11-26) ne comprennent pas l'article 2.5 cité ; citer le texte publié par Hydro-Québec, ou la pièce de la Régie, avec sa justification |
| Décisions trimestrielles (QRAM) d'Enbridge Gas de janvier, avril, juillet et octobre 2027 (CEO) | `ottawa/natural-gas` | celles de 2026 datées du 2025-12-19, du 2026-03-24, du 2026-06-23 et du 2026-09-24 | Attendu : toujours aucune demande de QRAM de janvier 2027 sur `rds.oeb.ca` le 2026-12-02 (la plus récente d'Enbridge, EB-2026-0221, est celle d'octobre 2026) ; les trimestres après le premier selon la section 2 |
| Tarifs de base de 2027 d'Enbridge Gas (CEO, EB-2026-0157) | `ottawa/natural-gas` | décision et ordonnance tarifaire du 2026-11-24, en vigueur le 1er janvier 2027 « on an interim basis » | **Paru** : https://www.rds.oeb.ca/CMWebDrawer/Record/965416/File/document (son annexe A, le tarif 1 de la zone EGD) ; provisoire, en attendant un appel, et appliqué avec le QRAM de janvier 2027 |
| Avis du tarif 1 d'Enbridge de janvier 2027 | `ottawa/natural-gas` | celui d'octobre 2026, PDF du 2026-09-22 | Attendu, à la même adresse fixe, qui sert encore l'avis d'octobre 2026 (« effective Oct. 1, 2026 ») |
| Base de données complète sur la consommation d'énergie (RNCan), secteur résidentiel, année de données 2024 | `ottawa/energy-use`, `gatineau/energy-use` | les tableaux de 2018 à 2023, sans date | Attendu : `year=2024` répond encore « Table report could not be obtained » le 2026-12-02 (`year=2023` sert ses tableaux) ; sinon, recapturer les tableaux de 2023 |

**Les propriétaires** (décision du mainteneur du 2026-11-30, tâche 5.18 ; état relevé le 2026-11-30 par 5.17, [`../research/proprietaires.md`](../research/proprietaires.md), puis le **2026-12-02**) :

| Document de 2027 | Fichiers | Parution connue | État au 2026-12-02 |
|---|---|---|---|
| Date d'évaluation de la SEFM pour 2027 | `ottawa/property-tax` | page des avis de la SEFM (`mpac-avis-notifications`) | **Paru** : « La date d’évaluation fixée pour 2027 demeure le 1er janvier 2016 » |
| Indice des prix des logements neufs (Statistique Canada, 18-10-0205-01) | `ottawa/property-tax` | chaque mois, vers le 20 | Le dernier mois publié le jour de la tâche (octobre 2026, diffusé le 2026-11-18, au 2026-12-02) |
| Budget adopté de 2027 de la Ville d'Ottawa (tarifs d'eau du 1er avril 2027, frais des déchets) | `ottawa/water`, `ottawa/property-tax` | budget provisoire en novembre 2026, adopté en décembre 2026 | Attendu : le livre du budget adopté de 2027 sur `documents.ottawa.ca` (`2027 Adopted Budget Book French Condensed.pdf` répond 503 le 2026-12-02, celui de 2026 répond 200) ; le budget provisoire de 2027 donne la maison urbaine moyenne |
| Taux d'imposition de 2027 de la Ville d'Ottawa (règlement) | `ottawa/property-tax` | règlement du printemps 2027 (factures finales en mai) | Attendu ; `ottawa.ca` refuse l'outil (403 encore le 2026-12-02) : téléchargement du mainteneur |
| Taux scolaire de l'Ontario de 2027 (Règl. 400/98) | `ottawa/property-tax` | une modification du règlement, avant les factures | Attendu, non relu le 2026-12-02 : Lois-en-ligne répond 403 à WebFetch (l'outil de capture le sert) |
| Droits de cession immobilière de l'Ontario | `ontario/land-transfer-tax` | taux fixés par la loi, sans indexation | Sans objet : à recapturer |
| Règlement de taxation de 2027 de la Ville de Gatineau | `gatineau/property-tax` | adopté en décembre 2026 | Attendu : ni le règlement ni le budget de 2027 de la Ville trouvés (`budget_2027/budget.fr-CA.pdf` répond 404 le 2026-12-02) |
| Rôle de Gatineau de 2027 à 2029 (marché du 1er juillet 2025) et son facteur comparatif de 2027 (MAMH) | `gatineau/property-tax` | rôle déposé ; le fichier du MAMH n'a pas de ligne de 2027 pour Gatineau | Attendu : le fichier du MAMH n'a encore, pour Gatineau (81017), que les lignes de 2025 et de 2026 le 2026-12-02 ; le facteur scolaire de 2027-2028, celui de la première année du nouveau rôle |
| Taux de la taxe scolaire de 2027-2028 | `quebec/school-tax` | publié à la Gazette officielle au plus tard le 15 juin 2027 | Attendu ; celui de 2026-2027 couvre janvier à juin 2027 |
| Tranches des droits de mutation de 2027, et les taux de Gatineau au-delà de 500 000 $ | `gatineau/transfer-duties` | les tranches du Québec publiées le 31 juillet 2026 (`quebec-tranches-droits-mutation-2027`) | **Paru** pour les tranches (64 400 $ et 322 600 $) ; les taux de Gatineau de 2027 attendus : la page de la Ville ne nomme pas 2027 le 2026-12-02 (son taux au-delà de 500 000 $ est sous « Tranches de la base d'imposition 2026 ») |
| Crédit d'impôt remboursable pour l'accès à la propriété (sa loi) | `quebec/home-buyers` | annoncé le 17 avril 2026 (bulletin 2026-2) | Attendu : la loi qui l'adopte, pas trouvée le 2026-12-02 |
| Taux de base fédéral de 2027 | `federal/income-tax` | page des taux de l'ARC | Voir 5.3 |
| Base de données complète sur la consommation d'énergie (RNCan), maisons unifamiliales, année de données 2024 | `ottawa/energy-use`, `gatineau/energy-use` | comme les appartements, plus haut | Attendu : `year=2024` du tableau 35 (Québec) répond aussi « Table report could not be obtained » le 2026-12-02 |
| Utilisation de l'eau potable (Statistique Canada, 38-10-0271-01), année 2026 | `ottawa/water` | une enquête aux deux ans | Sans objet : l'année 2024 reste la plus récente |

### 5.6 Les taxes de vente et le panier

| Document de 2027 | Fichiers | Parution connue | État au 2026-12-02 |
|---|---|---|---|
| Tableau des taux de la TPS et de la TVH (ARC) | les trois `sales-tax` | page continue, « Date de modification : 2025-04-01 » | Sans objet : la page dit encore ce que les fichiers citent, toujours modifiée le 2025-04-01 le 2026-12-02 ; à recapturer |
| RC4022, Renseignements généraux sur la TPS/TVH pour les inscrits (ARC) | `federal/sales-tax` | « RC4022(F) Rév. 25 », page du 2026-01-07 | Sans objet : toujours `rc4022-25f.pdf`, page du 2026-01-07 le 2026-12-02 ; à recapturer |
| Remises au point de vente de l'Ontario | `ontario/sales-tax` | page continue, « Mis à jour : 19 mars 2025 » | Sans objet : à recapturer ; ni le budget de l'Ontario de 2026 ni son exposé d'automne n'en parlent |
| Bulletin d'information 2026-4 et suivants (Finances Québec) | `quebec/sales-tax` | 2026-4 du 2026-05-25, la détaxation à compter du 15 juillet 2026, sans date de fin ; 2026-5 (26 juin), 2026-6 (12 août), 2026-7 (5 novembre) ne touchent pas le panier | Paru pour 2026 ; le 2026-12-02, le bulletin le plus récent de la page des publications est encore le 2026-7, et aucune mise à jour économique de l'automne 2026 du Québec n'y figure (à relire quand elle paraîtra) |
| Enquête sur les dépenses des ménages (Statistique Canada) | `federal/household-spending` | l'EDM de 2023, diffusée le 2026-09-18 ; tous les deux ans | Attendu : le tableau 11-10-0223 s'arrête encore à 2023 (diffusé le 2026-09-18) ; aucune date annoncée |
| Enquête canadienne sur le revenu (11-10-0192) | `federal/household-spending` | l'année 2024 diffusée le 2026-04-29 (le fichier retient 2023, l'année de l'EDM) | L'année 2025 attendue, sans date lue : le tableau s'arrête encore à 2024 le 2026-12-02 |
| IPC, moyenne annuelle de 2026 (18-10-0005) | `federal/household-spending` | celle de 2025 diffusée le 2026-01-19 | Attendu : le tableau s'arrête encore à 2025 le 2026-12-02 ; l'IPC de novembre 2026 sera diffusé le 14 décembre (Le Quotidien du 2026-11-16) ; la date de l'IPC de décembre est à lire au calendrier des diffusions (sa page HTML ne montre que les deux semaines à venir, jusqu'au 11 décembre) |

Le budget fédéral de 2026 (2026-11-05) ne touche aucune règle du panier (ses mesures de TPS visent la massothérapie et des appareils de thérapie).

### 5.7 L'auto et le transport en commun

| Document de 2027 | Fichiers | Parution connue | État au 2026-12-02 |
|---|---|---|---|
| Droits des permis de conduire et des certificats d'immatriculation ; Renouveler votre permis de conduire (Ontario) | `ontario/vehicle` | pages continues, « Mis à jour : 25 juillet 2024 » et « 27 novembre 2026 » (un avis de service ajouté) | Sans objet : à recapturer |
| Prime moyenne de l'assurance auto de l'Ontario (ARSF) | `ontario/vehicle` (estimation D) | colonne « En date de juin 2026 » ; mises à jour plusieurs fois par an | À vérifier par le mainteneur dans un navigateur : l'ARSF refuse l'outil (403 encore le 2026-12-02) |
| Contributions d'assurance de 2027 et remise sur le permis (SAAQ) | `quebec/vehicle` | la grille « en vigueur de janvier 2025 à décembre 2027 » (2026 et 2027 indexées) ; l'annonce de 2026, communiqué du 2025-11-20 | Attendu, à vérifier par le mainteneur : la SAAQ refuse l'outil (captcha Radware encore le 2026-12-02) ; aucun communiqué de 2027 trouvé sur `quebec.ca` (un article de presse du 2026-11-18 dit les montants de 2027 dévoilés, une source secondaire) |
| Réduction de l'immatriculation, septembre 2026 à août 2027 (Finances Québec) | `quebec/vehicle` | document du 2026-05-25 | Paru pour la période ; aucune prolongation après août 2027 trouvée |
| Coût moyen des voitures de tourisme (GAA) | `quebec/vehicle` (estimation D) | données de 2025, date à relever | Attendu : la page porte encore sur 2025 (« Plan statistique automobile [...] 2025 ») le 2026-12-02 |
| Budget 2027 de la Ville de Gatineau (taxe sur l'immatriculation) | `gatineau/vehicle` | celui de 2026 adopté le 2025-12-18 ; étude du budget 2027 du 2 au 6 novembre 2026 | Attendu : `budget_2027/budget.fr-CA.pdf` répond encore 404 le 2026-12-02 ; la proposition budgétaire n'est pas le budget adopté |
| Consommation des voitures, Base de données complète sur la consommation d'énergie (RNCan) | `federal/vehicle` | tableau 2014 à 2023, page modifiée le 2026-03-10 | Attendu : l'année de données 2024 n'est pas publiée (`year=2024` répond « Table report could not be obtained » le 2026-12-02) |
| Prix de détail de l'essence (Statistique Canada, 18-10-0001) | `ottawa/fuel` | mensuel ; octobre 2026 diffusé le 2026-11-16 | Attendu : aucun mois de 2027 ; le tableau s'arrête à octobre 2026 le 2026-12-02 |
| Prix moyen de l'essence ordinaire par région, 2027 (Régie de l'énergie) | `gatineau/fuel` | celui de 2026, pied de page du 2026-11-02 | Attendu : `ordinaire_moyen2027.pdf` répond encore 404 le 2026-12-02 (celui de 2026, 200) |
| Budget adopté 2027 de la Ville d'Ottawa (tarifs d'OC Transpo) | `ottawa/transit`, `beyond-money` | celui de 2026 adopté le 2025-12-10, son PDF publié le 2026-04-10 | Attendu, à vérifier par le mainteneur : `ottawa.ca` et `octranspo.com` refusent l'outil (403 encore le 2026-12-02) ; `2027 Adopted Budget Book French Condensed.pdf` répond 503 sur `documents.ottawa.ca`, où celui de 2026 répond 200 ; une revue de la structure tarifaire annoncée par OC Transpo en 2025 pourrait changer les catégories |
| Grille tarifaire 2027 (STO) | `gatineau/transit`, `beyond-money` | PDF créé le 2026-10-28 ; communiqué du budget 2027 du 2026-10-29 (budget déposé à la Ville le 8 décembre) | **Paru** : https://www.sto.ca/site/assets/files/2177/tarification_-_2027.pdf, « Tarifs en vigueur le 1 janvier 2027 », depuis https://www.sto.ca/tarifs/grille/ ; la grille est refondue (une seule catégorie réduite « Étudiant, Aîné, Écho ») et ne donne ni l'âge de la gratuité des enfants ni l'âge des étudiants, à lire sur les pages de la STO (`sto-tarifs-reguliers`, `sto-tarifs-etudiants` et la page des tarifs enfants et familles), pas encore mises à jour le 2026-12-02 (la page des étudiants décrit l'automne 2026, celle des enfants et familles ne nomme aucune année) |

### 5.8 Au-delà de l'argent

Au 2026-11-28, des 37 sources de 2026, 36 disaient encore ce que le fichier cite (58 citations sur 62 retrouvées en ligne, les 7 PDF identiques à leur capture) ; les citations réécrites le 2026-12-01 sont dans le « Résultat » de la roadmap.

| Document de 2027 | Point | Parution connue | État au 2026-12-02 |
|---|---|---|---|
| Combien vous pourriez recevoir, prestations de maternité et parentales de l'AE (EDSC) | `parental-leave` | réécrite le 2026-11-27, après sa capture : ses 4 citations n'y sont plus (le maximum dans un bloc replié, les semaines sur la page d'ensemble) | Recapturées et réécrites le 2026-12-01 (captures `2026-12-01-canada-ae-maternite-parentales-montant` et `2026-12-01-canada-ae-maternite-parentales-apercu`, source nouvelle `edsc-ae-maternite-parentales-apercu`, « Résultat » de la roadmap) ; le maximum de 2027 a paru : https://www.canada.ca/fr/emploi-developpement-social/programmes/assurance-emploi/ae-liste/assurance-emploi-employeurs/reduction-taux-cotisation/maximum-remuneration-assurable-2027.html (modifiée le 2026-10-27) |
| Revenu maximal assurable du RQAP de 2027 | `parental-leave` | voir 5.3 | Attendu : la page nomme 2025 et 2026 le 2026-12-02 |
| Augmentations des loyers résidentiels (Ontario) | `rent-increases` | « Mis à jour : 23 juin 2026 », le taux légal de 2027 déjà publié et cité | **Paru** : https://www.ontario.ca/fr/page/augmentations-des-loyers-residentiels |
| Le calcul de l'ajustement des loyers en 2027 (TAL, `quebec.ca`) | `rent-increases` | celui de 2026, nouvelle du 2026-01-19 | Attendu : aucune nouvelle de 2027 trouvée le 2026-12-02 |
| Ajustement des tarifs du régime public d'assurance médicaments au 1er juillet 2027 (RAMQ, `quebec.ca`) | `prescription-drug-insurance` | celui de 2026, nouvelle du 2026-06-30 | Attendu : aucune nouvelle de 2027 trouvée le 2026-12-02 (la RAMQ répond 403) |
| Grille tarifaire 2027 (STO) | `children-transit`, `bridges-and-commute` | voir 5.7 | **Paru** ; la règle des enfants de 12 ans et moins n'y est plus imprimée : elle se lit sur https://www.sto.ca/tarifs/grille/tarifs-enfants-et-familles/ ; la catégorie « 20 ans et moins » citée n'existe plus |
| Budget adopté 2027 de la Ville d'Ottawa | `children-transit` | voir 5.7 | Attendu (voir 5.7) |
| Pont Alexandra : projet de remplacement (SPAC) | `bridges-and-commute` | modifiée le 2026-11-13 ; le projet passe à Logement, Infrastructures et Collectivités Canada, et ses adresses changeront | À surveiller : le 2026-12-02, la page est toujours servie par SPAC à la même adresse (modifiée le 2026-11-13) et annonce que le projet relève de Logement, Infrastructures et Collectivités Canada depuis le 2 novembre 2026 et que ses adresses changeront |

Les chiffres datés à relire en 2027 : la liste d'attente des services de garde du Québec (« Au 31 mai 2025 », la page du 2026-10-15 la dit encore la dernière disponible), les places de l'Outaouais (série mensuelle, dernière ligne au 31 août 2026), la circulation de 2017 sur les ponts, les travaux du pont Macdonald-Cartier (fin prévue en 2027).

### Les oracles des cas de 2027 (5.9, 5.10)

Les quatre parcours de `tools/capture/flows/` saisissent l'année du cas, et échouent (`year-not-offered`) tant que leur calculateur ne la propose pas. Relevé en direct le 2026-11-28, sur un cas de 2026 (montants identiques à ceux des relevés gardés par les cas) puis sur une copie de 2027 :

| Calculateur | Parcours | Ce qu'il propose le 2026-11-28 | Un cas de 2027 |
|---|---|---|---|
| Calculateur en direct de retenues sur la paie (ARC) | `cra-pdoc` | les années 2026, 2025, 2024 et 2023 | Attendu : 2027 n'est pas proposée |
| Canadian Income Tax Calculator (TaxTips.ca) | `taxtips-ontario` | les années 2025 et 2026 (de même le 2026-12-02, « Choose tax year ») | Attendu |
| Calculateur de prestations pour enfants et familles (ARC) | `cra-cfbc` | les années de base 2025 et 2024 (version de l'écran du 2026-10-17) | Attendu : un cas de 2027 demande l'année de base 2026 |
| Calcul de votre revenu disponible (Finances Québec) | `finances-quebec-revenu-disponible` | « 2025 et 2026 », ses deux colonnes | Attendu : un cas de 2027 demande la version « 2026 et 2027 » |

Les dates où chacun proposera 2027 sont à relever : aucune n'est annoncée. Les feuilles des cas de 2027 suivent les formulaires de 2026 s'ils ont paru (T1 et annexes de l'ARC, TP-1 et annexes de Revenu Québec, attendus au début de 2027 : le guide 5000-G de 2026 répond 404), sinon ceux de 2025, et la feuille le dit.
