import os
import re
from pathlib import Path


def _flask_package_root() -> Path:
    """Proje kökü (bu repoda uygulama kökü)."""
    return Path(__file__).resolve().parent.parent


def _resolve_www_root() -> Path:
    raw = os.environ.get("SAYAROTO_WWW_ROOT", "").strip()
    if raw:
        p = Path(raw)
        return p.resolve() if p.is_absolute() else (_flask_package_root() / p).resolve()
    return (_flask_package_root() / "www").resolve()


def _ado_net_bools_to_odbc(conn: str) -> str:
    """SqlClient Encrypt=True/False ODBC 18'de geçersiz; yes/no gerekir."""
    s = conn.strip()
    repls = (
        (r"(?i)\bEncrypt\s*=\s*true\b", "Encrypt=yes"),
        (r"(?i)\bEncrypt\s*=\s*false\b", "Encrypt=no"),
        (r"(?i)\bTrustServerCertificate\s*=\s*true\b", "TrustServerCertificate=yes"),
        (r"(?i)\bTrustServerCertificate\s*=\s*false\b", "TrustServerCertificate=no"),
    )
    for pat, rep in repls:
        s = re.sub(pat, rep, s)
    return s


def _ado_net_keys_to_odbc(conn: str) -> str:
    """ADO.NET anahtarları ODBC 18'de farklı: User Id/Password yok sayılırsa giriş kullanıcısı boş kalır."""
    s = conn
    s = re.sub(r"(?i)\bUser\s+Id\s*=", "UID=", s)
    s = re.sub(r"(?i)\bPassword\s*=", "PWD=", s)
    s = re.sub(r"(?i)\bInitial\s+Catalog\s*=", "Database=", s)
    return s


def _ensure_odbc_sql_server_driver(conn: str) -> str:
    """Windows SqlClient / ADO.NET dizelerinde Driver yok; Linux pyodbc için zorunlu."""
    c = conn.strip()
    if not c:
        return c
    lower = c.lower()
    if "driver=" in lower:
        return c
    drv = os.environ.get("SAYAROTO_ODBC_DRIVER", "ODBC Driver 18 for SQL Server").strip()
    return f"Driver={{{drv}}};{c}"


class Config:
    SECRET_KEY = os.environ.get("SECRET_KEY", "dev-only-change-me")
    WTF_CSRF_ENABLED = True
    WTF_CSRF_TIME_LIMIT = None
    SESSION_COOKIE_HTTPONLY = True
    SESSION_COOKIE_SAMESITE = "Lax"

    WWW_ROOT = _resolve_www_root()

    _raw = os.environ.get("SAYAROTO_DB_CONNECTION_STRING", "").strip()
    SQLALCHEMY_DATABASE_URI = os.environ.get("SQLALCHEMY_DATABASE_URI", "").strip()
    if not SQLALCHEMY_DATABASE_URI and _raw:
        if _raw.startswith("mssql+pyodbc://"):
            SQLALCHEMY_DATABASE_URI = _raw
        else:
            from urllib.parse import quote_plus

            odbc = _ensure_odbc_sql_server_driver(
                _ado_net_keys_to_odbc(_ado_net_bools_to_odbc(_raw))
            )
            SQLALCHEMY_DATABASE_URI = "mssql+pyodbc:///?odbc_connect=" + quote_plus(odbc)

    SMTP_HOST = os.environ.get("SmtpHost", "")
    SMTP_PORT = int(os.environ.get("SmtpPort", "587") or 587)
    SMTP_ENABLE_SSL = os.environ.get("SmtpEnableSsl", "true").lower() == "true"
    SMTP_USER = os.environ.get("SmtpUser", "")
    SMTP_PASSWORD = os.environ.get("SmtpPassword", "")
    SMTP_FROM = os.environ.get("SmtpFrom", "")
    SMTP_TO = os.environ.get("SmtpTo", "info@sayaroto.net")
