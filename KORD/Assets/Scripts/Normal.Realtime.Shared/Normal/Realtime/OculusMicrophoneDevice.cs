using System;
using System.Reflection;
using System.Runtime.InteropServices;
using Normal.Utility;

namespace Normal.Realtime
{
	public class OculusMicrophoneDevice : IDisposable
	{
		private static Type __oculusPlatformCore;

		private static MethodInfo __IsInitializedMethod;

		public const string OVR_DLL_NAME = "ovrplatformloader";

		private IntPtr _microphone;

		private float[] _readBuffer;

		private RingBuffer<float> _partialBuffer;

		static OculusMicrophoneDevice()
		{
		}

		public static bool IsOculusPlatformAvailable()
		{
			// Rebuilt from native code (token 0x06000024, RVA 0x24E17A0)
			return global::Normal.Realtime.OculusMicrophoneDevice.__oculusPlatformCore != null;
		}

		public static bool IsOculusPlatformInitialized()
		{
			return false;
		}

		[PreserveSig]
		public static extern IntPtr ovr_Microphone_Create();

		[PreserveSig]
		public static extern void ovr_Microphone_Destroy(IntPtr obj);

		[PreserveSig]
		public static extern void ovr_Microphone_Start(IntPtr obj);

		[PreserveSig]
		public static extern void ovr_Microphone_Stop(IntPtr obj);

		[PreserveSig]
		public static extern UIntPtr ovr_Microphone_GetPCMFloat(IntPtr obj, float[] outputBuffer, UIntPtr outputBufferNumElements);

		~OculusMicrophoneDevice()
		{
		}

		public void Dispose()
		{
			// Rebuilt from native code (token 0x0600002D, RVA 0x24E1E90)
			Dispose(false);
			GC.SuppressFinalize(this);
		}

		private void Dispose(bool disposing)
		{
			// Rebuilt from native code (token 0x0600002E, RVA 0x24E1E1C)
			if (_microphone == default) return;
			global::Normal.Realtime.OculusMicrophoneDevice.ovr_Microphone_Destroy(_microphone);
			_microphone = default;
		}

		public void Start()
		{
			// Rebuilt from native code (token 0x0600002F, RVA 0x24E1EF4)
			string text = default;
			if (_microphone != default) {
				try {
					global::Normal.Realtime.OculusMicrophoneDevice.ovr_Microphone_Start(_microphone);
					return;
				} catch (Exception exception) {
					UnityEngine.Debug.LogException(exception);
					text = "Normcore: Failed to start Oculus platform microphone.";
					UnityEngine.Debug.LogError(text); return;
				}
			}
			text = "Normcore: Start called on Oculus microphone device that is not initialized. Did it fail to initialize or was Dispose called?";
			UnityEngine.Debug.LogError(text);
		}

		public void Stop()
		{
			// Rebuilt from native code (token 0x06000030, RVA 0x24E2054)
			if (_microphone == default) return;
			_readBuffer = null;
			_partialBuffer = null;
			try {
				global::Normal.Realtime.OculusMicrophoneDevice.ovr_Microphone_Stop(_microphone);
			} catch (Exception exception) {
				UnityEngine.Debug.LogException(exception);
				UnityEngine.Debug.LogError("Normcore: Failed to stop Oculus platform microphone.");
			}
		}

		public bool GetAudioData(float[] audioData)
		{
			return false;
		}

		public OculusMicrophoneDevice()
		{
			// Rebuilt from native code (token 0x0600002B, RVA 0x24E1BD0)
			nint local = default;
			string text;
			if (!global::Normal.Realtime.OculusMicrophoneDevice.IsOculusPlatformInitialized()) {
				text = "Normcore: Oculus platform is not initialized. OculusMicrophoneDevice will not work properly.";
			} else {
				try {
					var local2 = global::Normal.Realtime.OculusMicrophoneDevice.ovr_Microphone_Create();
					_microphone = local2;
					local = local2;
				} catch (Exception exception) {
					UnityEngine.Debug.LogException(exception);
					UnityEngine.Debug.LogError("Normcore: Failed to initialize Oculus platform microphone.");
					local = _microphone;
				}
				if (local != default) return;
				text = "Normcore: Oculus platform API returned null microphone reference. This is a bug!";
			}
			UnityEngine.Debug.LogError(text);
		}
	}
}
