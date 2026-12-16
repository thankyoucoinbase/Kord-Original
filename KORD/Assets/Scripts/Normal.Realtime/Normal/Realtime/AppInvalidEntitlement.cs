using Normal.Realtime.Internal;

namespace Normal.Realtime
{
	public class AppInvalidEntitlement : MatcherErrorBase
	{
		public string appKey { get; }

		public string feature { get; }

		public string reason { get; }

		internal AppInvalidEntitlement(AppInvalidEntitlementException e)
			: base(null)
		{
		}
	}
}
