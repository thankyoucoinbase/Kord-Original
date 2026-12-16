namespace Normal.Realtime.Serialization
{
	public class IntSerializer : ISerializer<int>, ISerializer
	{
		public int Length(int value)
		{
			// Rebuilt from native code (token 0x06000B46, RVA 0x25351D4)
			return global::Normal.Realtime.Serialization.WriteStream.WriteRawVarint32Length((uint)value);
		}

		public void Write(ref WriteStream stream, int value)
		{
		}

		public void Read(ref ReadStream stream, ref int value)
		{
		}
	}
}
