using OPS.Obfuscator.Attribute;
using UnityEngine;

public class ds : bf<ec>
{
	// .ctor rebuilt from native code (token 0x06000ACE, RVA 0x1571DFC): only calls the base constructor
	private Transform csb;

	private Transform csc;

	private AudioSource csd;

	private AudioSource cse;

	private void egk(Transform a, ref AudioSource b, int c)
	{
		// Rebuilt from native code (token 0x06000ABD, RVA 0x1570F10)
		if (mi()) return;
		if (!a) return;
		var d = er.lxc();
		if (!d) return;
		var e = d.bpt((c & ~0x2D) - 1);
		if (!e) return;
		if (!b)
		{
			b = er.bpr(a);
		}
		b.PlayOneShot(e, d.volume);
	}

	protected override void ms(ec a, ec b)
	{
		// Rebuilt from native code (token 0x06000ABE, RVA 0x1571094)
		if (a != null) {
			a.bid(new System.Action<ec, int>(bga));
			a.bif(new System.Action<ec, int>(bgb));
		}
		if (b == null) return;
		b.bic(new System.Action<ec, int>(bga));
		b.bie(new System.Action<ec, int>(bgb));
	}

	private static int kmt(int a, int b)
	{
		// Rebuilt from native code (token 0x06000ABF, RVA 0x15711DC)
		return (int)((b + 1 & 0xFFFFFFF7) | (a + 0x40 & 0xFFFFFFC0));
	}

	private void bgc(Transform a, ref AudioSource b, int c)
	{
		// Rebuilt from native code (token 0x06000AC0, RVA 0x15711F4)
		if (mi()) return;
		if (!a) return;
		var d = er.lxc();
		if (!d) return;
		var e = d.bpt((c & 0x3F) - 1);
		if (!e) return;
		if (!b)
		{
			b = er.bpr(a);
		}
		b.PlayOneShot(e, d.volume);
	}

	private static int bfz(int a, int b)
	{
		// Rebuilt from native code (token 0x06000AC1, RVA 0x1571374)
		return (int)((a + 0x40 & 0xFFFFFFC0) | (b + 1 & 0x3F));
	}

	private void bga(ec a, int b)
	{
		// Rebuilt from native code (token 0x06000AC2, RVA 0x1571384)
		bgc(csb, ref csd, b);
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		// Rebuilt from native code (token 0x06000AC3, RVA 0x1571398)
		var a = GetComponent<Svyaz.RealtimeAvatar>();
		csb = a ? a.kh() : transform.Find("Left Hand");
		csc = a ? a.ki() : transform.Find("Right Hand");
	}

	private void htb(ec a, int b)
	{
		// Rebuilt from native code (token 0x06000AC4, RVA 0x1571518)
		bgc(csc, ref cse, b);
	}

	private void ftk(Transform a, ref AudioSource b, int c)
	{
		// Rebuilt from native code (token 0x06000AC5, RVA 0x157152C)
		if (mi()) return;
		if (!a) return;
		var d = er.lxc();
		if (!d) return;
		var e = d.bpt((c & 0x32) - 1);
		if (!e) return;
		if (!b)
		{
			b = er.bpr(a);
		}
		b.PlayOneShot(e, d.volume);
	}

	private void cxu()
	{
		// Rebuilt from native code (token 0x06000AC6, RVA 0x15716B0)
		var a = GetComponent<Svyaz.RealtimeAvatar>();
		csb = a ? a.kh() : transform.Find("alwMwNsUIB61kgmbhoWnRdjmg+AVQQywey5kxCiUtSk=");
		csc = a ? a.ki() : transform.Find("Lp602KVWaeCT5m1aR0YaLyEau3yJxJopT1tErK9b9iA=");
	}

