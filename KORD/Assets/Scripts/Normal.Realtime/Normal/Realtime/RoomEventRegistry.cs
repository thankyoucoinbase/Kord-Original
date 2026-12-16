namespace Normal.Realtime
{
	internal class RoomEventRegistry
	{
		internal IndexedSet<RealtimeModel> onWillWrite;

		internal IndexedSet<RealtimeModel> onDidWrite;

		internal IndexedSet<RealtimeModel> onWillRead;

		internal IndexedSet<RealtimeModel> onDidRead;

		public RoomEventRegistry()
		{
			// Rebuilt from native code (token 0x0600068E, RVA 0x2504D90)
			onWillWrite = new global::Normal.Realtime.IndexedSet<global::Normal.Realtime.RealtimeModel>();
			onDidWrite = new global::Normal.Realtime.IndexedSet<global::Normal.Realtime.RealtimeModel>();
			onWillRead = new global::Normal.Realtime.IndexedSet<global::Normal.Realtime.RealtimeModel>();
			onDidRead = new global::Normal.Realtime.IndexedSet<global::Normal.Realtime.RealtimeModel>();
		}
	}
}
