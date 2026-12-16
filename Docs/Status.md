# Project status

Updated 2026-12-16. Legend: ✅ verified · 🟡 done, not fully verified · ⏳ in progress · ❌ not started.
Next steps: [Continue-Here.md](Continue-Here.md). Known problems: [Known-Issues.md](Known-Issues.md).

## Recovery

| Item | State | Evidence |
|---|---|---|
| Assets | ✅ | 0 placeholder scripts |
| Original scene and Resources paths | ✅ | exported from the build's own paths |
| Original script paths | ✅ 63 placed (50 verified, 13 reconstructed); 43 left in place | `original_structure.py --check`; [Original-Structure.md](Reference/Original-Structure.md) |

## Code

| Item | State | Evidence |
|---|---|---|
| Game code (Assembly-CSharp) | ✅ 3,990 / 3,990 methods | every method rebuilt, 0 missing |
| Body audit | ✅ 2,746 methods; every difference explained | compared with the shipped binary, 2026-12-16 |
| Full Unity compile | ✅ 0 errors (2026-12-16, after the move and the hook fix) | `Tools/Build/unity_compile.py` |
| `TODO(recon)` spots | 🟡 18 in 8 files | Known-Issues KI-005 |
| Decoy boot hooks | ✅ 22 disabled; only the 16 the build registers run | Known-Issues R-005, `validate_repo.py` |
| Concentus (Opus voice) | ✅ original 1.1.6 DLL (`Assets/Plugins/Concentus`) | the 969-method rebuild did not round-trip audio; replaced 2026-12-16 |
| LiteNetLib | ✅ original 2.1.5 DLL (`Assets/Plugins/LiteNetLib`) | same version and commit as the shipped assembly |
| Normcore | ❌ on hold, partly rebuilt | used only by its example prefabs (KI-004) |

## Visuals

| Item | State | Evidence |
|---|---|---|
| Custom shaders (Hoverbird Gradient, Grass Wind, Color Grade) | ✅ rebuilt, checked against the shipped programs | [Reports/Visuals](Reports/Visuals/) |
| TMP shaders | ✅ real TMP 3.0.7 source, identical to shipped | shader comparison, 2026-12-16 |
| Lighting settings vs shipped (ambient, skybox, lightmaps) | ✅ match in all 7 scenes | compared with the shipped data, 2026-12-16 |
| Static batches (kids party, monument) | ✅ undone, before/after renders pixel-identical | Continue-Here.md Visuals |
| Scene renders (7 scenes, graded and raw) | ✅ taken; ⏳ no game screenshots to compare | [renders](Reports/Visuals/renders/) |

## Runtime

| Item | State | Notes |
|---|---|---|
| Offline guard | ✅ | editor-only; `KORD_ALLOW_ONLINE=1` lifts it |
| Play mode (offline) | ✅ 7 scenes, 0 errors (2026-12-16) | [smoke.md](Reports/PlayMode/smoke.md), `PlayModeSmoke.Run` |
| Original networking on Kord's own relay | ✅ two editor clients, voice, toys, local and hosted (2026-12-16) | [Testing.md](Development/Testing.md); not on a headset (KI-001) |
| Developer auth (DevTag badge, GunShock) | ✅ key pair installed and accepted by the game's own check, `cz.bbv()` = true (2026-12-16); 🟡 the pair was rotated, the shipped public key cannot be matched without the private half | [Developer-Auth.md](Reference/Developer-Auth.md), KI-016 |
| Quest device build | ❌ | Roadmap M3 |

## Repository

| Item | State |
|---|---|
| Git: public `thankyoucoinbase/Kord-Original`, `main` | ✅ |
| Validation (`validate_repo.py`, pre-commit hook, CI workflow) | ✅ |
| Documentation set | ✅ ([README.md](README.md)) |
