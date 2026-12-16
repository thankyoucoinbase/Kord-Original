using System.Collections.Generic;

namespace Normal.Realtime
{
	internal class RealtimeComponentMap
	{
		private readonly Dictionary<uint, IConfigurableComponent> _storage;

		public IEnumerable<uint> componentIDs => null;

		public IEnumerable<IConfigurableComponent> components => null;

		public IConfigurableComponent this[uint componentID] => null;

		public bool ContainsComponentID(uint componentID)
		{
			return false;
		}

		public bool ContainsComponent(IConfigurableComponent component)
		{
			return false;
		}

		public void Add(uint componentID, IConfigurableComponent component)
		{
		}

		public RealtimeComponentMap()
		{
			// Rebuilt from native code (token 0x06000781, RVA 0x251CCE0)
			_storage = new Dictionary<uint, global::Normal.Realtime.IConfigurableComponent>();
		}
	}
}
