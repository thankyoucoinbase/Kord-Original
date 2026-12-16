"""Compile the KORD Unity project in batchmode and report the C# errors.

Usage:
    python -I Tools/Build/unity_compile.py [--editor <Unity.exe>] [--cap-gb 4] [--log <file>]

Opens KORD/ in its own Unity instance (-batchmode -quit, Android target), so it never touches an editor
someone else has open. Refuses to start when KORD/Temp/UnityLockfile exists (another Unity has the project
open). Runs through memory_cap.py, so no Unity process can take more than --cap-gb of memory. The log goes to Logs/ beside the repository (git-ignored) unless --log is given.

Exit code: 0 = compiled with 0 errors; 1 = compile errors (listed); 2 = could not run.
"""
import argparse
import datetime
import os
import re
import subprocess
import sys

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
PROJECT = os.path.join(ROOT, "KORD")
DEFAULT_EDITOR = r"C:\Program Files\Unity\Hub\Editor\2022.3.49f1\Editor\Unity.exe"
MEMORY_CAP = os.path.join(os.path.dirname(os.path.abspath(__file__)), "memory_cap.py")


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--editor", default=os.environ.get("KORD_UNITY_EDITOR", DEFAULT_EDITOR))
    ap.add_argument("--cap-gb", type=float, default=4)
    ap.add_argument("--log")
    ap.add_argument("--parse", metavar="LOG", help="only report on an existing log; do not run Unity")
    a = ap.parse_args()
    if a.parse:
        return report(a.parse, 0)

    if os.path.exists(os.path.join(PROJECT, "Temp", "UnityLockfile")):
        print("KORD/Temp/UnityLockfile exists: another Unity instance has the project open. Close it first.")
        return 2
    if not os.path.isfile(a.editor):
        print(f"Unity editor not found: {a.editor} (pass --editor or set KORD_UNITY_EDITOR)")
        return 2
    log = a.log or os.path.join(ROOT, "Logs", "unity-compile-" + datetime.datetime.now().strftime("%Y%m%d-%H%M%S") + ".log")
    os.makedirs(os.path.dirname(log), exist_ok=True)
    unity = [a.editor, "-batchmode", "-quit", "-nographics", "-projectPath", PROJECT, "-buildTarget", "Android", "-logFile", log]
    cmd = [sys.executable, "-I", MEMORY_CAP, str(a.cap_gb)] + unity
    print("running:", " ".join(f'"{c}"' if " " in c else c for c in cmd))
    rc = subprocess.run(cmd).returncode

    return report(log, rc)


def report(log, rc):
    """Count C# errors of the last script build only.

    After files move, Unity's first build pass can run on its cached file list and fail with CS2001 (source file not
    found); Unity then rebuilds that list and compiles again. Errors from passes before the last one are superseded.
    """
    text = open(log, encoding="utf-8", errors="replace").read() if os.path.isfile(log) else ""
    # Each Bee pass ends with "*** Tundra build success|failed" or "*** Tundra requires additional run"; a pass that
    # needs another run (stale file list after a move) is superseded by the next one.
    passes = list(re.finditer(r"^\*\*\* Tundra (build success|build failed|requires additional run)[^\n]*$", text, re.M))
    marks = [m for m in passes if m.group(1).startswith("build")]
    last = text
    if marks:
        before = [m for m in passes if m.end() <= marks[-1].start()]
        last = text[before[-1].end():] if before else text
    errs = sorted(set(re.findall(r"^.*error CS\d{4}:.*$", last, re.M)))
    earlier = sorted(set(re.findall(r"^.*error CS\d{4}:.*$", text, re.M)) - set(errs))
    for e in errs[:50]:
        print(e)
    if earlier and marks and marks[-1].group(1) == "build success":
        print(f"({len(earlier)} error line(s) from an earlier, superseded build pass ignored)")
    result = marks[-1].group(1).split()[-1] if marks else "no build result found"
    print(f"Unity exit code {rc}; last script build: {result}; {len(errs)} distinct C# error line(s); log: {log}")
    if errs or (marks and marks[-1].group(1) == "build failed"):
        return 1
    if not marks:
        return 2
    return 0 if rc == 0 else 2


if __name__ == "__main__":
    sys.exit(main())
