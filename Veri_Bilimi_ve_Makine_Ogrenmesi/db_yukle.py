from pathlib import Path
import sqlite3
import pandas as pd

base_dir = Path(__file__).resolve().parent
csv_path = base_dir / "online_shoppers_intention.csv"
db_path = base_dir / "shoppers.db"

df = pd.read_csv(csv_path)

conn = sqlite3.connect(db_path)
df.to_sql("sessions", conn, if_exists="replace", index=False)

count = pd.read_sql("SELECT COUNT(*) AS satir_sayisi FROM sessions;", conn)
print(count)
conn.close()