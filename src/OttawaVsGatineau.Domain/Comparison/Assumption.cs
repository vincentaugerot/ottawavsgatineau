using System.Globalization;
using System.Text.RegularExpressions;
using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Comparison;

// An assumption that a comparison makes and its response says (docs/product/spec.md: each line opens on its trace, its
// assumptions and its sources), such as the employer that each side assumes when the household gives no workplace (task 2.4): a
// stable identifier, words of lowercase letters and digits joined by dots or single hyphens like the line identifiers, and the sentence
// the site shows, in French.
public sealed partial record Assumption
{
    // Without a workplace, each side assumes an employer in its own province (decision of the maintainer, task 2.4).
    public static readonly Assumption EmployerOnEachSide = new(
        "workplace.employer-on-each-side",
        "Aucun lieu de travail n'est donné : chaque côté suppose un employeur de sa province, de l'Ontario à Ottawa et du Québec à Gatineau, comme pour le nouvel arrivant qui n'a pas encore d'emploi.",
        LineItem.TaxesAndContributions);

    // In a couple, without a workplace for an adult who earns an employment income, each side assumes for it an employer in its own
    // province (task 2.8), as EmployerOnEachSide does for an adult alone.
    public static Assumption EmployerOnEachSideOf(int adult) => adult is 1 or 2
        ? new(
            $"adult-{adult}.workplace.employer-on-each-side",
            $"Aucun lieu de travail n'est donné pour l'adulte {adult} : chaque côté lui suppose un employeur de sa province, de l'Ontario à Ottawa et du Québec à Gatineau.",
            LineItem.TaxesAndContributions)
        : throw new DomainException($"The adult {adult} of a couple is neither 1 nor 2.");

    // What a couple claims (task 2.6; data/reference-cases/README.md, "Lignes d'un couple"): the spouse of the highest net income claims
    // the amount for its spouse, and in Quebec the unused part of the credits of one passes to the other.
    public static readonly Assumption CoupleClaims = new(
        "couple.spouse-amount-and-transfer",
        "Les deux conjoints vivent ensemble toute l'année et produisent chacun leur déclaration. Celui dont le revenu net est le plus élevé demande le montant pour époux ou conjoint de fait, au fédéral et en Ontario ; au Québec, la partie inutilisée des crédits non remboursables de l'un est transférée à l'autre (ligne 431). Aucun des deux ne vit seul.",
        LineItem.TaxesAndContributions);

    // What a parent without spouse claims for its children (task 2.14; data/reference-cases/README.md, families): the amount for an
    // eligible dependant for one child, at the federal level and in Ontario, and in Ontario the reduction for each dependent child; in
    // Quebec, the amount for a person living alone of a parent who lives only with its minor children, and no supplement for a
    // single-parent family, which needs an adult child in post-secondary studies (task 2.9).
    public static readonly Assumption SingleParentClaims = new(
        "children.single-parent-claims",
        "Le parent seul vit seul avec ses enfants mineurs, qui n'ont aucun revenu. Il demande pour un enfant le montant pour une personne à charge admissible, au fédéral (ligne 30400) et en Ontario (ligne 58160), et la réduction de l'impôt de l'Ontario pour chaque enfant de moins de 19 ans. Au Québec, il garde le montant pour personne vivant seule, sans le supplément pour famille monoparentale, qui demande un enfant majeur aux études.",
        LineItem.TaxesAndContributions);

    // What a couple claims for its children (task 2.14): the Ontario reduction for each dependent child by the spouse of the highest net
    // income, the federal deduction for child care expenses by the spouse of the lowest.
    public static readonly Assumption CoupleChildrenClaims = new(
        "children.couple-claims",
        "Les enfants n'ont aucun revenu. En Ontario, le conjoint dont le revenu net est le plus élevé demande la réduction de l'impôt de l'Ontario pour chaque enfant de moins de 19 ans ; s'il y a des frais de garde, le conjoint dont le revenu net est le moins élevé demande la déduction pour frais de garde d'enfants (ligne 21400), l'adulte 2 si les revenus sont égaux.",
        LineItem.TaxesAndContributions);

