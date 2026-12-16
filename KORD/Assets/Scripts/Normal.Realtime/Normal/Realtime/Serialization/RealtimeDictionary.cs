using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Normal.Realtime.Serialization
{
	public class RealtimeDictionary<TValue> : RealtimeModel, ICollection, IStreamWriter, IStreamReader, IEnumerable<KeyValuePair<uint, TValue>>, IEnumerable where TValue : RealtimeModel, new()
	{
		public delegate void ModelAdded(RealtimeDictionary<TValue> dictionary, uint key, TValue model, bool remote);

		public delegate void ModelReplaced(RealtimeDictionary<TValue> dictionary, uint key, TValue oldModel, TValue newModel, bool remote);

		public delegate void ModelRemoved(RealtimeDictionary<TValue> dictionary, uint key, TValue model, bool remote);

		private enum Properties : uint
		{
			DictionaryUpdate = 268435455u
		}

		private class DictionaryUpdate : IModel, IStreamWriter, IStreamReader
		{
			public class Update : IModel, IStreamWriter, IStreamReader
			{
				public enum Operation : uint
				{
					Add = 0u,
					Remove = 1u
				}

				private readonly RealtimeDictionary<TValue> _collection;

				public bool createdByServer;

				public Operation operation;

				public uint key;

				public TValue value;

				public Update(RealtimeDictionary<TValue> collection, bool createdByServer)
				{
					// Rebuilt from native code (token 0x06000AD0, RVA 0x2053854)
					_collection = collection;
					this.createdByServer = createdByServer;
				}

				public Update(RealtimeDictionary<TValue> collection, Operation operation, uint key, TValue value)
				{
				}

				public int WriteLength(StreamContext context)
				{
					return 0;
				}

				public void Write(WriteStream stream, StreamContext context)
				{
				}

				public void Read(ReadStream stream, StreamContext context)
				{
				}
			}

			private readonly RealtimeDictionary<TValue> _collection;

			private List<Update> _updates;

			public List<Update> updates => null;

			public bool hasUpdates => false;

			public DictionaryUpdate(RealtimeDictionary<TValue> collection)
			{
			}

			public void AddValueToDictionary(uint key, TValue value)
			{
			}

			public void RemoveValueFromDictionary(uint key)
			{
			}

			public bool ReplaceAddOperationWithRemoveIfExists(uint key, ref TValue foundValue)
			{
				return false;
			}

			public bool ReplaceRemoveOperationWithAddIfExists(uint key, TValue value)
			{
				return false;
			}

			public bool UpdateAddsOrRemovesKey(uint key)
			{
				return false;
			}

			public bool UpdateAddsOrRemovesKey(uint key, ref TValue value, ref bool updateWasSetToAddKey)
			{
				return false;
			}

			public int WriteLength(StreamContext context)
			{
				return 0;
			}

			public void Write(WriteStream stream, StreamContext context)
			{
			}

			public void Read(ReadStream stream, StreamContext context)
			{
			}
		}

		private Dictionary<uint, TValue> _storage;

		private LocalChangeCache<DictionaryUpdate> _cache;

		private Dictionary<uint, TValue> _local;

		private bool _localNeedsRebuild;

		public TValue this[uint key]
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public int Count => 0;

		public event ModelAdded modelAdded;

		public event ModelReplaced modelReplaced;

		public event ModelRemoved modelRemoved;

		private void SafeDispatchModelAdded(uint key, TValue model, bool remote)
		{
		}

		private void SafeDispatchModelReplaced(uint key, TValue oldModel, TValue newModel, bool remote)
		{
		}

		private void SafeDispatchModelRemoved(uint key, TValue model, bool remote)
		{
		}

		public void Add(uint key, TValue value)
		{
		}

		private void Insert(uint key, TValue value, bool add)
		{
		}

		public bool Remove(uint key)
		{
			return false;
		}

		public IEnumerator<KeyValuePair<uint, TValue>> GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		public bool TryGetValue(uint key, out TValue value)
		{
			value = null;
			return false;
		}

		public bool ContainsKey(uint key)
		{
			return false;
		}

		[Obsolete("Use ContainsValue instead.")]
		public bool Contains(TValue value)
		{
			return false;
		}

		public bool ContainsValue(TValue value)
		{
			return false;
		}

		protected override int WriteLength(StreamContext context)
		{
			return 0;
		}

		protected override void Write(WriteStream stream, StreamContext context)
		{
		}

		protected override void Read(ReadStream stream, StreamContext context)
		{
		}

		internal override void SetRoom(Room room)
		{
		}

		private void RebuildLocalCollectionIfNeeded()
		{
		}

		public uint GetCollectionTypeID()
		{
			return 0u;
		}
	}
}
