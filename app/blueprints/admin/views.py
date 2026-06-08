from __future__ import annotations

from datetime import datetime
from functools import wraps
from typing import Any

from pathlib import Path

from flask import (
    abort,
    current_app,
    jsonify,
    redirect,
    render_template,
    request,
    session,
)
from werkzeug.utils import secure_filename
from sqlalchemy import func, select
from sqlalchemy.orm import Session

from app.blueprints.admin.bp import bp
from app.extensions import csrf, db_session
from app.models import (
    Admin,
    Anasayfa,
    ContactMessage,
    Hakkimizda,
    Iletisim,
    MailSettings,
    SiteSettings,
    Slider,
    Urun,
)
from app.utils import doseo, password as pw
from app.utils.files import content_assets_img_dir, delete_upload_file, save_upload_to_uploads, www_root
from app.utils.site_settings import clear_site_settings_cache


def _s() -> Session:
    if db_session is None:
        raise RuntimeError("Veritabanı yapılandırılmamış.")
    return db_session()


def _cb(name: str) -> bool:
    return "true" in request.form.getlist(name)


def _msg(session_key: str = "admin_msg", **kwargs: Any) -> None:
    session[session_key] = kwargs


def _pop_msg(session_key: str = "admin_msg") -> dict | None:
    return session.pop(session_key, None)


def admin_required(f):
    @wraps(f)
    def decorated(*args, **kwargs):
        if session.get("AdminID") is None or session.get("AdminUsername") is None:
            return redirect("/Admin/Login/Index")
        return f(*args, **kwargs)

    return decorated


def _ensure_default_admin() -> None:
    s = _s()
    if s.scalars(select(Admin).where(Admin.isDelete == False)).first():
        return
    try:
        a = Admin(
            Username="admin",
            Password=pw.hash_password("123"),
            addDateTime=datetime.now(),
            isDelete=False,
        )
        s.add(a)
        s.commit()
    except Exception:
        s.rollback()


def _upload_product_images(product: Urun) -> None:
    for key in ("Image1", "Image2", "Image3"):
        f = request.files.get(key)
        if f and f.filename:
            setattr(product, key, save_upload_to_uploads(f))


# ----- Login -----
@bp.route("/Login/Index", methods=["GET", "POST"])
@bp.route("/Login/", methods=["GET", "POST"])
@bp.route("/Login", methods=["GET", "POST"])
def login_index():
    if session.get("AdminID"):
        return redirect("/Admin/Home/Index")
    _ensure_default_admin()
    msg = None
    if request.method == "POST":
        username = (request.form.get("Username") or "").strip()
        pwd = request.form.get("Password") or ""
        if not username or not pwd:
            msg = {"success": True, "style": "danger", "alert": "Hata", "info": "Kullanıcı adı ve şifre gereklidir."}
        else:
            s = _s()
            h = pw.hash_password(pwd)
            admin = s.scalars(
                select(Admin).where(Admin.isDelete == False, Admin.Username == username, Admin.Password == h)
            ).first()
            if admin:
                session["AdminID"] = admin.ID
                session["AdminUsername"] = admin.Username
                return redirect("/Admin/Home/Index")
            msg = {"success": True, "style": "danger", "alert": "Hata", "info": "Kullanıcı adı veya şifre hatalı."}
    return render_template("admin/login.html", message=msg)


@bp.route("/Login/Logout")
def login_logout():
    session.clear()
    return redirect("/Admin/Login/Index")


