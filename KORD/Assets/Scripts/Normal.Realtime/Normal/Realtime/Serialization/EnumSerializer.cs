using System;

namespace Normal.Realtime.Serialization
{
	public class EnumSerializer<T> : ISerializer<T>, ISerializer where T : struct, Enum
	{
		private static uint IntoUInt(T value)
		{
			return 0u;
		}

		private static T IntoEnum(uint value)
		{
			return default;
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
	}
}
