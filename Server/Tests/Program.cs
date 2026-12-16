// End-to-end checks: a real RelayServer on a free local port and real LiteNetLib clients that write the packets
// Realtime writes. Run: dotnet run --project Server/Tests. With "host:port" as argument the same checks run against a
// relay that is already up (group and room names are random, so players are not disturbed).
using System.Net;
using System.Net.Sockets;
using Kord.Relay;
using Kord.Relay.Tests;
using LiteNetLib;

RelayServer? local = null;
IPEndPoint target;
if (args.Length > 0)
{
    var at = args[0].LastIndexOf(':');
    var address = Dns.GetHostAddresses(args[0][..at]).First(a => a.AddressFamily == AddressFamily.InterNetwork);
    target = new IPEndPoint(address, int.Parse(args[0][(at + 1)..]));
}
else
{
    local = new RelayServer(_ => { });
    if (!local.Start(0)) throw new Exception("no port");
    target = new IPEndPoint(IPAddress.Loopback, local.Port);
}

var clients = new List<TestClient>();
var failed = 0;
var id = Random.Shared.Next(1, 1 << 30).ToString("x");
var group = "t" + id;

TestClient Connect(string key = RelayServer.ConnectKey)
{
    var c = new TestClient(target, key, () => { local?.Poll(); foreach (var x in clients) x.Poll(); });
    clients.Add(c);
    return c;
}
void Check(string what, bool ok)
{
    Console.WriteLine((ok ? "ok    " : "FAIL  ") + what);
    if (!ok) failed++;
}
byte[] Match(string g, byte capacity, params string[] excluded)
{
    var w = new PacketWriter(Op.JoinMatch).String(g).Byte(capacity).Byte((byte)excluded.Length);
    foreach (var e in excluded) w.String(e);
    return w.ToArray();
}

var bad = Connect("wrong-key");
Check("wrong connect key is refused", !bad.WaitConnected(1500));

var a = Connect();
Check("connects with the game's key", a.WaitConnected());
a.Send(Match(group, 2));
var ja = a.Joined();
Check("matchmaking opens a room", ja is { Actor: 1, Capacity: 2, Private: false } && ja.Code == group && ja.Name.Length == 6);
Check("sync done follows joined", a.Wait(Op.SyncDone) != null);

const uint Spawned = 1234, Scene = 0x80000001, Released = 77;
a.Send(new PacketWriter(Op.Create).UInt(Spawned).Byte(1).String("Gorilla Avatar").ToArray());
Check("create is echoed with the owner", a.Wait(Op.Created, p => p.UInt(1) == Spawned && p.Int(5) == 1) != null);
a.Send(new PacketWriter(Op.Create).UInt(Released).Byte(0).String("Flesh").ToArray());
a.Send(new PacketWriter(Op.Set).UInt(Scene).UShort(65).Int(5).ToArray());
Check("own set is echoed with the sender", a.Wait(Op.SetValue, p => p.Int(1) == 1 && p.UInt(5) == Scene) != null);
a.Send(new PacketWriter(Op.TakeOwner).UInt(Scene).ToArray());
Check("ownership is echoed", a.Wait(Op.OwnerChanged, p => p.UInt(1) == Scene && p.Int(5) == 1) != null);

var b = Connect();
b.WaitConnected();
b.Send(Match(group, 2));
var jb = b.Joined();
Check("second player lands in the same room", jb is { Actor: 2 } && jb.Name == ja?.Name && jb.Actors.SequenceEqual([1, 2]));
Check("first player hears about it", a.Wait(Op.PlayerJoined, p => p.Int(1) == 2) != null);
Check("late joiner gets the spawned object", b.Wait(Op.Created, p => p.UInt(1) == Spawned && p.Int(5) == 1) != null);
Check("late joiner gets the scene owner", b.Wait(Op.Created, p => p.UInt(1) == Scene && p.Int(5) == 1 && p.Length == 10) != null);
Check("late joiner gets the value as not theirs", b.Wait(Op.SetValue, p => p.Int(1) == -1 && p.UInt(5) == Scene && p.Int(11) == 5) != null);
Check("late joiner gets sync done", b.Wait(Op.SyncDone) != null);

