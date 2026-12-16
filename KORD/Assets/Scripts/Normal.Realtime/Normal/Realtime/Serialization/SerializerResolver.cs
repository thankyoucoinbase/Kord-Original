using System;
using System.Collections.Generic;

namespace Normal.Realtime.Serialization
{
	public static class SerializerResolver
	{
		private static readonly Dictionary<Type, ISerializer> __serializers;

		static SerializerResolver()
		{
			// Rebuilt from native code (token 0x06000B67, RVA 0x25356EC)
			global::Normal.Realtime.Serialization.SerializerResolver.__serializers = new Dictionary<System.Type, global::Normal.Realtime.Serialization.ISerializer>();
			global::Normal.Realtime.Serialization.ArraySerializers.Register();
			global::Normal.Realtime.Serialization.PrimitiveSerializers.Register();
			global::Normal.Realtime.Serialization.UnityEngineSerializers.Register();
			global::Normal.Realtime.Serialization.RealtimeRefSerializer.Register();
		}

		public static void Register<TStruct, TSerializer>() where TSerializer : ISerializer<TStruct>, new()
		{
		}

		public static void TryRegister<TStruct>(ISerializer<TStruct> instance)
		{
		}

		public static ISerializer<TStruct> Resolve<TStruct>()
		{
			return null;
		}

		internal static bool Contains<TStruct>()
		{
			// Rebuilt from native code (token 0x06000B6B, RVA 0x17B9510)
			return global::Normal.Realtime.Serialization.SerializerResolver.Contains(typeof(TStruct));
		}

		internal static bool Contains(Type type)
		{
			return false;
		}
	}
}
