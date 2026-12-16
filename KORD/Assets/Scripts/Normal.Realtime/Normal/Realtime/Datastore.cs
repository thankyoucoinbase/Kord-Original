using System;
using System.Runtime.CompilerServices;
using Normal.Realtime.Collections;
using Normal.Realtime.Serialization;

namespace Normal.Realtime
{
	public class Datastore : IStreamWriter, IStreamReader
	{
		public delegate void PrefabViewModelAdded(Datastore datastore, RealtimeViewModel model, bool remote);

		public delegate void PrefabViewModelRemoved(Datastore datastore, RealtimeViewModel model, bool remote);

		private enum Properties : uint
		{
			SceneRealtimeViewModels = 4u,
			RoomModel = 5u,
			PrefabRealtimeViewModels = 6u
		}

		private RealtimeModel _roomModel;

		private readonly StreamEventDispatcher _dispatcher;

		private readonly InflightUpdateNotifier _inflightUpdateNotifier;

		private readonly RealtimeRefManager _refManager;

		private StringKeyDictionary<RealtimeViewModel> _sceneViewModels;

		private RealtimeSet<RealtimeViewModel> _prefabViewModels;

		private WriteBuffer _writeBuffer;

		private WriteStream _writeStream;

		private ReadBuffer _readBuffer;

		private ReadStream _readStream;

		private uint _localDeserializationContextID;

		public RealtimeModel roomModel
		{
			get
			{
				// Rebuilt from native code (token 0x060004F7, RVA 0x24FDC48)
				return _roomModel;
			}
		}

		internal RealtimeRefManager refManager
		{
			get
			{
				// Rebuilt from native code (token 0x060004F8, RVA 0x24FDC50)
				return _refManager;
			}
		}

		public StringKeyDictionary<RealtimeViewModel> sceneViewModels
		{
			get
			{
				// Rebuilt from native code (token 0x060004F9, RVA 0x24FDC58)
				return _sceneViewModels;
			}
		}

		public RealtimeSet<RealtimeViewModel> prefabViewModels
		{
			get
			{
				// Rebuilt from native code (token 0x060004FA, RVA 0x24FDC60)
				return _prefabViewModels;
			}
		}

		public WriteBuffer writeBuffer
		{
			get
			{
				// Rebuilt from native code (token 0x06000508, RVA 0x24FE468)
				return _writeBuffer;
			}
		}

		public event PrefabViewModelAdded prefabRealtimeViewModelAdded;

		public event PrefabViewModelRemoved prefabRealtimeViewModelRemoved;

		public void Reset(Room room, RealtimeModel roomModel = null)
		{
		}

		public RealtimeViewModel GetSceneRealtimeViewModelForUUID(byte[] sceneViewUUID)
		{
			return null;
		}

		public void ConnectSceneRealtimeViewModel(string sceneViewUUID, RealtimeViewModel sceneViewViewModel, Action<bool, RealtimeViewModel> completionHandler)
		{
		}

		private void TryInsertSceneViewModelIntoDatastore(string sceneViewUUID, RealtimeViewModel sceneViewViewModel, Action<bool, RealtimeViewModel> completionHandler, int previousAttempts = 0)
		{
		}

		public void AddPrefabRealtimeViewModel(RealtimeViewModel prefabViewModel)
		{
		}

		public bool RemovePrefabRealtimeViewModel(RealtimeViewModel model)
		{
			return false;
		}

		private void PrefabViewModelAddedToSet(RealtimeSet<RealtimeViewModel> set, RealtimeViewModel model, bool remote)
		{
			// Rebuilt from native code (token 0x06000505, RVA 0x24FE420)
			prefabRealtimeViewModelAdded?.Invoke(this, model, remote);
		}

		private void PrefabViewModelRemovedFromSet(RealtimeSet<RealtimeViewModel> set, RealtimeViewModel model, bool remote)
		{
			// Rebuilt from native code (token 0x06000506, RVA 0x24FE444)
			prefabRealtimeViewModelRemoved?.Invoke(this, model, remote);
		}

		private void GenerateViewIDsForPrefabView(RealtimeViewModel m)
		{
		}

		private void SetUpSerialization()
		{
			// Rebuilt from native code (token 0x06000509, RVA 0x24FDF40)
			_writeBuffer = new global::Normal.Realtime.Serialization.WriteBuffer();
			_writeStream = new global::Normal.Realtime.Serialization.WriteStream(_writeBuffer);
			_readBuffer = new global::Normal.Realtime.Serialization.ReadBuffer(null);
			_readStream = new global::Normal.Realtime.Serialization.ReadStream(_readBuffer);
		}

		public void Deserialize(byte[] buffer, out StreamContext context)
		{
			context = default;
		}

		public void SerializeDeltaUpdates(bool reliable, uint updateID, double roomTime)
		{
		}

		public uint GetNextDeserializationContextID()
		{
			// Rebuilt from native code (token 0x0600050C, RVA 0x24FE6E4)
			var local = _localDeserializationContextID + 1;
			_localDeserializationContextID = local;
			return local;
		}

		public uint DeserializeDeltaUpdates(byte[] buffer, bool reliable, bool updateIsFromUs, double currentRoomTime, out StreamContext context)
		{
			context = default;
			return 0u;
		}

		public int WriteLength(StreamContext context)
		{
			// Rebuilt from native code (token 0x0600050E, RVA 0x24FE984)
			int num;
			if (_roomModel == null) {
				num = 0;
			} else {
				num = global::Normal.Realtime.Serialization.WriteStream.WriteModelLength(5, _roomModel, context, false);
			}
			return (global::Normal.Realtime.Serialization.WriteStream.WriteCollectionLength(4, _sceneViewModels, context, false) + num) + global::Normal.Realtime.Serialization.WriteStream.WriteCollectionLength(6, _prefabViewModels, context, false);
		}

		public void Write(WriteStream stream, StreamContext context)
		{
		}

		public void Read(ReadStream stream, StreamContext context)
		{
		}

		internal StreamContext GetMockContext()
		{
			return default;
		}

		public Datastore()
		{
			// Rebuilt from native code (token 0x06000512, RVA 0x24FECBC)
			_dispatcher = new global::Normal.Realtime.Serialization.StreamEventDispatcher();
			_inflightUpdateNotifier = new global::Normal.Realtime.Serialization.InflightUpdateNotifier();
			_refManager = new global::Normal.Realtime.RealtimeRefManager();
		}
	}
}
