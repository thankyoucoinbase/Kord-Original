# Testing

What is checked, how, and the latest results. Record every new result in [Changelog.md](../Changelog.md) and
[Continue-Here.md](../Continue-Here.md).

## Checks

| Check | Command | Proves | Latest result |
|---|---|---|---|
| Repository | `python -I Tools/Validation/validate_repo.py` | structure, Markdown links, `.meta` pairs, no generated files tracked, ID fields blank | 2026-12-16: 0 errors |
| Original paths | `python -I Tools/Validation/original_structure.py --check` | the 63 restored script types sit at the developer's paths | 2026-12-16: 63/63 in place |
| Unity compile (full) | `python -I Tools/Build/unity_compile.py` | the editor imports and compiles the whole project | 2026-12-16: 0 errors after the reorganization (log `Logs/unity-compile-20261216-015040.log`; not tracked) |
| Provenance | done during the rebuild | every native method has a rebuilt body | 2026-12-16: Assembly-CSharp 3,990/3,990, 0 missing |
| Body audit | done during the rebuild | each rebuilt body's constants, calls and strings match the binary | 2026-12-16: 2,746 methods, all differences explained |
| Developer key | `-executeMethod DeveloperKeyTool.BatchVerify` (see [Developer-Auth.md](../Reference/Developer-Auth.md)) | the installed `developer.key` signs and the embedded public key verifies, through the game's own `RSA.FromXmlString` path | 2026-12-16: verified, `cz.bbv()` = true |


## Rules for checking a code change

- Compare a changed 1:1 method with the shipped binary, not with a description of it.
- For a compile check, plant one deliberate error once to prove the files are really compiled.

## Play mode (offline smoke test)

`KORD/Assets/Editor/Testing/PlayModeSmoke.cs` loads each of the 7 scenes in Play mode for a set time and writes
[Reports/PlayMode/smoke.md](../Reports/PlayMode/smoke.md). Run it in batchmode with your own Unity instance (not an
editor someone has open), capped at 4 GB:

```
python -I Tools/Build/memory_cap.py 4 "<Unity.exe>" -batchmode -nographics -projectPath KORD -buildTarget Android -executeMethod PlayModeSmoke.Run -smokeSeconds 15 -logFile Logs/playmode-smoke.log
```

Last run 2026-12-16: 0 errors in all 7 scenes. Online is covered by the two-client test below.

## Relay

```powershell
dotnet run --project Server/Tests -c Release                             # 29 checks against a relay it starts itself
dotnet run --project Server/Tests -c Release -- <host:port>     # the same against the live relay
```

## Online, two clients (voice and toys)

```powershell
python -I Tools/Validation/two_clients.py                                # relay on this PC
python -I Tools/Validation/two_clients.py --hosted --roles watch grab    # Kord's live relay
```

It starts two muted editors in `kids party` (the second from `<repo>_Clone2`, junctions to `KORD/`), and prints what
each saw. Roles (`KORD/Assets/Editor/Online/KordSyncProbe.cs`): `grab` speaks a 440 Hz tone, grabs the first toy with
the game's test input, carries it and lets go; `grabsolo` does that before the other joins (late-join check); `watch`
only logs. The microphone stays closed. Read the `[Probe]` lines: holder and owner of the toy, its position on both
sides, and the remote voice (written samples, loudest level in dB).

Last runs 2026-12-16, both passed:
- Local relay, host grabs: the other side sees holder = host, the toy carried 2 m and landing on the same spot; voice
  arrives at -14 dB (sent at -13.5 dB).
- Live relay, address from the gist, second player grabs: the host sees the new holder and owner, the toy moving, and
  the game's reset after it fell below `resetY`; voice arrives at -14 dB.
Not covered: a headset, more than two players, `grabsolo` on this relay (the late-join snapshot is in the relay checks).

## Unity test framework

There are no Edit Mode or Play Mode test assemblies. The game shipped none, and the rebuild is verified against the
binary instead. Add tests under `KORD/Assets/Tests/` with their own `.asmdef` when new code is written (for example
the online probe), so they never mix with the 1:1 game code.

## Limitations

- No device test and no screenshot comparison yet (the visuals work keeps its renders in
  [Reports/Visuals](../Reports/Visuals/)).
- The networking SDK assemblies are only partly rebuilt by design; their behaviour is not tested.
