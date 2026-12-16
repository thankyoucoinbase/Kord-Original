namespace Normal.Realtime
{
	public interface IRealtimePoolCallbacks
	{
		void PrefabWillReuseFromPool();

		void PrefabWillReturnToPool();
	}
}
