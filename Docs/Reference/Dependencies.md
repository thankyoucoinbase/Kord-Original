# Dependencies

Source of truth for what KORD needs to open, compile and run. Versions are the ones in
[`KORD/Packages/manifest.json`](../../KORD/Packages/manifest.json) and the shipped build.

## Engine

| Item | Version | Notes |
|---|---|---|
| Unity editor | **2022.3.49f1** | The game was built with 2022.3.41f1; 2022.3.49f1 is the closest installed LTS and is what the project is saved with (`KORD/ProjectSettings/ProjectVersion.txt`). |
| Unity modules | Android Build Support (OpenJDK, Android SDK & NDK) | Quest is an Android target. |
| Render pipeline | Built-in | No SRP asset in Graphics or Quality settings. |
| Graphics API | Vulkan (shipped) | Shaders were ported from the shipped Vulkan programs. |

## Unity packages (UPM)

All are real packages from the Unity or Meta registry; the ripped copies were swapped out
(kept in `Recovered/RemovedFromAssets/`).

| Package | Version | Purpose | Required |
|---|---|---|---|
| `com.meta.xr.sdk.platform` | 201.0.0 | Meta Platform SDK: entitlement check (`MetaLicense`), user data | yes |
| `com.unity.xr.oculus` | 4.3.0 | Oculus XR plug-in (Quest runtime) | yes |
| `com.unity.xr.openxr` | 1.12.1 | OpenXR plug-in and Meta Quest feature | yes |
| `com.unity.xr.management` | 4.4.0 | XR plug-in management | yes |
| `com.unity.xr.core-utils` | 2.3.0 | XR core utilities | yes |
| `com.unity.xr.legacyinputhelpers` | 2.1.11 | Tracked pose driver | yes |
| `com.unity.inputsystem` | 1.11.0 in the manifest (game shipped 1.7.0) | Input System (`JoyTurn` and others read it) | yes |
| `com.unity.textmeshpro` | 3.0.7 | TextMesh Pro | yes |
| `com.unity.ugui` | 1.0.0 | uGUI | yes |
| `com.unity.nuget.newtonsoft-json` | 3.2.1 | JSON | yes |
| `com.unity.ext.flatsharp` | 1.1.1 | Dependency of the Meta Platform SDK | yes |

Scoped registry: `https://npm.developer.oculus.com` (Meta packages), declared in the manifest.

The Input System version differs from the shipped one (1.7.0 inferred, 1.11.0 resolved). Not verified to
matter; tracked in [Known-Issues.md](../Known-Issues.md).

## Third-party code compiled from source in the project

These ship as DLLs in the game and have no package on the registry the project uses, so they live as rebuilt
source under `KORD/Assets/Scripts/<Assembly>/` with their own `.asmdef`.

| Assembly | Version | What it is | State |
|---|---|---|---|
| `Normal.Realtime`, `Normal.Realtime.Shared` | 2.1.5 | Normcore networking SDK (Normal VR) | Ripped; bodies partly injected. Used only by its example prefabs (KI-004). |
| `LiteNetLib` | 2.1.5 | UDP library under the game's own `Svyaz` layer | Original NuGet DLL in `Assets/Plugins/LiteNetLib`; `Server/` uses the same package. |
| `Concentus` | 1.1.6, original NuGet DLL (`Assets/Plugins/Concentus/Concentus.dll`, net35 build) | Opus voice codec for the game's own voice relay (Svyaz op 20, subtype 2) | Original build. The earlier source rebuild (969/969 methods) compiled but turned a -13.5 dB tone into -64 dB with 4x packets; it is in git history. |
| `OPS.Obfuscator` | as shipped | Attribute types the obfuscator left behind | Kept so the attributes compile. |

## Networking (added, not in the shipped game)

| Item | Why | Status |
|---|---|---|

## Tools (outside Unity)

| Tool | Where | Used for |
|---|---|---|
| Python 3.10+ | on `PATH` as `python` | All scripts under `Tools/` (run with `python -I`) |
| Git 2.40+ | on `PATH` | Version control |

## Licensing

The game, its assets and its code belong to their developer (PanGames). Normcore, LiteNetLib, Concentus, the
Meta SDKs and Unity packages are under their own licences. This repository adds no licence file.