    // The days of care of the year (task 2.14): every week of the year, without closure.
    public static Assumption ChildcareDays(int year, int daysOfFiveDaysAWeek) => new(
        "childcare.days",
        $"Chaque enfant gardé l'est toute l'année {year}, les jours de la semaine donnés à partir du lundi, sans fermeture ni vacances : {daysOfFiveDaysAWeek} jours au plus. Seule la limite de la déduction fédérale des enfants de moins de 7 ans est comptée, sans celle des enfants de 7 à 16 ans.",
        LineItem.Childcare, LineItem.TaxesAndContributions);

    // The fee of a place in Ottawa (decision of the maintainer of 2026-11-25, task 2.9): the capped fee of the Canada-wide system, whatever
    // the place the household says.
    public static Assumption OttawaCappedFee(Money dailyMaximum) => new(
        "childcare.ottawa-capped-fee",
        $"À Ottawa, chaque place est au tarif plafonné du système pancanadien d'apprentissage et de garde des jeunes enfants, {dailyMaximum.Amount.ToString("0.##", new NumberFormatInfo { NumberDecimalSeparator = "," })} $ par jour, subventionnée ou non : le tarif journalier donné pour une place non subventionnée ne sert qu'à Gatineau.",
        LineItem.Childcare);

    // The price of a place that is not subsidized in Gatineau, which the household gives (decision of the maintainer, task 2.9).
    public static readonly Assumption GatineauDailyRate = new(
        "childcare.gatineau-daily-rate",
        "À Gatineau, une place non subventionnée coûte le tarif journalier que le foyer donne, aucune source publique n'en publiant le prix ; elle donne droit au crédit d'impôt remboursable pour frais de garde d'enfants du Québec, et une place subventionnée paie la contribution réduite, qui n'y donne pas droit.",
        LineItem.Childcare);

    // What the line of the benefits assumes (task 2.15), in the order the site shows them.

    // The payment period on the income of the year (D6): the benefits paid from July of the year to June of the next, on a stable income.
    public static Assumption BenefitsPaymentPeriod(int year) => new(
        "benefits.payment-period",
        $"Les allocations et crédits remboursables sont ceux de la période de versement de juillet {year} à juin {year + 1}, calculés sur le revenu de l'année {year}, supposé stable d'une année à l'autre ; l'Allocation canadienne pour les travailleurs et la prime au travail sont celles de l'année {year}. Le foyer produit ses déclarations à temps, et aucun des adultes n'a 65 ans ou plus.",
        LineItem.Benefits);

    // The Ontario energy and property tax credit without a rent (decision of the maintainer, task 2.10).
    public static readonly Assumption OntarioEnergyPropertyWithoutRent = new(
        "benefits.ontario-energy-property-rent",
        "Le crédit d'impôt de l'Ontario pour les coûts d'énergie et les impôts fonciers, une part de la Prestation Trillium de l'Ontario, dépend du loyer : il n'est pas compté tant que le poste du logement ne donne pas le loyer du foyer. Un locataire d'Ottawa y a droit selon son revenu et son loyer.",
        LineItem.Benefits);

    // The housing component of the solidarity tax credit (decision of the maintainer of 2026-11-25, task 2.11), the same for an owner
    // (decision of the maintainer of 2026-11-30, task 5.17).
    public static Assumption SolidarityHousing(int year, bool owner = false) => new(
        "benefits.solidarity-housing",
        owner
            ? $"À Gatineau, le foyer est propriétaire d'un logement admissible, sa résidence principale au 31 décembre {year - 1} et au 31 décembre {year}, ce qui lui donne la composante relative au logement du crédit d'impôt pour solidarité, la même que celle d'un locataire."
            : $"À Gatineau, le foyer est locataire d'un logement admissible, sa résidence principale au 31 décembre {year - 1} et au 31 décembre {year}, ce qui lui donne la composante relative au logement du crédit d'impôt pour solidarité, quel que soit son loyer.",
        LineItem.Benefits);

