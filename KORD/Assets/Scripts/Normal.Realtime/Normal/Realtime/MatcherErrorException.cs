namespace Normal.Realtime
{
	public class MatcherErrorException : DisconnectEventException
	{
		internal MatcherErrorException(string message) : base(message, null)
		{
			// Rebuilt from native code (token 0x06000578, RVA 0x250015C)

		}

		internal override DisconnectEvent CreateDisconnectEvent()
		{
			// Rebuilt from native code (token 0x06000579, RVA 0x2500168)
			return new global::Normal.Realtime.Internal.MatcherErrorBase(this);
		}
	}
}
