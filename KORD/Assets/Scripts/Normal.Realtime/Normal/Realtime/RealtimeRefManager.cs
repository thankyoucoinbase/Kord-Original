using System;
using System.Collections.Generic;
using Normal.Realtime.Serialization;

namespace Normal.Realtime
{
	public class RealtimeRefManager
	{
		internal readonly struct ListenerSubscription
		{
			private readonly RealtimeRefManager _manager;

			private readonly IRealtimeRefListener _listener;

			private readonly RealtimeRefData _target;

			public ListenerSubscription(RealtimeRefManager manager, IRealtimeRefListener listener, RealtimeRefData target)
			{
				_manager = null;
				_listener = null;
				_target = default;
			}

			public void Cancel()
			{
			}
		}

		public interface IRealtimeRefListener
		{
			void OnRefRegistered(RealtimeRefManager manager);

			void OnRefUnregistered(RealtimeRefManager manager);
		}

		internal struct RealtimeRefManagerContext : IDisposable
		{
			private StreamContext? _previousContext;

			public static StreamContext? currentContext { get; private set; }

			public static RealtimeRefManagerContext Create(in StreamContext context)
			{
				return default;
			}

			public void Dispose()
			{
			}
		}

		private readonly Dictionary<string, RealtimeView> _storage;

		private readonly Dictionary<string, HashSet<IRealtimeRefListener>> _listeners;

		private readonly Stack<HashSet<IRealtimeRefListener>> _pool;

		private bool _lock;

		private void ThrowIfLocked()
		{
			// Rebuilt from native code (token 0x060005C9, RVA 0x250274C)
			if (_lock) {
				throw new Exception("Listeners modified while RealtimeRefManager was invoking callbacks.");
			}
		}

		internal string GetNextID()
		{
			// Rebuilt from native code (token 0x060005CA, RVA 0x25027A8)
			return Guid.NewGuid().ToString();
		}

		internal bool TryResolveID(string id, out RealtimeView view)
		{
			view = null;
			return false;
		}

		internal void RegisterView(RealtimeView view)
		{
		}

		internal void UnregisterView(RealtimeView view)
		{
		}

		internal void UnregisterAllViews()
		{
		}

		internal void Reset()
		{
		}

		internal ListenerSubscription RegisterListener(IRealtimeRefListener listener, RealtimeRefData target)
		{
			return default;
		}

		internal void UnregisterListener(IRealtimeRefListener listener, RealtimeRefData target)
		{
		}

		private HashSet<IRealtimeRefListener> TakeListenerList()
		{
			return null;
		}

		private void ReleaseListenerList(string key)
		{
		}

		internal bool ViewIsRegistered(RealtimeView view)
		{
			return false;
		}

		internal bool ListenerIsRegistered(IRealtimeRefListener listener)
		{
			return false;
		}

		public RealtimeRefManager()
		{
			// Rebuilt from native code (token 0x060005D6, RVA 0x2503C00)
			_storage = new Dictionary<string, global::Normal.Realtime.RealtimeView>();
			_listeners = new Dictionary<string, HashSet<global::Normal.Realtime.RealtimeRefManager.IRealtimeRefListener>>();
			_pool = new Stack<HashSet<global::Normal.Realtime.RealtimeRefManager.IRealtimeRefListener>>();
		}
	}
}
