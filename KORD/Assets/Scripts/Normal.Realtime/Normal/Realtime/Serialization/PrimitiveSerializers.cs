namespace Normal.Realtime.Serialization
{
	public static class PrimitiveSerializers
	{
		public static void Register()
		{
			// Rebuilt from native code (token 0x06000B2D, RVA 0x2534DD8)
			global::Normal.Realtime.Serialization.SerializerResolver.Register<bool, global::Normal.Realtime.Serialization.BoolSerializer>();
			global::Normal.Realtime.Serialization.SerializerResolver.Register<byte, global::Normal.Realtime.Serialization.ByteSerializer>();
			global::Normal.Realtime.Serialization.SerializerResolver.Register<sbyte, global::Normal.Realtime.Serialization.SByteSerializer>();
			global::Normal.Realtime.Serialization.SerializerResolver.Register<ushort, global::Normal.Realtime.Serialization.UShortSerializer>();
			global::Normal.Realtime.Serialization.SerializerResolver.Register<short, global::Normal.Realtime.Serialization.ShortSerializer>();
			global::Normal.Realtime.Serialization.SerializerResolver.Register<uint, global::Normal.Realtime.Serialization.UIntSerializer>();
			global::Normal.Realtime.Serialization.SerializerResolver.Register<int, global::Normal.Realtime.Serialization.IntSerializer>();
			global::Normal.Realtime.Serialization.SerializerResolver.Register<ulong, global::Normal.Realtime.Serialization.ULongSerializer>();
			global::Normal.Realtime.Serialization.SerializerResolver.Register<long, global::Normal.Realtime.Serialization.LongSerializer>();
			global::Normal.Realtime.Serialization.SerializerResolver.Register<float, global::Normal.Realtime.Serialization.FloatSerializer>();
			global::Normal.Realtime.Serialization.SerializerResolver.Register<double, global::Normal.Realtime.Serialization.DoubleSerializer>();
		}
	}
}
