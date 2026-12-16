using System.Collections.Generic;
using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using Svyaz;
using UnityEngine;

public class dt : bf<du>, ed
{
	private const float csf = 0.15f;

	private RealtimeAvatar csg;

	private Transform csh;

	private dm csi;

	private dl csj;

	private string csk;

	private int csl;

	private readonly List<int> csm;

	private bool? csn__BackingField;

	[SpecialName]
	[CompilerGenerated]
	private void bgh(bool? a)
	{
		// Rebuilt from native code (token 0x06000AD4, RVA 0x157221C)
		csn__BackingField = a;
	}

	private void bgj()
	{
		// Rebuilt from native code (token 0x06000AD5, RVA 0x1572224)
		var a = mq().bgq();
		if (a == csk) return;
		csk = a;
		csl = -1;
		csm.Clear();
		if (string.IsNullOrEmpty(a)) return;
		var b = a.IndexOf(':');
		if (b < 0)
		{
			csl = -1;
			return;
		}
		if (!int.TryParse(a.Substring(0, b), out csl))
		{
			csl = -1;
			return;
		}
		foreach (var c in a.Substring(b + 1).Split(','))
		{
			if (int.TryParse(c, out var d))
			{
				csm.Add(d);
			}
		}
	}

	[SpecialName]
	public int bgf()
	{
		// Rebuilt from native code (token 0x06000AD6, RVA 0x1572458)
		return mq().bgo();
	}

	[SpecialName]
	public Transform bxd()
	{
		// Rebuilt from native code (token 0x06000AD8, RVA 0x1572588)
		return csg ? csg.kg() : csh;
	}

	[SpecialName]
	public bool otu()
	{
		// Rebuilt from native code (token 0x06000AD9, RVA 0x1572608)
		return mq() != null;
	}

	public void niu(int a, int b)
	{
		// Rebuilt from native code (token 0x06000ADA, RVA 0x157264C)
		if (bgi(a, b)) return;
		mq().bgr(csl != a ? a + "cEE/gYLHsZ07F/g5zdHfGSEZS067GeBNPokhjV34Cu4=" + b : csk + "kaVMe/1tC6peRBJSt3MtlU4czqc+f/9XYfJD+KYkP0I=" + b);
	}

	[SpecialName]
	public bool hwz()
	{
		// Rebuilt from native code (token 0x06000ADB, RVA 0x1572840)
		return mq() != null;
	}

	public void bgk(int a, int b)
	{
		// Rebuilt from native code (token 0x06000ADC, RVA 0x1572884)
		if (bgi(a, b)) return;
		mq().bgr(csl != a ? a + ":" + b : csk + "," + b);
	}

	public void izo(int a, int b)
	{
		// Rebuilt from native code (token 0x06000ADD, RVA 0x1572994)
		if (bgi(a, b)) return;
		mq().bgr(csl != a ? a + "Rin1y40BaEYrV9eMPW0GUGwwJONwmS6OnVcRp71enGc=" + b : csk + "Sv3rhIi7k+nMd19gvL09741yD+FNarCs+mcuNvDBic0=" + b);
	}

	[SpecialName]
	[CompilerGenerated]
	private void dam(bool? a)
	{
		// Rebuilt from native code (token 0x06000ADE, RVA 0x1572AA4)
		csn__BackingField = a;
	}

	[SpecialName]
	public Transform bge()
	{
		// Rebuilt from native code (token 0x06000ADF, RVA 0x1572AAC)
		return csg ? csg.kg() : csh;
	}

	public bool bgi(int a, int b)
	{
		// Rebuilt from native code (token 0x06000AE0, RVA 0x157275C)
		bgj();
		if (csl != a)
		{
			return false;
		}
		return csm.Contains(b);
	}

	[SpecialName]
	public bool bgd()
	{
		// Rebuilt from native code (token 0x06000AE1, RVA 0x1572B2C)
		return mq() != null;
	}

	public bool bgm(Vector3 a, float b)
	{
		// Rebuilt from native code (token 0x06000AE2, RVA 0x1572B70)
		var c = csj ? csj.bep() : null;
		if (c && c.enabled && (c.ClosestPoint(a) - a).sqrMagnitude <= b * b)
		{
			return true;
		}
		var d = bge();
		if (!d)
		{
			return false;
		}
		return (d.position - a).sqrMagnitude <= (b + csf) * (b + csf);
	}

	public void noo(int a, int b)
	{
		// Rebuilt from native code (token 0x06000AE3, RVA 0x1572D08)
		if (bgi(a, b)) return;
		mq().bgr(csl != a ? a + "CqgnhWQctA2g8HYGjpXLXIs/QSpirxKm9RoLKRIEOgQ=" + b : csk + "0EWtygUQ6f8amp2PiFDTXHicGuX9GKlalYGPShGK+pw=" + b);
	}

	[SpecialName]
	public Transform eje()
	{
		// Rebuilt from native code (token 0x06000AE4, RVA 0x1572E18)
		return csg ? csg.kg() : csh;
	}

	public bool csd(int a, int b)
	{
		// Rebuilt from native code (token 0x06000AE5, RVA 0x1572E98)
		bgj();
		if (csl != a)
		{
			return false;
		}
		return csm.Contains(b);
	}

