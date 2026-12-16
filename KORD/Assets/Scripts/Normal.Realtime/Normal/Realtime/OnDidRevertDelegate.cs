using Normal.Realtime.Serialization;

namespace Normal.Realtime
{
	public delegate void OnDidRevertDelegate(IConfirmedProperty property, uint updateID, in StreamContext context);
}
