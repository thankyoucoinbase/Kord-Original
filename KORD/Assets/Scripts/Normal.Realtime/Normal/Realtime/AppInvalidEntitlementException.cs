namespace Normal.Realtime
{
	public class AppInvalidEntitlementException : MatcherErrorException
	{
		public override string Message
		{
			get
			{
				// Rebuilt from native code (token 0x060005AA, RVA 0x250100C)
				return global::Normal.Realtime.NormcoreException.AppendNextDetail(this.Message, "App key", appKey);
			}
		}

		public string appKey { get; }

		public string feature { get; }

		public string reason { get; }

		internal AppInvalidEntitlementException(string appKey, string feature, string reason, string message)
			: base(null)
		{
		}

		internal override DisconnectEvent CreateDisconnectEvent()
		{
			// Rebuilt from native code (token 0x060005AF, RVA 0x25010E4)
			return new global::Normal.Realtime.AppInvalidEntitlement(this);
		}
	}
}
