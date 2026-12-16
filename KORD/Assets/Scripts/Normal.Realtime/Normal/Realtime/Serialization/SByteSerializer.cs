namespace Normal.Realtime.Serialization
{
	public class SByteSerializer : ISerializer<sbyte>, ISerializer
	{
		public int Length(sbyte value)
		{
			// Rebuilt from native code (token 0x06000B36, RVA 0x2535044)
			return global::Normal.Realtime.Serialization.WriteStream.WriteRawVarint32Length((uint)(sbyte)value);
		}

		public void Write(ref WriteStream stream, sbyte value)
		{
		}

		public void Read(ref ReadStream stream, ref sbyte value)
		{
		}
	}
}
