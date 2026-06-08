from __future__ import annotations

import json
import os
from datetime import datetime
from typing import Optional

from sqlalchemy import Boolean, DateTime, Integer, String, Text, UnicodeText
from sqlalchemy.orm import DeclarativeBase, Mapped, mapped_column

_TABLE_MAP_CACHE: dict[str, str] | None = None


def _table_overrides() -> dict[str, str]:
    """SSMS / EF tablo adı farklıysa SAYAROTO_TABLE_MAP ile override (anahtar: Python model sınıf adı)."""
    global _TABLE_MAP_CACHE
    if _TABLE_MAP_CACHE is None:
        raw = os.environ.get("SAYAROTO_TABLE_MAP", "").strip()
        try:
            _TABLE_MAP_CACHE = json.loads(raw or "{}")
        except json.JSONDecodeError:
            _TABLE_MAP_CACHE = {}
    return _TABLE_MAP_CACHE


def _tbl(ef_default: str, model_cls_name: str) -> str:
    return _table_overrides().get(model_cls_name, ef_default)


class Base(DeclarativeBase):
    pass


class Admin(Base):
    __tablename__ = _tbl("Admins", "Admin")

    ID: Mapped[int] = mapped_column(Integer, primary_key=True, autoincrement=True)
    Username: Mapped[str] = mapped_column(String(50), nullable=False)
    Password: Mapped[str] = mapped_column(String(255), nullable=False)
    addDateTime: Mapped[datetime] = mapped_column(DateTime, nullable=False)
    updateDateTime: Mapped[Optional[datetime]] = mapped_column(DateTime, nullable=True)
    isDelete: Mapped[bool] = mapped_column(Boolean, nullable=False, default=False)


class Anasayfa(Base):
    __tablename__ = _tbl("Anasayfas", "Anasayfa")

    ID: Mapped[int] = mapped_column(Integer, primary_key=True, autoincrement=True)
    addDateTime: Mapped[datetime] = mapped_column(DateTime, nullable=False)
    updateDateTime: Mapped[Optional[datetime]] = mapped_column(DateTime, nullable=True)
    deleteDateTime: Mapped[Optional[datetime]] = mapped_column(DateTime, nullable=True)
    isDelete: Mapped[bool] = mapped_column(Boolean, nullable=False, default=False)
    isActive: Mapped[bool] = mapped_column(Boolean, nullable=False, default=True)
    url: Mapped[Optional[str]] = mapped_column(String(500), nullable=True)
    m_title: Mapped[Optional[str]] = mapped_column(String(500), nullable=True)
    m_keywords: Mapped[Optional[str]] = mapped_column(String(1000), nullable=True)
    m_description: Mapped[Optional[str]] = mapped_column(UnicodeText, nullable=True)
    m_canonicallink: Mapped[Optional[str]] = mapped_column(String(1000), nullable=True)
    banner: Mapped[Optional[str]] = mapped_column(String(500), nullable=True)
    Name: Mapped[Optional[str]] = mapped_column(String(500), nullable=True)


