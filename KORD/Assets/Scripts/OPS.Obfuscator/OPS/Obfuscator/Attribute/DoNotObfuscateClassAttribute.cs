using System;

namespace OPS.Obfuscator.Attribute
{
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Interface)]
	public class DoNotObfuscateClassAttribute : System.Attribute
	{
	}
}
