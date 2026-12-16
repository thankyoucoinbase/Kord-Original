# Setup

From a clean Windows machine to an open, compiling KORD project.

## 1. Install

| Software | Version | Notes |
|---|---|---|
| Unity Hub | current | |
| Unity editor | **2022.3.49f1** | Add the **Android Build Support** module with **OpenJDK** and **Android SDK & NDK Tools**. |
| Git | 2.40 or newer | `git --version` |
| Python | 3.10 or newer, as `python` on `PATH` | Runs every tool in `Tools/` |
| An IDE (optional) | Visual Studio 2022 or Rider | Set as Unity's external editor to get project files |

## 2. Get the repository

Any folder works:

```powershell
git clone -c core.longpaths=true https://github.com/thankyoucoinbase/Kord-Original.git
cd Kord-Original
git config core.hooksPath .githooks
python -I Tools/Build/large_assets.py unpack
```

The last line unpacks the two light-probe assets GitHub is too small for ([Decisions.md](../History/Decisions.md)
D-009).

The hook runs [`Tools/Validation/validate_repo.py`](../../Tools/Validation/validate_repo.py) on every commit.

## 3. Open the project

1. Unity Hub → **Add** → select the `KORD` folder (not the repository root).
2. Open it with 2022.3.49f1. The first import builds `KORD/Library/` (several minutes, about 1 GB).
3. File → Build Settings: the platform should be **Android**. Switch if it is not.

Or compile without opening the editor:

```powershell
python -I Tools/Build/unity_compile.py
```

Expected result: `0 distinct C# error line(s)`.

## 4. Credentials

Set your own:

| Setting | File | State |
|---|---|---|
| Normcore app key | `KORD/Assets/Resources/NormcoreAppSettings.asset` (`_normcoreAppKey`) | blank; only Normcore's example prefabs use it |
| Meta app IDs | `KORD/Assets/Resources/OculusPlatformSettings.asset` (`ovrAppID`, `ovrMobileAppID`) | blank; set your own Meta app ID here for an on-device build |
| Unity Cloud project / organization | `KORD/ProjectSettings/ProjectSettings.asset` (`cloudProjectId`, `organizationId`) | blank |
| Android keystore | Player Settings → Publishing | none; use your own keystore, kept outside the repository |

`validate_repo.py` fails if any of these fields is filled in a tracked file. For your own IDs on your machine, set
them in the editor and do not commit the change, or keep them in a git-ignored `.env` that a local editor script
reads.

## 5. Online and offline

Play mode is offline. Editor-only guards stop every connection attempt unless the environment variable
`KORD_ALLOW_ONLINE=1` is set **before Unity starts**. Online play then uses Kord's own relay, whose address comes from
the file linked in `VersionCheck.cs`.

## 6. Environment variables

| Variable | Default | Used by |
|---|---|---|
| `KORD_ALLOW_ONLINE` | unset (offline) | editor guards in the networking code |
| `KORD_UNITY_EDITOR` | `C:\Program Files\Unity\Hub\Editor\2022.3.49f1\Editor\Unity.exe` | `Tools/Build/unity_compile.py` |

## 7. Check the setup

```powershell
python -I Tools/Validation/validate_repo.py
python -I Tools/Validation/original_structure.py --check
python -I Tools/Build/unity_compile.py
```

All three should exit with code 0. If not, see [Troubleshooting.md](../Guides/Troubleshooting.md).
