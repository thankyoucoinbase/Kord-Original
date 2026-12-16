namespace Normal.Realtime.Profiler
{
	internal static class InjectedRealtimeProfiler
	{
		public static IRealtimeProfiler instance;

		public static void Inject(IRealtimeProfiler instance)
		{
			// Rebuilt from native code (token 0x06000799, RVA 0x251CF48)
			global::Normal.Realtime.Profiler.InjectedRealtimeProfiler.instance = instance;
		}
	}
}
