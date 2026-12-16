using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Normal.Realtime.Native;
using Normal.Realtime.Profiler;
using Normal.Realtime.Serialization;
using UnityEngine;

namespace Normal.Realtime
{
	public class Room : IDisposable
	{
		public delegate void ConnectionStateChanged(Room room, ConnectionState previousConnectionState, ConnectionState connectionState);

		public delegate void RPCMessageReceived(Room room, int senderID, byte[] data, bool reliable);

		public struct GetRegionsListOptions
		{
			public string matcherURL;

			public string appKey;

			public string webhookContext;
		}

		[JsonObject]
		public struct Location
		{
			public float latitude;

			public float longitude;

			public override string ToString()
			{
				// Rebuilt from native code (token 0x06000651, RVA 0x250B188)
				return String.Format("{0}, {1}", latitude, longitude);
			}
		}

		[JsonObject]
		public struct RegionMetadata
		{
			public string name;

			public string displayName;

			public string address;

			public Location location;

			public float? ping;

			public override string ToString()
			{
				return null;
			}
		}

		[JsonObject]
		public struct ClientMetadata
		{
			public string address;

			public Location? location;
		}

		[JsonObject]
		public struct GetRegionsListResponse
		{
			public ClientMetadata client;

			public RegionMetadata[] regions;
		}

		[JsonObject]
		public struct RoomServerOptions
		{
			public string configuration;
		}

		public struct ConnectOptions
		{
			public string matcherURL;

			public string appKey;

			public string webhookContext;

			public RoomServerOptions? roomServerOptions;

			public RealtimeModel roomModel;

			public RegionMetadata[] preferredRegions;

			public bool offlineMode;

			internal IRealtimePrefabLoadDelegate prefabLoadDelegate;

			internal IRealtimePrefabInstantiateDelegate prefabInstantiateDelegate;
		}

		public struct QuickmatchOptions
		{
			public string[] excludeRoomCodes;
		}

		public enum ConnectionState
		{
			Error = -1,
			Disconnected = 0,
			RequestingRoom = 1,
			PingingClusters = 2,
			ConnectingToRoom = 3,
			ConnectedToRoom = 4,
			Ready = 5
		}

		[JsonObject]
		private struct AppMetadata
		{
			public string identifier;

			public string buildGUID;

			public string cloudProjectId;

			public string productName;

			public string companyName;

			public string version;

			public string unityVersion;

			public string platform;

			public static AppMetadata Get()
			{
				return default;
			}
		}

		[JsonObject]
		private struct GetRegionsListRequest
		{
			public string appKey;

			public AppMetadata appMetadata;

			public string webhookContext;
		}

		[JsonObject]
		private struct ClusterPingResult
		{
			public string name;

			public string address;

			public int ping;
		}

		[JsonObject]
		private struct PreferredRegion
		{
			public string name;
		}

		[JsonObject]
		private struct ConnectToRoomRequest
		{
			public string appKey;

			public AppMetadata appMetadata;

			public string roomName;

			public string clientOffer;

