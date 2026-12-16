using Normal.Realtime.Internal;

namespace Normal.Realtime
{
	public class RoomNameInvalidLength : MatcherErrorBase
	{
		public int length { get; }

		internal RoomNameInvalidLength(RoomNameInvalidLengthException e)
			: base(null)
		{
		}
	}
}
