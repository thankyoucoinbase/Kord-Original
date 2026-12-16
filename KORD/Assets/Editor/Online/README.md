# Online (editor)

Not in the shipped game. `KordOnline.Test` runs a muted, time-limited online Play mode test in batchmode (needs
`KORD_ALLOW_ONLINE=1` before Unity starts). `KordSyncProbe.cs`: the two-client voice and toy check behind
`-onlineRole grab|grabsolo|watch`. `Tools/Validation/two_clients.py` runs both; see Docs/Development/Testing.md.
