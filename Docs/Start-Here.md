# Start here

Read this first. It takes ten minutes and tells you everything you need to begin.

## What KORD is

**Kord** (Russian title *КОГДА ЗВОНЯТ КОЛОКОЛА*, "When the Bells Ring") is a multiplayer horror VR game for Meta
Quest by PanGames (`com.pangames.kord`, version 0.4). Players move with Gorilla-Tag-style arm locomotion, travel
between scenes, ring bells and survive enemies (Tiho, the Lurker, the Toymaker, the Tutor, mimics).

This repository is a **Unity project recovered from the shipped Android build**. The game was
IL2CPP-compiled and obfuscated (OPS Obfuscator), so the C# source did not exist. It was rebuilt method by method from
the native ARM64 code, so that it behaves exactly like the shipped game.

## What is here now

| Part | State |
|---|---|
| Unity project `KORD/` | opens in Unity 2022.3.49f1, compiles with 0 errors |
| Game code (`Assembly-CSharp`) | ✅ complete: 3,990 of 3,990 methods rebuilt 1:1 and audited |
| Visuals | ✅ shaders ported from the shipped Vulkan programs; scenes render |
| Original folder layout | ✅ scenes, Resources and 63 script types at the developer's own paths; the rest sorted by type |
| Networking | ✅ the game's original netcode on Kord's own relay; two players, voice and toys tested in the editor |
| Play mode / device build | ✅ offline Play mode, 0 errors in 7 scenes · ⚪ no device build yet |

Live details: [Status.md](Status.md).

## How the repository is organized

```
KORD/        the Unity project (open this folder)
Docs/        every document (this folder); index in Docs/README.md
Server/      Kord's relay server (C#) and its tests
Tools/       tools: Build, Deploy, Validation, Visuals
Recovered/   what came out of the shipped build and is not in the project (read-only evidence)
  BuildData/         files copied unchanged from the APK
  GameAssemblies/    the shipped managed assemblies (metadata only)
  RemovedFromAssets/ ripped copies replaced by real packages
README.md, AGENTS.md, CLAUDE.md   the only files at the top level
```

Full map: [Directory-Structure.md](Reference/Directory-Structure.md).

## Read next

1. [AGENTS.md](../AGENTS.md): the rules. Mandatory for AI agents, useful for everyone.
2. [Continue-Here.md](Continue-Here.md): what is being worked on and the next step.
3. [Status.md](Status.md): what works and what does not.
4. [Architecture.md](Architecture/Architecture.md): how the game works.
5. [Setup.md](Development/Setup.md): get a working machine.

## Open the project

1. Install Unity **2022.3.49f1** with Android Build Support ([Setup.md](Development/Setup.md)).
2. Unpack the two large light-probe assets: `python -I Tools/Build/large_assets.py unpack`.
3. Unity Hub → Add → choose the **`KORD`** folder.
4. Or compile without the editor: `python -I Tools/Build/unity_compile.py` (from the repository root).
5. Enable the commit hook once: `git config core.hooksPath .githooks`.

## Words you will meet

| Term | Meaning |
|---|---|
| 1:1 / rebuilt | C# written to match the shipped native code exactly, verified with audits |
| provenance comment | `// Rebuilt from native code (token 0x06…, RVA 0x…)` in each rebuilt method: where in the binary it came from |
| obfuscated names | class names like `df`, `ev`, `bw` given by the obfuscator; kept because they are what the binary contains |
| decoy | a method or class the obfuscator added to confuse readers; never called; kept for 1:1 |
| `Svyaz` | the game's own networking layer (Russian for "connection"), built on Normcore's design, over LiteNetLib to a relay server |
| offline guard | editor-only code that blocks connections unless `KORD_ALLOW_ONLINE=1` |

More: [Glossary.md](Reference/Glossary.md).

## Rules that matter most

- `KORD/Assets` is protected: no renaming or moving for style; assets move only with their `.meta` file.
- The game code stays 1:1 with the binary.
- Every change updates the documentation ([Contributing.md](Development/Contributing.md)).

## Where to continue

[Continue-Here.md](Continue-Here.md) always names the next step. The big milestones are in [Roadmap.md](Roadmap.md):
the Quest device build is next.
