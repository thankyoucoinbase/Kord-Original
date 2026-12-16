using System;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
public class RealtimeModelAttribute : Attribute
{
	public readonly bool createMetaModel;

	public RealtimeModelAttribute(bool createMetaModel = false)
	{
		// Rebuilt from native code (token 0x06000003, RVA 0x24C7A14)
		this.createMetaModel = createMetaModel;
	}
}
