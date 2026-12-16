namespace Normal.Realtime.Serialization
{
	internal class RealtimeRefSerializer : ISerializer<RealtimeRefData>, ISerializer
	{
		internal static void Register()
		{
			// Rebuilt from native code (token 0x06000B61, RVA 0x25353C4)
			global::Normal.Realtime.Serialization.SerializerResolver.Register<global::Normal.Realtime.RealtimeRefData, global::Normal.Realtime.Serialization.RealtimeRefSerializer>();
		}

		public int Length(RealtimeRefData value)
		{
			// Rebuilt from native code (token 0x06000B62, RVA 0x2535428)
			var propertiesLength = GetPropertiesLength(value);
			return global::Normal.Realtime.Serialization.WriteStream.WriteRawVarint32Length((uint)propertiesLength) + propertiesLength;
		}

		public void Write(ref WriteStream stream, RealtimeRefData value)
		{
		}

		public void Read(ref ReadStream stream, ref RealtimeRefData value)
		{
		}

		private int GetPropertiesLength(RealtimeRefData value)
		{
			return 0;
		}
	}
}
