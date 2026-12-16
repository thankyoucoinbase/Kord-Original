using System;
using System.Runtime.InteropServices;
using UnityEngine;

namespace Unity.XR.Oculus
{
	public static class NativeMethods
	{
		internal struct UserDefinedSettings
		{
			public ushort sharedDepthBuffer;

			public ushort dashSupport;

			public ushort stereoRenderingMode;

			public ushort colorSpace;

			public ushort lowOverheadMode;

			public ushort optimizeBufferDiscards;

			public ushort symmetricProjection;

			public ushort subsampledLayout;

			public ushort lateLatching;

			public ushort lateLatchingDebug;

			public ushort enableTrackingOriginStageMode;

			public ushort spaceWarp;

			public ushort depthSubmission;

			public ushort foveatedRenderingMethod;
		}

		internal struct EnvironmentDepthFrameDescInternal
		{
			public bool isValid;

			public double createTime;

			public double predictedDisplayTime;

			public int swapchainIndex;

			public Vector3 createPoseLocation;

			public Vector4 createPoseRotation;

			public float fovLeftAngle;

			public float fovRightAngle;

			public float fovTopAngle;

			public float fovDownAngle;

			public float nearZ;

			public float farZ;

			public float minDepth;

			public float maxDepth;
		}

		internal struct EnvironmentDepthCreateParamsInternal
		{
			public bool removeHands;
		}

		private static class Internal
		{
			[PreserveSig]
			internal static extern void SetColorScale(float x, float y, float z, float w);

			[PreserveSig]
			internal static extern void SetColorOffset(float x, float y, float z, float w);

			[PreserveSig]
			internal static extern bool GetIsSupportedDevice();

			[PreserveSig]
			internal static extern bool LoadOVRPlugin(string ovrpPath);

			[PreserveSig]
			internal static extern void UnloadOVRPlugin();

			[PreserveSig]
			internal static extern void SetUserDefinedSettings(UserDefinedSettings settings);

			[PreserveSig]
			internal static extern int SetCPULevel(int cpuLevel);

			[PreserveSig]
			internal static extern int SetGPULevel(int gpuLevel);

			[PreserveSig]
			internal static extern void GetOVRPVersion(byte[] version);

			[PreserveSig]
			internal static extern void EnablePerfMetrics(bool enable);

			[PreserveSig]
			internal static extern void EnableAppMetrics(bool enable);

			[PreserveSig]
			internal static extern bool SetDeveloperModeStrict(bool active);

			[PreserveSig]
			internal static extern bool GetAppHasInputFocus();

			[PreserveSig]
			internal static extern bool GetBoundaryConfigured();

			[PreserveSig]
			internal static extern bool GetBoundaryDimensions(Boundary.BoundaryType boundaryType, out Vector3 dimensions);

			[PreserveSig]
			internal static extern bool GetBoundaryVisible();

			[PreserveSig]
			internal static extern void SetBoundaryVisible(bool boundaryVisible);

			[PreserveSig]
			internal static extern bool GetAppShouldQuit();

			[PreserveSig]
			internal static extern bool GetDisplayAvailableFrequencies(IntPtr ptr, ref int numFrequencies);

			[PreserveSig]
			internal static extern bool SetDisplayFrequency(float refreshRate);

			[PreserveSig]
			internal static extern bool GetDisplayFrequency(out float refreshRate);

			[PreserveSig]
			internal static extern SystemHeadset GetSystemHeadsetType();

			[PreserveSig]
			internal static extern bool GetTiledMultiResSupported();

			[PreserveSig]
			internal static extern void SetTiledMultiResLevel(int level);

			[PreserveSig]
			internal static extern int GetTiledMultiResLevel();

			[PreserveSig]
			internal static extern void SetTiledMultiResDynamic(bool isDynamic);

			[PreserveSig]
			internal static extern bool GetEyeTrackedFoveatedRenderingSupported();

			[PreserveSig]
			internal static extern bool GetEyeTrackedFoveatedRenderingEnabled();

			[PreserveSig]
			internal static extern void SetEyeTrackedFoveatedRenderingEnabled(bool isEnabled);

			[PreserveSig]
			internal static extern bool GetShouldRestartSession();

			[PreserveSig]
			internal static extern bool SetupEnvironmentDepth(ref EnvironmentDepthCreateParamsInternal createParams);

