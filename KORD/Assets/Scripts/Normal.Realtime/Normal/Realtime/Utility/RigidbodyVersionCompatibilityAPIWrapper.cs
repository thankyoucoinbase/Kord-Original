using System.Runtime.CompilerServices;
using UnityEngine;

namespace Normal.Realtime.Utility
{
	internal readonly struct RigidbodyVersionCompatibilityAPIWrapper
	{
		private readonly Rigidbody _rigidbody;

		public Vector3 linearVelocity
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return default;
			}
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			set
			{
			}
		}

		public float linearDamping
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return 0f;
			}
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			set
			{
			}
		}

		public float angularDamping
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return 0f;
			}
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			set
			{
			}
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public RigidbodyVersionCompatibilityAPIWrapper(Rigidbody rigidbody)
		{
			// Rebuilt from native code (token 0x06000787, RVA 0x251CDD8)
			_rigidbody = rigidbody;
		}
	}
}
