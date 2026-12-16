using System;
using System.Collections.Generic;

namespace Normal.Realtime.Serialization
{
	public class LocalChangeCache<T>
	{
		private struct InflightUpdate
		{
			public readonly uint updateID;

			public readonly T update;

			public InflightUpdate(uint updateID, T update)
			{
				// Rebuilt from native code (token 0x060009FA, RVA 0x1C08B4C)
				this.updateID = updateID;
				this.update = update;
			}
		}

		private Queue<InflightUpdate> _inflightUpdates;

		private T _localCache;

		private Func<T> _initializeLocalCache;

		public T localCache => default;

		public LocalChangeCache()
		{
		}

		public LocalChangeCache(Func<T> initializeLocalCache)
		{
		}

		private void ResetLocalCache()
		{
		}

		public T PushLocalCacheToInflight(uint updateID)
		{
			return default;
		}

		public T RemoveUpdateFromInflight(uint updateID)
		{
			return default;
		}

		public void Clear()
		{
		}

		public void UpdateLocalCache(Func<T, T> lambda)
		{
		}

		public bool LookForValueInCache<TValue>(Func<T, bool> checkIfValueSet, Func<T, TValue> getValue, ref TValue value, bool inflightOnly = false)
		{
			return false;
		}

		public TValue LookForValueInCache<TValue>(TValue defaultValue, Func<T, bool> checkIfValueSet, Func<T, TValue> getValue)
		{
			return default;
		}

		public bool ValueExistsInCache(Func<T, bool> checkIfValueSet, bool inflightOnly = false)
		{
			return false;
		}

		public void IterateThroughCacheOldestFirst(Func<T, bool> operateOnEntry, bool inflightOnly = false)
		{
		}

		public void IterateThroughCacheNewestFirst(Func<T, bool> operateOnEntry, bool inflightOnly = false)
		{
		}

		private bool RetrieveValueFromCacheEntry<TValue>(T entry, Func<T, bool> checkIfValueSet, Func<T, TValue> getValue, ref TValue foundValue)
		{
			return false;
		}
	}
}
