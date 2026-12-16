namespace Normal.Realtime
{
	public class QuickmatchRoomGroupNameEmptyException : MatcherErrorException
	{
		internal QuickmatchRoomGroupNameEmptyException(string message = null)
			: base(null)
		{
		}

		internal override DisconnectEvent CreateDisconnectEvent()
		{
			// Rebuilt from native code (token 0x06000585, RVA 0x25004F0)
			return new global::Normal.Realtime.QuickmatchRoomGroupNameEmpty(this);
		}
	}
}
