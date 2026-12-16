using System.Runtime.CompilerServices;
using Svyaz;

public abstract class bf<a> : be where a : bg, new()
{
	// .ctor rebuilt from native code (token 0x06000312, RVA 0x2164548): only calls the base constructor
	private a byn__BackingField;

	internal virtual void khe(Svyaz.Realtime.y a, int b)
	{
		// Rebuilt from native code (token 0x06000311, RVA 0x21644C8)
		var c = new a();
		c.mw(a, b);
		var d = mq();
		mr(c);
		ms(d, c);
	}

	internal virtual void hh(Svyaz.Realtime.y a, int b)
	{
		// Rebuilt from native code (token 0x06000313, RVA 0x2164550)
		var c = new a();
		c.mw(a, b);
		var d = mq();
		mr(c);
		ms(d, c);
	}

	internal override void mp(Svyaz.Realtime.y a, int b)
	{
		// Rebuilt from native code (token 0x06000314, RVA 0x21645D0)
		var c = new a();
		c.mw(a, b);
		var d = mq();
		mr(c);
		ms(d, c);
	}

	protected virtual void ms(a a, a b)
	{
		// Rebuilt from native code (token 0x06000315, RVA 0x2164650)
	}

	[SpecialName]
	internal virtual bg bye()
	{
		// Rebuilt from native code (token 0x06000316, RVA 0x2164654)
		return mq();
	}

	[SpecialName]
	[CompilerGenerated]
	public a mq()
	{
		// Rebuilt from native code (token 0x06000317, RVA 0x216465C)
		return byn__BackingField;
	}

	[SpecialName]
	internal virtual bg bp()
	{
		// Rebuilt from native code (token 0x06000318, RVA 0x2164664)
		return mq();
	}

	[SpecialName]
	internal override bg mo()
	{
		// Rebuilt from native code (token 0x06000319, RVA 0x216466C)
		return mq();
	}

	[SpecialName]
	[CompilerGenerated]
	private void mr(a a)
	{
		// Rebuilt from native code (token 0x0600031A, RVA 0x2164674)
		byn__BackingField = a;
	}
}
