namespace Normal.Realtime
{
	public class QuickmatchRoomCodeEmptyException : MatcherErrorException
	{
		internal QuickmatchRoomCodeEmptyException(string message = null)
			: base(null)
		{
		}

		internal override DisconnectEvent CreateDisconnectEvent()
		{
			// Rebuilt from native code (token 0x0600058D, RVA 0x25007B8)
			return new global::Normal.Realtime.QuickmatchRoomCodeEmpty(this);
		}
	}
}
