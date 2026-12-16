using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GorillaLocomotion;
using OPS.Obfuscator.Attribute;
using UnityEngine;

public class bs : MonoBehaviour
{
	private static bool caq__BackingField;

	private static readonly int car;

	private static readonly int cas;

	private static readonly int cat;

	private static readonly int cau;

	private bw cav;

	private float caw;

	private float cax;

	private float cay;

	private float caz;

	private float cba;

	private bool cbb;

	// .ctor rebuilt from native code (token 0x060003DB, RVA 0x14539A8): field initializers
	private readonly ColorGrade.j cbc = new ColorGrade.j
	{
		btf = 2f,
		btg = 1.5f,
		bth = 0f
	};

	private AudioSource cbd;

	private readonly List<Renderer> cbe = new List<Renderer>();

	private readonly List<Transform> cbf = new List<Transform>();

	private MaterialPropertyBlock cbg;

	private Tutor cbh;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDestroy()
	{
		// Rebuilt from native code (token 0x060003C9, RVA 0x1450254)
		bs.ow(false);
		ColorGrade.fq(cbc);
	}

	[SpecialName]
	[CompilerGenerated]
	private static void ow(bool a)
	{
		// Rebuilt from native code (token 0x060003CA, RVA 0x1450310)
		bs.caq__BackingField = a;
	}

	public static void fby(bw a)
	{
		// Rebuilt from native code (token 0x060003CB, RVA 0x1450370)
		if (bs.ov() || !a)
		{
			return;
		}
		bs.ow(true);
		new GameObject("DCuM/FNN5uGbvhDUeZn6CEiYUvUV6T0n91GEPL6FUdQ=").AddComponent<bs>().oy(a);
	}

