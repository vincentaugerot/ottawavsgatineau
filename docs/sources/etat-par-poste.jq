# Ce qui reste à contre-vérifier, par poste (tâche 5.13) : lit la réponse de GET /sources?year=<année>, ou d'un de ses filtres
# (&status=captured, &status=disputed...), et compte ses citations par poste du résultat : leur statut de vérification, les
# interprétations 3 sans revue et le niveau du jour que l'API a calculé. Le poste d'une citation est celui du fichier qu'elle cite,
# par son sujet (`income-tax.json`, `rent.json`...) : un fichier de taxes de vente sert aussi à l'énergie, un fichier d'impôt aussi
# aux crédits d'un premier logement, et chacun n'est compté qu'une fois, sous son poste principal. Usage, l'API lancée (section 1
# de contre-verification.md) :
#
#   curl -s "http://localhost:5080/sources?year=2026" | jq -r -f docs/sources/etat-par-poste.jq

def poste:
  (.file | capture("/(?<subject>[a-z-]+)\\.json$").subject) as $subject
  | {
      "payroll": "taxes-and-contributions", "income-tax": "taxes-and-contributions",
      "settlement": "taxes-and-contributions", "withholding": "taxes-and-contributions",
      "childcare": "childcare",
      "benefits": "benefits",
      "rent": "rent",
      "electricity": "electricity-and-heating", "natural-gas": "electricity-and-heating", "energy-use": "electricity-and-heating",
      "household-spending": "sales-tax", "sales-tax": "sales-tax",
      "vehicle": "car", "fuel": "car",
      "transit": "transit",
      "property-tax": "property-tax", "water": "property-tax", "school-tax": "property-tax",
      "land-transfer-tax": "purchase", "transfer-duties": "purchase", "home-buyers": "purchase"
    }[$subject] // $subject;

def count(condition): map(select(condition)) | length;

def row($name):
  {
    poste: $name,
    citations: length,
    captured: count(.verification.status == "captured"),
    counterChecked: count(.verification.status == "counter-checked"),
    reviewed: count(.verification.status == "reviewed"),
    disputed: count(.verification.status == "disputed"),
    interpretation3WithoutReview: count(.interpretation.level == 3 and .verification.status != "reviewed"),
    toConfirm: count(.confidence == "to-confirm"),
    official: count(.confidence == "official"),
    estimate: count(.confidence == "estimate")
  };

[.[].citations[]]
| (group_by(poste) | map(row(.[0] | poste))) + [row("total")]
| (["poste", "citations", "captured", "counter-checked", "reviewed", "disputed", "i3 sans revue", "à confirmer", "officiel", "estimation"] | @tsv),
  (.[] | [.poste, .citations, .captured, .counterChecked, .reviewed, .disputed, .interpretation3WithoutReview, .toConfirm, .official, .estimate] | @tsv)
