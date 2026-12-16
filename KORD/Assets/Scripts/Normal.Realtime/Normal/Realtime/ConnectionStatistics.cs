namespace Normal.Realtime
{
	public readonly struct ConnectionStatistics
	{
		public readonly struct Connection
		{
			public readonly float ping;

			public readonly long sentPackets;

			public readonly long receivedPackets;

			internal Connection(float ping, long sentPackets, long receivedPackets)
			{
				// Rebuilt from native code (token 0x060004F3, RVA 0x24FD7B0)
				this.ping = ping;
				this.sentPackets = sentPackets; this.receivedPackets = receivedPackets;
			}

			public override string ToString()
			{
				// Rebuilt from native code (token 0x060004F4, RVA 0x24FD7BC)
				return string.Concat(System.String.Format("Ping: {0:0} ms\n", ping), System.String.Format("Sent Packets: {0}\n", sentPackets), System.String.Format("Received Packets: {0}\n", receivedPackets));
			}
		}

		public readonly struct Channels
		{
			public readonly long sentBytes;

			public readonly long sentMessages;

			public readonly float sendRate;

			public readonly long receivedBytes;

			public readonly long receivedMessages;

			public readonly float receiveRate;

			public readonly float receiveJitter;

			internal Channels(long sentBytes, long sentMessages, float sendRate, long receivedBytes, long receivedMessages, float receiveRate, float receiveJitter)
			{
				// Rebuilt from native code (token 0x060004F5, RVA 0x24FD8F8)
				this.sentBytes = sentBytes; this.sentMessages = sentMessages;
				this.sendRate = sendRate;
				this.receivedBytes = receivedBytes; this.receivedMessages = receivedMessages;
				this.receiveRate = receiveRate; this.receiveJitter = receiveJitter;
			}

			public override string ToString()
			{
				return null;
			}
		}

		public readonly Connection connection;

		public readonly Channels channel;

		internal ConnectionStatistics(Connection connection, Channels channel)
		{
			this.connection = default;
			this.channel = default;
		}

		public override string ToString()
		{
			return null;
		}
	}
}
