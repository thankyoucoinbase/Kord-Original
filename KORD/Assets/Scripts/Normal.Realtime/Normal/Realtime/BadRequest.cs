using Normal.Realtime.Internal;

namespace Normal.Realtime
{
	public class BadRequest : MatcherErrorBase
	{
		public string reason { get; }

		internal BadRequest(BadRequestException e)
			: base(null)
		{
		}
	}
}
