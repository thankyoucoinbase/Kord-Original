namespace Normal.Realtime
{
	public interface IRealtimeRef<T> where T : class, IRealtimeComponent
	{
		T value { get; set; }

		RefState state { get; }

		event OnRealtimeRefDidChange<T> didChange;

		event OnRealtimeRefValueDidChange<T> valueDidChange;
	}
}
