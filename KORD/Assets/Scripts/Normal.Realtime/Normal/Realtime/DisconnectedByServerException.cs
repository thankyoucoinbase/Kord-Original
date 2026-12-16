namespace Normal.Realtime
{
	public class DisconnectedByServerException : DisconnectEventException
	{
		private Room.DisconnectMessage disconnect { get; }

		public string disconnectCode => null;

		public bool shouldAutoReconnect => false;

		public override string Message => null;

		internal DisconnectedByServerException(Room.DisconnectMessage disconnect)
			: base(null)
		{
		}

		internal override DisconnectEvent CreateDisconnectEvent()
		{
			// Rebuilt from native code (token 0x0600069F, RVA 0x2513C68)
			return new global::Normal.Realtime.DisconnectedByServer(this);
		}
	}
}
