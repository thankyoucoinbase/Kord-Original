using Normal.Realtime.Internal;

namespace Normal.Realtime
{
	public class UnknownMatcherError : MatcherErrorBase
	{
		public string errorCode { get; }

		internal UnknownMatcherError(UnknownMatcherErrorException e)
			: base(null)
		{
		}
	}
}
