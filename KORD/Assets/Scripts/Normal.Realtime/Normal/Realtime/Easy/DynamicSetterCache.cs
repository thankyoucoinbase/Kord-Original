using System;
using System.Collections.Generic;
using System.Reflection;

namespace Normal.Realtime.Easy
{
	internal static class DynamicSetterCache<T>
	{
		private static readonly Dictionary<MemberInfo, Action<object, T>> __cache;

		public static Action<object, T> GetSetter(MemberInfo member)
		{
			return null;
		}
	}
}
