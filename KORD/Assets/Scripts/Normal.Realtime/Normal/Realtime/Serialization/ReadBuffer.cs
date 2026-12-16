namespace Normal.Realtime.Serialization
{
	public class ReadBuffer
	{
		private byte[] _buffer;

		private int _position;

		public int bytesRead
		{
			get
			{
				// Rebuilt from native code (token 0x06000A2A, RVA 0x2532644)
				return _position;
			}
		}

		public ReadBuffer(byte[] buffer)
		{
			// Rebuilt from native code (token 0x06000A2B, RVA 0x253264C)
			_buffer = buffer;
			_position = 0;
		}

		private ReadBuffer(byte[] buffer, int position)
		{
			// Rebuilt from native code (token 0x06000A2C, RVA 0x2532684)
			_buffer = buffer;
			_position = position;
		}

		public void SetBuffer(byte[] buffer)
		{
			// Rebuilt from native code (token 0x06000A2D, RVA 0x25326C0)
			_buffer = buffer;
			_position = 0;
		}

		public void Reset()
		{
			// Rebuilt from native code (token 0x06000A2E, RVA 0x252FBCC)
			_position = 0;
		}

		public byte ReadByte()
		{
			return 0;
		}

		public void ReadBytes(byte[] buffer, int offset, int length)
		{
		}

		public uint ReadVarint32()
		{
			// Rebuilt from native code (token 0x06000A31, RVA 0x252FBD4)
			int num;
			byte num2;
			var local = 0;
			var local2 = 0;
			while (true) {
				num2 = ReadByte();
				if ((num2 & (1L << 7)) == 0) {
					num = ((num2 & 0x7F) << local2) | local;
					return (uint)num;
				}
				if (local2 + 7 != 35) {
					local = ((num2 & 0x7F) << local2) | local;
					local2 += 7;
					continue;
				}
				break;
			}
			var local3 = ((num2 & 0x7F) << local2) | local;
			var local4 = 5;
			while (true) {
				if ((ReadByte() & (1L << 7)) == 0) {
					num = local3;
					return (uint)num;
				}
				if (local4 != 1) {
					local4--;
					continue;
				}
				break;
			}
			throw global::Normal.Realtime.Serialization.SerializationException.InvalidVarint();
		}

		public ulong ReadVarint64()
		{
			// Rebuilt from native code (token 0x06000A32, RVA 0x2532860)
			var local = 0;
			var local2 = 0;
			while (true) {
				var num = ReadByte();
				if ((num & (1L << 7)) == 0) {
					return (ulong)(((num & 0x7F) << local2) | local);
				}
				if (local2 + 7 != 70) {
					local = ((num & 0x7F) << local2) | local;
					local2 += 7;
					continue;
				}
				break;
			}
			throw global::Normal.Realtime.Serialization.SerializationException.InvalidVarint();
		}

		public void SkipVarint32()
		{
			// Rebuilt from native code (token 0x06000A33, RVA 0x25328C8)
			var local = 5;
			while (true) {
				if ((ReadByte() & (1L << 7)) == 0) return;
				if (local != 1) {
					local--;
					continue;
				}
				break;
			}
			var local2 = 5;
			while (true) {
				if ((ReadByte() & (1L << 7)) == 0) return;
				if (local2 != 1) {
					local2--;
					continue;
				}
				break;
			}
			throw global::Normal.Realtime.Serialization.SerializationException.InvalidVarint();
		}

		public void SkipVarint64()
		{
			// Rebuilt from native code (token 0x06000A34, RVA 0x2532930)
			var local = 10;
			while (true) {
				if ((ReadByte() & (1L << 7)) == 0) return;
				if (local != 1) {
					local--;
					continue;
				}
				break;
			}
			throw global::Normal.Realtime.Serialization.SerializationException.InvalidVarint();
		}

		private uint ReadFixed32()
		{
			return 0u;
		}

		private ulong ReadFixed64()
		{
			return 0uL;
		}

		public float ReadFloat()
		{
			// Rebuilt from native code (token 0x06000A37, RVA 0x2530A90)
			return System.BitConverter.Int32BitsToSingle((int)ReadFixed32());
		}

		public double ReadDouble()
		{
			// Rebuilt from native code (token 0x06000A38, RVA 0x2530AA4)
			return System.BitConverter.Int64BitsToDouble((long)ReadFixed64());
		}

		public void SkipFloat()
		{
		}

		public void SkipDouble()
		{
		}

		public string ReadString(int lengthInBytes)
		{
			return null;
		}

		public void SkipBytes(int length)
		{
		}

		public ReadBuffer Copy()
		{
			return null;
		}

		public override string ToString()
		{
			return null;
		}
	}
}
