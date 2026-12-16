namespace Normal.Realtime
{
	public class KickedFromRoom : DisconnectedByServer
	{
		public string context { get; }

		internal KickedFromRoom(KickedFromRoomException e)
			: base(null)
		{
		}
	}
}
