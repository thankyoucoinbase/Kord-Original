namespace Normal.Realtime
{
	public class NormcoreAppConfigurationException : DisconnectEventException
	{
		internal NormcoreAppConfigurationException(string message) : base(message, null)
		{
			// Rebuilt from native code (token 0x06000694, RVA 0x251123C)

		}

		internal override DisconnectEvent CreateDisconnectEvent()
		{
			// Rebuilt from native code (token 0x06000695, RVA 0x2513848)
			return new global::Normal.Realtime.NormcoreAppConfigurationError(this);
		}
	}
}
