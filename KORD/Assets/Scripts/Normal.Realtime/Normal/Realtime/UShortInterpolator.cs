using System;
using System.Runtime.CompilerServices;

namespace Normal.Realtime
{
	public class UShortInterpolator : IInterpolator<ushort>, IInterpolator
	{
		public static readonly UShortInterpolator Instance;

		public Type valueType
		{
			get
			{
				// Rebuilt from native code (token 0x0600032E, RVA 0x24ED044)
				return typeof(ushort);
			}
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public ushort Interpolate(in ushort a, in ushort b, float t)
		{
			// Rebuilt from native code (token 0x0600032F, RVA 0x24ED0B0)
			return (ushort)((!(t < 0) ? Math.Min(t, 1f) : 0) * ((float)(uint)b - (float)(uint)a) + (float)(uint)a < 0 ? (int)((!(t < 0) ? Math.Min(t, 1f) : 0) * ((float)(uint)b - (float)(uint)a) + (float)(uint)a) : (int)((!(t < 0) ? Math.Min(t, 1f) : 0) * ((float)(uint)b - (float)(uint)a) + (float)(uint)a));
		}

		ushort IInterpolator<ushort>.Interpolate(in ushort a, in ushort b, float t)
		{
			return 0;
		}

		static UShortInterpolator()
		{
			// Rebuilt from native code (token 0x06000331, RVA 0x24ED0F8)
			global::Normal.Realtime.UShortInterpolator.Instance = new global::Normal.Realtime.UShortInterpolator();
		}
	}
}
