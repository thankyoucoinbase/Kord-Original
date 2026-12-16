namespace Normal.Realtime.Serialization
{
	public class LongSerializer : ISerializer<long>, ISerializer
	{
		public int Length(long value)
		{
			// Rebuilt from native code (token 0x06000B4E, RVA 0x253529C)
			return global::Normal.Realtime.Serialization.WriteStream.WriteRawVarint64Length((ulong)value);
		}

		public void Write(ref WriteStream stream, long value)
		{
		}

		public void Read(ref ReadStream stream, ref long value)
		{
		}
	}
}
