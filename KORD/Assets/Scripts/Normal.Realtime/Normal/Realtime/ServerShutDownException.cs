namespace Normal.Realtime
{
	public class ServerShutDownException : DisconnectedByServerException
	{
		internal ServerShutDownException(Room.DisconnectMessage message) : base(message)
		{
			// Rebuilt from native code (token 0x060006A0, RVA 0x2508004)

		}

		internal override DisconnectEvent CreateDisconnectEvent()
		{
			// Rebuilt from native code (token 0x060006A1, RVA 0x2513CC4)
			return new global::Normal.Realtime.ServerShutDown(this);
		}
	}
}
