using System;
using UnityEngine.Experimental.XR.Interaction;

namespace UnityEngine.SpatialTracking
{
	[Serializable]
	[DefaultExecutionOrder(-30000)]
	[AddComponentMenu("XR/Tracked Pose Driver")]
	[HelpURL("https://docs.unity3d.com/Packages/com.unity.xr.legacyinputhelpers@2.1/manual/index.html")]
	public class TrackedPoseDriver : MonoBehaviour
	{
		public enum DeviceType
		{
			GenericXRDevice = 0,
			GenericXRController = 1,
			GenericXRRemote = 2
		}

		public enum TrackedPose
		{
			LeftEye = 0,
			RightEye = 1,
			Center = 2,
			Head = 3,
			LeftPose = 4,
			RightPose = 5,
			ColorCamera = 6,
			DepthCameraDeprecated = 7,
			FisheyeCameraDeprected = 8,
			DeviceDeprecated = 9,
			RemotePose = 10
		}

		public enum TrackingType
		{
			RotationAndPosition = 0,
			RotationOnly = 1,
			PositionOnly = 2
		}

		public enum UpdateType
		{
			UpdateAndBeforeRender = 0,
			Update = 1,
			BeforeRender = 2
		}

		[SerializeField]
		private DeviceType m_Device;

		[SerializeField]
		private TrackedPose m_PoseSource;

		[SerializeField]
		private BasePoseProvider m_PoseProviderComponent;

		[SerializeField]
		private TrackingType m_TrackingType;

		[SerializeField]
		private UpdateType m_UpdateType;

		[SerializeField]
		private bool m_UseRelativeTransform;

		protected Pose m_OriginPose;

		public DeviceType deviceType
		{
			get
			{
				return DeviceType.GenericXRDevice;
			}
			internal set
			{
			}
		}

		public TrackedPose poseSource
		{
			get
			{
				return TrackedPose.LeftEye;
			}
			internal set
			{
			}
		}

		public BasePoseProvider poseProviderComponent
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public TrackingType trackingType
		{
			get
			{
				return TrackingType.RotationAndPosition;
			}
			set
			{
			}
		}

		public UpdateType updateType
		{
			get
			{
				return UpdateType.UpdateAndBeforeRender;
			}
			set
			{
			}
		}

		public bool UseRelativeTransform
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public Pose originPose
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		public bool SetPoseSource(DeviceType deviceType, TrackedPose pose)
		{
			return false;
		}

		private PoseDataFlags GetPoseData(DeviceType device, TrackedPose poseSource, out Pose resultPose)
		{
			resultPose = default;
			return PoseDataFlags.NoData;
		}

		private void CacheLocalPosition()
		{
		}

		private void ResetToCachedLocalPosition()
		{
		}

		protected virtual void Awake()
		{
		}

		protected virtual void OnDestroy()
		{
		}

		protected virtual void OnEnable()
		{
		}

		protected virtual void OnDisable()
		{
		}

		protected virtual void FixedUpdate()
		{
		}

		protected virtual void Update()
		{
		}

		[BeforeRenderOrder(-30000)]
		protected virtual void OnBeforeRender()
		{
		}

		protected virtual void SetLocalTransform(Vector3 newPosition, Quaternion newRotation, PoseDataFlags poseFlags)
		{
		}

		protected Pose TransformPoseByOriginIfNeeded(Pose pose)
		{
			return default;
		}

		private bool HasStereoCamera()
		{
			return false;
		}

		protected virtual void PerformUpdate()
		{
		}
	}
}
