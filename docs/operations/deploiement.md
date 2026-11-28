# Le déploiement sur Railway

Ce que le dépôt prépare (tâche 5.14) et ce que le mainteneur fait, pas à pas, pour mettre l'API et le site en ligne sur leurs domaines, le site fermé par un mot de passe et l'indexation fermée jusqu'au lancement (D9 et son complément du 2026-11-28, `../architecture.md`). Aucun secret n'est écrit ici ni dans le dépôt : chacun vit dans Railway ou dans les secrets de GitHub.

## Ce que le dépôt fournit

| Fichier | Rôle |
|---|---|
| `Dockerfile`, `.dockerignore` | L'image de l'API : la solution publiée en Release avec les analyseurs de HardSlice, les données de `data/` embarquées, le runtime ASP.NET Core sous son utilisateur sans privilège, le port de `PORT` (8080 sans lui). |
| `src/OttawaVsGatineau/appsettings.Production.json` | L'origine du site permise par CORS, `https://ottawavsgatineau.com`. |
| `src/OttawaVsGatineau/Shared/Http/` | L'adresse du visiteur derrière le proxy de Railway (`ForwardedHeadersSettings`, allumée par `ForwardedHeaders__RailwayEdge` sur Railway seulement), la compression des réponses (Brotli, gzip), le contrôle de santé `GET /health`. |
| `web/deploy/Dockerfile`, `web/deploy/Caddyfile` | L'image du site : Caddy et les fichiers de `web/dist/`. Le contrôle de santé `/health`, les autres hôtes redirigés en 301 vers le domaine avec leur chemin, la racine vers `/fr/`, le mot de passe sur toute autre adresse, les en-têtes de sécurité et la politique de contenu, le cache (un an pour `_astro/`, revalidé pour les pages), la compression, la page 404 avec son statut. |
| `.railway/railway.ts` | Le projet Railway `ottawavsgatineau` en Infrastructure as Code : les services `api` et `site`, leur région (`us-east4`), leurs domaines, leur contrôle de santé, leurs variables hors secrets (chacun marqué `preserve()`). Railway ne le lit jamais pendant un déploiement : le mainteneur l'applique à la main. |
| `.github/workflows/web.yml` | À chaque push et chaque pull request, la répétition du déploiement (les deux images lancées sur le runner et vérifiées). Sur `main`, une fois `DEPLOY` allumé, le build du site pour son domaine, son envoi au service `site` (`railway up`), l'attente du nouveau déploiement, puis la vérification sur les domaines ; chaque jour à 5 h 30 UTC aussi, pour que le niveau du jour des citations suive la date. |
| `web/scripts/verify-deployment.ts` | La vérification après un déploiement (`pnpm --dir web deployment:verify`), et `web/scripts/rehearse-deployment.ts` sa répétition locale (`pnpm --dir web deployment:rehearse`, Docker requis). |

L'API se déploie par l'intégration GitHub de Railway, une fois réussis tous les contrôles du commit sur `main` (`checkSuites` du service `api`), et seulement si le commit touche ce que l'image lit (`watchPatterns`). Le site se déploie par `web.yml`, jamais depuis le dépôt par Railway.

## 1. La base de données (P4)

D2 : la base `ottawavsgatineau`, avec un rôle à elle, dans le PostgreSQL `pgvector` du projet Railway `side-hub`, jointe par son proxy TCP public (le réseau privé ne traverse pas les projets).

**Avant toute inscription réelle, deux points à trancher**, relevés par la tâche 5.14 :

