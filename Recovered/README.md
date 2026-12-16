# Recovered

Files kept for comparison and evidence. Nothing here is compiled or loaded by Unity. Do not edit.

| Folder | Contents | Previously |
|---|---|---|
| `GameAssemblies/` | the shipped game's managed assemblies as AssetRipper rebuilt them (metadata only, no method bodies), plus `path_id_map.json` (AssetRipper's asset path-ID map) | `AuxiliaryFiles/` |
| `BuildData/` | files copied unchanged from the shipped APK's `assets/bin/Data`: `RuntimeInitializeOnLoads.json` (the startup hooks the game registers; `validate_repo.py` checks the code against it), `DeveloperPublicKey.shipped.txt` (the public half of the developer key pair, the trust anchor of build 0.4; see [Developer-Auth.md](../Docs/Reference/Developer-Auth.md)) | — |
| `RemovedFromAssets/` | ripped copies of packages that were replaced by the real UPM packages (`Unity.TextMeshPro`, `Unity.XR.*`, `Newtonsoft.Json`, ...), AssetRipper's `__Generated` code, and `ObfuscatorStrings` (the obfuscator's string-getter class, moved out after its strings were decoded) | `removed-from-assets/` |

Use: compare a package or shader against the shipped version, or check what the build declared. See
[Dependencies.md](../Docs/Reference/Dependencies.md).
