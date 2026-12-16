using System.Runtime.CompilerServices;
using UnityEngine;

namespace Normal.Realtime.Serialization
{
	public class ReadStream
	{
		public uint recursionLevelLimit;

		private uint _recursionLevel;

		private ReadBuffer _buffer;

		private Serialization.WireType _requiredWireType;

		private int _currentModelEndPosition;

		private uint _lastCollectionTypeID;

		public static int ConvertUIntToNegativeOneInt(uint value)
		{
			return 0;
		}

		public static Vector2 Vector2FromBytes(byte[] buffer, int offset = 0)
		{
			return default;
		}

		public static Vector3 Vector3FromBytes(byte[] buffer, int offset = 0)
		{
			return default;
		}

		public static Quaternion QuaternionFromBytes(byte[] buffer, int offset = 0)
		{
			return default;
		}

		public static Color ColorFromBytes(byte[] buffer, int offset = 0)
		{
			return default;
		}

		public static float BytesToFloat(byte[] buffer, ref int offset)
		{
			// Rebuilt from native code (token 0x06000A44, RVA 0x2532FD8)
			var num = System.BitConverter.ToSingle(buffer, offset);
			offset = offset + 4;
			return num;
		}

		public ReadStream(ReadBuffer buffer)
		{
			// Rebuilt from native code (token 0x06000A45, RVA 0x2533398)
			recursionLevelLimit = 64;
			_requiredWireType = global::Normal.Realtime.Serialization.Serialization.WireType.Bounds;
			_buffer = buffer;
		}

		public void DeserializeModel(IStreamReader model, StreamContext context)
		{
			// Rebuilt from native code (token 0x06000A46, RVA 0x25333D8)
			ReadRawModel(model, context);
		}

		internal void FinishProperty()
		{
			// Rebuilt from native code (token 0x06000A47, RVA 0x25335C0)
			_requiredWireType = global::Normal.Realtime.Serialization.Serialization.WireType.Bounds;
		}

		public bool ReadNextPropertyID(out uint propertyID)
		{
			// Rebuilt from native code (token 0x06000A48, RVA 0x2527260)
			global::Normal.Realtime.Serialization.Serialization.WireType wireType = default;
			return ReadNextPropertyID(out propertyID, out wireType);
		}

		public bool ReadNextPropertyID(out uint propertyID, out Serialization.WireType wireType)
		{
			propertyID = default;
			wireType = default;
			return false;
		}