    // The Ontario energy and property tax credit of an owner (decision of the maintainer of 2026-11-30, task 5.17): its occupancy cost is
    // the property tax of the year.
    public static readonly Assumption OntarioEnergyPropertyOwner = new(
        "benefits.ontario-energy-property-owner",
        "Le crédit d'impôt de l'Ontario pour les coûts d'énergie et les impôts fonciers d'un propriétaire lit l'impôt foncier payé pour sa résidence principale, municipal et scolaire, sans les déchets ni l'eau : celui de l'année précédente est pris égal à celui de l'année de la comparaison.",
        LineItem.Benefits, LineItem.PropertyTax);

    // No Canada workers benefit in Gatineau (decision of the maintainer of 2026-11-25, task 2.10).
    public static Assumption NoQuebecWorkersBenefit(int year) => new(
        "benefits.gatineau-no-workers-benefit",
        $"À Gatineau, l'Allocation canadienne pour les travailleurs n'est pas comptée : celle d'un résident du Québec a ses propres paramètres, que l'annexe 6 du Québec de {year} ne publiera qu'au début de {year + 1}. Un foyer à revenu modeste peut y avoir droit.",
        LineItem.Benefits);

    // The one-time supplement of 2027 of the groceries and essentials benefit, served once adopted (decision of the maintainer of
    // 2026-11-25, task 2.10).
    public static readonly Assumption GroceriesSupplementNotAdopted = new(
        "benefits.groceries-2027-supplement",
        "Le supplément unique de l'Allocation canadienne pour l'épicerie et les besoins essentiels de 2027, proposé par le Budget fédéral de 2026, n'est pas compté tant qu'il n'est pas adopté.",
        LineItem.Benefits);

    // The ages of the children for the whole payment period (data/reference-cases/README.md, families).
    public static Assumption ChildAges(int year, int schoolMonth, int schoolDay) => new(
        "benefits.child-ages",
        $"L'âge de chaque enfant au 31 décembre {year} vaut pour toute la période de versement : un enfant qui change de tranche d'âge en cours de période, ou qui a 18 ans avant juin {year + 1}, recevrait un peu plus ou un peu moins. Le supplément pour l'achat de fournitures scolaires du Québec lit le même âge, qui tient lieu de l'âge au {schoolDay} {MonthName(schoolMonth)} {year}.",
        LineItem.Benefits);

    // The family allowance of Quebec, whose amounts of January to June 2027 are not published (decision of the maintainer of
    // 2026-11-25, task 2.13).
    public static readonly Assumption FamilyAllowanceNotYet = new(
        "benefits.family-allowance",
        "À Gatineau, l'Allocation famille de Retraite Québec n'est pas encore comptée : ses montants de janvier à juin 2027 ne sont pas publiés. Une famille de Gatineau la reçoit en plus, selon son revenu familial et le nombre de ses enfants.",
        LineItem.Benefits);

    // What the lines of the housing assume (task 3.6), in the order the site shows them.

    // The source of the rents and what it measures (decision of the maintainer of 2026-11-26, task 3.1; docs/product/spec.md, question
    // 1): the average of the Rental Market Survey of the SCHL of October of the year before, below the rent that a newcomer finds; where
    // the rent of each side is read and its reliability grade, a rent of grade d said apart.
    public static Assumption RentSource(int year, string ottawaPlace, string ottawaGrade, string gatineauPlace, string gatineauGrade)
    {
        var fair = new[] { (ottawaPlace, ottawaGrade), (gatineauPlace, gatineauGrade) }.Where(rent => rent.Item2 == "d").Select(rent => rent.Item1).ToArray();
        return new(
            "housing.rent-source",
            $"Le loyer est 12 fois le loyer mensuel moyen d'octobre {year - 1} de l'Enquête sur les logements locatifs de la SCHL, pour le nombre de chambres du logement : celui de tous les logements loués des immeubles locatifs d'initiative privée de trois logements ou plus, en dessous du loyer qu'un nouvel arrivant trouve affiché. Il ne change pas selon que le chauffage est compris : la SCHL ne fait aucun rajustement. À Ottawa, {ottawaPlace}, cote de fiabilité « {ottawaGrade} » ; à Gatineau, {gatineauPlace}, cote « {gatineauGrade} »."
            + (fair.Length == 0 ? "" : $" La cote « d » ({string.Join(" et ", fair)}) dit une fiabilité passable : ce loyer est à prendre avec prudence."),
            LineItem.Rent);
    }

