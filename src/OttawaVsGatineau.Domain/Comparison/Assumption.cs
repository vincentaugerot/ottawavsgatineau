using System.Globalization;
using System.Text.RegularExpressions;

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
