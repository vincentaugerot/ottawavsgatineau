# Cas de référence 2026 : couple avec trois enfants à Ottawa, 85 000 $ et 55 000 $, trois enfants de 2, 7 et 9 ans, le plus jeune en garde subventionnée, logement de trois chambres et plus à la moyenne de la ville, chauffage non compris, deux autos

Feuille de calcul du cas `ottawa-transport-family-three-children-85000-55000`, écrite à la main avant le code (`docs/architecture.md`, D5). Ses valeurs attendues sont dans [`data/reference-cases/2026/ottawa-transport-family-three-children-85000-55000.json`](../../../data/reference-cases/2026/ottawa-transport-family-three-children-85000-55000.json), statut `captured` (relevées par un agent, à contre-vérifier par le mainteneur). Le format des cas, les lignes du transport et les identifiants de ligne sont dans [`data/reference-cases/README.md`](../../../data/reference-cases/README.md). Tâche 5.28 de `docs/product/roadmap.md`, sur la décision du mainteneur du 2026-12-04 et le foyer des tâches 2.13, 3.4 et 3.13.

## Foyer

Couple d'Ottawa, mariés ou conjoints de fait qui vivent ensemble toute l'année (ni l'un ni l'autre ne vit seul), deux adultes de moins de 65 ans, locataires d'un logement de trois chambres et plus à la moyenne de la ville d'Ottawa (« Ottawa (CV) » de la SCHL), au loyer de 2 078 $ par mois, chauffage non compris, chauffé au gaz naturel d'Enbridge Gas (locaux et eau) ; adulte 1 : un revenu d'emploi de 85 000,00 $ d'un employeur de l'Ontario, lieu de travail à Ottawa toute l'année ; adulte 2 : un revenu d'emploi de 55 000,00 $ d'un employeur de l'Ontario, lieu de travail à Ottawa toute l'année ; trois enfants de 2, 7 et 9 ans au 31 décembre, sans revenu ; l'enfant de 2 ans gardé cinq jours par semaine toute l'année dans un programme agréé inscrit au système pancanadien d'apprentissage et de garde des jeunes enfants, au tarif plafonné de 22 $ par jour ; les enfants de 7 et 9 ans à l'école, sans frais de garde ; deux autos à essence, l'une de 15 000 km et l'autre de 8 000 km par an, chacune conduite par un adulte titulaire de son permis de conduire, sans point d'inaptitude ; aucun adulte en transport en commun ; aucune autre déduction ni aucun autre crédit.

Foyer type de la tâche 5.28 (décision du mainteneur du 2026-12-04, `couple-trois-enfants`) : le couple de [`ottawa-transport-family-85000-55000`](ottawa-transport-family-85000-55000.md) (`famille-garderie`) avec trois enfants, de 2, 7 et 9 ans, le plus jeune gardé dans les mêmes conditions, les deux autres à l'école, dans le même logement et avec les deux mêmes autos. Ce cas reprend ligne à ligne, avec leurs formulaires et leurs calculs, les cotisations des deux adultes et l'impôt de l'adulte 1 (seuls changent, sans changer de montant, le texte du montant pour époux ou conjoint de fait, qui lit le revenu net de l'adulte 2, celui de la réduction d'impôt de l'Ontario, qui compte les enfants, et le revenu familial du CIPFR) de `ottawa-transport-family-85000-55000`, et ses lignes du logement, des taxes de vente et des autos : le panier ne lit que le revenu d'emploi des adultes et le type de ménage, un couple avec enfants, quel que soit leur nombre. Il refait les lignes que les enfants changent : la déduction pour frais de garde de l'adulte 2, sur les frais du seul enfant gardé (5 742,00 $ au lieu de 5 742,00 $), et l'impôt fédéral et de lOntario qui en découlent, la garde et les prestations, chacune avec son calcul ci-dessous. Chaque ligne est aussi celle que `GET /comparisons` donne au même foyer, au cent (`?year=2026&income=85000&secondIncome=55000&child=2,5&child=7&child=9&bedrooms=three-bedrooms-or-more&heatingIncluded=false&car=15000&car=8000`). Ses relevés d'oracle sont pris sur ce cas, par les parcours de TaxTips.ca et du calculateur de prestations de l'ARC, le 2026-12-04.

*Sections reprises de la feuille de [`ottawa-transport-family-85000-55000`](ottawa-transport-family-85000-55000.md), les lignes refaites à leur place, sous les captures prises sur ce cas.*

## Formulaires et données

Les formulaires de 2026 ne sont pas encore publiés : chaque ligne suit le formulaire de 2025, le plus récent, avec les valeurs de 2026 de `data/`, comme les cas sans enfant. Les numéros de ligne à cinq chiffres sont ceux de la T1 ; une ligne sans ce numéro est celle de la numérotation interne du formulaire.

| Formulaire | Source (`data/sources.json`) | Capture |
|---|---|---|
| Déclaration de revenus et de prestations T1 2025 (5006-R), pour les résidents de l’Ontario | `cra-t1-ontario-2025` | `2026-11-24-cra-t1-ontario-2025` |
| Annexe 8, Cotisations et paiement en trop au Régime de pensions du Canada, T1-2025 (5000-S8) | `cra-t1-annexe-8-2025` | `2026-11-24-cra-t1-annexe-8-2025` |
| Feuille de travail fédérale 2025 (5000-D1) | `cra-t1-feuille-travail-federale-2025` | `2026-11-24-cra-t1-feuille-travail-federale-2025` |
| Formulaire ON428, Impôt de l’Ontario, 2025 (5006-C) | `cra-on428-2025` | `2026-11-24-cra-on428-2025` |
| Annexe ON428-A, Crédit d’impôt pour les personnes et les familles à faible revenu (CIPFR), 2025 (5006-A) | `cra-on428-a-2025` | `2026-11-24-cra-on428-a-2025` |
| Annexe 5, Montants pour époux ou conjoint de fait et les personnes à charge, T1-2025 (5000-S5) | `cra-t1-annexe-5-2025` | `2026-11-25-cra-t1-annexe-5-2025` |
| Annexe 2, Montants fédéraux transférés de votre époux ou conjoint de fait, T1-2025 (5000-S2) | `cra-t1-annexe-2-2025` | `2026-11-25-cra-t1-annexe-2-2025` |
| Annexe ON(S2), Montants provinciaux transférés de votre époux ou conjoint de fait, 2025 (5006-S2) | `cra-on-s2-2025` | `2026-11-25-cra-on-s2-2025` |
| T1-2025 Annexe 6, Allocation canadienne pour les travailleurs (5000-S6) | `cra-t1-annexe-6-2025` | `2026-11-25-cra-t1-annexe-6-2025` |
| Crédit d’impôt de l’Ontario pour les coûts d’énergie et les impôts fonciers (CIOCEIF) pour 2026 : Feuille de calcul pour personnes mariées ou conjoints de fait qui ont ou n’ont pas d’enfants | `cra-cioceif-feuille-couples-2026` | `2026-11-25-cra-cioceif-feuille-couples-2026` |
| T778, Déduction pour frais de garde d'enfants pour 2025 | `cra-t778-2025` | `2026-11-25-cra-t778-2025` |
| Annexe ON479-A, Crédit d'impôt de l'Ontario pour l'accès aux services de garde d'enfants et l'allègement des dépenses (ASGE), 2025 (5006-TCA) | `cra-on479-a-2025` | `2026-11-25-cra-on479-a-2025` |

Les données : `data/2026/federal/benefits.json` (préfixe `federal-benefits`), `data/2026/federal/childcare.json` (préfixe `federal-childcare`), `data/2026/federal/income-tax.json` (préfixe `federal`), `data/2026/federal/payroll.json` (préfixe `payroll`), `data/2026/ontario/benefits.json` (préfixe `ontario-benefits`), `data/2026/ontario/childcare.json` (préfixe `ontario-childcare`), `data/2026/ontario/income-tax.json` (préfixe `ontario`). La colonne « Données » de chaque tableau donne le chemin JSON des valeurs que la ligne utilise, dans le fichier que son préfixe nomme.

## Règles d'arrondi

Celles des cas sans enfant (la feuille de [`ottawa-single-55000`](ottawa-single-55000.md), section « Règle d'arrondi ») : des montants en dollars et en cents, un produit de plus de deux décimales arrondi au cent, la moitié vers le haut, et l'impôt sur le revenu imposable par colonne. Chaque adulte se calcule sur sa propre déclaration ; le couple n'arrondit rien de plus, ses totaux sont des sommes. Les frais de garde d'une place sont son tarif journalier multiplié par ses jours de l'année, au cent.

## Hypothèses et points d'interprétation

- **Les hypothèses des couples sans enfant.** Chaque adulte se calcule sur sa propre déclaration, comme un adulte d'un couple de son côté, et en reprend les hypothèses et les points d'interprétation (la feuille de [`ottawa-couple-55000-55000`](ottawa-couple-55000-55000.md) : un seul montant pour époux ou conjoint de fait, demandé par l'adulte 1, les montants transférés du conjoint, le CIPFR d'un couple), sauf ce que les enfants changent ci-dessous.
- **Les enfants.** Trois enfants de 2, 7 et 9 ans au 31 décembre 2026, sans revenu, qui vivent toute l'année avec les deux adultes, sans déficience ni garde partagée. L'enfant de 2 ans est gardé ; ceux de 7 et 9 ans vont à l'école, sans frais de garde (aucune garde avant ou après l'école dans ce cas). L'âge du 31 décembre décide des plafonds de la garde (moins de 7 ans à la fin de l'année pour la T778) et des montants des prestations ; aucun enfant ne change de tranche d'âge des prestations de juillet 2026 à juin 2027 (l'enfant de 7 ans a ses 6 ans dès 2025, et l'ACE le compte de 6 à 17 ans toute la période).
- **La place à 22 $ par jour.** Un programme agréé du système pancanadien facture au plus 22 $ par jour pour un enfant jusqu'au dernier jour du mois de ses six ans (`ontario-childcare $.cwelccBaseFee.dailyMaximum`, Règlement de l'Ontario 137/15, art. 77.2 (2), tâche 2.9). Le nombre de jours facturés n'est fixé par aucun texte : hypothèse de la tâche 2.13, cinq jours par semaine toute l'année, sans semaine de fermeture, les 261 jours de semaine de 2026.
- **Déduction pour frais de garde** (T778, ligne 21400, capture `2026-11-25-cra-t778-2025`) : « la personne ayant le revenu net le moins élevé (y compris un revenu nul) doit remplir ce formulaire » (T778, page 1) : l'adulte 2. Elle est la moins élevée des frais payés (ligne 5), de 8 000 $ par enfant de moins de 7 ans à la fin de l'année (ligne 4, `federal-childcare $.childcareExpenseDeduction.annualLimitUnder7`) et des deux tiers de son revenu gagné (ligne 6, `$.childcareExpenseDeduction.earnedIncomeLimit`) : 5 742,00 $. Elle vaut pour une place subventionnée aussi (tâche 2.9) et baisse le revenu net, donc l'impôt fédéral, la contribution-santé de l'Ontario (sur le revenu imposable), le CIPFR (sur le revenu net rajusté) et les prestations.
- **Réduction d'impôt de l'Ontario** (ON428, lignes 74 à 80, capture `2026-11-24-cra-on428-2025`) : 554 $ par enfant à charge de moins de 19 ans (ligne 75, « nés en 2007 ou après » sur l'ON428 de 2025, `ontario $.taxReduction.dependantChildAmount`, au lieu des 544 $ imprimés sur l'ON428 de 2025), ajoutés aux 300 $ de base avant le facteur 2 (ligne 78), au plus l'impôt de la ligne 73 ; « seule la personne ayant le revenu net le plus élevé peut demander les montants aux lignes 75 et 76 » (ON428, ligne 74) : l'adulte 1, qui les demande ; l'adulte 2 garde la réduction de base.
- **Crédit de l'Ontario pour l'accès aux services de garde d'enfants et l'allègement des dépenses** (ASGE, ou CARE ; ON479-A, capture `2026-11-25-cra-on479-a-2025`) : le taux du barème selon le revenu familial rajusté, les revenus nets des deux conjoints plus la déduction de la ligne 21400 (lignes 1 à 5), multiplié par la déduction (lignes 6 à 8) ; dans chaque tranche, le taux baisse de 2 points par palier entamé au-delà de son plancher (`ontario-childcare $.childcareTaxCredit.rates`). Il entre dans le poste « Garde des enfants » (décision du mainteneur, tâche 2.9), hors des impôts : TaxTips.ca le retranche de son total d'impôts, et ses comparaisons le retranchent aussi.
- **CIPFR et contribution-santé** : les enfants n'y changent rien (tâche 2.9) ; seule la déduction pour frais de garde les baisse.

## Adulte 1 : cotisations

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `adult-1.cpp.contributory-earnings` | Gains soumis aux cotisations de base et aux premières cotisations supplémentaires au RPC | Annexe 8, partie 3, ligne 7 | le moins élevé de 85 000,00 $ et 74 600,00 $, moins 3 500,00 $ = 71 100,00 $ | `payroll $.cpp.maximumPensionableEarnings`, `payroll $.cpp.basicExemption` | 71 100,00 $ |
| `adult-1.cpp.second-contributory-earnings` | Gains soumis aux deuxièmes cotisations supplémentaires au RPC | Annexe 8, partie 3, ligne 4 | le moins élevé de 85 000,00 $ et 85 000,00 $, moins 74 600,00 $, jamais négatif = 10 400,00 $ | `payroll $.cpp.additionalMaximumPensionableEarnings`, `payroll $.cpp.maximumPensionableEarnings` | 10 400,00 $ |
| `adult-1.cpp.base` | Cotisation de base au RPC | Annexe 8, partie 3, ligne 11 | 71 100,00 $ × 0,0495 = 3 519,45 $ | `payroll $.cpp.baseRate` | 3 519,45 $ |
| `adult-1.cpp.first-enhancement` | Première cotisation supplémentaire au RPC | Annexe 8, partie 3, ligne 12 | 71 100,00 $ × 0,01 = 711,00 $ | `payroll $.cpp.firstEnhancementRate` | 711,00 $ |
| `adult-1.cpp.second-enhancement` | Deuxième cotisation supplémentaire au RPC | Annexe 8, partie 3, ligne 22 | 10 400,00 $ × 0,04 = 416,00 $ | `payroll $.cpp.secondEnhancementRate` | 416,00 $ |
| `adult-1.ei.insurable-earnings` | Rémunération assurable | T1, 31200 (case 24 du T4) | le moins élevé de 85 000,00 $ et 68 900,00 $ = 68 900,00 $ | `payroll $.ei.maximumInsurableEarnings` | 68 900,00 $ |
| `adult-1.ei.premium` | Cotisation de l'employé à l'assurance-emploi | T1, 31200 (case 18 du T4) | 68 900,00 $ × 0,0163 = 1 123,07 $ | `payroll $.ei.employeeRate` | 1 123,07 $ |

