using System;
using System.Collections.Generic;
using UnityEngine;

namespace Normal.Realtime.Easy
{
	[Serializable]
	internal class SyncObject
	{
		[SerializeField]
		private UnityEngine.Object _target;

		[SerializeField]
		private SyncID _id;

		[SerializeField]
		private List<SyncProperty> _properties;

		public UnityEngine.Object target
		{
			get
			{
				// Rebuilt from native code (token 0x06000924, RVA 0x252A5E4)
				return _target;
			}
			set
			{
				// Rebuilt from native code (token 0x06000925, RVA 0x252A5EC)
				_target = value;
			}
		}

		public SyncID id
		{
			get
			{
				// Rebuilt from native code (token 0x06000926, RVA 0x252A5F4)
				return _id;
			}
			set
			{
				// Rebuilt from native code (token 0x06000927, RVA 0x252A5FC)
				_id = value;
			}
		}

		public List<SyncProperty> properties
		{
			get
			{
				// Rebuilt from native code (token 0x06000928, RVA 0x252A604)
				return _properties;
			}
		}

		public SyncObject(UnityEngine.Object target)
		{
			// Rebuilt from native code (token 0x06000929, RVA 0x252A60C)
			_properties = new List<global::Normal.Realtime.Easy.SyncProperty>();
			_target = target;
		}
	}
}
