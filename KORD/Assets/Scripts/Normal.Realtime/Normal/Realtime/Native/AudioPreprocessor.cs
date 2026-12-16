using System;

namespace Normal.Realtime.Native
{
	public class AudioPreprocessor : IDisposable
	{
		private IntPtr _nativeAudioPreprocessor;

		public AudioPreprocessor(int recordSampleRate, int recordFrameSize, bool automaticGainControl, bool noiseSuppression, bool reverbSuppression, bool echoCancellation, int playbackSampleRate, int playbackChannels, float tail)
		{
		}

		~AudioPreprocessor()
		{
		}

		public void Dispose()
		{
			// Rebuilt from native code (token 0x060007B6, RVA 0x251E660)
			Dispose(false);
			GC.SuppressFinalize(this);
		}

		private void Dispose(bool disposing)
		{
		}

		public bool ProcessRecordSamples(float[] audioData)
		{
			return false;
		}

		public bool ProcessPlaybackFrame(float[] audioData)
		{
			return false;
		}
	}
}
