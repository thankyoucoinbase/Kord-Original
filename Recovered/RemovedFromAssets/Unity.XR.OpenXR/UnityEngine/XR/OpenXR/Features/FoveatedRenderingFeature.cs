using System;
using System.Runtime.InteropServices;

namespace UnityEngine.XR.OpenXR.Features
{
	public class FoveatedRenderingFeature : OpenXRFeature
	{
		public const string featureId = "com.unity.openxr.feature.foveatedrendering";

		private const string Library = "UnityOpenXR";

		protected internal override bool OnInstanceCreate(ulong instance)
		{
			return false;
		}

		protected internal override IntPtr HookGetInstanceProcAddr(IntPtr func)
		{
			return (IntPtr)0;
		}

		[PreserveSig]
		private static extern IntPtr Internal_Unity_intercept_xrGetInstanceProcAddr(IntPtr func);

		[PreserveSig]
		private static extern void Internal_Unity_SetUseFoveatedRenderingLegacyMode(bool value);

		[PreserveSig]
		internal static extern bool Internal_Unity_GetUseFoveatedRenderingLegacyMode();
	}
}