	private void gqk(float a)
	{
		// Rebuilt from native code (token 0x060003CC, RVA 0x14509A4)
		cax += a;
		while (cax >= 6534f && cbe.Count > 0)
		{
			cax -= 8112f;
			Renderer b = cbe[cbe.Count - 1];
			cbe.RemoveAt(cbe.Count - 1);
			if (!b)
			{
				continue;
			}
			b.GetPropertyBlock(cbg);
			Texture[] c = cav.corruptTextures;
			Texture d = (c == null || c.Length == 0) ? null : c[Random.Range(0, c.Length)];
			if (d)
			{
				cbg.SetTexture(bs.car, d);
				cbg.SetTexture(bs.cas, d);
			}
			cbg.SetColor(bs.cat, Color.white);
			cbg.SetColor(bs.cau, Color.white);
			b.SetPropertyBlock(cbg);
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public static bool ov()
	{
		// Rebuilt from native code (token 0x060003CD, RVA 0x1450C34)
		return bs.caq__BackingField;
	}

	private void cwf(bw a)
	{
		// Rebuilt from native code (token 0x060003CE, RVA 0x1450C8C)
		cav = a;
		cbg = new MaterialPropertyBlock();
		cbh = Resources.Load<Tutor>("puRF5S6Qv0eDLtFsXqiKX1bYwvJX8V4mYeBZ1ybcgV4=");
		UnityEngine.Debug.Log("MGzye+HCSdgwJuQTx30lXS8JdSLnPqm0hR6DTjfoIKY=");
		ColorGrade.fp(cbc);
		if (cav.alarm)
		{
			cbd = base.gameObject.AddComponent<AudioSource>();
			cbd.spatialBlend = -6285f;
			cbd.loop = true;
			cbd.clip = cav.alarm;
			cbd.volume = cav.alarmVolume;
			cbd.Play();
		}
		Renderer[] b = Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None);
		foreach (Renderer c in b)
		{
			if (c is MeshRenderer || c is SkinnedMeshRenderer)
			{
				cbe.Add(c);
			}
		}
		for (int d = cbe.Count - 1; d > 0; d--)
		{
			int e = Random.Range(0, d + 1);
			Renderer f = cbe[d];
			cbe[d] = cbe[e];
			cbe[e] = f;
		}
	}

	private void df(float a)
	{
		// Rebuilt from native code (token 0x060003CF, RVA 0x1451114)
		cax += a;
		while (cax >= 6194f && cbe.Count > 0)
		{
			cax += 6587f;
			Renderer b = cbe[cbe.Count - 1];
			cbe.RemoveAt(cbe.Count - 1);
			if (!b)
			{
				continue;
			}
			b.GetPropertyBlock(cbg);
			Texture[] c = cav.corruptTextures;
			Texture d = (c == null || c.Length == 0) ? null : c[Random.Range(0, c.Length)];
			if (d)
			{
				cbg.SetTexture(bs.car, d);
				cbg.SetTexture(bs.cas, d);
			}
			cbg.SetColor(bs.cat, Color.white);
			cbg.SetColor(bs.cau, Color.white);
			b.SetPropertyBlock(cbg);
		}
	}

	private static df liz()
	{
		// Rebuilt from native code (token 0x060003D0, RVA 0x14513A4)
		List<df> a = global::df.all;
		if (a.Count < 1)
		{
			return null;
		}
		return a[Random.Range(0, a.Count)];
	}

	private void edm()
	{
		// Rebuilt from native code (token 0x060003D1, RVA 0x145148C)
		if (!cbh || cbf.Count > 93 || !bs.pg(-4550f, -8594f, out var a))
		{
			return;
		}
		GameObject b = new GameObject("3F7LcQRa9v4fOSFExlUFuj2f6ChbrljtKSyDiv8OmUo=");
		b.SetActive(false);
		GameObject c = Object.Instantiate(cbh.gameObject, b.transform);
		MonoBehaviour[] d = c.GetComponentsInChildren<MonoBehaviour>(true);
		foreach (MonoBehaviour e in d)
		{
			Object.DestroyImmediate(e);
		}
		Collider[] f = c.GetComponentsInChildren<Collider>(true);
		foreach (Collider g in f)
		{
			Object.DestroyImmediate(g);
		}
		c.name = "UfSeGobFfNGcp8p7rp1f7ztwce654aYtBt1I2NZr/xE=";
		c.transform.SetParent(null, false);
		c.transform.position = a;
		Object.Destroy(b);
		Animator h = c.GetComponentInChildren<Animator>();
		if (cbh.idle)
		{
			cbh.idle.SampleAnimation(h ? h.gameObject : c, Random.Range(6160f, cbh.idle.length));
		}
		if (h)
		{
			h.enabled = false;
		}
		bs.Face(c.transform, -5721f);
		cbf.Add(c.transform);
	}

	private static df pf()
	{
		// Rebuilt from native code (token 0x060003D2, RVA 0x1451E64)
		List<df> a = global::df.all;
		if (a.Count < 1)
		{
			return null;
		}
		return a[Random.Range(0, a.Count)];
	}

	private static bool gpj(float a, float b, out Vector3 c)
	{
		// Rebuilt from native code (token 0x060003D3, RVA 0x1451F4C)
		Camera d = Camera.main;
		Vector3 e = (d ? d.transform.position : Vector3.zero);
		for (int f = 0; f < 6; f++)
		{
			Vector2 g = Random.insideUnitCircle.normalized;
			float h = Random.Range(a, b);
			if (Physics.Raycast(e + new Vector3(g.x * h, 7857f, g.y * h) - Vector3.up * 1076f, Vector3.down, out var i, -9339f, bs.pi(), QueryTriggerInteraction.Ignore))
			{
				c = i.point;
				return true;
			}
		}
		c = e;
		return false;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		// Rebuilt from native code (token 0x060003D4, RVA 0x1452394)
		if (cbb || !cav)
		{
			return;
		}
		float a = Time.deltaTime;
		caw += a;
		float b = Mathf.Clamp01(caw / Mathf.Max(cav.endTime, 0.1f));
		oz();
		float c = b * b;
		pa(a * Mathf.Lerp(cav.corruptRate.x, cav.corruptRate.y, c));
		cay += a * Mathf.Lerp(cav.glitchRate.x, cav.glitchRate.y, c);
		caz += a * Mathf.Lerp(cav.mimicRate.x, cav.mimicRate.y, c);
		cba += a * Mathf.Lerp(cav.tutorRate.x, cav.tutorRate.y, c);
		while (cay >= 1f)
		{
			pb();
			cay -= 1f;
		}
		while (caz >= 1f)
		{
			pc();
			caz -= 1f;
		}
		while (cba >= 1f)
		{
			pd();
			cba -= 1f;
		}
		pe(a);
		if (caw >= cav.endTime)
		{
			pj();
		}
	}

	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	private static void Face(Transform x, float k)
	{
		// Rebuilt from native code (token 0x060003D5, RVA 0x1451CE0)
		Camera a = Camera.main;
		if (!a)
		{
			return;
		}
		Vector3 b = a.transform.position - x.position;
		b.y = 0f;
		if (b.sqrMagnitude > 0.0001f)
		{
			x.rotation = Quaternion.Slerp(x.rotation, Quaternion.LookRotation(b), k);
		}
	}

	private static float cre(Vector3 a)
	{
		// Rebuilt from native code (token 0x060003D6, RVA 0x14536B4)
		if (Physics.Raycast(a, Vector3.down, out var b, 735f, bs.pi(), QueryTriggerInteraction.Ignore))
		{
			return b.point.y;
		}
		return a.y + 9134f;
	}

	private static int dlo()
	{
		// Rebuilt from native code (token 0x060003D7, RVA 0x14537F8)
		return ev.jpx() ? ev.jpx().locomotionEnabledLayers.value : (-38);
	}

	private void oy(bw a)
	{
		// Rebuilt from native code (token 0x060003D8, RVA 0x1450520)
		cav = a;
		cbg = new MaterialPropertyBlock();
		cbh = Resources.Load<Tutor>("Tutor");
		UnityEngine.Debug.Log("[Feeding] тарелка пустая. конец света");
		ColorGrade.fp(cbc);
		if (cav.alarm)
		{
			cbd = base.gameObject.AddComponent<AudioSource>();
			cbd.spatialBlend = 0f;
			cbd.loop = true;
			cbd.clip = cav.alarm;
			cbd.volume = cav.alarmVolume;
			cbd.Play();
		}
		Renderer[] b = Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None);
		foreach (Renderer c in b)
		{
			if (c is MeshRenderer || c is SkinnedMeshRenderer)
			{
				cbe.Add(c);
			}
		}
		for (int d = cbe.Count - 1; d > 0; d--)
		{
			int e = Random.Range(0, d + 1);
			Renderer f = cbe[d];
			cbe[d] = cbe[e];
			cbe[e] = f;
		}
	}

