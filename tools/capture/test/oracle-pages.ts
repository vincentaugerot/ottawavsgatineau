// Local stand-ins of the three calculators that the flows of tools/capture/flows/ fill: the same fields, labels and steps as the real
// pages, with simple formulas instead of the real ones, so that a test of a flow runs without Internet. Each computes from what the flow
// enters, so that a test checks the inputs as well as the amounts read. Each offers the years of the real calculator on 2026-11-28, or
// those of its query string, `?years=2026,2027` (task 5.1), so that a test enters a case of another year.

/**
 * The calculator of the disposable income of the Ministère des Finances du Québec: Quebec tax at 10 % of the income, rounded, of the
 * household (the two incomes of a couple added). The number of children shows, for each child, its age, its fees and its type of place:
 * a childcare credit of 67 % of the fees of the places not subsidized, the fees shown negative, and a child benefit of 1 000 $ a child.
 * Its two years (2025 and 2026, or those of `?years=`) title the page and its two columns: the newer one shows each amount, the older one
 * nine tenths of it.
 */
export const QUEBEC_PAGE = `<!doctype html>
<html lang="fr">
<head><meta charset="utf-8"><title>Calcul de votre revenu disponible (test)</title></head>
<body>
  <h1 id="title">Calcul de votre revenu disponible 2025 et 2026</h1>
  <label for="Situation">Votre situation familiale</label>
  <select id="Situation"><option>Couple</option><option>Personne vivant seule</option><option>Famille monoparentale</option></select>
  <label for="Revenu1">Votre revenu brut de travail</label><input id="Revenu1" type="number" value="50000">
  <label for="AgeAdulte1">Votre âge</label><input id="AgeAdulte1" type="number" value="35">
  <label for="Revenu2">Revenu brut de travail de votre conjoint</label><input id="Revenu2" type="number" value="50000">
  <label for="AgeAdulte2">Âge de votre conjoint</label><input id="AgeAdulte2" type="number" value="35">
  <label for="NbEnfants">Nombre d'enfants</label><select id="NbEnfants"><option value="0">Aucun enfant</option><option value="1">Un enfant</option><option value="2">Deux enfants</option></select>
  <div id="enfants"></div>
  <table>
    <tr><th></th><th id="older">2025</th><th id="newer">2026</th><th>Écart</th></tr>
    <tr><td>Revenu disponible</td><td><input id="RD_old" type="text" readonly></td><td><input id="RD_new" type="text" readonly></td><td></td></tr>
    <tr><td>Régime fiscal du Québec <input id="bouton-blocQC" type="button" value="+"></td><td><input id="QC_total_old" type="text" readonly></td><td><input id="QC_total_new" type="text" readonly></td><td></td></tr>
    <tbody id="blocQC" style="display:none"></tbody>
    <tr><td>Régime fiscal fédéral <input id="bouton-blocFED" type="button" value="+"></td><td><input id="CA_total_old" type="text" readonly></td><td><input id="CA_total_new" type="text" readonly></td><td></td></tr>
    <tbody id="blocFED" style="display:none"></tbody>
    <tr><td>Cotisations <input id="bouton-blocCOT" type="button" value="+"></td><td><input id="Cotisation_old" type="text" readonly></td><td><input id="Cotisation_new" type="text" readonly></td><td></td></tr>
    <tbody id="blocCOT" style="display:none"></tbody>
    <tr><td>Frais de garde</td><td><input id="Frais_garde_old" type="text" readonly value="―"></td><td><input id="Frais_garde_new" type="text" readonly value="―"></td><td></td></tr>
  </table>
  <p>Ce calculateur a été mis à jour le 18 juin 2026.</p>
  <script>
    const [older, newer] = (new URLSearchParams(location.search).get('years') ?? '2025,2026').split(',');
    document.getElementById('title').textContent = 'Calcul de votre revenu disponible ' + older + ' et ' + newer;
    document.getElementById('older').textContent = older;
    document.getElementById('newer').textContent = newer;
    const rows = {
      blocQC: [['Impôt sur le revenu des particuliers', 'QC_impot_new'], ['Aide sociale', 'QC_adr_new'], ['Allocation famille', 'QC_sae_new'],
        ['Supplément pour l’achat de fournitures scolaires', 'SFS_new'], ['Prime au travail', 'QC_pt_new'], ['Crédit pour la solidarité', 'QC_sol_new'],
        ['Versement spécial pour l’épicerie et l’énergie', 'QC_epicerie_new'], ['Crédit d’impôt pour frais de garde d’enfants', 'QC_garde_new'],
        ['Allocation-logement', 'QC_al_new'], ['Crédit d’impôt remboursable pour frais médicaux', 'QC_medic_new'], ['Montant pour le soutien des aînés', 'QC_aines_new']],
      blocFED: [['Impôt sur le revenu des particuliers', 'CA_impot_new'], ['Allocation canadienne pour enfants', 'CA_ace_new'],
        ['Allocation canadienne pour l’épicerie et les besoins essentiels', 'CA_tps_new'], ['Allocation canadienne pour les travailleurs', 'CA_pfrt_new'],
        ['Programme de la Sécurité de la vieillesse', 'CA_psv_new'], ['Supplément remboursable pour frais médicaux', 'CA_medic_new']],
      blocCOT: [['Assurance-emploi', 'CA_ae_new'], ['Régime québécois d’assurance parentale (RQAP)', 'QC_rqap_new'], ['Réduction du taux de cotisation au RQAP', 'QC_rqap_new_bonif'],
        ['Régime de rentes du Québec (RRQ)', 'CA_rrq_new'], ['Réduction du taux de cotisation au RRQ', 'CA_rrq_new_bonif'], ['Fonds des services de santé', 'QC_fss_new'],
        ['Régime d’assurance médicaments du Québec', 'QC_ramq_new']],
    };
    for (const [block, lines] of Object.entries(rows)) {
      document.getElementById(block).innerHTML = lines.map(([label, id]) => '<tr><td>' + label + '</td><td><input id="' + id.replace('_new', '_old') +
        '" type="text" readonly value="―"></td><td><input id="' + id + '" type="text" readonly value="―"></td><td></td></tr>').join('');
      document.getElementById('bouton-' + block).addEventListener('click', () => {
        const body = document.getElementById(block);
        body.style.display = body.style.display === 'none' ? '' : 'none';
      });
    }
    const money = (amount) => (amount < 0 ? '−' : '') + Math.round(Math.abs(amount)).toString().replace(/\\B(?=(\\d{3})+(?!\\d))/g, ' ');
    function compute() {
      const alone = document.getElementById('Situation').value !== 'Couple';
      const income = Number(document.getElementById('Revenu1').value) + (alone ? 0 : Number(document.getElementById('Revenu2').value));
      const set = (id, amount) => {
        document.getElementById(id).value = amount === null ? '―' : money(amount);
        document.getElementById(id.replace('_new', '_old')).value = amount === null ? '―' : money(amount * 0.9);
      };
      const children = Array.from(document.querySelectorAll('#enfants [id^="Frais"]')).map((fees, index) => ({
        fees: Number(fees.value), subsidized: document.getElementById('type_garde' + (index + 1)).value === 'Subventionné' }));
      const fees = children.reduce((total, child) => total + child.fees, 0);
      set('Frais_garde_new', children.length === 0 ? null : -fees);
      set('QC_garde_new', children.length === 0 ? null : children.reduce((total, child) => total + (child.subsidized ? 0 : child.fees * 0.67), 0));
      set('CA_ace_new', children.length === 0 ? null : 1000 * children.length);
      set('QC_impot_new', -income * 0.1);
      set('QC_total_new', -income * 0.1 + (alone ? 500 : 0));
      set('QC_sol_new', alone ? 500 : null);
      set('CA_impot_new', -income * 0.07);
      set('CA_total_new', -income * 0.07);
      set('CA_ae_new', -income * 0.013);
      set('CA_rrq_new', -(income - 3500) * 0.063);
      set('Cotisation_new', -income * 0.013 - (income - 3500) * 0.063);
      set('RD_new', income * 0.83 - 3000 + Number(document.getElementById('AgeAdulte1').value));
    }
    for (const id of ['Situation', 'Revenu1', 'AgeAdulte1', 'Revenu2', 'AgeAdulte2']) {
      document.getElementById(id).addEventListener('input', compute);
      document.getElementById(id).addEventListener('change', compute);
    }
    // As the calculator does, the choice of the number of children first writes 0 in every field, shows the fields of each child, then
    // computes.
    document.getElementById('NbEnfants').addEventListener('change', () => {
      for (const field of document.querySelectorAll('input[readonly]')) field.value = '0';
      const count = Number(document.getElementById('NbEnfants').value);
      document.getElementById('enfants').innerHTML = Array.from({ length: count }, (_, index) => {
        const child = index + 1;
        return '<label for="AgeEnfant' + child + '">Enfant ' + child + '</label><input id="AgeEnfant' + child + '" type="number" value="0">' +
          '<input id="Frais' + child + '" type="number" value="0">' +
          '<select id="type_garde' + child + '"><option>Subventionné</option><option>Non subventionné</option></select>';
      }).join('');
      setTimeout(compute, 300);
    });
    document.getElementById('enfants').addEventListener('change', compute);
  </script>
</body>
</html>`;

