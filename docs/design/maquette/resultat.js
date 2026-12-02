// Maquette du résultat refondu (2 décembre 2026). Les chiffres viennent tous de resultat-data.js, les réponses réelles de
// GET /comparisons des six foyers types ; ce script ne fait que les écrire. Seule exception, notée dans le README : le sens
// de l'effet d'un poste sur ce qu'il reste (l'écart d'un poste payé, retourné), que l'API pourrait servir elle-même.
(() => {
  const DATA = window.RESULTAT_DATA;
  const FORMS = window.RESULTAT_FORMS || {};
  const NBSP = " ";
  const $ = (s, r = document) => r.querySelector(s);
  const esc = (s) => String(s ?? "").replace(/[&<>"']/g, (c) => ({ "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;", "'": "&#39;" })[c]);

  const fmt = new Intl.NumberFormat("fr-CA", { maximumFractionDigits: 0 });
  const fmtCents = new Intl.NumberFormat("fr-CA", { minimumFractionDigits: 2, maximumFractionDigits: 2 });
  const clean = (s) => s.replace(/[\s ]/g, NBSP).replace("-", "−");
  const money = (v) => clean(fmt.format(v)) + NBSP + "$";
  const moneyAbs = (v) => money(Math.abs(v));
  const cents = (v) => clean(fmtCents.format(v)) + NBSP + "$";
  const months = ["janvier", "février", "mars", "avril", "mai", "juin", "juillet", "août", "septembre", "octobre", "novembre", "décembre"];
  const date = (iso) => { const [y, m, d] = iso.split("-").map(Number); return `${d === 1 ? "1er" : d}${NBSP}${months[m - 1]} ${y}`; };

  const LEVEL = { official: "Officiel", estimate: "Estimation", "to-confirm": "À confirmer" };
  const BEDROOMS = { studio: "un studio", "one-bedroom": "un logement d’une chambre", "two-bedrooms": "un logement de deux chambres", "three-bedrooms-or-more": "un logement de trois chambres ou plus" };
  const NOT_COUNTED = {
    childcare: ["Garde des enfants", "aucun enfant en service de garde"],
    rent: ["Loyer", "aucun logement loué déclaré"],
    car: ["Auto", "aucune déclarée"],
    transit: ["Transport en commun", "aucun trajet déclaré"],
  };
  const side = (s) => (s === "ottawa" ? "Ottawa" : "Gatineau");
  const conf = (level) => `<span class="conf conf--${level}">${LEVEL[level]}</span>`;

  // Ce que le poste change à ce qu'il reste à Gatineau par rapport à Ottawa : positif, il pousse vers Gatineau.
  const effect = (line) => (line.direction === "paid" ? -line.gap : line.gap);

  let current = Object.keys(DATA)[0];

  function householdSentence(r) {
    const parts = [];
    const a = r.adults;
    const work = (ad) => (ad.workplace ? `, qui travaille à ${side(ad.workplace)}` : "");
    if (a.length === 1) parts.push(`Une personne, ${money(a[0].employmentIncome)} de revenu d’emploi brut${work(a[0])}`);
    else if (a[1].employmentIncome === 0) parts.push(`Un couple, ${money(a[0].employmentIncome)} de revenu d’emploi brut${work(a[0])} et un adulte sans revenu d’emploi`);
    else parts.push(`Un couple, ${money(a[0].employmentIncome)}${work(a[0])} et ${money(a[1].employmentIncome)}${work(a[1])} de revenus d’emploi bruts`);
    if (r.children.length) {
      const ages = r.children.map((c) => `${c.age}${NBSP}an${c.age > 1 ? "s" : ""}`);
      const care = r.children.filter((c) => c.childcare).length;
      const n = r.children.length;
      parts.push(`${n === 1 ? "un enfant" : `${n} enfants`} (${ages.join(" et ")})${care ? `, ${care === n ? "en garderie" : `${care} en garderie`}` : ""}`);
    } else parts.push("sans enfant");
    if (r.dwelling) parts.push(`locataires d’${BEDROOMS[r.dwelling.bedrooms].replace(/^un /, "un ")}, ${r.dwelling.heatingIncluded ? "chauffage compris" : "chauffage en plus"}, au loyer moyen de chaque ville`);
    if (r.home) parts.push(`propriétaires d’une maison de ${money(r.home.ottawaPrice)} à Ottawa ou de ${money(r.home.gatineauPrice)} à Gatineau`);
    if (r.cars && r.cars.length) parts.push(`${r.cars.length === 1 ? "une auto" : "deux autos"} (${r.cars.map((c) => `${fmt.format(c.annualKilometres).replace(/\s/g, NBSP)}${NBSP}km`).join(" et ")} par an)`);
    const transit = a.find((ad) => ad.transit);
    if (transit) parts.push(`au bureau en transport en commun, ${transit.transit.teleworkDaysPerWeek}${NBSP}jours de télétravail par semaine`);
    return parts.join(", ").replace(/^./, (c) => c.toUpperCase()) + ".";
  }

  function renderPresets() {
    $("#presets").innerHTML = Object.entries(DATA)
      .map(([code, d]) => `<button type="button" data-code="${code}" aria-pressed="${code === current}">${esc(d.name)}</button>`)
      .join("");
  }

  function renderVerdict(r) {
    const g = r.remaining.gap;
    const best = g > 0 ? "gatineau" : g < 0 ? "ottawa" : null;
    $("#verdict-titre").innerHTML = best
      ? `À ${side(best)}, il vous reste <span class="gap">${moneyAbs(g)}</span> de plus par année.`
      : "Il vous reste autant des deux côtés.";
    $("#verdict-lead").innerHTML = best
      ? `Soit <span class="num">${moneyAbs(r.monthlyRemaining.gap)}</span> de plus par mois. Ce qu’il reste : le revenu brut, moins ce que vous payez, plus ce que vous recevez.`
      : "";
    $("#scores").innerHTML = ["ottawa", "gatineau"].map((s) => `
      <div class="score${s === best ? " is-best" : ""}">
        <h2>${side(s)}${s === best ? '<span class="tag">le plus</span>' : ""}</h2>
        <span class="figure">${money(r.remaining[s])}<small>/ an</small></span>
        <span class="per-month">${money(r.monthlyRemaining[s])} par mois</span>
        <span class="keep" aria-hidden="true"><span style="width:${((r.remaining[s] / r.grossIncome) * 100).toFixed(2)}%"></span></span>
      </div>`).join("");
    $("#scores-note").textContent = `La barre : la part du revenu brut de ${money(r.grossIncome)} qu’il vous reste.`;
    $("#bar-verdict").innerHTML = best
      ? `<span class="lbl">Il vous reste</span> <strong>${moneyAbs(g)}</strong> <span>de plus à ${side(best)}</span> <a class="btn btn--small" href="#verdict">Revoir</a>`
      : "";
  }

  function bar(value, max, total = false) {
    if (Math.round(value) === 0) return `<div class="diverge" aria-hidden="true"><span class="zero">aucun écart</span></div>`;
    const w = (Math.abs(value) / max) * (window.matchMedia("(max-width: 52rem)").matches ? 28 : 36);
    const dir = value > 0 ? "to-g" : "to-o";
    const pos = value > 0 ? `left:calc(50% + ${w}% + 6px)` : `right:calc(50% + ${w}% + 6px)`;
    return `<div class="diverge" aria-hidden="true"><span class="b ${dir}" style="width:${w}%"></span><span class="v" style="${pos}">${moneyAbs(value)}</span></div>`;
  }

  function srEffect(value) {
    if (Math.round(value) === 0) return "Aucun écart.";
    return `${moneyAbs(value)} de plus vous reste à ${value > 0 ? "Gatineau" : "Ottawa"}.`;
  }

  function renderSheet(r) {
    const lines = [...r.lines].sort((x, y) => Math.abs(effect(y)) - Math.abs(effect(x)));
    const max = Math.max(...lines.map((l) => Math.abs(effect(l))), Math.abs(r.remaining.gap));
    const head = `<div class="sheet-head cols"><span>Poste</span><span class="r">Ottawa</span><span class="r">Gatineau</span><span class="axis-head"><span>Ottawa</span><span>Gatineau</span></span><span></span></div>`;
    const gross = `<div class="row gross"><div class="row-btn cols" role="presentation">
        <span class="row-label"><strong>Revenu d’emploi brut</strong><span class="row-meta">Le même des deux côtés</span></span>
        <span class="amt o"><span class="side">Ottawa</span>${money(r.grossIncome)}</span><span class="amt g"><span class="side">Gatineau</span>${money(r.grossIncome)}</span>
        <div class="diverge" aria-hidden="true"></div><span></span></div></div>`;
    const rows = lines.map((l) => {
      const e = effect(l);
      const lessO = l.direction === "paid" ? l.ottawa < l.gatineau : l.ottawa > l.gatineau;
      const lessG = l.direction === "paid" ? l.gatineau < l.ottawa : l.gatineau > l.ottawa;
      return `<div class="row" data-line="${l.id}">
        <button class="row-btn cols" type="button" aria-expanded="false" aria-controls="d-${l.id}">
          <span class="row-label"><strong>${esc(l.label)}</strong><span class="row-meta"><span>${l.direction === "paid" ? "Payé" : "Reçu"}</span>${conf(l.confidence.level)}</span></span>
          <span class="amt o${lessO ? " is-less" : ""}"><span class="side">Ottawa</span>${money(l.ottawa)}</span>
          <span class="amt g${lessG ? " is-less" : ""}"><span class="side">Gatineau</span>${money(l.gatineau)}</span>
          ${bar(e, max)}<span class="visually-hidden">${srEffect(e)}</span>
          <span class="chev" aria-hidden="true"></span>
        </button>
        <div class="detail" id="d-${l.id}" hidden></div>
      </div>`;
    }).join("");
    const absent = Object.entries(NOT_COUNTED)
      .filter(([id]) => !r.lines.some((l) => l.id === id) && !(id === "rent" && r.home))
      .map(([, [label, why]]) => `${label} (${why})`);
    const notCounted = absent.length ? `<p class="not-counted">Non compté : ${absent.join(", ")}.</p>` : "";
    const total = `<div class="row total"><div class="cols">
        <span class="row-label"><strong>Ce qu’il vous reste</strong><span class="row-meta">Par année</span></span>
        <span class="amt o"><span class="side">Ottawa</span>${money(r.remaining.ottawa)}</span><span class="amt g"><span class="side">Gatineau</span>${money(r.remaining.gatineau)}</span>
        ${bar(r.remaining.gap, max, true)}<span></span></div></div>`;
    $("#sheet").innerHTML = head + gross + rows + notCounted + total;
  }

  // Le détail d'un poste : son calcul (les deux côtés côte à côte), ses sources, ses hypothèses.
  const isTotal = (id) => /(^|\.)total(\.|$)/.test(id.replace(/^adult-\d+\./, ""));
  const groupOf = (id) => { const m = id.match(/^adult-(\d+)\./); return m ? `Adulte ${m[1]}` : "Le foyer"; };

  function traceTable(steps, all) {
    const shown = all || steps.length <= 10 ? steps : steps.filter((s, i) => isTotal(s.lineId) || i === steps.length - 1);
    const grouped = new Set(steps.map((s) => groupOf(s.lineId))).size > 1;
    let last = null;
    return `<table><tbody>${shown.map((s) => {
      const g = groupOf(s.lineId);
      const head = grouped && g !== last ? `<tr class="group"><td colspan="2">${g}</td></tr>` : "";
      last = g;
      const form = s.form ? `<span class="form">${esc(FORMS[s.form] || s.form)}${s.formLine ? `, ${esc(s.formLine)}` : ""}</span>` : "";
      return `${head}<tr${isTotal(s.lineId) ? ' class="total"' : ""}><td>${esc(s.label)}${form}</td><td class="num">${cents(s.amount)}</td></tr>`;
    }).join("")}</tbody></table>`;
  }

  function renderDetail(el, l, r, tab = "calc", all = false) {
    const e = effect(l);
    const assumptions = r.assumptions.filter((a) => a.lines && a.lines.includes(l.id));
    const sources = [...l.sources].sort((a, b) => a.authority.localeCompare(b.authority));
    const intro = Math.round(e) === 0
      ? "Ce poste est le même des deux côtés."
      : `Sur ce poste, il vous reste <strong class="num">${moneyAbs(e)}</strong> de plus à ${e > 0 ? "Gatineau" : "Ottawa"} : ${l.direction === "paid" ? `vous y payez moins` : `vous y recevez plus`}.`;
    const long = l.trace.ottawa.length > 10 || l.trace.gatineau.length > 10;
    let body = "";
    if (tab === "calc") {
      body = `<div class="traces">${["ottawa", "gatineau"].map((s) => `<div class="trace"><h4><span>${side(s)}</span><span class="num">${money(l[s])}</span></h4>${traceTable(l.trace[s], all)}</div>`).join("")}</div>
        ${long ? `<button class="more" type="button" data-all="${all ? "0" : "1"}">${all ? "Ne voir que les totaux" : `Voir toutes les lignes (${l.trace.ottawa.length} à Ottawa, ${l.trace.gatineau.length} à Gatineau)`}</button>` : ""}`;
    } else if (tab === "sources") {
      body = `<ul class="sources">${sources.map((s) => {
        const oldest = s.citations.map((c) => c.recordedOn).sort()[0];
        return `<li><span class="auth" title="Autorité ${s.authority}">${s.authority}</span><span><a href="${esc(s.url)}" rel="noopener">${esc(s.title)}</a><br><span class="pub">${esc(s.publisher)} · ${s.citations.length} valeur${s.citations.length > 1 ? "s" : ""} lue${s.citations.length > 1 ? "s" : ""} · relevée${s.citations.length > 1 ? "s" : ""} le ${date(oldest)}</span></span></li>`;
      }).join("")}</ul>`;
    } else {
      body = assumptions.length ? `<ul class="assumptions">${assumptions.map((a) => `<li>${esc(a.text)}</li>`).join("")}</ul>` : `<p class="muted">Aucune hypothèse propre à ce poste.</p>`;
    }
    el.innerHTML = `<div class="detail-intro"><p>${intro}</p><span>${conf(l.confidence.level)} <span class="muted">· valeur la plus ancienne relevée le ${date(l.confidence.oldestRecordedOn)}</span></span></div>
      <div class="tabs" role="tablist">
        <button role="tab" type="button" data-tab="calc" aria-selected="${tab === "calc"}">Le calcul</button>
        <button role="tab" type="button" data-tab="sources" aria-selected="${tab === "sources"}">Les sources (${sources.length})</button>
        <button role="tab" type="button" data-tab="hyp" aria-selected="${tab === "hyp"}">Les hypothèses (${assumptions.length})</button>
      </div>
      <div role="tabpanel">${body}</div>`;
    el.dataset.tab = tab;
  }

  function renderAside(r) {
    const cards = [];
    if (r.purchase) {
      const p = r.purchase;
      const cheaper = p.gap < 0 ? "Gatineau" : "Ottawa";
      cards.push(`<article class="card">
        <span class="eyebrow">Une seule fois</span><h3>${esc(p.label)}</h3>
        <div class="pair"><div><span class="muted">Ottawa</span><span class="num">${money(p.ottawa)}</span></div><div><span class="muted">Gatineau</span><span class="num">${money(p.gatineau)}</span></div></div>
        <p class="say">L’achat coûte <span class="num">${moneyAbs(p.gap)}</span> de moins à ${cheaper}. ${conf(p.confidence.level)}</p>
        <details><summary>Le calcul</summary><div class="traces" style="margin-top:12px">${["ottawa", "gatineau"].map((s) => `<div class="trace"><h4>${side(s)}</h4>${traceTable(p.trace[s], true)}</div>`).join("")}</div></details>
      </article>`);
    }
    for (const c of r.cashFlows) {
      const adult = r.adults.find((a) => a.number === c.adult);
      const pick = c.trace.filter((t) => /total|balance|solde|transfer|withheld/.test(t.lineId) || /Solde|retenu$|Transfert/.test(t.label));
      cards.push(`<article class="card">
        <span class="eyebrow">Quand l’argent sort</span>
        <h3>Si vous habitez ${side(c.side)} et travaillez à ${side(adult.workplace)}</h3>
        <p class="say">Votre employeur retient l’impôt de sa province : la déclaration rééquilibre au printemps. ${conf(c.confidence.level)}</p>
        <dl>${pick.map((t) => `<dt>${esc(t.label)}</dt><dd>${cents(t.amount)}</dd>`).join("")}</dl>
        <p class="say">Solde à payer au plus tard le <strong>${date(c.balanceDueDate)}</strong>${c.instalmentDueDates.length ? `, acomptes le ${c.instalmentDueDates.map(date).join(", ")}` : ", sans acompte provisionnel"}.</p>
        <details><summary>Les ${c.notes.length} notes de la trésorerie</summary><ul>${c.notes.map((n) => `<li>${esc(n.text)}</li>`).join("")}</ul></details>
      </article>`);
    }
    $("#aside").hidden = cards.length === 0;
    $("#cards").innerHTML = cards.join("");
  }

  function renderCoda(r, d) {
    const det = $("#all-assumptions");
    det.querySelector("summary").textContent = `Toutes les hypothèses de ce calcul (${r.assumptions.length})`;
    det.querySelector("ul").innerHTML = r.assumptions.map((a) => `<li>${esc(a.text)}</li>`).join("");
    $("#edition").textContent = `Données de l’édition 2026, empreinte ${d.response.edition}. Niveaux de confiance au ${date(r.confidenceOn)}. Estimation, pas un avis fiscal.`;
  }

  function renderDrawer(r) {
    const a = r.adults;
    const groups = [
      ["Les adultes", a.map((ad) => `${money(ad.employmentIncome)}${ad.workplace ? `, travaille à ${side(ad.workplace)}` : ""}`).join(" · ")],
      ["Les enfants", r.children.length ? r.children.map((c) => `${c.age}${NBSP}an${c.age > 1 ? "s" : ""}${c.childcare ? ", en garderie" : ""}`).join(" · ") : "Aucun"],
      ["Le logement", r.dwelling ? "Locataire, moyenne de chaque ville" : r.home ? "Propriétaire" : "Non compté"],
      ["Les déplacements", `${r.cars ? r.cars.length : 0} auto${r.cars && r.cars.length > 1 ? "s" : ""}${a.some((ad) => ad.transit) ? ", transport en commun" : ""}`],
    ];
    $("#drawer-body").innerHTML = groups.map(([t, v], i) => `<details${i === 0 ? " open" : ""}><summary><strong>${i + 1}. ${t}</strong><span>${esc(v)}</span></summary><p class="placeholder">Ici, les champs actuels de ce groupe, inchangés.</p></details>`).join("");
  }

  function render() {
    const d = DATA[current];
    const r = d.response;
    renderPresets();
    $("#household-sentence").innerHTML = householdSentence(r);
    renderVerdict(r);
    renderSheet(r);
    renderAside(r);
    renderCoda(r, d);
    renderDrawer(r);
  }

  document.addEventListener("click", (ev) => {
    const t = ev.target.closest("button, [data-close]");
    if (!t) return;
    if (t.dataset.code) { current = t.dataset.code; render(); return; }
    if (t.id === "edit") { $("#drawer").showModal(); return; }
    if (t.id === "share") { t.textContent = "Lien copié"; setTimeout(() => (t.textContent = "Copier le lien"), 1500); return; }
    if (t.hasAttribute("data-close")) { $("#drawer").close(); return; }
    const row = t.closest(".row[data-line]");
    if (!row) return;
    const r = DATA[current].response;
    const line = r.lines.find((l) => l.id === row.dataset.line);
    const detail = row.querySelector(".detail");
    if (t.classList.contains("row-btn")) {
      const open = t.getAttribute("aria-expanded") !== "true";
      t.setAttribute("aria-expanded", String(open));
      row.classList.toggle("is-open", open);
      detail.hidden = !open;
      if (open) renderDetail(detail, line, r);
    } else if (t.dataset.tab) {
      renderDetail(detail, line, r, t.dataset.tab);
    } else if (t.dataset.all) {
      renderDetail(detail, line, r, "calc", t.dataset.all === "1");
    }
  });

  // Le verdict passe dans la barre quand il sort de l'écran.
  new IntersectionObserver(([e]) => {
    const on = !e.isIntersecting && e.boundingClientRect.top < 0;
    $("#bar-verdict").classList.toggle("is-on", on);
    $("#bar").classList.toggle("has-verdict", on);
  }, { rootMargin: "-60px 0px 0px 0px" }).observe($("#scores"));

  const q = new URLSearchParams(location.search).get("foyer") || location.hash.slice(1);
  if (q && DATA[q]) current = q;
  render();
  const open = new URLSearchParams(location.search).get("poste");
  if (open) document.querySelector(`.row[data-line="${open}"] .row-btn`)?.click();
})();
