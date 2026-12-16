using System.Runtime.InteropServices;

namespace UnityEngine.XR.OpenXR
{
	public static class OpenXRUtility
	{
		private const string LibraryName = "UnityOpenXR";

		public static bool IsSessionFocused => false;

		public static bool IsUserPresent => false;

		private static Pose Inverse(Pose p)
		{
			return default;
		}

		public static Pose ComputePoseToWorldSpace(Transform t, Camera camera)
		{
			return default;
		}

		[PreserveSig]
		private static extern bool Internal_IsSessionFocused();

		[PreserveSig]
		private static extern bool Internal_GetUserPresence();
	}
}
