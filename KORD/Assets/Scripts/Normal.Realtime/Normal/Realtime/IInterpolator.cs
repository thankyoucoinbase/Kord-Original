using System;

namespace Normal.Realtime
{
	public interface IInterpolator
	{
		Type valueType { get; }
	}
	public interface IInterpolator<T> : IInterpolator where T : struct
	{
		T Interpolate(in T a, in T b, float t);
	}
}
