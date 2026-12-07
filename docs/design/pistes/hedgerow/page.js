/* Piste Hedgerow : l'étiquette, le mois, le guide des postes et la confiance suivent le foyer choisi. Le HTML livré contient déjà la Personne seule. */
(function () {
  const L = window.OVGLib;
  const $ = (s) => document.querySelector(s);
  const all = window.OVG.households;

  function renderPills(h) {
    const box = $('[data-pills]');
    if (!box.children.length) box.innerHTML = all.map((x) =>
      `<input type="radio" name="household" id="h-${x.code}" value="${x.code}"><label for="h-${x.code}">${x.name}</label>`).join('');
    box.querySelectorAll('input').forEach((i) => { i.checked = i.value === h.code; });
  }

  function renderLabel(h) {
    const w = L.winner(h.remaining.gap);
    $('[data-household-line]').textContent = `${h.name}, ${L.money(h.gross)} brut par an`;
    $('[data-fig="ottawa"]').textContent = L.money(h.remaining.ottawa);
    $('[data-fig="gatineau"]').textContent = L.money(h.remaining.gatineau);
    $('[data-gap-label]').textContent = w ? `De plus à ${w}` : 'Autant des deux côtés';
    $('[data-gap]').textContent = L.money(Math.abs(h.remaining.gap));
    const [a, b] = Math.round(h.monthly.gap) >= 0 ? ['Gatineau', 'Ottawa'] : ['Ottawa', 'Gatineau'];
    $('[data-month]').textContent = `Chaque mois, il reste ${L.money(h.monthly[a.toLowerCase()])} à ${a} et ${L.money(h.monthly[b.toLowerCase()])} à ${b}.`;
  }

  function publishers(l) {
    const s = l.sources.filter((p) => p !== 'Ottawa vs Gatineau');
    if (s.length <= 1) return s.join('');
    return `${s[0]} et ${s.length - 1} autre${s.length - 1 > 1 ? 's' : ''}`;
  }

  function renderLines(h) {
    const rows = h.lines.slice().sort((a, b) => Math.abs(b.effect) - Math.abs(a.effect));
    const max = Math.abs(rows[0].effect);
    $('[data-lines]').innerHTML = rows.map((l) => {
      const city = l.effect > 0 ? 'Gatineau' : 'Ottawa';
      return `<li class="entry">
        <div class="entry__name"><h3>${l.label}</h3><p class="entry__by">${publishers(l)}</p></div>
        <dl class="entry__amounts">
          <div><dt>Ottawa</dt><dd>${L.money(l.o)}</dd></div>
          <div><dt>Gatineau</dt><dd>${L.money(l.g)}</dd></div>
        </dl>
        <div class="entry__effect">
          <span class="trace trace--${city.toLowerCase()}" style="--s: ${(Math.abs(l.effect) / max).toFixed(4)}" aria-hidden="true"></span>
          <p>${L.money(Math.abs(l.effect))} de plus à ${city}</p>
          <p class="entry__level">${l.dir === 'paid' ? 'Payé' : 'Reçu'}, ${L.levels[l.level].toLowerCase()}</p>
        </div>
      </li>`;
    }).join('');
  }

  function renderTrust(h) {
    const c = L.counts(h);
    ['official', 'estimate', 'to-confirm'].forEach((k) => { $(`[data-count="${k}"]`).textContent = String(c[k] || 0); });
  }

  const render = (h) => { renderPills(h); renderLabel(h); renderLines(h); renderTrust(h); };
  document.addEventListener('change', (e) => { if (e.target.name === 'household') L.select(e.target.value); });
  L.onSelect(render);
  render(L.byCode(L.state.code));
})();
