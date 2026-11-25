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
        "Aucun lieu de travail n'est donné : chaque côté suppose un employeur de sa province, de l'Ontario à Ottawa et du Québec à Gatineau, comme pour le nouvel arrivant qui n'a pas encore d'emploi.");

    // In a couple, without a workplace for an adult who earns an employment income, each side assumes for it an employer in its own
    // province (task 2.8), as EmployerOnEachSide does for an adult alone.
    public static Assumption EmployerOnEachSideOf(int adult) => adult is 1 or 2
        ? new(
            $"adult-{adult}.workplace.employer-on-each-side",
            $"Aucun lieu de travail n'est donné pour l'adulte {adult} : chaque côté lui suppose un employeur de sa province, de l'Ontario à Ottawa et du Québec à Gatineau.")
        : throw new DomainException($"The adult {adult} of a couple is neither 1 nor 2.");

    // What a couple claims (task 2.6; data/reference-cases/README.md, "Lignes d'un couple"): the spouse of the highest net income claims
    // the amount for its spouse, and in Quebec the unused part of the credits of one passes to the other.
    public static readonly Assumption CoupleClaims = new(
        "couple.spouse-amount-and-transfer",
        "Les deux conjoints vivent ensemble toute l'année et produisent chacun leur déclaration. Celui dont le revenu net est le plus élevé demande le montant pour époux ou conjoint de fait, au fédéral et en Ontario ; au Québec, la partie inutilisée des crédits non remboursables de l'un est transférée à l'autre (ligne 431). Aucun des deux ne vit seul.");

    // What a parent without spouse claims for its children (task 2.14; data/reference-cases/README.md, families): the amount for an
    // eligible dependant for one child, at the federal level and in Ontario, and in Ontario the reduction for each dependent child; in
    // Quebec, the amount for a person living alone of a parent who lives only with its minor children, and no supplement for a
    // single-parent family, which needs an adult child in post-secondary studies (task 2.9).
    public static readonly Assumption SingleParentClaims = new(
        "children.single-parent-claims",
        "Le parent seul vit seul avec ses enfants mineurs, qui n'ont aucun revenu. Il demande pour un enfant le montant pour une personne à charge admissible, au fédéral (ligne 30400) et en Ontario (ligne 58160), et la réduction de l'impôt de l'Ontario pour chaque enfant de moins de 19 ans. Au Québec, il garde le montant pour personne vivant seule, sans le supplément pour famille monoparentale, qui demande un enfant majeur aux études.");

    // What a couple claims for its children (task 2.14): the Ontario reduction for each dependent child by the spouse of the highest net
    // income, the federal deduction for child care expenses by the spouse of the lowest.
    public static readonly Assumption CoupleChildrenClaims = new(
        "children.couple-claims",
        "Les enfants n'ont aucun revenu. En Ontario, le conjoint dont le revenu net est le plus élevé demande la réduction de l'impôt de l'Ontario pour chaque enfant de moins de 19 ans ; s'il y a des frais de garde, le conjoint dont le revenu net est le moins élevé demande la déduction pour frais de garde d'enfants (ligne 21400), l'adulte 2 si les revenus sont égaux.");

    // The days of care of the year (task 2.14): every week of the year, without closure.
    public static Assumption ChildcareDays(int year, int daysOfFiveDaysAWeek) => new(
        "childcare.days",
        $"Chaque enfant gardé l'est toute l'année {year}, les jours de la semaine donnés à partir du lundi, sans fermeture ni vacances : {daysOfFiveDaysAWeek} jours au plus. Seule la limite de la déduction fédérale des enfants de moins de 7 ans est comptée, sans celle des enfants de 7 à 16 ans.");

    // The fee of a place in Ottawa (decision of the maintainer of 2026-11-25, task 2.9): the capped fee of the Canada-wide system, whatever
    // the place the household says.
    public static Assumption OttawaCappedFee(Money dailyMaximum) => new(
        "childcare.ottawa-capped-fee",
        $"À Ottawa, chaque place est au tarif plafonné du système pancanadien d'apprentissage et de garde des jeunes enfants, {dailyMaximum.Amount.ToString("0.##", new NumberFormatInfo { NumberDecimalSeparator = "," })} $ par jour, subventionnée ou non : le tarif journalier donné pour une place non subventionnée ne sert qu'à Gatineau.");

    // The price of a place that is not subsidized in Gatineau, which the household gives (decision of the maintainer, task 2.9).
    public static readonly Assumption GatineauDailyRate = new(
        "childcare.gatineau-daily-rate",
        "À Gatineau, une place non subventionnée coûte le tarif journalier que le foyer donne, aucune source publique n'en publiant le prix ; elle donne droit au crédit d'impôt remboursable pour frais de garde d'enfants du Québec, et une place subventionnée paie la contribution réduite, qui n'y donne pas droit.");

    // What the line of the benefits assumes (task 2.15), in the order the site shows them.

    // The payment period on the income of the year (D6): the benefits paid from July of the year to June of the next, on a stable income.
    public static Assumption BenefitsPaymentPeriod(int year) => new(
        "benefits.payment-period",
        $"Les allocations et crédits remboursables sont ceux de la période de versement de juillet {year} à juin {year + 1}, calculés sur le revenu de l'année {year}, supposé stable d'une année à l'autre ; l'Allocation canadienne pour les travailleurs et la prime au travail sont celles de l'année {year}. Le foyer produit ses déclarations à temps, et aucun des adultes n'a 65 ans ou plus.");

    // The Ontario energy and property tax credit without a rent (decision of the maintainer, task 2.10).
    public static readonly Assumption OntarioEnergyPropertyWithoutRent = new(
        "benefits.ontario-energy-property-rent",
        "Le crédit d'impôt de l'Ontario pour les coûts d'énergie et les impôts fonciers, une part de la Prestation Trillium de l'Ontario, dépend du loyer : il n'est pas compté tant que le poste du logement ne donne pas le loyer du foyer. Un locataire d'Ottawa y a droit selon son revenu et son loyer.");

    // The housing component of the solidarity tax credit (decision of the maintainer of 2026-11-25, task 2.11).
    public static Assumption SolidarityHousing(int year) => new(
        "benefits.solidarity-housing",
        $"À Gatineau, le foyer est locataire d'un logement admissible, sa résidence principale au 31 décembre {year - 1} et au 31 décembre {year}, ce qui lui donne la composante relative au logement du crédit d'impôt pour solidarité, quel que soit son loyer.");

    // No Canada workers benefit in Gatineau (decision of the maintainer of 2026-11-25, task 2.10).
    public static Assumption NoQuebecWorkersBenefit(int year) => new(
        "benefits.gatineau-no-workers-benefit",
        $"À Gatineau, l'Allocation canadienne pour les travailleurs n'est pas comptée : celle d'un résident du Québec a ses propres paramètres, que l'annexe 6 du Québec de {year} ne publiera qu'au début de {year + 1}. Un foyer à revenu modeste peut y avoir droit.");

    // The one-time supplement of 2027 of the groceries and essentials benefit, served once adopted (decision of the maintainer of
    // 2026-11-25, task 2.10).
    public static readonly Assumption GroceriesSupplementNotAdopted = new(
        "benefits.groceries-2027-supplement",
        "Le supplément unique de l'Allocation canadienne pour l'épicerie et les besoins essentiels de 2027, proposé par le Budget fédéral de 2026, n'est pas compté tant qu'il n'est pas adopté.");

    // The ages of the children for the whole payment period (data/reference-cases/README.md, families).
    public static Assumption ChildAges(int year, int schoolMonth, int schoolDay) => new(
        "benefits.child-ages",
        $"L'âge de chaque enfant au 31 décembre {year} vaut pour toute la période de versement : un enfant qui change de tranche d'âge en cours de période, ou qui a 18 ans avant juin {year + 1}, recevrait un peu plus ou un peu moins. Le supplément pour l'achat de fournitures scolaires du Québec lit le même âge, qui tient lieu de l'âge au {schoolDay} {MonthName(schoolMonth)} {year}.");

    // The family allowance of Quebec, whose amounts of January to June 2027 are not published (decision of the maintainer of
    // 2026-11-25, task 2.13).
    public static readonly Assumption FamilyAllowanceNotYet = new(
        "benefits.family-allowance",
        "À Gatineau, l'Allocation famille de Retraite Québec n'est pas encore comptée : ses montants de janvier à juin 2027 ne sont pas publiés. Une famille de Gatineau la reçoit en plus, selon son revenu familial et le nombre de ses enfants.");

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

    private static string MonthName(int month) =>
        month is >= 1 and <= 12 ? MonthNames[month - 1] : throw new DomainException($"The month {month} is not a month of the year.");

    public Assumption(string id, string text)
    {
        if (id is null || !IdFormat().IsMatch(id))
            throw new DomainException($"The identifier '{id}' of an assumption is not words of lowercase letters and digits joined by dots or single hyphens, such as workplace.employer-on-each-side.");
        if (string.IsNullOrWhiteSpace(text))
            throw new DomainException($"The assumption {id} needs its text.");
        if (text != text.Trim())
            throw new DomainException($"The text of the assumption {id} starts or ends with a space.");

        Id = id;
        Text = text;
    }

    public string Id { get; }

    public string Text { get; }

    [GeneratedRegex("^[a-z0-9]+(-[a-z0-9]+)*(\\.[a-z0-9]+(-[a-z0-9]+)*)*$", RegexOptions.CultureInvariant)]
    private static partial Regex IdFormat();
}
