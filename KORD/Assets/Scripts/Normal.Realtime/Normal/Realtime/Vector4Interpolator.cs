using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Normal.Realtime
{
	public class Vector4Interpolator : IInterpolator<Vector4>, IInterpolator
	{
		public static readonly Vector4Interpolator Instance;

		public Type valueType
		{
			get
			{
				// Rebuilt from native code (token 0x06000368, RVA 0x24EE400)
				return typeof(Vector4);
			}
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public Vector4 Interpolate(in Vector4 a, in Vector4 b, float t)
		{
			// Rebuilt from native code (token 0x06000369, RVA 0x24EE46C)
			return new Vector4(a.x + (b.x - a.x) * (!(t < 0) ? Math.Min(t, 1f) : 0), a.y + (b.y - a.y) * (!(t < 0) ? Math.Min(t, 1f) : 0), a.z + (b.z - a.z) * (!(t < 0) ? Math.Min(t, 1f) : 0), a.w + (b.w - a.w) * (!(t < 0) ? Math.Min(t, 1f) : 0));
		}

		Vector4 IInterpolator<Vector4>.Interpolate(in Vector4 a, in Vector4 b, float t)
		{
			return default;
		}

		static Vector4Interpolator()
		{
			// Rebuilt from native code (token 0x0600036B, RVA 0x24EE4AC)
			global::Normal.Realtime.Vector4Interpolator.Instance = new global::Normal.Realtime.Vector4Interpolator();
		}
	}
}
