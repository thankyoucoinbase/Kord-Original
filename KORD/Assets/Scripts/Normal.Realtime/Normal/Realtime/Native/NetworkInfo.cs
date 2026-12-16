namespace Normal.Realtime.Native
{
	public struct NetworkInfo
	{
		public float roundTripTime;

		public float percentOfPacketsLost;

		public float sentBandwidth;

		public float receivedBandwidth;

		public float ackedBandwidth;

		public ulong numberOfPacketsSent;

		public ulong numberOfPacketsReceived;

		public ulong numberOfPacketsAcked;
	}
}
