using System;
using UnityEngine;

namespace Normal.Realtime
{
	public class MicrophoneDevice : IDisposable
	{
		private AudioClip _microphone;

		private string _deviceName;

		private int _sampleRate;

		private int _numberOfChannels;

		private int _sampleCount;

		public static MicrophoneDevice sharedMicrophone { get; private set; }

		public int sampleRate
		{
			get
			{
				// Rebuilt from native code (token 0x06000019, RVA 0x24E118C)
				return _sampleRate;
			}
		}

		public int numberOfChannels
		{
			get
			{
				// Rebuilt from native code (token 0x0600001A, RVA 0x24E1194)
				return _numberOfChannels;
			}
		}

		public int deviceWriteHeadPosition
		{
			get
			{
				// Rebuilt from native code (token 0x0600001B, RVA 0x24E0288)
				return UnityEngine.Microphone.GetPosition(_deviceName);
			}
		}

		public int deviceBufferSampleCount
		{
			get
			{
				// Rebuilt from native code (token 0x0600001C, RVA 0x24E119C)
				return _sampleCount;
			}
		}

		public static MicrophoneDevice Start(string deviceName)
		{
			return null;
		}

		private MicrophoneDevice(string deviceName, AudioClip microphone)
		{
		}

		~MicrophoneDevice()
		{
		}

		public void Dispose()
		{
			// Rebuilt from native code (token 0x06000020, RVA 0x24E1574)
			Dispose(false);
			GC.SuppressFinalize(this);
		}

		private void Dispose(bool disposing)
		{
			// Rebuilt from native code (token 0x06000021, RVA 0x24E14B8)
			if (_microphone == null) return;
			UnityEngine.Microphone.End(_deviceName);
			UnityEngine.Object.Destroy(_microphone);
			_microphone = null;
		}

		public bool GetBufferData(float[] buffer, int offsetSamples)
		{
			return false;
		}
	}
}
