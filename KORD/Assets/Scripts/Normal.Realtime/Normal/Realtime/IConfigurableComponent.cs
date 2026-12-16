namespace Normal.Realtime
{
	internal interface IConfigurableComponent
	{
		RealtimeModel CreateModel();

		RealtimeModel GetModel();

		void SetModel(RealtimeModel model);

		void SetView(RealtimeView view);
	}
}
