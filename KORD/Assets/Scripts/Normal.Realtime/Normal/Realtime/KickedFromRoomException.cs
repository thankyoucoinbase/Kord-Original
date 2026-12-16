namespace Normal.Realtime
{
	public class KickedFromRoomException : DisconnectedByServerException
	{
		public string context { get; }

		internal KickedFromRoomException(Room.DisconnectMessage disconnect)
			: base(null)
		{
		}

		internal override DisconnectEvent CreateDisconnectEvent()
		{
			// Rebuilt from native code (token 0x060006A4, RVA 0x2513D28)
			return new global::Normal.Realtime.KickedFromRoom(this);
		}
	}
}
