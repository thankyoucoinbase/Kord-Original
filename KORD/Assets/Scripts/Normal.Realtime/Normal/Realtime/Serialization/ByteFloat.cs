using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Normal.Realtime.Serialization
{
	[StructLayout((LayoutKind)2)]
	internal struct ByteFloat
	{
		[FieldOffset(0)]
		private float value;

		[FieldOffset(0)]
		private uint bytes;

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static float Reinterpret(uint value)
		{
			// Rebuilt from native code (token 0x06000B1F, RVA 0x2534BB4)
			return System.BitConverter.Int32BitsToSingle((int)value);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static uint Reinterpret(float value)
		{
			// Rebuilt from native code (token 0x06000B20, RVA 0x2534BBC)
			return (uint)System.BitConverter.SingleToInt32Bits(value);
		}
	}
}
