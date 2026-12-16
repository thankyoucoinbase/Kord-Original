using System;
using System.Runtime.CompilerServices;
using Svyaz;

public abstract class bg
{
	internal readonly bh[] byo;

	internal Svyaz.Realtime.y byp;

	internal int byq;

	private bool byr__BackingField;

	[SpecialName]
	[CompilerGenerated]
	private void mv(bool a)
	{
		// Rebuilt from native code (token 0x0600031B, RVA 0x1448738)
		byr__BackingField = a;
	}

	internal void ffk(bh a)
	{
		// Rebuilt from native code (token 0x0600031C, RVA 0x1448744)
		if (mx())
		{
			byp.buo.jw(byp, (ushort)(a.byt | byq), a);
		}
	}

	protected bi<T> mt<T>(int a, Action<T> b = null, bool c = true)
	{
		// Rebuilt from native code (token 0x0600031D, RVA 0x17ED0DC)
		if (a >= 1 && a <= 63 && byo[a] == null)
		{
			var d = new bi<T>(this, (ushort)a, c, b);
			byo[a] = d;
			return d;
		}
		throw new ArgumentException(string.Format("{0}: плохой id {1}", GetType().Name, a));
	}

	internal void mw(Svyaz.Realtime.y a, int b)
	{
		// Rebuilt from native code (token 0x0600031F, RVA 0x144881C)
		byp = a;
		byq = b;
		bool c = false;
		foreach (var d in byo)
		{
			if (d != null && a.buu.TryGetValue((ushort)(d.byt | b), out var e))
			{
				d.mz(e);
				c = true;
			}
		}
		mv(!c && (a.buy || a.but.Length == 0));
	}

	internal void my(bh a)
	{
		// Rebuilt from native code (token 0x06000320, RVA 0x144896C)
		if (mx())
		{
			byp.buo.jw(byp, (ushort)(a.byt | byq), a);
		}
	}

	[SpecialName]
	[CompilerGenerated]
	private void lrz(bool a)
	{
		// Rebuilt from native code (token 0x06000321, RVA 0x14489C8)
		byr__BackingField = a;
	}

	[SpecialName]
	[CompilerGenerated]
	private void ltl(bool a)
	{
		// Rebuilt from native code (token 0x06000322, RVA 0x14489D4)
		byr__BackingField = a;
	}

	internal void uw(bh a)
	{
		// Rebuilt from native code (token 0x06000323, RVA 0x14489E0)
		if (mx())
		{
			byp.buo.jw(byp, (ushort)(a.byt | byq), a);
		}
	}

	internal void fw(Svyaz.Realtime.y a, int b)
	{
		// Rebuilt from native code (token 0x06000324, RVA 0x1448A3C)
		byp = a;
		byq = b;
		bool c = false;
		foreach (var d in byo)
		{
			if (d != null && a.buu.TryGetValue((ushort)(d.byt | b), out var e))
			{
				d.mz(e);
				c = true;
			}
		}
		mv(!c && (a.buy || a.but.Length == 0));
	}

	[SpecialName]
	[CompilerGenerated]
	public bool mu()
	{
		// Rebuilt from native code (token 0x06000325, RVA 0x1448B8C)
		return byr__BackingField;
	}

	[SpecialName]
	internal bool hig()
	{
		// Rebuilt from native code (token 0x06000326, RVA 0x1448B94)
		return byp != null && !byp.bux && byp.buo;
	}

	internal void jga(Svyaz.Realtime.y a, int b)
	{
		// Rebuilt from native code (token 0x06000327, RVA 0x1448C10)
		byp = a;
		byq = b;
		bool c = false;
		foreach (var d in byo)
		{
			if (d != null && a.buu.TryGetValue((ushort)(d.byt | b), out var e))
			{
				d.mz(e);
				c = true;
			}
		}
		mv(!c && (a.buy || a.but.Length == 0));
	}

	[SpecialName]
	internal bool mx()
	{
		// Rebuilt from native code (token 0x06000328, RVA 0x14487A0)
		return byp != null && !byp.bux && byp.buo;
	}

	internal void csx(Svyaz.Realtime.y a, int b)
	{
		// Rebuilt from native code (token 0x06000329, RVA 0x1448D60)
		byp = a;
		byq = b;
		bool c = false;
		foreach (var d in byo)
		{
			if (d != null && a.buu.TryGetValue((ushort)(d.byt | b), out var e))
			{
				d.mz(e);
				c = true;
			}
		}
		mv(!c && (a.buy || a.but.Length == 0));
	}

	public bg()
	{
		// Rebuilt from native code (token 0x0600031E, RVA 0x143FA04)
		byo = new bh[64];
	}
}
