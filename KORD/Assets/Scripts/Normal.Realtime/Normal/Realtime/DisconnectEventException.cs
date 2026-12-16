using System;

namespace Normal.Realtime
{
	public abstract class DisconnectEventException : NormcoreException
	{
		internal DisconnectEventException(string message, Exception innerException = null) : base(message, innerException)
		{
			// Rebuilt from native code (token 0x06000690, RVA 0x25137E8)

		}

		internal abstract DisconnectEvent CreateDisconnectEvent();
	}
}
