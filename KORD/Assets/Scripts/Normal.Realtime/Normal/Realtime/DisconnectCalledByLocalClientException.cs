namespace Normal.Realtime
{
	public class DisconnectCalledByLocalClientException : DisconnectEventException
	{
		internal DisconnectCalledByLocalClientException() : base("Disconnect called by local client.", null)
		{
			// Rebuilt from native code (token 0x06000696, RVA 0x2505BA8)

		}

		internal override DisconnectEvent CreateDisconnectEvent()
		{
			// Rebuilt from native code (token 0x06000697, RVA 0x25138A4)
			return new global::Normal.Realtime.DisconnectCalledByLocalClient(this);
		}
	}
}
