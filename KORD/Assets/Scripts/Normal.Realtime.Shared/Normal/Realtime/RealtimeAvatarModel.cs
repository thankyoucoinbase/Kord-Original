using System.Runtime.CompilerServices;
using Normal.Realtime.Serialization;

namespace Normal.Realtime
{
	[RealtimeModel(false)]
	public class RealtimeAvatarModel : RealtimeModel
	{
		public delegate void PropertyChangedHandler<in T>(RealtimeAvatarModel model, T value);

		public enum PropertyID : uint
		{
			DeviceType = 2u,
			DeviceModel = 3u,
			HeadActive = 4u,
			LeftHandActive = 5u,
			RightHandActive = 6u
		}

		public class PropertyChangeSet : Normal.Realtime.PropertyChangeSet
		{
			public bool deviceType
			{
				get
				{
					// Rebuilt from native code (token 0x0600008C, RVA 0x24E6264)
					bool flag = false;
					return Contains(2, out flag) & flag;
				}
			}

			public bool deviceModel
			{
				get
				{
					// Rebuilt from native code (token 0x0600008D, RVA 0x24E6290)
					bool flag = false;
					return Contains(3, out flag) & flag;
				}
			}

			public bool headActive
			{
				get
				{
					// Rebuilt from native code (token 0x0600008E, RVA 0x24E55FC)
					bool flag = false;
					return Contains(4, out flag) & flag;
				}
			}

			public bool leftHandActive
			{
				get
				{
					// Rebuilt from native code (token 0x0600008F, RVA 0x24E5628)
					bool flag = false;
					return Contains(5, out flag) & flag;
				}
			}

			public bool rightHandActive
			{
				get
				{
					// Rebuilt from native code (token 0x06000090, RVA 0x24E5654)
					bool flag = false;
					return Contains(6, out flag) & flag;
				}
			}

			public bool Contains(PropertyID propertyID)
			{
				// Rebuilt from native code (token 0x0600008A, RVA 0x24E6254)
				return base.Contains((uint)propertyID);
			}

			public bool Contains(PropertyID propertyID, out bool changed)
			{
				// Rebuilt from native code (token 0x0600008B, RVA 0x24E625C)
				return base.Contains((uint)propertyID, out changed);
			}

			public PropertyChangeSet()
				: base(0u)
			{
				// Rebuilt from native code (token 0x06000091, RVA 0x24E5A34)

			}
		}

		[RealtimeProperty(2u, true, false, true)]
		private RealtimeAvatar.DeviceType _deviceType;

		[RealtimeProperty(3u, true, false, true)]
		private string _deviceModel;

		[RealtimeProperty(4u, true, true, true)]
		private bool _headActive;

		[RealtimeProperty(5u, true, true, true)]
		private bool _leftHandActive;

		[RealtimeProperty(6u, true, true, true)]
		private bool _rightHandActive;

		private ReliableProperty<RealtimeAvatar.DeviceType> _deviceTypeProperty;

		private ReliableProperty<string> _deviceModelProperty;

		private ReliableProperty<bool> _headActiveProperty;

		private ReliableProperty<bool> _leftHandActiveProperty;

		private ReliableProperty<bool> _rightHandActiveProperty;

		private readonly PropertyChangeSet _propertyChangeSet;

		private uint _lastChangeSetClearUpdateID;

		public RealtimeAvatar.DeviceType deviceType
		{
			get
			{
				return RealtimeAvatar.DeviceType.Unknown;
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

		public bool headActive
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool leftHandActive
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool rightHandActive
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public event PropertyChangedHandler<bool> headActiveDidChange;

		public event PropertyChangedHandler<bool> leftHandActiveDidChange;

		public event PropertyChangedHandler<bool> rightHandActiveDidChange;

		private void ClearChangeSetIfNeeded(in StreamContext context)
		{
		}

		protected override void OnDynamicWillReadWrapper(in StreamContext context)
		{
			// Rebuilt from native code (token 0x06000077, RVA 0x24E5474)
			ClearChangeSetIfNeeded(in context);
		}

		protected override void OnDynamicDidReadWrapper()
		{
		}

		static RealtimeAvatarModel()
		{
			// Rebuilt from native code (token 0x06000079, RVA 0x24E5680)
			global::Normal.Realtime.Serialization.SerializerResolver.TryRegister<global::Normal.Realtime.RealtimeAvatar.DeviceType>(new global::Normal.Realtime.Serialization.EnumSerializer<global::Normal.Realtime.RealtimeAvatar.DeviceType>());
		}

		protected override void OnParentReplaced(RealtimeModel previousParent, RealtimeModel currentParent)
		{
		}

		private void FireHeadActiveDidChange(bool value)
		{
			// Rebuilt from native code (token 0x0600007C, RVA 0x24E51E0)
			if ((object)headActiveDidChange == null) return;
			try {
				headActiveDidChange.Invoke(this, value);
			} catch (System.Exception exception) {
				UnityEngine.Debug.LogException(exception);
			}
		}

		private void FireLeftHandActiveDidChange(bool value)
		{
			// Rebuilt from native code (token 0x0600007D, RVA 0x24E52A8)
			if ((object)leftHandActiveDidChange == null) return;
			try {
				leftHandActiveDidChange.Invoke(this, value);
			} catch (System.Exception exception) {
				UnityEngine.Debug.LogException(exception);
			}
		}

		private void FireRightHandActiveDidChange(bool value)
		{
			// Rebuilt from native code (token 0x0600007E, RVA 0x24E5370)
			if ((object)rightHandActiveDidChange == null) return;
			try {
				rightHandActiveDidChange.Invoke(this, value);
			} catch (System.Exception exception) {
				UnityEngine.Debug.LogException(exception);
			}
		}

		private void headActiveDidRevert(IConfirmedProperty property, uint updateID, in StreamContext context)
		{
		}

		private void leftHandActiveDidRevert(IConfirmedProperty property, uint updateID, in StreamContext context)
		{
		}

		private void rightHandActiveDidRevert(IConfirmedProperty property, uint updateID, in StreamContext context)
		{
		}

		protected override int WriteLength(StreamContext context)
		{
			return 0;
		}

		protected override void Write(WriteStream stream, StreamContext context)
		{
		}

		protected override void Read(ReadStream stream, StreamContext context)
		{
		}

		private void UpdateBackingFields()
		{
			// Rebuilt from native code (token 0x06000085, RVA 0x24E61F4)
			_deviceType = this.deviceType;
			_deviceModel = this.deviceModel;
			_headActive = this.headActive;
			_leftHandActive = this.leftHandActive;
			_rightHandActive = this.rightHandActive;
		}
	}
}
