/* Piste Riso : réimprime la page pour le foyer choisi. Le HTML livré contient déjà la Personne seule. */
(function () {
  const L = window.OVGLib;
  const $ = (s) => document.querySelector(s);
  const all = window.OVG.households;

  const plural = (n) => (n === 0 ? 'aucun poste' : n === 1 ? '1 poste' : n + ' postes');

  function renderHouseholds(cur) {
    const box = $('[data-households]');
    if (!box.children.length) box.innerHTML = all.map((h) => {
      const w = L.winner(h.remaining.gap);
      return `<button type="button" class="ledger__row" data-code="${h.code}" aria-pressed="${h.code === cur.code}">
        <span class="ledger__name">${h.name}</span>
        <span class="ledger__num">${L.money(h.remaining.ottawa)}</span>
        <span class="ledger__num">${L.money(h.remaining.gatineau)}</span>
        <span class="ledger__num ledger__gap">${L.signed(Math.abs(h.remaining.gap))} <span class="ledger__side">${w ? 'à ' + w : ''}</span></span>
      </button>`;
    }).join('');
    box.querySelectorAll('.ledger__row').forEach((b) => b.setAttribute('aria-pressed', String(b.dataset.code === cur.code)));
  }

  function renderHero(h) {
    const max = Math.max(h.remaining.ottawa, h.remaining.gatineau);
    $('[data-fig="ottawa"]').textContent = L.money(h.remaining.ottawa);
    $('[data-fig="gatineau"]').textContent = L.money(h.remaining.gatineau);
    $('[data-month="ottawa"]').textContent = L.money(h.monthly.ottawa) + ' par mois';
    $('[data-month="gatineau"]').textContent = L.money(h.monthly.gatineau) + ' par mois';
    $('[data-plate="ottawa"]').style.setProperty('--w', (h.remaining.ottawa / max).toFixed(4));
    $('[data-plate="gatineau"]').style.setProperty('--w', (h.remaining.gatineau / max).toFixed(4));
    const w = L.winner(h.remaining.gap);
    $('[data-gap]').textContent = L.signed(Math.abs(h.remaining.gap));
    $('[data-gap-line]').textContent = w
      ? `par an à ${w} : ${w === 'Gatineau' ? 'le rose' : 'le bleu'} seul, là où les encres ne se croisent pas.`
      : 'Il vous reste autant des deux côtés.';
    $('[data-household-line]').textContent = `${h.name} : ${L.money(h.gross)} de revenu brut par an`;
  }

  function renderLines(h) {
    const rows = h.lines.slice().sort((a, b) => Math.abs(b.effect) - Math.abs(a.effect));
    const max = Math.max(...rows.map((l) => Math.abs(l.effect)));
    $('[data-sheet-caption]').textContent = `Les postes de ${h.name}, du plus gros écart au plus petit`;
    $('[data-lines]').innerHTML = rows.map((l) => {
      const side = l.effect > 0 ? 'gatineau' : 'ottawa';
      const city = l.effect > 0 ? 'Gatineau' : 'Ottawa';
      return `<tr>
        <th scope="row"><span class="sheet__label">${l.label}</span><span class="sheet__dir">${l.dir === 'paid' ? 'Payé' : 'Reçu'}</span></th>
        <td class="r num" data-label="Ottawa">${L.money(l.o)}</td>
        <td class="c"><span class="bar bar--${side}" style="--s: ${(Math.abs(l.effect) / max).toFixed(4)}" aria-hidden="true"></span><span class="sheet__effect">${L.money(Math.abs(l.effect))} de plus à ${city}</span></td>
        <td class="r num" data-label="Gatineau">${L.money(l.g)}</td>
        <td><span class="level level--${l.level}">${L.levels[l.level]}</span></td>
      </tr>`;
    }).join('');
  }

  function renderStatement(h) {
    const l = L.lead(h);
    const city = l.effect > 0 ? 'Gatineau' : 'Ottawa';
    $('[data-statement]').textContent = `${l.label} : il vous reste ${L.money(Math.abs(l.effect))} de plus par an à ${city}.`;
  }

  function renderTrust(h) {
    const c = L.counts(h);
    ['official', 'estimate', 'to-confirm'].forEach((k) => { $(`[data-count="${k}"]`).textContent = plural(c[k] || 0); });
  }

  function render(h) { renderHouseholds(h); renderHero(h); renderLines(h); renderStatement(h); renderTrust(h); }

  document.addEventListener('click', (e) => {
    const b = e.target.closest('.ledger__row');
    if (b) L.select(b.dataset.code);
  });
  L.onSelect(render);
  render(L.byCode(L.state.code));
})();
