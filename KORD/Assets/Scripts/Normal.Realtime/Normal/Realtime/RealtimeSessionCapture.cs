using UnityEngine;

namespace Normal.Realtime
{
	[RequireComponent(typeof(Realtime))]
	public class RealtimeSessionCapture : MonoBehaviour
	{
		private enum Mode
		{
			Off = 0,
			Record = 1,
			Playback = 2
		}

		[SerializeField]
		private Mode _mode;

		[Header("Playback")]
		[SerializeField]
		private string[] _playbackCaptureFiles;

		private Realtime _realtime;

		private void Awake()
		{
		}
	}
}
