# KORD, original networking

Unity project of **Kord** (*КОГДА ЗВОНЯТ КОЛОКОЛА*, "When the Bells Ring"), a multiplayer horror VR game for Meta
Quest by PanGames, recovered from the shipped Android build (`com.pangames.kord` 0.4) and rebuilt 1:1 from its native
code. **This project keeps the game's own networking** (`Svyaz` over LiteNetLib) and runs it on Kord's own relay server.
Its sibling `thankyoucoinbase/Kord` carries the same game over Photon Fusion 2.

> **New here?** [Docs/Start-Here.md](Docs/Start-Here.md) · **AI agent?** [AGENTS.md](AGENTS.md) first ·
> **Resuming work?** [Docs/Continue-Here.md](Docs/Continue-Here.md)

## Repository

```
KORD/        the Unity project: open this folder in Unity 2022.3.49f1 (unpack the large assets first)
Docs/        every document: start, status, changelog, guides, reference, reports
Server/      Kord's relay server (C#) and its tests
Tools/       tools: Build, Deploy, Rebuild, Recovery, Validation, Visuals
Recovered/   what came out of the shipped build and is not in the project (evidence, read-only)
README.md    this page
AGENTS.md    rules for AI agents (CLAUDE.md points to it)
```

Inside `KORD/Assets`, scenes, `Resources` and 63 game scripts sit at the developer's original paths, read from the
shipped build; the rest is sorted by type until evidence says otherwise
([Original-Structure.md](Docs/Reference/Original-Structure.md)). Full map:
[Directory-Structure.md](Docs/Reference/Directory-Structure.md).

## Status

| Area | State |
|---|---|
| Compile | ✅ 0 errors (Unity 2022.3.49f1) |
| Game code | ✅ 3,990 / 3,990 methods rebuilt from the binary and audited |
| Visuals | ✅ shaders ported from the shipped Vulkan programs; scenes render |
| Networking | ✅ the game's original netcode on Kord's own relay; two players, voice and toys tested in the editor |
| Play mode (offline) | ✅ all 7 scenes, 0 errors |
| Quest device build | ⚪ not done yet |

Details: [Status.md](Docs/Status.md) · plans: [Roadmap.md](Docs/Roadmap.md) · history: [Changelog.md](Docs/Changelog.md)

## Technology

| | |
|---|---|
| Engine | Unity 2022.3.49f1 (game built with 2022.3.41f1), Built-in render pipeline, Vulkan |
| Platform | Meta Quest (Android ARM64), OpenXR + Oculus XR plug-ins |
| Networking | the game's own `Svyaz` layer over LiteNetLib 2.1.5 (the original library), to the relay in `Server/` |
| Voice | Concentus 1.1.6 (Opus) |
| Other | Meta Platform SDK 201, Input System, TextMesh Pro |

Full list: [Dependencies.md](Docs/Reference/Dependencies.md).

## Quick start

Requirements: Unity 2022.3.49f1 with Android Build Support, Git, Python 3.10+, .NET 10 SDK (only for `Server/`).

```powershell
python -I Tools/Build/large_assets.py unpack      # after cloning: two light-probe assets
git config core.hooksPath .githooks              # enable the commit checks
python -I Tools/Validation/validate_repo.py      # repository checks
python -I Tools/Build/unity_compile.py           # batchmode compile, expect 0 errors
```

Then open the `KORD` folder in Unity Hub. The editor stays offline unless `KORD_ALLOW_ONLINE=1` is set before Unity
starts. Setup: [Setup.md](Docs/Development/Setup.md) · building: [Building.md](Docs/Development/Building.md) ·
tests: [Testing.md](Docs/Development/Testing.md) · problems: [Troubleshooting.md](Docs/Guides/Troubleshooting.md).

## Contributing

[Contributing.md](Docs/Development/Contributing.md) and [Git-Workflow.md](Docs/Development/Git-Workflow.md).
Documentation updates are part of every change; the pre-commit hook and CI enforce the layout above.
