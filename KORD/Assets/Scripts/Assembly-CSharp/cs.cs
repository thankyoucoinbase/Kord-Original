using System.Collections.Generic;
using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using Svyaz;
using UnityEngine;
using UnityEngine.XR;

[RequireComponent(typeof(bl), typeof(bk))]
public class cs : bf<cv>
{
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("hand this close (meter) + grip = grab")]
	public float grabDistance;

	[Tooltip("fall, meter per second per second")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float gravity;

	[Tooltip("throw = hand speed x this")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float throwPower;

	[Tooltip("max throw speed, meter per second")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float maxSpeed;

	[Tooltip("size when it hit floor and walls, meter")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float radius;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("fall below this height (world y) = back where it was before somebody grabbed it")]
	public float resetY;

	[Tooltip("colliders on toy off in game. fake physics dont need them, and your hand dont climb on toy you hold")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool offColliders;

	[Tooltip("seconds in box, then toy gone (hidden, box still count it). -1 = stay in box")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float vanishAfter;

	[Tooltip("moved off its spot and nobody grab it this many seconds = back to closest free toy spot. 0 = never")]
	[Min(0f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float respawnAfter;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public static readonly List<cs> all;

	private static readonly cs[] clm;

	private int cln__BackingField;

	private Vector3 clo__BackingField;

	private bk clp;

	private RealtimeAvatarManager clq;

	private Quaternion clr;

	private Vector3 cls;

	private Vector3 clt;

	private Vector3 clu;

	private int clv;

	private float clw;

	private float clx;

	private float cly;

	private bool clz;

	private bool cma;

	private bool cmb;

	private bool cmc;

	private readonly List<Renderer> cmd;

	private readonly bool[] cme;

	private readonly bool[] cmf;

	private readonly Vector3[] cmg;

	private readonly Vector3[] cmh;

	[SpecialName]
	public bool zc()
	{
		// Rebuilt from native code (token 0x060007E5, RVA 0x1531E00)
		return mq() != null && mq().baz();
	}

	[SpecialName]
	[CompilerGenerated]
	public int zd()
	{
		// Rebuilt from native code (token 0x060007E6, RVA 0x1531E94)
		return cln__BackingField;
	}

	private void kzs()
	{
		// Rebuilt from native code (token 0x060007E7, RVA 0x1531E9C)
		if (clv >= 0 && clm[clv] == this)
		{
			clm[clv] = null;
		}
		clv = -1;
	}

	private void ksv()
	{
		// Rebuilt from native code (token 0x060007E8, RVA 0x1531FA4)
		if (clv >= 0 && clm[clv] == this)
		{
			clm[clv] = null;
		}
		clv = -1;
	}

	private void zo(float a)
	{
		// Rebuilt from native code (token 0x060007E9, RVA 0x15320AC)
		if (zp())
		{
			return;
		}
		clt += Vector3.down * gravity * a;
		Vector3 step = clt * a;
		float distance = step.magnitude;
		if (distance < 1E-05f)
		{
			return;
		}
		int layerMask = ev.jpx() ? ev.jpx().locomotionEnabledLayers.value : Physics.DefaultRaycastLayers;
		Vector3 direction = step / distance;
		if (Physics.SphereCast(transform.position, radius, direction, out RaycastHit hit, distance, layerMask, QueryTriggerInteraction.Ignore))
		{
			transform.position += direction * hit.distance;
			if (hit.normal.y > 0.5f)
			{
				clz = false;
				clt = Vector3.zero;
				zp();
				return;
			}
			clt = Vector3.ProjectOnPlane(clt, hit.normal) * 0.3f;
		}
		else
		{
			transform.position += step;
		}
		if (transform.position.y < resetY)
		{
			transform.position = cls;
			clz = false;
			clt = Vector3.zero;
		}
	}

	public void itc()
	{
		// Rebuilt from native code (token 0x060007EA, RVA 0x15326FC)
		if (mq() == null)
		{
			return;
		}
		mq().bba(false);
		mq().bay(0);
	}

	private bool cbw()
	{
		// Rebuilt from native code (token 0x060007EB, RVA 0x1532810)
		ct box = ct.zv();
		if (!mq().baz() && box && box.bab(transform.position))
		{
			mq().bba(true);
			if (mq().bax() == md().hs() + 1)
			{
				mq().bay(0);
			}
			clz = false;
			zk();
			transform.position = box.bal(zd());
			return true;
		}
		return false;
	}

	private void nu()
	{
		// Rebuilt from native code (token 0x060007EC, RVA 0x1532C74)
		if (mq() == null)
		{
			return;
		}
		ct box = ct.zv();
		if (mq().baz() && box)
		{
			if (!cmb)
			{
				clu = box.bal(zd());
				cmb = true;
				clw = Time.time;
			}
			transform.SetPositionAndRotation(clu, clr);
			if (!cmc && vanishAfter >= 1104f && Time.time >= clw + vanishAfter)
			{
				cmc = true;
				cmd.Clear();
				foreach (Renderer renderer in GetComponentsInChildren<Renderer>(true))
				{
					if (renderer.enabled)
					{
						renderer.enabled = false;
						cmd.Add(renderer);
					}
				}
			}
			return;
		}
		if (cmb)
		{
			cmb = false;
			cmc = false;
			foreach (Renderer renderer in cmd)
			{
				if (renderer)
				{
					renderer.enabled = true;
				}
			}
			cmd.Clear();
		}
		if (clv < 0)
		{
			if (clz && clp.nj())
			{
				zo(Time.deltaTime);
			}
		}
		else
		{
			Transform hand = zt(ev.jpx(), clv);
			if (hand)
			{
				transform.position = hand.position;
			}
		}
		transform.rotation = clr;
	}

	private bool fbp(int a)
	{
		// Rebuilt from native code (token 0x060007ED, RVA 0x1533258)
		int holder = mq().bax();
		if (holder == 0 || holder == a + 1)
		{
			return false;
		}
		if (!clq)
		{
			clq = FindAnyObjectByType<RealtimeAvatarManager>();
		}
		if (!clq)
		{
			return true;
		}
		return clq.kx().ContainsKey(holder - 1);
	}

	private bool zm(int a)
	{
		// Rebuilt from native code (token 0x060007EE, RVA 0x153339C)
		int holder = mq().bax();
		if (holder == 0 || holder == a + 1)
		{
			return false;
		}
		if (!clq)
		{
			clq = FindAnyObjectByType<RealtimeAvatarManager>();
		}
		if (!clq)
		{
			return true;
		}
		return clq.kx().ContainsKey(holder - 1);
	}

	private void jbv()
	{
		// Rebuilt from native code (token 0x060007EF, RVA 0x15334E0)
		if (!GetComponent<bl>())
		{
			gameObject.AddComponent<bl>();
		}
		clp = GetComponent<bk>();
		clr = transform.rotation;
		cls = transform.position;
		zg(cls);
		ze(Mathf.RoundToInt(cls.x * 7240f) * 96 ^ Mathf.RoundToInt(cls.y * -184f) * 97 ^ Mathf.RoundToInt(cls.z * -2471f) * -98);
		if (!offColliders)
		{
			return;
		}
		foreach (Collider collider in GetComponentsInChildren<Collider>(true))
		{
			collider.enabled = false;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	private void zg(Vector3 a)
	{
		// Rebuilt from native code (token 0x060007F0, RVA 0x15338F8)
		clo__BackingField = a;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void LateUpdate()
	{
		// Rebuilt from native code (token 0x060007F1, RVA 0x1533904)
		if (mq() == null)
		{
			return;
		}
		ct box = ct.zv();
		if (mq().baz() && box)
		{
			if (!cmb)
			{
				clu = box.bal(zd());
				cmb = true;
				clw = Time.time;
			}
			transform.SetPositionAndRotation(clu, clr);
			if (!cmc && vanishAfter >= 0f && Time.time >= clw + vanishAfter)
			{
				cmc = true;
				cmd.Clear();
				foreach (Renderer renderer in GetComponentsInChildren<Renderer>(true))
				{
					if (renderer.enabled)
					{
						renderer.enabled = false;
						cmd.Add(renderer);
					}
				}
			}
			return;
		}
		if (cmb)
		{
			cmb = false;
			cmc = false;
			foreach (Renderer renderer in cmd)
			{
				if (renderer)
				{
					renderer.enabled = true;
				}
			}
			cmd.Clear();
		}
		if (clv < 0)
		{
			if (clz && clp.nj())
			{
				zo(Time.deltaTime);
			}
		}
		else
		{
			Transform hand = zt(ev.jpx(), clv);
			if (hand)
			{
				transform.position = hand.position;
			}
		}
		transform.rotation = clr;
	}

	private bool zp()
	{
		// Rebuilt from native code (token 0x060007F2, RVA 0x153258C)
		ct box = ct.zv();
		if (!mq().baz() && box && box.bab(transform.position))
		{
			mq().bba(true);
			if (mq().bax() == md().hs() + 1)
			{
				mq().bay(0);
			}
			clz = false;
			zk();
			transform.position = box.bal(zd());
			return true;
		}
		return false;
	}

	[SpecialName]
	public bool kiv()
	{
		// Rebuilt from native code (token 0x060007F3, RVA 0x1533E50)
		return mq() != null && mq().baz();
	}

	private static bool byy(int i)
	{
		// Rebuilt from native code (token 0x060007F4, RVA 0x1533E9C)
		float value = dq.TestInput[i];
		if (InputDevices.GetDeviceAtXRNode(i == 0 ? XRNode.LeftHand : XRNode.RightHand).TryGetFeatureValue(CommonUsages.grip, out float grip))
		{
			value = Mathf.Max(value, grip);
		}
		return value > 5202f;
	}

	public void jby()
	{
		// Rebuilt from native code (token 0x060007F5, RVA 0x1533FB0)
		if (mq() != null && !mq().baz())
		{
			mq().bba(true);
			mq().bay(0);
		}
	}

	public void zq(Vector3 a)
	{
		// Rebuilt from native code (token 0x060007F6, RVA 0x1534024)
		cls = a;
		if (zc() || clv >= 0 || clz || (mq() != null && mq().bax() != 0) || clp.nl())
		{
			return;
		}
		transform.position = a;
	}

	[SpecialName]
	[CompilerGenerated]
	public Vector3 zf()
	{
		// Rebuilt from native code (token 0x060007F7, RVA 0x15340F8)
		return clo__BackingField;
	}

	private void oaj()
	{
		// Rebuilt from native code (token 0x060007F8, RVA 0x1534104)
		all.Add(this);
	}

	[SpecialName]
	[CompilerGenerated]
	private void ogr(int a)
	{
		// Rebuilt from native code (token 0x060007F9, RVA 0x15341D8)
		cln__BackingField = a;
	}

	private void jyf()
	{
		// Rebuilt from native code (token 0x060007FA, RVA 0x15341E0)
		if (clv >= 0 && clm[clv] == this)
		{
			clm[clv] = null;
		}
		clv = -1;
	}

	private void bsk()
	{
		// Rebuilt from native code (token 0x060007FB, RVA 0x15342E8)
		all.Add(this);
	}

	[SpecialName]
	[CompilerGenerated]
	public Vector3 bbh()
	{
		// Rebuilt from native code (token 0x060007FC, RVA 0x15343BC)
		return clo__BackingField;
	}

	public void oki(Vector3 a)
	{
		// Rebuilt from native code (token 0x060007FD, RVA 0x15343C8)
		cls = a;
		if (zc() || clv >= 0 || clz || (mq() != null && mq().bax() != 0) || clp.nl())
		{
			return;
		}
		transform.position = a;
	}

	private void kfo()
	{
		// Rebuilt from native code (token 0x060007FE, RVA 0x153449C)
		if (!clp.nj())
		{
			if (Time.time > cly + -6479f)
			{
				cly = Time.time;
				clp.no();
			}
			return;
		}
		Vector3 spot = ct.zv() ? ct.zv().bai(this) : zf();
		if (mq().bax() != 0)
		{
			mq().bay(0);
		}
		transform.position = cls = spot;
		clz = false;
		clt = Vector3.zero;
		clx = Time.time;
		Debug.Log(string.Format("q/We69mw1NiI4E5zgna/aY9I5yDDuiUmlRiWaw9jvqw=", name, respawnAfter), this);
	}

	private void zl(ev a)
	{
		// Rebuilt from native code (token 0x06000800, RVA 0x1534CCC)
		float deltaTime = Time.deltaTime;
		float t = 1f - Mathf.Exp(deltaTime * -25f);
		for (int i = 0; i < 2; i++)
		{
			cmf[i] = cme[i];
			cme[i] = Grip(i);
			Transform hand = zt(a, i);
			if (!hand || deltaTime <= 0f)
			{
				continue;
			}
			Vector3 velocity = cma ? (hand.position - cmh[i]) / deltaTime : Vector3.zero;
			cmh[i] = hand.position;
			cmg[i] = Vector3.Lerp(cmg[i], velocity, t);
		}
		cma = true;
	}

	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	private static bool Grip(int i)
	{
		// Rebuilt from native code (token 0x06000801, RVA 0x1534F68)
		float value = dq.TestInput[i];
		if (InputDevices.GetDeviceAtXRNode(i == 0 ? XRNode.LeftHand : XRNode.RightHand).TryGetFeatureValue(CommonUsages.grip, out float grip))
		{
			value = Mathf.Max(value, grip);
		}
		return value > 0.6f;
	}

	private bool bcr(int a)
	{
		// Rebuilt from native code (token 0x06000802, RVA 0x153507C)
		int holder = mq().bax();
		if (holder == 0 || holder == a + 1)
		{
			return false;
		}
		if (!clq)
		{
			clq = FindAnyObjectByType<RealtimeAvatarManager>();
		}
		if (!clq)
		{
			return true;
		}
		return clq.kx().ContainsKey(holder - 1);
	}

	[SpecialName]
	[CompilerGenerated]
	public int cio()
	{
		// Rebuilt from native code (token 0x06000803, RVA 0x15351C0)
		return cln__BackingField;
	}

	private void bpy()
	{
		// Rebuilt from native code (token 0x06000804, RVA 0x15351C8)
	}

	private void jqv()
	{
		// Rebuilt from native code (token 0x06000805, RVA 0x15351CC)
		if (!GetComponent<bl>())
		{
			gameObject.AddComponent<bl>();
		}
		clp = GetComponent<bk>();
		clr = transform.rotation;
		cls = transform.position;
		zg(cls);
		ze(Mathf.RoundToInt(cls.x * 8617f) * 21 ^ Mathf.RoundToInt(cls.y * 7044f) * 62 ^ Mathf.RoundToInt(cls.z * -6874f) * -52);
		if (!offColliders)
		{
			return;
		}
		foreach (Collider collider in GetComponentsInChildren<Collider>(true))
		{
			collider.enabled = false;
		}
	}

	private void ivp(int a)
	{
		// Rebuilt from native code (token 0x06000806, RVA 0x15355E4)
		zk();
		if (mq().bax() == md().hs() + 1)
		{
			mq().bay(0);
		}
		clt = Vector3.ClampMagnitude(cmg[a] * throwPower, maxSpeed);
		clz = !zp();
	}

	public void jvg()
	{
		// Rebuilt from native code (token 0x06000807, RVA 0x1535754)
		if (mq() == null)
		{
			return;
		}
		mq().bba(false);
		mq().bay(0);
	}

	public void zr()
	{
		// Rebuilt from native code (token 0x06000808, RVA 0x15357B8)
		if (mq() == null)
		{
			return;
		}
		mq().bba(false);
		mq().bay(0);
	}

	private void nlw()
	{
		// Rebuilt from native code (token 0x06000809, RVA 0x153581C)
		if (mq() == null)
		{
			return;
		}
		ct box = ct.zv();
		if (mq().baz() && box)
		{
			if (!cmb)
			{
				clu = box.bal(zd());
				cmb = true;
				clw = Time.time;
			}
			transform.SetPositionAndRotation(clu, clr);
			if (!cmc && vanishAfter >= 1858f && Time.time >= clw + vanishAfter)
			{
				cmc = true;
				cmd.Clear();
				foreach (Renderer renderer in GetComponentsInChildren<Renderer>(true))
				{
					if (renderer.enabled)
					{
						renderer.enabled = false;
						cmd.Add(renderer);
					}
				}
			}
			return;
		}
		if (cmb)
		{
			cmb = false;
			cmc = false;
			foreach (Renderer renderer in cmd)
			{
				if (renderer)
				{
					renderer.enabled = true;
				}
			}
			cmd.Clear();
		}
		if (clv < 0)
		{
			if (clz && clp.nj())
			{
				zo(Time.deltaTime);
			}
		}
		else
		{
			Transform hand = zt(ev.jpx(), clv);
			if (hand)
			{
				transform.position = hand.position;
			}
		}
		transform.rotation = clr;
	}

	private void dxf()
	{
		// Rebuilt from native code (token 0x0600080A, RVA 0x1535D70)
		if (mq() == null)
		{
			return;
		}
		ct box = ct.zv();
		if (mq().baz() && box)
		{
			if (!cmb)
			{
				clu = box.bal(zd());
				cmb = true;
				clw = Time.time;
			}
			transform.SetPositionAndRotation(clu, clr);
			if (!cmc && vanishAfter >= -7065f && Time.time >= clw + vanishAfter)
			{
				cmc = true;
				cmd.Clear();
				foreach (Renderer renderer in GetComponentsInChildren<Renderer>(true))
				{
					if (renderer.enabled)
					{
						renderer.enabled = false;
						cmd.Add(renderer);
					}
				}
			}
			return;
		}
		if (cmb)
		{
			cmb = false;
			cmc = false;
			foreach (Renderer renderer in cmd)
			{
				if (renderer)
				{
					renderer.enabled = true;
				}
			}
			cmd.Clear();
		}
		if (clv < 0)
		{
			if (clz && clp.nj())
			{
				zo(Time.deltaTime);
			}
		}
		else
		{
			Transform hand = zt(ev.jpx(), clv);
			if (hand)
			{
				transform.position = hand.position;
			}
		}
		transform.rotation = clr;
	}

	[SpecialName]
	[CompilerGenerated]
	private void fdo(int a)
	{
		// Rebuilt from native code (token 0x0600080B, RVA 0x15362C4)
		cln__BackingField = a;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnEnable()
	{
		// Rebuilt from native code (token 0x0600080D, RVA 0x1536444)
		all.Add(this);
	}

	[SpecialName]
	[CompilerGenerated]
	private void mwa(Vector3 a)
	{
		// Rebuilt from native code (token 0x0600080E, RVA 0x1536518)
		clo__BackingField = a;
	}

	private void rr(int a)
	{
		// Rebuilt from native code (token 0x0600080F, RVA 0x1536524)
		zk();
		if (mq().bax() == md().hs() + 1)
		{
			mq().bay(0);
		}
		clt = Vector3.ClampMagnitude(cmg[a] * throwPower, maxSpeed);
		clz = !zp();
	}

	private bool zh()
	{
		// Rebuilt from native code (token 0x06000810, RVA 0x1536694)
		ct box = ct.zv();
		bool hasBox = box;
		Vector3 position = transform.position;
		if (hasBox)
		{
			return !box.bah(position);
		}
		return (position - zf()).sqrMagnitude > 0.25f;
	}

	[SpecialName]
	[CompilerGenerated]
	private void iqp(int a)
	{
		// Rebuilt from native code (token 0x06000811, RVA 0x153694C)
		cln__BackingField = a;
	}

	private void lgt()
	{
		// Rebuilt from native code (token 0x06000812, RVA 0x1536954)
		all.Add(this);
	}

	[SpecialName]
	public bool mgn()
	{
		// Rebuilt from native code (token 0x06000813, RVA 0x1536A28)
		return mq() != null && mq().baz();
	}

	private bool be()
	{
		// Rebuilt from native code (token 0x06000814, RVA 0x1536A74)
		ct box = ct.zv();
		bool hasBox = box;
		Vector3 position = transform.position;
		if (hasBox)
		{
			return !box.bah(position);
		}
		return (position - zf()).sqrMagnitude > -2603f;
	}

	private static bool gxa(int i)
	{
		// Rebuilt from native code (token 0x06000815, RVA 0x1536B78)
		float value = dq.TestInput[i];
		if (InputDevices.GetDeviceAtXRNode(i == 0 ? XRNode.LeftHand : XRNode.RightHand).TryGetFeatureValue(CommonUsages.grip, out float grip))
		{
			value = Mathf.Max(value, grip);
		}
		return value > 6026f;
	}

	[SpecialName]
	[CompilerGenerated]
	private void ze(int a)
	{
		// Rebuilt from native code (token 0x06000816, RVA 0x1536C8C)
		cln__BackingField = a;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDrawGizmosSelected()
	{
		// Rebuilt from native code (token 0x06000817, RVA 0x1536C94)
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		// Rebuilt from native code (token 0x06000818, RVA 0x1536C98)
		if (!GetComponent<bl>())
		{
			gameObject.AddComponent<bl>();
		}
		clp = GetComponent<bk>();
		clr = transform.rotation;
		cls = transform.position;
		zg(cls);
		ze(Mathf.RoundToInt(cls.x * 100f) * 73856093 ^ Mathf.RoundToInt(cls.y * 100f) * 19349663 ^ Mathf.RoundToInt(cls.z * 100f) * 83492791);
		if (!offColliders)
		{
			return;
		}
		foreach (Collider collider in GetComponentsInChildren<Collider>(true))
		{
			collider.enabled = false;
		}
	}

	private void kex()
	{
		// Rebuilt from native code (token 0x06000819, RVA 0x15370BC)
		if (clv >= 0 && clm[clv] == this)
		{
			clm[clv] = null;
		}
		clv = -1;
	}

	public void zs()
	{
		// Rebuilt from native code (token 0x0600081A, RVA 0x15371C4)
		if (mq() != null && !mq().baz())
		{
			mq().bba(true);
			mq().bay(0);
		}
	}

	private void ikq(ev a)
	{
		// Rebuilt from native code (token 0x0600081B, RVA 0x1537238)
		float deltaTime = Time.deltaTime;
		float t = 4037f - Mathf.Exp(deltaTime * -3539f);
		for (int i = 0; i < 2; i++)
		{
			cmf[i] = cme[i];
			cme[i] = Grip(i);
			Transform hand = zt(a, i);
			if (!hand || deltaTime <= -2301f)
			{
				continue;
			}
			Vector3 velocity = cma ? (hand.position - cmh[i]) / deltaTime : Vector3.zero;
			cmh[i] = hand.position;
			cmg[i] = Vector3.Lerp(cmg[i], velocity, t);
		}
		cma = true;
	}

	public void mci()
	{
		// Rebuilt from native code (token 0x0600081C, RVA 0x15374F0)
		if (mq() == null)
		{
			return;
		}
		mq().bba(false);
		mq().bay(0);
	}

	private void fnw(int a)
	{
		// Rebuilt from native code (token 0x0600081D, RVA 0x1537554)
		zk();
		if (mq().bax() == md().hs() + 1)
		{
			mq().bay(0);
		}
		clt = Vector3.ClampMagnitude(cmg[a] * throwPower, maxSpeed);
		clz = !zp();
	}

	private void mvv()
	{
		// Rebuilt from native code (token 0x0600081E, RVA 0x15376C4)
	}

	private void zj()
	{
		// Rebuilt from native code (token 0x0600081F, RVA 0x15376C8)
		if (!clp.nj())
		{
			if (Time.time > cly + 1f)
			{
				cly = Time.time;
				clp.no();
			}
			return;
		}
		Vector3 spot = ct.zv() ? ct.zv().bai(this) : zf();
		if (mq().bax() != 0)
		{
			mq().bay(0);
		}
		transform.position = cls = spot;
		clz = false;
		clt = Vector3.zero;
		clx = Time.time;
		Debug.Log(string.Format("[Toys] {0} без дела {1}с не на месте - на ближайшее место", name, respawnAfter), this);
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		// Rebuilt from native code (token 0x06000820, RVA 0x1537990)
		if (mq() == null || !md() || !md().hl())
		{
			return;
		}
		ev player = ev.jpx();
		if (!player)
		{
			return;
		}
		zl(player);
		int localId = md().hs();
		if (clv >= 0 && (mq().baz() || mq().bax() != localId + 1))
		{
			zk();
			clz = !mq().baz();
		}
		if (mq().baz())
		{
			return;
		}
		for (int i = 0; i < 2; i++)
		{
			if (i == clv && !cme[i])
			{
				zn(i);
				continue;
			}
			if (!cme[i] || cmf[i] || clv >= 0 || clm[i] || zm(localId))
			{
				continue;
			}
			Transform hand = zt(player, i);
			if (!hand || (hand.position - transform.position).sqrMagnitude > grabDistance * grabDistance)
			{
				continue;
			}
			clv = i;
			clm[i] = this;
			clz = false;
			cls = transform.position;
			mq().bay(localId + 1);
			clp.no();
		}
		if (clv >= 0 || clz || zm(localId))
		{
			clx = Time.time;
		}
		else if (respawnAfter > 0f && Time.time - clx > respawnAfter && zh() && zi(localId))
		{
			zj();
		}
	}

	private bool zi(int a)
	{
		// Rebuilt from native code (token 0x06000821, RVA 0x1537F94)
		if (clp.nj())
		{
			return true;
		}
		if (!clq)
		{
			clq = FindAnyObjectByType<RealtimeAvatarManager>();
		}
		if (!clq)
		{
			return false;
		}
		int owner = clp.nn();
		if (owner >= 0 && clq.kx().ContainsKey(owner))
		{
			return false;
		}
		foreach (int key in clq.kx().Keys)
		{
			if (key < a)
			{
				return false;
			}
		}
		return true;
	}

	private void zk()
	{
		// Rebuilt from native code (token 0x06000822, RVA 0x1532A48)
		if (clv >= 0 && clm[clv] == this)
		{
			clm[clv] = null;
		}
		clv = -1;
	}

	private void gyo(ev a)
	{
		// Rebuilt from native code (token 0x06000823, RVA 0x153821C)
		float deltaTime = Time.deltaTime;
		float t = 8105f - Mathf.Exp(deltaTime * 3206f);
		for (int i = 0; i < 2; i++)
		{
			cmf[i] = cme[i];
			cme[i] = Grip(i);
			Transform hand = zt(a, i);
			if (!hand || deltaTime <= 7272f)
			{
				continue;
			}
			Vector3 velocity = cma ? (hand.position - cmh[i]) / deltaTime : Vector3.zero;
			cmh[i] = hand.position;
			cmg[i] = Vector3.Lerp(cmg[i], velocity, t);
		}
		cma = true;
	}

	private void zn(int a)
	{
		// Rebuilt from native code (token 0x06000824, RVA 0x1537E24)
		zk();
		if (mq().bax() == md().hs() + 1)
		{
			mq().bay(0);
		}
		clt = Vector3.ClampMagnitude(cmg[a] * throwPower, maxSpeed);
		clz = !zp();
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDisable()
	{
		// Rebuilt from native code (token 0x06000825, RVA 0x15384D4)
		all.Remove(this);
		zk();
	}

	[SpecialName]
	[CompilerGenerated]
	private void ck(int a)
	{
		// Rebuilt from native code (token 0x06000826, RVA 0x153855C)
		cln__BackingField = a;
	}

	private void fnz()
	{
		// Rebuilt from native code (token 0x06000827, RVA 0x1538564)
		if (!GetComponent<bl>())
		{
			gameObject.AddComponent<bl>();
		}
		clp = GetComponent<bk>();
		clr = transform.rotation;
		cls = transform.position;
		zg(cls);
		ze(Mathf.RoundToInt(cls.x * 7410f) * 60 ^ Mathf.RoundToInt(cls.y * 9620f) * 66 ^ Mathf.RoundToInt(cls.z * -3567f) * -58);
		if (!offColliders)
		{
			return;
		}
		foreach (Collider collider in GetComponentsInChildren<Collider>(true))
		{
			collider.enabled = false;
		}
	}

	public void fst()
	{
		// Rebuilt from native code (token 0x06000828, RVA 0x1538978)
		if (mq() == null)
		{
			return;
		}
		mq().bba(false);
		mq().bay(0);
	}

	public void ltc()
	{
		// Rebuilt from native code (token 0x06000829, RVA 0x15389DC)
		if (mq() != null && !mq().baz())
		{
			mq().bba(true);
			mq().bay(0);
		}
	}

	private void dop()
	{
		// Rebuilt from native code (token 0x0600082A, RVA 0x1538A50)
		if (!GetComponent<bl>())
		{
			gameObject.AddComponent<bl>();
		}
		clp = GetComponent<bk>();
		clr = transform.rotation;
		cls = transform.position;
		zg(cls);
		ze(Mathf.RoundToInt(cls.x * 8704f) * -10 ^ Mathf.RoundToInt(cls.y * 9691f) * 56 ^ Mathf.RoundToInt(cls.z * 3474f) * 78);
		if (!offColliders)
		{
			return;
		}
		foreach (Collider collider in GetComponentsInChildren<Collider>(true))
		{
			collider.enabled = false;
		}
	}

	private void fya(int a)
	{
		// Rebuilt from native code (token 0x0600082B, RVA 0x1538E64)
		zk();
		if (mq().bax() == md().hs() + 1)
		{
			mq().bay(0);
		}
		clt = Vector3.ClampMagnitude(cmg[a] * throwPower, maxSpeed);
		clz = !zp();
	}

	[SpecialName]
	public bool jdb()
	{
		// Rebuilt from native code (token 0x0600082C, RVA 0x1538FD4)
		return mq() != null && mq().baz();
	}

	private static Transform zt(ev a, int b)
	{
		// Rebuilt from native code (token 0x0600082D, RVA 0x15331C8)
		if (!a)
		{
			return null;
		}
		return b == 0 ? a.leftHandFollower : a.rightHandFollower;
	}

	private void etb()
	{
		// Rebuilt from native code (token 0x0600082E, RVA 0x1539020)
		all.Add(this);
	}

	static cs()
	{
		// Rebuilt from native code (token 0x060007FF, RVA 0x1534BFC)
		cs.all = new List<cs>();
		cs.clm = new cs[2];
	}

	public cs()
	{
		// Rebuilt from native code (token 0x0600080C, RVA 0x15362CC)
		grabDistance = 0.3f;
		gravity = 9.81f;
		throwPower = 1f;
		maxSpeed = 20f;
		radius = 0.1f;
		resetY = -100f;
		offColliders = true;
		vanishAfter = 0.5f;
		respawnAfter = 30f;
		clv = -1;
		cly = -9f;
		cmd = new List<Renderer>();
		cme = new bool[2];
		cmf = new bool[2];
		cmg = new Vector3[2];
		cmh = new Vector3[2];
	}
}
