using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Normal.Realtime.Serialization
{
	[StructLayout((LayoutKind)2)]
	internal struct ByteDouble
	{
		[FieldOffset(0)]
		private double value;

		[FieldOffset(0)]
		private ulong bytes;

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static double Reinterpret(ulong value)
		{
			// Rebuilt from native code (token 0x06000B21, RVA 0x2534BC4)
			return System.BitConverter.Int64BitsToDouble((long)value);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ulong Reinterpret(double value)
		{
			// Rebuilt from native code (token 0x06000B22, RVA 0x2534BCC)
			return (ulong)System.BitConverter.DoubleToInt64Bits(value);
		}
	}
}
