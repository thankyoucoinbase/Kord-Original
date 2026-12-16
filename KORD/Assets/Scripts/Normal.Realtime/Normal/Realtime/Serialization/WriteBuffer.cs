namespace Normal.Realtime.Serialization
{
	public class WriteBuffer
	{
		private byte[] _buffer;

		private int _position;

		public int bytesWritten
		{
			get
			{
				// Rebuilt from native code (token 0x06000B95, RVA 0x2536C84)
				return _position;
			}
		}

		public WriteBuffer() : this(0x100)
		{
			// Rebuilt from native code (token 0x06000B96, RVA 0x2536C8C)

		}

		public WriteBuffer(int capacity)
		{
			// Rebuilt from native code (token 0x06000B97, RVA 0x2536C94)
			_buffer = new byte[capacity];
			_position = 0;
		}

		public byte[] GetBuffer()
		{
			// Rebuilt from native code (token 0x06000B98, RVA 0x2536D0C)
			return _buffer;
		}

		public void Reset()
		{
			// Rebuilt from native code (token 0x06000B99, RVA 0x2536D14)
			_position = 0;
		}

		public void WriteByte(byte value)
		{
		}

		public void WriteBytes(byte[] value)
		{
		}

		public void WriteBytes(byte[] value, int offset, int length)
		{
		}

		public void WriteVarint32(uint value)
		{
			// Rebuilt from native code (token 0x06000B9D, RVA 0x25370FC)
			uint num;
			if ((ulong)value < (ulong)0x80) {
				num = value;
			} else {
				var num2 = value;
				var num3 = value;
				while (true) {
					WriteByte((byte)(num3 | 0xFFFFFF80));
					if ((num2 >> 14) != 0) {
						num3 = num2 >> 7;
						num2 = num2 >> 7;
						continue;
					}
					break;
				}
				num = num2 >> 7;
			}
			WriteByte((byte)num);
		}

		public void WriteVarint64(ulong value)
		{
			// Rebuilt from native code (token 0x06000B9E, RVA 0x253714C)
			ulong num;
			if ((ulong)value < (ulong)0x80) {
				num = value;
			} else {
				var num2 = value;
				var num3 = (uint)value;
				while (true) {
					WriteByte((byte)(num3 | 0xFFFFFF80));
					if ((num2 >> 14) != 0) {
						num3 = (uint)(num2 >> 7);
						num2 = num2 >> 7;
						continue;
					}
					break;
				}
				num = (uint)(num2 >> 7);
			}
			WriteByte((byte)((uint)num));
		}

		private void WriteFixed32(uint value)
		{
		}

		private void WriteFixed64(ulong value)
		{
		}

		public void WriteFloat(float value)
		{
			// Rebuilt from native code (token 0x06000BA1, RVA 0x25373DC)
			WriteFixed32((uint)System.BitConverter.SingleToInt32Bits(value));
		}

		public void WriteDouble(double value)
		{
			// Rebuilt from native code (token 0x06000BA2, RVA 0x25373E4)
			WriteFixed64((ulong)System.BitConverter.DoubleToInt64Bits(value));
		}

		public void WriteString(string value)
		{
		}

		public void WriteString(string value, int lengthInBytes)
		{
		}

		private void ResizeIfNeeded(int extraSpaceNeeded)
		{
		}
	}
}
