using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace Normal.Realtime
{
	[Serializable]
	internal struct SerializableComponentIDPair
	{
		[FormerlySerializedAs("viewID")]
		[SerializeField]
		public int componentID;

		[SerializeField]
		[FormerlySerializedAs("view")]
		public Component component;

		[SerializeField]
		public bool isDeprecated;

		public SerializableComponentIDPair(int componentID, Component component, bool isDeprecated)
		{
			// Rebuilt from native code (token 0x06000782, RVA 0x251CD68)
			this.componentID = componentID;
			this.component = component;
			this.isDeprecated = isDeprecated;
		}

		public bool TryGetComponent<T>(out T component) where T : Component
		{
			// Rebuilt from native code (token 0x06000783, RVA 0x17B9504)
			component = default;
			return false;
		}
	}
}
