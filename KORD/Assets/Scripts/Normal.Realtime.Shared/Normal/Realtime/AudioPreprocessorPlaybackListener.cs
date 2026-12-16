using Normal.Realtime.Native;
using UnityEngine;

namespace Normal.Realtime
{
	public class AudioPreprocessorPlaybackListener : MonoBehaviour
	{
		public AudioPreprocessor audioPreprocessor;

		private bool didLogChannelWarning;

		private void OnAudioFilterRead(float[] samples, int channels)
		{
			// Rebuilt from native code (token 0x06000015, RVA 0x24E102C)
			if (audioPreprocessor == null) return;
			if (channels != 2) {
				if (didLogChannelWarning) return;
				Debug.LogWarning("AudioPreprocessorPlaybackListener asked to process a non-stereo signal. Echo cancellation will not work.");
				didLogChannelWarning = true;
				return;
			}
			audioPreprocessor.ProcessPlaybackFrame(samples);
		}
	}
}
