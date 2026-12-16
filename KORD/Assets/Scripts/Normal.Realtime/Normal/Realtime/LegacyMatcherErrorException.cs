namespace Normal.Realtime
{
	public class LegacyMatcherErrorException : MatcherErrorException
	{
		internal LegacyMatcherErrorException(string message)
			: base(null)
		{
		}

		internal override DisconnectEvent CreateDisconnectEvent()
		{
			// Rebuilt from native code (token 0x0600057E, RVA 0x2500268)
			return new global::Normal.Realtime.LegacyMatcherError(this);
		}
	}
}
