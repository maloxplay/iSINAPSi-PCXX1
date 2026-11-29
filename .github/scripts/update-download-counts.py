#!/usr/bin/env python3
"""Collect GitHub Releases asset download_count into docs/data/downloads.json.

Reads the configurable product list in .github/download-sources.json.
A product with no repo, a missing repo, or zero public releases is marked
«coming» (the site shows «in arrivo», never a fake zero). Drafts are skipped;
prereleases are included. The file is rewritten only when the numbers change.
"""
from __future__ import annotations

import json
import os
import sys
import urllib.error
import urllib.request
from datetime import datetime, timezone
from pathlib import Path
from zoneinfo import ZoneInfo

ROOT = Path(__file__).resolve().parents[2]
SOURCES = ROOT / ".github" / "download-sources.json"
OUTPUT = ROOT / "docs" / "data" / "downloads.json"
ROME = ZoneInfo("Europe/Rome")
API_VERSION = "2022-11-28"
UA = "iSINAPSi-download-counters (https://github.com/maloxplay/iSINAPSi-PCXX1)"


def now_rome() -> datetime:
    return datetime.now(timezone.utc).astimezone(ROME)


def load_sources() -> list[dict]:
    data = json.loads(SOURCES.read_text(encoding="utf-8"))
    products = data.get("products")
    if not isinstance(products, list) or not products:
        raise SystemExit("download-sources.json: elenco «products» mancante o vuoto")
    return products


def request_json(url: str, token: str | None):
    headers = {
        "Accept": "application/vnd.github+json",
        "X-GitHub-Api-Version": API_VERSION,
        "User-Agent": UA,
    }
    if token:
        headers["Authorization"] = f"Bearer {token}"
    req = urllib.request.Request(url, headers=headers, method="GET")
    try:
        with urllib.request.urlopen(req, timeout=45) as resp:
            body = json.loads(resp.read().decode("utf-8"))
            return resp.status, body, resp.headers.get("Link", "")
    except urllib.error.HTTPError as exc:
        exc.read()
        return exc.code, None, ""


def next_link(link_header: str) -> str | None:
    if not link_header:
        return None
    for part in link_header.split(","):
        if 'rel="next"' in part:
            start = part.find("<")
            end = part.find(">", start)
            if start != -1 and end != -1:
                return part[start + 1 : end]
    return None


def fetch_releases(repo: str, token: str | None) -> tuple[str, list | None]:
    """Return (state, releases) where state is ok, missing, or error."""
    url = f"https://api.github.com/repos/{repo}/releases?per_page=100"
    releases: list = []
    while url:
        code, body, link = request_json(url, token)
        if code in (404, 403):
            return "missing", None
        if code != 200 or not isinstance(body, list):
            print(f"errore API {code} per {repo}", file=sys.stderr)
            return "error", None
        releases.extend(body)
        url = next_link(link)
    return "ok", releases


def coming(pid: str, name: str, repo: str | None) -> dict:
    return {
        "id": pid,
        "name": name,
        "repo": repo,
        "status": "coming",
        "total": None,
        "releases": [],
    }


def summarize(pid: str, name: str, repo: str, releases: list) -> dict:
    rows = []
    for rel in releases:
        if not isinstance(rel, dict) or rel.get("draft"):
            continue
        count = 0
        for asset in rel.get("assets") or []:
            if isinstance(asset, dict):
                try:
                    count += int(asset.get("download_count") or 0)
                except (TypeError, ValueError):
                    pass
        rows.append(
            {
                "tag": rel.get("tag_name") or "",
                "prerelease": bool(rel.get("prerelease")),
                "published_at": rel.get("published_at") or "",
                "download_count": count,
            }
        )
    if not rows:
        return coming(pid, name, repo)
    rows.sort(key=lambda r: r["published_at"] or "", reverse=True)
    return {
        "id": pid,
        "name": name,
        "repo": repo,
        "status": "available",
        "total": sum(r["download_count"] for r in rows),
        "releases": rows,
    }


def comparable(payload: dict) -> dict:
    return {"products": payload.get("products") or {}}


def main() -> int:
    token = os.environ.get("GITHUB_TOKEN") or os.environ.get("GH_TOKEN") or None
    products: dict[str, dict] = {}
    errors = 0

    for entry in load_sources():
        if not isinstance(entry, dict):
            raise SystemExit("prodotto non valido in download-sources.json")
        pid = str(entry.get("id") or "").strip()
        name = str(entry.get("name") or pid)
        repo = str(entry.get("repo") or "").strip()
        if not pid:
            raise SystemExit("prodotto senza id in download-sources.json")
        if not repo:
            products[pid] = coming(pid, name, None)
            continue
        state, releases = fetch_releases(repo, token)
        if state == "error":
            errors += 1
            print(f"impossibile leggere le release di {repo}", file=sys.stderr)
            continue
        if state == "missing" or not releases:
            products[pid] = coming(pid, name, repo)
            continue
        products[pid] = summarize(pid, name, repo, releases)

    if errors:
        # Do not rewrite the file with incomplete data.
        return 1

    new_doc = {
        "updated_at": now_rome().isoformat(timespec="seconds"),
        "products": products,
    }

    OUTPUT.parent.mkdir(parents=True, exist_ok=True)
    if OUTPUT.exists():
        try:
            old = json.loads(OUTPUT.read_text(encoding="utf-8"))
        except json.JSONDecodeError:
            old = {}
        if comparable(old) == comparable(new_doc):
            print("Nessun cambiamento nei conteggi: file non modificato.")
            return 0

    OUTPUT.write_text(json.dumps(new_doc, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
    print(f"Scritto {OUTPUT.relative_to(ROOT)}")
    for pid, item in products.items():
        if item["status"] == "available":
            latest = item["releases"][0]["tag"] if item["releases"] else "—"
            print(f"  {pid}: {item['total']} totali (ultima {latest})")
        else:
            print(f"  {pid}: in arrivo")
    return 0


if __name__ == "__main__":
    sys.exit(main())
