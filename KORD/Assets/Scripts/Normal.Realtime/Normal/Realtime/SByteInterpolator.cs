using System;
using System.Runtime.CompilerServices;

namespace Normal.Realtime
{
	public class SByteInterpolator : IInterpolator<sbyte>, IInterpolator
	{
		public static readonly SByteInterpolator Instance;

		public Type valueType
		{
			get
			{
				// Rebuilt from native code (token 0x06000329, RVA 0x24ECED8)
				return typeof(sbyte);
			}
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public sbyte Interpolate(in sbyte a, in sbyte b, float t)
		{
			// Rebuilt from native code (token 0x0600032A, RVA 0x24ECF44)
			return (sbyte)((!(t < 0) ? Math.Min(t, 1f) : 0) * ((float)b - (float)a) + (float)a == float.PositiveInfinity ? 0 : (int)((!(t < 0) ? Math.Min(t, 1f) : 0) * ((float)b - (float)a) + (float)a));
		}

		sbyte IInterpolator<sbyte>.Interpolate(in sbyte a, in sbyte b, float t)
		{
			return 0;
		}

		static SByteInterpolator()
		{
			// Rebuilt from native code (token 0x0600032C, RVA 0x24ECF94)
			global::Normal.Realtime.SByteInterpolator.Instance = new global::Normal.Realtime.SByteInterpolator();
		}
	}
}
