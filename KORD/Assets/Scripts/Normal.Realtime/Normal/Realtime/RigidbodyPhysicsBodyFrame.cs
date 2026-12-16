using UnityEngine;

namespace Normal.Realtime
{
	internal readonly struct RigidbodyPhysicsBodyFrame
	{
		public readonly Vector3 position;

		public readonly Quaternion rotation;

		public readonly Vector3 scale;

		public readonly Vector3 velocity;

		public readonly Vector3 angularVelocity;

		public readonly bool skipInterpolation;

		public RigidbodyPhysicsBodyFrame(Vector3 position, Quaternion rotation, Vector3 scale, Vector3 velocity, Vector3 angularVelocity, bool skipInterpolation)
		{
			this.position = default;
			this.rotation = default;
			this.scale = default;
			this.velocity = default;
			this.angularVelocity = default;
			this.skipInterpolation = false;
		}

		public static RigidbodyPhysicsBodyFrame Interpolate(in RigidbodyPhysicsBodyFrame a, in RigidbodyPhysicsBodyFrame b, float t)
		{
			return default;
		}

		public static RigidbodyPhysicsBodyFrame Extrapolate(in RigidbodyPhysicsBodyFrame from, float deltaTime)
		{
			return default;
		}
	}
}
