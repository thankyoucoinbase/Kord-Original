# Git workflow

## Repository

- One repository at the root (the folder that holds `KORD/`, `Docs/`, `Tools/`). No nested repositories.
- Default branch: `main` (renamed from `master` on 2026-12-16).
- Tag `pre-reorg` marks the state before the 2026-12-16 reorganization.
- No remote. It stays private and local until the owner decides where to host it; never publish or push without her
  say-so.
- Plain Git, no LFS. The two light-probe assets over 100 MB are stored compressed in `KORD/LargeAssets`
  (`Tools/Build/large_assets.py`, [Decisions.md](../History/Decisions.md) D-009).

One-time setup per clone:

```powershell
git config core.hooksPath .githooks
git config core.longpaths true
```

## Branches

| Prefix | For | Example |
|---|---|---|
| `main` | working state; always compiles | |
| `feature/` | new functionality | `feature/quest-build` |
| `fix/` | a bug fix | `fix/respawn-position` |
| `refactor/` | restructuring without behaviour change | `refactor/net-layer-split` |
| `docs/` | documentation only | `docs/architecture-net` |
| `experiment/` | throwaway trials; never merged as-is | `experiment/voice-codec` |
| `maintenance/` | tooling, settings, dependencies | `maintenance/input-system-version` |

Working alone, small verified changes may go straight to `main`. Anything that can break the compile goes on a
branch and is merged with `git merge --no-ff` after the checks in [Testing.md](Testing.md) pass.

## Commits

Conventional Commits, one reviewable change per commit:

```
<type>: <what changed, imperative, lower case>

<why, what was checked, what is left>
```

Types: `feat`, `fix`, `refactor`, `docs`, `chore`, `build`, `test`, `perf`. Examples: `chore: rename the project folder
to KORD`, `fix: return dcp from ev.bqg so respawn uses the saved position`.

- No vague messages (`update`, `stuff`, `fixes`). No AI co-author lines or session links.
- Every commit that changes scripts, settings, packages or tools also updates `Continue-Here.md` or `Changelog.md`;
  the pre-commit hook enforces it. `--no-verify` only for pure formatting, and say so in the message.
- Stage your own files by path. Several sessions may work in this folder: never `git add -A` blindly, never stash,
  reset or switch someone else's branch.

## Unity-specific rules

- Commit an asset and its `.meta` together, always. Moving or renaming: move both (`git mv a.cs b.cs` and
  `git mv a.cs.meta b.cs.meta`), with Unity closed or through `AssetDatabase.MoveAsset`.
- Never commit `Library/`, `Temp/`, `Logs/`, `UserSettings/`, `obj/`, `*.csproj`, `*.sln`.
- Scenes and prefabs are YAML. To merge them, configure Unity's Smart Merge once:

  ```powershell
  git config merge.unityyamlmerge.name "Unity SmartMerge"
  git config merge.unityyamlmerge.driver "'C:/Program Files/Unity/Hub/Editor/2022.3.49f1/Editor/Data/Tools/UnityYAMLMerge.exe' merge -p %O %B %A %A"
  ```

- This repository runs with `core.ignorecase=true` on Windows. Case-only renames get lost: use
  `git -c core.ignorecase=false mv`.

## Conflicts

1. `git status` to see the conflicted files.
2. Scripts: resolve by hand; keep the provenance comment of each rebuilt method.
3. Scenes and prefabs: `git mergetool --tool=unityyamlmerge`, or take one side (`git checkout --ours/--theirs`)
   and redo the smaller change in the editor.
4. Re-run the compile check before committing the merge.

## Recovering

| Need | Command |
|---|---|
| Discard your edits to one file | `git restore <file>` |
| Get a file as it was in a commit | `git restore --source <commit> <file>` |
| See what the reorganization changed | `git diff pre-reorg..main --stat` |
| Go back to before the reorganization (new branch) | `git switch -c before-reorg pre-reorg` |
| Undo a commit without rewriting history | `git revert <commit>` |

Never force-push, rebase shared history or rewrite commits that others may have.
