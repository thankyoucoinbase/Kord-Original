# Glossary

Terms used in the code, the docs and the game. Obfuscated class names are listed in
[Architecture.md](../Architecture/Architecture.md#class-map).

## The game

| Term | Meaning |
|---|---|
| Kord | The game: `com.pangames.kord` by PanGames, version 0.4, Meta Quest. |
| Kogda Zvonyat Kolokola | Russian for "when the bells ring"; the APK name and the folder name. |
| Svyaz | Russian *связь*, "connection": the game's own netcode namespace (`Svyaz.Realtime`). |
| Tiho | Russian *тихо*, "quiet": the shushing entity that punishes mic noise. |
| lair | Tiho's offline scene; find the key to get back. |
| Mimic | An AI gorilla that copies a player and plays tag. |
| hangman | An event that comes for random players after a mimic vanishes. |
| Feast | The knife-eater round in kids party. |
| Feeding | The plate-feeding event with Jesus Baby in monument. |
| end of the world | The event that starts when the feeding plate is empty. |
| master | The client with the lowest actor id; it makes room-wide decisions. There is no server authority. |
| `go-xxxxxxxx` | The shared room name for group travel between scenes. |
| `<scene>-v<version>` | The matchmaking group for a map and version. |
| gist | The developer's GitHub gist with `version.txt` and `server2.txt` (relay address). |
| DEVELOPER tag | A signed badge (`DevTag`) that gates developer-only features such as GunShock. |
| FUcked scene | Map 2 (the Bells map); the developer's scene name. |

## Recovery and rebuild

| Term | Meaning |
|---|---|
| IL2CPP | Unity's C#-to-C++ compiler. The game ships as native ARM64 code (`libil2cpp.so`) plus metadata. |
| `global-metadata.dat` | IL2CPP's type, method and string tables. |
| 1:1 rebuild | Rewriting every method by hand to match the native code exactly (constants, calls, order). |
| provenance comment | `// Rebuilt from native code (token 0x06..., RVA 0x...)` in every rebuilt body. |
| token | A metadata id; `0x06xxxxxx` is a method. |
| RVA | A method's address in `libil2cpp.so`. |
| `TODO(recon)` | A spot in a rebuilt body where the native code could not be fully read; listed in Known-Issues KI-005. |
| OPS Obfuscator | The obfuscator the developer used: short class names, hidden strings, decoy classes and methods. |
| decoy | A fake class, method or wrapper the obfuscator added. Kept, because the rebuild is 1:1. |
| wrapper | A real class reduced to `public sealed class X : <obfuscated base>` with only a constructor. |
| `q.cs` | Unity's generated `UnitySourceGeneratedAssemblyMonoScriptTypes_v1`, renamed by the obfuscator. It still lists the original script paths. |
| offline guard | Editor-only code that blocks network connections unless `KORD_ALLOW_ONLINE=1`. |
| verified / reconstructed / exported / unverified | The evidence labels used in these docs (see [Original-Structure.md](Original-Structure.md)). |

## Unity and networking

| Term | Meaning |
|---|---|
| Built-in RP | Unity's built-in render pipeline, which Kord uses (not URP). |
| `.meta` / GUID | The file Unity keeps beside every asset; its GUID is how scenes and prefabs reference the asset. |
| batchmode | Running the Unity editor without a window, for compiles and checks. |
| Normcore | A commercial netcode SDK (`Normal.Realtime`). In Kord only its example prefabs use it. |
| LiteNetLib | The UDP library under `Svyaz`, version 2.1.5, the original DLL. |
| Concentus | A C# Opus codec, used for voice. |
| Relay | The server `Svyaz` clients connect to. Kord's own is in `Server/`; the developer's is never used. |
