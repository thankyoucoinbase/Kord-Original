using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace Normal.Realtime.Native
{
	internal class Matcher : IAsyncDisposable
	{
		private enum RequestState
		{
			RequestCreated = 0,
			RequestSent = 1,
			RequestReceivedSuccess = 2,
			RequestReceivedError = 3,
			RequestFailed = 4
		}

		public class Request : IAsyncDisposable
		{
			[StructLayout((LayoutKind)3)]
			[CompilerGenerated]
			private struct _003CCompleteRequestAsync_003Ed__14 : IAsyncStateMachine
			{
				public int _003C_003E1__state;

				public AsyncTaskMethodBuilder _003C_003Et__builder;

				public Request _003C_003E4__this;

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
			private struct _003CDisposeAsyncCore_003Ed__10 : IAsyncStateMachine
			{
				public int _003C_003E1__state;

				public AsyncTaskMethodBuilder _003C_003Et__builder;

				public Request _003C_003E4__this;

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
			private struct _003CDoRequestAsync_003Ed__15 : IAsyncStateMachine
			{
				public int _003C_003E1__state;

				public AsyncTaskMethodBuilder _003C_003Et__builder;

				public CancellationToken cancellationToken;

				public Request _003C_003E4__this;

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
			private struct _003CGetResponseAsync_003Ed__13<T> : IAsyncStateMachine
			{
				public int _003C_003E1__state;

				public AsyncTaskMethodBuilder<T> _003C_003Et__builder;

				public Request _003C_003E4__this;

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
			private struct _003CGetResponseTypeAsync_003Ed__12 : IAsyncStateMachine
			{
				public int _003C_003E1__state;

				public AsyncTaskMethodBuilder<string> _003C_003Et__builder;

				public Request _003C_003E4__this;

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

			private Matcher _matcher;

			private string _guid;

			private bool _disposed;

			private Task _task;

			private CancellationTokenSource _disposeCts;

			private string _responseType;

			private string _responseDataJSON;

			internal Request(Matcher matcher, string guid)
			{
				// Rebuilt from native code (token 0x06000840, RVA 0x2524130)
				_matcher = matcher;
				_guid = guid;
			}

			~Request()
			{
			}

			public ValueTask DisposeAsync()
			{
				// Rebuilt from native code (token 0x06000842, RVA 0x2524318)
				if (!_disposed) {
					_disposed = true;
					DisposeAsyncCore();
					GC.SuppressFinalize(this);
				}
				return default(ValueTask);
			}

			[AsyncStateMachine(typeof(_003CDisposeAsyncCore_003Ed__10))]
			private Task DisposeAsyncCore()
			{
				return null;
			}

			private void DisposeNative()
			{
			}

			[AsyncStateMachine(typeof(_003CGetResponseTypeAsync_003Ed__12))]
			public Task<string> GetResponseTypeAsync(CancellationToken cancellationToken = default(CancellationToken))
			{
				return null;
			}

			[AsyncStateMachine(typeof(_003CGetResponseAsync_003Ed__13<>))]
			public Task<T> GetResponseAsync<T>(CancellationToken cancellationToken = default(CancellationToken))
			{
				return null;
			}

			[AsyncStateMachine(typeof(_003CCompleteRequestAsync_003Ed__14))]
			private Task CompleteRequestAsync(CancellationToken cancellationToken)
			{
				return null;
			}

			[AsyncStateMachine(typeof(_003CDoRequestAsync_003Ed__15))]
			private Task DoRequestAsync(CancellationToken cancellationToken)
			{
				return null;
			}
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CDisposeAsyncCore_003Ed__6 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public Matcher _003C_003E4__this;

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

		private IntPtr _nativeMatcher;

		private bool _disposed;

		public Matcher(string address)
		{
		}

		~Matcher()
		{
		}

		public ValueTask DisposeAsync()
		{
			// Rebuilt from native code (token 0x06000833, RVA 0x2523374)
			if (!_disposed) {
				_disposed = true;
				DisposeAsyncCore();
				GC.SuppressFinalize(this);
			}
			return default(ValueTask);
		}

		[AsyncStateMachine(typeof(_003CDisposeAsyncCore_003Ed__6))]
		private Task DisposeAsyncCore()
		{
			return null;
		}

		private void DisposeNative()
		{
		}

		public void Connect()
		{
#if UNITY_EDITOR
		    if (System.Environment.GetEnvironmentVariable("KORD_ALLOW_ONLINE") != "1")
		    {
		        UnityEngine.Debug.LogWarning("[OfflineGuard] blocked Normcore Matcher.Connect");
		        return;
		    }
#endif
		}

		public void Disconnect()
		{
		}

		private void Tick()
		{
		}

		private string SendRequest(string requestType, string requestDataJSONString, float timeout)
		{
			return null;
		}

		private RequestState GetRequestState(string requestGUID)
		{
			return RequestState.RequestCreated;
		}

		private string GetRequestFailMessage(string requestGUID)
		{
			return null;
		}

		private bool TryGetRequestError(string requestGUID, out RequestErrorBridged error)
		{
			error = default;
			return false;
		}

		private bool TryGetRequestResponse(string requestGUID, out RequestResponseBridged response)
		{
			response = default;
			return false;
		}

		private void ClearRequest(string requestGUID)
		{
		}

		public Request SendRequest<TRequest>(string requestType, TRequest requestData, float timeout = 120f)
		{
			return null;
		}
	}
}
