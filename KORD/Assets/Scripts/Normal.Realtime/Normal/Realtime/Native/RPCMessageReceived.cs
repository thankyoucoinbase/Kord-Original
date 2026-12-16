namespace Normal.Realtime.Native
{
	public delegate void RPCMessageReceived(IClient client, int senderID, byte[] data, uint length, bool reliable);
}
