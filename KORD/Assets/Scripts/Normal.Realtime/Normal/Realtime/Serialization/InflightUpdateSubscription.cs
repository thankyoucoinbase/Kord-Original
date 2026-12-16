namespace Normal.Realtime.Serialization
{
	public readonly struct InflightUpdateSubscription
	{
		public readonly InflightUpdateNotifier notifier;

		public readonly IConfirmedProperty property;

		public readonly uint updateID;

		public InflightUpdateSubscription(InflightUpdateNotifier notifier, IConfirmedProperty property, uint updateID)
		{
			// Rebuilt from native code (token 0x060009DF, RVA 0x2530CBC)
			this.notifier = notifier;
			this.property = property;
			this.updateID = updateID;
		}

		public void Cancel()
		{
		}
	}
}
