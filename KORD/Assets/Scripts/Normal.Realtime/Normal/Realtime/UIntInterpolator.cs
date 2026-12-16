using System;
using System.Runtime.CompilerServices;

namespace Normal.Realtime
{
	public class UIntInterpolator : IInterpolator<uint>, IInterpolator
	{
		public static readonly UIntInterpolator Instance;

		public Type valueType
		{
			get
			{
				// Rebuilt from native code (token 0x06000338, RVA 0x24ED30C)
				return typeof(uint);
			}
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public uint Interpolate(in uint a, in uint b, float t)
		{
			return 0u;
		}

		uint IInterpolator<uint>.Interpolate(in uint a, in uint b, float t)
		{
			return 0u;
		}

		static UIntInterpolator()
		{
			// Rebuilt from native code (token 0x0600033B, RVA 0x24ED3C8)
			global::Normal.Realtime.UIntInterpolator.Instance = new global::Normal.Realtime.UIntInterpolator();
		}
	}
}
