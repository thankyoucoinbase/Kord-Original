# Troubleshooting

Each entry says whether its fix was **verified** on this project or is a **suggested** first step.

## Opening and importing

| Symptom | Cause | Fix |
|---|---|---|
| Unity asks to upgrade or pick a version | opened with a version other than 2022.3.49f1 | **Verified:** use 2022.3.49f1 ([Setup.md](../Development/Setup.md)). |
| "Project is already open in another instance" | another editor or a batchmode run holds `KORD/Temp/UnityLockfile` | **Verified:** wait for or close that instance. Do not delete the lockfile while a Unity process is running. |
| Import is slow or runs out of memory | the light-probe assets are large YAML (up to 512 MB each) | **Suggested:** keep 15 GB of commit memory free; the import is cached in `Library/` after the first run. |
| Pink materials | a shader that has not been restored yet | **Suggested:** see [Reports/Visuals](../Reports/Visuals/). |
| Missing script on a GameObject | an asset was moved without its `.meta`, or the script's file name differs from its class | **Verified rule:** always move both files; `validate_repo.py` reports orphan `.meta` files. |

## Compiling

| Symptom | Cause | Fix |
|---|---|---|
| Many `CS2001 source file ... could not be found` at old `Assets/Scripts/Assembly-CSharp/...` paths after scripts moved | Unity's first build pass used its cached file list; it rebuilds the list and compiles again | **Verified:** harmless if the log then shows `*** Tundra build success`; `unity_compile.py` ignores the superseded pass. |
| CS0579 duplicate `NotObfuscatedCause` | the attribute lost `AllowMultiple` | **Verified:** `KORD/Assets/Scripts/OPS.Obfuscator/.../NotObfuscatedCauseAttribute.cs` must keep `[AttributeUsage(AttributeTargets.All, AllowMultiple = true)]`. |
| CS0246 on `Svyaz.RealtimeAvatarManager` vs `GorillaLocomotion.RealtimeAvatarManager` | two types with one name | **Verified:** qualify with `global::Svyaz.`. |
| CS0248 negative array size in a decoy | the binary allocates a negative-size array (a decoy that is never called) | **Verified:** keep the size in a local variable. |

## Tools

| Symptom | Cause | Fix |
|---|---|---|
| A tool writes into `C:` and fails | C: is nearly full on the owner's machine | **Verified:** set `TEMP` to a folder on `D:` before running. |

## Git

| Symptom | Cause | Fix |
|---|---|---|
| Commit blocked: "no update to Continue-Here.md or Changelog.md" | the pre-commit hook | **Verified:** update the documentation ([Contributing.md](../Development/Contributing.md)). |
| Case-only rename does not show up | `core.ignorecase=true` | **Verified:** `git -c core.ignorecase=false mv old New`. |
| "LF will be replaced by CRLF" warnings | normal with `core.autocrlf=true` and `.gitattributes` | Harmless. |
| Huge diff in a scene after opening it | Unity re-serialized it | **Suggested:** `git restore` the scene unless you meant to change it. |
| `Failed to load '.../LightProbes.asset'`, or dark scenes `monument` and `kids party` after cloning | the large assets are not unpacked | **Verified:** `python -I Tools/Build/large_assets.py unpack`. |

## Networking

| Symptom | Cause | Fix |
|---|---|---|
| `[OfflineGuard] blocked ...` warnings in the Console, no connection | editor guards (by design) | **Verified:** start Unity with `KORD_ALLOW_ONLINE=1` to go online. |
| Version check never finishes | guarded `VersionCheck.Start` | **Verified:** expected offline. |
