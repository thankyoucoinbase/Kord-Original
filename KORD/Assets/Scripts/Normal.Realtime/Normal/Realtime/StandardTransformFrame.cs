using UnityEngine;

namespace Normal.Realtime
{
	internal readonly struct StandardTransformFrame
	{
		public readonly Vector3 position;

		public readonly Quaternion rotation;

		public readonly Vector3 scale;

		public readonly bool skipInterpolation;

		public StandardTransformFrame(Vector3 position, Quaternion rotation, Vector3 scale, bool skipInterpolation)
		{
			this.position = default;
			this.rotation = default;
			this.scale = default;
			this.skipInterpolation = false;
		}

		public static StandardTransformFrame Interpolate(in StandardTransformFrame a, in StandardTransformFrame b, float t)
		{
			return default;
		}
	}
}
