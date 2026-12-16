using Normal.Realtime.Internal;

namespace Normal.Realtime
{
	public class QuickmatchCapacityInvalid : MatcherErrorBase
	{
		public int capacity { get; }

		internal QuickmatchCapacityInvalid(QuickmatchCapacityInvalidException e)
			: base(null)
		{
		}
	}
}
