import os
from contextlib import contextmanager
from pathlib import Path
from urllib.parse import quote_plus

import pandas as pd
import pyodbc
from dotenv import load_dotenv
from sqlalchemy import create_engine, text

load_dotenv()


def get_connection_string(database: str | None = None) -> str:
    server = os.getenv("DB_SERVER", r"localhost\SQLEXPRESS")
    db_name = database or os.getenv("DB_NAME", "AkilliMagaza_DB")
    driver = os.getenv("DB_DRIVER", "ODBC Driver 18 for SQL Server")
    user = os.getenv("DB_USER")
    password = os.getenv("DB_PASSWORD")

    base = (
        f"DRIVER={{{driver}}};"
        f"SERVER={server};"
        f"DATABASE={db_name};"
        "TrustServerCertificate=yes;"
    )
    if user and password:
        return f"{base}UID={user};PWD={password};"
    return f"{base}Trusted_Connection=yes;"


@contextmanager
def get_cursor(database: str | None = None):
    conn = pyodbc.connect(get_connection_string(database=database), autocommit=False)
    cursor = conn.cursor()
    try:
        yield cursor
        conn.commit()
    except Exception:
        conn.rollback()
        raise
    finally:
        cursor.close()
        conn.close()


def get_engine(database: str | None = None):
    db_url = os.getenv("SQLALCHEMY_DATABASE_URI") or os.getenv("DATABASE_URL")
    if db_url and database is None:
        return create_engine(db_url, fast_executemany=True)

    server = os.getenv("DB_SERVER", r"localhost\SQLEXPRESS")
    db_name = database or os.getenv("DB_NAME", "AkilliMagaza_DB")
    driver = os.getenv("DB_DRIVER", "ODBC Driver 18 for SQL Server")
    user = os.getenv("DB_USER")
    password = os.getenv("DB_PASSWORD")

    if user and password:
        enc_user = quote_plus(user)
        enc_pass = quote_plus(password)
        conn_str = (
            f"mssql+pyodbc://{enc_user}:{enc_pass}@{server}/{db_name}"
            f"?driver={quote_plus(driver)}&TrustServerCertificate=yes"
        )
    else:
        conn_str = (
            f"mssql+pyodbc://@{server}/{db_name}"
            f"?driver={quote_plus(driver)}&Trusted_Connection=yes&TrustServerCertificate=yes"
        )

    return create_engine(conn_str, fast_executemany=True)


def ensure_database_exists():
    db_name = os.getenv("DB_NAME", "AkilliMagaza_DB")
    master_engine = create_engine(
        get_engine(database="master").url,
        isolation_level="AUTOCOMMIT",
        fast_executemany=True,
    )
    with master_engine.connect() as conn:
        conn.execute(text(f"IF DB_ID(N'{db_name}') IS NULL CREATE DATABASE [{db_name}];"))


def read_table_df(table_name: str) -> pd.DataFrame:
    allowed_tables = {
        "Subeler",
        "Urunler",
        "Musteriler",
        "Satislar",
        "SatisDetaylari",
    }
    if table_name not in allowed_tables:
        raise ValueError(f"Geçersiz tablo adı: {table_name}")

    engine = get_engine()
    with engine.connect() as conn:
        return pd.read_sql(f"SELECT * FROM dbo.{table_name}", conn)


def run_sql_file(sql_path: Path | str):
    sql_text = Path(sql_path).read_text(encoding="utf-8")
    batches = [b.strip() for b in sql_text.split("GO") if b.strip()]
    engine = get_engine()
    with engine.begin() as conn:
        for batch in batches:
            conn.execute(text(batch))