# Le transport en commun et le télétravail, 2026

Tâche 3.12 de la feuille de route. Les tarifs d'OC Transpo et de la STO en 2026, ce qui vaut entre les deux réseaux, et la règle proposée pour le poste « Transport en commun » et pour le télétravail. Les valeurs sont dans `data/2026/ottawa/transit.json` et `data/2026/gatineau/transit.json` (forme dans `data/README.md`, « Le transport en commun ») ; la règle est une hypothèse de la comparaison, à faire valider par le mainteneur, et n'écrit aucune valeur qui ne soit citée.

## 1. Les sources

| Source (registre) | Ce qu'elle donne | Capture |
|---|---|---|
| `ottawa-budget-adopte-2026` (Ville d'Ottawa, A) | Les tarifs d'OC Transpo de 2026, « Service de transport en commun – Frais d'utilisation », adoptés par le Conseil le 10 décembre 2025 | `2026-11-27-ottawa-budget-adopte-2026-page-1`, `-page-411`, `-page-412`, `-page-413` (les notes du tableau) |
| `sto-grille-tarifaire-2026` (STO, A) | La grille des tarifs 2026, « En vigueur du 1er janvier au 31 décembre », et la gratuité des enfants | `2026-11-27-sto-grille-tarifs-2026` |
| `sto-tarifs-reguliers` (STO, A) | L'abonnement mensuel et le porte-monnaie électronique (PME) au tarif régulier | `2026-11-27-sto-tarifs-reguliers` |
| `sto-tarifs-etudiants` (STO, A) | Les tarifs des étudiants de 20 ans et moins | `2026-11-27-sto-tarifs-etudiants` |
| `sto-voyager-avec-oc-transpo` (STO, A) | Les titres acceptés et refusés d'un réseau à l'autre | `2026-11-27-sto-voyager-avec-oc-transpo` |
| `sto-programme-fidelite` (STO, A) | L'abonnement annuel FIDÉLITÉ, fermé aux nouvelles adhésions | `2026-11-27-sto-programme-fidelite` |

**OC Transpo refuse l'outil de capture** : `octranspo.com` répond HTTP 403 à Chromium sans interface comme à `--http`, et `ottawa.ca` aussi. Les tarifs d'OC Transpo viennent donc du budget adopté de la Ville d'Ottawa, sur `documents.ottawa.ca`, qui sert l'outil : la Ville fixe ces tarifs (OC Transpo est son service de transport en commun), d'où l'autorité A. Le tableau du budget est celui du budget provisoire déposé le 12 novembre 2025, plus une ligne ajoutée par le Conseil (le laissez-passer gratuit des jeunes, plus bas). La page d'OC Transpo sur les titres de la STO (`https://www.octranspo.com/fr/tarifs/`) n'est pas capturée : ce qui vaut entre les réseaux se lit sur la page de la STO, partie à la même entente. Le mainteneur peut l'imprimer en PDF et la capturer avec `--file` s'il veut l'autre côté de l'entente ; aucune valeur n'en dépend.

## 2. Les tarifs de 2026

### OC Transpo (Ottawa)

> « Laissez-passer mensuel pour adulte et maximum mensuel pour les tarifs payés par carte de crédit ou de débit, ou acquitté au moyen du portefeuille électronique 34 x tarif de base 0,25 $ 135,00 138,50 2,6% 1 janv. 2026 »
> (page 411 du PDF, colonnes : multiplicateur, arrondi, tarif de 2025, tarif de 2026, variation, date d'entrée en vigueur)

> « Tarif pour passage unique adulte (payé par carte) [6] 1 x tarif de base 0,05 $ 4,00 4,10 2,5% 1 janv. 2026 »

> « Tarif pour passage unique pour les préadolescents (11- 12 ans) (acquitté au moyen du portefeuille électronique) [7] rabais de 50 % 0,05 $ 2,00 2,05 2,5% 1 janv. 2026 »

> « Tarif pour passage unique enfant (0 à 10 ans) [9] rabais de 100 % - gratuit gratuit - - »
> (page 412 du PDF)

Le laissez-passer mensuel adulte coûte 138,50 $, et c'est aussi le **maximum mensuel** des passages payés par carte ou par le portefeuille électronique Presto : à Ottawa, payer chaque passage ne coûte jamais plus que le laissez-passer (interprétation 1). Le passage adulte payé par carte coûte 4,10 $ (4,15 $ comptant, que la comparaison n'utilise pas). Aucun tarif « jeunes » payant : de 13 ans aux aînés, on paie le tarif adulte. Le Conseil a ajouté au budget adopté un laissez-passer gratuit des jeunes de 11 à 18 ans à compter du 1er juillet 2026, valable seulement « en semaine après 17 h, les fins de semaine et les jours fériés, ainsi qu’en juillet et en août » (note [4] du tableau, page 413 du PDF ; sa ligne est page 411) ; en dehors de ces périodes, le tarif adulte s'applique. Il n'est pas dans le fichier : il ne donne pas de prix, et la comparaison ne compte pas le transport des enfants (section 4).

### STO (Gatineau)

> « Abonnement mensuel 116,50$ par mois Déplacements illimités, du premier au dernier jour du mois. » ; « Valide sur le réseau d’OC Transpo. »

> « Porte-monnaie électronique (PME) 4,00 $ par passage » ; « Permet une correspondance de deux (2) heures sur les autobus d'OC Transpo et sur l'O-Train. La première validation doit se faire dans un autobus de la STO. »
> (page « Tarifs réguliers »)

> « Abonnement mensuel (20 ans et moins) 71,00 $ par mois » ; « 2,80$ par passage (20 ans et moins) »
> (page « Tarifs étudiants », étudiants à temps complet)

> « En tout temps, les enfants de 12 ans et moins voyagent gratuitement sur l’ensemble de notre réseau, lorsqu’ils sont accompagnés d’une personne qui paie son passage. »
> « En vigueur du 1er janvier au 31 décembre.* Tarifs 2026 »
> (grille des tarifs 2026)

Le billet de carton et le comptant coûtent 4,75 $, que la comparaison n'utilise pas : le PME coûte moins. Aucun plafond mensuel des passages n'est publié par la STO : la comparaison compare elle-même les passages et l'abonnement (section 3). L'abonnement annuel FIDÉLITÉ (12 prélèvements de 104,85 $) est fermé :

> « Il n’est désormais plus possible d’adhérer au programme Fidélité. » ; « Veuillez noter que les programmes Fidélité et Employeur ne seront pas reconduits en 2027. »
> (page « Programme FIDÉLITÉ »)

Un foyer qui s'installe n'y a pas droit : il est écarté.

### Les périodes d'effet

Les deux réseaux fixent leurs tarifs pour l'année civile, à compter du 1er janvier 2026, et aucun tarif adulte ne change en cours d'année. Chaque fichier a donc une seule période, de janvier à décembre 2026. Le début est lu tel quel des deux côtés ; la fin est lue telle quelle à la STO (« du 1er janvier au 31 décembre ») et interprétée à Ottawa (interprétation 3 : le budget donne le « Tarif en $ de 2026 », que le budget de 2027 remplacera). Un tarif qui changerait en cours d'année (une baisse du laissez-passer après l'élection municipale d'octobre 2026, par exemple) ajouterait une période, que le calcul répartit au mois.

## 3. Ce qui vaut entre les deux réseaux

Une seule entente, sans supplément, lue sur la page de la STO (`2026-11-27-sto-voyager-avec-oc-transpo`) :

> « Les titres de transport suivants sont acceptés sur les autobus d'OC Transpo et sur l'O-Train sans frais supplémentaires : Les abonnements mensuels : Régulier, Étudiant, Ainé et ECHO; »
> « Le Porte-monnaie électronique (PME) : vous devez d’abord valider votre carte Multi dans un autobus de la STO. Cela vous donne droit à une correspondance électronique de 2 heures; »
> « Vous ne pouvez débuter votre déplacement sur le réseau d’OC Transpo avec le Porte-monnaie électronique (PME); »

> « Titres de transport d'OC Transpo ACCEPTÉS sur le réseau de la STO L'abonnement mensuel OC Transpo (sur carte PRESTO); La correspondance électronique sur carte PRESTO; »
> « Notez que suite à l'achat d'un abonnement mensuel sur carte Presto, la première validation doit obligatoirement se faire sur le réseau d'OC Transpo avant de pouvoir voyager sur le réseau de la STO. »
> « Vous devez débuter votre déplacement à bord d'un autobus d’OC Transpo. Vous pourrez ensuite faire une correspondance sur un autobus de la STO, pendant la période de validité de la correspondance. »

Ce qui en découle (interprétation 3) :

- **Un abonnement mensuel** d'un réseau vaut sur les deux, O-Train compris : le navetteur n'achète qu'un titre, celui de son réseau.
- **Un passage** se paie au réseau où il commence, et sa correspondance vaut sur l'autre. Un aller-retour d'une rive à l'autre paie donc un passage à chaque réseau : le matin au réseau de la rive où l'adulte habite, le soir à celui de la rive où il travaille, puisque le PME de la STO ne peut pas commencer un trajet sur OC Transpo, ni le portefeuille Presto un trajet sur la STO. L'adulte a alors une carte de chaque réseau.

## 4. La règle proposée

Une hypothèse de la comparaison, à faire valider par le mainteneur. Elle n'écrit aucune valeur qui ne soit citée : ses seules constantes sont celles du calendrier (52 semaines, 12 mois) et de la semaine de travail (5 jours, les jours de télétravail de 0 à 5 que la tâche 3.14 valide).

**Le transport en commun d'un adulte.** Le foyer dit, pour chaque adulte, s'il va au travail en transport en commun, et ses jours de télétravail par semaine, de 0 à 5. Ses jours au bureau sont 5 moins ses jours de télétravail, et chacun est un aller-retour : **2 × jours au bureau × 52 passages par an**. Le lieu de travail (`ottawa` ou `gatineau`, complément de D5) dit la rive du bureau ; sans lieu de travail, chaque côté suppose un employeur de sa rive, comme pour l'impôt.

- **Même rive** (Ottawa et un employeur à Ottawa, Gatineau et un employeur à Gatineau) : le coût d'une année est le moins cher de **12 laissez-passer mensuels de son réseau** et de **ses passages au tarif adulte de son réseau**. À Ottawa, c'est exactement ce que fait le maximum mensuel de Presto ; à Gatineau, l'adulte choisit le titre le moins cher, faute de plafond.
- **D'une rive à l'autre** (le navetteur et le cas inverse) : le moins cher de **12 laissez-passer mensuels du réseau de sa rive**, valides sur les deux, et de **la moitié de ses passages à chaque réseau**, chacun à son tarif adulte (section 3). Le maximum mensuel d'OC Transpo ne joue pas : la part d'OC Transpo d'un navetteur reste sous 138,50 $ par mois (5 jours au bureau : 21,67 passages, 88,83 $).
- **Cinq jours de télétravail** : aucun passage, rien à payer.

Exemples, par an :

| Jours au bureau | Ottawa, même rive | Gatineau, même rive | D'une rive à l'autre, Ottawa | D'une rive à l'autre, Gatineau |
|---|---|---|---|---|
| 5 (520 passages) | 1 662,00 $ (12 × 138,50, au lieu de 2 132,00) | 1 398,00 $ (12 × 116,50, au lieu de 2 080,00) | 1 662,00 $ (au lieu de 2 106,00) | 1 398,00 $ (au lieu de 2 106,00) |
| 3 (312 passages) | 1 279,20 $ (312 × 4,10) | 1 248,00 $ (312 × 4,00) | 1 263,60 $ (156 × 4,10 + 156 × 4,00) | 1 263,60 $ |
| 2 (208 passages) | 852,80 $ | 832,00 $ | 842,40 $ | 842,40 $ |

Le laissez-passer devient le moins cher à partir de 4 jours au bureau des deux côtés (416 passages : 1 705,60 $ à Ottawa, 1 664,00 $ à Gatineau, 1 684,80 $ d'une rive à l'autre).

**Ce que la règle suppose, et que la réponse dit** :

- l'adulte paie le tarif adulte régulier (ni aîné, ni étudiant, ni tarif social) ; ses autres trajets (courses, loisirs) ne sont pas comptés ;
- 52 semaines au bureau, sans vacances ni jours fériés : un mois de vacances où l'adulte n'achèterait pas son laissez-passer n'est pas compté, ce qui favorise le laissez-passer quand les deux coûts sont proches ;
- les passages se paient au porte-monnaie électronique (STO) ou par carte (OC Transpo), jamais comptant ; le prix des cartes (la carte Presto, 4 $, la carte Multi) n'est pas compté ;
- le bureau est desservi par OC Transpo ou par la STO : un employeur rattaché à l'Ontario ou au Québec hors de la région (`ottawa` vaut aussi « ailleurs en Ontario », navetteur.md) est hors de la règle ;
- aucun titre d'un réseau n'est acheté par un adulte de l'autre rive : l'abonnement de la STO, moins cher et valide sur OC Transpo, pourrait servir à un adulte d'Ottawa qui travaille à Gatineau (1 398,00 $ au lieu de 1 662,00 $ par an, à 5 jours au bureau), mais aucune page capturée ne dit s'il vaut pour un trajet qui reste à Ottawa. **Question au mainteneur** : garder le titre de sa rive, ou prendre le moins cher des deux réseaux d'une rive à l'autre.

**Les enfants.** La spec (section 3) donne le transport en commun de chaque adulte, pas celui des enfants : la comparaison ne le compte pas. Ce qu'un enfant paie est relevé dans les fichiers pour une décision plus tard (ou pour « au-delà de l'argent », 3.15) : à Ottawa, gratuit jusqu'à 10 ans, 2,05 $ le passage à 11 et 12 ans, le tarif adulte ensuite, et le passage gratuit des 11 à 18 ans hors des heures de classe à compter du 1er juillet 2026 ; à Gatineau, gratuit jusqu'à 12 ans accompagné d'un adulte qui paie, puis le tarif étudiant (71,00 $ par mois, 2,80 $ le passage) jusqu'à 20 ans, et la Multi Jeunesse des élèves du secondaire, gratuite à certaines périodes.