	[SpecialName]
	[CompilerGenerated]
	public bool? jwx()
	{
		// Rebuilt from native code (token 0x06000AE6, RVA 0x1572F24)
		return csn__BackingField;
	}

	[SpecialName]
	[CompilerGenerated]
	private void hnz(bool? a)
	{
		// Rebuilt from native code (token 0x06000AE7, RVA 0x1572F2C)
		csn__BackingField = a;
	}

	private void oqz()
	{
		// Rebuilt from native code (token 0x06000AE8, RVA 0x1572F34)
		csg = GetComponent<RealtimeAvatar>();
		if (!csg)
		{
			csh = transform.Find("sCVbn7TN8lEPGC4l5iLm0W07f9qu2ZgeMq19hiDqNL4=");
		}
		csi = GetComponent<dm>();
		csj = GetComponent<dl>();
	}

	private void czm()
	{
		// Rebuilt from native code (token 0x06000AE9, RVA 0x1573098)
		var a = mq().bgq();
		if (a == csk) return;
		csk = a;
		csl = -1;
		csm.Clear();
		if (string.IsNullOrEmpty(a)) return;
		var b = a.IndexOf('\uFFAC');
		if (b < 0)
		{
			csl = -1;
			return;
		}
		if (!int.TryParse(a.Substring(0, b), out csl))
		{
			csl = -1;
			return;
		}
		foreach (var c in a.Substring(b + 1).Split('\uFFD6'))
		{
			if (int.TryParse(c, out var d))
			{
				csm.Add(d);
			}
		}
	}

	[SpecialName]
	[CompilerGenerated]
	private void krh(bool? a)
	{
		// Rebuilt from native code (token 0x06000AEA, RVA 0x1573284)
		csn__BackingField = a;
	}

	[SpecialName]
	public bool os()
	{
		// Rebuilt from native code (token 0x06000AEB, RVA 0x157328C)
		return mq() != null;
	}

	public void nym(int a, int b)
	{
		// Rebuilt from native code (token 0x06000AEC, RVA 0x15732D0)
		if (bgi(a, b)) return;
		mq().bgr(csl != a ? a + "cTZI6ABWelVBD8gSgh2kRq6xdulVB7ebUjSDgJ7ukJ8=" + b : csk + "AdkXGop0d0Wgj7wI4UgTZOsDYtiEs2BqfqyVy9P6tlM=" + b);
	}

	public void nrt(bool a, Texture b)
	{
		// Rebuilt from native code (token 0x06000AED, RVA 0x15733E0)
		bgh(a);
		if (!csi) return;
		csi.bfd(a, b);
	}

	public bool jsp(int a, int b)
	{
		// Rebuilt from native code (token 0x06000AEE, RVA 0x15734B8)
		bgj();
		if (csl != a)
		{
			return false;
		}
		return csm.Contains(b);
	}

	public void kdy(int a)
	{
		// Rebuilt from native code (token 0x06000AEF, RVA 0x1573544)
		mq().bgp(a);
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		// Rebuilt from native code (token 0x06000AF0, RVA 0x15735E8)
		csg = GetComponent<RealtimeAvatar>();
		if (!csg)
		{
			csh = transform.Find("Head");
		}
		csi = GetComponent<dm>();
		csj = GetComponent<dl>();
	}

	public void bgn(bool a, Texture b)
	{
		// Rebuilt from native code (token 0x06000AF1, RVA 0x157374C)
		bgh(a);
		if (!csi) return;
		csi.bfd(a, b);
	}

	[SpecialName]
	[CompilerGenerated]
	public bool? bgg()
	{
		// Rebuilt from native code (token 0x06000AF2, RVA 0x1573824)
		return csn__BackingField;
	}

	public bool eps(int a, int b)
	{
		// Rebuilt from native code (token 0x06000AF3, RVA 0x157382C)
		bgj();
		if (csl != a)
		{
			return false;
		}
		return csm.Contains(b);
	}

	public void bgl(int a)
	{
		// Rebuilt from native code (token 0x06000AF4, RVA 0x15738B8)
		mq().bgp(a);
	}

	private void lnp()
	{
		// Rebuilt from native code (token 0x06000AF5, RVA 0x1573904)
		var a = mq().bgq();
		if (a == csk) return;
		csk = a;
		csl = -1;
		csm.Clear();
		if (string.IsNullOrEmpty(a)) return;
		var b = a.IndexOf('\uFFEE');
		if (b < 0)
		{
			csl = -1;
			return;
		}
		if (!int.TryParse(a.Substring(0, b), out csl))
		{
			csl = -1;
			return;
		}
		foreach (var c in a.Substring(b + 1).Split('\uFFE6'))
		{
			if (int.TryParse(c, out var d))
			{
				csm.Add(d);
			}
		}
	}

	[SpecialName]
	[CompilerGenerated]
	private void idc(bool? a)
	{
		// Rebuilt from native code (token 0x06000AF6, RVA 0x1573AF0)
		csn__BackingField = a;
	}

	public dt()
	{
		// Rebuilt from native code (token 0x06000AD7, RVA 0x15724E4)
		csl = -1;
		csm = new List<int>();
	}
}
