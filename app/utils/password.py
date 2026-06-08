import hashlib


def hash_password(password: str | None) -> str | None:
    if not password:
        return None
    return hashlib.md5(password.encode("utf-8")).hexdigest()


def verify_password(password: str | None, hashed: str | None) -> bool:
    if not password or not hashed:
        return False
    return hash_password(password).lower() == hashed.lower()