**Le télétravail et l'auto.** Le foyer donne le kilométrage annuel de chaque auto (spec, section 3), **télétravail compris** : les jours de télétravail ne le changent pas, et le même kilométrage vaut des deux côtés. La comparaison ne déduit pas un kilométrage des trajets : aucune source ne donne la distance d'un domicile à un bureau, et un kilométrage calculé serait une valeur inventée. Le site le dit à la question du kilométrage (« comptez vos trajets au bureau tels que votre télétravail les laisse »). Un adulte qui va au bureau en auto ne prend pas le transport en commun pour ces jours : le foyer le dit en ne déclarant pas de transport en commun pour lui. Les jours de télétravail ne changent ni l'impôt ni les cotisations (complément de D5).

## 5. Pour la suite

- **3.13** : un oracle des transporteurs ? La recherche n'a trouvé de calculateur de tarif ni chez OC Transpo ni à la STO, et le site d'OC Transpo refuse l'outil ; un tarif se lit sur sa grille. Les lignes du transport en commun se vérifient par leur feuille et leurs citations, comme le loyer et le panier. Le cas proposé (une personne seule de 55 000 $, en transport en commun, qui travaille de l'autre côté trois jours par semaine) donne 1 263,60 $ des deux côtés selon la règle.
- **3.14** lit les deux fichiers dans le contrat de `Transportation` : la période qui couvre chaque mois de l'année, `adultMonthlyPass` et `adultSingleFare` de chaque réseau ; les valeurs des enfants (`preTeenSingleFare`, `studentMonthlyPass`, `studentSingleFare`, les âges) ne sont lues que si le mainteneur décide de compter le transport des enfants.
- **2027** : relever le budget de 2027 de la Ville d'Ottawa et la grille 2027 de la STO, chacun avec sa capture ; le laissez-passer des jeunes d'Ottawa, s'il entre au fichier, prend sa période (à compter du 1er juillet 2026).