class Hakkimizda(Base):
    __tablename__ = _tbl("Hakkimizdas", "Hakkimizda")

    ID: Mapped[int] = mapped_column(Integer, primary_key=True, autoincrement=True)
    addDateTime: Mapped[datetime] = mapped_column(DateTime, nullable=False)
    updateDateTime: Mapped[Optional[datetime]] = mapped_column(DateTime, nullable=True)
    deleteDateTime: Mapped[Optional[datetime]] = mapped_column(DateTime, nullable=True)
    isDelete: Mapped[bool] = mapped_column(Boolean, nullable=False, default=False)
    isActive: Mapped[bool] = mapped_column(Boolean, nullable=False, default=True)
    url: Mapped[Optional[str]] = mapped_column(String(500), nullable=True)
    m_title: Mapped[Optional[str]] = mapped_column(String(500), nullable=True)
    m_keywords: Mapped[Optional[str]] = mapped_column(String(1000), nullable=True)
    m_description: Mapped[Optional[str]] = mapped_column(UnicodeText, nullable=True)
    m_canonicallink: Mapped[Optional[str]] = mapped_column(String(1000), nullable=True)
    banner: Mapped[Optional[str]] = mapped_column(String(500), nullable=True)
    Name: Mapped[Optional[str]] = mapped_column(String(500), nullable=True)
    HeroTitle: Mapped[Optional[str]] = mapped_column(String(500), nullable=True)
    HeroSubTitle: Mapped[Optional[str]] = mapped_column(String(500), nullable=True)
    HeroDescription: Mapped[Optional[str]] = mapped_column(UnicodeText, nullable=True)
    MissionTitle: Mapped[Optional[str]] = mapped_column(String(500), nullable=True)
    MissionText: Mapped[Optional[str]] = mapped_column(UnicodeText, nullable=True)
    HeroImage: Mapped[Optional[str]] = mapped_column(String(500), nullable=True)
    HistoryTitle: Mapped[Optional[str]] = mapped_column(String(500), nullable=True)
    HistoryDescription: Mapped[Optional[str]] = mapped_column(UnicodeText, nullable=True)
    HistoryImage: Mapped[Optional[str]] = mapped_column(String(500), nullable=True)
    TimelineItem1Title: Mapped[Optional[str]] = mapped_column(String(500), nullable=True)
    TimelineItem1Description: Mapped[Optional[str]] = mapped_column(UnicodeText, nullable=True)
    TimelineItem2Title: Mapped[Optional[str]] = mapped_column(String(500), nullable=True)
    TimelineItem2Description: Mapped[Optional[str]] = mapped_column(UnicodeText, nullable=True)
    TimelineItem3Title: Mapped[Optional[str]] = mapped_column(String(500), nullable=True)
    TimelineItem3Description: Mapped[Optional[str]] = mapped_column(UnicodeText, nullable=True)
    TimelineItem4Title: Mapped[Optional[str]] = mapped_column(String(500), nullable=True)
    TimelineItem4Description: Mapped[Optional[str]] = mapped_column(UnicodeText, nullable=True)
    Stat1Value: Mapped[Optional[str]] = mapped_column(String(100), nullable=True)
    Stat1Label: Mapped[Optional[str]] = mapped_column(String(200), nullable=True)
    Stat2Value: Mapped[Optional[str]] = mapped_column(String(100), nullable=True)
    Stat2Label: Mapped[Optional[str]] = mapped_column(String(200), nullable=True)
    Stat3Value: Mapped[Optional[str]] = mapped_column(String(100), nullable=True)
    Stat3Label: Mapped[Optional[str]] = mapped_column(String(200), nullable=True)
    Stat4Value: Mapped[Optional[str]] = mapped_column(String(100), nullable=True)
    Stat4Label: Mapped[Optional[str]] = mapped_column(String(200), nullable=True)


class Iletisim(Base):
    __tablename__ = _tbl("İletisims", "Iletisim")

    ID: Mapped[int] = mapped_column(Integer, primary_key=True, autoincrement=True)
    addDateTime: Mapped[datetime] = mapped_column(DateTime, nullable=False)
    updateDateTime: Mapped[Optional[datetime]] = mapped_column(DateTime, nullable=True)
    deleteDateTime: Mapped[Optional[datetime]] = mapped_column(DateTime, nullable=True)
    isDelete: Mapped[bool] = mapped_column(Boolean, nullable=False, default=False)
    isActive: Mapped[bool] = mapped_column(Boolean, nullable=False, default=True)
    url: Mapped[Optional[str]] = mapped_column(String(500), nullable=True)
    m_title: Mapped[Optional[str]] = mapped_column(String(500), nullable=True)
    m_keywords: Mapped[Optional[str]] = mapped_column(String(1000), nullable=True)
    m_description: Mapped[Optional[str]] = mapped_column(UnicodeText, nullable=True)
    m_canonicallink: Mapped[Optional[str]] = mapped_column(String(1000), nullable=True)
    banner: Mapped[Optional[str]] = mapped_column(String(500), nullable=True)
    Name: Mapped[Optional[str]] = mapped_column(String(500), nullable=True)
    FormTitle: Mapped[Optional[str]] = mapped_column(String(500), nullable=True)
    AddressTitle: Mapped[Optional[str]] = mapped_column(String(500), nullable=True)
    Address: Mapped[Optional[str]] = mapped_column(UnicodeText, nullable=True)
    PhoneTitle: Mapped[Optional[str]] = mapped_column(String(500), nullable=True)
    Phone1: Mapped[Optional[str]] = mapped_column(String(100), nullable=True)
    Phone2: Mapped[Optional[str]] = mapped_column(String(100), nullable=True)
    Phone3: Mapped[Optional[str]] = mapped_column(String(100), nullable=True)
    Phone4: Mapped[Optional[str]] = mapped_column(String(100), nullable=True)
    WorkingHoursTitle: Mapped[Optional[str]] = mapped_column(String(500), nullable=True)
    WorkingHours1: Mapped[Optional[str]] = mapped_column(String(500), nullable=True)
    WorkingHours2: Mapped[Optional[str]] = mapped_column(String(500), nullable=True)
    WorkingHours3: Mapped[Optional[str]] = mapped_column(String(500), nullable=True)
    MapEmbedUrl: Mapped[Optional[str]] = mapped_column(UnicodeText, nullable=True)


