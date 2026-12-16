namespace Normal.Realtime.Serialization
{
	public static class Serialization
	{
		public enum WireType : byte
		{
			Null = 0,
			Varint = 1,
			Float = 2,
			Double = 3,
			LengthDelimited = 4,
			Model = 5,
			Collection = 6,
			Reference = 7,
			Bounds = 8
		}

		public const int WireTypeBitLength = 3;

		public const uint WireTypeBitMask = 7u;

		public const uint PropertyIDMaxValue = 536870911u;
	}
}
