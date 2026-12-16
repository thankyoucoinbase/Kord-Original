using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace Oculus.Platform
{
	public sealed class Request<T> : Request
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CGen_003Ed__4 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<Message<T>> _003C_003Et__builder;

			public Request<T> _003C_003E4__this;

			private TaskAwaiter<Message<T>> _003C_003Eu__1;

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

		private TaskCompletionSource<Message<T>> tcs_;

		private Message<T>.Callback callback_;

		public Request(ulong requestID)
			: base(0uL)
		{
		}

		public Request<T> OnComplete(Message<T>.Callback callback)
		{
			return null;
		}

		[AsyncStateMachine(typeof(Request<>._003CGen_003Ed__4))]
		public new Task<Message<T>> Gen()
		{
			return null;
		}

		public new TaskAwaiter<Message<T>> GetAwaiter()
		{
			return default;
		}

		public override void HandleMessage(Message msg)
		{
		}
	}
	public class Request
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CGen_003Ed__8 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<Message> _003C_003Et__builder;

			public Request _003C_003E4__this;

			private TaskAwaiter<Message> _003C_003Eu__1;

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

		private TaskCompletionSource<Message> tcs_;

		private Message.Callback callback_;

		public ulong RequestID { get; set; }

		public Request(ulong requestID)
		{
		}

		public Request OnComplete(Message.Callback callback)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CGen_003Ed__8))]
		public Task<Message> Gen()
		{
			return null;
		}

		public TaskAwaiter<Message> GetAwaiter()
		{
			return default;
		}

		public virtual void HandleMessage(Message msg)
		{
		}

		public static void RunCallbacks(uint limit = 0u)
		{
		}
	}
}
