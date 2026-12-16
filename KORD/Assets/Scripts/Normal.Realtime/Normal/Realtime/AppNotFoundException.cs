namespace Normal.Realtime
{
	public class AppNotFoundException : MatcherErrorException
	{
		internal AppNotFoundException(string message)
			: base(null)
		{
		}

		internal override DisconnectEvent CreateDisconnectEvent()
		{
			// Rebuilt from native code (token 0x060005A4, RVA 0x2500EB0)
			return new global::Normal.Realtime.AppNotFound(this);
		}
	}
}
