using System.Collections.Generic;
using OPS.Obfuscator.Attribute;
using UnityEngine;

[RequireComponent(typeof(Camera))]
[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : Has RuntimeInitializeOnLoadMethodAttribute.")]
[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : Has RuntimeInitializeOnLoadMethodAttribute.")]
[ExecuteAlways]
public class ColorGrade : MonoBehaviour
{
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	public class j
	{
		// .ctor rebuilt from native code (token 0x0600007E, RVA 0x1423424): only calls the base constructor
		public Color? bte;

		public float? btf;

		public float? btg;

		public float? bth;

		public float bti;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("Hidden/Gorilla/Color Grade. reference here = shader go in build")]
	public Shader shader;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Range(-3f, 3f)]
	public float exposure;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Range(0f, 2f)]
	public float contrast;

	[Range(0f, 2f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float saturation;

	[ColorUsage(false)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Color tint;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[ColorUsage(false)]
	[Tooltip("color of shadows. white = nothing")]
	public Color shadows;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[ColorUsage(false)]
	[Tooltip("color of bright parts. white = nothing")]
	public Color highlights;

	private static readonly int btj;

	private static readonly int btk;

	private static readonly int btl;

	private static readonly int btm;

	private static readonly int btn;

	private static readonly int bto;

	private static readonly List<j> btp;

	private Material btq;

	private bool btr;

	private void gss()
	{
		// Rebuilt from native code (token 0x06000063, RVA 0x1420838)
		if ((bool)btq)
		{
			DestroyImmediate(btq);
		}
	}

	public static void fp(j a)
	{
		// Rebuilt from native code (token 0x06000064, RVA 0x14208C4)
		if (a == null)
		{
			return;
		}
		btp.Remove(a);
		btp.Add(a);
		Camera main = Camera.main;
		if ((bool)main && !main.GetComponent<ColorGrade>())
		{
			ColorGrade colorGrade = main.gameObject.AddComponent<ColorGrade>();
			colorGrade.shader = Shader.Find("Hidden/Gorilla/Color Grade");
			colorGrade.btr = true;
		}
	}

	private void idg(RenderTexture source, RenderTexture destination)
	{
		// Rebuilt from native code (token 0x06000065, RVA 0x1420AE0)
		if (!shader)
		{
			Graphics.Blit(source, destination);
			return;
		}
		if (!btq)
		{
			btq = new Material(shader)
			{
				hideFlags = (HideFlags)(-16)
			};
		}
		float num = exposure;
		float num2 = contrast;
		float num3 = saturation;
		Color color = tint;
		if (Application.isPlaying)
		{
			foreach (j item in btp)
			{
				color = item.bte ?? color;
				num3 = item.btf ?? num3;
				num2 = item.btg ?? num2;
				num = (item.bth ?? num) + item.bti;
			}
		}
		btq.SetFloat(btj, num);
		btq.SetFloat(btk, num2);
		btq.SetFloat(btl, num3);
		btq.SetColor(btm, color);
		btq.SetColor(btn, shadows);
		btq.SetColor(bto, highlights);
		Graphics.Blit(source, destination, btq);
	}

	public static void img(j a)
	{
		// Rebuilt from native code (token 0x06000066, RVA 0x1420FAC)
		if (a == null)
		{
			return;
		}
		btp.Remove(a);
		btp.Add(a);
		Camera main = Camera.main;
		if ((bool)main && !main.GetComponent<ColorGrade>())
		{
			ColorGrade colorGrade = main.gameObject.AddComponent<ColorGrade>();
			colorGrade.shader = Shader.Find("d3gyS+KXMD1cCMnaka+gKt5JjaKCh7k6ZTg+Ho9rxNs=");
			colorGrade.btr = true;
		}
	}

	public static void glp(j a)
	{
		// Rebuilt from native code (token 0x06000067, RVA 0x14211C8)
		btp.Remove(a);
	}

	public static void rc(j a)
	{
		// Rebuilt from native code (token 0x06000068, RVA 0x1421248)
		if (a == null)
		{
			return;
		}
		btp.Remove(a);
		btp.Add(a);
		Camera main = Camera.main;
		if ((bool)main && !main.GetComponent<ColorGrade>())
		{
			ColorGrade colorGrade = main.gameObject.AddComponent<ColorGrade>();
			colorGrade.shader = Shader.Find("cbVk/zjtuUhbWcZKWmE2ROi3ITv3X9xc4foJ5us1es8=");
			colorGrade.btr = true;
		}
	}

	public static void kzf(j a)
	{
		// Rebuilt from native code (token 0x0600006A, RVA 0x14215B8)
		if (a == null)
		{
			return;
		}
		btp.Remove(a);
		btp.Add(a);
		Camera main = Camera.main;
		if ((bool)main && !main.GetComponent<ColorGrade>())
		{
			ColorGrade colorGrade = main.gameObject.AddComponent<ColorGrade>();
			colorGrade.shader = Shader.Find("8pFMlTagXM+braYodZ2FchQp9tAJ9hLYBx0949NdJd4=");
			colorGrade.btr = true;
		}
	}

	public static void ome(j a)
	{
		// Rebuilt from native code (token 0x0600006B, RVA 0x14217D4)
		btp.Remove(a);
	}

	private void ewn()
	{
		// Rebuilt from native code (token 0x0600006C, RVA 0x1421854)
		shader = Shader.Find("iGR24AudmmCi1LDgX2CFGVr4/mxQdiGZs0xwHiluAhc=");
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Reset()
	{
		// Rebuilt from native code (token 0x0600006D, RVA 0x14218C0)
		shader = Shader.Find("Hidden/Gorilla/Color Grade");
	}

	private void inf(RenderTexture source, RenderTexture destination)
	{
		// Rebuilt from native code (token 0x0600006E, RVA 0x142192C)
		if (!shader)
		{
			Graphics.Blit(source, destination);
			return;
		}
		if (!btq)
		{
			btq = new Material(shader)
			{
				hideFlags = (HideFlags)19
			};
		}
		float num = exposure;
		float num2 = contrast;
		float num3 = saturation;
		Color color = tint;
		if (Application.isPlaying)
		{
			foreach (j item in btp)
			{
				color = item.bte ?? color;
				num3 = item.btf ?? num3;
				num2 = item.btg ?? num2;
				num = (item.bth ?? num) + item.bti;
			}
		}
		btq.SetFloat(btj, num);
		btq.SetFloat(btk, num2);
		btq.SetFloat(btl, num3);
		btq.SetColor(btm, color);
		btq.SetColor(btn, shadows);
		btq.SetColor(bto, highlights);
		Graphics.Blit(source, destination, btq);
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		// Rebuilt from native code (token 0x0600006F, RVA 0x1421DF8)
		if (btr && btp.Count == 0 && Application.isPlaying)
		{
			Destroy(this);
		}
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Has RuntimeInitializeOnLoadMethodAttribute.")]
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void Clear()
	{
		// Rebuilt from native code (token 0x06000070, RVA 0x1421EE0)
		btp.Clear();
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDisable()
	{
		// Rebuilt from native code (token 0x06000072, RVA 0x1421F98)
		if ((bool)btq)
		{
			DestroyImmediate(btq);
		}
	}

	private void how()
	{
		// Rebuilt from native code (token 0x06000073, RVA 0x1422024)
		if ((bool)btq)
		{
			DestroyImmediate(btq);
		}
	}

	// [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]  // decoy: not in the shipped RuntimeInitializeOnLoads.json, so the game never runs it (KI-014)
	private static void isg()
	{
		// Rebuilt from native code (token 0x06000074, RVA 0x14220B0)
		btp.Clear();
	}

	// [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]  // decoy: not in the shipped RuntimeInitializeOnLoads.json, so the game never runs it (KI-014)
	private static void epl()
	{
		// Rebuilt from native code (token 0x06000075, RVA 0x1422148)
		btp.Clear();
	}

	private void gko()
	{
		// Rebuilt from native code (token 0x06000076, RVA 0x14221E0)
		shader = Shader.Find("z+pylKPzg2Ee0blpgRibuG5sOFfJZBFD3Sy/LXs3M9E=");
	}

	private void ebq()
	{
		// Rebuilt from native code (token 0x06000077, RVA 0x142224C)
		shader = Shader.Find("r7IWxGtcsTYzbF2Ec9cLhP8h+39zjRliePs9iMcxVTU=");
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		// Rebuilt from native code (token 0x06000078, RVA 0x14222B8)
		if (!shader)
		{
			Graphics.Blit(source, destination);
			return;
		}
		if (!btq)
		{
			btq = new Material(shader)
			{
				hideFlags = HideFlags.HideAndDontSave
			};
		}
		float num = exposure;
		float num2 = contrast;
		float num3 = saturation;
		Color color = tint;
		if (Application.isPlaying)
		{
			foreach (j item in btp)
			{
				color = item.bte ?? color;
				num3 = item.btf ?? num3;
				num2 = item.btg ?? num2;
				num = (item.bth ?? num) + item.bti;
			}
		}
		btq.SetFloat(btj, num);
		btq.SetFloat(btk, num2);
		btq.SetFloat(btl, num3);
		btq.SetColor(btm, color);
		btq.SetColor(btn, shadows);
		btq.SetColor(bto, highlights);
		Graphics.Blit(source, destination, btq);
	}

	private void ixd(RenderTexture source, RenderTexture destination)
	{
		// Rebuilt from native code (token 0x06000079, RVA 0x1422784)
		if (!shader)
		{
			Graphics.Blit(source, destination);
			return;
		}
		if (!btq)
		{
			btq = new Material(shader)
			{
				hideFlags = (HideFlags)(-2)
			};
		}
		float num = exposure;
		float num2 = contrast;
		float num3 = saturation;
		Color color = tint;
		if (Application.isPlaying)
		{
			foreach (j item in btp)
			{
				color = item.bte ?? color;
				num3 = item.btf ?? num3;
				num2 = item.btg ?? num2;
				num = (item.bth ?? num) + item.bti;
			}
		}
		btq.SetFloat(btj, num);
		btq.SetFloat(btk, num2);
		btq.SetFloat(btl, num3);
		btq.SetColor(btm, color);
		btq.SetColor(btn, shadows);
		btq.SetColor(bto, highlights);
		Graphics.Blit(source, destination, btq);
	}

	private void mnd(RenderTexture source, RenderTexture destination)
	{
		// Rebuilt from native code (token 0x0600007A, RVA 0x1422C50)
		if (!shader)
		{
			Graphics.Blit(source, destination);
			return;
		}
		if (!btq)
		{
			btq = new Material(shader)
			{
				hideFlags = (HideFlags)(-5)
			};
		}
		float num = exposure;
		float num2 = contrast;
		float num3 = saturation;
		Color color = tint;
		if (Application.isPlaying)
		{
			foreach (j item in btp)
			{
				color = item.bte ?? color;
				num3 = item.btf ?? num3;
				num2 = item.btg ?? num2;
				num = (item.bth ?? num) + item.bti;
			}
		}
		btq.SetFloat(btj, num);
		btq.SetFloat(btk, num2);
		btq.SetFloat(btl, num3);
		btq.SetColor(btm, color);
		btq.SetColor(btn, shadows);
		btq.SetColor(bto, highlights);
		Graphics.Blit(source, destination, btq);
	}

	public static void fq(j a)
	{
		// Rebuilt from native code (token 0x0600007B, RVA 0x142311C)
		btp.Remove(a);
	}

	private void xz()
	{
		// Rebuilt from native code (token 0x0600007C, RVA 0x142319C)
		shader = Shader.Find("uZB1EoS3BXoKMaVnMDIz1Ga6Asm/XmrZL7d3M1bl550=");
	}

	public static void ioz(j a)
	{
		// Rebuilt from native code (token 0x0600007D, RVA 0x1423208)
		if (a == null)
		{
			return;
		}
		btp.Remove(a);
		btp.Add(a);
		Camera main = Camera.main;
		if ((bool)main && !main.GetComponent<ColorGrade>())
		{
			ColorGrade colorGrade = main.gameObject.AddComponent<ColorGrade>();
			colorGrade.shader = Shader.Find("3Euh8vCPREcowG/gAwH5NdhKiOMJ/++/9+apWRKt8UQ=");
			colorGrade.btr = true;
		}
	}

	public ColorGrade()
	{
		// Rebuilt from native code (token 0x06000071, RVA 0x1421F78)
		contrast = 1f;
		saturation = 1f;
		tint = new Color(1f, 1f, 1f, 1f);
		shadows = new Color(1f, 1f, 1f, 1f);
		highlights = new Color(1f, 1f, 1f, 1f);
	}

	static ColorGrade()
	{
		// Rebuilt from native code (token 0x06000069, RVA 0x1421464)
		btj = Shader.PropertyToID("_Exposure");
		btk = Shader.PropertyToID("_Contrast");
		btl = Shader.PropertyToID("_Saturation");
		btm = Shader.PropertyToID("_Tint");
		btn = Shader.PropertyToID("_Shadows");
		bto = Shader.PropertyToID("_Highlights");
		btp = new List<j>();
	}
}
