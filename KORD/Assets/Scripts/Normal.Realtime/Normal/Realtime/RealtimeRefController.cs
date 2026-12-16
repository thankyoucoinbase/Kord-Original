using System.Runtime.CompilerServices;
using Normal.Realtime.Serialization;

namespace Normal.Realtime
{
	public class RealtimeRefController<T> : IRealtimeRef<T>, RealtimeRefManager.IRealtimeRefListener where T : class, IRealtimeComponent
	{
		private RealtimeRefModel _model;

		private RealtimeRefManager.ListenerSubscription? _subscription;

		private IRealtimeComponent _cachedValue;

		private bool _valueChanged;

		public RefState state { get; private set; }

		public T value
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public event OnRealtimeRefDidChange<T> didChange;

		public event OnRealtimeRefValueDidChange<T> valueDidChange;

		public RealtimeRefController(RealtimeRefModel model)
		{
		}

		public RealtimeRefController(RealtimeRefModel model, T component)
		{
		}

		private void SetModel(RealtimeRefModel model)
		{
		}

		private void OnSetRoom(Room newRoom)
		{
		}

		private bool ValidateRoom(IRealtimeComponent component, Room room)
		{
			return false;
		}

		private void OnParentReplaced(RealtimeModel previousParent, RealtimeModel currentParent)
		{
		}

		private void OnValueChanged(RealtimeRefData newValue, StreamContext context)
		{
		}

		private void EnqueueDidChangeEvent(in StreamContext context, bool valueChanged)
		{
		}

		private void OnDeferredChangeEvent()
		{
		}

		private void NotifyUser(bool valueChanged)
		{
		}

		public void OnRefRegistered(RealtimeRefManager manager)
		{
		}

		public void OnRefUnregistered(RealtimeRefManager manager)
		{
		}
	}
}
