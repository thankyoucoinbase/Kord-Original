# Building

## Platforms

| Platform | State |
|---|---|
| Meta Quest (Android, ARM64, Vulkan) | The shipped target. Compiles in the editor; **no device build has been made yet.** |
| Windows editor (Play mode) | Offline Play mode is the next test step; not run yet. |

## Prerequisites

- Unity 2022.3.49f1 with Android Build Support (OpenJDK, SDK, NDK). See [Setup.md](Setup.md).
- At least 15 GB of free commit memory on the owner's machine; batchmode runs are capped at 4 GB.
- No other Unity instance with `KORD/` open (`KORD/Temp/UnityLockfile` must not exist).

## Compile check (the build gate)

```powershell
python -I Tools/Build/unity_compile.py
```

Opens `KORD/` in batchmode (`-batchmode -quit -nographics -buildTarget Android`) under a
4 GB memory cap (`Tools/Build/memory_cap.py`), writes the log to `Logs/unity-compile-<time>.log`, and prints every `error CS` line.
Exit code 0 means 0 compile errors.

## Device build (not done yet)

The steps when the time comes:

1. Set your own Meta app ID and keystore ([Setup.md](Setup.md#4-credentials)).
2. Keep `versionCode` at or above 1000 for builds uploaded to Meta release channels.
3. File → Build Settings → Android → Build. Output goes to `KORD/Builds/` (git-ignored).
4. Install on a test headset the owner chooses; never change a headset's state without asking.

## Common failures

| Symptom | Cause | Fix |
|---|---|---|
| `UnityLockfile exists` from `unity_compile.py` | another editor has the project open | close it; never force-refresh someone else's editor |
| Exit code 2 and no log | editor path wrong | pass `--editor` or set `KORD_UNITY_EDITOR` |
| Process killed near 4 GB | import of the large light-probe assets | run again (the import is cached in `Library/`); raise `--cap-gb` only with free memory to spare |

More in [Troubleshooting.md](../Guides/Troubleshooting.md).
