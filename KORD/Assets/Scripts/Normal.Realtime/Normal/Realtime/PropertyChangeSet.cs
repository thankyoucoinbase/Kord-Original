using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Normal.Realtime
{
	public class PropertyChangeSet
	{
		private readonly Dictionary<uint, bool> _set;

		private bool _anyPropertiesRead;

		private bool _anyPropertiesChanged;

		public bool anyPropertiesRead
		{
			get
			{
				// Rebuilt from native code (token 0x060003CE, RVA 0x24F0BB0)
				if (!readIsValid) {
					throw new InvalidOperationException("This PropertyChangeSet was accessed outside of the context where it is valid. It is only valid for the scope of an OnDidReadModel or OnDidReadProperties callback.");
				}
				return _anyPropertiesRead;
			}
		}

		public bool anyPropertiesChanged
		{
			get
			{
				// Rebuilt from native code (token 0x060003CF, RVA 0x24F0C10)
				if (!readIsValid) {
					throw new InvalidOperationException("This PropertyChangeSet was accessed outside of the context where it is valid. It is only valid for the scope of an OnDidReadModel or OnDidReadProperties callback.");
				}
				return _anyPropertiesChanged;
			}
		}

		internal bool readIsValid { get; set; }

		[Obsolete("Use PropertyChangeSet#Contains(propertyID, out var changed) instead.")]
		public bool this[uint propertyID] => false;

		[Obsolete]
		public PropertyChangeSet(uint max)
		{
			// Rebuilt from native code (token 0x060003C9, RVA 0x24F0978)
			_set = new Dictionary<uint, bool>();
			UnityEngine.Debug.LogError("This constructor is obsolete.");
		}

		protected PropertyChangeSet()
		{
			// Rebuilt from native code (token 0x060003CA, RVA 0x24F0A44)
			_set = new Dictionary<uint, bool>();
		}

		public void Clear()
		{
		}

		public void Include(uint propertyID, bool changed)
		{
		}

		[Obsolete("Use PropertyChangeSet#Include(propertyID, true) instead.")]
		public void SetPropertyChanged(uint propertyID)
		{
			// Rebuilt from native code (token 0x060003CD, RVA 0x24F0BA8)
			Include(propertyID, true);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void ValidateReadAccess()
		{
			// Rebuilt from native code (token 0x060003D2, RVA 0x24F0C84)
			if (!readIsValid) {
				throw new InvalidOperationException("This PropertyChangeSet was accessed outside of the context where it is valid. It is only valid for the scope of an OnDidReadModel or OnDidReadProperties callback.");
			}
		}

		public bool Contains(uint propertyID)
		{
			return false;
		}

		public bool Contains(uint propertyID, out bool changed)
		{
			changed = default;
			return false;
		}
	}
}
