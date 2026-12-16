using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Normal.Realtime.Serialization;

namespace Normal.Realtime
{
	public abstract class RealtimeModel : IModel, IStreamWriter, IStreamReader
	{
		private MetaModel _metaModel;

		private uint _ownerIDDidChangeUpdateID;

		private RealtimeModel _parent;

		private RealtimeModel[] _children;

		private Room _room;

		private bool _useOnWillWriteEvent;

		private bool _useOnWillReadEvent;

		private bool _useOnDidWriteEvent;

		private bool _useOnDidReadEvent;

		private uint _dynamicOnDidReadLastSubscriptionUpdateID;

		private bool _queueSubscribeToDynamicOnDidReadCallback;

		private StreamContext _cachedReliableContext;

		private int _cachedReliableLength;

		private StreamContext _cachedUnreliableContext;

		private int _cachedUnreliableLength;

		public bool isFreshModel { get; private set; }

		public bool hasMetaModel
		{
			get
			{
				// Rebuilt from native code (token 0x060003DB, RVA 0x24F10B4)
				return _metaModel != null;
			}
		}

		public bool preventOwnershipTakeover
		{
			get
			{
				// Rebuilt from native code (token 0x060003DD, RVA 0x24F10C4)
				bool flag;
				if (_metaModel == null) {
					flag = false;
				} else {
					flag = (((uint)_metaModel.lifetimeFlags >> 1) & 1) != 0;
				}
				return flag;
			}
			set
			{
				// Rebuilt from native code (token 0x060003DE, RVA 0x24F110C)
				SetLifetimeFlag(global::Normal.Realtime.Serialization.MetaModel.LifetimeFlags.PreventOwnershipTakeover, value);
			}
		}

		[Obsolete("destroyWhenOwnerOrLastClientLeaves has been split into destroyWhenOwnerLeaves and destroyWhenLastClientLeaves.")]
		public bool destroyWhenOwnerOrLastClientLeaves
		{
			get
			{
				return false;
			}
			set
			{
				// Rebuilt from native code (token 0x060003E0, RVA 0x24F1258)
				SetLifetimeFlag(global::Normal.Realtime.Serialization.MetaModel.LifetimeFlags.DestroyWhenOwnerOrLastClientLeaves, value);
			}
		}

		public bool isPersistent => false;

		public bool destroyWhenLastClientLeaves
		{
			get
			{
				// Rebuilt from native code (token 0x060003E2, RVA 0x24F12EC)
				bool flag;
				if (_metaModel == null) {
					flag = false;
				} else {
					flag = (((uint)_metaModel.lifetimeFlags >> 2) & 1) != 0;
				}
				return flag;
			}
			set
			{
				// Rebuilt from native code (token 0x060003E3, RVA 0x24F130C)
				SetLifetimeFlag(global::Normal.Realtime.Serialization.MetaModel.LifetimeFlags.DestroyWhenLastClientLeaves, value);
			}
		}

		public bool destroyWhenOwnerLeaves
		{
			get
			{
				// Rebuilt from native code (token 0x060003E4, RVA 0x24F12CC)
				bool flag;
				if (_metaModel == null) {
					flag = false;
				} else {
					flag = (((uint)_metaModel.lifetimeFlags >> 3) & 1) != 0;
				}
				return flag;
			}
			set
			{
				// Rebuilt from native code (token 0x060003E5, RVA 0x24F1318)
				SetLifetimeFlag(global::Normal.Realtime.Serialization.MetaModel.LifetimeFlags.DestroyWhenOwnerLeaves, value);
			}
		}

		internal RealtimeModel parent
		{
			get
			{
				// Rebuilt from native code (token 0x060003ED, RVA 0x24F153C)
				return _parent;
			}
		}

		public Room room
		{
			get
			{
				// Rebuilt from native code (token 0x060003F1, RVA 0x24F1630)
				return _room;
			}
		}

		public bool isRoomConnected
		{
			get
			{
				// Rebuilt from native code (token 0x060003F2, RVA 0x24F1638)
				if (_room == null) {
					return false;
				}
				return _room.connected;
			}
		}

