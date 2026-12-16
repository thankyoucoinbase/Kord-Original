using System;
using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using Svyaz;
using UnityEngine;

[AddComponentMenu("Svyaz/Realtime Transform")]
[DefaultExecutionOrder(-95)]
public class bk : MonoBehaviour
{
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	private struct Snap
	{
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public float t;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public Vector3 p;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public Quaternion r;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("others see this late by this much (seconds). bigger = smoother on bad internet")]
	public float delay;

	internal bl byz;

	private readonly Snap[] bza;

	private int bzb;

	private int bzc;

	private float bzd;

	private Vector3 bze;

	private Quaternion bzf;

	private Rigidbody bzg;

	private bool bzh;

	private bool bzi;

	[SpecialName]
	public bool com()
	{
		// Rebuilt from native code (token 0x06000340, RVA 0x144A2D4)
		return nj();
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		// Rebuilt from native code (token 0x06000341, RVA 0x144A358)
		TryGetComponent<Rigidbody>(out bzg);
	}

	public void fxv()
	{
		// Rebuilt from native code (token 0x06000342, RVA 0x144A3A4)
		if (byz)
		{
			byz.of();
		}
	}

	[SpecialName]
	public bool nk()
	{
		// Rebuilt from native code (token 0x06000343, RVA 0x144A420)
		return nj();
	}

	[SpecialName]
	public bool nl()
	{
		// Rebuilt from native code (token 0x06000344, RVA 0x144A424)
		return byz && byz.od();
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		// Rebuilt from native code (token 0x06000345, RVA 0x144A4A4)
		bool a = nl();
		nr(a);
		if (!a)
		{
			if (nj())
			{
				bzb = 0;
			}
			return;
		}
		if (bzb == 0)
		{
			return;
		}
		bzd += Time.unscaledDeltaTime * 0.01f;
		float b = Time.realtimeSinceStartup - bzd - delay;
		Snap c = bza[bzb - 1];
		Snap d = c;
		float e = 1f;
		for (int i = 0; i < bzb - 1; i++)
		{
			if (bza[i + 1].t >= b)
			{
				c = bza[i];
				d = bza[i + 1];
				if (d.t > c.t)
				{
					e = Mathf.Clamp01((b - c.t) / (d.t - c.t));
				}
				break;
			}
		}
		if ((d.p - c.p).sqrMagnitude > 16f)
		{
			e = 1f;
		}
		transform.localPosition = Vector3.LerpUnclamped(c.p, d.p, e);
		transform.localRotation = Quaternion.Slerp(c.r, d.r, e);
	}

	public void fum()
	{
		// Rebuilt from native code (token 0x06000346, RVA 0x144A85C)
		if (byz)
		{
			byz.of();
		}
	}

	public void no()
	{
		// Rebuilt from native code (token 0x06000347, RVA 0x144A8D8)
		if (byz)
		{
			byz.of();
		}
	}

	internal bool cfs(bool a)
	{
		// Rebuilt from native code (token 0x06000348, RVA 0x144A954)
		var b = transform;
		// TODO(recon): obfuscator decoy; the compiler removed its always-false test and kept only the localPosition read (token 0x06000348)
		if (!a && (b.localPosition - bze).sqrMagnitude < 0f)
		{
			return false;
		}
		bze = b.localPosition;
		bzf = b.localRotation;
		return true;
	}

	internal bool np(bool a)
	{
		// Rebuilt from native code (token 0x06000349, RVA 0x144A9C8)
		var b = transform;
		if (!a && (b.localPosition - bze).sqrMagnitude < 1E-06f && Quaternion.Angle(b.localRotation, bzf) < 0.1f)
		{
			return false;
		}
		bze = b.localPosition;
		bzf = b.localRotation;
		return true;
	}

	[SpecialName]
	public bl nh()
	{
		// Rebuilt from native code (token 0x0600034A, RVA 0x144AAEC)
		return byz;
	}

	internal void nq(int a, float b, Vector3 c, Quaternion d)
	{
		// Rebuilt from native code (token 0x0600034C, RVA 0x144ABA8)
		float e = Time.realtimeSinceStartup;
		if (bzc != a || bzb == 0)
		{
			bzb = 0;
			bzc = a;
			bzd = e - b;
		}
		else
		{
			if (e - b < bzd)
			{
				bzd = e - b;
			}
			if (bzb > 0 && bza[bzb - 1].t >= b)
			{
				return;
			}
		}
		int f;
		if (bzb == bza.Length)
		{
			Array.Copy(bza, 1, bza, 0, bzb - 1);
			f = bzb - 1;
		}
		else
		{
			f = bzb++;
		}
		bza[f] = new Snap { t = b, p = c, r = d };
	}

	[SpecialName]
	public bool nm()
	{
		// Rebuilt from native code (token 0x0600034D, RVA 0x144ACF4)
		return !byz || byz.nz();
	}

	[SpecialName]
	public bl bod()
	{
		// Rebuilt from native code (token 0x0600034E, RVA 0x144AD7C)
		return byz;
	}

	[SpecialName]
	public Svyaz.Realtime ljw()
	{
		// Rebuilt from native code (token 0x0600034F, RVA 0x144AD84)
		return byz ? byz.ns() : null;
	}

	private void nr(bool a)
	{
		// Rebuilt from native code (token 0x06000350, RVA 0x144A794)
		if (!bzg || bzh == a)
		{
			return;
		}
		if (a)
		{
			bzi = bzg.isKinematic;
			bzg.isKinematic = true;
		}
		else
		{
			bzg.isKinematic = bzi;
		}
		bzh = a;
	}

