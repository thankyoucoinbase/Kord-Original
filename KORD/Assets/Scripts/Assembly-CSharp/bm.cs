using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using OPS.Obfuscator.Attribute;
using Svyaz;

public class bm
{
	[StructLayout((LayoutKind)0, Size = 1)]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	public struct ConnectOptions
	{
	}

	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	public struct QuickmatchOptions
	{
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public string[] excludeRoomCodes;
	}

	private readonly Svyaz.Realtime bzr;

	public readonly string bzs;

	public readonly bool bzt;

	public readonly bool bzu;

	public readonly string bzv;

	public readonly string bzw;

	public readonly int? bzx;

	public readonly int bzy;

	internal bm(Svyaz.Realtime a, string b, string c, int d, bool e, bool f)
	{
		// Rebuilt from native code (token 0x06000397, RVA 0x144C198)
		bzr = a;
		bzs = b;
		bzy = d;
		bzt = f;
		bzu = e;
		if (e)
		{
			bzv = c;
			bzw = b;
			bzx = d;
		}
	}

	[SpecialName]
	public double og()
	{
		// Rebuilt from native code (token 0x06000398, RVA 0x144C290)
		return bzr ? bzr.@in() : 0.0;
	}
}
