using System;

namespace OPS.Obfuscator.Attribute
{
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
	public class DoNotObfuscateMethodBodyAttribute : System.Attribute
	{
	}
}
