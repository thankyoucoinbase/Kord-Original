namespace Normal.Realtime
{
	public class RoomNameEmptyException : MatcherErrorException
	{
		internal RoomNameEmptyException(string message = null)
			: base(null)
		{
		}

		internal override DisconnectEvent CreateDisconnectEvent()
		{
			// Rebuilt from native code (token 0x06000580, RVA 0x2500328)
			return new global::Normal.Realtime.RoomNameEmpty(this);
		}
	}
}
