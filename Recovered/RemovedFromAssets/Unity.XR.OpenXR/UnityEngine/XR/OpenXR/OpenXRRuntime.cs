using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace UnityEngine.XR.OpenXR
{
	public static class OpenXRRuntime
	{
		[CompilerGenerated]
		private static Func<bool> m_wantsToQuit;

		[CompilerGenerated]
		private static Func<bool> m_wantsToRestart;

		private const string LibraryName = "UnityOpenXR";

		public static string name => null;

		public static string version => null;

		public static string apiVersion => null;

		public static string pluginVersion => null;

		public static bool retryInitializationOnFormFactorErrors
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static event Func<bool> wantsToQuit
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

		public static event Func<bool> wantsToRestart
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

		public static bool IsExtensionEnabled(string extensionName)
		{
			return false;
		}

		public static uint GetExtensionVersion(string extensionName)
		{
			return 0u;
		}

		public static string[] GetEnabledExtensions()
		{
			return null;
		}

		public static string[] GetAvailableExtensions()
		{
			return null;
		}

		private static bool InvokeEvent(Func<bool> func)
		{
			return false;
		}

		internal static bool ShouldQuit()
		{
			return false;
		}

		internal static bool ShouldRestart()
		{
			return false;
		}

		[PreserveSig]
		private static extern bool Internal_GetRuntimeName(out IntPtr runtimeNamePtr);

		[PreserveSig]
		private static extern bool Internal_GetRuntimeVersion(out ushort major, out ushort minor, out uint patch);

		[PreserveSig]
		private static extern bool Internal_GetAPIVersion(out ushort major, out ushort minor, out uint patch);

		[PreserveSig]
		private static extern bool Internal_GetPluginVersion(out IntPtr pluginVersionPtr);

		[PreserveSig]
		private static extern bool Internal_IsExtensionEnabled(string extensionName);

		[PreserveSig]
		private static extern uint Internal_GetExtensionVersion(string extensionName);

		[PreserveSig]
		private static extern uint Internal_GetEnabledExtensionCount();

		[PreserveSig]
		private static extern bool Internal_GetEnabledExtensionNamePtr(uint index, out IntPtr outName);

		[PreserveSig]
		private static extern void Internal_SetSoftRestartLoopAtInitialization(bool value);

		[PreserveSig]
		private static extern bool Internal_GetSoftRestartLoopAtInitialization();

		private static bool Internal_GetEnabledExtensionName(uint index, out string extensionName)
		{
			extensionName = null;
			return false;
		}

		[PreserveSig]
		private static extern uint Internal_GetAvailableExtensionCount();

		[PreserveSig]
		private static extern bool Internal_GetAvailableExtensionNamePtr(uint index, out IntPtr extensionName);

		private static bool Internal_GetAvailableExtensionName(uint index, out string extensionName)
		{
			extensionName = null;
			return false;
		}

		[PreserveSig]
		private static extern bool Internal_GetLastError(out IntPtr error);

		internal static bool GetLastError(out string error)
		{
			error = null;
			return false;
		}

		internal static void LogLastError()
		{
		}
	}
}
