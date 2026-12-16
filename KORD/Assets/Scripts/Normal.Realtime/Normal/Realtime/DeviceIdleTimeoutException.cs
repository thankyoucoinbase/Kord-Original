namespace Normal.Realtime
{
	public class DeviceIdleTimeoutException : DisconnectEventException
	{
		internal DeviceIdleTimeoutException() : base("Device idle timeout: The client has not processed incoming packets for more than 60 seconds.", null)
		{
			// Rebuilt from native code (token 0x06000698, RVA 0x2507F7C)

		}

		internal override DisconnectEvent CreateDisconnectEvent()
		{
			// Rebuilt from native code (token 0x06000699, RVA 0x2513900)
			return new global::Normal.Realtime.DeviceIdleTimeout(this);
		}
	}
}