    // A neighbourhood without a published rent for a number of bedrooms is never offered (decision of task 3.6).
    public static readonly Assumption RentNotEstimated = new(
        "housing.rent-not-estimated",
        "Un quartier dont la SCHL ne publie pas le loyer pour ce nombre de chambres n'est pas proposé : le simulateur n'estime jamais un loyer que la SCHL supprime, et la moyenne de la ville reste toujours possible.",
        LineItem.Rent);

    // The heating included in the rent or not, and the mode of each side when it is not (decision 2 of the maintainer of 2026-11-26,
    // task 3.3).
    public static Assumption Heating(bool included) => included
        ? new(
            "housing.heating",
            "Le chauffage des locaux et de l'eau est compris dans le loyer : le poste ne compte que l'électricité des appareils ménagers, de l'éclairage et de la climatisation, à Hydro Ottawa et à Hydro-Québec.",
            LineItem.Energy)
        : new(
            "housing.heating",
            "Le chauffage des locaux et de l'eau n'est pas compris dans le loyer : il est au gaz naturel d'Enbridge Gas à Ottawa et à l'électricité d'Hydro-Québec à Gatineau, le mode qui l'emporte dans les appartements de chaque province ; le mode des seuls logements loués n'est mesuré nulle part.",
            LineItem.Energy);

    // The energy that a dwelling uses (decision 1 of the maintainer of 2026-11-26, task 3.3) and its spread over the year
    // (interpretation 3, task 3.4).
    public static readonly Assumption EnergyUse = new(
        "housing.energy-use",
        "La consommation est celle de l'appartement moyen de la province, toutes sources d'énergie, par utilisation finale (Base de données complète sur la consommation d'énergie de Ressources naturelles Canada), la même pour tout nombre de chambres. Elle est répartie uniformément sur l'année, un douzième par mois à Ottawa et un 365e par jour à Gatineau : le chauffage se consomme surtout l'hiver, et une facture réelle passe plus souvent aux tranches et aux prix les plus hauts.",
        LineItem.Energy);

    // The bill of Hydro Ottawa (decisions 3 and 6 of the maintainer of 2026-11-26, task 3.3; interpretation 3 of task 3.4).
    public static readonly Assumption OntarioTieredPlan = new(
        "housing.ontario-tiered-plan",
        "À Ottawa, l'électricité suit le plan par paliers de la grille tarifaire réglementée de la Commission de l'énergie de l'Ontario ; le plan par défaut est selon l'heure de consommation, et le foyer peut choisir. Les pertes en ligne s'appliquent aux seuls frais d'électricité, les frais par kWh de la livraison et les frais réglementaires à la consommation mesurée, et la remise de l'Ontario pour l'électricité se retranche avant la TVH.",
        LineItem.Energy);

    // What the lines of the house of an owner assume (task 5.20; decision of the maintainer of 2026-11-30, task 5.17), in the order the
    // site shows them.

    // The mortgage and the home insurance, never counted (complement of D11 of 2026-11-30).
    public static readonly Assumption MortgageAndInsuranceNotCounted = new(
        "home.mortgage-and-insurance",
        "L'hypothèque et l'assurance habitation ne sont pas comptées : elles dépendent de la mise de fonds, du taux obtenu et de l'assureur, pas du côté de la rivière. Le poste ne compte que ce qu'un propriétaire paie à sa ville et pour l'école chaque année.",
        LineItem.PropertyTax);

    // The assessed value of each side, from the price that the household gives (decision 1).
    public static Assumption AssessedValue(decimal valuationIndex, decimal comparisonIndex, decimal comparativeFactor) => new(
        "home.assessed-value",
        $"Chaque côté taxe la valeur imposable de la maison, et non son prix. À Ottawa, la Société d'évaluation foncière des municipalités évalue au 1er janvier 2016 : le prix donné est ramené à cette date par l'Indice des prix des logements neufs de Statistique Canada ({Number(valuationIndex)} en janvier 2016, {Number(comparisonIndex)} au dernier mois publié), une estimation, une maison réelle pouvant être évaluée plus haut ou plus bas. À Gatineau, la valeur au rôle est le prix divisé par le facteur comparatif du rôle de l'année ({Number(comparativeFactor)}).",
        LineItem.PropertyTax);

