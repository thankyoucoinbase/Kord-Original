using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

namespace Normal.Realtime
{
	[DefaultExecutionOrder(-90)]
	[AddComponentMenu("Normcore/Avatar/Realtime Avatar")]
	public class RealtimeAvatar : RealtimeComponent<RealtimeAvatarModel>
	{
		[Serializable]
		public class LocalPlayer
		{
			public Transform root;

			public Transform head;

			public Transform leftHand;

			public Transform rightHand;
		}

		public enum DeviceType : uint
		{
			Unknown = 0u,
			OpenVR = 1u,
			Oculus = 2u
		}

		public const int ExecutionOrder = -90;

		private LocalPlayer _localPlayer;

		[SerializeField]
		private Transform _head;

		[SerializeField]
		private Transform _leftHand;

		[SerializeField]
		private Transform _rightHand;

		private RealtimeAvatarManager _realtimeAvatarManager;

		private static List<XRNodeState> _nodeStates;

		public LocalPlayer localPlayer
		{
			get
			{
				// Rebuilt from native code (token 0x06000032, RVA 0x24E2614)
				return _localPlayer;
			}
		}

		public bool isLocalAvatar { get; private set; }

		public DeviceType deviceType
		{
			get
			{
				return DeviceType.Unknown;
			}
			set
			{
			}
		}

		public string deviceModel
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Transform head
		{
			get
			{
				// Rebuilt from native code (token 0x06000039, RVA 0x24E2900)
				return _head;
			}
		}

		public Transform leftHand
		{
			get
			{
				// Rebuilt from native code (token 0x0600003A, RVA 0x24E2908)
				return _leftHand;
			}
		}

		public Transform rightHand
		{
			get
			{
				// Rebuilt from native code (token 0x0600003B, RVA 0x24E2910)
				return _rightHand;
			}
		}

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		private void FixedUpdate()
		{
			// Rebuilt from native code (token 0x0600003E, RVA 0x24E3260)
			UpdateAvatarTransformsForLocalPlayer();
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x0600003F, RVA 0x24E39F8)
			UpdateAvatarTransformsForLocalPlayer();
		}

		private void LateUpdate()
		{
			// Rebuilt from native code (token 0x06000040, RVA 0x24E39FC)
			UpdateAvatarTransformsForLocalPlayer();
		}

		protected override void OnRealtimeModelReplaced(RealtimeAvatarModel previousModel, RealtimeAvatarModel currentModel)
		{
			// Rebuilt from native code (token 0x06000041, RVA 0x24E3A00)
			if (previousModel != null) {
				previousModel.headActiveDidChange -= ActiveStateChanged;
				previousModel.leftHandActiveDidChange -= ActiveStateChanged;
				previousModel.rightHandActiveDidChange -= ActiveStateChanged;
			}
			if (currentModel == null) return;
			currentModel.headActiveDidChange += ActiveStateChanged;
			currentModel.leftHandActiveDidChange += ActiveStateChanged;
			currentModel.rightHandActiveDidChange += ActiveStateChanged;
		}

		public void _InitializeLocalAvatar(LocalPlayer localPlayer)
		{
			// Rebuilt from native code (token 0x06000042, RVA 0x24E3F94)
			isLocalAvatar = true;
			SetLocalPlayer(localPlayer);
		}

		private void SetLocalPlayer(LocalPlayer localPlayer)
		{
		}

		private void ActiveStateChanged(RealtimeAvatarModel model, bool nodeIsActive)
		{
		}

		private void UpdateAvatarTransformsForLocalPlayer()
		{
		}

		private static void UpdateTransformWithNodeState(Transform transform, XRNodeState state)
		{
		}

		static RealtimeAvatar()
		{
			// Rebuilt from native code (token 0x06000048, RVA 0x24E43F8)
			global::Normal.Realtime.RealtimeAvatar._nodeStates = new List<XRNodeState>();
		}
	}
}
