# Changelog

Meaningful changes, newest first. Each entry: summary, reason, files and systems, checks run and results, what is
left, commits. Dates and commits are taken from the git history; nothing here is reconstructed from memory.

Format per entry:

```
## YYYY-MM-DD · short title
- Why:
- Changed: (files, systems)
- Verified: (checks and results)
- Left: (open points)
- Commits:
```

---

## 2026-12-16 · Developer auth restored: DevTag and GunShock key pair

- Why: the owner (the game's developer) asked for the original developer auth back, and the badge and GunShock were
  dead in this tree: no `developer.key` was installed, so `cz.bbz` dropped the private key and both features stayed off.
- Changed:
  - Recovered the shipped public half from the APK (`resources.assets`, `TextAsset` "Developer Public Key", 415 bytes)
    and kept it as evidence: `Recovered/BuildData/DeveloperPublicKey.shipped.txt`. The project copy was already
    byte-identical.
  - New editor tool `KORD/Assets/Editor/DeveloperAuth/` (`DeveloperKeyTool.cs`, `Kord.DeveloperAuth.Editor.asmdef`,
    editor-only, not in the shipped game) with the original menu path `Tools > Gorilla Setup > Developer Key`: status
    and verify, create a pair, install an existing `developer.key`, open the key folder, plus batchmode entry points.
  - Created an RSA-2048 pair, installed the private half in `Application.persistentDataPath/developer.key`, backed it up
    outside the repository, and embedded the new public half in `Assets/Resources/Developer Public Key.txt`.
  - New document [Reference/Developer-Auth.md](Reference/Developer-Auth.md): what is signed, where both halves live on
    PC and Quest, what the build contained, the rotation, and how to go back to the shipped anchor.
  - Index, status, known issues (KI-016), testing and recovered-evidence notes updated.
- Verified:
  - Public half identical to the shipped asset (byte-for-byte, 415 bytes).
  - Tool verify passes twice: `RSA.ImportParameters` and the game's own `RSACryptoServiceProvider.FromXmlString` path.
  - Game's own check with the installed key: `cz.bbv()` = true and `cz.fum()` = true (batchmode, log not tracked).
  - `unity_compile.py --cap-gb 4`: 0 errors. `validate_repo.py`: 0 errors.
- Left: badge and GunShock seen by a second client on a headset (needs the device build, M3); the store build stays on
  the old anchor (KI-016). The private key is a secret and is deliberately outside the repository.
- Commits: this change.

---

## 2026-12-16 · Shorter docs: notices and ID rules removed

- Why: the owner asked for them to go.
- Changed: README (Notices), AGENTS.md, Start-Here, Setup, Building, Decisions D-003, Status. No code or setting changed.
- Verified: validate_repo 0 errors.

---

## 2026-12-16 · Only the game, its server and its own tools

- Why: the project should work from any folder on any PC, with nothing in it about the owner's machine or her other
  tools.
- Changed: removed the recovery reports and logs, the code-rebuild records and the scripts that needed programs outside
  this repository (none is used by the game or the relay). Absolute paths are gone; Setup.md clones from GitHub.
  `Tools/Build/memory_cap.py` is the project's own memory cap. `validate_repo.py` refuses absolute machine paths.
- Verified: validate_repo 0 errors and catches a planted path; Unity compile 0 errors through the new cap.

---

## 2026-12-16 · Project started: Kord on its original networking

- Why: the owner asked for a second Kord project that uses the game's original networking (D-009).
- Changed: from `thankyoucoinbase/Kord` `d953957`. Removed Photon Fusion 2, the Fusion transport, mono-cecil and the
  `FUSION_*` defines; `Realtime.cs` is the 1:1 rebuild again plus an editor offline guard; the original LiteNetLib
  2.1.5 DLL replaces the partly rebuilt source. New `Server/` (relay and tests), `Tools/Deploy` for it,
  `Tools/Validation/two_clients.py`, `Tools/Build/large_assets.py`. `VersionCheck` reads `server-original.txt` from
  Kord's gist.
- Verified: Unity compile 0 errors; offline smoke test 0 errors in 7 scenes; relay checks 29/29 locally and against the
  box; two editor clients on a local and on the live relay: voice and toys synced.
- Left: Quest build, headset test.
- Commits: the first commit. Earlier history is in the Kord repository.