@bp.route("/Login/ChangePassword", methods=["GET", "POST"])
@admin_required
def login_change_password():
    aid = int(session["AdminID"])
    s = _s()
    admin = s.scalars(select(Admin).where(Admin.ID == aid, Admin.isDelete == False)).first()
    if not admin:
        session.clear()
        return redirect("/Admin/Login/Index")
    msg = _pop_msg()
    if request.method == "POST":
        un = (request.form.get("Username") or "").strip()
        old = request.form.get("OldPassword") or ""
        newp = request.form.get("NewPassword") or ""
        conf = request.form.get("ConfirmPassword") or ""
        changes = False
        if un and un != admin.Username:
            if len(un) < 3:
                _msg(style="danger", alert="Hata", info="Kullanıcı adı en az 3 karakter olmalıdır.", success=True)
                return redirect("/Admin/Login/ChangePassword")
            if s.scalars(select(Admin).where(Admin.isDelete == False, Admin.Username == un, Admin.ID != aid)).first():
                _msg(style="danger", alert="Hata", info="Bu kullanıcı adı zaten kullanılıyor.", success=True)
                return redirect("/Admin/Login/ChangePassword")
            admin.Username = un
            session["AdminUsername"] = un
            changes = True
        if old or newp or conf:
            if not (old and newp and conf):
                _msg(style="danger", alert="Hata", info="Şifre değiştirmek için tüm şifre alanlarını doldurmalısınız.", success=True)
                return redirect("/Admin/Login/ChangePassword")
            if newp != conf:
                _msg(style="danger", alert="Hata", info="Yeni şifreler eşleşmiyor.", success=True)
                return redirect("/Admin/Login/ChangePassword")
            if len(newp) < 3:
                _msg(style="danger", alert="Hata", info="Şifre en az 3 karakter olmalıdır.", success=True)
                return redirect("/Admin/Login/ChangePassword")
            if not pw.verify_password(old, admin.Password):
                _msg(style="danger", alert="Hata", info="Mevcut şifre hatalı.", success=True)
                return redirect("/Admin/Login/ChangePassword")
            admin.Password = pw.hash_password(newp)
            changes = True
        if changes:
            admin.updateDateTime = datetime.now()
            s.commit()
            _msg(style="success", alert="Başarılı", info="Bilgileriniz başarıyla güncellendi.", success=True)
        return redirect("/Admin/Login/ChangePassword")
    return render_template("admin/login_changepassword.html", admin=admin, message=msg)


# ----- Home -----
@bp.route("/Home/Index")
@bp.route("/Home/")
@bp.route("/Home")
@admin_required
def home_index():
    s = _s()
    try:
        total_p = s.scalar(select(func.count()).select_from(Urun).where(Urun.isDelete == False))
        active_p = s.scalar(
            select(func.count()).select_from(Urun).where(Urun.isDelete == False, Urun.isActive == True)
        )
        total_sl = s.scalar(select(func.count()).select_from(Slider).where(Slider.isDelete == False))
        active_sl = s.scalar(
            select(func.count()).select_from(Slider).where(Slider.isDelete == False, Slider.isActive == True)
        )
        recent_p = list(
            s.scalars(
                select(Urun).where(Urun.isDelete == False).order_by(Urun.addDateTime.desc()).limit(5)
            ).all()
        )
        recent_sl = list(
            s.scalars(
                select(Slider).where(Slider.isDelete == False).order_by(Slider.addDateTime.desc()).limit(5)
            ).all()
        )
    except Exception:
        total_p = active_p = total_sl = active_sl = 0
        recent_p = recent_sl = []
    return render_template(
        "admin/home_index.html",
        total_products=total_p,
        active_products=active_p,
        total_sliders=total_sl,
        active_sliders=active_sl,
        recent_products=recent_p,
        recent_sliders=recent_sl,
    )


@bp.route("/Home/settings", methods=["GET", "POST"])
@admin_required
def home_settings():
    s = _s()
    msg = _pop_msg()
    if request.method == "POST":
        cid = int(request.form.get("ID") or 0)
        url = request.form.get("url") or ""
        row = s.scalars(select(Anasayfa).where(Anasayfa.isDelete == False, Anasayfa.ID == cid, Anasayfa.url == url)).first()
        if not row:
            _msg(style="danger", alert="Hata", info="Anasayfa kaydı bulunamıyor.", success=True)
            return redirect("/Admin/Home/settings")
        name = (request.form.get("Name") or "").strip()
        if name and name != row.Name:
            new_url = doseo.replace(name)
            if s.scalars(select(Anasayfa).where(Anasayfa.isDelete == False, Anasayfa.url == new_url, Anasayfa.ID != row.ID)).first():
                _msg(style="warning", alert="Uyarı", info=f"{name} için bu url kullanılamaz.", success=True)
                return redirect("/Admin/Home/settings")
            row.Name = name
            row.url = new_url
        row.isActive = _cb("isActive")
        row.m_canonicallink = request.form.get("m_canonicallink")
        row.m_title = request.form.get("m_title")
        row.m_description = request.form.get("m_description")
        row.m_keywords = request.form.get("m_keywords")
        row.updateDateTime = datetime.now()
        s.commit()
        _msg(style="success", alert="Başarılı", info="Anasayfa sayfası güncellendi.", success=True)
        return redirect("/Admin/Home/settings")
    row = s.scalars(select(Anasayfa).where(Anasayfa.isDelete == False)).first()
    if not row:
        row = Anasayfa(isActive=True, addDateTime=datetime.now(), isDelete=False)
        s.add(row)
        s.commit()
    return render_template("admin/home_settings.html", model=row, message=msg)


