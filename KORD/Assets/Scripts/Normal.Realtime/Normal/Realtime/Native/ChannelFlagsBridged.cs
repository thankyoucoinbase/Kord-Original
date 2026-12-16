namespace Normal.Realtime.Native
{
	public enum ChannelFlagsBridged
	{
		ServerReliable = 1,
		ServerUnreliable = 2,
		AudioReliable = 4,
		AudioUnreliable = 8,
		DatastoreReliable = 0x10,
		DatastoreUnreliable = 0x20,
		RPCReliable = 0x40,
		RPCUnreliable = 0x80
	}
}
