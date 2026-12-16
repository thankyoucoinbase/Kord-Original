using System;
using Normal.Realtime;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = false)]
public class RealtimeCallbackAttribute : Attribute
{
	public readonly RealtimeModelEvent @event;

	public RealtimeCallbackAttribute(RealtimeModelEvent @event)
	{
	}
}
