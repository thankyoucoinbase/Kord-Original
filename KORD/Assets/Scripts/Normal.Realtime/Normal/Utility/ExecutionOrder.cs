using System;

namespace Normal.Utility
{
	[Obsolete("Use UnityEngine.DefaultExecutionOrder instead.")]
	public class ExecutionOrder : Attribute
	{
		public int order;

		public ExecutionOrder(int order)
		{
			// Rebuilt from native code (token 0x0600005A, RVA 0x24CA8BC)
			this.order = order;
		}
	}
}
