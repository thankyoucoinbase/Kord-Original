using Normal.Realtime.Native;

namespace Normal.Realtime.Profiler
{
	internal interface IRealtimeProfilerSession
	{
		void AppendProfilingSample(ProfilingSample sample);
	}
}
