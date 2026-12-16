namespace Normal.Realtime
{
	public enum RealtimeModelEvent
	{
		OnWillWrite = 0,
		OnDidWrite = 1,
		OnWillRead = 2,
		OnDidRead = 3,
		OnDidReadProperties = 4,
		OnDidReadModel = 5,
		DynamicOnDidRead = 6
	}
}