	private void bwm()
	{
		// Rebuilt from native code (token 0x06000AC7, RVA 0x1571830)
		var a = GetComponent<Svyaz.RealtimeAvatar>();
		csb = a ? a.kh() : transform.Find("323n0c+ggn2jTC/TsWk1FDSjDdk5oGoEiolJErwwOPA=");
		csc = a ? a.ki() : transform.Find("TX1n2TJeUno5/+V3alad8g+Ye7joR6Q/AuNGRlZwwXM=");
	}

	private void erb(Transform a, ref AudioSource b, int c)
	{
		// Rebuilt from native code (token 0x06000AC8, RVA 0x15719B0)
		if (mi()) return;
		if (!a) return;
		var d = er.lxc();
		if (!d) return;
		var e = d.bpt((c & ~3) - 1);
		if (!e) return;
		if (!b)
		{
			b = er.bpr(a);
		}
		b.PlayOneShot(e, d.volume);
	}

	protected virtual void ist(ec a, ec b)
	{
		// Rebuilt from native code (token 0x06000AC9, RVA 0x1571B30)
		if (a != null) {
			a.bid(new System.Action<ec, int>(bga));
			a.bif(new System.Action<ec, int>(bgb));
		}
		if (b == null) return;
		b.bic(new System.Action<ec, int>(bga));
		b.bie(new System.Action<ec, int>(bgb));
	}

	private void qm(ec a, int b)
	{
		// Rebuilt from native code (token 0x06000ACA, RVA 0x1571C78)
		bgc(csb, ref csd, b);
	}

	private void ogq(ec a, int b)
	{
		// Rebuilt from native code (token 0x06000ACB, RVA 0x1571C8C)
		bgc(csc, ref cse, b);
	}

	protected virtual void jnl(ec a, ec b)
	{
		// Rebuilt from native code (token 0x06000ACC, RVA 0x1571CA0)
		if (a != null) {
			a.bid(new System.Action<ec, int>(bga));
			a.bif(new System.Action<ec, int>(bgb));
		}
		if (b == null) return;
		b.bic(new System.Action<ec, int>(bga));
		b.bie(new System.Action<ec, int>(bgb));
	}

	private void nmd(ec a, int b)
	{
		// Rebuilt from native code (token 0x06000ACD, RVA 0x1571DE8)
		bgc(csc, ref cse, b);
	}

	private void ohp(ec a, int b)
	{
		// Rebuilt from native code (token 0x06000ACF, RVA 0x1571E44)
		bgc(csc, ref cse, b);
	}

	private void gpd()
	{
		// Rebuilt from native code (token 0x06000AD0, RVA 0x1571E58)
		var a = GetComponent<Svyaz.RealtimeAvatar>();
		csb = a ? a.kh() : transform.Find("UXZYpViEjoU4ys5WDh6rLa2m36s/btWj3PfvK3iUGmQ=");
		csc = a ? a.ki() : transform.Find("+gFezxmNiCkZNtNPHjSyF0T0tAQj7VDiobTJYJRjDKQ=");
	}

	private void fbe(Transform a, ref AudioSource b, int c)
	{
		// Rebuilt from native code (token 0x06000AD1, RVA 0x1571FD8)
		if (mi()) return;
		if (!a) return;
		var d = er.lxc();
		if (!d) return;
		var e = d.bpt((c & ~0x41) - 1);
		if (!e) return;
		if (!b)
		{
			b = er.bpr(a);
		}
		b.PlayOneShot(e, d.volume);
	}

	private void bgb(ec a, int b)
	{
		// Rebuilt from native code (token 0x06000AD2, RVA 0x157215C)
		bgc(csc, ref cse, b);
	}

	public void bfy(bool a, int b)
	{
		// Rebuilt from native code (token 0x06000AD3, RVA 0x1572170)
		var c = mq();
		if (c == null) return;
		if (a)
		{
			c.bhz(bfz(c.bhy(), b));
		}
		else
		{
			c.bib(bfz(c.bia(), b));
		}
	}
}
