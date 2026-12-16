namespace Normal.Realtime
{
	public class QuickmatchRoomFullException : MatcherErrorException
	{
		internal QuickmatchRoomFullException(string message)
			: base(null)
		{
		}

		internal override DisconnectEvent CreateDisconnectEvent()
		{
			// Rebuilt from native code (token 0x060005BF, RVA 0x250144C)
			return new global::Normal.Realtime.QuickmatchRoomFull(this);
		}
	}
}
