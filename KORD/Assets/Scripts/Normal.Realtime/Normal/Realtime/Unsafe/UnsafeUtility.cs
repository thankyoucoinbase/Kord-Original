using System;

namespace Normal.Realtime.Unsafe
{
	internal static class UnsafeUtility
	{
		public static int EnumToInt<T>(T value) where T : struct, Enum
		{
			return 0;
		}

		public static T IntToEnum<T>(int value) where T : struct, Enum
		{
			return default;
		}
	}
}
