using UnityEngine;

namespace Normal.Utility
{
	public class StaticFunctions
	{
		public static void SetLayerRecursively(GameObject gameObject, int layer)
		{
		}

		public static float CalculateAverageDbForAudioBuffer(float[] audioBuffer, int offset = 0)
		{
			return 0f;
		}

		public static float LinearToDb(float linear)
		{
			// Rebuilt from native code (token 0x0600004F, RVA 0x24CA490)
			if (linear == 0) {
				return -100f;
			}
			return System.MathF.Log10(linear) * 20f;
		}

		public static void SwingTwistDecomposition(Quaternion rotation, Vector3 direction, out Quaternion swing, out Quaternion twist)
		{
			swing = default;
			twist = default;
		}

		private static Vector4 NormalizeQuaternion(Vector4 quaternion)
		{
			// Rebuilt from native code (token 0x06000051, RVA 0x24CA65C)
			float y;
			float x;
			float num;
			float w;
			float z;
			if (!(Mathf.Sqrt(quaternion.w * quaternion.w + (quaternion.z * quaternion.z + (quaternion.x * quaternion.x + quaternion.y * quaternion.y))) < 1e-45f)) {
				y = quaternion.y;
				x = quaternion.x;
				num = Mathf.Sqrt(quaternion.w * quaternion.w + (quaternion.z * quaternion.z + (quaternion.x * quaternion.x + quaternion.y * quaternion.y)));
				w = quaternion.w;
				z = quaternion.z;
			} else {
				var vector4 = global::Normal.Utility.StaticFunctions.StabilizeLengthOfQuaternion(quaternion);
				y = vector4.y;
				x = vector4.x;
				num = Mathf.Sqrt(vector4.w * vector4.w + (vector4.z * vector4.z + (vector4.x * vector4.x + vector4.y * vector4.y)));
				w = vector4.w;
				z = vector4.z;
			}
			return new Vector4(x / num, y / num, z / num, w / num);
		}

		private static Vector4 StabilizeLengthOfQuaternion(Vector4 q)
		{
			// Rebuilt from native code (token 0x06000052, RVA 0x24CA778)
			if (!(Mathf.Abs(q.w) + (Mathf.Abs(q.z) + (Mathf.Abs(q.x) + Mathf.Abs(q.y))) > 0)) {
				return new Vector4(0, 0, 0, 1f);
			}
			return new Vector4(q.x / (Mathf.Abs(q.w) + (Mathf.Abs(q.z) + (Mathf.Abs(q.x) + Mathf.Abs(q.y)))), q.y / (Mathf.Abs(q.w) + (Mathf.Abs(q.z) + (Mathf.Abs(q.x) + Mathf.Abs(q.y)))), q.z / (Mathf.Abs(q.w) + (Mathf.Abs(q.z) + (Mathf.Abs(q.x) + Mathf.Abs(q.y)))), q.w / (Mathf.Abs(q.w) + (Mathf.Abs(q.z) + (Mathf.Abs(q.x) + Mathf.Abs(q.y)))));
		}

		public static double LerpClamped(double a, double b, double t)
		{
			// Rebuilt from native code (token 0x06000053, RVA 0x24CA7C4)
			double local;
			if (t > 1.0) {
				local = 1.0;
			} else if (!(t < 0)) {
				local = t;
			} else {
				local = 0;
			}
			return local * b + (1.0 - local) * a;
		}
	}
}
