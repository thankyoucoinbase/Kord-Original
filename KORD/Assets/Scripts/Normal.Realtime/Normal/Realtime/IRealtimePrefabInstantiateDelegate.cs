using UnityEngine;

namespace Normal.Realtime
{
	public interface IRealtimePrefabInstantiateDelegate
	{
		GameObject InstantiateRealtimePrefab(GameObject prefab);

		void DestroyRealtimePrefab(GameObject prefabInstance);
	}
}
