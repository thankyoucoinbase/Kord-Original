# Concentus

The Opus voice codec the game ships (assembly `Concentus`, version 1.1.6). This is the original build from NuGet
(`Concentus` 1.1.6, `lib/net35/Concentus.dll`, the .NET 3.5 build made for Unity), not a rebuild.

Why not the rebuilt source: the 969-method rebuild compiled but did not round-trip audio. A 440 Hz tone at -13.5 dB
came back at -64 dB with 177-byte packets at 16 kbps; the original gives -13.7 dB and 40-byte packets
(2026-12-16). The rebuilt source is in git history before this folder was added.

Used by `bd` (the game's voice component): `OpusEncoder.Create(16000, 1, VOIP)`, `OpusDecoder.Create(16000, 1)`.

License: Opus/Concentus BSD-style, https://opus-codec.org/license/.
