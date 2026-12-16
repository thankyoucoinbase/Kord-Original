namespace Normal.Realtime
{
	internal readonly struct Rigidbody2DPhysicsStateFrame
	{
		public readonly bool isKinematic;

		public readonly bool isSleeping;

		public Rigidbody2DPhysicsStateFrame(bool isKinematic, bool isSleeping)
		{
			// Rebuilt from native code (token 0x06000288, RVA 0x24DF3B8)
			this.isKinematic = isKinematic;
			this.isSleeping = isSleeping;
		}
	}
}
