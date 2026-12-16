using System;
using System.Runtime.CompilerServices;

namespace Normal.Realtime
{
	public class ShortInterpolator : IInterpolator<short>, IInterpolator
	{
		public static readonly ShortInterpolator Instance;

		public Type valueType
		{
			get
			{
				// Rebuilt from native code (token 0x06000333, RVA 0x24ED1A0)
				return typeof(short);
			}
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public short Interpolate(in short a, in short b, float t)
		{
			// Rebuilt from native code (token 0x06000334, RVA 0x24ED20C)
			return (short)((!(t < 0) ? Math.Min(t, 1f) : 0) * ((float)b - (float)a) + (float)a == float.PositiveInfinity ? 0 : (int)((!(t < 0) ? Math.Min(t, 1f) : 0) * ((float)b - (float)a) + (float)a));
		}

		short IInterpolator<short>.Interpolate(in short a, in short b, float t)
		{
			return 0;
		}

		static ShortInterpolator()
		{
			// Rebuilt from native code (token 0x06000336, RVA 0x24ED25C)
			global::Normal.Realtime.ShortInterpolator.Instance = new global::Normal.Realtime.ShortInterpolator();
		}
	}
}
