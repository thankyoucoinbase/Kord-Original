namespace Normal.Realtime
{
	public class RoomNameInvalidLengthException : MatcherErrorException
	{
		public int length { get; }

		internal RoomNameInvalidLengthException(int length, string message = null)
			: base(null)
		{
		}

		internal override DisconnectEvent CreateDisconnectEvent()
		{
			// Rebuilt from native code (token 0x06000583, RVA 0x2500434)
			return new global::Normal.Realtime.RoomNameInvalidLength(this);
		}
	}
}
