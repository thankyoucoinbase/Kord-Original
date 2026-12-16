using System.Runtime.CompilerServices;

namespace Normal.Realtime
{
	internal static class MathEx
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static double Lerp(double a, double b, float t)
		{
			// Rebuilt from native code (token 0x06000356, RVA 0x24EDF0C)
			return (b - a) * (double)(!(t < 0) ? System.Math.Min(t, 1f) : 0) + a;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static decimal Lerp(decimal a, decimal b, float t)
		{
			// Rebuilt from native code (token 0x06000357, RVA 0x24EDF34)
			return a + (b - a) * ((System.Decimal)(!(t < 0) ? System.Math.Min(t, 1f) : 0));
		}
	}
}
