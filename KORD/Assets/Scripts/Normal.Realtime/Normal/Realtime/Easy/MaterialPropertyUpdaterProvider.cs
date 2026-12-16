using System.Collections.Generic;
using UnityEngine.Rendering;

namespace Normal.Realtime.Easy
{
	internal class MaterialPropertyUpdaterProvider
	{
		private readonly Dictionary<(ShaderPropertyType, int), IPropertyUpdater> __propertyUpdaterCache;

		public IPropertyUpdater GetPropertyUpdater(ShaderPropertyType propertyType, int nameID)
		{
			// Rebuilt from native code (token 0x060008EA, RVA 0x252959C)
			return GetOrCreatePropertyUpdater(propertyType, nameID);
		}

		private IPropertyUpdater GetOrCreatePropertyUpdater(ShaderPropertyType propertyType, int nameID)
		{
			return null;
		}

		private static IPropertyUpdater CreateUpdater(ShaderPropertyType propertyType, int nameID)
		{
			return null;
		}

		public MaterialPropertyUpdaterProvider()
		{
			// Rebuilt from native code (token 0x060008ED, RVA 0x2529818)
			__propertyUpdaterCache = new Dictionary<System.ValueTuple<ShaderPropertyType, int>, global::Normal.Realtime.Easy.IPropertyUpdater>();
		}
	}
}
