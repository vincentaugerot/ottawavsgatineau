// Maquette du simulateur complet (tâche 4.6). Le formulaire écrit la requête de GET /comparisons, paramètre pour paramètre,
// et la relit depuis l'adresse ; le résultat ne vient que des réponses relevées de simulateur-data.js (une photo de l'API).
(() => {
  const D = window.OVG_SIM;
  if (!D) return;
  const $ = (s, r = document) => r.querySelector(s);
  const $$ = (s, r = document) => [...r.querySelectorAll(s)];
  const esc = (s) => String(s ?? "").replace(/[&<>"']/g, (c) => ({ "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;", "'": "&#39;" })[c]);

  // Formats (sur le site : src/format/canadian.ts).
  const money = new Intl.NumberFormat("fr-CA", { style: "currency", currency: "CAD" });
  const whole = new Intl.NumberFormat("fr-CA", { style: "currency", currency: "CAD", maximumFractionDigits: 0 });
  const count = new Intl.NumberFormat("fr-CA");
  const fmt = (n) => money.format(n).replace("-", "−");
  const signed = (n) => (n > 0 ? "+" : n < 0 ? "−" : "") + money.format(Math.abs(n));
  const day = (iso) => new Intl.DateTimeFormat("fr-CA", { day: "numeric", month: "long", year: "numeric", timeZone: "UTC" }).format(new Date(iso + "T00:00:00Z")).replace(/^1 /, "1er ");

  // Textes (sur le site : src/i18n/fr.json, sans chiffre).
  const LEVEL = { official: "Officiel", estimate: "Estimation", "to-confirm": "À confirmer" };
  const AUTHORITY = { A: "fixe la valeur", B: "mesure sans fixer", C: "source privée reconnue", D: "notre estimation" };
  const BEDROOMS = { studio: "Studio", "one-bedroom": "Une chambre", "two-bedrooms": "Deux chambres", "three-bedrooms-or-more": "Trois chambres ou plus" };
  const CITY = { ottawa: "Ottawa", gatineau: "Gatineau" };
  const DIRECTION = { paid: "Payé", received: "Reçu" };
  const ALL_LINES = [
    ["taxes-and-contributions", "Impôts et cotisations", ""],
    ["childcare", "Garde des enfants", "aucun enfant en garde"],
    ["benefits", "Allocations et crédits remboursables", ""],
    ["rent", "Loyer", "aucun logement déclaré"],
    ["electricity-and-heating", "Électricité et chauffage", "aucun logement déclaré"],
    ["sales-tax", "Taxes de vente", ""],
    ["car", "Auto", "aucune déclarée"],
    ["transit", "Transport en commun", "aucun trajet déclaré"],
  ];
  // Question 2 du README : le nom affiché de chaque formulaire, que l'API ne donne pas.
  const FORM = {
    t1: "T1", "t1-schedule-2": "T1 annexe 2", "t1-schedule-5": "T1 annexe 5", "t1-schedule-6": "T1 annexe 6", "t1-schedule-8": "T1 annexe 8", "t1-schedule-10": "T1 annexe 10",
    t2204: "T2204", t778: "T778", "t4127-page-24": "T4127, page 24", "cra-instalments": "ARC, acomptes provisionnels", "rc381-page-5": "RC381, page 5", "rc381-page-6": "RC381, page 6", "rc381-page-8": "RC381, page 8", "rc381-page-9": "RC381, page 9",
    on428: "ON428", "on428-a": "ON428-A", "on-s2": "ON(S2)", "on479-a": "ON479-A", "oeptc-worksheet": "Feuille de calcul du CIOCEIF",
    tp1: "TP-1", "tp1-schedule-b": "TP-1 annexe B", "tp1-schedule-c": "TP-1 annexe C", "tp1-schedule-d": "TP-1 annexe D", "tp1-schedule-p": "TP-1 annexe P", "tp1-schedule-r": "TP-1 annexe R", "tp1-schedule-u": "TP-1 annexe U",
    "tp1-grids": "TP-1, grilles", tp1015f: "TP-1015.F", tp1026: "TP-1026", le35: "LE-35",
  };
  // Question 3 du README : les hypothèses d'un poste, que l'API ne relie pas à leur poste.
  const LINE_ASSUMPTIONS = {
    "taxes-and-contributions": ["workplace.", "adult-1.workplace.", "adult-2.workplace.", "couple.", "children."],
    childcare: ["childcare."], benefits: ["benefits."], rent: ["housing.rent"],
    "electricity-and-heating": ["housing.heating", "housing.energy", "housing.ontario"],
    "sales-tax": ["sales-tax."], car: ["car."], transit: ["transit."],
  };

  // Le foyer du formulaire, tel que l'adresse le porte.
  const adult = () => ({ income: "", workplace: "", transit: false, telework: "2" });
  const child = () => ({ age: "", care: false, days: "5", subsidized: true, rate: "" });
  const parse = (query) => {
    const p = new URLSearchParams(query);
    const s = { year: p.get("year") ?? "", adults: [adult()], children: [], bedrooms: p.get("bedrooms") ?? "", ottawa: p.get("ottawaNeighbourhood") ?? "", gatineau: p.get("gatineauNeighbourhood") ?? "", heating: p.get("heatingIncluded") === "true", cars: p.getAll("car") };
    const [a, b] = [s.adults[0], adult()];
    a.income = p.get("income") ?? "";
    a.workplace = p.get("workplace") ?? "";
    if (p.has("transitTeleworkDays")) { a.transit = true; a.telework = p.get("transitTeleworkDays"); }
    if (p.has("secondIncome") || p.has("secondWorkplace")) {
      b.income = p.get("secondIncome") ?? "";
      b.workplace = p.get("secondWorkplace") ?? "";
      if (p.has("secondTransitTeleworkDays")) { b.transit = true; b.telework = p.get("secondTransitTeleworkDays"); }
      s.adults.push(b);
    }
    s.children = p.getAll("child").map((token) => {
      const [age, days, rate] = token.split(",");
      return { age: age ?? "", care: days !== undefined, days: days ?? "5", subsidized: rate === undefined, rate: rate ?? "" };
    });
    return s;
  };
  const serialize = (s) => {
    const q = [];
    const add = (k, v) => q.push(k + "=" + encodeURIComponent(v).replace(/%2C/gi, ","));
    const [a, b] = s.adults;
    add("year", s.year);
    add("income", a.income);
    if (a.workplace) add("workplace", a.workplace);
    if (b) { add("secondIncome", b.income); if (b.workplace) add("secondWorkplace", b.workplace); }
    s.children.forEach((c) => add("child", !c.care ? c.age : c.subsidized ? `${c.age},${c.days}` : `${c.age},${c.days},${c.rate}`));
    if (s.bedrooms) {
      add("bedrooms", s.bedrooms);
      if (s.ottawa) add("ottawaNeighbourhood", s.ottawa);
      if (s.gatineau) add("gatineauNeighbourhood", s.gatineau);
      add("heatingIncluded", String(s.heating));
    }
    s.cars.forEach((km) => add("car", km));
    if (a.workplace && a.transit) add("transitTeleworkDays", a.telework);
    if (b && b.workplace && b.transit) add("secondTransitTeleworkDays", b.telework);
    return q.join("&");
  };

  let state = parse("");
  let errors = {};
  let response = null;
  let selected = null;
  let fullTrace = false;

  // Le champ de chaque paramètre, pour y afficher son 400.
  const FIELD = { income: "income-0", secondIncome: "income-1", workplace: "workplace-0", secondWorkplace: "workplace-1", transitTeleworkDays: "telework-0", secondTransitTeleworkDays: "telework-1", bedrooms: "bedrooms", ottawaNeighbourhood: "nb-ottawa", gatineauNeighbourhood: "nb-gatineau", heatingIncluded: "heating" };
  const fieldOf = (key) => { const m = /^(child|car)\[(\d+)\]$/.exec(key); return m ? `${m[1]}-${m[2]}` : FIELD[key]; };
  const NAME = { income: "Revenu, adulte 1", secondIncome: "Revenu, adulte 2", workplace: "Lieu de travail, adulte 1", secondWorkplace: "Lieu de travail, adulte 2", transitTeleworkDays: "Télétravail, adulte 1", secondTransitTeleworkDays: "Télétravail, adulte 2", bedrooms: "Logement", ottawaNeighbourhood: "Quartier à Ottawa", gatineauNeighbourhood: "Quartier à Gatineau", heatingIncluded: "Chauffage", year: "Année" };
  const nameOf = (key) => { const m = /^(child|car)\[(\d+)\]$/.exec(key); return m ? `${m[1] === "child" ? "Enfant" : "Auto"} ${Number(m[2]) + 1}` : NAME[key] ?? key; };
  const errorOf = (id) => Object.entries(errors).filter(([k]) => fieldOf(k) === id).flatMap(([, v]) => v);
  const errorHtml = (id) => { const e = errorOf(id); return e.length ? `<p class="field-error" id="${id}-error">${e.map(esc).join(" ")}</p>` : ""; };
  const invalid = (id) => (errorOf(id).length ? ` aria-invalid="true" aria-describedby="${id}-error"` : "");

  const seg = (name, legend, options, value, id, help = "") => `
    <fieldset class="field${errorOf(id).length ? " is-invalid" : ""}" id="${id}"${invalid(id)}>
      <legend>${legend}</legend>
      <div class="seg">${options.map(([v, label], i) => `<input type="radio" name="${name}" id="${name}-${i}" value="${esc(v)}" ${String(value) === String(v) ? "checked" : ""}><label for="${name}-${i}">${label}</label>`).join("")}</div>
      ${help ? `<p class="help">${help}</p>` : ""}${errorHtml(id)}
    </fieldset>`;
  const text = (id, label, value, unit, data, help = "") => `
    <div class="field${errorOf(id).length ? " is-invalid" : ""}">
      <label for="${id}">${label}</label>
      <div class="unit-input"><input id="${id}" type="text" inputmode="numeric" autocomplete="off" value="${esc(value)}" ${data}${invalid(id)}><span aria-hidden="true">${unit}</span></div>
      ${help ? `<p class="help">${help}</p>` : ""}${errorHtml(id)}
    </div>`;
  const neighbourhoods = (city) => D.neighbourhoods.filter((n) => n.city === city && n.bedrooms.includes(state.bedrooms)).sort((x, y) => x.name.localeCompare(y.name, "fr"));
  const select = (city) => {
    const id = `nb-${city}`;
    const value = state[city];
    const list = neighbourhoods(city);
    const known = !value || list.some((n) => n.code === value);
    return `
    <div class="field${errorOf(id).length ? " is-invalid" : ""}">
      <label for="${id}">Quartier à ${CITY[city]}</label>
      <select id="${id}" data-nb="${city}"${invalid(id)}>
        <option value="">La moyenne de la ville</option>
        ${list.map((n) => `<option value="${esc(n.code)}" ${n.code === value ? "selected" : ""}>${esc(n.name)}</option>`).join("")}
        ${known ? "" : `<option value="${esc(value)}" selected>${esc(value)}</option>`}
      </select>${errorHtml(id)}
    </div>`;
  };
  const days = (n, from) => Array.from({ length: n }, (_, i) => [String(i + from), String(i + from)]);
  const ages = Array.from({ length: 18 }, (_, i) => [String(i), i === 0 ? "Moins d’un an" : i === 1 ? "1 an" : `${i} ans`]);

  const renderForm = () => {
    const couple = state.adults.length === 2;
    const adults = state.adults.map((a, i) => `
      <div class="person">
        ${couple ? `<h3 class="sub">Adulte ${i + 1}</h3>` : ""}
        ${text(`income-${i}`, "Revenu d’emploi brut, par an", a.income, "$", `data-adult="${i}" data-k="income"`)}
        ${seg(`work-${i}`, "Lieu de travail", [["", "Du côté où j’habite"], ["ottawa", "À Ottawa"], ["gatineau", "À Gatineau"]], a.workplace, `workplace-${i}`, i === 0 ? "Sans lieu de travail, chaque côté suppose un employeur de sa province." : "")}
        ${a.workplace ? `
          <div class="check"><input type="checkbox" id="transit-${i}" data-adult="${i}" data-k="transit" ${a.transit ? "checked" : ""}><label for="transit-${i}">Va au bureau en transport en commun</label></div>
          ${a.transit ? seg(`tele-${i}`, "Jours de télétravail par semaine", days(6, 0), a.telework, `telework-${i}`) : ""}` : ""}
      </div>`).join("");
    const children = state.children.map((c, i) => {
      const young = c.age !== "" && Number(c.age) <= 5;
      return `
      <div class="person${errorOf(`child-${i}`).length ? " is-invalid" : ""}" id="child-${i}" tabindex="-1">
        <div class="person-head"><h3 class="sub">Enfant ${i + 1}</h3><button type="button" class="linkish" data-remove-child="${i}">Retirer</button></div>
        <div class="field"><label for="age-${i}">Âge au 31 décembre</label>
          <select id="age-${i}" data-child="${i}" data-k="age"><option value="" ${c.age === "" ? "selected" : ""}>Choisir</option>${ages.map(([v, l]) => `<option value="${v}" ${v === c.age ? "selected" : ""}>${l}</option>`).join("")}</select></div>
        ${young ? `
          <div class="check"><input type="checkbox" id="care-${i}" data-child="${i}" data-k="care" ${c.care ? "checked" : ""}><label for="care-${i}">En service de garde</label></div>
          ${c.care ? `
            ${seg(`days-${i}`, "Jours de garde par semaine", days(5, 1), c.days, `days-${i}`)}
            ${seg(`place-${i}`, "La place", [["yes", "Subventionnée"], ["no", "Non subventionnée"]], c.subsidized ? "yes" : "no", `place-${i}`, "À Ottawa, une place du système pancanadien ; à Gatineau, une place à contribution réduite.")}
            ${c.subsidized ? "" : text(`rate-${i}`, "Tarif journalier de la place", c.rate, "$", `data-child="${i}" data-k="rate"`)}` : ""}` : ""}
        ${errorHtml(`child-${i}`)}
      </div>`;
    }).join("");
    const cars = state.cars.map((km, i) => `<div class="${errorOf(`car-${i}`).length ? "is-invalid" : ""}" id="car-${i}" tabindex="-1">${text(`km-${i}`, `Kilométrage annuel, auto ${i + 1}`, km, "km", `data-car="${i}"`)}${errorHtml(`car-${i}`)}</div>`).join("");
    $("[data-fields]").innerHTML = `
      <fieldset class="group"><legend>Les adultes</legend>
        ${seg("adults", "Qui compose le foyer", [["1", "Une personne"], ["2", "Un couple"]], state.adults.length, "adults")}
        ${adults}
      </fieldset>
      <fieldset class="group"><legend>Les enfants</legend>
        ${children || `<p class="help">Aucun enfant déclaré.</p>`}
        ${state.children.length < 10 ? `<button type="button" class="btn btn--small" data-add-child>Ajouter un enfant</button>` : ""}
      </fieldset>
      <fieldset class="group"><legend>Le logement</legend>
        ${seg("bedrooms", "Le logement loué", [["", "Pas de loyer compté"], ...Object.entries(BEDROOMS)], state.bedrooms, "bedrooms")}
        ${state.bedrooms ? `
          <div class="pair">${select("ottawa")}${select("gatineau")}</div>
          <p class="help">Seuls les quartiers où la SCHL publie un loyer de ce nombre de chambres.</p>
          <div class="check${errorOf("heating").length ? " is-invalid" : ""}"><input type="checkbox" id="heating" data-k="heating" ${state.heating ? "checked" : ""}${invalid("heating")}><label for="heating">Chauffage compris dans le loyer</label></div>${errorHtml("heating")}` : ""}
      </fieldset>
      <fieldset class="group"><legend>Les autos</legend>
        ${seg("cars", "Autos du foyer", [["0", "Aucune"], ["1", "Une"], ["2", "Deux"]], state.cars.length, "cars")}
        ${cars}
      </fieldset>`;
    const keys = Object.keys(errors);
    const box = $("[data-errors]");
    box.hidden = keys.length === 0;
    box.innerHTML = keys.length ? `<h3>La comparaison n’a pas pu se faire</h3><ul>${keys.map((k) => `<li><a href="#${fieldOf(k) ?? "foyer"}">${esc(nameOf(k))}</a> : ${errors[k].map(esc).join(" ")}</li>`).join("")}</ul>` : "";
  };

  // Chaque contrôle met le foyer à jour ; un choix qui change la forme du formulaire le redessine.
  const form = $("[data-form]");
  form.addEventListener("input", (e) => {
    const t = e.target;
    if (t.dataset.k === "income") state.adults[t.dataset.adult].income = t.value.replace(/\s/g, "");
    else if (t.dataset.k === "rate") state.children[t.dataset.child].rate = t.value.replace(/\s/g, "").replace(",", ".");
    else if (t.dataset.car !== undefined) state.cars[t.dataset.car] = t.value.replace(/\s/g, "");
    else return;
    share();
  });
  form.addEventListener("change", (e) => {
    const t = e.target;
    const n = t.name ?? "";
    if (n === "adults") state.adults = t.value === "2" ? [state.adults[0], state.adults[1] ?? adult()] : [state.adults[0]];
    else if (n.startsWith("work-")) state.adults[n.slice(5)].workplace = t.value;
    else if (n.startsWith("tele-")) state.adults[n.slice(5)].telework = t.value;
    else if (t.dataset.k === "transit") state.adults[t.dataset.adult].transit = t.checked;
    else if (t.dataset.k === "age") state.children[t.dataset.child].age = t.value;
    else if (t.dataset.k === "care") state.children[t.dataset.child].care = t.checked;
    else if (n.startsWith("days-")) state.children[n.slice(5)].days = t.value;
    else if (n.startsWith("place-")) state.children[n.slice(6)].subsidized = t.value === "yes";
    else if (n === "bedrooms") { state.bedrooms = t.value; state.ottawa = ""; state.gatineau = ""; }
    else if (t.dataset.nb) state[t.dataset.nb] = t.value;
    else if (t.dataset.k === "heating") state.heating = t.checked;
    else if (n === "cars") state.cars = Array.from({ length: Number(t.value) }, (_, i) => state.cars[i] ?? "");
    else return;
    redraw(t.id);
  });
  form.addEventListener("click", (e) => {
    const t = e.target;
    if (t.matches("[data-add-child]")) { state.children.push(child()); redraw(`age-${state.children.length - 1}`); }
    else if (t.dataset.removeChild !== undefined) { state.children.splice(Number(t.dataset.removeChild), 1); redraw(); }
  });
  const redraw = (focus) => { renderForm(); share(); if (focus) document.getElementById(focus)?.focus(); };
  const share = () => { $("[data-share]").value = `https://ottawavsgatineau.com/fr/?${serialize(state)}`; };
  $("[data-copy]").addEventListener("click", () => { $("[data-share]").select(); navigator.clipboard?.writeText($("[data-share]").value); $("[data-status]").textContent = "Lien copié."; });

  // Envoyer : la requête est l'adresse ; la réponse relevée la remplit, un 400 s'affiche par champ.
  const run = (focusErrors) => {
    const query = serialize(state);
    try { history.replaceState(null, "", `?${query}`); } catch { /* file:// */ }
    const found = D.responses[query];
    const status = $("[data-status]");
    if (!found) {
      errors = {};
      status.textContent = "Maquette : cette requête n’a pas été relevée. Le site l’enverrait à l’API depuis le navigateur.";
      $("[data-result]").classList.add("is-stale");
    } else if (found.status === 400) {
      errors = found.body.errors ?? {};
      status.textContent = "";
      $("[data-result]").classList.add("is-stale");
    } else {
      errors = {};
      status.textContent = "";
      response = found.body;
      $("[data-result]").classList.remove("is-stale");
      renderResult(query);
    }
    $("[data-result]").hidden = !response;
    redraw();
    if (focusErrors && Object.keys(errors).length) $("[data-errors]").focus();
    $$("[data-archetype]").forEach((b) => b.setAttribute("aria-pressed", String(b.dataset.archetype === query)));
  };
  form.addEventListener("submit", (e) => { e.preventDefault(); run(true); if (!Object.keys(errors).length && window.innerWidth < 1024) $("#resultat").scrollIntoView(); });

  // Le résultat.
  const levelTag = (c) => `<span class="level level--${c.level}">${LEVEL[c.level] ?? c.level}</span>`;
  const householdText = (r) => {
    const people = r.adults.map((a) => {
      let t = `${whole.format(a.employmentIncome)} par an`;
      if (a.workplace) t += `, employeur à ${CITY[a.workplace]}`;
      if (a.transit) t += `, au bureau en transport en commun, ${a.transit.teleworkDaysPerWeek} jours de télétravail par semaine`;
      return r.adults.length > 1 ? `adulte ${a.number} : ${t}` : t;
    });
    const parts = [`${r.adults.length > 1 ? "Un couple" : "Une personne"}, ${people.join(" ; ")}.`];
    if (r.children.length) parts.push(`Enfants : ${r.children.map((c) => `${c.age === 0 ? "moins d’un an" : c.age === 1 ? "1 an" : `${c.age} ans`}${c.childcare ? `, en garde ${c.childcare.daysPerWeek} jours par semaine, ${c.childcare.subsidized ? "place subventionnée" : `place à ${fmt(c.childcare.dailyRate)} par jour`}` : ""}`).join(" ; ")}.`);
    if (r.dwelling) {
      const nb = (city) => { const code = r.dwelling[`${city}Neighbourhood`]; return code ? D.neighbourhoods.find((n) => n.city === city && n.code === code)?.name ?? code : "moyenne de la ville"; };
      parts.push(`${BEDROOMS[r.dwelling.bedrooms]}, ${nb("ottawa")} à Ottawa, ${nb("gatineau")} à Gatineau, chauffage ${r.dwelling.heatingIncluded ? "compris" : "non compris"}.`);
    }
    if (r.cars?.length) parts.push(`${r.cars.length > 1 ? "Autos" : "Auto"} : ${r.cars.map((c) => `${count.format(c.annualKilometres)} km`).join(" et ")} par an.`);
    return parts.join(" ");
  };
  const sorted = (lines) => [...lines].sort((x, y) => Math.abs(y.gap) - Math.abs(x.gap));

  const renderResult = (query) => {
    const r = response;
    const archetype = D.archetypes.find((a) => a.query === query);
    $("[data-heading]").textContent = archetype ? archetype.name : "Votre foyer";
    $("[data-year]").textContent = `Année ${r.year}`;
    $("[data-household]").textContent = householdText(r);
    $("[data-ro]").textContent = whole.format(r.remaining.ottawa);
    $("[data-rg]").textContent = whole.format(r.remaining.gatineau);
    $("[data-mo]").textContent = fmt(r.monthlyRemaining.ottawa);
    $("[data-mg]").textContent = fmt(r.monthlyRemaining.gatineau);
    const g = r.remaining.gap;
    $("[data-verdict]").innerHTML = g === 0 ? "Il vous reste autant des deux côtés."
      : `À ${g > 0 ? "Gatineau" : "Ottawa"}, il vous reste <span class="num">${fmt(Math.abs(g))}</span> de plus par an, soit <span class="num month-gap">${fmt(Math.abs(r.monthlyRemaining.gap))}</span> par mois.`;
    const lines = sorted(r.lines);
    if (!lines.some((l) => l.id === selected)) selected = lines[0].id;
    $("[data-lines]").innerHTML = `
      <tr class="income"><th scope="row">Revenu d’emploi brut</th><td data-label="Ottawa" class="num">${fmt(r.grossIncome)}</td><td data-label="Gatineau" class="num">${fmt(r.grossIncome)}</td><td data-label="Écart" class="num"></td><td data-label="Confiance"></td></tr>
      ${lines.map((l) => `
      <tr class="${l.id === selected ? "is-selected" : ""}">
        <th scope="row"><button type="button" class="poste" data-line="${esc(l.id)}" aria-controls="detail" aria-pressed="${l.id === selected}">${esc(l.label)}</button><span class="dir dir--${l.direction}">${DIRECTION[l.direction]}</span></th>
        <td data-label="Ottawa" class="num">${fmt(l.ottawa)}</td><td data-label="Gatineau" class="num">${fmt(l.gatineau)}</td>
        <td data-label="Écart" class="num">${signed(l.gap)}</td><td data-label="Confiance">${levelTag(l.confidence)}</td>
      </tr>`).join("")}`;
    $("[data-total]").innerHTML = `<tr><th scope="row">Il vous reste</th><td data-label="Ottawa" class="num">${fmt(r.remaining.ottawa)}</td><td data-label="Gatineau" class="num">${fmt(r.remaining.gatineau)}</td><td data-label="Écart" class="num">${signed(g)}</td><td data-label="Confiance"></td></tr>`;
    const missing = ALL_LINES.filter(([id, , why]) => why && !r.lines.some((l) => l.id === id));
    $("[data-not-counted]").innerHTML = missing.length ? `<strong>Non compté</strong> : ${missing.map(([, label, why]) => `${label} (${why})`).join(" ; ")}.` : "";
    $("[data-not-counted]").hidden = !missing.length;
    renderDetail();
    renderCash();
    $("[data-assumptions]").innerHTML = r.assumptions.map((a) => `<li>${esc(a.text)}</li>`).join("");
    $("[data-assumptions-summary]").textContent = `Lire les ${r.assumptions.length} hypothèses`;
    const edition = `Données de l’édition ${r.edition.years.join(", ")}, empreinte <span class="num">${r.edition.fingerprint.slice(0, 8)}</span>. Niveaux de confiance au ${day(r.confidenceOn)}.`;
    $("[data-edition]").innerHTML = edition;
    $("[data-foot]").innerHTML = `Calculé le ${day(r.confidenceOn)}, données de l’édition ${r.edition.years.join(", ")}, empreinte <span class="num">${r.edition.fingerprint.slice(0, 8)}</span>.`;
  };

  const SUMMARY_AFTER = 10;
  const summaryOf = (trace) => {
    if (trace.length <= SUMMARY_AFTER) return trace;
    return trace.filter((t, i) => { const id = t.lineId.replace(/^adult-\d+\./, ""); return i === trace.length - 1 || id.startsWith("total.") || id.endsWith(".total"); });
  };
  const traceTable = (trace, caption, lastIsTotal = true) => {
    let group = null;
    const grouped = trace.some((t) => /^adult-\d+\./.test(t.lineId));
    const rows = trace.map((t) => {
      const m = /^adult-(\d+)\./.exec(t.lineId);
      const g = m ? `Adulte ${m[1]}` : "Le foyer";
      const head = grouped && g !== group ? `<tr class="group"><th colspan="3" scope="colgroup">${g}</th></tr>` : "";
      group = g;
      const form = t.form ? `${FORM[t.form] ?? t.form}${t.formLine ? `, ${t.formLine}` : ""}` : "";
      const total = /(^|\.)total(\.|$)/.test(t.lineId.replace(/^adult-\d+\./, "")) || (lastIsTotal && t === trace[trace.length - 1]);
      return `${head}<tr class="${total ? "total" : ""}"><td>${esc(t.label)}</td><td class="form">${esc(form)}</td><td class="num">${fmt(t.amount)}</td></tr>`;
    }).join("");
    const table = `<table class="trace"><caption>${caption}</caption><thead><tr><th scope="col">Ligne</th><th scope="col">Formulaire</th><th scope="col" class="num">Montant</th></tr></thead><tbody>${rows}</tbody></table>`;
    return trace.some((t) => t.form) ? table : table.replace('<th scope="col">Formulaire</th>', "").replace(/<td class="form"><\/td>/g, "").replace(/colspan="3"/g, 'colspan="2"');
  };
  const renderDetail = () => {
    const l = response.lines.find((x) => x.id === selected);
    $("[data-detail-title]").textContent = l.label;
    $("[data-detail-level]").innerHTML = `${DIRECTION[l.direction]} chaque année. Confiance : ${levelTag(l.confidence)}`;
    const long = l.trace.ottawa.length > SUMMARY_AFTER || l.trace.gatineau.length > SUMMARY_AFTER;
    for (const side of ["ottawa", "gatineau"]) {
      const trace = fullTrace ? l.trace[side] : summaryOf(l.trace[side]);
      const label = long ? (fullTrace ? `${CITY[side]}, les ${l.trace[side].length} lignes` : `${CITY[side]}, les lignes qui comptent`) : `${CITY[side]}, le calcul`;
      $(`[data-trace="${side}"]`).innerHTML = traceTable(trace, label);
    }
    const more = $("[data-more]");
    more.hidden = !long;
    more.setAttribute("aria-expanded", String(fullTrace));
    more.textContent = fullTrace ? "Voir les lignes qui comptent" : `Voir toutes les lignes (${l.trace.ottawa.length} à Ottawa, ${l.trace.gatineau.length} à Gatineau)`;
    const prefixes = LINE_ASSUMPTIONS[l.id] ?? [];
    const own = response.assumptions.filter((a) => prefixes.some((p) => a.id.startsWith(p)));
    $("[data-line-assumptions]").innerHTML = own.length ? own.map((a) => `<li>${esc(a.text)}</li>`).join("") : `<li class="help">Aucune hypothèse propre à ce poste.</li>`;
    $("[data-line-sources]").innerHTML = l.sources.map((s) => `<tr><td><abbr title="${esc(AUTHORITY[s.authority])}">${s.authority}</abbr></td><td><span class="src-pub">${esc(s.publisher)}</span><a href="${esc(s.url)}" rel="noreferrer">${esc(s.title)}</a></td></tr>`).join("");
    $("[data-line-date]").innerHTML = `${l.sources.length} sources. Valeur la plus ancienne relevée le ${day(l.confidence.oldestRecordedOn)}. Autorité : A fixe la valeur, B la mesure sans la fixer, C est une source privée reconnue, D notre estimation.`;
  };

  const renderCash = () => {
    const flows = response.cashFlows;
    $("[data-cash-section]").hidden = flows.length === 0;
    $("[data-cash]").innerHTML = flows.map((f) => {
      const a = response.adults.find((x) => x.number === f.adult);
      const who = response.adults.length > 1 ? `Adulte ${f.adult}` : "Vous";
      const dates = [
        ...(f.instalmentDueDates.length ? [`Acomptes les ${f.instalmentDueDates.map(day).join(", ")}`] : ["Aucun acompte exigé"]),
        ...(f.balanceDueDate ? [`solde dû le ${day(f.balanceDueDate)}`] : []),
      ].join(" ; ");
      return `
      <article class="sheet cash-flow">
        <div class="sheet-head"><h3>${who}, à ${CITY[f.side]}, employeur à ${CITY[a.workplace]}</h3><p>${levelTag(f.confidence)}</p></div>
        ${traceTable(f.trace, `${CITY[f.side]}, la paie et les déclarations`, false)}
        <p class="due">${dates}.</p>
        <details><summary>Les notes de cette trésorerie</summary><ul class="assumptions">${f.notes.map((n) => `<li>${esc(n.text)}</li>`).join("")}</ul></details>
        <p class="help">${f.sources.length} sources, dont ${esc(f.sources.slice(0, 2).map((s) => s.publisher).filter((v, i, x) => x.indexOf(v) === i).join(" et "))}. Valeur la plus ancienne relevée le ${day(f.confidence.oldestRecordedOn)}.</p>
      </article>`;
    }).join("");
  };

  $("[data-lines]").addEventListener("click", (e) => {
    const b = e.target.closest("[data-line]");
    if (!b) return;
    selected = b.dataset.line;
    fullTrace = false;
    renderResult(serialize(state));
    $("[data-detail-title]").focus();
  });
  $("[data-more]").addEventListener("click", () => { fullTrace = !fullTrace; renderDetail(); });
  const tabs = $$('[role="tab"]');
  const pick = (t) => tabs.forEach((x) => { const on = x === t; x.setAttribute("aria-selected", String(on)); x.tabIndex = on ? 0 : -1; document.getElementById(x.getAttribute("aria-controls")).hidden = !on; });
  tabs.forEach((t, i) => {
    t.addEventListener("click", () => pick(t));
    t.addEventListener("keydown", (e) => { if (e.key === "ArrowRight" || e.key === "ArrowLeft") { const n = tabs[(i + (e.key === "ArrowRight" ? 1 : tabs.length - 1)) % tabs.length]; pick(n); n.focus(); } });
  });

  // Les foyers types, puis l'exemple de 400.
  $("[data-archetypes]").innerHTML = D.archetypes.map((a) => `<li><button type="button" class="chip" data-archetype="${esc(a.query)}" aria-pressed="false" title="${esc(a.description)}">${esc(a.name)}</button></li>`).join("");
  $("[data-archetypes]").addEventListener("click", (e) => { const b = e.target.closest("[data-archetype]"); if (b) { state = parse(b.dataset.archetype); selected = null; run(false); } });
  $("[data-example400]").addEventListener("click", () => { state = parse(D.example400); run(true); });

  // Une adresse ouverte remplit le formulaire ; sans requête, le premier foyer type.
  const opened = location.search.slice(1);
  state = parse(opened && new URLSearchParams(opened).has("income") ? opened : D.archetypes[0].query);
  run(false);
})();
