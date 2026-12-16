using System.Runtime.InteropServices;
using UnityEngine;

namespace Normal.Realtime.Serialization
{
	[StructLayout((LayoutKind)0, Size = 1)]
	public readonly struct Vector4Serializer : ISerializer<Vector4>, ISerializer
	{
		private const int __length = 16;

		public int Length(Vector4 value)
		{
			// Rebuilt from native code (token 0x06000B74, RVA 0x2535AC0)
			return global::Normal.Realtime.Serialization.WriteStream.WriteRawVarint32Length(16) + 16;
		}

		public void Write(ref WriteStream stream, Vector4 value)
		{
		}

		public void Read(ref ReadStream stream, ref Vector4 value)
		{
		}
	}
}
