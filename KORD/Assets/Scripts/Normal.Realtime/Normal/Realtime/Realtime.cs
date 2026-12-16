using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Normal.Realtime.Serialization;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;
using UnityEngineInternal;

namespace Normal.Realtime
{
	[AddComponentMenu("Normcore/Realtime")]
	public class Realtime : MonoBehaviour, ISerializationCallbackReceiver
	{
		public struct InstantiateOptions
		{
			public bool? ownedByClient;

			public bool? preventOwnershipTakeover;

			public bool? destroyWhenOwnerLeaves;

			public bool? destroyWhenLastClientLeaves;

			public Realtime useInstance;

			public static readonly InstantiateOptions defaults;
		}

		public delegate void RealtimeEvent(Realtime realtime);

		public delegate void RealtimeDisconnectEvent(Realtime realtime, DisconnectEvent disconnectEvent);

		[Serializable]
		public struct JoinRoomOnStartOptions
		{
			public enum Mode
			{
				RoomByName = 0,
				NextAvailableRoom = 1,
				OfflineRoom = 2
			}

			internal static readonly JoinRoomOnStartOptions defaults;

			[SerializeField]
			internal bool _enabled;

			[SerializeField]
			internal Mode _mode;

			[SerializeField]
			internal string _roomName;

			[SerializeField]
			internal string _roomGroupName;

			[SerializeField]
			internal int _roomCapacity;

			[SerializeField]
			internal string _roomServerConfiguration;

			public bool enabled
			{
				get
				{
					// Rebuilt from native code (token 0x060004CC, RVA 0x24FA9D8)
					return _enabled;
				}
			}

			public Mode mode => Mode.RoomByName;

			public string roomName
			{
				get
				{
					// Rebuilt from native code (token 0x060004CE, RVA 0x24FA9E8)
					return _roomName;
				}
			}

			public string roomGroupName
			{
				get
				{
					// Rebuilt from native code (token 0x060004CF, RVA 0x24FA9F0)
					return _roomGroupName;
				}
			}

			public int roomCapacity
			{
				get
				{
					// Rebuilt from native code (token 0x060004D0, RVA 0x24FA9F8)
					return _roomCapacity;
				}
			}

