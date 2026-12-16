// Byte helpers for the Svyaz packets: little-endian like LiteNetLib's NetDataWriter, strings as a ushort length plus
// UTF-8 bytes like the game's bq.oh/bq.oi.
using System.Buffers.Binary;
using System.Text;

namespace Kord.Relay;

/// <summary>Op codes: client to server is the game's enum bn, server to client its enum bo.</summary>
public static class Op
{
    public const byte JoinMatch = 1;
    public const byte JoinCode = 2;
    public const byte JoinName = 3;
    public const byte Leave = 4;
    public const byte Create = 10;
    public const byte Set = 11;
    public const byte Destroy = 12;
    public const byte TakeOwner = 13;
    public const byte Send = 20;
    public const byte TimeRequest = 30;
    public const byte CountRequest = 31;

    public const byte Joined = 100;
    public const byte JoinFailed = 101;
    public const byte PlayerJoined = 102;
    public const byte PlayerLeft = 103;
    public const byte SyncDone = 104;
    public const byte Created = 110;
    public const byte SetValue = 111;
    public const byte Destroyed = 112;
    public const byte OwnerChanged = 113;
    public const byte Relayed = 120;
    public const byte Time = 130;
    public const byte Count = 131;
}

/// <summary>JoinFailed reasons; the game prints a message for 1 and 2 and "not understood" for the rest.</summary>
public static class JoinError
{
    public const byte NotUnderstood = 0;
    public const byte NoRoom = 1;
    public const byte RoomFull = 2;
}

public sealed class PacketWriter
{
    private readonly MemoryStream stream = new();
    private readonly BinaryWriter writer;

    public PacketWriter(byte op)
    {
        writer = new BinaryWriter(stream);
        writer.Write(op);
    }

    public PacketWriter Byte(byte v) { writer.Write(v); return this; }
    public PacketWriter Int(int v) { writer.Write(v); return this; }
    public PacketWriter UInt(uint v) { writer.Write(v); return this; }
    public PacketWriter UShort(ushort v) { writer.Write(v); return this; }
    public PacketWriter Double(double v) { writer.Write(v); return this; }
    public PacketWriter Bytes(ReadOnlySpan<byte> v) { writer.Write(v); return this; }

    public PacketWriter String(string v)
    {
        var bytes = Encoding.UTF8.GetBytes(v);
        writer.Write((ushort)bytes.Length);
        writer.Write(bytes);
        return this;
    }

    public byte[] ToArray()
    {
        writer.Flush();
        return stream.ToArray();
    }
}

/// <summary>Reads a client packet. Throws <see cref="EndOfStreamException"/> on a short one.</summary>
public ref struct PacketReader(ReadOnlySpan<byte> packet)
{
    private ReadOnlySpan<byte> left = packet;

    public byte Byte() => Take(1)[0];
    public ushort UShort() => BinaryPrimitives.ReadUInt16LittleEndian(Take(2));
    public int Int() => BinaryPrimitives.ReadInt32LittleEndian(Take(4));
    public uint UInt() => BinaryPrimitives.ReadUInt32LittleEndian(Take(4));
    public double Double() => BinaryPrimitives.ReadDoubleLittleEndian(Take(8));
    public string String() => Encoding.UTF8.GetString(Take(UShort()));
    public ReadOnlySpan<byte> Rest() => Take(left.Length);

    private ReadOnlySpan<byte> Take(int count)
    {
        if (count > left.Length)
        {
            throw new EndOfStreamException("packet too short");
        }
        var taken = left[..count];
        left = left[count..];
        return taken;
    }
}
