namespace Normal.Realtime
{
	internal class RealtimeViewHierarchy
	{
		public readonly RealtimeView root;

		public readonly RealtimeView parent;

		public RealtimeViewHierarchy(RealtimeView view)
		{
		}

		private static RealtimeView GetParentView(RealtimeView view)
		{
			return null;
		}
	}
}
