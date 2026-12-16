using System;
using System.Runtime.CompilerServices;

namespace Normal.Realtime
{
	public class ByteInterpolator : IInterpolator<byte>, IInterpolator
	{
		public static readonly ByteInterpolator Instance;

		public Type valueType
		{
			get
			{
				// Rebuilt from native code (token 0x06000324, RVA 0x24ECD7C)
				return typeof(byte);
			}
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public byte Interpolate(in byte a, in byte b, float t)
		{
			// Rebuilt from native code (token 0x06000325, RVA 0x24ECDE8)
			return (byte)((!(t < 0) ? Math.Min(t, 1f) : 0) * ((float)(uint)b - (float)(uint)a) + (float)(uint)a < 0 ? (int)((!(t < 0) ? Math.Min(t, 1f) : 0) * ((float)(uint)b - (float)(uint)a) + (float)(uint)a) : (int)((!(t < 0) ? Math.Min(t, 1f) : 0) * ((float)(uint)b - (float)(uint)a) + (float)(uint)a));
		}

		byte IInterpolator<byte>.Interpolate(in byte a, in byte b, float t)
		{
			return 0;
		}

		static ByteInterpolator()
		{
			// Rebuilt from native code (token 0x06000327, RVA 0x24ECE30)
			global::Normal.Realtime.ByteInterpolator.Instance = new global::Normal.Realtime.ByteInterpolator();
		}
	}
}
