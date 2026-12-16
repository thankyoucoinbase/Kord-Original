using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Normal.Realtime
{
	public class QuaternionLinearInterpolator : IInterpolator<Quaternion>, IInterpolator
	{
		public static readonly QuaternionLinearInterpolator Instance;

		public Type valueType
		{
			get
			{
				// Rebuilt from native code (token 0x06000372, RVA 0x24EE690)
				return typeof(Quaternion);
			}
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public Quaternion Interpolate(in Quaternion a, in Quaternion b, float t)
		{
			// Rebuilt from native code (token 0x06000373, RVA 0x24EE6FC)
			return Quaternion.Lerp(a, b, t);
		}

		Quaternion IInterpolator<Quaternion>.Interpolate(in Quaternion a, in Quaternion b, float t)
		{
			return default;
		}

		static QuaternionLinearInterpolator()
		{
			// Rebuilt from native code (token 0x06000375, RVA 0x24EE738)
			global::Normal.Realtime.QuaternionLinearInterpolator.Instance = new global::Normal.Realtime.QuaternionLinearInterpolator();
		}
	}
}
