using System;

namespace Normal.Realtime
{
	public abstract class ConnectionErrorBaseException : DisconnectEventException
	{
		private string internalDetails { get; }

		public override string Message
		{
			get
			{
				// Rebuilt from native code (token 0x060006AC, RVA 0x2513EEC)
				if (!String.IsNullOrEmpty(internalDetails)) {
					return global::Normal.Realtime.NormcoreException.AppendNextDetail(this.Message, "Details", internalDetails);
				}
				return this.Message;
			}
		}

		internal ConnectionErrorBaseException(string errorMessage, string errorDetails = null, string internalDetails = null, Exception innerException = null)
			: base(null)
		{
		}

		internal override DisconnectEvent CreateDisconnectEvent()
		{
			// Rebuilt from native code (token 0x060006AE, RVA 0x2514090)
			return new global::Normal.Realtime.Internal.ConnectionErrorBase(this);
		}
	}
}
