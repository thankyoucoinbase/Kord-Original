using System;

namespace OPS.Obfuscator.Attribute
{
	[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Event)]
	public class ObfuscateAnywayAttribute : System.Attribute
	{
		private string obfuscateTo;

		public ObfuscateAnywayAttribute(string _ObfuscateTo)
		{
			// Rebuilt from native code (token 0x06000008, RVA 0x2579018)
			obfuscateTo = _ObfuscateTo;
		}
	}
}
