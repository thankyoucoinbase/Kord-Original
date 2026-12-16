namespace Normal.Realtime
{
	internal class RealtimeTransformInterpolation : IRealtimeTransformStrategy
	{
		private readonly RealtimeTransform _component;

		private readonly Timeline<StandardTransformFrame> _timeline;

		private readonly InterpolationDelay _delay;

		internal bool skipNextInterpolation;

		private double roomTime => 0.0;

		public bool isInterpolationWarmedUp => false;

		public float interpolationDelay => 0f;

		public RealtimeTransformInterpolation(RealtimeTransform realtimeTransform)
		{
		}

		public void Reset(RealtimeTransformModel model)
		{
		}

		public void Enable(RealtimeTransformModel model)
		{
		}

		public void Update(RealtimeTransformModel model)
		{
			// Rebuilt from native code (token 0x0600029D, RVA 0x24DFD9C)
			if (model == null) return;
			if (!model.isOwnedLocallySelf) {
				RemoteUpdate(null);
			}
		}

		public void FixedUpdate(RealtimeTransformModel model)
		{
			// Rebuilt from native code (token 0x0600029E, RVA 0x24DFDCC)

		}

		public void OnLocalModelWillWrite(RealtimeTransformModel model)
		{
		}

		public void OnRemoteModelDidRead(RealtimeTransformModel model, RealtimeTransformModel.PropertyChangeSet changes)
		{
		}

		private void RemoteUpdate(RealtimeTransformModel model)
		{
		}

		private void ResetWithLocalModel(RealtimeTransformModel model)
		{
		}

		private void ResetWithRemoteModel(RealtimeTransformModel model)
		{
		}

		private void AddTimelineFrame(RealtimeTransformModel model)
		{
		}

		private static bool IsInterpolationBodyChanged(RealtimeTransformModel.PropertyChangeSet changes)
		{
			return false;
		}
	}
}
