using Normal.Realtime.Internal;

namespace Normal.Realtime
{
	public class QuickmatchRoomGroupNameInvalidLength : MatcherErrorBase
	{
		public int length { get; }

		internal QuickmatchRoomGroupNameInvalidLength(QuickmatchRoomGroupNameInvalidLengthException e)
			: base(null)
		{
		}
	}
}
