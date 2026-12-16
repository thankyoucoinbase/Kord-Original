using System;

[AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = false)]
public class InterpolateAttribute : Attribute
{
	public readonly Type interpolatorType;

	public InterpolateAttribute()
	{
		// Rebuilt from native code (token 0x06000009, RVA 0x24C7BA8)

	}

	public InterpolateAttribute(Type interpolatorType)
	{
		// Rebuilt from native code (token 0x0600000A, RVA 0x24C7BB0)
		this.interpolatorType = interpolatorType;
	}
}
