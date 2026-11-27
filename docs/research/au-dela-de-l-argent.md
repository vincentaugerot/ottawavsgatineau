# Recherche : au-delà de l'argent

Écrit le 27 novembre 2026 par la tâche 3.15 de [`../product/roadmap.md`](../product/roadmap.md). La page « Au-delà de l'argent » de la spec (section 5) dit ce qui change d'un côté de la rivière à l'autre sans être un montant du calcul, chaque point sourcé. Ce document établit ces points, chacun avec la règle de chaque côté, sa source au registre, son texte exact et sa capture, ce qu'elle change pour un nouvel arrivant et sa date ; il dit aussi les points écartés et ce qui a été cherché pour eux, et la forme que le site (phase 4) lira.

Méthode : comme [`loyers.md`](loyers.md) et [`auto.md`](auto.md), chaque règle cite sa source du registre (`data/sources.json`), le texte exact copié du `text.txt` de sa capture (`data/captures/<id>/`) et son niveau d'interprétation (D3 : 1 lue telle quelle, 3 règle interprétée d'un texte). Les captures sont celles de cette tâche (24, du 2026-11-27) et, pour les loyers, l'auto et le transport en commun, celles des tâches 3.1, 3.10 et 3.12. Tout est capturé par un agent, donc « À confirmer » jusqu'à la contre-vérification du mainteneur.

Les points ne servent pas au calcul : aucun ne change ce qui reste au foyer dans la réponse de `GET /comparisons`. Ceux qui parlent d'argent (le congé parental, l'assurance médicaments, le transport des enfants, les pneus d'hiver) disent ce que la comparaison ne compte pas, et pourquoi.

## Résumé

| Point | Ottawa | Gatineau |
|---|---|---|
| La langue de l'école | École publique de langue anglaise pour tout résident ; école de langue française pour un titulaire de droits (article 23) ou sur décision du comité d'admission | École en français, sauf les exceptions de la Charte de la langue française (enfant d’un parent canadien qui a fait la majeure partie de son primaire ou de son secondaire en anglais au Canada, notamment) |
| L'âge d'entrée à l'école | Maternelle gratuite à 4 ans, école obligatoire à 6 ans | Maternelle 4 ans facultative et déployée progressivement |
| La rareté des places en garderie | Environ 8 500 enfants de 0 à 5 ans en attente ; l'offre répond à environ 76 % de la demande de places abordables | 1 975 enfants de l'Outaouais en attente au 31 mai 2025, dernière donnée publiée ; 9 220 places subventionnées en installation au 31 août 2026 |
| Le délai de carence de l'assurance maladie | Aucun | Deux à trois mois, sauf exceptions ; aucun pour les enfants depuis 2021 ; trois mois couverts par l'ancienne province |
| L'assurance médicaments | Gratuite jusqu'à 24 ans sans régime privé, puis à 65 ans ; rien d'obligatoire entre les deux | Obligatoire pour tous ; prime du régime public jusqu'à 789 $ |
| Le congé parental | Assurance-emploi : 55 %, jusqu'à 729 $ par semaine | RQAP : 70 % puis 55 %, sur un revenu jusqu'à 103 000 $ |
| L'encadrement des loyers | Taux légal de 2,1 % en 2026 pour un locataire en place ; aucun plafond entre deux locataires ni après une première occupation après le 15 novembre 2018 | Hausse fixée par le TAL (3,1 % de base) ; le nouveau locataire peut faire fixer son loyer, sauf immeuble de 5 ans ou moins |
| Le régime d'assurance auto | Privé, préjudice corporel compris | Mixte : préjudice corporel à la SAAQ, dommages matériels au privé |
| Le permis d'un nouvel arrivant | 60 jours avec le permis d'ailleurs | Six mois |
| Les pneus d'hiver | Facultatifs, rabais d'assurance possible | Obligatoires du 1er décembre au 15 mars, amende de 200 $ à 300 $ |
| La langue des services publics | Services provinciaux en français dans toute la ville | En français ; une autre langue en plus pendant les six premiers mois d'un immigrant |
| Les ponts et le trajet | Cinq ponts fédéraux, près de 180 000 véhicules et autobus par jour (2017) ; Macdonald-Cartier en travaux jusqu'en 2027 ; Alexandra remplacé à compter de 2028 ; un abonnement mensuel vaut sur les deux réseaux | (même règle) |
| Le transport en commun des enfants | Gratuit jusqu'à 10 ans ; 11 à 18 ans gratuits hors des heures de classe depuis le 1er juillet 2026 | Gratuit jusqu'à 12 ans accompagné, puis tarif étudiant jusqu'à 20 ans |

## La forme que le site lira

