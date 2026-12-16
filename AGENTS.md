# AGENTS.md: rules for every AI agent (and person) working on KORD

These rules are permanent. They apply in every session, whatever the task. When they conflict with a general habit,
these win; when the owner says otherwise in the conversation, she wins.

## 1. Read first, in this order

1. [Start-Here.md](Docs/Start-Here.md): what the project is and how it is organized.
2. This file.
3. [Continue-Here.md](Docs/Continue-Here.md): current objective, state, next step.
4. [Status.md](Docs/Status.md): status of every system.
5. The documents for the systems you will touch ([Docs/README.md](Docs/README.md) lists them),
   [Known-Issues.md](Docs/Known-Issues.md), and any failed attempts recorded in Continue-Here.md.

## 2. Repository at a glance

`KORD/` is the Unity project (Unity 2022.3.49f1, Android/Quest). `Docs/` holds every document.
`Server/` is Kord's own relay. `Tools/` holds the scripts. `Recovered/` is evidence from the shipped build: read it, never edit it.
Full map: [Directory-Structure.md](Docs/Reference/Directory-Structure.md).

## 3. Hard rules

**The game code is 1:1 with the shipped binary.**
- Change rebuilt methods only to fix a verified mismatch with the binary, or as part of a
  documented port. Keep obfuscated names, decoy methods, member order and every
  `// Rebuilt from native code (token, RVA)` comment.
- Editor-only additions go behind `#if UNITY_EDITOR`, marked "not in the shipped game".
- Never present a guess as fact. Write "inferred" or "not verified".

**`KORD/Assets` is protected.**
- Do not rename, move or reorganize anything in it for style. Keep names exactly (spaces, lower case).
- Move an asset only together with its `.meta` file, only with Unity closed (or via `AssetDatabase.MoveAsset`), and
  only with evidence that the new place is right. Never regenerate `.meta` files or GUIDs.
- Record every change inside `Assets` in Changelog.md.

**Original structure.** Restore the developer's layout only from evidence in the build, and label each item
verified, reconstructed or exported ([Original-Structure.md](Docs/Reference/Original-Structure.md)).

**Security and online.**
- Never print, commit or store keys, tokens or passwords.
- Play mode stays offline (no `KORD_ALLOW_ONLINE`) until the networking port gives the game the owner's own servers.
- Never install store builds on a headset or change a headset's state (root, reboot) without asking.

**The owner's machine.**
- No process over 4 GB: run Unity batchmode and heavy tools through `Tools/Build/memory_cap.py 4`
  (`Tools/Build/unity_compile.py` does). Keep at least 15 GB of commit memory free; one heavy process at a time.
- At most about 10 agents across all sessions on the PC.
- Never force-refresh or compile in an editor someone else has open. Check `KORD/Temp/UnityLockfile` first.
- C: is nearly full: put `TEMP`, caches and output on D:.
- Never run `taskkill`. No polling loops in shell commands.

**Git.**
- Several sessions may work in this folder. Stage your own files by path; never `git add -A` without reading
  `git status`; never stash, reset, rebase or switch branches under someone else.
- Conventional Commit messages; no AI co-author lines or session links.
- Never push, publish or rewrite history without the owner's explicit OK. Plain Git, no LFS.
- Details: [Git-Workflow.md](Docs/Development/Git-Workflow.md).

## 4. Naming

Outside `KORD/Assets`: PascalCase folders; documents as they are listed in
[Docs/README.md](Docs/README.md). Folder names fixed by tools stay (`.github`, `.githooks`,
`Library`). Inside `KORD/Assets`: existing and original names only.

## 5. Coding standards

- C#: tabs, Allman braces, CRLF in the rebuilt files (keep each file's line endings and BOM; the Write tool can turn
  CRLF into LF, check after editing). New code gets XML doc comments that explain why and how.
- New systems get their own folder and `.asmdef`, apart from the 1:1 code.
- Python tools: `python -I`, docstring with usage, read-only by default, never delete silently.

## 6. Workflow for every task

**Before:**
1. Read the documents in section 1.
2. `git status` and `git log --oneline -5`: know what is uncommitted and whose it is.
3. Find out what the affected systems do (Architecture.md, the code, the binary).
4. Check Known-Issues.md and the failed attempts in Continue-Here.md.
5. State the exact objective.

**During:**
1. Preserve existing behaviour and unrelated work.
2. Keep changes focused.
3. Verify every assumption against the files or the binary.
4. Write down discoveries and failed approaches as you go.

**Before you finish:**
1. Review every modified file (`git diff`).
2. Verify references; run the checks in [Testing.md](Docs/Development/Testing.md): compile 0 errors,
   audits, `python -I Tools/Validation/validate_repo.py` with 0 errors.
3. Update the documentation (section 7).
4. Check the diff for credentials or personal data.
5. Commit your own files.
6. Report what was done, what was verified, and what is not done.

## 7. Documentation is part of done

Every meaningful change updates, in the same commit:
- [Changelog.md](Docs/Changelog.md): date, summary, reason, files and systems, checks run and their results, what is left.
- [Continue-Here.md](Docs/Continue-Here.md): replace stale text so it always shows the current state and next step.
- [Status.md](Docs/Status.md) and [Known-Issues.md](Docs/Known-Issues.md) when status or issues
  change.
- Architecture, Dependencies, Setup or Building when those subjects change; Decisions for a choice others would
  question.

The pre-commit hook (`git config core.hooksPath .githooks`) refuses code, settings or tool changes without a
Continue-Here.md or Changelog.md update. No filler: every update must be true and useful. Never invent history or
dates.

## 8. Incomplete information

If the evidence is missing, say so and stop short of guessing: record the question in Continue-Here.md, label the
item "not verified", and ask the owner when the decision is hers.

## 9. Definition of done

The checklist in [Contributing.md](Docs/Development/Contributing.md#definition-of-done): works as asked and
verified, 0 compile errors, checks recorded, `validate_repo.py` clean, documentation updated, diff reviewed, own files
committed.
