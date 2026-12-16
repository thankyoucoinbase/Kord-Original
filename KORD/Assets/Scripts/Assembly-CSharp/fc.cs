using System.Runtime.InteropServices;
using OPS.Obfuscator.Attribute;
using UnityEngine;

public class fc : MonoBehaviour
{
	// .ctor rebuilt from native code (token 0x06000F76, RVA 0x14C7F28): only calls the base constructor

	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private enum fa
	{
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		False = 0,
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		True = 1
	}

	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private enum fb
	{
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		EyeLevel = 0,
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		FloorLevel = 1,
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		Count = 2
	}

	private static bool ddl;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		// Rebuilt from native code (token 0x06000F75, RVA 0x14C7DC0)
		if (fc.ddl) return;
		bool num = false;
		try {
			num = fc.ovrp_SetTrackingOriginType(fc.fb.FloorLevel) == fc.fa.True;
		} catch {
			num = true;
		}
		fc.ddl = num;
	}

	[PreserveSig]
	[NotObfuscatedCause("Because of compatibility component: .Net Framework - Compatibility : Is Special.")]
	private static extern fa ovrp_SetTrackingOriginType(fb originType);

	private void nah()
	{
		// Rebuilt from native code (token 0x06000F78, RVA 0x14C7F30)
		if (fc.ddl) return;
		bool num = false;
		try {
			num = fc.ovrp_SetTrackingOriginType(fc.fb.FloorLevel) == fc.fa.True;
		} catch {
			num = true;
		}
		fc.ddl = num;
	}

	private void ffy()
	{
		// Rebuilt from native code (token 0x06000F79, RVA 0x14C801C)
		if (fc.ddl) return;
		bool num = false;
		try {
			num = fc.ovrp_SetTrackingOriginType(fc.fb.FloorLevel) == fc.fa.True;
		} catch {
			num = true;
		}
		fc.ddl = num;
	}
}
