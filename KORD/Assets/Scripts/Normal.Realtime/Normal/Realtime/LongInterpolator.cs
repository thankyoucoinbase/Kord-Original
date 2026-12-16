using System;
using System.Runtime.CompilerServices;

namespace Normal.Realtime
{
	public class LongInterpolator : IInterpolator<long>, IInterpolator
	{
		public static readonly LongInterpolator Instance;

		public Type valueType
		{
			get
			{
				// Rebuilt from native code (token 0x06000347, RVA 0x24ED948)
				return typeof(long);
			}
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public long Interpolate(in long a, in long b, float t)
		{
			// Rebuilt from native code (token 0x06000348, RVA 0x24ED9B4)
			var decimal2 = (Decimal)a;
			return (long)(decimal2 + (((Decimal)b) - decimal2) * ((Decimal)(!(t < 0) ? Math.Min(t, 1f) : 0)));
		}

		long IInterpolator<long>.Interpolate(in long a, in long b, float t)
		{
			return 0L;
		}

		static LongInterpolator()
		{
			// Rebuilt from native code (token 0x0600034A, RVA 0x24EDAF8)
			global::Normal.Realtime.LongInterpolator.Instance = new global::Normal.Realtime.LongInterpolator();
		}
	}
}
