// One room: its players and its state (network objects, owners, last value of every property). Every change goes
// through here in the order the server received it and is sent to everyone, the sender included: Realtime counts the
// echoes of its own sets and ownership requests.
using LiteNetLib;

namespace Kord.Relay;

public interface IPlayer
{
    void Send(byte[] packet, DeliveryMethod method);
}

public sealed class Room(string key, string name, string code, int capacity, bool isPrivate)
{
    // Create flags, as Realtime.jq writes them.
    private const byte DestroyWhenOwnerLeaves = 1;
    private const byte NotOwnedByClient = 4;

    // Limits against a broken or hostile client; far above what the game uses.
    private const int MaxObjects = 4096;
    private const int MaxPropertiesPerObject = 512;
    private const int MaxValueBytes = 2048;
    private const int MaxStateBytes = 8 * 1024 * 1024;

    private sealed class NetObject(uint id)
    {
        public readonly uint Id = id;
        public int Owner = -1;
        public byte Flags;
        public byte[] Spawn = [];
        public readonly Dictionary<ushort, byte[]> Properties = [];
    }

    private readonly SortedDictionary<int, IPlayer> players = [];
    private readonly List<NetObject> objects = [];
    private readonly Dictionary<uint, NetObject> byId = [];
    // Spawned objects that are gone. A set or take that crossed the destroy on the wire must not bring one back.
    private readonly HashSet<uint> gone = [];
    private int nextActor = 1;
    private int stateBytes;

    public string Key => key;
    public string Name => name;
    public int Count => players.Count;
    public bool IsFull => players.Count >= capacity;

    /// <summary>Adds a player: PlayerJoined to the others; Joined, the room as it is and SyncDone to the new
    /// one.</summary>
    public int Join(IPlayer player)
    {
        var actor = nextActor++;
        Broadcast(new PacketWriter(Op.PlayerJoined).Int(actor).ToArray());
        players.Add(actor, player);

        var joined = new PacketWriter(Op.Joined)
            .String(name)
            .String(code)
            .Byte((byte)capacity)
            .Byte((byte)(isPrivate ? 1 : 0))
            .Int(actor)
            .UShort((ushort)players.Count);
        foreach (var id in players.Keys)
        {
            joined.Int(id);
        }
        Reliable(player, joined.ToArray());

        // Scene views have no spawn data; they are sent too so their owner arrives.
        foreach (var o in objects)
        {
            Reliable(player, new PacketWriter(Op.Created).UInt(o.Id).Int(o.Owner).Byte(o.Flags).Bytes(o.Spawn).ToArray());
        }
        // Sender -1 means "not yours", so the joiner applies every value.
        foreach (var o in objects)
        {
            foreach (var (property, value) in o.Properties)
            {
                Reliable(player, new PacketWriter(Op.SetValue).Int(-1).UInt(o.Id).UShort(property).Bytes(value).ToArray());
            }
        }
        Reliable(player, [Op.SyncDone]);
        return actor;
    }

    /// <summary>Removes a player. Their objects are destroyed if flagged so, else released (owner -1) for the next
    /// player to take.</summary>
    public void Leave(int actor)
    {
        if (!players.Remove(actor))
        {
            return;
        }
        Broadcast(new PacketWriter(Op.PlayerLeft).Int(actor).ToArray());
        foreach (var o in objects.Where(o => o.Owner == actor).ToList())
        {
            if ((o.Flags & DestroyWhenOwnerLeaves) != 0)
            {
                Destroy(o.Id);
            }
            else
            {
                o.Owner = -1;
                Broadcast(new PacketWriter(Op.OwnerChanged).UInt(o.Id).Int(-1).ToArray());
            }
        }
    }

    public void Create(int actor, uint id, byte flags, ReadOnlySpan<byte> spawn)
    {
        if (spawn.Length > MaxValueBytes || spawn.IsEmpty || byId.TryGetValue(id, out var known) && known.Spawn.Length > 0)
        {
            return;
        }
        gone.Remove(id);
        if (GetOrAdd(id) is not { } o || !Reserve(spawn.Length))
        {
            return;
        }
        o.Owner = (flags & NotOwnedByClient) != 0 ? -1 : actor;
        o.Flags = flags;
        o.Spawn = spawn.ToArray();
        Broadcast(new PacketWriter(Op.Created).UInt(id).Int(o.Owner).Byte(flags).Bytes(spawn).ToArray());
    }

    public void Set(int actor, uint id, ushort property, ReadOnlySpan<byte> value)
    {
        if (value.Length > MaxValueBytes || GetOrAdd(id) is not { } o)
        {
            return;
        }
        var old = o.Properties.GetValueOrDefault(property);
        if (old == null && o.Properties.Count >= MaxPropertiesPerObject || !Reserve(value.Length - (old?.Length ?? 0)))
        {
            return;
        }
        o.Properties[property] = value.ToArray();
        Broadcast(new PacketWriter(Op.SetValue).Int(actor).UInt(id).UShort(property).Bytes(value).ToArray());
    }

    public void Destroy(uint id)
    {
        if (byId.Remove(id, out var o))
        {
            objects.Remove(o);
            stateBytes -= o.Spawn.Length + o.Properties.Values.Sum(v => v.Length);
            if (o.Spawn.Length > 0 && gone.Count < MaxObjects * 4)
            {
                gone.Add(id);
            }
        }
        // Sent even for an unknown id: the client that destroyed it ignores the id until this echo arrives.
        Broadcast(new PacketWriter(Op.Destroyed).UInt(id).ToArray());
    }

    public void TakeOwner(int actor, uint id)
    {
        if (GetOrAdd(id) is not { } o)
        {
            return;
        }
        o.Owner = actor;
        Broadcast(new PacketWriter(Op.OwnerChanged).UInt(id).Int(actor).ToArray());
    }

    /// <summary>Poses and voice: passed on with the delivery the sender chose, never stored.</summary>
    public void Relay(int actor, int? target, ReadOnlySpan<byte> payload, DeliveryMethod method)
    {
        var packet = new PacketWriter(Op.Relayed).Int(actor).Bytes(payload).ToArray();
        if (target is { } one)
        {
            if (players.TryGetValue(one, out var player))
            {
                player.Send(packet, method);
            }
            return;
        }
        foreach (var (id, player) in players)
        {
            if (id != actor)
            {
                player.Send(packet, method);
            }
        }
    }

    // Scene views are never created, so the first set or take on an unknown id adds it.
    private NetObject? GetOrAdd(uint id)
    {
        if (byId.TryGetValue(id, out var o))
        {
            return o;
        }
        if (gone.Contains(id) || objects.Count >= MaxObjects)
        {
            return null;
        }
        o = new NetObject(id);
        byId[id] = o;
        objects.Add(o);
        return o;
    }

    private bool Reserve(int bytes)
    {
        if (stateBytes + bytes > MaxStateBytes)
        {
            return false;
        }
        stateBytes += bytes;
        return true;
    }

    private void Broadcast(byte[] packet)
    {
        foreach (var player in players.Values)
        {
            Reliable(player, packet);
        }
    }

    private static void Reliable(IPlayer player, byte[] packet) => player.Send(packet, DeliveryMethod.ReliableOrdered);
}
