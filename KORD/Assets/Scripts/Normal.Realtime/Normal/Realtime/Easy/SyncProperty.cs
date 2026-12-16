using System;

namespace Normal.Realtime.Easy
{
	[Serializable]
	internal struct SyncProperty : IEquatable<SyncProperty>
	{
		public SyncID id;

		public string name;

		public SerializableType type;

		public SerializableType declaringType;

		public bool sync;

		public RealtimePropertyType kind;

		public bool isInterpolated;

		public bool isDeprecated;

		public bool isObsolete;

		public string obsoleteReason;

		public bool canSync
		{
			get
			{
				// Rebuilt from native code (token 0x06000972, RVA 0x252C36C)
				if (!sync || id.ToUInt() == 0) {
					return false;
				}
				return !isDeprecated;
			}
		}

		public bool Equals(SyncProperty other)
		{
			// Rebuilt from native code (token 0x06000973, RVA 0x252F730)
			if (name != other.name || id.ToUInt() != other.id.ToUInt()) {
				return false;
			}
			if (!type.Equals(other.type)) {
				return false;
			}
			if (!declaringType.Equals(other.declaringType) || sync != other.sync || kind != other.kind || isInterpolated != other.isInterpolated || isDeprecated != other.isDeprecated || isObsolete != other.isObsolete) {
				return false;
			}
			return obsoleteReason == other.obsoleteReason;
		}
	}
}
