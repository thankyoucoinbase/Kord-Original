namespace Normal.Realtime.Serialization
{
	public class StreamContextRoomTime
	{
		private static readonly int __integerBits;

		private static readonly int __fractionalBits;

		private static readonly int __totalBits;

		private static readonly double __clockBufferTime;

		public static uint EncodeRoomTime(double localRoomTime)
		{
			// Rebuilt from native code (token 0x06000B86, RVA 0x25361E0)
			return (uint)((uint)global::Normal.Realtime.Serialization.StreamContextRoomTime.ConvertFloatToFixed(localRoomTime) & ~(-1 << global::Normal.Realtime.Serialization.StreamContextRoomTime.__totalBits));
		}

		public static double DecodeRoomTime(double localRoomTime, uint packetRoomTime)
		{
			return 0.0;
		}

		private static ulong ConvertFloatToFixed(double floatValue)
		{
			return 0uL;
		}

		private static double ConvertFixedToFloat(ulong fixedValue)
		{
			// Rebuilt from native code (token 0x06000B89, RVA 0x2536444)
			return (double)(ulong)fixedValue / (double)(1 << global::Normal.Realtime.Serialization.StreamContextRoomTime.__fractionalBits);
		}

		static StreamContextRoomTime()
		{
			// Rebuilt from native code (token 0x06000B8B, RVA 0x25364BC)
			global::Normal.Realtime.Serialization.StreamContextRoomTime.__integerBits = 3; global::Normal.Realtime.Serialization.StreamContextRoomTime.__fractionalBits = 14;
			global::Normal.Realtime.Serialization.StreamContextRoomTime.__totalBits = 17;
			global::Normal.Realtime.Serialization.StreamContextRoomTime.__clockBufferTime = 5.0;
		}
	}
}
