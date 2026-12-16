using System;

namespace Normal.Realtime
{
	public struct PropertyChangeSetReadAccessScope : IDisposable
	{
		private PropertyChangeSet _changeSet;

		public PropertyChangeSetReadAccessScope(PropertyChangeSet changeSet)
		{
			_changeSet = null;
		}

		public void Dispose()
		{
			// Rebuilt from native code (token 0x060003D7, RVA 0x24F0E90)
			if (_changeSet == null) return;
			_changeSet.readIsValid = false;
			_changeSet = null;
		}
	}
}
