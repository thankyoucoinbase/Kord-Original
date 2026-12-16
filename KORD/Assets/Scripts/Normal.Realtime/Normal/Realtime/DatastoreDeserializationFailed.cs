namespace Normal.Realtime
{
	public class DatastoreDeserializationFailed : ConnectionFailedWithNetworkError
	{
		public string analysis { get; }

		internal DatastoreDeserializationFailed(DatastoreDeserializationFailedException e)
			: base(null)
		{
		}
	}
}
