using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Normal.Realtime.Serialization
{
	public class RealtimeSet<TValue> : RealtimeModel, ICollection, IStreamWriter, IStreamReader, IEnumerable<TValue>, IEnumerable where TValue : RealtimeModel, new()
	{
		public delegate void ModelAdded(RealtimeSet<TValue> set, TValue model, bool remote);

		public delegate void ModelRemoved(RealtimeSet<TValue> set, TValue model, bool remote);

		private enum Properties : uint
		{
			SetUpdate = 268435455u
		}

		private class SetUpdate : IModel, IStreamWriter, IStreamReader
		{
			public class Update : IModel, IStreamWriter, IStreamReader
			{
				public enum Operation : uint
				{
					Add = 0u,
					Remove = 1u
				}

				private readonly RealtimeSet<TValue> _collection;

				public bool createdByServer;

				public Operation operation;

				public uint key;

				public TValue value;

				public bool shouldRemoveUpdateOnceConfirmed;

				public Update(RealtimeSet<TValue> collection, bool createdByServer)
				{
					// Rebuilt from native code (token 0x06000B06, RVA 0x2053BA0)
					_collection = collection;
					this.createdByServer = createdByServer;
				}

				public Update(RealtimeSet<TValue> collection, Operation operation, uint key, TValue value)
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

			private readonly RealtimeSet<TValue> _collection;

			private List<Update> _updates;

			public List<Update> updates
			{
				get
				{
					// Rebuilt from native code (token 0x06000AF9, RVA 0x1F6C5A0)
					return _updates;
				}
			}

			public bool hasUpdates => false;

			public SetUpdate(RealtimeSet<TValue> collection)
			{
			}

			public int CalculateCountModifier()
			{
				return 0;
			}

			public void AddValueToSet(TValue value)
			{
			}

			public void RemoveValueFromSet(uint key, TValue value)
			{
			}

			public bool UndoAddValueUpdateIfExists(TValue value)
			{
				return false;
			}

			public bool UndoRemoveValueUpdateIfExists(TValue value)
			{
				return false;
			}

			public bool UpdateAddsOrRemovesValueFromSet(TValue value, ref bool updateWasSetToAddValue)
			{
				return false;
			}

			public bool SetUpdateToRemoveValueOnConfirmationFromServer(TValue value, ref bool updateWasSetToAddValue)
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

		private LocalChangeCache<SetUpdate> _cache;

		private HashSet<TValue> _local;

		private bool _localNeedsRebuild;

		public int Count => 0;

		public event ModelAdded modelAdded;

		public event ModelRemoved modelRemoved;

		public bool Add(TValue value)
		{
			return false;
		}

		public bool Remove(TValue value)
		{
			return false;
		}

		public IEnumerator<TValue> GetEnumerator()
		{
			return null;
		}

		private void SafeDispatchModelAdded(TValue value, bool remote)
		{
		}

		private void SafeDispatchModelRemoved(TValue value, bool remote)
		{
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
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
