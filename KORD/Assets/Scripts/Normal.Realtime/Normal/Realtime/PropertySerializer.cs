using Normal.Realtime.Serialization;

namespace Normal.Realtime
{
	public readonly struct PropertySerializer<T> : ISerializer<T>, ISerializer
	{
		public readonly ISerializer<T> serializer;

		public readonly PropertyHeader header;

		public PropertySerializer(uint propertyID)
		{
			serializer = null;
			header = default;
		}

		public int Length(T value)
		{
			return 0;
		}

		public void Write(ref WriteStream stream, T value)
		{
		}

		public void Read(ref ReadStream stream, ref T value)
		{
		}

		private static Normal.Realtime.Serialization.Serialization.WireType FindWireType(ISerializer serializer)
		{
			return Normal.Realtime.Serialization.Serialization.WireType.Null;
		}

		private static Normal.Realtime.Serialization.Serialization.WireType GetCustomWireType(ISerializer serializer)
		{
			return Normal.Realtime.Serialization.Serialization.WireType.Null;
		}
	}
}
