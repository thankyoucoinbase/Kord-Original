using UnityEngine;

namespace Normal.Realtime
{
	public class DefaultRealtimePrefabDelegate : IRealtimePrefabLoadDelegate, IRealtimePrefabInstantiateDelegate
	{
		public GameObject LoadRealtimePrefab(RealtimePrefabMetadata prefabMetadata)
		{
			return null;
		}

		public GameObject InstantiateRealtimePrefab(GameObject prefab)
		{
			// Rebuilt from native code (token 0x06000386, RVA 0x24EEE98)
			return Object.Instantiate<GameObject>(prefab);
		}

		public void DestroyRealtimePrefab(GameObject prefabInstance)
		{
			// Rebuilt from native code (token 0x06000387, RVA 0x24EEF04)
			Object.Destroy(prefabInstance);
		}
	}
}
