"""SEO yardımcıları — ASP.NET SEOHelper ile aynı JSON-LD ve base URL mantığı (basitleştirilmiş)."""

from __future__ import annotations

from typing import TYPE_CHECKING

if TYPE_CHECKING:
    from flask import Request


def get_base_url(request: Request) -> str:
    host = (request.host or "").lower()
    if "localhost" in host or "127.0.0.1" in host:
        pass
    return request.url_root.rstrip("/")


def get_full_url(request: Request, relative_path: str) -> str:
    base = get_base_url(request)
    if not relative_path.startswith("/"):
        relative_path = "/" + relative_path
    return base + relative_path


def get_organization_schema(request: Request) -> str:
    bu = get_base_url(request)
    logo = get_full_url(request, "/Content/assets/img/logo.png")
    return (
        "{\n"
        '  "@context": "https://schema.org",\n'
        '  "@type": "Organization",\n'
        '  "name": "Sayar Oto",\n'
        f'  "url": "{bu}",\n'
        f'  "logo": "{logo}",\n'
        '  "description": "Engelli otomobil kullanma aparatları konusunda uzman ekibimizle hizmetinizdeyiz.",\n'
        '  "address": {\n'
        '    "@type": "PostalAddress",\n'
        '    "streetAddress": "Topçular, No:49, Eyüp Sultan Blv",\n'
        '    "addressLocality": "Eyüpsultan",\n'
        '    "addressRegion": "İstanbul",\n'
        '    "postalCode": "34055",\n'
        '    "addressCountry": "TR"\n'
        "  },\n"
        '  "contactPoint": {\n'
        '    "@type": "ContactPoint",\n'
        '    "telephone": "+90-212-612-6565",\n'
        '    "contactType": "customer service",\n'
        '    "areaServed": "TR",\n'
        '    "availableLanguage": "Turkish"\n'
        "  }\n"
        "}"
    )


def get_local_business_schema(request: Request) -> str:
    bu = get_base_url(request)
    img = get_full_url(request, "/Content/assets/img/logo.png")
    return (
        "{\n"
        '  "@context": "https://schema.org",\n'
        '  "@type": "LocalBusiness",\n'
        '  "name": "Sayar Oto",\n'
        f'  "image": "{img}",\n'
        f'  "@id": "{bu}",\n'
        f'  "url": "{bu}",\n'
        '  "telephone": "02126126565",\n'
        '  "priceRange": "$$",\n'
        '  "address": {\n'
        '    "@type": "PostalAddress",\n'
        '    "streetAddress": "Topçular, No:49, Eyüp Sultan Blv",\n'
        '    "addressLocality": "Eyüpsultan",\n'
        '    "addressRegion": "İstanbul",\n'
        '    "postalCode": "34055",\n'
        '    "addressCountry": "TR"\n'
        "  },\n"
        '  "geo": {\n'
        '    "@type": "GeoCoordinates",\n'
        '    "latitude": 41.03934745218376,\n'
        '    "longitude": 28.92425973513218\n'
        "  },\n"
        '  "openingHoursSpecification": [\n'
        "    {\n"
        '      "@type": "OpeningHoursSpecification",\n'
        '      "dayOfWeek": ["Monday","Tuesday","Wednesday","Thursday","Friday"],\n'
        '      "opens": "08:30",\n'
        '      "closes": "18:00"\n'
        "    },\n"
        "    {\n"
        '      "@type": "OpeningHoursSpecification",\n'
        '      "dayOfWeek": "Saturday",\n'
        '      "opens": "08:30",\n'
        '      "closes": "15:00"\n'
        "    }\n"
        "  ],\n"
        '  "sameAs": [\n'
        '    "https://www.facebook.com/sayaroto",\n'
        '    "https://www.instagram.com/sayaroto",\n'
        '    "https://www.youtube.com/sayaroto"\n'
        "  ]\n"
        "}"
    )


def get_website_schema(request: Request) -> str:
    bu = get_base_url(request)
    return (
        "{\n"
        '  "@context": "https://schema.org",\n'
        '  "@type": "WebSite",\n'
        '  "name": "Sayar Oto",\n'
        f'  "url": "{bu}",\n'
        '  "potentialAction": {\n'
        '    "@type": "SearchAction",\n'
        f'    "target": "{bu}/arama?q={{search_term_string}}",\n'
        '    "query-input": "required name=search_term_string"\n'
        "  }\n"
        "}"
    )


def get_breadcrumb_schema(request: Request, items: list[str]) -> str:
    base = get_base_url(request)
    lines = [
        "{",
        '  "@context": "https://schema.org",',
        '  "@type": "BreadcrumbList",',
        '  "itemListElement": [',
    ]
    for i, item in enumerate(items):
        parts = item.split("|", 1)
        name = parts[0]
        url = parts[1] if len(parts) > 1 else base
        lines.append("    {")
        lines.append('      "@type": "ListItem",')
        lines.append(f'      "position": {i + 1},')
        lines.append(f'      "name": "{name}",')
        lines.append(f'      "item": "{url}"')
        lines.append("    }" + ("," if i < len(items) - 1 else ""))
    lines.append("  ]")
    lines.append("}")
    return "\n".join(lines)
