using Normal.Realtime.Internal;

namespace Normal.Realtime
{
	public class QuickmatchRoomNotFound : MatcherErrorBase
	{
		public string requestedRoomName { get; }

		internal QuickmatchRoomNotFound(QuickmatchRoomNotFoundException e)
			: base(null)
		{
		}
	}
}
