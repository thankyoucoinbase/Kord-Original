namespace Normal.Realtime.Serialization
{
	public readonly struct StreamContext
	{
		public readonly StreamEventDispatcher dispatcher;

		public readonly InflightUpdateNotifier inflightUpdateNotifier;

		public readonly RealtimeRefManager refManager;

		public readonly bool fullModel;

		public readonly bool reliableChannel;

		public readonly bool updateIsFromUs;

		public readonly uint updateID;

		public readonly double packetRoomTime;

		public readonly uint localID;

		public readonly RealtimeModel model;

		public bool deltaUpdatesOnly
		{
			get
			{
				// Rebuilt from native code (token 0x06000B7D, RVA 0x2535F40)
				return !fullModel;
			}
		}

		public bool unreliableChannel
		{
			get
			{
				// Rebuilt from native code (token 0x06000B7E, RVA 0x2535F50)
				return !reliableChannel;
			}
		}

		internal StreamContext(StreamEventDispatcher dispatcher, InflightUpdateNotifier notifier, RealtimeRefManager refManager, bool fullModel, bool reliableChannel, bool updateIsFromUs, uint updateID, double packetRoomTime, uint localID = 0u, RealtimeModel model = null)
		{
			// Rebuilt from native code (token 0x06000B7F, RVA 0x2535F60)
			this.dispatcher = dispatcher;
			inflightUpdateNotifier = notifier;
			this.refManager = refManager;
			this.model = model;
			this.fullModel = fullModel;
			this.reliableChannel = reliableChannel;
			this.updateIsFromUs = updateIsFromUs;
			this.updateID = updateID;
			this.packetRoomTime = packetRoomTime;
			this.localID = localID;
		}

		public StreamContext AsFullModel()
		{
			return default;
		}

		internal StreamContext FromModel(RealtimeModel model)
		{
			return default;
		}

		private bool Equals(StreamContext ctx)
		{
			// Rebuilt from native code (token 0x06000B82, RVA 0x2536060)
			if (updateID != ctx.updateID || fullModel != ctx.fullModel || reliableChannel != ctx.reliableChannel || packetRoomTime != ctx.packetRoomTime || localID != ctx.localID) {
				return false;
			}
			return model == ctx.model;
		}

		public override bool Equals(object obj)
		{
			return false;
		}

		public static bool operator ==(StreamContext lhs, StreamContext rhs)
		{
			// Rebuilt from native code (token 0x06000B84, RVA 0x253616C)
			return lhs.Equals(rhs);
		}

		public static bool operator !=(StreamContext lhs, StreamContext rhs)
		{
			// Rebuilt from native code (token 0x06000B85, RVA 0x25361A4)
			return !lhs.Equals(rhs);
		}
	}
}
