namespace Normal.Realtime.Serialization
{
	public readonly struct PropertyHeader
	{
		public readonly uint propertyID;

		public readonly Serialization.WireType propertyWireType;

		public PropertyHeader(uint propertyID, Serialization.WireType propertyWireType)
		{
			// Rebuilt from native code (token 0x060009DD, RVA 0x2530CB0)
			this.propertyID = propertyID;
			this.propertyWireType = propertyWireType;
		}
	}
}
