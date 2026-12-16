namespace Normal.Realtime.Native
{
	public readonly struct ConnectionStatisticsBridged
	{
		public readonly uint statsReady;

		public readonly float connectionPing;

		public readonly long connectionSentPackets;

		public readonly long connectionReceivedPackets;

		public readonly long channelSentBytes;

		public readonly long channelSentMessages;

		public readonly float channelSendRate;

		public readonly long channelReceivedBytes;

		public readonly long channelReceivedMessages;

		public readonly float channelReceiveRate;

		public readonly float channelReceiveJitter;
	}
}
