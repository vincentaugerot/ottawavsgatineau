# Évaluation des facteurs relatifs à la vie privée

*Écrite par un agent pour le mainteneur (brouillon du 2 décembre 2026), complétée puis approuvée par lui le 30 décembre 2026 (section 8). La section 7 dit ce qui est fait et ce qui reste à faire. La section 9, du 1er janvier 2027, ajoute la mesure d'audience ; elle n'est pas couverte par l'approbation de la section 8. Ce n'est pas un avis juridique.*

La Loi sur la protection des renseignements personnels dans le secteur privé du Québec (art. 17) demande, avant de communiquer des renseignements personnels hors du Québec, d'évaluer les facteurs relatifs à la vie privée et de ne le faire que si l'évaluation conclut à une protection adéquate, sous une entente écrite qui tient compte de ses résultats. Ottawa vs Gatineau garde les inscriptions à sa liste d'attente aux États-Unis : cette évaluation est celle de cette communication. Elle suit les rubriques du guide de la Commission d'accès à l'information sur l'EFVP, à la mesure d'un petit projet.

## 1. Le projet

- **Qui** : Ottawa vs Gatineau, un site d'information gratuit publié par Vincent Augerot, personne responsable de la protection des renseignements personnels (politique de confidentialité, `/fr/confidentialite/`).
- **Quoi** : une liste d'attente, pour annoncer une seule fois la sortie du rapport détaillé (tâche 4.11, `POST /waitlist`). Le simulateur, lui, ne recueille rien : le foyer décrit voyage dans l'adresse de la page, l'API le calcule sans l'enregistrer.
- **Les communications hors du Québec** :
  1. la base de données de l'API, chez Railway, en Virginie (États-Unis) : les inscriptions ;
  2. les serveurs de l'API et du site, chez Railway, aux États-Unis : leurs journaux techniques ;
  3. le routage de courriel de Cloudflare, qui fait suivre les messages écrits à `vie-privee@ottawavsgatineau.com` vers la boîte du mainteneur, hébergée par Google (Gmail). Google garde ses serveurs partout dans le monde et peut traiter un message hors du pays de la personne (https://policies.google.com/privacy/frameworks, lu le 30 décembre 2026) : ces messages sont donc tenus pour gardés hors du Québec.

## 2. Les renseignements

| Renseignement | Où | Sensibilité |
|---|---|---|
| Le courriel inscrit, sa langue (`fr` ou `en`), la version du texte de consentement accepté, l'instant de l'inscription | Base PostgreSQL, table `WaitlistSignups` | Faible : un courriel seul, sans nom, ni adresse IP, ni témoin, ni donnée financière ; le foyer décrit au simulateur n'y est jamais joint |
| L'adresse IP, l'heure, la méthode, le chemin et le navigateur de chaque requête | Journaux HTTP de Railway (`@srcIp`, `@clientUa`), pour l'API et le site | Faible : des données techniques, gardées 7 jours (plan Hobby) ou 30 jours (plan Pro) d'après la documentation de Railway, jamais croisées avec la liste |
| Le nom de chaque requête de l'application, sa durée et son issue | Journaux de l'API | Aucun renseignement personnel : `LoggingBehavior` ne journalise jamais le contenu d'une requête, ni le message d'une exception |
| Le contenu d'un courriel écrit à `vie-privee@` (une demande d'accès, de retrait, une plainte) | Cloudflare, en transit, puis la boîte Gmail du mainteneur | Variable : ce que la personne choisit d'écrire |

Aucun renseignement sur un mineur n'est demandé ; rien ne sert à profiler, localiser ou identifier une personne (art. 8.1 : aucune technologie de ce genre).

## 3. Le cycle de vie

- **Collecte** : le formulaire de la page d'accueil, une case de consentement jamais cochée d'avance, le texte versionné (`GET /waitlist/consent`). Une adresse déjà inscrite reçoit la même réponse qu'une nouvelle, et la première inscription ne change pas.
- **Utilisation** : un seul envoi, l'annonce du rapport, dans la langue choisie. Aucun envoi avant, aucun mécanisme d'envoi n'existe encore dans le code.
- **Communication** : à personne ; Railway héberge la base, sans y accéder pour son propre compte.
- **Conservation et destruction** : jusqu'à l'annonce, puis la liste est supprimée ; plus tôt sur retrait du consentement ; la liste entière si le rapport ne voit pas le jour.
- **Accès** : le mainteneur seul, par le compte Railway et la chaîne de connexion de la base, gardée dans les variables secrètes de Railway, jamais dans le dépôt.

