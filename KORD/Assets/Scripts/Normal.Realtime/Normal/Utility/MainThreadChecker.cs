using UnityEngine;

namespace Normal.Utility
{
	internal static class MainThreadChecker
	{
		private static int _mainThreadID;

		static MainThreadChecker()
		{
			// Rebuilt from native code (token 0x06000017, RVA 0x24C8138)
			global::Normal.Utility.MainThreadChecker.Initialize();
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void Initialize()
		{
		}

		public static bool IsMainThread()
		{
			return false;
		}
	}
}
