using Normal.Realtime.Serialization;

namespace Normal.Realtime
{
	public sealed class ModelProperty<T> : IProperty where T : class, IModel
	{
		private readonly PropertyHeader _header;

		private readonly bool _isCollectionModel;

		private readonly uint _collectionTypeID;

		public T value { get; }

		public ModelProperty(uint propertyID, T value)
		{
		}

		public int WriteLength(StreamContext context)
		{
			return 0;
		}

		public bool Write(WriteStream stream, StreamContext context)
		{
			return false;
		}

		public bool Read(ReadStream stream, StreamContext context)
		{
			return false;
		}
	}
}