class Urun(Base):
    __tablename__ = _tbl("Uruns", "Urun")

    ID: Mapped[int] = mapped_column(Integer, primary_key=True, autoincrement=True)
    addDateTime: Mapped[datetime] = mapped_column(DateTime, nullable=False)
    updateDateTime: Mapped[Optional[datetime]] = mapped_column(DateTime, nullable=True)
    deleteDateTime: Mapped[Optional[datetime]] = mapped_column(DateTime, nullable=True)
    isDelete: Mapped[bool] = mapped_column(Boolean, nullable=False, default=False)
    isActive: Mapped[bool] = mapped_column(Boolean, nullable=False, default=True)
    url: Mapped[Optional[str]] = mapped_column(String(500), nullable=True)
    m_title: Mapped[Optional[str]] = mapped_column(String(500), nullable=True)
    m_keywords: Mapped[Optional[str]] = mapped_column(String(1000), nullable=True)
    m_description: Mapped[Optional[str]] = mapped_column(UnicodeText, nullable=True)
    m_canonicallink: Mapped[Optional[str]] = mapped_column(String(1000), nullable=True)
    banner: Mapped[Optional[str]] = mapped_column(String(500), nullable=True)
    Name: Mapped[Optional[str]] = mapped_column(String(500), nullable=True)
    Title: Mapped[Optional[str]] = mapped_column(String(500), nullable=True)
    Description: Mapped[Optional[str]] = mapped_column(UnicodeText, nullable=True)
    Image1: Mapped[Optional[str]] = mapped_column(String(500), nullable=True)
    Image2: Mapped[Optional[str]] = mapped_column(String(500), nullable=True)
    Image3: Mapped[Optional[str]] = mapped_column(String(500), nullable=True)
    OrderNo: Mapped[int] = mapped_column(Integer, nullable=False, default=0)
    HeroTitle: Mapped[Optional[str]] = mapped_column(String(500), nullable=True)
    HeroSubTitle: Mapped[Optional[str]] = mapped_column(String(500), nullable=True)
    HeroDescription: Mapped[Optional[str]] = mapped_column(UnicodeText, nullable=True)
    HeroImage: Mapped[Optional[str]] = mapped_column(String(500), nullable=True)


class Slider(Base):
    __tablename__ = _tbl("Sliders", "Slider")

    ID: Mapped[int] = mapped_column(Integer, primary_key=True, autoincrement=True)
    addDateTime: Mapped[datetime] = mapped_column(DateTime, nullable=False)
    updateDateTime: Mapped[Optional[datetime]] = mapped_column(DateTime, nullable=True)
    deleteDateTime: Mapped[Optional[datetime]] = mapped_column(DateTime, nullable=True)
    isDelete: Mapped[bool] = mapped_column(Boolean, nullable=False, default=False)
    isActive: Mapped[bool] = mapped_column(Boolean, nullable=False, default=True)
    url: Mapped[Optional[str]] = mapped_column(String(500), nullable=True)
    Title: Mapped[Optional[str]] = mapped_column(String(500), nullable=True)
    SubTitle: Mapped[Optional[str]] = mapped_column(String(500), nullable=True)
    Tag: Mapped[Optional[str]] = mapped_column(String(500), nullable=True)
    Button1Text: Mapped[Optional[str]] = mapped_column(String(200), nullable=True)
    Button1Url: Mapped[Optional[str]] = mapped_column(String(1000), nullable=True)
    Button2Text: Mapped[Optional[str]] = mapped_column(String(200), nullable=True)
    Button2Url: Mapped[Optional[str]] = mapped_column(String(1000), nullable=True)
    OrderNo: Mapped[int] = mapped_column(Integer, nullable=False, default=0)


