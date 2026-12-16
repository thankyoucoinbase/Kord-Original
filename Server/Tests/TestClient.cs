using System.Net;
using System.Text;
using LiteNetLib;

namespace Kord.Relay.Tests;

internal sealed record Packet(byte[] Raw)
{
    public int Length => Raw.Length;
    public int Int(int at) => BitConverter.ToInt32(Raw, at);
    public uint UInt(int at) => BitConverter.ToUInt32(Raw, at);
}

internal sealed record JoinedRoom(string Name, string Code, byte Capacity, bool Private, int Actor, int[] Actors);

/// <summary>A LiteNetLib client set up the way Realtime.iz sets up its own.</summary>
internal sealed class TestClient
{
    private readonly NetManager net;
    private readonly NetPeer peer;
    private readonly Action pump;
    private readonly List<Packet> inbox = [];

    public TestClient(IPEndPoint server, string key, Action pump)
    {
        this.pump = pump;
        var listener = new EventBasedNetListener();
        listener.NetworkReceiveEvent += (_, reader, _, _) => inbox.Add(new Packet(reader.GetRemainingBytes()));
        net = new NetManager(listener) { AutoRecycle = true, DisconnectTimeout = 10000, UpdateTime = 15 };
        net.Start();
        peer = net.Connect(server, key);
    }

    public void Poll() => net.PollEvents();
    public void Drop() => net.Stop(true);
    public void Send(byte[] packet, DeliveryMethod method = DeliveryMethod.ReliableOrdered) => peer.Send(packet, method);

    public bool WaitConnected(int ms = 5000) => Until(() => peer.ConnectionState == ConnectionState.Connected, ms);

    /// <summary>Takes the first packet with this op that matches, waiting for it if needed.</summary>
    public Packet? Wait(byte op, Func<Packet, bool>? match = null, int ms = 3000)
    {
        Packet? found = null;
        Until(() => (found = inbox.FirstOrDefault(p => p.Raw[0] == op && (match == null || match(p)))) != null, ms);
        if (found != null) inbox.Remove(found);
        return found;
    }

    public JoinedRoom? Joined()
    {
        if (Wait(Op.Joined) is not { } p) return null;
        var r = new BinaryReader(new MemoryStream(p.Raw, 1, p.Length - 1));
        string Text() => Encoding.UTF8.GetString(r.ReadBytes(r.ReadUInt16()));
        return new JoinedRoom(Text(), Text(), r.ReadByte(), r.ReadByte() != 0, r.ReadInt32(),
            Enumerable.Range(0, r.ReadUInt16()).Select(_ => r.ReadInt32()).ToArray());
    }

    private bool Until(Func<bool> done, int ms)
    {
        for (var end = Environment.TickCount64 + ms; Environment.TickCount64 < end; Thread.Sleep(5))
        {
            pump();
            if (done()) return true;
        }
        return false;
    }
}
