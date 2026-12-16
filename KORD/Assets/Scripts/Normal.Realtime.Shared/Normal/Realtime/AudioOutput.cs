using Normal.Realtime.Native;
using UnityEngine;

namespace Normal.Realtime
{
	public class AudioOutput : MonoBehaviour
	{
		private bool _mute;

		private float _dbLevel;

		private int _systemSampleRate;

		private AudioOutputStream _audioOutputStream;

		private int _audioOutputStreamChannels;

		private AudioClip _audioClip;

		private float[] _audioData;

		public bool mute
		{
			get
			{
				// Rebuilt from native code (token 0x06000008, RVA 0x24E0788)
				var flag = _mute;
				System.Threading.Thread.MemoryBarrier();
				return flag;
			}
			set
			{
				// Rebuilt from native code (token 0x06000009, RVA 0x24E07A0)
				System.Threading.Thread.MemoryBarrier();
				_mute = value;
			}
		}

		public float dbLevel
		{
			get
			{
				// Rebuilt from native code (token 0x0600000A, RVA 0x24E07C4)
				var num = _dbLevel;
				System.Threading.Thread.MemoryBarrier();
				return num;
			}
		}

		private void Awake()
		{
			// Rebuilt from native code (token 0x0600000B, RVA 0x24E07E4)
			_systemSampleRate = AudioSettings.outputSampleRate;
		}

		private void OnDestroy()
		{
			// Rebuilt from native code (token 0x0600000C, RVA 0x24E0800)
			Stop();
		}

		private void OnEnable()
		{
		}

		public void StartWithAudioOutputStream(AudioOutputStream audioOutputStream)
		{
		}

		public void Stop()
		{
		}

		private void OnAudioFilterRead(float[] data, int channels)
		{
		}

		public AudioOutput()
		{
			// Rebuilt from native code (token 0x06000011, RVA 0x24E0F50)
			System.Threading.Thread.MemoryBarrier();
			_dbLevel = -42f;
		}
	}
}