class MailSettings(Base):
    __tablename__ = _tbl("MailSettings", "MailSettings")

    ID: Mapped[int] = mapped_column(Integer, primary_key=True, autoincrement=True)
    SmtpHost: Mapped[Optional[str]] = mapped_column(String(255), nullable=True)
    SmtpPort: Mapped[Optional[str]] = mapped_column(String(20), nullable=True)
    SmtpEnableSsl: Mapped[bool] = mapped_column(Boolean, nullable=False, default=True)
    SmtpUser: Mapped[Optional[str]] = mapped_column(String(255), nullable=True)
    SmtpPassword: Mapped[Optional[str]] = mapped_column(String(255), nullable=True)
    SmtpFrom: Mapped[Optional[str]] = mapped_column(String(255), nullable=True)
    SmtpTo: Mapped[Optional[str]] = mapped_column(String(255), nullable=True)
    addDateTime: Mapped[datetime] = mapped_column(DateTime, nullable=False)
    updateDateTime: Mapped[Optional[datetime]] = mapped_column(DateTime, nullable=True)


class SiteSettings(Base):
    __tablename__ = _tbl("SiteSettings", "SiteSettings")

    ID: Mapped[int] = mapped_column(Integer, primary_key=True, autoincrement=True)
    LogoPath: Mapped[Optional[str]] = mapped_column(String(500), nullable=True)
    LogoAltText: Mapped[Optional[str]] = mapped_column(String(500), nullable=True)
    FaviconPath: Mapped[Optional[str]] = mapped_column(String(500), nullable=True)
    SiteTitle: Mapped[Optional[str]] = mapped_column(String(500), nullable=True)
    SiteDescription: Mapped[Optional[str]] = mapped_column(UnicodeText, nullable=True)
    SiteKeywords: Mapped[Optional[str]] = mapped_column(String(1000), nullable=True)
    FooterText: Mapped[Optional[str]] = mapped_column(UnicodeText, nullable=True)
    CopyrightText: Mapped[Optional[str]] = mapped_column(String(500), nullable=True)
    FacebookUrl: Mapped[Optional[str]] = mapped_column(String(500), nullable=True)
    InstagramUrl: Mapped[Optional[str]] = mapped_column(String(500), nullable=True)
    TwitterUrl: Mapped[Optional[str]] = mapped_column(String(500), nullable=True)
    LinkedInUrl: Mapped[Optional[str]] = mapped_column(String(500), nullable=True)
    YouTubeUrl: Mapped[Optional[str]] = mapped_column(String(500), nullable=True)
    WhatsAppNumber: Mapped[Optional[str]] = mapped_column(String(100), nullable=True)
    GoogleAnalyticsCode: Mapped[Optional[str]] = mapped_column(UnicodeText, nullable=True)
    addDateTime: Mapped[datetime] = mapped_column(DateTime, nullable=False)
    updateDateTime: Mapped[Optional[datetime]] = mapped_column(DateTime, nullable=True)


class ContactMessage(Base):
    __tablename__ = _tbl("ContactMessages", "ContactMessage")

    ID: Mapped[int] = mapped_column(Integer, primary_key=True, autoincrement=True)
    Name: Mapped[str] = mapped_column(String(100), nullable=False)
    LastName: Mapped[Optional[str]] = mapped_column(String(100), nullable=True)
    Phone: Mapped[Optional[str]] = mapped_column(String(20), nullable=True)
    Email: Mapped[str] = mapped_column(String(255), nullable=False)
    Message: Mapped[str] = mapped_column(UnicodeText, nullable=False)
    IsRead: Mapped[bool] = mapped_column(Boolean, nullable=False, default=False)
    ReadDateTime: Mapped[Optional[datetime]] = mapped_column(DateTime, nullable=True)
    addDateTime: Mapped[datetime] = mapped_column(DateTime, nullable=False)
    updateDateTime: Mapped[Optional[datetime]] = mapped_column(DateTime, nullable=True)
    isDelete: Mapped[bool] = mapped_column(Boolean, nullable=False, default=False)
