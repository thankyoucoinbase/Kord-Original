using UnityEngine;

namespace Normal.Realtime
{
	internal readonly struct Rigidbody2DPhysicsBodyFrame
	{
		public readonly Vector3 position;

		public readonly float rotation;

		public readonly Vector3 scale;

		public readonly Vector2 velocity;

		public readonly float angularVelocity;

		public readonly bool skipInterpolation;

		public Rigidbody2DPhysicsBodyFrame(Vector3 position, float rotation, Vector3 scale, Vector2 velocity, float angularVelocity, bool skipInterpolation)
		{
			this.position = default;
			this.rotation = 0f;
			this.scale = default;
			this.velocity = default;
			this.angularVelocity = 0f;
			this.skipInterpolation = false;
		}

		public static Rigidbody2DPhysicsBodyFrame Interpolate(in Rigidbody2DPhysicsBodyFrame a, in Rigidbody2DPhysicsBodyFrame b, float t)
		{
			return default;
		}

		public static Rigidbody2DPhysicsBodyFrame Extrapolate(in Rigidbody2DPhysicsBodyFrame from, float deltaTime)
		{
			return default;
		}
	}
}
