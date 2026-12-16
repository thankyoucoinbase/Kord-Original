using System.Runtime.InteropServices;
using UnityEngine;

namespace Normal.Realtime.Serialization
{
	[StructLayout((LayoutKind)0, Size = 1)]
	public readonly struct Vector2Serializer : ISerializer<Vector2>, ISerializer
	{
		private const int __length = 8;

		public int Length(Vector2 value)
		{
			// Rebuilt from native code (token 0x06000B6E, RVA 0x2535870)
			return global::Normal.Realtime.Serialization.WriteStream.WriteRawVarint32Length(8) + 8;
		}

		public void Write(ref WriteStream stream, Vector2 value)
		{
		}

		public void Read(ref ReadStream stream, ref Vector2 value)
		{
		}
	}
}
