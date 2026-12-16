using System;

namespace Normal.Realtime
{
	public abstract class DisconnectEvent
	{
		protected internal DisconnectEventException exception { get; }

		public string roomName { get; private set; }

		public bool quickmatchRoom { get; private set; }

		public string quickmatchRoomGroupName { get; private set; }

		public string quickmatchRoomCode { get; private set; }

		public int? quickmatchRoomCapacity { get; private set; }

		public Room.ConnectOptions connectOptions { get; private set; }

		public bool didConnectToRoom { get; private set; }

		public Room.RegionMetadata? region { get; private set; }

		public virtual string message
		{
			get
			{
				// Rebuilt from native code (token 0x0600052E, RVA 0x24FF1C4)
				if (exception == null) {
					return "The DisconnectEvent does not have an exception assigned, this is a bug!";
				}
				return exception.displayMessage;
			}
		}

		protected virtual string detailedMessage
		{
			get
			{
				// Rebuilt from native code (token 0x0600052F, RVA 0x24FF224)
				if (exception == null) {
					return this.message;
				}
				var message = exception.Message;
				if (message == null) {
					return this.message;
				}
				return message;
			}
		}

		public override string ToString()
		{
			return null;
		}

		protected DisconnectEvent(DisconnectEventException exception)
		{
		}

		internal DisconnectEvent WithMetadata(string roomName, bool quickmatchRoom, string quickmatchRoomGroupName, string quickmatchRoomCode, int? quickmatchRoomCapacity, Room.ConnectOptions connectOptions, bool didConnectToRoom, Room.RegionMetadata? region)
		{
			return null;
		}

		internal DisconnectEvent WithRoomMetadata(Room room)
		{
			return null;
		}

		internal static DisconnectEvent GetFromException(Exception ex)
		{
			return null;
		}
	}
}
