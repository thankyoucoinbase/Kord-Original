# Original project structure

How the KORD project relates to the developer's own project, and the evidence for every claim. The project is
**not** a verified 1:1 copy of the developer's folders: only what the shipped build records could be restored.

## Status at a glance

| Area | Status | Evidence |
|---|---|---|
| Scene paths (`Assets/Scenes/*.unity`) | ✅ Verified original | Build settings in the shipped build list all 7 scenes with their full paths. |
| `Resources/` contents and names | ✅ Verified original | Resource paths are stored in the shipped `ResourceManager`; `Resources.Load` paths depend on them. |
| Game script locations (63 types) | ✅ 50 verified, 🟡 13 reconstructed | See [Script paths](#script-paths) below. |
| Remaining game scripts (about 300 files) | ⚪ Exported structure | The obfuscator renamed them (`df`, `ev`, `bw`...); the build has no path for them. They stay in `Assets/Scripts/Assembly-CSharp/`. |
| Namespaces of the restored scripts | ✅ Verified original | The namespace of each restored script equals the one recorded in the build (checked by `plan.py`, see below). |
| Third-party assemblies (`Normal.Realtime`, `LiteNetLib`, `Concentus`, `OPS.Obfuscator`) | ⚪ Exported structure | In the original project these were DLLs or a UPM package, not source. LiteNetLib and Concentus are the original DLLs in `Assets/Plugins/`; the others live as rebuilt source in `Assets/Scripts/<Assembly>/` with `.asmdef` files. |
| Materials, textures, meshes, audio, animation | ⚪ Exported structure | A packed build keeps no source paths for these. They are sorted by type (`Materials/`, `Textures/`, `Meshes/`, `Audio/`, `Animation/`). |
| Lighting data, light probes | ⚪ Exported structure | Per-scene folders under `Assets/Scenes/<scene>/` follow Unity's own convention; not proven to be the developer's. |
| Project settings | ✅ Verified original values | Read from the build, except the ID fields ([Setup.md](../Development/Setup.md#credentials)). |
| Package versions | 🟡 Inferred | Matched by declared types and assembly versions. |

Legend: ✅ verified from the build · 🟡 reconstructed from strong evidence · ⚪ export structure, original unknown.

## Script paths

Unity 2022 compiles a generated class, `UnitySourceGeneratedAssemblyMonoScriptTypes_v1`, into every assembly. It
records the **source path and full name of each script type before obfuscation**. In KORD it survives as class `q`
(`KORD/Assets/Scripts/Assembly-CSharp/q.cs`, rebuilt 1:1 from the binary): 97 files and 125 types, for example
`\Assets\Scripts\Enemies\Tiho.cs` → `GorillaLocomotion.Tiho`.

The obfuscator also created decoy classes that reuse real class names in fake namespaces, so a name alone does not
identify a file. Each original type was matched to an exported file in this order:

1. **Verified (50 types):** exactly one exported file with that class name has a `.meta` GUID that the scenes,
   prefabs or assets reference. A scene can only reference the real script.
2. **Verified (2 types):** two files are referenced (the game's own `Svyaz` class and Normcore's class of the same
   name); the one in the recorded namespace is taken.
3. **Reconstructed (13 types):** nothing references the type (it is created by code at runtime, like
   `VersionCheck`, `PlayerList`, `GroupTravel`, or is static), exactly one exported file declares it in the recorded
   namespace, and that file is a full class with its own code. All 13 were read and confirmed as the working
   implementation ([Architecture.md](../Architecture/Architecture.md)).
4. **Unresolved (43 types):** no file, several unreferenced candidates, a decoy wrapper, or the type was renamed by
   the obfuscator. These stay in `Scripts/Assembly-CSharp/`.

**Decoy wrappers.** Most real MonoBehaviours are thin wrappers (`public sealed class Bells : cj` with only a
constructor; the code is in the obfuscated base class). The obfuscator added fake wrappers with real names after the
real ones in the metadata: real wrapper constructors have tokens `0x06000FE1`–`0x06001006`, fake ones `0x06001007`
and up. An unreferenced wrapper above the highest referenced wrapper token is a decoy. This rule rejected 11 types
whose only same-namespace copy is such a decoy (`BellModel`, `Codec`, `FaceSwap`, `FeastModel`, `GlitchModel`,
`GlitchSpin`, `GlitchSprite`, `OldText`, `RadiusGizmo`, `ToymakerModel`, `TutorNav`). Several of their real
implementations are known by reading the code (for example `FaceSwap` = `da`, `GlitchSpin` = `dh`, `GlitchSprite` =
`di`, `Surface` = `ew`, `JoyTurn` = `eu`; see Architecture.md), but the obfuscated files stay in place: their file
names must match their class names.

The moves keep each script's `.meta` file, so GUIDs and every serialized reference are unchanged. The full table,
one row per type with its evidence, is [original-script-paths.tsv](original-script-paths.tsv).

Restored folders:

| Original folder | Types |
|---|---|
| `Assets/Scripts/Multiplayer/` | 20 |
| `Assets/Scripts/Enemies/` | 13 |
| `Assets/Scripts/Goal/` | 9 |
| `Assets/Scripts/Net/` | 8 |
| `Assets/Scripts/NewGorillaLocomotionScripts/` | 2 |
| `Assets/Scripts/` | 2 |
| `Assets/encryptors/` | 3 |
| `Assets/Normal/Examples/*/Scripts/` | 5 |
| `Assets/` | 1 |

## Known differences that remain

| Difference | Why it stays |
|---|---|
| Several original files held more than one top-level type (`encryptors/CryptoHelper.cs`: 5 types; `Net/RealtimeModel.cs`: `RealtimeModel`, `Prop`, `Codec`; `Net/RealtimeAvatar.cs`, `Net/RealtimeAvatarVoice.cs`, `Net/RealtimeComponent.cs`: a model class beside the component). | The extra types are separate files today. Merging them changes files other tools index, and several of those types are unresolved (renamed by the obfuscator). |
| `Assets/puzzle.cs` held `UIDragPuzzle` (file name differs from the class). | `UIDragPuzzle` is unresolved (four unreferenced candidates). A file name that differs from its MonoBehaviour also breaks the script binding in the editor. |
| Obfuscated names (`df`, `ev`, `bw`, ...) and decoy methods | They are what the shipped binary contains; the rebuild is 1:1 with it. Restoring readable names would need a name map the build does not have. |
| Unity version 2022.3.49f1 instead of 2022.3.41f1 | 41f1 is not installed; same LTS line. |

## How to reproduce the evidence

`python -I Tools/Validation/original_structure.py` decodes `q.cs`, indexes every exported class with its namespace,
`.meta` GUID and wrapper token, counts GUID references in `*.unity`, `*.prefab`, `*.asset`, `*.controller` and
`*.mat`, and applies the rules above. `--check` fails if a resolved type is not at its original path; `--json` writes
the table.
