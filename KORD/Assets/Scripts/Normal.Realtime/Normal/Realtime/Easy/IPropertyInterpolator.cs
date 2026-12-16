namespace Normal.Realtime.Easy
{
	internal interface IPropertyInterpolator
	{
		void AddFrame(IProperty property, double timestamp);

		void SetInterpolatedValue(IProperty property, IPropertyUpdater updater, object target, double timestamp);
	}
}
