using Normal.Realtime.Internal;

namespace Normal.Realtime
{
	public class QuickmatchRoomCodeFormatInvalid : MatcherErrorBase
	{
		public string roomCode { get; }

		internal QuickmatchRoomCodeFormatInvalid(QuickmatchRoomCodeFormatInvalidException e)
			: base(null)
		{
		}
	}
}
