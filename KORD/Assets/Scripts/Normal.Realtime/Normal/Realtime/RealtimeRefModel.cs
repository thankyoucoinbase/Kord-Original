using System;
using System.Runtime.CompilerServices;
using Normal.Realtime.Serialization;

namespace Normal.Realtime
{
	public class RealtimeRefModel : RealtimeModel
	{
		private const uint __propertyID = 1u;

		private readonly ReliableProperty<RealtimeRefData> _property;

		internal RealtimeRefManager roomRefManager => null;

		internal RealtimeRefData value
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		internal event Action<Room> onSetRoom;

		internal event Action<RealtimeModel, RealtimeModel> onParentReplaced;

		internal event Action<RealtimeRefData, StreamContext> onValueChanged;

		internal event Action onDeferredChangeEvent;

		internal override void SetRoom(Room newRoom)
		{
			// Rebuilt from native code (token 0x060001D4, RVA 0x24D959C)
			base.SetRoom(newRoom);
			onSetRoom?.Invoke(newRoom);
		}

		protected override void OnParentReplaced(RealtimeModel previousParent, RealtimeModel currentParent)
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

		private void OnRevert(IConfirmedProperty property, uint updateID, in StreamContext context)
		{
		}

		internal void EnqueueDidChangeEvent(in StreamContext context)
		{
			// Rebuilt from native code (token 0x060001DA, RVA 0x24D998C)
			SubscribeToDynamicOnDidReadCallback(in context);
		}

		protected override void OnDynamicDidReadWrapper()
		{
			// Rebuilt from native code (token 0x060001DB, RVA 0x24D9994)
			onDeferredChangeEvent?.Invoke();
		}
	}
}
