# Developer auth (DevTag and GunShock)

Kord has exactly one piece of authentication in it: the developer badge (`DevTag`, class `cz`) and the GunShock tool
(`ea`) share one RSA-2048 key pair. Both are 1:1 with the shipped binary; what this page adds is where the key
material lives, what the build shipped with, and how it is restored.

## What is signed

| Feature | Message | Code |
|---|---|---|
| Developer badge above the head | `developer\|<room>\|<actorId>\|<hour>` | sign `cz.bbr`, verify `cz.bbs` |
| GunShock shot | `gunshock\|<room>\|<actorId>\|<targetActorId>\|<serverTime R>` | sign `ea.bhb` → `cz.bbw`, verify `ea.rg` → `cz.bbx` |

- The signature is RSA PKCS#1 v1.5 over SHA-256, sent as base64 in a synced model string.
- Both features verify a *previous* hour as well (`cz.bbs(..., hour - 1)`), so a badge minted at 12:59 is still valid
  at 13:00.
- Every client verifies against the **public** key embedded in the build; the signer needs the **private** half.

## The key pair

| Half | Where | Notes |
|---|---|---|
| Public | `KORD/Assets/Resources/Developer Public Key.txt` | a `TextAsset`, loaded by `cz.bbz` as `Resources.Load<TextAsset>("Developer Public Key")`; ships inside every build |
| Private | `Application.persistentDataPath/developer.key` | read by `cz.bbz` with `File.ReadAllText`; **never** ships, never in git |

`cz.bbz` (setup, run on first use) does this and *silently disables both features* if any step fails:

1. load the public `TextAsset` and parse it with `RSA.FromXmlString`;
2. if `developer.key` exists, parse it and sign `developer|test`;
3. verify that signature against the public key; on failure log `[DevTag] developer.key не от этого открытого ключа`
   and drop the private key.

`cz.bbv()` (and `cz.fum()`, `cz.jqq()`, …) then reports whether a usable pair is installed; `ea.bhb` refuses to fire
without it.

Paths on the two runtimes:

| Runtime | `persistentDataPath` |
|---|---|
| Editor / PC player | `%USERPROFILE%\AppData\LocalLow\PanGames\Kord` |
| Quest (`com.pangames.kord`) | `/sdcard/Android/data/com.pangames.kord/files` |

## What the shipped build contained

Extracted from `assets/bin/Data/data.unity3d` → `resources.assets`, `TextAsset` "Developer Public Key" (path id 59,
415 bytes). The project's copy is byte-identical, so the trust anchor was recovered exactly; the file is kept as
evidence in [Recovered/BuildData/DeveloperPublicKey.shipped.txt](../../Recovered/BuildData/DeveloperPublicKey.shipped.txt).

The private half is **not in the APK** and cannot be derived from it: that is what asymmetric signing means. It also
was not found anywhere on this machine (a `developer.key` search over the profile, the local-low folders and the
project copies). Recovering the original trust anchor therefore needs the file from the machine that built 0.4; without
it the pair has to be rotated.

## State in this project

2026-12-16: the private half was missing, so a new pair was created with the tool below and the embedded public key was
replaced.

| Item | Value |
|---|---|
| Public key fingerprint (first 8 bytes of SHA-256 of the modulus) | `4cc562da51165c70` |
| Private key, installed | `%USERPROFILE%\AppData\LocalLow\PanGames\Kord\developer.key` |
| Private key, backup outside the repository | kept by the owner |
| Shipped public key | replaced; the original is preserved in `Recovered/BuildData/` |

Consequences:

- A build of this project authenticates its own badges and GunShock shots: any two clients built from this tree agree
  on the key.
- The **store 0.4 build** embeds the old public key, so it will not accept signatures from this tree and this tree will
  not accept its signatures. Every other game system is unaffected; DevTag and GunShock are developer-only.
