using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Normal.Realtime
{
	public class QuaternionSphericalInterpolator : IInterpolator<Quaternion>, IInterpolator
	{
		public static readonly QuaternionSphericalInterpolator Instance;

		public Type valueType
		{
			get
			{
				// Rebuilt from native code (token 0x0600036D, RVA 0x24EE54C)
				return typeof(Quaternion);
			}
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public Quaternion Interpolate(in Quaternion a, in Quaternion b, float t)
		{
			// Rebuilt from native code (token 0x0600036E, RVA 0x24EE5B8)
			return Quaternion.Slerp(a, b, t);
		}

		Quaternion IInterpolator<Quaternion>.Interpolate(in Quaternion a, in Quaternion b, float t)
		{
			return default;
		}

		static QuaternionSphericalInterpolator()
		{
			// Rebuilt from native code (token 0x06000370, RVA 0x24EE5F4)
			global::Normal.Realtime.QuaternionSphericalInterpolator.Instance = new global::Normal.Realtime.QuaternionSphericalInterpolator();
		}
	}
}
