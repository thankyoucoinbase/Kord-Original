# Server: Kord's relay

The server Kord's original netcode (`Svyaz`) connects to. The game sends every room change, pose and voice packet here;
the relay keeps each room's state, puts changes in one order and passes everything on. C# on .NET 10, with the same
LiteNetLib 2.1.5 the game ships. Nothing is stored on disk and there are no accounts.

| Path | Contents |
|---|---|
| `Source/RelayServer.cs` | connections, joining (matchmaking, code, name), limits |
| `Source/Room.cs` | one room: players, objects, owners, property values, relaying |
| `Source/Wire.cs` | op codes and packet helpers |
| `Source/Program.cs` | `kord-relay [port]`, default 7777 |
| `Tests/` | end-to-end checks with real LiteNetLib clients |

```powershell
dotnet run --project Server/Source -c Release          # run it here on UDP 7777
dotnet run --project Server/Tests -c Release           # check it
```

Protocol: [Architecture.md](../Docs/Architecture/Architecture.md#3-networking-svyaz). Hosting:
[Tools/Deploy](../Tools/Deploy/README.md).

## Inferred

The developer's server code is not available, and their server is never contacted. What the client sends and expects
fixes the packets; these rules are our choice:

- Matchmaking fills the fullest open room of the group; new rooms get a random 6-character code.
- When a player leaves, objects flagged for it are destroyed and the rest lose their owner, so someone can take them.
- A room and its state are gone when the last player leaves.
- The player count op (unused by the game) answers players online, players in the room.

## Limits

20 players a room (the game's own maximum), 400 connections, 20 per address, 1,500 packets a second per player, 2,048
bytes per value (the game's own maximum), 4,096 objects and 8 MB of state per room. The connect key is the one in the
game, so it identifies the game version, not a person: the relay has no sign-in, as in the shipped game. Like the
original design, players are trusted: any client can change any object in its room.
