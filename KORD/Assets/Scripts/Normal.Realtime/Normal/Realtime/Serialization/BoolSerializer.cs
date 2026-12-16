namespace Normal.Realtime.Serialization
{
	public class BoolSerializer : ISerializer<bool>, ISerializer
	{
		public int Length(bool value)
		{
			// Rebuilt from native code (token 0x06000B2E, RVA 0x2534F74)
			return global::Normal.Realtime.Serialization.WriteStream.WriteRawVarint32Length((uint)(value ? 1 : 0));
		}

		public void Write(ref WriteStream stream, bool value)
		{
		}

		public void Read(ref ReadStream stream, ref bool value)
		{
		}
	}
}
