using System;
using System.Runtime.CompilerServices;

namespace Normal.Realtime
{
	public class FloatInterpolator : IInterpolator<float>, IInterpolator
	{
		public static readonly FloatInterpolator Instance;

		public Type valueType
		{
			get
			{
				// Rebuilt from native code (token 0x0600034C, RVA 0x24EDC9C)
				return typeof(float);
			}
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public float Interpolate(in float a, in float b, float t)
		{
			// Rebuilt from native code (token 0x0600034D, RVA 0x24EDD08)
			return a + (!(t < 0) ? Math.Min(t, 1f) : 0) * (b - a);
		}

		float IInterpolator<float>.Interpolate(in float a, in float b, float t)
		{
			return 0f;
		}

		static FloatInterpolator()
		{
			// Rebuilt from native code (token 0x0600034F, RVA 0x24EDD3C)
			global::Normal.Realtime.FloatInterpolator.Instance = new global::Normal.Realtime.FloatInterpolator();
		}
	}
}
