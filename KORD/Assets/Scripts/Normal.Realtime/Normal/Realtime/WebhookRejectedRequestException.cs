namespace Normal.Realtime
{
	public class WebhookRejectedRequestException : MatcherErrorException
	{
		public override string Message
		{
			get
			{
				// Rebuilt from native code (token 0x060005B6, RVA 0x2501258)
				if (!System.String.IsNullOrEmpty(webhookErrorContext)) {
					return global::Normal.Realtime.NormcoreException.AppendNextDetail(global::Normal.Realtime.NormcoreException.AppendNextDetail(this.Message, "webhookErrorMessage", webhookErrorMessage), "webhookErrorContext", webhookErrorContext);
				}
				return this.Message;
			}
		}

		public string webhookErrorMessage { get; }

		public string webhookErrorContext { get; }

		internal WebhookRejectedRequestException(string webhookErrorMessage, string webhookErrorContext, string message)
			: base(null)
		{
		}

		internal override DisconnectEvent CreateDisconnectEvent()
		{
			// Rebuilt from native code (token 0x060005BA, RVA 0x2501350)
			return new global::Normal.Realtime.WebhookRejectedRequest(this);
		}
	}
}
