namespace Normal.Realtime.Serialization
{
	public class UShortSerializer : ISerializer<ushort>, ISerializer
	{
		public int Length(ushort value)
		{
			// Rebuilt from native code (token 0x06000B3A, RVA 0x25350A8)
			return global::Normal.Realtime.Serialization.WriteStream.WriteRawVarint32Length((uint)(value & 0xFFFF));
		}

		public void Write(ref WriteStream stream, ushort value)
		{
		}

		public void Read(ref ReadStream stream, ref ushort value)
		{
		}
	}
}