/**
 * The tax calculator of TaxTips.ca: a spreadsheet of `XLEW_1_<row>_<column>` fields, federal tax at 10 % of the income, Ontario at 5 %.
 * With « N » to « Are you single? », it computes the spouse too, from its income, in columns 10 (federal) and 12 (provincial, or the
 * total of a line of income), and the spouse amount of each, 16 452 $ less the income of the other. Its tab « Dependants » takes the
 * children and an eligible dependant, whose amounts show in the row of the spouse amount of a single person (16 452 $ and 11 029 $); the
 * childcare deduction of line 21400 shows negative in the total of its line, and the Ontario childcare credit is half of it, negative.
 */
export const TAXTIPS_PAGE = `<!doctype html>
<html lang="en">
<head><meta charset="utf-8"><title>Tax Calculator 2025 and 2026 Canada (test)</title></head>
<body>
  <a href="#sheet-1">Tax</a> <a href="#sheet-2">Dependants</a>
  <div id="sheet-2" style="display:none">
    <table>
      <tr><td>Do you have children age 18 or less at December 31 of the taxation year?</td><td><select id="ChildrenList"><option>N</option><option>Y</option></select></td></tr>
      <tr><td># children age 6 or less</td><td><input id="children6andless" type="text" value="0"></td></tr>
      <tr><td># children age 7 to 16</td><td><input id="kidsfit" type="text" value="0"></td></tr>
      <tr><td># children age 17</td><td><input id="XLEW_2_9_5" type="text" value="0"></td></tr>
      <tr><td>Can you claim a child under 18 as an eligible dependant?</td><td><select id="equivtospouse"><option>N</option><option>Y</option></select></td></tr>
      <tr><td>Child age 18 or less at the end of year</td><td><select id="spouseequiv"><option>N</option><option>Y</option></select></td></tr>
      <tr><td>Age of this child at the end of year</td><td><select id="agechild">${Array.from({ length: 19 }, (_, age) => `<option>${age}</option>`).join('')}</select></td></tr>
      <tr><td>Net income of dependant claimed as equivalent to spouse</td><td><input id="equivnetinc" type="text" value="0"></td></tr>
    </table>
  </div>
  <table id="sheet-1">
    <tr><td>Choose your province</td><td><select id="prov"><option>AB</option><option>ON</option></select></td>
      <td>Choose tax year</td><td><select id="taxyear"></select></td></tr>
    <tr><td>Birth Year &amp; Month</td><td><input id="byear" type="text" value="2000"></td></tr>
    <tr><td>Are you single? (must be "N" to calculate spouse tax)</td><td><select id="single"><option>Y</option><option>N</option></select></td>
      <td>Spouse birth year</td><td><input id="sbyear" type="text" value="2000"></td></tr>
    <tr><td>Are you eligible to claim the Canada Workers' Benefit (CWB)?</td><td><select id="witb"><option>Y</option><option>N</option></select></td>
      <td>Spouse</td><td><select id="witbspouse"><option>Y</option><option>N</option></select></td></tr>
    <tr><td>Do you have dependants or caregiver credits to claim?</td><td><select id="Dependants"><option>N</option><option>Y</option></select></td></tr>
    <tr><td>Employment (T4 box 14)</td><td>10100/10400</td><td><input id="XLEW_1_15_6" type="text" value="0"></td><td><input id="XLEW_1_15_8" type="text" value="0"></td><td><input id="XLEW_1_15_10" type="text" readonly value=" - "></td><td><input id="XLEW_1_15_12" type="text" readonly value=" - "></td></tr>
    <tr><td>Child care costs - not checked to see if exceeding limits</td><td>21400</td><td><input id="XLEW_1_79_6" type="text" value="0"></td><td><input id="XLEW_1_79_8" type="text" value="0"></td><td><input id="XLEW_1_79_10" type="text" readonly value=" - "></td><td><input id="XLEW_1_79_12" type="text" readonly value=" - "></td></tr>
  </table>
  <script>
    // [label, label in a read-only field of column 2?, row, columns and their formulas of the income of the adult and of the other one,
    // null for a single person]
    const lines = [
      ['Deduction for enhanced CPP contributions on employment income', false, 82, { 10: (i) => -i * 0.01 }],
      ['Federal and ON tax before non-refundable tax credits (A) Line 40400', true, 169, { 6: (i) => i * 0.14, 8: (i) => i * 0.0505 }],
      ['Basic personal amount (Fed, MB, NS & YT reduced above certain income levels) Line 30000', false, 170, { 6: () => 16452, 8: () => 12989 }],
      ['Spouse/equivalent, plus family caregiver amt (Fed/YT) if applicable Line 30300/30400', false, 172, { 6: (i, o) => (o === null ? (eligible() ? 16452 : 0) : Math.max(0, 16452 - o)), 8: (i, o) => (o === null ? (eligible() ? 11029 : 0) : Math.max(0, 12132 - o)) }],
      ['Employment insurance Lines 31200', false, 183, { 6: (i) => i * 0.0163, 8: (i) => i * 0.0163 }],
      ['CPP on empl earnings (excluding Enhanced CPP deducted above) Line 30800', false, 184, { 6: (i) => (i - 3500) * 0.0495, 8: (i) => (i - 3500) * 0.0495 }],
      ['Canada employment credit amount (Fed/YT) Line 31260', false, 188, { 6: () => 1501, 8: () => 'n/a in ON' }],
      ['Amounts transferred from spouse Schedule 2 Line 32600', false, 201, { 6: () => 0, 8: () => 0 }],
      ['Subtotal for non-refundable tax credits (B) Line 33500', false, 204, { 6: () => 20000, 8: () => 15000 }],
      ['Line 33800 Non-refundable tax credits @ (B) x', false, 205, { 6: () => -2800, 8: () => -757.5 }],
      ['Tax subtotal before dividend tax credits (A) - (C)', false, 210, { 6: (i) => i * 0.1, 8: (i) => i * 0.05 }],
      ['Ontario provincial surtax', false, 211, { 8: () => 0 }],
      ['Subtotal basic federal tax and ON tax (zero if negative) Line 42900', true, 214, { 6: (i) => i * 0.1, 8: (i) => i * 0.05 }],
      ['Fed Line 42000 Net federal tax', false, 223, { 6: (i) => i * 0.1 }],
      ['Tax reduction - non-refundable, can\\'t exceed tax prior to reduction', false, 226, { 8: () => 0 }],
      ['ON low income individuals and families tax (LIFT) credit - non-refundable', false, 227, { 8: () => -100 }],
      ['Ontario health premium', false, 229, { 8: () => 600 }],
      ['ON refundable CARE childcare credit', false, 234, { 8: (i, o, deduction) => -deduction * 0.5 }],
      ['Provincial or territorial tax (zero if negative) Line 42800', false, 230, { 8: (i) => i * 0.05 + 500 }],
      ['Total federal and ON income taxes (refundable if negative)', true, 260, { 6: (i) => i * 0.15 + 500 }],
      ['CPP & enhanced CPP paid on employment income', false, 263, { 6: (i) => (i - 3500) * 0.0595 }],
      ['EI paid on employment income', false, 264, { 6: (i) => i * 0.0163 }],
      ['Total taxes, clawbacks, CPP/EI premiums', false, 265, { 6: (i) => i * 0.15 + 500 + (i - 3500) * 0.0595 + i * 0.0163 }],
    ];
    // Its two tax years, 2025 and 2026, or those of ?years=.
    const years = (new URLSearchParams(location.search).get('years') ?? '2025,2026').split(',');
    document.getElementById('taxyear').innerHTML = years.map((year) => '<option>' + year + '</option>').join('');
    const sheet = document.getElementById('sheet-1');
    const eligible = () => document.getElementById('Dependants').value === 'Y' && document.getElementById('equivtospouse').value === 'Y' &&
      document.getElementById('spouseequiv').value === 'Y';
    for (const link of document.querySelectorAll('a[href^="#sheet-"]')) {
      link.addEventListener('click', (event) => {
        event.preventDefault();
        for (const id of ['sheet-1', 'sheet-2']) document.getElementById(id).style.display = link.getAttribute('href') === '#' + id ? '' : 'none';
      });
    }
    for (const [label, computed, row, columns] of lines) {
      const tr = document.createElement('tr');
      tr.innerHTML = (computed ? '<td><input id="XLEW_1_' + row + '_2" type="text" readonly value="' + label + '"></td>' : '<td>' + label + '</td>') +
        [6, 8, 10, 12].map((column) => '<td><input id="XLEW_1_' + row + '_' + column + '" type="text" readonly value=" - "></td>').join('');
      sheet.appendChild(tr);
    }
    const english = (amount) => {
      if (typeof amount === 'string') return amount;
      const rounded = Math.round(Math.abs(amount));
      if (rounded === 0) return ' - ';
      const text = rounded.toLocaleString('en-US');
      return amount < 0 ? '(' + text + ')' : text;
    };
    function compute() {
      const ontario = document.getElementById('prov').value === 'ON' && document.getElementById('taxyear').value === years[years.length - 1];
      const income = ontario && document.getElementById('witb').value === 'N' ? Number(document.getElementById('XLEW_1_15_6').value) : 0;
      const couple = document.getElementById('single').value === 'N' && document.getElementById('witbspouse').value === 'N';
      const spouse = couple ? Number(document.getElementById('XLEW_1_15_8').value) : null;
      const deduction = ontario ? Number(document.getElementById('XLEW_1_79_6').value) : 0;
      const spouseDeduction = couple ? Number(document.getElementById('XLEW_1_79_8').value) : 0;
      document.getElementById('XLEW_1_15_10').value = english(income);
      document.getElementById('XLEW_1_15_12').value = english(spouse ?? 0);
      document.getElementById('XLEW_1_79_10').value = english(-deduction);
      document.getElementById('XLEW_1_79_12').value = english(-spouseDeduction);
      for (const [, , row, columns] of lines) {
        for (const [column, formula] of Object.entries(columns)) {
          document.getElementById('XLEW_1_' + row + '_' + column).value = english(formula(income, spouse, deduction));
          if (spouse !== null) {
            document.getElementById('XLEW_1_' + row + '_' + (column === '6' ? 10 : 12)).value = english(formula(spouse, income, spouseDeduction));
          }
        }
      }
    }
    for (const field of document.querySelectorAll('input, select')) field.addEventListener('change', compute);
  </script>
</body>
</html>`;

