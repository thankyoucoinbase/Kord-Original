namespace Normal.Realtime
{
	public class InitialDatastoreDeserializationFailed : FailedToConnectToServer
	{
		public string analysis { get; }

		internal InitialDatastoreDeserializationFailed(InitialDatastoreDeserializationFailedException e)
			: base(null)
		{
		}
	}
}
