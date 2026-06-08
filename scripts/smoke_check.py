"""Bağımlılık ve uygulama fabrikası kontrolü (DB zorunlu değil)."""

from __future__ import annotations

import sys
from pathlib import Path


def main() -> int:
    root = Path(__file__).resolve().parent.parent
    sys.path.insert(0, str(root))

    try:
        from dotenv import load_dotenv

        load_dotenv(root / ".env", override=False)
    except ImportError:
        pass

    from app import create_app

    app = create_app()
    rules = list(app.url_map.iter_rules())
    print(f"OK create_app, {len(rules)} route")

    with app.test_client() as c:
        r = c.get("/robots.txt")
        print(f"GET /robots.txt -> {r.status_code}")

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
