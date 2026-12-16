namespace Normal.Realtime
{
	internal static class UnityEngineInterpolators
	{
		public static void Register()
		{
			// Rebuilt from native code (token 0x06000358, RVA 0x24EC714)
			global::Normal.Realtime.InterpolatorResolver.Register(global::Normal.Realtime.ColorInterpolator.Instance);
			global::Normal.Realtime.InterpolatorResolver.Register(global::Normal.Realtime.Vector2Interpolator.Instance);
			global::Normal.Realtime.InterpolatorResolver.Register(global::Normal.Realtime.Vector3Interpolator.Instance);
			global::Normal.Realtime.InterpolatorResolver.Register(global::Normal.Realtime.Vector4Interpolator.Instance);
			global::Normal.Realtime.InterpolatorResolver.Register(global::Normal.Realtime.QuaternionSphericalInterpolator.Instance);
		}
	}
}