## Adulte 1 : impôt fédéral

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `adult-1.federal.employment-income` | Revenus d'emploi | T1, 10100 | revenu d'emploi brut, case 14 du T4 : 85 000,00 $ | aucune : lignes précédentes | 85 000,00 $ |
| `adult-1.federal.cpp-enhanced-deduction` | Déduction pour les cotisations bonifiées au RPC | T1, 22215 | `cpp.first-enhancement` 711,00 $ + `cpp.second-enhancement` 416,00 $ = 1 127,00 $ | `payroll $.cpp.taxTreatment.deductionRate`, `payroll $.cpp.taxTreatment.secondEnhancementDeductedShare` | 1 127,00 $ |
| `adult-1.federal.net-income` | Revenu net | T1, 23600 | 85 000,00 $ − 1 127,00 $ = 83 873,00 $ (aucune autre déduction) | aucune : lignes précédentes | 83 873,00 $ |
| `adult-1.federal.taxable-income` | Revenu imposable | T1, 26000 | ligne 23600, aucune déduction de l'étape 4 : 83 873,00 $ | aucune : lignes précédentes | 83 873,00 $ |
| `adult-1.federal.tax-on-taxable-income` | Impôt fédéral sur le revenu imposable | T1, étape 5, partie A, ligne 76 (puis 40400) | colonne 2 : constante 8 193,22 $ (impôt des tranches inférieures, 58523 × 0,14 = 8193,22, au cent) + (83 873,00 $ − 58 523,00 $) × 0,205 = 5196,75, arrondi à 5 196,75 $ ; total 13 389,97 $ | `federal $.brackets[0].rate`, `federal $.brackets[0].upTo`, `federal $.brackets[1].rate`, `federal $.brackets[1].upTo` | 13 389,97 $ |
| `adult-1.federal.basic-personal-amount` | Montant personnel de base | T1, 30000 | ligne 23600 (83 873,00 $) de 181 440,00 $ ou moins : maximum 16 452,00 $ | `federal $.basicPersonalAmount.maximum`, `federal $.basicPersonalAmount.minimum`, `federal $.basicPersonalAmount.reductionStartsAbove`, `federal $.basicPersonalAmount.reductionEndsAt` | 16 452,00 $ |
| `adult-1.federal.spouse-amount` | Montant pour époux ou conjoint de fait | Annexe 5, lignes 1 à 5 (puis T1, 30300) | annexe 5, lignes 1 à 5 : 16 452,00 $ (ligne 30000 du demandeur) − revenu net du conjoint 48 743,00 $, jamais négatif = 0,00 $ | `federal $.spouseAmount.maximum`, `federal $.spouseAmount.minimum`, `federal $.basicPersonalAmount.reductionStartsAbove`, `federal $.basicPersonalAmount.reductionEndsAt` | 0,00 $ |
| `adult-1.federal.cpp-base-amount` | Cotisations de base au RPC pour les revenus d'emploi | T1, 30800 | cotisation de base requise : `cpp.base` = 3 519,45 $ | `payroll $.cpp.taxTreatment.creditRate` | 3 519,45 $ |
| `adult-1.federal.ei-premium-amount` | Cotisations à l'assurance-emploi | T1, 31200 | case 18 du T4 : `ei.premium` = 1 123,07 $ | aucune : lignes précédentes | 1 123,07 $ |
| `adult-1.federal.canada-employment-amount` | Montant canadien pour emploi | T1, 31260 | le moins élevé de 1 501,00 $ et de la ligne 10100 (85 000,00 $) = 1 501,00 $ | `federal $.canadaEmploymentAmount` | 1 501,00 $ |
| `adult-1.federal.spouse-transfer` | Montants transférés de l'époux ou conjoint de fait | Annexe 2, lignes 1 à 13 (puis T1, 32600) | annexe 2 : aucun montant transférable du conjoint = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-1.federal.credit-amounts` | Total des montants des crédits non remboursables | T1, 33500 | 16 452,00 $ + 0,00 $ + 3 519,45 $ + 1 123,07 $ + 1 501,00 $ + 0,00 $ = 22 595,52 $ | aucune : lignes précédentes | 22 595,52 $ |
| `adult-1.federal.non-refundable-credits` | Crédits d'impôt non remboursables fédéraux | T1, 33800 (puis 35000) | 22 595,52 $ × 0,14 = 3163,3728, arrondi à 3 163,37 $ | `federal $.nonRefundableCreditRate` | 3 163,37 $ |
| `adult-1.federal.basic-tax` | Impôt fédéral de base | T1, 42900 | 13 389,97 $ − 3 163,37 $, jamais négatif = 10 226,60 $ | aucune : lignes précédentes | 10 226,60 $ |
| `adult-1.federal.net-tax` | Impôt fédéral net | T1, 42000 | aucun crédit des lignes 40500 à 41800 : 10 226,60 $ | aucune : lignes précédentes | 10 226,60 $ |

## Adulte 1 : impôt de l'Ontario

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `adult-1.ontario.tax-on-taxable-income` | Impôt de l'Ontario sur le revenu imposable | ON428, partie A, ligne 8 (puis 51) | colonne 2 : constante 2 721,50 $ (impôt des tranches inférieures, 53891 × 0,0505 = 2721,4955, au cent) + (83 873,00 $ − 53 891,00 $) × 0,0915 = 2743,353, arrondi à 2 743,35 $ ; total 5 464,85 $ | `ontario $.brackets[0].rate`, `ontario $.brackets[0].upTo`, `ontario $.brackets[1].rate`, `ontario $.brackets[1].upTo` | 5 464,85 $ |
| `adult-1.ontario.basic-personal-amount` | Montant personnel de base de l'Ontario | ON428, 58040 (ligne 9) | montant de 2026 : 12 989,00 $ | `ontario $.basicPersonalAmount` | 12 989,00 $ |
| `adult-1.ontario.spouse-amount` | Montant pour époux ou conjoint de fait de l'Ontario | ON428, 58120 (lignes 11 à 13) | lignes 11 à 13 : 12 132,00 $ − revenu net du conjoint 48 743,00 $, jamais négatif, au plus 11 029,00 $ = 0,00 $ | `ontario $.spouseAmount.baseAmount`, `ontario $.spouseAmount.maximum` | 0,00 $ |
| `adult-1.ontario.cpp-base-amount` | Cotisations de base au RPC | ON428, 58240 (ligne 19) | ligne 30800 de la T1 : 3 519,45 $ | `payroll $.cpp.taxTreatment.creditRate` | 3 519,45 $ |
| `adult-1.ontario.ei-premium-amount` | Cotisations à l'assurance-emploi | ON428, 58300 (ligne 21) | ligne 31200 de la T1 : 1 123,07 $ | aucune : lignes précédentes | 1 123,07 $ |
| `adult-1.ontario.spouse-transfer` | Montants transférés de l'époux ou conjoint de fait de l'Ontario | Annexe ON(S2), lignes 1 à 11 (puis ON428, 58640, ligne 34) | annexe ON(S2) : aucun montant transférable du conjoint = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-1.ontario.credit-amounts` | Total des montants des crédits non remboursables de l'Ontario | ON428, 58800 (ligne 44) | 12 989,00 $ + 0,00 $ + 3 519,45 $ + 1 123,07 $ + 0,00 $ = 17 631,52 $ | aucune : lignes précédentes | 17 631,52 $ |
| `adult-1.ontario.non-refundable-credits` | Crédits d'impôt non remboursables de l'Ontario | ON428, 58840 (ligne 46), puis 61500 (ligne 50) | 17 631,52 $ × 0,0505 = 890,39176, arrondi à 890,39 $ | `ontario $.nonRefundableCreditRate` | 890,39 $ |
| `adult-1.ontario.basic-tax` | Impôt de l'Ontario après les crédits non remboursables | ON428, partie C, ligne 53 (puis 61, 62 et 65) | 5 464,85 $ − 890,39 $, jamais négatif = 4 574,46 $ | aucune : lignes précédentes | 4 574,46 $ |
| `adult-1.ontario.surtax` | Surtaxe de l'Ontario | ON428, partie C, lignes 66 à 68 | ligne 65 (4 574,46 $) de 5 818,00 $ ou moins : 0,00 $ | `ontario $.surtax[0].threshold`, `ontario $.surtax[0].rate`, `ontario $.surtax[1].threshold`, `ontario $.surtax[1].rate` | 0,00 $ |
| `adult-1.ontario.tax-before-reduction` | Impôt de l'Ontario avant la réduction | ON428, partie C, ligne 69 (puis 71 et 73) | 4 574,46 $ + 0,00 $ = 4 574,46 $ | aucune : lignes précédentes | 4 574,46 $ |
| `adult-1.ontario.tax-reduction` | Réduction de l'impôt de l'Ontario | ON428, partie C, lignes 74 à 80 | lignes 74 à 77 : 300,00 $ + 3 enfants à charge × 554,00 $ = 1 962,00 $ ; ligne 78 : × 2 = 3 924,00 $ ; ligne 80 : 3 924,00 $ − la ligne 73 (4 574,46 $), jamais négatif = 0,00 $ | `ontario $.taxReduction.basicAmount`, `ontario $.taxReduction.multiplier`, `ontario $.taxReduction.dependantChildAmount` | 0,00 $ |
| `adult-1.ontario.tax-after-reduction` | Impôt de l'Ontario après la réduction | ON428, partie C, ligne 81 (puis 83 et 84) | 4 574,46 $ − 0,00 $ = 4 574,46 $ | aucune : lignes précédentes | 4 574,46 $ |
| `adult-1.ontario.lift.maximum` | Crédit maximal admissible (CIPFR) | ON428-A, ligne 5 (puis 29) | lignes 1 à 5 : 85 000,00 $ × 0,0505 = 4 292,50 $, maximum 875,00 $ : 875,00 $ | `ontario $.lowIncomeTaxCredit.maximum`, `ontario $.lowIncomeTaxCredit.employmentIncomeRate` | 875,00 $ |
| `adult-1.ontario.lift.adjusted-net-income` | Revenu net rajusté (CIPFR) | ON428-A, ligne 13 (puis 30 et 33) | ligne 23600 (83 873,00 $), lignes 7, 8, 10 et 11 nulles : 83 873,00 $ | aucune : lignes précédentes | 83 873,00 $ |
| `adult-1.ontario.lift.family-adjusted-net-income` | Revenu net familial rajusté (CIPFR) | ON428-A, partie B, ligne 35 | ligne 35 : revenu net rajusté des deux conjoints = 132 616,00 $ | aucune : lignes précédentes | 132 616,00 $ |
| `adult-1.ontario.lift.reduction` | Réduction du crédit selon le revenu (CIPFR) | ON428-A, partie B, ligne 40 | ligne 40 : le plus élevé de (83 873,00 $ − 32 500,00 $, nul si négatif) × 0,05 = 2 568,65 $ et de (132 616,00 $ − 65 000,00 $, nul si négatif) × 0,05 = 3 380,80 $ : 3 380,80 $ | `ontario $.lowIncomeTaxCredit.individualThreshold`, `ontario $.lowIncomeTaxCredit.familyThreshold`, `ontario $.lowIncomeTaxCredit.reductionRate` | 3 380,80 $ |
| `adult-1.ontario.lift.credit` | Crédit d'impôt pour les personnes et les familles à faible revenu | ON428-A, partie B, ligne 41 (puis ON428, 62140, ligne 85) | 875,00 $ − 3 380,80 $, jamais négatif = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-1.ontario.tax-after-lift` | Impôt de l'Ontario après le CIPFR | ON428, partie C, ligne 86 (puis 88) | 4 574,46 $ − 0,00 $, jamais négatif = 4 574,46 $ | aucune : lignes précédentes | 4 574,46 $ |
| `adult-1.ontario.health-premium` | Contribution-santé de l'Ontario | ON428, partie C, ligne 89 et sa grille | palier de plus de 72 000,00 $ : le moins élevé de 750,00 $ et de 600,00 $ + (83 873,00 $ − 72 000,00 $) × 0,25 = 3 568,25 $ : 750,00 $ | `ontario $.healthPremium[3].threshold`, `ontario $.healthPremium[3].base`, `ontario $.healthPremium[3].rate`, `ontario $.healthPremium[3].maximum` | 750,00 $ |
| `adult-1.ontario.tax` | Impôt de l'Ontario | ON428, partie C, ligne 90 (puis T1, 42800) | 4 574,46 $ + 750,00 $ = 5 324,46 $ | aucune : lignes précédentes | 5 324,46 $ |

## Adulte 1 : total

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `adult-1.total.contributions` | Cotisations retenues (RPC et AE) | aucun : somme propre au simulateur | `cpp.base` 3 519,45 $ + `cpp.first-enhancement` 711,00 $ + `cpp.second-enhancement` 416,00 $ + `ei.premium` 1 123,07 $ = 5 769,52 $ | aucune : lignes précédentes | 5 769,52 $ |
| `adult-1.total.income-tax` | Impôt fédéral net et impôt de l'Ontario | T1, 43500 | `federal.net-tax` 10 226,60 $ + `ontario.tax` 5 324,46 $ = 15 551,06 $ | aucune : lignes précédentes | 15 551,06 $ |
| `adult-1.total.taxes-and-contributions` | Impôts et cotisations | aucun : somme propre au simulateur | 5 769,52 $ + 15 551,06 $ = 21 320,58 $ | aucune : lignes précédentes | 21 320,58 $ |

## Adulte 2 : cotisations

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `adult-2.cpp.contributory-earnings` | Gains soumis aux cotisations de base et aux premières cotisations supplémentaires au RPC | Annexe 8, partie 3, ligne 7 | le moins élevé de 55 000,00 $ et 74 600,00 $, moins 3 500,00 $ = 51 500,00 $ | `payroll $.cpp.maximumPensionableEarnings`, `payroll $.cpp.basicExemption` | 51 500,00 $ |
| `adult-2.cpp.second-contributory-earnings` | Gains soumis aux deuxièmes cotisations supplémentaires au RPC | Annexe 8, partie 3, ligne 4 | le moins élevé de 55 000,00 $ et 85 000,00 $, moins 74 600,00 $, jamais négatif = 0,00 $ | `payroll $.cpp.additionalMaximumPensionableEarnings`, `payroll $.cpp.maximumPensionableEarnings` | 0,00 $ |
| `adult-2.cpp.base` | Cotisation de base au RPC | Annexe 8, partie 3, ligne 11 | 51 500,00 $ × 0,0495 = 2 549,25 $ | `payroll $.cpp.baseRate` | 2 549,25 $ |
| `adult-2.cpp.first-enhancement` | Première cotisation supplémentaire au RPC | Annexe 8, partie 3, ligne 12 | 51 500,00 $ × 0,01 = 515,00 $ | `payroll $.cpp.firstEnhancementRate` | 515,00 $ |
| `adult-2.cpp.second-enhancement` | Deuxième cotisation supplémentaire au RPC | Annexe 8, partie 3, ligne 22 | 0,00 $ × 0,04 = 0,00 $ | `payroll $.cpp.secondEnhancementRate` | 0,00 $ |
| `adult-2.ei.insurable-earnings` | Rémunération assurable | T1, 31200 (case 24 du T4) | le moins élevé de 55 000,00 $ et 68 900,00 $ = 55 000,00 $ | `payroll $.ei.maximumInsurableEarnings` | 55 000,00 $ |
| `adult-2.ei.premium` | Cotisation de l'employé à l'assurance-emploi | T1, 31200 (case 18 du T4) | 55 000,00 $ × 0,0163 = 896,50 $ | `payroll $.ei.employeeRate` | 896,50 $ |

