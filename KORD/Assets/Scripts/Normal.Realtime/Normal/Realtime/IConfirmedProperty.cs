using Normal.Realtime.Serialization;

namespace Normal.Realtime
{
	public interface IConfirmedProperty
	{
		event OnDidRevertDelegate onDidRevert;

		void Confirm(uint updateID, in StreamContext context);

		void UnsubscribeCallback();
	}
}
