"""Repository checks for KORD. Read-only: it reports, it never changes a file.

Usage (from any folder):
    python -I Tools/Validation/validate_repo.py            full check of the working tree
    python -I Tools/Validation/validate_repo.py --staged   also check the staged change (pre-commit hook)

Checks:
  structure   required root files and folders exist; no stray files in the repository root
  links       every relative Markdown link outside KORD/ points at an existing file
  paths       no reference to the old project folder name outside the files that record history
  machine     no absolute path of one machine (user folders, Downloads, Temp) in any text file
  meta        every asset under KORD/Assets has a .meta file and every .meta has its asset
  tracked     nothing from Library/, Temp/, Logs/, UserSettings/ or obj/ is tracked by git
  secrets     ID fields are blank in tracked files; no private keys or keystores are tracked
  docs        (--staged) a change to scripts, tools or settings comes with an update to Continue-Here.md or Changelog.md

Exit code: 0 = no errors (warnings allowed), 1 = errors found.
"""
import json
import os
import re
import subprocess
import sys

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
PROJECT = os.path.join(ROOT, "KORD")
OLD_NAME = "Exported" + "Project"  # split so this file does not match its own check

# The root holds only the entry files and the folders below; every other document lives in Docs/.
REQUIRED_ROOT = ["README.md", "AGENTS.md", "CLAUDE.md", ".gitignore", ".gitattributes", ".editorconfig"]
REQUIRED_DOCS = ["Docs/README.md", "Docs/Start-Here.md", "Docs/Continue-Here.md", "Docs/Status.md",
                 "Docs/Changelog.md", "Docs/Roadmap.md", "Docs/Known-Issues.md"]
REQUIRED_DIRS = ["KORD/Assets", "KORD/Packages", "KORD/ProjectSettings", "Docs", "Tools", "Recovered",
                 "Server"]
# Logs/ and Scratch/ are local and git-ignored.
ALLOWED_ROOT = set(REQUIRED_ROOT) | {".git", ".github", ".githooks", "KORD", "Docs", "Tools", "Recovered", "Server",
                                     "Scratch", "Logs"}
# Files that record history may name the old folder.
HISTORY_OK = ("Docs/History/", "Docs/Reports/", "Docs/Changelog.md", "Recovered/")
UNITY_GENERATED = ("Library/", "Temp/", "Logs/", "UserSettings/", "obj/")

# Tools/Build/large_assets.py
LARGE_ASSETS = {
    "KORD/Assets/Scenes/kids party/LightProbes.asset": "KORD/LargeAssets/kids-party-LightProbes.asset.xz",
    "KORD/Assets/Scenes/monument/LightProbes.asset": "KORD/LargeAssets/monument-LightProbes.asset.xz",
}

errors, warnings = [], []


def git(*args):
    r = subprocess.run(["git", "-C", ROOT, *args], capture_output=True, text=True, encoding="utf-8")
    return r.stdout.splitlines() if r.returncode == 0 else []


def rel(p):
    return os.path.relpath(p, ROOT).replace("\\", "/")


def check_machine_paths():
    pattern = r"([A-Za-z]:[\\/]+|/[a-z]/)(Users|Downloads|Temp|Work)[\\/]"
    for hit in git("grep", "--cached", "-nIE", pattern):
        errors.append("machine path: " + hit[:160])


def check_structure():
    for f in REQUIRED_ROOT:
        if not os.path.isfile(os.path.join(ROOT, f)):
            errors.append(f"structure: missing root file {f}")
    for f in REQUIRED_DOCS:
        if not os.path.isfile(os.path.join(ROOT, f)):
            errors.append(f"structure: missing {f}")
    for d in REQUIRED_DIRS:
        if not os.path.isdir(os.path.join(ROOT, d)):
            errors.append(f"structure: missing folder {d}")
    for name in os.listdir(ROOT):
        if name not in ALLOWED_ROOT:
            errors.append(f"structure: unexpected item in the repository root: {name} (see Docs/Reference/Directory-Structure.md)")


LINK = re.compile(r"\[[^\]]*\]\(([^)\s]+)(?:\s+\"[^\"]*\")?\)")


