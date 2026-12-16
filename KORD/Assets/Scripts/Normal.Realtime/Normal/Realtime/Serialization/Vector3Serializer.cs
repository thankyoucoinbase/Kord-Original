using System.Runtime.InteropServices;
using UnityEngine;

namespace Normal.Realtime.Serialization
{
	[StructLayout((LayoutKind)0, Size = 1)]
	public readonly struct Vector3Serializer : ISerializer<Vector3>, ISerializer
	{
		private const int __length = 12;

		public int Length(Vector3 value)
		{
			// Rebuilt from native code (token 0x06000B71, RVA 0x2535974)
			return global::Normal.Realtime.Serialization.WriteStream.WriteRawVarint32Length(12) + 12;
		}

		public void Write(ref WriteStream stream, Vector3 value)
		{
		}

		public void Read(ref ReadStream stream, ref Vector3 value)
		{
		}
	}
}
