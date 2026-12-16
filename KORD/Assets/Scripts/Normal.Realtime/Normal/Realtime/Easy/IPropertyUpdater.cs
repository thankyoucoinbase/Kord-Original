using System;

namespace Normal.Realtime.Easy
{
	internal interface IPropertyUpdater
	{
		Type type { get; }

		void CopyValue(IProperty from, object to);

		void CopyValue(object from, IProperty to, out bool changed);

		object GetValue(object from);

		void SetValue(object to, object value);
	}
	internal interface IPropertyUpdater<TValue> : IPropertyUpdater
	{
		new TValue GetValue(object from);

		void SetValue(object to, TValue value);
	}
}