			public string roomServerConfiguration
			{
				get
				{
					// Rebuilt from native code (token 0x060004D1, RVA 0x24FAA00)
					return _roomServerConfiguration;
				}
			}
		}

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass115_0
		{
			public TaskCompletionSource<bool> sceneViewsConnectedCompletionSource;

			public CancellationToken cancellationToken;

			internal void _003CWaitForConnectSceneViewsAsync_003Eb__0()
			{
			}
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CConnect_003Ed__102 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public Realtime _003C_003E4__this;

			public string roomName;

			public Room.ConnectOptions connectOptions;

			private TaskAwaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CConnectAsync_003Ed__103 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public Realtime _003C_003E4__this;

			public Room.ConnectOptions connectOptions;

			public string roomName;

			public CancellationToken cancellationToken;

			private TaskAwaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CConnectDirectlyToQuickmatchRoom_003Ed__104 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public Realtime _003C_003E4__this;

			public string roomGroupName;

			public string roomCode;

			public Room.ConnectOptions connectOptions;

			public Room.QuickmatchOptions quickmatchOptions;

			private TaskAwaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CConnectDirectlyToQuickmatchRoomAsync_003Ed__105 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public Realtime _003C_003E4__this;

			public Room.ConnectOptions connectOptions;

			public string roomGroupName;

			public string roomCode;

			public Room.QuickmatchOptions quickmatchOptions;

			public CancellationToken cancellationToken;

			private TaskAwaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[CompilerGenerated]
		private sealed class _003CConnectSceneViewsToDatastoreTimeout_003Ed__121 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public HashSet<RealtimeView> viewsThatAreConnectingToTheDatastore;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CConnectSceneViewsToDatastoreTimeout_003Ed__121(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CConnectToNextAvailableQuickmatchRoom_003Ed__106 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public Realtime _003C_003E4__this;

			public string roomGroupName;

			public int capacity;

			public Room.ConnectOptions connectOptions;

			public Room.QuickmatchOptions quickmatchOptions;

			private TaskAwaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CConnectToNextAvailableQuickmatchRoomAsync_003Ed__107 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public Realtime _003C_003E4__this;

			public Room.ConnectOptions connectOptions;

			public string roomGroupName;

			public int capacity;

			public Room.QuickmatchOptions quickmatchOptions;

			public CancellationToken cancellationToken;

			private TaskAwaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CGetRegionsListAsync_003Ed__99 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<Room.GetRegionsListResponse> _003C_003Et__builder;

			public Realtime _003C_003E4__this;

			public Room.GetRegionsListOptions options;

			public CancellationToken cancellationToken;

			private TaskAwaiter<Room.GetRegionsListResponse> _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CWaitForConnectSceneViewsAsync_003Ed__115 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public CancellationToken cancellationToken;

			public Realtime _003C_003E4__this;

			private _003C_003Ec__DisplayClass115_0 _003C_003E8__1;

			private CancellationTokenRegistration _003Cregistration_003E5__2;

			private object _003C_003E7__wrap2;

			private int _003C_003E7__wrap3;

			private TaskAwaiter<bool> _003C_003Eu__1;

			private ValueTaskAwaiter _003C_003Eu__2;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private static readonly HashSet<Realtime> __instances;

		internal static Action didConnectOrDisconnect;

		private const string __unsupportedInstantiateMessage = "This version of Realtime.Instantiate() is not supported. Please use Realtime.Instantiate(string prefabName).";

		private const string __unsupportedDestroyMessage = "This version of Realtime.Destroy() is not supported. Please use Realtime.Destroy(GameObject gameObject) or Realtime.Destroy(RealtimeView realtimeView).";

		[SerializeField]
		private bool _autoInitialized;

		[SerializeField]
		[FormerlySerializedAs("_appKey")]
		private string _obsoleteAppKey;

		[SerializeField]
		private NormcoreAppSettings _normcoreAppSettings;

		[SerializeField]
		private JoinRoomOnStartOptions _joinRoomOnStartOptions;

		private Room _room;

		private HashSet<RealtimeView> _sceneViews;

		private bool _sceneViewsConnected;

		private TaskCompletionSource<bool> _sceneViewsConnectedCompletionSource;

		private HashSet<RealtimeView> _prefabViews;

		private GameObject _lastPrefabInstantiated;

		private Coroutine _connectSceneViewsTimeoutRoutine;

		private bool _canMoveToReadyState;

		private const int __currentVersion = 1;

		[SerializeField]
		private int _serializedVersion;

		[SerializeField]
		private bool _joinRoomOnStart;

		[SerializeField]
		private string _roomToJoinOnStart;

		[SerializeField]
		private bool _useOfflineModeForJoinRoomOnStart;

		public static IReadOnlyCollection<Realtime> instances
		{
			get
			{
				// Rebuilt from native code (token 0x0600045E, RVA 0x24F4C74)
				return global::Normal.Realtime.Realtime.__instances;
			}
		}

		public JoinRoomOnStartOptions joinRoomOnStartOptions
		{
			get
			{
				// Rebuilt from native code (token 0x06000480, RVA 0x24F6404)
				global::Normal.Realtime.Realtime.JoinRoomOnStartOptions result = default;
				result = _joinRoomOnStartOptions;
				return result;
			}
		}

		[Obsolete("This property is deprecated. Use joinRoomOnStartOptions.enabled instead.")]
		public bool joinRoomOnStart
		{
			get
			{
				// Rebuilt from native code (token 0x06000481, RVA 0x24F6418)
				return _joinRoomOnStartOptions._enabled;
			}
		}

		[Obsolete("This property is deprecated. Use joinRoomOnStartOptions.roomName instead.")]
		public string roomToJoinOnStart
		{
			get
			{
				// Rebuilt from native code (token 0x06000482, RVA 0x24F646C)
				return _joinRoomOnStartOptions._roomName;
			}
		}

		[Obsolete("This property is deprecated. Use joinRoomOnStartOptions.roomServerConfiguration instead.")]
		public string roomServerConfigurationToJoinOnStart
		{
			get
			{
				// Rebuilt from native code (token 0x06000483, RVA 0x24F64C0)
				return _joinRoomOnStartOptions._roomServerConfiguration;
			}
		}

		[Obsolete("This property is deprecated. Use joinRoomOnStartOptions.mode instead.")]
		public bool useOfflineModeForJoinRoomOnStart
		{
			get
			{
				// Rebuilt from native code (token 0x06000484, RVA 0x24F6514)
				return _joinRoomOnStartOptions._mode == global::Normal.Realtime.Realtime.JoinRoomOnStartOptions.Mode.OfflineRoom;
			}
		}

		public NormcoreAppSettings normcoreAppSettings
		{
			get
			{
				// Rebuilt from native code (token 0x06000485, RVA 0x24F6570)
				return _normcoreAppSettings;
			}
			set
			{
				// Rebuilt from native code (token 0x06000486, RVA 0x24F6578)
				_normcoreAppSettings = value;
			}
		}

		public Room room
		{
			get
			{
				// Rebuilt from native code (token 0x06000487, RVA 0x24F6580)
				return _room;
			}
			set
			{
				// Rebuilt from native code (token 0x06000488, RVA 0x24F6588)
				SetRoom(value);
			}
		}

		public bool connecting => false;

		public bool connected
		{
			get
			{
				// Rebuilt from native code (token 0x0600048A, RVA 0x24EFE14)
				bool flag;
				if (_room == null) {
					flag = false;
				} else if (!_room.connected) {
					flag = false;
				} else {
					flag = _sceneViewsConnected;
				}
				return flag;
			}
		}

		public bool disconnected
		{
			get
			{
				// Rebuilt from native code (token 0x0600048B, RVA 0x24F6A70)
				if (_room == null) {
					return true;
				}
				return _room.disconnected;
			}
		}

		public int clientID
		{
			get
			{
				// Rebuilt from native code (token 0x0600048C, RVA 0x24F6A88)
				if (_room == null) {
					return -1;
				}
				return _room.clientID;
			}
		}

		public string roomName
		{
			get
			{
				// Rebuilt from native code (token 0x0600048D, RVA 0x24F6AA0)
				if (_room == null) {
					return null;
				}
				return _room.name;
			}
		}

		public double roomTime
		{
			get
			{
				// Rebuilt from native code (token 0x0600048E, RVA 0x24F6AB8)
				if (_room == null) {
					return 0;
				}
				return _room.time;
			}
		}

		public DateTime? roomDateTime => null;

		public float ping
		{
			get
			{
				// Rebuilt from native code (token 0x06000490, RVA 0x24F6AF4)
				if (_room == null) {
					return -1f;
				}
				return _room.ping;
			}
		}

		public Room.RegionMetadata? region => null;

		public event RealtimeEvent didConnectToRoom;

		public event RealtimeEvent didDisconnectFromRoom;

		public event RealtimeDisconnectEvent didDisconnectFromRoomWithEvent;

		public static GameObject Instantiate(string prefabName, InstantiateOptions? options)
		{
			return null;
		}

		public static GameObject Instantiate(string prefabName, Vector3 position, Quaternion rotation, InstantiateOptions? options)
		{
			return null;
		}

		[Obsolete("Use Realtime.Instantiate(string, InstantiateOptions?).")]
		public static GameObject Instantiate(string prefabName, Realtime useInstance)
		{
			// Rebuilt from native code (token 0x06000461, RVA 0x24F55A0)
			return global::Normal.Realtime.Realtime.Instantiate(prefabName, true, false, true, useInstance);
		}

		[Obsolete("Use Realtime.Instantiate(string, InstantiateOptions?).")]
		public static GameObject Instantiate(string prefabName, bool ownedByClient = true, bool preventOwnershipTakeover = false, bool destroyWhenOwnerOrLastClientLeaves = true, Realtime useInstance = null)
		{
			return null;
		}

		[Obsolete("Use Realtime.Instantiate(string, Vector3, Quaternion, InstantiateOptions?) instead.")]
		public static GameObject Instantiate(string prefabName, Vector3 position, Quaternion rotation, bool ownedByClient = true, bool preventOwnershipTakeover = false, bool destroyWhenOwnerOrLastClientLeaves = true, Realtime useInstance = null)
		{
			// Rebuilt from native code (token 0x06000463, RVA 0x24F5700)
			var gameObject = global::Normal.Realtime.Realtime.Instantiate(prefabName, ownedByClient, preventOwnershipTakeover, destroyWhenOwnerOrLastClientLeaves, useInstance);
			global::Normal.Realtime.Realtime.RepositionRealtimePrefab(gameObject, position, rotation);
			return gameObject;
		}

		private static Realtime FindRealtimeInstance()
		{
			return null;
		}

		internal static bool TryGetUniqueRealtimeFromScene(Scene scene, out Realtime realtime)
		{
			realtime = null;
			return false;
		}

		private static void RepositionRealtimePrefab(GameObject gameObject, Vector3 position, Quaternion rotation)
		{
		}

		public static void Destroy(GameObject gameObject)
		{
		}

		public static void Destroy(RealtimeView realtimeView)
		{
		}

		[Obsolete("This version of Realtime.Instantiate() is not supported. Please use Realtime.Instantiate(string prefabName).", true)]
		[TypeInferenceRule(TypeInferenceRules.TypeOfFirstArgument)]
		public new static UnityEngine.Object Instantiate(UnityEngine.Object original, Vector3 position, Quaternion rotation, Transform parent)
		{
			// Rebuilt from native code (token 0x06000469, RVA 0x24F5E54)
			throw new NotImplementedException("This version of Realtime.Instantiate() is not supported. Please use Realtime.Instantiate(string prefabName).");
		}

		[TypeInferenceRule(TypeInferenceRules.TypeOfFirstArgument)]
		[Obsolete("This version of Realtime.Instantiate() is not supported. Please use Realtime.Instantiate(string prefabName).", true)]
		public new static UnityEngine.Object Instantiate(UnityEngine.Object original)
		{
			// Rebuilt from native code (token 0x0600046A, RVA 0x24F5EA0)
			throw new NotImplementedException("This version of Realtime.Instantiate() is not supported. Please use Realtime.Instantiate(string prefabName).");
		}

		[Obsolete("This version of Realtime.Instantiate() is not supported. Please use Realtime.Instantiate(string prefabName).", true)]
		[TypeInferenceRule(TypeInferenceRules.TypeOfFirstArgument)]
		public new static UnityEngine.Object Instantiate(UnityEngine.Object original, Vector3 position, Quaternion rotation)
		{
			// Rebuilt from native code (token 0x0600046B, RVA 0x24F5EEC)
			throw new NotImplementedException("This version of Realtime.Instantiate() is not supported. Please use Realtime.Instantiate(string prefabName).");
		}

		[Obsolete("This version of Realtime.Instantiate() is not supported. Please use Realtime.Instantiate(string prefabName).", true)]
		public new static T Instantiate<T>(T original, Transform parent, bool worldPositionStays) where T : UnityEngine.Object
		{
			// Rebuilt from native code (token 0x0600046C, RVA 0x17AC65C)
			throw new NotImplementedException("This version of Realtime.Instantiate() is not supported. Please use Realtime.Instantiate(string prefabName).");
		}

		[Obsolete("This version of Realtime.Instantiate() is not supported. Please use Realtime.Instantiate(string prefabName).", true)]
		public new static T Instantiate<T>(T original) where T : UnityEngine.Object
		{
			// Rebuilt from native code (token 0x0600046D, RVA 0x17AC5CC)
			throw new NotImplementedException("This version of Realtime.Instantiate() is not supported. Please use Realtime.Instantiate(string prefabName).");
		}

		[Obsolete("This version of Realtime.Instantiate() is not supported. Please use Realtime.Instantiate(string prefabName).", true)]
		public new static T Instantiate<T>(T original, Transform parent) where T : UnityEngine.Object
		{
			// Rebuilt from native code (token 0x0600046E, RVA 0x17AC614)
			throw new NotImplementedException("This version of Realtime.Instantiate() is not supported. Please use Realtime.Instantiate(string prefabName).");
		}

		[Obsolete("This version of Realtime.Instantiate() is not supported. Please use Realtime.Instantiate(string prefabName).", true)]
		public new static T Instantiate<T>(T original, Vector3 position, Quaternion rotation, Transform parent) where T : UnityEngine.Object
		{
			// Rebuilt from native code (token 0x0600046F, RVA 0x17AC6EC)
			throw new NotImplementedException("This version of Realtime.Instantiate() is not supported. Please use Realtime.Instantiate(string prefabName).");
		}

		[Obsolete("This version of Realtime.Instantiate() is not supported. Please use Realtime.Instantiate(string prefabName).", true)]
		public new static T Instantiate<T>(T original, Vector3 position, Quaternion rotation) where T : UnityEngine.Object
		{
			// Rebuilt from native code (token 0x06000470, RVA 0x17AC6A4)
			throw new NotImplementedException("This version of Realtime.Instantiate() is not supported. Please use Realtime.Instantiate(string prefabName).");
		}

		[Obsolete("This version of Realtime.Instantiate() is not supported. Please use Realtime.Instantiate(string prefabName).", true)]
		public static GameObject Instantiate(GameObject original)
		{
			// Rebuilt from native code (token 0x06000471, RVA 0x24F5F38)
			throw new NotImplementedException("This version of Realtime.Instantiate() is not supported. Please use Realtime.Instantiate(string prefabName).");
		}

		[Obsolete("This version of Realtime.Instantiate() is not supported. Please use Realtime.Instantiate(string prefabName).", true)]
		[TypeInferenceRule(TypeInferenceRules.TypeOfFirstArgument)]
		public new static UnityEngine.Object Instantiate(UnityEngine.Object original, Transform parent, bool instantiateInWorldSpace)
		{
			// Rebuilt from native code (token 0x06000472, RVA 0x24F5F84)
			throw new NotImplementedException("This version of Realtime.Instantiate() is not supported. Please use Realtime.Instantiate(string prefabName).");
		}

		[Obsolete("This version of Realtime.Instantiate() is not supported. Please use Realtime.Instantiate(string prefabName).", true)]
		[TypeInferenceRule(TypeInferenceRules.TypeOfFirstArgument)]
		public new static UnityEngine.Object Instantiate(UnityEngine.Object original, Transform parent)
		{
			// Rebuilt from native code (token 0x06000473, RVA 0x24F5FD0)
			throw new NotImplementedException("This version of Realtime.Instantiate() is not supported. Please use Realtime.Instantiate(string prefabName).");
		}

		[Obsolete("This version of Realtime.Destroy() is not supported. Please use Realtime.Destroy(GameObject gameObject) or Realtime.Destroy(RealtimeView realtimeView).", true)]
		public new static void Destroy(UnityEngine.Object obj)
		{
			// Rebuilt from native code (token 0x06000474, RVA 0x24F601C)
			throw new NotImplementedException("This version of Realtime.Destroy() is not supported. Please use Realtime.Destroy(GameObject gameObject) or Realtime.Destroy(RealtimeView realtimeView).");
		}

		[Obsolete("This version of Realtime.Destroy() is not supported. Please use Realtime.Destroy(GameObject gameObject) or Realtime.Destroy(RealtimeView realtimeView).", true)]
		public new static void Destroy(UnityEngine.Object obj, float t)
		{
		}

		[Obsolete("This version of Realtime.Destroy() is not supported. Please use Realtime.Destroy(GameObject gameObject) or Realtime.Destroy(RealtimeView realtimeView).", true)]
		public new static void DestroyImmediate(UnityEngine.Object obj, bool allowDestroyingAssets)
		{
		}

		[Obsolete("This version of Realtime.Destroy() is not supported. Please use Realtime.Destroy(GameObject gameObject) or Realtime.Destroy(RealtimeView realtimeView).", true)]
		public new static void DestroyImmediate(UnityEngine.Object obj)
		{
		}

		[Obsolete("This version of Realtime.Destroy() is not supported. Please use Realtime.Destroy(GameObject gameObject) or Realtime.Destroy(RealtimeView realtimeView).", true)]
		public new static void DestroyObject(UnityEngine.Object obj, float t)
		{
			// Rebuilt from native code (token 0x06000478, RVA 0x24F611C)
			global::Normal.Realtime.Realtime.Destroy(null, 0f);
		}

		[Obsolete("This version of Realtime.Destroy() is not supported. Please use Realtime.Destroy(GameObject gameObject) or Realtime.Destroy(RealtimeView realtimeView).", true)]
		public new static void DestroyObject(UnityEngine.Object obj)
		{
		}

		private void Awake()
		{
		}

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnApplicationQuit()
		{
		}

		internal void SetCanMoveToReadyState()
		{
			// Rebuilt from native code (token 0x06000496, RVA 0x24F4654)
			_canMoveToReadyState = true;
		}

		private void FireDidConnectToRoom()
		{
		}

		private void FireDidDisconnectFromRoom(DisconnectEvent disconnectEvent)
		{
		}

		[AsyncStateMachine(typeof(_003CGetRegionsListAsync_003Ed__99))]
		public Task<Room.GetRegionsListResponse> GetRegionsListAsync(Room.GetRegionsListOptions options = default(Room.GetRegionsListOptions), CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[Obsolete("Using an IModel for the room model is obsolete. Please recompile your room model.")]
		public void Connect(string roomName, IModel roomModel)
		{
		}

		public void Connect(string roomName, RealtimeModel roomModel)
		{
		}

		[AsyncStateMachine(typeof(_003CConnect_003Ed__102))]
		public void Connect(string roomName, Room.ConnectOptions connectOptions = default(Room.ConnectOptions))
		{
		}

		[AsyncStateMachine(typeof(_003CConnectAsync_003Ed__103))]
		public Task ConnectAsync(string roomName, Room.ConnectOptions connectOptions = default(Room.ConnectOptions), CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CConnectDirectlyToQuickmatchRoom_003Ed__104))]
		public void ConnectDirectlyToQuickmatchRoom(string roomGroupName, string roomCode, Room.ConnectOptions connectOptions = default(Room.ConnectOptions), Room.QuickmatchOptions quickmatchOptions = default(Room.QuickmatchOptions))
		{
		}

		[AsyncStateMachine(typeof(_003CConnectDirectlyToQuickmatchRoomAsync_003Ed__105))]
		public Task ConnectDirectlyToQuickmatchRoomAsync(string roomGroupName, string roomCode, Room.ConnectOptions connectOptions = default(Room.ConnectOptions), Room.QuickmatchOptions quickmatchOptions = default(Room.QuickmatchOptions), CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CConnectToNextAvailableQuickmatchRoom_003Ed__106))]
		public void ConnectToNextAvailableQuickmatchRoom(string roomGroupName, int capacity, Room.ConnectOptions connectOptions = default(Room.ConnectOptions), Room.QuickmatchOptions quickmatchOptions = default(Room.QuickmatchOptions))
		{
		}

