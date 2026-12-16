namespace Normal.Realtime
{
	public class ClientServerVersionMismatchException : MatcherErrorException
	{
		public string clientVersion { get; }

		public string serverVersion { get; }

		internal ClientServerVersionMismatchException(string clientVersion, string serverVersion, string message)
			: base(null)
		{
		}

		internal override DisconnectEvent CreateDisconnectEvent()
		{
			// Rebuilt from native code (token 0x060005B5, RVA 0x2501200)
			return new global::Normal.Realtime.ClientServerVersionMismatch(this);
		}
	}
}
