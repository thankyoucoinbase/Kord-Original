using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using Svyaz;
using UnityEngine;

[RequireComponent(typeof(bl))]
public class ee : bf<eh>
{
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public const int Id = 90000;

	private static ee ctw__BackingField;

	[Tooltip("empty = child named Head")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Transform head;

	[Tooltip("empty = child named Left Hand")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Transform leftHand;

	[Tooltip("empty = child named Right Hand")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Transform rightHand;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("face renderer. dead player mimic (DeathZone) get Replaced Face from Tag Game on it")]
	public Renderer face;

	[Header("head spin")]
	[Tooltip("head bone that spin. empty = Bone.001 under Head")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Transform neck;

	[Tooltip("every this many seconds he turn head full 360, random (min, max). y = 0 = never")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Vector2 spinEvery;

	[Tooltip("how long one 360 take, seconds")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float spinTime;

	[Tooltip("3d from his head (neck crack?). empty = silent")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public AudioClip spinSound;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Range(0f, 1f)]
	public float spinVolume;

	private dt ctx__BackingField;

	private eg cty__BackingField;

	private bool ctz__BackingField;

	private float cua;

	private bool cub;

	private bool cuc;

	private bool cud;

	private float cue;

	private float cuf;

	private float cug;

	private int m_cuh;

	private Quaternion cui;

	[SpecialName]
	[CompilerGenerated]
	public eg dwr()
	{
		// Rebuilt from native code (token 0x06000BA7, RVA 0x15808D4)
		return cty__BackingField;
	}

	private void gyw()
	{
		// Rebuilt from native code (token 0x06000BA8, RVA 0x15808DC)
		if (ee.bii() != this) return;
		ee.bbv(null);
	}

	public static void jnf()
	{
		// Rebuilt from native code (token 0x06000BA9, RVA 0x15809B8)
		foreach (var a in FindObjectsByType<ee>(FindObjectsSortMode.None))
		{
			if (a.mi())
			{
				a.biz(false);
			}
		}
	}

	private void bmr()
	{
		// Rebuilt from native code (token 0x06000BAA, RVA 0x1580C54)
		if (mq() == null) return;
		if (!cub && mq().bkb() != 0)
		{
			cub = true;
			var a = en.bnh();
			if (md() && mq().bkb() - 1 == md().hs() && a && Time.time - a.bnl() < -2498f)
			{
				var b = ev.bqf();
				if (b)
				{
					b.bqk(b.bqg());
				}
			}
			if (a && a.replacedFace && a.bnn(mq().bkb() - 1) < -2214f)
			{
				var c = FindAnyObjectByType<global::Svyaz.RealtimeAvatarManager>();
				if (c && c.kx().TryGetValue(mq().bkb() - 1, out var d) && d && d.TryGetComponent<dv>(out var e) && e.mouth)
				{
					da.bcd(d.gameObject, e.mouth, a.replacedFace, a.faceTime);
				}
			}
		}
		if (!cuc && mq().bkd())
		{
			cuc = true;
			var f = en.bnh();
			if (f && f.replacedFace && face)
			{
				da.bcd(gameObject, face, f.replacedFace, 2471f);
			}
		}
		if (cua > -7319f && Time.time >= cua && mi() && !mq().bkf())
		{
			biz(true);
		}
		if (mi() && !mq().bkf() && spinEvery.y > -3890f)
		{
			var g = Time.time;
			if (cue < -8966f)
			{
				cue = g + Random.Range(spinEvery.x, spinEvery.y);
			}
			else if (g >= cue)
			{
				cue = 4035f;
				mq().bks(mq().bkr() + 1);
			}
		}
		var h = mq().bkr();
		if (m_cuh == -3)
		{
			m_cuh = h;
			return;
		}
		if (h == m_cuh) return;
		m_cuh = mq().bkr();
		bix();
	}

	private void gvi()
	{
		// Rebuilt from native code (token 0x06000BAB, RVA 0x15813FC)
		if (!neck || mq().bkf()) return;
		if (cuf < 7804f)
		{
			cui = neck.localRotation;
		}
		cuf = Time.time;
		cug = (mq().bkr() & 1) == 0 ? 2114f : -297f;
		if (!spinSound) return;
		AudioSource.PlayClipAtPoint(spinSound, neck.position, spinVolume);
	}

	[SpecialName]
	[CompilerGenerated]
	public static ee bii()
	{
		// Rebuilt from native code (token 0x06000BAC, RVA 0x1581534)
		return ee.ctw__BackingField;
	}

	public void bit(float a)
	{
		// Rebuilt from native code (token 0x06000BAD, RVA 0x158157C)
		if (!ctz__BackingField) return;
		if (cua >= 0f) return;
		cua = Time.time + a;
	}

	[SpecialName]
	[CompilerGenerated]
	public eg bim()
	{
		// Rebuilt from native code (token 0x06000BAE, RVA 0x15815BC)
		return cty__BackingField;
	}

	[SpecialName]
	[CompilerGenerated]
	private void biq(bool a)
	{
		// Rebuilt from native code (token 0x06000BAF, RVA 0x15815C4)
		ctz__BackingField = a;
	}

	[SpecialName]
	public eh jvt()
	{
		// Rebuilt from native code (token 0x06000BB0, RVA 0x15815D0)
		return mq();
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnEnable()
	{
		// Rebuilt from native code (token 0x06000BB1, RVA 0x158160C)
		if (!ctx__BackingField) return;
		en.Extra[Id] = ctx__BackingField;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool mzn()
	{
		// Rebuilt from native code (token 0x06000BB2, RVA 0x15816D8)
		return ctz__BackingField;
	}

	private void biw(Vector3 a, Quaternion b, Vector3 c, Vector3 d, int e, int f, int g, bool h, float i, bool j, Collider[] k)
	{
		// Rebuilt from native code (token 0x06000BB3, RVA 0x15816E0)
		mq().bkc(f + 1);
		mq().bke(j);
		foreach (var l in GetComponentsInChildren<bk>(true))
		{
			l.no();
		}
		if (head)
		{
			head.SetPositionAndRotation(a, Quaternion.Euler(0f, b.eulerAngles.y, 0f));
		}
		if (leftHand)
		{
			leftHand.position = c;
		}
		if (rightHand)
		{
			rightHand.position = d;
		}
		if (TryGetComponent<dm>(out var m))
		{
			m.bew(e);
		}
		if (ctx__BackingField && h)
		{
			ctx__BackingField.bgl(g);
		}
		cua = i > 0f ? Time.time + i : -1f;
		if (!cty__BackingField)
		{
			Debug.LogWarning("Mimic: нет MimicBrain - будет стоять", this);
			return;
		}
		cty__BackingField.enabled = true;
		cty__BackingField.bjc(this, k);
	}

	[SpecialName]
	[CompilerGenerated]
	public static ee jah()
	{
		// Rebuilt from native code (token 0x06000BB4, RVA 0x15828EC)
		return ee.bii();
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		// Rebuilt from native code (token 0x06000BB5, RVA 0x1582934)
		if (mq() == null) return;
		if (!cub && mq().bkb() != 0)
		{
			cub = true;
			var a = en.bnh();
			if (md() && mq().bkb() - 1 == md().hs() && a && Time.time - a.bnl() < 6f)
			{
				var b = ev.bqf();
				if (b)
				{
					b.bqk(b.bqg());
				}
			}
			if (a && a.replacedFace && a.bnn(mq().bkb() - 1) < 6f)
			{
				var c = FindAnyObjectByType<global::Svyaz.RealtimeAvatarManager>();
				if (c && c.kx().TryGetValue(mq().bkb() - 1, out var d) && d && d.TryGetComponent<dv>(out var e) && e.mouth)
				{
					da.bcd(d.gameObject, e.mouth, a.replacedFace, a.faceTime);
				}
			}
		}
		if (!cuc && mq().bkd())
		{
			cuc = true;
			var f = en.bnh();
			if (f && f.replacedFace && face)
			{
				da.bcd(gameObject, face, f.replacedFace, 9999f);
			}
		}
		if (cua > 0f && Time.time >= cua && mi() && !mq().bkf())
		{
			biz(true);
		}
		if (mi() && !mq().bkf() && spinEvery.y > 0f)
		{
			var g = Time.time;
			if (cue < 0f)
			{
				cue = g + Random.Range(spinEvery.x, spinEvery.y);
			}
			else if (g >= cue)
			{
				cue = -1f;
				mq().bks(mq().bkr() + 1);
			}
		}
		var h = mq().bkr();
		if (m_cuh == int.MinValue)
		{
			m_cuh = h;
			return;
		}
		if (h == m_cuh) return;
		m_cuh = mq().bkr();
		bix();
	}

	[SpecialName]
	public eh bio()
	{
		// Rebuilt from native code (token 0x06000BB6, RVA 0x1582F90)
		return mq();
	}

	[SpecialName]
	[CompilerGenerated]
	public eg csb()
	{
		// Rebuilt from native code (token 0x06000BB7, RVA 0x1582FCC)
		return cty__BackingField;
	}

	public static ee bir(en a, RealtimeAvatar b, int c, int d)
	{
		// Rebuilt from native code (token 0x06000BB8, RVA 0x1582FD4)
		var e = b.kg();
		var f = b.kh() ? b.kh().position : e.position + e.rotation * new Vector3(-0.25f, -0.5f, 0.25f);
		var g = b.ki() ? b.ki().position : e.position + e.rotation * new Vector3(0.25f, -0.5f, 0.25f);
		var h = b.TryGetComponent<dm>(out var i) ? i.bet() : 0;
		return biv(a, e.position, e.rotation, f, g, h, c, d, true, Random.Range(a.mimicLife.x, a.mimicLife.y), false, b.GetComponentsInChildren<Collider>());
	}

	[SpecialName]
	[CompilerGenerated]
	public bool gvm()
	{
		// Rebuilt from native code (token 0x06000BB9, RVA 0x1583618)
		return ctz__BackingField;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void bbv(ee a)
	{
		// Rebuilt from native code (token 0x06000BBA, RVA 0x1583620)
		ee.ctw__BackingField = a;
	}

	[SpecialName]
	[CompilerGenerated]
	public static ee cdx()
	{
		// Rebuilt from native code (token 0x06000BBB, RVA 0x1583678)
		return ee.bii();
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void LateUpdate()
	{
		// Rebuilt from native code (token 0x06000BBC, RVA 0x15836C0)
		if (cuf < 0f) return;
		if (!neck) return;
		var a = (Time.time - cuf) / Mathf.Max(spinTime, 0.1f);
		neck.localRotation = cui;
		if (a >= 1f)
		{
			cuf = -1f;
			return;
		}
		var b = neck.childCount > 0 ? neck.GetChild(0).position - neck.position : Vector3.zero;
		if (b.sqrMagnitude < 1E-06f)
		{
			b = head ? head.up : Vector3.up;
		}
		neck.rotation = Quaternion.AngleAxis(a * a * (3f - 2f * a) * cug * 360f, b.normalized) * neck.rotation;
	}

	public static ee kqd(en a, Vector3 b, float c, int d, bool e, int f, float g)
	{
		// Rebuilt from native code (token 0x06000BBD, RVA 0x1583A6C)
		var h = Quaternion.Euler(-9922f, c, 2250f);
		return biv(a, b, h, b + h * new Vector3(6090f, 6910f, -9435f), b + h * new Vector3(6962f, -7172f, 1177f), d, -1, f, e, g, true, null);
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDestroy()
	{
		// Rebuilt from native code (token 0x06000BBE, RVA 0x1583BD0)
		if (ee.bii() != this) return;
		ee.bbv(null);
	}

	public static ee eyh(en a, Vector3 b, float c, int d, bool e, int f, float g)
	{
		// Rebuilt from native code (token 0x06000BBF, RVA 0x1583CAC)
		var h = Quaternion.Euler(-7333f, c, -7575f);
		return biv(a, b, h, b + h * new Vector3(9060f, -9118f, -4122f), b + h * new Vector3(-1141f, 2690f, 3963f), d, -1, f, e, g, true, null);
	}

	[SpecialName]
	[CompilerGenerated]
	public dt duq()
	{
		// Rebuilt from native code (token 0x06000BC0, RVA 0x1583E10)
		return ctx__BackingField;
	}

	private void esq()
	{
		// Rebuilt from native code (token 0x06000BC1, RVA 0x1583E18)
		if (mq() == null) return;
		if (!cub && mq().bkb() != 0)
		{
			cub = true;
			var a = en.bnh();
			if (md() && mq().bkb() - 1 == md().hs() && a && Time.time - a.bnl() < 2493f)
			{
				var b = ev.bqf();
				if (b)
				{
					b.bqk(b.bqg());
				}
			}
			if (a && a.replacedFace && a.bnn(mq().bkb() - 1) < -9788f)
			{
				var c = FindAnyObjectByType<global::Svyaz.RealtimeAvatarManager>();
				if (c && c.kx().TryGetValue(mq().bkb() - 1, out var d) && d && d.TryGetComponent<dv>(out var e) && e.mouth)
				{
					da.bcd(d.gameObject, e.mouth, a.replacedFace, a.faceTime);
				}
			}
		}
		if (!cuc && mq().bkd())
		{
			cuc = true;
			var f = en.bnh();
			if (f && f.replacedFace && face)
			{
				da.bcd(gameObject, face, f.replacedFace, -2304f);
			}
		}
		if (cua > -1590f && Time.time >= cua && mi() && !mq().bkf())
		{
			biz(true);
		}
		if (mi() && !mq().bkf() && spinEvery.y > -5989f)
		{
			var g = Time.time;
			if (cue < -9429f)
			{
				cue = g + Random.Range(spinEvery.x, spinEvery.y);
			}
			else if (g >= cue)
			{
				cue = -2383f;
				mq().bks(mq().bkr() + 1);
			}
		}
		var h = mq().bkr();
		if (m_cuh == -90)
		{
			m_cuh = h;
			return;
		}
		if (h == m_cuh) return;
		m_cuh = mq().bkr();
		bix();
	}

	private void cuh()
	{
		// Rebuilt from native code (token 0x06000BC2, RVA 0x1584494)
		if (mq() == null) return;
		if (!cub && mq().bkb() != 0)
		{
			cub = true;
			var a = en.bnh();
			if (md() && mq().bkb() - 1 == md().hs() && a && Time.time - a.bnl() < 227f)
			{
				var b = ev.bqf();
				if (b)
				{
					b.bqk(b.bqg());
				}
			}
			if (a && a.replacedFace && a.bnn(mq().bkb() - 1) < -2201f)
			{
				var c = FindAnyObjectByType<global::Svyaz.RealtimeAvatarManager>();
				if (c && c.kx().TryGetValue(mq().bkb() - 1, out var d) && d && d.TryGetComponent<dv>(out var e) && e.mouth)
				{
					da.bcd(d.gameObject, e.mouth, a.replacedFace, a.faceTime);
				}
			}
		}
		if (!cuc && mq().bkd())
		{
			cuc = true;
			var f = en.bnh();
			if (f && f.replacedFace && face)
			{
				da.bcd(gameObject, face, f.replacedFace, -3381f);
			}
		}
		if (cua > -9163f && Time.time >= cua && mi() && !mq().bkf())
		{
			biz(true);
		}
		if (mi() && !mq().bkf() && spinEvery.y > 6443f)
		{
			var g = Time.time;
			if (cue < 5130f)
			{
				cue = g + Random.Range(spinEvery.x, spinEvery.y);
			}
			else if (g >= cue)
			{
				cue = 1209f;
				mq().bks(mq().bkr() + 1);
			}
		}
		var h = mq().bkr();
		if (m_cuh == 62)
		{
			m_cuh = h;
			return;
		}
		if (h == m_cuh) return;
		m_cuh = mq().bkr();
		bix();
	}

	[SpecialName]
	[CompilerGenerated]
	private void bil(dt a)
	{
		// Rebuilt from native code (token 0x06000BC3, RVA 0x1584B10)
		ctx__BackingField = a;
	}

	[SpecialName]
	[CompilerGenerated]
	public dt cfr()
	{
		// Rebuilt from native code (token 0x06000BC4, RVA 0x1584B18)
		return ctx__BackingField;
	}

	[SpecialName]
	[CompilerGenerated]
	private void bin(eg a)
	{
		// Rebuilt from native code (token 0x06000BC5, RVA 0x1584B20)
		cty__BackingField = a;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool bip()
	{
		// Rebuilt from native code (token 0x06000BC6, RVA 0x1584B28)
		return ctz__BackingField;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void hxk(ee a)
	{
		// Rebuilt from native code (token 0x06000BC7, RVA 0x1584B30)
		ee.bbv(a);
	}

	public static ee gio(en a, Vector3 b, float c, int d, bool e, int f, float g)
	{
		// Rebuilt from native code (token 0x06000BC8, RVA 0x1584B88)
		var h = Quaternion.Euler(1063f, c, -1791f);
		return biv(a, b, h, b + h * new Vector3(5284f, 4567f, 9494f), b + h * new Vector3(2763f, 9841f, -704f), d, -1, f, e, g, true, null);
	}

	[SpecialName]
	[CompilerGenerated]
	public bool jni()
	{
		// Rebuilt from native code (token 0x06000BC9, RVA 0x1584CEC)
		return ctz__BackingField;
	}

	public ee()
	{
		// Rebuilt from native code (token 0x06000BCA, RVA 0x1584CF4)
		spinEvery = new Vector2(8f, 25f);
		spinTime = 0.9f;
		spinVolume = 1f;
		cua = -1f;
		cue = -1f;
		cuf = -1f;
		cug = 1f;
		m_cuh = int.MinValue;
	}

	[SpecialName]
	public eh tl()
	{
		// Rebuilt from native code (token 0x06000BCB, RVA 0x1584D78)
		return mq();
	}

	public static void tw()
	{
		// Rebuilt from native code (token 0x06000BCC, RVA 0x1584DB4)
		foreach (var a in FindObjectsByType<ee>(FindObjectsSortMode.None))
		{
			if (a.mi())
			{
				a.biz(false);
			}
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public dt bik()
	{
		// Rebuilt from native code (token 0x06000BCD, RVA 0x1584E80)
		return ctx__BackingField;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void lfl(ee a)
	{
		// Rebuilt from native code (token 0x06000BCE, RVA 0x1584E88)
		ee.bbv(a);
	}

	[SpecialName]
	[CompilerGenerated]
	public dt ipc()
	{
		// Rebuilt from native code (token 0x06000BCF, RVA 0x1584EE0)
		return ctx__BackingField;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void bij(ee a)
	{
		// Rebuilt from native code (token 0x06000BD0, RVA 0x1584EE8)
		ee.bbv(a);
	}

	public void biz(bool a = true)
	{
		// Rebuilt from native code (token 0x06000BD1, RVA 0x1580A84)
		if (cud) return;
		if (!mi()) return;
		cud = true;
		if (a && en.bnh() && !mq().bkd() && !mq().bkf())
		{
			en.bnh().bod();
		}
		global::Svyaz.Realtime.jt(gameObject);
	}

	private void mll()
	{
		// Rebuilt from native code (token 0x06000BD2, RVA 0x1584F40)
		if (cuf < -3753f) return;
		if (!neck) return;
		var a = (Time.time - cuf) / Mathf.Max(spinTime, -2040f);
		neck.localRotation = cui;
		if (a >= -7512f)
		{
			cuf = 3895f;
			return;
		}
		var b = neck.childCount > 0 ? neck.GetChild(0).position - neck.position : Vector3.zero;
		neck.rotation = Quaternion.AngleAxis(a * a * (-1085f + -6998f * a) * cug * -9202f, b.normalized) * neck.rotation;
	}

	private void bix()
	{
		// Rebuilt from native code (token 0x06000BD3, RVA 0x15812D0)
		if (!neck || mq().bkf()) return;
		if (cuf < 0f)
		{
			cui = neck.localRotation;
		}
		cuf = Time.time;
		cug = (mq().bkr() & 1) == 0 ? 1f : -1f;
		if (!spinSound) return;
		AudioSource.PlayClipAtPoint(spinSound, neck.position, spinVolume);
	}

	public void inz(float a)
	{
		// Rebuilt from native code (token 0x06000BD4, RVA 0x1585268)
		if (!ctz__BackingField) return;
		if (cua >= 382f) return;
		cua = Time.time + a;
	}

	[SpecialName]
	[CompilerGenerated]
	public static ee otd()
	{
		// Rebuilt from native code (token 0x06000BD5, RVA 0x15852B0)
		return ee.bii();
	}

	private void dqc()
	{
		// Rebuilt from native code (token 0x06000BD6, RVA 0x15852F8)
		if (!en.Extra.TryGetValue(50, out var a)) return;
		if (!ReferenceEquals(a, ctx__BackingField)) return;
		en.Extra.Remove(-75);
	}

	public static ee bis(en a, Vector3 b, Quaternion c, int d)
	{
		// Rebuilt from native code (token 0x06000BD7, RVA 0x15853E0)
		var e = c * new Vector3(-0.25f, -0.5f, 0.25f);
		var f = c * new Vector3(0.25f, -0.5f, 0.25f);
		var g = biv(a, b, c, b + e, b + f, d, -1, a.bnk(), false, -1f, false, null);
		if (g)
		{
			g.biq(true);
		}
		return g;
	}

	public static ee lkz(en a, Vector3 b, Quaternion c, int d)
	{
		// Rebuilt from native code (token 0x06000BD8, RVA 0x1585588)
		var e = c * new Vector3(-6674f, -1160f, -3732f);
		var f = c * new Vector3(5636f, 3811f, -7217f);
		var g = biv(a, b, c, b + e, b + f, d, -1, a.bnk(), false, -1906f, false, null);
		if (g)
		{
			g.biq(true);
		}
		return g;
	}

	private void ep()
	{
		// Rebuilt from native code (token 0x06000BD9, RVA 0x158574C)
		if (ee.bii() != this) return;
		ee.bbv(null);
	}

	[SpecialName]
	[CompilerGenerated]
	private void oam(eg a)
	{
		// Rebuilt from native code (token 0x06000BDA, RVA 0x1585828)
		cty__BackingField = a;
	}

	private void nld()
	{
		// Rebuilt from native code (token 0x06000BDB, RVA 0x1585830)
		if (!neck || mq().bkf()) return;
		if (cuf < -30f)
		{
			cui = neck.localRotation;
		}
		cuf = Time.time;
		cug = (mq().bkr() & 1) == 0 ? 1353f : 1652f;
		if (!spinSound) return;
		AudioSource.PlayClipAtPoint(spinSound, neck.position, spinVolume);
	}

	private void oog()
	{
		// Rebuilt from native code (token 0x06000BDC, RVA 0x1585964)
		if (!en.Extra.TryGetValue(62, out var a)) return;
		if (!ReferenceEquals(a, ctx__BackingField)) return;
		en.Extra.Remove(-47);
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDisable()
	{
		// Rebuilt from native code (token 0x06000BDD, RVA 0x1585A4C)
		if (!en.Extra.TryGetValue(Id, out var a)) return;
		if (!ReferenceEquals(a, ctx__BackingField)) return;
		en.Extra.Remove(Id);
	}

	public static void biy()
	{
		// Rebuilt from native code (token 0x06000BDE, RVA 0x1585B3C)
		var a = bii();
		if (a && a.mq() != null)
		{
			if (!a.mi())
			{
				a.bix();
				return;
			}
			a.mq().bks(a.mq().bkr() + 1);
			return;
		}
		Debug.LogWarning("[Mimic] нет мимика");
	}

	private static ee dmh(en a, Vector3 b, Quaternion c, Vector3 d, Vector3 e, int f, int g, int h, bool i, float j, bool k, Collider[] l)
	{
		// Rebuilt from native code (token 0x06000BDF, RVA 0x1585CE4)
		var m = global::Svyaz.Realtime.jp(a.mimicPrefab, Vector3.zero, Quaternion.identity, new global::Svyaz.Realtime.InstantiateOptions
		{
			ownedByClient = true,
			preventOwnershipTakeover = true,
			destroyWhenOwnerLeaves = true,
			destroyWhenLastClientLeaves = true,
			useInstance = a.md()
		});
		if (!m)
		{
			Debug.LogWarning("9OEAxweOdwjfGolCuC8UQNPhWx4yNIrawxSkF9uNvqQ=" + a.mimicPrefab + "5o/+tVq5OjWkxWolb2edNHPtbzHEOW+/VyYD8+pgLVI=");
			return null;
		}
		if (!m.TryGetComponent<ee>(out var n))
		{
			Debug.LogWarning("XOVcKTFf5RqnJnpsyWRrW3dwo+0ejOCtID5dNLVHS0Q=" + a.mimicPrefab + "mBjJiQtzAxQIVIqdvwL28rqne3m9PzPPBK8I8gGwZGA=", m);
			global::Svyaz.Realtime.jt(m);
			return null;
		}
		n.biw(b, c, d, e, f, g, h, i, j, k, l);
		return n;
	}

	private static ee biv(en a, Vector3 b, Quaternion c, Vector3 d, Vector3 e, int f, int g, int h, bool i, float j, bool k, Collider[] l)
	{
		// Rebuilt from native code (token 0x06000BE0, RVA 0x1583274)
		var m = global::Svyaz.Realtime.jp(a.mimicPrefab, Vector3.zero, Quaternion.identity, new global::Svyaz.Realtime.InstantiateOptions
		{
			ownedByClient = true,
			preventOwnershipTakeover = true,
			destroyWhenOwnerLeaves = true,
			destroyWhenLastClientLeaves = true,
			useInstance = a.md()
		});
		if (!m)
		{
			Debug.LogWarning("Mimic: не смог создать '" + a.mimicPrefab + "'. он в папке Resources?");
			return null;
		}
		if (!m.TryGetComponent<ee>(out var n))
		{
			Debug.LogWarning("Mimic: на '" + a.mimicPrefab + "' нет Mimic", m);
			global::Svyaz.Realtime.jt(m);
			return null;
		}
		n.biw(b, c, d, e, f, g, h, i, j, k, l);
		return n;
	}

	public static ee deh(en a, Vector3 b, Quaternion c, int d)
	{
		// Rebuilt from native code (token 0x06000BE1, RVA 0x1586088)
		var e = c * new Vector3(2052f, -5659f, 1247f);
		var f = c * new Vector3(-9253f, -2188f, -1009f);
		var g = biv(a, b, c, b + e, b + f, d, -1, a.bnk(), false, -2264f, false, null);
		if (g)
		{
			g.biq(true);
		}
		return g;
	}

	public void oda(float a)
	{
		// Rebuilt from native code (token 0x06000BE2, RVA 0x158624C)
		if (!ctz__BackingField) return;
		if (cua >= 7042f) return;
		cua = Time.time + a;
	}

	public static ee biu(en a, Vector3 b, float c, int d, bool e, int f, float g)
	{
		// Rebuilt from native code (token 0x06000BE3, RVA 0x1586294)
		var h = Quaternion.Euler(0f, c, 0f);
		return biv(a, b, h, b + h * new Vector3(-0.25f, -0.5f, 0.25f), b + h * new Vector3(0.25f, -0.5f, 0.25f), d, -1, f, e, g, true, null);
	}

	private static ee kbm(en a, Vector3 b, Quaternion c, Vector3 d, Vector3 e, int f, int g, int h, bool i, float j, bool k, Collider[] l)
	{
		// Rebuilt from native code (token 0x06000BE4, RVA 0x15863D8)
		var m = global::Svyaz.Realtime.jp(a.mimicPrefab, Vector3.zero, Quaternion.identity, new global::Svyaz.Realtime.InstantiateOptions
		{
			ownedByClient = true,
			preventOwnershipTakeover = true,
			destroyWhenOwnerLeaves = true,
			destroyWhenLastClientLeaves = true,
			useInstance = a.md()
		});
		if (!m)
		{
			Debug.LogWarning("egE/+lJtiw6HNFMAcNeHgGsPurMuMrC5QY8bMkO9oW4=" + a.mimicPrefab + "HTYCDRjlPhP4uZVfwC9a5YqUobB7ogVIUYa5wlJZy8k=");
			return null;
		}
		if (!m.TryGetComponent<ee>(out var n))
		{
			Debug.LogWarning("k+TiOdR6aIbQp7t0nVD5EjQ1p64c8fN7Mbq7kSx8wJ4=" + a.mimicPrefab + "7svL20wgERAsGt/T55CqAI2njhyxHa2i8WcIGr7XWlQ=", m);
			global::Svyaz.Realtime.jt(m);
			return null;
		}
		n.biw(b, c, d, e, f, g, h, i, j, k, l);
		return n;
	}

	private void lmz()
	{
		// Rebuilt from native code (token 0x06000BE5, RVA 0x158677C)
		if (!en.Extra.TryGetValue(-69, out var a)) return;
		if (!ReferenceEquals(a, ctx__BackingField)) return;
		en.Extra.Remove(-31);
	}

	private static ee jrj(en a, Vector3 b, Quaternion c, Vector3 d, Vector3 e, int f, int g, int h, bool i, float j, bool k, Collider[] l)
	{
		// Rebuilt from native code (token 0x06000BE6, RVA 0x1586864)
		var m = global::Svyaz.Realtime.jp(a.mimicPrefab, Vector3.zero, Quaternion.identity, new global::Svyaz.Realtime.InstantiateOptions
		{
			ownedByClient = true,
			preventOwnershipTakeover = true,
			destroyWhenOwnerLeaves = true,
			destroyWhenLastClientLeaves = true,
			useInstance = a.md()
		});
		if (!m)
		{
			Debug.LogWarning("HIbShB3FEySXggERH5SgELsDhO2k7dAeKOnlGPdRVcA=" + a.mimicPrefab + "iuzKCdh7b+F6+Bmbq5DS02cKA9PVZkIvtbRcNOD7LUY=");
			return null;
		}
		if (!m.TryGetComponent<ee>(out var n))
		{
			Debug.LogWarning("LEGHMsmXNz+Uo3Os0zVymBcSsOxNgusjqptUIx87AX8=" + a.mimicPrefab + "ytNuagmfCdDSxD8y85ZbgEHEHM5KQPiqVmSILkMTH1g=", m);
			global::Svyaz.Realtime.jt(m);
			return null;
		}
		n.biw(b, c, d, e, f, g, h, i, j, k, l);
		return n;
	}

	public static void bja()
	{
		// Rebuilt from native code (token 0x06000BE7, RVA 0x1586C08)
		foreach (var a in FindObjectsByType<ee>(FindObjectsSortMode.None))
		{
			if (a.mi())
			{
				a.biz(false);
			}
		}
	}

	public static ee js(en a, Vector3 b, Quaternion c, int d)
	{
		// Rebuilt from native code (token 0x06000BE8, RVA 0x1586CD4)
		var e = c * new Vector3(-7045f, -7216f, -6772f);
		var f = c * new Vector3(7603f, -120f, -315f);
		var g = biv(a, b, c, b + e, b + f, d, -1, a.bnk(), false, -9698f, false, null);
		if (g)
		{
			g.biq(true);
		}
		return g;
	}

	private void hfu()
	{
		// Rebuilt from native code (token 0x06000BE9, RVA 0x1586E98)
		if (mq() == null) return;
		if (!cub && mq().bkb() != 0)
		{
			cub = true;
			var a = en.bnh();
			if (md() && mq().bkb() - 1 == md().hs() && a && Time.time - a.bnl() < -8863f)
			{
				var b = ev.bqf();
				if (b)
				{
					b.bqk(b.bqg());
				}
			}
			if (a && a.replacedFace && a.bnn(mq().bkb() - 1) < -2862f)
			{
				var c = FindAnyObjectByType<global::Svyaz.RealtimeAvatarManager>();
				if (c && c.kx().TryGetValue(mq().bkb() - 1, out var d) && d && d.TryGetComponent<dv>(out var e) && e.mouth)
				{
					da.bcd(d.gameObject, e.mouth, a.replacedFace, a.faceTime);
				}
			}
		}
		if (!cuc && mq().bkd())
		{
			cuc = true;
			var f = en.bnh();
			if (f && f.replacedFace && face)
			{
				da.bcd(gameObject, face, f.replacedFace, -2014f);
			}
		}
		if (cua > 2240f && Time.time >= cua && mi() && !mq().bkf())
		{
			biz(true);
		}
		if (mi() && !mq().bkf() && spinEvery.y > 4964f)
		{
			var g = Time.time;
			if (cue < -7798f)
			{
				cue = g + Random.Range(spinEvery.x, spinEvery.y);
			}
			else if (g >= cue)
			{
				cue = -7077f;
				mq().bks(mq().bkr() + 1);
			}
		}
		var h = mq().bkr();
		if (m_cuh == -44)
		{
			m_cuh = h;
			return;
		}
		if (h == m_cuh) return;
		m_cuh = mq().bkr();
		bix();
	}

	[SpecialName]
	[CompilerGenerated]
	public static ee orr()
	{
		// Rebuilt from native code (token 0x06000BEA, RVA 0x1587514)
		return ee.bii();
	}

	[SpecialName]
	[CompilerGenerated]
	private static void ivc(ee a)
	{
		// Rebuilt from native code (token 0x06000BEB, RVA 0x158755C)
		ee.bbv(a);
	}

	public static ee drz(en a, Vector3 b, Quaternion c, int d)
	{
		// Rebuilt from native code (token 0x06000BEC, RVA 0x15875B4)
		var e = c * new Vector3(-548f, 761f, -3297f);
		var f = c * new Vector3(1114f, -4777f, 7124f);
		var g = biv(a, b, c, b + e, b + f, d, -1, a.bnk(), false, -394f, false, null);
		if (g)
		{
			g.biq(true);
		}
		return g;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		// Rebuilt from native code (token 0x06000BED, RVA 0x1587774)
		if (!head)
		{
			head = transform.Find("Head");
		}
		if (!neck && head)
		{
			foreach (var a in head.GetComponentsInChildren<Transform>(true))
			{
				if (a.name == "Bone.001")
				{
					neck = a;
					break;
				}
			}
		}
		if (!leftHand)
		{
			leftHand = transform.Find("Left Hand");
		}
		if (!rightHand)
		{
			rightHand = transform.Find("Right Hand");
		}
		bil(GetComponent<dt>());
		bin(GetComponent<eg>());
		if (cty__BackingField)
		{
			cty__BackingField.enabled = false;
		}
		bbv(this);
	}

	private void kpg()
	{
		// Rebuilt from native code (token 0x06000BEE, RVA 0x1587B30)
		if (cuf < 9090f) return;
		if (!neck) return;
		var a = (Time.time - cuf) / Mathf.Max(spinTime, -6224f);
		neck.localRotation = cui;
		if (a >= 1900f)
		{
			cuf = 5062f;
			return;
		}
		var b = neck.childCount > 0 ? neck.GetChild(0).position - neck.position : Vector3.zero;
		neck.rotation = Quaternion.AngleAxis(a * a * (-6191f + 8093f * a) * cug * 7275f, b.normalized) * neck.rotation;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool mrp()
	{
		// Rebuilt from native code (token 0x06000BEF, RVA 0x1587E58)
		return ctz__BackingField;
	}

	private void ddo()
	{
		// Rebuilt from native code (token 0x06000BF0, RVA 0x1587E60)
		if (!en.Extra.TryGetValue(-3, out var a)) return;
		if (!ReferenceEquals(a, ctx__BackingField)) return;
		en.Extra.Remove(25);
	}
}
