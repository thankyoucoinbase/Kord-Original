# Roadmap

**Confirmed** items were decided by the owner. **Proposed** items are suggestions that need her OK.
Milestones run in order unless noted; each lists what "done" means.

## M1 · Playable offline in the editor — confirmed, current

| Task | Depends on | Done when |
|---|---|---|
| Full Unity batchmode compile of the rebuilt code | — | `Tools/Build/unity_compile.py` exits 0 |
| Offline Play mode test of `main scene` and scene travel | compile | no exception loop; findings in Known-Issues |
| Fix runtime errors found in Play mode against the binary | Play mode | each fix verified against the disassembly |
| Visuals 1:1 (shaders, lighting, probes, static batches, scene renders) — in progress in its own session | — | every used shader verified or replaced by its real package source; renders in `Reports/Visuals` |

## M2 · Original networking on our own relay — confirmed (owner's choice, 2026-12-16), done in the editor

| Task | Done when |
|---|---|
| `Svyaz` back on LiteNetLib, Photon removed — done | compile and smoke test 0 errors |
| Own relay server (`Server/`) — done | end-to-end checks pass |
| Hosted — done | two clients meet over the internet |
| Normcore: used only by example prefabs | stays as it is |

## M3 · Device build — confirmed as the goal, order to be decided

| Task | Done when |
|---|---|
| Own Meta app ID, keystore, `versionCode` ≥ 1000 | settings set locally, not committed |
| Android build and on-headset test on a headset the owner chooses | game boots and plays on Quest |

## Proposed

| Item | Why | Notes |
|---|---|---|
| Readable names for obfuscated classes (a name map, applied only in documentation) | easier navigation | would not change the 1:1 code |
| Merge the multi-type original files (`CryptoHelper.cs`, `RealtimeModel.cs`, …) | closer to the original layout | would move shipped code |
| Pin Input System 1.7.0 | match the shipped build | only if Play mode shows a difference |

## Technical debt

See [Known-Issues.md](Known-Issues.md). The largest items: the partly rebuilt Normcore
assemblies and 43 unresolved original script paths.
