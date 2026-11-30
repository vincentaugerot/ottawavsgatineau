# Télécharger dans le navigateur du mainteneur les sources qui refusent l'outil

Certains sites refusent `tools/capture`, en Chromium comme en `--http` : Revenu Québec, LégisQuébec, la RAMQ, la SAAQ, l'ARSF et l'AMF, la CEO, `ottawa.ca` et OC Transpo. L'outil ne contourne jamais leur blocage (D4). Ces sources passent par le navigateur du mainteneur, sur son Mac, où il les télécharge lui-même ou les fait télécharger par Claude Desktop, qui pilote son navigateur pendant qu'il le regarde (complément de D4 du 30 novembre 2026). Jamais depuis le VPS, jamais par un navigateur déguisé.

## Ce que fait l'agent qui en a besoin

Avant de demander, l'agent cherche une autre source officielle qui accepte l'outil (`--http` compris). S'il n'en trouve pas :

1. Il écrit la liste des téléchargements, au format ci-dessous, dans un commentaire de sa tâche, puis s'arrête une fois (`sidehub-cli task blocker`) en disant qu'il attend les PDF dans `/root/ovg-captures/` sur le VPS.
2. Une fois les PDF là, il les enregistre lui-même dans son worktree, un par un : `pnpm --dir tools/capture capture --url <URL officielle> --file /root/ovg-captures/<captureId>.pdf --id <captureId> [--pdf-page <n>]`, vérifie que `text.txt` contient sa citation, puis cite la capture. Un PDF sans texte (une image) se redemande, en le disant.

Le format de la liste, un téléchargement par ligne :

```text
| n | URL officielle | captureId | type | texte attendu |
| 1 | https://www.revenuquebec.ca/.../tp-1015.f(2027-01).pdf | 2026-12-02-revenu-quebec-tp1015f-2027 | pdf | Taux de cotisation au RRQ |
| 2 | https://ottawa.ca/fr/.../taux-imposition-2026 | 2026-12-02-ottawa-taux-impot-foncier-2026 | page | Taux résidentiel |
```

`type` vaut `pdf` pour un PDF à enregistrer tel quel, `page` pour une page web à imprimer en PDF. `texte attendu` est un extrait court de ce que l'agent va citer, pour que la bonne page soit enregistrée.

## Une fois, sur le Mac

- Créer le dossier `~/ovg-captures` (hors de `~/Downloads` et `~/Documents`, que macOS ferme au Terminal).
- Dans Chrome, Réglages, Téléchargements : l'emplacement à `~/ovg-captures`, et « Demander où enregistrer chaque fichier » décoché.
- Donner à Claude Desktop l'accès au navigateur (l'extension Claude in Chrome).

## Le texte pour Claude Desktop

À copier tel quel, la liste de l'agent collée à la fin :

```text
Tu télécharges pour moi, dans mon navigateur Chrome, des documents officiels publics que des sites refusent de servir
à un outil automatique sur un serveur. Je suis devant l'écran. Règles :
- Ouvre chaque URL dans un onglet de mon navigateur, à un rythme normal, une à la fois. Ne contourne jamais rien : si
  un site affiche un captcha, une vérification ou une erreur, arrête-toi sur cette ligne et dis-le-moi, je la ferai.
- N'utilise ni copie d'archive (archive.org), ni autre site que l'URL donnée, ni extension qui « enregistre en PDF »
  (elles produisent des images sans texte).
- Pour une ligne de type pdf : ouvre l'URL et enregistre le PDF tel quel (bouton de téléchargement du lecteur PDF).
  Il arrive dans ~/ovg-captures sous le nom que donne le site.
- Pour une ligne de type page : ouvre l'URL, déplie les sections repliées qui contiennent le texte attendu, vérifie
  que le texte attendu est visible, puis imprime la page en PDF avec l'impression de Chrome (Cmd+P, destination
  « Enregistrer au format PDF »), nommée <captureId>.pdf dans ~/ovg-captures. Si tu ne peux pas ouvrir la fenêtre
  d'impression toi-même, laisse la page ouverte et prête, et dis-moi de faire Cmd+P.
- Avant chaque enregistrement, vérifie que le texte attendu figure dans le document. S'il n'y est pas, n'enregistre
  rien et dis-moi ce que la page montre à la place.
À la fin, donne-moi :
1. un tableau : n, captureId, nom du fichier enregistré dans ~/ovg-captures, ou ce qui a bloqué ;
2. les commandes à lancer dans le Terminal du Mac, une ligne par fichier, qui renomment chaque PDF en
   <captureId>.pdf (mv ~/ovg-captures/"<nom>" ~/ovg-captures/<captureId>.pdf), puis la ligne qui les envoie sur le VPS :
   scp ~/ovg-captures/*.pdf <mon-vps>:/root/ovg-captures/
   (je remplacerai <mon-vps> par l'adresse de mon serveur).

La liste :
<coller ici la liste de l'agent>
```

Ensuite, le mainteneur lance les commandes de la fin, vérifie que les fichiers sont arrivés (`ls /root/ovg-captures` sur le VPS), et reprend la file dans SideHub. L'agent enregistre les captures, et `meta.json` dit `acquisition: manual-download`, avec le nom du fichier.
