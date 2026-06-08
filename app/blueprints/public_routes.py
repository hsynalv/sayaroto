from __future__ import annotations

import re
from datetime import datetime

from flask import Blueprint, current_app, jsonify, redirect, render_template, request
from sqlalchemy import select
from sqlalchemy.orm import Session

from app.extensions import csrf, db_session
from app.models import Anasayfa, ContactMessage, Hakkimizda, Iletisim, Slider, Urun
from app.utils import mail_service
from app.utils.seo import get_base_url, get_breadcrumb_schema, get_local_business_schema, get_organization_schema, get_website_schema

bp = Blueprint("public", __name__)


def _db() -> Session:
    if db_session is None:
        raise RuntimeError("Veritabanı yapılandırılmamış.")
    return db_session()


@bp.route("/")
@bp.route("/Anasayfa")
@bp.route("/Anasayfa/")
@bp.route("/Anasayfa/Index")
def anasayfa_index():
    s = _db()
    asyfa = s.scalars(select(Anasayfa).limit(1)).first()
    sliders = list(
        s.scalars(
            select(Slider).where(Slider.isDelete == False, Slider.isActive == True).order_by(Slider.OrderNo)
        ).all()
    )
    products = list(
        s.scalars(
            select(Urun)
            .where(Urun.isDelete == False, Urun.isActive == True)
            .order_by(Urun.OrderNo, Urun.Title)
        ).all()
    )
    debug_products = list(s.scalars(select(Urun).where(Urun.isDelete == False)).all())
    return render_template(
        "anasayfa/index.html",
        model=asyfa,
        sliders=sliders,
        products=products,
        debug_products=debug_products,
    )


@bp.route("/hakkimizda")
@bp.route("/hakkimizda/")
def hakkimizda_lower():
    return redirect("/Hakkimizda")


@bp.route("/Hakkimizda")
@bp.route("/Hakkimizda/")
@bp.route("/Hakkimizda/Index")
def hakkimizda_index():
    s = _db()
    row = s.scalars(select(Hakkimizda).where(Hakkimizda.isActive == True).limit(1)).first()
    if not row:
        return redirect("/")
    return render_template("hakkimizda/index.html", model=row)


@bp.route("/iletisim")
@bp.route("/iletisim/")
def iletisim_lower():
    return redirect("/İletisim")


@bp.route("/İletisim")
@bp.route("/İletisim/")
@bp.route("/İletisim/Index")
def iletisim_index():
    s = _db()
    row = s.scalars(select(Iletisim).where(Iletisim.isActive == True, Iletisim.isDelete == False).limit(1)).first()
    if not row:
        return redirect("/")
    return render_template("iletisim/index.html", model=row)


@bp.route("/İletisim/SendMail", methods=["POST"])
@csrf.exempt
def iletisim_sendmail():
    name = request.form.get("name", "").strip()
    last_name = request.form.get("lastName", "").strip()
    phone = request.form.get("phone", "").strip()
    email = request.form.get("email", "").strip()
    comments = request.form.get("comments", "").strip()
    if not name or not email or not comments:
        return jsonify({"success": False, "message": "Lütfen zorunlu alanları doldurunuz (Ad, E-posta, Mesaj)."})
    if not re.match(r"^[^@\s]+@[^@\s]+\.[^@\s]+$", email):
        return jsonify({"success": False, "message": "Geçerli bir e-posta adresi giriniz."})

    s = _db()
    msg = ContactMessage(
        Name=name,
        LastName=last_name or "",
        Phone=phone or "",
        Email=email,
        Message=comments,
        IsRead=False,
        addDateTime=datetime.now(),
        isDelete=False,
    )
    s.add(msg)
    s.commit()

    to_email = current_app.config.get("SMTP_TO") or "info@sayaroto.net"
    mail_body = f"""
    <html><body><p><b>Ad:</b> {name}</p>
    <p><b>Soyad:</b> {last_name or '-'}</p>
    <p><b>Telefon:</b> {phone or '-'}</p>
    <p><b>E-posta:</b> {email}</p>
    <p><b>Mesaj:</b><br>{comments.replace(chr(10), '<br>')}</p></body></html>"""
    try:
        mail_service.send_html_mail(
            current_app._get_current_object(),
            subject="İletişim Formu - Sayar Oto",
            to_addr=to_email,
            display_name="Sayar Oto İletişim Formu",
            html_body=mail_body,
        )
    except Exception:
        pass

    return jsonify(
        {
            "success": True,
            "message": "Mesajınız başarıyla gönderildi. En kısa sürede size dönüş yapacağız.",
        }
    )