# ----- Slider -----
@bp.route("/Slider/Index")
@admin_required
def slider_index():
    s = _s()
    rows = list(s.scalars(select(Slider).where(Slider.isDelete == False).order_by(Slider.OrderNo, Slider.Title)).all())
    return render_template("admin/slider_index.html", sliders=rows, message=_pop_msg())


@bp.route("/Slider/Add", methods=["GET", "POST"])
@admin_required
def slider_add():
    s = _s()
    if request.method == "POST":
        title = (request.form.get("Title") or "").strip()
        if not title:
            _msg(style="danger", alert="Hata", info="Başlık gereklidir.", success=True)
            return redirect("/Admin/Slider/Add")
        mx = s.scalar(select(func.max(Slider.OrderNo)).where(Slider.isDelete == False)) or 0
        sl = Slider(
            Title=title,
            SubTitle=request.form.get("SubTitle"),
            Tag=request.form.get("Tag"),
            Button1Text=request.form.get("Button1Text"),
            Button1Url=request.form.get("Button1Url"),
            Button2Text=request.form.get("Button2Text"),
            Button2Url=request.form.get("Button2Url"),
            OrderNo=int(request.form.get("OrderNo") or (mx + 1)),
            isActive=_cb("isActive"),
            addDateTime=datetime.now(),
            isDelete=False,
            url=(request.form.get("url") or "").strip(),
        )
        s.add(sl)
        s.commit()
        _msg(style="success", alert="Başarılı", info="Slider eklendi.", success=True)
        return redirect("/Admin/Slider/Index")
    mx = s.scalar(select(func.max(Slider.OrderNo)).where(Slider.isDelete == False)) or 0
    return render_template("admin/slider_add.html", model=Slider(isActive=True, OrderNo=mx + 1), message=_pop_msg())


@bp.route("/Slider/Update/<int:id>", methods=["GET", "POST"])
@admin_required
def slider_update(id: int):
    s = _s()
    sl = s.scalars(select(Slider).where(Slider.isDelete == False, Slider.ID == id)).first()
    if not sl:
        _msg(style="danger", alert="Hata", info="Slider bulunamadı.", success=True)
        return redirect("/Admin/Slider/Index")
    if request.method == "POST":
        title = (request.form.get("Title") or "").strip()
        if not title:
            _msg(style="danger", alert="Hata", info="Başlık gereklidir.", success=True)
            return redirect(f"/Admin/Slider/Update/{id}")
        sl.Title = title
        sl.SubTitle = request.form.get("SubTitle")
        sl.Tag = request.form.get("Tag")
        sl.Button1Text = request.form.get("Button1Text")
        sl.Button1Url = request.form.get("Button1Url")
        sl.Button2Text = request.form.get("Button2Text")
        sl.Button2Url = request.form.get("Button2Url")
        sl.OrderNo = int(request.form.get("OrderNo") or sl.OrderNo)
        sl.isActive = _cb("isActive")
        sl.url = (request.form.get("url") or "").strip()
        sl.updateDateTime = datetime.now()
        s.commit()
        _msg(style="success", alert="Başarılı", info="Slider güncellendi.", success=True)
        return redirect("/Admin/Slider/Index")
    return render_template("admin/slider_update.html", model=sl, message=_pop_msg())


