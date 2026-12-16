using OPS.Obfuscator.Attribute;

internal enum bp : byte
{
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
	Pose = 1,
	[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	Voice = 2
}
