namespace Normal.Realtime
{
	public class NativePluginVersionMismatchException : DisconnectEventException
	{
		internal NativePluginVersionMismatchException() : base("Native plugin version doesn't match. If Normcore was recently updated, you'll need to restart the Unity Editor to reload the Normcore native plugin.", null)
		{
			// Rebuilt from native code (token 0x06000692, RVA 0x250F1AC)

		}

		internal override DisconnectEvent CreateDisconnectEvent()
		{
			// Rebuilt from native code (token 0x06000693, RVA 0x25137EC)
			return new global::Normal.Realtime.NativePluginVersionMismatch(this);
		}
	}
}
