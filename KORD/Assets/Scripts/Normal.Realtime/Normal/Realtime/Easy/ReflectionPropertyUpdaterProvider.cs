using System;
using System.Collections.Generic;
using System.Reflection;

namespace Normal.Realtime.Easy
{
	internal class ReflectionPropertyUpdaterProvider
	{
		private readonly Dictionary<MemberInfo, IPropertyUpdater> __propertyUpdaterCache;

		public IPropertyUpdater GetPropertyUpdater(FieldInfo fieldInfo)
		{
			return null;
		}

		public IPropertyUpdater GetPropertyUpdater(PropertyInfo propertyInfo)
		{
			return null;
		}

		private IPropertyUpdater GetOrCreatePropertyUpdater(MemberInfo memberInfo, Type type)
		{
			return null;
		}

		public ReflectionPropertyUpdaterProvider()
		{
			// Rebuilt from native code (token 0x06000912, RVA 0x252A244)
			__propertyUpdaterCache = new Dictionary<MemberInfo, global::Normal.Realtime.Easy.IPropertyUpdater>();
		}
	}
}
