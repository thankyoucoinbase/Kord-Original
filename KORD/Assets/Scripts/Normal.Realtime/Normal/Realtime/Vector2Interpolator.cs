using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Normal.Realtime
{
	public class Vector2Interpolator : IInterpolator<Vector2>, IInterpolator
	{
		public static readonly Vector2Interpolator Instance;

		public Type valueType
		{
			get
			{
				// Rebuilt from native code (token 0x0600035E, RVA 0x24EE160)
				return typeof(Vector2);
			}
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public Vector2 Interpolate(in Vector2 a, in Vector2 b, float t)
		{
			// Rebuilt from native code (token 0x0600035F, RVA 0x24EE1CC)
			return new Vector2(a.x + (b.x - a.x) * (!(t < 0) ? Math.Min(t, 1f) : 0), a.y + (b.y - a.y) * (!(t < 0) ? Math.Min(t, 1f) : 0));
		}

		Vector2 IInterpolator<Vector2>.Interpolate(in Vector2 a, in Vector2 b, float t)
		{
			return default;
		}

		static Vector2Interpolator()
		{
			// Rebuilt from native code (token 0x06000361, RVA 0x24EE204)
			global::Normal.Realtime.Vector2Interpolator.Instance = new global::Normal.Realtime.Vector2Interpolator();
		}
	}
}
