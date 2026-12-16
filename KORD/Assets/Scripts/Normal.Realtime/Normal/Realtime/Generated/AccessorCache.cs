using System;
using System.Collections.Generic;

namespace Normal.Realtime.Generated
{
	public static class AccessorCache
	{
		private static Dictionary<(Type, string), (Delegate, Delegate)> _cache;

		public static IDictionary<(Type, string), (Delegate, Delegate)> cache
		{
			get
			{
				// Rebuilt from native code (token 0x06000C12, RVA 0x253968C)
				return global::Normal.Realtime.Generated.AccessorCache._cache;
			}
		}

		public static bool TryGet(Type type, string propertyName, out Delegate getter, out Delegate setter)
		{
			getter = null;
			setter = null;
			return false;
		}

		static AccessorCache()
		{
			// Rebuilt from native code (token 0x06000C14, RVA 0x2539810)
			global::Normal.Realtime.Generated.AccessorCache._cache = new Dictionary<ValueTuple<System.Type, string>, ValueTuple<Delegate, Delegate>>();
		}
	}
}