@bp.route("/Slider/Delete/<int:id>")
@admin_required
def slider_delete(id: int):
    s = _s()
    sl = s.scalars(select(Slider).where(Slider.isDelete == False, Slider.ID == id)).first()
    if sl:
        sl.isDelete = True
        sl.updateDateTime = datetime.now()
        s.commit()
        _msg(style="success", alert="Başarılı", info="Slider silindi.", success=True)
    else:
        _msg(style="danger", alert="Hata", info="Slider bulunamadı.", success=True)
    return redirect("/Admin/Slider/Index")


# ----- Products -----
@bp.route("/Products/Index")
@admin_required
def products_index():
    s = _s()
    rows = list(s.scalars(select(Urun).where(Urun.isDelete == False).order_by(Urun.OrderNo, Urun.Title)).all())
    return render_template("admin/products_index.html", products=rows, message=_pop_msg())


@bp.route("/Products/Add", methods=["GET", "POST"])
@admin_required
def products_add():
    s = _s()
    if request.method == "POST":
        title = (request.form.get("Title") or "").strip()
        p = Urun(
            addDateTime=datetime.now(),
            isDelete=False,
            Title=title,
            Name=title,
            Description=request.form.get("Description"),
            isActive=_cb("isActive"),
            OrderNo=int(request.form.get("OrderNo") or 1),
        )
        if title:
            p.url = doseo.replace(title)
        s.add(p)
        s.flush()
        _upload_product_images(p)
        s.commit()
        _msg(style="success", alert="Başarılı", info="Ürün eklendi.", success=True)
        return redirect("/Admin/Products/Index")
    mx = s.scalar(select(func.max(Urun.OrderNo)).where(Urun.isDelete == False)) or 0
    return render_template("admin/products_add.html", model=Urun(isActive=True, OrderNo=mx + 1), message=_pop_msg())


@bp.route("/Products/Update/<int:id>", methods=["GET", "POST"])
@admin_required
def products_update(id: int):
    s = _s()
    p = s.scalars(select(Urun).where(Urun.isDelete == False, Urun.ID == id)).first()
    if not p:
        _msg(style="danger", alert="Hata", info="Ürün bulunamadı.", success=True)
        return redirect("/Admin/Products/Index")
    if request.method == "POST":
        title = (request.form.get("Title") or "").strip()
        p.Title = title
        p.Name = title
        if title:
            p.url = doseo.replace(title)
        p.Description = request.form.get("Description")
        p.isActive = _cb("isActive")
        p.OrderNo = int(request.form.get("OrderNo") or p.OrderNo)
        if _cb("DeleteImage1") and p.Image1:
            delete_upload_file(p.Image1)
            p.Image1 = None
        if _cb("DeleteImage2") and p.Image2:
            delete_upload_file(p.Image2)
            p.Image2 = None
        if _cb("DeleteImage3") and p.Image3:
            delete_upload_file(p.Image3)
            p.Image3 = None
        _upload_product_images(p)
        p.updateDateTime = datetime.now()
        s.commit()
        _msg(style="success", alert="Başarılı", info="Ürün güncellendi.", success=True)
        return redirect("/Admin/Products/Index")
    return render_template("admin/products_update.html", model=p, message=_pop_msg())


@bp.route("/Products/Delete/<int:id>")
@admin_required
def products_delete(id: int):
    s = _s()
    p = s.scalars(select(Urun).where(Urun.isDelete == False, Urun.ID == id)).first()
    if p:
        for im in (p.Image1, p.Image2, p.Image3):
            delete_upload_file(im)
        p.isDelete = True
        p.updateDateTime = datetime.now()
        s.commit()
        _msg(style="success", alert="Başarılı", info="Ürün silindi.", success=True)
    return redirect("/Admin/Products/Index")


@bp.route("/Products/Settings", methods=["GET", "POST"])
@admin_required
def products_settings():
    s = _s()
    first = s.scalars(select(Urun).where(Urun.isDelete == False).limit(1)).first()
    if not first:
        _msg(style="warning", alert="Uyarı", info="Önce ürün ekleyin.", success=True)
        return redirect("/Admin/Products/Index")
    if request.method == "POST":
        pid = int(request.form.get("ID") or 0)
        p = s.scalars(select(Urun).where(Urun.isDelete == False, Urun.ID == pid)).first()
        if not p:
            _msg(style="danger", alert="Hata", info="Ürün bulunamadı.", success=True)
            return redirect("/Admin/Products/Settings")
        p.HeroTitle = request.form.get("HeroTitle")
        p.m_title = request.form.get("m_title")
        p.m_description = request.form.get("m_description")
        p.m_keywords = request.form.get("m_keywords")
        p.m_canonicallink = request.form.get("m_canonicallink")
        p.updateDateTime = datetime.now()
        s.commit()
        _msg(style="success", alert="Başarılı", info="Sayfa ayarları güncellendi.", success=True)
        return redirect("/Admin/Products/Settings")
    return render_template("admin/products_settings.html", model=first, message=_pop_msg())


