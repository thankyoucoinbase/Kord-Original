namespace Normal.Realtime.Serialization
{
	public class ShortSerializer : ISerializer<short>, ISerializer
	{
		public int Length(short value)
		{
			// Rebuilt from native code (token 0x06000B3E, RVA 0x253510C)
			return global::Normal.Realtime.Serialization.WriteStream.WriteRawVarint32Length((uint)(short)value);
		}

		public void Write(ref WriteStream stream, short value)
		{
		}

		public void Read(ref ReadStream stream, ref short value)
		{
		}
	}
}
