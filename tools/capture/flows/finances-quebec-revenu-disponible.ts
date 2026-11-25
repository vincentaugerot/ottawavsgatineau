import { CaptureError } from '../src/errors.ts';
import { coupleAdults, parseFrenchAmount, singleAdult, wholeHousehold, type Flow, type FlowAmount, type FlowInputs } from '../src/flow.ts';

/**
 * The calculator of the disposable income of the Ministère des Finances du Québec (« Calcul de votre revenu disponible 2025 et 2026 »).
 *
 * It computes in the page, for a household of Quebec, the taxes, the transfers and the contributions of 2025 and of 2026, rounded to the
 * dollar. The flow chooses « Personne vivant seule », enters the gross work income of the case and an age of 40 (the case says under 65,
 * the calculator wants a number), opens the three blocks of detail and reads the column 2026. An amount the household pays is shown
 * negative, a dash means none.
 * For a couple (task 2.7), it chooses « Couple » and enters the income of each adult, adult 1 in the first column and adult 2 in the
 * second, each aged 40, with « Aucun enfant »: the calculator computes the whole couple, and every amount it shows is that of the
 * household, the two adults added.
 */
export const AGE = '40';

/** The fields of the column 2026, by their id in the page, with the label of their row. */
export const FIELDS: readonly { readonly key: string; readonly id: string; readonly label: string }[] = [
  { key: 'disposable-income', id: 'RD_new', label: 'Revenu disponible' },
  { key: 'quebec-total', id: 'QC_total_new', label: 'Régime fiscal du Québec' },
  { key: 'quebec-income-tax', id: 'QC_impot_new', label: 'Régime fiscal du Québec : Impôt sur le revenu des particuliers' },
  { key: 'quebec-social-assistance', id: 'QC_adr_new', label: 'Aide sociale' },
  { key: 'quebec-family-allowance', id: 'QC_sae_new', label: 'Allocation famille' },
  { key: 'quebec-school-supplies', id: 'SFS_new', label: 'Supplément pour l’achat de fournitures scolaires' },
  { key: 'quebec-work-premium', id: 'QC_pt_new', label: 'Prime au travail' },
  { key: 'quebec-solidarity', id: 'QC_sol_new', label: 'Crédit pour la solidarité' },
  { key: 'quebec-grocery-payment', id: 'QC_epicerie_new', label: 'Versement spécial pour l’épicerie et l’énergie' },
  { key: 'quebec-childcare', id: 'QC_garde_new', label: 'Crédit d’impôt pour frais de garde d’enfants' },
  { key: 'quebec-housing-allowance', id: 'QC_al_new', label: 'Allocation-logement' },
  { key: 'quebec-medical-expenses', id: 'QC_medic_new', label: 'Crédit d’impôt remboursable pour frais médicaux' },
  { key: 'quebec-seniors', id: 'QC_aines_new', label: 'Montant pour le soutien des aînés' },
  { key: 'federal-total', id: 'CA_total_new', label: 'Régime fiscal fédéral' },
  { key: 'federal-income-tax', id: 'CA_impot_new', label: 'Régime fiscal fédéral : Impôt sur le revenu des particuliers' },
  { key: 'federal-child-benefit', id: 'CA_ace_new', label: 'Allocation canadienne pour enfants' },
  { key: 'federal-groceries-benefit', id: 'CA_tps_new', label: 'Allocation canadienne pour l’épicerie et les besoins essentiels' },
  { key: 'federal-workers-benefit', id: 'CA_pfrt_new', label: 'Allocation canadienne pour les travailleurs' },
  { key: 'federal-old-age-security', id: 'CA_psv_new', label: 'Programme de la Sécurité de la vieillesse' },
  { key: 'federal-medical-expenses', id: 'CA_medic_new', label: 'Supplément remboursable pour frais médicaux' },
  { key: 'contributions', id: 'Cotisation_new', label: 'Cotisations' },
  { key: 'ei', id: 'CA_ae_new', label: 'Assurance-emploi' },
  { key: 'qpip', id: 'QC_rqap_new', label: 'Régime québécois d’assurance parentale (RQAP)' },
  { key: 'qpip-rate-reduction', id: 'QC_rqap_new_bonif', label: 'Réduction du taux de cotisation au RQAP' },
  { key: 'qpp', id: 'CA_rrq_new', label: 'Régime de rentes du Québec (RRQ)' },
  { key: 'qpp-rate-reduction', id: 'CA_rrq_new_bonif', label: 'Réduction du taux de cotisation au RRQ' },
  { key: 'health-services-fund', id: 'QC_fss_new', label: 'Fonds des services de santé' },
  { key: 'drug-insurance', id: 'QC_ramq_new', label: 'Régime d’assurance médicaments du Québec' },
  { key: 'childcare-fees', id: 'Frais_garde_new', label: 'Frais de garde' },
];

