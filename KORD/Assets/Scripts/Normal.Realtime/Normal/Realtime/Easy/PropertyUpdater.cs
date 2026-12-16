using System;
using System.Collections.Generic;

namespace Normal.Realtime.Easy
{
	internal abstract class PropertyUpdater<TValue> : IPropertyUpdater<TValue>, IPropertyUpdater
	{
		private readonly IEqualityComparer<TValue> _comparer;

		public Type type => null;

		public void CopyValue(object from, IProperty to, out bool changed)
		{
			changed = default;
		}

		public void CopyValue(IProperty from, object to)
		{
		}

		object IPropertyUpdater.GetValue(object from)
		{
			return null;
		}

		void IPropertyUpdater.SetValue(object to, object value)
		{
		}

		public abstract TValue GetValue(object from);

		public abstract void SetValue(object to, TValue value);
	}
}
