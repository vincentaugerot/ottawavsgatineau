# Ottawa vs Gatineau : spécifications produit

Statut : spec de départ, écrite le 24 novembre 2026 avec les décisions d'architecture du même jour ([`../architecture.md`](../architecture.md)). C'est la source de vérité produit pour les agents : une tâche qui la contredit s'arrête et le signale. Domaine : `ottawavsgatineau.com`, acheté par le mainteneur, seul (décision du 2026-11-30 : pas de `gatineauvsottawa.com`) ; le `.ca` plus tard (voir les prérequis de la [feuille de route](roadmap.md)).

## 1. Pourquoi ce projet

- Un foyer qui arrive dans la région d'Ottawa et de Gatineau choisit d'abord une province : l'Ontario d'un côté de la rivière, le Québec de l'autre. Impôts, cotisations, allocations, garde des enfants, loyers, électricité, taxes, auto : presque tout change d'un pont à l'autre.
- Les comparaisons qui circulent sont partielles (l'impôt seul, ou un loyer moyen), rarement sourcées, souvent périmées.
- Ottawa vs Gatineau dit à un foyer ce qu'il lui reste chaque année de chaque côté, poste par poste, avec la source et le niveau de confiance de chaque chiffre, et ce qui change au-delà de l'argent.
- Deux buts :
  1. un produit public utile et crédible pour les nouveaux arrivants francophones, qui pourra se monétiser plus tard (rapport détaillé, partenaires) ;
  2. la vitrine publique de HardSlice, le framework open source du mainteneur qui oblige les agents IA à respecter une architecture en vertical slices avec un domaine riche. C'est le deuxième projet construit dessus, après Ghostline.

## 2. Publics

| Public | Ce qu'il cherche | Ce qu'on lui donne |
|---|---|---|
| Nouveaux arrivants francophones (immigrants, mutations, fonctionnaires fédéraux) | Où vivre pour garder le plus d'argent, sans mauvaise surprise | Le simulateur, le détail de chaque poste, « au-delà de l'argent » |
| Résidents qui envisagent de traverser la rivière | L'effet d'un déménagement sur leur budget | Le même simulateur, par quartier |
| Personnes qui travaillent de l'autre côté | Ce que change l'emploi à Ottawa pour un résident de Gatineau | Le cas du navetteur, avec l'effet sur la trésorerie |
| Curieux, journalistes | Des chiffres vérifiables | La page Méthode, les sources, les données ouvertes |

Requêtes visées : « Ottawa vs Gatineau », « vivre à Gatineau ou Ottawa », « impôt Gatineau Ottawa », « garderie Gatineau Ottawa », « loyer Gatineau Ottawa ».

## 3. Ce que le simulateur calcule

### Le foyer

- Un ou deux adultes, chacun avec son revenu d'emploi annuel brut et son lieu de travail : la ville de l'établissement de son employeur, Ottawa ou Gatineau, qui décide des retenues et des cotisations. Sans réponse, chaque côté suppose un employeur du côté où le foyer vit (le nouvel arrivant qui n'a pas encore d'emploi), et le résultat le dit. Le télétravail ne change ni l'impôt ni les cotisations : il compte pour les trajets et arrive avec l'auto et le transport en commun.
- Les enfants, par âge (0 à 17 ans), et pour les 0 à 5 ans le besoin de garde (jours par semaine, place subventionnée ou non, et pour une place non subventionnée à Gatineau son tarif journalier, que le foyer donne : aucune source publique ne publie ce prix, décision du mainteneur du 2026-11-25, tâche 2.9). Une place à Ottawa est au tarif plafonné du système pancanadien : la garde agréée hors de ce système y est surtout celle d'écoles privées, que la v1 ne compare pas.
- Le logement : nombre de chambres, quartier choisi de chaque côté (ou la moyenne de la ville), chauffage compris dans le loyer ou non.
- Ou, pour un foyer propriétaire (décision du mainteneur du 2026-11-30, complément de D11), le prix de la maison visée de chaque côté : l'API en déduit l'impôt foncier et les autres frais d'un propriétaire (question 5). L'hypothèque n'est pas comptée.
- Les autos (0, 1 ou 2, kilométrage annuel), les laissez-passer de transport en commun et les jours de télétravail de chaque adulte.

### L'année

Une année d'imposition complète de résidence : 2026 d'abord, puis 2027 après le lancement, dès que ses documents ont paru (décisions du mainteneur du 2026-11-30 et du 2026-12-29). Les prestations versées de juillet à juin se calculent sur le revenu de l'année, en supposant un revenu stable (hypothèse affichée). L'année d'arrivée (résidence partielle) est hors de la v1.

### Les postes

| Poste | Côté Ottawa | Côté Gatineau |
|---|---|---|
| Impôts et cotisations | Impôt fédéral, impôt de l'Ontario (surtaxe, contribution santé, réduction d'impôt), RPC, AE | Impôt fédéral avec l'abattement du Québec, impôt du Québec, RRQ, AE au taux du Québec, RQAP |
| Allocations et crédits remboursables | Allocation canadienne pour enfants, Prestation ontarienne pour enfants, crédit pour la TPS/TVH, Prestation Trillium, Allocation canadienne pour les travailleurs | Allocation canadienne pour enfants, Allocation famille, crédit pour la TPS/TVH, crédit d'impôt pour solidarité, prime au travail, Allocation canadienne pour les travailleurs |
| Garde des enfants | Tarif plafonné des services de garde de l'Ontario, déduction pour frais de garde, crédit de l'Ontario pour frais de garde s'il s'applique | Contribution réduite d'un service subventionné, ou garde non subventionnée à son tarif journalier donné par le foyer et son crédit d'impôt, déduction pour frais de garde |
| Loyer par quartier | Loyer moyen par quartier et nombre de chambres | Idem |
| Propriété (au lieu du loyer) | Impôt foncier de la Ville d'Ottawa, dont la part scolaire, sur le prix donné ; droits de cession immobilière de l'Ontario à l'achat | Impôt foncier de la Ville de Gatineau et taxe scolaire, sur le prix donné ; droits de mutation (« taxe de bienvenue ») à l'achat |
| Électricité et chauffage | Hydro Ottawa (tarifs de la Commission de l'énergie de l'Ontario), chauffage | Hydro-Québec (tarif D), chauffage |
| Taxes de vente | TVH sur un panier de consommation estimé | TPS et TVQ sur le même panier |
| Auto | Immatriculation, permis, assurance estimée, carburant | Immatriculation avec la contribution d'assurance de la SAAQ, permis, assurance estimée, carburant |
| Transport en commun | OC Transpo, et le passage vers Gatineau | STO, et le passage vers Ottawa |