## Adulte 2 : impôt fédéral

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `adult-2.federal.employment-income` | Revenus d'emploi | T1, 10100 | revenu d'emploi brut, case 14 du T4 : 55 000,00 $ | aucune : lignes précédentes | 55 000,00 $ |
| `adult-2.federal.childcare-expense-deduction` | Déduction pour frais de garde d'enfants (familles), demandée par l'adulte au revenu net le plus bas | T778, partie B, lignes 4 à 9 (puis T1, 21400) | le moins élevé de la ligne 4 (1 enfant de moins de 7 ans × 8 000,00 $ = 8 000,00 $, plus le plafond des enfants de 7 et 9 ans, qui n'ont pas de frais et ne changent pas la déduction), des frais payés de la ligne 5 (`childcare.fees`, 5 742,00 $) et des deux tiers du revenu gagné de la ligne 6 (55 000,00 $ × 2/3 = 36 666,67 $) ; ligne 8 nulle = 5 742,00 $ | `federal-childcare $.childcareExpenseDeduction.annualLimitUnder7`, `federal-childcare $.childcareExpenseDeduction.earnedIncomeLimit.numerator`, `federal-childcare $.childcareExpenseDeduction.earnedIncomeLimit.denominator` | 5 742,00 $ |
| `adult-2.federal.cpp-enhanced-deduction` | Déduction pour les cotisations bonifiées au RPC | T1, 22215 | `cpp.first-enhancement` 515,00 $ + `cpp.second-enhancement` 0,00 $ = 515,00 $ | `payroll $.cpp.taxTreatment.deductionRate`, `payroll $.cpp.taxTreatment.secondEnhancementDeductedShare` | 515,00 $ |
| `adult-2.federal.net-income` | Revenu net | T1, 23600 | 55 000,00 $ − 5 742,00 $ − 515,00 $ = 48 743,00 $ (aucune autre déduction) | aucune : lignes précédentes | 48 743,00 $ |
| `adult-2.federal.taxable-income` | Revenu imposable | T1, 26000 | ligne 23600, aucune déduction de l'étape 4 : 48 743,00 $ | aucune : lignes précédentes | 48 743,00 $ |
| `adult-2.federal.tax-on-taxable-income` | Impôt fédéral sur le revenu imposable | T1, étape 5, partie A, ligne 76 (puis 40400) | 48 743,00 $ × 0,14 = 6 824,02 $ | `federal $.brackets[0].rate`, `federal $.brackets[0].upTo` | 6 824,02 $ |
| `adult-2.federal.basic-personal-amount` | Montant personnel de base | T1, 30000 | ligne 23600 (48 743,00 $) de 181 440,00 $ ou moins : maximum 16 452,00 $ | `federal $.basicPersonalAmount.maximum`, `federal $.basicPersonalAmount.minimum`, `federal $.basicPersonalAmount.reductionStartsAbove`, `federal $.basicPersonalAmount.reductionEndsAt` | 16 452,00 $ |
| `adult-2.federal.spouse-amount` | Montant pour époux ou conjoint de fait | Annexe 5, lignes 1 à 5 (puis T1, 30300) | l'adulte 1 demande le montant pour époux ou conjoint de fait : 0,00 $ | `federal $.spouseAmount.maximum`, `federal $.spouseAmount.minimum`, `federal $.basicPersonalAmount.reductionStartsAbove`, `federal $.basicPersonalAmount.reductionEndsAt` | 0,00 $ |
| `adult-2.federal.cpp-base-amount` | Cotisations de base au RPC pour les revenus d'emploi | T1, 30800 | cotisation de base requise : `cpp.base` = 2 549,25 $ | `payroll $.cpp.taxTreatment.creditRate` | 2 549,25 $ |
| `adult-2.federal.ei-premium-amount` | Cotisations à l'assurance-emploi | T1, 31200 | case 18 du T4 : `ei.premium` = 896,50 $ | aucune : lignes précédentes | 896,50 $ |
| `adult-2.federal.canada-employment-amount` | Montant canadien pour emploi | T1, 31260 | le moins élevé de 1 501,00 $ et de la ligne 10100 (55 000,00 $) = 1 501,00 $ | `federal $.canadaEmploymentAmount` | 1 501,00 $ |
| `adult-2.federal.spouse-transfer` | Montants transférés de l'époux ou conjoint de fait | Annexe 2, lignes 1 à 13 (puis T1, 32600) | annexe 2 : aucun montant transférable du conjoint = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-2.federal.credit-amounts` | Total des montants des crédits non remboursables | T1, 33500 | 16 452,00 $ + 0,00 $ + 2 549,25 $ + 896,50 $ + 1 501,00 $ + 0,00 $ = 21 398,75 $ | aucune : lignes précédentes | 21 398,75 $ |
| `adult-2.federal.non-refundable-credits` | Crédits d'impôt non remboursables fédéraux | T1, 33800 (puis 35000) | 21 398,75 $ × 0,14 = 2995,825, arrondi à 2 995,83 $ | `federal $.nonRefundableCreditRate` | 2 995,83 $ |
| `adult-2.federal.basic-tax` | Impôt fédéral de base | T1, 42900 | 6 824,02 $ − 2 995,83 $, jamais négatif = 3 828,19 $ | aucune : lignes précédentes | 3 828,19 $ |
| `adult-2.federal.net-tax` | Impôt fédéral net | T1, 42000 | aucun crédit des lignes 40500 à 41800 : 3 828,19 $ | aucune : lignes précédentes | 3 828,19 $ |

## Adulte 2 : impôt de l'Ontario

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `adult-2.ontario.tax-on-taxable-income` | Impôt de l'Ontario sur le revenu imposable | ON428, partie A, ligne 8 (puis 51) | 48 743,00 $ × 0,0505 = 2461,5215, arrondi à 2 461,52 $ | `ontario $.brackets[0].rate`, `ontario $.brackets[0].upTo` | 2 461,52 $ |
| `adult-2.ontario.basic-personal-amount` | Montant personnel de base de l'Ontario | ON428, 58040 (ligne 9) | montant de 2026 : 12 989,00 $ | `ontario $.basicPersonalAmount` | 12 989,00 $ |
| `adult-2.ontario.spouse-amount` | Montant pour époux ou conjoint de fait de l'Ontario | ON428, 58120 (lignes 11 à 13) | l'adulte 1 demande le montant pour époux ou conjoint de fait : 0,00 $ | `ontario $.spouseAmount.baseAmount`, `ontario $.spouseAmount.maximum` | 0,00 $ |
| `adult-2.ontario.cpp-base-amount` | Cotisations de base au RPC | ON428, 58240 (ligne 19) | ligne 30800 de la T1 : 2 549,25 $ | `payroll $.cpp.taxTreatment.creditRate` | 2 549,25 $ |
| `adult-2.ontario.ei-premium-amount` | Cotisations à l'assurance-emploi | ON428, 58300 (ligne 21) | ligne 31200 de la T1 : 896,50 $ | aucune : lignes précédentes | 896,50 $ |
| `adult-2.ontario.spouse-transfer` | Montants transférés de l'époux ou conjoint de fait de l'Ontario | Annexe ON(S2), lignes 1 à 11 (puis ON428, 58640, ligne 34) | annexe ON(S2) : aucun montant transférable du conjoint = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-2.ontario.credit-amounts` | Total des montants des crédits non remboursables de l'Ontario | ON428, 58800 (ligne 44) | 12 989,00 $ + 0,00 $ + 2 549,25 $ + 896,50 $ + 0,00 $ = 16 434,75 $ | aucune : lignes précédentes | 16 434,75 $ |
| `adult-2.ontario.non-refundable-credits` | Crédits d'impôt non remboursables de l'Ontario | ON428, 58840 (ligne 46), puis 61500 (ligne 50) | 16 434,75 $ × 0,0505 = 829,954875, arrondi à 829,95 $ | `ontario $.nonRefundableCreditRate` | 829,95 $ |
| `adult-2.ontario.basic-tax` | Impôt de l'Ontario après les crédits non remboursables | ON428, partie C, ligne 53 (puis 61, 62 et 65) | 2 461,52 $ − 829,95 $, jamais négatif = 1 631,57 $ | aucune : lignes précédentes | 1 631,57 $ |
| `adult-2.ontario.surtax` | Surtaxe de l'Ontario | ON428, partie C, lignes 66 à 68 | ligne 65 (1 631,57 $) de 5 818,00 $ ou moins : 0,00 $ | `ontario $.surtax[0].threshold`, `ontario $.surtax[0].rate`, `ontario $.surtax[1].threshold`, `ontario $.surtax[1].rate` | 0,00 $ |
| `adult-2.ontario.tax-before-reduction` | Impôt de l'Ontario avant la réduction | ON428, partie C, ligne 69 (puis 71 et 73) | 1 631,57 $ + 0,00 $ = 1 631,57 $ | aucune : lignes précédentes | 1 631,57 $ |
| `adult-2.ontario.tax-reduction` | Réduction de l'impôt de l'Ontario | ON428, partie C, lignes 74 à 80 | les lignes 75 et 76 sont demandées par l'adulte 1, au revenu net le plus élevé (ON428, ligne 74) ; ligne 78 : 300,00 $ × 2 = 600,00 $ ; moins la ligne 73 (1 631,57 $), jamais négatif = 0,00 $ | `ontario $.taxReduction.basicAmount`, `ontario $.taxReduction.multiplier` | 0,00 $ |
| `adult-2.ontario.tax-after-reduction` | Impôt de l'Ontario après la réduction | ON428, partie C, ligne 81 (puis 83 et 84) | 1 631,57 $ − 0,00 $ = 1 631,57 $ | aucune : lignes précédentes | 1 631,57 $ |
| `adult-2.ontario.lift.maximum` | Crédit maximal admissible (CIPFR) | ON428-A, ligne 5 (puis 29) | lignes 1 à 5 : 55 000,00 $ × 0,0505 = 2 777,50 $, maximum 875,00 $ : 875,00 $ | `ontario $.lowIncomeTaxCredit.maximum`, `ontario $.lowIncomeTaxCredit.employmentIncomeRate` | 875,00 $ |
| `adult-2.ontario.lift.adjusted-net-income` | Revenu net rajusté (CIPFR) | ON428-A, ligne 13 (puis 30 et 33) | ligne 23600 (48 743,00 $), lignes 7, 8, 10 et 11 nulles : 48 743,00 $ | aucune : lignes précédentes | 48 743,00 $ |
| `adult-2.ontario.lift.family-adjusted-net-income` | Revenu net familial rajusté (CIPFR) | ON428-A, partie B, ligne 35 | ligne 35 : revenu net rajusté des deux conjoints = 132 616,00 $ | aucune : lignes précédentes | 132 616,00 $ |
| `adult-2.ontario.lift.reduction` | Réduction du crédit selon le revenu (CIPFR) | ON428-A, partie B, ligne 40 | ligne 40 : le plus élevé de (48 743,00 $ − 32 500,00 $, nul si négatif) × 0,05 = 812,15 $ et de (132 616,00 $ − 65 000,00 $, nul si négatif) × 0,05 = 3 380,80 $ : 3 380,80 $ | `ontario $.lowIncomeTaxCredit.individualThreshold`, `ontario $.lowIncomeTaxCredit.familyThreshold`, `ontario $.lowIncomeTaxCredit.reductionRate` | 3 380,80 $ |
| `adult-2.ontario.lift.credit` | Crédit d'impôt pour les personnes et les familles à faible revenu | ON428-A, partie B, ligne 41 (puis ON428, 62140, ligne 85) | 875,00 $ − 3 380,80 $, jamais négatif = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `adult-2.ontario.tax-after-lift` | Impôt de l'Ontario après le CIPFR | ON428, partie C, ligne 86 (puis 88) | 1 631,57 $ − 0,00 $, jamais négatif = 1 631,57 $ | aucune : lignes précédentes | 1 631,57 $ |
| `adult-2.ontario.health-premium` | Contribution-santé de l'Ontario | ON428, partie C, ligne 89 et sa grille | palier de plus de 48 000,00 $ : le moins élevé de 600,00 $ et de 450,00 $ + (48 743,00 $ − 48 000,00 $) × 0,25 = 635,75 $ : 600,00 $ | `ontario $.healthPremium[2].threshold`, `ontario $.healthPremium[2].base`, `ontario $.healthPremium[2].rate`, `ontario $.healthPremium[2].maximum` | 600,00 $ |
| `adult-2.ontario.tax` | Impôt de l'Ontario | ON428, partie C, ligne 90 (puis T1, 42800) | 1 631,57 $ + 600,00 $ = 2 231,57 $ | aucune : lignes précédentes | 2 231,57 $ |

## Adulte 2 : total

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `adult-2.total.contributions` | Cotisations retenues (RPC et AE) | aucun : somme propre au simulateur | `cpp.base` 2 549,25 $ + `cpp.first-enhancement` 515,00 $ + `cpp.second-enhancement` 0,00 $ + `ei.premium` 896,50 $ = 3 960,75 $ | aucune : lignes précédentes | 3 960,75 $ |
| `adult-2.total.income-tax` | Impôt fédéral net et impôt de l'Ontario | T1, 43500 | `federal.net-tax` 3 828,19 $ + `ontario.tax` 2 231,57 $ = 6 059,76 $ | aucune : lignes précédentes | 6 059,76 $ |
| `adult-2.total.taxes-and-contributions` | Impôts et cotisations | aucun : somme propre au simulateur | 3 960,75 $ + 6 059,76 $ = 10 020,51 $ | aucune : lignes précédentes | 10 020,51 $ |

## Total du couple

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `total.contributions` | Cotisations du couple | aucun : somme propre au simulateur | `adult-1.total.contributions` 5 769,52 $ + `adult-2.total.contributions` 3 960,75 $ = 9 730,27 $ | aucune : lignes précédentes | 9 730,27 $ |
| `total.income-tax` | Impôts sur le revenu du couple | aucun : somme propre au simulateur | `adult-1.total.income-tax` 15 551,06 $ + `adult-2.total.income-tax` 6 059,76 $ = 21 610,82 $ | aucune : lignes précédentes | 21 610,82 $ |
| `total.taxes-and-contributions` | Impôts et cotisations du couple | aucun : somme propre au simulateur | 9 730,27 $ + 21 610,82 $ = 31 341,09 $ | aucune : lignes précédentes | 31 341,09 $ |

## Impôts et cotisations

Total « impôts et cotisations » du couple : **31 341,09 $**, soit les impôts sur le revenu (21 610,82 $) et les cotisations (9 730,27 $) ; l'adulte 1 en paie 21 320,58 $, l'adulte 2 10 020,51 $. Le crédit remboursable de la province pour frais de garde n'y est pas : il réduit le coût de la garde, ci-dessous.

## Garde des enfants

Ce que la garde coûte au foyer dans l'année : les frais payés, moins le crédit remboursable de l'Ontario qui les réduit ; `childcare.total` (5 340,06 $) se retranche de ce qu'il reste au foyer. La déduction fédérale pour frais de garde est une ligne de l'adulte qui la demande (`federal.childcare-expense-deduction`), dans son impôt fédéral ci-dessus : elle baisse son revenu net, donc ses impôts.

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `childcare.fees` | Frais de garde d'enfants payés dans l'année (familles) | T778, partie A, ligne 67950 (puis partie B, ligne 5) | 22,00 $ × 261 jours = 5 742,00 $ | `ontario-childcare $.cwelccBaseFee.dailyMaximum` | 5 742,00 $ |
| `childcare.ontario-credit.family-income` | Revenu familial rajusté du crédit de l'Ontario pour l'accès aux services de garde d'enfants (CARE) | ON479-A, lignes 1 à 5 | 83 873,00 $ + 48 743,00 $ + la déduction de la ligne 21400 (5 742,00 $) = 138 358,00 $ | aucune : lignes précédentes | 138 358,00 $ |
| `childcare.ontario-credit.credit` | Crédit d'impôt de l'Ontario pour l'accès aux services de garde d'enfants et l'allègement des dépenses (CARE) | ON479-A, lignes 6 à 8 (puis ON479, 63050) | taux du barème selon 138 358,00 $ : tranche de plus de 60 000,00 $ à 150 000,00 $ : 51 % moins 2 points par palier de 3 600,00 $, une partie de palier comptant pour un palier, ⌈(138 358,00 $ − 60 000,00 $) / 3 600,00 $⌉ = 22 paliers : 7 % ; ligne 21400 5 742,00 $ × 7 % = 401,94 $ | `ontario-childcare $.childcareTaxCredit.rates[3].rate`, `ontario-childcare $.childcareTaxCredit.rates[3].upTo`, `ontario-childcare $.childcareTaxCredit.rates[3].reductionPerStep`, `ontario-childcare $.childcareTaxCredit.rates[3].stepSize`, `ontario-childcare $.childcareTaxCredit.rates[2].upTo` | 401,94 $ |
| `childcare.total` | Coût net de la garde : les frais moins le crédit remboursable de la province | aucun : somme propre au simulateur | 5 742,00 $ − 401,94 $ = 5 340,06 $ | aucune : lignes précédentes | 5 340,06 $ |

## Allocations et crédits remboursables

Les allocations et les crédits remboursables que le foyer reçoit pour la période de juillet 2026 à juin 2027, calculés sur le revenu de l'année de base pris égal à celui du cas (D6), sauf la prime au travail, celle de l'année 2026. Chaque ligne `benefits.*` est positive ou nulle, et `benefits.total` s'ajoute à ce qu'il reste : revenu d'emploi, moins `total.taxes-and-contributions` et `childcare.total`, plus `benefits.total`. Les prestations d'un couple sont celles du foyer : leurs lignes n'ont pas de préfixe d'adulte.

- **Allocation canadienne pour enfants** (ACE, `federal-benefits $.canadaChildBenefit`) : le montant maximal de chaque enfant selon son âge (moins de 6 ans ou de 6 à 17 ans), moins la réduction selon le revenu familial net rajusté et le nombre d'enfants, à deux taux au-delà de ses deux seuils ; calcul de l'ARC, sans formulaire du contribuable.
- **ACEBE d'un couple** : le montant des deux adultes et un montant par enfant de moins de 19 ans, sans supplément pour personne seule.
- **ACT d'une famille** : les montants des familles, le revenu de travail des deux conjoints et l'exemption du revenu de travail du conjoint au revenu le plus bas (annexe 6, lignes 13 et 14).
- **Prestation ontarienne pour enfants** (POE, `ontario-benefits $.ontarioChildBenefit`) : un montant par enfant de moins de 18 ans, moins 8 % du revenu familial net rajusté au-delà du seuil, quel que soit le nombre d'enfants ; calcul de l'ARC pour l'Ontario.
- **Prestation Trillium de l'Ontario** : le crédit de taxe de vente compte chaque personne du foyer, adultes et enfants ; le CIOCEIF suit la feuille des couples, comme les couples sans enfant. Le loyer est celui du logement, 24 936,00 $ par an (12 × 2 078 $, `household.annualRent`, section « Logement »), le même en 2025 (D6) : le crédit est nul pour tout loyer d'Ottawa de la SCHL, sa réduction (1 926,14 $) dépassant toujours ses composantes (au plus 290,00 $ + 944,00 $ + 73,00 $ = 1 307,00 $).

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `benefits.adjusted-family-net-income` | Revenu familial net rajusté des prestations de l'ARC | aucun : revenu net de la T1 | 83 873,00 $ + 48 743,00 $ = 132 616,00 $ | aucune : lignes précédentes | 132 616,00 $ |
| `benefits.canada-child.base-amount` | Montant maximal de l'Allocation canadienne pour enfants (ACE), selon l'âge des enfants (familles) | aucun : calcul de l'ARC | 1 enfant de moins de 6 ans × 8 157,00 $ + 2 enfants de 6 à 17 ans × 6 883,00 $ = 21 923,00 $ | `federal-benefits $.canadaChildBenefit.maximumPerChildUnder6`, `federal-benefits $.canadaChildBenefit.maximumPerChild6To17` | 21 923,00 $ |
| `benefits.canada-child.reduction` | Réduction de l'ACE selon le revenu familial net rajusté et le nombre d'enfants | aucun : calcul de l'ARC | 3 enfants, revenu au-delà de 82 847,00 $ : 8 476,00 $ + (132 616,00 $ − 82 847,00 $) × 0,08 = 12 457,52 $ | `federal-benefits $.canadaChildBenefit.secondReductionThreshold`, `federal-benefits $.canadaChildBenefit.reductions[2].secondBaseAmount`, `federal-benefits $.canadaChildBenefit.reductions[2].secondRate` | 12 457,52 $ |
| `benefits.canada-child.benefit` | Allocation canadienne pour enfants | aucun : calcul de l'ARC | 21 923,00 $ − 12 457,52 $, jamais négatif = 9 465,48 $ | aucune : lignes précédentes | 9 465,48 $ |
| `benefits.groceries.base-amount` | Montants de base de l'ACEBE | aucun : calcul de l'ARC | 445,00 $ pour l'adulte + 445,00 $ pour le conjoint = 890,00 $ | `federal-benefits $.groceriesAndEssentialsBenefit.adultAmount`, `federal-benefits $.groceriesAndEssentialsBenefit.spouseAmount` | 890,00 $ |
| `benefits.groceries.child-amount` | Montants pour enfants de l'ACEBE (familles ; le premier enfant d'un parent seul au montant d'un conjoint) | aucun : calcul de l'ARC | 3 enfants de moins de 19 ans × 234,00 $ = 702,00 $ | `federal-benefits $.groceriesAndEssentialsBenefit.childAmount` | 702,00 $ |
| `benefits.groceries.single-supplement` | Supplément pour personne seule de l'ACEBE | aucun : calcul de l'ARC | couple : aucun supplément pour personne seule = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `benefits.groceries.reduction` | Réduction de l'ACEBE selon le revenu familial net rajusté | aucun : calcul de l'ARC | (132 616,00 $ − 46 432,00 $, nul si négatif) × 0,05 = 4 309,20 $ | `federal-benefits $.groceriesAndEssentialsBenefit.reductionThreshold`, `federal-benefits $.groceriesAndEssentialsBenefit.reductionRate` | 4 309,20 $ |
| `benefits.groceries.benefit` | Allocation canadienne pour l'épicerie et les besoins essentiels (ACEBE) | aucun : calcul de l'ARC | 890,00 $ + 702,00 $ + 0,00 $ − 4 309,20 $, jamais négatif = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `benefits.workers.working-income` | Revenu de travail familial de l'ACT | Annexe 6, étape 1, partie A, ligne 6 (puis ligne 16) | 85 000,00 $ + 55 000,00 $ = 140 000,00 $ | aucune : lignes précédentes | 140 000,00 $ |
| `benefits.workers.adjusted-net-income` | Revenu familial net rajusté de l'ACT | Annexe 6, étape 1, partie B, ligne 15 (puis ligne 23) | ligne 13 : 83 873,00 $ + 48 743,00 $ = 132 616,00 $ ; ligne 14, le moins élevé de la colonne 2 (revenu de travail 55 000,00 $, revenu net 48 743,00 $) et de 16 714,00 $ : 16 714,00 $ ; 132 616,00 $ − 16 714,00 $ = 115 902,00 $ | `federal-benefits $.canadaWorkersBenefit.secondEarnerExemption` | 115 902,00 $ |
| `benefits.workers.phase-in` | ACT de base avant la réduction | Annexe 6, étape 2, lignes 16 à 22 | le moins élevé de (140 000,00 $ − 3 000,00 $) × 0,27 = 36 990,00 $ et du maximum d'une famille 2 869,00 $ = 2 869,00 $ | `federal-benefits $.canadaWorkersBenefit.workingIncomeThreshold`, `federal-benefits $.canadaWorkersBenefit.phaseInRate`, `federal-benefits $.canadaWorkersBenefit.family.maximum` | 2 869,00 $ |
| `benefits.workers.reduction` | Réduction de l'ACT selon le revenu familial net rajusté | Annexe 6, étape 2, lignes 23 à 27 | (115 902,00 $ − 31 251,00 $, nul si négatif) × 0,15 = 12 697,65 $ | `federal-benefits $.canadaWorkersBenefit.family.reductionThreshold`, `federal-benefits $.canadaWorkersBenefit.reductionRate` | 12 697,65 $ |
| `benefits.workers.benefit` | Allocation canadienne pour les travailleurs (ACT de base) | Annexe 6, étape 2, ligne 28 (puis T1, ligne 45300) | 2 869,00 $ − 12 697,65 $, jamais négatif = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `benefits.ontario-child.base-amount` | Montant maximal de la Prestation ontarienne pour enfants (POE) (familles) | aucun : calcul de l'ARC pour l'Ontario | 3 enfants de moins de 18 ans × 1 760,00 $ = 5 280,00 $ | `ontario-benefits $.ontarioChildBenefit.maximumPerChild` | 5 280,00 $ |
| `benefits.ontario-child.reduction` | Réduction de la POE selon le revenu familial net rajusté | aucun : calcul de l'ARC pour l'Ontario | (132 616,00 $ − 26 865,00 $, nul si négatif) × 0,08, quel que soit le nombre d'enfants = 8 460,08 $ | `ontario-benefits $.ontarioChildBenefit.reductionThreshold`, `ontario-benefits $.ontarioChildBenefit.reductionRate` | 8 460,08 $ |
| `benefits.ontario-child.benefit` | Prestation ontarienne pour enfants | aucun : calcul de l'ARC pour l'Ontario | 5 280,00 $ − 8 460,08 $, jamais négatif = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `benefits.ontario-sales-tax.base-amount` | Crédit de taxe de vente de l'Ontario avant la réduction | aucun : calcul de l'ARC pour l'Ontario | 5 personnes × 378,00 $ = 1 890,00 $ | `ontario-benefits $.salesTaxCredit.amountPerPerson` | 1 890,00 $ |
| `benefits.ontario-sales-tax.reduction` | Réduction du CTVO selon le revenu | aucun : calcul de l'ARC pour l'Ontario | (132 616,00 $ − 36 309,00 $, nul si négatif) × 0,04 = 3 852,28 $ | `ontario-benefits $.salesTaxCredit.familyReductionThreshold`, `ontario-benefits $.salesTaxCredit.reductionRate` | 3 852,28 $ |
| `benefits.ontario-sales-tax.credit` | Crédit de taxe de vente de l'Ontario (CTVO) | aucun : calcul de l'ARC pour l'Ontario | 1 890,00 $ − 3 852,28 $, jamais négatif = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `benefits.ontario-energy-property.occupancy-cost` | Coût d'habitation du CIOCEIF | Feuille du CIOCEIF, étape 1 | loyer de 2025 (`household.annualRent`, le loyer du logement, pris égal à celui de 2026, D6) 24 936,00 $ × 20 % = 4 987,20 $ | `ontario-benefits $.energyAndPropertyTaxCredit.rentOccupancyCostRate` | 4 987,20 $ |
| `benefits.ontario-energy-property.energy-component` | Composante coûts d'énergie du CIOCEIF | Feuille du CIOCEIF, étape 2 | le moins élevé de 4 987,20 $ et de 290,00 $ : 290,00 $ | `ontario-benefits $.energyAndPropertyTaxCredit.energyComponentMaximum` | 290,00 $ |
| `benefits.ontario-energy-property.property-tax-component` | Composante impôts fonciers du CIOCEIF | Feuille du CIOCEIF, étape 3 | A = 4 987,20 $ × 10 % = 498,72 $ ; B, le moins élevé de A et de 944,00 $ : 498,72 $ ; C = B + 73,00 $ = 571,72 $ ; le moins élevé de C et de 4 987,20 $ : 571,72 $ | `ontario-benefits $.energyAndPropertyTaxCredit.propertyTaxComponent.occupancyCostRate`, `ontario-benefits $.energyAndPropertyTaxCredit.propertyTaxComponent.occupancyCostRateMaximum`, `ontario-benefits $.energyAndPropertyTaxCredit.propertyTaxComponent.baseAmount` | 571,72 $ |
| `benefits.ontario-energy-property.reduction` | Réduction du CIOCEIF selon le revenu | Feuille du CIOCEIF, étape 4, lignes B et C | (132 616,00 $ − 36 309,00 $, nul si négatif) × 0,02 = 1 926,14 $ | `ontario-benefits $.energyAndPropertyTaxCredit.familyReductionThreshold`, `ontario-benefits $.energyAndPropertyTaxCredit.reductionRate` | 1 926,14 $ |
| `benefits.ontario-energy-property.credit` | Crédit d'impôt de l'Ontario pour les coûts d'énergie et les impôts fonciers (CIOCEIF) | Feuille du CIOCEIF, étape 4, ligne D | 290,00 $ + 571,72 $ − 1 926,14 $, nul si négatif = 0,00 $ | aucune : lignes précédentes | 0,00 $ |
| `benefits.total` | Allocations et crédits remboursables reçus | aucun : somme propre au simulateur | 9 465,48 $ + 0,00 $ + 0,00 $ + 0,00 $ + 0,00 $ + 0,00 $ = 9 465,48 $ | aucune : lignes précédentes | 9 465,48 $ |
## Relevés d'oracle

Chaque relevé compare les montants d'un oracle aux lignes du cas (`data/reference-cases/README.md`, « Relevés d'oracle ») : le montant de l'oracle sans son signe, le montant attendu (les lignes du cas qu'il couvre, la somme de celles qu'il ajoute moins celles qu'il retranche) et l'écart, oracle moins feuille. Un écart d'au plus un dollar est l'arrondi de l'oracle ou de ses versements ; chaque écart de plus d'un dollar a son explication sous le tableau. Les lignes qui composent un montant comparé (revenus, montants de base, réductions) sont couvertes par la comparaison de ce montant.

### Calculateur de l'impôt de TaxTips.ca

Canadian Income Tax Calculator de TaxTips.ca (`taxtips-calculateur-impot-canada`, autorité C : un calculateur privé reconnu, faute d'oracle officiel complet de l'impôt de l'Ontario), capture `2026-12-04-taxtips-impot-ottawa-transport-family-three-children-85000-55000`, prise par le parcours `taxtips-ontario` de `tools/capture` (version 0.10.0) : Ontario, 2026, né en 1986, revenu d'emploi de 85 000,00 $ et 55 000,00 $ (l'adulte 2 comme conjoint, même année de naissance), sans l'Allocation canadienne pour les travailleurs ; onglet « Dependants » : un enfant de 6 ans ou moins et deux enfants de 7 à 16 ans ; la déduction pour frais de garde de la ligne 21400 de l'adulte 2, 5 742,00 $, saisie en dollars, que le calculateur ne vérifie pas. Le calculateur arrondit chaque ligne au dollar, calcule le crédit CARE de l'Ontario sur la déduction et le retranche de son total d'impôts.

| Montant de l'oracle | Lignes du cas | Oracle | Feuille | Écart |
|---|---|---|---|---|
| Deduction for enhanced CPP contributions on employment income, 22215 | `adult-1.federal.cpp-enhanced-deduction` | 1 127,00 $ | 1 127,00 $ | 0,00 $ |
| Federal tax before non-refundable tax credits (A), Line 40400 | `adult-1.federal.tax-on-taxable-income` | 13 390,00 $ | 13 389,97 $ | +0,03 $ |
| Basic personal amount, federal, Line 30000 | `adult-1.federal.basic-personal-amount` | 16 452,00 $ | 16 452,00 $ | 0,00 $ |
| Spouse/equivalent amount, federal, Line 30300 | `adult-1.federal.spouse-amount` | 0,00 $ | 0,00 $ | 0,00 $ |
| Amounts transferred from spouse, federal, Schedule 2 Line 32600 | `adult-1.federal.spouse-transfer` | 0,00 $ | 0,00 $ | 0,00 $ |
| CPP on employment earnings (excluding enhanced CPP), federal, Line 30800 | `adult-1.federal.cpp-base-amount` | 3 519,00 $ | 3 519,45 $ | −0,45 $ |
| Employment insurance, federal, Lines 31200 | `adult-1.federal.ei-premium-amount` | 1 123,00 $ | 1 123,07 $ | −0,07 $ |
| Canada employment credit amount, Line 31260 | `adult-1.federal.canada-employment-amount` | 1 501,00 $ | 1 501,00 $ | 0,00 $ |
| Subtotal for non-refundable tax credits (B), federal, Line 33500 | `adult-1.federal.credit-amounts` | 22 596,00 $ | 22 595,52 $ | +0,48 $ |
| Line 33800 Non-refundable tax credits, federal | `adult-1.federal.non-refundable-credits` | 3 163,00 $ | 3 163,37 $ | −0,37 $ |
| Subtotal basic federal tax (zero if negative), Line 42900 | `adult-1.federal.basic-tax` | 10 227,00 $ | 10 226,60 $ | +0,40 $ |
| Fed Line 42000 Net federal tax | `adult-1.federal.net-tax` | 10 227,00 $ | 10 226,60 $ | +0,40 $ |
| ON tax before non-refundable tax credits (A), Line 40400 | `adult-1.ontario.tax-on-taxable-income` | 5 465,00 $ | 5 464,85 $ | +0,15 $ |
| Basic personal amount, ON, Line 30000 | `adult-1.ontario.basic-personal-amount` | 12 989,00 $ | 12 989,00 $ | 0,00 $ |
| Spouse/equivalent amount, ON, Line 30300 | `adult-1.ontario.spouse-amount` | 0,00 $ | 0,00 $ | 0,00 $ |
| Amounts transferred from spouse, ON, Schedule 2 Line 32600 | `adult-1.ontario.spouse-transfer` | 0,00 $ | 0,00 $ | 0,00 $ |
| CPP on employment earnings (excluding enhanced CPP), ON, Line 30800 | `adult-1.ontario.cpp-base-amount` | 3 519,00 $ | 3 519,45 $ | −0,45 $ |
| Employment insurance, ON, Lines 31200 | `adult-1.ontario.ei-premium-amount` | 1 123,00 $ | 1 123,07 $ | −0,07 $ |
| Subtotal for non-refundable tax credits (B), ON, Line 33500 | `adult-1.ontario.credit-amounts` | 17 632,00 $ | 17 631,52 $ | +0,48 $ |
| Line 33800 Non-refundable tax credits, ON | `adult-1.ontario.non-refundable-credits` | 890,00 $ | 890,39 $ | −0,39 $ |
| Tax subtotal before dividend tax credits (A) - (C), ON | `adult-1.ontario.basic-tax` | 4 574,00 $ | 4 574,46 $ | −0,46 $ |
| Ontario provincial surtax | `adult-1.ontario.surtax` | 0,00 $ | 0,00 $ | 0,00 $ |
| Subtotal basic ON tax (zero if negative), Line 42900 | `adult-1.ontario.tax-before-reduction` | 4 574,00 $ | 4 574,46 $ | −0,46 $ |
| Tax reduction - non-refundable, can’t exceed tax prior to reduction | `adult-1.ontario.tax-reduction` | 0,00 $ | 0,00 $ | 0,00 $ |
| ON low income individuals and families tax (LIFT) credit - non-refundable | `adult-1.ontario.lift.credit` | 0,00 $ | 0,00 $ | 0,00 $ |
| Ontario health premium | `adult-1.ontario.health-premium` | 750,00 $ | 750,00 $ | 0,00 $ |
| Provincial or territorial tax (zero if negative), Line 42800 | `adult-1.ontario.tax` | 5 324,00 $ | 5 324,46 $ | −0,46 $ |
| Total federal and ON income taxes | `adult-1.total.income-tax` | 15 551,00 $ | 15 551,06 $ | −0,06 $ |
| CPP & enhanced CPP paid on employment income | `adult-1.cpp.base` + `adult-1.cpp.first-enhancement` + `adult-1.cpp.second-enhancement` | 4 646,00 $ | 4 646,45 $ | −0,45 $ |
| EI paid on employment income | `adult-1.ei.premium` | 1 123,00 $ | 1 123,07 $ | −0,07 $ |
| Total taxes, clawbacks, CPP/EI premiums | `adult-1.total.taxes-and-contributions` | 21 321,00 $ | 21 320,58 $ | +0,42 $ |
| Deduction for enhanced CPP contributions on employment income, 22215, spouse | `adult-2.federal.cpp-enhanced-deduction` | 515,00 $ | 515,00 $ | 0,00 $ |
| Federal tax before non-refundable tax credits (A), Line 40400, spouse | `adult-2.federal.tax-on-taxable-income` | 6 824,00 $ | 6 824,02 $ | −0,02 $ |
| Basic personal amount, federal, Line 30000, spouse | `adult-2.federal.basic-personal-amount` | 16 452,00 $ | 16 452,00 $ | 0,00 $ |
| Spouse/equivalent amount, federal, Line 30300, spouse | `adult-2.federal.spouse-amount` | 0,00 $ | 0,00 $ | 0,00 $ |
| Amounts transferred from spouse, federal, Schedule 2 Line 32600, spouse | `adult-2.federal.spouse-transfer` | 0,00 $ | 0,00 $ | 0,00 $ |
| CPP on employment earnings (excluding enhanced CPP), federal, Line 30800, spouse | `adult-2.federal.cpp-base-amount` | 2 549,00 $ | 2 549,25 $ | −0,25 $ |
| Employment insurance, federal, Lines 31200, spouse | `adult-2.federal.ei-premium-amount` | 897,00 $ | 896,50 $ | +0,50 $ |
| Canada employment credit amount, Line 31260, spouse | `adult-2.federal.canada-employment-amount` | 1 501,00 $ | 1 501,00 $ | 0,00 $ |
| Subtotal for non-refundable tax credits (B), federal, Line 33500, spouse | `adult-2.federal.credit-amounts` | 21 399,00 $ | 21 398,75 $ | +0,25 $ |
| Line 33800 Non-refundable tax credits, federal, spouse | `adult-2.federal.non-refundable-credits` | 2 996,00 $ | 2 995,83 $ | +0,17 $ |
| Subtotal basic federal tax (zero if negative), Line 42900, spouse | `adult-2.federal.basic-tax` | 3 828,00 $ | 3 828,19 $ | −0,19 $ |
| Fed Line 42000 Net federal tax, spouse | `adult-2.federal.net-tax` | 3 828,00 $ | 3 828,19 $ | −0,19 $ |
| ON tax before non-refundable tax credits (A), Line 40400, spouse | `adult-2.ontario.tax-on-taxable-income` | 2 462,00 $ | 2 461,52 $ | +0,48 $ |
| Basic personal amount, ON, Line 30000, spouse | `adult-2.ontario.basic-personal-amount` | 12 989,00 $ | 12 989,00 $ | 0,00 $ |
| Spouse/equivalent amount, ON, Line 30300, spouse | `adult-2.ontario.spouse-amount` | 0,00 $ | 0,00 $ | 0,00 $ |
| Amounts transferred from spouse, ON, Schedule 2 Line 32600, spouse | `adult-2.ontario.spouse-transfer` | 0,00 $ | 0,00 $ | 0,00 $ |
| CPP on employment earnings (excluding enhanced CPP), ON, Line 30800, spouse | `adult-2.ontario.cpp-base-amount` | 2 549,00 $ | 2 549,25 $ | −0,25 $ |
| Employment insurance, ON, Lines 31200, spouse | `adult-2.ontario.ei-premium-amount` | 897,00 $ | 896,50 $ | +0,50 $ |
| Subtotal for non-refundable tax credits (B), ON, Line 33500, spouse | `adult-2.ontario.credit-amounts` | 16 435,00 $ | 16 434,75 $ | +0,25 $ |
| Line 33800 Non-refundable tax credits, ON, spouse | `adult-2.ontario.non-refundable-credits` | 830,00 $ | 829,95 $ | +0,05 $ |
| Tax subtotal before dividend tax credits (A) - (C), ON, spouse | `adult-2.ontario.basic-tax` | 1 632,00 $ | 1 631,57 $ | +0,43 $ |
| Ontario provincial surtax, spouse | `adult-2.ontario.surtax` | 0,00 $ | 0,00 $ | 0,00 $ |
| Subtotal basic ON tax (zero if negative), Line 42900, spouse | `adult-2.ontario.tax-before-reduction` | 1 632,00 $ | 1 631,57 $ | +0,43 $ |
| Tax reduction - non-refundable, can’t exceed tax prior to reduction, spouse | `adult-2.ontario.tax-reduction` | 0,00 $ | 0,00 $ | 0,00 $ |
| ON low income individuals and families tax (LIFT) credit - non-refundable, spouse | `adult-2.ontario.lift.credit` | 0,00 $ | 0,00 $ | 0,00 $ |
| Ontario health premium, spouse | `adult-2.ontario.health-premium` | 600,00 $ | 600,00 $ | 0,00 $ |
| Provincial or territorial tax (zero if negative), Line 42800, spouse | `adult-2.ontario.tax` | 2 232,00 $ | 2 231,57 $ | +0,43 $ |
| Total federal and ON income taxes, spouse (1) | `adult-2.total.income-tax` − `childcare.ontario-credit.credit` | 5 658,00 $ | 5 657,82 $ | +0,18 $ |
| CPP & enhanced CPP paid on employment income, spouse | `adult-2.cpp.base` + `adult-2.cpp.first-enhancement` + `adult-2.cpp.second-enhancement` | 3 064,00 $ | 3 064,25 $ | −0,25 $ |
| EI paid on employment income, spouse | `adult-2.ei.premium` | 897,00 $ | 896,50 $ | +0,50 $ |
| Total taxes, clawbacks, CPP/EI premiums, spouse (2) | `adult-2.total.taxes-and-contributions` − `childcare.ontario-credit.credit` | 9 619,00 $ | 9 618,57 $ | +0,43 $ |
| Child care costs, Line 21400, spouse | `adult-2.federal.childcare-expense-deduction` | 5 742,00 $ | 5 742,00 $ | 0,00 $ |
| ON refundable CARE childcare credit, spouse | `childcare.ontario-credit.credit` | 402,00 $ | 401,94 $ | +0,06 $ |
| Total taxes, clawbacks, CPP/EI premiums, taxpayer and spouse (3) | `total.taxes-and-contributions` − `childcare.ontario-credit.credit` | 30 940,00 $ | 30 939,15 $ | +0,85 $ |

(1) Le calculateur retranche de ce total le crédit remboursable de l'Ontario pour l'accès aux services de garde d'enfants (CARE) qu'il calcule (ligne 63050 de l'ON479, 401,94 $), que le cas garde dans `childcare.ontario-credit.credit` avec le coût de la garde, hors des impôts : la comparaison le retranche aussi.

(2) Le calculateur retranche de ce total le crédit remboursable de l'Ontario pour l'accès aux services de garde d'enfants (CARE) qu'il calcule (ligne 63050 de l'ON479, 401,94 $), que le cas garde dans `childcare.ontario-credit.credit` avec le coût de la garde, hors des impôts : la comparaison le retranche aussi.

(3) Le calculateur retranche de ce total le crédit remboursable de l'Ontario pour l'accès aux services de garde d'enfants (CARE) qu'il calcule (ligne 63050 de l'ON479, 401,94 $), que le cas garde dans `childcare.ontario-credit.credit` avec le coût de la garde, hors des impôts : la comparaison le retranche aussi.

### Calculateur de prestations pour enfants et familles de l'ARC

Calculateur de prestations pour enfants et familles de l'ARC (`cra-calculateur-prestations-enfants-familles`, autorité A, version du 2026-10-17 affichée sur ses pages), capture `2026-12-04-cra-cfbc-ottawa-transport-family-three-children-85000-55000`, prise par le parcours `cra-cfbc` de `tools/capture` (version 0.10.0) : année de base 2025 (versements de juillet 2026 à juin 2027), résident du Canada en Ontario, marié, né le 1er janvier 1986 (le conjoint aussi), sans supplément pour personnes handicapées, trois enfants nés le 1er janvier 2024, le 1er janvier 2019 et le 1er janvier 2017 (l'âge du 31 décembre 2026), sans handicap ni garde partagée, le revenu net de la ligne `federal.net-income` et le revenu d'emploi comme revenu de travail de chaque adulte, le loyer de 24 936,00 $, sans impôt foncier, hors du Nord de l'Ontario et d'une résidence étudiante. Le parcours écrit la somme des versements de la période à côté de chaque montant affiché ; un montant que le calculateur n'affiche pas vaut zéro.

| Montant de l'oracle | Lignes du cas | Oracle | Feuille | Écart |
|---|---|---|---|---|
| Allocation canadienne pour l’épicerie et les besoins essentiels, montant trimestriel × 4 | `benefits.groceries.benefit` | 0,00 $ | 0,00 $ | 0,00 $ |
| Allocation canadienne pour enfants, montant mensuel × 12 (1) | `benefits.canada-child.benefit` | 9 465,36 $ | 9 465,48 $ | −0,12 $ |
| Prestation ontarienne pour enfants, montant mensuel × 12 | `benefits.ontario-child.benefit` | 0,00 $ | 0,00 $ | 0,00 $ |
| Crédit de taxe de vente de l’Ontario, montant mensuel × 12 | `benefits.ontario-sales-tax.credit` | 0,00 $ | 0,00 $ | 0,00 $ |
| Crédit d’impôt de l’Ontario pour les coûts d’énergie et l’impôt foncier, montant mensuel × 12 | `benefits.ontario-energy-property.credit` | 0,00 $ | 0,00 $ | 0,00 $ |
| Prestation Trillium de l’Ontario, montant mensuel × 12 | `benefits.ontario-sales-tax.credit` + `benefits.ontario-energy-property.credit` | 0,00 $ | 0,00 $ | 0,00 $ |
| Montant annuel de l’AACT (avance de l’Allocation canadienne pour les travailleurs) | `benefits.workers.benefit` | 0,00 $ | 0,00 $ | 0,00 $ |

(1) L'ARC verse l'Allocation canadienne pour enfants en douze versements mensuels : le calculateur affiche 788,78 $ par mois, un cent de moins que 9 465,48 $ ÷ 12 = 788,79 $, et douze versements font 9 465,36 $, à 0,12 $ de la feuille. Les pages du calculateur ne détaillent pas son calcul du mois.

Le total du calculateur n'est pas comparé : il n'est pas la somme de ses rangées annuelles (des versements tronqués au cent) et compte l'avance de l'ACT sur les montants de 2025.

## Logement

Partie ajoutée le 2026-11-26 par la tâche 3.4 : ce que le logement loué du foyer lui coûte dans l'année civile 2026, en deux postes, le loyer (`housing.rent`) et l'électricité et le chauffage (`housing.energy`, la somme des factures de l'année, taxes comprises). Ses lignes sont du signe des lignes payées : elles se retranchent de ce qu'il reste au foyer. Elles sont celles du foyer, sans préfixe d'adulte (`data/reference-cases/README.md`, « Lignes du logement »). Aucune ne suit un formulaire : chacune suit le tarif ou la source que sa colonne « Formulaire » nomme.

### Données et hypothèses

Les données : `data/2026/ottawa/rent.json` (préfixe `rent`), `data/2026/ottawa/electricity.json` (`electricity`), `data/2026/ottawa/natural-gas.json` (`natural-gas`), `data/2026/ottawa/energy-use.json` (`energy-use`) et `data/2026/ontario/sales-tax.json` (`ontario-sales-tax`), tâches 3.2 et 3.3. La colonne « Données » donne le chemin JSON de chaque valeur dans le fichier que son préfixe nomme.

- **Le loyer** (décision du mainteneur du 2026-11-26, tâche 3.1) : le loyer mensuel moyen d'octobre 2025 de l'Enquête sur les logements locatifs de la SCHL (autorité B, interprétation 1), de la moyenne de la ville (`cityAverage`), pour un logement de trois chambres et plus, 2 078 $, de cote « a » (« Ottawa (CV) 1 332 a 1 597 a 1 918 a 2 078 a », source `schl-loyers-subdivisions-ottawa`, capture `2026-11-26-schl-loyers-subdivisions-ottawa`). C'est un prix courant : sa citation vaut jusqu'au 2026-12-31 (`validUntil`). Il mesure le loyer de tous les logements loués des immeubles locatifs privés de trois logements ou plus, en dessous du loyer qu'un nouvel arrivant trouve affiché, et ne change pas selon que le chauffage est compris (la SCHL ne fait aucun rajustement, tâche 3.1). Le loyer annuel est 12 fois le loyer mensuel, `household.annualRent`, le même en 2025 (D6 : l'enquête d'octobre 2025 mesure d'ailleurs des loyers de 2025).
- **Pas d'oracle pour le loyer** : aucun calculateur ne donne le loyer d'un quartier. Sa ligne se vérifie par cette feuille et sa citation : la ligne du tableau de la SCHL citée finit par le loyer, que le test des données (`RentTables`) rapproche du texte de la capture.
- **Chauffage non compris** (décision du mainteneur du 2026-11-26, tâche 3.3, décision 2) : le foyer chauffe les locaux et l'eau au gaz naturel d'Enbridge Gas, le mode qui l'emporte à Ottawa (`dwelling.heating` `natural-gas`, 67,1 % des systèmes de chauffage des appartements de l'Ontario, RNCan, tâche 3.3), et paie à Hydro Ottawa l'électricité de ses appareils ménagers, de son éclairage et de sa climatisation. Le mode des seuls logements loués dont le locataire paie le chauffage n'est mesuré nulle part (tâche 3.3, section 3).
- **La consommation** (décision du mainteneur du 2026-11-26, tâche 3.3, décision 1) : celle d'un appartement moyen de la province en 2023, toutes sources d'énergie, par utilisation finale (RNCan, Base de données complète sur la consommation d'énergie, autorité B, interprétation 2), la même pour tout nombre de chambres. Aucune source ne la donne par nombre de chambres, ni pour les seuls logements loués, ni pour la ville : le logement de ce cas consomme comme l'appartement moyen, quel que soit son nombre de chambres, et l'hypothèse du poste le dira. Un kWh vaut 3,6 MJ, donc 1 GJ vaut 1 000 ÷ 3,6 kWh ; un m³ de gaz vaut 39,08 MJ (`natural-gas $.heatingValueMegajoulesPerCubicMetre`, le pouvoir calorifique que la CEO prend). La consommation n'est jamais arrondie : seuls les montants le sont.
- **La répartition dans l'année** (interprétation 3, à confirmer) : la consommation de l'année se répartit uniformément, un douzième par mois pour les paliers mensuels d'Hydro Ottawa et les tranches mensuelles d'Enbridge Gas, comme la tâche 3.3 le proposait ; aucune source citée ne donne la part de chaque mois. Le chauffage se consomme surtout l'hiver : la répartition uniforme ne change rien ici à l'électricité, dont chaque mois reste sous le seuil du palier 1, mais elle place chaque mois de gaz dans la deuxième tranche de livraison, alors qu'un mois d'hiver en dépasserait le seuil et un mois d'été resterait dans la première.
- **Le plan de prix** (décision du mainteneur du 2026-11-26, tâche 3.3, décision 3) : le plan par paliers de la grille tarifaire réglementée de la CEO, qui se calcule sur la consommation du mois ; le plan par défaut est selon l'heure de consommation, et le foyer peut choisir.
- **La facture d'Hydro Ottawa**, mois par mois : le barème de la CEO de 2026 appliqué à toute l'année, sans l'avenant du revenu perdu ni celui de l'ajustement global (décision du mainteneur du 2026-11-26, tâche 3.3, décision 6). Les frais d'électricité sont les prix des paliers sur la consommation mesurée du mois. Les frais de livraison comptent les frais mensuels (frais de service, avenant mensuel des comptes d'écart, entité des compteurs intelligents), les frais par kWh de la livraison (basse tension, deux avenants des comptes d'écart, transport réseau et raccordement) et les pertes en ligne, 3,32 % des frais d'électricité : « Frais liés aux pertes en ligne : 3,32 % du montant total des frais d'électricité » (`hydro-ottawa-facture-tarifs`, capture `2026-11-26-hydro-ottawa-facture-tarifs`), soit le facteur de perte moins 1 (`electricity $.totalLossFactor`, 1,0332), multiplié par les frais d'électricité (interprétation 2). Les frais par kWh de la livraison et les frais réglementaires s'appliquent à la consommation mesurée, comme la page d'Hydro Ottawa les donne (« Frais de transport : 0,0216 $/kWh », « au maintien de sa fiabilité (0,0053 $/kWh) », même capture) : interprétation 3, le barème de la CEO ne disant pas s'ils s'appliquent à la consommation rajustée des pertes ; s'ils s'y appliquaient, la facture compterait 3,32 % de plus sur ces frais, 2,71 $ par an avant la remise et la TVH. La remise de l'Ontario s'applique à la facture avant la TVH de chaque mois (« Remise de 15,7 % appliquée avant taxes », même capture), à 23,5 % de janvier à octobre et à 15,7 % en novembre et en décembre (règlements de l'Ontario 230/25 et 328/26) ; la TVH de 13 % s'applique à la facture après la remise (« TVH (13 %) : Appliquée à la facture totale. », même capture).
- **La facture d'Enbridge Gas**, mois par mois : le tarif 1 de la zone EGD de chaque trimestre de 2026 (décisions trimestrielles de la CEO de janvier, avril et juillet 2026, avis d'Enbridge d'octobre 2026, tâche 3.3) : les frais mensuels du client, la livraison par tranches de la consommation du mois (les 30 premiers m³, les 55 suivants, les 85 suivants, puis le reste), le transport vers Enbridge, l'approvisionnement et l'ajustement des coûts (l'avenant C, un crédit au premier semestre) par m³, puis la TVH de 13 % sur toute la facture (interprétation 3 de la tâche 3.3 : le gaz naturel n'est ni détaxé ni exonéré). Aucune redevance fédérale sur les combustibles : elle est à zéro depuis le 1er avril 2025, et `data/` n'en a aucune.
- **Arrondi** : chaque ligne est la somme des montants exacts de l'année (mois par mois ou jour par jour, période d'effet par période d'effet), arrondie une fois au cent, la moitié vers le haut ; une taxe s'applique à la somme des lignes arrondies qui la précèdent, et le total est la somme des lignes. Une vraie facture arrondit chaque frais de chaque facture : l'écart avec elle se compte en cents.

### Loyer

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `housing.rent` | Loyer annuel du logement | aucun : Enquête sur les logements locatifs de la SCHL | 12 × 2 078,00 $ = 24 936,00 $ | `rent $.cityAverage.threeBedroomsOrMore` | 24 936,00 $ |

### Électricité et chauffage

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `electricity.energy` | Frais d'électricité de la grille tarifaire réglementée, plan par paliers | aucun : prix de la CEO, facture d'Hydro Ottawa | consommation de l'année : 8,1 + 2,02 + 0,89 = 11,01 GJ × 1 000 ÷ 3,6 = 3 058,3333 kWh, soit 254,8611 kWh par mois ; janvier à avril (4 mois), seuil de 1 000 kWh, sous lequel reste chaque mois : 4 × 254,8611 kWh × 0,12 $ = 122,3333 $ ; mai à octobre (6 mois), seuil de 600 kWh, sous lequel reste chaque mois : 6 × 254,8611 kWh × 0,12 $ = 183,5000 $ ; novembre à décembre (2 mois), seuil de 1 000 kWh, sous lequel reste chaque mois : 2 × 254,8611 kWh × 0,112 $ = 57,0889 $ ; total 362,9222 $, arrondi à 362,92 $ | `energy-use $.apartmentAverage.appliances`, `energy-use $.apartmentAverage.lighting`, `energy-use $.apartmentAverage.spaceCooling`, `electricity $.periods[0].tierOneThreshold`, `electricity $.periods[0].tierOnePrice`, `electricity $.periods[0].tierTwoPrice` (et de même pour `periods[1]` et `periods[2]`) | 362,92 $ |
| `electricity.delivery` | Frais de livraison d'Hydro Ottawa | aucun : barème de la CEO pour Hydro Ottawa | frais mensuels 12 × (39,20 $ − 1,19 $ + 0,42 $) = 12 × 38,43 $ = 461,16 $ ; frais par kWh 3 058,3333 kWh × (0,00007 $ − 0,0010 $ + 0,0007 $ + 0,0138 $ + 0,0078 $ = 0,02137 $) = 65,3566 $ ; pertes en ligne (1,0332 − 1) × 362,9222 $ = 12,0490 $ ; total 538,5656 $, arrondi à 538,57 $ | `electricity $.delivery.monthlyServiceCharge`, `electricity $.delivery.monthlyGroupTwoDeferralRider`, `electricity $.delivery.monthlySmartMeteringEntityCharge`, `electricity $.delivery.lowVoltageRate`, `electricity $.delivery.groupOneDeferralRider`, `electricity $.delivery.capacityBasedRecoveryRider`, `electricity $.delivery.networkServiceRate`, `electricity $.delivery.connectionServiceRate`, `electricity $.totalLossFactor`, `energy-use $.apartmentAverage.appliances`, `energy-use $.apartmentAverage.lighting`, `energy-use $.apartmentAverage.spaceCooling` | 538,57 $ |
| `electricity.regulatory` | Frais réglementaires | aucun : barème de la CEO pour Hydro Ottawa | frais mensuels 12 × 0,25 $ = 3,00 $ ; frais par kWh 3 058,3333 kWh × (0,0041 $ + 0,0006 $ + 0,0006 $ = 0,0053 $) = 16,2092 $ ; total 19,2092 $, arrondi à 19,21 $ | `electricity $.regulatory.wholesaleMarketServiceRate`, `electricity $.regulatory.capacityBasedRecoveryRate`, `electricity $.regulatory.ruralRemoteRateProtectionRate`, `electricity $.regulatory.monthlyStandardSupplyServiceCharge`, `energy-use $.apartmentAverage.appliances`, `energy-use $.apartmentAverage.lighting`, `energy-use $.apartmentAverage.spaceCooling` | 19,21 $ |
| `electricity.ontario-rebate` | Remise de l'Ontario pour l'électricité | aucun : Règlement de l'Ontario 363/16 | chaque mois, le taux de sa période × (frais d'électricité + livraison + frais réglementaires du mois) ; janvier à avril : 4 × (30,5833 $ + 44,8917 $ + 1,6008 $) × 0,235 = 72,4513 $ ; mai à octobre : 6 × (30,5833 $ + 44,8917 $ + 1,6008 $) × 0,235 = 108,6769 $ ; novembre à décembre : 2 × (28,5444 $ + 44,8241 $ + 1,6008 $) × 0,157 = 23,5403 $ ; total 204,6686 $, arrondi à 204,67 $ | `electricity $.periods[0].ontarioElectricityRebateRate`, `electricity $.periods[1].ontarioElectricityRebateRate`, `electricity $.periods[2].ontarioElectricityRebateRate` | 204,67 $ |
| `electricity.hst` | TVH sur la facture d'électricité | aucun : taux de l'ARC | (362,92 $ + 538,57 $ + 19,21 $ − 204,67 $ = 716,03 $) × 0,13 = 93,0839 $, arrondi à 93,08 $ | `ontario-sales-tax $.hstRate` | 93,08 $ |
| `electricity.total` | Facture d'électricité de l'année, taxes comprises | aucun : somme propre au simulateur | 716,03 $ + 93,08 $ = 809,11 $ | aucune : lignes précédentes | 809,11 $ |
| `natural-gas.customer-charge` | Frais mensuels du client d'Enbridge Gas | aucun : tarif 1 d'Enbridge Gas approuvé par la CEO | 12 mois × 27,69 $ (le même chaque trimestre) = 332,28 $ | `natural-gas $.periods[0].monthlyCustomerCharge`, `natural-gas $.periods[1].monthlyCustomerCharge`, `natural-gas $.periods[2].monthlyCustomerCharge`, `natural-gas $.periods[3].monthlyCustomerCharge` | 332,28 $ |
| `natural-gas.delivery` | Livraison du gaz naturel, par tranches mensuelles | aucun : tarif 1 d'Enbridge Gas approuvé par la CEO | consommation de l'année : 25,07 GJ + 12,74 GJ = 37,81 GJ × 1 000 ÷ 39,08 = 967,5026 m³, soit 80,6252 m³ par mois, dans la deuxième tranche (plus de 30 m³, au plus 85 m³) ; janvier à mars : 3 × (30 m³ × 0,145727 $ + 50,6252 m³ × 0,137344 $) = 33,9746 $ ; avril à juin : 3 × (30 m³ × 0,147285 $ + 50,6252 m³ × 0,138902 $) = 34,3515 $ ; juillet à septembre : 3 × (30 m³ × 0,143745 $ + 50,6252 m³ × 0,135362 $) = 33,4952 $ ; octobre à décembre : 3 × (30 m³ × 0,142691 $ + 50,6252 m³ × 0,134308 $) = 33,2403 $ ; total 135,0617 $, arrondi à 135,06 $ | `energy-use $.apartmentAverage.spaceHeating`, `energy-use $.apartmentAverage.waterHeating`, `natural-gas $.heatingValueMegajoulesPerCubicMetre`, `natural-gas $.periods[0].deliveryBlocks[0].upTo`, `natural-gas $.periods[0].deliveryBlocks[0].price`, `natural-gas $.periods[0].deliveryBlocks[1].upTo`, `natural-gas $.periods[0].deliveryBlocks[1].price` (et de même pour `periods[1]` à `periods[3]`) | 135,06 $ |
| `natural-gas.transportation` | Transport du gaz naturel vers Enbridge | aucun : tarif 1 d'Enbridge Gas approuvé par la CEO | 241,8756 m³ par trimestre (le quart de 967,5026 m³) × (0,056716 $ + 0,06251 $ + 0,054267 $ + 0,054818 $) = 55,2229 $, arrondi à 55,22 $ | `natural-gas $.periods[0].transportationCharge`, `natural-gas $.periods[1].transportationCharge`, `natural-gas $.periods[2].transportationCharge`, `natural-gas $.periods[3].transportationCharge`, `energy-use $.apartmentAverage.spaceHeating`, `energy-use $.apartmentAverage.waterHeating`, `natural-gas $.heatingValueMegajoulesPerCubicMetre` | 55,22 $ |
| `natural-gas.commodity` | Approvisionnement en gaz naturel | aucun : tarif 1 d'Enbridge Gas approuvé par la CEO | 241,8756 m³ par trimestre (le quart de 967,5026 m³) × (0,137599 $ + 0,101745 $ + 0,103025 $ + 0,094741 $) = 105,7263 $, arrondi à 105,73 $ | `natural-gas $.periods[0].commodityCharge`, `natural-gas $.periods[1].commodityCharge`, `natural-gas $.periods[2].commodityCharge`, `natural-gas $.periods[3].commodityCharge`, `energy-use $.apartmentAverage.spaceHeating`, `energy-use $.apartmentAverage.waterHeating`, `natural-gas $.heatingValueMegajoulesPerCubicMetre` | 105,73 $ |
| `natural-gas.cost-adjustment` | Ajustement des coûts du gaz naturel | aucun : tarif 1 d'Enbridge Gas approuvé par la CEO | 241,8756 m³ par trimestre (le quart de 967,5026 m³) × ((−0,025663 $) + (−0,025697 $) + (−0,001686 $) + 0,005322 $) = −11,5433 $, arrondi à −11,54 $ | `natural-gas $.periods[0].costAdjustment`, `natural-gas $.periods[1].costAdjustment`, `natural-gas $.periods[2].costAdjustment`, `natural-gas $.periods[3].costAdjustment`, `energy-use $.apartmentAverage.spaceHeating`, `energy-use $.apartmentAverage.waterHeating`, `natural-gas $.heatingValueMegajoulesPerCubicMetre` | -11,54 $ |
| `natural-gas.hst` | TVH sur la facture de gaz naturel | aucun : taux de l'ARC | (332,28 $ + 135,06 $ + 55,22 $ + 105,73 $ − 11,54 $ = 616,75 $) × 0,13 = 80,1775 $, arrondi à 80,18 $ | `ontario-sales-tax $.hstRate` | 80,18 $ |
| `natural-gas.total` | Facture de gaz naturel de l'année, taxes comprises | aucun : somme propre au simulateur | 616,75 $ + 80,18 $ = 696,93 $ | aucune : lignes précédentes | 696,93 $ |
| `housing.energy` | Électricité et chauffage | aucun : somme propre au simulateur | `electricity.total` 809,11 $ + `natural-gas.total` 696,93 $ = 1 506,04 $ | aucune : lignes précédentes | 1 506,04 $ |

### Relevés d'oracle du logement

Aucune ligne du logement n'a d'oracle, et chacune se vérifie par cette feuille et les citations de ses données :

- **Le loyer** : aucun calculateur ne donne le loyer d'un quartier ; `housing.rent` est la valeur citée de la SCHL multipliée par 12 (plus haut).
- **L'électricité** : la calculatrice de factures de la CEO (`https://oeb.ca/fr/consommateurs/calculatrice-de-facture`, celle vers laquelle la page d'Hydro Ottawa renvoie) ne répond pas à l'outil de capture (la connexion à `oeb.ca` n'aboutit pas, relevé de la tâche 3.3, refait le 2026-11-26) ; l'outil de comparaison des plans d'Hydro Ottawa n'est ouvert qu'à un client, dans MonCompte, sur sa propre consommation.
- **Le gaz naturel** : Enbridge Gas ne publie aucun calculateur de facture qui prenne une consommation ; ses tarifs se lisent dans les décisions de la CEO et dans son avis trimestriel (tâche 3.3).
- **Le CIOCEIF**, que le loyer change, a son relevé : celui du calculateur de prestations de l'ARC, au loyer de ce cas (plus haut, « Relevés d'oracle des prestations »).

