#!/usr/bin/env python3
"""Generates ../Controls/ui5-metadata.tsv.gz, the compact UI5 control metadata embedded in the UI5 indexer.

Input: the generated `api.json` files of the OpenUI5 SDK (Apache-2.0), one per library, e.g.
https://sdk.openui5.org/1.136.22/test-resources/sap/m/designtime/apiref/api.json

Usage (run from the project directory; downloads into a scratch directory, never into the repository):

    python3 -I tools/generate-ui5-metadata.py --version 1.136.22 --download <scratch-dir>
    python3 -I tools/generate-ui5-metadata.py --version 1.136.22 --input <scratch-dir>      # already downloaded

Output format (UTF-8 text, one record per line, tab separated, gzip-compressed with mtime 0):

    #ui5-metadata<TAB>OpenUI5 <version>
    L<TAB><library>
    C<TAB><class><TAB><base class><TAB><default aggregation><TAB><flags><TAB><description>
    p|e|a|s|x<TAB><name><TAB><type><TAB><flags><TAB><description>

`C` lines belong to the preceding `L` library; member lines (p = property, e = event, a = aggregation,
s = association, x = special setting such as `id` or `controllerName`) to the preceding `C` class. Flags: `d` deprecated, `m` multiple (0..n aggregation/association),
`r` restricted/protected visibility. Hidden and private members are left out. Descriptions are the first sentence of
the API documentation as plain text (at most 160 characters).
"""
import argparse
import gzip
import html
import json
import os
import re
import sys
import urllib.request

LIBRARIES = [
    "sap.ui.core", "sap.m", "sap.f", "sap.ui.layout", "sap.ui.table", "sap.ui.unified", "sap.uxap", "sap.tnt",
    "sap.ui.mdc", "sap.ui.integration", "sap.ui.codeeditor", "sap.ui.fl", "sap.ui.commons", "sap.ui.ux3",
    "sap.ui.suite",
]

TAG = re.compile(r"<[^>]+>")
SPACE = re.compile(r"\s+")
SENTENCE_END = re.compile(r"(?<=[.!?])\s")


def text(description, limit=160):
    if not description:
        return ""
    t = SPACE.sub(" ", html.unescape(TAG.sub(" ", description))).strip()
    m = SENTENCE_END.search(t)
    if m:
        t = t[: m.start()]
    if len(t) > limit:
        t = t[: limit - 1].rstrip() + "…"
    return t.replace("\t", " ")


def deprecated(o):
    return any(k.startswith("deprecated") for k in o)


def type_of(o):
    if "type" in o:
        return o["type"]
    ti = o.get("typeInfo") or {}
    types = ti.get("UI5Types")
    if types:
        return "|".join(types)
    return ti.get("template", "")


def flags(o, multiple=False):
    f = ""
    if deprecated(o):
        f += "d"
    if multiple:
        f += "m"
    if o.get("visibility") in ("restricted", "protected"):
        f += "r"
    return f


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--version", required=True)
    ap.add_argument("--input")
    ap.add_argument("--download")
    ap.add_argument("--output", default=os.path.join("Controls", "ui5-metadata.tsv.gz"))
    args = ap.parse_args()
    directory = args.download or args.input
    if not directory:
        sys.exit("--input or --download is required")
    os.makedirs(directory, exist_ok=True)
    lines = ["#ui5-metadata\tOpenUI5 " + args.version]
    for lib in LIBRARIES:
        path = os.path.join(directory, lib + ".json")
        if args.download:
            url = "https://sdk.openui5.org/%s/test-resources/%s/designtime/apiref/api.json" % (args.version, lib.replace(".", "/"))
            urllib.request.urlretrieve(url, path)
        with open(path, encoding="utf-8") as f:
            api = json.load(f)
        lines.append("L\t" + lib)
        for s in sorted(api.get("symbols", []), key=lambda s: s["name"]):
            if s.get("kind") != "class" or "ui5-metadata" not in s or s.get("visibility", "public") not in ("public", "protected", "restricted"):
                continue
            meta = s["ui5-metadata"]
            lines.append("\t".join(["C", s["name"], s.get("extends", ""), meta.get("defaultAggregation", ""), flags(s), text(s.get("description"))]))
            members = []
            for p in meta.get("properties", []):
                members.append(("p", p, False))
            for e in s.get("events", []):
                members.append(("e", e, False))
            for a in meta.get("aggregations", []):
                members.append(("a", a, a.get("cardinality") == "0..n"))
            for a in meta.get("associations", []):
                members.append(("s", a, a.get("cardinality") == "0..n"))
            for x in meta.get("specialSettings", []):
                members.append(("x", x, False))
            for kind, m, multiple in members:
                if m.get("visibility", "public") in ("hidden", "private"):
                    continue
                lines.append("\t".join([kind, m["name"], "" if kind == "e" else type_of(m), flags(m, multiple), text(m.get("description"))]))
    data = ("\n".join(lines) + "\n").encode("utf-8")
    os.makedirs(os.path.dirname(os.path.abspath(args.output)), exist_ok=True)
    with open(args.output, "wb") as f:
        with gzip.GzipFile(fileobj=f, mode="wb", compresslevel=9, mtime=0, filename="") as gz:
            gz.write(data)
    print("%d lines, %d bytes raw, %d bytes gzipped" % (len(lines), len(data), os.path.getsize(args.output)))


if __name__ == "__main__":
    main()
