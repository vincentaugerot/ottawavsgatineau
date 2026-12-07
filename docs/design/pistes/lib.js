/* Outils communs aux trois pistes : formats canadiens et choix du foyer. Le site ne calcule rien : chaque montant vient de data.js (l'API). */
(function () {
  const nf = new Intl.NumberFormat('fr-CA', { maximumFractionDigits: 0 });
  const money = (v) => nf.format(Math.round(v)).replace(/\s/g, '\u00a0') + ' $';
  const signed = (v) => (Math.round(v) > 0 ? '+' : Math.round(v) < 0 ? '−' : '') + money(Math.abs(v));
  const levels = { official: 'Officiel', estimate: 'Estimation', 'to-confirm': 'À confirmer' };
  const byCode = (code) => window.OVG.households.find((h) => h.code === code) || window.OVG.households[0];
  const winner = (gap) => (Math.round(gap) > 0 ? 'Gatineau' : Math.round(gap) < 0 ? 'Ottawa' : null);
  const lead = (h) => h.lines.slice().sort((a, b) => Math.abs(b.effect) - Math.abs(a.effect))[0];
  const counts = (h) => h.lines.reduce((c, l) => ((c[l.level] = (c[l.level] || 0) + 1), c), {});
  const listeners = [];
  const state = { code: 'personne-seule' };
  const select = (code) => { state.code = code; listeners.forEach((f) => f(byCode(code))); };
  const onSelect = (f) => listeners.push(f);
  window.OVGLib = { money, signed, levels, byCode, winner, lead, counts, select, onSelect, state };
  document.documentElement.classList.add('js');
})();
