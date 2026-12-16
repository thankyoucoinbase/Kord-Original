using UnityEngine;

namespace Normal.Utility
{
	public static class SceneDebug
	{
		public static void DrawPoint(Vector3 pos, Quaternion rot, float size, Color color, float duration = 0f, bool depth = false)
		{
		}

		public static void DrawPoint(Vector3 pos, Quaternion rot, float size)
		{
			// Rebuilt from native code (token 0x0600003A, RVA 0x24C8980)
			global::Normal.Utility.SceneDebug.DrawPoint(pos, rot, size, new Color(1f, 0f, 0f, 1f), 0f, false);
		}

		public static void DrawCube(Vector3 pos, Quaternion rot, float size, Color color, float duration = 0f, bool depth = false)
		{
			// Rebuilt from native code (token 0x0600003B, RVA 0x24C89AC)
			var matrix4x4 = Matrix4x4.TRS(pos, rot, Vector3.one);
			var vector3 = matrix4x4.MultiplyPoint3x4(new Vector3(size * 0.5f, size * 0.5f, size * 0.5f));
			var vector32 = matrix4x4.MultiplyPoint3x4(new Vector3(size * 0.5f, size * 0.5f, -(size * 0.5f)));
			var vector33 = matrix4x4.MultiplyPoint3x4(new Vector3(-(size * 0.5f), size * 0.5f, size * 0.5f));
			var vector34 = matrix4x4.MultiplyPoint3x4(new Vector3(-(size * 0.5f), size * 0.5f, -(size * 0.5f)));
			var vector35 = matrix4x4.MultiplyPoint3x4(new Vector3(size * 0.5f, -(size * 0.5f), size * 0.5f));
			var vector36 = matrix4x4.MultiplyPoint3x4(new Vector3(size * 0.5f, -(size * 0.5f), -(size * 0.5f)));
			var vector37 = matrix4x4.MultiplyPoint3x4(new Vector3(-(size * 0.5f), -(size * 0.5f), size * 0.5f));
			var vector38 = matrix4x4.MultiplyPoint3x4(new Vector3(-(size * 0.5f), -(size * 0.5f), -(size * 0.5f)));
			Debug.DrawLine(vector3, vector33, color, duration, depth);
			Debug.DrawLine(vector3, vector32, color, duration, depth);
			Debug.DrawLine(vector33, vector34, color, duration, depth);
			Debug.DrawLine(vector32, vector34, color, duration, depth);
			Debug.DrawLine(vector3, vector35, color, duration, depth);
			Debug.DrawLine(vector32, vector36, color, duration, depth);
			Debug.DrawLine(vector33, vector37, color, duration, depth);
			Debug.DrawLine(vector34, vector38, color, duration, depth);
			Debug.DrawLine(vector35, vector37, color, duration, depth);
			Debug.DrawLine(vector35, vector36, color, duration, depth);
			Debug.DrawLine(vector37, vector38, color, duration, depth);
			Debug.DrawLine(vector38, vector36, color, duration, depth);
		}

		public static void DrawCube(Vector3 pos, Quaternion rot, float size)
		{
			// Rebuilt from native code (token 0x0600003C, RVA 0x24C8E50)
			global::Normal.Utility.SceneDebug.DrawCube(pos, rot, size, new Color(1f, 0f, 0f, 1f), 0f, false);
		}
	}
}