/**
 * The payroll deductions online calculator of the CRA, its four steps at their paths: per pay, pension contributions at 5.95 % of the pay
 * over 350 $ up to 4 230,45 $ in the year, CPP2 at 4 % of the year-to-date earnings over 74 600 $ up to 85 000 $, EI at 1.63 % up to
 * 68 900 $ of earnings, federal tax at 10 % of the pay and provincial tax at 5 %, Quebec excepted. Like the real one, it refuses a zero in
 * a year-to-date field and starts each new calculation with empty year-to-date fields.
 */
export const PDOC_PAGE = `<!doctype html>
<html lang="fr">
<head><meta charset="utf-8"><title>Calculateur en direct de retenues sur la paie (test)</title></head>
<body>
  <header>Gouvernement du Canada</header>
  <main id="main"></main>
  <script>
    const state = { province: '', frequency: '', year: '', month: '', day: '', salary: '', claim: 'amount', codes: [], ytd: {} };
    const ytdFields = [
      ['pensionable', 'Montant cumulatif annuel des gains ouvrant droit à pension (jusqu\\'au MSGAP)'],
      ['pension', 'Montant cumulatif annuel de la cotisation au RPC'],
      ['second', 'Montant cumulatif annuel de la deuxième cotisation supplémentaire au RPC'],
      ['insurable', 'Montant cumulatif annuel des gains assurables'],
      ['ei', 'Montant cumulatif annuel des cotisations à l\\'AE retenues'],
    ];
    const main = document.getElementById('main');
    const go = (path, render) => { history.pushState(null, '', path); render(); };
    const money = (amount) => amount.toFixed(2).replace('.', ',').replace(/\\B(?=(\\d{3})+(?!\\d))/g, ' ');
    const select = (id, values) => '<select id="' + id + '"><option value="">Sélectionnez</option>' + values.map((value) => '<option value="' + value + '">' + value + '</option>').join('') + '</select>';
    const months = Array.from({ length: 12 }, (_, index) => String(index + 1).padStart(2, '0'));
    const days = Array.from({ length: 31 }, (_, index) => String(index + 1).padStart(2, '0'));
    // The years it offers, 2026 and 2025, or those of ?years=, read when the page loads.
    const years = (new URLSearchParams(location.search).get('years') ?? '2026,2025').split(',');

    function entry() {
      main.innerHTML = '<input type="radio" id="salary" name="calculationType" value="SALARY"><label for="salary">Salaire</label>' +
        '<input type="radio" id="pension" name="calculationType" value="PENSION"><label for="pension">Revenu de pension</label>' +
        '<button class="navigation_button next">Suivant</button>';
      main.querySelector('.next').onclick = () => { if (document.getElementById('salary').checked) go('/pdoc/beta/step1', step1); };
    }
    function step1() {
      main.innerHTML = 'Étape 1 de 4' + select('province', ['ONTARIO', 'QUEBEC']) + select('frequency', ['MONTHLY_12PP', 'TEN_10PP']) +
        select('year', years) + select('month', months) + select('day', days) + '<button class="navigation_button next">Suivant</button>';
      for (const key of ['province', 'frequency', 'year', 'month', 'day']) document.getElementById(key).value = state[key];
      main.querySelector('.next').onclick = () => {
        for (const key of ['province', 'frequency', 'year', 'month', 'day']) state[key] = document.getElementById(key).value;
        if (Object.values(state).slice(0, 5).every((value) => value !== '')) go('/pdoc/beta/step2', step2);
      };
    }
    function step2() {
      main.innerHTML = 'Étape 2 de 4<label for="salaire">Revenu de salaires ou de traitement par période de paie (obligatoire)</label><input id="salaire" type="text">' +
        '<button class="navigation_button next">Suivant</button>';
      main.querySelector('.next').onclick = () => { state.salary = document.getElementById('salaire').value; if (Number(state.salary) > 0) go('/pdoc/beta/step3', step3); };
    }
    function step3() {
      main.innerHTML = 'Étape 3 de 4<input type="radio" id="amounts" name="td1" checked><label for="amounts">Formulaire TD1</label>' +
        '<input type="radio" id="codes" name="td1"><label for="codes">Codes de demande</label><div id="td1"></div>' +
        ytdFields.map(([key, label]) => '<label for="' + key + '">' + label + '</label><input id="' + key + '" type="text"><div class="error" id="error-' + key + '"></div>').join('') +
        '<button class="btn btn-primary">Calculer</button>';
      document.getElementById('codes').onchange = () => {
        document.getElementById('td1').innerHTML = select('federal', ['CLAIM_CODE_0', 'CLAIM_CODE_1']) + (state.province === 'QUEBEC' ? '' : select('provincial', ['CLAIM_CODE_0', 'CLAIM_CODE_1']));
      };
      main.querySelector('button').onclick = () => {
        let valid = true;
        for (const [key] of ytdFields) {
          const value = document.getElementById(key).value.trim();
          const error = document.getElementById('error-' + key);
          error.textContent = '';
          if (value !== '' && !(Number(value) > 0)) { error.textContent = 'Erreur : Seulement une valeur supérieure à zéro sera acceptée dans ce champ.'; valid = false; }
          state.ytd[key] = value === '' ? 0 : Number(value);
        }
        state.codes = Array.from(document.querySelectorAll('#td1 select')).map((field) => field.value);
        if (valid) go('/pdoc/beta/results', results);
      };
    }
    function results() {
      const pay = Number(state.salary);
      const ytd = state.ytd;
      const quebec = state.province === 'QUEBEC';
      const claimed = state.codes.length > 0 && state.codes.every((code) => code === 'CLAIM_CODE_1');
      const pension = Math.max(0, Math.min(Math.round((pay - 350) * 0.0595 * 100) / 100, 4230.45 - ytd.pension));
      const pensionable = Math.min(85000, ytd.pensionable + pay);
      const second = Math.max(0, Math.min(Math.round((pensionable - Math.max(74600, ytd.pensionable)) * 0.04 * 100) / 100, 416 - ytd.second));
      const insurable = Math.min(68900, ytd.insurable + pay);
      const ei = Math.round((insurable - ytd.insurable) * 0.0163 * 100) / 100;
      const federal = claimed ? Math.round(pay * 0.1 * 100) / 100 : 0;
      const provincial = quebec || !claimed ? 0 : Math.round(pay * 0.05 * 100) / 100;
      const plan = quebec ? 'RRQ' : 'RPC';
      const row = (cells) => '<tr>' + cells.map((cell) => '<td>' + cell + '</td>').join('') + '</tr>';
      main.innerHTML = 'Étape 4 de 4<table>' +
        row(['Revenu du salaire ou traitement', '', money(pay), '']) +
        row(['Retenue d\\'impôt fédéral', money(federal), '', '']) +
        row(['Retenue d\\'impôt provincial', money(provincial), '', '']) +
        row(['Retenues pour le ' + plan + (quebec ? ' (1)' : ''), '', money(pension), '']) +
        row(['Retenues pour le ' + plan + '2' + (quebec ? '(1)' : ''), '', money(second), '']) +
        row(['Retenues pour l\\'AE', '', money(ei), '']) +
        row(['Total des retenues', '', '', money(federal + provincial + pension + second + ei)]) +
        '</table><div>Retenues des cotisations supplémentaires du ' + plan + '</div><div>' + money(Math.round(pension / 0.0595 * 0.01 * 100) / 100 + second) + '</div>' +
        '<table>' + row(['Montants cumulatifs annuel', 'Montant inscrit', 'Total pour ce dossier']) +
        row(['Gains ouvrant droit à pension', money(ytd.pensionable), money(pensionable)]) +
        row(['Cotisations au ' + plan, money(ytd.pension), money(ytd.pension + pension)].concat(ytd.pension + pension >= 4230.45 ? ['(Maximum)'] : [])) +
        row(['Cotisations au ' + plan + '2', money(ytd.second), money(ytd.second + second)]) +
        row(['Gains assurables', money(ytd.insurable), money(insurable)]) +
        row(['Cotisations à l\\'AE retenues', money(ytd.ei), money(ytd.ei + ei)]) + '</table>' +
        '<a href="#" id="next">Passer au calcul suivant</a>';
      document.getElementById('next').onclick = (event) => { event.preventDefault(); go('/pdoc/beta/step1', step1); };
    }
    entry();
  </script>
</body>
</html>`;