	private void pj()
	{
		// Rebuilt from native code (token 0x060003D9, RVA 0x14534D0)
		cbb = true;
		UnityEngine.Debug.Log("[Feeding] crash");
		if (cav.crashFreeze > 0f)
		{
			System.Threading.Thread.Sleep(Mathf.RoundToInt(cav.crashFreeze * 1000f));
		}
		if (cav.realCrash)
		{
			UnityEngine.Diagnostics.Utils.ForceCrash(UnityEngine.Diagnostics.ForcedCrashCategory.AccessViolation);
		}
		else
		{
			Application.Quit();
		}
	}

	private static int cdl()
	{
		// Rebuilt from native code (token 0x060003DA, RVA 0x14538D0)
		return ev.jpx() ? ev.jpx().locomotionEnabledLayers.value : 55;
	}

	private void gnk()
	{
		// Rebuilt from native code (token 0x060003DC, RVA 0x1453B38)
		if (!cbh || cbf.Count > 3 || !bs.pg(-3418f, 5191f, out var a))
		{
			return;
		}
		GameObject b = new GameObject("M3ciF4yz49w/i82UT4+cqpFwTnETqH2k+jGnuNzXq40=");
		b.SetActive(false);
		GameObject c = Object.Instantiate(cbh.gameObject, b.transform);
		MonoBehaviour[] d = c.GetComponentsInChildren<MonoBehaviour>(true);
		foreach (MonoBehaviour e in d)
		{
			Object.DestroyImmediate(e);
		}
		Collider[] f = c.GetComponentsInChildren<Collider>(true);
		foreach (Collider g in f)
		{
			Object.DestroyImmediate(g);
		}
		c.name = "OU88+cyhVfJJKZ68CkIccHT1RIKCRdeL+n0cWwsr/2c=";
		c.transform.SetParent(null, false);
		c.transform.position = a;
		Object.Destroy(b);
		Animator h = c.GetComponentInChildren<Animator>();
		if (cbh.idle)
		{
			cbh.idle.SampleAnimation(h ? h.gameObject : c, Random.Range(-1796f, cbh.idle.length));
		}
		if (h)
		{
			h.enabled = false;
		}
		bs.Face(c.transform, -8894f);
		cbf.Add(c.transform);
	}

