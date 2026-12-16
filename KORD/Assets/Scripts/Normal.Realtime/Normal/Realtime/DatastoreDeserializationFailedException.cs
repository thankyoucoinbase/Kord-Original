namespace Normal.Realtime
{
	public class DatastoreDeserializationFailedException : ConnectionFailedWithNetworkErrorException
	{
		public string analysis { get; }

		internal DatastoreDeserializationFailedException(string analysis) : base("Failed to deserialize an incoming datastore message.", null, null, null)
		{
			// Rebuilt from native code (token 0x060006BB, RVA 0x2509258)
			this.analysis = analysis;
		}

		internal override DisconnectEvent CreateDisconnectEvent()
		{
			// Rebuilt from native code (token 0x060006BC, RVA 0x2514338)
			return new global::Normal.Realtime.DatastoreDeserializationFailed(this);
		}
	}
}
