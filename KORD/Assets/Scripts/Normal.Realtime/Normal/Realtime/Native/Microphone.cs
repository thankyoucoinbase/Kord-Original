using System;

namespace Normal.Realtime.Native
{
	public class Microphone : IDisposable
	{
		private IntPtr _nativeMicrophone;

		public static bool PlatformSupported()
		{
			return false;
		}

		~Microphone()
		{
		}

		public void Dispose()
		{
			// Rebuilt from native code (token 0x06000858, RVA 0x2525E7C)
			Dispose(false);
			GC.SuppressFinalize(this);
		}

		private void Dispose(bool disposing)
		{
		}

		public bool Start()
		{
			return false;
		}

		public void Stop()
		{
		}

		public int SampleRate()
		{
			return 0;
		}

		public int Channels()
		{
			return 0;
		}

		public bool GetAudioData(float[] audioData)
		{
			return false;
		}
	}
}