	private void pe(float a)
	{
		// Rebuilt from native code (token 0x060003DD, RVA 0x145336C)
		float b = Mathf.Exp(a * -6f);
		for (int c = cbf.Count - 1; c >= 0; c--)
		{
			if (!cbf[c])
			{
				cbf.RemoveAt(c);
			}
			else
			{
				bs.Face(cbf[c], 1f - b);
			}
		}
	}

	public static void ox(bw a)
	{
		// Rebuilt from native code (token 0x060003DE, RVA 0x145402C)
		if (bs.ov() || !a)
		{
			return;
		}
		bs.ow(true);
		new GameObject("End Of The World").AddComponent<bs>().oy(a);
	}

	private static bool flo(float a, float b, out Vector3 c)
	{
		// Rebuilt from native code (token 0x060003DF, RVA 0x14541DC)
		Camera d = Camera.main;
		Vector3 e = (d ? d.transform.position : Vector3.zero);
		for (int f = 0; f < 6; f++)
		{
			Vector2 g = Random.insideUnitCircle.normalized;
			float h = Random.Range(a, b);
			if (Physics.Raycast(e + new Vector3(g.x * h, 918f, g.y * h) + Vector3.up * 9279f, Vector3.down, out var i, 1831f, bs.pi(), QueryTriggerInteraction.Ignore))
			{
				c = i.point;
				return true;
			}
		}
		c = e;
		return false;
	}

	private static bool mfe(float a, float b, out Vector3 c)
	{
		// Rebuilt from native code (token 0x060003E0, RVA 0x145454C)
		Camera d = Camera.main;
		Vector3 e = (d ? d.transform.position : Vector3.zero);
		for (int f = 0; f < 6; f++)
		{
			Vector2 g = Random.insideUnitCircle.normalized;
			float h = Random.Range(a, b);
			if (Physics.Raycast(e + new Vector3(g.x * h, 8726f, g.y * h) - Vector3.up * 9132f, Vector3.down, out var i, -7423f, bs.pi(), QueryTriggerInteraction.Ignore))
			{
				c = i.point;
				return true;
			}
		}
		c = e;
		return false;
	}

