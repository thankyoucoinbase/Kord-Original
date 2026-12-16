using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AOT;
using UnityEngine.XR.OpenXR.Features.Extensions.PerformanceSettings;
using UnityEngine.XR.OpenXR.NativeTypes;

namespace UnityEngine.XR.OpenXR.Features.Mock
{
	public class MockRuntime : OpenXRFeature
	{
		public enum ScriptEvent
		{
			Unknown = 0,
			EndFrame = 1,
			HapticImpulse = 2,
			HapticStop = 3
		}

		public delegate void ScriptEventDelegate(ScriptEvent evt, ulong param);

		public delegate XrResult BeforeFunctionDelegate(string functionName);

		public delegate void AfterFunctionDelegate(string functionName, XrResult result);

		private static Dictionary<string, AfterFunctionDelegate> s_AfterFunctionCallbacks;

		private static Dictionary<string, BeforeFunctionDelegate> s_BeforeFunctionCallbacks;

		[CompilerGenerated]
		private static ScriptEventDelegate m_onScriptEvent;

		public const string featureId = "com.unity.openxr.feature.mockruntime";

		public bool ignoreValidationErrors;

		private const string extLib = "mock_api";

		public static MockRuntime Instance => null;

		public static event ScriptEventDelegate onScriptEvent
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		[MonoPInvokeCallback(typeof(ScriptEventDelegate))]
		private static void ReceiveScriptEvent(ScriptEvent evt, ulong param)
		{
		}

		[MonoPInvokeCallback(typeof(BeforeFunctionDelegate))]
		private static XrResult BeforeFunctionCallback(string function)
		{
			return XrResult.Success;
		}

		[MonoPInvokeCallback(typeof(BeforeFunctionDelegate))]
		private static void AfterFunctionCallback(string function, XrResult result)
		{
		}

		public static void SetFunctionCallback(string function, BeforeFunctionDelegate beforeCallback, AfterFunctionDelegate afterCallback)
		{
		}

		public static void SetFunctionCallback(string function, BeforeFunctionDelegate beforeCallback)
		{
		}

		public static void SetFunctionCallback(string function, AfterFunctionDelegate afterCallback)
		{
		}

		public static BeforeFunctionDelegate GetBeforeFunctionCallback(string function)
		{
			return null;
		}

		public static AfterFunctionDelegate GetAfterFunctionCallback(string function)
		{
			return null;
		}

		public static void ClearFunctionCallbacks()
		{
		}

		public static void ResetDefaults()
		{
		}

		protected internal override void OnInstanceDestroy(ulong instance)
		{
		}

		[PreserveSig]
		public static extern IntPtr HookCreateInstance(IntPtr func);

		[PreserveSig]
		public static extern void SetKeepFunctionCallbacks(bool value);

		[PreserveSig]
		public static extern void SetViewPose(XrViewConfigurationType viewConfigurationType, int viewIndex, Vector3 position, Quaternion orientation, Vector4 fov);

		[PreserveSig]
		public static extern void SetViewState(XrViewConfigurationType viewConfigurationType, XrViewStateFlags viewStateFlags);

		[PreserveSig]
		public static extern void SetSpace(XrReferenceSpaceType referenceSpace, Vector3 position, Quaternion orientation, XrSpaceLocationFlags locationFlags);

		[PreserveSig]
		public static extern void SetSpace(ulong actionHandle, Vector3 position, Quaternion orientation, XrSpaceLocationFlags locationFlags);

		[PreserveSig]
		private static extern XrResult Internal_RegisterScriptEventCallback(ScriptEventDelegate callback);

		[PreserveSig]
		private static extern bool Internal_TransitionToState(XrSessionState state, bool forceTransition);

		[PreserveSig]
		private static extern XrSessionState Internal_GetSessionState();

		[PreserveSig]
		public static extern void RequestExitSession();

		[PreserveSig]
		public static extern void CauseInstanceLoss();

		[PreserveSig]
		public static extern void CauseUserPresenceChange(bool hasUserPresent);

		[PreserveSig]
		internal static extern void SetReferenceSpaceBounds(XrReferenceSpaceType referenceSpace, Vector2 bounds);

		[PreserveSig]
		internal static extern void GetEndFrameStats(out int primaryLayerCount, out int secondaryLayerCount);

		[PreserveSig]
		internal static extern void ActivateSecondaryView(XrViewConfigurationType viewConfigurationType, bool activate);

		[PreserveSig]
		private static extern void MockRuntime_RegisterFunctionCallbacks(BeforeFunctionDelegate hookBefore, AfterFunctionDelegate hookAfter);

		[PreserveSig]
		internal static extern void MetaPerformanceMetrics_SeedCounterOnce_Float(string xrPathString, float value, uint unit);

		[PreserveSig]
		internal static extern void PerformanceSettings_CauseNotification(PerformanceDomain domain, PerformanceSubDomain subDomain, PerformanceNotificationLevel level);

		[PreserveSig]
		internal static extern PerformanceLevelHint PerformanceSettings_GetPerformanceLevelHint(PerformanceDomain domain);
	}
}
