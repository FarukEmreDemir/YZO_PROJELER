from pathlib import Path
from flask import Flask, jsonify, request
import joblib
import pandas as pd

app = Flask(__name__)

BASE_DIR = Path(__file__).resolve().parent
MODEL_PATH = BASE_DIR / "satis_niyet_modeli.joblib"

paket = joblib.load(MODEL_PATH)
preprocessor = paket["preprocessor"]
model = paket["model"]
numeric_cols = paket["numeric_cols"]
categorical_cols = paket["categorical_cols"]
all_cols = numeric_cols + categorical_cols


def tek_oturum_tahmin(veri: dict) -> dict:
  eksik_sutunlar = [col for col in all_cols if col not in veri]
  if eksik_sutunlar:
    raise ValueError(f"Eksik sütunlar: {', '.join(eksik_sutunlar)}")

  # Oran ve süre sütunlarında temel mantık kontrolü
  for oran_col in ["BounceRates", "ExitRates"]:
    val = float(veri[oran_col])
    if not (0.0 <= val <= 1.0):
      raise ValueError(f"{oran_col} değeri 0.0 ile 1.0 arasında olmalıdır.")

  for sure_col in [
      "Administrative_Duration",
      "Informational_Duration",
      "ProductRelated_Duration",
  ]:
    if float(veri[sure_col]) < 0.0:
      raise ValueError(f"{sure_col} değeri negatif olamaz.")

  df_girdi = pd.DataFrame([{col: veri[col] for col in all_cols}])
  X_girdi = preprocessor.transform(df_girdi)
  X_girdi_dense = (
      X_girdi.toarray() if hasattr(X_girdi, "toarray") else X_girdi
  )

  tahmin = int(model.predict(X_girdi_dense)[0])
  olasilik = float(model.predict_proba(X_girdi_dense)[0][1])

  if olasilik >= 0.70:
    seviye = "Yüksek"
  elif olasilik >= 0.40:
    seviye = "Orta"
  else:
    seviye = "Düşük"

  return {
      "satin_alma_tahmini": tahmin,
      "satin_alma_olasiligi": round(olasilik, 4),
      "niyet_seviyesi": seviye,
      "aciklama": (
          "Satın alma niyeti yüksek" if tahmin == 1 else "Satın alma niyeti düşük"
      ),
  }


@app.route("/health", methods=["GET"])
def health():
  return jsonify({
      "status": "ok",
      "model": "Optimize Karar Agaci",
      "beklenen_alan_sayisi": len(all_cols),
  })


@app.route("/predict", methods=["POST"])
def predict():
  veri = request.get_json(silent=True)
  if not isinstance(veri, dict):
    return jsonify({"hata": "Geçerli bir JSON nesnesi gönderin."}), 400
  try:
    sonuc = tek_oturum_tahmin(veri)
    return jsonify(sonuc), 200
  except (ValueError, TypeError) as exc:
    return jsonify({"hata": str(exc)}), 400


@app.route("/predict_batch", methods=["POST"])
def predict_batch():
  veri = request.get_json(silent=True)
  if not isinstance(veri, list) or len(veri) == 0:
    return (
        jsonify({"hata": "Boş olmayan bir JSON oturum listesi gönderin."}),
        400,
    )
  try:
    sonuclar = [
        {"index": i, **tek_oturum_tahmin(item)} for i, item in enumerate(veri)
    ]
    return jsonify({"toplam_oturum": len(sonuclar), "sonuclar": sonuclar}), 200
  except (ValueError, TypeError) as exc:
    return jsonify({"hata": str(exc)}), 400


if __name__ == "__main__":
  app.run(host="127.0.0.1", port=5000, debug=True)