## Taxes de vente

Partie ajoutée le 2026-11-26 par la tâche 3.8 : les taxes de vente que le foyer paie dans l'année sur un panier de consommation estimé, le même des deux côtés de la rivière, selon la méthode de [`docs/methods/panier.md`](../../methods/panier.md) (décision du mainteneur du 2026-11-26 : ses huit recommandations, retenues telles quelles). À Ottawa, la TVH (`sales-tax.hst`). Ses lignes sont du signe des lignes payées : `sales-tax.total` se retranche de ce qu'il reste au foyer. Elles sont celles du foyer, sans préfixe d'adulte (`data/reference-cases/README.md`, « Lignes des taxes de vente »). Aucune ne suit un formulaire : aucun formulaire du contribuable ne calcule une taxe de vente, et la méthode écrit chaque règle.

### Données et hypothèses

Les données : `data/2026/federal/household-spending.json` (préfixe `household-spending`, le panier, tâche 3.7), `data/2026/federal/sales-tax.json` (`federal-sales-tax`), `data/2026/ontario/sales-tax.json` (`ontario-sales-tax`) et `data/2026/quebec/sales-tax.json` (`quebec-sales-tax`). La colonne « Données » donne le chemin JSON de chaque valeur dans le fichier que son préfixe nomme.

