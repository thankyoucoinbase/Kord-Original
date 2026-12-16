namespace Normal.Realtime
{
	internal static class PrimitiveInterpolators
	{
		public static void Register()
		{
			// Rebuilt from native code (token 0x0600031E, RVA 0x24EC488)
			global::Normal.Realtime.InterpolatorResolver.Register(global::Normal.Realtime.BoolInterpolator.Instance);
			global::Normal.Realtime.InterpolatorResolver.Register(global::Normal.Realtime.ByteInterpolator.Instance);
			global::Normal.Realtime.InterpolatorResolver.Register(global::Normal.Realtime.SByteInterpolator.Instance);
			global::Normal.Realtime.InterpolatorResolver.Register(global::Normal.Realtime.UShortInterpolator.Instance);
			global::Normal.Realtime.InterpolatorResolver.Register(global::Normal.Realtime.ShortInterpolator.Instance);
			global::Normal.Realtime.InterpolatorResolver.Register(global::Normal.Realtime.UIntInterpolator.Instance);
			global::Normal.Realtime.InterpolatorResolver.Register(global::Normal.Realtime.IntInterpolator.Instance);
			global::Normal.Realtime.InterpolatorResolver.Register(global::Normal.Realtime.ULongInterpolator.Instance);
			global::Normal.Realtime.InterpolatorResolver.Register(global::Normal.Realtime.LongInterpolator.Instance);
			global::Normal.Realtime.InterpolatorResolver.Register(global::Normal.Realtime.FloatInterpolator.Instance);
			global::Normal.Realtime.InterpolatorResolver.Register(global::Normal.Realtime.DoubleInterpolator.Instance);
		}
	}
}
