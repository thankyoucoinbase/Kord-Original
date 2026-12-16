# Technical decisions

One entry per decision that shapes the project. Newest last. Add an entry whenever a choice would surprise someone
reading the code later.

---

## D-001 · Rebuild the game's code 1:1 from the native binary (2026-12-15)

- **Problem:** the shipped build has no C# code, only native code (IL2CPP keeps no IL). Boot, enemies, goals and networking did not work.
- **Alternatives:** rewrite the behaviour by hand; rebuild every method from the native code.
- **Chosen:** rebuild every method of `Assembly-CSharp` from the native code, method by method, with a provenance
  comment `// Rebuilt from native code (token 0x..., RVA 0x...)` in each body, and audit the result against the binary.
  The owner chose "code rebuild first".
- **Trade-offs:** slow (17 batches of agent work); obfuscated names and decoy methods are kept because they are in the
  binary.
- **Consequences:** `Assembly-CSharp` is complete (3,990 of 3,990 methods). Decoys stay in the source.
- **Reconsider if:** a newer build of the game arrives (use a structural update port, not a new export).

## D-002 · Port networking to Photon Fusion 2 instead of restoring Normcore (2026-12-15)

- **Problem:** the game networks through Normcore 2.1.5 plus its own LiteNetLib relay (`Svyaz.Realtime`). Running
  online needs a networking backend the owner controls.
- **Alternatives:** download the real Normcore 2.1.5 package and use an own Normcore app key; rebuild the Normcore,
  LiteNetLib and Concentus assemblies from the binary; port to Photon.
- **Chosen:** port to **Photon Fusion 2**. The owner's words: "we use photon now", "We will port it to photon",
  "Port to Photon-Fusion."
- **Trade-offs:** the networking layer will not be 1:1 with the shipped game. The game's own code above the
  transport stays 1:1.
- **Consequences:** the Normcore rebuild is on hold.
- **Reconsider if:** the owner asks for the original stack.

## D-003 · The editor is offline by default (2026-12-15)

- **Problem:** opening a scene in the editor would connect to online services by itself.
- **Chosen:** guard every connect path in the editor (`#if UNITY_EDITOR`, enabled
  only with environment variable `KORD_ALLOW_ONLINE=1`): Normcore `Room.Connect*`, `Matcher.Connect`, all LiteNetLib
  `Connect` overloads, `VersionCheck.Start`. The guards are marked as editor-only additions.
- **Consequences:** Play mode runs offline.
- **Reconsider if:** the Fusion port gives the game the owner's own servers; the guards then move to the new layer.

## D-004 · Plain Git; LFS only for files over 100 MB (2026-12-16, revised the same day)

- **Problem:** the repository holds about 3,000 tracked assets; the largest are YAML light-probe files (up to
  512 MB uncompressed, text) and audio clips under 10 MB.
- **Alternatives:** Git LFS for audio, textures and meshes; plain Git.
- **Chosen:** plain Git. `.gitattributes` marks binary types as `binary` but does not route them to LFS.
- **Reasoning:** the largest files are text (LFS gains nothing there); the binary assets are small; the history was
  already committed without LFS and moving it would rewrite history; the owner's free LFS quota is 1 GB; there is no
  remote yet.
- **Reconsider if:** a remote is added and a single binary file over 50 MB appears, or the repository passes 2 GB.
  Then enable LFS for new files only (`git lfs track`), without migrating history unless the owner agrees.
- **Revised (2026-12-16):** the GitHub remote (`thankyoucoinbase/Kord`) refuses files over 100 MB, so the two
  light-probe assets (`kids party` 537 MB, `monument` 127 MB) went to LFS with `git lfs migrate import` (history
  rewritten, local backup kept). Everything else stays plain Git. 664 MB of the 1 GB LFS quota is used.

## D-005 · Repository layout and the `KORD/` project folder (2026-12-16)