- **La région.** L'instance `pgvector` de `side-hub` est en `europe-west4` (Pays-Bas), son volume aussi (relevé le 2026-11-28) ; l'API sera en `us-east4`. Les courriels de la liste d'attente seraient donc gardés aux Pays-Bas, ce que l'évaluation des facteurs relatifs à la vie privée de la loi québécoise doit couvrir (4.11), et chaque inscription traverse l'Atlantique (quelques allers-retours, environ une demi-seconde). L'autre choix, écarté par D2 pour environ 1 $ par mois, est un PostgreSQL dans le projet `ottawavsgatineau`, en `us-east4`, sur le réseau privé.
- **Le chiffrement de la connexion.** L'instance part de l'image `pgvector/pgvector:pg18`, qui n'active pas TLS par elle-même : sans lui, les courriels passeraient en clair sur Internet entre l'API et la base. Vérifier `SHOW ssl;` sur l'instance ; s'il répond `off`, activer TLS sur l'instance, ou prendre l'autre choix ci-dessus. La chaîne de connexion porte `SSL Mode=Require` dans tous les cas : l'API refuse alors une base sans TLS plutôt que d'y écrire en clair.

Puis, une fois tranché :

1. Dans la base `postgres` de l'instance, en `psql` par le proxy TCP (son adresse et son mot de passe sont dans les variables du service `pgvector`) :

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
   dotnet ef database update --project src/OttawaVsGatineau --connection "<la chaîne de connexion>"
   ```

   Elle crée la table `WaitlistSignups` (migration `AddWaitlistSignups`, 4.11). Chaque migration future s'applique de la même façon, avant le déploiement de l'API qui en a besoin.

## 2. Le projet Railway (P5)

1. Installer la CLI de Railway (5.71 ou plus récente), puis `railway login`.
2. Créer le projet vide `ottawavsgatineau` (tableau de bord, ou `railway init --name ottawavsgatineau`), et donner à l'application GitHub de Railway l'accès au dépôt `vincentaugerot/ottawavsgatineau`.
3. Depuis `.railway/` du dépôt :

   ```text
   pnpm install --frozen-lockfile
   railway link            # le projet ottawavsgatineau, l'environnement production
   railway config plan     # relire : deux services à créer, api et site, leurs domaines et leurs variables
   railway config apply
   ```

4. Les variables secrètes, marquées `preserve()` dans `railway.ts` (si le plan refuse une variable `preserve()` encore absente, les poser d'abord, puis planifier de nouveau) :

   ```text
   railway variables --service api --set "ConnectionStrings__Database=<la chaîne de l'étape 1>"
   railway variables --service site --set "SITE_USER=<un nom>"
   railway variables --service site --set "SITE_PASSWORD_HASH=<l'empreinte>"
   ```

   L'empreinte du mot de passe du site : `docker run --rm caddy:2.10.2-alpine caddy hash-password --plaintext '<le mot de passe>'` (ou `caddy hash-password` sans Docker). Sans `SITE_USER` ni `SITE_PASSWORD_HASH`, Caddy refuse de démarrer : le site ne s'ouvre jamais par erreur.

5. Dans les réglages du dépôt sur GitHub (Settings, Secrets and variables, Actions) :
   - le secret `RAILWAY_TOKEN` : un jeton de projet de l'environnement `production` (Railway, Project Settings, Tokens) ;
   - les secrets `SITE_USER` et `SITE_PASSWORD` (le mot de passe en clair, que seule la vérification lit, jamais affiché dans un journal) ;
   - la variable `DEPLOY` à `true`, qui allume le job `deploy` de `web.yml`. Sans elle, `web.yml` construit, teste et répète le déploiement, sans rien envoyer.

## 3. Les domaines (P6)

1. Acheter `ottawavsgatineau.com` et `gatineauvsottawa.com` chez Cloudflare.
2. Pour chaque domaine que `railway config apply` a ajouté (`api.ottawavsgatineau.com` au service `api` ; `ottawavsgatineau.com`, `www.ottawavsgatineau.com`, `gatineauvsottawa.com` et `www.gatineauvsottawa.com` au service `site`), Railway affiche l'enregistrement à créer : un `CNAME` vers sa cible, et parfois un `TXT` de vérification. Les créer chez Cloudflare, **en DNS seul** (le nuage gris, jamais le mandataire), le domaine racine par un `CNAME` sur `@`, que Cloudflare aplatit. Railway émet alors les certificats et redirige HTTP vers HTTPS.

   Le DNS seul est la décision du 2026-11-28 (« Ce qui précède l'API », phase 5 de la feuille de route) : l'API lit l'adresse du visiteur dans `X-Forwarded-For`, que seul le proxy de Railway écrit ; un mandataire de Cloudflare devant elle ferait de chaque visiteur une adresse de Cloudflare, et la limite par adresse les compterait tous ensemble.

   Si le forfait de Railway limite les domaines d'un service, garder `ottawavsgatineau.com` et `api.ottawavsgatineau.com` chez Railway, et rediriger les autres par une règle de redirection de Cloudflare (301, le chemin et la requête gardés) : celle-ci demande le mandataire sur ces seuls domaines, qui ne servent rien d'autre.

3. L'adresse `vie-privee@ottawavsgatineau.com` de la politique de confidentialité (4.11) : le routage de courriel de Cloudflare (Email Routing) vers la boîte du mainteneur, puis un courriel d'essai qui arrive.

## 4. Le premier déploiement

1. Pousser `main`, ou lancer `web.yml` à la main sur `main` (GitHub, Actions, Web, Run workflow). L'API se construit chez Railway une fois les contrôles réussis ; le job `deploy` envoie le site, attend que la page d'accueil servie soit celle du build, puis vérifie les domaines.
2. La vérification se lance aussi à la main, depuis un clone :

   ```text
   SITE_USER=<le nom> SITE_PASSWORD=<le mot de passe> \
   OTHER_SITE_URLS=https://www.ottawavsgatineau.com,https://gatineauvsottawa.com,https://www.gatineauvsottawa.com \
   pnpm --dir web deployment:verify
   ```

   Elle contrôle le site fermé par son mot de passe, chaque sorte de page (son statut, sa compression, ses en-têtes, `noindex`, aucun script d'un tiers), la page 404 et son statut, la racine, HTTPS, les redirections et le contrôle de santé sur chaque autre hôte, `robots.txt`, puis l'API (sa santé, CORS pour l'origine du site et pour aucune autre, le prévol de `POST /waitlist`, un 400 de `POST /waitlist` qui n'écrit rien), puis dans Chromium chaque sorte de page sans violation de sa politique de contenu et le simulateur qui calcule par l'API. `VERIFY_BROWSER=0` laisse Chromium de côté.

3. **Une vérification à la main, une seule fois** : que le proxy de Railway réécrit bien `X-Forwarded-For` devant cette API comme devant celle de SideHub. Envoyer 130 requêtes d'une même machine en écrivant à chacune une adresse différente dans l'en-tête :

   ```text
   for i in $(seq 130); do curl -s -o /dev/null -w "%{http_code}\n" -H "X-Forwarded-For: 198.51.100.$i" https://api.ottawavsgatineau.com/waitlist/consent; done | sort | uniq -c
   ```

   Attendu : 120 réponses 200 puis des 429, la limite de la minute. Que des 200 voudrait dire que l'en-tête d'un client passe le proxy : retirer alors `ForwardedHeaders__RailwayEdge` de `.railway/railway.ts` et réappliquer, le temps d'y voir clair.

## 5. Ensuite

- **Chaque push sur `main`** redéploie le site, et l'API si le commit touche `src/`, `data/` ou ce que l'image lit. Une réponse de l'API qui change exprès se voit dans les tests des réponses de 2026 (5.2) avant d'arriver là.
- **Chaque jour**, `web.yml` reconstruit et redéploie le site. GitHub suspend une planification après 60 jours sans activité du dépôt : un push la réveille.
- **Un retour arrière** : redéployer un déploiement précédent depuis le tableau de bord de Railway (Deployments, Redeploy), pour l'un ou l'autre service.
- **Le lancement** (5.15) retire le mot de passe du site, dans le commit qui ouvre l'indexation : le bloc `basic_auth` du `Caddyfile`, `SITE_USER` et `SITE_PASSWORD_HASH` de `railway.ts` puis de Railway, les secrets `SITE_USER` et `SITE_PASSWORD` de GitHub et ce que la vérification en lit.
