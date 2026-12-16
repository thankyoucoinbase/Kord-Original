using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Normal.Realtime
{
	public class ColorInterpolator : IInterpolator<Color>, IInterpolator
	{
		public static readonly ColorInterpolator Instance;

		public Type valueType
		{
			get
			{
				// Rebuilt from native code (token 0x06000359, RVA 0x24EE014)
				return typeof(Color);
			}
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public Color Interpolate(in Color a, in Color b, float t)
		{
			// Rebuilt from native code (token 0x0600035A, RVA 0x24EE080)
			return new Color(a.r + (b.r - a.r) * (!(t < 0) ? Math.Min(t, 1f) : 0), a.g + (b.g - a.g) * (!(t < 0) ? Math.Min(t, 1f) : 0), a.b + (b.b - a.b) * (!(t < 0) ? Math.Min(t, 1f) : 0), a.a + (b.a - a.a) * (!(t < 0) ? Math.Min(t, 1f) : 0));
		}

		Color IInterpolator<Color>.Interpolate(in Color a, in Color b, float t)
		{
			return default;
		}

		static ColorInterpolator()
		{
			// Rebuilt from native code (token 0x0600035C, RVA 0x24EE0C0)
			global::Normal.Realtime.ColorInterpolator.Instance = new global::Normal.Realtime.ColorInterpolator();
		}
	}
}
