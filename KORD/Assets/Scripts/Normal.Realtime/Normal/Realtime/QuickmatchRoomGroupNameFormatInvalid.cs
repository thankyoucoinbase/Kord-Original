using Normal.Realtime.Internal;

namespace Normal.Realtime
{
	public class QuickmatchRoomGroupNameFormatInvalid : MatcherErrorBase
	{
		public string reason { get; }

		internal QuickmatchRoomGroupNameFormatInvalid(QuickmatchRoomGroupNameFormatInvalidException e)
			: base(null)
		{
		}
	}
}
