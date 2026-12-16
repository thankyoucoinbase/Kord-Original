using System;
using System.Runtime.CompilerServices;
using System.Threading;

public class dn : bg
{
	private readonly bi<int> crq;

	private readonly bi<string> crr;

	private Action<dn, int> crs__BackingField;

	public event Action<dn, int> crs
	{
		add
		{
			bfk(value);
		}
		remove
		{
			bfl(value);
		}
	}

	[SpecialName]
	public void dus(int a)
	{
		// Rebuilt from native code (token 0x06000A71, RVA 0x156DE24)
		crq.nd(a);
	}

	[SpecialName]
	public int bfg()
	{
		// Rebuilt from native code (token 0x06000A72, RVA 0x156BF18)
		return crq.nb();
	}

	[SpecialName]
	public void bfh(int a)
	{
		// Rebuilt from native code (token 0x06000A73, RVA 0x156B9C4)
		crq.nd(a);
	}

	public void bfk(Action<dn, int> a)
	{
		// Rebuilt from native code (token 0x06000A74, RVA 0x156C638)
		Action<dn, int> current = crs__BackingField;
		Action<dn, int> previous;
		do
		{
			previous = current;
			current = Interlocked.CompareExchange(ref crs__BackingField, (Action<dn, int>)Delegate.Combine(previous, a), previous);
		}
		while (current != previous);
	}

	[SpecialName]
	[CompilerGenerated]
	public void blo(Action<dn, int> a)
	{
		// Rebuilt from native code (token 0x06000A75, RVA 0x156DE7C)
		Action<dn, int> current = crs__BackingField;
		Action<dn, int> previous;
		do
		{
			previous = current;
			current = Interlocked.CompareExchange(ref crs__BackingField, (Action<dn, int>)Delegate.Remove(previous, a), previous);
		}
		while (current != previous);
	}

	[SpecialName]
	public int bom()
	{
		// Rebuilt from native code (token 0x06000A76, RVA 0x156DF2C)
		return crq.nb();
	}

	[SpecialName]
	[CompilerGenerated]
	public void fcg(Action<dn, int> a)
	{
		// Rebuilt from native code (token 0x06000A77, RVA 0x156DF74)
		Action<dn, int> current = crs__BackingField;
		Action<dn, int> previous;
		do
		{
			previous = current;
			current = Interlocked.CompareExchange(ref crs__BackingField, (Action<dn, int>)Delegate.Combine(previous, a), previous);
		}
		while (current != previous);
	}

	[SpecialName]
	public void ize(string a)
	{
		// Rebuilt from native code (token 0x06000A78, RVA 0x156E024)
		crr.nd(a);
	}

	[SpecialName]
	public string joi()
	{
		// Rebuilt from native code (token 0x06000A79, RVA 0x156E07C)
		return crr.nb();
	}

	public void bfl(Action<dn, int> a)
	{
		// Rebuilt from native code (token 0x06000A7A, RVA 0x156C474)
		Action<dn, int> current = crs__BackingField;
		Action<dn, int> previous;
		do
		{
			previous = current;
			current = Interlocked.CompareExchange(ref crs__BackingField, (Action<dn, int>)Delegate.Remove(previous, a), previous);
		}
		while (current != previous);
	}

	[SpecialName]
	public void bfj(string a)
	{
		// Rebuilt from native code (token 0x06000A7B, RVA 0x156B678)
		crr.nd(a);
	}

	[CompilerGenerated]
	private void bcv(int a)
	{
		// Rebuilt from native code (token 0x06000A7C, RVA 0x156E0C4)
		crs__BackingField?.Invoke(this, a);
	}

	[SpecialName]
	[CompilerGenerated]
	public void btv(Action<dn, int> a)
	{
		// Rebuilt from native code (token 0x06000A7D, RVA 0x156E0EC)
		Action<dn, int> current = crs__BackingField;
		Action<dn, int> previous;
		do
		{
			previous = current;
			current = Interlocked.CompareExchange(ref crs__BackingField, (Action<dn, int>)Delegate.Combine(previous, a), previous);
		}
		while (current != previous);
	}

	[CompilerGenerated]
	private void bfm(int a)
	{
		// Rebuilt from native code (token 0x06000A7E, RVA 0x156E19C)
		crs__BackingField?.Invoke(this, a);
	}

	[SpecialName]
	public int ock()
	{
		// Rebuilt from native code (token 0x06000A7F, RVA 0x156E1C4)
		return crq.nb();
	}

	[SpecialName]
	public int ewv()
	{
		// Rebuilt from native code (token 0x06000A81, RVA 0x156E30C)
		return crq.nb();
	}

	[SpecialName]
	public string bfi()
	{
		// Rebuilt from native code (token 0x06000A82, RVA 0x156B630)
		return crr.nb();
	}

	[SpecialName]
	[CompilerGenerated]
	public void jtf(Action<dn, int> a)
	{
		// Rebuilt from native code (token 0x06000A83, RVA 0x156E354)
		Action<dn, int> current = crs__BackingField;
		Action<dn, int> previous;
		do
		{
			previous = current;
			current = Interlocked.CompareExchange(ref crs__BackingField, (Action<dn, int>)Delegate.Combine(previous, a), previous);
		}
		while (current != previous);
	}

	[SpecialName]
	public void obg(int a)
	{
		// Rebuilt from native code (token 0x06000A84, RVA 0x156E404)
		crq.nd(a);
	}

	[SpecialName]
	public int dws()
	{
		// Rebuilt from native code (token 0x06000A85, RVA 0x156E45C)
		return crq.nb();
	}

	[CompilerGenerated]
	private void ejv(int a)
	{
		// Rebuilt from native code (token 0x06000A86, RVA 0x156E4A4)
		crs__BackingField?.Invoke(this, a);
	}

	public dn()
	{
		// Rebuilt from native code (token 0x06000A80, RVA 0x156E20C)
		crq = mt<int>(1, new Action<int>(bfm), true);
		crr = mt<string>(2, null, true);
	}
}
