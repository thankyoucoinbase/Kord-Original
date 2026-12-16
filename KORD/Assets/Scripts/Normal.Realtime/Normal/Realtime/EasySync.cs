using System.Collections.Generic;
using Normal.Realtime.Easy;
using UnityEngine;

namespace Normal.Realtime
{
	[DisallowMultipleComponent]
	[AddComponentMenu("Normcore/Easy Sync")]
	public class EasySync : RealtimeComponent<EasySyncModel>
	{
		private static int __version;

		[SerializeField]
		private int _version;

		[SerializeField]
		private List<SyncObject> _syncObjects;

		[SerializeField]
		private List<SyncMaterial> _syncMaterials;

		[SerializeField]
		private bool _autoRequestOwnership;

		private bool _debugInterpolationCheckDisplayed;

		private Material[] _materials;

		private MaterialPropertyBlock _materialPropertyBlock;

		internal List<SyncObject> syncObjects
		{
			get
			{
				// Rebuilt from native code (token 0x06000389, RVA 0x24EEF64)
				return _syncObjects;
			}
		}

		internal List<SyncMaterial> syncMaterials
		{
			get
			{
				// Rebuilt from native code (token 0x0600038A, RVA 0x24EEF6C)
				return _syncMaterials;
			}
		}

		public bool autoRequestOwnership
		{
			get
			{
				// Rebuilt from native code (token 0x0600038B, RVA 0x24EEF74)
				return _autoRequestOwnership;
			}
			set
			{
				// Rebuilt from native code (token 0x0600038C, RVA 0x24EEF7C)
				_autoRequestOwnership = value;
			}
		}

		private void Reset()
		{
			// Rebuilt from native code (token 0x0600038D, RVA 0x24EEF88)
			if (!UnityEngine.Application.isPlaying) {
				OnValidate();
			}
		}

		private void OnValidate()
		{
		}

		protected override EasySyncModel CreateModel()
		{
			return null;
		}

		protected override void OnRealtimeModelReplaced(EasySyncModel previousModel, EasySyncModel currentModel)
		{
		}

		private void OnDidConnectToRoom(Realtime realtime)
		{
			// Rebuilt from native code (token 0x06000391, RVA 0x24F0070)
			AutoRequestOwnershipIfNeeded();
		}

		private void AutoRequestOwnershipIfNeeded()
		{
			// Rebuilt from native code (token 0x06000392, RVA 0x24EFE4C)
			if (!_autoRequestOwnership) return;
			if (!this.isUnownedInHierarchy) return;
			RequestOwnership();
		}

		private void Update()
		{
		}

		private void UpdatePropertyBlockIfNeeded(Renderer renderer)
		{
		}

		private void DebugInterpolationCheck(SyncObjectModel syncObjectModel)
		{
		}

		public EasySync()
		{
			// Rebuilt from native code (token 0x06000396, RVA 0x24F057C)
			_version = global::Normal.Realtime.EasySync.__version;
			_syncObjects = new List<global::Normal.Realtime.Easy.SyncObject>();
			_syncMaterials = new List<global::Normal.Realtime.Easy.SyncMaterial>();
			_materials = System.Array.Empty<Material>();
		}

		static EasySync()
		{
			// Rebuilt from native code (token 0x06000397, RVA 0x24F0710)
			global::Normal.Realtime.EasySync.__version = 1;
		}
	}
}
