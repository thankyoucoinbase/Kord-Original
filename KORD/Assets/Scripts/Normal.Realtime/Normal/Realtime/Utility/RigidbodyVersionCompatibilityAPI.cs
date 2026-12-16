using System.Runtime.CompilerServices;
using UnityEngine;

namespace Normal.Realtime.Utility
{
	internal static class RigidbodyVersionCompatibilityAPI
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static RigidbodyVersionCompatibilityAPIWrapper VersionCompatibilityAPI(this Rigidbody rigidbody)
		{
			return default;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Rigidbody2DVersionCompatibilityAPIWrapper VersionCompatibilityAPI(this Rigidbody2D rigidbody)
		{
			return default;
		}
	}
}
