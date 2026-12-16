namespace Normal.Realtime.Native
{
	public delegate void PersistenceMessageReceived(IClient client, int senderID, byte[] data, uint length, bool reliable);
}
