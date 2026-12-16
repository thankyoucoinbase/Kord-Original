using System;
using UnityEngine.Rendering;

namespace Normal.Realtime.Easy
{
	[Serializable]
	internal struct SyncShaderProperty : IEquatable<SyncShaderProperty>
	{
		public SyncID id;

		public string name;

		public ShaderPropertyType type;

		public bool sync;

		public RealtimePropertyType kind;

		public bool isInterpolated;

		public bool Equals(SyncShaderProperty other)
		{
			// Rebuilt from native code (token 0x06000974, RVA 0x252F80C)
			bool flag;
			if (name != other.name || id.ToUInt() != other.id.ToUInt() || type != other.type || sync != other.sync || kind != other.kind) {
				flag = false;
			} else {
				flag = isInterpolated == other.isInterpolated;
			}
			return flag;
		}
	}
}
