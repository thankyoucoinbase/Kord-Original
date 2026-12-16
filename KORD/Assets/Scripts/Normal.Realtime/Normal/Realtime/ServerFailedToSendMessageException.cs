namespace Normal.Realtime
{
	public class ServerFailedToSendMessageException : DisconnectedByServerException
	{
		internal ServerFailedToSendMessageException(Room.DisconnectMessage disconnect) : base(disconnect)
		{
			// Rebuilt from native code (token 0x060006A7, RVA 0x250800C)

		}

		internal override DisconnectEvent CreateDisconnectEvent()
		{
			// Rebuilt from native code (token 0x060006A8, RVA 0x2513DE0)
			return new global::Normal.Realtime.ServerFailedToSendMessage(this);
		}
	}
}
