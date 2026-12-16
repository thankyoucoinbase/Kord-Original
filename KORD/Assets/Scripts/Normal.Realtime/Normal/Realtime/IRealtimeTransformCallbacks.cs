namespace Normal.Realtime
{
	internal interface IRealtimeTransformCallbacks
	{
		void OnTransformWillWrite(RealtimeTransformModel model);

		void OnTransformDidReadProperties(RealtimeTransformModel model, RealtimeTransformModel.PropertyChangeSet changes);
	}
}
