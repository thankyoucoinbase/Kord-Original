using System.Runtime.CompilerServices;
using Normal.Realtime.Serialization;

namespace Normal.Realtime
{
	[RealtimeModel(false)]
	public class RealtimeAvatarVoiceModel : RealtimeModel
	{
		public delegate void PropertyChangedHandler<in T>(RealtimeAvatarVoiceModel model, T value);

		public enum PropertyID : uint
		{
			ClientID = 1u,
			StreamID = 2u
		}

		public class PropertyChangeSet : Normal.Realtime.PropertyChangeSet
		{
			public bool clientID
			{
				get
				{
					// Rebuilt from native code (token 0x060000CE, RVA 0x24E8464)
					bool flag = false;
					return Contains(1, out flag) & flag;
				}
			}

			public bool streamID
			{
				get
				{
					// Rebuilt from native code (token 0x060000CF, RVA 0x24E8490)
					bool flag = false;
					return Contains(2, out flag) & flag;
				}
			}

			public bool Contains(PropertyID propertyID)
			{
				// Rebuilt from native code (token 0x060000CC, RVA 0x24E8AE4)
				return base.Contains((uint)propertyID);
			}

			public bool Contains(PropertyID propertyID, out bool changed)
			{
				// Rebuilt from native code (token 0x060000CD, RVA 0x24E8AEC)
				return base.Contains((uint)propertyID, out changed);
			}

			public PropertyChangeSet()
				: base(0u)
			{
				// Rebuilt from native code (token 0x060000D0, RVA 0x24E8698)

			}
		}

		[RealtimeProperty(1u, true, true, true)]
		private int _clientID;

		[RealtimeProperty(2u, true, true, true)]
		private int _streamID;

		private ReliableProperty<int> _clientIDProperty;

		private ReliableProperty<int> _streamIDProperty;

		private readonly PropertyChangeSet _propertyChangeSet;

		private uint _lastChangeSetClearUpdateID;

		public int clientID
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public int streamID
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public event PropertyChangedHandler<int> clientIDDidChange;

		public event PropertyChangedHandler<int> streamIDDidChange;

		private void ClearChangeSetIfNeeded(in StreamContext context)
		{
		}

		protected override void OnDynamicWillReadWrapper(in StreamContext context)
		{
			// Rebuilt from native code (token 0x060000BC, RVA 0x24E832C)
			ClearChangeSetIfNeeded(in context);
		}

		protected override void OnDynamicDidReadWrapper()
		{
		}

		protected override void OnParentReplaced(RealtimeModel previousParent, RealtimeModel currentParent)
		{
		}

		private void FireClientIDDidChange(int value)
		{
			// Rebuilt from native code (token 0x060000C0, RVA 0x24E8160)
			if ((object)clientIDDidChange == null) return;
			try {
				clientIDDidChange.Invoke(this, value);
			} catch (System.Exception exception) {
				UnityEngine.Debug.LogException(exception);
			}
		}

		private void FireStreamIDDidChange(int value)
		{
			// Rebuilt from native code (token 0x060000C1, RVA 0x24E8228)
			if ((object)streamIDDidChange == null) return;
			try {
				streamIDDidChange.Invoke(this, value);
			} catch (System.Exception exception) {
				UnityEngine.Debug.LogException(exception);
			}
		}

		private void clientIDDidRevert(IConfirmedProperty property, uint updateID, in StreamContext context)
		{
		}

		private void streamIDDidRevert(IConfirmedProperty property, uint updateID, in StreamContext context)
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
			// Rebuilt from native code (token 0x060000C7, RVA 0x24E8AC0)
			_clientID = this.clientID;
			_streamID = this.streamID;
		}
	}
}