def check_links():
    for dp, dn, fn in os.walk(ROOT):
        r = rel(dp)
        dn[:] = [d for d in dn if not (d.startswith(".git") or (r == "." and d in ("KORD", "Scratch")))]
        for f in fn:
            if not f.endswith(".md"):
                continue
            path = os.path.join(dp, f)
            text = open(path, encoding="utf-8", errors="replace").read()
            text = re.sub(r"```.*?```", "", text, flags=re.S)
            for m in LINK.finditer(text):
                target = m.group(1)
                if re.match(r"^[a-z]+:|^#", target):
                    continue
                target = target.split("#")[0].split(":")[0] if not re.match(r"^[A-Za-z]:", target) else target
                target = target.replace("%20", " ")
                if not target:
                    continue
                full = os.path.normpath(os.path.join(dp, target))
                if not os.path.exists(full):
                    errors.append(f"links: {rel(path)} -> {m.group(1)} (not found)")


def check_paths():
    files = git("ls-files")
    for f in files:
        if f.startswith(HISTORY_OK) or f.startswith("KORD/") or f.endswith(("validate_repo.py",)):
            continue
        if not f.endswith((".md", ".py", ".ps1", ".sh", ".json", ".txt", ".yml", ".yaml", ".tsv")):
            continue
        p = os.path.join(ROOT, f)
        if not os.path.isfile(p):
            continue
        for n, line in enumerate(open(p, encoding="utf-8", errors="replace"), 1):
            if OLD_NAME in line:
                warnings.append(f"paths: {f}:{n} names the old folder {OLD_NAME}")


def check_meta():
    """Every tracked asset and folder under KORD/Assets has a tracked .meta, and every tracked .meta has its asset.
    Reads what Git tracks (staged state included), not the disk, so a clean clone (CI) and this machine agree:
    a folder whose only contents are git-ignored files is empty on a clone and its .meta an orphan."""
    files = [f for f in git("-c", "core.quotepath=off", "ls-files", "--cached", "KORD/Assets") if f]
    tracked = set(files)
    # Stored compressed because GitHub refuses files over 100 MB; the .meta is tracked, the asset is not.
    for asset, archive in LARGE_ASSETS.items():
        if git("ls-files", "--cached", archive):
            tracked.add(asset)
        else:
            errors.append(f"assets: missing archive {archive}")
    dirs = set()
    for f in files:
        parts = f.split("/")
        for k in range(3, len(parts)):
            dirs.add("/".join(parts[:k]))
    for f in files:
        name = f.rsplit("/", 1)[-1]
        if name.startswith("."):
            continue
        if f.endswith(".meta"):
            if f[:-5] not in tracked and f[:-5] not in dirs:
                errors.append(f"meta: orphan {f}")
        elif f + ".meta" not in tracked:
            errors.append(f"meta: no .meta for {f}")
    for d in dirs:
        if d != "KORD/Assets" and not d.rsplit("/", 1)[-1].startswith(".") and d + ".meta" not in tracked:
            errors.append(f"meta: no .meta for folder {d}")


# Folders of code written for this project rather than recovered from the game (Docs/Known-Issues.md).
ADDED_CODE = ()


def check_boot_hooks():
    """Every active [RuntimeInitializeOnLoadMethod] in the recovered scripts must be one the shipped build
    registers (KI-014). Code added on purpose is skipped: installed SDKs (outside Assets/Scripts) and
    anything listed in ADDED_CODE."""
    shipped = os.path.join(ROOT, "Recovered", "BuildData", "RuntimeInitializeOnLoads.json")
    assets = os.path.join(PROJECT, "Assets", "Scripts")
    if not (os.path.isfile(shipped) and os.path.isdir(assets)):
        return
    allowed = {(e["className"], e["methodName"])
               for e in json.load(open(shipped, encoding="utf-8-sig")).get("root", [])}
    for dp, dn, fn in os.walk(assets):
        if "Editor" in dp.replace("\\", "/").split("/"):
            continue
        if any(rel(dp).replace("\\", "/").startswith(a) for a in ADDED_CODE):
            continue
        for f in fn:
            if not f.endswith(".cs"):
                continue
            path = os.path.join(dp, f)
            lines = open(path, encoding="utf-8-sig", errors="replace").read().splitlines()
            for i, line in enumerate(lines):
                if not re.match(r"\s*\[RuntimeInitializeOnLoadMethod", line):
                    continue
                j = i + 1
                while j < len(lines) and re.match(r"\s*\[", lines[j]):
                    j += 1
                m = re.search(r"(\w+)\s*\(", lines[j]) if j < len(lines) else None
                ind = len(lines[j]) - len(lines[j].lstrip()) if j < len(lines) else 0
                cls = None
                for k in range(i, -1, -1):
                    c = re.match(r"(\s*)[\w ]*\b(?:class|struct)\s+(\w+)", lines[k])
                    if c and len(c.group(1)) < ind:
                        cls = c.group(2)
                        break
                if not m or (cls, m.group(1)) not in allowed:
                    errors.append(f"boot hooks: {rel(path)}:{i + 1} {cls}.{m.group(1) if m else '?'} is not registered by "
                                  "the shipped build (Recovered/BuildData/RuntimeInitializeOnLoads.json); see KI-014")