		[Obsolete("This property is deprecated. Use ownerIDSelf or ownerIDInHierarchy instead.")]
		public int ownerID
		{
			get
			{
				// Rebuilt from native code (token 0x06000408, RVA 0x24F2168)
				if (_metaModel == null) {
					return -1;
				}
				return _metaModel.ownerID;
			}
		}

		public int ownerIDSelf
		{
			get
			{
				// Rebuilt from native code (token 0x0600040A, RVA 0x24F2228)
				if (_metaModel == null) {
					return -1;
				}
				return _metaModel.ownerID;
			}
		}

		public int ownerIDInHierarchy
		{
			get
			{
				// Rebuilt from native code (token 0x0600040B, RVA 0x24F2240)
				return GetOwnerIDInHierarchy();
			}
		}

		public bool isUnownedSelf
		{
			get
			{
				// Rebuilt from native code (token 0x0600040C, RVA 0x24F2244)
				bool flag;
				if (_metaModel == null) {
					flag = true;
				} else {
					flag = _metaModel.ownerID == -1;
				}
				return flag;
			}
		}

		public bool isUnownedInHierarchy
		{
			get
			{
				// Rebuilt from native code (token 0x0600040D, RVA 0x24F12B4)
				return GetOwnerIDInHierarchy() == -1;
			}
		}

		public bool isOwnedRemotelySelf => false;

		public bool isOwnedRemotelyInHierarchy => false;

		public bool isOwnedLocallySelf => false;

		public bool isOwnedLocallyInHierarchy => false;

		internal bool isCachedLengthDirty
		{
			get
			{
				// Rebuilt from native code (token 0x06000419, RVA 0x24F2714)
				if (_cachedReliableLength == -1) {
					return _cachedUnreliableLength == -1;
				}
				return false;
			}
		}

		internal bool isReliableLengthDirty
		{
			get
			{
				// Rebuilt from native code (token 0x0600041A, RVA 0x24F2738)
				return _cachedReliableLength == -1;
			}
		}

		internal bool isUnreliableLengthDirty
		{
			get
			{
				// Rebuilt from native code (token 0x0600041B, RVA 0x24F2748)
				return _cachedUnreliableLength == -1;
			}
		}

		public event Action<RealtimeModel, int> ownerIDSelfDidChange;

		protected RealtimeModel(MetaModel metaModel = null, RealtimeModel parent = null)
		{
			// Rebuilt from native code (token 0x060003DA, RVA 0x24F0EC0)
			isFreshModel = true;
			_ownerIDDidChangeUpdateID = 0xFFFFFFFF;
			_dynamicOnDidReadLastSubscriptionUpdateID = 0xFFFFFFFF;
			_cachedReliableLength = -1;
			_cachedUnreliableLength = -1;
			SetMetaModel(metaModel);
			SetParent(parent);
		}

		protected void SetMetaModel(MetaModel metaModel)
		{
		}

		private bool GetLifetimeFlag(MetaModel.LifetimeFlags flag)
		{
			// Rebuilt from native code (token 0x060003E6, RVA 0x24F10E4)
			bool flag2;
			if (_metaModel == null) {
				flag2 = false;
			} else {
				flag2 = (flag & ~_metaModel.lifetimeFlags) == 0;
			}
			return flag2;
		}

		private void SetLifetimeFlag(MetaModel.LifetimeFlags flag, bool value)
		{
		}

		protected void WriteMetaModel(WriteStream stream, StreamContext context)
		{
		}

		protected void ReadMetaModel(ReadStream stream, StreamContext context)
		{
		}

		protected int MetaModelWriteLength(StreamContext context)
		{
			// Rebuilt from native code (token 0x060003EA, RVA 0x24F1418)
			int num;
			if (_metaModel == null) {
				num = 0;
			} else {
				num = global::Normal.Realtime.Serialization.WriteStream.WriteModelLength(0, _metaModel, context, false);
			}
			return num;
		}

		private void OnOwnerIDSelfDidChange(in StreamContext context)
		{
			// Rebuilt from native code (token 0x060003EB, RVA 0x24F146C)
			SubscribeToDynamicOnDidReadCallback(in context);
			_ownerIDDidChangeUpdateID = context.localID;
		}

