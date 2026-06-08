from __future__ import annotations

import uuid
from pathlib import Path

from flask import abort, current_app
from werkzeug.utils import secure_filename


def www_root() -> Path:
    return Path(current_app.config["WWW_ROOT"])


def uploads_dir() -> Path:
    p = www_root() / "Uploads"
    p.mkdir(parents=True, exist_ok=True)
    return p


def content_assets_img_dir() -> Path:
    p = www_root() / "Content" / "assets" / "img"
    p.mkdir(parents=True, exist_ok=True)
    return p


def save_upload_to_uploads(storage) -> str:
    """ASP.NET ProductsController.SaveImageFile ile aynı: GUID_orijinalad"""
    orig = secure_filename(storage.filename or "file")
    unique = f"{uuid.uuid4()}_{orig}"
    dest = uploads_dir() / unique
    storage.save(dest)
    return unique


def delete_upload_file(filename: str | None) -> None:
    if not filename or "/" in filename or "\\" in filename:
        return
    p = uploads_dir() / filename
    if p.is_file():
        try:
            p.unlink()
        except OSError:
            pass


def safe_send_path(root: Path, rel: str) -> Path:
    """Path traversal koruması."""
    target = (root / rel).resolve()
    try:
        target.relative_to(root.resolve())
    except ValueError:
        abort(404)
    return target
