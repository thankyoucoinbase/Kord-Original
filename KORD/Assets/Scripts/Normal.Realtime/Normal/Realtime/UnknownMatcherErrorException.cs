namespace Normal.Realtime
{
	public class UnknownMatcherErrorException : MatcherErrorException
	{
		public string errorCode { get; }

		internal UnknownMatcherErrorException(string errorCode, string message)
			: base(null)
		{
		}

		internal override DisconnectEvent CreateDisconnectEvent()
		{
			// Rebuilt from native code (token 0x0600057C, RVA 0x2500204)
			return new global::Normal.Realtime.UnknownMatcherError(this);
		}
	}
}