    // The base rate of Gatineau, without neighbourhood unit nor sector tax (decision 6).
    public static readonly Assumption GatineauBaseRate = new(
        "home.gatineau-base-rate",
        "À Gatineau, la taxe foncière générale est au taux de base de la catégorie résiduelle, sans le taux d'une unité de voisinage ni une taxe de secteur, qui dépendent de la rue ; l'eau et l'égout sont compris dans la taxe générale. À Ottawa, les taux sont ceux de la zone urbaine, desservie par l'eau et l'égout de la Ville.",
        LineItem.PropertyTax);

    // The estimated water of Ottawa (decision 6; docs/methods/eau-ottawa.md).
    public static Assumption OttawaWater(decimal dailyUsePerPerson) => new(
        "home.ottawa-water",
        $"À Ottawa, la facture d'eau d'une maison à compteur de 15 mm est estimée sur {Number(dailyUsePerPerson)} litres par personne et par jour, chaque personne du foyer comptée, répartis également sur l'année ; les tranches de consommation sont comptées par mois. Une facture réelle suit la consommation relevée par le compteur.",
        LineItem.PropertyTax);

    // The energy of the house (decision 3).
    public static readonly Assumption HouseEnergy = new(
        "home.energy-use",
        "La consommation est celle de la maison unifamiliale moyenne de la province, par utilisation finale (Base de données complète sur la consommation d'énergie de Ressources naturelles Canada), quel que soit son prix : chauffée au gaz naturel d'Enbridge Gas à Ottawa, chauffage des locaux et de l'eau, et à l'électricité d'Hydro-Québec à Gatineau, le bois compté comme électricité. Elle est répartie uniformément sur l'année.",
        LineItem.Energy);

    // What the purchase costs, a section apart (decision 2).
    public static Assumption Purchase(bool firstHome) => new(
        "home.purchase",
        "L'achat est compté à part, une seule fois, sans changer ce qu'il reste chaque année : une maison existante, sans TPS ni TVH, achetée dans l'année au prix donné, après le 25 février 2026 à Gatineau. Ottawa ne prélève pas de droits de cession municipaux."
        + (firstHome
            ? " Premier achat : le remboursement des droits de cession de l'Ontario, le crédit d'impôt remboursable du Québec pour l'accès à la propriété, annoncé mais pas encore adopté, et les crédits d'impôt non remboursables pour l'achat d'une première habitation, au plus l'impôt des adultes."
            : " Ce n'est pas un premier achat : aucun remboursement ni crédit d'un premier logement."),
        LineItem.Purchase);

    // The basket of the line "Taxes de vente" (docs/methods/panier.md, sections 4 and 8; task 3.9): an estimate, the same on both sides,
    // placed by the employment income of the adults, in dollars of the year before the household.
    public static Assumption SalesTaxBasket(int surveyYear, int basketYear) => new(
        "sales-tax.basket",
        $"Les taxes de vente se calculent sur un panier estimé, le même des deux côtés de la rivière, et non sur les achats réels du foyer : la dépense moyenne d'un ménage du Canada au même revenu, selon l'Enquête sur les dépenses des ménages de {surveyYear} de Statistique Canada, ramenée en dollars de {basketYear} par l'indice des prix à la consommation d'ensemble. Le foyer se situe par le revenu d'emploi brut de ses adultes, sans ses prestations, entre les revenus moyens des quintiles de l'Enquête canadienne sur le revenu. La différence entre les deux côtés ne vient que des taxes, pas des habitudes d'achat d'une province.",
        LineItem.SalesTax);

