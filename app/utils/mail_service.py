from __future__ import annotations

import smtplib
from email.mime.multipart import MIMEMultipart
from email.mime.text import MIMEText
from typing import TYPE_CHECKING

if TYPE_CHECKING:
    from flask import Flask


def _smtp_from_db(app) -> dict | None:
    """Önce `MailSettings` satırı (`Mail.cs` ile aynı sıra), yoksa çağıran `send_html_mail` env fallback kullanır."""
    from app.extensions import db_session
    from app.models import MailSettings

    if db_session is None:
        return None
    from sqlalchemy import func, select
    from sqlalchemy.orm import Session

    s: Session = db_session()
    try:
        row = s.scalar(
            select(MailSettings).order_by(
                func.coalesce(MailSettings.updateDateTime, MailSettings.addDateTime).desc()
            ).limit(1)
        )
        if not row:
            return None
        return {
            "host": row.SmtpHost,
            "port": int(row.SmtpPort or "587"),
            "ssl": bool(row.SmtpEnableSsl),
            "user": row.SmtpUser or "",
            "password": row.SmtpPassword or "",
            "from": row.SmtpFrom or row.SmtpUser or "",
        }
    except Exception:
        return None


def send_html_mail(app: Flask, *, subject: str, to_addr: str, display_name: str, html_body: str) -> None:
    cfg = _smtp_from_db(app) or {
        "host": app.config.get("SMTP_HOST") or "smtp.gmail.com",
        "port": app.config.get("SMTP_PORT") or 587,
        "ssl": app.config.get("SMTP_ENABLE_SSL", True),
        "user": app.config.get("SMTP_USER") or "",
        "password": app.config.get("SMTP_PASSWORD") or "",
        "from": app.config.get("SMTP_FROM") or app.config.get("SMTP_USER") or "",
    }

    msg = MIMEMultipart("alternative")
    msg["Subject"] = subject
    msg["From"] = f"{display_name} <{cfg['from']}>" if display_name else cfg["from"]
    msg["To"] = to_addr
    msg.attach(MIMEText(html_body, "html", "utf-8"))

    if cfg["ssl"]:
        server = smtplib.SMTP(cfg["host"], cfg["port"])
        server.starttls()
    else:
        server = smtplib.SMTP(cfg["host"], cfg["port"])

    if cfg["user"]:
        server.login(cfg["user"], cfg["password"])
    server.sendmail(cfg["from"], [to_addr], msg.as_string())
    server.quit()
