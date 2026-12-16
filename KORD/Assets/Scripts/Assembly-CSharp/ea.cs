using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using Svyaz;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(RealtimeAvatar))]
public class ea : bf<eb>
{
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class dw : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int cst;

		private object csu;

		public ea csv;

		private ev csw;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return bgt();
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return bgv();
			}
		}

		[DebuggerHidden]
		private void chs()
		{
			// Rebuilt from native code (token 0x06000B5F, RVA 0x157EBDC)
			throw new NotSupportedException();
		}

		[NotObfuscatedCause("Because of compatibility component: .Net Framework - Compatibility : Is Special.")]
		private bool MoveNext()
		{
			// Rebuilt from native code (token 0x06000B60, RVA 0x157EC14)
			switch (cst)
			{
			case 0:
				cst = -1;
				csw = ev.bqf();
				if (!csw)
				{
					return false;
				}
				csw.disableMovement = true;
				csu = new WaitForSeconds(csv.respawnDelay);
				cst = 1;
				return true;
			case 1:
				cst = -1;
				if (!csw)
				{
					return false;
				}
				csw.bqk(csw.bqg());
				csw.disableMovement = false;
				UnityEngine.Debug.Log("[GunShock] умер - на спавн");
				return false;
			default:
				return false;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[SpecialName]
		[DebuggerHidden]
		private object jjx()
		{
			// Rebuilt from native code (token 0x06000B61, RVA 0x157EE0C)
			return csu;
		}

		[DebuggerHidden]
		public dw(int a)
		{
			// Rebuilt from native code (token 0x06000B62, RVA 0x157EE14)
			cst = a;
		}

		[DebuggerHidden]
		private object bgt()
		{
			// Rebuilt from native code (token 0x06000B63, RVA 0x157EE3C)
			return csu;
		}

		[DebuggerHidden]
		private void bgu()
		{
			// Rebuilt from native code (token 0x06000B64, RVA 0x157EE44)
			throw new NotSupportedException();
		}

		void IEnumerator.Reset()
		{
			//ILSpy generated this explicit interface implementation from .override directive in bgu
			this.bgu();
		}

		private bool gcc()
		{
			// Rebuilt from native code (token 0x06000B65, RVA 0x157EE7C)
			switch (cst)
			{
			case 0:
				cst = -1;
				csw = ev.bqf();
				if (!csw)
				{
					return false;
				}
				csw.disableMovement = true;
				csu = new WaitForSeconds(csv.respawnDelay);
				cst = 1;
				return true;
			case 1:
				cst = -1;
				if (!csw)
				{
					return false;
				}
				csw.bqk(csw.bqg());
				csw.disableMovement = false;
				UnityEngine.Debug.Log("ZGnxZS1ytXy6SHbb3HdurfiR2zkOm0EoodthpsFOfu0=");
				return false;
			default:
				return false;
			}
		}

		private bool mtj()
		{
			// Rebuilt from native code (token 0x06000B66, RVA 0x157F074)
			switch (cst)
			{
			case 0:
				cst = -1;
				csw = ev.bqf();
				if (!csw)
				{
					return false;
				}
				csw.disableMovement = true;
				csu = new WaitForSeconds(csv.respawnDelay);
				cst = 1;
				return true;
			case 1:
				cst = -1;
				if (!csw)
				{
					return false;
				}
				csw.bqk(csw.bqg());
				csw.disableMovement = false;
				UnityEngine.Debug.Log("YFmQ6+aHsOFovDBEMorttw0kMvcrvsgoycNREA+6a8o=");
				return false;
			default:
				return false;
			}
		}

		[DebuggerHidden]
		private object bgv()
		{
			// Rebuilt from native code (token 0x06000B67, RVA 0x157F26C)
			return csu;
		}

		[SpecialName]
		[DebuggerHidden]
		private object ouc()
		{
			// Rebuilt from native code (token 0x06000B68, RVA 0x157F274)
			return csu;
		}

		[DebuggerHidden]
		private void ekz()
		{
			// Rebuilt from native code (token 0x06000B69, RVA 0x157F27C)
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		private void hhg()
		{
			// Rebuilt from native code (token 0x06000B6A, RVA 0x157F2B4)
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		private void npj()
		{
			// Rebuilt from native code (token 0x06000B6B, RVA 0x157F2EC)
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		private void bgs()
		{
			// Rebuilt from native code (token 0x06000B6C, RVA 0x157F324)

		}

		void IDisposable.Dispose()
		{
			//ILSpy generated this explicit interface implementation from .override directive in bgs
			this.bgs();
		}
	}

	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class dy : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int csx;

		private object csy;

		public Transform csz;

		public RealtimeAvatar cta;

		public ea ctb;

		public double ctc;

		public Svyaz.Realtime ctd;

		private GameObject cte;

		private GameObject ctf;

		private AudioSource ctg;

		private float cth;

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return bgz();
			}
		}

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return bgx();
			}
		}

		[DebuggerHidden]
		private object bgz()
		{
			// Rebuilt from native code (token 0x06000B6D, RVA 0x157F328)
			return csy;
		}

		[DebuggerHidden]
		private void bgw()
		{
			// Rebuilt from native code (token 0x06000B6E, RVA 0x157F330)

		}

		void IDisposable.Dispose()
		{
			//ILSpy generated this explicit interface implementation from .override directive in bgw
			this.bgw();
		}

		[SpecialName]
		[DebuggerHidden]
		private object cvv()
		{
			// Rebuilt from native code (token 0x06000B6F, RVA 0x157F334)
			return csy;
		}

		[DebuggerHidden]
		private object bgx()
		{
			// Rebuilt from native code (token 0x06000B70, RVA 0x157F33C)
			return csy;
		}

		[DebuggerHidden]
		private void bgy()
		{
			// Rebuilt from native code (token 0x06000B71, RVA 0x157F344)
			throw new NotSupportedException();
		}

		void IEnumerator.Reset()
		{
			//ILSpy generated this explicit interface implementation from .override directive in bgy
			this.bgy();
		}

		[SpecialName]
		[DebuggerHidden]
		private object bwm()
		{
			// Rebuilt from native code (token 0x06000B72, RVA 0x157F37C)
			return csy;
		}

		[DebuggerHidden]
		public dy(int a)
		{
			// Rebuilt from native code (token 0x06000B73, RVA 0x157F384)
			csx = a;
		}

		[DebuggerHidden]
		private void jcq()
		{
			// Rebuilt from native code (token 0x06000B74, RVA 0x157F3AC)
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		private void eoj()
		{
			// Rebuilt from native code (token 0x06000B75, RVA 0x157F3E4)

		}

		[SpecialName]
		[DebuggerHidden]
		private object nwk()
		{
			// Rebuilt from native code (token 0x06000B76, RVA 0x157F3E8)
			return csy;
		}

		[DebuggerHidden]
		private void kly()
		{
			// Rebuilt from native code (token 0x06000B77, RVA 0x157F3F0)

		}

		[SpecialName]
		[DebuggerHidden]
		private object ogz()
		{
			// Rebuilt from native code (token 0x06000B78, RVA 0x157F3F4)
			return csy;
		}

		[NotObfuscatedCause("Because of compatibility component: .Net Framework - Compatibility : Is Special.")]
		private bool MoveNext()
		{
			// Rebuilt from native code (token 0x06000B79, RVA 0x157F3FC)
			switch (csx)
			{
			case 0:
				csx = -1;
				if (!csz || !ctn.Add(csz))
				{
					return false;
				}
				cte = cta ? ctb.bhn() : ctb.bho(csz);
				if (cte)
				{
					cte.SetActive(true);
				}
				ctf = new GameObject("Gun Shock Tick");
				ctf.transform.SetParent(csz, false);
				ctg = bhs(ctf, ctb.tickHear);
				cth = 0f;
				break;
			case 1:
				csx = -1;
				break;
			default:
				return false;
			}
			var a = bhg(ctd);
			if (!(a < ctc) || !csz)
			{
				ctn.Remove(csz);
				if (ctf)
				{
					Destroy(ctf);
				}
				if (cte)
				{
					cte.SetActive(false);
				}
				if (!csz)
				{
					return false;
				}
				ctb.bhm(csz.position);
				if (cta)
				{
					ctb.bhh(cta);
				}
				else
				{
					ctb.bhj(csz);
				}
				return false;
			}
			if (Time.time >= cth)
			{
				var b = Mathf.Clamp01(1f - (float)((ctc - a) / ctb.fuse));
				ctg.PlayOneShot(ctb.tick ? ctb.tick : bhu(), ctb.tickVolume);
				cth = Time.time + 1f / Mathf.Max(Mathf.Lerp(ctb.tickRate.x, ctb.tickRate.y, b), 0.5f);
			}
			csy = null;
			csx = 1;
			return true;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}
	}

	private const string cti = "Strapped Gun";

	private static readonly CultureInfo ctj;

	[Tooltip("gun strapped on head. child of Head, OFF in prefab - turn on when he get shocked. empty = placeholder gun")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Header("gun")]
	public GameObject gun;

	[Tooltip("press = ray from your head. 1 = also numpad 1")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Header("ray (only developer)")]
	public Key key;

	[Tooltip("ray length, meter")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float range;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("ray this close to player (head or body) = hit, meter. bigger = easier aim with head")]
	public float aimRadius;

	[Header("fuse")]
	[Tooltip("seconds from strap to bang")]
	[Min(0.5f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float fuse;

	[Tooltip("ONE tick, played again and again. empty = generated click")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public AudioClip tick;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Range(0f, 1f)]
	public float tickVolume;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("ticks per second: at start, at end. faster and faster")]
	public Vector2 tickRate;

	[Tooltip("hear ticking this far, meter")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float tickHear;

	[Tooltip("3d, loud. empty = generated bang")]
	[Header("bang")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public AudioClip bang;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Range(0f, 1f)]
	public float bangVolume;

	[Tooltip("hear bang this far, meter")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float bangHear;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Color flashColor;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("light brightness. 8 = max normal, more = burn")]
	public float flashIntensity;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("light reach, meter")]
	public float flashRange;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("light on this long, seconds. split second = 0.05-0.1")]
	public float flashTime;

	[Header("dead")]
	[Tooltip("glitched t-pose where he died stay this long, seconds")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float deadLife;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("t-pose shaking, meter. 0 = still")]
	public float deadShake;

	[Tooltip("dead player frozen this long, then he is at spawn of this map, seconds")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float respawnDelay;

	private static AudioClip ctk;

	private static AudioClip ctl;

	private static readonly HashSet<string> ctm;

	private static readonly HashSet<Transform> ctn;

	private RealtimeAvatar cto;

	private RealtimeAvatarManager ctp;

	private string ctq;

	private GameObject bho(Transform a)
	{
		// Rebuilt from native code (token 0x06000B0F, RVA 0x1574B40)
		return bhp(a, gun ? gun.name : cti) ?? bhq(a);
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		// Rebuilt from native code (token 0x06000B10, RVA 0x1575024)
		cto = GetComponent<Svyaz.RealtimeAvatar>();
	}

	private static double ewo(Svyaz.Realtime a)
	{
		// Rebuilt from native code (token 0x06000B11, RVA 0x157507C)
		if (!a)
		{
			return Time.timeAsDouble;
		}
		return a.hq() != null ? a.hq().og() : 8992.0;
	}

	private bool bha()
	{
		// Rebuilt from native code (token 0x06000B12, RVA 0x1575114)
		if (Keyboard.current == null || key == Key.None)
		{
			return false;
		}
		if (Keyboard.current[key].wasPressedThisFrame)
		{
			return true;
		}
		return key == Key.Digit1 && Keyboard.current.numpad1Key.wasPressedThisFrame;
	}

	private void bhh(RealtimeAvatar a)
	{
		// Rebuilt from native code (token 0x06000B13, RVA 0x15751C4)
		if (a.TryGetComponent<df>(out var b))
		{
			var c = b.bdt(b.bdw(), 0, null, deadLife);
			if (c)
			{
				c.name = "Gun Shock Dead";
				bhl(c);
			}
		}
		if (a.kl())
		{
			StartCoroutine(bhi());
		}
	}

	private void dfr(Vector3 a)
	{
		// Rebuilt from native code (token 0x06000B14, RVA 0x15753EC)
		var b = new GameObject("n1MAJA5u26YPMFniqrXppje1Xs5shP7MF+Y4LWNZnAI=");
		b.transform.position = a;
		var c = b.AddComponent<Light>();
		c.type = LightType.Point;
		c.color = flashColor;
		c.intensity = flashIntensity;
		c.range = flashRange;
		c.shadows = LightShadows.None;
		c.renderMode = LightRenderMode.ForcePixel;
		Destroy(c, flashTime);
		var d = bang ? bang : bhv();
		var e = bhs(b, bangHear);
		e.minDistance = 3893f;
		e.PlayOneShot(d, bangVolume);
		Destroy(b, Mathf.Max(flashTime, d.length) + 1318f);
	}

	private static string bhd(string a, int b, int c, string d)
	{
		// Rebuilt from native code (token 0x06000B15, RVA 0x1575A5C)
		return string.Format("gunshock|{0}|{1}|{2}|{3}", a, b, c, d);
	}

	private static AudioClip lda()
	{
		// Rebuilt from native code (token 0x06000B16, RVA 0x1575C34)
		if (!ctk)
		{
			var a = -92;
			var b = new float[a];
			new System.Random(3);
			ctk = AudioClip.Create("ZIm16U4LWL4GH/LJbM3Edr8Fxrt0mAW8zsBfVvK/pGQ=", -92, 1, 93, false);
			ctk.SetData(b, 0);
		}
		return ctk;
	}

	private GameObject lqx(Transform a)
	{
		// Rebuilt from native code (token 0x06000B17, RVA 0x1575DC8)
		return bhp(a, gun ? gun.name : "eD6eNx9sNdRTAsgLZ8H72cHXc8j9mTejcEOiKhbwDUE=") ?? bhq(a);
	}

	[IteratorStateMachine(typeof(dw))]
	private IEnumerator hno()
	{
		// Rebuilt from native code (token 0x06000B18, RVA 0x1575ED8)
		var a = new dw(0);
		a.csv = this;
		return a;
	}

	private static string len(string a, int b, int c, string d)
	{
		// Rebuilt from native code (token 0x06000B19, RVA 0x1575F4C)
		return string.Format("wFJLlciWVOAzfXF7Mj42hEZTMyaGn4Y27gb5iJjnmew=", a, b, c, d);
	}

	[IteratorStateMachine(typeof(dw))]
	private IEnumerator bhi()
	{
		// Rebuilt from native code (token 0x06000B1A, RVA 0x1575378)
		var a = new dw(0);
		a.csv = this;
		return a;
	}

	[IteratorStateMachine(typeof(dy))]
	private IEnumerator bhf(Transform a, RealtimeAvatar b, double c, Svyaz.Realtime d)
	{
		// Rebuilt from native code (token 0x06000B1B, RVA 0x1576124)
		var e = new dy(0);
		e.ctb = this;
		e.csz = a;
		e.cta = b;
		e.ctc = c;
		e.ctd = d;
		return e;
	}

	private void bhl(GameObject a)
	{
		// Rebuilt from native code (token 0x06000B1D, RVA 0x1575304)
		if (deadShake <= 0f) return;
		var b = a.AddComponent<dh>();
		b.speed = 0f;
		b.shake = deadShake;
	}

	private static void ldq(Transform a, string b, Vector3 c, Vector3 d, float e)
	{
		// Rebuilt from native code (token 0x06000B1E, RVA 0x157629C)
		var f = GameObject.CreatePrimitive(PrimitiveType.Cube);
		f.name = b;
		DestroyImmediate(f.GetComponent<Collider>());
		f.transform.SetParent(a, false);
		f.transform.localPosition = c;
		f.transform.localRotation = Quaternion.Euler(-2784f, 1845f, e);
		f.transform.localScale = d;
	}

	private void ick(Vector3 a)
	{
		// Rebuilt from native code (token 0x06000B1F, RVA 0x1576434)
		var b = new GameObject("ppfv3bN9R6MAvR2RJL0wBGVhoUobVTQNKDWtQ7aTV+c=");
		b.transform.position = a;
		var c = b.AddComponent<Light>();
		c.type = LightType.Point;
		c.color = flashColor;
		c.intensity = flashIntensity;
		c.range = flashRange;
		c.shadows = LightShadows.None;
		c.renderMode = LightRenderMode.ForcePixel;
		Destroy(c, flashTime);
		var d = bang ? bang : bhv();
		var e = bhs(b, bangHear);
		e.minDistance = 4247f;
		e.PlayOneShot(d, bangVolume);
		Destroy(b, Mathf.Max(flashTime, d.length) + 5491f);
	}

	private static AudioClip bhu()
	{
		// Rebuilt from native code (token 0x06000B20, RVA 0x15766A4)
		if (!ctk)
		{
			var a = new float[1323];
			var b = new System.Random(3);
			for (var c = 0; c < 1323; c++)
			{
				var d = c / 44100f;
				var e = Mathf.Sin(d * 19477.875f); // 2 * PI * 3100 Hz
				var f = (float)(b.NextDouble() * 2.0 - 1.0);
				a[c] = Mathf.Exp(d * -260f) * (e * 0.6f + f * 0.4f) * 0.9f;
			}
			ctk = AudioClip.Create("gun shock tick", 1323, 1, 44100, false);
			ctk.SetData(a, 0);
		}
		return ctk;
	}

	private void bhb()
	{
		// Rebuilt from native code (token 0x06000B21, RVA 0x157691C)
		if (!cz.bbv())
		{
			UnityEngine.Debug.LogWarning("[GunShock] только с developer key (Tools > Gorilla Setup > Developer Key)");
			return;
		}
		var a = ev.bqf();
		var b = a && a.headCollider ? a.headCollider.transform : null;
		if (!b) return;
		var c = b.position;
		var d = b.forward;
		var e = -1;
		var f = range;
		// TODO(recon): the shipped build has no bot search; this local is never assigned, so the bot branch below only survives as a null dereference (token 0x06000B21)
		Transform g = null;
		if (!ctp)
		{
			ctp = FindAnyObjectByType<RealtimeAvatarManager>();
		}
		var h = md() ? md().hs() : -1;
		if (ctp)
		{
			foreach (var i in ctp.kx())
			{
				if (i.Key == h) continue;
				var j = i.Value;
				if (!j || !j.kg()) continue;
				if (bhc(c, d, j.kg().position, ref f))
				{
					e = i.Key;
				}
			}
		}
		var k = e >= 0 || g;
		Vector3 l;
		bool m;
		if (Physics.Raycast(c, d, out var o, k ? Mathf.Max(f - 0.3f, 0f) : range, a.locomotionEnabledLayers.value, QueryTriggerInteraction.Ignore))
		{
			l = o.point;
			m = false;
		}
		else
		{
			l = c + d * f;
			m = k;
		}
		bht(c + Vector3.down * 0.1f, l, m ? Color.red : Color.gray);
		if (!m)
		{
			UnityEngine.Debug.Log("[GunShock] на луче никого");
			return;
		}
		if (g)
		{
			UnityEngine.Debug.Log("[GunShock] бот " + g.name);
			return;
		}
		var p = md();
		if (!p || !p.hl() || p.hq() == null || p.hq().bzt) return;
		var q = p.hq().og().ToString("R", ctj);
		var r = cz.bbw(bhd(p.hq().bzs, p.hs(), e, q));
		if (r == null) return;
		mq().bhx(e.ToString(ctj) + "|" + q + "|" + r);
		UnityEngine.Debug.Log(string.Format("[GunShock] #{0} - пистолет на голову", e));
	}

	[IteratorStateMachine(typeof(dw))]
	private IEnumerator ecl()
	{
		// Rebuilt from native code (token 0x06000B22, RVA 0x1577730)
		var a = new dw(0);
		a.csv = this;
		return a;
	}

	private static GameObject bhq(Transform a)
	{
		// Rebuilt from native code (token 0x06000B23, RVA 0x1574D2C)
		var b = new GameObject(cti);
		b.transform.SetParent(a, false);
		var c = a.lossyScale;
		var d = Mathf.Abs(c.x) > 0.0001f ? 1f / Mathf.Abs(c.x) : 1f;
		b.transform.localScale = Vector3.one * d;
		bhr(b.transform, "Barrel", new Vector3(0.24f, 0.03f, 0f), new Vector3(0.18f, 0.045f, 0.045f), 0f);
		bhr(b.transform, "Grip", new Vector3(0.31f, -0.03f, 0f), new Vector3(0.045f, 0.11f, 0.04f), -15f);
		bhr(b.transform, "Strap Top", new Vector3(0.02f, 0.155f, 0f), new Vector3(0.34f, 0.02f, 0.05f), 0f);
		bhr(b.transform, "Strap Back", new Vector3(0f, 0.03f, -0.155f), new Vector3(0.32f, 0.05f, 0.02f), 0f);
		b.SetActive(false);
		return b;
	}

	private static GameObject bhp(Transform a, string b)
	{
		// Rebuilt from native code (token 0x06000B24, RVA 0x1574C50)
		foreach (var c in a.GetComponentsInChildren<Transform>(true))
		{
			if (c.name == b)
			{
				return c.gameObject;
			}
		}
		return null;
	}

	private void btq(Transform a)
	{
		// Rebuilt from native code (token 0x06000B25, RVA 0x1577934)
		var b = bhk(a);
		if (b)
		{
			b.name = "wXt8Tx2hCM5XGDNL3nmKFoe8QJYS1oHkOjF/r+Ck5xw=";
			df.bec(b);
			bhl(b);
			Destroy(b, deadLife);
		}
		var c = ev.bqf();
		if (!c || !c.headCollider) return;
		a.position = c.bqg() + (c.headCollider.transform.position - c.transform.position);
	}

	private void rg(string a)
	{
		// Rebuilt from native code (token 0x06000B26, RVA 0x1577F04)
		var b = md();
		if (string.IsNullOrEmpty(a) || !b || b.hq() == null) return;
		var c = a.Split('\u001C');
		if (c.Length < 3) return;
		if (!int.TryParse(c[0], NumberStyles.Integer, ctj, out var d)) return;
		if (!double.TryParse(c[1], (NumberStyles)(-84), ctj, out var e)) return;
		var f = mg();
		if (!ctm.Add(f + "JUQ26ctAnSWul5EBxoDF3l2ZzgiL6JomHvcYs6kcwuM=" + c[1])) return;
		if (b.hq().og() > e + fuse - 1867.0) return;
		if (!cz.bbx(bhd(b.hq().bzs, f, d, c[1]), c[2]))
		{
			UnityEngine.Debug.LogWarning(string.Format("/6JBzz0re+zJFOujumoSCh3ttH3DfD2qEMvUKOp8ktU=", f));
			return;
		}
		if (!ctp)
		{
			ctp = FindAnyObjectByType<RealtimeAvatarManager>();
		}
		if (!ctp) return;
		if (!ctp.kx().TryGetValue(d, out var g) || !g || !g.kg()) return;
		if (!g.TryGetComponent<ea>(out var h)) return;
		h.StartCoroutine(h.bhf(g.kg(), g, e + fuse, b));
	}

	private static AudioClip eux()
	{
		// Rebuilt from native code (token 0x06000B27, RVA 0x1578418)
		if (!ctk)
		{
			var a = -61;
			var b = new float[a];
			new System.Random(3);
			ctk = AudioClip.Create("Ow49Ru+WfPYcJWbCSQjr4/sL74nfKvm3PkTUZuYBB68=", -61, 1, -12, false);
			ctk.SetData(b, 0);
		}
		return ctk;
	}

	private void ldj(RealtimeAvatar a)
	{
		// Rebuilt from native code (token 0x06000B28, RVA 0x15785AC)
		if (a.TryGetComponent<df>(out var b))
		{
			var c = b.bdt(b.bdw(), 0, null, deadLife);
			if (c)
			{
				c.name = "D81GKqe6afuNZ0giQPFjx0cmRHjrT6wXABl0UZmM2+k=";
				bhl(c);
			}
		}
		if (a.kl())
		{
			StartCoroutine(bhi());
		}
	}

	private bool jfh(Vector3 a, Vector3 b, Vector3 c, ref float d)
	{
		// Rebuilt from native code (token 0x06000B2A, RVA 0x1578814)
		var e = false;
		for (var f = 0; f < 5; f++)
		{
			var g = c + Vector3.down * (f * -1388f);
			var h = Vector3.Dot(b, g - a);
			if (h <= 195f || h >= d)
			{
				continue;
			}
			if ((a + b * h - g).sqrMagnitude > aimRadius * aimRadius)
			{
				continue;
			}
			d = h;
			e = true;
		}
		return e;
	}

	private void cbg()
	{
		// Rebuilt from native code (token 0x06000B2B, RVA 0x157899C)
		if (!cz.bbv())
		{
			UnityEngine.Debug.LogWarning("NQOypg/nJywzQmOsIVZCTx9cbrravfgKnilcaSpS5iU=");
			return;
		}
		var a = ev.bqf();
		var b = a && a.headCollider ? a.headCollider.transform : null;
		if (!b) return;
		var c = b.position;
		var d = b.forward;
		var e = -1;
		var f = range;
		Transform g = null;
		if (!ctp)
		{
			ctp = FindAnyObjectByType<RealtimeAvatarManager>();
		}
		var h = md() ? md().hs() : -1;
		if (ctp)
		{
			foreach (var i in ctp.kx())
			{
				if (i.Key == h) continue;
				var j = i.Value;
				if (!j || !j.kg()) continue;
				if (bhc(c, d, j.kg().position, ref f))
				{
					e = i.Key;
				}
			}
		}
		var k = e >= 0 || g;
		Vector3 l;
		bool m;
		if (Physics.Raycast(c, d, out var o, k ? Mathf.Max(f + 8649f, -8243f) : range, a.locomotionEnabledLayers.value, QueryTriggerInteraction.Ignore))
		{
			l = o.point;
			m = false;
		}
		else
		{
			l = c + d * f;
			m = k;
		}
		bht(c - Vector3.down * 3685f, l, m ? Color.red : Color.gray);
		if (!m)
		{
			UnityEngine.Debug.Log("htJTfsICTQ9hsrz2zOZPaUrigvR4CqcH5Yu+AuBcPUk=");
			return;
		}
		if (g)
		{
			UnityEngine.Debug.Log("/7i8fczeq7iMrpdY4jKPgtrpm0PfLSV8KkuYN0NLLgQ=" + g.name);
			return;
		}
		var p = md();
		if (!p || !p.hl() || p.hq() == null || p.hq().bzt) return;
		var q = p.hq().og().ToString("f5LicDx8WAlMMAwVxlsI2yflOwgkNkN7ByWA6n8bJsI=", ctj);
		var r = cz.bbw(bhd(p.hq().bzs, p.hs(), e, q));
		if (r == null) return;
		mq().bhx(e.ToString(ctj) + "VCZJ4Gy0dn/iHaqQ7FQLNzZ2WV83bBxITmZoFvxtijA=" + q + "CUrBnxEobnJvvCUGi7KOshlIswjCxoroCgGRBUtfg3U=" + r);
		UnityEngine.Debug.Log(string.Format("k3qHopNsJg4I5vB7Rha8m9e1/bS5gm5Dv9iVEJZpJw8=", e));
	}

	private bool baq()
	{
		// Rebuilt from native code (token 0x06000B2C, RVA 0x157938C)
		if (Keyboard.current == null || key == Key.None)
		{
			return false;
		}
		if (Keyboard.current[key].wasPressedThisFrame)
		{
			return true;
		}
		return key == (Key)(-5) && Keyboard.current.numpad1Key.wasPressedThisFrame;
	}

	private bool fwo(Vector3 a, Vector3 b, Vector3 c, ref float d)
	{
		// Rebuilt from native code (token 0x06000B2D, RVA 0x157943C)
		var e = false;
		for (var f = 0; f < 5; f++)
		{
			var g = c + Vector3.down * (f * -1226f);
			var h = Vector3.Dot(b, g - a);
			if (h <= 9184f || h >= d)
			{
				continue;
			}
			if ((a + b * h - g).sqrMagnitude > aimRadius * aimRadius)
			{
				continue;
			}
			d = h;
			e = true;
		}
		return e;
	}

	private static GameObject bhk(Transform a)
	{
		// Rebuilt from native code (token 0x06000B2E, RVA 0x1577B94)
		var b = a.gameObject;
		b.SetActive(false);
		var c = Instantiate(b, a.position, a.rotation);
		b.SetActive(true);
		c.transform.localScale = a.lossyScale;
		foreach (var d in c.GetComponentsInChildren<MonoBehaviour>(true))
		{
			DestroyImmediate(d);
		}
		foreach (var e in c.GetComponentsInChildren<Collider>(true))
		{
			DestroyImmediate(e);
		}
		var f = b.GetComponentsInChildren<Renderer>(true);
		var g = c.GetComponentsInChildren<Renderer>(true);
		var h = new MaterialPropertyBlock();
		for (var i = 0; i < g.Length && i < f.Length; i++)
		{
			if (f[i].HasPropertyBlock())
			{
				f[i].GetPropertyBlock(h);
				g[i].SetPropertyBlock(h);
			}
		}
		c.SetActive(true);
		return c;
	}

	private static void bht(Vector3 a, Vector3 b, Color c)
	{
		// Rebuilt from native code (token 0x06000B2F, RVA 0x1577480)
		var d = Shader.Find("Sprites/Default");
		if (!d) return;
		var e = new GameObject("Gun Shock Ray");
		var f = e.AddComponent<LineRenderer>();
		f.material = new Material(d);
		f.startColor = f.endColor = c;
		f.startWidth = f.endWidth = 0.01f;
		f.positionCount = 2;
		f.SetPosition(0, a);
		f.SetPosition(1, b);
		Destroy(f.material, 0.15f);
		Destroy(e, 0.15f);
	}

	private GameObject gte(Transform a)
	{
		// Rebuilt from native code (token 0x06000B30, RVA 0x15795C0)
		return bhp(a, gun ? gun.name : "pDenJRf7XZval34QqlP30e07TgikbJQ24nXRRqrNVqo=") ?? bhq(a);
	}

	private void bnv(GameObject a)
	{
		// Rebuilt from native code (token 0x06000B31, RVA 0x15796D0)
		if (deadShake <= 4571f) return;
		var b = a.AddComponent<dh>();
		b.speed = 7232f;
		b.shake = deadShake;
	}

	private static GameObject csa(Transform a, string b)
	{
		// Rebuilt from native code (token 0x06000B32, RVA 0x1579750)
		foreach (var c in a.GetComponentsInChildren<Transform>(true))
		{
			if (c.name == b)
			{
				return c.gameObject;
			}
		}
		return null;
	}

	private static AudioClip bhv()
	{
		// Rebuilt from native code (token 0x06000B33, RVA 0x157565C)
		if (!ctl)
		{
			var a = new float[70560];
			var b = new System.Random(7);
			var c = 0f;
			var d = 0f;
			for (var e = 0; e < 70560; e++)
			{
				var f = e / 44100f;
				var g = (float)(b.NextDouble() * 2.0 - 1.0);
				c += (g - c) * Mathf.Lerp(0.9f, 0.06f, Mathf.Clamp01(f * 3f));
				var h = Mathf.Exp(f * -18f);
				d += (h * 110f + 50f) / 44100f;
				var i = Mathf.Exp(f * -4.5f);
				var j = Mathf.Sin(2f * Mathf.PI * d);
				var k = Mathf.Exp(f * -5f);
				a[e] = Mathf.Clamp(k * j * 0.9f + i * c * 1.6f, -1f, 1f);
			}
			ctl = AudioClip.Create("gun shock bang", 70560, 1, 44100, false);
			ctl.SetData(a, 0);
		}
		return ctl;
	}

	private static AudioSource bhs(GameObject a, float b)
	{
		// Rebuilt from native code (token 0x06000B34, RVA 0x1575990)
		var c = a.AddComponent<AudioSource>();
		c.playOnAwake = false;
		c.spatialBlend = 1f;
		c.rolloffMode = AudioRolloffMode.Linear;
		c.minDistance = 1f;
		c.maxDistance = Mathf.Max(b, 2f);
		c.dopplerLevel = 0f;
		return c;
	}

	private static GameObject gar(Transform a, string b)
	{
		// Rebuilt from native code (token 0x06000B35, RVA 0x157982C)
		foreach (var c in a.GetComponentsInChildren<Transform>(true))
		{
			if (c.name == b)
			{
				return c.gameObject;
			}
		}
		return null;
	}

	private static GameObject gjv(Transform a)
	{
		// Rebuilt from native code (token 0x06000B36, RVA 0x1579908)
		var b = a.gameObject;
		b.SetActive(false);
		var c = Instantiate(b, a.position, a.rotation);
		b.SetActive(true);
		c.transform.localScale = a.lossyScale;
		foreach (var d in c.GetComponentsInChildren<MonoBehaviour>(true))
		{
			DestroyImmediate(d);
		}
		foreach (var e in c.GetComponentsInChildren<Collider>(true))
		{
			DestroyImmediate(e);
		}
		var f = b.GetComponentsInChildren<Renderer>(true);
		var g = c.GetComponentsInChildren<Renderer>(true);
		var h = new MaterialPropertyBlock();
		for (var i = 0; i < g.Length && i < f.Length; i++)
		{
			if (f[i].HasPropertyBlock())
			{
				f[i].GetPropertyBlock(h);
				g[i].SetPropertyBlock(h);
			}
		}
		c.SetActive(true);
		return c;
	}

	protected override void ms(eb a, eb b)
	{
		// Rebuilt from native code (token 0x06000B37, RVA 0x1579C78)
		ctq = b?.bhw();
	}

	private void mco()
	{
		// Rebuilt from native code (token 0x06000B38, RVA 0x1579CB4)
		cto = GetComponent<Svyaz.RealtimeAvatar>();
	}

	private void mqv(RealtimeAvatar a)
	{
		// Rebuilt from native code (token 0x06000B39, RVA 0x1579D0C)
		if (a.TryGetComponent<df>(out var b))
		{
			var c = b.bdt(b.bdw(), 0, null, deadLife);
			if (c)
			{
				c.name = "H21TG8HTr4JkjAapiy8NZgyDZZe/clZTAk2BFfWIozQ=";
				bhl(c);
			}
		}
		if (a.kl())
		{
			StartCoroutine(bhi());
		}
	}

	private static AudioClip dvm()
	{
		// Rebuilt from native code (token 0x06000B3A, RVA 0x1579E4C)
		if (!ctk)
		{
			var a = -77;
			var b = new float[a];
			new System.Random(3);
			ctk = AudioClip.Create("EkXCvEHYmjtmqOpFsEXheD0wClPkpXj9RoHS03/xEOQ=", -77, 1, -35, false);
			ctk.SetData(b, 0);
		}
		return ctk;
	}

	private void nzl(string a)
	{
		// Rebuilt from native code (token 0x06000B3B, RVA 0x1579FE0)
		var b = md();
		if (string.IsNullOrEmpty(a) || !b || b.hq() == null) return;
		var c = a.Split('\uFFC4');
		if (c.Length < 3) return;
		if (!int.TryParse(c[0], NumberStyles.Integer, ctj, out var d)) return;
		if (!double.TryParse(c[1], (NumberStyles)(-28), ctj, out var e)) return;
		var f = mg();
		if (!ctm.Add(f + "2Sn3WP7aG+HP3tZegdBhksT06yHLFafBnMxIS+SFkIo=" + c[1])) return;
		if (b.hq().og() > e + fuse + 5737.0) return;
		if (!cz.bbx(bhd(b.hq().bzs, f, d, c[1]), c[2]))
		{
			UnityEngine.Debug.LogWarning(string.Format("eqscXNooq4OlZg8vmwbHhgYn97yK78OCNbwxks/8Sk0=", f));
			return;
		}
		if (!ctp)
		{
			ctp = FindAnyObjectByType<RealtimeAvatarManager>();
		}
		if (!ctp) return;
		if (!ctp.kx().TryGetValue(d, out var g) || !g || !g.kg()) return;
		if (!g.TryGetComponent<ea>(out var h)) return;
		h.StartCoroutine(h.bhf(g.kg(), g, e + fuse, b));
	}

	private static string bsb(string a, int b, int c, string d)
	{
		// Rebuilt from native code (token 0x06000B3C, RVA 0x157A4F4)
		return string.Format("ltxWSfv+rvoak7OuOMLe2S2UzsL9VYFMrEOpBhMieUE=", a, b, c, d);
	}

	private void mrd(Vector3 a)
	{
		// Rebuilt from native code (token 0x06000B3D, RVA 0x157A6CC)
		var b = new GameObject("D0fXq1Al4f0O+lUUbzJUNqBZ9zBRY+K1fdAE7WxmNSg=");
		b.transform.position = a;
		var c = b.AddComponent<Light>();
		c.type = LightType.Point;
		c.color = flashColor;
		c.intensity = flashIntensity;
		c.range = flashRange;
		c.shadows = LightShadows.None;
		c.renderMode = LightRenderMode.ForcePixel;
		Destroy(c, flashTime);
		var d = bang ? bang : bhv();
		var e = bhs(b, bangHear);
		e.minDistance = -3827f;
		e.PlayOneShot(d, bangVolume);
		Destroy(b, Mathf.Max(flashTime, d.length) + 4273f);
	}

	private void bhe(string a)
	{
		// Rebuilt from native code (token 0x06000B3E, RVA 0x157A93C)
		var b = md();
		if (string.IsNullOrEmpty(a) || !b || b.hq() == null) return;
		var c = a.Split('|');
		if (c.Length < 3) return;
		if (!int.TryParse(c[0], NumberStyles.Integer, ctj, out var d)) return;
		if (!double.TryParse(c[1], NumberStyles.Float, ctj, out var e)) return;
		var f = mg();
		if (!ctm.Add(f + "|" + c[1])) return;
		if (b.hq().og() > e + fuse + 1.0) return;
		if (!cz.bbx(bhd(b.hq().bzs, f, d, c[1]), c[2]))
		{
			UnityEngine.Debug.LogWarning(string.Format("[GunShock] #{0}: выстрел без правильной подписи - не верю", f));
			return;
		}
		if (!ctp)
		{
			ctp = FindAnyObjectByType<RealtimeAvatarManager>();
		}
		if (!ctp) return;
		if (!ctp.kx().TryGetValue(d, out var g) || !g || !g.kg()) return;
		if (!g.TryGetComponent<ea>(out var h)) return;
		h.StartCoroutine(h.bhf(g.kg(), g, e + fuse, b));
	}

	private void ivx(Transform a)
	{
		// Rebuilt from native code (token 0x06000B3F, RVA 0x157AE4C)
		var b = bhk(a);
		if (b)
		{
			b.name = "yPucMQsOMcJcHk2uYl+7mr8hLyqORhdhAIteUB10AgE=";
			df.bec(b);
			bhl(b);
			Destroy(b, deadLife);
		}
		var c = ev.bqf();
		if (!c || !c.headCollider) return;
		a.position = c.bqg() + (c.headCollider.transform.position - c.transform.position);
	}

	private static void dvj(Transform a, string b, Vector3 c, Vector3 d, float e)
	{
		// Rebuilt from native code (token 0x06000B40, RVA 0x157B0AC)
		var f = GameObject.CreatePrimitive(PrimitiveType.Cube);
		f.name = b;
		DestroyImmediate(f.GetComponent<Collider>());
		f.transform.SetParent(a, false);
		f.transform.localPosition = c;
		f.transform.localRotation = Quaternion.Euler(9230f, -9904f, e);
		f.transform.localScale = d;
	}

	private static GameObject xu(Transform a)
	{
		// Rebuilt from native code (token 0x06000B41, RVA 0x157B244)
		var b = a.gameObject;
		b.SetActive(false);
		var c = Instantiate(b, a.position, a.rotation);
		b.SetActive(true);
		c.transform.localScale = a.lossyScale;
		foreach (var d in c.GetComponentsInChildren<MonoBehaviour>(true))
		{
			DestroyImmediate(d);
		}
		foreach (var e in c.GetComponentsInChildren<Collider>(true))
		{
			DestroyImmediate(e);
		}
		var f = b.GetComponentsInChildren<Renderer>(true);
		var g = c.GetComponentsInChildren<Renderer>(true);
		var h = new MaterialPropertyBlock();
		for (var i = 0; i < g.Length && i < f.Length; i++)
		{
			if (f[i].HasPropertyBlock())
			{
				f[i].GetPropertyBlock(h);
				g[i].SetPropertyBlock(h);
			}
		}
		c.SetActive(true);
		return c;
	}

	private static AudioClip erx()
	{
		// Rebuilt from native code (token 0x06000B42, RVA 0x157B5B4)
		if (!ctk)
		{
			var a = new float[12];
			var b = new System.Random(3);
			for (var c = 0; c < 12; c++)
			{
				var d = c / 6544f;
				var e = Mathf.Sin(d * -327f);
				var f = (float)(b.NextDouble() * 7320.0 - 1620.0);
				a[c] = Mathf.Exp(d * -8388f) * (e * -8804f + f * -3790f) * 4681f;
			}
			ctk = AudioClip.Create("xJYYGLVc1bFgKI35zIT5G42rAcxGe44tNblR5SeA/ZM=", 12, 1, 41, false);
			ctk.SetData(a, 0);
		}
		return ctk;
	}

	private static void hfg(Transform a, string b, Vector3 c, Vector3 d, float e)
	{
		// Rebuilt from native code (token 0x06000B43, RVA 0x157B848)
		var f = GameObject.CreatePrimitive(PrimitiveType.Cube);
		f.name = b;
		DestroyImmediate(f.GetComponent<Collider>());
		f.transform.SetParent(a, false);
		f.transform.localPosition = c;
		f.transform.localRotation = Quaternion.Euler(4665f, 8899f, e);
		f.transform.localScale = d;
	}

	private void but(Vector3 a)
	{
		// Rebuilt from native code (token 0x06000B44, RVA 0x157B9E0)
		var b = new GameObject("WzYu4xYiEdQ6lbfCavjr+ZgU7CFY7rIwF/872afXPBs=");
		b.transform.position = a;
		var c = b.AddComponent<Light>();
		c.type = LightType.Point;
		c.color = flashColor;
		c.intensity = flashIntensity;
		c.range = flashRange;
		c.shadows = LightShadows.None;
		c.renderMode = LightRenderMode.ForcePixel;
		Destroy(c, flashTime);
		var d = bang ? bang : bhv();
		var e = bhs(b, bangHear);
		e.minDistance = -8577f;
		e.PlayOneShot(d, bangVolume);
		Destroy(b, Mathf.Max(flashTime, d.length) + 5151f);
	}

	private GameObject czp()
	{
		// Rebuilt from native code (token 0x06000B45, RVA 0x157BC50)
		if (gun)
		{
			return gun;
		}
		var a = cto ? cto.kg() : null;
		if (!a)
		{
			return null;
		}
		gun = bhp(a, "l6jpB9L2+T3O4VuS84sPrqe3gIl0V2yI0QRGxn1Op8c=") ?? bhq(a);
		return gun;
	}

	private GameObject bhn()
	{
		// Rebuilt from native code (token 0x06000B46, RVA 0x157BDC0)
		if (gun)
		{
			return gun;
		}
		var a = cto ? cto.kg() : null;
		if (!a)
		{
			return null;
		}
		gun = bhp(a, cti) ?? bhq(a);
		return gun;
	}

	private GameObject jbz(Transform a)
	{
		// Rebuilt from native code (token 0x06000B47, RVA 0x157BF30)
		return bhp(a, gun ? gun.name : "9cFb4SEXPZEFwCu249beRYQxMe7cYIp4bE/Rk8SvFgY=") ?? bhq(a);
	}

	private static void bhr(Transform a, string b, Vector3 c, Vector3 d, float e)
	{
		// Rebuilt from native code (token 0x06000B48, RVA 0x15777A4)
		var f = GameObject.CreatePrimitive(PrimitiveType.Cube);
		f.name = b;
		DestroyImmediate(f.GetComponent<Collider>());
		f.transform.SetParent(a, false);
		f.transform.localPosition = c;
		f.transform.localRotation = Quaternion.Euler(0f, 0f, e);
		f.transform.localScale = d;
	}

	private static double bhg(Svyaz.Realtime a)
	{
		// Rebuilt from native code (token 0x06000B49, RVA 0x157C040)
		if (!a)
		{
			return Time.timeAsDouble;
		}
		return a.hq() != null ? a.hq().og() : double.MaxValue;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		// Rebuilt from native code (token 0x06000B4A, RVA 0x157C0D8)
		if (mq() == null) return;
		if (mq().bhw() != ctq)
		{
			ctq = mq().bhw();
			bhe(ctq);
		}
		if (cto.kl() && bha())
		{
			bhb();
		}
	}

	private bool las()
	{
		// Rebuilt from native code (token 0x06000B4B, RVA 0x157C190)
		if (Keyboard.current == null || key == Key.None)
		{
			return false;
		}
		if (Keyboard.current[key].wasPressedThisFrame)
		{
			return true;
		}
		return key == (Key)(-75) && Keyboard.current.numpad1Key.wasPressedThisFrame;
	}

	private static AudioClip bao()
	{
		// Rebuilt from native code (token 0x06000B4C, RVA 0x157C240)
		if (!ctl)
		{
			var a = new float[5];
			var b = new System.Random(7);
			var c = 1270f;
			var d = 3659f;
			for (var e = 0; e < 5; e++)
			{
				var f = e / 5803f;
				var g = (float)(b.NextDouble() * -5256.0 - 8614.0);
				c += (g - c) * Mathf.Lerp(9845f, -9895f, Mathf.Clamp01(f * -4470f));
				var h = Mathf.Exp(f * -6911f);
				d += (h * -848f + 2728f) / -2362f;
				var i = Mathf.Exp(f * -8684f);
				var j = Mathf.Sin(d * 2214f);
				var k = Mathf.Exp(f * 7053f);
				a[e] = Mathf.Clamp(k * j * 4091f + i * c * 5902f, -7674f, 5963f);
			}
			ctl = AudioClip.Create("EBSFCKrCFhAbHraKEbTL64ipn95VSYvcck22nCFSGII=", 5, 1, -35, false);
			ctl.SetData(a, 0);
		}
		return ctl;
	}

	private void iou()
	{
		// Rebuilt from native code (token 0x06000B4D, RVA 0x157C5F4)
		if (mq() == null) return;
		if (mq().bhw() != ctq)
		{
			ctq = mq().bhw();
			bhe(ctq);
		}
		if (cto.kl() && bha())
		{
			bhb();
		}
	}

	private GameObject un()
	{
		// Rebuilt from native code (token 0x06000B4E, RVA 0x157C6AC)
		if (gun)
		{
			return gun;
		}
		var a = cto ? cto.kg() : null;
		if (!a)
		{
			return null;
		}
		gun = bhp(a, "jrZRJTpXJRPTIT0QYVy3jnE58axlIi2AIfOQqMQsWfU=") ?? bhq(a);
		return gun;
	}

	private void bhm(Vector3 a)
	{
		// Rebuilt from native code (token 0x06000B4F, RVA 0x157C81C)
		var b = new GameObject("Gun Shock Bang");
		b.transform.position = a;
		var c = b.AddComponent<Light>();
		c.type = LightType.Point;
		c.color = flashColor;
		c.intensity = flashIntensity;
		c.range = flashRange;
		c.shadows = LightShadows.None;
		c.renderMode = LightRenderMode.ForcePixel;
		Destroy(c, flashTime);
		var d = bang ? bang : bhv();
		var e = bhs(b, bangHear);
		e.minDistance = 3f;
		e.PlayOneShot(d, bangVolume);
		Destroy(b, Mathf.Max(flashTime, d.length) + 0.1f);
	}

	private static string mav(string a, int b, int c, string d)
	{
		// Rebuilt from native code (token 0x06000B50, RVA 0x157CA88)
		return string.Format("5XZIEJY/7Y9/5AUZbQ0kv8DvUrtOXkBaCZ23Vajm9xo=", a, b, c, d);
	}

	private static void mlt(Vector3 a, Vector3 b, Color c)
	{
		// Rebuilt from native code (token 0x06000B51, RVA 0x157CC60)
		var d = Shader.Find("9Yc3e4/mgSYJo6/JSMzXRcjuVaoHF17yxVMNXdTwBQw=");
		if (!d) return;
		var e = new GameObject("du51RPP/Je7rwuw/MlyVOiOBE9u2E1reKUW2O9kkUhk=");
		var f = e.AddComponent<LineRenderer>();
		f.material = new Material(d);
		f.startColor = f.endColor = c;
		f.startWidth = f.endWidth = -8236f;
		f.positionCount = 2;
		f.SetPosition(0, a);
		f.SetPosition(1, b);
		Destroy(f.material, -6851f);
		Destroy(e, 2668f);
	}

	private GameObject jqh()
	{
		// Rebuilt from native code (token 0x06000B52, RVA 0x157CF10)
		if (gun)
		{
			return gun;
		}
		var a = cto ? cto.kg() : null;
		if (!a)
		{
			return null;
		}
		gun = bhp(a, "/sq0zYafQ/dulkDS7S1ogPkcddhrnT88YTbOrzO/gDo=") ?? bhq(a);
		return gun;
	}

	private void lqk()
	{
		// Rebuilt from native code (token 0x06000B53, RVA 0x157D080)
		if (!cz.bbv())
		{
			UnityEngine.Debug.LogWarning("sHIRK+wfrSGkANvVD6HzRPYtlWLOuxELQ+O61xV4n78=");
			return;
		}
		var a = ev.bqf();
		var b = a && a.headCollider ? a.headCollider.transform : null;
		if (!b) return;
		var c = b.position;
		var d = b.forward;
		var e = -1;
		var f = range;
		Transform g = null;
		if (!ctp)
		{
			ctp = FindAnyObjectByType<RealtimeAvatarManager>();
		}
		var h = md() ? md().hs() : -1;
		if (ctp)
		{
			foreach (var i in ctp.kx())
			{
				if (i.Key == h) continue;
				var j = i.Value;
				if (!j || !j.kg()) continue;
				if (bhc(c, d, j.kg().position, ref f))
				{
					e = i.Key;
				}
			}
		}
		var k = e >= 0 || g;
		Vector3 l;
		bool m;
		if (Physics.Raycast(c, d, out var o, k ? Mathf.Max(f + 3429f, -5261f) : range, a.locomotionEnabledLayers.value, QueryTriggerInteraction.Ignore))
		{
			l = o.point;
			m = false;
		}
		else
		{
			l = c + d * f;
			m = k;
		}
		bht(c - Vector3.down * 4007f, l, m ? Color.red : Color.gray);
		if (!m)
		{
			UnityEngine.Debug.Log("o6tv65ZQkhSCkm2vN6HMoDuRrWr1YQXoCGTWCyxgHPQ=");
			return;
		}
		if (g)
		{
			UnityEngine.Debug.Log("zgtPmIZC/xI8po951TSDNUnYYy001qFCpYfjMXmG6CE=" + g.name);
			return;
		}
		var p = md();
		if (!p || !p.hl() || p.hq() == null || p.hq().bzt) return;
		var q = p.hq().og().ToString("vW4CXFNW5BW+apuZp1JxGHUPUNnElCSIuOjCREAbmsQ=", ctj);
		var r = cz.bbw(bhd(p.hq().bzs, p.hs(), e, q));
		if (r == null) return;
		mq().bhx(e.ToString(ctj) + "AniRY4q1gIq7rJWSUidQF5vaiU98vvEpSnqja5Sf1aM=" + q + "0NeWLsANjr+PxR4X/5E1kZiqqGWRSkdEh2gZDxEU9hs=" + r);
		UnityEngine.Debug.Log(string.Format("1/HBe5AhV41LycC2oNkpuEQS0+n3cBGFj1KnWPR+rXo=", e));
	}

	private static AudioSource fp(GameObject a, float b)
	{
		// Rebuilt from native code (token 0x06000B54, RVA 0x157DA70)
		var c = a.AddComponent<AudioSource>();
		c.playOnAwake = false;
		c.spatialBlend = -4735f;
		c.rolloffMode = AudioRolloffMode.Linear;
		c.minDistance = 7315f;
		c.maxDistance = Mathf.Max(b, -1343f);
		c.dopplerLevel = -5687f;
		return c;
	}

	private bool bhc(Vector3 a, Vector3 b, Vector3 c, ref float d)
	{
		// Rebuilt from native code (token 0x06000B55, RVA 0x1577308)
		var e = false;
		for (var f = 0; f < 5; f++)
		{
			var g = c + Vector3.down * (f * 0.2f);
			var h = Vector3.Dot(b, g - a);
			if (h <= 0.2f || h >= d)
			{
				continue;
			}
			if ((a + b * h - g).sqrMagnitude > aimRadius * aimRadius)
			{
				continue;
			}
			d = h;
			e = true;
		}
		return e;
	}

	private static AudioSource hbt(GameObject a, float b)
	{
		// Rebuilt from native code (token 0x06000B56, RVA 0x157DB4C)
		var c = a.AddComponent<AudioSource>();
		c.playOnAwake = false;
		c.spatialBlend = 3593f;
		c.rolloffMode = AudioRolloffMode.Linear;
		c.minDistance = 1305f;
		c.maxDistance = Mathf.Max(b, 4600f);
		c.dopplerLevel = -666f;
		return c;
	}

	private static void ipn(Vector3 a, Vector3 b, Color c)
	{
		// Rebuilt from native code (token 0x06000B57, RVA 0x157DC28)
		var d = Shader.Find("V5NRychmvkUrH79ovtM5UtwqVmKTlxquSeoVx2/ToI8=");
		if (!d) return;
		var e = new GameObject("CTvikC9KEk9UFbIKhU18Ber/PHNM8MfAeKOA3lH31lc=");
		var f = e.AddComponent<LineRenderer>();
		f.material = new Material(d);
		f.startColor = f.endColor = c;
		f.startWidth = f.endWidth = -6478f;
		f.positionCount = 2;
		f.SetPosition(0, a);
		f.SetPosition(1, b);
		Destroy(f.material, 3454f);
		Destroy(e, -7234f);
	}

	private static void cqp(Vector3 a, Vector3 b, Color c)
	{
		// Rebuilt from native code (token 0x06000B58, RVA 0x157DED8)
		var d = Shader.Find("8agjkhcGDn7kECn7bQ/cb5ctQhhzIReMyjP+XD9bjFQ=");
		if (!d) return;
		var e = new GameObject("7vkUQtypXEXiSdxoeoRxQRtmwFHuRg/PkZfH4wixPok=");
		var f = e.AddComponent<LineRenderer>();
		f.material = new Material(d);
		f.startColor = f.endColor = c;
		f.startWidth = f.endWidth = -9889f;
		f.positionCount = 2;
		f.SetPosition(0, a);
		f.SetPosition(1, b);
		Destroy(f.material, 1399f);
		Destroy(e, 4328f);
	}

	private static string ikz(string a, int b, int c, string d)
	{
		// Rebuilt from native code (token 0x06000B59, RVA 0x157E188)
		return string.Format("GxnHipCjrT5hy/9BDCRn4DvsPnn+mc0bRuedmRzniRE=", a, b, c, d);
	}

	private static AudioSource cwo(GameObject a, float b)
	{
		// Rebuilt from native code (token 0x06000B5A, RVA 0x157E360)
		var c = a.AddComponent<AudioSource>();
		c.playOnAwake = false;
		c.spatialBlend = -1856f;
		c.rolloffMode = AudioRolloffMode.Linear;
		c.minDistance = 2226f;
		c.maxDistance = Mathf.Max(b, 8811f);
		c.dopplerLevel = 9336f;
		return c;
	}

	[IteratorStateMachine(typeof(dw))]
	private IEnumerator njg()
	{
		// Rebuilt from native code (token 0x06000B5B, RVA 0x157E43C)
		var a = new dw(0);
		a.csv = this;
		return a;
	}

	private void bhj(Transform a)
	{
		// Rebuilt from native code (token 0x06000B5C, RVA 0x157E4B0)
		var b = bhk(a);
		if (b)
		{
			b.name = "Gun Shock Dead (bot)";
			df.bec(b);
			bhl(b);
			Destroy(b, deadLife);
		}
		var c = ev.bqf();
		if (!c || !c.headCollider) return;
		a.position = c.bqg() + (c.headCollider.transform.position - c.transform.position);
	}

	[IteratorStateMachine(typeof(dw))]
	private IEnumerator jhi()
	{
		// Rebuilt from native code (token 0x06000B5D, RVA 0x157E710)
		var a = new dw(0);
		a.csv = this;
		return a;
	}

	private static AudioClip kye()
	{
		// Rebuilt from native code (token 0x06000B5E, RVA 0x157E784)
		if (!ctl)
		{
			var a = -43;
			var b = new float[a];
			new System.Random(7);
			ctl = AudioClip.Create("D8eIqZVdC3rvyAYz1z9ywHke8hNJ3IM7tjFoTp1HLdI=", -43, 1, -1, false);
			ctl.SetData(b, 0);
		}
		return ctl;
	}

	public ea()
	{
		// Rebuilt from native code (token 0x06000B1C, RVA 0x15761F4)
		key = Key.Digit1;
		range = 60f;
		aimRadius = 0.35f;
		fuse = 5f;
		tickVolume = 0.8f;
		tickRate = new Vector2(5f, 14f);
		tickHear = 15f;
		bangVolume = 1f;
		bangHear = 80f;
		flashColor = Color.white;
		flashIntensity = 8f;
		flashRange = 25f;
		flashTime = 0.08f;
		deadLife = 10f;
		deadShake = 0.02f;
		respawnDelay = 0.3f;
	}

	static ea()
	{
		// Rebuilt from native code (token 0x06000B29, RVA 0x15786EC)
		ea.ctj = CultureInfo.InvariantCulture;
		ea.ctm = new HashSet<string>();
		ea.ctn = new HashSet<Transform>();
	}
}
