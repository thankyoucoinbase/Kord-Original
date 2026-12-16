// The relay the game's own netcode (Svyaz) connects to, over the same LiteNetLib 2.1.5 the game ships. The original
// server's code is not available; this one is written from what the client sends and expects (Realtime.io/ip/iq/jq/
// jx/jt/jv/kb and jg/jh). Everything runs on the thread that calls Poll, so room ops have one order.
using System.Text.RegularExpressions;
using LiteNetLib;

namespace Kord.Relay;

public sealed partial class RelayServer
{
    /// <summary>The connect key in the game (bq.bzz).</summary>
    public const string ConnectKey = "whendafuckingbelsring/1";
    public const int MaxPlayersPerRoom = 20;

    private const string CodeAlphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
    private const int MaxPacketBytes = 8192;
    private const int MaxConnections = 400;
    private const int MaxConnectionsPerAddress = 20;
    // A player sends about 20 pose and 50 voice packets a second; joining a map adds a short burst.
    private const int MaxPacketsPerSecond = 1500;

    private sealed class Client(NetPeer peer) : IPlayer
    {
        public readonly NetPeer Peer = peer;
        public Room? Room;
        public int Actor;
        public long Second;
        public int PacketsThisSecond;

        public void Send(byte[] packet, DeliveryMethod method)
        {
            // Relaying adds three bytes; an unreliable packet that no longer fits one datagram goes reliably.
            if (method != DeliveryMethod.ReliableOrdered && packet.Length > Peer.GetMaxSinglePacketSize(method))
            {
                method = DeliveryMethod.ReliableOrdered;
            }
            Peer.Send(packet, method);
        }
    }

    private readonly NetManager net;
    private readonly Dictionary<NetPeer, Client> clients = [];
    private readonly Dictionary<string, Room> rooms = [];
    private readonly Action<string> log;

    public RelayServer(Action<string> log)
    {
        this.log = log;
        var listener = new EventBasedNetListener();
        listener.ConnectionRequestEvent += OnRequest;
        listener.PeerConnectedEvent += peer => clients[peer] = new Client(peer);
        listener.PeerDisconnectedEvent += (peer, info) => OnDisconnected(peer, info.Reason);
        listener.NetworkReceiveEvent += OnReceive;
        net = new NetManager(listener) { AutoRecycle = true, DisconnectTimeout = 10000, UpdateTime = 10, IPv6Enabled = false };
    }

    public int Port => net.LocalPort;

    public bool Start(int port) => net.Start(port);
    public void Poll() => net.PollEvents();
    public void Stop() => net.Stop(true);

    [GeneratedRegex(@"\A[A-Za-z0-9_-]{1,64}\z")]
    private static partial Regex NamePattern();

    private void OnRequest(ConnectionRequest request)
    {
        if (clients.Count >= MaxConnections ||
            clients.Keys.Count(p => p.Address.Equals(request.RemoteEndPoint.Address)) >= MaxConnectionsPerAddress)
        {
            request.Reject();
            return;
        }
        request.AcceptIfKey(ConnectKey);
    }

    private void OnDisconnected(NetPeer peer, DisconnectReason reason)
    {
        if (clients.Remove(peer, out var client))
        {
            LeaveRoom(client, reason.ToString());
        }
    }

    private void OnReceive(NetPeer peer, NetPacketReader reader, byte channel, DeliveryMethod method)
    {
        if (!clients.TryGetValue(peer, out var client))
        {
            return;
        }
        var second = Environment.TickCount64 / 1000;
        if (client.Second != second)
        {
            client.Second = second;
            client.PacketsThisSecond = 0;
        }
        if (++client.PacketsThisSecond > MaxPacketsPerSecond || reader.AvailableBytes > MaxPacketBytes)
        {
            log($"peer {peer.Id}: dropped for flooding");
            peer.Disconnect();
            return;
        }
        try
        {
            Handle(client, reader.GetRemainingBytesSpan(), method);
        }
        catch (EndOfStreamException)
        {
            log($"peer {peer.Id}: malformed packet ignored");
        }
    }

