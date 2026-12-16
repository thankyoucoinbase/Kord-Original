# Tools/Validation

The first two only read; they never change a file.

- `validate_repo.py`: structure, Markdown links, references to the old folder name, `.meta` pairs under
  `KORD/Assets`, generated Unity files in git, blank ID fields, private keys, and startup hooks: every active
  `[RuntimeInitializeOnLoadMethod]` must be in the shipped `Recovered/BuildData/RuntimeInitializeOnLoads.json`. With `--staged` (the pre-commit
  hook) it also requires a `Continue-Here.md` or `Changelog.md` update when scripts, settings, packages or tools
  change. Exit 1 on errors; warnings do not fail.
- `original_structure.py`: decodes Unity's generated MonoScript table (class `q`) to the developer's original script
  paths, finds the real file for each type by GUID references or namespace, and reports where each type is.
  `--check` fails if a resolved type is not at its original path; `--json F` writes the full table.
  Method: [Original-Structure.md](../../Docs/Reference/Original-Structure.md).
- `two_clients.py`: two muted editor clients in one room, on a local relay or the live one (`--hosted`).
  [Testing.md](../../Docs/Development/Testing.md).

```powershell
python -I Tools/Validation/validate_repo.py
python -I Tools/Validation/original_structure.py --check
```
