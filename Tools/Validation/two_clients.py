"""Two muted editor clients in one room: joining, voice, grabbing a toy. Prints the [Probe] lines of both.

Usage:
    python -I Tools/Validation/two_clients.py                        relay started here on UDP 7777
    python -I Tools/Validation/two_clients.py --hosted               Kord's own relay, address read by VersionCheck
    options: --roles grab watch   --scene "kids party"   --seconds 150   --editor <Unity.exe>

Client A is KORD/. Client B is a folder beside this repository (<repo>_Clone2) whose Assets, Packages and
ProjectSettings are junctions to KORD/ with a Library of its own; it is made on the first run and safe to delete.
The microphone stays closed (KORD_TEST_TONE feeds a 440 Hz tone through the voice codec). Logs go to Logs/.
"""
import argparse
import os
import shutil
import subprocess
import sys
import time

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
PROJECT = os.path.join(ROOT, "KORD")
CLONE = ROOT + "_Clone2"
LOGS = os.path.join(ROOT, "Logs")
EDITOR = os.environ.get("KORD_UNITY_EDITOR", r"C:\Program Files\Unity\Hub\Editor\2022.3.49f1\Editor\Unity.exe")
SHOWN = ("[Probe]", "[KordOnline]", "[Svyaz]", "[Version]", "[OfflineGuard]", "Exception")


def make_clone():
    os.makedirs(CLONE, exist_ok=True)
    for name in ("Assets", "Packages", "ProjectSettings"):
        link = os.path.join(CLONE, name)
        if not os.path.exists(link):
            subprocess.run(["cmd", "/c", "mklink", "/J", link, os.path.join(PROJECT, name)], check=True, stdout=subprocess.DEVNULL)
    if not os.path.isdir(os.path.join(CLONE, "Library")):
        shutil.copytree(os.path.join(PROJECT, "Library"), os.path.join(CLONE, "Library"))


def start(project, role, seconds, log, a):
    command = [a.editor, "-batchmode", "-nographics", "-projectPath", project, "-buildTarget", "Android",
               "-executeMethod", "KordOnline.Test", "-onlineSeconds", str(seconds), "-onlineScene", a.scene,
               "-onlineRole", role, "-logFile", log]
    if not a.hosted:
        command += ["-onlineServer", "127.0.0.1:7777"]
    return subprocess.Popen(command, env=dict(os.environ, KORD_ALLOW_ONLINE="1", KORD_TEST_TONE="1"))


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--hosted", action="store_true")
    ap.add_argument("--roles", nargs=2, default=["grab", "watch"])
    ap.add_argument("--scene", default="kids party")
    ap.add_argument("--seconds", type=int, default=150)
    ap.add_argument("--editor", default=EDITOR)
    a = ap.parse_args()
    os.makedirs(LOGS, exist_ok=True)
    make_clone()
    stamp = time.strftime("%H%M%S")
    where = "hosted" if a.hosted else "local"
    logs = [os.path.join(LOGS, f"two-{where}-{stamp}-{side}.log") for side in "ab"]
    relay = None
    relay_log = os.path.join(LOGS, f"two-{where}-{stamp}-relay.log")
    started = []
    try:
        if not a.hosted:
            source = os.path.join(ROOT, "Server", "Source")
            subprocess.run(["dotnet", "build", source, "-c", "Release", "-v", "q", "--nologo"], check=True)
            relay = subprocess.Popen([os.path.join(source, "bin", "Release", "net10.0", "kord-relay.exe")],
                                     stdout=open(relay_log, "w"), stderr=subprocess.STDOUT)
        started.append(start(PROJECT, a.roles[0], a.seconds, logs[0], a))
        time.sleep(60)
        started.append(start(CLONE, a.roles[1], a.seconds // 2, logs[1], a))
        codes = [p.wait(timeout=a.seconds + 240) for p in started]
    finally:
        # Only processes started above.
        for p in started + ([relay] if relay else []):
            if p.poll() is None:
                p.kill()
    for side, log in zip("AB", logs):
        print(f"--- {side} ({log})")
        with open(log, encoding="utf-8", errors="replace") as f:
            for line in f:
                if any(s in line for s in SHOWN):
                    print(line.rstrip()[:260])
    if relay:
        print("--- relay")
        print(open(relay_log, encoding="utf-8").read())
    print("exit codes", codes)
    return 0 if codes == [0, 0] else 1


if __name__ == "__main__":
    sys.stdout.reconfigure(encoding="utf-8")
    sys.exit(main())
