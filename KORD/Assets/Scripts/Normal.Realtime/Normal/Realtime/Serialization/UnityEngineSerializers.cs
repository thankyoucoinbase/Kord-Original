namespace Normal.Realtime.Serialization
{
	public static class UnityEngineSerializers
	{
		public static void Register()
		{
			// Rebuilt from native code (token 0x06000B6D, RVA 0x2535794)
			global::Normal.Realtime.Serialization.SerializerResolver.Register<UnityEngine.Vector2, global::Normal.Realtime.Serialization.Vector2Serializer>();
			global::Normal.Realtime.Serialization.SerializerResolver.Register<UnityEngine.Vector3, global::Normal.Realtime.Serialization.Vector3Serializer>();
			global::Normal.Realtime.Serialization.SerializerResolver.Register<UnityEngine.Vector4, global::Normal.Realtime.Serialization.Vector4Serializer>();
			global::Normal.Realtime.Serialization.SerializerResolver.Register<UnityEngine.Quaternion, global::Normal.Realtime.Serialization.QuaternionSerializer>();
			global::Normal.Realtime.Serialization.SerializerResolver.Register<UnityEngine.Color, global::Normal.Realtime.Serialization.ColorSerializer>();
		}
	}
}
