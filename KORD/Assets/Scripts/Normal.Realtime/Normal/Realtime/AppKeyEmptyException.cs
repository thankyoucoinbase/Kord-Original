namespace Normal.Realtime
{
	public class AppKeyEmptyException : MatcherErrorException
	{
		internal AppKeyEmptyException(string message = null)
			: base(null)
		{
		}

		internal override DisconnectEvent CreateDisconnectEvent()
		{
			// Rebuilt from native code (token 0x06000598, RVA 0x2500B88)
			return new global::Normal.Realtime.AppKeyEmpty(this);
		}
	}
}
