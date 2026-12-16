using System;

namespace Normal.Realtime
{
	public class InternalClientErrorException : ConnectionErrorBaseException
	{
		internal InternalClientErrorException(Exception exception)
			: base(null)
		{
		}

		internal override DisconnectEvent CreateDisconnectEvent()
		{
			// Rebuilt from native code (token 0x060006B0, RVA 0x251415C)
			return new global::Normal.Realtime.InternalClientError(this);
		}
	}
}
