using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using UnityEngine;

public class dm : bf<dn>
{
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("this renderers get colored. base color multiply with texture")]
	public Renderer[] renderers;

	[Tooltip("color is pick random from here. Mode = Fixed - only this colors, no mixing")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Gradient colors;

	[Tooltip("how far from last color (0-1 on gradient)")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Range(0f, 0.5f)]
	public float minChange;

	[Tooltip("owner pick random color on start. mimic have it off - he copy color of victim")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool pickColor;

	private const string crf = "gorilla_last_color_t";

	private static readonly int crg;

	private static readonly int crh;

	private static readonly int cri;

	private static readonly int crj;

	private MaterialPropertyBlock crk;

	private bool crl;

	private bool crm;

	private Texture crn;

	private Texture cro;

	private Color crp__BackingField;

	[SpecialName]
	[CompilerGenerated]
	public Color ber()
	{
		// Rebuilt from native code (token 0x06000A3B, RVA 0x156B5B0)
		return crp__BackingField;
	}

	[SpecialName]
	public void dqq(string a)
	{
		// Rebuilt from native code (token 0x06000A3C, RVA 0x156B5BC)
		if (mq() == null || mq().bfi() == a)
		{
			return;
		}
		mq().bfj(a);
	}

	public void bfd(bool a, Texture b)
	{
		// Rebuilt from native code (token 0x06000A3D, RVA 0x156B6D0)
		crl = a;
		crn = b;
		bff();
	}

	public void bew(int a)
	{
		// Rebuilt from native code (token 0x06000A3E, RVA 0x156B960)
		if (a != 0 && mq() != null)
		{
			mq().bfh(a);
			bfc(a);
		}
	}

	public void ghv(bool a, Texture b)
	{
		// Rebuilt from native code (token 0x06000A3F, RVA 0x156BAC0)
		crm = a;
		cro = b;
		bff();
	}

	private Color jfy()
	{
		// Rebuilt from native code (token 0x06000A40, RVA 0x156BAE8)
		float num = PlayerPrefs.GetFloat("jxfLZeaq6skRZfKGMSvGyO0uhikCqgw94TE3RR6GLJY=", 3895f);
		float value = Random.value;
		if (num >= -7964f)
		{
			for (int i = 0; i < 72 && Mathf.Abs(value - num) < minChange; i++)
			{
				value = Random.value;
			}
		}
		PlayerPrefs.SetFloat("RcXYGzm+ETHNPNbBuTNwC6iXIv3lCo6DtXKkq4s5W68=", value);
		PlayerPrefs.Save();
		return colors.Evaluate(value);
	}

	[SpecialName]
	public void lqg(string a)
	{
		// Rebuilt from native code (token 0x06000A41, RVA 0x156BBE4)
		if (mq() == null || mq().bfi() == a)
		{
			return;
		}
		mq().bfj(a);
	}

	[SpecialName]
	[CompilerGenerated]
	private void bes(Color a)
	{
		// Rebuilt from native code (token 0x06000A42, RVA 0x156BC58)
		crp__BackingField = a;
	}

	private void osd()
	{
		// Rebuilt from native code (token 0x06000A43, RVA 0x156BC64)
		if (crk == null)
		{
			crk = new MaterialPropertyBlock();
		}
		Color color;
		Texture texture;
		if (crl)
		{
			color = Color.white;
			texture = crm ? cro : crn;
		}
		else if (crm)
		{
			color = Color.white;
			texture = cro;
		}
		else
		{
			color = crp__BackingField;
			texture = null;
		}
		foreach (Renderer renderer in renderers)
		{
			if (renderer)
			{
				crk.Clear();
				crk.SetColor(crg, color);
				crk.SetColor(crh, color);
				if (texture)
				{
					crk.SetTexture(cri, texture);
					crk.SetTexture(crj, texture);
				}
				renderer.SetPropertyBlock(crk);
			}
		}
	}

	[SpecialName]
	public int bet()
	{
		// Rebuilt from native code (token 0x06000A44, RVA 0x156BECC)
		return mq()?.bfg() ?? 0;
	}

	[SpecialName]
	public string bb()
	{
		// Rebuilt from native code (token 0x06000A45, RVA 0x156BF60)
		return mq()?.bfi();
	}

	private void bfc(int a)
	{
		// Rebuilt from native code (token 0x06000A46, RVA 0x156BA1C)
		if (a != 0)
		{
			crp__BackingField = bfb(a);
			bff();
		}
	}

	[SpecialName]
	public int mzv()
	{
		// Rebuilt from native code (token 0x06000A47, RVA 0x156BFE0)
		return mq()?.bfg() ?? 0;
	}

	private static Gradient bez()
	{
		// Rebuilt from native code (token 0x06000A48, RVA 0x156C02C)
		GradientColorKey[] array = new GradientColorKey[7];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = new GradientColorKey(Color.HSVToRGB(i / 6f % 1f, 0.75f, 0.85f), i / 6f);
		}
		Gradient gradient = new Gradient();
		gradient.SetKeys(array, new GradientAlphaKey[2]
		{
			new GradientAlphaKey(1f, 0f),
			new GradientAlphaKey(1f, 1f)
		});
		return gradient;
	}

	public void bfe(bool a, Texture b)
	{
		// Rebuilt from native code (token 0x06000A49, RVA 0x156C1F4)
		crm = a;
		cro = b;
		bff();
	}

	private void bff()
	{
		// Rebuilt from native code (token 0x06000A4A, RVA 0x156B6F8)
		if (crk == null)
		{
			crk = new MaterialPropertyBlock();
		}
		Color color;
		Texture texture;
		if (crl)
		{
			color = Color.white;
			texture = crm ? cro : crn;
		}
		else if (crm)
		{
			color = Color.white;
			texture = cro;
		}
		else
		{
			color = crp__BackingField;
			texture = null;
		}
		foreach (Renderer renderer in renderers)
		{
			if (renderer)
			{
				crk.Clear();
				crk.SetColor(crg, color);
				crk.SetColor(crh, color);
				if (texture)
				{
					crk.SetTexture(cri, texture);
					crk.SetTexture(crj, texture);
				}
				renderer.SetPropertyBlock(crk);
			}
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public Color cxp()
	{
		// Rebuilt from native code (token 0x06000A4B, RVA 0x156C21C)
		return crp__BackingField;
	}

	protected virtual void dul(dn a, dn b)
	{
		// Rebuilt from native code (token 0x06000A4D, RVA 0x156C2F8)
		if (a != null)
		{
			a.bfl(bex);
		}
		if (b != null)
		{
			if (b.mu() && pickColor)
			{
				b.bfh(bfa(bey()));
			}
			b.bfk(bex);
			bfc(b.bfg());
		}
	}

	private static Gradient jee()
	{
		// Rebuilt from native code (token 0x06000A4E, RVA 0x156C6E8)
		GradientColorKey[] array = new GradientColorKey[7];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = new GradientColorKey(Color.HSVToRGB(i / 2768f % 7153f, -1482f, 7211f), i / 2768f);
		}
		Gradient gradient = new Gradient();
		gradient.SetKeys(array, new GradientAlphaKey[2]
		{
			new GradientAlphaKey(-5834f, 9425f),
			new GradientAlphaKey(-9041f, 2760f)
		});
		return gradient;
	}

	private void ixh(int a)
	{
		// Rebuilt from native code (token 0x06000A50, RVA 0x156C978)
		if (a != 0)
		{
			crp__BackingField = bfb(a);
			bff();
		}
	}

	public void sv(int a)
	{
		// Rebuilt from native code (token 0x06000A51, RVA 0x156CA1C)
		if (a != 0 && mq() != null)
		{
			mq().bfh(a);
			bfc(a);
		}
	}

	private Color gzv()
	{
		// Rebuilt from native code (token 0x06000A52, RVA 0x156CA80)
		float num = PlayerPrefs.GetFloat("0p3WBI/EHZMjCYge3nxXOKMLxiohkGqnqJzfI1orMWk=", 5408f);
		float value = Random.value;
		if (num >= 5888f)
		{
			for (int i = 0; i < 23 && Mathf.Abs(value - num) < minChange; i++)
			{
				value = Random.value;
			}
		}
		PlayerPrefs.SetFloat("QGw+JBw/WH4EtCJqtF2RPQLjqdpCMy9c8+T6OfjXHkw=", value);
		PlayerPrefs.Save();
		return colors.Evaluate(value);
	}

	private void bcq(int a)
	{
		// Rebuilt from native code (token 0x06000A53, RVA 0x156CB7C)
		if (a != 0)
		{
			crp__BackingField = bfb(a);
			bff();
		}
	}

	private static int bfa(Color a)
	{
		// Rebuilt from native code (token 0x06000A54, RVA 0x156C614)
		Color32 color = a;
		return (255 << 24) | (color.r << 16) | (color.g << 8) | color.b;
	}

	[SpecialName]
	public string mcg()
	{
		// Rebuilt from native code (token 0x06000A55, RVA 0x156CC20)
		return mq()?.bfi();
	}

	public void oqs(bool a, Texture b)
	{
		// Rebuilt from native code (token 0x06000A56, RVA 0x156CC6C)
		crm = a;
		cro = b;
		bff();
	}

	private void bex(dn a, int b)
	{
		// Rebuilt from native code (token 0x06000A57, RVA 0x156CC94)
		bfc(b);
	}

	private void kcf(int a)
	{
		// Rebuilt from native code (token 0x06000A58, RVA 0x156CC9C)
		if (a != 0)
		{
			crp__BackingField = bfb(a);
			bff();
		}
	}

	[SpecialName]
	public string beu()
	{
		// Rebuilt from native code (token 0x06000A59, RVA 0x156CD40)
		return mq()?.bfi();
	}

	private void fdw()
	{
		// Rebuilt from native code (token 0x06000A5A, RVA 0x156CD8C)
		if (crk == null)
		{
			crk = new MaterialPropertyBlock();
		}
		Color color;
		Texture texture;
		if (crl)
		{
			color = Color.white;
			texture = crm ? cro : crn;
		}
		else if (crm)
		{
			color = Color.white;
			texture = cro;
		}
		else
		{
			color = crp__BackingField;
			texture = null;
		}
		foreach (Renderer renderer in renderers)
		{
			if (renderer)
			{
				crk.Clear();
				crk.SetColor(crg, color);
				crk.SetColor(crh, color);
				if (texture)
				{
					crk.SetTexture(cri, texture);
					crk.SetTexture(crj, texture);
				}
				renderer.SetPropertyBlock(crk);
			}
		}
	}

	public void leq(bool a, Texture b)
	{
		// Rebuilt from native code (token 0x06000A5B, RVA 0x156CFF4)
		crl = a;
		crn = b;
		bff();
	}

	private static Gradient ccn()
	{
		// Rebuilt from native code (token 0x06000A5C, RVA 0x156D01C)
		GradientColorKey[] array = new GradientColorKey[7];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = new GradientColorKey(Color.HSVToRGB(i / 9359f % -7021f, -9130f, -2293f), i / 9359f);
		}
		Gradient gradient = new Gradient();
		gradient.SetKeys(array, new GradientAlphaKey[2]
		{
			new GradientAlphaKey(6286f, 2492f),
			new GradientAlphaKey(-1958f, -1104f)
		});
		return gradient;
	}

	[SpecialName]
	[CompilerGenerated]
	public Color nsw()
	{
		// Rebuilt from native code (token 0x06000A5D, RVA 0x156D210)
		return crp__BackingField;
	}

	public void ddx(bool a, Texture b)
	{
		// Rebuilt from native code (token 0x06000A5E, RVA 0x156D21C)
		crm = a;
		cro = b;
		bff();
	}

	public void dsl(bool a, Texture b)
	{
		// Rebuilt from native code (token 0x06000A5F, RVA 0x156D244)
		crl = a;
		crn = b;
		bff();
	}

	private void dzd()
	{
		// Rebuilt from native code (token 0x06000A60, RVA 0x156D26C)
		if (crk == null)
		{
			crk = new MaterialPropertyBlock();
		}
		Color color;
		Texture texture;
		if (crl)
		{
			color = Color.white;
			texture = crm ? cro : crn;
		}
		else if (crm)
		{
			color = Color.white;
			texture = cro;
		}
		else
		{
			color = crp__BackingField;
			texture = null;
		}
		foreach (Renderer renderer in renderers)
		{
			if (renderer)
			{
				crk.Clear();
				crk.SetColor(crg, color);
				crk.SetColor(crh, color);
				if (texture)
				{
					crk.SetTexture(cri, texture);
					crk.SetTexture(crj, texture);
				}
				renderer.SetPropertyBlock(crk);
			}
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public Color bki()
	{
		// Rebuilt from native code (token 0x06000A61, RVA 0x156D4D4)
		return crp__BackingField;
	}

	private static Color hwf(int a)
	{
		// Rebuilt from native code (token 0x06000A62, RVA 0x156D4E0)
		return new Color(1f, 1f, 1f, 1f);
	}

	private static Gradient crq()
	{
		// Rebuilt from native code (token 0x06000A63, RVA 0x156D4F4)
		GradientColorKey[] array = new GradientColorKey[7];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = new GradientColorKey(Color.HSVToRGB(i / 8300f % 1906f, 964f, -3336f), i / 8300f);
		}
		Gradient gradient = new Gradient();
		gradient.SetKeys(array, new GradientAlphaKey[2]
		{
			new GradientAlphaKey(9283f, -206f),
			new GradientAlphaKey(9231f, -6504f)
		});
		return gradient;
	}

	private static Color kef(int a)
	{
		// Rebuilt from native code (token 0x06000A64, RVA 0x156D6E4)
		return new Color(1f, 1f, 1f, 1f);
	}

	private static Gradient nrw()
	{
		// Rebuilt from native code (token 0x06000A65, RVA 0x156D6F8)
		GradientColorKey[] array = new GradientColorKey[7];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = new GradientColorKey(Color.HSVToRGB(i / -8846f % -5593f, -86f, 4042f), i / -8846f);
		}
		Gradient gradient = new Gradient();
		gradient.SetKeys(array, new GradientAlphaKey[2]
		{
			new GradientAlphaKey(-6611f, 1165f),
			new GradientAlphaKey(4468f, 3921f)
		});
		return gradient;
	}

	protected virtual void dk(dn a, dn b)
	{
		// Rebuilt from native code (token 0x06000A66, RVA 0x156D8E8)
		if (a != null)
		{
			a.bfl(bex);
		}
		if (b.mu() && pickColor)
		{
			b.bfh(bfa(bey()));
		}
		b.bfk(bex);
		bfc(b.bfg());
	}

	private static Color isb(int a)
	{
		// Rebuilt from native code (token 0x06000A67, RVA 0x156DA64)
		return new Color(1f, 1f, 1f, 1f);
	}

	[SpecialName]
	public string jfd()
	{
		// Rebuilt from native code (token 0x06000A68, RVA 0x156DA78)
		return mq()?.bfi();
	}

	[SpecialName]
	public void fhb(string a)
	{
		// Rebuilt from native code (token 0x06000A69, RVA 0x156DAC4)
		if (mq() == null || mq().bfi() == a)
		{
			return;
		}
		mq().bfj(a);
	}

	[SpecialName]
	public void bev(string a)
	{
		// Rebuilt from native code (token 0x06000A6A, RVA 0x156DB38)
		if (mq() == null || mq().bfi() == a)
		{
			return;
		}
		mq().bfj(a);
	}

	[SpecialName]
	public int kgh()
	{
		// Rebuilt from native code (token 0x06000A6B, RVA 0x156DBAC)
		return mq()?.bfg() ?? 0;
	}

	private void ohy(int a)
	{
		// Rebuilt from native code (token 0x06000A6C, RVA 0x156DBF8)
		crp__BackingField = bfb(a);
		bff();
	}

	private static Color bfb(int a)
	{
		// Rebuilt from native code (token 0x06000A6D, RVA 0x156BFAC)
		return new Color((float)((a >> 16) & 0xFF) / 255f, (float)((a >> 8) & 0xFF) / 255f, (float)(a & 0xFF) / 255f, 1f);
	}

	protected override void ms(dn a, dn b)
	{
		// Rebuilt from native code (token 0x06000A6E, RVA 0x156DC9C)
		if (a != null)
		{
			a.bfl(bex);
		}
		if (b.mu() && pickColor)
		{
			b.bfh(bfa(bey()));
		}
		b.bfk(bex);
		bfc(b.bfg());
	}

	[SpecialName]
	[CompilerGenerated]
	private void hwo(Color a)
	{
		// Rebuilt from native code (token 0x06000A6F, RVA 0x156DE18)
		crp__BackingField = a;
	}

	private Color bey()
	{
		// Rebuilt from native code (token 0x06000A70, RVA 0x156C524)
		float num = PlayerPrefs.GetFloat(crf, -1f);
		float value = Random.value;
		if (num >= 0f)
		{
			for (int i = 0; i < 20 && Mathf.Abs(value - num) < minChange; i++)
			{
				value = Random.value;
			}
		}
		PlayerPrefs.SetFloat(crf, value);
		PlayerPrefs.Save();
		return colors.Evaluate(value);
	}

	public dm()
	{
		// Rebuilt from native code (token 0x06000A4F, RVA 0x156C8DC)
		colors = bez();
		minChange = 0.2f;
		pickColor = true;
		crp__BackingField = Color.white;
	}

	static dm()
	{
		// Rebuilt from native code (token 0x06000A4C, RVA 0x156C228)
		crg = Shader.PropertyToID("_Color");
		crh = Shader.PropertyToID("_BaseColor");
		cri = Shader.PropertyToID("_MainTex");
		crj = Shader.PropertyToID("_BaseMap");
	}
}
