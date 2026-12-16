using System;
using System.Collections.Generic;

namespace Normal.Realtime
{
	public static class InterpolatorResolver
	{
		private static readonly Dictionary<Type, IInterpolator> __interpolators;

		static InterpolatorResolver()
		{
			// Rebuilt from native code (token 0x06000318, RVA 0x24EC3E8)
			global::Normal.Realtime.InterpolatorResolver.__interpolators = new Dictionary<System.Type, global::Normal.Realtime.IInterpolator>();
			global::Normal.Realtime.PrimitiveInterpolators.Register();
			global::Normal.Realtime.UnityEngineInterpolators.Register();
		}

		public static void Register(IInterpolator interpolator)
		{
		}

		public static bool HasInterpolator(Type type)
		{
			return false;
		}

		public static bool HasInterpolator<T>() where T : struct
		{
			// Rebuilt from native code (token 0x0600031B, RVA 0x174AA3C)
			return global::Normal.Realtime.InterpolatorResolver.HasInterpolator(typeof(T));
		}

		public static IInterpolator GetInterpolator(Type type)
		{
			return null;
		}

		public static IInterpolator<T> GetInterpolator<T>() where T : struct
		{
			return null;
		}
	}
}
