from pathlib import Path
import json
import requests

BASE_URL = "http://127.0.0.1:5000"


def main():
    # 1. Servis sağlık kontrolü
    health_resp = requests.get(f"{BASE_URL}/health", timeout=5)
    print("=== /health Yanıtı ===")
    print(health_resp.status_code, json.dumps(health_resp.json(), ensure_ascii=False, indent=2))

    # 2. Tekli oturum testi (Yüksek dönüşüm beklentili oturum)
    yuksek_niyet_oturum = {
        "Administrative": 2,
        "Administrative_Duration": 45.0,
        "Informational": 0,
        "Informational_Duration": 0.0,
        "ProductRelated": 18,
        "ProductRelated_Duration": 1150.0,
        "BounceRates": 0.0,
        "ExitRates": 0.012,
        "PageValues": 32.4,
        "SpecialDay": 0.0,
        "Month": "Nov",
        "OperatingSystems": 2,
        "Browser": 2,
        "Region": 1,
        "TrafficType": 2,
        "VisitorType": "Returning_Visitor",
        "Weekend": 1,
    }

    single_resp = requests.post(f"{BASE_URL}/predict", json=yuksek_niyet_oturum, timeout=5)
    print("\n=== /predict Yanıtı (Tekli Oturum) ===")
    print(single_resp.status_code, json.dumps(single_resp.json(), ensure_ascii=False, indent=2))

    # 3. Toplu oturum testi (Düşük ve yüksek dönüşüm kıyaslaması)
    dusuk_niyet_oturum = {
        "Administrative": 0,
        "Administrative_Duration": 0.0,
        "Informational": 0,
        "Informational_Duration": 0.0,
        "ProductRelated": 2,
        "ProductRelated_Duration": 18.0,
        "BounceRates": 0.15,
        "ExitRates": 0.18,
        "PageValues": 0.0,
        "SpecialDay": 0.0,
        "Month": "Feb",
        "OperatingSystems": 1,
        "Browser": 1,
        "Region": 3,
        "TrafficType": 3,
        "VisitorType": "New_Visitor",
        "Weekend": 0,
    }

    batch_resp = requests.post(
        f"{BASE_URL}/predict_batch",
        json=[yuksek_niyet_oturum, dusuk_niyet_oturum],
        timeout=5,
    )
    print("\n=== /predict_batch Yanıtı (Toplu Karşılaştırma) ===")
    print(batch_resp.status_code, json.dumps(batch_resp.json(), ensure_ascii=False, indent=2))

    # 4. Hatalı veri doğrulama testi (BounceRates > 1.0)
    hatali_oturum = {**dusuk_niyet_oturum, "BounceRates": 1.5}
    err_resp = requests.post(f"{BASE_URL}/predict", json=hatali_oturum, timeout=5)
    print("\n=== /predict Hata Doğrulama Testi ===")
    print(err_resp.status_code, json.dumps(err_resp.json(), ensure_ascii=False, indent=2))


if __name__ == "__main__":
    main()