**Choix : un fichier de points cités, `data/beyond-money/2026.json`**, hors du catalogue, dont le format est dans [`data/README.md`](../../data/README.md) (« Au-delà de l'argent ») et que `BeyondMoneyTests` vérifie.

- **Pourquoi un fichier plutôt que ce document.** Le site doit afficher chaque point avec ses sources et sa confiance, comme il affiche un poste : un fichier structuré se lit au build sans analyser du Markdown, ses citations ont exactement la forme de celles des données (le mainteneur les contre-vérifie par la même procédure, `docs/sources/contre-verification.md`, et le domaine en calcule le niveau, `Citation.ConfidenceOn`), et un test vérifie à chaque check que chaque citation est encore dans sa capture. Ce document garde la recherche, ce qui a été écarté et pourquoi ; le fichier ne garde que ce que le site montre.
- **Pourquoi hors du catalogue.** Le format des fichiers du catalogue n'accepte que des valeurs citées numériques (« Le format de `data/` refuse un texte », phase 3) : un point est du texte. Le fichier est exclu de l'embarquement du projet web (`OttawaVsGatineau.csproj`, comme `data/captures/` et `data/reference-cases/`) : l'API ne le lit pas, et l'édition des données ne change pas. La commande qui recalcule l'empreinte (`data/README.md`, « Édition ») l'exclut aussi.
- **Ce qu'il tient.** Un point par sujet, avec son identifiant (`school-language`), son titre, sa date, la règle de chaque côté (`ottawa`, `gatineau`) ou d'une seule règle des deux côtés (`bothSides`, les ponts), chacune avec ses citations, et ce qu'elle change pour un nouvel arrivant (`newcomer`). Les textes sont les nôtres, en français, et ne disent que ce que leurs citations prouvent.
- **Ce que le test vérifie** (`BeyondMoney`, dans les tests unitaires) : le nom et l'année du fichier, chaque champ connu et présent, l'identifiant unique en kebab-case, les côtés, chaque citation construite par le domaine (source au registre, interprétation de 1 à 3, vérification qu'un agent ne pose qu'à `captured`, `validUntil` après le relevé), sa capture intacte (empreinte de `meta.json`) et sa citation dans son texte, aucun tiret cadratin ; et que le catalogue ne lit aucun de ces fichiers.
- **Ce que la phase 4 décide** : comment le site le lit (aucune slice ici), l'ordre des points sur la page, et si la page montre le niveau de chaque citation.

## Les points

Chaque point donne la règle de chaque côté, telle que le fichier l'écrit, puis ses citations, puis ce qu'elle change. Les citations sont celles du fichier, mot pour mot.

### 1. La langue de l’école (`school-language`)

**Ottawa.** L’école publique de langue anglaise accueille l’élève qui réside dans la circonscription scolaire. L’école de langue française accueille l’enfant d’un parent titulaire de droits au sens de l’article 23 de la Charte canadienne, et les autres enfants sur décision d’un comité d’admission.

> « Pour être admis dans une école élémentaire d’un conseil scolaire public de langue anglaise, l’élève et au moins un de ses parents doivent résider dans la circonscription scolaire. »
> (`ontario-admission-conseils-scolaires`, capture `2026-11-27-ontario-admission-conseils-scolaires`, section 5.1, « Politique d’admission des conseils scolaires de langue anglaise » ; niveau 1 : condition d’admission lue telle quelle.)

> « Pour être admis à l’école d’un conseil scolaire de langue française de la maternelle et du jardin d’enfants à la 12e année, l’élève et au moins un de ses parents doivent résider dans la circonscription scolaire, et au moins un de ses parents doit être titulaire de droits en vertu de l’article 23 de la Charte canadienne des droits et libertés. »
> (`ontario-admission-conseils-scolaires`, capture `2026-11-27-ontario-admission-conseils-scolaires`, section 5.1.1, « Politique d’admission des conseils scolaires de langue française » ; niveau 1 : condition d’admission lue telle quelle.)

> « Les parents ou tutrices et tuteurs qui ne détiennent pas les droits prévus à l’article 23 peuvent demander l’admission de leur enfant à une école d’un conseil scolaire francophone. Un comité d’admission du conseil examinera la demande et prendra une décision. »
> (`ontario-admission-conseils-scolaires`, capture `2026-11-27-ontario-admission-conseils-scolaires`, section 5.1.1, paragraphe qui suit la liste des conditions de l’article 23 ; niveau 1 : règle lue telle quelle.)

**Gatineau.** L’enseignement se donne en français à la maternelle, au primaire et au secondaire, sauf les exceptions de la Charte de la langue française : l’enfant dont un parent est citoyen canadien et qui a reçu la majeure partie de son enseignement primaire ou secondaire en anglais au Canada, notamment, et une autorisation temporaire pour l’enfant d’un résident d’une autre province qui séjourne au Québec pour y étudier ou y travailler.

> « L’enseignement se donne en français dans les classes maternelles et les écoles primaires et secondaires, sous réserve des exceptions prévues à la Charte de la langue française. »
> (`quebec-admissibilite-enseignement-anglais`, capture `2026-11-27-quebec-admissibilite-enseignement-anglais`, introduction de la page ; niveau 1 : règle lue telle quelle.)

> « Un enfant établi de façon permanente au Québec dont le père ou la mère a la citoyenneté canadienne pourrait être admissible à l’enseignement en anglais s’il se trouve dans l’une des situations suivantes : Il a reçu la majeure partie de son enseignement primaire ou secondaire en anglais au Canada; »
> (`quebec-admissibilite-enseignement-anglais`, capture `2026-11-27-quebec-admissibilite-enseignement-anglais`, section des enfants établis de façon permanente, première situation ; niveau 1 : exception lue telle quelle ; la page en donne trois autres.)

> « l’enfant à la charge d’un citoyen canadien ou d’un résident permanent d’une autre province ou d’un territoire du Canada; »
> (`quebec-admissibilite-enseignement-anglais`, capture `2026-11-27-quebec-admissibilite-enseignement-anglais`, section « Enfants qui séjournent de façon temporaire au Québec », première catégorie ; niveau 3 : la page range ce cas parmi les enfants d’une personne qui séjourne de façon temporaire au Québec pour y étudier ou y travailler : un foyer qui s’y établit n’y entre pas.)

**Ce que cela change pour un nouvel arrivant.** Un enfant qui arrive de l’étranger va à l’école publique en français à Gatineau ; à Ottawa, ses parents choisissent l’école de langue anglaise, ou l’école de langue française si l’un d’eux est titulaire de droits ou si le comité d’admission l’accepte. Un enfant qui a fait la majeure partie de son primaire ou de son secondaire en anglais au Canada, et dont un parent est citoyen canadien, peut aller à l’école anglaise des deux côtés.

Relevé le 2026-11-27.

### 2. L’âge d’entrée à l’école (`kindergarten-age`)

**Ottawa.** La maternelle et le jardin d’enfants forment un programme gratuit de deux ans pour les enfants de 4 et 5 ans ; l’école est obligatoire à 6 ans.

> « La maternelle et le jardin d’enfants forment un programme de 2 ans, gratuit, qui s’adresse aux enfants de 4 et 5 ans. Lorsque les enfants atteignent l’âge de 6 ans, ils doivent aller à l’école en septembre. »
> (`ontario-maternelle-jardin-enfants`, capture `2026-11-27-ontario-maternelle-jardin-enfants`, introduction de la page ; niveau 1 : règle lue telle quelle.)

**Gatineau.** La maternelle 4 ans est facultative et se déploie progressivement dans les écoles ; l’enfant doit avoir 4 ans au 30 septembre.

> « La maternelle 4 ans est déployée de manière progressive à travers les écoles de la province. Elle n’est pas obligatoire. »
> (`quebec-maternelle-4-ans`, capture `2026-11-27-quebec-maternelle`, introduction de la page « Maternelle 4 ans » ; niveau 1 : règle lue telle quelle.)

> « Pour être admissible, votre enfant doit avoir atteint l’âge de 4 ans au 30 septembre de l’année scolaire. »
> (`quebec-maternelle-4-ans`, capture `2026-11-27-quebec-maternelle`, section « Inscription » ; niveau 1 : condition d’âge lue telle quelle.)

**Ce que cela change pour un nouvel arrivant.** À Ottawa, un enfant de 4 ans va à la maternelle gratuite de l’école publique ; à Gatineau, la maternelle 4 ans existe dans une partie des écoles seulement, et l’enfant de 4 ans qui n’y a pas de place reste en service de garde. Le simulateur compte la garde que le foyer déclare pour chaque enfant de 0 à 5 ans, sans la déduire de l’âge.

Relevé le 2026-11-27.

### 3. La rareté des places en garderie (`childcare-scarcity`)

**Ottawa.** Le registre et la liste d’attente de la Ville sont le point d’entrée de toutes les places agréées. Environ 8 500 enfants de 0 à 5 ans y attendaient une place dans les six mois, selon le plan de la Ville pour 2025 à 2029, et l’offre répond à environ 76 % de la demande de places abordables.

> « Environ 8 500 enfants de 0 à 5 ans attendent d’avoir accès à des places en services de garde d’enfants dans les six prochains mois. »
> (`ottawa-plan-services-garde-2025-2029`, capture `2026-11-27-ottawa-plan-services-enfance-2025-2029`, section sur la demande de places, page 72 du plan ; niveau 1 : nombre lu tel quel ; le plan ne date pas son relevé.)

> « Le secteur répond à environ 76 pour cent de la demande exprimée pour des places abordables dans les services de garde d’enfants; les plus fortes pénuries pénalisent le groupe des poupons, ainsi que les services de garde d’enfants gérés par les Autochtones et ceux de langue française. »
> (`ottawa-plan-services-garde-2025-2029`, capture `2026-11-27-ottawa-plan-services-enfance-2025-2029`, « Synthèse des principales constatations » ; niveau 1 : constat lu tel quel.)

> « Le système de registre et liste d’attente est actuellement le point d’entrée pour accéder à l’ensemble des services de garde d’enfants agréés et abordables à Ottawa. »
> (`ottawa-plan-services-garde-2025-2029`, capture `2026-11-27-ottawa-plan-services-enfance-2025-2029`, encadré « Système de Registre et liste d’attente des services de garde d’enfants » ; niveau 1 : règle lue telle quelle.)

**Gatineau.** Au 31 mai 2025, dernière donnée publiée, 1 975 enfants de l’Outaouais attendaient une place au guichet unique. Au 31 août 2026, la région comptait 9 220 places subventionnées en installation (CPE et garderies subventionnées), 1 972 places en garderie non subventionnée et 4 360 places en milieu familial.

> « 07 Outaouais 1 975 »
> (`quebec-statistiques-services-garde`, capture `2026-11-27-quebec-statistiques-services-garde`, section « Enfants en attente au guichet unique », tableau par région administrative, au 31 mai 2025 ; niveau 1 : nombre lu tel quel.)

> « Il s’agit de la dernière donnée disponible en raison du changement dans la méthode de collecte de données dû au déploiement du Portail d’inscription aux services de garde. »
> (`quebec-statistiques-services-garde`, capture `2026-11-27-quebec-statistiques-services-garde`, section « Enfants en attente au guichet unique » ; niveau 1 : lu tel quel.)

> « 31 août 2026 90 5 524 53 3 696 9 220 36 1 972 11 192 659 4 360 15 552 »
> (`quebec-places-garde-outaouais`, capture `2026-11-27-quebec-places-garde-outaouais`, tableau de l’Outaouais, ligne du 31 août 2026 ; niveau 3 : colonnes lues dans l’ordre de l’en-tête : CPE (installations, places), garderies subventionnées (installations, places), sous-total subventionné, garderies non subventionnées (installations, places), total en installation, milieu familial (responsables, places), total ; le texte capturé sépare l’en-tête des nombres.)

**Ce que cela change pour un nouvel arrivant.** Le tarif d’une place compte peu si le foyer n’en trouve pas : des deux côtés, il faut s’inscrire sur la liste d’attente dès que possible. À Gatineau, une place qui n’est pas subventionnée coûte son tarif journalier, que le simulateur demande au foyer.

Relevé le 2026-11-27.

### 4. Le délai de carence de l’assurance maladie (`health-insurance-waiting-period`)

**Ottawa.** Aucun délai de carence : la personne admissible est couverte dès son inscription, sans attendre ses 153 jours de présence en Ontario.

> « Il n’y a plus de délai de carence avant d’être couvert par l’Assurance-santé de l’Ontario. Si vous êtes admissible, vous serez immédiatement couvert. »
> (`ontario-inscrire-assurance-sante`, capture `2026-11-27-ontario-inscrire-assurance-sante`, introduction de la page ; niveau 1 : règle lue telle quelle.)

> « Vous n’avez pas besoin d’attendre d’être physiquement présent pendant 153 jours pour faire une demande. »
> (`ontario-inscrire-assurance-sante`, capture `2026-11-27-ontario-inscrire-assurance-sante`, section des conditions de présence ; niveau 1 : règle lue telle quelle.)

**Gatineau.** Un délai de carence de deux à trois mois s’applique à qui s’établit au Québec, sauf exceptions ; la loi de 2021 l’a retiré pour tous les enfants. Qui arrive d’une autre province reste couvert par elle pendant trois mois, puis par la RAMQ.

> « À moins qu’elle ne bénéficie d’une des exceptions prévues par le Règlement sur l’admissibilité, toute personne subit donc un délai de carence, soit une période de deux à trois mois durant laquelle elle n’est pas assurée en vertu de la L.A.M. »
> (`cdpdj-delai-carence-sante-2013`, capture `2026-11-27-cdpdj-delai-carence-sante`, page 6, section sur la date de référence ; niveau 3 : règle décrite par une analyse de mai 2013 de la Loi sur l’assurance maladie et de son règlement, que la RAMQ, dont le site refuse l’outil, ne permet pas de relire ; la loi de 2021 l’a changée pour les enfants.)

> « De plus, la loi élimine, pour tous les enfants, le délai de carence en assurance maladie. »
> (`quebec-loi-2021-chapitre-23`, capture `2026-11-27-gazette-loi-2021-c23`, notes explicatives du projet de loi no 83 (2021, chapitre 23), page 5577 ; niveau 1 : règle lue telle quelle dans la loi sanctionnée le 11 juin 2021.)

> « Dans certaines provinces, il peut s’écouler jusqu’à trois mois avant de bénéficier du régime public d’assurance maladie. Vous devez obtenir une assurance maladie privée afin de couvrir vos besoins en matière de soins de santé pendant cette période d’attente. »
> (`ircc-soins-sante-systeme-universel`, capture `2026-11-27-ircc-soins-sante-systeme-universel`, section sur la période d’attente ; niveau 1 : conseil lu tel quel ; la page ne nomme pas les provinces.)

> « Vous continuerez à bénéficier de la couverture dans votre province ou territoire d'origine pendant 3 mois. Si vous êtes inscrit à la couverture dans votre nouvelle province ou nouveau territoire, elle débutera après cette période. »
> (`sante-canada-couverture-fonds-publics`, capture `2026-11-27-sante-canada-couverture-fonds-publics`, section « Déménagement dans une autre province ou un autre territoire » ; niveau 1 : règle lue telle quelle.)

**Ce que cela change pour un nouvel arrivant.** Un adulte qui arrive de l’étranger est couvert tout de suite à Ottawa ; à Gatineau, il attend jusqu’à trois mois et doit s’assurer au privé pendant ce temps, ses enfants mis à part. Un foyer qui vient d’une autre province reste couvert par elle pendant trois mois.

Relevé le 2026-11-27.

### 5. L’assurance médicaments (`prescription-drug-insurance`)

**Ottawa.** L’Assurance-santé Plus couvre les médicaments des 24 ans et moins sans régime privé, et le Programme de médicaments de l’Ontario les personnes de 65 ans et plus ; aucune assurance n’est obligatoire entre les deux.

> « L’Assurance-santé Plus couvre le coût de plus de 5 900 médicaments pour quiconque âgé de 24 ans ou moins qui n’est couvert par un régime d’assurance privé. »
> (`ontario-assurance-sante-plus`, capture `2026-11-27-ontario-assurance-sante-plus`, introduction de la page ; niveau 1 : règle lue telle quelle.)

> « Vous pourriez être admissible au Programme de médicaments de l’Ontario (PMO) à partir de l’âge de 65 ans. »
> (`ontario-medicaments-ordonnance`, capture `2026-11-27-ontario-medicaments-ordonnance`, section « Pour les personnes âgées de 65 ans et plus » ; niveau 3 : que l’Ontario n’oblige personne à s’assurer se déduit de la page, qui ne présente que des programmes auxquels on peut être admissible.)

**Gatineau.** Toute la population est obligatoirement couverte par un régime d’assurance médicaments ; la prime annuelle du régime public, selon le revenu, va jusqu’à 789 $ à compter du 1er juillet 2026.

> « Le Québec est la seule province canadienne où toute la population est obligatoirement couverte par un régime d'assurance médicaments. »
> (`ramq-ajustement-tarifs-assurance-medicaments-2026`, capture `2026-11-24-ramq-tarifs-assurance-medicaments`, communiqué du 30 juin 2026, avant-dernier paragraphe ; niveau 1 : règle lue telle quelle.)

> « La prime annuelle maximale à payer à Revenu Québec lors de la production de la déclaration de revenus passe de 766 $ à 789 $, une augmentation de 3 %. »
> (`ramq-ajustement-tarifs-assurance-medicaments-2026`, capture `2026-11-24-ramq-tarifs-assurance-medicaments`, communiqué du 30 juin 2026, paramètres au 1er juillet 2026 ; niveau 1 : montant lu tel quel.)

**Ce que cela change pour un nouvel arrivant.** À Gatineau, chaque adulte doit être couvert ; au régime public, la prime se paie avec la déclaration de revenus (le simulateur suppose le régime collectif d’un employeur, sans prime au régime public). À Ottawa, aucune assurance médicaments n’est obligatoire pour un adulte de 25 à 64 ans ; sans régime privé, il paie ses médicaments, sauf s’il est admissible à un programme de l’Ontario.

Relevé le 2026-11-27.

### 6. Le congé parental (`parental-leave`)

**Ottawa.** L’assurance-emploi verse 55 % de la rémunération, jusqu’à 729 $ par semaine, pendant 15 semaines de maternité et jusqu’à 35 semaines de prestations parentales standards (40 à partager entre les parents), ou 33 % sur une durée prolongée.

> « 55 % de votre rémunération, jusqu’à un maximum de 729 $ par semaine pour les prestations de maternité, d’adoption et les prestations parentales standards; »
> (`edsc-ae-maternite-parentales-montant`, capture `2026-11-27-canada-ae-maternite-parentales-montant`, section « Combien vous pourriez recevoir » ; niveau 1 : taux et maximum lus tels quels.)

> « 15 semaines de prestations de maternité, qui ne peuvent pas être partagées; »
> (`edsc-ae-maternite-parentales-montant`, capture `2026-11-27-canada-ae-maternite-parentales-montant`, section « Nombre maximal de semaines » ; niveau 1 : lu tel quel.)

> « 35 semaines de prestations parentales standards, pour un maximum de 40 semaines à partager entre les parents; »
> (`edsc-ae-maternite-parentales-montant`, capture `2026-11-27-canada-ae-maternite-parentales-montant`, section « Nombre maximal de semaines » ; niveau 1 : lu tel quel.)

**Gatineau.** Le Québec verse lui-même les prestations de ses résidents (RQAP) : au régime de base, 18 semaines de maternité et 5 de paternité à 70 % du revenu, puis 32 semaines partageables (7 à 70 %, 25 à 55 %), sur un revenu assurable jusqu’à 103 000 $ en 2026.

> « La province de Québec est chargée de verser des prestations de maternité, de paternité, parentales et d'adoption à ses résidents. »
> (`edsc-ae-maternite-parentales-montant`, capture `2026-11-27-canada-ae-maternite-parentales-montant`, section sur les résidents du Québec ; niveau 3 : que le régime suive la résidence, et non le lieu de travail, se lit de « à ses résidents ».)

> « Maternité ou exclusives à la personne pour grossesse ou accouchement 18 semaines à 70 % du revenu 15 semaines à 75 % du revenu »
> (`quebec-rqap-choix-regime`, capture `2026-11-27-quebec-rqap-choix-regime`, tableau des types de prestations, colonnes « Régime de base » et « Régime particulier » ; niveau 1 : lu tel quel.)

> « Paternité ou exclusives au parent qui n’a pas donné naissance à l'enfant 5 semaines à 70 % du revenu 3 semaines à 75 % du revenu »
> (`quebec-rqap-choix-regime`, capture `2026-11-27-quebec-rqap-choix-regime`, tableau des types de prestations ; niveau 1 : lu tel quel.)

> « 32 semaines 7 premières semaines à 70 % du revenu 25 semaines suivantes à 55 % du revenu »
> (`quebec-rqap-choix-regime`, capture `2026-11-27-quebec-rqap-choix-regime`, tableau des types de prestations, ligne « Parentales partageables entre les parents », régime de base ; niveau 1 : lu tel quel.)

> « Le revenu maximal assurable pris en compte pour le calcul du montant des prestations s’établit à 98 000 $ pour 2025 et à 103 000 $ pour 2026. »
> (`quebec-rqap-revenu-maximal-assurable`, capture `2026-11-24-quebec-rqap-revenu-maximal-assurable`, section « Revenu maximal assurable » ; niveau 1 : montant de 2026 lu tel quel.)

**Ce que cela change pour un nouvel arrivant.** Le régime suit la province de résidence : un parent qui vit à Gatineau reçoit le RQAP même s’il travaille à Ottawa, et un parent qui vit à Ottawa l’assurance-emploi même s’il travaille à Gatineau. Le RQAP remplace une plus grande part d’un revenu plus élevé.

Relevé le 2026-11-27.

### 7. L’encadrement des loyers (`rent-increases`)

**Ottawa.** La hausse d’un locataire en place est plafonnée au taux légal, 2,1 % en 2026 et 1,9 % en 2027 ; le taux ne vaut ni entre deux locataires, ni dans un logement occupé pour la première fois après le 15 novembre 2018.

> « Le taux légal ne s’applique pas dans les cas suivants : les nouveaux immeubles, les ajouts à des bâtiments existants et la plupart des nouveaux appartements en sous-sol qui sont occupés pour la première fois à des fins d’habitation après le 15 novembre 2018; les logements locatifs où il y a un changement de locataires (le locateur et le nouveau locataire s’entendent sur le montant du loyer); »
> (`ontario-augmentations-loyers`, capture `2026-11-26-ontario-augmentations-loyers`, section « Taux légal d’augmentation des loyers » ; niveau 1 : exemptions lues telles quelles.)

> « 2026 2,1 »
> (`ontario-augmentations-loyers`, capture `2026-11-26-ontario-augmentations-loyers`, tableau « Taux légaux d’augmentation antérieurs », ligne 2026 ; niveau 1 : taux lu tel quel, en pour cent.)

> « Le taux légal d’augmentation des loyers a été établi à 1,9 % pour 2027. »
> (`ontario-augmentations-loyers`, capture `2026-11-26-ontario-augmentations-loyers`, section « Taux légal d’augmentation des loyers » ; niveau 1 : taux lu tel quel.)

**Gatineau.** Aucun plafond n’est fixé d’avance : le Tribunal administratif du logement fixe la hausse refusée par le locataire selon ses pourcentages (3,1 % de base pour un bail qui débute entre le 2 avril 2026 et le 1er avril 2027). Le locateur remet au nouveau locataire l’avis du plus bas loyer des 12 derniers mois, que le locataire peut faire réviser.

> « Lors de la conclusion du bail, le locateur doit remettre au nouveau locataire un avis indiquant le loyer le plus bas payé au cours des 12 mois précédant le début du bail ou, le cas échéant, le loyer fixé par le Tribunal au cours de la même période, ainsi que toute autre mention prescrite par les règlements pris par le gouvernement. »
> (`tal-avis-nouveau-locataire`, capture `2026-11-26-tal-avis-nouveau-locataire`, page « Avis au nouveau locataire » ; niveau 1 : règle lue telle quelle.)

> « Le nouveau locataire (ou sous-locataire) peut demander au Tribunal de fixer son loyer s'il paie un loyer supérieur à celui qui est indiqué dans l'avis ou à celui déjà fixé par le Tribunal. La demande doit alors être présentée dans les 10 jours qui suivent la date de la conclusion du bail (ou de la sous-location). »
> (`tal-avis-nouveau-locataire`, capture `2026-11-26-tal-avis-nouveau-locataire`, page « Avis au nouveau locataire » ; niveau 1 : règle lue telle quelle.)

> « le logement est situé dans un immeuble construit depuis 5 ans ou moins ou dont l’utilisation à des fins résidentielles résulte d’un changement d’affectation depuis 5 ans ou moins; »
> (`tal-avis-nouveau-locataire`, capture `2026-11-26-tal-avis-nouveau-locataire`, page « Avis au nouveau locataire », exceptions ; niveau 1 : exception lue telle quelle.)

> « Pourcentage de base pour le loyer 3,1 % »
> (`tal-pourcentages-fixation-loyer-2026`, capture `2026-11-26-tal-pourcentages-2026`, tableau 1, bail débutant entre le 2 avril 2026 et le 1er avril 2027 ; niveau 1 : pourcentage lu tel quel ; les cellules sont sur des lignes séparées dans le texte capturé.)

**Ce que cela change pour un nouvel arrivant.** En Ontario, le loyer d’un nouveau bail se négocie librement, et un logement occupé pour la première fois après le 15 novembre 2018 n’a aucun plafond de hausse. Au Québec, le nouveau locataire peut faire fixer son loyer par le Tribunal dans les 10 jours s’il paie plus que le plus bas loyer des 12 derniers mois, sauf dans un immeuble de 5 ans ou moins. Le loyer moyen de la SCHL qu’affiche le simulateur est sous le loyer qu’un nouvel arrivant trouve affiché, des deux côtés (recherche des loyers, section 4).

Relevé le 2026-11-27.

### 8. Le régime d’assurance auto (`car-insurance-regime`)

**Ottawa.** L’assurance auto est privée, préjudice corporel compris ; les indemnités régulières pour frais médicaux, réadaptation et soins auxiliaires restent dans tous les contrats.

> « En Alberta, en Ontario, en Nouvelle-Écosse, au Nouveau-Brunswick, à Terre-Neuve-et-Labrador, dans les Territoires du Nord-Ouest, au Nunavut, à l’Île-du-Prince-Édouard et au Yukon, on peut souscrire votre assurance auprès d’un assureur privé. »
> (`bac-assurance-obligatoire`, capture `2026-11-26-bac-assurance-obligatoire`, section sur les régimes des provinces ; niveau 1 : lu tel quel.)

> « Les indemnités régulières pour frais médicaux, réadaptation et soins auxiliaires demeurent incluses dans tous les contrats d’assurance automobile. »
> (`bac-modifications-assurance-ontario-2026`, capture `2026-11-26-bac-modifications-ontario-2026`, page des modifications du 1er juillet 2026 ; niveau 1 : lu tel quel.)

**Gatineau.** Le régime est mixte : les dommages corporels relèvent de la SAAQ, les dommages matériels d’un assureur privé.

> « Le Québec possède un régime mixte d’assurance auto : les dommages matériels sont couverts par les assureurs privés, tandis que les dommages corporels sont couverts par la Société de l’assurance automobile du Québec (SAAQ). »
> (`gaa-regime-mixte`, capture `2026-11-26-gaa-regime-mixte`, introduction de la page ; niveau 1 : lu tel quel.)

> « Au Québec, vous devez souscrire l’assurance des dommages corporels auprès de l’assureur public et l’assurance des dommages matériels auprès d’un assureur privé. »
> (`bac-assurance-obligatoire`, capture `2026-11-26-bac-assurance-obligatoire`, section sur les régimes des provinces ; niveau 1 : lu tel quel.)

**Ce que cela change pour un nouvel arrivant.** À Gatineau, la blessure d’un accident d’auto est indemnisée par la SAAQ, et ce que paie le foyer pour elle est dans l’immatriculation et le permis ; l’assureur privé ne couvre que les dommages matériels. À Ottawa, tout passe par l’assureur privé, dont certaines indemnités d’accident sont devenues facultatives le 1er juillet 2026.

Relevé le 2026-11-27.

### 9. Le permis de conduire d’un nouvel arrivant (`driving-licence`)

**Ottawa.** Le permis d’une autre province ou d’un autre pays vaut 60 jours ; il faut ensuite le remplacer par un permis de l’Ontario.

> « Quand vous vous installez en Ontario, vous pouvez utiliser un permis de conduire délivré par une autre province, un autre État ou un autre pays pendant 60 jours. Au bout de 60 jours, vous devez le remplacer par un permis de conduire de l’Ontario. »
> (`ontario-echange-permis`, capture `2026-11-26-ontario-echange-permis`, introduction de la page ; niveau 1 : règle lue telle quelle.)

**Gatineau.** Le titulaire d’un permis valide d’une autre autorité qui s’établit au Québec y conduit un véhicule de promenade pendant six mois sans permis du Québec.

> « le titulaire d’un permis de conduire valide délivré par une autre autorité administrative qui s’établit au Québec peut, dans les six mois de son établissement, y conduire un véhicule de promenade sans obtenir un permis du Québec. »
> (`quebec-memoire-reglement-permis-2024`, capture `2026-11-27-quebec-memoire-2024-0186-permis`, section « 1- Contexte », « Conditions d’obtention de permis », page 1 ; niveau 1 : règle du Code de la sécurité routière telle que le ministère des Transports la résume ; le site de la SAAQ refuse l’outil.)

**Ce que cela change pour un nouvel arrivant.** Un nouvel arrivant conduit avec le permis de sa province ou de son pays 60 jours en Ontario, six mois au Québec, puis doit avoir celui de sa nouvelle province. Le simulateur compte une année établie : ni l’échange du permis, ni la première immatriculation.

Relevé le 2026-11-27.

### 10. Les pneus d’hiver (`winter-tires`)

**Ottawa.** Aucune obligation : la page de l’Ontario recommande les pneus d’hiver et signale un rabais possible sur l’assurance.

> « Vous pouvez également obtenir un rabais sur votre assurance auto - informez-vous auprès de votre courtier d’assurance. »
> (`ontario-conduite-hivernale`, capture `2026-11-27-ontario-conduite-hivernale`, section « Pneus d’hiver » ; niveau 3 : qu’ils soient facultatifs se déduit de la page, qui les recommande sans les exiger.)

**Gatineau.** Les pneus d’hiver sont obligatoires du 1er décembre au 15 mars pour tout véhicule immatriculé au Québec, sous peine d’une amende de 200 $ à 300 $.

> « Votre véhicule doit être chaussé pour l’hiver dès le 1er décembre et jusqu’au 15 mars. »
> (`quebec-pneus-hiver`, capture `2026-11-27-quebec-pneus-hiver`, introduction de la page ; niveau 1 : période lue telle quelle.)

> « L’obligation s’applique à tous les véhicules routiers motorisés immatriculés au Québec, y compris les véhicules offerts en location. Les remorques et les véhicules immatriculés hors Québec ne sont pas visés par cette obligation. Une amende de 200 $ à 300 $ est prévue pour les conductrices et conducteurs qui ne respectent pas la réglementation. »
> (`quebec-pneus-hiver`, capture `2026-11-27-quebec-pneus-hiver`, introduction de la page ; niveau 1 : règle lue telle quelle.)

**Ce que cela change pour un nouvel arrivant.** À Gatineau, le foyer pose des pneus d’hiver chaque année, à ses frais, que le simulateur ne compte pas ; une auto immatriculée en Ontario qui roule à Gatineau n’y est pas tenue. À Ottawa, ils sont facultatifs, et l’assureur peut accorder un rabais.

Relevé le 2026-11-27.

### 11. La langue des services publics (`language-of-services`)

**Ottawa.** Tout ministère de l’Ontario offre ses services en français, et la ville d’Ottawa entière est une région désignée de la Loi sur les services en français.

> « Vous pouvez obtenir des services en français de la part de tous les ministères du gouvernement provincial. C’est votre droit aux termes de la Loi sur les services en français. »
> (`ontario-services-gouvernementaux-francais`, capture `2026-11-27-ontario-services-gouvernementaux-francais`, introduction de la page ; niveau 1 : règle lue telle quelle.)

> « 2. Ville d’Ottawa La totalité »
> (`ontario-services-gouvernementaux-francais`, capture `2026-11-27-ontario-services-gouvernementaux-francais`, « Liste des régions désignées en date de janvier 2026 », ligne 2 ; niveau 1 : désignation lue telle quelle.)

**Gatineau.** Le français est la seule langue officielle du Québec ; un organisme de l’administration peut servir une personne immigrante dans une autre langue, en plus du français, pendant ses six premiers mois au Québec.

> « Le français est non seulement la seule langue officielle du Québec, mais aussi la langue commune de la nation québécoise. »
> (`quebec-utilisation-autre-langue`, capture `2026-11-27-quebec-utilisation-autre-langue`, introduction de la page ; niveau 1 : lu tel quel.)

> « Un organisme de l’administration publique peut communiquer dans une autre langue, en plus du français, afin de fournir des services pour l’accueil au sein de la société québécoise à des personnes immigrantes durant les six premiers mois qui suivent leur arrivée au Québec. »
> (`quebec-utilisation-autre-langue`, capture `2026-11-27-quebec-utilisation-autre-langue`, section « Personnes immigrantes » ; niveau 1 : exception lue telle quelle.)

**Ce que cela change pour un nouvel arrivant.** À Gatineau, l’administration publique sert un immigrant dans une autre langue en plus du français pendant ses six premiers mois seulement, puis en français, sauf exceptions. À Ottawa, les ministères de l’Ontario servent en français ou en anglais, au choix.

Relevé le 2026-11-27.

### 12. Les ponts et le trajet (`bridges-and-commute`)

**Des deux côtés.** Le gouvernement du Canada possède les cinq ponts et traverses entre Ottawa et Gatineau, que près de 180 000 véhicules et autobus empruntaient chaque jour en 2017. L’abonnement mensuel de la STO vaut sur OC Transpo et l’O-Train, sans frais.

> « Le gouvernement du Canada est propriétaire de 5 ponts et traverses qui enjambent la rivière des Outaouais entre l’Ontario et le Québec. »
> (`spac-ponts-passages-rcn`, capture `2026-11-27-spac-ponts-passages-rcn`, section « Ponts et traverses appartenant à l’État » ; niveau 1 : lu tel quel.)

> « En 2017, près de 180 000 véhicules et autobus ainsi que 9 000 piétons et cyclistes les ont empruntés chaque jour. »
> (`spac-ponts-passages-rcn`, capture `2026-11-27-spac-ponts-passages-rcn`, section « Ponts et traverses appartenant à l’État » ; niveau 1 : lu tel quel.)

> « La construction est en cours et se poursuivra jusqu’en 2027. »
> (`spac-pont-macdonald-cartier`, capture `2026-11-27-spac-pont-macdonald-cartier`, section sur les travaux de réparation ; niveau 1 : lu tel quel.)

> « Il a atteint la fin de sa durée de vie utile et sera remplacé à compter de 2028. »
> (`spac-pont-alexandra-remplacement`, capture `2026-11-27-spac-pont-alexandra-remplacement`, section « Avantages du nouveau pont » ; niveau 1 : lu tel quel.)

> « Les titres de transport suivants sont acceptés sur les autobus d'OC Transpo et sur l'O-Train sans frais supplémentaires : Les abonnements mensuels : Régulier, Étudiant, Ainé et ECHO; »
> (`sto-voyager-avec-oc-transpo`, capture `2026-11-27-sto-voyager-avec-oc-transpo`, section des titres de la STO acceptés par OC Transpo ; niveau 1 : lu tel quel.)

**Ce que cela change pour un nouvel arrivant.** Un trajet d’une rive à l’autre passe par l’un de cinq ponts, dont le Macdonald-Cartier, en travaux jusqu’en 2027, et le pont Alexandra, à remplacer à compter de 2028. En transport en commun, l’abonnement mensuel de son réseau suffit des deux côtés.

Relevé le 2026-11-27.

### 13. Le transport en commun des enfants (`children-transit`)

**Ottawa.** Gratuit jusqu’à 10 ans, demi-tarif à 11 et 12 ans, puis tarif adulte ; depuis le 1er juillet 2026, les 11 à 18 ans voyagent gratuitement le soir en semaine, la fin de semaine, les jours fériés, en juillet et en août.

> « Tarif pour passage unique enfant (0 à 10 ans) [9] rabais de 100 % - gratuit gratuit - - »
> (`ottawa-budget-adopte-2026`, capture `2026-11-27-ottawa-budget-adopte-2026-page-412`, page 412 du PDF, grille des tarifs ; niveau 1 : lu tel quel.)

> « [4] Les jeunes (de 11 à 18 ans) voyagent gratuitement en semaine après 17 h, les fins de semaine et les jours fériés, ainsi qu’en juillet et en août, sur présentation d’une carte Presto enregistrée avec la réduction pour les jeunes. En dehors de ces périodes, le tarif adulte standard s’applique. »
> (`ottawa-budget-adopte-2026`, capture `2026-11-27-ottawa-budget-adopte-2026-page-413`, page 413 du PDF, note [4] de la grille ; niveau 1 : lu tel quel.)

**Gatineau.** Gratuit jusqu’à 12 ans avec une personne qui paie son passage, puis le tarif étudiant à temps complet jusqu’à 20 ans.

> « En tout temps, les enfants de 12 ans et moins voyagent gratuitement sur l’ensemble de notre réseau, lorsqu’ils sont accompagnés d’une personne qui paie son passage. »
> (`sto-grille-tarifaire-2026`, capture `2026-11-27-sto-grille-tarifs-2026`, grille des tarifs 2026 ; niveau 1 : lu tel quel.)

> « Abonnement mensuel (20 ans et moins) 71,00 $ par mois »
> (`sto-tarifs-etudiants`, capture `2026-11-27-sto-tarifs-etudiants`, page « Tarifs étudiants » ; niveau 1 : lu tel quel, pour un étudiant à temps complet.)

**Ce que cela change pour un nouvel arrivant.** Le simulateur ne compte que le transport des adultes. Un enfant voyage gratuitement jusqu’à 10 ans à Ottawa, jusqu’à 12 ans à Gatineau s’il est accompagné ; un adolescent paie le tarif adulte à Ottawa, hors des périodes gratuites des 11 à 18 ans, et le tarif étudiant à Gatineau.

Relevé le 2026-11-27.

## Les points écartés, et ce qui a été cherché

Un point sans source capturée n'entre pas dans le fichier. Ceux-ci ont été cherchés, en tout ou en partie, sans source que l'outil capture :

| Point | Ce qui a été cherché | Pourquoi il n'entre pas, ou ce qui en manque |
|---|---|---|
| L'écart entre le loyer moyen et le loyer d'un nouvel arrivant | Repris de [`loyers.md`](loyers.md), section 4 : les logements vacants de la SCHL, les loyers demandés de Statistique Canada, les loyers affichés de Zumper | Ce n'est pas une règle, mais une mesure dérivée de sources dont deux ne sont pas capturées (un classeur Excel de la SCHL, un tableau de Statistique Canada qui refusait l'outil en 3.1) et qui ne s'accordent pas sur le côté où l'écart est le plus grand. Le point de l'encadrement des loyers renvoie à la recherche ; le site peut la citer, pas en tirer un chiffre. |
| La page de la RAMQ sur le délai de carence | `ramq.gouv.qc.ca` (pages des citoyens et des professionnels), par Chromium et par `--http` | HTTP 403 aux deux clients, comme en phase 1. Le point s'appuie sur l'analyse de la CDPDJ de 2013 (interprétation 3), la loi de 2021 et les pages fédérales : voir « Ce qui reste à confirmer ». |
| Le nombre d'enfants en attente à Gatineau après mai 2025 | La page des statistiques du ministère de la Famille, le Portail d'inscription aux services de garde | Le ministère dit que le 31 mai 2025 est « la dernière donnée disponible », le portail ne publiant pas encore la sienne. Le point la donne avec sa date. |
| Le registre des services de garde de la Ville d'Ottawa, et sa politique de bilinguisme | `ottawa.ca` (pages des services à l'enfance, en anglais et en français) | HTTP 403 à Chromium et à `--http`. Le plan de 2025 à 2029, sur `documents.ottawa.ca`, se capture et dit le registre ; la politique de bilinguisme de la Ville n'est pas capturée, et le point de la langue des services ne parle que des services de l'Ontario. |
| Le partage de 75 % et 25 % des emplois fédéraux entre Ottawa et Gatineau | Le plan intégré à long terme sur les liens interprovinciaux de la CCN (PDF sur `ncc-website-2.s3.amazonaws.com`) | HTTP 403 à Chromium. Le point des ponts n'en dit rien. |
| Les péages | Repris de [`auto.md`](auto.md), section 4 | Aucune source capturée ne nomme de péage dans la région ; le point des ponts n'en dit rien plutôt que d'affirmer qu'il n'y en a pas. |
| L'échange du permis et l'immatriculation au Québec d'une auto venue d'ailleurs | Les pages de la SAAQ, et son dépliant « Vous voulez conduire au Québec ? » (PDF) | Le site de la SAAQ refuse l'outil (3.10) ; le dépliant se capture, mais ne parle que des permis étrangers sans entente d'échange, et n'a pas été gardé. Le délai de six mois se cite par le mémoire du ministère des Transports ; les démarches et leurs droits restent hors du point, comme le simulateur (une année établie). |
| Le médecin de famille (le Guichet d'accès à un médecin de famille du Québec, Accès Soins de l'Ontario) | Non cherché par cette tâche | Proposé pour une recherche suivante : l'attente se mesure, mais les deux provinces publient-elles une mesure par région ? |
| La francisation des adultes | Non cherché par cette tâche | Proposé pour une recherche suivante : les cours gratuits de Francisation Québec et ceux, fédéraux, de l'Ontario. |

