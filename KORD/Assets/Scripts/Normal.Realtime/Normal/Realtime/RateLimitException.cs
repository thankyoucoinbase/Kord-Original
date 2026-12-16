namespace Normal.Realtime
{
	public class RateLimitException : MatcherErrorException
	{
		internal RateLimitException(string message)
			: base(null)
		{
		}

		internal override DisconnectEvent CreateDisconnectEvent()
		{
			// Rebuilt from native code (token 0x060005B1, RVA 0x2501148)
			return new global::Normal.Realtime.RateLimit(this);
		}
	}
}