@bp.route("/urunler")
@bp.route("/urunler/")
def urunler_lower():
    return redirect("/Urunler")


@bp.route("/Urunler")
@bp.route("/Urunler/")
@bp.route("/Urunler/Index")
def urunler_index():
    s = _db()
    products = list(
        s.scalars(
            select(Urun).where(Urun.isDelete == False, Urun.isActive == True).order_by(Urun.OrderNo, Urun.Title)
        ).all()
    )
    page_settings = s.scalars(select(Urun).where(Urun.isDelete == False).limit(1)).first()
    return render_template("urunler/index.html", products=products, page_settings=page_settings)


@bp.route("/robots.txt")
def robots_txt():
    host = (request.host or "").lower()
    lines = [
        "User-agent: *",
        "Allow: /",
        "Disallow: /Admin/",
        "Disallow: /Areas/Admin/",
        "Disallow: /Uploads/temp/",
        "Disallow: /bin/",
        "Disallow: /obj/",
        "Disallow: /packages/",
    ]
    if "localhost" not in host and "127.0.0.1" not in host:
        base = get_base_url(request)
        lines += ["", f"Sitemap: {base}/sitemap.xml"]
    body = "\n".join(lines) + "\n"
    return current_app.response_class(body, mimetype="text/plain; charset=utf-8")


@bp.route("/sitemap.xml")
def sitemap_xml():
    host = (request.host or "").lower()
    if "localhost" in host or "127.0.0.1" in host:
        xml = '<?xml version="1.0" encoding="UTF-8"?><urlset xmlns="http://www.sitemaps.org/schemas/sitemap/0.9"></urlset>'
        return current_app.response_class(xml, mimetype="application/xml; charset=utf-8")

    base = get_base_url(request)
    today = datetime.now().strftime("%Y-%m-%d")
    parts = [
        '<?xml version="1.0" encoding="UTF-8"?>',
        '<urlset xmlns="http://www.sitemaps.org/schemas/sitemap/0.9"',
        '        xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance"',
        '        xsi:schemaLocation="http://www.sitemaps.org/schemas/sitemap/0.9',
        '        http://www.sitemaps.org/schemas/sitemap/0.9/sitemap.xsd">',
        "  <url>",
        f"    <loc>{base}/</loc>",
        f"    <lastmod>{today}</lastmod>",
        "    <changefreq>daily</changefreq>",
        "    <priority>1.0</priority>",
        "  </url>",
        "  <url>",
        f"    <loc>{base}/Hakkimizda</loc>",
        f"    <lastmod>{today}</lastmod>",
        "    <changefreq>monthly</changefreq>",
        "    <priority>0.8</priority>",
        "  </url>",
        "  <url>",
        f"    <loc>{base}/Urunler</loc>",
        f"    <lastmod>{today}</lastmod>",
        "    <changefreq>weekly</changefreq>",
        "    <priority>0.9</priority>",
        "  </url>",
        "  <url>",
        f"    <loc>{base}/İletisim</loc>",
        f"    <lastmod>{today}</lastmod>",
        "    <changefreq>monthly</changefreq>",
        "    <priority>0.7</priority>",
        "  </url>",
        "</urlset>",
    ]
    return current_app.response_class("\n".join(parts), mimetype="application/xml; charset=utf-8")


@bp.app_context_processor
def _seo_helpers():
    return {
        "seo_base": lambda: get_base_url(request),
        "seo_org": lambda: get_organization_schema(request),
        "seo_local": lambda: get_local_business_schema(request),
        "seo_web": lambda: get_website_schema(request),
        "seo_breadcrumb": lambda items: get_breadcrumb_schema(request, items),
    }
