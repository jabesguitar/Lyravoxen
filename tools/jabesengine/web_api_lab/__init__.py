"""Local, opt-in API engineering aid; never launches a browser or calls a service."""
from importlib import metadata
from pathlib import Path
import json
import re
import shutil
from urllib.parse import urlsplit

CATALOG = Path(__file__).with_name("catalog.json")
MAX_BYTES = 4 * 1024 * 1024
MAX_ENTRIES = 5000
STATIC = re.compile(r"[A-Za-z][A-Za-z0-9_-]{0,63}")
PARAM = re.compile(r"\{([A-Za-z][A-Za-z0-9_]{0,31})\}")
VALUE = re.compile(r"[A-Za-z0-9_-]{1,128}")
HOST = re.compile(r"[a-z0-9.-]{1,253}")


def passive_status():
    """Presence, not execution. Never import the optional external package."""
    catalog = json.loads(CATALOG.read_text(encoding="utf-8"))
    try:
        version = metadata.version("reverse-api-engineer")
    except metadata.PackageNotFoundError:
        version = None
    return {
        "catalog": catalog,
        "installed_version": version,
        "cli_detected": bool(shutil.which("reverse-api-engineer")),
        "execution_verified": False,
        "automatic_network": False,
        "automatic_install": False,
    }


def _url(value):
    if not isinstance(value, str) or len(value) > 4096 or any(
        ord(c) <= 32 or ord(c) >= 127 or c == "\\" for c in value
    ):
        raise ValueError("invalid URL")
    parts = urlsplit(value)
    host = parts.hostname
    if (parts.scheme not in ("http", "https") or not host or
            not HOST.fullmatch(host) or parts.username is not None or
            parts.password is not None or parts.fragment):
        raise ValueError("invalid URL origin")
    if parts.scheme == "http" and host not in ("localhost", "127.0.0.1"):
        raise ValueError("HTTP only permitted for local development")
    port = parts.port
    if port == 0:
        raise ValueError("invalid URL port")
    normalized = (parts.scheme, host, port or (443 if parts.scheme == "https" else 80))
    # Reject ambiguous encoded, traversal, or non-canonical URL paths.
    path = parts.path or "/"
    if "%" in path or "//" in path or any(x in (".", "..") for x in path.split("/")):
        raise ValueError("invalid path")
    return normalized, path, parts


def _route(template):
    if not isinstance(template, str) or len(template) > 256 or not template.startswith("/"):
        raise ValueError("route must be a literal path or a named path template")
    pieces = template[1:].split("/")
    if len(pieces) > 10 or not all(pieces):
        raise ValueError("invalid route")
    names = []
    for piece in pieces:
        param = PARAM.fullmatch(piece)
        if param:
            if param.group(1) in names:
                raise ValueError("duplicate parameter")
            names.append(param.group(1))
        elif not STATIC.fullmatch(piece):
            raise ValueError("invalid route segment")
    return pieces, names


def _matches(pieces, path):
    values = path[1:].split("/")
    return len(pieces) == len(values) and all(
        bool(VALUE.fullmatch(value)) if PARAM.fullmatch(piece) else piece == value
        for piece, value in zip(pieces, values)
    )


def draft_from_har(document, *, origin, routes):
    """Draft explicitly allowed GET JSON routes from local HAR; no sample values.

    The caller attests permission. The parser never transmits content, replays
    requests, exports headers/cookies/bodies/query values or guesses endpoints.
    """
    authorized, path, parts = _url(origin)
    if path != "/" or parts.query:
        raise ValueError("provide only the authorized origin")
    if not 1 <= len(routes) <= 50 or len(set(routes)) != len(routes):
        raise ValueError("provide 1–50 distinct allowed route templates")
    allowed = {route: _route(route) for route in routes}
    if not isinstance(document, dict) or not isinstance(document.get("log"), dict):
        raise ValueError("invalid HAR log")
    entries = document["log"].get("entries")
    if not isinstance(entries, list) or len(entries) > MAX_ENTRIES:
        raise ValueError("invalid or oversized HAR entries")
    statuses = {}
    for entry in entries:
        if not isinstance(entry, dict):
            continue
        request, response = entry.get("request"), entry.get("response")
        if not isinstance(request, dict) or not isinstance(response, dict):
            continue
        if request.get("method") != "GET":
            continue
        try:
            observed, path, _ = _url(request.get("url"))
        except ValueError:
            continue
        if observed != authorized:
            continue
        matches = [route for route, (segments, _) in allowed.items() if _matches(segments, path)]
        if len(matches) != 1:
            continue
        status = response.get("status")
        content = response.get("content")
        if type(status) is not int or not 200 <= status < 300 or not isinstance(content, dict):
            continue
        mime = content.get("mimeType")
        if not isinstance(mime, str):
            continue
        mime = mime.split(";", 1)[0].strip().lower()
        if mime != "application/json" and not (mime.startswith("application/") and mime.endswith("+json")):
            continue
        statuses.setdefault(matches[0], set()).add(status)
    paths = {}
    for route in sorted(statuses):
        names = allowed[route][1]
        paths[route] = {"get": {
            "parameters": [{"name": name, "in": "path", "required": True,
                            "schema": {"type": "string"}} for name in names],
            "responses": {str(status): {"description": "Observed successful JSON response; schema not inferred"}
                          for status in sorted(statuses[route])},
        }}
    return {
        "openapi": "3.0.3",
        "info": {"title": "Local API contract draft", "version": "0.1.0",
                 "description": "Metadata only. Independent review required before implementation."},
        "paths": paths,
        "x-jabesengine-review-required": True,
        "x-jabesengine-network-executed": False,
    }


def read_har(path, *, origin, routes):
    with Path(path).open("rb") as source:
        data = source.read(MAX_BYTES + 1)
    if len(data) > MAX_BYTES:
        raise ValueError("HAR exceeds 4 MiB lab limit")
    return draft_from_har(json.loads(data), origin=origin, routes=routes)