const BLOCKS = ['#bouton-blocQC', '#bouton-blocFED', '#bouton-blocCOT'];

export const flow: Flow = {
  name: 'finances-quebec-revenu-disponible',
  url: 'https://www.finances.gouv.qc.ca/ministere/outils_services/outils_calcul/revenu_disponible/outil_revenu.asp',
  description: 'Disposable income calculator of the Ministère des Finances du Québec: a person living alone or a couple without children, column 2026.',

  inputsOf(referenceCase, adult) {
    wholeHousehold(referenceCase, 'finances-quebec-revenu-disponible', adult);
    if (referenceCase.side !== 'gatineau' || (referenceCase.adults.length === 1 && !referenceCase.livesAlone)) {
      throw new CaptureError(
        'invalid-argument',
        `The flow finances-quebec-revenu-disponible covers a person living alone or a couple in Quebec, and ${referenceCase.id} is not one.`,
      );
    }
    if (referenceCase.year !== 2026) {
      throw new CaptureError('invalid-argument', `The calculator gives 2025 and 2026, and the flow reads 2026 only, not ${referenceCase.year}.`);
    }
    const adults = referenceCase.adults.length === 1 ? [singleAdult(referenceCase, this.name)] : coupleAdults(referenceCase, this.name);
    for (const one of adults) {
      if (!Number.isInteger(one.employmentIncome)) {
        throw new CaptureError('invalid-argument', `The calculator takes an income in dollars, and ${one.employmentIncome} has cents.`);
      }
    }
    const [first, second] = adults;
    const inputs: FlowInputs =
      second === undefined
        ? { situation: 'Personne vivant seule', income: String(first!.employmentIncome), age: AGE }
        : { situation: 'Couple', income: String(first!.employmentIncome), age: AGE, income2: String(second.employmentIncome), age2: AGE, children: 'Aucun enfant' };
    return inputs;
  },

  async run(page, inputs, record) {
    await page.selectOption('#Situation', inputs['situation'] ?? '');
    await page.fill('#Revenu1', inputs['income'] ?? '');
    await page.fill('#AgeAdulte1', inputs['age'] ?? '');
    await page.press('#AgeAdulte1', 'Tab');
    if (inputs['income2'] !== undefined) {
      await page.fill('#Revenu2', inputs['income2']);
      await page.fill('#AgeAdulte2', inputs['age2'] ?? '');
      await page.press('#AgeAdulte2', 'Tab');
      await page.selectOption('#NbEnfants', { label: inputs['children'] ?? '' });
    }
    for (const block of BLOCKS) {
      await page.click(block);
    }
    // The page computes on each change; wait until the 2026 column shows the result for the income entered. The choice of the number of
    // children first writes 0 in every field, then computes: a household with employment income never has a disposable income of 0.
    await page.waitForFunction(() => !['', '0'].includes((document.querySelector<HTMLInputElement>('#RD_new')?.value ?? '').trim()));
    await record(page);
    const values = await page.evaluate(
      (ids) => ids.map((id) => document.querySelector<HTMLInputElement>(`#${id}`)?.value ?? null),
      FIELDS.map((field) => field.id),
    );
    return FIELDS.map((field, index): FlowAmount => {
      const value = values[index];
      if (value === null || value === undefined) {
        throw new CaptureError('navigation-failed', `No field #${field.id} (${field.label}) on the page of the calculator.`);
      }
      return { key: field.key, label: `${field.label}, 2026`, amount: parseFrenchAmount(value) };
    });
  },
};
