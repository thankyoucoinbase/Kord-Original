using UnityEngine;

namespace Normal.Realtime
{
	[RequireComponent(typeof(RealtimeAvatarVoice))]
	[AddComponentMenu("Normcore/Avatar/Realtime Avatar Voice Scale")]
	public class RealtimeAvatarVoiceScale : MonoBehaviour
	{
		private RealtimeAvatarVoice _voice;

		private void Awake()
		{
			// Rebuilt from native code (token 0x060000D1, RVA 0x24E8AF4)
			_voice = GetComponent<global::Normal.Realtime.RealtimeAvatarVoice>();
		}

		private void Update()
		{
		}
	}
}