    // What the basket leaves out (docs/methods/panier.md, sections 3 and 8): what another line counts, what is taxed where it is bought,
    // and what is zero-rated or exempt on both sides.
    public static readonly Assumption SalesTaxExclusions = new(
        "sales-tax.exclusions",
        "Le panier écarte ce que comptent les autres postes : le loyer, l'électricité et le chauffage, la garde des enfants, l'auto, son essence et son entretien, le transport en commun ; et aussi les voyages, taxés au lieu du voyage, les impôts et cotisations, l'assurance-vie et les dons. Les achats détaxés ou exonérés des deux côtés n'y changent rien : les produits alimentaires de base (seules les boissons gazeuses sucrées, les confiseries et les croustilles des aliments achetés au magasin sont taxées), les médicaments sur ordonnance, les services de santé et l'enseignement. La taxe sur les primes d'assurance du Québec et la taxe de vente au détail de l'Ontario sur certaines primes ne sont pas comptées.",
        LineItem.SalesTax);

    // Where the basket is bought and the rules of each side (docs/methods/panier.md, section 6): the HST and its point-of-sale rebates in
    // Ottawa, the GST and the QST in Gatineau, without QST on the books, nor on the other paper articles from the day they are zero-rated.
    public static Assumption SalesTaxWhereBought(decimal hstRate, decimal rebate, DateOnly? paperArticlesFrom) => new(
        "sales-tax.where-bought",
        $"Tout le panier est acheté dans la province de résidence, rien en ligne d'un vendeur d'ailleurs ni de l'autre côté de la rivière. À Ottawa, la TVH de {Percent(hstRate)} %, dont la partie provinciale de {Percent(rebate)} % est remise au point de vente sur les livres et sur les vêtements et chaussures pour enfants. À Gatineau, la TPS et la TVQ, sans TVQ sur les livres{(paperArticlesFrom is { } from ? $", ni sur le papier hygiénique et les mouchoirs à partir du {(from.Day == 1 ? "1er" : from.Day.ToString(CultureInfo.InvariantCulture))} {MonthName(from.Month)} {from.Year}" : "")}. Une caisse arrondit la taxe de chaque achat : l'écart se compte en cents.",
        LineItem.SalesTax);

    // The categories of the children of a household with children (docs/methods/panier.md, sections 5 and 8).
    public static readonly Assumption SalesTaxChildren = new(
        "sales-tax.children",
        "Les vêtements et chaussures des enfants de moins de 14 ans et les jouets du panier sont la dépense moyenne des ménages du même type au Canada, couples avec enfants ou ménages monoparentaux, quel que soit le nombre ou l'âge des enfants.",
        LineItem.SalesTax);

    // What the line "Auto" assumes (tasks 3.10 and 3.11; task 3.14), in the order the site shows them.

    // The insurance premium, our estimate (decision of the maintainer of 2026-11-26, docs/methods/assurance-auto.md).
    public static readonly Assumption CarInsuranceEstimate = new(
        "car.insurance-estimate",
        "L'assurance de chaque auto est notre estimation, la même pour chaque auto, sans correction selon le quartier, l'âge, le dossier du conducteur ni le kilométrage, aucun assureur ne publiant ses tarifs : à Ottawa, la prime moyenne de l'Ontario publiée par l'Autorité ontarienne de réglementation des services financiers, toutes garanties ; à Gatineau, la prime moyenne des dommages matériels d'une voiture de tourisme au Québec publiée par le Groupement des assureurs automobiles, le préjudice corporel y étant assuré par la SAAQ, payé avec l'immatriculation et le permis.",
        LineItem.Car);

    // The car itself, its gasoline and its mileage (decision 2 of the maintainer of 2026-11-26; rule of task 3.12).
    public static readonly Assumption TypicalCar = new(
        "car.typical-vehicle",
        "Chaque auto est une voiture de tourisme à essence, à la consommation moyenne sur route des voitures à essence du Canada de Ressources naturelles Canada, la même des deux côtés. Son kilométrage annuel est celui que le foyer donne, télétravail compris, le même des deux côtés. L'essence est au prix moyen de l'année, taxes comprises : à Ottawa, celui de Statistique Canada ; à Gatineau, celui de la région de l'Outaouais de la Régie de l'énergie, sans correction pour Gatineau, près de l'Ontario.",
        LineItem.Car);