# ----- About -----
@bp.route("/About/settings", methods=["GET", "POST"])
@admin_required
def about_settings():
    s = _s()
    row = s.scalars(select(Hakkimizda).where(Hakkimizda.isDelete == False)).first()
    if not row:
        row = Hakkimizda(isActive=True, addDateTime=datetime.now(), isDelete=False)
        s.add(row)
        s.commit()
    if request.method == "POST":
        cid = int(request.form.get("ID") or 0)
        row = s.scalars(select(Hakkimizda).where(Hakkimizda.isDelete == False, Hakkimizda.ID == cid)).first()
        if not row:
            _msg(style="danger", alert="Hata", info="Kayıt bulunamadı.", success=True)
            return redirect("/Admin/About/settings")
        row.Name = request.form.get("Name")
        row.isActive = _cb("isActive")
        if row.Name:
            row.url = doseo.replace(row.Name)
        row.m_canonicallink = request.form.get("m_canonicallink")
        row.m_title = request.form.get("m_title")
        row.m_description = request.form.get("m_description")
        row.m_keywords = request.form.get("m_keywords")
        row.HeroTitle = request.form.get("HeroTitle")
        row.HeroSubTitle = request.form.get("HeroSubTitle")
        row.HeroDescription = request.form.get("HeroDescription")
        row.MissionTitle = request.form.get("MissionTitle")
        row.MissionText = request.form.get("MissionText")
        row.HistoryTitle = request.form.get("HistoryTitle")
        row.HistoryDescription = request.form.get("HistoryDescription")
        row.TimelineItem1Title = request.form.get("TimelineItem1Title")
        row.TimelineItem1Description = request.form.get("TimelineItem1Description")
        row.TimelineItem2Title = request.form.get("TimelineItem2Title")
        row.TimelineItem2Description = request.form.get("TimelineItem2Description")
        row.TimelineItem3Title = request.form.get("TimelineItem3Title")
        row.TimelineItem3Description = request.form.get("TimelineItem3Description")
        row.TimelineItem4Title = request.form.get("TimelineItem4Title")
        row.TimelineItem4Description = request.form.get("TimelineItem4Description")
        row.Stat1Value = request.form.get("Stat1Value")
        row.Stat1Label = request.form.get("Stat1Label")
        row.Stat2Value = request.form.get("Stat2Value")
        row.Stat2Label = request.form.get("Stat2Label")
        row.Stat3Value = request.form.get("Stat3Value")
        row.Stat3Label = request.form.get("Stat3Label")
        row.Stat4Value = request.form.get("Stat4Value")
        row.Stat4Label = request.form.get("Stat4Label")
        hf = request.files.get("HeroImage")
        if hf and hf.filename:
            row.HeroImage = save_upload_to_uploads(hf)
        histf = request.files.get("HistoryImage")
        if histf and histf.filename:
            row.HistoryImage = save_upload_to_uploads(histf)
        row.updateDateTime = datetime.now()
        s.commit()
        _msg(style="success", alert="Başarılı", info="Hakkımızda güncellendi.", success=True)
        return redirect("/Admin/About/settings")
    return render_template("admin/about_settings.html", model=row, message=_pop_msg())


