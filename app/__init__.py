from __future__ import annotations

import os
from pathlib import Path

from dotenv import load_dotenv
from flask import Flask, abort, request, send_from_directory
from werkzeug.routing import BaseConverter

from app.config import Config
from app.extensions import csrf, init_db, shutdown_db  # noqa: E402
from app.utils.urls import media_href


class _FaviconConverter(BaseConverter):
    regex = r"favicon_[^/]+"


def create_app() -> Flask:
    load_dotenv(Path(__file__).resolve().parent.parent / ".env", override=False)

    app = Flask(
        __name__,
        template_folder="templates",
        static_folder="static",
        instance_relative_config=True,
    )
    app.config.from_object(Config)

    app.jinja_env.filters["media_href"] = media_href

    app.url_map.converters["favicon"] = _FaviconConverter

    init_db(app)
    app.teardown_appcontext(shutdown_db)

    csrf.init_app(app)
    app.config.setdefault("WTF_CSRF_CHECK_DEFAULT", True)

    @app.before_request
    def _inject_site_settings():
        from datetime import datetime
        from flask import g

        from app.utils.site_settings import get_site_settings

        g.site_settings = get_site_settings(app)
        g.now_year = datetime.now().year

    def _www() -> Path:
        return Path(app.config["WWW_ROOT"])

    @app.get("/Content/<path:rel>")
    def serve_content(rel: str):
        root = _www() / "Content"
        if not root.is_dir():
            abort(404)
        return send_from_directory(root, rel, conditional=True)

    @app.get("/Uploads/<path:rel>")
    def serve_uploads(rel: str):
        root = _www() / "Uploads"
        if not root.is_dir():
            abort(404)
        return send_from_directory(root, rel, conditional=True)

    @app.get("/<favicon:name>")
    def serve_root_favicon(name: str):
        f = _www() / name
        if f.is_file():
            return send_from_directory(str(f.parent), f.name, conditional=True)
        abort(404)

    from app.blueprints import public_routes
    from app.blueprints.admin import bp as admin_bp

    app.register_blueprint(public_routes.bp)
    app.register_blueprint(admin_bp)

    from app.blueprints.admin.views import contact_messages_mark_read

    csrf.exempt(contact_messages_mark_read)

    return app
