using System;
using System.Collections.Generic;
using UnityEngine;

namespace Normal.Realtime.Easy
{
	[Serializable]
	internal class SyncMaterial
	{
		[SerializeField]
		private List<SyncShaderProperty> _properties;

		public List<SyncShaderProperty> properties
		{
			get
			{
				// Rebuilt from native code (token 0x06000922, RVA 0x252A554)
				return _properties;
			}
		}

		public SyncMaterial()
		{
			// Rebuilt from native code (token 0x06000923, RVA 0x252A55C)
			_properties = new List<global::Normal.Realtime.Easy.SyncShaderProperty>();
		}
	}
}