		private void OnMetaModelReliableLengthShouldInvalidate()
		{
			// Rebuilt from native code (token 0x060003EC, RVA 0x24F14FC)
			var realtimeModel = this;
			while (realtimeModel._cachedReliableLength != -1) {
				realtimeModel._cachedReliableLength = -1;
				if (realtimeModel._parent != null) {
					realtimeModel = realtimeModel._parent;
					continue;
				}
				break;
			}
		}

		internal void SetParent(RealtimeModel parent)
		{
		}

		protected void SetChildren(IEnumerable<RealtimeModel> children)
		{
		}

		protected virtual void OnParentReplaced(RealtimeModel previousParent, RealtimeModel currentParent)
		{
			// Rebuilt from native code (token 0x060003F0, RVA 0x24F162C)

		}

		internal virtual void SetRoom(Room room)
		{
		}

		private void AttachAllCallbacks(Room room)
		{
		}

		private void DetachAllCallbacks(Room room)
		{
		}

		[Obsolete]
		protected void SubscribeEventCallback(RealtimeModelEvent _, Action __)
		{
			// Rebuilt from native code (token 0x060003F6, RVA 0x24F1918)
			UnityEngine.Debug.LogError("The SubscribeEventCallback method is no longer supported. Please recompile your model.");
		}

		[Obsolete]
		protected void UnsubscribeEventCallback(RealtimeModelEvent _, Action __)
		{
			// Rebuilt from native code (token 0x060003F7, RVA 0x24F1980)
			UnityEngine.Debug.LogError("The UnsubscribeEventCallback method is no longer supported. Please recompile your model.");
		}

		[Obsolete]
		protected void UnsubscribeEventCallback(RealtimeModelEvent _)
		{
			// Rebuilt from native code (token 0x060003F8, RVA 0x24F19E8)
			UnityEngine.Debug.LogError("The UnsubscribeEventCallback method is no longer supported. Please recompile your model.");
		}

		protected void UseModelEvent(RealtimeModelEvent @event)
		{
		}

		public void SubscribeToDynamicOnDidReadCallback(in StreamContext context)
		{
			// Rebuilt from native code (token 0x060003FA, RVA 0x24F1494)
			if (context.localID == _dynamicOnDidReadLastSubscriptionUpdateID) return;
			this.OnDynamicWillReadWrapper(in context);
			_dynamicOnDidReadLastSubscriptionUpdateID = context.localID;
			if (_room == null) {
				_queueSubscribeToDynamicOnDidReadCallback = true;
				return;
			}
			_room.SubscribeToDynamicOnDidReadCallback(this);
		}

		protected virtual void OnWillWriteWrapper()
		{
			// Rebuilt from native code (token 0x060003FB, RVA 0x24F1AA4)

		}

		protected virtual void OnWillReadWrapper()
		{
			// Rebuilt from native code (token 0x060003FC, RVA 0x24F1AA8)

		}

		protected virtual void OnDidWriteWrapper()
		{
			// Rebuilt from native code (token 0x060003FD, RVA 0x24F1AAC)

		}

		protected virtual void OnDidReadWrapper()
		{
			// Rebuilt from native code (token 0x060003FE, RVA 0x24F1AB0)

		}

		protected virtual void OnDynamicWillReadWrapper(in StreamContext context)
		{
			// Rebuilt from native code (token 0x060003FF, RVA 0x24F1AB4)

		}

		protected virtual void OnDynamicDidReadWrapper()
		{
			// Rebuilt from native code (token 0x06000400, RVA 0x24F1AB8)

		}

		internal void SafeInvokeOnWillWrite()
		{
			// Rebuilt from native code (token 0x06000401, RVA 0x24F1ABC)
			try {
				this.OnWillWriteWrapper();
			} catch (Exception exception) {
				UnityEngine.Debug.LogException(exception);
				UnityEngine.Debug.LogError(String.Format("An exception was thrown during the {0} callback on {1}.", "OnWillWrite", this));
			}
		}

		internal void SafeInvokeOnWillRead()
		{
			// Rebuilt from native code (token 0x06000402, RVA 0x24F1BB4)
			try {
				this.OnWillReadWrapper();
			} catch (Exception exception) {
				UnityEngine.Debug.LogException(exception);
				UnityEngine.Debug.LogError(String.Format("An exception was thrown during the {0} callback on {1}.", "OnWillRead", this));
			}
		}

