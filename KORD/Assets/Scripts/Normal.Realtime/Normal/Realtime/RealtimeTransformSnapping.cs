namespace Normal.Realtime
{
	internal class RealtimeTransformSnapping : IRealtimeTransformStrategy
	{
		private readonly RealtimeTransform _component;

		public bool isInterpolationWarmedUp
		{
			get
			{
				// Rebuilt from native code (token 0x060002F2, RVA 0x24EC28C)
				return true;
			}
		}

		public float interpolationDelay
		{
			get
			{
				// Rebuilt from native code (token 0x060002F3, RVA 0x24EC294)
				return 0;
			}
		}

		public RealtimeTransformSnapping(RealtimeTransform realtimeTransform)
		{
			// Rebuilt from native code (token 0x060002F1, RVA 0x24EC25C)
			_component = realtimeTransform;
		}

		public void Reset(RealtimeTransformModel model)
		{
		}

		public void Enable(RealtimeTransformModel model)
		{
		}

		public void Update(RealtimeTransformModel model)
		{
			// Rebuilt from native code (token 0x060002F6, RVA 0x24EC388)

		}

		public void FixedUpdate(RealtimeTransformModel model)
		{
			// Rebuilt from native code (token 0x060002F7, RVA 0x24EC38C)

		}

		public void OnLocalModelWillWrite(RealtimeTransformModel model)
		{
		}

		public void OnRemoteModelDidRead(RealtimeTransformModel model, RealtimeTransformModel.PropertyChangeSet changes)
		{
		}
	}
}
