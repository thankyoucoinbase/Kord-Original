# Architecture

How Kord works, recovered by reading the rebuilt code, the scene files and the shipped build. Every statement is tied
to a class (and method) in `KORD/Assets/Scripts`; anything inferred says so. Paths are listed in the
[class map](#class-map) at the end.

## 0. Reading this code

- **Wrappers and bases.** Most real MonoBehaviours are thin `public sealed class X : <obfuscated base>` wrappers with
  only a constructor; the code lives in the two-letter base class. Example: `GorillaLocomotion.Player : ev`. Real
  wrapper constructors have tokens `0x06000FE1`–`0x06001006`.
- **Full classes.** These carry their own code: `Svyaz.Realtime`, `RealtimeAvatar`, `RealtimeAvatarManager`,
  `VersionCheck`, `MetaLicense`, `GroupTravel`, `SceneTeleporter`, `DeathZone`, `Afk`, `NeverAlone`, `PlayerList`,
  `PrivateCode`, `Blackout`, `Tiho`, `Toymaker`, `Tutor`, `Flesh`, `ColorGrade`, `EncryptionReference`. The static
  classes are `QuestRuntimeSettings`, `CryptoHelper` and `EncryptedBundleLoader`.
- **Decoys.** The obfuscator added:
  - methods with random names and nonsense constants (for example `Realtime.hhd` with 7205f, where the real `Update`
    uses 0.3f);
  - classes with real names in fake namespaces (`Svyaz.JoyTurn`, `Normal.Wire`, ...);
  - wrappers with tokens `0x06001007` and up.

  Real methods have Unity or plain names, or are reached from real entry points. Decoys are kept because the rebuild
  is 1:1.
- **Strings.** Text literals were moved into getter methods by the obfuscator. The rebuilt code has them decoded.

```mermaid
flowchart LR
  subgraph Boot["Boot hooks (RuntimeInitializeOnLoad)"]
    VC[VersionCheck] --> RT
    ML[MetaLicense]
    QRS[QuestRuntimeSettings]
    PL[PlayerList]
  end
  subgraph Scene["Every scene"]
    RT[Svyaz.Realtime] --- RAM[RealtimeAvatarManager]
    RT --- AR[AutoReconnect]
    P[Player + HandStepSounds] --- CG[ColorGrade]
    GT[GroupTravel / Afk / NeverAlone<br/>added on scene load] --- RT
  end
  RT <-- LiteNetLib UDP, port 7777 --> Relay[(Kord's relay, Server/<br/>address from gist)]
  RAM -->|spawns| AV[Gorilla Avatar prefab<br/>RealtimeView/Transform, voice, IK, tagger]
  Modes[TagGame, Bells, ToyBox, Feast, CoordHunt] -->|models| RT
  Enemies[Tiho, Lurker, Toymaker, Tutor, Mimic] -->|events via TagGame / own models| RT
```

## 1. Startup and scene flow

**Scenes** (build order): `main scene` (loaded first), `FUcked scene`,
`monument`, `kids party`, `lair`, `tiling`, `book`.

**Boot hooks.** There is no boot scene. (Load types from the build's `loadTypes`: 0 AfterSceneLoad, 1 BeforeSceneLoad,
4 SubsystemRegistration.) The shipped build registers exactly these 13 `RuntimeInitializeOnLoadMethod`
hooks (`assets/bin/Data/RuntimeInitializeOnLoads.json` in the APK):

| Hook | Load type | Does |
|---|---|---|
| `VersionCheck.Boot` | BeforeSceneLoad | creates the DontDestroyOnLoad "Version Check" object (details below) |
| `MetaLicense.Boot` | BeforeSceneLoad | only on Android, outside the editor, in non-debug builds: `Core.AsyncInitialize()`, then `Entitlements.IsUserEntitledToApplication()`. On failure `Bye` shows a Blackout message ("YOU DONT OWN THIS GAME…") and quits. |
| `QuestRuntimeSettings.Apply` | AfterSceneLoad | `Time.fixedDeltaTime` = 1 / display refresh rate (default 1/72), foveated rendering level 2, dynamic foveation on |
| `ColorGrade.Clear` | SubsystemRegistration | resets the colour-grade stack |
| `PlayerList.Make` / `Clear` | AfterSceneLoad / SubsystemRegistration | creates or clears the on-camera player list |
| `PrivateCode.Clear` | SubsystemRegistration | clears the saved private code state |
| `Svyaz.Realtime.Hook` | BeforeSceneLoad | subscribes to scene loads; on each, gives scene views their ids (`kc`) |
| `GroupTravel.Hook`, `Afk.Hook`, `NeverAlone.Hook` | BeforeSceneLoad | subscribe to scene loads, then add these components to the scene's `Realtime` object on every scene load |
| `DeathZone.Hook`, `SceneTeleporter.Hook` | BeforeSceneLoad | reset static state |

Decoy methods also carried the attribute (22 of them). The shipped build never registered them, but the editor and any
new build would have called them, so the attribute is commented out on each (R-005 in
[Known-Issues.md](../Known-Issues.md)). The shipped list is kept in `Recovered/BuildData/RuntimeInitializeOnLoads.json`
and `validate_repo.py` enforces it.

**VersionCheck.** `Start` runs iterator `ep`:
- It fetches `version.txt` and `server2.txt` from the developer's GitHub gist (6 s timeout).
- `bpm` compares `version.txt` with `Application.version`. An outdated client sets `bpk()`; GroupTravel then refuses
  to join and shows a message (`bpo()`).
- A non-empty `server2.txt` becomes `Svyaz.Realtime.gistServer`, the relay address. `bpi()` means "done".
- The editor offline guard returns at once unless `KORD_ALLOW_ONLINE=1`.

**Components in each scene** (script GUIDs in the scene YAML):
- Every scene: `Realtime`, `RealtimeAvatarManager`, `AutoReconnect` (`retry: 3`), `Player`, `HandStepSounds`,
  `ColorGrade`, XR Origin and Tracked Pose Driver.
- Per scene:

| Scene | Game components |
|---|---|
| main scene | TagGame, TagGoal, DeathZone, LurkerSpawner, Lurker, SceneTeleporter, GrassField |
| FUcked scene | TagGame, DeathZone, TihoSpawner, Bells |
| monument | TagGame, DeathZone, LurkerSpawner, Lurker, FeedPlate, GrassField |
| kids party | TagGame, DeathZone, TihoSpawner, Feast, ToyBox, 7 Toys, 10 RealtimeViews, 7 RealtimeTransforms |
| lair | TihoLair only (offline room) |
| tiling | TagGame, TihoSpawner, BehindSound, CoordHunt |
| book | TagGame, BehindSound |

One script GUID on "GorillaPlayer" (`62e1ea80…`) is unresolved in every scene.

**Scene chain** (scene-name fields in the scene files):

```mermaid
flowchart LR
  M[main scene] -- SceneTeleporter --> F[FUcked scene]
  F -- Bells rung --> Mo[monument]
  Mo -- FeedPlate fed --> K[kids party]
  K -- ToyBox filled, Toymaker --> T[tiling]
  T -- CoordHunt --> B[book]
  any((any map)) -- DeathZone --> M
  any -- Tiho hears you --> L[lair]
  L -- key found: GroupTravel.Back --> prev((previous scene/room))
```

**Moving between scenes:**
- **SceneTeleporter** is a solo move. `OnTriggerEnter` with the local player (or the hands, via `cr.yz`) → `yw` →
  `yx`: sound, `disableMovement`, wait, `SceneManager.LoadScene`.
- **GroupTravel** is the multiplayer move:
  - `yl(scene, rt)` gives a shared room name `"go-" + FNV1a(room|scene|version)` (needs 2+ avatars).
  - `ym(scene, room)` stores the target and loads the scene; `Back(...)` also restores the spawn point.
  - After loading, the added GroupTravel joins:
    - The lair joins an offline room.
    - Otherwise it waits for the old connection to drop and for VersionCheck.
    - Then it joins by name (`iq`), by private code (`ip`) or by matchmaking (`io`, group `<scene>-v<version>`,
      capacity 1..20). It tries 3 times, 15 s each.
  - Callers: Bells, FeedPlate, CoordHunt, Toymaker and ToyBox. DeathZone loads `main scene` directly. TihoLair uses
    `GroupTravel.Back`, or its `fallbackScene`.
- **AutoReconnect** (`v`):
  - It remembers the room (name, public flag, code, capacity) when joining.
  - After an unintended disconnect it rejoins every `retry` s: private rooms by name; public ones by code, then by
    matchmaking.

## 2. Player and locomotion

- **Player** (`ev`):
  - Gorilla-Tag-style arm locomotion. Fields: head and body colliders, hand followers and transforms, velocity
    history, `maxArmLength`, `unStickDistance`, `velocityLimit`, `maxJumpSpeed`, `jumpMultiplier`, slide factor,
    precision, `locomotionEnabledLayers`, `disableMovement`.
  - `ev.bqf()` is the local instance; `ev.bqg()` is the saved respawn position.
- **Surface** (`ew`): `slipPercentage` on colliders, read by the player.
- **JoyTurn** (`eu`, inferred from its "[Turn]" log tag and off/smooth/snap options): unused by the shipped content.
- **HandStepSounds** (`er`): per-hand step clips by surface tag, with a cooldown.
- **Gorilla Avatar prefab** (`Resources/Gorilla Avatar`):
  - `RealtimeAvatar`, `RealtimeAvatarVoice`.
  - 4 RealtimeView + 4 RealtimeTransform (root, head, hands; inferred).
  - `GorillaArmIK` (`dj`), `GorillaFingers` (`dq`), `GorillaBodyCollider` (`dl`), `GorillaColor` (`dm`),
    `GorillaStepSync` (`ds`), `GorillaTagger` (`dt`), `GorillaTalk` (`dv`, mouth from voice level).
  - `GunShock` (`ea`), `Schizo` (`em`), `Glitches` (`df`).
- **Gorilla Mimic prefab**: the same set plus `Mimic` (`ee`), `MimicBrain` (`eg`) and `MimicTutor` (`bx`).

## 3. Networking (`Svyaz`)

`Svyaz` (Russian *связь*, "connection") is the game's own netcode. It copies Normcore's API shape (Realtime,
RealtimeView, RealtimeTransform, RealtimeComponent, RealtimeModel, RealtimeAvatar(Manager)), but the implementation
is new: it runs over **LiteNetLib** to a relay server, with **Concentus** (Opus) voice.

Normcore (`Normal.Realtime` 2.1.5) is only used by the example prefabs (CubePlayer, Hoverbird Player, VR Player). No
shipped scene uses it.

| Role | Class |
|---|---|
| Realtime (connection, rooms, dispatch) | `Svyaz.Realtime` |
| Room | `bm`: name `bzs`, offline `bzt`, public `bzu`, code `bzv`, capacity `bzy`; `og()` = server time |
| RealtimeView | `bl`: scene id, runtime-spawned flag, prevent takeover, components, transforms; `ob()` owned locally |
| RealtimeTransform | `bk`: dirty check (1e-6 m², 0.1°), interpolation buffer |
| RealtimeComponent | `be` / `bf<TModel>` |
| RealtimeModel | `bg`: property slots 1..63; `mt<T>(id, onChanged, reliable)` |
| Property | `bh` / `bi<T>` (`nd` set and send, `mz` apply remote), serialized by `bj` |
| Wire helpers | `bq`: vectors, quaternion packed in a uint, FNV hash; connect key `bq.bzz` |

**Connecting** (`Realtime.iz`):
- Address: the inspector field `server` (empty in every scene), else `gistServer` (from VersionCheck), else
  `PlayerPrefs["svyaz.server"]`.
- `host[:port]`, default port **7777**, IPv4.
- LiteNetLib settings: `DisconnectTimeout=10000`, `UpdateTime=15`. The connect key is the string in `bq.bzz`.
- The join request is sent reliable-ordered on connect; everything goes on channel 0; nothing is sent in an offline
  room.

**Client → server** (opcodes in `bn`):

| Op | Method | Payload |
|---|---|---|
| 1 JoinMatch | `io` | group, capacity (1..20), excluded room codes |
| 2 JoinCode | `ip` | code, name |
| 3 JoinName | `iq` | name, capacity |
| 4 Leave | `it` | — |
| 10 Create | `jq` | id, flags (destroy when owner leaves / when last client leaves / not client-owned), Resources path, position, rotation, prevent takeover |
| 11 Set | `jx` | id, key (`component<<6 | property`), data ≤ 2048 bytes |
| 12 Destroy | `jt` | id |
| 13 TakeOwner | `jv` | id |
| 20 Send | `kb` | broadcast or to one actor; subtype 1 = pose, 2 = voice |
| 30 TimeRequest | `Update` | client time; every 0.3 s for 5 replies, then every 5 s |
| 31 CountRequest | `iu` | — (unused by game code) |

Room names must match `[A-Za-z0-9_-]{1,64}` (`iv`).

**Server → client** (opcodes in `bo`, dispatched in `Realtime.jg`):

| Op | Meaning |
|---|---|
| 100 | Joined: name, code, capacity, private flag, own actor id, actor list |
| 101 | JoinFailed: 1 no room, 2 full |
| 102, 103 | PlayerJoined, PlayerLeft |
| 104 | SyncDone: bind scene views, spawn pending objects, raise "joined" |
| 110 | Created: instantiate from Resources |
| 111 | Set: a property value; echoes of the client's own pending sets are dropped |
| 112 | Destroyed |
| 113 | OwnerChanged |
| 120 | Relayed: pose (→ `ka`) or voice (→ voice event) |
| 130 | Time: minimum-RTT clock offset; `@in()` = synced time |
| 131 | Count: player counts |

**Identity, poses and properties:**
- Object ids:
  - Runtime spawns get a random uint id.
  - Scene views get `FNV(scene + "/" + hierarchy path) | 0x80000000` (`#dupN` on collisions).
- Poses (`jy`, 20 Hz from `LateUpdate`):
  - For owned objects: local position plus the packed rotation of each changed transform.
  - Every transform is sent every 0.5 s.
  - Packets are ≤ 1000 bytes, unreliable.
- Properties:
  - Reliable ones are sent at once.
  - Unreliable ones are batched every 0.1 s.
  - Cached server values are applied on bind.
- **Authority:** there is none on the server. The client with the lowest actor id acts as master (for example
  `cj.wu`, `cd.tk`).
- **Avatars** (`RealtimeAvatarManager`):
  - On join it spawns `Resources/Gorilla Avatar`, owned by the client and destroyed when the owner leaves.
  - `kx()` maps actor → avatar.
  - `RealtimeAvatar.ko` copies the local rig onto it every `FixedUpdate`.
- **Voice** (`RealtimeAvatarVoice` = `bd`):
  - Sending: microphone at 16 kHz → Opus VOIP, 320-sample frames, unreliable through op 20 subtype 2 with a sequence
    number.
  - Receiving: filtered by owner; packet-loss concealment up to 6 frames, then decoding.

**Synced models** (R = reliable):

| Component (model) | Properties |
|---|---|
| BellState `ck` (`ch`) | 1 int R: bitmask of rung bells |
| ToyBox `ct` (`cu`) | 1 int R: layout seed (same for all players) |
| Toy `cs` (`cv`) | 1 int R: holder actor+1 (inferred); 2 bool R: in box |
| Feast `dd` (`de`) | 1 int R: eater actor+1; 2 int R: kills; 3 int R: kills to end; 4 string R: last kill `"rand:victim"` |
| Glitches `df` (`dg`) | 1 string R: glitch spawn event; 2 string R: event; 3 int R: counter |
| GorillaColor `dm` (`dn`) | 1 int R: colour; 2 string R: look key (inferred) |
| GorillaFingers `dq` (`dr`) | 1–4 float, unreliable: grips and triggers |
| GorillaStepSync `ds` (`ec`) | 1, 2 int R: left/right step (counter<<6 \| surface+1) |
| GorillaTagger `dt` (`du`) | 1 int R: tag state (inferred); 2 string R: tag hit event |
| GunShock `ea` (`eb`) | 1 string R: `"target|serverTime|signature"` |
| Mimic `ee` (`eh`) | ints 1, 4–9 and bools 2, 3, all R (meanings not resolved) |
| TagGame `en` (`eo`) | 1 round; 2 tagger actor+1; 3 state; 4 hangman victims; 5 door open; 6 death-mimic event; 7 Tiho victims |
| Flesh (`bt`) | doubles 1, 5; ints 2, 4, 7; bool 3; string 6 (server-time stamps, inferred) |
| Toymaker (`cf`) | 1 int, 2 string, 3 string (target and destination, inferred) |
| RealtimeAvatar (`z`), RealtimeAvatarVoice (`bb`) | none |

**Runtime network spawns** (`Realtime.jp`, Resources paths):
- `Bell State`: Bells master, after 3 s.
- `Flesh`: FeedPlate.
- `Toymaker`: ToyBox.
- `Gorilla Mimic`: Mimic/TagGame.
- `Gorilla Avatar`: the avatar manager.

**Events.** Realtime raises joined `bvh`, left `bvi`, player joined/left `bvj`/`bvk`, count `bvl` and voice `bvm`.

### Relay server (`Server/`, not part of the shipped game)

The developer's relay is replaced by Kord's own, which speaks the protocol above over the same LiteNetLib 2.1.5. The
address comes from Kord's gist. The original server's code is not available, so some behaviour is inferred; the list
is in [Server/README.md](../../Server/README.md).

## 4. Game modes and goals

- **TagGame** (`en`) is the room-wide game-state bus.
  - Infection tag.
  - A **mimic** can replace a tagged player; after it vanishes a **hangman** event comes for random players.
  - Deaths leave a mimic with a "replaced face".
  - TihoSpawner and TagGoal also write to its model.
- **TagGoal** (`cq`, main scene): tags shown against a goal. At the goal a door opens and a teleporter appears.
- **Bells** (`cj`, FUcked scene): touch every bell; when all bits are set, a sound plays and everyone moves to
  monument.
- **FeedPlate** (`bv`) + **JesusBaby** (`bw`) (monument):
  - Flesh appears; players carry it to the plate and the baby eats.
  - After N feedings everyone moves to kids party.
  - An empty plate starts the **end of the world** (`bs`).
- **ToyBox** (`ct`) + **Toy** (`cs`) (kids party): put N toys in the box; the Toymaker appears and takes players to
  tiling.
- **Feast** (`dd`, kids party):
  - A random player becomes the eater; kills count toward the end.
  - Not killing long enough triggers a "game crash" (`cy`) and the lair.
- **CoordHunt** (`cl`, tiling): wrist coordinates; reach N points, then on to book.
- **PrivateCode** (+ `PrivateCodeButton` `ek`, prefab `Private Code Menu`): code keypad; GroupTravel uses the saved
  code.
- **PlayerList**: on-camera list (players, "YOU ALONE", "NO CONNECTION", infected/clean, "NOT HUMAN" for mimics).
- **Afk**: after 180 s idle, headset off or paused, leaves the room; on movement it rejoins.
- **NeverAlone**: when left alone, searches for a room with people after a random delay.
- **DevTag** (`cz`): a signed developer badge (a local `developer.key`, checked against the embedded "Developer Public
  Key"). It gates GunShock. Key pair, paths, rotation and the tool: [Developer-Auth.md](../Reference/Developer-Auth.md).
- **DeathZone**: trigger → sound → `main scene`.

## 5. Enemies and horror events

| Entity | Class | Behaviour |
|---|---|---|
| Tiho | `Tiho` (Resources `Tiho`) | a shushing face in front of you that mutes other sound. Talking above `loudness` for `talkTime` sends you to the lair (`cc.td`). Spawned locally for victims chosen by TihoSpawner. |
| TihoSpawner | `cd` | the master picks victims every `every` s (≥ `minPlayers`) and writes them to TagGame property 7. |
| TihoLair | `cc` | lair scene, offline. A key at a random spot; touching it returns you (`GroupTravel.Back`) or loads `main scene`. |
| Lurker, LurkerSpawner | `n`, `o` | a figure behind walls; when watched it attacks or runs. Local to each client (inferred). |
| Toymaker | `Toymaker` (model `cf`) | spawned by ToyBox; walks to players and takes them to tiling. |
| Tutor | `Tutor` (Resources `Tutor`) | hunter AI with a navigation grid. A catch shows a Blackout ("бог гневается", "god is angry"). |
| MimicTutor | `bx` | on the mimic prefab; runs a local Tutor with a roll chance. |
| Mimic, MimicBrain | `ee`, `eg` | bot gorilla that plays tag (walk/run pushes, jumps, chase/flee); swaps faces (`da`). |
| Flesh | `Flesh` (model `bt`) | grabbable meat for the feeding event. |
| End of the world | `bs` | runtime object "End Of The World": colour grade, end mimic, end tutor. |
| Crash effect | `cy` | `bbn(time, image, sound, volume, then)`, used by Feast. |
| Blackout | `Blackout` | static overlay canvas with text. |
| BehindSound | `br` | random clips behind your head (tiling, book). Local. |
| Schizo | `em` | everyone stares at one player; grey colour grade. |
| Glitches | `df` (+ `di` sprite, `dh` spin) | lobby-wide glitch sprites or t-posed bodies where a player was. |
| GunShock | `ea` | developer-only: a gun on a player's head, then a bang and a glitched t-pose. |

## 6. Rendering helpers and unused code

- **ColorGrade:**
  - Added to the main camera; shader `Hidden/Gorilla/Color Grade`.
  - Layers pushed with `fp` and popped with `fq` (EndOfWorld, Schizo); `OnRenderImage` blit.
- **GrassField** (`fh`): GPU-instanced grass, shader `Transmission/Grass Wind` (main scene, monument).
- **Encryptors:** `CryptoHelper` (AES), `EncryptedBundleLoader`, `EncryptionReference`. Nothing calls them, and no
  bundle ships.

## Class map

The real implementation of each original script. Original paths come from the build; obfuscated bases stay in
`Assets/Scripts/Assembly-CSharp/<base>.cs`. Generated with `Tools/Validation/original_structure.py`; full table in
[original-script-paths.tsv](../Reference/original-script-paths.tsv).

| Original type | File in KORD/Assets | Code in |
|---|---|---|
| `Svyaz.Realtime`, `RealtimeAvatar`, `RealtimeAvatarManager` | `Scripts/Net/<name>.cs` | the same file |
| `Svyaz.RealtimeView`, `RealtimeTransform`, `RealtimeAvatarVoice`, `AutoReconnect` | `Scripts/Net/<name>.cs` | `bl`, `bk`, `bd`, `v` |
| `GorillaLocomotion.Player`, `HandStepSounds` | `Scripts/NewGorillaLocomotionScripts/` | `ev`, `er` |
| `Bells`, `BellState`, `CoordHunt`, `TagGoal`, `Toy`, `ToyBox` | `Scripts/Goal/` | `cj`, `ck`, `cl`, `cq`, `cs`, `ct` |
| `DeathZone`, `GroupTravel`, `SceneTeleporter` | `Scripts/Goal/` | the same file |
| `BehindSound`, `FeedPlate`, `JesusBaby`, `MimicTutor`, `TihoLair`, `TihoSpawner` | `Scripts/Enemies/` | `br`, `bv`, `bw`, `bx`, `cc`, `cd` |
| `Lurker`, `LurkerSpawner` | `Scripts/Enemies/` | `n`, `o` |
| `Tiho`, `Toymaker`, `Tutor`, `Flesh`, `Blackout` | `Scripts/Enemies/` | the same file |
| `Feast`, `Glitches`, `GorillaArmIK`, `GorillaBodyCollider`, `GorillaColor`, `GorillaFingers`, `GorillaStepSync`, `GorillaTagger`, `GorillaTalk`, `GunShock`, `Mimic`, `MimicBrain`, `PrivateCodeButton`, `Schizo`, `TagGame` | `Scripts/Multiplayer/` | `dd`, `df`, `dj`, `dl`, `dm`, `dq`, `ds`, `dt`, `dv`, `ea`, `ee`, `eg`, `ek`, `em`, `en` |
| `Afk`, `NeverAlone`, `PlayerList`, `PrivateCode`, `VersionCheck`, `MetaLicense` | `Scripts/Multiplayer/` (`MetaLicense` in `Scripts/Net/`) | the same file |
| `ColorGrade`, `QuestRuntimeSettings` | `Scripts/` | the same file |
| `GrassField` | `GrassField.cs` (Assets root) | `fh` |
| `CryptoHelper`, `EncryptedBundleLoader`, `EncryptionReference` | `encryptors/` | the same file |
| Normcore examples (`CubePlayer`, `CubePlayerManager`, `HoverbirdPlayer`, `HoverbirdPlayerManager`, `VoiceMouthMove`) | `Normal/Examples/<example>/Scripts/` | `ey`, `ez` or the same file |
| Known only by reading the code | | `Surface` = `ew`, `JoyTurn` = `eu`, `GorillaAvatar` = `dk`, `FaceSwap` = `da`, `GlitchSpin` = `dh`, `GlitchSprite` = `di`, `EndOfWorld` = `bs`, `CrashFX` = `cy`, `DevTag` = `cz`, `Teleporter` = `cr`, `Room` = `bm`, `RealtimeComponent` = `be`, `RealtimeModel` = `bg` |

## Open questions

- The script GUID `62e1ea8082d0f8ca6cfaf0160f51aec4` on GorillaPlayer is unresolved.
- The meanings of the Mimic (`eh`) and Flesh (`bt`) model fields are not resolved.
- No real implementation has been identified for `TutorNav`, `OldText` or `Codec`.
