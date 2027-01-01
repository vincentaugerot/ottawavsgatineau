# Le déploiement sur Railway

Ce que le dépôt prépare (tâche 5.14) et ce que le mainteneur fait, pas à pas, pour mettre l'API et le site en ligne sur leurs domaines, l'indexation ouverte depuis le lancement du 29 décembre 2026 (D9 et ses compléments, `../architecture.md`). Le site, d'abord fermé par un mot de passe (complément du 2026-11-28), est ouvert depuis que le dépôt est public (complément du 2026-12-04). Aucun secret n'est écrit ici ni dans le dépôt : chacun vit dans Railway ou dans les secrets de GitHub.

## Ce que le dépôt fournit

| Fichier | Rôle |
|---|---|
| `Dockerfile`, `.dockerignore` | L'image de l'API : la solution publiée en Release avec les analyseurs de HardSlice, les données de `data/` embarquées, le runtime ASP.NET Core sous son utilisateur sans privilège, avec `libgssapi-krb5-2` que Npgsql charge (5.H), le port de `PORT` (8080 sans lui). |
| `src/OttawaVsGatineau/appsettings.Production.json` | L'origine du site permise par CORS, `https://ottawavsgatineau.com`. |
| `src/OttawaVsGatineau/appsettings.json` | Les limites de requêtes par adresse (120 par minute pour toute l'API, 10 écritures par 10 minutes) et les niveaux des journaux : `Warning` pour `Microsoft.AspNetCore` et pour le SQL d'EF Core, qui ne s'écrit plus à chaque requête (5.H, `../deploying.md`, « The logs »). |
| `src/OttawaVsGatineau/Shared/Http/` | L'adresse du visiteur derrière le proxy de Railway (`ForwardedHeadersSettings`, allumée par `ForwardedHeaders__RailwayEdge` sur Railway seulement), la limite de requêtes par adresse sur toute l'API, la compression des réponses (Brotli, gzip), le contrôle de santé `GET /health`, et celui de la boîte d'envoi, `GET /health/outbox`, pour une surveillance, jamais pour Railway (5.H). |
| `web/deploy/Dockerfile`, `web/deploy/Caddyfile` | L'image du site : Caddy et les fichiers de `web/dist/`. Le contrôle de santé `/health`, les autres hôtes redirigés en 301 vers le domaine avec leur chemin, la racine vers `/fr/`, les en-têtes de sécurité et la politique de contenu, le cache (un an pour `_astro/`, revalidé pour les pages), la compression, la page 404 avec son statut. |
| `.railway/railway.ts` | Le projet Railway `ottawavsgatineau` en Infrastructure as Code : les services `api` et `site`, leur région (`us-east4`), leurs domaines, leur contrôle de santé, leurs variables hors secrets (chacun marqué `preserve()`). Railway ne le lit jamais pendant un déploiement : le mainteneur l'applique à la main. |
| `.github/workflows/web.yml` | À chaque push et chaque pull request, la répétition du déploiement (les deux images lancées sur le runner et vérifiées). Sur `main`, une fois `DEPLOY` allumé, le build du site pour son domaine, son envoi au service `site` (`railway up`), l'attente du nouveau déploiement, puis la vérification sur les domaines ; chaque jour à 5 h 30 UTC aussi, pour que le niveau du jour des citations suive la date. |
| `docs/deploying.md` | Écrit par HardSlice, en anglais : les journaux et la boîte d'envoi (`outbox_messages`), son réglage, ses messages en échec à remettre dans la file. Aucun module n'en a encore besoin. |
| `web/scripts/verify-deployment.ts` | La vérification après un déploiement (`pnpm --dir web deployment:verify`), et `web/scripts/rehearse-deployment.ts` sa répétition locale (`pnpm --dir web deployment:rehearse`, Docker requis). |

L'API se déploie par l'intégration GitHub de Railway, une fois réussis tous les contrôles du commit sur `main` (`checkSuites` du service `api`), et seulement si le commit touche ce que l'image lit (`watchPatterns`). Le site se déploie par `web.yml`, jamais depuis le dépôt par Railway.

## 1. La base de données (P4)

D2 et son complément du 2026-11-30 : la base `ottawavsgatineau`, avec un rôle à elle, dans le PostgreSQL du projet Railway `canada` (`us-east4`, image `ghcr.io/railwayapp-templates/postgres-ssl:18`, qui sert TLS), jointe par son proxy TCP public (le réseau privé ne traverse pas les projets). Faite par le mainteneur le 2026-11-30, migration `AddWaitlistSignups` appliquée.

L'instance `pgvector` de `side-hub`, choisie d'abord, a été écartée : elle est en `europe-west4` et ne sert pas TLS (`SSL Mode=Require` y est refusé). Ne jamais passer à `SSL Mode=Prefer` pour contourner un refus : Npgsql retombe alors en clair.

Les courriels sont gardés aux États-Unis : l'évaluation des facteurs relatifs à la vie privée de la loi québécoise (4.11) et la politique de confidentialité doivent le couvrir avant la première inscription réelle.

Pas à pas, pour refaire la base :

1. Dans la base `railway` de l'instance, en `psql` par le proxy TCP (son adresse et son mot de passe sont dans les variables du service `Postgres` du projet `canada`) :

   ```sql
   CREATE ROLE ottawavsgatineau LOGIN PASSWORD '<un mot de passe nouveau>';
   CREATE DATABASE ottawavsgatineau OWNER ottawavsgatineau;
   ```

2. La chaîne de connexion de l'API, gardée pour l'étape 2 :

   ```text
   Host=<hôte du proxy TCP>;Port=<port du proxy TCP>;Database=ottawavsgatineau;Username=ottawavsgatineau;Password=<le mot de passe>;SSL Mode=Require
   ```

3. La migration, depuis un clone du dépôt (l'API ne migre jamais sa base, D2) :

   ```text
   dotnet tool restore
   dotnet ef database update --project src/OttawaVsGatineau --connection '<la chaîne de connexion>'
   ```

   La chaîne entre guillemets simples : entre guillemets doubles, bash et zsh interprètent un `!` du mot de passe. Elle crée la table `WaitlistSignups` (migration `AddWaitlistSignups`, 4.11), puis la table `outbox_messages` de la boîte d'envoi de HardSlice (migration `AddOutbox`, 5.H). Chaque migration future s'applique de la même façon, avant le déploiement de l'API qui en a besoin. `dotnet ef migrations list --project src/OttawaVsGatineau --connection '<la chaîne de connexion>'` marque `(Pending)` celles que la base n'a pas.

   En production, `AddOutbox` attend d'être appliquée (2026-12-09) : l'API s'en passe tant qu'aucun module n'a d'effet après validation (`OutboxPublisher` s'arrête au démarrage sans rien lire, et `GET /health`, que Railway appelle, ne lit pas la base), mais `GET /health/outbox` répond 503 sans elle. L'appliquer à la prochaine occasion, comme ci-dessus.

## 2. Le projet Railway (P5)

1. Installer la CLI de Railway (5.71 ou plus récente), puis `railway login`.
2. Créer le projet vide `ottawavsgatineau` (tableau de bord, ou `railway init --name ottawavsgatineau`), et donner à l'application GitHub de Railway l'accès au dépôt `vincentaugerot/ottawavsgatineau`.
3. Depuis `.railway/` du dépôt :

   ```text
   pnpm install --frozen-lockfile
   railway link            # le projet ottawavsgatineau, l'environnement production
   ```

   La configuration de Railway ne crée jamais un domaine personnalisé : elle ne garde que ceux qui existent, et `railway config plan` refuse les autres (« Custom-domain registration is not supported by Railway configuration »). La première fois, dans cet ordre :

   1. Mettre en commentaire les deux lignes `domains:` de `railway.ts`, sans les commiter.
   2. `railway config plan` (relire : deux services à créer, `api` et `site`, et leurs variables), puis `railway config apply`.
   3. Créer les domaines, qui n'attendent pas le DNS (chacun affiche les enregistrements à créer chez Cloudflare, section 3) :

      ```text
      railway domain api.ottawavsgatineau.com --service api --port 8080
      railway domain ottawavsgatineau.com --service site --port 8080
      railway domain www.ottawavsgatineau.com --service site --port 8080
      ```

   4. Remettre les deux lignes `domains:` (`git checkout railway.ts`), puis `railway config plan`, qui ne doit plus rien annoncer pour les domaines.

   Lancer `railway` directement, jamais à travers une autre commande (`timeout`, par exemple) : le paquet `railway` vérifie la version du programme qui l'a lancé, et répond sinon « requires Railway CLI 5.42.1 or newer ».

4. Les variables secrètes, marquées `preserve()` dans `railway.ts` (si le plan refuse une variable `preserve()` encore absente, les poser d'abord, puis planifier de nouveau) :

   ```text
   railway variables --service api --set 'ConnectionStrings__Database=<la chaîne de connexion de la section 1>'
   ```

   La valeur entre guillemets simples : le mot de passe de la base peut contenir un `!`, que le shell interpréterait entre guillemets doubles.

5. Dans les réglages du dépôt sur GitHub (Settings, Secrets and variables, Actions) :
   - le secret `RAILWAY_TOKEN` : un jeton de projet de l'environnement `production` (Railway, Project Settings, Tokens) ;
   - la variable `DEPLOY` à `true`, qui allume le job `deploy` de `web.yml`. Sans elle, `web.yml` construit, teste et répète le déploiement, sans rien envoyer.

## 3. Les domaines (P6)

1. Acheter `ottawavsgatineau.com` chez Cloudflare, seul (complément de D9 du 2026-11-30).
2. Pour chaque domaine que `railway domain` a créé (section 2 : `api.ottawavsgatineau.com` au service `api` ; `ottawavsgatineau.com` et `www.ottawavsgatineau.com` au service `site`), Railway affiche l'enregistrement à créer : un `CNAME` vers sa cible, et parfois un `TXT` de vérification. Les créer chez Cloudflare, **en DNS seul** (le nuage gris, jamais le mandataire), le domaine racine par un `CNAME` sur `@`, que Cloudflare aplatit. Railway émet alors les certificats et redirige HTTP vers HTTPS.

   Le DNS seul est la décision du 2026-11-28 (« Ce qui précède l'API », phase 5 de la feuille de route) : l'API lit l'adresse du visiteur dans `X-Forwarded-For`, que seul le proxy de Railway écrit ; un mandataire de Cloudflare devant elle ferait de chaque visiteur une adresse de Cloudflare, et la limite par adresse les compterait tous ensemble.

3. L'adresse `vie-privee@ottawavsgatineau.com` de la politique de confidentialité (4.11) : le routage de courriel de Cloudflare (Email Routing) vers la boîte du mainteneur, puis un courriel d'essai qui arrive.

## 4. Le premier déploiement

1. Pousser `main`, ou lancer `web.yml` à la main sur `main` (GitHub, Actions, Web, Run workflow). L'API se construit chez Railway une fois les contrôles réussis ; le job `deploy` envoie le site, attend que la page d'accueil servie soit celle du build, puis vérifie les domaines.
2. La vérification se lance aussi à la main, depuis un clone :

   ```text
   OTHER_SITE_URLS=https://www.ottawavsgatineau.com \
   pnpm --dir web deployment:verify
   ```

   Elle contrôle le site ouvert sans mot de passe, chaque sorte de page (son statut, sa compression, ses en-têtes, ouverte à l'indexation, aucun script d'un tiers hors celui qui compte les visites), la page 404, son statut et son `noindex`, la racine, HTTPS, les redirections et le contrôle de santé sur chaque autre hôte, `robots.txt` et le plan du site qu'il nomme, puis l'API (sa santé, CORS pour l'origine du site et pour aucune autre, le prévol de `POST /waitlist`, un 400 de `POST /waitlist` qui n'écrit rien), puis dans Chromium chaque sorte de page sans violation de sa politique de contenu et le simulateur qui calcule par l'API. `VERIFY_BROWSER=0` laisse Chromium de côté.

3. **Une vérification à la main, une seule fois** : que le proxy de Railway réécrit bien `X-Forwarded-For` devant cette API comme devant celle de SideHub. Envoyer 130 requêtes d'une même machine en écrivant à chacune une adresse différente dans l'en-tête :

   ```text
   for i in $(seq 130); do curl -s -o /dev/null -w "%{http_code}\n" -H "X-Forwarded-For: 198.51.100.$i" https://api.ottawavsgatineau.com/waitlist/consent; done | sort | uniq -c
   ```

   Attendu : 120 réponses 200 puis des 429, la limite de la minute. Que des 200 voudrait dire que l'en-tête d'un client passe le proxy : retirer alors `ForwardedHeaders__RailwayEdge` de `.railway/railway.ts` et réappliquer, le temps d'y voir clair.

## 5. Ensuite

- **Chaque push sur `main`** redéploie le site, et l'API si le commit touche `src/`, `data/` ou ce que l'image lit. Une réponse de l'API qui change exprès se voit dans les tests des réponses de 2026 (5.2) avant d'arriver là.
- **Chaque jour**, `web.yml` reconstruit et redéploie le site. GitHub suspend une planification après 60 jours sans activité du dépôt : un push la réveille.
- **Un retour arrière** : redéployer un déploiement précédent depuis le tableau de bord de Railway (Deployments, Redeploy), pour l'un ou l'autre service.
- **Le mot de passe du site** a été retiré le 2026-12-04, quand le dépôt est devenu public (complément de D9) : le bloc `basic_auth` du `Caddyfile`, `SITE_USER` et `SITE_PASSWORD_HASH` de `railway.ts` et de Railway, les secrets `SITE_USER` et `SITE_PASSWORD` de GitHub et ce que la vérification en lisait.
- **Le lancement** (5.15) a ouvert l'indexation le 29 décembre 2026. Il reste au mainteneur à soumettre `https://ottawavsgatineau.com/sitemap.xml` aux moteurs de recherche (Google Search Console, Bing Webmaster Tools).
