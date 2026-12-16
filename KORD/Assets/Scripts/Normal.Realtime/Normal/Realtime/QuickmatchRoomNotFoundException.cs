namespace Normal.Realtime
{
	public class QuickmatchRoomNotFoundException : MatcherErrorException
	{
		public string requestedRoomName { get; }

		internal QuickmatchRoomNotFoundException(string requestedRoomName, string message)
			: base(null)
		{
		}

		internal override DisconnectEvent CreateDisconnectEvent()
		{
			// Rebuilt from native code (token 0x060005BD, RVA 0x25013E8)
			return new global::Normal.Realtime.QuickmatchRoomNotFound(this);
		}
	}
}
