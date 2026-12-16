using System.Runtime.InteropServices;

namespace Normal.Realtime.Serialization
{
	public static class ArraySerializers
	{
		[StructLayout((LayoutKind)0, Size = 1)]
		public readonly struct StringSerializer : ISerializer<string>, ISerializer
		{
			public int Length(string value)
			{
				// Rebuilt from native code (token 0x06000B24, RVA 0x2534C54)
				return global::Normal.Realtime.Serialization.WriteStream.LengthString(value);
			}

			public void Write(ref WriteStream stream, string value)
			{
			}

			public void Read(ref ReadStream stream, ref string value)
			{
			}
		}

		[StructLayout((LayoutKind)0, Size = 1)]
		public readonly struct ByteArraySerializer : ISerializer<byte[]>, ISerializer
		{
			public int Length(byte[] value)
			{
				return 0;
			}

			public void Write(ref WriteStream stream, byte[] value)
			{
			}

			public void Read(ref ReadStream stream, ref byte[] bytes)
			{
			}
		}

		public static void Register()
		{
			// Rebuilt from native code (token 0x06000B23, RVA 0x2534BD4)
			global::Normal.Realtime.Serialization.SerializerResolver.Register<byte[], global::Normal.Realtime.Serialization.ArraySerializers.ByteArraySerializer>();
			global::Normal.Realtime.Serialization.SerializerResolver.Register<string, global::Normal.Realtime.Serialization.ArraySerializers.StringSerializer>();
		}
	}
}
