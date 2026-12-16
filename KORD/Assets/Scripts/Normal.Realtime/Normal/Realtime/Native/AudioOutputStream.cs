using System;

namespace Normal.Realtime.Native
{
	public class AudioOutputStream : IDisposable
	{
		private IntPtr _nativeAudioOutputStream;

		private IntPtr _nativeAudioOutputStreamIdentifier;

		public bool nativePointerIsNull
		{
			get
			{
				// Rebuilt from native code (token 0x060007AC, RVA 0x251DBC4)
				return _nativeAudioOutputStream == default;
			}
		}

		public bool AudioOutputStreamMatchesIdentifier(IntPtr nativeAudioOutputStreamIdentifier)
		{
			// Rebuilt from native code (token 0x060007A7, RVA 0x251D95C)
			if (_nativeAudioOutputStreamIdentifier == default) {
				return false;
			}
			return nativeAudioOutputStreamIdentifier == _nativeAudioOutputStreamIdentifier;
		}

		public AudioOutputStream(IntPtr nativeAudioOutputStream, IntPtr nativeAudioOutputStreamIdentifier)
		{
			// Rebuilt from native code (token 0x060007A8, RVA 0x251D9A8)
			_nativeAudioOutputStream = default; _nativeAudioOutputStreamIdentifier = default;
			_nativeAudioOutputStream = nativeAudioOutputStream; _nativeAudioOutputStreamIdentifier = nativeAudioOutputStreamIdentifier;
		}

		~AudioOutputStream()
		{
		}

		public void Dispose()
		{
			// Rebuilt from native code (token 0x060007AA, RVA 0x251DAE4)
			Dispose(false);
			GC.SuppressFinalize(this);
		}

		private void Dispose(bool disposing)
		{
		}

		public int ClientID()
		{
			return 0;
		}

		public int StreamID()
		{
			return 0;
		}

		public int SampleRate()
		{
			return 0;
		}

		public void SetSampleRate(int sampleRate)
		{
		}

		public int Channels()
		{
			return 0;
		}

		public bool IsOpen()
		{
			return false;
		}

		public bool GetAudioData(float[] audioData)
		{
			return false;
		}
	}
}
