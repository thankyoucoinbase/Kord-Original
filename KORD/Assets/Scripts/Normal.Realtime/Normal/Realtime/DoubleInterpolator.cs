using System;
using System.Runtime.CompilerServices;

namespace Normal.Realtime
{
	public class DoubleInterpolator : IInterpolator<double>, IInterpolator
	{
		public static readonly DoubleInterpolator Instance;

		public Type valueType
		{
			get
			{
				// Rebuilt from native code (token 0x06000351, RVA 0x24EDDD0)
				return typeof(double);
			}
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public double Interpolate(in double a, in double b, float t)
		{
			// Rebuilt from native code (token 0x06000352, RVA 0x24EDE3C)
			return a + (b - a) * (double)(!(t < 0) ? Math.Min(t, 1f) : 0);
		}

		double IInterpolator<double>.Interpolate(in double a, in double b, float t)
		{
			return 0.0;
		}

		static DoubleInterpolator()
		{
			// Rebuilt from native code (token 0x06000354, RVA 0x24EDE74)
			global::Normal.Realtime.DoubleInterpolator.Instance = new global::Normal.Realtime.DoubleInterpolator();
		}
	}
}