			[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
			public RoomServerOptions? roomServerOptions;

			[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
			public string webhookContext;

			[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
			public ClusterPingResult[] clusterPingResults;

			[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
			public PreferredRegion[] preferredRegions;
		}

		[JsonObject]
		private struct ConnectDirectlyToQuickmatchRoomRequest
		{
			public string appKey;

			public AppMetadata appMetadata;

			public string roomGroupName;

			public string roomCode;

			public string clientOffer;

			[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
			public RoomServerOptions? roomServerOptions;

			[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
			public string webhookContext;

			[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
			public ClusterPingResult[] clusterPingResults;

			[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
			public PreferredRegion[] preferredRegions;
		}

		[JsonObject]
		private struct ConnectToNextAvailableQuickmatchRoomRequest
		{
			public string appKey;

			public AppMetadata appMetadata;

			public string roomGroupName;

			public int capacity;

			public string clientOffer;

			[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
			public RoomServerOptions? roomServerOptions;

			[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
			public string webhookContext;

			[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
			public ClusterPingResult[] clusterPingResults;

			[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
			public PreferredRegion[] preferredRegions;

			[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
			public string[] excludeRoomCodes;
		}

		[JsonObject]
		private struct PingClustersResponse
		{
			[JsonObject]
			public struct Cluster
			{
				public string name;

				public string address;
			}

			public Cluster[] clusters;
		}

		[JsonObject]
		private struct FoundRoomResponse
		{
			public string serverAnswer;

			public RegionMetadata regionMetadata;

			public string roomName;

			public bool quickmatchRoom;

			public int totalCapacity;

			public string roomGroupName;

			public string roomCode;
		}

		private abstract class ConnectStrategy
		{
			public string roomName { get; protected set; }

			public bool quickmatchRoom { get; protected set; }

			public string quickmatchRoomGroupName { get; protected set; }

			public string quickmatchRoomCode { get; protected set; }

			public int? quickmatchRoomCapacity { get; protected set; }

			public ConnectOptions connectOptions { get; }

			public QuickmatchOptions quickmatchOptions { get; }

			public ConnectStrategy(ConnectOptions connectOptions, QuickmatchOptions quickmatchOptions = default(QuickmatchOptions))
			{
				// Rebuilt from native code (token 0x06000660, RVA 0x250B5C8)
				if (String.IsNullOrWhiteSpace(connectOptions.matcherURL)) {
					connectOptions.matcherURL = "wss://normcore-matcher.normcore.io:3000";
				}
				this.connectOptions = connectOptions;
				this.quickmatchOptions = quickmatchOptions;
			}
		}

		private class ConnectToRoomStrategy : ConnectStrategy
		{
			public ConnectToRoomStrategy(string roomName, ConnectOptions connectOptions)
				: base(connectOptions, default(QuickmatchOptions))
			{
			}
		}

		private class ConnectDirectlyToQuickmatchRoomStrategy : ConnectStrategy
		{
			public ConnectDirectlyToQuickmatchRoomStrategy(string roomGroupName, string roomCode, ConnectOptions connectOptions, QuickmatchOptions quickmatchOptions)
				: base(connectOptions, quickmatchOptions)
			{
			}
		}

		private class ConnectToNextAvailableQuickmatchRoomStrategy : ConnectStrategy
		{
			public ConnectToNextAvailableQuickmatchRoomStrategy(string roomGroupName, int capacity, ConnectOptions connectOptions, QuickmatchOptions quickmatchOptions) : base(connectOptions, quickmatchOptions)
			{
				// Rebuilt from native code (token 0x06000663, RVA 0x250B8FC)
				quickmatchRoomGroupName = roomGroupName;
				quickmatchRoom = true;
				quickmatchRoomCapacity = new Nullable<int>(capacity);
			}
		}

		internal static class DisconnectCode
		{
			public const string ServerShutDown = "SERVER_SHUT_DOWN";

			public const string Kicked = "KICKED";

			public const string MessageReceiveFailed = "MESSAGE_RECEIVE_FAILED";

			public const string MessageSendFailed = "MESSAGE_SEND_FAILED";
		}

		[JsonObject]
		internal class DisconnectMessage
		{
			public string code;

			public string message;

			public string context;

			public bool shouldAutoReconnect;
		}

		public delegate void RoomEventHandler(Room sender);

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass198_0
		{
			public CancellationTokenSource linkedCts;

			internal Task<int?> _003CPingAddresses_003Eb__0(string addr)
			{
				return null;
			}
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CCancelConnectToServerTask_003Ed__166 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public Room _003C_003E4__this;

			private CancellationTokenSource _003CconnectToServerCancellation_003E5__2;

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
		private struct _003CConnect_003Ed__151 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public Room _003C_003E4__this;

			public string roomName;

			public ConnectOptions connectOptions;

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
		private struct _003CConnectAsync_003Ed__152 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public Room _003C_003E4__this;

			public ConnectOptions connectOptions;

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
		private struct _003CConnectDirectlyToQuickmatchRoom_003Ed__153 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public Room _003C_003E4__this;

			public string roomGroupName;

			public string roomCode;

			public ConnectOptions connectOptions;

			public QuickmatchOptions quickmatchOptions;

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
		private struct _003CConnectDirectlyToQuickmatchRoomAsync_003Ed__154 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public Room _003C_003E4__this;

			public ConnectOptions connectOptions;

			public string roomGroupName;

			public string roomCode;

			public QuickmatchOptions quickmatchOptions;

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
		private struct _003CConnectToNextAvailableQuickmatchRoom_003Ed__155 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public Room _003C_003E4__this;

			public string roomGroupName;

			public int capacity;

			public ConnectOptions connectOptions;

			public QuickmatchOptions quickmatchOptions;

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
		private struct _003CConnectToNextAvailableQuickmatchRoomAsync_003Ed__156 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public Room _003C_003E4__this;

			public ConnectOptions connectOptions;

			public string roomGroupName;

			public int capacity;

			public QuickmatchOptions quickmatchOptions;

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
		private struct _003CConnectToServerAsync_003Ed__163 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public Room _003C_003E4__this;

			public CancellationToken cancellationToken;

			public ConnectStrategy strategy;

			private CancellationTokenRegistration _003Cregistration_003E5__2;

			private Matcher _003Cmatcher_003E5__3;

			private object _003C_003E7__wrap3;

			private int _003C_003E7__wrap4;

			private TaskAwaiter<bool> _003C_003Eu__1;

			private object _003C_003E7__wrap5;

			private int _003C_003E7__wrap6;

			private TaskAwaiter _003C_003Eu__2;

			private ValueTaskAwaiter _003C_003Eu__3;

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
		private struct _003CConnectToServerIteration_003Ed__164 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public ConnectStrategy strategy;

			public Room _003C_003E4__this;

			public Matcher matcher;

			public CancellationToken cancellationToken;

			public ClusterPingResult[] clusterPingResults;

			private ConnectOptions _003Coptions_003E5__2;

			private Matcher.Request _003Crequest_003E5__3;

			private TaskAwaiter _003C_003Eu__1;

			private object _003C_003E7__wrap3;

			private int _003C_003E7__wrap4;

			private TaskAwaiter<string> _003C_003Eu__2;

			private TaskAwaiter<FoundRoomResponse> _003C_003Eu__3;

			private PingClustersResponse.Cluster[] _003CclustersToPing_003E5__6;

			private TaskAwaiter<PingClustersResponse> _003C_003Eu__4;

			private TaskAwaiter<int?[]> _003C_003Eu__5;

			private ValueTaskAwaiter _003C_003Eu__6;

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
		private struct _003CGetRegionsListAsync_003Ed__149 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<GetRegionsListResponse> _003C_003Et__builder;

			public GetRegionsListOptions options;

			public CancellationToken cancellationToken;

			private Matcher _003Cmatcher_003E5__2;

			private Matcher.Request _003Crequest_003E5__3;

			private GetRegionsListResponse _003Cresponse_003E5__4;

			private RegionMetadata[] _003Cregions_003E5__5;

			private object _003C_003E7__wrap5;

			private int _003C_003E7__wrap6;

			private GetRegionsListResponse _003C_003E7__wrap7;

			private object _003C_003E7__wrap8;

			private int _003C_003E7__wrap9;

			private GetRegionsListResponse _003C_003E7__wrap10;

			private TaskAwaiter<GetRegionsListResponse> _003C_003Eu__1;

			private TaskAwaiter<int?[]> _003C_003Eu__2;

			private ValueTaskAwaiter _003C_003Eu__3;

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
		private struct _003CPingAddress_003Ed__199 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<int?> _003C_003Et__builder;

			public string address;

			public CancellationToken cancellationToken;

			private Ping _003Cping_003E5__2;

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
		private struct _003CPingAddresses_003Ed__198 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<int?[]> _003C_003Et__builder;

			public string[] addresses;

			public CancellationToken cancellationToken;

			public int timeout;

			private _003C_003Ec__DisplayClass198_0 _003C_003E8__1;

			private Task<int?>[] _003CpingTasks_003E5__2;

			private Task _003CtimeoutTask_003E5__3;

			private TaskAwaiter<Task> _003C_003Eu__1;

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

		private string _name;

		private bool _quickmatchRoom;

		private string _quickmatchRoomGroupName;

		private string _quickmatchRoomCode;

		private int? _quickmatchRoomCapacity;

		private ConnectOptions _connectOptions;

		private double _time;

		private float _ping;

		private ConnectionState _connectionState;

		private DisconnectEvent _disconnectEvent;

		private bool _canMoveToReadyState;

		private double _datastoreFrameDuration;

		private bool _debugLogging;

		private IRealtimeProfilerSession _profiler;

		private bool _clientProfilingEnabled;

		private IClient _client;

		private int _clientID;

		private const int __invalidClientID = -1;

		private Task _connectToServerTask;

		private CancellationTokenSource _connectToServerCancellation;

		private TaskCompletionSource<bool> _connectCompletionSource;

		private Datastore _datastore;

		private double _deltaTime;

		private uint _nextUpdateID;

		private RealtimeModel _roomModel;

		private SessionCapture _sessionCapture;

		internal RoomEventRegistry realtimeModelCallbackRegistry;

		private ClientStateEvent _lastClientStateEvent;

		private readonly List<ClientStateEvent> _clientStateEvents;

		private List<RealtimeModel> _dynamicOnDidReadSubscribers;

		public string name
		{
			get
			{
				// Rebuilt from native code (token 0x060005E3, RVA 0x2504268)
				return _name;
			}
		}

		public bool quickmatchRoom
		{
			get
			{
				// Rebuilt from native code (token 0x060005E4, RVA 0x2504270)
				return _quickmatchRoom;
			}
		}

		public string quickmatchRoomGroupName
		{
			get
			{
				// Rebuilt from native code (token 0x060005E5, RVA 0x2504278)
				return _quickmatchRoomGroupName;
			}
		}

		public string quickmatchRoomCode
		{
			get
			{
				// Rebuilt from native code (token 0x060005E6, RVA 0x2504280)
				return _quickmatchRoomCode;
			}
		}

		public int? quickmatchRoomCapacity
		{
			get
			{
				// Rebuilt from native code (token 0x060005E7, RVA 0x2504288)
				return _quickmatchRoomCapacity;
			}
		}

		internal ConnectOptions connectOptions
		{
			get
			{
				// Rebuilt from native code (token 0x060005E8, RVA 0x2504290)
				global::Normal.Realtime.Room.ConnectOptions result = default;
				result = _connectOptions; return result;
			}
		}

		public RegionMetadata? region { get; private set; }

		public int clientID
		{
			get
			{
				// Rebuilt from native code (token 0x060005EB, RVA 0x25042DC)
				if (_sessionCapture == null || _sessionCapture.mode != global::Normal.Realtime.SessionCapture.Mode.Playback) {
					return _clientID;
				}
				return 0xFF;
			}
		}

		public double time
		{
			get
			{
				// Rebuilt from native code (token 0x060005EC, RVA 0x2504320)
				return _time;
			}
		}

		public DateTime? dateTime => null;

		public float ping
		{
			get
			{
				// Rebuilt from native code (token 0x060005EE, RVA 0x25043D8)
				return _ping;
			}
		}

		public ConnectionState connectionState => ConnectionState.Disconnected;

		public DisconnectEvent disconnectEvent
		{
			get
			{
				// Rebuilt from native code (token 0x060005F0, RVA 0x25043E8)
				return _disconnectEvent;
			}
		}

		public bool connecting
		{
			get
			{
				// Rebuilt from native code (token 0x060005F1, RVA 0x25043F0)
				return (ulong)(_connectionState - 1) < (ulong)4;
			}
		}

		public bool connected
		{
			get
			{
				// Rebuilt from native code (token 0x060005F2, RVA 0x2504404)
				return _connectionState == global::Normal.Realtime.Room.ConnectionState.Ready;
			}
		}

		public bool disconnected
		{
			get
			{
				// Rebuilt from native code (token 0x060005F3, RVA 0x2504414)
				return (ulong)(_connectionState + 1) < (ulong)2;
			}
		}

		public bool offlineMode
		{
			get
			{
				// Rebuilt from native code (token 0x060005F5, RVA 0x2504434)
				return _connectOptions.offlineMode;
			}
		}

		public double datastoreFrameDuration
		{
			get
			{
				// Rebuilt from native code (token 0x060005F6, RVA 0x250443C)
				return _datastoreFrameDuration;
			}
			set
			{
				// Rebuilt from native code (token 0x060005F7, RVA 0x2504444)
				if (!(value < 0)) {
					if (value == 0) {
						UnityEngine.Debug.LogWarning("Room: datastoreFrameDuration set to zero. The datastore will serialize changes every render frame. This may cause performance issues and will use a lot of bandwidth.");
					}
					_datastoreFrameDuration = value;
					return;
				}
				UnityEngine.Debug.LogError(String.Format("Room: datastoreFrameDuration must be greater than or equal to zero. Got {0}.", value));
			}
		}

		public bool debugLogging
		{
			get
			{
				// Rebuilt from native code (token 0x060005F8, RVA 0x250454C)
				return _debugLogging;
			}
			set
			{
				// Rebuilt from native code (token 0x060005F9, RVA 0x2504554)
				SetDebugLogging(value);
			}
		}

		public Component realtime { get; set; }

		public Datastore datastore
		{
			get
			{
				// Rebuilt from native code (token 0x060005FD, RVA 0x25045FC)
				return _datastore;
			}
		}

		internal uint nextUpdateID
		{
			get
			{
				// Rebuilt from native code (token 0x060005FE, RVA 0x2504604)
				return _nextUpdateID;
			}
		}

		internal uint serializationPassCount { get; private set; }

		internal uint deserializationPassCount { get; private set; }

		private bool sessionCaptureRecord
		{
			get
			{
				// Rebuilt from native code (token 0x06000603, RVA 0x250462C)
				if (_sessionCapture == null) {
					return false;
				}
				return _sessionCapture.mode == global::Normal.Realtime.SessionCapture.Mode.Record;
			}
		}

		private bool sessionCapturePlayback
		{
			get
			{
				// Rebuilt from native code (token 0x06000604, RVA 0x2504300)
				if (_sessionCapture == null) {
					return false;
				}
				return _sessionCapture.mode == global::Normal.Realtime.SessionCapture.Mode.Playback;
			}
		}

		internal IRealtimePrefabLoadDelegate prefabLoadDelegate { get; private set; }

		internal IRealtimePrefabInstantiateDelegate prefabInstantiateDelegate { get; private set; }

		public event ConnectionStateChanged connectionStateChanged;

		public event RPCMessageReceived rpcMessageReceived;

		public event RoomEventHandler onWillWrite;

		public event RoomEventHandler onWillRead;

		public event RoomEventHandler onDidWrite;

		public event RoomEventHandler onDidRead;

		internal void SetCanMoveToReadyState()
		{
			// Rebuilt from native code (token 0x060005F4, RVA 0x2504428)
			_canMoveToReadyState = true;
		}

		private void SetDebugLogging(bool value)
		{
		}

		public Room() : this(null)
		{
			// Rebuilt from native code (token 0x06000611, RVA 0x2504B7C)

		}

		public Room(SessionCapture sessionCapture)
		{
		}

		~Room()
		{
		}

		public void Dispose()
		{
			// Rebuilt from native code (token 0x06000614, RVA 0x2504F88)
			Dispose(true);
			GC.SuppressFinalize(this);
		}

		private void Dispose(bool disposing)
		{
			// Rebuilt from native code (token 0x06000615, RVA 0x2504F1C)
			if (disposing) {
				global::Normal.Realtime.PlayerLoop.UnregisterRoom(this);
			}
			DestroyClient(disposing);
		}

		[AsyncStateMachine(typeof(_003CGetRegionsListAsync_003Ed__149))]
		public static Task<GetRegionsListResponse> GetRegionsListAsync(GetRegionsListOptions options, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[Obsolete("This method is deprecated. Use Connect(string roomName, ConnectOptions connectOptions) instead.")]
		public void Connect(string roomName, string appKey, string matcherURL = null, RealtimeModel roomModel = null)
		{
#if UNITY_EDITOR
		    if (System.Environment.GetEnvironmentVariable("KORD_ALLOW_ONLINE") != "1")
		    {
		        UnityEngine.Debug.LogWarning("[OfflineGuard] blocked Normcore Room.Connect (legacy)");
		        return;
		    }
#endif
		}

		[AsyncStateMachine(typeof(_003CConnect_003Ed__151))]
		public void Connect(string roomName, ConnectOptions connectOptions)
		{
#if UNITY_EDITOR
		    if (System.Environment.GetEnvironmentVariable("KORD_ALLOW_ONLINE") != "1")
		    {
		        UnityEngine.Debug.LogWarning("[OfflineGuard] blocked Normcore Room.Connect");
		        return;
		    }
#endif
		}

		[AsyncStateMachine(typeof(_003CConnectAsync_003Ed__152))]
		public Task ConnectAsync(string roomName, ConnectOptions connectOptions, CancellationToken cancellationToken = default(CancellationToken))
		{
#if UNITY_EDITOR
		    if (System.Environment.GetEnvironmentVariable("KORD_ALLOW_ONLINE") != "1")
		    {
		        UnityEngine.Debug.LogWarning("[OfflineGuard] blocked Normcore Room.ConnectAsync");
		        return System.Threading.Tasks.Task.CompletedTask;
		    }
#endif
			return null;
		}

		[AsyncStateMachine(typeof(_003CConnectDirectlyToQuickmatchRoom_003Ed__153))]
		public void ConnectDirectlyToQuickmatchRoom(string roomGroupName, string roomCode, ConnectOptions connectOptions, QuickmatchOptions quickmatchOptions = default(QuickmatchOptions))
		{
#if UNITY_EDITOR
		    if (System.Environment.GetEnvironmentVariable("KORD_ALLOW_ONLINE") != "1")
		    {
		        UnityEngine.Debug.LogWarning("[OfflineGuard] blocked Normcore quickmatch connect");
		        return;
		    }
#endif
		}

		[AsyncStateMachine(typeof(_003CConnectDirectlyToQuickmatchRoomAsync_003Ed__154))]
		public Task ConnectDirectlyToQuickmatchRoomAsync(string roomGroupName, string roomCode, ConnectOptions connectOptions, QuickmatchOptions quickmatchOptions = default(QuickmatchOptions), CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CConnectToNextAvailableQuickmatchRoom_003Ed__155))]
		public void ConnectToNextAvailableQuickmatchRoom(string roomGroupName, int capacity, ConnectOptions connectOptions, QuickmatchOptions quickmatchOptions = default(QuickmatchOptions))
		{
		}

		[AsyncStateMachine(typeof(_003CConnectToNextAvailableQuickmatchRoomAsync_003Ed__156))]
		public Task ConnectToNextAvailableQuickmatchRoomAsync(string roomGroupName, int capacity, ConnectOptions connectOptions, QuickmatchOptions quickmatchOptions = default(QuickmatchOptions), CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		public void Disconnect()
		{
			// Rebuilt from native code (token 0x0600061E, RVA 0x2505B50)
			Disconnect(new global::Normal.Realtime.DisconnectCalledByLocalClientException());
		}

		public void NormcorePrivate_SidecarKickClient(int clientID, string message, string context = null, bool shouldAutoReconnect = false)
		{
		}

		private void SetPrefabDelegates(ConnectOptions connectOptions)
		{
			// Rebuilt from native code (token 0x06000620, RVA 0x25061C0)
			prefabLoadDelegate = connectOptions.prefabLoadDelegate;
			prefabInstantiateDelegate = connectOptions.prefabInstantiateDelegate;
			if (prefabLoadDelegate != null) {
				if (prefabInstantiateDelegate != null) return;
			}
			var defaultRealtimePrefabDelegate = new global::Normal.Realtime.DefaultRealtimePrefabDelegate();
			if (prefabLoadDelegate == null) {
				prefabLoadDelegate = defaultRealtimePrefabDelegate;
			}
			if (prefabInstantiateDelegate == null) {
				prefabInstantiateDelegate = defaultRealtimePrefabDelegate;
			}
		}

		private void SetConnectionState(ConnectionState connectionState, DisconnectEvent evt = null)
		{
		}

		private void CreateClient()
		{
		}

		private void DestroyClient(bool disposing)
		{
		}

		[AsyncStateMachine(typeof(_003CConnectToServerAsync_003Ed__163))]
		private Task ConnectToServerAsync(ConnectStrategy strategy, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CConnectToServerIteration_003Ed__164))]
		private Task ConnectToServerIteration(ConnectStrategy strategy, Matcher matcher, ClusterPingResult[] clusterPingResults, CancellationToken cancellationToken)
		{
			return null;
		}

		private void Disconnect(DisconnectEventException ex)
		{
		}

		[AsyncStateMachine(typeof(_003CCancelConnectToServerTask_003Ed__166))]
		private void CancelConnectToServerTask()
		{
		}

		[Obsolete("Send and receive ticks are now automatically handled by NormcorePlayerLoop, and this method doesn't need to be called manually anymore. This method will be removed in a future version.")]
		public void Tick(double deltaTime)
		{
			// Rebuilt from native code (token 0x06000628, RVA 0x2506E54)

		}

		internal void ReceiveTick(double deltaTime)
		{
		}

		internal void SendTick(double deltaTime)
		{
			// Rebuilt from native code (token 0x0600062A, RVA 0x2507588)
			if (_client == null) return;
			PersistenceTick(deltaTime);
			TryReportProfilingSample();
		}

		private void ClientTick()
		{
		}

		private DisconnectEventException GetDisconnectExceptionFromNativeClientStateEvent(ClientStateEvent evt)
		{
			return null;
		}

		private void PersistenceTick(double deltaTime)
		{
		}

		private void ReceivedPersistenceMessage(IClient client, int sender, byte[] data, uint length, bool reliable)
		{
		}

		private void SafeDispatchOnWillWrite()
		{
		}

		private void SafeDispatchOnWillRead()
		{
		}

		private void SafeDispatchOnDidWrite()
		{
		}

		private void SafeDispatchOnDidRead(in StreamContext context)
		{
		}

		internal void SubscribeToDynamicOnDidReadCallback(RealtimeModel model)
		{
		}

		private void StartSessonCapturePlayback(RealtimeModel roomModel = null)
		{
		}

		private void StopSessionCapturePlayback()
		{
		}

		private void SessionCapturePlaybackTick(double deltaTime)
		{
		}

		public bool SendRPCMessage(byte[] data, bool reliable)
		{
			return false;
		}

		public bool SendRPCMessage(byte[] data, int dataLength, bool reliable)
		{
			// Rebuilt from native code (token 0x06000638, RVA 0x250A0F4)
			if (_client == null || _connectionState != global::Normal.Realtime.Room.ConnectionState.Ready) {
				throw new InvalidOperationException("Normcore: Unable to send RPC. Not connected to a room.");
			}
			return _client.SendRPCMessage(data, dataLength, reliable);
		}

		private void ReceivedRPCMessage(IClient client, int senderID, byte[] data, uint length, bool reliable)
		{
			// Rebuilt from native code (token 0x06000639, RVA 0x250A208)
			if ((object)rpcMessageReceived == null) return;
			try {
				rpcMessageReceived.Invoke(this, senderID, data, reliable);
			} catch (Exception exception) {
				UnityEngine.Debug.LogException(exception);
			}
		}

		public AudioInputStream CreateAudioInputStream(bool voice, int sampleRate, int channels)
		{
			// Rebuilt from native code (token 0x0600063A, RVA 0x250A2D0)
			if ((_sessionCapture == null || !(_sessionCapture.mode == global::Normal.Realtime.SessionCapture.Mode.Playback)) && _client != null) {
				return _client.CreateAudioInputStream(voice, sampleRate, channels);
			}
			return null;
		}

		public AudioOutputStream GetAudioOutputStream(int clientID, int streamID)
		{
			// Rebuilt from native code (token 0x0600063B, RVA 0x250A3B8)
			if ((_sessionCapture == null || !(_sessionCapture.mode == global::Normal.Realtime.SessionCapture.Mode.Playback)) && _client != null) {
				return _client.GetAudioOutputStream(clientID, streamID);
			}
			return null;
		}

		[Obsolete("This method is deprecated. Use GetConnectionStatistics() instead.")]
		public NetworkInfo GetNetworkStatistics()
		{
			return default;
		}

		public ConnectionStatistics? GetConnectionStatistics(ChannelFlags channels = ChannelFlags.All)
		{
			return null;
		}

		private void AttachRealtimeProfilerIfNeeded()
		{
			// Rebuilt from native code (token 0x0600063E, RVA 0x25067C4)
			int num;
			if (_profiler == null && global::Normal.Realtime.Profiler.InjectedRealtimeProfiler.instance != null) {
				if (_sessionCapture == null || _sessionCapture.mode != global::Normal.Realtime.SessionCapture.Mode.Playback) {
					num = _clientID;
				} else {
					num = 0xFF;
				}
				_profiler = global::Normal.Realtime.Profiler.InjectedRealtimeProfiler.instance.CreateSession(_name, num);
				UpdateClientProfiling();
			}
		}

		private void TryReportProfilingSample()
		{
			// Rebuilt from native code (token 0x0600063F, RVA 0x25079BC)
			if (!(_client == null || !_clientProfilingEnabled)) {
				if (!(!_client.TryGetProfilingSample(out var profilingSample) || _profiler == null)) {
					_profiler.AppendProfilingSample(profilingSample);
				}
			}
			UpdateClientProfiling();
		}

		private void UpdateClientProfiling()
		{
		}

		private string GetRoomNameForLog(DisconnectEvent evt = null)
		{
			// Rebuilt from native code (token 0x06000641, RVA 0x2506194)
			if (evt == null) {
				return global::Normal.Realtime.Room.GetRoomNameForLog(_name, _quickmatchRoom, _quickmatchRoomGroupName);
			}
			return global::Normal.Realtime.Room.GetRoomNameForLog(evt.roomName, evt.quickmatchRoom, evt.quickmatchRoomGroupName);
		}

		private static string GetRoomNameForLog(string roomName, bool quickmatchRoom, string roomGroupName)
		{
			return null;
		}

		internal static bool TryGetRoomNameForLog(string roomName, bool quickmatchRoom, string roomGroupName, out string roomNameForLog)
		{
			// Rebuilt from native code (token 0x06000643, RVA 0x250A8B4)
			string text;
			string num;
			bool flag;
			if (!String.IsNullOrWhiteSpace(roomName)) {
				text = roomName;
				num = "Room \"";
			} else {
				if (!quickmatchRoom || String.IsNullOrWhiteSpace(roomGroupName)) {
					roomNameForLog = null;
					flag = false;
					return flag;
				}
				text = roomGroupName;
				num = "Quickmatch room group \"";
			}
			roomNameForLog = num + text + "\"";
			flag = true;
			return flag;
		}

		[AsyncStateMachine(typeof(_003CPingAddresses_003Ed__198))]
		private static Task<int?[]> PingAddresses(string[] addresses, int timeout = 5000, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CPingAddress_003Ed__199))]
		private static Task<int?> PingAddress(string address, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		private static bool PingSupported()
		{
			// Rebuilt from native code (token 0x06000646, RVA 0x250ABF4)
			return true;
		}

		private static Matcher CreateMatcher(string matcherURL)
		{
			return null;
		}

		private static bool IsMatcherURLForSidecar(string matcherURL)
		{
			return false;
		}
	}
}
