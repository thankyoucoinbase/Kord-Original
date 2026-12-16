namespace Normal.Realtime
{
	public class QuickmatchRoomCodeFormatInvalidException : MatcherErrorException
	{
		public string roomCode { get; }

		internal QuickmatchRoomCodeFormatInvalidException(string roomCode, string message = null)
			: base(null)
		{
		}

		internal override DisconnectEvent CreateDisconnectEvent()
		{
			// Rebuilt from native code (token 0x06000593, RVA 0x25009C4)
			return new global::Normal.Realtime.QuickmatchRoomCodeFormatInvalid(this);
		}
	}
}
