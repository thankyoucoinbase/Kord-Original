using System;
using System.Reflection;

namespace Normal.Realtime.Easy
{
	internal class ReflectionPropertyUpdater<TValue> : PropertyUpdater<TValue>
	{
		private readonly Func<object, TValue> _getter;

		private readonly Action<object, TValue> _setter;

		public Func<object, TValue> getter => null;

		public Action<object, TValue> setter => null;

		public ReflectionPropertyUpdater(MemberInfo member)
		{
		}

		public override TValue GetValue(object from)
		{
			return default;
		}

		public override void SetValue(object to, TValue value)
		{
		}
	}
}