    // The registration and the driver's licence (decisions 3 and 4 of the maintainer of 2026-11-26).
    public static readonly Assumption CarRegistrationAndLicence = new(
        "car.registration-and-licence",
        "Un permis de conduire par auto, au plus un par adulte, sans point d'inaptitude, dans une année établie et non l'année d'arrivée : en Ontario, le cinquième du permis de cinq ans, et le renouvellement de la plaque d'une voiture de tourisme, gratuit ; au Québec, le permis payé chaque année et l'immatriculation d'une municipalité desservie par le transport en commun, avec la taxe de la Ville de Gatineau. Une réduction de l'immatriculation du Québec est comptée au mois de sa période qui tombe dans l'année, chaque mois de renouvellement étant également probable.",
        LineItem.Car);

    // What the line leaves out (task 3.10, question 4).
    public static readonly Assumption CarExclusions = new(
        "car.exclusions",
        "Le poste ne compte pas l'achat de l'auto ni ses taxes, son financement, son entretien et ses pneus, le stationnement, les péages ni la vérification mécanique.",
        LineItem.Car);

    // What the line "Transport en commun" assumes (rule proposed by task 3.12, docs/research/transport-en-commun.md, section 4).

    // The fares of an adult who goes to work by public transit.
    public static readonly Assumption TransitRule = new(
        "transit.rule",
        "Chaque adulte qui va au travail en transport en commun fait un aller-retour par jour au bureau, 5 jours moins ses jours de télétravail, 52 semaines par an, sans vacances ni jours fériés, au tarif adulte régulier payé par carte (Presto, porte-monnaie électronique de la STO), sans le prix des cartes. Il paie le moins cher de 12 laissez-passer mensuels du réseau de sa rive, valides sur OC Transpo comme à la STO, et de ses passages : tous à son réseau quand son bureau est sur sa rive, un à chaque réseau par aller-retour quand il est de l'autre côté de la rivière. Ses autres trajets ne sont pas comptés, ni le transport en commun des enfants.",
        LineItem.Transit);

    // What the telework changes (complement of D5; rule of task 3.12).
    public static readonly Assumption TransitTelework = new(
        "transit.telework",
        "Les jours de télétravail ne changent ni l'impôt ni les cotisations, ni le kilométrage des autos : ils ne comptent que pour les trajets en transport en commun, selon une règle propre au simulateur, qu'aucune source ne fixe.",
        LineItem.Transit);

    // The notes of the cash flow of an adult who works on the other side (task 2.5), in the order the site shows them.

    // The ten equal pays of the reference cases (data/reference-cases/README.md, commuter).
    public static Assumption EqualPays(int payPeriods) => new(
        "cash-flow.pay-periods",
        $"Le salaire est versé en {payPeriods} paies égales, comme dans les cas de référence : une autre fréquence de paie ne change les retenues qu'aux arrondis près.");

    // No additional withholding (decision of the maintainer, task 2.5; docs/research/navetteur.md, section 2).
    public static readonly Assumption NoAdditionalWithholding = new(
        "cash-flow.no-additional-withholding",
        "L'employeur ne retient que l'impôt que la loi lui demande, sans retenue supplémentaire. Le salarié peut en demander une sur le formulaire TD1 fédéral, et le formulaire TP-1015.3 vise l'impôt du Québec d'un employeur qui le retient : elle réduirait le solde à payer et les acomptes.");

    // An established situation, the instalments required when the thresholds ask for them (decision of the maintainer, task 2.5).
    public static readonly Assumption EstablishedSituation = new(
        "cash-flow.established-situation",
        "La situation est établie depuis plusieurs années, au même revenu : les acomptes provisionnels sont exigés dès que l'impôt net à payer dépasse le seuil, et ils sont payés à temps, sans intérêts.");

    // The first year in that situation, said in a note and never computed (decision of the maintainer, task 2.5).
    public static readonly Assumption FirstYear = new(
        "cash-flow.first-year",
        "La première année dans cette situation, si l'impôt net à payer des deux années précédentes ne dépassait pas le seuil, aucun acompte n'est exigé : tout le solde est dû avec la déclaration de l'année.");

