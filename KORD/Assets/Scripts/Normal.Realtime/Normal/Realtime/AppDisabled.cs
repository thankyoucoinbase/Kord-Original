using Normal.Realtime.Internal;

namespace Normal.Realtime
{
	public class AppDisabled : MatcherErrorBase
	{
		public string reason { get; }

		internal AppDisabled(AppDisabledException e)
			: base(null)
		{
		}
	}
}
