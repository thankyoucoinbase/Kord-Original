using System;

[AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = false)]
public class RealtimePropertyAttribute : Attribute
{
	public readonly uint propertyID;

	public readonly RealtimePropertyType propertyType;

	public readonly bool createDidChangeEvent;

	public readonly DidChangeEvent didChangeEvent;

	public readonly bool includeEqualityCheck;

	public RealtimePropertyAttribute(uint propertyID, bool reliable, bool createDidChangeEvent = false, bool includeEqualityCheck = true)
	{
	}

	public RealtimePropertyAttribute(uint propertyID, bool reliable, DidChangeEvent didChangeEvent, bool includeEqualityCheck = true)
	{
	}

	public RealtimePropertyAttribute(uint propertyID, RealtimePropertyType propertyType, bool createDidChangeEvent = false, bool includeEqualityCheck = true)
	{
		// Rebuilt from native code (token 0x06000006, RVA 0x24C7AE8)
		this.propertyID = 1;
		this.propertyID = propertyID; this.propertyType = propertyType;
		this.createDidChangeEvent = createDidChangeEvent;
		this.includeEqualityCheck = includeEqualityCheck;
	}

	public RealtimePropertyAttribute(uint propertyID, RealtimePropertyType propertyType, DidChangeEvent didChangeEvent, bool includeEqualityCheck = true)
	{
		// Rebuilt from native code (token 0x06000007, RVA 0x24C7B34)
		this.propertyID = 1;
		this.propertyID = propertyID; this.propertyType = propertyType;
		this.didChangeEvent = didChangeEvent;
		this.includeEqualityCheck = includeEqualityCheck;
	}
}
