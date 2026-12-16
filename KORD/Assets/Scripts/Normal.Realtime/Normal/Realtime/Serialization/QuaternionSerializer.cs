using System.Runtime.InteropServices;
using UnityEngine;

namespace Normal.Realtime.Serialization
{
	[StructLayout((LayoutKind)0, Size = 1)]
	public readonly struct QuaternionSerializer : ISerializer<Quaternion>, ISerializer
	{
		private const int __length = 16;

		public int Length(Quaternion value)
		{
			// Rebuilt from native code (token 0x06000B77, RVA 0x2535C40)
			return global::Normal.Realtime.Serialization.WriteStream.WriteRawVarint32Length(16) + 16;
		}

		public void Write(ref WriteStream stream, Quaternion value)
		{
		}

		public void Read(ref ReadStream stream, ref Quaternion value)
		{
		}
	}
}