    // The transfer of line 43800, at the choice of the taxpayer up to its share (docs/research/navetteur.md, section 4; decision of the
    // maintainer of 2026-11-25).
    public static Assumption QuebecTaxTransfer(decimal maximumShare) => new(
        "cash-flow.quebec-tax-transfer",
        $"La déclaration fédérale transfère au Québec le plus possible de l'impôt retenu, jusqu'à {(maximumShare * 100m).ToString("0.##", new NumberFormatInfo { NumberDecimalSeparator = "," })} % (ligne 43800), sans qu'aucune des deux déclarations ne devienne un solde dû par ce transfert : le montant est au choix du contribuable, et ce choix ne change pas le coût de l'année.");

    // The interprovincial indicator of the federal pay, which the employee asks for (docs/research/navetteur.md, section 2).
    public static readonly Assumption InterprovincialIndicator = new(
        "cash-flow.interprovincial-indicator",
        "L'employeur du Québec retient l'impôt du Québec, que la déclaration fédérale de ce résident de l'Ontario lui rend. Un fonctionnaire fédéral peut demander l'activation de l'indicateur interprovincial dans Phénix : sa paye retient alors l'impôt de l'Ontario au lieu de celui du Québec.");

    private static readonly string[] MonthNames =
        ["janvier", "février", "mars", "avril", "mai", "juin", "juillet", "août", "septembre", "octobre", "novembre", "décembre"];

    // A number in the French format, such as 161,9 for 161.9.
    private static string Number(decimal value) =>
        value.ToString("0.#####", new NumberFormatInfo { NumberDecimalSeparator = "," });

    // A rate as a percentage in the French format, such as 9,975 for 0.09975.
    private static string Percent(decimal fraction) =>
        (fraction * 100m).ToString("0.###", new NumberFormatInfo { NumberDecimalSeparator = "," });

    private static string MonthName(int month) =>
        month is >= 1 and <= 12 ? MonthNames[month - 1] : throw new DomainException($"The month {month} is not a month of the year.");

    // An assumption of the household names the lines it concerns (task 4.6a), so that the site shows it in the detail of each; a note of
    // the cash flow names none.
    public Assumption(string id, string text, params string[] lines)
    {
        if (id is null || !IdFormat().IsMatch(id))
            throw new DomainException($"The identifier '{id}' of an assumption is not words of lowercase letters and digits joined by dots or single hyphens, such as workplace.employer-on-each-side.");
        if (string.IsNullOrWhiteSpace(text))
            throw new DomainException($"The assumption {id} needs its text.");
        if (text != text.Trim())
            throw new DomainException($"The text of the assumption {id} starts or ends with a space.");

        var concerned = lines ?? throw new DomainException($"The assumption {id} needs the list of the lines it concerns, empty for a note.");
        if (concerned.Any(line => line is null || !LineIdFormat().IsMatch(line)))
            throw new DomainException($"The assumption {id} concerns a line whose identifier is not words of lowercase letters and digits joined by single hyphens, such as {LineItem.TaxesAndContributions}.");
        if (concerned.Distinct(StringComparer.Ordinal).Count() != concerned.Length)
            throw new DomainException($"The assumption {id} names the same line twice.");

        Id = id;
        Text = text;
        Lines = Array.AsReadOnly(concerned.ToArray());
    }

    public string Id { get; }

    public string Text { get; }

    // The identifiers of the lines the assumption concerns (LineItem), in the order the site shows them; none for a note of the cash flow.
    public IReadOnlyList<string> Lines { get; }

    public bool Equals(Assumption? other) =>
        other is not null && Id == other.Id && Text == other.Text && Lines.SequenceEqual(other.Lines);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(Id);
        hash.Add(Text);
        foreach (var line in Lines)
            hash.Add(line);
        return hash.ToHashCode();
    }

    [GeneratedRegex("^[a-z0-9]+(-[a-z0-9]+)*(\\.[a-z0-9]+(-[a-z0-9]+)*)*$", RegexOptions.CultureInvariant)]
    private static partial Regex IdFormat();

    [GeneratedRegex("^[a-z0-9]+(?:-[a-z0-9]+)*$", RegexOptions.CultureInvariant)]
    private static partial Regex LineIdFormat();
}
