using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Normal.Realtime
{
	public class Vector3Interpolator : IInterpolator<Vector3>, IInterpolator
	{
		public static readonly Vector3Interpolator Instance;

		public Type valueType
		{
			get
			{
				// Rebuilt from native code (token 0x06000363, RVA 0x24EE29C)
				return typeof(Vector3);
			}
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public Vector3 Interpolate(in Vector3 a, in Vector3 b, float t)
		{
			// Rebuilt from native code (token 0x06000364, RVA 0x24EE308)
			return new Vector3(a.x + (b.x - a.x) * (!(t < 0) ? Math.Min(t, 1f) : 0), a.y + (b.y - a.y) * (!(t < 0) ? Math.Min(t, 1f) : 0), a.z + (!(t < 0) ? Math.Min(t, 1f) : 0) * (b.z - a.z));
		}

		Vector3 IInterpolator<Vector3>.Interpolate(in Vector3 a, in Vector3 b, float t)
		{
			return default;
		}

		static Vector3Interpolator()
		{
			// Rebuilt from native code (token 0x06000366, RVA 0x24EE354)
			global::Normal.Realtime.Vector3Interpolator.Instance = new global::Normal.Realtime.Vector3Interpolator();
		}
	}
}