		internal void SafeInvokeOnDidWrite()
		{
			// Rebuilt from native code (token 0x06000403, RVA 0x24F1CAC)
			try {
				this.OnDidWriteWrapper();
			} catch (Exception exception) {
				UnityEngine.Debug.LogException(exception);
				UnityEngine.Debug.LogError(String.Format("An exception was thrown during the {0} callback on {1}.", "OnDidWrite", this));
			}
		}

		internal void SafeInvokeOnDidRead()
		{
			// Rebuilt from native code (token 0x06000404, RVA 0x24F1DA4)
			try {
				this.OnDidReadWrapper();
			} catch (Exception exception) {
				UnityEngine.Debug.LogException(exception);
				UnityEngine.Debug.LogError(String.Format("An exception was thrown during the {0} callback on {1}.", "OnDidRead", this));
			}
		}

		internal void SafeInvokeDynamicOnDidRead(in StreamContext context)
		{
			// Rebuilt from native code (token 0x06000405, RVA 0x24F1E9C)
			if (!(_metaModel == null || _ownerIDDidChangeUpdateID != context.localID)) {
				FireOwnerIDSelfDidChangeEvent(_metaModel.ownerID);
			}
			try {
				this.OnDynamicDidReadWrapper();
			} catch (Exception exception) {
				UnityEngine.Debug.LogException(exception);
				UnityEngine.Debug.LogError(String.Format("An exception was thrown during the {0} callback on {1}.", "DynamicOnDidRead", this));
			}
		}

		private int GetOwnerIDSelf()
		{
			// Rebuilt from native code (token 0x06000406, RVA 0x24F2090)
			if (_metaModel == null) {
				return -1;
			}
			return _metaModel.ownerID;
		}

		private int GetOwnerIDInHierarchy()
		{
			// Rebuilt from native code (token 0x06000407, RVA 0x24F20A8)
			int num;
			if (_metaModel == null) {
				num = -1;
			} else {
				num = _metaModel.ownerID;
			}
			if (_parent != null) {
				var ownerIDInHierarchy = _parent.GetOwnerIDInHierarchy();
				if (!(ownerIDInHierarchy == -1)) {
					if (num == -1) {
						return ownerIDInHierarchy;
					}
					if (num == ownerIDInHierarchy) {
						return ownerIDInHierarchy;
					}
					UnityEngine.Debug.LogError("Parent owner conflicts with model owner. No one will be able to edit this model tree.");
					return ownerIDInHierarchy;
				}
			}
			return num;
		}

		[Obsolete("This method is deprecated. Use SetOwnership instead.")]
		public void RequestOwnership(int ownerID)
		{
			// Rebuilt from native code (token 0x06000409, RVA 0x24F2180)
			SetOwnership(ownerID, false);
		}

		public void RequestOwnership(bool sendRedundantUpdates = false)
		{
		}

		public void SetOwnership(int ownerID, bool sendRedundantUpdates = false)
		{
			// Rebuilt from native code (token 0x06000413, RVA 0x24F2188)
			if (_metaModel == null) {
				UnityEngine.Debug.LogError("SetOwnership called on a model without a meta-model. Use [RealtimeModel(createMetaModel: true)] on your custom model to enable ownership."); return;
			}
			SetOwnershipInternal(ownerID, sendRedundantUpdates);
		}

		public void ClearOwnership(bool sendRedundantUpdates = false)
		{
			// Rebuilt from native code (token 0x06000414, RVA 0x24F2524)
			if (_metaModel == null) {
				UnityEngine.Debug.LogError("ClearOwnership called on a model without a meta-model. Use [RealtimeModel(createMetaModel: true)] on your custom model to enable ownership."); return;
			}
			SetOwnershipInternal(-1, sendRedundantUpdates);
		}

		private void SetOwnershipInternal(int nextOwnerID, bool sendRedundantUpdates)
		{
		}

		private void FireOwnerIDSelfDidChangeEvent(int value)
		{
			// Rebuilt from native code (token 0x06000418, RVA 0x24F1FC8)
			if ((object)ownerIDSelfDidChange == null) return;
			try {
				ownerIDSelfDidChange.Invoke(this, value);
			} catch (Exception exception) {
				UnityEngine.Debug.LogException(exception);
			}
		}

