using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using AOT;
using UnityEngine.XR.Management;
using UnityEngine.XR.OpenXR.Features;

namespace UnityEngine.XR.OpenXR
{
	public class OpenXRLoaderBase : XRLoaderHelper
	{
		internal enum LoaderState
		{
			Uninitialized = 0,
			InitializeAttempted = 1,
			Initialized = 2,
			StartAttempted = 3,
			Started = 4,
			StopAttempted = 5,
			Stopped = 6,
			DeinitializeAttempted = 7
		}

		internal delegate void ReceiveNativeEventDelegate(OpenXRFeature.NativeEvent e, ulong payload);

		private const double k_IdlePollingWaitTimeInSeconds = 0.1;

		private static List<XRDisplaySubsystemDescriptor> s_DisplaySubsystemDescriptors;

		private static List<XRInputSubsystemDescriptor> s_InputSubsystemDescriptors;

		private List<LoaderState> validLoaderInitStates;

		private List<LoaderState> validLoaderStartStates;

		private List<LoaderState> validLoaderStopStates;

		private List<LoaderState> validLoaderDeinitStates;

		private List<LoaderState> runningStates;

		private OpenXRFeature.NativeEvent currentOpenXRState;

		private bool actionSetsAttached;

		private UnhandledExceptionEventHandler unhandledExceptionHandler;

		internal bool DisableValidationChecksOnEnteringPlaymode;

		private double lastPollCheckTime;

		private const string LibraryName = "UnityOpenXR";

		internal static OpenXRLoaderBase Instance { get; private set; }

		internal LoaderState currentLoaderState { get; private set; }

		internal XRDisplaySubsystem displaySubsystem => null;

		internal XRInputSubsystem inputSubsystem => null;

		private bool isInitialized => false;

		private bool isStarted => false;

		private static void ExceptionHandler(object sender, UnhandledExceptionEventArgs args)
		{
		}

		public override bool Initialize()
		{
			return false;
		}

		private bool InitializeInternal()
		{
			return false;
		}

		private bool CreateSubsystems()
		{
			return false;
		}

		internal void ProcessOpenXRMessageLoop()
		{
		}

		public override bool Start()
		{
			return false;
		}

		private bool StartInternal()
		{
			return false;
		}

		public override bool Stop()
		{
			return false;
		}

		private void StopInternal()
		{
		}

		public override bool Deinitialize()
		{
			return false;
		}

		internal new void CreateSubsystem<TDescriptor, TSubsystem>(List<TDescriptor> descriptors, string id) where TDescriptor : ISubsystemDescriptor where TSubsystem : ISubsystem
		{
		}

		internal new void StartSubsystem<T>() where T : class, ISubsystem
		{
		}

		internal new void StopSubsystem<T>() where T : class, ISubsystem
		{
		}

		internal new void DestroySubsystem<T>() where T : class, ISubsystem
		{
		}

		private void SetApplicationInfo()
		{
		}

		internal static byte[] StringToWCHAR_T(string s)
		{
			return null;
		}

		private bool LoadOpenXRSymbols()
		{
			return false;
		}

		private void RequestOpenXRFeatures()
		{
		}

		private static void DebugLogEnabledSpecExtensions()
		{
		}

		[MonoPInvokeCallback(typeof(ReceiveNativeEventDelegate))]
		private static void ReceiveNativeEvent(OpenXRFeature.NativeEvent e, ulong payload)
		{
		}

		internal static void RegisterOpenXRCallbacks()
		{
		}

		[PreserveSig]
		internal static extern bool Internal_LoadOpenXRLibrary(byte[] loaderPath);

		[PreserveSig]
		internal static extern void Internal_UnloadOpenXRLibrary();

		[PreserveSig]
		private static extern void Internal_SetCallbacks(ReceiveNativeEventDelegate callback);

		[PreserveSig]
		private static extern void Internal_SetApplicationInfo(string applicationName, string applicationVersion, uint applicationVersionHash, string engineVersion);

		[PreserveSig]
		internal static extern void Internal_RequestExitSession();

		[PreserveSig]
		internal static extern bool Internal_InitializeSession();

		[PreserveSig]
		internal static extern bool Internal_CreateSessionIfNeeded();

		[PreserveSig]
		internal static extern void Internal_BeginSession();

		[PreserveSig]
		internal static extern void Internal_EndSession();

		[PreserveSig]
		internal static extern void Internal_DestroySession();

		[PreserveSig]
		private static extern void Internal_PumpMessageLoop();

		[PreserveSig]
		internal static extern void Internal_SetSuccessfullyInitialized(bool value);

		[PreserveSig]
		internal static extern bool Internal_RequestEnableExtensionString(string extensionString);
	}
}
