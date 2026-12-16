"""Recover the developer's original script paths from the build and compare them with KORD/Assets.

Usage:
    python -I Tools/Validation/original_structure.py            report: where each original type is now
    python -I Tools/Validation/original_structure.py --check    exit 1 if a resolved type is not at its original path
    python -I Tools/Validation/original_structure.py --json F   also write the full plan as JSON

Read-only. Evidence (Docs/Reference/Original-Structure.md):
  - Unity's generated class UnitySourceGeneratedAssemblyMonoScriptTypes_v1 (obfuscated to `q`, file
    KORD/Assets/Scripts/Assembly-CSharp/q.cs) holds FilePathsData and TypesData: every script file path and
    its type full names as they were before obfuscation.
  - FilePathsData: per file, int32 big-endian type count, int32 path length, UTF-8 path.
    TypesData: per type, one flag byte, int32 big-endian length, UTF-8 "Namespace|Name".
  - The real script for a type is the exported file whose .meta GUID the scenes/prefabs/assets reference;
    without a reference, the single file that declares the type in its recorded namespace and is not a decoy.
  - Decoys: OPS adds fake classes with real names in fake namespaces. Many real MonoBehaviours are thin
    wrappers (`public sealed class X : <obfuscated base>` with only a constructor); the obfuscator appends
    its fake wrappers after the real ones, so an unreferenced thin wrapper whose constructor token is above
    the highest token of a referenced thin wrapper is a decoy, and one without a constructor token is
    unproven. Both stay unresolved.
"""
import json
import os
import re
import struct
import sys

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
ASSETS = os.path.join(ROOT, "KORD", "Assets")
OTHER_ASSEMBLIES = ("Scripts/Concentus/", "Scripts/LiteNetLib/", "Scripts/Normal.Realtime/",
                    "Scripts/Normal.Realtime.Shared/", "Scripts/OPS.Obfuscator/", "Editor/")
DECL = re.compile(r"^(?:\t| {4})?(?:public |internal |)(?:sealed |abstract |static |partial )*(?:class|struct|interface|enum)\s+(\w+)", re.M)


def find_table():
    for dp, dn, fn in os.walk(os.path.join(ASSETS, "Scripts")):
        for f in fn:
            if f.endswith(".cs"):
                s = open(os.path.join(dp, f), encoding="utf-8-sig", errors="replace").read()
                if "MonoScriptInfoGenerator" in s and "FilePathsData" in s:
                    return s
    sys.exit("generated MonoScript table not found under KORD/Assets/Scripts")


def decode(src):
    arr = {k: bytes(int(x) for x in re.findall(r"\d+", v))
           for k, v in re.findall(r"(FilePathsData|TypesData)\s*=\s*new byte\[\]\s*\{([^}]*)\}", src)}
    fp, i, files = arr["FilePathsData"], 0, []
    while i < len(fp):
        n, ln = struct.unpack(">ii", fp[i:i + 8]); i += 8
        files.append((n, fp[i:i + ln].decode("utf-8").lstrip("\\").replace("\\", "/"))); i += ln
    td, i, types = arr["TypesData"], 0, []
    while i < len(td):
        i += 1
        ln = struct.unpack(">i", td[i:i + 4])[0]; i += 4
        types.append(td[i:i + ln].decode("utf-8")); i += ln
    return files, types


def index():
    pat = re.compile(rb"guid: ([0-9a-f]{32})")
    refs, decls = {}, {}
    for dp, dn, fn in os.walk(ASSETS):
        for f in fn:
            p = os.path.join(dp, f)
            if f.endswith((".unity", ".prefab", ".asset", ".controller", ".mat")):
                for g in set(pat.findall(open(p, "rb").read())):
                    refs[g.decode()] = refs.get(g.decode(), 0) + 1
            elif f.endswith(".cs"):
                rel = os.path.relpath(p, ASSETS).replace("\\", "/")
                if rel.startswith(OTHER_ASSEMBLIES):
                    continue
                s = open(p, encoding="utf-8-sig", errors="replace").read()
                m = DECL.search(s)
                if m and m.group(1) == f[:-3]:
                    ns = re.search(r"^namespace\s+([\w.]+)", s, re.M)
                    meta = p + ".meta"
                    g = re.search(r"guid: (\w{32})", open(meta, encoding="utf-8").read()).group(1) if os.path.exists(meta) else ""
                    decls.setdefault(m.group(1), []).append(("Assets/" + rel, ns.group(1) if ns else "", g, wrapper_token(s)))
    return refs, decls


def wrapper_token(src):
    """Constructor token of a thin wrapper class, 0 for a wrapper without one, None for a full class."""
    body = re.sub(r"^\s*(using .*|\[.*\]|//.*)?$", "", src, flags=re.M)
    if not re.search(r"class \w+\s*:\s*\w", body) or len([l for l in body.splitlines() if l.strip()]) > 14:
        return None
    t = re.search(r"token (0x0*6[0-9A-Fa-f]{6})", src)
    return int(t.group(1), 16) if t else 0


def plan():
    files, types = decode(find_table())
    refs, decls = index()
    real_wrappers = [tok for lst in decls.values() for f, ns, g, tok in lst if tok and refs.get(g, 0)]
    wrapper_max = max(real_wrappers) if real_wrappers else 0
    rows, t = [], 0
    for n, path in files:
        ftypes = types[t:t + n]; t += n
        folder = os.path.dirname(path)
        names = {x.split("|")[1] for x in ftypes}
        seen = set()
        for full in ftypes:
            ns, name = full.split("|")
            if name in seen or any(ns == o or ns.endswith("." + o) for o in names - {name}):
                continue  # duplicate entry or nested type
            seen.add(name)
            cands = [(f, cns, refs.get(g, 0), tok) for f, cns, g, tok in decls.get(name, [])]
            used = [c for c in cands if c[2]]
            in_ns = [c for c in cands if c[1] == ns and (c[3] is None or 0 < c[3] <= wrapper_max)]
            if len(used) == 1:
                pick, ev = used[0], "verified: referenced"
            elif len(used) > 1 and len([c for c in used if c[1] == ns]) == 1:
                pick, ev = [c for c in used if c[1] == ns][0], "verified: referenced, namespace match"
            elif not used and len(in_ns) == 1:
                pick, ev = in_ns[0], "reconstructed: unique copy in the original namespace"
            else:
                rows.append({"type": full, "original_file": path, "evidence": "unresolved", "candidates": [c[0] for c in cands]})
                continue
            want = folder + "/" + name + ".cs"
            rows.append({"type": full, "original_file": path, "evidence": ev, "now": pick[0], "original_path": want,
                         "in_place": pick[0] == want, "refs": pick[2]})
    return rows


def main():
    rows = plan()
    resolved = [r for r in rows if r["evidence"] != "unresolved"]
    misplaced = [r for r in resolved if not r["in_place"]]
    if "--json" in sys.argv:
        json.dump(rows, open(sys.argv[sys.argv.index("--json") + 1], "w", encoding="utf-8"), indent=1, ensure_ascii=False)
    for r in misplaced:
        print(f"NOT IN PLACE  {r['type']}: {r['now']} -> {r['original_path']} ({r['evidence']})")
    print(f"original types: {len(rows)}; resolved {len(resolved)} "
          f"({sum(r['evidence'].startswith('verified') for r in resolved)} verified); "
          f"in place {len(resolved) - len(misplaced)}; unresolved {len(rows) - len(resolved)}")
    return 1 if ("--check" in sys.argv and misplaced) else 0


if __name__ == "__main__":
    sys.exit(main())
