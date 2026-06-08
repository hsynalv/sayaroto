"""URL/slug üretimi — eski sistemin doseo.replace ile aynı Replace sırası ve mantık."""

from __future__ import annotations

import unicodedata


def replace(text: str | None) -> str:
    """
    C# `doseo.replace`: önce ToLower benzeri küçük harf; sonra tek zincirde Replace.
    Python'da Türkçe 'İ' (`\\u0130`) `.lower()` sonrası birleşik karakter üretebileceği için
    önce düz `i`'ye çevrilir; ardından NFC ile normalize edilir.
    """
    if not text:
        return ""
    s = unicodedata.normalize("NFC", (text or "").replace("\u0130", "i").lower())
    # Kombine noktalı i varyantlarını sadeleştir
    s = s.replace("i\u0307", "i")
    # doseo.cs satır 13 — Replace sırası korunur
    s = (
        s.replace("ç", "c")
        .replace("ı", "i")
        .replace("ş", "s")
        .replace("ğ", "g")
        .replace("ö", "o")
        .replace("ü", "u")
        .replace("İ", "I")
        .replace("Ç", "C")
        .replace("Ş", "S")
        .replace("Ğ", "G")
        .replace("Ö", "O")
        .replace("Ü", "U")
        .replace("+", "-")
        .replace(",", "-")
        .replace("?", "-")
        .replace("'", "-")
        .replace(" ", "-")
        .replace(".", "-")
    )
    s = s.replace("--", "-")
    s = s.replace("--", "-")
    if s.startswith("-"):
        s = s[1:]
    if s.endswith("-"):
        s = s[:-1]
    return s[:100].strip()
