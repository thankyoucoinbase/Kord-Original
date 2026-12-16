using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Normal.Realtime.Serialization
{
	public class RealtimeArray<TValue> : RealtimeModel, ICollection, IStreamWriter, IStreamReader, IEnumerable<TValue>, IEnumerable where TValue : RealtimeModel, new()
	{
		public delegate void ModelAdded(RealtimeArray<TValue> array, TValue model, bool remote);

		private class ArrayUpdate : IModel, IStreamWriter, IStreamReader
		{
			private RealtimeArray<TValue> _array;

			public List<TValue> updates;

			public ArrayUpdate(RealtimeArray<TValue> array)
			{
				// Rebuilt from native code (token 0x06000A91, RVA 0x1F8FB04)
				_array = array;
				updates = new List<TValue>();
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

		private enum Properties : uint
		{
			ArrayUpdate = 268435455u
		}

		private List<TValue> _storage;

		private LocalChangeCache<ArrayUpdate> _cache;

		private ArrayUpdate _activelyDeserializingInflightArrayUpdate;

		private List<TValue> _local;

		private bool _localNeedsRebuild;

		public int Count => 0;

		public TValue this[int index] => null;

		public event ModelAdded modelAdded;

		private void SafeDispatchModelAdded(TValue value, bool remote)
		{
		}

		public void Add(TValue value)
		{
		}

		public IEnumerator<TValue> GetEnumerator()
		{
			return null;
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

		public void _ReadArrayUpdate(ReadStream stream, StreamContext context, uint propertyID)
		{
		}

		public uint GetCollectionTypeID()
		{
			return 0u;
		}
	}
}
