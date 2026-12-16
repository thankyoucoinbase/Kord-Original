namespace Normal.Realtime
{
	internal interface IRealtimeTransformStrategy
	{
		bool isInterpolationWarmedUp { get; }

		float interpolationDelay { get; }

		void Reset(RealtimeTransformModel model);

		void Enable(RealtimeTransformModel model);

		void Update(RealtimeTransformModel model);

		void FixedUpdate(RealtimeTransformModel model);

		void OnRemoteModelDidRead(RealtimeTransformModel model, RealtimeTransformModel.PropertyChangeSet changes);

		void OnLocalModelWillWrite(RealtimeTransformModel model);
	}
}
