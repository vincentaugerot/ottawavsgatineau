/* Piste Sport, écrans du site : la feuille de résultat (verdict, postes et leur détail), la trésorerie et les tableaux des quartiers.
 * Chaque montant vient de detail-data.js ou de ../data.js (l'API) : ce script ne fait que les mettre en forme, les trier et les ranger.
 * Le HTML livré contient déjà chaque écran (rendu à l'avance) : le script ne remplit qu'un conteneur vide, puis gère les clics. */
(function () {
  const D = window.OVGD;
  const nf0 = new Intl.NumberFormat('fr-CA', { maximumFractionDigits: 0 });
  const nf2 = new Intl.NumberFormat('fr-CA', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
  const sp = (s) => s.replace(/\s/g, ' ');
  const money = (v) => sp(nf0.format(Math.round(v))) + ' $';
  const cents = (v) => (v < 0 ? '−' : '') + sp(nf2.format(Math.abs(v))) + ' $';
  const esc = (s) => String(s ?? '').replace(/[&<>"']/g, (c) => `&#${c.charCodeAt(0)};`);
  const levels = { official: 'Officiel', estimate: 'Estimation', 'to-confirm': 'À confirmer' };
  const authorities = { A: 'fixe la valeur', B: 'la mesure sans la fixer', C: 'source privée reconnue', D: 'notre estimation' };
  const months = ['janvier', 'février', 'mars', 'avril', 'mai', 'juin', 'juillet', 'août', 'septembre', 'octobre', 'novembre', 'décembre'];
  const day = (iso) => { const [y, m, d] = iso.split('-').map(Number); return `${d === 1 ? '1er' : d} ${months[m - 1]} ${y}`; };
  const city = (side) => (side === 'ottawa' ? 'Ottawa' : 'Gatineau');
  const ahead = (effect) => (Math.round(effect) > 0 ? 'gatineau' : Math.round(effect) < 0 ? 'ottawa' : null);
  const sorted = (lines) => lines.slice().sort((a, b) => Math.abs(b.effect) - Math.abs(a.effect));
  const isTotal = (id) => /(^|\.)total(\.|$)/.test(id.replace(/^adult-\d+\./, ''));
  const summary = (t) => (t.length <= 10 ? t : t.filter((s, i) => i === t.length - 1 || isTotal(s[0])));

  /* Le verdict : la phrase de l'écart, puis le tableau d'affichage des deux côtés. */
  function verdict(h, title) {
    const w = ahead(h.remaining.gap);
    const head = w ? `À ${city(w)}, il vous reste ${money(Math.abs(h.remaining.gap))} de plus par an` : 'Il vous reste autant des deux côtés';
    const cell = (side) => `<div class="board__cell"${w === side ? ' data-lead=""' : ''}>
        <p class="board__city">${city(side)} <span>${side === 'ottawa' ? 'Ontario' : 'Québec'}</span></p>
        <p class="board__fig">${money(h.remaining[side])}</p>
        <p class="board__month"><span class="time">${money(h.monthly[side])}</span> par mois</p>
        <span class="share" style="--s: ${(h.remaining[side] / h.gross).toFixed(4)}" aria-hidden="true"></span>
      </div>`;
    return `<div class="verdict__head">
        <h2 id="verdict-h">${head}</h2>
        <p class="lead">${title}</p>
      </div>
      <div class="board board--sheet">
        <div class="board__score">${cell('ottawa')}${cell('gatineau')}</div>
        <p class="board__note">La barre sous chaque montant : la part du revenu brut de ${money(h.gross)} qui vous reste.</p>
      </div>`;
  }

  /* Une trace, rangée par adulte quand la réponse les préfixe. */
  function traceTable(steps, side, caption) {
    let group = null;
    const rows = steps.map(([id, label, form, line, amount]) => {
      const m = id.match(/^adult-(\d+)\./);
      const g = m ? `Adulte ${m[1]}` : steps.some((s) => /^adult-/.test(s[0])) ? 'Le foyer' : null;
      const head = g && g !== group ? `<tr class="trace__group"><th colspan="3" scope="colgroup">${g}</th></tr>` : '';
      group = g;
      const where = [form, line].filter(Boolean).join(', ');
      return `${head}<tr${isTotal(id) ? ' class="trace__total"' : ''}><th scope="row">${esc(label)}</th><td class="trace__form">${esc(where)}</td><td class="time r">${cents(amount)}</td></tr>`;
    }).join('');
    return `<table class="trace"><caption>${caption}</caption><thead><tr><th scope="col">Ligne</th><th scope="col">Formulaire</th><th scope="col" class="r">Montant</th></tr></thead><tbody>${rows}</tbody></table>`;
  }

  function sources(list) {
    return `<ul class="srcs">${list.map((s) => `<li>
        <span class="srcs__auth" title="Autorité ${s.authority} : ${authorities[s.authority]}">${s.authority}</span>
        <span class="srcs__body"><span class="srcs__pub">${esc(s.publisher)}</span>
        <a href="${esc(s.url)}">${esc(s.title)}</a>
        <span class="srcs__meta">${s.n === 1 ? 'La valeur lue' : `Les ${s.n} valeurs lues`}, relevée${s.n === 1 ? '' : 's'} au plus tard le ${day(s.on)}</span></span>
      </li>`).join('')}</ul>
      <p class="panel__note">Autorité : A fixe la valeur, B la mesure sans la fixer, C est une source privée reconnue, D notre estimation.</p>`;
  }

  function panel(h, l) {
    const w = ahead(l.effect);
    const say = w
      ? `Sur ce poste, il vous reste ${money(Math.abs(l.effect))} de plus à ${city(w)} : vous y ${l.dir === 'paid' ? 'payez moins' : 'recevez plus'}.`
      : 'Ce poste est le même des deux côtés.';
    const hyp = h.assumptions.filter((a) => a.lines.includes(l.id));
    const id = `d-${l.id}`;
    const full = l.trace.ottawa.length > 10 || l.trace.gatineau.length > 10;
    const calc = (mode) => ['ottawa', 'gatineau'].map((side) => traceTable(mode === 'all' ? l.trace[side] : summary(l.trace[side]), side,
      `${city(side)}, ${mode === 'all' ? 'toutes les lignes' : full ? 'les lignes qui comptent' : 'le calcul'}`)).join('');
    return `<div class="panel">
      <div class="panel__top">
        <p class="panel__say">${say}</p>
        <p class="panel__level">${l.dir === 'paid' ? 'Payé' : 'Reçu'} chaque année. Confiance : <span class="level">${levels[l.level]}</span></p>
      </div>
      <div class="tabs" role="tablist" aria-label="Le détail : ${esc(l.label)}">
        <button type="button" role="tab" id="${id}-t1" aria-controls="${id}-p1" aria-selected="true">Le calcul</button>
        <button type="button" role="tab" id="${id}-t2" aria-controls="${id}-p2" aria-selected="false" tabindex="-1">Les sources (${l.sources.length})</button>
        <button type="button" role="tab" id="${id}-t3" aria-controls="${id}-p3" aria-selected="false" tabindex="-1">Les hypothèses (${hyp.length})</button>
      </div>
      <section class="tabpanel" role="tabpanel" id="${id}-p1" aria-labelledby="${id}-t1">
        <h3 class="tabpanel__h">Le calcul</h3>
        <div class="calc" data-calc="summary">${calc('summary')}</div>
        ${full ? `<div class="calc" data-calc="all" hidden>${calc('all')}</div>
        <button type="button" class="more" data-more="Toutes les lignes (${l.trace.ottawa.length} et ${l.trace.gatineau.length})" aria-expanded="false">Toutes les lignes (${l.trace.ottawa.length} et ${l.trace.gatineau.length})</button>` : ''}
      </section>
      <section class="tabpanel" role="tabpanel" id="${id}-p2" aria-labelledby="${id}-t2">
        <h3 class="tabpanel__h">Les sources (${l.sources.length})</h3>${sources(l.sources)}
      </section>
      <section class="tabpanel" role="tabpanel" id="${id}-p3" aria-labelledby="${id}-t3">
        <h3 class="tabpanel__h">Les hypothèses (${hyp.length})</h3>
        ${hyp.length ? `<ul class="hyp">${hyp.map((a) => `<li>${esc(a.text)}</li>`).join('')}</ul>` : '<p>Aucune hypothèse propre à ce poste.</p>'}
      </section>
    </div>`;
  }

  /* D'où vient l'écart : une rangée par poste, dépliable, la plus grosse ouverte. */
  function splits(h, notCounted) {
    const rows = sorted(h.lines);
    const max = Math.max(...rows.map((l) => Math.abs(l.effect)), Math.abs(h.remaining.gap));
    const bar = (effect, cls = '') => {
      const w = ahead(effect);
      return `<span class="bar bar--${w || 'none'}${cls}" style="--s: ${(Math.abs(effect) / max).toFixed(4)}" aria-hidden="true"></span>`;
    };
    const gapText = (effect) => { const w = ahead(effect); return w ? `${money(Math.abs(effect))} de plus à ${city(w)}` : 'Autant des deux côtés'; };
    const items = rows.map((l, i) => `<details class="split" data-line="${l.id}"${i === 0 ? ' open=""' : ''}>
        <summary class="split__row">
          <span class="split__name"><span class="split__title">${esc(l.label)}</span><span class="split__dir">${l.dir === 'paid' ? 'Payé' : 'Reçu'}, ${levels[l.level].toLowerCase()}</span></span>
          <span class="time r split__o"><span class="split__k">Ottawa</span>${money(l.o)}</span>
          <span class="time r split__g"><span class="split__k">Gatineau</span>${money(l.g)}</span>
          <span class="split__bar">${bar(l.effect)}<span class="split__effect">${gapText(l.effect)}</span></span>
          <span class="split__chev" aria-hidden="true"></span>
        </summary>
        ${panel(h, l)}
      </details>`).join('');
    return `<div class="splits__axis" aria-hidden="true"><span></span><span>Ottawa</span><span>Gatineau</span><span class="axis"><span>Laisse plus à Ottawa</span><span>Laisse plus à Gatineau</span></span><span></span></div>
      <div class="split split--fixed"><div class="split__row">
        <span class="split__name"><span class="split__title">Revenu d’emploi brut</span><span class="split__dir">Le même des deux côtés</span></span>
        <span class="time r split__o"><span class="split__k">Ottawa</span>${money(h.gross)}</span><span class="time r split__g"><span class="split__k">Gatineau</span>${money(h.gross)}</span><span class="split__bar">${bar(0)}</span><span></span>
      </div></div>
      ${items}
      ${notCounted ? `<p class="splits__none"><b>Non compté :</b> ${notCounted}</p>` : ''}
      <div class="split split--total"><div class="split__row">
        <span class="split__name"><span class="split__title">Il vous reste</span><span class="split__dir">Par an</span></span>
        <span class="time r split__o"><span class="split__k">Ottawa</span>${money(h.remaining.ottawa)}</span><span class="time r split__g"><span class="split__k">Gatineau</span>${money(h.remaining.gatineau)}</span>
        <span class="split__bar">${bar(h.remaining.gap, ' bar--lead')}<span class="split__effect">${gapText(h.remaining.gap)}</span></span><span></span>
      </div></div>`;
  }

  /* La trésorerie du navetteur, en trois étapes sur une règle : la paie, la déclaration fédérale, celle du Québec. */
  function cash(c) {
    const get = (id) => c.trace.find((s) => s[0] === id);
    const stage = (n, title, step, line, lead) => `<li class="stage"${lead ? ' data-lead=""' : ''}>
        <span class="stage__n">${n}</span><h3 class="stage__title">${title}</h3>
        <p class="stage__fig time">${cents(step[4])}</p><p class="stage__line">${esc(step[1])}. ${line}</p></li>`;
    const wh = get('settlement.federal.tax-withheld'), fed = get('settlement.federal.balance'), qc = get('settlement.quebec.balance');
    return `<ol class="stages">
        ${stage(1, 'Sur la paie', wh, 'Retenu par l’employeur d’Ottawa en 10 paies.')}
        ${stage(2, 'Déclaration fédérale', fed, 'Négatif : un remboursement.')}
        ${stage(3, 'Déclaration du Québec', qc, `${c.instalments.length ? '' : 'Aucun acompte exigé ; '}solde dû le ${day(c.balanceDue)}.`, true)}
      </ol>
      <details class="fold"><summary>Toutes les lignes de la trésorerie (${c.trace.length})</summary>${traceTable(c.trace, c.side, `${city(c.side)}, la paie et les déclarations`)}</details>
      <details class="fold"><summary>Les notes de la trésorerie (${c.notes.length})</summary><ul class="hyp">${c.notes.map((n) => `<li>${esc(n)}</li>`).join('')}</ul></details>
      <details class="fold"><summary>Les sources de la trésorerie (${c.sources.length})</summary>${sources(c.sources)}</details>`;
  }

  function assumptions(h) {
    return `<details class="fold fold--big"><summary>Lire les ${h.assumptions.length} hypothèses de ce calcul</summary><ul class="hyp">${h.assumptions.map((a) => `<li>${esc(a.text)}</li>`).join('')}</ul></details>
      <p class="edition">Données de l’édition 2026, empreinte <span class="time">${D.edition}</span>. Niveaux de confiance au ${day(D.confidenceOn)}.</p>`;
  }

  /* Les tableaux des quartiers : une colonne par nombre de chambres, chaque loyer avec sa cote. */
  const beds = [['studio', 'Studio'], ['one-bedroom', 'Une chambre'], ['two-bedrooms', 'Deux chambres'], ['three-bedrooms-or-more', 'Trois chambres ou plus']];
  const rentCell = (r) => (r ? `<td class="time r">${money(r.rent)}<span class="grade" title="Cote ${r.grade}">${r.grade}</span></td>` : '<td class="r rents__none">·</td>');
  function rentsTable(side) {
    const avg = D.cities.find((c) => c.city === side);
    const hoods = D.hoods.filter((n) => n.city === side).sort((a, b) => a.name.localeCompare(b.name, 'fr'));
    const row = (name, rents, cls) => `<tr${cls ? ` class="${cls}"` : ''}><th scope="row">${name}</th>${beds.map(([k]) => rentCell(rents[k])).join('')}</tr>`;
    return `<table class="rents"><caption class="visually-hidden">Les quartiers et leur loyer mensuel moyen, à ${city(side)}</caption>
      <thead><tr><th scope="col">Quartier</th>${beds.map(([, l]) => `<th scope="col" class="r">${l}</th>`).join('')}</tr></thead>
      <tbody>${row('La moyenne de la ville', avg.rents, 'rents__avg')}${hoods.map((n) => row(`<a href="https://ottawavsgatineau.com/fr/quartiers/${side}/${n.code}/">${esc(n.name)}</a>`, n.rents)).join('')}</tbody></table>`;
  }
  function fixtures() {
    return D.hoods.filter((n) => n.city === 'ottawa' && n.across).map((o) => {
      const g = D.hoods.find((n) => n.city === 'gatineau' && n.code === o.across);
      const side = (n, s) => `<span class="fixture__side"><span class="fixture__city">${city(s)}</span><span class="fixture__name">${esc(n.name)}</span><span class="fixture__rent">${n.rents['one-bedroom'] ? `<span class="time">${money(n.rents['one-bedroom'].rent)}</span>` : 'Non publié'}</span></span>`;
      const href = o.code === 'centre-ville' ? 'face-a-face.html' : `https://ottawavsgatineau.com/fr/quartiers/face-a-face/ottawa-${o.code}-gatineau-${g.code}/`;
      return `<li><a class="fixture" href="${href}">${side(o, 'ottawa')}<span class="fixture__vs" aria-label="face à">vs</span>${side(g, 'gatineau')}</a></li>`;
    }).join('');
  }
  function pairRents() {
    const p = D.pair;
    const o = D.hoods.find((n) => n.city === 'ottawa' && n.code === p.ottawa);
    const g = D.hoods.find((n) => n.city === 'gatineau' && n.code === p.gatineau);
    const max = Math.max(...Object.values(p.gaps).map((x) => Math.abs(x.effect)));
    return `<table class="rents rents--pair"><caption class="visually-hidden">Les loyers des deux quartiers par nombre de chambres</caption>
      <thead><tr><th scope="col">Chambres</th><th scope="col" class="r">Ottawa, par mois</th><th scope="col" class="r">Gatineau, par mois</th><th scope="col">Ce qui vous reste de plus, par an</th></tr></thead>
      <tbody>${beds.map(([k, l]) => {
        const x = p.gaps[k]; const w = x && ahead(x.effect);
        return `<tr><th scope="row">${l}</th>${rentCell(o.rents[k])}${rentCell(g.rents[k])}<td>${x ? `<span class="bar bar--${w}" style="--s: ${(Math.abs(x.effect) / max).toFixed(4)}" aria-hidden="true"></span><span class="rents__gap">${money(Math.abs(x.effect))} à ${city(w)}</span>` : '<span class="rents__gap">Les deux ne publient pas ce loyer</span>'}</td></tr>`;
      }).join('')}</tbody></table>`;
  }

  /* Remplit chaque conteneur vide de la page. */
  const fill = (sel, html) => { document.querySelectorAll(sel).forEach((el) => { if (!el.children.length) el.innerHTML = html(el); }); };
  const sheetOf = (el) => (el.dataset.sheet === 'pair' ? D.pair.sheet : D[el.dataset.sheet]);
  fill('[data-verdict]', (el) => verdict(sheetOf(el), el.dataset.title));
  fill('[data-splits]', (el) => splits(sheetOf(el), el.dataset.none));
  fill('[data-cash]', () => cash(D.navetteur.cashFlows[0]));
  fill('[data-assumptions]', (el) => assumptions(sheetOf(el)));
  fill('[data-rents]', (el) => rentsTable(el.dataset.rents));
  fill('[data-fixtures]', fixtures);
  fill('[data-pair-rents]', pairRents);

  /* Onglets du détail (sans script : les trois parties l'une sous l'autre). */
  document.documentElement.classList.add('js');
  document.addEventListener('click', (e) => {
    const tab = e.target.closest('[role="tab"]');
    if (tab) {
      const list = tab.parentElement;
      list.querySelectorAll('[role="tab"]').forEach((t) => {
        const on = t === tab; t.setAttribute('aria-selected', String(on)); t.tabIndex = on ? 0 : -1;
        document.getElementById(t.getAttribute('aria-controls')).classList.toggle('is-on', on);
      });
      return;
    }
    const more = e.target.closest('[data-more]');
    if (more) {
      const p = more.closest('.tabpanel'); const open = more.getAttribute('aria-expanded') !== 'true';
      p.querySelector('[data-calc="summary"]').hidden = open; p.querySelector('[data-calc="all"]').hidden = !open;
      more.setAttribute('aria-expanded', String(open));
      more.textContent = open ? 'Les lignes qui comptent' : more.dataset.more;
      return;
    }
    const opener = e.target.closest('[data-open-form]');
    if (opener) { document.getElementById('foyer-form').showModal(); return; }
    const closer = e.target.closest('[data-close-form]');
    if (closer) closer.closest('dialog').close();
  });
  document.addEventListener('keydown', (e) => {
    const tab = e.target.closest && e.target.closest('[role="tab"]');
    if (!tab || !['ArrowLeft', 'ArrowRight'].includes(e.key)) return;
    const tabs = [...tab.parentElement.querySelectorAll('[role="tab"]')];
    const next = tabs[(tabs.indexOf(tab) + (e.key === 'ArrowRight' ? 1 : tabs.length - 1)) % tabs.length];
    next.focus(); next.click();
  });
  document.querySelectorAll('.tabs').forEach((list) => {
    const on = list.querySelector('[aria-selected="true"]');
    document.getElementById(on.getAttribute('aria-controls')).classList.add('is-on');
  });
  const mini = document.querySelector('.mini'), board = document.querySelector('[data-verdict]');
  if (mini && board && 'IntersectionObserver' in window) {
    const watch = new IntersectionObserver(([e]) => mini.classList.toggle('is-on', !e.isIntersecting && e.boundingClientRect.top < 0));
    watch.observe(board);
  }
  document.querySelectorAll('form[data-mock]').forEach((f) => f.addEventListener('submit', (e) => {
    e.preventDefault();
    const d = f.closest('dialog'); if (d) d.close();
    const s = f.querySelector('[role="status"]'); if (s) s.textContent = f.dataset.mock;
  }));
})();
