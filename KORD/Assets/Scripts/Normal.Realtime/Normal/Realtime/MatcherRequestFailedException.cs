namespace Normal.Realtime
{
	public class MatcherRequestFailedException : FailedToConnectToServerException
	{
		internal MatcherRequestFailedException(string details = null) : base("Request to Normcore matcher failed: " + details, null, null, null)
		{
			// Rebuilt from native code (token 0x060006B3, RVA 0x250AD40)

		}

		internal override DisconnectEvent CreateDisconnectEvent()
		{
			// Rebuilt from native code (token 0x060006B4, RVA 0x2514214)
			return new global::Normal.Realtime.FailedToConnectToServer(this);
		}
	}
}