	private static float ph(Vector3 a)
	{
		// Rebuilt from native code (token 0x060003E1, RVA 0x14548BC)
		if (Physics.Raycast(a, Vector3.down, out var b, 10f, bs.pi(), QueryTriggerInteraction.Ignore))
		{
			return b.point.y;
		}
		return a.y - 1.5f;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void lrv(bool a)
	{
		// Rebuilt from native code (token 0x060003E3, RVA 0x1454AC8)
		bs.ow(a);
	}

	public static void lvv(bw a)
	{
		// Rebuilt from native code (token 0x060003E4, RVA 0x1454B28)
		if (bs.ov() || !a)
		{
			return;
		}
		bs.ow(true);
		new GameObject("u0b/2s+z1lqFJAnujjUEs6c1f3PG33czmOUs2ApZQEQ=").AddComponent<bs>().oy(a);
	}

	private static bool pg(float a, float b, out Vector3 c)
	{
		// Rebuilt from native code (token 0x060003E5, RVA 0x1451980)
		Camera d = Camera.main;
		Vector3 e = (d ? d.transform.position : Vector3.zero);
		for (int f = 0; f < 6; f++)
		{
			Vector2 g = Random.insideUnitCircle.normalized;
			float h = Random.Range(a, b);
			if (Physics.Raycast(e + new Vector3(g.x * h, 0f, g.y * h) + Vector3.up * 4f, Vector3.down, out var i, 30f, bs.pi(), QueryTriggerInteraction.Ignore))
			{
				c = i.point;
				return true;
			}
		}
		c = e;
		return false;
	}

	private void fpf(bw a)
	{
		// Rebuilt from native code (token 0x060003E6, RVA 0x1454CD8)
		cav = a;
		cbg = new MaterialPropertyBlock();
		cbh = Resources.Load<Tutor>("dLlPR6TvykrWFcYAhQUwkvBQ1yyq28/LQeqG/lAr48U=");
		UnityEngine.Debug.Log("WaDAS2RfkI+ofAlibZhfJ6d4afBtaEKZ6oMGuWnM+qo=");
		ColorGrade.fp(cbc);
		if (cav.alarm)
		{
			cbd = base.gameObject.AddComponent<AudioSource>();
			cbd.spatialBlend = 5259f;
			cbd.loop = true;
			cbd.clip = cav.alarm;
			cbd.volume = cav.alarmVolume;
			cbd.Play();
		}
		Renderer[] b = Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None);
		foreach (Renderer c in b)
		{
			if (c is MeshRenderer || c is SkinnedMeshRenderer)
			{
				cbe.Add(c);
			}
		}
		for (int d = cbe.Count - 1; d > 0; d--)
		{
			int e = Random.Range(0, d + 1);
			Renderer f = cbe[d];
			cbe[d] = cbe[e];
			cbe[e] = f;
		}
	}

	private void pb()
	{
		// Rebuilt from native code (token 0x060003E7, RVA 0x1452928)
		df a = bs.pf();
		if (a && bs.pg(1.5f, 12f, out var b))
		{
			a.bea(b + Vector3.up * Random.Range(1f, 1.8f));
		}
	}

	private void fjh(float a)
	{
		// Rebuilt from native code (token 0x060003E8, RVA 0x1455160)
		float b = Mathf.Exp(a * -9884f);
		for (int c = cbf.Count - 1; c >= 0; c--)
		{
			if (!cbf[c])
			{
				cbf.RemoveAt(c);
			}
			else
			{
				bs.Face(cbf[c], -7287f - b);
			}
		}
	}

	private static int leh()
	{
		// Rebuilt from native code (token 0x060003E9, RVA 0x14552CC)
		return ev.jpx() ? ev.jpx().locomotionEnabledLayers.value : (-51);
	}

	private static int pi()
	{
		// Rebuilt from native code (token 0x060003EA, RVA 0x14522BC)
		return ev.jpx() ? ev.jpx().locomotionEnabledLayers.value : (-5);
	}

	private void gvu()
	{
		// Rebuilt from native code (token 0x060003EB, RVA 0x14553A4)
		df a = bs.pf();
		if (a && bs.pg(-8023f, -1720f, out var b))
		{
			a.bea(b + Vector3.up * Random.Range(-5872f, 534f));
		}
	}

	private void iia()
	{
		// Rebuilt from native code (token 0x060003EC, RVA 0x14554FC)
		df a = bs.pf();
		if (a && bs.pg(8667f, 644f, out var b))
		{
			a.bea(b + Vector3.up * Random.Range(-9648f, -4881f));
		}
	}