var pose = new byte[998];
pose[0] = 1;
b.Send(new PacketWriter(Op.Send).Byte(0).Bytes(pose).ToArray(), DeliveryMethod.Unreliable);
Check("a full-size pose reaches the other player", a.Wait(Op.Relayed, p => p.Int(1) == 2 && p.Length == 1003) != null);
b.Send(new PacketWriter(Op.Send).Byte(2).Int(1).Byte(2).Byte(9).ToArray(), DeliveryMethod.Unreliable);
Check("a directed packet reaches its target", a.Wait(Op.Relayed, p => p.Length == 7 && p.Raw[6] == 9) != null);
Check("the sender does not hear itself", b.Wait(Op.Relayed, _ => true, 200) == null);

b.Send(new PacketWriter(Op.TimeRequest).Double(12.5).ToArray());
var time = b.Wait(Op.Time);
Check("time answer carries both clocks", time != null && BitConverter.ToDouble(time.Raw, 1) == 12.5 &&
    Math.Abs(BitConverter.ToDouble(time.Raw, 9) - (DateTime.UtcNow - DateTime.UnixEpoch).TotalSeconds) < 5);

var c = Connect();
c.WaitConnected();
c.Send(new PacketWriter(Op.JoinCode).String(group).String(ja!.Name).ToArray());
Check("a full room says full", c.Wait(Op.JoinFailed) is { } full && full.Raw[1] == JoinError.RoomFull);
c.Send(new PacketWriter(Op.JoinCode).String(group).String("NOPE").ToArray());
Check("an unknown code says no room", c.Wait(Op.JoinFailed) is { } none && none.Raw[1] == JoinError.NoRoom);
c.Send(Match(group, 2));
Check("matchmaking skips a full room", c.Joined() is { } jc && jc.Name != ja.Name);

a.Send([Op.Leave]);
Check("leaving is announced", b.Wait(Op.PlayerLeft, p => p.Int(1) == 1) != null);
Check("the leaver's avatar is destroyed", b.Wait(Op.Destroyed, p => p.UInt(1) == Spawned) != null);
Check("the leaver's other objects are released", b.Wait(Op.OwnerChanged, p => p.UInt(1) == Released && p.Int(5) == -1) != null);
b.Send(new PacketWriter(Op.Set).UInt(Spawned).UShort(1).Int(1).ToArray());
Check("a late set does not bring a destroyed object back", b.Wait(Op.SetValue, p => p.UInt(5) == Spawned, 300) == null);
a.Send(Match(group, 2, ja.Name));
Check("an excluded room is skipped", a.Joined() is { } again && again.Name != ja.Name);

b.Send([Op.Set, 1]);
a.Send(new PacketWriter(Op.JoinName).String("go-" + id).Byte(10).ToArray());
Check("a named room is private", a.Joined() is { Private: true } named && named.Name == "go-" + id && named.Code == "");
b.Send(new PacketWriter(Op.JoinName).String("go-" + id).Byte(10).ToArray());
Check("the same name is the same room, and a malformed packet did no harm", b.Joined() is { Actor: 2 });
b.Drop();
Check("a dropped connection counts as leaving", a.Wait(Op.PlayerLeft, p => p.Int(1) == 2) != null);
c.Send(new PacketWriter(Op.JoinName).String("bad name!").Byte(10).ToArray());
Check("a bad room name is refused", c.Wait(Op.JoinFailed) is { } odd && odd.Raw[1] == JoinError.NotUnderstood);

foreach (var x in clients) x.Drop();
local?.Stop();
Console.WriteLine(failed == 0 ? "all checks passed" : failed + " failed");
return failed == 0 ? 0 : 1;
