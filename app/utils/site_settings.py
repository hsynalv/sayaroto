from __future__ import annotations

import time
from dataclasses import dataclass
from typing import TYPE_CHECKING, Any

if TYPE_CHECKING:
    from flask import Flask

_cache: dict[str, Any] = {"ts": 0.0, "data": None}
TTL = 300.0


@dataclass
class SiteSettingsDTO:
    LogoPath: str | None = None
    LogoAltText: str | None = None
    FaviconPath: str | None = None
    SiteTitle: str | None = None
    SiteDescription: str | None = None
    SiteKeywords: str | None = None
    FooterText: str | None = None
    CopyrightText: str | None = None
    FacebookUrl: str | None = None
    InstagramUrl: str | None = None
    TwitterUrl: str | None = None
    LinkedInUrl: str | None = None
    YouTubeUrl: str | None = None
    WhatsAppNumber: str | None = None
    GoogleAnalyticsCode: str | None = None


def _defaults() -> SiteSettingsDTO:
    from datetime import datetime

    y = datetime.now().year
    return SiteSettingsDTO(
        LogoPath="Content/assets/img/logo.png",
        LogoAltText="Sayar Oto Logo",
        FaviconPath="Content/assets/img/favicon.png",
        SiteTitle="Sayar Oto",
        FooterText="Sayar Oto ile artık engelliler de trafikte yer almaktadır. Engelli otomobil kullanma aparatları konusunda uzman ekibimizle hizmetinizdeyiz.",
        CopyrightText=f"© {y} Sayar Oto. Tüm Hakları Saklıdır.",
    )


def get_site_settings(app: Flask) -> SiteSettingsDTO:
    global _cache
    now = time.monotonic()
    if _cache["data"] is not None and (now - _cache["ts"]) < TTL:
        return _cache["data"]

    from app.extensions import db_session
    from app.models import SiteSettings as SS

    if db_session is None:
        dto = _defaults()
        _cache = {"ts": now, "data": dto}
        return dto

    from sqlalchemy import func, select
    from sqlalchemy.orm import Session

    s: Session = db_session()
    try:
        row = s.scalar(
            select(SS).order_by(func.coalesce(SS.updateDateTime, SS.addDateTime).desc()).limit(1)
        )
        if not row:
            dto = _defaults()
        else:
            dto = SiteSettingsDTO(
                LogoPath=row.LogoPath,
                LogoAltText=row.LogoAltText,
                FaviconPath=row.FaviconPath,
                SiteTitle=row.SiteTitle,
                SiteDescription=row.SiteDescription,
                SiteKeywords=row.SiteKeywords,
                FooterText=row.FooterText,
                CopyrightText=row.CopyrightText,
                FacebookUrl=row.FacebookUrl,
                InstagramUrl=row.InstagramUrl,
                TwitterUrl=row.TwitterUrl,
                LinkedInUrl=row.LinkedInUrl,
                YouTubeUrl=row.YouTubeUrl,
                WhatsAppNumber=row.WhatsAppNumber,
                GoogleAnalyticsCode=row.GoogleAnalyticsCode,
            )
        _cache = {"ts": now, "data": dto}
        return dto
    except Exception:
        dto = _defaults()
        _cache = {"ts": now, "data": dto}
        return dto


def clear_site_settings_cache() -> None:
    global _cache
    _cache = {"ts": 0.0, "data": None}
