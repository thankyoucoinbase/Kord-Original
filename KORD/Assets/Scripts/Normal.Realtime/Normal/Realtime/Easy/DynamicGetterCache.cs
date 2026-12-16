using System;
using System.Collections.Generic;
using System.Reflection;

namespace Normal.Realtime.Easy
{
	internal static class DynamicGetterCache<T>
	{
		private static readonly Dictionary<MemberInfo, Func<object, T>> __cache;

		public static Func<object, T> GetGetter(MemberInfo member)
		{
			return null;
		}
	}
}
