using System;
using System.Runtime.CompilerServices;

namespace Normal.Realtime
{
	public class BoolInterpolator : IInterpolator<bool>, IInterpolator
	{
		public static readonly BoolInterpolator Instance;

		public Type valueType
		{
			get
			{
				// Rebuilt from native code (token 0x0600031F, RVA 0x24ECC70)
				return typeof(bool);
			}
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public bool Interpolate(in bool a, in bool b, float t)
		{
			return false;
		}

		bool IInterpolator<bool>.Interpolate(in bool a, in bool b, float t)
		{
			return false;
		}

		static BoolInterpolator()
		{
			// Rebuilt from native code (token 0x06000322, RVA 0x24ECCFC)
			global::Normal.Realtime.BoolInterpolator.Instance = new global::Normal.Realtime.BoolInterpolator();
		}
	}
}
