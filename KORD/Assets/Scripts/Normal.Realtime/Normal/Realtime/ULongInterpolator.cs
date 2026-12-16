using System;
using System.Runtime.CompilerServices;

namespace Normal.Realtime
{
	public class ULongInterpolator : IInterpolator<ulong>, IInterpolator
	{
		public static readonly ULongInterpolator Instance;

		public Type valueType
		{
			get
			{
				// Rebuilt from native code (token 0x06000342, RVA 0x24ED5F4)
				return typeof(ulong);
			}
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public ulong Interpolate(in ulong a, in ulong b, float t)
		{
			// Rebuilt from native code (token 0x06000343, RVA 0x24ED660)
			var decimal2 = (Decimal)a;
			return (ulong)(decimal2 + (((Decimal)b) - decimal2) * ((Decimal)(!(t < 0) ? Math.Min(t, 1f) : 0)));
		}

		ulong IInterpolator<ulong>.Interpolate(in ulong a, in ulong b, float t)
		{
			return 0uL;
		}

		static ULongInterpolator()
		{
			// Rebuilt from native code (token 0x06000345, RVA 0x24ED7A4)
			global::Normal.Realtime.ULongInterpolator.Instance = new global::Normal.Realtime.ULongInterpolator();
		}
	}
}
