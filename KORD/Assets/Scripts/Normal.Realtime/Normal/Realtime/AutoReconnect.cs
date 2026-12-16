using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

namespace Normal.Realtime
{
	[AddComponentMenu("Normcore/Auto Reconnect")]
	[RequireComponent(typeof(Realtime))]
	[DisallowMultipleComponent]
	public class AutoReconnect : MonoBehaviour
	{
		public enum ReconnectMode
		{
			ReconnectToRoom = 0,
			ReconnectToNextAvailableQuickmatchRoom = 1
		}

		public struct WillConnectArgs
		{
			public int retryCount;

			public int maxRetries;

			public ReconnectMode reconnectMode;
		}

		public struct DidDisconnectArgs
		{
			public DisconnectEvent disconnectEvent;

			public bool willAutoReconnect;
		}

		private enum ConnectionEventType
		{
			None = 0,
			Connected = 1,
			Disconnected = 2
		}

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass79_0
		{
			public AutoReconnect _003C_003E4__this;

			public WillConnectArgs args;

			internal void _003CUserReconnectAsync_003Eb__0()
			{
			}

			internal void _003CUserReconnectAsync_003Eb__1()
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass80_0
		{
			public CancellationToken cancellationToken;

			public AutoReconnect _003C_003E4__this;

			public Action _003C_003E9__1;

			public Action _003C_003E9__2;

			internal void _003CReconnectWithRetryAsync_003Eb__1()
			{
			}

			internal void _003CReconnectWithRetryAsync_003Eb__2()
			{
			}

			internal void _003CReconnectWithRetryAsync_003Eb__0()
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass80_1
		{
			public int remainingSeconds;

			public WillConnectArgs args;

			public _003C_003Ec__DisplayClass80_0 CS_0024_003C_003E8__locals1;

			public Action _003C_003E9__5;

			internal void _003CReconnectWithRetryAsync_003Eb__3(float remainingTime)
			{
			}

			internal void _003CReconnectWithRetryAsync_003Eb__5()
			{
			}

			internal void _003CReconnectWithRetryAsync_003Eb__4()
			{
			}
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CCancelAndReconnectAsync_003Ed__78 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public AutoReconnect _003C_003E4__this;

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
		private struct _003CCountdownAsync_003Ed__84 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public float seconds;

			public Action<float> callback;

			private Stopwatch _003Cstopwatch_003E5__2;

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
		private struct _003CInvokeSafeAsync_003Ed__86<T1, T2> : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public Func<T1, T2, Task> handler;

			public T1 sender;

			public T2 args;

			public CancellationToken cancellationToken;

			private IEnumerator<Func<T1, T2, Task>> _003C_003E7__wrap1;

			private Task _003Ctask_003E5__3;

			private TaskAwaiter<Task> _003C_003Eu__1;

			private TaskAwaiter _003C_003Eu__2;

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
		private struct _003CReconnectAsync_003Ed__81 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<ConnectionEventType> _003C_003Et__builder;

			public AutoReconnect _003C_003E4__this;

			public CancellationToken cancellationToken;

			private Realtime.RealtimeEvent _003ConConnectHandler_003E5__2;

			private Realtime.RealtimeDisconnectEvent _003ConDisconnectHandler_003E5__3;

			private Task<ConnectionEventType> _003CconnectTask_003E5__4;

			private TaskAwaiter<Task> _003C_003Eu__1;

			private TaskAwaiter<ConnectionEventType> _003C_003Eu__2;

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
		private struct _003CReconnectWithRetryAsync_003Ed__80 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public CancellationToken cancellationToken;

			public AutoReconnect _003C_003E4__this;

			private _003C_003Ec__DisplayClass80_0 _003C_003E8__1;

			private _003C_003Ec__DisplayClass80_1 _003C_003E8__2;

			private TaskAwaiter _003C_003Eu__1;

			private TaskAwaiter<ConnectionEventType> _003C_003Eu__2;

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
		private struct _003CUserReconnectAsync_003Ed__79 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public AutoReconnect _003C_003E4__this;

			public CancellationToken cancellationToken;

			private _003C_003Ec__DisplayClass79_0 _003C_003E8__1;

			private TaskAwaiter _003C_003Eu__1;

			private TaskAwaiter<ConnectionEventType> _003C_003Eu__2;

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

		private const int __maxRetries = 5;

		private const float __baseDelaySeconds = 1f;

		private const float __maxDelaySeconds = 30f;

		private Realtime _realtime;

		private int _retryCount;

		private string _roomName;

		private string _quickmatchRoomGroupName;

		private int? _quickmatchRoomCapacity;

		private Room.ConnectOptions _connectOptions;

		private ReconnectMode _reconnectMode;

		private DisconnectEvent _initialDisconnectEvent;

		private DisconnectEvent _lastDisconnectEvent;

		private bool _willAutoReconnect;

		private float _waitTime;

		private float _remainingTime;

		private bool _allowAutoReconnect;

		private CancellationTokenSource _cancellationSource;

		private Task _reconnectTask;

		internal DisconnectEvent lastDisconnectEvent
		{
			get
			{
				// Rebuilt from native code (token 0x060000FF, RVA 0x24D3B9C)
				return _lastDisconnectEvent;
			}
		}

		public Realtime realtime
		{
			get
			{
				// Rebuilt from native code (token 0x06000100, RVA 0x24D3BA4)
				return _realtime;
			}
		}

		public bool isReconnecting
		{
			get
			{
				// Rebuilt from native code (token 0x06000101, RVA 0x24D3BAC)
				return _reconnectTask != null;
			}
		}

		public float waitTime
		{
			get
			{
				// Rebuilt from native code (token 0x06000102, RVA 0x24D3BBC)
				return _waitTime;
			}
		}

		public float remainingTime
		{
			get
			{
				// Rebuilt from native code (token 0x06000103, RVA 0x24D3BC4)
				return _remainingTime;
			}
		}

		public int retryCount
		{
			get
			{
				// Rebuilt from native code (token 0x06000104, RVA 0x24D3BCC)
				return _retryCount;
			}
		}

		public int maxRetries
		{
			get
			{
				// Rebuilt from native code (token 0x06000105, RVA 0x24D3BD4)
				return 5;
			}
		}

		public string roomName
		{
			get
			{
				// Rebuilt from native code (token 0x06000106, RVA 0x24D3BDC)
				return _roomName;
			}
			set
			{
				// Rebuilt from native code (token 0x06000107, RVA 0x24D3BE4)
				_roomName = value;
			}
		}

		public string quickmatchRoomGroupName
		{
			get
			{
				// Rebuilt from native code (token 0x06000108, RVA 0x24D3BEC)
				return _quickmatchRoomGroupName;
			}
			set
			{
				// Rebuilt from native code (token 0x06000109, RVA 0x24D3BF4)
				_quickmatchRoomGroupName = value;
			}
		}

		public int? quickmatchRoomCapacity
		{
			get
			{
				// Rebuilt from native code (token 0x0600010A, RVA 0x24D3BFC)
				return _quickmatchRoomCapacity;
			}
			set
			{
				// Rebuilt from native code (token 0x0600010B, RVA 0x24D3C04)
				_quickmatchRoomCapacity = value;
			}
		}

		public Room.ConnectOptions connectOptions
		{
			get
			{
				// Rebuilt from native code (token 0x0600010C, RVA 0x24D3C0C)
				global::Normal.Realtime.Room.ConnectOptions result = default;
				result = _connectOptions; return result;
			}
			set
			{
				// Rebuilt from native code (token 0x0600010D, RVA 0x24D3C1C)
				_connectOptions = value;
			}
		}

		public ReconnectMode reconnectMode
		{
			get
			{
				return ReconnectMode.ReconnectToRoom;
			}
			set
			{
				// Rebuilt from native code (token 0x0600010F, RVA 0x24D3C48)
				_reconnectMode = value;
			}
		}

		public event Action<AutoReconnect, WillConnectArgs> willConnect;

		public event Func<AutoReconnect, WillConnectArgs, Task> willConnectAsync;

		public event Action<AutoReconnect> didConnect;

		public event Action<AutoReconnect, DidDisconnectArgs> didDisconnect;

		public event Action<AutoReconnect> didCancel;

		public event Action<AutoReconnect, int> reconnectTimerDidUpdate;

		private void Awake()
		{
			// Rebuilt from native code (token 0x06000110, RVA 0x24D3C50)
			_realtime = GetComponent<global::Normal.Realtime.Realtime>();
		}

		private void OnEnable()
		{
		}

		private void Start()
		{
		}

		private void OnDisable()
		{
		}

		public void Reconnect()
		{
		}

		public void CancelReconnect()
		{
			// Rebuilt from native code (token 0x06000115, RVA 0x24D423C)
			if (!this.isActiveAndEnabled) return;
			if (_cancellationSource == null) return;
			if (!_cancellationSource.IsCancellationRequested) {
				if (_cancellationSource == null) return;
				_cancellationSource.Cancel(); return;
			}
			UnityEngine.Debug.LogWarning("AutoReconnect: Already canceling reconnect.");
		}

		private void DidConnect(Realtime realtime)
		{
			// Rebuilt from native code (token 0x06000116, RVA 0x24D42F0)
			_reconnectMode = global::Normal.Realtime.AutoReconnect.ReconnectMode.ReconnectToRoom;
			_allowAutoReconnect = true;
			_initialDisconnectEvent = null;
			_lastDisconnectEvent = null;
			didConnect?.Invoke(this);
		}

		private void DidConnectExternallyDuringReconnect(Realtime realtime)
		{
			// Rebuilt from native code (token 0x06000117, RVA 0x24D4358)
			if (_cancellationSource == null) return;
			_cancellationSource.Cancel();
		}

		private void DidDisconnect(Realtime realtime, DisconnectEvent disconnectEvent)
		{
		}

		[AsyncStateMachine(typeof(_003CCancelAndReconnectAsync_003Ed__78))]
		private Task CancelAndReconnectAsync()
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CUserReconnectAsync_003Ed__79))]
		private Task UserReconnectAsync(CancellationToken cancellationToken)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CReconnectWithRetryAsync_003Ed__80))]
		private Task ReconnectWithRetryAsync(CancellationToken cancellationToken)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CReconnectAsync_003Ed__81))]
		private Task<ConnectionEventType> ReconnectAsync(CancellationToken cancellationToken)
		{
			return null;
		}

		private static bool ShouldTryToReconnect(DisconnectEvent disconnectEvent, ref ReconnectMode mode, bool canUseQuickmatch)
		{
			return false;
		}

		private static float CalculateWaitTime(int retryCount)
		{
			return 0f;
		}

		[AsyncStateMachine(typeof(_003CCountdownAsync_003Ed__84))]
		private static Task CountdownAsync(float seconds, Action<float> callback)
		{
			return null;
		}

		private static void InvokeSafe(Action action)
		{
			// Rebuilt from native code (token 0x06000120, RVA 0x24D3E4C)
			if ((object)action == null) return;
			try {
				action.Invoke();
			} catch (Exception exception) {
				UnityEngine.Debug.LogException(exception);
			}
		}

		[AsyncStateMachine(typeof(_003CInvokeSafeAsync_003Ed__86<, >))]
		private static Task InvokeSafeAsync<T1, T2>(Func<T1, T2, Task> handler, T1 sender, T2 args, CancellationToken cancellationToken)
		{
			return null;
		}
	}
}
