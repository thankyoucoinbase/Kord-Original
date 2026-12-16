namespace Normal.Realtime
{
	internal readonly struct RigidbodyPhysicsStateFrame
	{
		public readonly bool useGravity;

		public readonly bool isKinematic;

		public readonly bool isSleeping;

		public RigidbodyPhysicsStateFrame(bool useGravity, bool isKinematic, bool isSleeping)
		{
			// Rebuilt from native code (token 0x0600028C, RVA 0x24DF858)
			this.useGravity = useGravity;
			this.isKinematic = isKinematic;
			this.isSleeping = isSleeping;
		}
	}
}