- **Problem:** project, reports, working files and reference DLLs lay in loose folders. Nothing told a newcomer where to start.
- **Chosen:** Unity project in `KORD/`; documentation in `Docs/` with a single index; tools in `Tools/`
  grouped by purpose; reference binaries in `Reference/`; root holds only the
  entry documents.
- **Superseded in part by D-008** (root documents into `Docs/`, `Reference/` into `Recovered/`).
- **Why no `Automation/` folder:** the only automation is one hook and one CI workflow; they live in `.githooks/` and
  `.github/` where Git and GitHub expect them, and the scripts they run are in `Tools/`.

## D-006 · Restore original script paths only where the build proves them (2026-12-16)

- **Problem:** the owner wants the developer's original structure. Most of it is not in a packed build.
- **Chosen:** move the 63 script types whose original path the build records and whose file can be identified (50 by
  scene references, 13 full classes by namespace, decoy wrappers excluded), keeping `.meta` files so GUIDs stay the same. Everything else keeps the
  sorted-by-type structure and is labelled as such ([Original-Structure.md](../Reference/Original-Structure.md)).
- **Not done:** merging files that originally held several types, renaming obfuscated classes, and moving
  non-script assets without evidence.
- **Reconsider if:** a name map or the developer's project becomes available.

## D-007 · Fusion 2 replaces only the socket under Svyaz (2026-12-16)

- **Problem:** D-002 moves networking to Photon Fusion 2. Svyaz is the game's own netcode (rooms, object ids,
  property models, poses, Opus voice) over a LiteNetLib socket to a relay server that is not available.
- **Chosen:** keep Svyaz and every game method as shipped, and replace the socket with a transport that speaks the
  same protocol over Fusion Shared Mode. The master client (lowest actor id) stands in for the relay server.
- **Not chosen:** rewriting the 13 synced models and the avatar code onto `NetworkObject`/`[Networked]` (large,
  changes game code everywhere, and drifts from 1:1); restoring LiteNetLib with an own relay server (owner chose
  Photon).
- **Cost:** the relay's behaviour is rebuilt from the client side, so parts are inferred; a master that leaves can
  lose ops in flight. Voice stays Opus through the relay (Photon Voice not needed).
- **Reconsider if:** two-player tests show ordering or late-join problems the master relay cannot fix.

## D-008 · Top level: three files and four folders (2026-12-16)

- **Problem:** after D-005 the root still held eight documents and two evidence folders next to each other, and doc names mixed styles. The owner found it messy.
- **Chosen:** the root holds only `README.md`, `AGENTS.md`, `CLAUDE.md` (and Git's dotfiles) plus `KORD/`, `Docs/`,
  `Tools/`, `Recovered/`. Every document is in `Docs/` with Title-Kebab names (`Continue-Here.md`, `Known-Issues.md`),
  the owner's naming in her other repositories. `Reference/` became
  `Recovered/`, so all evidence is in one folder.
- **Kept:** `KORD/Assets` (original paths where the build proves them, D-006), generated report names
  (`smoke.md`), tool-fixed names (`.github`, `.githooks`, `AGENTS.md`, `CLAUDE.md`).
  `validate_repo.py` fails on anything else in the root, so the layout stays.

## D-009 · A second project on the original networking (2026-12-16)

- **Problem:** the owner wanted Kord with the networking it shipped with, next to the Photon version.
- **Chosen:** this repository, started from `thankyoucoinbase/Kord` commit `d953957`. `Svyaz` runs on the original
  LiteNetLib 2.1.5 again, and Kord's own relay (`Server/`) stands in for the developer's, which is never contacted.
  D-002 and D-007 (Photon) do not apply here; commits named in older entries are in the Kord repository.
- **The relay is C#** so it uses the very library the game ships: no second implementation of its wire format.
- **No LFS, fresh history:** a second copy of the 664 MB of light probes would pass the free LFS quota and could block
  the Kord repository. They compress to 40 MB (`KORD/LargeAssets`). D-004's LFS part does not apply here.
- **Inferred server behaviour:** listed in `Server/README.md`.
