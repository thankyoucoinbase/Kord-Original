using OPS.Obfuscator.Attribute;
using UnityEngine;

public class da : MonoBehaviour
{
	// .ctor rebuilt from native code (token 0x06000926, RVA 0x154CE98): only calls the base constructor

	private static readonly int cpa;

	private static readonly int cpb;

	private Renderer cpc;

	private float cpd;

	public static void bcd(GameObject a, Renderer b, Texture c, float d)
	{
		// Rebuilt from native code (token 0x0600091D, RVA 0x154C2AC)
		if (!a || !b || !c)
		{
			return;
		}
		da component = a.GetComponent<da>();
		if (!component)
		{
			component = a.AddComponent<da>();
		}
		component.cpc = b;
		component.cpd = Time.time + d;
		MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
		materialPropertyBlock.SetTexture(cpa, c);
		materialPropertyBlock.SetTexture(cpb, c);
		b.SetPropertyBlock(materialPropertyBlock);
	}

	private void onr()
	{
		// Rebuilt from native code (token 0x0600091E, RVA 0x154C4AC)
		if (Time.time >= cpd) {
			Destroy(this);
		}
	}

	private void jsp()
	{
		// Rebuilt from native code (token 0x0600091F, RVA 0x154C524)
		if (Time.time >= cpd) {
			Destroy(this);
		}
	}

	public static void eir(GameObject a, Renderer b, Texture c, float d)
	{
		// Rebuilt from native code (token 0x06000920, RVA 0x154C59C)
		if (!a || !b || !c)
		{
			return;
		}
		da component = a.GetComponent<da>();
		if (!component)
		{
			component = a.AddComponent<da>();
		}
		component.cpc = b;
		component.cpd = Time.time + d;
		MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
		materialPropertyBlock.SetTexture(cpa, c);
		materialPropertyBlock.SetTexture(cpb, c);
		b.SetPropertyBlock(materialPropertyBlock);
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		// Rebuilt from native code (token 0x06000921, RVA 0x154C79C)
		if (Time.time >= cpd) {
			Destroy(this);
		}
	}

	public static void cct(GameObject a, Renderer b, Texture c, float d)
	{
		// Rebuilt from native code (token 0x06000922, RVA 0x154C814)
		if (!a || !b || !c)
		{
			return;
		}
		da component = a.GetComponent<da>();
		if (!component)
		{
			component = a.AddComponent<da>();
		}
		component.cpc = b;
		component.cpd = Time.time + d;
		MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
		materialPropertyBlock.SetTexture(cpa, c);
		materialPropertyBlock.SetTexture(cpb, c);
		b.SetPropertyBlock(materialPropertyBlock);
	}

	public static void d(GameObject a, Renderer b, Texture c, float d)
	{
		// Rebuilt from native code (token 0x06000923, RVA 0x154CA14)
		if (!a || !b || !c)
		{
			return;
		}
		da component = a.GetComponent<da>();
		if (!component)
		{
			component = a.AddComponent<da>();
		}
		component.cpc = b;
		component.cpd = Time.time + d;
		MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
		materialPropertyBlock.SetTexture(cpa, c);
		materialPropertyBlock.SetTexture(cpb, c);
		b.SetPropertyBlock(materialPropertyBlock);
	}

	public static void lsz(GameObject a, Renderer b, Texture c, float d)
	{
		// Rebuilt from native code (token 0x06000924, RVA 0x154CC14)
		if (!a || !b || !c)
		{
			return;
		}
		da component = a.GetComponent<da>();
		if (!component)
		{
			component = a.AddComponent<da>();
		}
		component.cpc = b;
		component.cpd = Time.time + d;
		MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
		materialPropertyBlock.SetTexture(cpa, c);
		materialPropertyBlock.SetTexture(cpb, c);
		b.SetPropertyBlock(materialPropertyBlock);
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDestroy()
	{
		// Rebuilt from native code (token 0x06000925, RVA 0x154CE14)
		if (cpc)
		{
			cpc.SetPropertyBlock(null);
		}
	}

	private void hjs()
	{
		// Rebuilt from native code (token 0x06000927, RVA 0x154CEA0)
		if (Time.time >= cpd) {
			Destroy(this);
		}
	}

	private void ctn()
	{
		// Rebuilt from native code (token 0x06000928, RVA 0x154CF18)
		if (Time.time >= cpd) {
			Destroy(this);
		}
	}

	private void nzb()
	{
		// Rebuilt from native code (token 0x06000929, RVA 0x154CF90)
		if (cpc)
		{
			cpc.SetPropertyBlock(null);
		}
	}

	private void iay()
	{
		// Rebuilt from native code (token 0x0600092B, RVA 0x154D0AC)
		if (cpc)
		{
			cpc.SetPropertyBlock(null);
		}
	}

	private void jnt()
	{
		// Rebuilt from native code (token 0x0600092C, RVA 0x154D130)
		if (cpc)
		{
			cpc.SetPropertyBlock(null);
		}
	}

	static da()
	{
		// Rebuilt from native code (token 0x0600092A, RVA 0x154D014)
		da.cpa = Shader.PropertyToID("_MainTex");
		da.cpb = Shader.PropertyToID("_BaseMap");
	}
}
