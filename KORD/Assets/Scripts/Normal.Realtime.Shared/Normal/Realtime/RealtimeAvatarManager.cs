using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Serialization;

namespace Normal.Realtime
{
	[AddComponentMenu("Normcore/Avatar/Realtime Avatar Manager")]
	[RequireComponent(typeof(Realtime))]
	public class RealtimeAvatarManager : MonoBehaviour
	{
		public delegate void AvatarCreatedDestroyed(RealtimeAvatarManager avatarManager, RealtimeAvatar avatar, bool isLocalAvatar);

		[SerializeField]
		[FormerlySerializedAs("_avatarPrefab")]
		private GameObject _localAvatarPrefab;

		[SerializeField]
		private RealtimeAvatar.LocalPlayer _localPlayer;

		private Realtime _realtime;

		public GameObject localAvatarPrefab
		{
			get
			{
				// Rebuilt from native code (token 0x0600004A, RVA 0x24E4498)
				return _localAvatarPrefab;
			}
			set
			{
				// Rebuilt from native code (token 0x0600004B, RVA 0x24E44A0)
				SetLocalAvatarPrefab(value);
			}
		}

		public RealtimeAvatar localAvatar { get; private set; }

		public Dictionary<int, RealtimeAvatar> avatars { get; private set; }

		public event AvatarCreatedDestroyed avatarCreated;

		public event AvatarCreatedDestroyed avatarDestroyed;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
			// Rebuilt from native code (token 0x06000056, RVA 0x24E4D0C)
			DestroyAvatarIfNeeded();
		}

		private void OnDestroy()
		{
		}

		private void DidConnectToRoom(Realtime room)
		{
		}

		public static RealtimeAvatar.DeviceType GetRealtimeAvatarDeviceTypeForLocalPlayer()
		{
			return RealtimeAvatar.DeviceType.Unknown;
		}

		public void _RegisterAvatar(int clientID, RealtimeAvatar avatar)
		{
		}

		public void _UnregisterAvatar(RealtimeAvatar avatar)
		{
		}

		private void SetLocalAvatarPrefab(GameObject localAvatarPrefab)
		{
			// Rebuilt from native code (token 0x0600005C, RVA 0x24E44A4)
			if (localAvatarPrefab == _localAvatarPrefab) return;
			_localAvatarPrefab = localAvatarPrefab;
			if (localAvatar == null) return;
			DestroyAvatarIfNeeded();
			CreateAvatarIfNeeded();
		}

		public void CreateAvatarIfNeeded()
		{
		}

		public void DestroyAvatarIfNeeded()
		{
		}
	}
}
