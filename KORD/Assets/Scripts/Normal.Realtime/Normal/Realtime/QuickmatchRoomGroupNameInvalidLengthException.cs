namespace Normal.Realtime
{
	public class QuickmatchRoomGroupNameInvalidLengthException : MatcherErrorException
	{
		public int length { get; }

		internal QuickmatchRoomGroupNameInvalidLengthException(int length, string message = null)
			: base(null)
		{
		}

		internal override DisconnectEvent CreateDisconnectEvent()
		{
			// Rebuilt from native code (token 0x06000588, RVA 0x25005FC)
			return new global::Normal.Realtime.QuickmatchRoomGroupNameInvalidLength(this);
		}
	}
}
