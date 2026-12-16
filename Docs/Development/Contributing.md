# Contributing

Rules for anyone, person or AI, who changes KORD. [AGENTS.md](../../AGENTS.md) has the same rules in checklist form
for AI agents.

## Workflow

1. Read [Start-Here.md](../Start-Here.md), [AGENTS.md](../../AGENTS.md), [Continue-Here.md](../Continue-Here.md)
   and [Status.md](../Status.md).
2. `git status`: see what is uncommitted and whose it is.
3. Make a focused change on `main` (small, verified) or a branch ([Git-Workflow.md](Git-Workflow.md)).
4. Verify it ([Testing.md](Testing.md)).
5. Update the documentation (below), then commit.

## Code

### The 1:1 game code (`KORD/Assets/Scripts/Assembly-CSharp`, the restored folders, `Assets/encryptors`, `Assets/Normal`)

- It matches the shipped binary. Change it only to fix a verified mismatch with the binary, or as part of a
  documented exception.
- Keep obfuscated names, decoy methods and member order. Keep each `// Rebuilt from native code (token, RVA)` comment.
- Editor-only additions go behind `#if UNITY_EDITOR` with a comment saying they are not in the shipped game.
- Document systems in `Docs/Architecture/`, not with comments in these files.

### New code (ports, tools, editor scripts)

- Its own folder and `.asmdef` where possible, so it never mixes with the 1:1 code.
- C#: tabs, Allman braces, XML doc comments on public types and members that explain why and how, not what.
- Python: `python -I`, no third-party packages unless needed; a module docstring with usage; read-only by default,
  and never delete files silently.

## Naming

- Outside `KORD/Assets`: PascalCase folders (`Docs/`, `Tools/Validation/`); file names as in the tables of
  [Directory-Structure.md](../Reference/Directory-Structure.md). Tool-fixed names stay (`.github`, `.githooks`).
- Inside `KORD/Assets`: keep the existing and original names exactly, including spaces and lower case
  (`Assets/Scenes/main scene.unity`, `Assets/encryptors`). Never rename for style.

## Documentation is part of done

After every meaningful change:

1. What changed and why → [Changelog.md](../Changelog.md) (date, files, systems, checks and results, commit).
2. Current state and next step → [Continue-Here.md](../Continue-Here.md) (replace old text; keep it current).
3. Status tables → [Status.md](../Status.md).
4. New or fixed problems → [Known-Issues.md](../Known-Issues.md).
5. Architecture, dependencies, setup, build → the matching document, when they change.
6. A choice future readers would question → [Decisions.md](../History/Decisions.md).
7. Run `python -I Tools/Validation/validate_repo.py`: links and paths must stay valid.

No filler edits: each update must say something true and useful.

## Definition of done

- [ ] The change does what was asked, checked against the code or the binary, not assumed.
- [ ] Compile check: 0 errors.
- [ ] Relevant audits or tests pass; results recorded.
- [ ] `validate_repo.py` reports 0 errors.
- [ ] Documentation updated as above.
- [ ] Diff reviewed; no credentials, keys or personal data; only your own files staged.
- [ ] Committed with a Conventional Commit message.

## Review

Working alone: review your own diff (`git diff --staged`) before every commit. With collaborators: changes to the
1:1 code need the audit output in the review; changes to scenes or prefabs need a screenshot or a note of what was
checked in the editor.
