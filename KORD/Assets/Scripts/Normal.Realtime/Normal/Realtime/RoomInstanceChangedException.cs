namespace Normal.Realtime
{
	public class RoomInstanceChangedException : DisconnectEventException
	{
		internal RoomInstanceChangedException() : base("The room on a Realtime was changed (without first disconnecting the previous room).", null)
		{
			// Rebuilt from native code (token 0x060006A9, RVA 0x2513E3C)

		}

		internal override DisconnectEvent CreateDisconnectEvent()
		{
			// Rebuilt from native code (token 0x060006AA, RVA 0x2513E88)
			return new global::Normal.Realtime.RoomInstanceChanged(this);
		}
	}
}
