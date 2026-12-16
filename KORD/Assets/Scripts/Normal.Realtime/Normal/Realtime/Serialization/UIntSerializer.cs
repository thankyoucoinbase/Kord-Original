namespace Normal.Realtime.Serialization
{
	public class UIntSerializer : ISerializer<uint>, ISerializer
	{
		public int Length(uint value)
		{
			// Rebuilt from native code (token 0x06000B42, RVA 0x2535170)
			return global::Normal.Realtime.Serialization.WriteStream.WriteRawVarint32Length(value);
		}

		public void Write(ref WriteStream stream, uint value)
		{
		}

		public void Read(ref ReadStream stream, ref uint value)
		{
		}
	}
}
