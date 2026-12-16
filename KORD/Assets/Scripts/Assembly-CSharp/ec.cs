using System;
using System.Runtime.CompilerServices;
using System.Threading;

public class ec : bg
{
	private readonly bi<int> cts;

	private readonly bi<int> ctt;

	private Action<ec, int> ctu__BackingField;

	private Action<ec, int> ctv__BackingField;

	public event Action<ec, int> ctu
	{
		add
		{
			bic(value);
		}
		remove
		{
			bid(value);
		}
	}

	public event Action<ec, int> ctv
	{
		add
		{
			bie(value);
		}
		remove
		{
			bif(value);
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public void kep(Action<ec, int> a)
	{
		// Rebuilt from native code (token 0x06000B80, RVA 0x157FB30)
		Action<ec, int> current = ctv__BackingField;
		Action<ec, int> previous;
		do
		{
			previous = current;
			current = Interlocked.CompareExchange(ref ctv__BackingField, (Action<ec, int>)Delegate.Combine(previous, a), previous);
		}
		while (current != previous);
	}

	[SpecialName]
	public int gcu()
	{
		// Rebuilt from native code (token 0x06000B82, RVA 0x157FCFC)
		return cts.nb();
	}

	[CompilerGenerated]
	private void bih(int a)
	{
		// Rebuilt from native code (token 0x06000B83, RVA 0x157FD44)
		ctv__BackingField?.Invoke(this, a);
	}

	[SpecialName]
	public void bib(int a)
	{
		// Rebuilt from native code (token 0x06000B84, RVA 0x157FD6C)
		ctt.nd(a);
	}

	[SpecialName]
	public int kgs()
	{
		// Rebuilt from native code (token 0x06000B85, RVA 0x157FDC4)
		return ctt.nb();
	}

	public void bid(Action<ec, int> a)
	{
		// Rebuilt from native code (token 0x06000B86, RVA 0x157FE0C)
		Action<ec, int> current = ctu__BackingField;
		Action<ec, int> previous;
		do
		{
			previous = current;
			current = Interlocked.CompareExchange(ref ctu__BackingField, (Action<ec, int>)Delegate.Remove(previous, a), previous);
		}
		while (current != previous);
	}

	[SpecialName]
	public int bhy()
	{
		// Rebuilt from native code (token 0x06000B87, RVA 0x157FEBC)
		return cts.nb();
	}

	[SpecialName]
	[CompilerGenerated]
	public void ceq(Action<ec, int> a)
	{
		// Rebuilt from native code (token 0x06000B88, RVA 0x157FF04)
		Action<ec, int> current = ctv__BackingField;
		Action<ec, int> previous;
		do
		{
			previous = current;
			current = Interlocked.CompareExchange(ref ctv__BackingField, (Action<ec, int>)Delegate.Combine(previous, a), previous);
		}
		while (current != previous);
	}

	[SpecialName]
	[CompilerGenerated]
	public void nid(Action<ec, int> a)
	{
		// Rebuilt from native code (token 0x06000B89, RVA 0x157FFB4)
		Action<ec, int> current = ctu__BackingField;
		Action<ec, int> previous;
		do
		{
			previous = current;
			current = Interlocked.CompareExchange(ref ctu__BackingField, (Action<ec, int>)Delegate.Combine(previous, a), previous);
		}
		while (current != previous);
	}

	[CompilerGenerated]
	private void him(int a)
	{
		// Rebuilt from native code (token 0x06000B8A, RVA 0x1580064)
		ctu__BackingField?.Invoke(this, a);
	}

	public void bic(Action<ec, int> a)
	{
		// Rebuilt from native code (token 0x06000B8B, RVA 0x158008C)
		Action<ec, int> current = ctu__BackingField;
		Action<ec, int> previous;
		do
		{
			previous = current;
			current = Interlocked.CompareExchange(ref ctu__BackingField, (Action<ec, int>)Delegate.Combine(previous, a), previous);
		}
		while (current != previous);
	}

	[SpecialName]
	[CompilerGenerated]
	public void idk(Action<ec, int> a)
	{
		// Rebuilt from native code (token 0x06000B8C, RVA 0x158013C)
		Action<ec, int> current = ctv__BackingField;
		Action<ec, int> previous;
		do
		{
			previous = current;
			current = Interlocked.CompareExchange(ref ctv__BackingField, (Action<ec, int>)Delegate.Remove(previous, a), previous);
		}
		while (current != previous);
	}

	[SpecialName]
	public void gge(int a)
	{
		// Rebuilt from native code (token 0x06000B8D, RVA 0x15801EC)
		cts.nd(a);
	}

	[SpecialName]
	public void bbk(int a)
	{
		// Rebuilt from native code (token 0x06000B8E, RVA 0x1580244)
		cts.nd(a);
	}

	[SpecialName]
	public int nns()
	{
		// Rebuilt from native code (token 0x06000B8F, RVA 0x158029C)
		return cts.nb();
	}

	[SpecialName]
	public void cwj(int a)
	{
		// Rebuilt from native code (token 0x06000B90, RVA 0x15802E4)
		cts.nd(a);
	}

	public void bie(Action<ec, int> a)
	{
		// Rebuilt from native code (token 0x06000B91, RVA 0x158033C)
		Action<ec, int> current = ctv__BackingField;
		Action<ec, int> previous;
		do
		{
			previous = current;
			current = Interlocked.CompareExchange(ref ctv__BackingField, (Action<ec, int>)Delegate.Combine(previous, a), previous);
		}
		while (current != previous);
	}

	[SpecialName]
	public void bhz(int a)
	{
		// Rebuilt from native code (token 0x06000B92, RVA 0x15803EC)
		cts.nd(a);
	}

	[SpecialName]
	public void nal(int a)
	{
		// Rebuilt from native code (token 0x06000B93, RVA 0x1580444)
		cts.nd(a);
	}

	public void bif(Action<ec, int> a)
	{
		// Rebuilt from native code (token 0x06000B94, RVA 0x158049C)
		Action<ec, int> current = ctv__BackingField;
		Action<ec, int> previous;
		do
		{
			previous = current;
			current = Interlocked.CompareExchange(ref ctv__BackingField, (Action<ec, int>)Delegate.Remove(previous, a), previous);
		}
		while (current != previous);
	}

	[CompilerGenerated]
	private void hfn(int a)
	{
		// Rebuilt from native code (token 0x06000B95, RVA 0x158054C)
		ctu__BackingField?.Invoke(this, a);
	}

	[SpecialName]
	public int bia()
	{
		// Rebuilt from native code (token 0x06000B96, RVA 0x1580574)
		return ctt.nb();
	}

	[SpecialName]
	[CompilerGenerated]
	public void cgv(Action<ec, int> a)
	{
		// Rebuilt from native code (token 0x06000B97, RVA 0x15805BC)
		Action<ec, int> current = ctu__BackingField;
		Action<ec, int> previous;
		do
		{
			previous = current;
			current = Interlocked.CompareExchange(ref ctu__BackingField, (Action<ec, int>)Delegate.Combine(previous, a), previous);
		}
		while (current != previous);
	}

	[SpecialName]
	[CompilerGenerated]
	public void cyk(Action<ec, int> a)
	{
		// Rebuilt from native code (token 0x06000B98, RVA 0x158066C)
		Action<ec, int> current = ctv__BackingField;
		Action<ec, int> previous;
		do
		{
			previous = current;
			current = Interlocked.CompareExchange(ref ctv__BackingField, (Action<ec, int>)Delegate.Combine(previous, a), previous);
		}
		while (current != previous);
	}

	[SpecialName]
	public int hov()
	{
		// Rebuilt from native code (token 0x06000B99, RVA 0x158071C)
		return ctt.nb();
	}

	[CompilerGenerated]
	private void big(int a)
	{
		// Rebuilt from native code (token 0x06000B9A, RVA 0x1580764)
		ctu__BackingField?.Invoke(this, a);
	}

	[CompilerGenerated]
	private void lvc(int a)
	{
		// Rebuilt from native code (token 0x06000B9B, RVA 0x158078C)
		ctu__BackingField?.Invoke(this, a);
	}

	[CompilerGenerated]
	private void nbx(int a)
	{
		// Rebuilt from native code (token 0x06000B9C, RVA 0x15807B4)
		ctv__BackingField?.Invoke(this, a);
	}

	[SpecialName]
	[CompilerGenerated]
	public void ffy(Action<ec, int> a)
	{
		// Rebuilt from native code (token 0x06000B9D, RVA 0x15807DC)
		Action<ec, int> current = ctv__BackingField;
		Action<ec, int> previous;
		do
		{
			previous = current;
			current = Interlocked.CompareExchange(ref ctv__BackingField, (Action<ec, int>)Delegate.Combine(previous, a), previous);
		}
		while (current != previous);
	}

	[SpecialName]
	public int gsj()
	{
		// Rebuilt from native code (token 0x06000B9E, RVA 0x158088C)
		return ctt.nb();
	}

	public ec()
	{
		// Rebuilt from native code (token 0x06000B81, RVA 0x157FBE0)
		cts = mt<int>(1, new Action<int>(big), true);
		ctt = mt<int>(2, new Action<int>(bih), true);
	}
}