		public void ReadNull()
		{
			// Rebuilt from native code (token 0x06000A4A, RVA 0x253370C)
			if (_requiredWireType != global::Normal.Realtime.Serialization.Serialization.WireType.Null) {
				throw global::Normal.Realtime.Serialization.SerializationException.ReadInvalidType(_requiredWireType, global::Normal.Realtime.Serialization.Serialization.WireType.Null);
			}
			_requiredWireType = global::Normal.Realtime.Serialization.Serialization.WireType.Bounds;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public bool ReadBool()
		{
			// Rebuilt from native code (token 0x06000A4B, RVA 0x2533924)
			return ReadVarint32() != 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public byte ReadByte()
		{
			// Rebuilt from native code (token 0x06000A4C, RVA 0x2533960)
			return (byte)ReadVarint32();
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public sbyte ReadSByte()
		{
			// Rebuilt from native code (token 0x06000A4D, RVA 0x2533970)
			return (sbyte)ReadVarint32();
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public ushort ReadUShort()
		{
			// Rebuilt from native code (token 0x06000A4E, RVA 0x2533980)
			return (ushort)ReadVarint32();
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public short ReadShort()
		{
			// Rebuilt from native code (token 0x06000A4F, RVA 0x2533990)
			return (short)ReadVarint32();
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public uint ReadUInt()
		{
			// Rebuilt from native code (token 0x06000A50, RVA 0x25339A0)
			return ReadVarint32();
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public int ReadInt()
		{
			// Rebuilt from native code (token 0x06000A51, RVA 0x25339A4)
			return (int)ReadVarint32();
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public ulong ReadULong()
		{
			// Rebuilt from native code (token 0x06000A52, RVA 0x25339A8)
			return ReadVarint64();
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public long ReadLong()
		{
			// Rebuilt from native code (token 0x06000A53, RVA 0x25339D0)
			return (long)ReadVarint64();
		}

		public uint ReadVarint32()
		{
			return 0u;
		}

		public ulong ReadVarint64()
		{
			return 0uL;
		}

		public float ReadFloat()
		{
			return 0f;
		}

		public double ReadDouble()
		{
			return 0.0;
		}

		public byte[] ReadBytes()
		{
			// Rebuilt from native code (token 0x06000A58, RVA 0x2533A8C)
			if (_requiredWireType != global::Normal.Realtime.Serialization.Serialization.WireType.LengthDelimited) {
				throw global::Normal.Realtime.Serialization.SerializationException.ReadInvalidType(_requiredWireType, global::Normal.Realtime.Serialization.Serialization.WireType.LengthDelimited);
			}
			_requiredWireType = global::Normal.Realtime.Serialization.Serialization.WireType.Bounds;
			return ReadRawBytes();
		}

		public int ReadBytes(byte[] buffer, int offset, int maxLength)
		{
			// Rebuilt from native code (token 0x06000A59, RVA 0x2533B80)
			if (_requiredWireType != global::Normal.Realtime.Serialization.Serialization.WireType.LengthDelimited) {
				throw global::Normal.Realtime.Serialization.SerializationException.ReadInvalidType(_requiredWireType, global::Normal.Realtime.Serialization.Serialization.WireType.LengthDelimited);
			}
			_requiredWireType = global::Normal.Realtime.Serialization.Serialization.WireType.Bounds;
			return ReadRawBytes(buffer, offset, maxLength);
		}

		public string ReadString()
		{
			// Rebuilt from native code (token 0x06000A5A, RVA 0x2533C68)
			if (_requiredWireType != global::Normal.Realtime.Serialization.Serialization.WireType.LengthDelimited) {
				throw global::Normal.Realtime.Serialization.SerializationException.ReadInvalidType(_requiredWireType, global::Normal.Realtime.Serialization.Serialization.WireType.LengthDelimited);
			}
			_requiredWireType = global::Normal.Realtime.Serialization.Serialization.WireType.Bounds;
			return ReadRawString();
		}

		public void ReadModel(IStreamReader value, StreamContext context, bool didForceWriteFullModel = false)
		{
		}

		public ReadBuffer ReadModelAsReadBuffer()
		{
			return null;
		}

		public uint ReadCollectionTypeID()
		{
			// Rebuilt from native code (token 0x06000A5D, RVA 0x2533E20)
			return _lastCollectionTypeID;
		}

		public void ReadCollection(IStreamReader value, StreamContext context, bool didForceWriteFullModel = false)
		{
		}

		public void SkipProperty()
		{
		}

		private void SkipRawVarint32()
		{
		}

		private void SkipRawVarint64()
		{
		}

		private void SkipRawFloat()
		{
		}

		private void SkipRawDouble()
		{
		}

		private void SkipRawLengthDelimited()
		{
		}

		private void ReadRawPropertyKey(out uint propertyID, out Serialization.WireType wireType)
		{
			propertyID = default;
			wireType = default;
		}

		private byte[] ReadRawBytes()
		{
			return null;
		}

		private int ReadRawBytes(byte[] buffer, int offset, int maxLength)
		{
			return 0;
		}

		private string ReadRawString()
		{
			return null;
		}

		private void ReadRawModel(IStreamReader model, StreamContext context)
		{
		}

		public void StartLengthDelimitedStruct()
		{
			// Rebuilt from native code (token 0x06000A6A, RVA 0x25340D4)
			if (_requiredWireType != global::Normal.Realtime.Serialization.Serialization.WireType.LengthDelimited) {
				throw global::Normal.Realtime.Serialization.SerializationException.ReadInvalidType(_requiredWireType, global::Normal.Realtime.Serialization.Serialization.WireType.LengthDelimited);
			}
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public byte[] ReadStructBytes()
		{
			return null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void ReadStructBytes(ref byte[] buffer)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public bool ReadStructBool()
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public byte ReadStructByte()
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public sbyte ReadStructSByte()
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public short ReadStructShort()
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public ushort ReadStructUShort()
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public int ReadStructInt()
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public uint ReadStructUInt()
		{
			return 0u;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public long ReadStructLong()
		{
			return 0L;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public ulong ReadStructULong()
		{
			return 0uL;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public float ReadStructFloat()
		{
			return 0f;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public double ReadStructDouble()
		{
			return 0.0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public string ReadStructString()
		{
			return null;
		}

		public void FinishLengthDelimitedStruct()
		{
			// Rebuilt from native code (token 0x06000A79, RVA 0x25343E4)
			_requiredWireType = global::Normal.Realtime.Serialization.Serialization.WireType.Bounds;
		}
	}
}
