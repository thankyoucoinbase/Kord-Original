using System;

namespace Normal.Realtime.Easy
{
	internal class PropertyInterpolator<TValue> : IPropertyInterpolator where TValue : struct, IEquatable<TValue>
	{
		private readonly Timeline<TValue> _timeline;

		private TValue? _interpolatedFrame;

		private double _lastInterpolatedTime;

		public void AddFrame(IProperty property, double time)
		{
		}

		public void SetInterpolatedValue(IProperty property, IPropertyUpdater updater, object target, double time)
		{
		}

		private TValue? GetInterpolatedFrame(double time)
		{
			return null;
		}
	}
}
