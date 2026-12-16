using Normal.Realtime.Internal;

namespace Normal.Realtime
{
	public class WebhookRejectedRequest : MatcherErrorBase
	{
		public string webhookErrorMessage { get; }

		public string webhookErrorContext { get; }

		internal WebhookRejectedRequest(WebhookRejectedRequestException e)
			: base(null)
		{
		}
	}
}
