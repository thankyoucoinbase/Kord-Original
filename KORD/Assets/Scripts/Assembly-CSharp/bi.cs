using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public sealed class bi<a> : bh
{
	private a byw__BackingField;

	private readonly Action<a> byx;

	// .cctor rebuilt from native code (token 0x06000333, RVA 0x2166048): field initializers
	private static readonly EqualityComparer<a> byy = EqualityComparer<a>.Default;

	internal byte[] cdd()
	{
		// Rebuilt from native code (token 0x0600032D, RVA 0x2165DA8)
		return bj.ne(byw__BackingField);
	}

	internal void hlk(byte[] a)
	{
		// Rebuilt from native code (token 0x0600032E, RVA 0x2165DB4)
		var b = (a)bj.ng(typeof(a), a);
		if (!byy.Equals(b, byw__BackingField))
		{
			nc(b);
			byx?.Invoke(b);
		}
	}

	internal override byte[] na()
	{
		// Rebuilt from native code (token 0x0600032F, RVA 0x2165F24)
		return bj.ne(byw__BackingField);
	}

	internal bi(bg a, ushort b, bool c, Action<a> d)
		: base(a, b, c)
	{
		// Rebuilt from native code (token 0x06000330, RVA 0x2165F30)
		byx = d;
	}

	[SpecialName]
	[CompilerGenerated]
	public a nb()
	{
		// Rebuilt from native code (token 0x06000331, RVA 0x2165F64)
		return byw__BackingField;
	}

	public void nd(a a)
	{
		// Rebuilt from native code (token 0x06000332, RVA 0x2165F6C)
		if (!byy.Equals(a, byw__BackingField))
		{
			nc(a);
			byx?.Invoke(a);
			bys.my(this);
		}
	}

	internal override void mz(byte[] a)
	{
		// Rebuilt from native code (token 0x06000334, RVA 0x21660E0)
		var b = (a)bj.ng(typeof(a), a);
		if (!byy.Equals(b, byw__BackingField))
		{
			nc(b);
			byx?.Invoke(b);
		}
	}

	internal void enp(byte[] a)
	{
		// Rebuilt from native code (token 0x06000335, RVA 0x2166250)
		var b = (a)bj.ng(typeof(a), a);
		if (!byy.Equals(b, byw__BackingField))
		{
			nc(b);
			byx?.Invoke(b);
		}
	}

	internal void jgo(byte[] a)
	{
		// Rebuilt from native code (token 0x06000336, RVA 0x21663C0)
		var b = (a)bj.ng(typeof(a), a);
		if (!byy.Equals(b, byw__BackingField))
		{
			nc(b);
			byx?.Invoke(b);
		}
	}

	[SpecialName]
	[CompilerGenerated]
	private void nc(a a)
	{
		// Rebuilt from native code (token 0x06000337, RVA 0x2166530)
		byw__BackingField = a;
	}
}
