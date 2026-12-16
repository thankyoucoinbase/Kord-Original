namespace Normal.Realtime.Native
{
	public enum EventCode
	{
		New = 0,
		Connecting = 1,
		Connected = 2,
		DisconnectedByUser = 3,
		DisconnectedInternalError = 4,
		DisconnectedAutoDisconnect = 5,
		DisconnectedByServer = 6
	}
}
