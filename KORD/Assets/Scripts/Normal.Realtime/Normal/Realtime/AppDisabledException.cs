namespace Normal.Realtime
{
	public class AppDisabledException : MatcherErrorException
	{
		public string reason { get; }

		internal AppDisabledException(string reason, string message)
			: base(null)
		{
		}

		internal override DisconnectEvent CreateDisconnectEvent()
		{
			// Rebuilt from native code (token 0x060005A7, RVA 0x2500F4C)
			return new global::Normal.Realtime.AppDisabled(this);
		}
	}
}
