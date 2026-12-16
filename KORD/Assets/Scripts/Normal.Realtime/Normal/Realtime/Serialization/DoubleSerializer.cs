namespace Normal.Realtime.Serialization
{
	public class DoubleSerializer : ISerializer<double>, ISerializer
	{
		public int Length(double value)
		{
			// Rebuilt from native code (token 0x06000B56, RVA 0x2535360)
			return 8;
		}

		public void Write(ref WriteStream stream, double value)
		{
		}

		public void Read(ref ReadStream stream, ref double value)
		{
		}
	}
}
