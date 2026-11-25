using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.TaxationSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

// The withholdings on the parameters of the tests, computed by hand on the T4127 and the TP-1015.F. The withholdings of the reference
// cases, on the real data, are in tests/OttawaVsGatineau.Tests/Features/Taxation/.
public sealed class PayWithholdingTests
{
    // One pay of 50 000 $: C = 0,06 × (50 000 − 3 500) = 2 790, F5 = 2 790 × 0,01 ÷ 0,06 = 465, A = 49 535; federal: 0,10 × A = 4 953,50
    // less K1 1 500, K2 0,10 × (2 790 × 0,05 ÷ 0,06 = 2 325) + 0,10 × 800 of EI = 312,50, K4 150: 2 991,00; Ontario: 0,05 × A = 2 476,75
    // less K1P 600 and K2P 116,25 + 40 = 1 720,50, no surtax, the health premium of 49 535 $ at its maximum of 600, no reduction: 2 320,50.
    [Fact]
    public void An_employer_in_Ontario_withholds_the_federal_general_formula_and_the_factor_t2_of_Ontario()
    {
        var withholdings = PayWithholding.ByOntarioEmployer(OntarioEmployerWithholding(), Dollars(50000m), 1);

        withholdings.ShouldBe(new PayrollWithholdings(Province.Ontario, Dollars(50000m), 1, Dollars(2991.00m), Dollars(2320.50m)));
    }

    // One pay of 50 000 $: C = 0,063 × 46 500 = 2 929,50, F5 = 465, A = 49 535; federal: 4 953,50 less K1 1 500, K2 0,10 × 2 464,50 + 0,10
    // × 650 of EI + 0,10 × 250 of the QPIP = 336,45, K4 150: T3 2 967,05, less the abatement of 15 %, 445,06: 2 521,99; Quebec: H = 1 000
    // (5 % of 50 000 $, at most 1 000 $), I = 50 000 − 1 000 − 465 = 48 535, 0,15 × I = 7 280,25 less the credit 0,15 × 18 000: 4 580,25.
    [Fact]
    public void An_employer_in_Quebec_withholds_the_federal_formula_after_the_abatement_and_the_tp1015f()
    {
        var withholdings = PayWithholding.ByQuebecEmployer(QuebecEmployerWithholding(), Dollars(50000m), 1);

        withholdings.ShouldBe(new PayrollWithholdings(Province.Quebec, Dollars(50000m), 1, Dollars(2521.99m), Dollars(4580.25m)));
    }

    // Two pays of 25 000 $ annualize to the same A and the same tax of the year as one pay of 50 000 $: each pay withholds its half,
    // rounded to the cent, 1 260,995 $ and 2 290,125 $ rounded up for an employer in Quebec.
    [Fact]
    public void Equal_pays_that_reach_no_maximum_withhold_the_tax_of_one_pay_of_the_year_to_the_rounding_of_each_pay()
    {
        var ontario = PayWithholding.ByOntarioEmployer(OntarioEmployerWithholding(), Dollars(50000m), 2);
        var quebec = PayWithholding.ByQuebecEmployer(QuebecEmployerWithholding(), Dollars(50000m), 2);

        ontario.FederalTax.ShouldBe(Dollars(2991.00m));
        ontario.ProvincialTax.ShouldBe(Dollars(2320.50m));
        quebec.FederalTax.ShouldBe(Dollars(2522.00m));
        quebec.ProvincialTax.ShouldBe(Dollars(4580.26m));
    }

    // Two pays of 80 000 $. The first withholds C 3 990 $ (its maximum), C2 400 $ (its maximum) and EI 1 040 $ (its maximum): F5 = 665 + 400,
    // A = 157 870, 0,30 × A − 15 000 = 32 361, less K1 0,10 × 14 842,60, K2 0,10 × 3 325 + 0,10 × 1 040 and K4 150: 30 290,24, so
    // 15 145,12 for the pay. The second withholds none: A = 160 000, K2 credits the maximums again, 33 000 − 1 480 − 436,50 − 150 =
    // 30 933,50, so 15 466,75.
    [Fact]
    public void Contributions_stop_at_their_maximum_and_the_next_pays_credit_that_maximum()
    {
        PayWithholding.ByOntarioEmployer(OntarioEmployerWithholding(), Dollars(160000m), 2).FederalTax.ShouldBe(Dollars(30611.87m));
    }

    [Fact]
    public void Withholds_nothing_on_no_income()
    {
        PayWithholding.ByOntarioEmployer(OntarioEmployerWithholding(), Money.Zero, 10).Total.ShouldBe(Money.Zero);
        PayWithholding.ByQuebecEmployer(QuebecEmployerWithholding(), Money.Zero, 10).Total.ShouldBe(Money.Zero);
    }

    [Fact]
    public void Refuses_missing_parameters_a_missing_or_negative_income_and_no_pay()
    {
        Should.Throw<DomainException>(() => PayWithholding.ByOntarioEmployer(null!, Dollars(1m), 10)).Message.ShouldContain("parameters");
        Should.Throw<DomainException>(() => PayWithholding.ByQuebecEmployer(null!, Dollars(1m), 10)).Message.ShouldContain("parameters");
        Should.Throw<DomainException>(() => PayWithholding.ByOntarioEmployer(OntarioEmployerWithholding(), null!, 10)).Message.ShouldContain("employment income");
        Should.Throw<DomainException>(() => PayWithholding.ByQuebecEmployer(QuebecEmployerWithholding(), Dollars(-1m), 10)).Message.ShouldContain("employment income");
        Should.Throw<DomainException>(() => PayWithholding.ByOntarioEmployer(OntarioEmployerWithholding(), Dollars(1m), 0)).Message.ShouldContain("one pay at least");
    }
}
