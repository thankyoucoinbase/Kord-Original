using System;
using Normal.Realtime.Serialization;

namespace Normal.Realtime
{
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, AllowMultiple = false, Inherited = false)]
	public class RealtimeWireTypeAttribute : Attribute
	{
		public readonly Normal.Realtime.Serialization.Serialization.WireType type;

		public RealtimeWireTypeAttribute(Normal.Realtime.Serialization.Serialization.WireType type)
		{
			// Rebuilt from native code (token 0x060003A6, RVA 0x24F0950)
			this.type = type;
		}
	}
}
