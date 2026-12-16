using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;

public class ck : bf<ch>
{
	// .ctor rebuilt from native code (token 0x060006E4, RVA 0x151E198): only calls the base constructor
	private static ck ciu__BackingField;

	[SpecialName]
	public ch ciy()
	{
		// Rebuilt from native code (token 0x060006E5, RVA 0x151E1E0)
		return mq();
	}

	[SpecialName]
	public ch xb()
	{
		// Rebuilt from native code (token 0x060006E6, RVA 0x151C070)
		return mq();
	}

	[SpecialName]
	public ch isd()
	{
		// Rebuilt from native code (token 0x060006E7, RVA 0x151E21C)
		return mq();
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDestroy()
	{
		// Rebuilt from native code (token 0x060006E8, RVA 0x151E258)
		if (ck.wz() != this) return;
		ck.xa(null);
	}

	[SpecialName]
	[CompilerGenerated]
	private static void xa(ck a)
	{
		// Rebuilt from native code (token 0x060006E9, RVA 0x151E334)
		ck.ciu__BackingField = a;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		// Rebuilt from native code (token 0x060006EA, RVA 0x151E38C)
		ck.xa(this);
	}

	[SpecialName]
	[CompilerGenerated]
	public static ck wz()
	{
		// Rebuilt from native code (token 0x060006EB, RVA 0x151E3E4)
		return ck.ciu__BackingField;
	}
}
