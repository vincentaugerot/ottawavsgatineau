import { CaptureError } from '../src/errors.ts';
import { householdAdults, parseFrenchAmount, wholeHousehold, type Flow, type FlowAmount, type FlowInputs, type ReferenceCase } from '../src/flow.ts';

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
 * For a family (task 2.13), it chooses « Famille monoparentale » for a parent alone with its children, or « Couple », then the number of
 * children and, for each child, its age at December 31, its annual childcare fees and its type of place (« Subventionné » or « Non
 * subventionné »). The fees of a place that is not subsidized are its daily rate times its days of the year (261 weekdays in 2026, the
 * number of days the cases write, times the days per week out of five); those of the subsidized places are the rest of the line
 * `childcare.fees` of the case, shared in proportion to their days. The calculator takes whole dollars, at most 15 000 $ per child: the
 * flow enters the fees rounded to the dollar, and 15 000 $ for more.
 */
export const AGE = '40';

/** The weekdays of 2026, the days of a place five days a week in the cases of 2026 (data/reference-cases/README.md). */
export const DAYS_2026 = 261;

/** The most the calculator takes as the childcare fees of one child. */
export const MAXIMUM_FEES = 15000;

const CHILDREN = ['Aucun enfant', 'Un enfant', 'Deux enfants', 'Trois enfants', 'Quatre enfants', 'Cinq enfants'];

/** The annual childcare fees of each child entered in the calculator, in dollars, 0 for a child without childcare. */
export function childcareFeesOf(referenceCase: ReferenceCase): readonly number[] {
  const days = referenceCase.children.map((child) => (child.childcare === null ? 0 : (DAYS_2026 * child.childcare.daysPerWeek) / 5));
  const fees = referenceCase.children.map((child, index) =>
    child.childcare === null || child.childcare.subsidized ? 0 : Math.round((child.childcare.dailyRate ?? 0) * days[index]! * 100) / 100,
  );
  const subsidized = referenceCase.children.map((child) => child.childcare?.subsidized === true);
  const subsidizedDays = days.reduce((total, day, index) => total + (subsidized[index] ? day : 0), 0);
  if (subsidizedDays > 0) {
    const total = referenceCase.lines['childcare.fees'];
    if (total === undefined) {
      throw new CaptureError('invalid-argument', `The flow enters the childcare fees of each child, and ${referenceCase.id} has no line childcare.fees.`);
    }
    const rest = total - fees.reduce((sum, fee) => sum + fee, 0);
    subsidized.forEach((isSubsidized, index) => {
      if (isSubsidized) {
        fees[index] = (rest * days[index]!) / subsidizedDays;
      }
    });
  }
  return fees.map((fee) => Math.min(MAXIMUM_FEES, Math.round(fee)));
}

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
  description: 'Disposable income calculator of the Ministère des Finances du Québec: a person living alone, a parent alone or a couple, with their children and childcare, column 2026.',

  inputsOf(referenceCase, adult) {
    wholeHousehold(referenceCase, 'finances-quebec-revenu-disponible', adult);
    const alone = referenceCase.adults.length === 1;
    if (referenceCase.side !== 'gatineau' || (alone && !referenceCase.livesAlone)) {
      throw new CaptureError(
        'invalid-argument',
        `The flow finances-quebec-revenu-disponible covers a person living alone, a parent alone or a couple in Quebec, and ${referenceCase.id} is not one.`,
      );
    }
    if (referenceCase.year !== 2026) {
      throw new CaptureError('invalid-argument', `The calculator gives 2025 and 2026, and the flow reads 2026 only, not ${referenceCase.year}.`);
    }
    if (referenceCase.children.length >= CHILDREN.length) {
      throw new CaptureError('invalid-argument', `The calculator takes at most ${CHILDREN.length - 1} children, and ${referenceCase.id} has ${referenceCase.children.length}.`);
    }
    const adults = householdAdults(referenceCase, this.name);
    for (const one of adults) {
      if (!Number.isInteger(one.employmentIncome)) {
        throw new CaptureError('invalid-argument', `The calculator takes an income in dollars, and ${one.employmentIncome} has cents.`);
      }
    }
    const [first, second] = adults;
    const fees = childcareFeesOf(referenceCase);
    const children: Record<string, string> = {};
    referenceCase.children.forEach((child, index) => {
      children[`childAge${index + 1}`] = String(child.age);
      children[`childcareFees${index + 1}`] = String(fees[index]);
      children[`childcareType${index + 1}`] = child.childcare?.subsidized === false ? 'Non subventionné' : 'Subventionné';
    });
    const count = CHILDREN[referenceCase.children.length]!;
    if (second === undefined) {
      return referenceCase.children.length === 0
        ? { situation: 'Personne vivant seule', income: String(first!.employmentIncome), age: AGE }
        : { situation: 'Famille monoparentale', income: String(first!.employmentIncome), age: AGE, children: count, ...children };
    }
    const inputs: FlowInputs = { situation: 'Couple', income: String(first!.employmentIncome), age: AGE, income2: String(second.employmentIncome), age2: AGE, children: count, ...children };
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
    }
    if (inputs['children'] !== undefined) {
      await page.selectOption('#NbEnfants', { label: inputs['children'] });
    }
    for (let child = 1; inputs[`childAge${child}`] !== undefined; child++) {
      await page.fill(`#AgeEnfant${child}`, inputs[`childAge${child}`] ?? '');
      await page.press(`#AgeEnfant${child}`, 'Tab');
      await page.fill(`#Frais${child}`, inputs[`childcareFees${child}`] ?? '');
      await page.press(`#Frais${child}`, 'Tab');
      await page.selectOption(`#type_garde${child}`, { label: inputs[`childcareType${child}`] ?? '' });
    }
    for (const block of BLOCKS) {
      await page.click(block);
    }
    // The page computes on each change; wait until the 2026 column shows the result for the household entered, a disposable income that
    // no longer changes. The choice of the number of children first writes 0 in every field, then computes: a household with employment
    // income never has a disposable income of 0.
    await page.waitForFunction(
      () => {
        const shown = (document.querySelector<HTMLInputElement>('#RD_new')?.value ?? '').trim();
        const state = window as unknown as { lastShown?: string; shownSince?: number };
        if (state.lastShown !== shown) {
          state.lastShown = shown;
          state.shownSince = Date.now();
          return false;
        }
        return !['', '0'].includes(shown) && Date.now() - (state.shownSince ?? 0) >= 750;
      },
      undefined,
      { polling: 250 },
    );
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