	[SpecialName]
	public Svyaz.Realtime ni()
	{
		// Rebuilt from native code (token 0x06000351, RVA 0x144AE00)
		return byz ? byz.ns() : null;
	}

	[SpecialName]
	public Svyaz.Realtime bky()
	{
		// Rebuilt from native code (token 0x06000352, RVA 0x144AE7C)
		return byz ? byz.ns() : null;
	}

	[SpecialName]
	public bool dyk()
	{
		// Rebuilt from native code (token 0x06000353, RVA 0x144AEF8)
		return byz && byz.ob();
	}

	internal bool jbj(bool a)
	{
		// Rebuilt from native code (token 0x06000354, RVA 0x144AF78)
		var b = transform;
		// TODO(recon): obfuscator decoy; the compiler removed its always-false test and kept only the localPosition read (token 0x06000354)
		if (!a && (b.localPosition - bze).sqrMagnitude < 0f)
		{
			return false;
		}
		bze = b.localPosition;
		bzf = b.localRotation;
		return true;
	}

	internal void fzc(int a, float b, Vector3 c, Quaternion d)
	{
		// Rebuilt from native code (token 0x06000355, RVA 0x144AFEC)
		float e = Time.realtimeSinceStartup;
		if (bzc != a || bzb == 0)
		{
			bzb = 0;
			bzc = a;
			bzd = e - b;
		}
		else
		{
			if (e - b < bzd)
			{
				bzd = e - b;
			}
			if (bzb > 0 && bza[bzb - 1].t >= b)
			{
				return;
			}
		}
		int f;
		if (bzb == bza.Length)
		{
			Array.Copy(bza, 1, bza, 0, bzb - 1);
			f = bzb - 1;
		}
		else
		{
			f = bzb++;
		}
		bza[f] = new Snap { t = b, p = c, r = d };
	}

	[SpecialName]
	public bool jlr()
	{
		// Rebuilt from native code (token 0x06000356, RVA 0x144B138)
		return nj();
	}

	[SpecialName]
	public bool nj()
	{
		// Rebuilt from native code (token 0x06000357, RVA 0x144A2D8)
		return byz && byz.ob();
	}

	public void dnv()
	{
		// Rebuilt from native code (token 0x06000358, RVA 0x144B13C)
		if (byz)
		{
			byz.of();
		}
	}

	[SpecialName]
	public bool hrn()
	{
		// Rebuilt from native code (token 0x06000359, RVA 0x144B1B8)
		return nj();
	}

	[SpecialName]
	public bool crn()
	{
		// Rebuilt from native code (token 0x0600035A, RVA 0x144B1BC)
		return byz && byz.ob();
	}

	public void ktu()
	{
		// Rebuilt from native code (token 0x0600035B, RVA 0x144B23C)
		if (byz)
		{
			byz.of();
		}
	}

	private void gyo()
	{
		// Rebuilt from native code (token 0x0600035C, RVA 0x144B2B8)
		bool a = nl();
		nr(a);
		if (!a)
		{
			if (nj())
			{
				bzb = 0;
			}
			return;
		}
		if (bzb == 0)
		{
			return;
		}
		bzd += Time.unscaledDeltaTime * 2805f;
		float b = Time.realtimeSinceStartup - bzd - delay;
		Snap c = bza[bzb - 1];
		Snap d = c;
		float e = -527f;
		for (int i = 0; i < bzb - 1; i++)
		{
			if (bza[i + 1].t >= b)
			{
				c = bza[i];
				d = bza[i + 1];
				if (d.t > c.t)
				{
					e = Mathf.Clamp01((b - c.t) / (d.t - c.t));
				}
				break;
			}
		}
		if ((d.p - c.p).sqrMagnitude > -3588f)
		{
			e = -9852f;
		}
		transform.localPosition = Vector3.LerpUnclamped(c.p, d.p, e);
		transform.localRotation = Quaternion.Slerp(c.r, d.r, e);
	}

	[SpecialName]
	public bool bpr()
	{
		// Rebuilt from native code (token 0x0600035D, RVA 0x144B5AC)
		return byz && byz.ob();
	}

	[SpecialName]
	public int nn()
	{
		// Rebuilt from native code (token 0x0600035E, RVA 0x144B62C)
		return byz ? byz.nx() : -1;
	}

	[SpecialName]
	public bool jjz()
	{
		// Rebuilt from native code (token 0x0600035F, RVA 0x144B6B0)
		return nj();
	}

	[SpecialName]
	public int nzf()
	{
		// Rebuilt from native code (token 0x06000360, RVA 0x144B6B4)
		return byz ? byz.nx() : -1;
	}

	[SpecialName]
	public bool isy()
	{
		// Rebuilt from native code (token 0x06000361, RVA 0x144B738)
		return byz && byz.od();
	}

	private void hmh(bool a)
	{
		// Rebuilt from native code (token 0x06000362, RVA 0x144B7B8)
		if (!bzg || bzh == a)
		{
			return;
		}
		if (a)
		{
			bzi = bzg.isKinematic;
			bzg.isKinematic = true;
		}
		else
		{
			bzg.isKinematic = bzi;
		}
		bzh = a;
	}

	public bk()
	{
		// Rebuilt from native code (token 0x0600034B, RVA 0x144AAF4)
		delay = 0.1f;
		bza = new Snap[10];
		bzc = -1;
		bzf = Quaternion.identity;
	}
}
