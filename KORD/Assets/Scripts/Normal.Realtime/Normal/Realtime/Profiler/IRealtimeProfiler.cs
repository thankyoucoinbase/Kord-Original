namespace Normal.Realtime.Profiler
{
	internal interface IRealtimeProfiler
	{
		bool enabled { get; }

		IRealtimeProfilerSession CreateSession(string room, int clientID);
	}
}