# ----- Contact -----
@bp.route("/Contact/settings", methods=["GET", "POST"])
@admin_required
def contact_settings():
    s = _s()
    row = s.scalars(select(Iletisim).where(Iletisim.isDelete == False)).first()
    if not row:
        row = Iletisim(isActive=True, addDateTime=datetime.now(), isDelete=False)
        s.add(row)
        s.commit()
    if request.method == "POST":
        cid = int(request.form.get("ID") or 0)
        row = s.scalars(select(Iletisim).where(Iletisim.isDelete == False, Iletisim.ID == cid)).first()
        if not row:
            _msg(style="danger", alert="Hata", info="Kayıt bulunamadı.", success=True)
            return redirect("/Admin/Contact/settings")
        row.Name = request.form.get("Name")
        row.isActive = _cb("isActive")
        if row.Name:
            row.url = doseo.replace(row.Name)
        row.m_canonicallink = request.form.get("m_canonicallink")
        row.m_title = request.form.get("m_title")
        row.m_description = request.form.get("m_description")
        row.m_keywords = request.form.get("m_keywords")
        row.FormTitle = request.form.get("FormTitle")
        row.AddressTitle = request.form.get("AddressTitle")
        row.Address = request.form.get("Address")
        row.PhoneTitle = request.form.get("PhoneTitle")
        row.Phone1 = request.form.get("Phone1")
        row.Phone2 = request.form.get("Phone2")
        row.Phone3 = request.form.get("Phone3")
        row.Phone4 = request.form.get("Phone4")
        row.WorkingHoursTitle = request.form.get("WorkingHoursTitle")
        row.WorkingHours1 = request.form.get("WorkingHours1")
        row.WorkingHours2 = request.form.get("WorkingHours2")
        row.WorkingHours3 = request.form.get("WorkingHours3")
        row.MapEmbedUrl = request.form.get("MapEmbedUrl")
        row.updateDateTime = datetime.now()
        s.commit()
        _msg(style="success", alert="Başarılı", info="İletişim güncellendi.", success=True)
        return redirect("/Admin/Contact/settings")
    return render_template("admin/contact_settings.html", model=row, message=_pop_msg())


@bp.route("/Contact/MailSettings", methods=["GET", "POST"])
@admin_required
def contact_mail_settings():
    s = _s()
    if request.method == "POST":
        host = (request.form.get("SmtpHost") or "").strip()
        port = (request.form.get("SmtpPort") or "").strip()
        user = (request.form.get("SmtpUser") or "").strip()
        from_ = (request.form.get("SmtpFrom") or "").strip()
        to_ = (request.form.get("SmtpTo") or "").strip()
        if not (host and port and user and from_ and to_):
            _msg(style="danger", alert="Hata", info="Zorunlu alanları doldurun.", success=True)
            return redirect("/Admin/Contact/MailSettings")
        row = s.scalars(
            select(MailSettings).order_by(func.coalesce(MailSettings.updateDateTime, MailSettings.addDateTime).desc())
        ).first()
        if not row:
            row = MailSettings(addDateTime=datetime.now())
            s.add(row)
        row.SmtpHost = host
        row.SmtpPort = port
        row.SmtpEnableSsl = (request.form.get("SmtpEnableSsl") or "true").lower() == "true"
        row.SmtpUser = user
        pwd = request.form.get("SmtpPassword") or ""
        if pwd.strip():
            row.SmtpPassword = pwd
        row.SmtpFrom = from_
        row.SmtpTo = to_
        row.updateDateTime = datetime.now()
        s.commit()
        _msg(style="success", alert="Başarılı", info="Mail ayarları kaydedildi.", success=True)
        return redirect("/Admin/Contact/MailSettings")
    row = s.scalars(
        select(MailSettings).order_by(func.coalesce(MailSettings.updateDateTime, MailSettings.addDateTime).desc())
    ).first()
    vm = {
        "SmtpHost": row.SmtpHost if row else current_app.config.get("SMTP_HOST", ""),
        "SmtpPort": row.SmtpPort if row else str(current_app.config.get("SMTP_PORT", 587)),
        "SmtpEnableSsl": "true" if (row.SmtpEnableSsl if row else current_app.config.get("SMTP_ENABLE_SSL", True)) else "false",
        "SmtpUser": row.SmtpUser if row else current_app.config.get("SMTP_USER", ""),
        "SmtpPassword": "",
        "SmtpFrom": row.SmtpFrom if row else current_app.config.get("SMTP_FROM", ""),
        "SmtpTo": row.SmtpTo if row else current_app.config.get("SMTP_TO", ""),
    }
    return render_template("admin/mail_settings.html", model=vm, message=_pop_msg())


