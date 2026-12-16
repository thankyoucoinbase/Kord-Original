namespace Normal.Realtime
{
	public class AppPausedException : MatcherErrorException
	{
		internal AppPausedException(string message)
			: base(null)
		{
		}

		internal override DisconnectEvent CreateDisconnectEvent()
		{
			// Rebuilt from native code (token 0x060005A9, RVA 0x2500FB0)
			return new global::Normal.Realtime.AppPaused(this);
		}
	}
}
