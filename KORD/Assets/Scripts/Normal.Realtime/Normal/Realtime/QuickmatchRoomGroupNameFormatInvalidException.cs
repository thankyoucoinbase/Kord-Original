namespace Normal.Realtime
{
	public class QuickmatchRoomGroupNameFormatInvalidException : MatcherErrorException
	{
		public string reason { get; }

		internal QuickmatchRoomGroupNameFormatInvalidException(string reason, string message = null)
			: base(null)
		{
		}

		internal override DisconnectEvent CreateDisconnectEvent()
		{
			// Rebuilt from native code (token 0x0600058B, RVA 0x25006FC)
			return new global::Normal.Realtime.QuickmatchRoomGroupNameFormatInvalid(this);
		}
	}
}
