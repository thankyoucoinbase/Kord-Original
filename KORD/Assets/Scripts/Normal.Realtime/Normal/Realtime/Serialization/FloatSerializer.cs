namespace Normal.Realtime.Serialization
{
	public class FloatSerializer : ISerializer<float>, ISerializer
	{
		public int Length(float value)
		{
			// Rebuilt from native code (token 0x06000B52, RVA 0x2535300)
			return 4;
		}

		public void Write(ref WriteStream stream, float value)
		{
		}

		public void Read(ref ReadStream stream, ref float value)
		{
		}
	}
}