		[AsyncStateMachine(typeof(_003CConnectToNextAvailableQuickmatchRoomAsync_003Ed__107))]
		public Task ConnectToNextAvailableQuickmatchRoomAsync(string roomGroupName, int capacity, Room.ConnectOptions connectOptions = default(Room.ConnectOptions), Room.QuickmatchOptions quickmatchOptions = default(Room.QuickmatchOptions), CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		public void Disconnect()
		{
			// Rebuilt from native code (token 0x060004A2, RVA 0x24F71D0)
			StopConnectSceneViewsTimeout();
			if (_room == null) return;
			_room.Disconnect();
		}

		public void NormcorePrivate_SidecarKickClient(int clientID, string message, string context = null, bool shouldAutoReconnect = false)
		{
			// Rebuilt from native code (token 0x060004A3, RVA 0x24F7D88)
			if (_room == null) return;
			_room.NormcorePrivate_SidecarKickClient(clientID, message, context, shouldAutoReconnect);
		}

		private void RoomConnectionStateChanged(Room room, Room.ConnectionState previousConnectionState, Room.ConnectionState connectionState)
		{
		}

		private void SetRoom(Room room)
		{
		}

		private void UseNormcoreAppSettingsIfNeeded(ref string appKey, ref string matcherURL, bool offlineMode)
		{
		}

		internal void RegisterSceneRealtimeView(RealtimeView view)
		{
		}

		internal void UnregisterSceneRealtimeView(RealtimeView view, bool isViewDestroyed = false)
		{
		}

		[AsyncStateMachine(typeof(_003CWaitForConnectSceneViewsAsync_003Ed__115))]
		private Task WaitForConnectSceneViewsAsync(CancellationToken cancellationToken)
		{
			return null;
		}

		private void InterruptConnectSceneViews(Exception withException = null)
		{
			// Rebuilt from native code (token 0x060004AA, RVA 0x24F8244)
			if (_sceneViewsConnectedCompletionSource == null) return;
			if (withException == null) {
				_sceneViewsConnectedCompletionSource.TrySetCanceled();
			} else {
				_sceneViewsConnectedCompletionSource.TrySetException(withException);
			}
			_sceneViewsConnectedCompletionSource = null;
		}

		private void ConnectSceneViewsToDatastore(Action didConnectSceneViewsToDatastore)
		{
		}

		private void CompleteConnectSceneViews(TaskCompletionSource<bool> taskCompletionSource, Action didConnectSceneViewsToDatastore)
		{
		}

		private void StartConnectSceneViewsTimeout(HashSet<RealtimeView> viewsThatAreConnectingToTheDatastore)
		{
			// Rebuilt from native code (token 0x060004AD, RVA 0x24F99B8)
			_connectSceneViewsTimeoutRoutine = StartCoroutine(ConnectSceneViewsToDatastoreTimeout(viewsThatAreConnectingToTheDatastore));
		}

		private void StopConnectSceneViewsTimeout()
		{
			// Rebuilt from native code (token 0x060004AE, RVA 0x24F7D44)
			if (_connectSceneViewsTimeoutRoutine == null) return;
			StopCoroutine(_connectSceneViewsTimeoutRoutine);
			_connectSceneViewsTimeoutRoutine = null;
		}

		[IteratorStateMachine(typeof(_003CConnectSceneViewsToDatastoreTimeout_003Ed__121))]
		private IEnumerator ConnectSceneViewsToDatastoreTimeout(HashSet<RealtimeView> viewsThatAreConnectingToTheDatastore)
		{
			return null;
		}

		private void ConnectSceneViewToDatastore(RealtimeView view, Action<bool> completionHandler)
		{
		}

		private void DisconnectSceneViewsFromDatastore()
		{
		}

		private void ReplaceSceneViewModelWithFreshModel(RealtimeView view)
		{
		}

		private GameObject InstantiateInternal(string prefabName, bool ownedByClient, bool preventOwnershipTakeover, bool destroyWhenOwnerOrLastClientLeaves, bool destroyWhenOwnerLeaves, bool destroyWhenLastClientLeaves)
		{
			return null;
		}

		private void DestroyRealtimeView(RealtimeView realtimeView)
		{
		}

		private void PrefabRealtimeViewModelAdded(Datastore datastore, RealtimeViewModel model, bool remote)
		{
			// Rebuilt from native code (token 0x060004B5, RVA 0x24F9F04)
			var prefabForRealtimeViewModel = CreatePrefabForRealtimeViewModel(model);
			if (!remote) {
				_lastPrefabInstantiated = prefabForRealtimeViewModel;
			}
			RegisterViewIDs(model);
		}

		private void PrefabRealtimeViewModelRemoved(Datastore datastore, RealtimeViewModel model, bool remote)
		{
		}

		private void CreatePrefabRealtimeViewsForDatastore()
		{
		}

		private void DestroyAllPrefabRealtimeViews()
		{
		}

		private GameObject CreatePrefabForRealtimeViewModel(RealtimeViewModel model)
		{
			return null;
		}

		internal void RegisterViewIDs(RealtimeViewModel m)
		{
		}

		internal void UnregisterViewIDs(RealtimeViewModel m)
		{
		}

		private void Reset()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
			// Rebuilt from native code (token 0x060004BE, RVA 0x24FA67C)

		}

		static Realtime()
		{
			// Rebuilt from native code (token 0x060004C0, RVA 0x24FA688)
			global::Normal.Realtime.Realtime.__instances = new HashSet<global::Normal.Realtime.Realtime>();
		}
	}
}
