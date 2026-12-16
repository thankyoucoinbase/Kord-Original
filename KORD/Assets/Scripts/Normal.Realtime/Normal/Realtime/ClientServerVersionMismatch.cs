using Normal.Realtime.Internal;

namespace Normal.Realtime
{
	public class ClientServerVersionMismatch : MatcherErrorBase
	{
		public string clientVersion { get; }

		public string serverVersion { get; }

		internal ClientServerVersionMismatch(ClientServerVersionMismatchException e)
			: base(null)
		{
		}
	}
}
