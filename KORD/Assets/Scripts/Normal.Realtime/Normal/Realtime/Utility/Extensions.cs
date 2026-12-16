using System.Collections.Generic;

namespace Normal.Realtime.Utility
{
	public static class Extensions
	{
		public static void Deconstruct<TKey, TValue>(this KeyValuePair<TKey, TValue> source, out TKey key, out TValue value)
		{
			key = default;
			value = default;
		}
	}
}
