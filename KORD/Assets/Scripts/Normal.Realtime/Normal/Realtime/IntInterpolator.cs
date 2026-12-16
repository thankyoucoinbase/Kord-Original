using System;
using System.Runtime.CompilerServices;

namespace Normal.Realtime
{
	public class IntInterpolator : IInterpolator<int>, IInterpolator
	{
		public static readonly IntInterpolator Instance;

		public Type valueType
		{
			get
			{
				// Rebuilt from native code (token 0x0600033D, RVA 0x24ED478)
				return typeof(int);
			}
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public int Interpolate(in int a, in int b, float t)
		{
			// Rebuilt from native code (token 0x0600033E, RVA 0x24ED4E4)
			return (((double)b - (double)a) * (double)(!(t < 0) ? Math.Min(t, 1f) : 0) + (double)a == double.PositiveInfinity ? -0x80000000 : (int)(((double)b - (double)a) * (double)(!(t < 0) ? Math.Min(t, 1f) : 0) + (double)a));
		}

		int IInterpolator<int>.Interpolate(in int a, in int b, float t)
		{
			return 0;
		}

		static IntInterpolator()
		{
			// Rebuilt from native code (token 0x06000340, RVA 0x24ED53C)
			global::Normal.Realtime.IntInterpolator.Instance = new global::Normal.Realtime.IntInterpolator();
		}
	}
}
