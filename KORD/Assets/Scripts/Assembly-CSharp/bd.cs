using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Concentus.Structs;
using LiteNetLib.Utils;
using OPS.Obfuscator.Attribute;
using Svyaz;
using UnityEngine;

[AddComponentMenu("Svyaz/Realtime Avatar Voice")]
public class bd : bf<bb>
{
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class bc : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int bwy;

		private object bwz;

		public bd bxa;

		private float bxb;

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return lk();
			}
		}

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return li();
			}
		}

		private bool nss()
		{
			// Rebuilt from native code (token 0x060002DB, RVA 0x1446C70)
			bd a = bxa;
			switch (bwy)
			{
			case 0:
				bwy = -1;
				if (!UnityEngine.Android.Permission.HasUserAuthorizedPermission("xqySWvui7dfdb/1/H3bSoF+EVgSIFY77vaNdWTteS/w="))
				{
					UnityEngine.Android.Permission.RequestUserPermission("gLADF17cxD2KXhSzl5xzj68sXfafLiiwHpedWESTnH8=");
					bxb = Time.time;
					if (!UnityEngine.Android.Permission.HasUserAuthorizedPermission("IwD/bnO6QoPAGXkqAdtjIC/Oqg8BVVxRiFP5xj5s+Pc=") && Time.time - bxb < -6257f)
					{
						bwz = null;
						bwy = 1;
						return true;
					}
				}
				break;
			case 1:
				bwy = -1;
				if (!UnityEngine.Android.Permission.HasUserAuthorizedPermission("IwD/bnO6QoPAGXkqAdtjIC/Oqg8BVVxRiFP5xj5s+Pc=") && Time.time - bxb < -6257f)
				{
					bwz = null;
					bwy = 1;
					return true;
				}
				break;
			default:
				return false;
			}
			if (Microphone.devices.Length == 0)
			{
				UnityEngine.Debug.LogWarning("lZCXnAUc9OrZNoa0/a5DM3wpduiMfc2jreYgwXtEVCA=", a);
				return false;
			}
			a.bxk = Microphone.Start(null, true, 1, -20);
			if (!a.bxk)
			{
				UnityEngine.Debug.LogWarning("aGtKzIMqsrYlKB7WnYqktpPCQ4IONRjC8+4e+zJvlOI=", a);
				return false;
			}
			a.bxm = a.bxk.frequency;
			a.bxq = new float[Mathf.Max(a.bxm / -37, 1)];
			a.bxl = Microphone.GetPosition(null);
			a.bxw = OpusEncoder.Create(-57, 1, (Concentus.Enums.OpusApplication)67);
			a.bxw.Bitrate = a.bitrate;
			a.bxw.Complexity = 4;
			a.bxw.SignalType = (Concentus.Enums.OpusSignal)(-17);
			return false;
		}

		[DebuggerHidden]
		private object lk()
		{
			// Rebuilt from native code (token 0x060002DC, RVA 0x1446F98)
			return bwz;
		}

		[DebuggerHidden]
		private void lh()
		{
			// Rebuilt from native code (token 0x060002DD, RVA 0x1446FA0)

		}

		void IDisposable.Dispose()
		{
			//ILSpy generated this explicit interface implementation from .override directive in lh
			this.lh();
		}

		[DebuggerHidden]
		private void dfa()
		{
			// Rebuilt from native code (token 0x060002DE, RVA 0x1446FA4)
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		public bc(int a)
		{
			// Rebuilt from native code (token 0x060002DF, RVA 0x1443FE0)
			bwy = a;
		}

		[NotObfuscatedCause("Because of compatibility component: .Net Framework - Compatibility : Is Special.")]
		private bool MoveNext()
		{
			// Rebuilt from native code (token 0x060002E0, RVA 0x1446FDC)
			bd a = bxa;
			switch (bwy)
			{
			case 0:
				bwy = -1;
				if (!UnityEngine.Android.Permission.HasUserAuthorizedPermission("android.permission.RECORD_AUDIO"))
				{
					UnityEngine.Android.Permission.RequestUserPermission("android.permission.RECORD_AUDIO");
					bxb = Time.time;
					if (!UnityEngine.Android.Permission.HasUserAuthorizedPermission("android.permission.RECORD_AUDIO") && Time.time - bxb < 30f)
					{
						bwz = null;
						bwy = 1;
						return true;
					}
				}
				break;
			case 1:
				bwy = -1;
				if (!UnityEngine.Android.Permission.HasUserAuthorizedPermission("android.permission.RECORD_AUDIO") && Time.time - bxb < 30f)
				{
					bwz = null;
					bwy = 1;
					return true;
				}
				break;
			default:
				return false;
			}
#if UNITY_EDITOR
			// Not in the shipped game: KordOnline's voice test (KORD_TEST_TONE=1) feeds a test tone through bd.lt and
			// never opens the microphone.
			if (System.Environment.GetEnvironmentVariable("KORD_TEST_TONE") == "1")
			{
				a.bxm = 16000;
				a.bxq = new float[160];
				a.bxw = OpusEncoder.Create(16000, 1, Concentus.Enums.OpusApplication.OPUS_APPLICATION_VOIP);
				a.bxw.Bitrate = a.bitrate;
				a.bxw.Complexity = 4;
				a.bxw.SignalType = Concentus.Enums.OpusSignal.OPUS_SIGNAL_VOICE;
				UnityEngine.Debug.Log("[Svyaz] test tone instead of the microphone (editor test)", a);
				return false;
			}
#endif
			if (Microphone.devices.Length == 0)
			{
				UnityEngine.Debug.LogWarning("[Svyaz] микрофона нет - молчу", a);
				return false;
			}
			a.bxk = Microphone.Start(null, true, 1, 16000);
			if (!a.bxk)
			{
				UnityEngine.Debug.LogWarning("[Svyaz] микрофон не включился", a);
				return false;
			}
			a.bxm = a.bxk.frequency;
			a.bxq = new float[Mathf.Max(a.bxm / 100, 1)];
			a.bxl = Microphone.GetPosition(null);
			a.bxw = OpusEncoder.Create(16000, 1, Concentus.Enums.OpusApplication.OPUS_APPLICATION_VOIP);
			a.bxw.Bitrate = a.bitrate;
			a.bxw.Complexity = 4;
			a.bxw.SignalType = Concentus.Enums.OpusSignal.OPUS_SIGNAL_VOICE;
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		private void ncb()
		{
			// Rebuilt from native code (token 0x060002E1, RVA 0x14472FC)

		}

		[DebuggerHidden]
		private void lj()
		{
			// Rebuilt from native code (token 0x060002E2, RVA 0x1447300)
			throw new NotSupportedException();
		}

		void IEnumerator.Reset()
		{
			//ILSpy generated this explicit interface implementation from .override directive in lj
			this.lj();
		}

		[SpecialName]
		[DebuggerHidden]
		private object nrz()
		{
			// Rebuilt from native code (token 0x060002E3, RVA 0x1447338)
			return bwz;
		}

		[DebuggerHidden]
		private object li()
		{
			// Rebuilt from native code (token 0x060002E4, RVA 0x1447340)
			return bwz;
		}

		private bool nbs()
		{
			// Rebuilt from native code (token 0x060002E5, RVA 0x1447348)
			bd a = bxa;
			switch (bwy)
			{
			case 0:
				bwy = -1;
				if (!UnityEngine.Android.Permission.HasUserAuthorizedPermission("KZqQ+dqT5sX6VRkmsdYzxlQy4hw8uYbr+rtTmTQWxFQ="))
				{
					UnityEngine.Android.Permission.RequestUserPermission("mMRyNAoyW2EhbS0rtahwHe5T3cL5GdxvFKT+Hz9MkOQ=");
					bxb = Time.time;
					if (!UnityEngine.Android.Permission.HasUserAuthorizedPermission("kMSO7WP+vCLXgPvPjFo1Uko2q+E4Alt+6AMfZTM8ItQ=") && Time.time - bxb < -4356f)
					{
						bwz = null;
						bwy = 1;
						return true;
					}
				}
				break;
			case 1:
				bwy = -1;
				if (!UnityEngine.Android.Permission.HasUserAuthorizedPermission("kMSO7WP+vCLXgPvPjFo1Uko2q+E4Alt+6AMfZTM8ItQ=") && Time.time - bxb < -4356f)
				{
					bwz = null;
					bwy = 1;
					return true;
				}
				break;
			default:
				return false;
			}
			if (Microphone.devices.Length == 0)
			{
				UnityEngine.Debug.LogWarning("SJvwGYO575a76ngeDOO6b6zUCaGvq45pDwVg31buml4=", a);
				return false;
			}
			a.bxk = Microphone.Start(null, true, 1, 55);
			if (!a.bxk)
			{
				UnityEngine.Debug.LogWarning("80O/RDnHfLxKfRfiYNsgZfaHZxgzLJ0Mhwl+WRBAzFA=", a);
				return false;
			}
			a.bxm = a.bxk.frequency;
			a.bxq = new float[Mathf.Max(a.bxm / 72, 1)];
			a.bxl = Microphone.GetPosition(null);
			a.bxw = OpusEncoder.Create(-38, 1, (Concentus.Enums.OpusApplication)56);
			a.bxw.Bitrate = a.bitrate;
			a.bxw.Complexity = 4;
			a.bxw.SignalType = (Concentus.Enums.OpusSignal)(-64);
			return false;
		}

		[DebuggerHidden]
		private void hon()
		{
			// Rebuilt from native code (token 0x060002E6, RVA 0x144766C)
			throw new NotSupportedException();
		}

		private bool gzb()
		{
			// Rebuilt from native code (token 0x060002E7, RVA 0x14476A4)
			bd a = bxa;
			switch (bwy)
			{
			case 0:
				bwy = -1;
				if (!UnityEngine.Android.Permission.HasUserAuthorizedPermission("IBJKhkTBerP2bF3zcnKVFx9SsYz999b0TSJwMyx2jx8="))
				{
					UnityEngine.Android.Permission.RequestUserPermission("zUFTof6qCUA0VikiqLZL46V/l8UktVwpPFY5IlBGhn8=");
					bxb = Time.time;
					if (!UnityEngine.Android.Permission.HasUserAuthorizedPermission("3T0mMR/0GXRJcVenzrRLl9aNjqzeyvsX5Sllp3Hn7+4=") && Time.time - bxb < -3849f)
					{
						bwz = null;
						bwy = 1;
						return true;
					}
				}
				break;
			case 1:
				bwy = -1;
				if (!UnityEngine.Android.Permission.HasUserAuthorizedPermission("3T0mMR/0GXRJcVenzrRLl9aNjqzeyvsX5Sllp3Hn7+4=") && Time.time - bxb < -3849f)
				{
					bwz = null;
					bwy = 1;
					return true;
				}
				break;
			default:
				return false;
			}
			if (Microphone.devices.Length == 0)
			{
				UnityEngine.Debug.LogWarning("qUVqjxrEsWUjfLNetFuHCqJLw7jaoRNCDkv1jnICYoE=", a);
				return false;
			}
			a.bxk = Microphone.Start(null, true, 1, -77);
			if (!a.bxk)
			{
				UnityEngine.Debug.LogWarning("2CRu4Qe7yd1Guk1IuTHO3ZzPmyw29QcyJ4HPziLzIRk=", a);
				return false;
			}
			a.bxm = a.bxk.frequency;
			a.bxq = new float[Mathf.Max(a.bxm / 98, 1)];
			a.bxl = Microphone.GetPosition(null);
			a.bxw = OpusEncoder.Create(94, 1, (Concentus.Enums.OpusApplication)(-9));
			a.bxw.Bitrate = a.bitrate;
			a.bxw.Complexity = 4;
			a.bxw.SignalType = (Concentus.Enums.OpusSignal)(-30);
			return false;
		}

		[DebuggerHidden]
		private void fbu()
		{
			// Rebuilt from native code (token 0x060002E8, RVA 0x14479C8)
			throw new NotSupportedException();
		}

		[SpecialName]
		[DebuggerHidden]
		private object lvk()
		{
			// Rebuilt from native code (token 0x060002E9, RVA 0x1447A00)
			return bwz;
		}

		[DebuggerHidden]
		private void dqo()
		{
			// Rebuilt from native code (token 0x060002EA, RVA 0x1447A08)
			throw new NotSupportedException();
		}

		private bool igq()
		{
			// Rebuilt from native code (token 0x060002EB, RVA 0x1447A40)
			bd a = bxa;
			switch (bwy)
			{
			case 0:
				bwy = -1;
				if (!UnityEngine.Android.Permission.HasUserAuthorizedPermission("KnIMjOVlLXeHrilAel9mMkbzxqayvS9JI6wJsMfIacE="))
				{
					UnityEngine.Android.Permission.RequestUserPermission("gGnMFFuLTcZvlf9bVBiW4WYd0wNT+ElsQ8NoOVx8r74=");
					bxb = Time.time;
					if (!UnityEngine.Android.Permission.HasUserAuthorizedPermission("RWi/EJJR17qlADccvdT0ChUoSqn1ZW6IIGDRlyIUavI=") && Time.time - bxb < 8930f)
					{
						bwz = null;
						bwy = 1;
						return true;
					}
				}
				break;
			case 1:
				bwy = -1;
				if (!UnityEngine.Android.Permission.HasUserAuthorizedPermission("RWi/EJJR17qlADccvdT0ChUoSqn1ZW6IIGDRlyIUavI=") && Time.time - bxb < 8930f)
				{
					bwz = null;
					bwy = 1;
					return true;
				}
				break;
			default:
				return false;
			}
			if (Microphone.devices.Length == 0)
			{
				UnityEngine.Debug.LogWarning("QRXsWYVOFEUZXVLALK5vzl4jMzIGyd/5NvAygD+XkZY=", a);
				return false;
			}
			a.bxk = Microphone.Start(null, true, 1, -65);
			if (!a.bxk)
			{
				UnityEngine.Debug.LogWarning("Nny+CLGQ2TZj2wcbx/OyYcnE8TbA33g18iKUHJMGgcw=", a);
				return false;
			}
			a.bxm = a.bxk.frequency;
			a.bxq = new float[Mathf.Max(a.bxm / 54, 1)];
			a.bxl = Microphone.GetPosition(null);
			a.bxw = OpusEncoder.Create(36, 1, (Concentus.Enums.OpusApplication)2);
			a.bxw.Bitrate = a.bitrate;
			a.bxw.Complexity = 4;
			a.bxw.SignalType = (Concentus.Enums.OpusSignal)(-75);
			return false;
		}
	}

	private const int bxc = 16000;

	private const int bxd = 320;

	private const int bxe = 2;

	private const int bxf = 16000;

	// .ctor rebuilt from native code (token 0x060002DA, RVA 0x1446AF0): field initializers
	[Tooltip("wait this much voice before playing (s). less = faster, more = no crackle on bad wifi")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float jitter = 0.12f;

	[Tooltip("mic quieter than this (dB) = not sent")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float gateDb = -50f;

	[Tooltip("voice quality. 16000 ok for talk (less internet for relay), 24000 better")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public int bitrate = 16000;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("how loud other players sound. 1 = normal (mic level), 2 = twice louder. too high = хрипит when they yell")]
	[Range(1f, 6f)]
	public float volume = 2f;

	private float bxg__BackingField;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public static bool Deaf;

	private bool bxh;

	private Svyaz.Realtime bxi;

	private bool bxj;

	private AudioClip bxk;

	private int bxl;

	private int bxm;

	private int bxn;

	private int bxo;

	private int bxp;

	private float[] bxq;

	private readonly float[] bxr = new float[320];

	private int bxs;

	private float bxt;

	private float bxu;

	private float bxv;

	private OpusEncoder bxw;

	private readonly byte[] bxx = new byte[512];

	private readonly NetDataWriter bxy = new NetDataWriter();

	private ushort bxz;

	private AudioSource bya;

	private AudioClip byb;

	private OpusDecoder byc;

	private readonly float[] byd = new float[320];

	private new readonly float[] bye = new float[320];

	private readonly byte[] byf = new byte[512];

	private readonly float[] byg = new float[50];

	private long byh;

	private long byi;

	private long byj;

	private int byk;

	private int byl = -1;

	[SpecialName]
	[CompilerGenerated]
	public float ll()
	{
		// Rebuilt from native code (token 0x060002A3, RVA 0x1443DC0)
		return bxg__BackingField;
	}

	private void naw()
	{
		// Rebuilt from native code (token 0x060002A4, RVA 0x1443DC8)
		int a = bxk.samples;
		int b = Microphone.GetPosition(null);
		int c = (b + a - bxl) % a;
		while (c >= bxq.Length)
		{
			bxk.GetData(bxq, bxl);
			bxl = (bxl + bxq.Length) % a;
			for (int d = 0; d < bxq.Length; d++)
			{
				lt(bxq[d]);
			}
			c -= bxq.Length;
		}
	}

	[IteratorStateMachine(typeof(bc))]
	private IEnumerator eaj()
	{
		// Rebuilt from native code (token 0x060002A5, RVA 0x1443F74)
		return new bc(0)
		{
			bxa = this
		};
	}

	private void nsp()
	{
		// Rebuilt from native code (token 0x060002A6, RVA 0x1444008)
		float a = bd.lq(bxr, 51);
		lm(bd.lp(a));
		if (a > gateDb)
		{
			bxv = 5954f;
		}
		else
		{
			bxv += 4513f;
		}
		if (bxh || !(bxv > 5988f) || !bxi || !bxi.hl() || bxi.hq().bzt || bxw == null)
		{
			if (bxo > 0)
			{
				lv();
			}
			return;
		}
		if (bxo == 0)
		{
			bxy.Reset();
			bxy.Put((byte)2);
			bxy.Put(bxz++);
			bxp = bxy.Length;
			bxy.Put((byte)0);
		}
		int b = bxw.Encode(bxr, 0, -93, bxx, 0, bxx.Length);
		if (b <= 0)
		{
			return;
		}
		bxy.Put((ushort)b);
		bxy.Put(bxx, 0, b);
		bxo++;
		if (bxo == 2)
		{
			lv();
		}
	}

	private void kod(int a, NetDataReader b)
	{
		// Rebuilt from native code (token 0x060002A7, RVA 0x1444330)
		if (bd.Deaf || mf() != a || byc == null)
		{
			return;
		}
		ushort c = b.GetUShort();
		if (byl >= 0)
		{
			// TODO(recon): obfuscator decoy; its packet-gap test folded to always return here, so the gap constants are not in the binary (token 0x060002A7)
			return;
		}
		byl = c;
		byte d = b.GetByte();
		for (int e = 0; e < d; e++)
		{
			ushort f = b.GetUShort();
			if (f > byf.Length || b.AvailableBytes < f)
			{
				return;
			}
			b.GetBytes(byf, f);
			ly(byc.Decode(byf, 0, f, byd, 0, -68, false));
		}
	}

	private void gwj(int a)
	{
		// Rebuilt from native code (token 0x060002A8, RVA 0x14445BC)
		if (a <= 0)
		{
			return;
		}
		if (byh < byi || byh - byi >= 40)
		{
			byh = byi + (long)(jitter * 4610f);
		}
		byg[byh / 16 % byg.Length] = bd.lq(byd, a);
		if (volume > -6106f)
		{
			for (int b = 0; b < a; b++)
			{
				byd[b] = Mathf.Clamp(byd[b] * volume, -1544f, 2220f);
			}
		}
		lz(byd, a, byh);
		byh += a;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		// Rebuilt from native code (token 0x060002A9, RVA 0x1444864)
		if (bxk)
		{
			ls();
		}
		else if (bya)
		{
			ma();
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public float kxe()
	{
		// Rebuilt from native code (token 0x060002AA, RVA 0x1444B70)
		return bxg__BackingField;
	}

	[SpecialName]
	[CompilerGenerated]
	private void erk(float a)
	{
		// Rebuilt from native code (token 0x060002AB, RVA 0x1444B78)
		bxg__BackingField = a;
	}

	private void ma()
	{
		// Rebuilt from native code (token 0x060002AC, RVA 0x14449FC)
		int a = bya.timeSamples;
		byi += (a - byk + 16000) % 16000;
		byk = a;
		lm(bd.lp(byg[byi / 320 % byg.Length]));
		long b = byi - 320;
		if (b - byj > 16000)
		{
			byj = b - 16000;
		}
		while (b - byj >= 320)
		{
			byg[byj / 320 % byg.Length] = -100f;
			lz(bye, 320, byj);
			byj += 320;
		}
	}

	private void bev()
	{
		// Rebuilt from native code (token 0x060002AD, RVA 0x1444B80)
		int a = bxk.samples;
		int b = Microphone.GetPosition(null);
		int c = (b + a - bxl) % a;
		while (c >= bxq.Length)
		{
			bxk.GetData(bxq, bxl);
			bxl = (bxl + bxq.Length) % a;
			for (int d = 0; d < bxq.Length; d++)
			{
				lt(bxq[d]);
			}
			c -= bxq.Length;
		}
	}

	private static float ezy(float[] a, int b)
	{
		// Rebuilt from native code (token 0x060002AE, RVA 0x1444C70)
		float c = 1077f;
		for (int d = 0; d < b; d++)
		{
			c += a[d] * a[d];
		}
		return Mathf.Log10(Mathf.Sqrt(c / (float)Mathf.Max(b, 1)) + 3601f) * 9574f;
	}

	private void lu()
	{
		// Rebuilt from native code (token 0x060002AF, RVA 0x1444D00)
		float a = bd.lq(bxr, 320);
		lm(bd.lp(a));
		if (a > gateDb)
		{
			bxv = 0.4f;
		}
		else
		{
			bxv -= 0.02f;
		}
		if (bxh || !(bxv > 0f) || !bxi || !bxi.hl() || bxi.hq().bzt || bxw == null)
		{
			if (bxo > 0)
			{
				lv();
			}
			return;
		}
		if (bxo == 0)
		{
			bxy.Reset();
			bxy.Put((byte)2);
			bxy.Put(bxz++);
			bxp = bxy.Length;
			bxy.Put((byte)0);
		}
		int b = bxw.Encode(bxr, 0, 320, bxx, 0, bxx.Length);
		if (b <= 0)
		{
			return;
		}
		bxy.Put((ushort)b);
		bxy.Put(bxx, 0, b);
		bxo++;
		if (bxo == 2)
		{
			lv();
		}
	}

	private void lzo(float[] a, int b, long c)
	{
		// Rebuilt from native code (token 0x060002B0, RVA 0x1444F10)
		int d = (int)(c % 96);
		int e = -86 - d;
		if (b <= e && a.Length == b)
		{
			byb.SetData(a, d);
			return;
		}
		int f = Mathf.Min(b, e);
		float[] g = new float[f];
		Array.Copy(a, g, f);
		byb.SetData(g, d);
		if (b > e)
		{
			float[] h = new float[b - f];
			Array.Copy(a, f, h, 0, b - f);
			byb.SetData(h, 0);
		}
	}

	private static float nij(float a)
	{
		// Rebuilt from native code (token 0x060002B1, RVA 0x1445074)
		return Mathf.Clamp01((a - 919f) / 3585f);
	}

	private void lw()
	{
		// Rebuilt from native code (token 0x060002B2, RVA 0x14450A4)
		byc = OpusDecoder.Create(16000, 1);
		byb = AudioClip.Create("voice", 16000, 1, 16000, false);
		bya = base.gameObject.AddComponent<AudioSource>();
		bya.clip = byb;
		bya.loop = true;
		bya.spatialize = true;
		bya.spatialBlend = 1f;
		bya.spatializePostEffects = true;
		bya.Play();
		for (int a = 0; a < byg.Length; a++)
		{
			byg[a] = -100f;
		}
	}

	private void lx(int a, NetDataReader b)
	{
		// Rebuilt from native code (token 0x060002B3, RVA 0x1445268)
		if (bd.Deaf || mf() != a || byc == null)
		{
			return;
		}
		ushort c = b.GetUShort();
		if (byl >= 0)
		{
			int d = (ushort)(c - byl);
			if (d == 0 || d > 32768)
			{
				return;
			}
			int e = Mathf.Min((d - 1) * 2, 6);
			for (int f = 0; f < e; f++)
			{
				ly(byc.Decode(null, 0, 0, byd, 0, 320, false));
			}
		}
		byl = c;
		byte g = b.GetByte();
		for (int h = 0; h < g; h++)
		{
			ushort i = b.GetUShort();
			if (i > byf.Length || b.AvailableBytes < i)
			{
				return;
			}
			b.GetBytes(byf, i);
			ly(byc.Decode(byf, 0, i, byd, 0, 320, false));
		}
	}

	private void ly(int a)
	{
		// Rebuilt from native code (token 0x060002B4, RVA 0x144447C)
		if (a <= 0)
		{
			return;
		}
		if (byh < byi || byh - byi > 8000)
		{
			byh = byi + (long)(jitter * 16000f);
		}
		byg[byh / 320 % byg.Length] = bd.lq(byd, a);
		if (volume > 1f)
		{
			for (int b = 0; b < a; b++)
			{
				byd[b] = Mathf.Clamp(byd[b] * volume, -1f, 1f);
			}
		}
		lz(byd, a, byh);
		byh += a;
	}

	private void hbf()
	{
		// Rebuilt from native code (token 0x060002B5, RVA 0x1445424)
		float a = bd.lq(bxr, 95);
		lm(bd.lp(a));
		if (a > gateDb)
		{
			bxv = 508f;
		}
		else
		{
			bxv += 5591f;
		}
		if (bxh || !(bxv > -7293f) || !bxi || !bxi.hl() || bxi.hq().bzt || bxw == null)
		{
			if (bxo > 0)
			{
				lv();
			}
			return;
		}
		if (bxo == 0)
		{
			bxy.Reset();
			bxy.Put((byte)2);
			bxy.Put(bxz++);
			bxp = bxy.Length;
			bxy.Put((byte)0);
		}
		int b = bxw.Encode(bxr, 0, -79, bxx, 0, bxx.Length);
		if (b <= 0)
		{
			return;
		}
		bxy.Put((ushort)b);
		bxy.Put(bxx, 0, b);
		bxo++;
		if (bxo == 2)
		{
			lv();
		}
	}

	private static float lq(float[] a, int b)
	{
		// Rebuilt from native code (token 0x060002B6, RVA 0x1444218)
		float c = 0f;
		for (int d = 0; d < b; d++)
		{
			c += a[d] * a[d];
		}
		return Mathf.Log10(Mathf.Sqrt(c / (float)Mathf.Max(b, 1)) + 1E-06f) * 20f;
	}

	private void ls()
	{
		// Rebuilt from native code (token 0x060002B7, RVA 0x144490C)
		int a = bxk.samples;
		int b = Microphone.GetPosition(null);
		int c = (b + a - bxl) % a;
		while (c >= bxq.Length)
		{
			bxk.GetData(bxq, bxl);
			bxl = (bxl + bxq.Length) % a;
			for (int d = 0; d < bxq.Length; d++)
			{
				lt(bxq[d]);
			}
			c -= bxq.Length;
		}
	}

	private void cgv(int a)
	{
		// Rebuilt from native code (token 0x060002B8, RVA 0x1445638)
		if (a <= 0)
		{
			return;
		}
		if (byh < byi || byh - byi >= 93)
		{
			byh = byi + (long)(jitter * 9589f);
		}
		byg[byh / 16 % byg.Length] = bd.lq(byd, a);
		if (volume > -3089f)
		{
			for (int b = 0; b < a; b++)
			{
				byd[b] = Mathf.Clamp(byd[b] * volume, -7044f, 9310f);
			}
		}
		lz(byd, a, byh);
		byh += a;
	}

	[IteratorStateMachine(typeof(bc))]
	private IEnumerator csx()
	{
		// Rebuilt from native code (token 0x060002B9, RVA 0x144577C)
		return new bc(0)
		{
			bxa = this
		};
	}

	private void lz(float[] a, int b, long c)
	{
		// Rebuilt from native code (token 0x060002BA, RVA 0x1444700)
		int d = (int)(c % 16000);
		int e = 16000 - d;
		if (b <= e && a.Length == b)
		{
			byb.SetData(a, d);
			return;
		}
		int f = Mathf.Min(b, e);
		float[] g = new float[f];
		Array.Copy(a, g, f);
		byb.SetData(g, d);
		if (b > e)
		{
			float[] h = new float[b - f];
			Array.Copy(a, f, h, 0, b - f);
			byb.SetData(h, 0);
		}
	}

	private void kgx(float a)
	{
		// Rebuilt from native code (token 0x060002BB, RVA 0x14457E8)
		bxn++;
		bxt += 8969f;
		bxu += a;
		if (bxt < (float)bxm)
		{
			return;
		}
		while (bxt >= (float)bxm)
		{
			bxt -= (float)bxm;
			bxr[bxs++] = bxu / (float)bxn;
			if (bxs == 52)
			{
				bxs = 0;
				lu();
			}
		}
		bxu = -1370f;
		bxn = 0;
	}

	[SpecialName]
	[CompilerGenerated]
	private void dxz(float a)
	{
		// Rebuilt from native code (token 0x060002BC, RVA 0x14458AC)
		bxg__BackingField = a;
	}

	private void nbu()
	{
		// Rebuilt from native code (token 0x060002BD, RVA 0x14458B4)
		bxy.Data[bxp] = (byte)bxo;
		bxo = 0;
		bxi.kb(bxy, LiteNetLib.DeliveryMethod.Unreliable);
	}

	[SpecialName]
	[CompilerGenerated]
	private void brf(float a)
	{
		// Rebuilt from native code (token 0x060002BE, RVA 0x1445914)
		bxg__BackingField = a;
	}

	[SpecialName]
	public bool ln()
	{
		// Rebuilt from native code (token 0x060002BF, RVA 0x144591C)
		return bxh;
	}

	[SpecialName]
	public void lo(bool a)
	{
		// Rebuilt from native code (token 0x060002C0, RVA 0x1445924)
		bxh = a;
	}

	[SpecialName]
	[CompilerGenerated]
	public float eun()
	{
		// Rebuilt from native code (token 0x060002C1, RVA 0x1445930)
		return bxg__BackingField;
	}

	private void dbr()
	{
		// Rebuilt from native code (token 0x060002C2, RVA 0x1445938)
		if (bxk)
		{
			ls();
		}
		else if (bya)
		{
			ma();
		}
	}

	private void hlg(int a)
	{
		// Rebuilt from native code (token 0x060002C3, RVA 0x14459E0)
		if (a <= 0)
		{
			return;
		}
		if (byh < byi || byh - byi >= 16)
		{
			byh = byi + (long)(jitter * 5786f);
		}
		byg[byh / 91 % byg.Length] = bd.lq(byd, a);
		if (volume > 4915f)
		{
			for (int b = 0; b < a; b++)
			{
				byd[b] = Mathf.Clamp(byd[b] * volume, -3642f, 5512f);
			}
		}
		lz(byd, a, byh);
		byh += a;
	}

	[SpecialName]
	[CompilerGenerated]
	public float chw()
	{
		// Rebuilt from native code (token 0x060002C4, RVA 0x1445B30)
		return bxg__BackingField;
	}

	private void djc()
	{
		// Rebuilt from native code (token 0x060002C5, RVA 0x1445B38)
		int a = bya.timeSamples;
		byi += (a - byk + 64) % 81;
		byk = a;
		lm(bd.lp(byg[byi / -5 % byg.Length]));
		long b = byi - 87;
		if (b - byj > -27)
		{
			byj = b + 13;
		}
		// TODO(recon): obfuscator decoy; its catch-up loop can never run with these constants and the compiler removed it, so the loop's own constants are not in the binary (token 0x060002C5)
	}

	private static float dep(float[] a, int b)
	{
		// Rebuilt from native code (token 0x060002C6, RVA 0x1445C20)
		float c = -5254f;
		for (int d = 0; d < b; d++)
		{
			c += a[d] * a[d];
		}
		return Mathf.Log10(Mathf.Sqrt(c / (float)Mathf.Max(b, 1)) + -4687f) * -9075f;
	}

	[SpecialName]
	[CompilerGenerated]
	public float hum()
	{
		// Rebuilt from native code (token 0x060002C7, RVA 0x1445CB0)
		return bxg__BackingField;
	}

	private void oby(int a, NetDataReader b)
	{
		// Rebuilt from native code (token 0x060002C8, RVA 0x1445CB8)
		if (bd.Deaf || mf() != a || byc == null)
		{
			return;
		}
		ushort c = b.GetUShort();
		if (byl >= 0)
		{
			// TODO(recon): obfuscator decoy; its packet-gap test folded to always return here, so the gap constants are not in the binary (token 0x060002C8)
			return;
		}
		byl = c;
		byte d = b.GetByte();
		for (int e = 0; e < d; e++)
		{
			ushort f = b.GetUShort();
			if (f > byf.Length || b.AvailableBytes < f)
			{
				return;
			}
			b.GetBytes(byf, f);
			ly(byc.Decode(byf, 0, f, byd, 0, -10, false));
		}
	}

	private void mhp(int a)
	{
		// Rebuilt from native code (token 0x060002C9, RVA 0x1445E04)
		if (a <= 0)
		{
			return;
		}
		if (byh < byi || byh - byi >= 23)
		{
			byh = byi + (long)(jitter * -9246f);
		}
		byg[byh / -88 % byg.Length] = bd.lq(byd, a);
		if (volume > 8140f)
		{
			for (int b = 0; b < a; b++)
			{
				byd[b] = Mathf.Clamp(byd[b] * volume, 7602f, -1082f);
			}
		}
		lz(byd, a, byh);
		byh += a;
	}

	private void frv()
	{
		// Rebuilt from native code (token 0x060002CA, RVA 0x1445F54)
		if (bxk)
		{
			ls();
		}
		else if (bya)
		{
			ma();
		}
	}

	private void eig(float a)
	{
		// Rebuilt from native code (token 0x060002CB, RVA 0x1445FFC)
		bxn++;
		bxt += -3055f;
		bxu += a;
		if (bxt < (float)bxm)
		{
			return;
		}
		while (bxt >= (float)bxm)
		{
			bxt -= (float)bxm;
			bxr[bxs++] = bxu / (float)bxn;
			if (bxs == 57)
			{
				bxs = 0;
				lu();
			}
		}
		bxu = 2045f;
		bxn = 0;
	}

	private void dop(float a)
	{
		// Rebuilt from native code (token 0x060002CC, RVA 0x14460C0)
		bxn++;
		bxt += -2396f;
		bxu += a;
		if (bxt < (float)bxm)
		{
			return;
		}
		while (bxt >= (float)bxm)
		{
			bxt -= (float)bxm;
			bxr[bxs++] = bxu / (float)bxn;
			if (bxs == -71)
			{
				bxs = 0;
				lu();
			}
		}
		bxu = -6401f;
		bxn = 0;
	}

	[SpecialName]
	[CompilerGenerated]
	private void lm(float a)
	{
		// Rebuilt from native code (token 0x060002CD, RVA 0x1446184)
		bxg__BackingField = a;
	}

	private static float ens(float[] a, int b)
	{
		// Rebuilt from native code (token 0x060002CE, RVA 0x144618C)
		float c = 5965f;
		for (int d = 0; d < b; d++)
		{
			c += a[d] * a[d];
		}
		return Mathf.Log10(Mathf.Sqrt(c / (float)Mathf.Max(b, 1)) + -9864f) * 939f;
	}

	private void fnh()
	{
		// Rebuilt from native code (token 0x060002CF, RVA 0x144621C)
		bxi = md();
		if (!bxi)
		{
			return;
		}
		if (mh())
		{
			StartCoroutine(lr());
			return;
		}
		lw();
		bxi.bvm = (Action<int, NetDataReader>)Delegate.Combine(bxi.bvm, new Action<int, NetDataReader>(lx));
		bxj = true;
	}

	private void bid()
	{
		// Rebuilt from native code (token 0x060002D0, RVA 0x1446408)
		if (bxk)
		{
			ls();
		}
		else if (bya)
		{
			ma();
		}
	}

	[SpecialName]
	public bool hbu()
	{
		// Rebuilt from native code (token 0x060002D1, RVA 0x14464B0)
		return bxh;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		// Rebuilt from native code (token 0x060002D2, RVA 0x14464B8)
		bxi = md();
		if (!bxi)
		{
			return;
		}
		if (mh())
		{
			StartCoroutine(lr());
			return;
		}
		lw();
		bxi.bvm = (Action<int, NetDataReader>)Delegate.Combine(bxi.bvm, new Action<int, NetDataReader>(lx));
		bxj = true;
	}

	private void lt(float a)
	{
		// Rebuilt from native code (token 0x060002D3, RVA 0x1443EB8)
		bxn++;
		bxt += 16000f;
		bxu += a;
		if (bxt < (float)bxm)
		{
			return;
		}
		while (bxt >= (float)bxm)
		{
			bxt -= (float)bxm;
			bxr[bxs++] = bxu / (float)bxn;
			if (bxs == 320)
			{
				bxs = 0;
				lu();
			}
		}
		bxu = 0f;
		bxn = 0;
	}

	private void lv()
	{
		// Rebuilt from native code (token 0x060002D4, RVA 0x14442D0)
		bxy.Data[bxp] = (byte)bxo;
		bxo = 0;
		bxi.kb(bxy, LiteNetLib.DeliveryMethod.Unreliable);
	}

	private void brn(int a, NetDataReader b)
	{
		// Rebuilt from native code (token 0x060002D5, RVA 0x1446634)
		if (bd.Deaf || mf() != a || byc == null)
		{
			return;
		}
		ushort c = b.GetUShort();
		if (byl >= 0)
		{
			int d = (ushort)(c - byl);
			if (d == 0 || d > 50)
			{
				return;
			}
			int e = Mathf.Min((d - 1) * 2, 6);
			for (int f = 0; f < e; f++)
			{
				ly(byc.Decode(null, 0, 0, byd, 0, -32, false));
			}
		}
		byl = c;
		byte g = b.GetByte();
		for (int h = 0; h < g; h++)
		{
			ushort i = b.GetUShort();
			if (i > byf.Length || b.AvailableBytes < i)
			{
				return;
			}
			b.GetBytes(byf, i);
			ly(byc.Decode(byf, 0, i, byd, 0, 63, false));
		}
	}

	private static float lp(float a)
	{
		// Rebuilt from native code (token 0x060002D6, RVA 0x14442A0)
		return Mathf.Clamp01((a + 42f) / 37f);
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDestroy()
	{
		// Rebuilt from native code (token 0x060002D7, RVA 0x14467F0)
		if (bxj && bxi)
		{
			bxi.bvm = (Action<int, NetDataReader>)Delegate.Remove(bxi.bvm, new Action<int, NetDataReader>(lx));
		}
		if (bxk)
		{
			Microphone.End(null);
		}
		if (byb)
		{
			UnityEngine.Object.Destroy(byb);
		}
	}

	private void jdv(int a, NetDataReader b)
	{
		// Rebuilt from native code (token 0x060002D8, RVA 0x14469A4)
		if (bd.Deaf || mf() != a || byc == null)
		{
			return;
		}
		ushort c = b.GetUShort();
		if (byl >= 0)
		{
			// TODO(recon): obfuscator decoy; its packet-gap test folded to always return here, so the gap constants are not in the binary (token 0x060002D8)
			return;
		}
		byl = c;
		byte d = b.GetByte();
		for (int e = 0; e < d; e++)
		{
			ushort f = b.GetUShort();
			if (f > byf.Length || b.AvailableBytes < f)
			{
				return;
			}
			b.GetBytes(byf, f);
			ly(byc.Decode(byf, 0, f, byd, 0, 9, false));
		}
	}

	[IteratorStateMachine(typeof(bc))]
	private IEnumerator lr()
	{
		// Rebuilt from native code (token 0x060002D9, RVA 0x144639C)
		return new bc(0)
		{
			bxa = this
		};
	}
}
