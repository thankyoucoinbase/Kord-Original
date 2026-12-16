namespace Normal.Realtime
{
	public class InitialDatastoreDeserializationFailedException : FailedToConnectToServerException
	{
		public string analysis { get; }

		internal InitialDatastoreDeserializationFailedException(string analysis) : base("Failed to deserialize the initial datastore message.", null, null, null)
		{
			// Rebuilt from native code (token 0x060006B6, RVA 0x25091E8)
			this.analysis = analysis;
		}

		internal override DisconnectEvent CreateDisconnectEvent()
		{
			// Rebuilt from native code (token 0x060006B7, RVA 0x2514278)
			return new global::Normal.Realtime.InitialDatastoreDeserializationFailed(this);
		}
	}
}