# ----- Site settings -----
@bp.route("/SiteSettings/Index", methods=["GET", "POST"])
@bp.route("/SiteSettings/", methods=["GET", "POST"])
@bp.route("/SiteSettings", methods=["GET", "POST"])
@admin_required
def site_settings_index():
    s = _s()
    row = s.scalars(
        select(SiteSettings).order_by(func.coalesce(SiteSettings.updateDateTime, SiteSettings.addDateTime).desc())
    ).first()
    if not row:
        row = SiteSettings(addDateTime=datetime.now())
        s.add(row)
        s.commit()
    if request.method == "POST":
        lf = request.files.get("LogoFile")
        if lf and lf.filename:
            suf = Path(secure_filename(lf.filename)).suffix or ".png"
            fn = f"logo_{int(datetime.now().timestamp() * 1000)}{suf}"
            lf.save(content_assets_img_dir() / fn)
            row.LogoPath = f"Content/assets/img/{fn}"
        ff = request.files.get("FaviconFile")
        if ff and ff.filename:
            suf2 = Path(secure_filename(ff.filename)).suffix or ".ico"
            fn2 = f"favicon_{int(datetime.now().timestamp() * 1000)}{suf2}"
            ff.save(www_root() / fn2)
            row.FaviconPath = fn2
        row.LogoAltText = request.form.get("LogoAltText")
        row.FooterText = request.form.get("FooterText")
        row.CopyrightText = request.form.get("CopyrightText")
        row.FacebookUrl = request.form.get("FacebookUrl")
        row.InstagramUrl = request.form.get("InstagramUrl")
        row.TwitterUrl = request.form.get("TwitterUrl")
        row.LinkedInUrl = request.form.get("LinkedInUrl")
        row.YouTubeUrl = request.form.get("YouTubeUrl")
        row.WhatsAppNumber = request.form.get("WhatsAppNumber")
        row.GoogleAnalyticsCode = request.form.get("GoogleAnalyticsCode")
        row.updateDateTime = datetime.now()
        s.commit()
        clear_site_settings_cache()
        _msg(style="success", alert="Başarılı", info="Site ayarları güncellendi.", success=True)
        return redirect("/Admin/SiteSettings/Index")
    return render_template("admin/site_settings.html", model=row, message=_pop_msg())


# ----- Contact messages -----
@bp.route("/ContactMessages/Index")
@admin_required
def contact_messages_index():
    s = _s()
    rows = list(
        s.scalars(select(ContactMessage).where(ContactMessage.isDelete == False).order_by(ContactMessage.addDateTime.desc())).all()
    )
    return render_template("admin/contact_messages_index.html", messages=rows, message=_pop_msg())


@bp.route("/ContactMessages/Details/<int:id>")
@admin_required
def contact_messages_details(id: int):
    s = _s()
    m = s.scalars(select(ContactMessage).where(ContactMessage.ID == id, ContactMessage.isDelete == False)).first()
    if not m:
        abort(404)
    if not m.IsRead:
        m.IsRead = True
        m.ReadDateTime = datetime.now()
        s.commit()
    return render_template("admin/contact_messages_details.html", model=m)


@bp.route("/ContactMessages/Delete/<int:id>", methods=["POST"])
@admin_required
def contact_messages_delete(id: int):
    s = _s()
    m = s.scalars(select(ContactMessage).where(ContactMessage.ID == id, ContactMessage.isDelete == False)).first()
    if m:
        m.isDelete = True
        m.updateDateTime = datetime.now()
        s.commit()
        _msg(style="success", alert="Başarılı", info="Mesaj silindi.", success=True)
    return redirect("/Admin/ContactMessages/Index")


@bp.route("/ContactMessages/MarkAsRead/<int:id>", methods=["POST"])
@admin_required
def contact_messages_mark_read(id: int):
    s = _s()
    m = s.scalars(select(ContactMessage).where(ContactMessage.ID == id, ContactMessage.isDelete == False)).first()
    if m:
        m.IsRead = True
        m.ReadDateTime = datetime.now()
        s.commit()
        return jsonify(success=True)
    return jsonify(success=False)


@bp.route("/Contact/Index")
@admin_required
def contact_index():
    return render_template("admin/contact_index.html")
