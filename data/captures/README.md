# Les captures

*English follows.*

Chaque dossier de `data/captures/` est une copie d'une page ou d'un document publié par un tiers : un ministère, une ville, un organisme, un calculateur. Il a été pris à la date de `capturedAt` de son `meta.json`, à l'adresse de `requestedUrl` (ou de `finalUrl`, après redirection), par l'outil `tools/capture` ou, quand `acquisition` le dit, téléchargé par le mainteneur. Il ne sert qu'à une chose : permettre à chacun de vérifier qu'une valeur citée par le site (`data/sources.json`, les cas de référence, `data/beyond-money/`) se trouve bien dans sa source, telle qu'elle était publiée ce jour-là.

**Ces copies ne sont pas à nous.** Aucune licence du dépôt ne les couvre, ni la licence MIT du code (`LICENSE`) ni la licence CC BY 4.0 de nos données (`LICENSE-DATA`) : elles restent sous les droits et les conditions de leurs éditeurs. Les conditions de chaque éditeur, lues le 2 décembre 2026, sont relevées dans [`docs/research/depot-public.md`](../../docs/research/depot-public.md), section 3.

**Ce ne sont pas des versions officielles.** Les textes publiés par leurs éditeurs ont préséance, et une page a pu changer depuis sa capture. Ottawa vs Gatineau n'est affilié à aucun de ces éditeurs, et aucun n'approuve le site.

**Les mentions que demandent les éditeurs qui permettent la reproduction :**

- Gouvernement du Canada (canada.ca) : reproduction de la version disponible à l'adresse de `finalUrl` de chaque capture ;
- Gouvernement de l'Ontario (ontario.ca) : © Imprimeur du Roi pour l'Ontario, 2026 ;
- Statistique Canada : adapté de Statistique Canada, du tableau ou du produit nommé par l'adresse de chaque capture, à sa date de référence. Cela ne constitue pas une approbation de ce produit par Statistique Canada ;
- SAAQ : la source de chaque capture est l'adresse de son `meta.json` ;
- TaxTips.ca (https://www.taxtips.ca) : les résultats de son calculateur d'impôt, source TaxTips.ca, reproduits avec sa permission écrite du 2 décembre 2026.

**Retrait.** Un éditeur qui ne veut pas qu'une de ses pages reste ici peut le demander dans une issue du dépôt (https://github.com/vincentaugerot/ottawavsgatineau/issues) : la capture est retirée, et la valeur qui la citait est capturée ailleurs ou retirée du site.

Le 2 décembre 2026, avant la publication du dépôt, onze captures de sites privés dont les conditions interdisent la reproduction, et qu'aucune donnée ne citait (Centris, Zumper, la Chambre immobilière d'Ottawa, l'APCIQ, Protégez-Vous), ont été retirées du dépôt et de son historique (décision du mainteneur, complément de D4 du 2 décembre 2026 dans [`docs/architecture.md`](../../docs/architecture.md)).

---

# The captures

Each folder of `data/captures/` is a copy of a page or a document published by a third party: a ministry, a city, an agency, a calculator. It was taken on the date of `capturedAt` in its `meta.json`, at the address of `requestedUrl` (or `finalUrl`, after a redirect), by the tool `tools/capture` or, when `acquisition` says so, downloaded by the maintainer. Its only purpose is to let anyone check that a value the site cites (`data/sources.json`, the reference cases, `data/beyond-money/`) is in its source, as it was published that day.

**These copies are not ours.** No licence of this repository covers them, neither the MIT License of the code (`LICENSE`) nor the CC BY 4.0 licence of our data (`LICENSE-DATA`): they stay under the rights and terms of their publishers. The terms of each publisher, read on December 2, 2026, are listed in [`docs/research/depot-public.md`](../../docs/research/depot-public.md), section 3 (in French).

**They are not official versions.** The texts published by their publishers prevail, and a page may have changed since its capture. Ottawa vs Gatineau is affiliated with none of these publishers, and none endorses the site.

**The notices that the publishers who allow reproduction ask for:**

- Government of Canada (canada.ca): reproduction of the version available at the address of `finalUrl` of each capture;
- Government of Ontario (ontario.ca): © King's Printer for Ontario, 2026;
- Statistics Canada: adapted from Statistics Canada, the table or product named by the address of each capture, at its reference date. This does not constitute an endorsement by Statistics Canada of this product;
- SAAQ: the source of each capture is the address in its `meta.json`;
- TaxTips.ca (https://www.taxtips.ca): the results of its tax calculator, source TaxTips.ca, reproduced with its written permission of December 2, 2026.

**Removal.** A publisher who does not want one of its pages to stay here can ask for it in an issue of the repository (https://github.com/vincentaugerot/ottawavsgatineau/issues): the capture is removed, and the value that cited it is captured elsewhere or removed from the site.

On December 2, 2026, before the repository went public, eleven captures of private sites whose terms forbid reproduction, and which no data cited (Centris, Zumper, the Ottawa Real Estate Board, the APCIQ, Protégez-Vous), were removed from the repository and its history (decision of the maintainer, complement of D4 of December 2, 2026 in [`docs/architecture.md`](../../docs/architecture.md)).
