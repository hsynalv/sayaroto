"""Site içi medya yollarını tek biçime getirir (eski ~/Uploads, \\, //Content vb.)."""


def media_href(path: str | None) -> str:
    if path is None:
        return ""
    p = str(path).strip()
    if not p:
        return ""
    p = p.replace("\\", "/")
    low = p.lower()
    if low.startswith(("http://", "https://")):
        return p
    while p.startswith("//"):
        p = p[1:]
    if p.startswith("~/"):
        p = p[2:]
    if not p.startswith("/"):
        lp = p.lower()
        if lp.startswith("content/") or lp.startswith("uploads/"):
            p = "/" + p
        else:
            p = "/Uploads/" + p
    return p
