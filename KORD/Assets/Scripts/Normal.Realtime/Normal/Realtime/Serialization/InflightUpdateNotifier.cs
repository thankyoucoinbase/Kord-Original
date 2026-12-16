using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Normal.Realtime.Serialization
{
	public class InflightUpdateNotifier
	{
		private readonly Dictionary<uint, HashSet<IConfirmedProperty>> _properties;

		private readonly Stack<HashSet<IConfirmedProperty>> _pool;

		private bool _lock;

		private void ThrowIfLocked()
		{
			// Rebuilt from native code (token 0x060009E1, RVA 0x2530DE8)
			if (_lock) {
				throw new System.Exception("Subscribe was called while the dispatcher was invoking callbacks.");
			}
		}

		public InflightUpdateSubscription Subscribe(uint updateID, IConfirmedProperty property)
		{
			return default;
		}

		public void Unsubscribe(uint updateID, IConfirmedProperty property)
		{
		}

		public void AckUpdateID(uint updateID, in StreamContext context)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static void SafeInvokeAck(IConfirmedProperty prop, uint updateID, in StreamContext context)
		{
		}

		private HashSet<IConfirmedProperty> TakePropertyList()
		{
			return null;
		}

		private void ReleasePropertyList(uint updateID)
		{
		}

		public InflightUpdateNotifier()
		{
			// Rebuilt from native code (token 0x060009E8, RVA 0x2531418)
			_properties = new Dictionary<uint, HashSet<global::Normal.Realtime.IConfirmedProperty>>();
			_pool = new Stack<HashSet<global::Normal.Realtime.IConfirmedProperty>>();
		}
	}
}