## 4. Le prestataire et le pays

**Railway Corp.** héberge l'API, le site et la base (projet `canada`, région `us-east4`, en Virginie). Ce que disent ses documents, lus le 2 décembre 2026 :

- Un avenant sur le traitement des données (DPA, https://railway.com/legal/dpa) complète ses conditions. Il **n'est pas automatique** : le client le remplit et le signe par DocuSign (section 14, relue le 30 décembre 2026). Il mentionne les lois des États américains et les transferts hors de l'Europe ; il ne nomme pas le Québec.
- Le chiffrement : « Data in transit is end-to-end encrypted using the WireGuard protocol » et « Databases are encrypted at rest » (DPA, annexe C). Ses infrastructures tournent sur Google Cloud Platform (même annexe).
- Railway est responsable pour son propre compte des données de compte et d'usage, dont les journaux d'activité (section 13).
- Les journaux sont gardés 3 jours (gratuit), 7 jours (Trial, Hobby), 30 jours (Pro), jusqu'à 90 jours (Enterprise) (https://docs.railway.com/reference/logging).

**Cloudflare** tient le DNS (sans mandataire : il ne voit pas le trafic du site) et le routage du courriel de `vie-privee@`.

**Google** (Gmail) garde les messages reçus à `vie-privee@`, écrits par les personnes elles-mêmes. La liste d'attente n'y passe jamais.

**Le régime juridique des États-Unis** : pas de loi fédérale générale de protection des renseignements personnels ; les autorités américaines peuvent, à certaines conditions, exiger l'accès aux données d'un fournisseur américain (FISA, art. 702 ; CLOUD Act), y compris hors des États-Unis. C'est le risque propre à la communication, que le chiffrement par le fournisseur ne supprime pas.

## 5. Les risques

| Risque | Probabilité | Gravité | Ce qui le réduit |
|---|---|---|---|
| Accès non autorisé à la base (fuite, compte volé) | Faible | Faible à moyenne : une liste de courriels, utilisable pour du pourriel ou de l'hameçonnage | TLS entre l'API et la base (`SSL Mode=Require`, jamais `Prefer`), chiffrement au repos, mot de passe et rôle propres à la base, secrets hors du dépôt, accès du mainteneur seul ; double authentification des comptes (section 7) |
| Accès d'une autorité américaine | Très faible | Faible : un courriel et une langue, rien de plus | La minimisation : rien d'autre n'est gardé, et rien n'est joint au simulateur |
| Garde plus longue que nécessaire | Faible | Faible | La règle de destruction (section 3), écrite dans la politique |
| Journaux qui révèlent une inscription | Très faible | Faible | L'API ne journalise jamais le contenu d'une requête ; les journaux HTTP ne voient que le chemin `/waitlist`, sans le courriel, et s'effacent seuls |
| Usage à une autre fin | Très faible | Moyenne | Aucun mécanisme d'envoi ni d'export ; une autre fin demanderait un nouveau consentement (politique) |

## 6. Conclusion

Les renseignements sont peu nombreux et peu sensibles, recueillis avec un consentement explicite et versionné, chiffrés en transit et au repos, gardés le temps d'une seule annonce et accessibles au mainteneur seul. Le risque propre aux États-Unis, l'accès des autorités, ne porte que sur des courriels et une langue. **La protection est adéquate**, à la condition des mesures de la section 7, dont l'entente écrite que l'art. 17 exige.

## 7. Les mesures à prendre avant la première inscription réelle

1. **Fait. Signer le DPA de Railway** (https://railway.com/legal/dpa, DocuSign) et en garder une copie, hors du dépôt : c'est l'entente écrite de l'art. 17. Signé par le mainteneur le 30 décembre 2026.
2. **La double authentification** sur les comptes Railway, GitHub, Cloudflare et la boîte du mainteneur. Railway, GitHub et Cloudflare : fait, confirmé par le mainteneur le 30 décembre 2026. Le reste se suit avec le registre, hors du dépôt.
3. **Fait. Un registre des incidents de confidentialité** (art. 3.8), tenu par le mainteneur hors du dépôt, même vide : la politique l'annonce. Créé le 30 décembre 2026, sans incident.
4. **Fait. Compléter la section 1** : le fournisseur de la boîte du mainteneur, et s'il garde les messages hors du Québec (Gmail, oui).
5. **Ensuite, refaire cette évaluation** si quelque chose change : un autre hébergeur ou une autre région, un renseignement de plus, un envoi de courriels (un service d'envoi serait une communication de plus), ou la fin de la liste.

## 8. Approbation

Évaluation approuvée par Vincent Augerot, personne responsable de la protection des renseignements personnels, le **30 décembre 2026**. Sa conclusion (section 6) vaut à la condition des mesures de la section 7, dont le DPA de Railway, signé le même jour.

## 9. Mise à jour du 1er janvier 2027 : la mesure d'audience

*Écrite par un agent à la demande du mainteneur, qui a décidé la mesure et sa mise en ligne le même jour. Elle répond au point 5 de la section 7 : un renseignement de plus est recueilli. Les sections 1 à 8 restent celles du 30 décembre 2026 : là où elles disent que rien d'autre n'est recueilli, celle-ci les complète.*

**Le projet.** Compter les visites du site, pour savoir combien de personnes viennent, d'où, et quelles pages elles lisent. L'outil est SideHub, du même éditeur, hébergé chez Railway.

**Les renseignements.**

| Renseignement | Où | Sensibilité |
|---|---|---|
| Pour chaque page vue : le moment, l'adresse de la page sans ce qui suit le « ? » (donc sans le foyer décrit), le nom du site de provenance, le type d'appareil, de système et de navigateur | Base de la mesure d'audience de SideHub | Faible : sans nom, courriel ni témoin |
| Le pays, la région et la ville approximative, déduits de l'adresse IP | La même base | Faible à moyenne : un lieu approximatif, celui du fournisseur d'accès, relié à aucun nom |
| Une empreinte du visiteur, calculée avec son adresse IP et son navigateur, renouvelée chaque jour | La même base | Faible : elle compte une personne une fois par jour et ne la reconnaît pas le lendemain |
| L'adresse IP | Lue à l'arrivée, jamais écrite dans la base de la mesure ni dans les journaux de sa passerelle ; elle peut figurer dans les journaux HTTP de Railway, comme pour le site (section 2) | Faible |

**La communication hors du Québec.** Les serveurs et la base de la mesure sont chez Railway aux Pays-Bas (`europe-west4`), dans le même compte que le reste du projet : le DPA signé le 30 décembre 2026 est celui de ce compte. Les Pays-Bas appliquent le Règlement général sur la protection des données. Railway reste une entreprise américaine : ce que dit la section 4 du régime des États-Unis vaut aussi ici.

**Le cycle de vie.** Le script nettoie l'adresse dans le navigateur avant l'envoi et n'écrit rien dans le navigateur. Les chiffres ne sont jamais reliés à la liste d'attente ni vendus. Ils sont lus par le mainteneur et les membres de son espace SideHub, et gardés tant que le site est mesuré ; retirer le site de SideHub les efface.

**Les risques.**

| Risque | Probabilité | Gravité | Ce qui le réduit |
|---|---|---|---|
| Reconnaître une personne par le croisement de la ville, de l'appareil et des pages | Faible | Faible | Ni nom ni identifiant durable, une empreinte renouvelée chaque jour, aucun lien avec la liste d'attente |
| Le foyer décrit part avec l'adresse de la page | Très faible | Moyenne | L'adresse est coupée au « ? » dans le navigateur |
| Accès non autorisé à la base | Faible | Faible | Base sur le réseau privé de Railway, double authentification des comptes |

**À trancher par le mainteneur.**

1. **La région et la ville.** L'article 8.1 de la Loi demande d'informer la personne, et des moyens d'activer la fonction, quand une technologie permet de la localiser. La lecture proposée ici est qu'une ville approximative, comptée en totaux et sans identité, n'en est pas une, et la politique de confidentialité l'annonce. Cette lecture n'a pas été vérifiée par un juriste. Ne plus enregistrer que le pays lèverait la question.
2. **La durée.** Aucune limite n'est fixée à ce jour, hors du retrait du site.

**Conclusion proposée.** Les renseignements ajoutés sont peu sensibles et ne désignent personne. La protection est adéquate, sous réserve des deux points ci-dessus.

**Approbation.** Pas encore donnée : elle sera datée ici après la relecture de Vincent Augerot.
