using System.Runtime.InteropServices;
using UnityEngine;

namespace Normal.Realtime.Serialization
{
	[StructLayout((LayoutKind)0, Size = 1)]
	public readonly struct ColorSerializer : ISerializer<Color>, ISerializer
	{
		private const int __length = 16;

		public int Length(Color value)
		{
			// Rebuilt from native code (token 0x06000B7A, RVA 0x2535DC0)
			return global::Normal.Realtime.Serialization.WriteStream.WriteRawVarint32Length(16) + 16;
		}

		public void Write(ref WriteStream stream, Color value)
		{
		}

		public void Read(ref ReadStream stream, ref Color value)
		{
		}
	}
}
