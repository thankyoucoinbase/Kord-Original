namespace Normal.Realtime
{
	public class BadRequestException : MatcherErrorException
	{
		public string reason { get; }

		internal BadRequestException(string reason, string message)
			: base(null)
		{
		}

		internal override DisconnectEvent CreateDisconnectEvent()
		{
			// Rebuilt from native code (token 0x060005C6, RVA 0x25015F8)
			return new global::Normal.Realtime.BadRequest(this);
		}
	}
}
