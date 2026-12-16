using System;

namespace Normal.Realtime
{
	[Flags]
	public enum ChannelFlags
	{
		None = 0,
		ServerReliable = 1,
		ServerUnreliable = 2,
		AudioReliable = 4,
		AudioUnreliable = 8,
		DatastoreReliable = 0x10,
		DatastoreUnreliable = 0x20,
		RPCReliable = 0x40,
		RPCUnreliable = 0x80,
		Reliable = ServerReliable | AudioReliable | DatastoreReliable | RPCReliable,
		Unreliable = ServerUnreliable | AudioUnreliable | DatastoreUnreliable | RPCUnreliable,
		All = Reliable | Unreliable
	}
}
