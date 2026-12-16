using System.Collections.Generic;
using UnityEngine;

namespace Normal.Realtime
{
	[AddComponentMenu("Normcore/Realtime Animator")]
	[DisallowMultipleComponent]
	[RequireComponent(typeof(Animator))]
	public sealed class RealtimeAnimator : RealtimeComponent<RealtimeAnimatorModel>
	{
		internal const string OwnershipRequiredMessageSuffix = "requires an owner to synchronize changes. Request ownership of the component or of a parent view.";

		[SerializeField]
		private bool _autoRequestOwnership;

		[SerializeField]
		private bool _disableRootMotionWhenOwnedRemotely;

		private Animator _animator;

		private ITriggerStateProvider _triggerStateProvider;

		private RuntimeAnimatorController _lastController;

		private int _lastOwnerID;

		private bool _debugOwnershipCheckDisplayed;

		private Dictionary<int, AnimatorControllerParameter> _nameHashToAnimatorParameter;

		private Dictionary<int, int> _nameHashToLayerIndex;

		private Dictionary<int, int> _layerIndexToNameHash;

		public bool autoRequestOwnership
		{
			get
			{
				// Rebuilt from native code (token 0x060000BC, RVA 0x24CF228)
				return _autoRequestOwnership;
			}
			set
			{
				// Rebuilt from native code (token 0x060000BD, RVA 0x24CF230)
				_autoRequestOwnership = value;
			}
		}

		public bool disableRootMotionWhenOwnedRemotely
		{
			get
			{
				// Rebuilt from native code (token 0x060000BE, RVA 0x24CF23C)
				return _disableRootMotionWhenOwnedRemotely;
			}
			set
			{
				// Rebuilt from native code (token 0x060000BF, RVA 0x24CF244)
				_disableRootMotionWhenOwnedRemotely = value;
			}
		}

		internal static string OwnershipRequiredMessage(string gameObjectName)
		{
			// Rebuilt from native code (token 0x060000BB, RVA 0x24CF1BC)
			return "RealtimeAnimator on " + gameObjectName + " requires an owner to synchronize changes. Request ownership of the component or of a parent view.";
		}

		internal RealtimeAnimatorModel GetModel()
		{
			// Rebuilt from native code (token 0x060000C0, RVA 0x24CF250)
			return model;
		}

		private void Awake()
		{
			// Rebuilt from native code (token 0x060000C1, RVA 0x24CF28C)
			_animator = GetComponent<Animator>();
		}

		private void OnEnable()
		{
			// Rebuilt from native code (token 0x060000C2, RVA 0x24CF2E4)
			global::Normal.Realtime.PlayerLoop.RegisterRealtimeAnimator(this);
		}

		private void OnDisable()
		{
			// Rebuilt from native code (token 0x060000C3, RVA 0x24CF33C)
			global::Normal.Realtime.PlayerLoop.UnregisterRealtimeAnimator(this);
		}

		protected override void OnRealtimeModelReplaced(RealtimeAnimatorModel previousModel, RealtimeAnimatorModel currentModel)
		{
		}

		private void OnDidConnectToRoom(Realtime realtime)
		{
			// Rebuilt from native code (token 0x060000C5, RVA 0x24CF788)
			AutoRequestOwnershipIfNeeded();
		}

		private void AutoRequestOwnershipIfNeeded()
		{
			// Rebuilt from native code (token 0x060000C6, RVA 0x24CF708)
			if (!_autoRequestOwnership) return;
			if (!this.isUnownedInHierarchy) return;
			RequestOwnership();
		}

		internal void RealtimeAnimatorUpdate()
		{
		}

		private void OnAnimatorIK(int layerIndex)
		{
		}

		private void SetAnimatorParameterValuesInterpolated()
		{
		}

		private void SetAnimatorLayerValuesInterpolated()
		{
		}

		private void OnWillWrite()
		{
		}

		private void OnDidRead()
		{
		}

		private void SetAnimatorValues(bool forceStateTime)
		{
		}

		private void UpdateParameterModels()
		{
		}

		private void GetAnimatorParameterValue(AnimatorControllerParameter parameter, AnimatorParameterModel model)
		{
		}

		private void SetAnimatorParameterValue(AnimatorControllerParameter parameter, AnimatorParameterModel parameterModel)
		{
		}

		private void SetAnimatorParameterValues()
		{
		}

		private void UpdateLayerModels()
		{
		}

		private void SetAnimatorLayerValues(bool forceStateTime)
		{
		}

		private void UpdateAvatarIKModels()
		{
		}

		internal void SetAvatarIKValuesInterpolated()
		{
		}

		private void InstallTriggerListenerIfNeeded()
		{
		}

		private void UpdateAnimatorCacheIfNeeded()
		{
		}

		private static bool HasRuntimeAnimatorController(Animator animator)
		{
			return false;
		}

		private static RuntimeAnimatorController GetRuntimeAnimatorController(Animator animator)
		{
			return null;
		}

		private void DebugOwnershipCheck()
		{
		}

		public RealtimeAnimator()
		{
			// Rebuilt from native code (token 0x060000DB, RVA 0x24D22A4)
			_autoRequestOwnership = true; _disableRootMotionWhenOwnedRemotely = true;
			_lastOwnerID = -1;
			_nameHashToAnimatorParameter = new Dictionary<int, AnimatorControllerParameter>();
			_nameHashToLayerIndex = new Dictionary<int, int>();
			_layerIndexToNameHash = new Dictionary<int, int>();
		}
	}
}
