namespace Normal.Realtime.Serialization
{
	public class ByteSerializer : ISerializer<byte>, ISerializer
	{
		public int Length(byte value)
		{
			// Rebuilt from native code (token 0x06000B32, RVA 0x2534FE0)
			return global::Normal.Realtime.Serialization.WriteStream.WriteRawVarint32Length((uint)(value & 0xFF));
		}

		public void Write(ref WriteStream stream, byte value)
		{
		}

		public void Read(ref ReadStream stream, ref byte value)
		{
		}
	}
}
