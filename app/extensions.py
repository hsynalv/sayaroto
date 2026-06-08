from __future__ import annotations

from flask_wtf.csrf import CSRFProtect
from sqlalchemy import create_engine
from sqlalchemy.orm import scoped_session, sessionmaker

csrf = CSRFProtect()

engine = None
db_session: scoped_session | None = None


def init_db(app):
    global engine, db_session
    uri = app.config.get("SQLALCHEMY_DATABASE_URI")
    if not uri:
        engine = None
        db_session = None
        return
    engine = create_engine(uri, pool_pre_ping=True)
    db_session = scoped_session(sessionmaker(bind=engine, autoflush=False, autocommit=False))


def shutdown_db(_exc=None):
    if db_session is not None:
        db_session.remove()
