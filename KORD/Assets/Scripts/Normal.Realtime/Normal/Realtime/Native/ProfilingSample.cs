namespace Normal.Realtime.Native
{
	public struct ProfilingSample
	{
		public uint sentBytesAudioChannelReliable;

		public uint sentBytesAudioChannelUnreliable;

		public uint sentBytesDatastoreChannelReliable;

		public uint sentBytesDatastoreChannelUnreliable;

		public uint sentBytesRPCChannelReliable;

		public uint sentBytesRPCChannelUnreliable;

		public uint receivedBytesAudioChannelReliable;

		public uint receivedBytesAudioChannelUnreliable;

		public uint receivedBytesDatastoreChannelReliable;

		public uint receivedBytesDatastoreChannelUnreliable;

		public uint receivedBytesRPCChannelReliable;

		public uint receivedBytesRPCChannelUnreliable;

		public double deltaTime;
	}
}
