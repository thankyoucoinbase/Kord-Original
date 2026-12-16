using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

namespace Normal.Realtime
{
	internal class TriggerStateProvider : PlayableBehaviour, ITriggerStateProvider
	{
		private List<int> _triggerParams;

		private HashSet<int> _triggerHashes;

		public Animator animator { get; set; }

		public bool IsSet(int hash)
		{
			return false;
		}

		public void Clear()
		{
		}

		public override void OnGraphStart(Playable playable)
		{
		}

		public override void PrepareFrame(Playable playable, FrameData info)
		{
		}

		public TriggerStateProvider()
		{
			// Rebuilt from native code (token 0x060000F2, RVA 0x24D3280)
			_triggerParams = new List<int>();
			_triggerHashes = new HashSet<int>();
		}
	}
}
