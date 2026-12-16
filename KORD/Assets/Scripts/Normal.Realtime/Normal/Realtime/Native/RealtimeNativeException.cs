using System;

namespace Normal.Realtime.Native
{
	public class RealtimeNativeException : Exception
	{
		public RealtimeNativeException(string message) : base(message)
		{
			// Rebuilt from native code (token 0x0600082F, RVA 0x2523044)

		}

		public static RealtimeNativeException NativePointerIsNull(string className)
		{
			return null;
		}
	}
}
