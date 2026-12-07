/* Piste Sport, « D'où vient l'écart » : la proposition (ce que vous recevez, ce que vous payez, et dans chaque bloc un curseur vers la ville où le poste vous laisse plus) et le composant du site aujourd'hui.
 * Chaque montant vient de detail-data.js (l'API) : ce script ne fait que les mettre en forme, les trier et les ranger, comme le simulateur.
 * Le HTML livré contient déjà le navetteur ; choisir un autre foyer réécrit les deux tableaux. */
(function () {
  const D = window.OVGD;
  const nf0 = new Intl.NumberFormat('fr-CA', { maximumFractionDigits: 0 });
  const money = (v) => nf0.format(Math.round(v)).replace(/\s/g, ' ') + ' $';
  const esc = (s) => String(s ?? '').replace(/[&<>"']/g, (c) => `&#${c.charCodeAt(0)};`);
  const levels = { official: 'Officiel', estimate: 'Estimation', 'to-confirm': 'À confirmer' };
  const city = (side) => (side === 'ottawa' ? 'Ottawa' : 'Gatineau');
  /* effect : ce que le poste change à ce qu'il reste à Gatineau moins à Ottawa (l'API, tâche 5.26). */
  const ahead = (effect) => (Math.round(effect) > 0 ? 'gatineau' : Math.round(effect) < 0 ? 'ottawa' : null);
  const sorted = (lines) => lines.slice().sort((a, b) => Math.abs(b.effect) - Math.abs(a.effect));
  const scale = (h) => Math.max(...h.lines.map((l) => Math.abs(l.effect)), Math.abs(h.remaining.gap));
  const dir = (l) => `${l.dir === 'paid' ? 'Payé' : 'Reçu'}, ${levels[l.level].toLowerCase()}`;

  /* 0. Le composant du site aujourd'hui : un axe au centre, une barre qui part vers le côté avantagé. */
  function today(h) {
    const max = scale(h);
    const bar = (effect, lead) => {
      const w = ahead(effect);
      return `<span class="now__bar"><span class="bar bar--${w || 'none'}${lead ? ' bar--lead' : ''}" style="--s: ${(Math.abs(effect) / max).toFixed(4)}">${w ? `<span class="now__amt now__amt--${w}">${money(Math.abs(effect))}</span>` : ''}</span></span>`;
    };
    const row = (name, sub, o, g, effect, cls = '') => `<div class="now__row${cls}">
        <span class="ec-name"><span class="ec-title">${name}</span><span class="ec-dir">${sub}</span></span>
        <span class="time r ec-amt">${o}</span><span class="time r ec-amt">${g}</span>${bar(effect, cls.includes('total'))}
      </div>`;
    return `<div class="now__head" aria-hidden="true"><span>Poste</span><span class="r">Ottawa</span><span class="r">Gatineau</span><span class="now__axis"><span>Ottawa</span><span>Gatineau</span></span></div>
      ${row('Revenu d’emploi brut', 'Le même des deux côtés', money(h.gross), money(h.gross), 0)}
      ${sorted(h.lines).map((l) => row(esc(l.label), dir(l), money(l.o), money(l.g), l.effect)).join('')}
      ${row('Il vous reste', 'Par an', money(h.remaining.ottawa), money(h.remaining.gatineau), h.remaining.gap, ' now__row--total')}`;
  }

  /* La proposition : ce que vous recevez, puis ce que vous payez ; dans chaque bloc, le curseur part du centre vers le montant de la ville où le poste vous laisse plus. */
  function final(h) {
    const max = scale(h);
    const amount = (side, v, w) => `<td class="time fi__amt fi__amt--${side}"${w === side ? ' data-win=""' : ''}><span class="fi__k">${city(side)}</span><span class="fi__v">${money(v)}</span></td>`;
    const bar = (effect, lead) => {
      const w = ahead(effect);
      const s = Math.abs(effect) / max;
      const half = (side) => `<span class="fi__half fi__half--${side}" style="--s: ${s.toFixed(4)}">${w === side ? `<span class="fi__fill${lead ? ' fi__fill--lead' : ''}"></span><span class="fi__gain${s > 0.45 ? ' fi__gain--in' : ''}${lead ? ' fi__gain--lead' : ''} time" aria-hidden="true">+${money(Math.abs(effect))}</span>` : ''}</span>`;
      return `<td class="fi__bar"><span class="fi__track">${half('ottawa')}${half('gatineau')}</span><span class="visually-hidden">${w ? `${money(Math.abs(effect))} de plus à ${city(w)}` : 'Pareil des deux côtés'}</span></td>`;
    };
    const row = (name, sub, o, g, effect, cls = '') => {
      const w = ahead(effect);
      return `<tr class="fi__row${cls}${w ? '' : ' fi__row--even'}">
        <th scope="row" class="fi__name"><span class="ec-title">${name}</span><span class="ec-dir">${sub}</span></th>
        ${amount('ottawa', o, w)}${bar(effect, cls.includes('total'))}${amount('gatineau', g, w)}
      </tr>`;
    };
    const group = (title, rule, rows) => `<tbody>
        <tr class="fi__group"><th colspan="4" scope="rowgroup"><span class="fi__gtitle">${title}</span><span class="fi__grule">${rule}</span></th></tr>
        ${rows}
      </tbody>`;
    const lines = (d) => sorted(h.lines.filter((l) => l.dir === d)).map((l) => row(esc(l.label), levels[l.level], l.o, l.g, l.effect)).join('');
    return `<table class="fi">
      <caption class="visually-hidden">D’où vient l’écart : ce que vous recevez et ce que vous payez de chaque côté, et pour chaque poste la ville où il vous laisse plus</caption>
      <thead><tr><th scope="col">Poste</th><th scope="col" class="fi__h--ottawa">Ottawa</th><th scope="col" class="fi__h--axis"><span class="visually-hidden">Où ce poste vous laisse plus</span></th><th scope="col" class="fi__h--gatineau">Gatineau</th></tr></thead>
      ${group('Ce que vous recevez', 'Le côté qui vous donne le plus l’emporte', row('Revenu d’emploi brut', 'Le même des deux côtés', h.gross, h.gross, 0) + lines('received'))}
      ${group('Ce que vous payez', 'Le côté qui vous coûte le moins l’emporte', lines('paid'))}
      <tfoot>${row('Il vous reste', 'Ce que vous recevez, moins ce que vous payez', h.remaining.ottawa, h.remaining.gatineau, h.remaining.gap, ' fi__row--total')}</tfoot>
    </table>`;
  }

  const views = { today, final };
  function render(code) {
    const h = D[code];
    document.querySelectorAll('[data-view]').forEach((el) => { el.innerHTML = views[el.dataset.view](h); });
    document.querySelectorAll('[data-household]').forEach((b) => b.setAttribute('aria-pressed', String(b.dataset.household === code)));
  }
  document.querySelectorAll('[data-view]').forEach((el) => { if (!el.children.length) el.innerHTML = views[el.dataset.view](D.navetteur); });
  document.addEventListener('click', (e) => {
    const b = e.target.closest('[data-household]');
    if (b) render(b.dataset.household);
  });
})();
