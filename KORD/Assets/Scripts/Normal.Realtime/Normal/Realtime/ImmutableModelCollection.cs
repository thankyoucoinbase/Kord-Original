using System.Collections;
using System.Collections.Generic;
using Normal.Realtime.Serialization;

namespace Normal.Realtime
{
	public class ImmutableModelCollection : RealtimeModel, IEnumerable<KeyValuePair<uint, RealtimeModel>>, IEnumerable
	{
		private readonly IReadOnlyDictionary<uint, RealtimeModel> _modelDict;

		private readonly List<KeyValuePair<uint, RealtimeModel>> _modelList;

		public RealtimeModel this[uint id] => null;

		public ImmutableModelCollection(IReadOnlyDictionary<uint, RealtimeModel> models)
		{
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

		public List<KeyValuePair<uint, RealtimeModel>>.Enumerator GetEnumerator()
		{
			return default;
		}

		IEnumerator<KeyValuePair<uint, RealtimeModel>> IEnumerable<KeyValuePair<uint, RealtimeModel>>.GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}
}
