namespace Normal.Realtime
{
	public delegate void OnRealtimeRefValueDidChange<in T>(T value) where T : class, IRealtimeComponent;
}
