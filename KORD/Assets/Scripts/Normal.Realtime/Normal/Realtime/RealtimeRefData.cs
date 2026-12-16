using System;

namespace Normal.Realtime
{
	internal struct RealtimeRefData : IEquatable<RealtimeRefData>
	{
		public enum ResolveResult
		{
			Unassigned = 0,
			NotFound = 1,
			Success = 2
		}

		private enum ReferenceMode
		{
			Unassigned = 0,
			ID = 1
		}

		private static readonly string VIEW_ID_UNASSIGNED;

		private const int COMPONENT_ID_UNASSIGNED = 0;

		private string _viewID;

		private uint _componentID;

		private ReferenceMode _mode;

		public static readonly RealtimeRefData unassigned;

		internal string viewIDForRegistration
		{
			get
			{
				// Rebuilt from native code (token 0x060001AB, RVA 0x24D7C3C)
				if (_mode != global::Normal.Realtime.RealtimeRefData.ReferenceMode.ID) {
					throw new Exception(String.Format("Unexpected mode {0}", _mode));
				}
				return _viewID;
			}
		}

		private uint componentIDInView
		{
			get
			{
				// Rebuilt from native code (token 0x060001AC, RVA 0x24D7CD0)
				return (uint)(_componentID - 1);
			}
			set
			{
				// Rebuilt from native code (token 0x060001AD, RVA 0x24D7CDC)
				_componentID = (uint)(value + 1);
			}
		}

		public static RealtimeRefData Create(IRealtimeComponent component)
		{
			return default;
		}

		public ResolveResult TryResolve(RealtimeRefManager manager, out IRealtimeComponent value)
		{
			value = null;
			return ResolveResult.Unassigned;
		}

		public IRealtimeComponent Resolve(RealtimeRefManager manager)
		{
			return null;
		}

		public T Resolve<T>(RealtimeRefManager manager) where T : IRealtimeComponent
		{
			return default;
		}

		public ResolveResult TryResolve<T>(RealtimeRefManager manager, out IRealtimeComponent value) where T : IRealtimeComponent
		{
			value = null;
			return ResolveResult.Unassigned;
		}

		public bool IsUnassigned()
		{
			// Rebuilt from native code (token 0x060001B3, RVA 0x24D8498)
			return _mode == global::Normal.Realtime.RealtimeRefData.ReferenceMode.Unassigned;
		}

		internal void Serialize(out string viewID, out uint componentID)
		{
			// Rebuilt from native code (token 0x060001B4, RVA 0x24D84A8)
			uint num;
			if (_mode == global::Normal.Realtime.RealtimeRefData.ReferenceMode.ID) {
				viewID = _viewID;
				num = _componentID;
				componentID = num;
				return;
			}
			if (_mode != global::Normal.Realtime.RealtimeRefData.ReferenceMode.Unassigned) {
				throw new Exception(String.Format("Unknown {0}: {1}", "ReferenceMode", _mode));
			}
			viewID = global::Normal.Realtime.RealtimeRefData.VIEW_ID_UNASSIGNED;
			num = 0;
			componentID = num;
		}

		internal void Deserialize(string viewID, uint componentID)
		{
		}

		public override string ToString()
		{
			// Rebuilt from native code (token 0x060001B6, RVA 0x24D8618)
			string text;
			if (_mode == global::Normal.Realtime.RealtimeRefData.ReferenceMode.ID) {
				if (_componentID == 0) {
					return "RealtimeRefDataRealtimeRefData(View: " + _viewID + ")";
				}
				var local = _componentID - 1;
				text = String.Format("RealtimeRefDataRealtimeRefData(View: {0}, Component: {1})", _viewID, ((uint)(_componentID - 1)));
				return text;
			}
			if (_mode != global::Normal.Realtime.RealtimeRefData.ReferenceMode.Unassigned) {
				throw new Exception(String.Format("Unknown {0}: {1}", "ReferenceMode", _mode));
			}
			text = "RealtimeRefDataRealtimeRefData(Unassigned)";
			return text;
		}

		internal string ToShortString()
		{
			// Rebuilt from native code (token 0x060001B7, RVA 0x24D87C4)
			string text;
			if (_mode == global::Normal.Realtime.RealtimeRefData.ReferenceMode.ID) {
				if (_componentID == 0) {
					text = (_viewID == null ? "" : _viewID);
					return text;
				}
				var local = _componentID - 1;
				text = String.Format("{0}:{1}", _viewID, ((uint)(_componentID - 1)));
				return text;
			}
			if (_mode != global::Normal.Realtime.RealtimeRefData.ReferenceMode.Unassigned) {
				throw new Exception(String.Format("Unknown {0}: {1}", "ReferenceMode", _mode));
			}
			text = "Unassigned";
			return text;
		}

		public bool Equals(RealtimeRefData other)
		{
			// Rebuilt from native code (token 0x060001B8, RVA 0x24D8954)
			bool flag;
			if (other._mode != 0 || _mode != global::Normal.Realtime.RealtimeRefData.ReferenceMode.Unassigned) {
				if (other._mode == 0) {
					flag = false;
				} else if (_mode == global::Normal.Realtime.RealtimeRefData.ReferenceMode.Unassigned) {
					flag = false;
				} else if (_viewID != other._viewID) {
					flag = false;
				} else {
					flag = _componentID == other._componentID;
				}
			} else {
				flag = true;
			}
			return flag;
		}

		public override bool Equals(object obj)
		{
			return false;
		}

		public static bool operator ==(RealtimeRefData left, RealtimeRefData right)
		{
			return false;
		}

		public static bool operator !=(RealtimeRefData left, RealtimeRefData right)
		{
			return false;
		}
	}
}
