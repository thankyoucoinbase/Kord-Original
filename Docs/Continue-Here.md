# Continue here

Updated 2026-12-16. Replace old text instead of adding a log; keep this to about one page. History goes in
[Changelog.md](Changelog.md), status per system in [Status.md](Status.md).

## Repository

Public GitHub `thankyoucoinbase/Kord-Original` (branch `main`). Started
2026-12-16 from `thankyoucoinbase/Kord` commit `d953957` with a fresh history (D-009); that project stays on Photon.
The two light-probe assets over 100 MB are git-ignored and stored in `KORD/LargeAssets` (no LFS: the free quota is
nearly used by Kord): run `python -I Tools/Build/large_assets.py unpack` after cloning.

## Objective

Kord (`com.pangames.kord`) with **the networking it shipped with**, on our own server. Milestones:
[Roadmap.md](Roadmap.md).

## State

- **Layout:** `KORD/` (Unity project), `Server/` (relay), `Docs/`, `Tools/`, `Recovered/` (evidence). `validate_repo.py`
  (hook + CI) fails on anything else in the root. 63 scripts at the developer's original paths; 43 have no evidence.
- **Game code done:** Assembly-CSharp 3,990/3,990 methods rebuilt 1:1; audit and verify pass clean;
  0 compile errors.
- **Original networking works (two players in the editor, 2026-12-16):** `Svyaz.Realtime` is the 1:1 rebuild, on the
  original LiteNetLib 2.1.5 DLL (`Assets/Plugins/LiteNetLib`). Only additions: an editor offline guard in `Realtime.iz`
  and Kord's own address file in `VersionCheck`. No Photon in the project.
- **Relay live:** `Server/` (C#, same LiteNetLib) on the server, unit `kord-relay`.
  29 end-to-end checks pass locally and against the box. The game finds it through
  two small files whose links are in `VersionCheck.cs`: `server-original.txt` (address) and `version.txt` (0.4; raise it to force an update; shared with the Photon project).
- **SDK code:** Concentus is the original 1.1.6 DLL. Normcore stays on hold (only its example prefabs use it).
- **Editor offline by default:** guards block VersionCheck and the relay unless `KORD_ALLOW_ONLINE=1`.
- **Developer auth (DevTag badge, GunShock):** working in this tree. The shipped public half was recovered from the APK
  (evidence in `Recovered/BuildData/`); the private half is not in the build, so a new RSA-2048 pair was created on
  2026-12-16, installed in `Application.persistentDataPath/developer.key` and backed up outside the repository, and the
  embedded public key was rotated with it (fingerprint `4cc562da51165c70`). `cz.bbv()` = true in batchmode. Tool and
  steps: [Reference/Developer-Auth.md](Reference/Developer-Auth.md); consequence for the store build: KI-016.
- **Play mode (offline):** smoke test of all 7 scenes, 0 errors (2026-12-16, [smoke.md](Reports/PlayMode/smoke.md)).
- **Visuals:** in the Kord visuals session; see the Visuals section below.

## Next steps

1. Quest device build (Roadmap M3), then a headset + editor test. For the developer auth, push `developer.key` to
   `/sdcard/Android/data/com.pangames.kord/files/` and check the badge and GunShock between two clients
   ([Developer-Auth.md](Reference/Developer-Auth.md)).
2. After code changes: `python -I Tools/Build/unity_compile.py --cap-gb 4`, `PlayModeSmoke.Run`, and for networking
   `python -I Tools/Validation/two_clients.py` (local relay) or `--hosted`. Tests are muted and exit by themselves.
3. After relay changes: `sh Tools/Deploy/deploy.sh` (runs the checks first; restarts the relay).

## Tried and failed / traps

- Class-name matching for original paths is fooled by decoys; use `Tools/Validation/original_structure.py`.
- A File Explorer or editor window open inside `KORD/` blocks folder renames on Windows.
- A Unity run that exits can leave `KORD/Temp/UnityLockfile`; `unity_compile.py` then refuses. Delete it only when no
  Unity.exe is running.
- In `kids party` a player who doesn't kill in time is sent to `lair`, an offline room: that ends a two-client run early
  and looks like a disconnect. It is the game's Feast event.
- Both projects share PlayerPrefs (same company and product name), including `svyaz.server`.

## Visuals

(Written by the visuals session; this section is its own. Updated 2026-12-16.)

**Done and verified**
- Built-in render pipeline. The shipped build runs the "Quest" quality level (6); the Android and Standalone
  defaults now point at it (they were Medium/Ultra).
- Game shaders, all 5 checked against the shipped Vulkan programs:
  - TextMeshPro/Mobile/Distance Field and TextMeshPro/Sprite: the real TMP 3.0.7 Essential Resources shaders in
    `KORD/Assets/TextMesh Pro/Shaders` (package GUIDs); code identical to shipped (24/24, 8/8). Ports moved to
    `Recovered/`.
  - Normal/Examples/Hoverbird Gradient: clean Lambert surface shader, code identical (66/66). The automatic port
    differed in 38 variants and could not be verified; kept in Reference as `.port`.
  - Hidden/Gorilla/Color Grade: clean source, code identical (2/2).
  - Transmission/Grass Wind: clean source, GPU-equivalent fragment on all 4 variants; vertex code compared by hand
    (names and operand order only). Fog and Bakery-volume paths shipped no variant and are not recoverable.
  - Render state (cull, blend, z, stencil, tags) matches for all 5. A deliberately wrong shader was caught.
- Lighting checked against the shipped data: ambient probes, skyboxes,
  lightmap counts, lightmap mode and reflection settings match in all 7 scenes. Ambient and reflection intensity are 0
  in the build too. No reflection probes ship. Lightmaps are RGBM (encoding Normal), ASTC, directional.
- Runtime shader lookups are all present (Color Grade, Sprites/Default, UI/Default).
- monument's ball pit has an empty second material slot; the shipped renderer has it too.

- Static batches undone in place (`KORD/Assets/Editor/Recovery/StaticBatchDecombiner.cs`, own editor-only asmdef;
  one pass: `-executeMethod VisualsPass.Run [-decombineScene <name>] [-renderScene <name>]`): kids party 37 renderers
  (20 meshes, 17 shared), monument 2, in `KORD/Assets/Meshes/Decombined/`. The lightmap scale/offset static batching
  baked into UV2 is taken out again (LightingData keeps it, like the shipped renderers), and the 39 LightingData uvMesh
  entries pointing at the combined meshes are cleared. Before/after renders are pixel-identical (kids party 0.01% of
  pixels at edges, monument 0%). Trap: two kids party renderers whose lightmap rectangle covers the whole unit square
  can't be judged from their UV range; keeping their UV2 shifted their lightmap, so the tool now always unbakes.
- Renders of all 7 scenes in `Reports/Visuals/renders/` from fixed poses (`poses/`): `<scene>_<view>.png`
  through the scene's own ColorGrade settings (what the game applies in OnRenderImage), `_raw` without it, `before/` =
  before decombining, `contact_sheet_graded.png`. The grade is strong in every scene (kids party blue shadows, lair
  and tiling exposure +3), so only graded shots resemble the game.
- Unity compile with the new editor assembly: 0 errors (`unity_compile.py --parse`, both visuals runs 2026-12-16).

**Not verified**
- Unity's own built-in shaders (Standard, Skybox, Legacy, Particles, UI) come from the 2022.3.49 editor, not the
  shipped 2022.3.41; not checked.
- No screenshots of the real game to compare with; Play-mode overrides of the grade (scripts) and other runtime
  visuals are not in the renders. Next: compare with the owner's own screenshots if she has any.