- If the original `developer.key` turns up, do not regenerate: `Tools > Gorilla Setup > Developer Key > Install Existing
  Key...` on it, then restore the shipped public key from `Recovered/BuildData/DeveloperPublicKey.shipped.txt` (copy it
  over `Assets/Resources/Developer Public Key.txt`, or install the old pair through the same tool). That brings the tree
  back onto the shipped trust anchor.

## The tool

`KORD/Assets/Editor/DeveloperAuth/DeveloperKeyTool.cs`, its own editor-only assembly
(`Kord.DeveloperAuth.Editor.asmdef`), the menu path the game's own log messages point at:

```
Tools > Gorilla Setup > Developer Key > Status and Verify      report paths, fingerprints, sign+verify result
Tools > Gorilla Setup > Developer Key > Create New Key Pair    new RSA-2048 pair, installs and embeds it
Tools > Gorilla Setup > Developer Key > Install Existing Key…  takes a developer.key from elsewhere
Tools > Gorilla Setup > Developer Key > Open Key Folder        reveals persistentDataPath
```

- The key file format is .NET's `RSAKeyValue` XML (`Modulus`, `Exponent`, `P`, `Q`, `DP`, `DQ`, `InverseQ`, `D`),
  written without a BOM and without a trailing newline, because `RSA.FromXmlString` in the game parses exactly that.
- `Status and Verify` checks the pair twice: once through `RSA.ImportParameters`, and once through
  `RSACryptoServiceProvider.FromXmlString` — the code path the game itself uses. A pair that passes both is what
  `cz.bbz` accepts.
- Backups go to `%KORD_DEVKEY_BACKUP%` when that variable is set, else `%USERPROFILE%\KordDevKeys`, together with the
  matching public half (`developer.public.txt`).

Batchmode (exit code 0 = installed and verified):

```
python -I Tools/Build/memory_cap.py 4 "<Unity.exe>" -batchmode -nographics -projectPath KORD -buildTarget Android \
    -executeMethod DeveloperKeyTool.BatchStatus -quit
python -I Tools/Build/memory_cap.py 4 "<Unity.exe>" -batchmode -nographics -projectPath KORD -buildTarget Android \
    -executeMethod DeveloperKeyTool.BatchCreate -quit
python -I Tools/Build/memory_cap.py 4 "<Unity.exe>" -batchmode -nographics -projectPath KORD -buildTarget Android \
    -executeMethod DeveloperKeyTool.BatchVerify -quit
```

On a headset, push the private half before testing (a device build has no editor tool to create it):

```
adb push developer.key /sdcard/Android/data/com.pangames.kord/files/developer.key
```

## Verification (2026-12-16)

| Step | Result |
|---|---|
| Public half identical to the shipped `TextAsset` | ✅ 415 bytes, byte-for-byte |
| New pair created by the tool | ✅ log: `Created a 2048-bit key pair`, fingerprint `4cc562da51165c70` |
| Tool verify (`ImportParameters` + game's `FromXmlString`) | ✅ "signed developer\|test … verified it against the embedded public key" |
| Game's own check, `cz.bbv()` and `cz.fum()` | ✅ both `True` in the editor with the installed key (log `Logs/devtag-runtime.log`, not tracked) |
| Unity compile | ✅ 0 errors |

Not verified: two clients in a room seeing the badge and a GunShock landing on a headset (needs the device build,
ROADMAP M3), and the store build's compatibility (by design it cannot match, see above).

## Rules

- The private key is a secret: it is never committed, never pasted into a document, and never put under `KORD/Assets`.
  `validate_repo.py` rejects tracked `.pem` keys and PEM blocks; the XML form is deliberately kept out of the tree by
  where the tool writes it.
- Rotating the public key changes what the whole project trusts: do it only through the tool, and keep the previous
  public half and the removed private half, as was done here.
- `GunShock` is developer-only by design; the badge is how other players see that a client holds the key.