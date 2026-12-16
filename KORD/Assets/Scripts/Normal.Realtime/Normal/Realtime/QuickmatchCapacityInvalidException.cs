namespace Normal.Realtime
{
	public class QuickmatchCapacityInvalidException : MatcherErrorException
	{
		public int capacity { get; }

		internal QuickmatchCapacityInvalidException(int capacity, string message = null)
			: base(null)
		{
		}

		internal override DisconnectEvent CreateDisconnectEvent()
		{
			// Rebuilt from native code (token 0x06000596, RVA 0x2500ACC)
			return new global::Normal.Realtime.QuickmatchCapacityInvalid(this);
		}
	}
}
