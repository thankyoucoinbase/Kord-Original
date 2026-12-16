# Tools/Build

- `unity_compile.py`: opens `KORD/` in its own batchmode Unity (Android target), with a
  memory cap (4 GB by default), and prints the `error CS` lines of the last script build. A pass Unity reruns (`*** Tundra requires additional
  run`, e.g. CS2001 "source file not found" from its cached file list after scripts move) is reported as superseded,
  not counted. Refuses to run while another Unity has the
  project open. Log: `Logs/unity-compile-<time>.log`. Exit 0 = 0 errors, 1 = errors, 2 = could not run.

  ```powershell
  python -I Tools/Build/unity_compile.py [--editor <Unity.exe>] [--cap-gb 4] [--log <file>]
  python -I Tools/Build/unity_compile.py --parse Logs/unity-compile-<time>.log   # report on an existing log
  ```

- `memory_cap.py <GB> <program> [arguments]`: runs a program with a memory limit per process (Windows).
- `large_assets.py`: the two light-probe assets GitHub refuses, stored compressed in `KORD/LargeAssets`. `unpack` after
  cloning, `pack` after changing one, `check` to compare.

Details: [Building.md](../../Docs/Development/Building.md).
