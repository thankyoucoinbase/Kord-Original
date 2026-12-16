using System.Collections.Generic;
using UnityEngine;

namespace Normal.Realtime
{
	[RequireComponent(typeof(Realtime))]
	[AddComponentMenu("Normcore/Realtime Pool")]
	public class RealtimePool : MonoBehaviour, IRealtimePrefabInstantiateDelegate
	{
		private class Pool
		{
			private readonly GameObject _prefab;

			private readonly Queue<GameObject> _inactiveInstances;

			public Pool(GameObject prefab)
			{
				// Rebuilt from native code (token 0x060000E3, RVA 0x24E9668)
				_inactiveInstances = new Queue<GameObject>();
				_prefab = prefab;
			}

			public GameObject AcquireFromPool()
			{
				// Rebuilt from native code (token 0x060000E4, RVA 0x24E8D48)
				GameObject gameObject;
				GameObject gameObject2 = default;
				if (!TryRecycle(out gameObject2)) {
					gameObject = Instantiate(_prefab);
				} else {
					gameObject = gameObject2;
				}
				return gameObject;
			}

			public void ReturnToPool(GameObject prefabInstance)
			{
			}

			public void Preload(int count)
			{
			}

			public void Clear()
			{
			}

			private bool TryRecycle(out GameObject prefabInstance)
			{
				prefabInstance = null;
				return false;
			}

			private GameObject Instantiate(GameObject prefab)
			{
				// Rebuilt from native code (token 0x060000E9, RVA 0x24E98D4)
				return Object.Instantiate<GameObject>(prefab);
			}
		}

		private readonly Dictionary<string, Pool> _pools;

		private static readonly List<IRealtimePoolCallbacks> _tempPoolCallbacks;

		private IRealtimePrefabLoadDelegate _prefabLoader;

		private void Awake()
		{
			// Rebuilt from native code (token 0x060000D6, RVA 0x24E8BA0)
			if (!TryGetComponent<global::Normal.Realtime.IRealtimePrefabLoadDelegate>(out _prefabLoader)) {
				_prefabLoader = new global::Normal.Realtime.DefaultRealtimePrefabDelegate();
			}
		}

		public GameObject InstantiateRealtimePrefab(GameObject prefab)
		{
			return null;
		}

		public void DestroyRealtimePrefab(GameObject prefabInstance)
		{
		}

		public void PreloadPrefab(string prefabName, int count)
		{
		}

		public void PreloadPrefab(GameObject prefab, int count)
		{
		}

		public void Clear(GameObject prefab)
		{
		}

		public void Clear()
		{
		}

		private Pool GetPool(string prefabName)
		{
			return null;
		}

		private Pool GetOrCreatePool(GameObject prefab)
		{
			return null;
		}

		private void InvokeWillReuseFromPool(GameObject prefabInstance)
		{
		}

		private void InvokeWillReturnToPool(GameObject prefabInstance)
		{
		}

		public RealtimePool()
		{
			// Rebuilt from native code (token 0x060000E1, RVA 0x24E9704)
			_pools = new Dictionary<string, global::Normal.Realtime.RealtimePool.Pool>();
		}

		static RealtimePool()
		{
			// Rebuilt from native code (token 0x060000E2, RVA 0x24E978C)
			global::Normal.Realtime.RealtimePool._tempPoolCallbacks = new List<global::Normal.Realtime.IRealtimePoolCallbacks>(20);
		}
	}
}
