namespace Normal.Realtime
{
	public class ServerFailedToReceiveMessageException : DisconnectedByServerException
	{
		internal ServerFailedToReceiveMessageException(Room.DisconnectMessage disconnect) : base(disconnect)
		{
			// Rebuilt from native code (token 0x060006A5, RVA 0x2508008)

		}

		internal override DisconnectEvent CreateDisconnectEvent()
		{
			// Rebuilt from native code (token 0x060006A6, RVA 0x2513D84)
			return new global::Normal.Realtime.ServerFailedToReceiveMessage(this);
		}
	}
}