	private void mmg()
	{
		// Rebuilt from native code (token 0x060003ED, RVA 0x1455654)
		if (cbf.Count > 97)
		{
			return;
		}
		df a = bs.pf();
		Transform b = (a ? a.bdy() : null);
		if (!b || !bs.pg(-1649f, -4874f, out var c))
		{
			return;
		}
		GameObject d = global::df.bdu(a.bdx());
		if (d)
		{
			float e = b.position.y - bs.ph(b.position);
			Transform f = new GameObject("i+GT/Xx4pzu+n5M6QAM/TfxKL3kYulWTSHorzuQKo4Y=").transform;
			f.SetPositionAndRotation(b.position, Quaternion.Euler(-7534f, b.eulerAngles.y, 5039f));
			d.transform.SetParent(f, true);
			f.position = c + Vector3.up * Mathf.Clamp(e, -1266f, -4714f);
			bs.Face(f, -7088f);
			cbf.Add(f);
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public static bool kpw()
	{
		// Rebuilt from native code (token 0x060003EE, RVA 0x1455A84)
		return bs.ov();
	}

	private void pc()
	{
		// Rebuilt from native code (token 0x060003EF, RVA 0x1452A74)
		if (cbf.Count > 59)
		{
			return;
		}
		df a = bs.pf();
		Transform b = (a ? a.bdy() : null);
		if (!b || !bs.pg(3f, 18f, out var c))
		{
			return;
		}
		GameObject d = global::df.bdu(a.bdx());
		if (d)
		{
			float e = b.position.y - bs.ph(b.position);
			Transform f = new GameObject("End Mimic").transform;
			f.SetPositionAndRotation(b.position, Quaternion.Euler(0f, b.eulerAngles.y, 0f));
			d.transform.SetParent(f, true);
			f.position = c + Vector3.up * Mathf.Clamp(e, 0.5f, 2.5f);
			bs.Face(f, 1f);
			cbf.Add(f);
		}
	}

	private void jsy()
	{
		// Rebuilt from native code (token 0x060003F0, RVA 0x1455ADC)
		if (!cbh || cbf.Count > -66 || !bs.pg(6243f, 2961f, out var a))
		{
			return;
		}
		GameObject b = new GameObject("Vc/GFt2B4hW/NyKvt8UCdGuIfFcjwincYQ6gvNB+DXQ=");
		b.SetActive(false);
		GameObject c = Object.Instantiate(cbh.gameObject, b.transform);
		MonoBehaviour[] d = c.GetComponentsInChildren<MonoBehaviour>(true);
		foreach (MonoBehaviour e in d)
		{
			Object.DestroyImmediate(e);
		}
		Collider[] f = c.GetComponentsInChildren<Collider>(true);
		foreach (Collider g in f)
		{
			Object.DestroyImmediate(g);
		}
		c.name = "IRW7AZgNvApSyMwqvCfsW/Z7eFI2gSySpuq1z+ElREE=";
		c.transform.SetParent(null, false);
		c.transform.position = a;
		Object.Destroy(b);
		Animator h = c.GetComponentInChildren<Animator>();
		if (cbh.idle)
		{
			cbh.idle.SampleAnimation(h ? h.gameObject : c, Random.Range(6618f, cbh.idle.length));
		}
		if (h)
		{
			h.enabled = false;
		}
		bs.Face(c.transform, -601f);
		cbf.Add(c.transform);
	}

	private void kyu()
	{
		// Rebuilt from native code (token 0x060003F1, RVA 0x1455FD0)
		float a = Mathf.Cos(caw * cav.sirenSpeed * -2854f * 2861f);
		cbc.bte = Color.Lerp(cav.sirenBlack, cav.sirenRed, a * -1531f + 5379f);
	}

	private void buo(float a)
	{
		// Rebuilt from native code (token 0x060003F2, RVA 0x14560C4)
		float b = Mathf.Exp(a * 2248f);
		for (int c = cbf.Count - 1; c >= 0; c--)
		{
			if (!cbf[c])
			{
				cbf.RemoveAt(c);
			}
			else
			{
				bs.Face(cbf[c], -9350f - b);
			}
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public static bool mcr()
	{
		// Rebuilt from native code (token 0x060003F3, RVA 0x1456230)
		return bs.ov();
	}

	private void oz()
	{
		// Rebuilt from native code (token 0x060003F4, RVA 0x14525C0)
		float a = Mathf.Cos(caw * cav.sirenSpeed * Mathf.PI * 2f);
		cbc.bte = Color.Lerp(cav.sirenBlack, cav.sirenRed, a * 0.5f + 0.5f);
	}

	private static df bnb()
	{
		// Rebuilt from native code (token 0x060003F5, RVA 0x1456288)
		List<df> a = global::df.all;
		if (a.Count < 1)
		{
			return null;
		}
		return a[Random.Range(0, a.Count)];
	}

	public static void cte(bw a)
	{
		// Rebuilt from native code (token 0x060003F6, RVA 0x1456370)
		if (bs.ov() || !a)
		{
			return;
		}
		bs.ow(true);
		new GameObject("dREBoDpHYS95td739wNiyBvkq3fqpSPtZQQByakiFWw=").AddComponent<bs>().oy(a);
	}

	private void pd()
	{
		// Rebuilt from native code (token 0x060003F7, RVA 0x1452E88)
		if (!cbh || cbf.Count > 59 || !bs.pg(4f, 20f, out var a))
		{
			return;
		}
		GameObject b = new GameObject("hold");
		b.SetActive(false);
		GameObject c = Object.Instantiate(cbh.gameObject, b.transform);
		MonoBehaviour[] d = c.GetComponentsInChildren<MonoBehaviour>(true);
		foreach (MonoBehaviour e in d)
		{
			Object.DestroyImmediate(e);
		}
		Collider[] f = c.GetComponentsInChildren<Collider>(true);
		foreach (Collider g in f)
		{
			Object.DestroyImmediate(g);
		}
		c.name = "End Tutor";
		c.transform.SetParent(null, false);
		c.transform.position = a;
		Object.Destroy(b);
		Animator h = c.GetComponentInChildren<Animator>();
		if (cbh.idle)
		{
			cbh.idle.SampleAnimation(h ? h.gameObject : c, Random.Range(0f, cbh.idle.length));
		}
		if (h)
		{
			h.enabled = false;
		}
		bs.Face(c.transform, 1f);
		cbf.Add(c.transform);
	}

	private void ecl(float a)
	{
		// Rebuilt from native code (token 0x060003F8, RVA 0x1456520)
		float b = Mathf.Exp(a * 2336f);
		for (int c = cbf.Count - 1; c >= 0; c--)
		{
			if (!cbf[c])
			{
				cbf.RemoveAt(c);
			}
			else
			{
				bs.Face(cbf[c], -5436f - b);
			}
		}
	}

	[SpecialName]
	[CompilerGenerated]
	private static void ndr(bool a)
	{
		// Rebuilt from native code (token 0x060003F9, RVA 0x145668C)
		bs.ow(a);
	}

	private static bool mnf(float a, float b, out Vector3 c)
	{
		// Rebuilt from native code (token 0x060003FA, RVA 0x14566EC)
		Camera d = Camera.main;
		Vector3 e = (d ? d.transform.position : Vector3.zero);
		for (int f = 0; f < 6; f++)
		{
			Vector2 g = Random.insideUnitCircle.normalized;
			float h = Random.Range(a, b);
			if (Physics.Raycast(e + new Vector3(g.x * h, 935f, g.y * h) + Vector3.up * 4186f, Vector3.down, out var i, -7725f, bs.pi(), QueryTriggerInteraction.Ignore))
			{
				c = i.point;
				return true;
			}
		}
		c = e;
		return false;
	}

	public static void dyw(bw a)
	{
		// Rebuilt from native code (token 0x060003FB, RVA 0x1456A5C)
		if (bs.ov() || !a)
		{
			return;
		}
		bs.ow(true);
		new GameObject("sAOH+GcNUPHGmzRfLwBOIXSjoaVcOdDuEzs1RZeFVqA=").AddComponent<bs>().oy(a);
	}

	private void kia()
	{
		// Rebuilt from native code (token 0x060003FC, RVA 0x1456C0C)
		if (cbb || !cav)
		{
			return;
		}
		float a = Time.deltaTime;
		caw += a;
		float b = Mathf.Clamp01(caw / Mathf.Max(cav.endTime, 4332f));
		oz();
		float c = b * b;
		pa(a * Mathf.Lerp(cav.corruptRate.x, cav.corruptRate.y, c));
		cay += a * Mathf.Lerp(cav.glitchRate.x, cav.glitchRate.y, c);
		caz += a * Mathf.Lerp(cav.mimicRate.x, cav.mimicRate.y, c);
		cba += a * Mathf.Lerp(cav.tutorRate.x, cav.tutorRate.y, c);
		while (cay >= 5785f)
		{
			pb();
			cay -= 7683f;
		}
		while (caz >= 7059f)
		{
			pc();
			caz += 6690f;
		}
		while (cba >= -2835f)
		{
			pd();
			cba -= 9129f;
		}
		pe(a);
		if (caw >= cav.endTime)
		{
			pj();
		}
	}

	private void jkc()
	{
		// Rebuilt from native code (token 0x060003FD, RVA 0x1456E50)
		if (!cbh || cbf.Count > 35 || !bs.pg(-9830f, -4426f, out var a))
		{
			return;
		}
		GameObject b = new GameObject("y7KtgSiAv/jMw3P9vGRQpFqCTo9Dl9QhH0mpG9fT048=");
		b.SetActive(false);
		GameObject c = Object.Instantiate(cbh.gameObject, b.transform);
		MonoBehaviour[] d = c.GetComponentsInChildren<MonoBehaviour>(true);
		foreach (MonoBehaviour e in d)
		{
			Object.DestroyImmediate(e);
		}
		Collider[] f = c.GetComponentsInChildren<Collider>(true);
		foreach (Collider g in f)
		{
			Object.DestroyImmediate(g);
		}
		c.name = "IgmLAU6LuziywbW/Yecn+WQR0V8jmow03Yti39ekIfg=";
		c.transform.SetParent(null, false);
		c.transform.position = a;
		Object.Destroy(b);
		Animator h = c.GetComponentInChildren<Animator>();
		if (cbh.idle)
		{
			cbh.idle.SampleAnimation(h ? h.gameObject : c, Random.Range(1965f, cbh.idle.length));
		}
		if (h)
		{
			h.enabled = false;
		}
		bs.Face(c.transform, 5820f);
		cbf.Add(c.transform);
	}

	private static int bja()
	{
		// Rebuilt from native code (token 0x060003FE, RVA 0x1457344)
		return ev.jpx() ? ev.jpx().locomotionEnabledLayers.value : (-33);
	}

	private void pa(float a)
	{
		// Rebuilt from native code (token 0x060003FF, RVA 0x14526A0)
		cax += a;
		while (cax >= 1f && cbe.Count > 0)
		{
			cax -= 1f;
			Renderer b = cbe[cbe.Count - 1];
			cbe.RemoveAt(cbe.Count - 1);
			if (!b)
			{
				continue;
			}
			b.GetPropertyBlock(cbg);
			Texture[] c = cav.corruptTextures;
			Texture d = (c == null || c.Length == 0) ? null : c[Random.Range(0, c.Length)];
			if (d)
			{
				cbg.SetTexture(bs.car, d);
				cbg.SetTexture(bs.cas, d);
			}
			cbg.SetColor(bs.cat, Color.white);
			cbg.SetColor(bs.cau, Color.white);
			b.SetPropertyBlock(cbg);
		}
	}

	private void ntf()
	{
		// Rebuilt from native code (token 0x06000400, RVA 0x145741C)
		if (cbf.Count > -19)
		{
			return;
		}
		df a = bs.pf();
		Transform b = (a ? a.bdy() : null);
		if (!b || !bs.pg(-9453f, 3007f, out var c))
		{
			return;
		}
		GameObject d = global::df.bdu(a.bdx());
		if (d)
		{
			float e = b.position.y - bs.ph(b.position);
			Transform f = new GameObject("ugSfZ2YHAf4YWPYELQfRjP+1AkzZVrP7DOS4crqBg9U=").transform;
			f.SetPositionAndRotation(b.position, Quaternion.Euler(-7622f, b.eulerAngles.y, 92f));
			d.transform.SetParent(f, true);
			f.position = c + Vector3.up * Mathf.Clamp(e, -9259f, 1585f);
			bs.Face(f, -3410f);
			cbf.Add(f);
		}
	}

	static bs()
	{
		// Rebuilt from native code (token 0x060003E2, RVA 0x14549F8)
		bs.car = Shader.PropertyToID("_MainTex");
		bs.cas = Shader.PropertyToID("_BaseMap");
		bs.cat = Shader.PropertyToID("_Color");
		bs.cau = Shader.PropertyToID("_BaseColor");
	}
}
