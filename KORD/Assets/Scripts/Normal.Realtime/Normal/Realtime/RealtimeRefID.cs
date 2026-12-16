namespace Normal.Realtime
{
	internal struct RealtimeRefID
	{
		public enum Error
		{
			IncompatibleLocalSceneView = 0,
			IncompatibleRemoteSceneView = 1,
			IncompatibleRemotePrefabView = 2
		}

		private const int ID_UNASSIGNED = 0;

		private readonly string _viewID;

		private uint _componentID;

		public Error? error { get; private set; }

		public string viewID
		{
			get
			{
				// Rebuilt from native code (token 0x060001BF, RVA 0x24D8BF8)
				return _viewID;
			}
		}

		public uint componentID
		{
			get
			{
				// Rebuilt from native code (token 0x060001C0, RVA 0x24D8C00)
				return _componentID;
			}
		}

		private uint componentIDInView
		{
			get
			{
				// Rebuilt from native code (token 0x060001C1, RVA 0x24D8C08)
				return (uint)(_componentID - 1);
			}
			set
			{
				// Rebuilt from native code (token 0x060001C2, RVA 0x24D8C14)
				_componentID = (uint)(value + 1);
			}
		}

		internal RealtimeRefID(string viewID)
		{
			// Rebuilt from native code (token 0x060001C3, RVA 0x24D8C20)
			error = default;
			_viewID = viewID;
			_componentID = 0;
		}

		internal RealtimeRefID(string viewID, uint componentID)
		{
			// Rebuilt from native code (token 0x060001C4, RVA 0x24D8C40)
			error = default;
			_viewID = viewID;
			_componentID = (uint)(componentID + 1);
		}

		public bool IsUninitialized()
		{
			// Rebuilt from native code (token 0x060001C5, RVA 0x24D8230)
			bool flag;
			if (error.HasValue || _viewID != null) {
				flag = false;
			} else {
				flag = _componentID == 0;
			}
			return flag;
		}

		internal RealtimeRefID(Error error)
		{
			// Rebuilt from native code (token 0x060001C6, RVA 0x24D8C70)
			this.error = new System.Nullable<global::Normal.Realtime.RealtimeRefID.Error>(error);
			_viewID = null;
			_componentID = 0;
		}

		public override string ToString()
		{
			// Rebuilt from native code (token 0x060001C7, RVA 0x24D8CEC)
			string text;
			uint num;
			var nullable = error;
			if ((error & (RealtimeRefID.Error?)(0xFF)) == 0) {
				num = (uint)(_componentID - 1);
				text = System.String.Format("RealtimeRefID(View: {0}, Component: {1})", _viewID, ((uint)(_componentID - 1)));
			} else {
				nullable = error;
				var value2 = nullable.Value;
				num = (uint)value2;
				text = System.String.Format("RealtimeRefID({0})", value2);
			}
			return text;
		}
	}
}
