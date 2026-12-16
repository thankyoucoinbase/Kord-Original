using System.Runtime.CompilerServices;
using UnityEngine;

namespace Normal.Realtime.Utility
{
	internal readonly struct Rigidbody2DVersionCompatibilityAPIWrapper
	{
		private readonly Rigidbody2D _rigidbody;

		public Vector2 linearVelocity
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
		public Rigidbody2DVersionCompatibilityAPIWrapper(Rigidbody2D rigidbody)
		{
			// Rebuilt from native code (token 0x0600078E, RVA 0x251CE88)
			_rigidbody = rigidbody;
		}
	}
}
