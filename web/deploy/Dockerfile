# The image of the site (docs/architecture.md, D9, task 5.14): Caddy and the files that web.yml built, in dist/ next to this file.
# web.yml copies this folder and dist/ into a folder of its own, then sends it to the service of Railway with railway up.
FROM caddy:2.10.2-alpine
COPY Caddyfile /etc/caddy/Caddyfile
COPY dist/ /srv/
