/* Piste Sport : le tableau, le classement et les postes suivent le foyer choisi. Le HTML livré contient déjà la Personne seule. */
(function () {
  const L = window.OVGLib;
  const $ = (s) => document.querySelector(s);
  const ranked = window.OVG.households.slice().sort((a, b) => b.remaining.gap - a.remaining.gap);
  let period = 'year';

  function renderBoard(h) {
    const src = period === 'year' ? h.remaining : h.monthly;
    const unit = period === 'year' ? 'par an' : 'par mois';
    $('[data-fig="ottawa"]').textContent = L.money(src.ottawa);
    $('[data-fig="gatineau"]').textContent = L.money(src.gatineau);
    const w = L.winner(h.remaining.gap);
    document.querySelectorAll('[data-cell]').forEach((c) => c.toggleAttribute('data-lead', w !== null && c.dataset.cell === w.toLowerCase()));
    $('[data-gap]').textContent = L.signed(Math.abs(src.gap));
    $('[data-gap-line]').textContent = w ? `${unit} à ${w}` : 'autant des deux côtés';
    $('[data-household-line]').textContent = `${h.name}, ${L.money(h.gross)} brut par an`;
  }

  function renderStandings(h) {
    const body = $('[data-standings]');
    if (!body.children.length) body.innerHTML = ranked.map((x, i) => {
      const w = L.winner(x.remaining.gap);
      return `<tr data-code="${x.code}">
        <td class="results__rank num">${i + 1}</td>
        <th scope="row"><button type="button" class="results__pick" data-code="${x.code}">${x.name}</button></th>
        <td class="r time">${L.money(x.remaining.ottawa)}</td>
        <td class="r time">${L.money(x.remaining.gatineau)}</td>
        <td class="r time results__gap">${L.signed(Math.abs(x.remaining.gap))}</td>
        <td class="results__side">${w || 'Égalité'}</td>
      </tr>`;
    }).join('');
    body.querySelectorAll('tr').forEach((r) => {
      const on = r.dataset.code === h.code;
      r.toggleAttribute('data-current', on);
      r.querySelector('button').setAttribute('aria-pressed', String(on));
    });
  }

  function renderLines(h) {
    const rows = h.lines.slice().sort((a, b) => Math.abs(b.effect) - Math.abs(a.effect));
    const max = Math.abs(rows[0].effect);
    $('[data-lines-caption]').textContent = `Les postes de ${h.name}`;
    $('[data-splits-lead]').textContent = `${rows[0].label} : la plus grosse part de l’écart, ${L.money(max)} de plus à ${rows[0].effect > 0 ? 'Gatineau' : 'Ottawa'}.`;
    $('[data-lines]').innerHTML = rows.map((l, i) => {
      const side = l.effect > 0 ? 'gatineau' : 'ottawa';
      return `<tr${i === 0 ? ' data-lead' : ''}>
        <th scope="row"><span class="lines__name">${l.label}</span><span class="lines__dir">${l.dir === 'paid' ? 'Payé' : 'Reçu'}</span></th>
        <td class="r time" data-label="Ottawa">${L.money(l.o)}</td>
        <td class="c"><span class="bar bar--${side}" style="--s: ${(Math.abs(l.effect) / max).toFixed(4)}" aria-hidden="true"></span><span class="lines__effect">${L.money(Math.abs(l.effect))} de plus à ${side === 'gatineau' ? 'Gatineau' : 'Ottawa'}</span></td>
        <td class="r time" data-label="Gatineau">${L.money(l.g)}</td>
        <td><span class="level">${L.levels[l.level]}</span></td>
      </tr>`;
    }).join('');
  }

  function renderTrust(h) {
    const c = L.counts(h);
    ['official', 'estimate', 'to-confirm'].forEach((k) => { $(`[data-count="${k}"]`).textContent = String(c[k] || 0); });
  }

  const render = (h) => { renderBoard(h); renderStandings(h); renderLines(h); renderTrust(h); };

  document.addEventListener('click', (e) => { const b = e.target.closest('.results__pick'); if (b) L.select(b.dataset.code); });
  document.querySelectorAll('input[name="period"]').forEach((r) => r.addEventListener('change', () => { period = r.value; renderBoard(L.byCode(L.state.code)); }));
  L.onSelect(render);
  render(L.byCode(L.state.code));
})();
