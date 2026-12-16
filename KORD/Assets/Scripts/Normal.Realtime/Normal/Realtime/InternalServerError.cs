using Normal.Realtime.Internal;

namespace Normal.Realtime
{
	public class InternalServerError : MatcherErrorBase
	{
		public string details { get; }

		internal InternalServerError(InternalServerErrorException e)
			: base(null)
		{
		}
	}
}