Le résultat donne, de chaque côté : le revenu brut, chaque poste, et **ce qu'il reste par an et par mois**, puis l'écart poste par poste. Chaque poste a son niveau de confiance, ses sources et sa trace de calcul.

### Le cas du navetteur

L'impôt suit la province de résidence au 31 décembre ; les retenues et les cotisations suivent la province de l'établissement de l'employeur où le salarié se présente, ou auquel il est rattaché en télétravail (décision du mainteneur du 2026-11-26, sur la recherche [`../research/navetteur.md`](../research/navetteur.md), qui en donne les sources et ce qui reste à confirmer).

- **Le navetteur** (résident de Gatineau, employeur à Ottawa) paie sur l'année l'impôt du Québec, l'impôt fédéral avec l'abattement, l'AE et le RQAP d'un résident du Québec, mais le RPC au lieu du RRQ. Son employeur retient l'impôt fédéral sans abattement et l'impôt de l'Ontario ; une partie de l'impôt retenu est transférée au Québec par la déclaration fédérale, et le reste dû à Revenu Québec se paie au solde ou par acomptes quand les seuils l'exigent.
- **Le cas inverse** (résident d'Ottawa, employeur à Gatineau) paie l'impôt et l'AE d'un résident de l'Ontario, mais le RRQ au lieu du RPC ; l'impôt du Québec retenu lui est rendu par sa déclaration fédérale.

Le simulateur montre l'écart annuel et, à part, l'effet sur la trésorerie : retenues à la source, transfert, solde de chaque déclaration et acomptes. Chaque mécanisme est établi par une recherche sourcée avant le code ([architecture, D5](../architecture.md)). Le cas inverse (résident d'Ottawa, employeur à Gatineau) est aussi dans la v1 : sans lui, une personne qui travaille à Gatineau, dont les fonctionnaires fédéraux de Portage et des Terrasses de la Chaudière, ne pourrait pas comparer. Si la recherche ne le source pas, elle s'arrête et le dit, plutôt que de le sortir de la v1.

## 4. Confiance et sources

C'est la promesse du site : **chaque chiffre renvoie à sa source**, et dit pourquoi on peut s'y fier.

- Chaque valeur qui sert au calcul cite sa source : texte exact, emplacement (URL, section, tableau, page ou ligne), date du relevé, capture d'écran gardée dans le dépôt.
- Sa confiance se décompose en trois mesures fixées par nous ([architecture, D3](../architecture.md)) : **autorité de la source** (A : l'organisme qui fixe la valeur, B : un organisme public qui la mesure, C : une source privée reconnue, D : notre estimation), **interprétation** (1 : lue telle quelle, 2 : dérivée par un calcul simple et écrit, 3 : règle interprétée d'un texte), **vérification** (capturée par un agent, contre-vérifiée par une seconde lecture, du mainteneur ou d'un autre agent, revue par cette seconde lecture pour une interprétation 3 ; complément de D3 du 2026-12-09).
- Le site affiche un niveau qui en découle : **Officiel**, **Estimation** ou **À confirmer**. Un poste prend le niveau le plus faible de ses valeurs.
- Les calculs sont vérifiés sur des cas de référence relevés sur les oracles officiels (calculateur du revenu disponible de Finances Québec, calculateurs de l'ARC).
- Chaque poste paraît sur le site public avec le niveau de ses valeurs : « À confirmer » tant qu'elles ne sont pas contre-vérifiées, et le site dit ce que ce niveau veut dire. La contre-vérification, une seconde lecture faite par un autre agent que celui qui a relevé la valeur, relève ce niveau au fil de l'eau, sans bloquer le lancement (décisions du mainteneur du 2026-11-30 et du 2026-12-09, compléments de D3). « À confirmer » ne reste que sur ce qui est vraiment incertain : une valeur pas encore relue, contestée, un prix périmé ou une règle pas encore en vigueur.
- « Estimation, pas un avis fiscal » : le site le dit, et dit quelles situations il ne couvre pas.

## 5. Fonctionnalités de la v1

### Simulateur (page d'accueil)

- Un formulaire court, sur mobile d'abord : le foyer en quelques questions, des valeurs par défaut pour le reste.
- Le résultat sur la même page : ce qu'il reste de chaque côté, l'écart, puis les postes, du plus gros écart au plus petit, chacun avec son niveau de confiance.
- Chaque poste s'ouvre sur son détail : la trace du calcul, les hypothèses, les sources avec leur date.
- L'URL contient le foyer : elle se partage telle quelle.

### Pages prérendues

- **Foyers types** (personne seule, couple sans enfant, couple avec un enfant, famille avec deux enfants en garderie, couple avec trois enfants, navetteur...) : une page chacun, avec ses chiffres calculés par l'API au build.
- **Quartiers** : une page par quartier des deux villes (loyer, électricité, transport), et des comparaisons de quartiers voisins.
- **Au-delà de l'argent** : ce qui change sans être un montant, chaque point sourcé. Par exemple : la langue de l'école (au Québec, l'école publique en français pour la plupart des enfants d'immigrants), le délai de carence de l'assurance maladie du Québec pour un nouvel arrivant, l'encadrement des loyers, le régime d'assurance auto, la rareté des places en garderie subventionnée, les ponts et le trajet.
- **Méthode et sources** : la grille de confiance, chaque source avec son autorité, chaque poste avec ses cas de référence, l'édition des données (année et empreinte).

### Liste d'attente du rapport détaillé

- Un courriel, la langue, un consentement explicite (case non cochée, texte versionné). Aucun courriel n'est envoyé en v1.
- Une politique de confidentialité (LPRPDE, Loi 25 du Québec) et la personne responsable.

## 6. Ce qu'on ne fait pas

- Pas de logo, de charte graphique ni de nom d'un organisme public. Mention sur chaque page : « Site indépendant, sans lien avec les gouvernements du Canada, de l'Ontario ou du Québec, ni les villes d'Ottawa et de Gatineau. »
- Pas de chiffre sans source, pas de chiffre inventé : une valeur sans source officielle est marquée et le dit.
- Pas de conseil fiscal ni financier personnalisé.
- Pas de témoins de suivi ni de publicité.
- Pas de commentaires ni de forum.

## 7. Exigences transverses

- **Français d'abord**, français canadien (courriel, fin de semaine, « 1 234 $ », « 18 h 42 »). La structure de l'anglais (`/en/`, fichiers de traduction, `hreflang`) est prévue dès le départ et remplie après le lancement.
- **Mobile d'abord, rapide** : pages statiques, très peu de JavaScript hors du simulateur.
- **Référencement** : une URL propre par page, titres et descriptions par page, plan du site, données structurées.
- **Accessibilité WCAG 2.1 AA.**
- **Méthode publique** : à son lancement, le dépôt devient public, données et captures comprises.
- Aucun tiret cadratin, nulle part.

## 8. Hors de la v1

- Le rapport détaillé payant, le paiement, les partenaires.
- Les comptes et les scénarios enregistrés.
- L'hypothèque d'un propriétaire (les propriétaires eux-mêmes sont dans la v1 depuis la décision du mainteneur du 2026-11-30, complément de D11).
- Les travailleurs autonomes, les revenus de placement, les retraités, les étudiants.
- L'année d'arrivée et le délai de carence chiffré.
- Les courriels sortants.
- L'anglais (juste après le lancement) et le `.ca`.
- Les autres municipalités de la région (Chelsea, Cantley, Rockland...).

## 9. Questions ouvertes

1. Quelles sources pour les loyers par quartier ? Tranché le 2026-11-26 par le mainteneur, sur la recommandation de [`../research/loyers.md`](../research/loyers.md) : le loyer moyen de l'Enquête sur les logements locatifs de la SCHL (autorité B), par quartier du portail de la SCHL et par nombre de chambres, ou celui de la ville entière ; pour l'année N, l'enquête d'octobre N-1. C'est le loyer de tous les logements loués des immeubles locatifs de 3 logements ou plus, en dessous du loyer qu'un nouvel arrivant trouve affiché : le résultat le dit, et « au-delà de l'argent » donne l'écart mesuré et les règles de hausse des deux provinces. Le loyer ne change pas selon que le chauffage est compris.
2. Comment estimer l'assurance auto, faute de tarif public des assureurs privés ? Tranché le 2026-11-26 par le mainteneur, sur la recommandation de [`../research/auto.md`](../research/auto.md) : une estimation (autorité D, méthode [`../methods/assurance-auto.md`](../methods/assurance-auto.md)) par auto et par côté, la même pour chaque auto : à Ottawa, la prime moyenne de l'Ontario, toutes garanties, publiée par l'ARSF ; à Gatineau, la prime moyenne des dommages matériels d'une voiture de tourisme au Québec publiée par le GAA, le préjudice corporel étant payé à la SAAQ avec l'immatriculation et le permis. Un prix courant, valide jusqu'au 31 décembre de l'année : le résultat dit que c'est une moyenne, pas la prime du foyer.
3. Le traitement exact du navetteur (section 3) : tranché le 2026-11-26 par le mainteneur, sur la réponse proposée de [`../research/navetteur.md`](../research/navetteur.md). Ses règles restent « À confirmer » jusqu'à leur contre-vérification.
4. Les conditions de reproduction des captures de pages officielles dans un dépôt public. Tranché le 2026-12-02 par le mainteneur, sur la recommandation de [`../research/depot-public.md`](../research/depot-public.md) : le code sous licence MIT (`LICENSE`), nos données, `docs/` et les textes du site sous CC BY 4.0 (`LICENSE-DATA`), les captures hors de ces licences, sous les conditions de leurs éditeurs (`data/captures/README.md`) ; les 11 captures non citées de sites privés qui interdisent la reproduction retirées du dépôt et de son historique (tâche 5.24) ; celles de TaxTips gardées, avec sa permission du 2026-12-02 ; aucune autre permission demandée, et une capture retirée à la demande de son éditeur. Le dépôt est public depuis le 2026-12-04 (complément de D9).
5. Les frais d'un propriétaire de chaque côté, à partir du prix de la maison. Tranché le 2026-11-30 par le mainteneur, sur la recommandation de [`../research/proprietaires.md`](../research/proprietaires.md) : le foyer donne le prix de la maison visée de chaque côté, sans prix par défaut. À Ottawa, la valeur imposable est le prix ramené au 1er janvier 2016, date des évaluations de la SEFM, par l'Indice des prix des logements neufs de Statistique Canada (une estimation, autorité D) ; à Gatineau, le prix divisé par le facteur comparatif du rôle publié par le MAMH. Un seul poste, « Impôt foncier et services municipaux », à la place du loyer : à Ottawa, les taux municipaux de la zone urbaine et le taux scolaire de l'Ontario, les frais des déchets et la facture d'eau (une consommation estimée) ; à Gatineau, le taux de base sans unité de voisinage, les taxes de la STO et de la dette, les matières résiduelles et la taxe scolaire du Québec, qui paient aussi l'eau. L'énergie est celle d'une maison unifamiliale moyenne de la province, au gaz à Ottawa et à l'électricité à Gatineau, aux tarifs du locataire. L'achat (droits de cession de l'Ontario ou droits de mutation de Gatineau, remboursement ou crédit d'un premier achat, que le foyer dit) est montré à part, comme la trésorerie, et ne change pas ce qu'il reste ; le crédit remboursable du Québec pour l'accès à la propriété, annoncé en 2026, y est compté « À confirmer » jusqu'à sa loi. L'assurance habitation et l'hypothèque ne sont pas comptées, et le résultat le dit. Le CIOCEIF lit l'impôt foncier du propriétaire ; la composante logement du crédit pour solidarité ne change pas.

## 10. Pistes techniques

L'architecture est dans [`../architecture.md`](../architecture.md), celle qu'impose HardSlice dans `AGENTS.md`, la feuille de route dans [`roadmap.md`](roadmap.md).