		protected void InvalidateCachedLength()
		{
			// Rebuilt from native code (token 0x0600041C, RVA 0x24F1544)
			var realtimeModel = this;
			while (true) {
				if (!(realtimeModel._cachedReliableLength != -1)) {
					if (realtimeModel._cachedUnreliableLength == -1) return;
				}
				realtimeModel._cachedReliableLength = -1;
				realtimeModel._cachedUnreliableLength = -1;
				if (realtimeModel._parent != null) {
					realtimeModel = realtimeModel._parent;
					continue;
				}
				break;
			}
		}

		protected void InvalidateReliableLength()
		{
			// Rebuilt from native code (token 0x0600041D, RVA 0x24F151C)
			var realtimeModel = this;
			while (realtimeModel._cachedReliableLength != -1) {
				realtimeModel._cachedReliableLength = -1;
				if (realtimeModel._parent != null) {
					realtimeModel = realtimeModel._parent;
					continue;
				}
				break;
			}
		}

		protected void InvalidateUnreliableLength()
		{
			// Rebuilt from native code (token 0x0600041E, RVA 0x24F2758)
			var realtimeModel = this;
			while (realtimeModel._cachedUnreliableLength != -1) {
				realtimeModel._cachedUnreliableLength = -1;
				if (realtimeModel._parent != null) {
					realtimeModel = realtimeModel._parent;
					continue;
				}
				break;
			}
		}

		protected void InvalidateContextLength(StreamContext context)
		{
			// Rebuilt from native code (token 0x0600041F, RVA 0x24F2778)
			if (context.reliableChannel) {
				var realtimeModel = this;
				while (realtimeModel._cachedReliableLength != -1) {
					realtimeModel._cachedReliableLength = -1;
					if (realtimeModel._parent != null) {
						realtimeModel = realtimeModel._parent;
						continue;
					}
					break;
				}
			}
			if (!context.unreliableChannel) return;
			var realtimeModel2 = this;
			while (realtimeModel2._cachedUnreliableLength != -1) {
				realtimeModel2._cachedUnreliableLength = -1;
				if (realtimeModel2._parent != null) {
					realtimeModel2 = realtimeModel2._parent;
					continue;
				}
				break;
			}
		}

		internal void InvalidateParentCachedLengthIfNeeded()
		{
			// Rebuilt from native code (token 0x06000420, RVA 0x24F27DC)
			if (_cachedReliableLength == -1 && _parent != null) {
				var realtimeModel = _parent;
				while (realtimeModel._cachedReliableLength != -1) {
					realtimeModel._cachedReliableLength = -1;
					if (realtimeModel._parent != null) {
						realtimeModel = realtimeModel._parent;
						continue;
					}
					break;
				}
			}
			if (_cachedUnreliableLength == -1 && _parent != null) {
				var realtimeModel2 = _parent;
				while (realtimeModel2._cachedUnreliableLength != -1) {
					realtimeModel2._cachedUnreliableLength = -1;
					if (realtimeModel2._parent != null) {
						realtimeModel2 = realtimeModel2._parent;
						continue;
					}
					break;
				}
			}
		}

		internal void InvalidateUnreliableLengthInternal()
		{
			// Rebuilt from native code (token 0x06000421, RVA 0x24F2848)
			var realtimeModel = this;
			while (realtimeModel._cachedUnreliableLength != -1) {
				realtimeModel._cachedUnreliableLength = -1;
				if (realtimeModel._parent != null) {
					realtimeModel = realtimeModel._parent;
					continue;
				}
				break;
			}
		}

		int IStreamWriter.WriteLength(StreamContext context)
		{
			return 0;
		}

		protected abstract int WriteLength(StreamContext context);

		void IStreamWriter.Write(WriteStream stream, StreamContext context)
		{
		}

		protected abstract void Write(WriteStream stream, StreamContext context);

		void IStreamReader.Read(ReadStream stream, StreamContext context)
		{
		}

		protected abstract void Read(ReadStream stream, StreamContext context);
	}
}
