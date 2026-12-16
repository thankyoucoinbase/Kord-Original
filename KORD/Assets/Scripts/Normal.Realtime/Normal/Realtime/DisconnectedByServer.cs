namespace Normal.Realtime
{
	public class DisconnectedByServer : DisconnectEvent
	{
		public string disconnectCode { get; }

		public bool shouldAutoReconnect { get; }

		internal DisconnectedByServer(DisconnectedByServerException e)
			: base(null)
		{
		}
	}
}