## Ce qui reste à confirmer

- **Le délai de carence de la RAMQ** (point 4) : la règle vient d'une analyse de la CDPDJ de mai 2013 (interprétation 3) ; la loi de 2021 l'a changée pour les enfants, et elle a pu changer depuis pour d'autres. La page de la RAMQ refuse l'outil. Si le mainteneur veut la règle de la RAMQ elle-même, il l'imprime en PDF (impression native du navigateur, `text.txt` vérifié avant le commit) et l'enregistre, puis une tâche remplace la citation de la CDPDJ :

  ```text
  pnpm --dir tools/capture capture --url https://www.ramq.gouv.qc.ca/fr/citoyens/assurance-maladie/sinscrire --file <PDF imprimé> --id <aaaa-mm-jj>-ramq-sinscrire-assurance-maladie
  ```

  Ce n'est pas un blocage : le point est sourcé et dit sa limite.
- **Les interprétations 3** : l'enfant d'un résident d'une autre province qui s'établit au Québec n'entre pas dans l'autorisation temporaire d'étudier en anglais (point 1) ; la lecture des colonnes du tableau des places de l'Outaouais (point 3) ; que l'Ontario n'oblige personne à s'assurer pour les médicaments (point 5) ; que le régime du congé parental suive la résidence, et non le lieu de travail (point 6) ; que les pneus d'hiver soient facultatifs en Ontario (point 10). Le mainteneur les revoit.
- **Les chiffres datés** : les 8 500 enfants d'Ottawa (le plan ne date pas son relevé), les 1 975 de l'Outaouais (31 mai 2025), les places du 31 août 2026, la circulation de 2017 sur les ponts. Aucun n'a de `validUntil` : ce ne sont pas des prix courants, et chaque texte dit sa date. Une tâche de 2027 les relève de nouveau.
- **Ce qui change en 2027** : le taux légal de l'Ontario (1,9 %, déjà cité), les pourcentages du TAL (bail débutant à compter du 2 avril 2027), le maximum de l'assurance-emploi et le revenu assurable du RQAP, la prime de l'assurance médicaments (1er juillet 2027), les travaux du pont Macdonald-Cartier (fin prévue en 2027), le projet du pont Alexandra (transféré le 2 novembre 2026 à Logement, Infrastructures et Collectivités Canada, dont les pages changeront d'adresse).

## Pour la suite

- **Phase 4** : la page « Au-delà de l'argent » lit `data/beyond-money/<année>.json` au build ; elle affiche chaque point avec ses sources et le niveau de chaque citation (`Citation.ConfidenceOn`, « À confirmer » tant que le mainteneur ne l'a pas contre-vérifiée). La comparaison peut renvoyer à un point depuis ses hypothèses (le loyer de la SCHL sous le loyer affiché, l'assurance auto, la garde des enfants), par son identifiant.
- **Le mainteneur** contre-vérifie les citations du fichier comme celles des données, et revoit les interprétations 3.
- **2027** : un fichier `data/beyond-money/2027.json`, relevé de nouveau, avec ses captures ; le test le vérifie sans changement.
