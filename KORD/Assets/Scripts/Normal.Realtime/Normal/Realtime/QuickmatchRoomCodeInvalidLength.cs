using Normal.Realtime.Internal;

namespace Normal.Realtime
{
	public class QuickmatchRoomCodeInvalidLength : MatcherErrorBase
	{
		public int length { get; }

		internal QuickmatchRoomCodeInvalidLength(QuickmatchRoomCodeInvalidLengthException e)
			: base(null)
		{
		}
	}
}