def check_tracked():
    for f in git("ls-files", "KORD"):
        sub = f[len("KORD/"):]
        if sub.startswith(UNITY_GENERATED):
            errors.append(f"tracked: generated Unity file is tracked: {f}")


BLANK_FIELDS = [
    ("KORD/Assets/Resources/NormcoreAppSettings.asset", "_normcoreAppKey"),
    ("KORD/Assets/Resources/OculusPlatformSettings.asset", "ovrAppID"),
    ("KORD/Assets/Resources/OculusPlatformSettings.asset", "ovrMobileAppID"),
    ("KORD/ProjectSettings/ProjectSettings.asset", "cloudProjectId"),
    ("KORD/ProjectSettings/ProjectSettings.asset", "organizationId"),
]
PRIVATE_KEY = re.compile(r"-----BEGIN (RSA |EC |OPENSSH |DSA )?PRIVATE KEY-----")


def check_secrets(paths=None):
    for f, field in BLANK_FIELDS:
        p = os.path.join(ROOT, f)
        if os.path.isfile(p):
            m = re.search(r"^\s*" + re.escape(field) + r":[ \t]*(\S*)", open(p, encoding="utf-8", errors="replace").read(), re.M)
            if m and m.group(1):
                errors.append(f"secrets: {f} field {field} is not blank (keep your own IDs out of git; see Docs/Development/Setup.md)")
    for f in (paths if paths is not None else git("ls-files")):
        if f.lower().endswith((".keystore", ".jks", ".p12", ".pfx", ".pem", ".env")):
            errors.append(f"secrets: key or environment file is tracked: {f}")
            continue
        if f.endswith((".md", ".py", ".cs", ".json", ".txt", ".asset", ".yml")):
            p = os.path.join(ROOT, f)
            if os.path.isfile(p) and os.path.getsize(p) < 2_000_000:
                if PRIVATE_KEY.search(open(p, encoding="utf-8", errors="replace").read()):
                    errors.append(f"secrets: private key block in {f}")


def check_docs_staged():
    staged = git("diff", "--cached", "--name-only")
    if not staged:
        return staged
    code = [f for f in staged if f.startswith(("KORD/Assets/Scripts/", "KORD/ProjectSettings/", "KORD/Packages/", "Tools/"))]
    docs = [f for f in staged if f in ("Docs/Continue-Here.md", "Docs/Changelog.md")]
    if code and not docs:
        errors.append(f"docs: {len(code)} staged code/settings/tool file(s) but no update to Docs/Continue-Here.md or Docs/Changelog.md "
                      "(AGENTS.md: documentation is part of done). Bypass only for pure formatting with --no-verify and say so in the message.")
    return staged


def main():
    staged_mode = "--staged" in sys.argv
    check_structure()
    check_links()
    check_paths()
    check_machine_paths()
    check_meta()
    check_boot_hooks()
    check_tracked()
    if staged_mode:
        staged = check_docs_staged()
        check_secrets([f for f in staged if os.path.isfile(os.path.join(ROOT, f))])
    else:
        check_secrets()
    for w in warnings:
        print("WARN ", w)
    for e in errors:
        print("ERROR", e)
    print(f"validate_repo: {len(errors)} error(s), {len(warnings)} warning(s)")
    return 1 if errors else 0


if __name__ == "__main__":
    sys.exit(main())
