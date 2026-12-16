namespace Normal.Realtime
{
	public delegate void OnRealtimeRefDidChange<in T>(RefState state, T value) where T : class, IRealtimeComponent;
}