/**
 * The child and family benefits calculator of the CRA: the page of canada.ca whose link opens the application, then its steps, each a
 * new form whose « Suivant » (#nxt) shows the next one, and the summary. Simple formulas of the family net income (the two net incomes
 * of a couple added), of the rent and of the working income; a family net income over 100 000 $ gets the total alone, without any row,
 * as the calculator does when every benefit is zero. The panel « Information du calcul » repeats the inputs in rows of its own, and the
 * summary ends with a note in an item of a list without columns, « Renseignements supplémentaires », which is not a row. A household with
 * children adds each child on a step of its own, and gets the child benefits by month: 500 $ a child under 6 and 400 $ a child of 6 or
 * more for the Canada child benefit, and 100 $ a child for the Ontario child benefit.
 */
export const CFBC_PAGE = `<!doctype html>
<html lang="fr">
<head><meta charset="utf-8"><title>Calculateur de prestations pour enfants et familles (test)</title></head>
<body>
  <main>
    <h1>Calculateur de prestations pour enfants et familles</h1>
    <p><a href="#" id="start">Démarrez votre calcul</a></p>
  </main>
  <script>
    const main = document.querySelector('main');
    const entered = {};
    const value = (id) => document.getElementById(id)?.value ?? '';
    const checked = (name) => document.querySelector('input[name="' + name + '"]:checked')?.value ?? '';
    const money = (amount) => amount.toFixed(2).replace('.', ',').replace(/\\B(?=(\\d{3})+(?!\\d))/g, '\\u00a0') + '\\u00a0$';
    const radio = (name, id, label) => '<label><input type="radio" name="' + name + '" id="' + id + '" value="' + id.replace(/^.*?(true|false|CANADIAN|\\d{4})$/, '$1') + '">' + label + '</label>';
    const step = (title, body, save, then) => {
      main.innerHTML = '<h1>' + title + '</h1>' + body + '<input type="submit" id="nxt" value="Suivant">';
      document.getElementById('nxt').addEventListener('click', () => { save(); setTimeout(then, 50); });
    };
    // Its two base years, 2025 and 2024, or those of ?years=.
    const years = (new URLSearchParams(location.search).get('years') ?? '2025,2024').split(',');
    const year = () => step("Année d'imposition", years.map((base) => radio('taxYear', 'proc_taxyear_taxYear' + base, base)).join(''),
      () => (entered.taxYear = checked('taxYear')), personal);
    const personal = () => step('Information personnelle',
      radio('residencyStatus', 'proc_personal_residencyStatusCANADIAN', 'Je demeure au Canada') +
      '<select id="province"><option value="">Sélectionnez</option><option value="ON">Ontario</option><option value="QC">Québec</option></select>' +
      '<select id="maritalStatus"><option value="">Sélectionnez</option><option value="MARRIED">Marié(e)</option><option value="SINGLE">Célibataire</option></select>',
      () => Object.assign(entered, { residency: checked('residencyStatus'), province: value('province'), maritalStatus: value('maritalStatus') }), family);
    const couple = () => entered.maritalStatus === 'MARRIED';
    const family = () => step('Renseignements familiales',
      '<select id="numOfChildren"><option>0</option><option>1</option><option>2</option></select><input type="date" id="dateOfBirth">' +
      radio('eligibleForDisabilitySupplement', 'proc_family_eligibleForDisabilitySupplementtrue', 'Oui') +
      radio('eligibleForDisabilitySupplement', 'proc_family_eligibleForDisabilitySupplementfalse', 'Non') +
      (couple() ? '<input type="date" id="spouse_dateOfBirth">' +
        radio('spouse.eligibleForDisabilitySupplement', 'proc_family_spouse_eligibleForDisabilitySupplementtrue', 'Oui') +
        radio('spouse.eligibleForDisabilitySupplement', 'proc_family_spouse_eligibleForDisabilitySupplementfalse', 'Non') : ''),
      () => Object.assign(entered, { children: value('numOfChildren'), birthDate: value('dateOfBirth'), spouseBirthDate: value('spouse_dateOfBirth'), childBirthDates: [] }),
      () => (entered.children === '0' ? financial() : child()));
    const child = () => {
      step("Information de l'enfant", '<input type="date" id="dateOfBirth">' +
        radio('disabled', 'addchld_disabledtrue', 'Oui') + radio('disabled', 'addchld_disabledfalse', 'Non') +
        radio('inSharedCustody', 'addchld_inSharedCustodytrue', 'Oui') + radio('inSharedCustody', 'addchld_inSharedCustodyfalse', 'Non') +
        '<input type="submit" id="addchld_0" value="Ajoutez cet enfant">' +
        (entered.childBirthDates.length === 0 ? '' : "<p>Nombre total d'enfants : " + entered.childBirthDates.length + '</p>'), () => undefined, financial);
      document.getElementById('addchld_0').addEventListener('click', () => {
        if (checked('disabled') === 'false' && checked('inSharedCustody') === 'false') entered.childBirthDates.push(value('dateOfBirth'));
        setTimeout(child, 50);
      });
    };
    const financial = () => step('Information financière',
      '<input type="text" id="netIncome"><input type="text" id="workingIncome">' +
      (couple() ? '<input type="text" id="spouse.netIncome"><input type="text" id="spouse.workingIncome">' : ''),
      () => Object.assign(entered, { netIncome: Number(value('netIncome')), workingIncome: Number(value('workingIncome')), spouseNetIncome: Number(value('spouse.netIncome')) }), ontario);
    const ontario = () => step("Renseignements sur la résidence en Ontario",
      '<input type="text" id="rent"><input type="text" id="propertyTaxes">' +
      radio('northernOntarioResident', 'proc_ontario_northernOntarioResidenttrue', 'Oui') + radio('northernOntarioResident', 'proc_ontario_northernOntarioResidentfalse', 'Non') +
      radio('livingInStudentResidence', 'proc_ontario_livingInStudentResidencetrue', 'Oui') + radio('livingInStudentResidence', 'proc_ontario_livingInStudentResidencefalse', 'Non'),
      () => Object.assign(entered, { rent: Number(value('rent')), northern: checked('northernOntarioResident') }), result);
    const row = (label, amount) => '<li class="list-group-item"><div class="row"><div class="col-xs-7">' + label + '</div><div class="col-xs-5 text-right">' + money(amount) + '</div></div></li>';
    const result = () => {
      const family = entered.netIncome + entered.spouseNetIncome;
      const groceries = Math.round(family) / 100;
      const energy = entered.rent / 1000;
      const salesTax = entered.northern === 'false' ? 10 : 0;
      const advance = entered.workingIncome / 100;
      const young = entered.childBirthDates.filter((date) => Number(date.slice(0, 4)) >= 2020).length;
      const childBenefit = 500 * young + 400 * (entered.childBirthDates.length - young);
      const ontarioChildBenefit = 100 * entered.childBirthDates.length;
      const childRows = entered.childBirthDates.length === 0 ? '' : '<ul>' + row("Montant mensuel d'allocation canadienne pour enfants", childBenefit) +
        row('Montant mensuel de la prestation ontarienne pour enfants', ontarioChildBenefit) + '</ul>';
      const rows = family > 100000 ? childRows : childRows +
        '<ul>' + row('Le montant trimestriel de l’Allocation canadienne pour l’épicerie et les besoins essentiels', groceries) + '</ul>' +
        '<ul>' + row("Montant mensuel de la prestation trillium de l'Ontario", energy + salesTax) +
        row("Montant mensuel du crédit d'impôt de l'Ontario pour les coûts d'énergie et l'impôt foncier", energy) +
        row("Montant mensuel du crédit de taxe de vente de l'Ontario", salesTax) + '</ul>' +
        '<ul>' + row("Montant annuel de l'AACT ", advance) + row('Montant total annuel ', advance) + row("Montant trimestriel de l'AACT (3 versements au total)", advance / 3) + '</ul>';
      const total = (childBenefit + ontarioChildBenefit) * 12 + (family > 100000 ? 0 : groceries * 4 + (energy + salesTax) * 12 + advance);
      main.innerHTML = '<h1 id="wb-cont">Estimé des prestations</h1>' +
        '<details id="results-panel" open><summary>Sommaire des prestations</summary>' +
        '<div class="jumbotron"><h3>' + money(total) + '</h3></div>' + rows +
        '<footer><details open><summary>Renseignements supplémentaires</summary><ul><li class="list-group-item mrgn-tp-md">Vous devriez présenter une demande de prestation même si vous n’y avez pas droit.</li></ul></details></footer></details>' +
        '<details id="client-panel" open><summary>Information du calcul</summary><ul>' +
        '<li class="list-group-item"><div class="row"><div>Année</div><div>' + entered.taxYear + '</div></div></li>' +
        '<li class="list-group-item"><div class="row"><div>Province et territoire de résidence</div><div>' + entered.province + '</div></div></li>' +
        '<li class="list-group-item"><div class="row"><div>Date de naissance</div><div>' + entered.birthDate + '</div></div></li>' +
        '</ul></details><input type="submit" id="results_ntr" value="Recommencer">';
    };
    document.getElementById('start').addEventListener('click', (event) => { event.preventDefault(); year(); });
  </script>
</body>
</html>`;
