using System;

namespace Normal.Realtime
{
	public class ConnectionFailedWithNetworkErrorException : ConnectionErrorBaseException
	{
		internal ConnectionFailedWithNetworkErrorException(string errorMessage, string errorDetails = null, string internalDetails = null, Exception innerException = null) : base(errorMessage, errorDetails, internalDetails, innerException)
		{
			// Rebuilt from native code (token 0x060006B8, RVA 0x2507F74)

		}

		internal override DisconnectEvent CreateDisconnectEvent()
		{
			// Rebuilt from native code (token 0x060006B9, RVA 0x25142D4)
			return new global::Normal.Realtime.ConnectionFailedWithNetworkError(this);
		}
	}
}
