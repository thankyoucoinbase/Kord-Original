namespace Normal.Realtime
{
	public class QuickmatchRoomCodeInvalidLengthException : MatcherErrorException
	{
		public int length { get; }

		internal QuickmatchRoomCodeInvalidLengthException(int length, string message = null)
			: base(null)
		{
		}

		internal override DisconnectEvent CreateDisconnectEvent()
		{
			// Rebuilt from native code (token 0x06000590, RVA 0x25008C4)
			return new global::Normal.Realtime.QuickmatchRoomCodeInvalidLength(this);
		}
	}
}