			[PreserveSig]
			internal static extern bool SetEnvironmentDepthRendering(bool isEnabled);

			[PreserveSig]
			internal static extern bool ShutdownEnvironmentDepth();

			[PreserveSig]
			internal static extern bool GetEnvironmentDepthTextureId(ref uint id);

			[PreserveSig]
			internal static extern bool GetEnvironmentDepthFrameDesc(ref EnvironmentDepthFrameDescInternal frameDesc, int eye);

			[PreserveSig]
			internal static extern bool SetEnvironmentDepthHandRemoval(bool isEnabled);

			[PreserveSig]
			internal static extern bool GetEnvironmentDepthSupported();

			[PreserveSig]
			internal static extern bool GetEnvironmentDepthHandRemovalSupported();
		}

		internal static void SetColorScale(float x, float y, float z, float w)
		{
		}

		internal static void SetColorOffset(float x, float y, float z, float w)
		{
		}

		internal static bool GetIsSupportedDevice()
		{
			return false;
		}

		internal static bool LoadOVRPlugin(string ovrpPath)
		{
			return false;
		}

		internal static void UnloadOVRPlugin()
		{
		}

		internal static void SetUserDefinedSettings(UserDefinedSettings settings)
		{
		}

		internal static int SetCPULevel(int cpuLevel)
		{
			return 0;
		}

		internal static int SetGPULevel(int gpuLevel)
		{
			return 0;
		}

		internal static void GetOVRPVersion(byte[] version)
		{
		}

		internal static void EnablePerfMetrics(bool enable)
		{
		}

		internal static void EnableAppMetrics(bool enable)
		{
		}

		internal static bool SetDeveloperModeStrict(bool active)
		{
			return false;
		}

		internal static bool GetHasInputFocus()
		{
			return false;
		}

		internal static bool GetBoundaryConfigured()
		{
			return false;
		}

		internal static bool GetBoundaryDimensions(Boundary.BoundaryType boundaryType, out Vector3 dimensions)
		{
			dimensions = default;
			return false;
		}

		internal static bool GetBoundaryVisible()
		{
			return false;
		}

		internal static void SetBoundaryVisible(bool boundaryVisible)
		{
		}

		internal static bool GetAppShouldQuit()
		{
			return false;
		}

		internal static bool GetDisplayAvailableFrequencies(IntPtr ptr, ref int numFrequencies)
		{
			return false;
		}

		internal static bool SetDisplayFrequency(float refreshRate)
		{
			return false;
		}

		internal static bool GetDisplayFrequency(out float refreshRate)
		{
			refreshRate = default;
			return false;
		}

		internal static SystemHeadset GetSystemHeadsetType()
		{
			return SystemHeadset.None;
		}

		internal static bool GetTiledMultiResSupported()
		{
			return false;
		}

		internal static void SetTiledMultiResLevel(int level)
		{
		}

		internal static int GetTiledMultiResLevel()
		{
			return 0;
		}

		internal static void SetTiledMultiResDynamic(bool isDynamic)
		{
		}

		internal static bool GetEyeTrackedFoveatedRenderingSupported()
		{
			return false;
		}

		internal static bool GetEyeTrackedFoveatedRenderingEnabled()
		{
			return false;
		}

		internal static void SetEyeTrackedFoveatedRenderingEnabled(bool isEnabled)
		{
		}

		internal static bool GetShouldRestartSession()
		{
			return false;
		}

		internal static void SetupEnvironmentDepth(Utils.EnvironmentDepthCreateParams createParams)
		{
		}

		internal static void SetEnvironmentDepthRendering(bool isEnabled)
		{
		}

		internal static void ShutdownEnvironmentDepth()
		{
		}

		internal static bool GetEnvironmentDepthTextureId(ref uint id)
		{
			return false;
		}

		internal static Utils.EnvironmentDepthFrameDesc GetEnvironmentDepthFrameDesc(int eye)
		{
			return default;
		}

		internal static bool SetEnvironmentDepthHandRemoval(bool isEnabled)
		{
			return false;
		}

		internal static bool GetEnvironmentDepthSupported()
		{
			return false;
		}

		internal static bool GetEnvironmentDepthHandRemovalSupported()
		{
			return false;
		}
	}
}
