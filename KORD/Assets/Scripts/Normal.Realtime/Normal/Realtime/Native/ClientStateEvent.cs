namespace Normal.Realtime.Native
{
	public struct ClientStateEvent
	{
		public EventCode eventCode;

		public string message;

		public string internals;

		public ClientStateEvent(EventCode eventCode)
		{
			// Rebuilt from native code (token 0x060007E2, RVA 0x2521D2C)
			this.eventCode = eventCode;
			message = null;
			internals = null;
		}
	}
}
