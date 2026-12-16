namespace Normal.Realtime.Serialization
{
	public class ULongSerializer : ISerializer<ulong>, ISerializer
	{
		public int Length(ulong value)
		{
			// Rebuilt from native code (token 0x06000B4A, RVA 0x2535238)
			return global::Normal.Realtime.Serialization.WriteStream.WriteRawVarint64Length(value);
		}

		public void Write(ref WriteStream stream, ulong value)
		{
		}

		public void Read(ref ReadStream stream, ref ulong value)
		{
		}
	}
}