- **Le revenu qui situe le foyer** (méthode, section 4) : le revenu d'emploi brut de ses adultes, 85 000,00 $ + 55 000,00 $ = 140 000,00 $, le même des deux côtés, sans ses prestations (hypothèse affichée) ; ramené en dollars de 2023 par l'IPC d'ensemble du Canada, moyenne annuelle, de 2023 (157,1) à 2025 (164,2), la dernière année complète publiée (décision 7) : `sales-tax.reference-income`, arrondi au cent.
- **La position dans les quintiles** (décision 3) : le revenu moyen de chaque quintile de l'Enquête canadienne sur le revenu (tableau 11-10-0192-01, familles économiques et personnes hors famille économique, Canada, 2023), la moyenne de ses deux déciles, en dollars de 2024, ramené en dollars de 2023 par l'IPC (157,1 ÷ 160,9), sans arrondi : 22 456,81 $, 51 650,65 $, 83 920,11 $, 129 761,28 $, 263 086,36 $ (affichés au cent). L'unité de l'ECR, la famille économique, n'est pas celle de l'EDM, le ménage (interprétation 3, méthode, section 4).
- **L'interpolation** : 133 946,41 $ se situe entre le revenu moyen du quatrième quintile (129 761,28 $) et celui du quintile supérieur (263 086,36 $) ; le poids du second est (133 946,41 $ − 129 761,28 $) ÷ (263 086,36 $ − 129 761,28 $) = 0,031390 (affiché à six décimales, jamais arrondi dans le calcul). Chaque catégorie vaut sa dépense du quatrième quintile plus 0,031390 fois l'écart jusqu'à celle du quintile supérieur (Enquête sur les dépenses des ménages de 2023, tableau 11-10-0223-01, Canada, autorité B).
- **La composition** (décision 4 (a)) : un couple avec enfants (2, 7 et 9 ans) ; les vêtements pour enfants et les jouets sont ceux des « Couples avec enfants » du Canada (tableau 11-10-0224-01 : 762 $ et 313 $), à la place de ceux d'un quintile où les deux sont publiés ; les jouets du deuxième et du quatrième quintiles, supprimés (`F`), restent dans le matériel de loisirs, et ne se remplacent pas (méthode, section 7, règles 2 et 3). Le nombre d'enfants ne change rien (hypothèse affichée).
- **Les aliments achetés au magasin** (décision 4 (b)) : seule leur part taxable entre dans le panier, les boissons gazeuses sucrées, les confiseries et les croustilles du tableau 11-10-0125-01, tous ménages du Canada : 136 $ + 119 $ + 80 $ + 64 $ + 9 $ + 123 $ = 531 $ sur 8 579 $, soit 0,061895 (interprétation 2), appliquée à la dépense de chaque quintile ; le reste est détaxé des deux côtés.
- **Ce que le panier écarte** (méthode, section 3) : le loyer, l'électricité et le chauffage, la garde, tout le transport privé, le transport en commun, les voyages, les impôts et cotisations, l'assurance-vie et les dons ; et chaque catégorie détaxée ou exonérée des deux côtés (méthode, section 6), dont les primes d'assurance et l'immatriculation des véhicules récréatifs, retranchées de leur catégorie mère.
- **Les traitements** (méthode, section 6) : au taux général, la TVH de 13 % à Ottawa, la TPS de 5 % et la TVQ de 9,975 % à Gatineau ; les vêtements pour enfants, avec la remise de la partie provinciale de 8 % de la TVH à Ottawa (5 %), et la TPS et la TVQ à Gatineau ; les livres, avec la même remise à Ottawa, et la TPS seule à Gatineau (la TVQ ne s'y applique pas) ; les autres articles en papier (le papier hygiénique et les mouchoirs), sans TVQ à partir du 15 juillet 2026 : la TVQ s'y applique 195 jours sur 365 (du 1er janvier au 14 juillet).
- **Ce que la méthode suppose** (section 8, hypothèses du poste) : le panier d'un ménage moyen du Canada au même revenu, le même des deux côtés, tout acheté dans la province de résidence ; les dépenses de 2023 indexées par l'IPC d'ensemble, en dollars de 2025.
- **Arrondi** : le revenu de référence arrondi au cent ; chaque catégorie, interpolée sans arrondi ; chaque ligne du panier, la somme exacte des catégories de son traitement en dollars de 2023, multipliée par l'IPC (164,2 ÷ 157,1) et arrondie une fois au cent, la moitié vers le haut ; chaque taxe sur les lignes arrondies du panier, arrondie une fois au cent sur l'année (méthode, section 7, règle 5). Une vraie caisse arrondit la taxe de chaque achat : l'écart se compte en cents.

### Le panier

La dépense de chaque catégorie retenue dans les deux quintiles qui encadrent le foyer, puis celle du foyer, interpolée au poids 0,031390, en dollars de 2023 (affichée au cent) :

| Catégorie de l'EDM | Traitement | Quatrième quintile | Quintile supérieur | Dépense du foyer (dollars de 2023) |
|---|---|---|---|---|
| Part taxable des aliments achetés au magasin (`taxableStoreFood`) | au taux général | 10 063 $ × 0,061895 | 12 152 $ × 0,061895 | 626,91 $ |
| Aliments achetés au restaurant (`restaurantFood`) | au taux général | 3 583 $ | 5 764 $ | 3 651,46 $ |
| Communications (`communications`) | au taux général | 3 886 $ | 4 606 $ | 3 908,60 $ |
| Aide domestique et autres services d'entretien ménager (sauf les services de garde) (`domesticHelp`) | au taux général | 158 $ | 422 $ | 166,29 $ |
| Dépenses pour les animaux domestiques (`pets`) | au taux général | 899 $ | 1 249 $ | 909,99 $ |
| Produits et équipement de nettoyage (`cleaningProducts`) | au taux général | 287 $ | 397 $ | 290,45 $ |
| Papeterie (sauf les fournitures scolaires) (`stationery`) | au taux général | 115 $ | 126 $ | 115,35 $ |
| Autres articles en papier (`otherPaperArticles`) | autres articles en papier | 266 $ | 332 $ | 268,07 $ |
| Articles en plastique et en aluminium (`plasticAndFoilArticles`) | au taux général | 84 $ | 55 $ | 83,09 $ |
| Fournitures et services de jardinage (`gardening`) | au taux général | 625 $ | 802 $ | 630,56 $ |
| Autres accessoires pour la maison (`otherHouseAccessories`) | au taux général | 113 $ | 260 $ | 117,61 $ |
| Ameublement et équipement ménagers (`furnishingsAndEquipment`) | au taux général | 3 975 $ | 5 659 $ | 4 027,86 $ |
| Vêtements et accessoires (`clothingAndAccessories`) | au taux général | 3 158 $ − 412 $ = 2 746 $ | 4 368 $ − 439 $ = 3 929 $ | 2 783,13 $ |
| Vêtements pour enfants (enfants âgés de moins de 14 ans) (`childrensClothing`) | vêtements pour enfants | 762 $ (type de ménage) | 762 $ (type de ménage) | 762,00 $ |
| Taxi (inclut les pourboires) (`taxi`) | au taux général | 66 $ | 74 $ | 66,25 $ |
| Autres moyens de transport locaux (`otherLocalTransport`) | au taux général | 53 $ | 56 $ | 53,09 $ |
| Services de transport entre particuliers (`ridesharing`) | au taux général | 152 $ | 214 $ | 153,95 $ |
| Services de déménagement et d'entreposage (`moving`) | au taux général | 119 $ | 160 $ | 120,29 $ |
| Médicaments, produits pharmaceutiques, articles et équipement pour soins de santé sans ordonnance (`nonPrescriptionHealthProducts`) | au taux général | 626 $ | 932 $ | 635,61 $ |
| Soins personnels (`personalCare`) | au taux général | 2 218 $ | 3 067 $ | 2 244,65 $ |
| Matériel de loisirs et services connexes (`recreationEquipment`) | au taux général | 1 663 $ | 2 470 $ − 402 $ = 2 068 $ | 1 675,71 $ |
| Jouets pour enfants (`toys`) | au taux général | supprimée (F) : dans la catégorie mère | 313 $ (type de ménage) | 9,83 $ |
| Matériel et services de divertissement au foyer (`homeEntertainment`) | au taux général | 355 $ | 448 $ | 357,92 $ |
| Divertissement (`entertainment`) | au taux général | 958 $ | 1 296 $ | 968,61 $ |
| Fréquentation d'établissements récréatifs et frais pour autres activités récréatives (`recreationFacilities`) | au taux général | 602 $ | 1 058 $ | 616,31 $ |
| Autres services récréatifs (`otherRecreationServices`) | au taux général | 130 $ | 236 $ | 133,33 $ |
| Véhicules récréatifs et services connexes (`recreationalVehicles`) | au taux général | 1 405 $ − 69 $ − 23 $ = 1 313 $ | 1 616 $ − 113 $ − 39 $ = 1 464 $ | 1 317,74 $ |
| Cours et leçons d’intérêt personnel (sauf les cours de conduite) (`personalInterestCourses`) | au taux général | 277 $ | 404 $ | 280,99 $ |
| Manuels et fournitures scolaires (`textbooksAndSupplies`) | au taux général | 149 $ | 229 $ | 151,51 $ |
| Matériel de lecture et autres imprimés (`readingMaterials`) | au taux général | 261 $ − 138 $ = 123 $ | 271 $ − 179 $ = 92 $ | 122,03 $ |
| Livres et livres numériques (sauf les manuels scolaires) (`books`) | livres | 138 $ | 179 $ | 139,29 $ |
| Produits de tabac, boissons alcoolisées et cannabis pour usage non-thérapeutique (`tobaccoAlcoholCannabis`) | au taux général | 1 952 $ | 2 654 $ | 1 974,04 $ |
| Honoraires d'avocat et de notaire non reliés au logement (`legalFees`) | au taux général | 184 $ | 284 $ | 187,14 $ |
| Contributions et cotisations à des clubs sociaux et d'autres organisations (`socialClubs`) | au taux général | 66 $ | 115 $ | 67,54 $ |
| Services funéraires (`funeralServices`) | au taux général | 174 $ | 207 $ | 175,04 $ |
| Adhésion aux magasins de gros/magasins de détails (`warehouseMemberships`) | au taux général | 151 $ | 169 $ | 151,57 $ |

### Lignes

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `sales-tax.reference-income` | Revenu du foyer qui situe son panier, en dollars de 2023 | aucun : méthode du panier (`docs/methods/panier.md`) | 140 000,00 $ × 157,1 ÷ 164,2 = 133 946,41 $, arrondi à 133 946,41 $ | `household-spending $.consumerPriceIndex[0].index`, `household-spending $.consumerPriceIndex[2].index` | 133 946,41 $ |
| `sales-tax.basket.general` | Panier au taux général des deux côtés | aucun : méthode du panier (`docs/methods/panier.md`) | somme des 33 catégories de ce traitement du tableau du panier, 28 774,43 $ (dollars de 2023) × 164,2 ÷ 157,1 = 30 074,86 $, arrondi à 30 074,86 $ | `household-spending` : `$.consumerPriceIndex[0].index`, `$.consumerPriceIndex[1].index`, `$.consumerPriceIndex[2].index`, `$.incomeDeciles[6].meanIncome`, `$.incomeDeciles[7].meanIncome`, `$.incomeDeciles[8].meanIncome`, `$.incomeDeciles[9].meanIncome`, `$.householdTypes.coupleWithChildren.toys`, `$.quintiles[3]` et `$.quintiles[4]` (chaque catégorie de ce traitement dans le tableau du panier), `$.storeFood.total` et ses six catégories taxables ; `federal-sales-tax $.taxableStoreFood` (ses six catégories) | 30 074,86 $ |
| `sales-tax.basket.childrens-clothing` | Vêtements pour enfants du panier | aucun : méthode du panier (`docs/methods/panier.md`) | la catégorie de ce traitement du tableau du panier, 762,00 $ (dollars de 2023) × 164,2 ÷ 157,1 = 796,44 $, arrondi à 796,44 $ | `household-spending` : `$.consumerPriceIndex[0].index`, `$.consumerPriceIndex[1].index`, `$.consumerPriceIndex[2].index`, `$.incomeDeciles[6].meanIncome`, `$.incomeDeciles[7].meanIncome`, `$.incomeDeciles[8].meanIncome`, `$.incomeDeciles[9].meanIncome`, `$.householdTypes.coupleWithChildren.childrensClothing` | 796,44 $ |
| `sales-tax.basket.books` | Livres du panier | aucun : méthode du panier (`docs/methods/panier.md`) | la catégorie de ce traitement du tableau du panier, 139,29 $ (dollars de 2023) × 164,2 ÷ 157,1 = 145,58 $, arrondi à 145,58 $ | `household-spending` : `$.consumerPriceIndex[0].index`, `$.consumerPriceIndex[1].index`, `$.consumerPriceIndex[2].index`, `$.incomeDeciles[6].meanIncome`, `$.incomeDeciles[7].meanIncome`, `$.incomeDeciles[8].meanIncome`, `$.incomeDeciles[9].meanIncome`, `$.quintiles[3]` et `$.quintiles[4]` (chaque catégorie de ce traitement dans le tableau du panier) | 145,58 $ |
| `sales-tax.basket.other-paper-articles` | Autres articles en papier du panier | aucun : méthode du panier (`docs/methods/panier.md`) | la catégorie de ce traitement du tableau du panier, 268,07 $ (dollars de 2023) × 164,2 ÷ 157,1 = 280,19 $, arrondi à 280,19 $ | `household-spending` : `$.consumerPriceIndex[0].index`, `$.consumerPriceIndex[1].index`, `$.consumerPriceIndex[2].index`, `$.incomeDeciles[6].meanIncome`, `$.incomeDeciles[7].meanIncome`, `$.incomeDeciles[8].meanIncome`, `$.incomeDeciles[9].meanIncome`, `$.quintiles[3]` et `$.quintiles[4]` (chaque catégorie de ce traitement dans le tableau du panier) | 280,19 $ |
| `sales-tax.basket.total` | Panier taxable d'au moins un côté, en dollars de 2025 | aucun : somme propre au simulateur | 30 074,86 $ + 796,44 $ + 145,58 $ + 280,19 $ = 31 297,07 $ | aucune : lignes précédentes | 31 297,07 $ |
| `sales-tax.hst` | TVH sur le panier, remises de l'Ontario déduites | aucun : taux de l'ARC et remises au point de vente de l'Ontario | (30 074,86 $ + 280,19 $ = 30 355,05 $) × 0,13 + (796,44 $ + 145,58 $ = 942,02 $) × (0,13 − 0,08 = 0,05) = 3 993,2575 $, arrondi à 3 993,26 $ | `ontario-sales-tax $.hstRate`, `ontario-sales-tax $.pointOfSaleRebates.books`, `ontario-sales-tax $.pointOfSaleRebates.childrensClothing` | 3 993,26 $ |
| `sales-tax.total` | Taxes de vente de l'année | aucun : somme propre au simulateur | `sales-tax.hst` 3 993,26 $ | aucune : lignes précédentes | 3 993,26 $ |

### Relevés d'oracle des taxes de vente

Aucune ligne des taxes de vente n'a d'oracle, et chacune se vérifie par cette feuille, la méthode et les citations de ses données :

- **Le panier** : aucun calculateur officiel ne donne le panier d'un foyer ; Statistique Canada publie les dépenses moyennes par quintile et par type de ménage (tableaux cités), et chaque ligne du panier en découle par les règles de la section 7 de la méthode, que le tableau du panier montre catégorie par catégorie.
- **Les taxes** : aucun calculateur officiel ne calcule les taxes d'un panier, ni ne connaît les catégories détaxées, les remises au point de vente de l'Ontario ou les mesures propres à la TVQ. La calculatrice de la TPS/TVH de l'ARC (source `arc-taux-tps-tvh`, la page même dont le tableau des taux est cité, capture `2026-11-26-arc-taux-tps-tvh`) ne fait que multiplier un montant saisi par le taux d'une province : la relever sur les lignes du panier comparerait le produit d'un taux cité par un montant de cette feuille à lui-même, sans rien vérifier de la méthode ; elle n'est pas relevée.
- **La confiance** : le panier est d'autorité B, mais sa construction (la répartition de l'ECR pour l'EDM, la correspondance des catégories) est une interprétation 3 : ses lignes restent « À confirmer » jusqu'à la contre-vérification du mainteneur (méthode, « Ce qui reste à confirmer »).

## Auto

Partie ajoutée le 2026-11-27 par la tâche 3.13 : ce que les deux autos du foyer lui coûtent dans l'année civile 2026, l'une de 15 000 km et l'autre de 8 000 km (`household.cars`). Ses lignes sont du signe des lignes payées : `car.total` se retranche de ce qu'il reste au foyer. Ce sont celles du foyer, sans préfixe d'adulte (`data/reference-cases/README.md`, « Lignes du transport »). Aucune ne suit un formulaire : chacune suit la source que sa colonne « Formulaire » nomme.

### Données et hypothèses

Les données : `data/2026/ontario/vehicle.json` (préfixe `ontario-vehicle`), `data/2026/ottawa/fuel.json` (`ottawa-fuel`) et `data/2026/federal/vehicle.json` (`federal-vehicle`), tâche 3.11. La colonne « Données » donne le chemin JSON de chaque valeur dans le fichier que son préfixe nomme.

- **Les autos** : deux voitures à essence, la même des deux côtés (décision 2 du mainteneur du 2026-11-26, tâche 3.10), chacune à son kilométrage annuel, télétravail compris (règle proposée de la tâche 3.12 : les jours de télétravail ne changent pas le kilométrage, le même des deux côtés). Chaque ligne est la somme, sur les deux autos, du montant d'une auto, arrondi une fois au cent, la moitié vers le haut (`data/reference-cases/README.md`, « Lignes du transport »).
- **L'immatriculation** : « Permis pour une voiture de tourisme ou une habitation motorisée, si le titulaire du permis n’est pas un résident du Nord de l’Ontario 120 $ 0 $ » (`ontario-droits-permis-immatriculation`, capture `2026-11-26-ontario-droits-permis-immatriculation`) : 0 $ par auto depuis le 13 mars 2022 (interprétation 1).
- **Le permis** : « Un permis de conduire valide pendant cinq ans coûte 90 $. » (`ontario-renouveler-permis-conduire`, capture `2026-11-26-ontario-renouveler-permis-conduire`) : une année établie en porte le cinquième, 18,00 $ par titulaire (interprétation 2). Un permis par auto, au plus un par adulte (décision 4 du mainteneur du 2026-11-26, tâche 3.10) : deux autos, deux adultes, deux permis.
- **L'assurance** : l'estimation D de la méthode [`docs/methods/assurance-auto.md`](../../methods/assurance-auto.md), la prime moyenne de l'Ontario de l'ARSF en date de juin 2026, 2 218 $, toutes garanties, la même pour chaque auto, sans correction par région, âge, dossier ou kilométrage (`estimation-assurance-auto-ottawa`, capture `2026-11-27-fsra-prime-moyenne-texte`, interprétation 3, `validUntil` au 2026-12-31).
- **Le carburant** : le kilométrage de chaque auto × la consommation d'une voiture à essence du Canada en 2023, 7,7 L/100 km (`rncan-bdce-voitures-canada`, interprétation 1), ÷ 100 × le prix moyen de l'essence ordinaire à Ottawa de janvier à octobre 2026, 1,633 $ le litre (`statcan-prix-detail-essence`, interprétation 2, `validUntil` au 2026-12-31), taxes comprises (l'accise fédérale, la taxe de l'Ontario sur l'essence et la TVH, tâche 3.10).
- **Ce que le poste ne compte pas**, que la réponse dira : l'achat de l'auto et ses taxes, le financement, l'entretien et les pneus, le stationnement, les péages, la vérification mécanique (tâche 3.10).
- **Aucun transport en commun** : aucun adulte n'a `transit`, le cas n'a aucune ligne `transit.*`.
- **Arrondi** : Le carburant de la première auto tombe sur un demi-cent exact (1 886,115 $) : il s'arrondit à 1 886,12 $, la moitié vers le haut ; un arrondi au pair donnerait aussi 1 886,12 $. Les autres lignes sont exactes au cent.

### Lignes

| Ligne | Libellé | Formulaire | Calcul | Données | Montant |
|---|---|---|---|---|---|
| `car.registration` | Immatriculation des autos du foyer | aucun : droits de ServiceOntario | 2 autos × 0,00 $ = 0,00 $ | `ontario-vehicle $.plateRenewal` | 0,00 $ |
| `car.drivers-licence` | Permis de conduire, un par auto, au plus un par adulte | aucun : droits de ServiceOntario | 2 permis × (90,00 $ ÷ 5 ans = 18,00 $) = 36,00 $ | `ontario-vehicle $.driversLicence.fee`, `ontario-vehicle $.driversLicence.validityYears` | 36,00 $ |
| `car.insurance` | Assurance automobile estimée, la prime moyenne de la province par auto | aucun : méthode de l'assurance auto (`docs/methods/assurance-auto.md`) | 2 autos × 2 218,00 $ = 4 436,00 $ | `ontario-vehicle $.insurancePremium` | 4 436,00 $ |
| `car.fuel` | Carburant des autos | aucun : prix de Statistique Canada, consommation de RNCan | auto 1 : 15 000 km × 7,7 ÷ 100 = 1 155 L × 1,633 $ = 1 886,115 $, arrondi à 1 886,12 $ ; auto 2 : 8 000 km × 7,7 ÷ 100 = 616 L × 1,633 $ = 1 005,928 $, arrondi à 1 005,93 $ ; 1 886,12 $ + 1 005,93 $ = 2 892,05 $ | `federal-vehicle $.fuelConsumptionLitresPer100Kilometres`, `ottawa-fuel $.gasolinePricePerLitre` | 2 892,05 $ |
| `car.total` | Auto : ce que les autos du foyer coûtent dans l'année | aucun : somme propre au simulateur | 0,00 $ + 36,00 $ + 4 436,00 $ + 2 892,05 $ = 7 364,05 $ | aucune : lignes précédentes | 7 364,05 $ |

### Relevés d'oracle de l'auto

Aucune ligne de l'auto n'a d'oracle, et chacune se vérifie par cette feuille et les citations de ses données : l'Ontario n'a pas de calculateur (ses droits sont fixes), aucun calculateur public ne cote une prime d'assurance ni le carburant (tâche 3.10). Le cas a ses relevés d'oracle pour ses autres lignes (plus haut).