    private void Handle(Client client, ReadOnlySpan<byte> packet, DeliveryMethod method)
    {
        var r = new PacketReader(packet);
        var op = r.Byte();
        switch (op)
        {
            case Op.JoinMatch:
            case Op.JoinCode:
            case Op.JoinName:
                Join(client, op, r);
                return;
            case Op.Leave:
                LeaveRoom(client, "left");
                return;
            case Op.TimeRequest:
                var now = (DateTime.UtcNow - DateTime.UnixEpoch).TotalSeconds;
                client.Send(new PacketWriter(Op.Time).Double(r.Double()).Double(now).ToArray(), DeliveryMethod.ReliableOrdered);
                return;
            case Op.CountRequest:
                client.Send(new PacketWriter(Op.Count).UShort((ushort)clients.Count).UShort((ushort)(client.Room?.Count ?? 0)).ToArray(),
                    DeliveryMethod.ReliableOrdered);
                return;
        }
        if (client.Room is not { } room)
        {
            return;
        }
        switch (op)
        {
            case Op.Create:
                room.Create(client.Actor, r.UInt(), r.Byte(), r.Rest());
                return;
            case Op.Set:
                room.Set(client.Actor, r.UInt(), r.UShort(), r.Rest());
                return;
            case Op.Destroy:
                room.Destroy(r.UInt());
                return;
            case Op.TakeOwner:
                room.TakeOwner(client.Actor, r.UInt());
                return;
            case Op.Send:
                int? target = r.Byte() == 2 ? r.Int() : null;
                room.Relay(client.Actor, target, r.Rest(), method);
                return;
        }
    }

    // Every join gets exactly one answer, because Realtime counts cancelled joins and skips that many.
    private void Join(Client client, byte op, PacketReader r)
    {
        LeaveRoom(client, "joins another room");
        Room? room;
        byte error;
        try
        {
            (room, error) = op switch
            {
                Op.JoinMatch => Match(ref r),
                Op.JoinCode => ByCode(ref r),
                _ => ByName(ref r),
            };
        }
        catch (EndOfStreamException)
        {
            (room, error) = (null, JoinError.NotUnderstood);
        }
        if (room == null)
        {
            client.Send(new PacketWriter(Op.JoinFailed).Byte(error).ToArray(), DeliveryMethod.ReliableOrdered);
            return;
        }
        client.Room = room;
        client.Actor = room.Join(client);
        log($"room {room.Key}: actor {client.Actor} joined ({room.Count} in room, {clients.Count} online, {rooms.Count} rooms)");
    }

    /// <summary>The fullest open room of the group whose code is not excluded, else a new one.</summary>
    private (Room?, byte) Match(ref PacketReader r)
    {
        var group = r.String();
        var capacity = r.Byte();
        var excluded = new HashSet<string>();
        for (var left = r.Byte(); left > 0; left--)
        {
            excluded.Add(r.String());
        }
        if (!NamePattern().IsMatch(group))
        {
            return (null, JoinError.NotUnderstood);
        }
        var prefix = group + ".";
        var open = rooms.Values
            .Where(x => x.Key.StartsWith(prefix, StringComparison.Ordinal) && !x.IsFull && !excluded.Contains(x.Name))
            .MaxBy(x => x.Count);
        if (open != null)
        {
            return (open, 0);
        }
        string code;
        do
        {
            code = new string(Random.Shared.GetItems<char>(CodeAlphabet, 6));
        }
        while (rooms.ContainsKey(prefix + code) || excluded.Contains(code));
        // The game's room record (bm) reads a matched room as name = its own code, code = its group.
        return (Add(new Room(prefix + code, code, group, Clamp(capacity), false)), 0);
    }

    private (Room?, byte) ByCode(ref PacketReader r)
    {
        if (!rooms.TryGetValue(r.String() + "." + r.String(), out var room))
        {
            return (null, JoinError.NoRoom);
        }
        return room.IsFull ? (null, JoinError.RoomFull) : (room, (byte)0);
    }

    private (Room?, byte) ByName(ref PacketReader r)
    {
        var name = r.String();
        var capacity = r.Byte();
        if (!NamePattern().IsMatch(name))
        {
            return (null, JoinError.NotUnderstood);
        }
        // A name can't contain '.', so it never collides with a matched room's key.
        if (!rooms.TryGetValue(name, out var room))
        {
            return (Add(new Room(name, name, "", Clamp(capacity), true)), 0);
        }
        return room.IsFull ? (null, JoinError.RoomFull) : (room, (byte)0);
    }

    private Room Add(Room room)
    {
        rooms.Add(room.Key, room);
        return room;
    }

    private static int Clamp(int capacity) => Math.Clamp(capacity, 1, MaxPlayersPerRoom);

    private void LeaveRoom(Client client, string why)
    {
        if (client.Room is not { } room)
        {
            return;
        }
        client.Room = null;
        room.Leave(client.Actor);
        if (room.Count == 0)
        {
            rooms.Remove(room.Key);
        }
        log($"room {room.Key}: actor {client.Actor} out, {why} ({room.Count} in room)");
    }
}
