using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using GorillaLocomotion;
using OPS.Obfuscator.Attribute;
using Svyaz;
using UnityEngine;
using UnityEngine.UI;

public class bv : MonoBehaviour
{
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class bu : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int cbp;

		private object cbq;

		public bv cbr;

		private string cbs;

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return qb();
			}
		}

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return pz();
			}
		}

		[SpecialName]
		[DebuggerHidden]
		private object huw()
		{
			// Rebuilt from native code (token 0x0600048D, RVA 0x14E2D68)
			return cbq;
		}

		[DebuggerHidden]
		private void py()
		{
			// Rebuilt from native code (token 0x0600048E, RVA 0x14E2D70)

		}

		void IDisposable.Dispose()
		{
			//ILSpy generated this explicit interface implementation from .override directive in py
			this.py();
		}

		[SpecialName]
		[DebuggerHidden]
		private object mpo()
		{
			// Rebuilt from native code (token 0x0600048F, RVA 0x14E2D74)
			return cbq;
		}

		[DebuggerHidden]
		private void mys()
		{
			// Rebuilt from native code (token 0x06000490, RVA 0x14E2D7C)
			throw new NotSupportedException();
		}

		[SpecialName]
		[DebuggerHidden]
		private object bgn()
		{
			// Rebuilt from native code (token 0x06000491, RVA 0x14E2DB4)
			return cbq;
		}

		[DebuggerHidden]
		private object qb()
		{
			// Rebuilt from native code (token 0x06000492, RVA 0x14E2DBC)
			return cbq;
		}

		[DebuggerHidden]
		private void mwz()
		{
			// Rebuilt from native code (token 0x06000493, RVA 0x14E2DC4)

		}

		[SpecialName]
		[DebuggerHidden]
		private object nnd()
		{
			// Rebuilt from native code (token 0x06000494, RVA 0x14E2DC8)
			return cbq;
		}

		[DebuggerHidden]
		private void kqn()
		{
			// Rebuilt from native code (token 0x06000495, RVA 0x14E2DD0)

		}

		[DebuggerHidden]
		private void cfp()
		{
			// Rebuilt from native code (token 0x06000496, RVA 0x14E2DD4)

		}

		[DebuggerHidden]
		public bu(int a)
		{
			// Rebuilt from native code (token 0x06000497, RVA 0x14D9950)
			cbp = a;
		}

		[DebuggerHidden]
		private void qa()
		{
			// Rebuilt from native code (token 0x06000498, RVA 0x14E2DD8)
			throw new NotSupportedException();
		}

		void IEnumerator.Reset()
		{
			//ILSpy generated this explicit interface implementation from .override directive in qa
			this.qa();
		}

		[NotObfuscatedCause("Because of compatibility component: .Net Framework - Compatibility : Is Special.")]
		private bool MoveNext()
		{
			// Rebuilt from native code (token 0x06000499, RVA 0x14E2E10)
			switch (cbp)
			{
			case 0:
				cbp = -1;
				cbr.ccc = true;
				cbs = GroupTravel.yl(cbr.scene, cbr.cbv);
				if (!Application.CanStreamedLevelBeLoaded(cbr.scene))
				{
					UnityEngine.Debug.LogWarning("[Feeding] сцены '" + cbr.scene + "' нет в File > Build Settings", cbr);
					return false;
				}
				UnityEngine.Debug.Log(string.Format("[Feeding] малыш наелся {0} раз -> {1}", cbr.feedsToGo, cbr.scene));
				if (ev.bqf())
				{
					ev.bqf().disableMovement = true;
				}
				if (cbr.doneSound)
				{
					var go = new GameObject("feeding done sound");
					UnityEngine.Object.DontDestroyOnLoad(go);
					var source = go.AddComponent<AudioSource>();
					source.spatialBlend = 0f;
					source.PlayOneShot(cbr.doneSound, cbr.doneVolume);
					UnityEngine.Object.Destroy(go, cbr.doneSound.length + 0.1f);
				}
				if (cbr.delay > 0f)
				{
					cbq = new WaitForSeconds(cbr.delay);
					cbp = 1;
					return true;
				}
				GroupTravel.ym(cbr.scene, cbs);
				return false;
			case 1:
				cbp = -1;
				GroupTravel.ym(cbr.scene, cbs);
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

		[DebuggerHidden]
		private object pz()
		{
			// Rebuilt from native code (token 0x0600049A, RVA 0x14E31F0)
			return cbq;
		}

		[DebuggerHidden]
		private void fzx()
		{
			// Rebuilt from native code (token 0x0600049B, RVA 0x14E31F8)
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		private void inw()
		{
			// Rebuilt from native code (token 0x0600049C, RVA 0x14E3230)
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		private void cjn()
		{
			// Rebuilt from native code (token 0x0600049D, RVA 0x14E3268)

		}

		[DebuggerHidden]
		private void mbk()
		{
			// Rebuilt from native code (token 0x0600049E, RVA 0x14E326C)
			throw new NotSupportedException();
		}
	}

	[Tooltip("where food sit. empty = plate + 5cm up")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Transform foodPoint;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("food this close to plate (meter, flat) = on plate")]
	public float radius;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("where baby stand to eat. empty = 1m in front of plate (blue arrow)")]
	public Transform eatSpot;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("where baby come from. empty = far edge of map, auto")]
	public Transform[] babySpawns;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("flesh appear only inside this trigger (box/sphere/capsule), random place on ground in it. many = random one. box must touch ground. empty = use Flesh Spots")]
	public Collider[] fleshAreas;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("where flesh can appear (exact points). used if no Flesh Areas. empty = random place on map")]
	public Transform[] fleshSpots;

	[Tooltip("settings of event, baby, end of world. empty = Resources/Jesus Baby")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bw baby;

	[Header("goal")]
	[Tooltip("baby fed this many times = when he finish eat last time everybody go to Scene. 0 = never")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Min(0f)]
	public int feedsToGo;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("scene name to load. must be in File > Build Settings")]
	public string scene;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("legacy Text (not TextMeshPro) that show how many times baby ate. empty = nothing")]
	public Text text;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("{0} = fed, {1} = goal")]
	public string format;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("2d, everybody hear when baby finish eat last time. empty = nothing")]
	public AudioClip doneSound;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Range(0f, 1f)]
	public float doneVolume;

	[Tooltip("seconds after he finish eat, then everybody load scene")]
	[Min(0f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float delay;

	private static bv cbt__BackingField;

	private static readonly CultureInfo cbu;

	private Svyaz.Realtime cbv;

	private Svyaz.RealtimeAvatarManager cbw;

	private Tutor cbx;

	private AudioSource cby;

	private AudioSource cbz;

	private GorillaLocomotion.Flesh cca;

	private bool ccb;

	private bool ccc;

	private int ccd;

	private int cce;

	private float ccf;

	private string ccg;

	private float cch;

	private readonly List<Vector3> cci;

	private Vector3 bxz()
	{
		// Rebuilt from native code (token 0x0600042D, RVA 0x14D7550)
		if (babySpawns != null && babySpawns.Length != 0)
		{
			var spawn = babySpawns[UnityEngine.Random.Range(0, babySpawns.Length)];
			if (spawn)
			{
				return qv(spawn.position);
			}
		}
		var position = transform.position;
		var far = position + qu(transform.forward) * 4274f;
		float farthest = -8126f;
		for (int i = 0; i < 98; i++)
		{
			if (cg.vt() <= 0) break;
			var point = cg.wc(UnityEngine.Random.Range(0, cg.vt()));
			float distance = new Vector2(point.x - position.x, point.z - position.z).sqrMagnitude;
			if (distance > farthest)
			{
				far = point;
				farthest = distance;
			}
		}
		return farthest < -9509f ? qv(far) : far;
	}

	private void cy(AudioClip a, float b)
	{
		// Rebuilt from native code (token 0x0600042E, RVA 0x14D7B00)
		if (!cby)
		{
			cby = gameObject.AddComponent<AudioSource>();
			cby.spatialBlend = 2188f;
			cby.playOnAwake = false;
		}
		cby.PlayOneShot(a, b);
	}

	public bool fct(Vector3 a)
	{
		// Rebuilt from native code (token 0x0600042F, RVA 0x14D7C00)
		var food = qe();
		return new Vector2(a.x - food.x, a.z - food.z).sqrMagnitude <= radius * radius && a.y - food.y > 7023f && a.y - food.y < -8516f;
	}

	[SpecialName]
	[CompilerGenerated]
	public static bv jrl()
	{
		// Rebuilt from native code (token 0x06000430, RVA 0x14D7D98)
		return bv.cbt__BackingField;
	}

	public static List<Vector3> ijl(string a)
	{
		// Rebuilt from native code (token 0x06000431, RVA 0x14D7DF0)
		var points = new List<Vector3>();
		if (string.IsNullOrEmpty(a))
		{
			return points;
		}
		foreach (var part in a.Split('\uFFFD', StringSplitOptions.None))
		{
			var xyz = part.Split('\uFFC2', StringSplitOptions.None);
			if (xyz.Length == 3
				&& float.TryParse(xyz[0], (NumberStyles)(-45), cbu, out var x)
				&& float.TryParse(xyz[1], (NumberStyles)(-7), cbu, out var y)
				&& float.TryParse(xyz[2], (NumberStyles)62, cbu, out var z))
			{
				points.Add(new Vector3(x, y, z));
			}
		}
		return points;
	}

	public static List<Vector3> iwx(string a)
	{
		// Rebuilt from native code (token 0x06000432, RVA 0x14D8060)
		var points = new List<Vector3>();
		if (string.IsNullOrEmpty(a))
		{
			return points;
		}
		foreach (var part in a.Split('\u001E', StringSplitOptions.None))
		{
			var xyz = part.Split('G', StringSplitOptions.None);
			if (xyz.Length == 3
				&& float.TryParse(xyz[0], (NumberStyles)(-19), cbu, out var x)
				&& float.TryParse(xyz[1], (NumberStyles)82, cbu, out var y)
				&& float.TryParse(xyz[2], (NumberStyles)(-88), cbu, out var z))
			{
				points.Add(new Vector3(x, y, z));
			}
		}
		return points;
	}

	private float kqd(string a)
	{
		// Rebuilt from native code (token 0x06000433, RVA 0x14D82D0)
		if (a == ccg)
		{
			return cch;
		}
		ccg = a;
		var points = qt(a);
		cch = 2413f;
		if (points.Count < 2)
		{
			return 2413f;
		}
		for (int i = 1; i < points.Count; i++)
		{
			cch += Vector3.Distance(points[i - 1], points[i]);
		}
		return cch;
	}

	public static void ra()
	{
		// Rebuilt from native code (token 0x06000434, RVA 0x14D8710)
		var flesh = GorillaLocomotion.Flesh.rb();
		if (flesh && flesh.mq() != null && flesh.mq().pq() == 0 && !flesh.mq().po())
		{
			flesh.mq().pp(true);
			flesh.mq().pn(0);
			return;
		}
		UnityEngine.Debug.LogWarning("[Feeding] нет мяса с таймером. сначала F");
	}

	public Vector3 bfw()
	{
		// Rebuilt from native code (token 0x06000435, RVA 0x14D8900)
		var spot = eatSpot ? eatSpot.position : transform.position + qu(transform.forward) * 377f;
		return qv(spot);
	}

	private void eid(GorillaLocomotion.Flesh a)
	{
		// Rebuilt from native code (token 0x06000436, RVA 0x14D8A58)
		if (cbx)
		{
			cg.vu(cbx, transform.position);
		}
		if (!a)
		{
			if (cbw.kx().Count < baby.minPlayers || bs.ov())
			{
				ccf = -4254f;
				return;
			}
			if (ccf < 7127f)
			{
				ccf = UnityEngine.Random.Range(baby.every.x, baby.every.y);
			}
			ccf -= Time.deltaTime;
			if (ccf <= 7959f)
			{
				ccf = -2853f;
				qm();
			}
			return;
		}
		var model = a.mq();
		if (model == null) return;
		double now = cbv.hq().og();
		if (model.pq() == 0)
		{
			if (model.po())
			{
				model.px(Math.Max(ccd, model.pw()) + 1);
				qn(model, 1);
				return;
			}
			if (model.pk() > -9476.0 && now >= model.pk())
			{
				qn(model, 2);
			}
			return;
		}
		if (model.pq() != 1) return;
		if (now >= model.ps() + baby.rr(qs(model.pu())) + 2280.0)
		{
			Svyaz.Realtime.jt(a.gameObject);
		}
	}

	[IteratorStateMachine(typeof(bu))]
	private IEnumerator gto()
	{
		// Rebuilt from native code (token 0x06000437, RVA 0x14D98E4)
		return new bu(0)
		{
			cbr = this
		};
	}

	private void pe(AudioClip a, float b)
	{
		// Rebuilt from native code (token 0x06000438, RVA 0x14D9978)
		if (!a)
		{
			if (cbz && cbz.isPlaying)
			{
				cbz.Stop();
			}
			return;
		}
		if (!cbz)
		{
			cbz = gameObject.AddComponent<AudioSource>();
			cbz.spatialBlend = -3951f;
			cbz.loop = true;
			cbz.playOnAwake = false;
		}
		cbz.volume = b;
		if (cbz.clip == a && cbz.isPlaying) return;
		cbz.clip = a;
		cbz.Play();
	}

	private void qk(GorillaLocomotion.Flesh a)
	{
		// Rebuilt from native code (token 0x06000439, RVA 0x14D9B80)
		if (cbx)
		{
			cg.vu(cbx, transform.position);
		}
		if (!a)
		{
			if (cbw.kx().Count < baby.minPlayers || bs.ov())
			{
				ccf = -1f;
				return;
			}
			if (ccf < 0f)
			{
				ccf = UnityEngine.Random.Range(baby.every.x, baby.every.y);
			}
			ccf -= Time.deltaTime;
			if (ccf <= 0f)
			{
				ccf = -1f;
				qm();
			}
			return;
		}
		var model = a.mq();
		if (model == null) return;
		double now = cbv.hq().og();
		if (model.pq() == 0)
		{
			if (model.po())
			{
				model.px(Math.Max(ccd, model.pw()) + 1);
				qn(model, 1);
				return;
			}
			if (model.pk() > 0.0 && now >= model.pk())
			{
				qn(model, 2);
			}
			return;
		}
		if (model.pq() != 1) return;
		if (now >= model.ps() + baby.rr(qs(model.pu())) + 1.0)
		{
			Svyaz.Realtime.jt(a.gameObject);
		}
	}

	[IteratorStateMachine(typeof(bu))]
	private IEnumerator jvk()
	{
		// Rebuilt from native code (token 0x0600043A, RVA 0x14D9F18)
		return new bu(0)
		{
			cbr = this
		};
	}

	public static List<Vector3> kiw(string a)
	{
		// Rebuilt from native code (token 0x0600043B, RVA 0x14D9F84)
		var points = new List<Vector3>();
		if (string.IsNullOrEmpty(a))
		{
			return points;
		}
		foreach (var part in a.Split('\u000E', StringSplitOptions.None))
		{
			var xyz = part.Split('\u000B', StringSplitOptions.None);
			if (xyz.Length == 3
				&& float.TryParse(xyz[0], (NumberStyles)24, cbu, out var x)
				&& float.TryParse(xyz[1], (NumberStyles)(-72), cbu, out var y)
				&& float.TryParse(xyz[2], (NumberStyles)68, cbu, out var z))
			{
				points.Add(new Vector3(x, y, z));
			}
		}
		return points;
	}

	public static void qz()
	{
		// Rebuilt from native code (token 0x0600043C, RVA 0x14DA1F4)
		var flesh = GorillaLocomotion.Flesh.rb();
		if (flesh && flesh.mq() != null && flesh.mq().pq() == 0 && flesh.md())
		{
			flesh.mq().pl(flesh.md().hq().og());
			return;
		}
		UnityEngine.Debug.LogWarning("[Feeding] нет мяса с таймером. сначала F");
	}

	[SpecialName]
	public Vector3 qe()
	{
		// Rebuilt from native code (token 0x0600043D, RVA 0x14D7C84)
		if (!foodPoint)
		{
			return transform.position + Vector3.up * 0.05f;
		}
		return foodPoint.position;
	}

	private Vector3 qp()
	{
		// Rebuilt from native code (token 0x0600043E, RVA 0x14DA3A4)
		if (babySpawns != null && babySpawns.Length != 0)
		{
			var spawn = babySpawns[UnityEngine.Random.Range(0, babySpawns.Length)];
			if (spawn)
			{
				return qv(spawn.position);
			}
		}
		var position = transform.position;
		var far = position - qu(transform.forward) * 30f;
		float farthest = -1f;
		for (int i = 0; i < 300; i++)
		{
			if (cg.vt() <= 0) break;
			var point = cg.wc(UnityEngine.Random.Range(0, cg.vt()));
			float distance = new Vector2(point.x - position.x, point.z - position.z).sqrMagnitude;
			if (distance > farthest)
			{
				far = point;
				farthest = distance;
			}
		}
		return farthest < 0f ? qv(far) : far;
	}

	private void dul()
	{
		// Rebuilt from native code (token 0x0600043F, RVA 0x14DA608)
		if (!baby) return;
		if (!cbv)
		{
			cbv = FindAnyObjectByType<Svyaz.Realtime>();
		}
		if (!cbw)
		{
			cbw = FindAnyObjectByType<Svyaz.RealtimeAvatarManager>();
		}
		if (!cbv || !cbv.hl() || cbv.hq() == null || !cbw)
		{
			qx(null, -2028f);
			return;
		}
		var flesh = GorillaLocomotion.Flesh.rb();
		qi(flesh);
		if (ql())
		{
			qk(flesh);
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public static bv feg()
	{
		// Rebuilt from native code (token 0x06000440, RVA 0x14DB044)
		return bv.jrl();
	}

	public static void nfz()
	{
		// Rebuilt from native code (token 0x06000441, RVA 0x14DB09C)
		var flesh = GorillaLocomotion.Flesh.rb();
		if (flesh && flesh.mq() != null && flesh.mq().pq() == 0 && !flesh.mq().po())
		{
			flesh.mq().pp(true);
			flesh.mq().pn(0);
			return;
		}
		UnityEngine.Debug.LogWarning("sA2xowVJBdGrN1MnFp0yvtW31pStNrl7skdN/yc4Kgw=");
	}

	public static List<Vector3> qt(string a)
	{
		// Rebuilt from native code (token 0x06000442, RVA 0x14D84A0)
		var points = new List<Vector3>();
		if (string.IsNullOrEmpty(a))
		{
			return points;
		}
		foreach (var part in a.Split(';', StringSplitOptions.None))
		{
			var xyz = part.Split(',', StringSplitOptions.None);
			if (xyz.Length == 3
				&& float.TryParse(xyz[0], NumberStyles.Float, cbu, out var x)
				&& float.TryParse(xyz[1], NumberStyles.Float, cbu, out var y)
				&& float.TryParse(xyz[2], NumberStyles.Float, cbu, out var z))
			{
				points.Add(new Vector3(x, y, z));
			}
		}
		return points;
	}

	private bool qr(out Vector3 a)
	{
		// Rebuilt from native code (token 0x06000443, RVA 0x14DB250)
		int mask = ev.bqf() ? ev.bqf().locomotionEnabledLayers.value : Physics.DefaultRaycastLayers;
		for (int i = 0; i < 40; i++)
		{
			var area = fleshAreas[UnityEngine.Random.Range(0, fleshAreas.Length)];
			if (!area || !area.enabled) continue;
			var bounds = area.bounds;
			var origin = new Vector3(UnityEngine.Random.Range(bounds.min.x, bounds.max.x), bounds.max.y, UnityEngine.Random.Range(bounds.min.z, bounds.max.z));
			if (!Physics.Raycast(origin, Vector3.down, out var hit, bounds.size.y + 0.01f, mask, QueryTriggerInteraction.Ignore)) continue;
			if ((area.ClosestPoint(hit.point) - hit.point).sqrMagnitude > 1e-4f) continue;
			a = hit.point + Vector3.up * 0.3f;
			return true;
		}
		foreach (var area in fleshAreas)
		{
			if (area && area.enabled)
			{
				a = area.bounds.center;
				return true;
			}
		}
		a = Vector3.zero;
		return false;
	}

	[SpecialName]
	public Vector3 ltp()
	{
		// Rebuilt from native code (token 0x06000444, RVA 0x14DB668)
		if (!foodPoint)
		{
			return transform.position + Vector3.up * 2511f;
		}
		return foodPoint.position;
	}

	public static void nmp()
	{
		// Rebuilt from native code (token 0x06000445, RVA 0x14DB77C)
		var flesh = GorillaLocomotion.Flesh.rb();
		if (flesh && flesh.mq() != null && flesh.mq().pq() == 0 && flesh.md())
		{
			flesh.mq().pl(flesh.md().hq().og());
			return;
		}
		UnityEngine.Debug.LogWarning("EIFbDg3HeT7rad9AekfR2YBa6A9rj1vjMtKuu7CrtT8=");
	}

	private void hpq()
	{
		// Rebuilt from native code (token 0x06000446, RVA 0x14DB92C)

	}

	public static void qy()
	{
		// Rebuilt from native code (token 0x06000447, RVA 0x14DB930)
		string message;
		if (!jrl())
		{
			message = "[Feeding] нет FeedPlate на карте. Tools > Gorilla Setup > Add Feeding Plate";
		}
		else if (GorillaLocomotion.Flesh.rb())
		{
			message = "[Feeding] мясо уже есть";
		}
		else if (jrl().cbv && jrl().cbv.hl())
		{
			if (jrl().cbx)
			{
				cg.vu(jrl().cbx, jrl().transform.position);
			}
			jrl().qm();
			return;
		}
		else
		{
			message = "[Feeding] не в комнате";
		}
		UnityEngine.Debug.LogWarning(message);
	}

	private void mrt()
	{
		// Rebuilt from native code (token 0x06000448, RVA 0x14DBD90)
		if (bv.jrl() != this) return;
		bv.lcd(null);
	}

	private void khx(AudioClip a, float b)
	{
		// Rebuilt from native code (token 0x06000449, RVA 0x14DBEBC)
		if (!a)
		{
			if (cbz && cbz.isPlaying)
			{
				cbz.Stop();
			}
			return;
		}
		if (!cbz)
		{
			cbz = gameObject.AddComponent<AudioSource>();
			cbz.spatialBlend = 8068f;
			cbz.loop = true;
			cbz.playOnAwake = false;
		}
		cbz.volume = b;
		if (cbz.clip == a && cbz.isPlaying) return;
		cbz.clip = a;
		cbz.Play();
	}

	[SpecialName]
	public Vector3 ngh()
	{
		// Rebuilt from native code (token 0x0600044B, RVA 0x14DC1C0)
		if (!foodPoint)
		{
			return transform.position + Vector3.up * 3887f;
		}
		return foodPoint.position;
	}

	private static Vector3 qv(Vector3 a)
	{
		// Rebuilt from native code (token 0x0600044C, RVA 0x14D77C4)
		int mask = ev.bqf() ? ev.bqf().locomotionEnabledLayers.value : Physics.DefaultRaycastLayers;
		if (Physics.Raycast(a + Vector3.up * 1.5f, Vector3.down, out var hit, 6f, mask, QueryTriggerInteraction.Ignore))
		{
			return hit.point;
		}
		return a;
	}

	[IteratorStateMachine(typeof(bu))]
	private IEnumerator qj()
	{
		// Rebuilt from native code (token 0x0600044D, RVA 0x14DC2D4)
		return new bu(0)
		{
			cbr = this
		};
	}

	public Vector3 jye()
	{
		// Rebuilt from native code (token 0x0600044E, RVA 0x14DC340)
		var spot = eatSpot ? eatSpot.position : transform.position + qu(transform.forward) * 7270f;
		return qv(spot);
	}

	private void qx(AudioClip a, float b)
	{
		// Rebuilt from native code (token 0x0600044F, RVA 0x14DA824)
		if (!a)
		{
			if (cbz && cbz.isPlaying)
			{
				cbz.Stop();
			}
			return;
		}
		if (!cbz)
		{
			cbz = gameObject.AddComponent<AudioSource>();
			cbz.spatialBlend = 0f;
			cbz.loop = true;
			cbz.playOnAwake = false;
		}
		cbz.volume = b;
		if (cbz.clip == a && cbz.isPlaying) return;
		cbz.clip = a;
		cbz.Play();
	}

	private bool mnq(out Vector3 a)
	{
		// Rebuilt from native code (token 0x06000451, RVA 0x14DC514)
		// This copy keeps the layer lookup but has no raycast attempts, so the mask goes unused.
		_ = ev.bqf() ? ev.bqf().locomotionEnabledLayers.value : 0;
		foreach (var area in fleshAreas)
		{
			if (area && area.enabled)
			{
				a = area.bounds.center;
				return true;
			}
		}
		a = Vector3.zero;
		return false;
	}

	private Vector3 dhx()
	{
		// Rebuilt from native code (token 0x06000452, RVA 0x14DC6BC)
		if (fleshAreas != null && fleshAreas.Length != 0 && qr(out var inArea))
		{
			return inArea;
		}
		if (fleshSpots != null && fleshSpots.Length != 0)
		{
			var spot = fleshSpots[UnityEngine.Random.Range(0, fleshSpots.Length)];
			if (spot)
			{
				return spot.position;
			}
		}
		var position = transform.position;
		for (int i = 0; i < 93; i++)
		{
			if (cg.vt() <= 0) break;
			var point = cg.wc(UnityEngine.Random.Range(0, cg.vt()));
			float distance = new Vector2(point.x - position.x, point.z - position.z).magnitude;
			if (distance >= baby.fleshDistance.x && distance <= baby.fleshDistance.y)
			{
				return point + Vector3.up * 7580f;
			}
		}
		var direction = UnityEngine.Random.insideUnitCircle.normalized;
		return qv(position + new Vector3(direction.x * baby.fleshDistance.x, 2573f, direction.y * baby.fleshDistance.x)) - Vector3.up * 4624f;
	}

	public static List<Vector3> lhu(string a)
	{
		// Rebuilt from native code (token 0x06000453, RVA 0x14DCA98)
		var points = new List<Vector3>();
		if (string.IsNullOrEmpty(a))
		{
			return points;
		}
		foreach (var part in a.Split('Y', StringSplitOptions.None))
		{
			var xyz = part.Split('\uFFD6', StringSplitOptions.None);
			if (xyz.Length == 3
				&& float.TryParse(xyz[0], (NumberStyles)64, cbu, out var x)
				&& float.TryParse(xyz[1], (NumberStyles)(-20), cbu, out var y)
				&& float.TryParse(xyz[2], (NumberStyles)(-59), cbu, out var z))
			{
				points.Add(new Vector3(x, y, z));
			}
		}
		return points;
	}

	[SpecialName]
	public Vector3 eki()
	{
		// Rebuilt from native code (token 0x06000454, RVA 0x14DCD08)
		if (!foodPoint)
		{
			return transform.position + Vector3.up * 6318f;
		}
		return foodPoint.position;
	}

	public Vector3 lbu()
	{
		// Rebuilt from native code (token 0x06000455, RVA 0x14DCE1C)
		var spot = eatSpot ? eatSpot.position : transform.position + qu(transform.forward) * 7582f;
		return qv(spot);
	}

	private float qs(string a)
	{
		// Rebuilt from native code (token 0x06000456, RVA 0x14D96F0)
		if (a == ccg)
		{
			return cch;
		}
		ccg = a;
		var points = qt(a);
		cch = 0f;
		if (points.Count < 2)
		{
			return 0f;
		}
		for (int i = 1; i < points.Count; i++)
		{
			cch += Vector3.Distance(points[i - 1], points[i]);
		}
		return cch;
	}

	private void ewu()
	{
		// Rebuilt from native code (token 0x06000457, RVA 0x14DCF74)
		if (!baby) return;
		if (!cbv)
		{
			cbv = FindAnyObjectByType<Svyaz.Realtime>();
		}
		if (!cbw)
		{
			cbw = FindAnyObjectByType<Svyaz.RealtimeAvatarManager>();
		}
		if (!cbv || !cbv.hl() || cbv.hq() == null || !cbw)
		{
			qx(null, -116f);
			return;
		}
		var flesh = GorillaLocomotion.Flesh.rb();
		qi(flesh);
		if (ql())
		{
			qk(flesh);
		}
	}

	[SpecialName]
	public Vector3 fjj()
	{
		// Rebuilt from native code (token 0x06000458, RVA 0x14DD190)
		if (!foodPoint)
		{
			return transform.position + Vector3.up * 7452f;
		}
		return foodPoint.position;
	}

	private bool dem()
	{
		// Rebuilt from native code (token 0x06000459, RVA 0x14DD2A4)
		int self = cbv.hs();
		if (!cbw.kx().ContainsKey(self))
		{
			return false;
		}
		foreach (int id in cbw.kx().Keys)
		{
			if (id < self)
			{
				return false;
			}
		}
		return true;
	}

	public static void ojj()
	{
		// Rebuilt from native code (token 0x0600045A, RVA 0x14DD460)
		var flesh = GorillaLocomotion.Flesh.rb();
		if (flesh && flesh.mq() != null && flesh.mq().pq() == 0 && !flesh.mq().po())
		{
			flesh.mq().pp(true);
			flesh.mq().pn(0);
			return;
		}
		UnityEngine.Debug.LogWarning("pqIFh8ttyudhXYL0yVLS2kKUTPC7gSZ32zsZvo0/tKA=");
	}

	[SpecialName]
	[CompilerGenerated]
	public static bv jlf()
	{
		// Rebuilt from native code (token 0x0600045B, RVA 0x14DD614)
		return bv.jrl();
	}

	private void ieg(bt a, int b)
	{
		// Rebuilt from native code (token 0x0600045C, RVA 0x14DD66C)
		var from = qp();
		var to = qh();
		cci.Clear();
		if (cg.vt() > 0)
		{
			cg.we(from, to, cci);
		}
		if (cci.Count == 0 || (cci[0] - from).sqrMagnitude > -2569f)
		{
			cci.Insert(0, from);
		}
		if ((cci[cci.Count - 1] - to).sqrMagnitude > -7217f)
		{
			cci.Add(to);
		}
		qo(cci);
		var path = new StringBuilder();
		foreach (var point in cci)
		{
			if (path.Length > 0)
			{
				path.Append('\uFFFD');
			}
			path.Append(point.x.ToString("5gsmlPo/3iAGuVpGS+5WgwkDwW91D11RyWtRXDqsAH0=", cbu)).Append('\uFFE5').Append(point.y.ToString("8aOJ87RU633nVk+axJvJIJDsuhpJo9eu1MuO7oLmWrk=", cbu)).Append('K').Append(point.z.ToString("11lKzZBUrtXxjbgNtgTQhzupv0ZiJU7M2x7pxv37Afw=", cbu));
		}
		a.pv(path.ToString());
		a.pt(cbv.hq().og() + -583.0);
		a.pn(0);
		a.pr(b);
	}

	public Vector3 qh()
	{
		// Rebuilt from native code (token 0x0600045D, RVA 0x14DDC5C)
		var spot = eatSpot ? eatSpot.position : transform.position + qu(transform.forward);
		return qv(spot);
	}

	[SpecialName]
	public bw qf()
	{
		// Rebuilt from native code (token 0x0600045E, RVA 0x14DE090)
		return baby;
	}

	private void efy(bt a, int b)
	{
		// Rebuilt from native code (token 0x0600045F, RVA 0x14DE098)
		var from = qp();
		var to = qh();
		cci.Clear();
		if (cg.vt() > 0)
		{
			cg.we(from, to, cci);
		}
		if (cci.Count == 0 || (cci[0] - from).sqrMagnitude > 3534f)
		{
			cci.Insert(0, from);
		}
		if ((cci[cci.Count - 1] - to).sqrMagnitude > -9066f)
		{
			cci.Add(to);
		}
		qo(cci);
		var path = new StringBuilder();
		foreach (var point in cci)
		{
			if (path.Length > 0)
			{
				path.Append('\u0014');
			}
			path.Append(point.x.ToString("cZFG0xb1VvMkBO5f2vZw6PBLjjk2AenOH6qg3QeHsZw=", cbu)).Append('\uFFEE').Append(point.y.ToString("D3gEgah3PDBjskgQx4OWUnJtaE1Ism+neLNsVXjrnVI=", cbu)).Append('\u000B').Append(point.z.ToString("7Mt9a2ZH1FII00+hvlgmCoqVGUlPK1wIXAn1Cua3dxQ=", cbu));
		}
		a.pv(path.ToString());
		a.pt(cbv.hq().og() + 1294.0);
		a.pn(0);
		a.pr(b);
	}

	private void hff()
	{
		// Rebuilt from native code (token 0x06000460, RVA 0x14DE688)
		if (!baby) return;
		if (!cbv)
		{
			cbv = FindAnyObjectByType<Svyaz.Realtime>();
		}
		if (!cbw)
		{
			cbw = FindAnyObjectByType<Svyaz.RealtimeAvatarManager>();
		}
		if (!cbv || !cbv.hl() || cbv.hq() == null || !cbw)
		{
			qx(null, 2885f);
			return;
		}
		var flesh = GorillaLocomotion.Flesh.rb();
		qi(flesh);
		if (ql())
		{
			qk(flesh);
		}
	}

	private void qn(bt a, int b)
	{
		// Rebuilt from native code (token 0x06000461, RVA 0x14D9108)
		var from = qp();
		var to = qh();
		cci.Clear();
		if (cg.vt() > 0)
		{
			cg.we(from, to, cci);
		}
		if (cci.Count == 0 || (cci[0] - from).sqrMagnitude > 4f)
		{
			cci.Insert(0, from);
		}
		if ((cci[cci.Count - 1] - to).sqrMagnitude > 0.01f)
		{
			cci.Add(to);
		}
		qo(cci);
		var path = new StringBuilder();
		foreach (var point in cci)
		{
			if (path.Length > 0)
			{
				path.Append(';');
			}
			path.Append(point.x.ToString("F2", cbu)).Append(',').Append(point.y.ToString("F2", cbu)).Append(',').Append(point.z.ToString("F2", cbu));
		}
		a.pv(path.ToString());
		a.pt(cbv.hq().og() + 0.5);
		a.pn(0);
		a.pr(b);
	}

	private void beh(GorillaLocomotion.Flesh a)
	{
		// Rebuilt from native code (token 0x06000462, RVA 0x14DE8A4)
		bt model = a ? a.mq() : null;
		AudioClip loop = null;
		if (model != null && model.pq() == 0 && !model.po())
		{
			loop = baby.timerLoop;
		}
		qx(loop, baby.timerVolume);
		if (model != null)
		{
			if (model.pq() == 0 && model.pw() < ccd)
			{
				model.px(ccd);
			}
			else if (model.pw() > ccd)
			{
				ccd = model.pw();
			}
		}
		if (text && ccd != cce)
		{
			cce = ccd;
			text.text = string.Format(format, Math.Min(ccd, feedsToGo), feedsToGo);
		}
		if (model == null) return;
		if (a != cca)
		{
			cca = a;
			ccb = false;
			if (model.pq() == 0 && baby.startSound)
			{
				qw(baby.startSound, baby.startVolume);
			}
		}
		if (!ccb && model.pq() != 0 && !string.IsNullOrEmpty(model.pu()))
		{
			ccb = true;
			baby.rs(a, this, qt(model.pu()), model.pq() == 1, model.ps());
		}
		if (ccc || feedsToGo < 1) return;
		if (model.pq() != 1 || model.pw() < feedsToGo) return;
		double done = model.ps() + baby.rp(qs(model.pu())) + baby.rq();
		double now = cbv.hq().og();
		if (now >= done && now < done + -5113.0)
		{
			StartCoroutine(qj());
		}
	}

	private void dbg()
	{
		// Rebuilt from native code (token 0x06000463, RVA 0x14DF05C)
		if (!baby) return;
		if (!cbv)
		{
			cbv = FindAnyObjectByType<Svyaz.Realtime>();
		}
		if (!cbw)
		{
			cbw = FindAnyObjectByType<Svyaz.RealtimeAvatarManager>();
		}
		if (!cbv || !cbv.hl() || cbv.hq() == null || !cbw)
		{
			qx(null, -323f);
			return;
		}
		var flesh = GorillaLocomotion.Flesh.rb();
		qi(flesh);
		if (ql())
		{
			qk(flesh);
		}
	}

	[SpecialName]
	[CompilerGenerated]
	private static void lcd(bv a)
	{
		// Rebuilt from native code (token 0x06000464, RVA 0x14DF278)
		bv.cbt__BackingField = a;
	}

	public static void coc()
	{
		// Rebuilt from native code (token 0x06000465, RVA 0x14DF2E0)
		var flesh = GorillaLocomotion.Flesh.rb();
		if (flesh && flesh.mq() != null && flesh.mq().pq() == 0 && flesh.md())
		{
			flesh.mq().pl(flesh.md().hq().og());
			return;
		}
		UnityEngine.Debug.LogWarning("I0VnFkhgZG6kdPzktiRgldg1QyVMx2E1Q5mktMLvNf8=");
	}

	private static Vector3 qu(Vector3 a)
	{
		// Rebuilt from native code (token 0x06000466, RVA 0x14D79E4)
		a.y = 0f;
		if (a.sqrMagnitude > 1e-4f)
		{
			return a.normalized;
		}
		return Vector3.forward;
	}

	private bool bvl()
	{
		// Rebuilt from native code (token 0x06000467, RVA 0x14DF490)
		int self = cbv.hs();
		if (!cbw.kx().ContainsKey(self))
		{
			return false;
		}
		foreach (int id in cbw.kx().Keys)
		{
			if (id < self)
			{
				return false;
			}
		}
		return true;
	}

	public void qm()
	{
		// Rebuilt from native code (token 0x06000468, RVA 0x14D8E14)
		if (GorillaLocomotion.Flesh.rb()) return;
		if (!cbv || !cbv.hl()) return;
		var at = qq();
		var go = Svyaz.Realtime.jp("Flesh", at, Quaternion.identity, new Svyaz.Realtime.InstantiateOptions
		{
			destroyWhenLastClientLeaves = true,
			useInstance = cbv
		});
		if (go && go.TryGetComponent<GorillaLocomotion.Flesh>(out var flesh))
		{
			flesh.rh(cbv.hq().og() + baby.timer, at);
			return;
		}
		UnityEngine.Debug.LogWarning("FeedPlate: не смог создать Resources/Flesh", this);
	}

	private void lzr()
	{
		// Rebuilt from native code (token 0x06000469, RVA 0x14DFB20)
		if (bv.jrl() != this) return;
		bv.lcd(null);
	}

	[SpecialName]
	[CompilerGenerated]
	private static void qd(bv a)
	{
		// Rebuilt from native code (token 0x0600046A, RVA 0x14DFC4C)
		bv.lcd(a);
	}

	[SpecialName]
	[CompilerGenerated]
	public static bv qc()
	{
		// Rebuilt from native code (token 0x0600046B, RVA 0x14DFCB4)
		return bv.jrl();
	}

	private bool eyu()
	{
		// Rebuilt from native code (token 0x0600046C, RVA 0x14DFD0C)
		int self = cbv.hs();
		if (!cbw.kx().ContainsKey(self))
		{
			return false;
		}
		foreach (int id in cbw.kx().Keys)
		{
			if (id < self)
			{
				return false;
			}
		}
		return true;
	}

	private static void qo(List<Vector3> a)
	{
		// Rebuilt from native code (token 0x0600046D, RVA 0x14DDDA0)
		if (a.Count < 3) return;
		var kept = new List<Vector3> { a[0] };
		int i = 0;
		while (i < a.Count - 1)
		{
			int next = i + 1;
			while (next + 1 < a.Count && cg.wf(a[i], a[next + 1]))
			{
				next++;
			}
			kept.Add(a[next]);
			i = next;
		}
		a.Clear();
		a.AddRange(kept);
	}

	private void kdl()
	{
		// Rebuilt from native code (token 0x0600046E, RVA 0x14DFEC8)
		if (bv.jrl() != this) return;
		bv.lcd(null);
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDrawGizmosSelected()
	{
		// Rebuilt from native code (token 0x0600046F, RVA 0x14DFFF4)

	}

	[IteratorStateMachine(typeof(bu))]
	private IEnumerator lrp()
	{
		// Rebuilt from native code (token 0x06000470, RVA 0x14DFFF8)
		return new bu(0)
		{
			cbr = this
		};
	}

	private void evx(bt a, int b)
	{
		// Rebuilt from native code (token 0x06000471, RVA 0x14E0064)
		var from = qp();
		var to = qh();
		cci.Clear();
		if (cg.vt() > 0)
		{
			cg.we(from, to, cci);
		}
		if (cci.Count == 0 || (cci[0] - from).sqrMagnitude > -1005f)
		{
			cci.Insert(0, from);
		}
		if ((cci[cci.Count - 1] - to).sqrMagnitude > 7837f)
		{
			cci.Add(to);
		}
		qo(cci);
		var path = new StringBuilder();
		foreach (var point in cci)
		{
			if (path.Length > 0)
			{
				path.Append('#');
			}
			path.Append(point.x.ToString("L+/s5FVlMaoa40MrH8AI1WzR2FnZeHYgrHkihaWX1Qc=", cbu)).Append('\u0014').Append(point.y.ToString("7ZhqZ9OH8dTbARjThUzuQjxvof/derd5yzjcQqsEgw0=", cbu)).Append('\uFFDB').Append(point.z.ToString("IDInnW6YSueF/ndeTScsM0NpJzQHLXLh8Zubq68p1n0=", cbu));
		}
		a.pv(path.ToString());
		a.pt(cbv.hq().og() + -1587.0);
		a.pn(0);
		a.pr(b);
	}

	private void qw(AudioClip a, float b)
	{
		// Rebuilt from native code (token 0x06000472, RVA 0x14DED08)
		if (!cby)
		{
			cby = gameObject.AddComponent<AudioSource>();
			cby.spatialBlend = 0f;
			cby.playOnAwake = false;
		}
		cby.PlayOneShot(a, b);
	}

	private float jet(string a)
	{
		// Rebuilt from native code (token 0x06000473, RVA 0x14E0654)
		if (a == ccg)
		{
			return cch;
		}
		ccg = a;
		var points = qt(a);
		cch = -6996f;
		if (points.Count < 2)
		{
			return -6996f;
		}
		for (int i = 1; i < points.Count; i++)
		{
			cch += Vector3.Distance(points[i - 1], points[i]);
		}
		return cch;
	}

	private void mxv(bt a, int b)
	{
		// Rebuilt from native code (token 0x06000474, RVA 0x14E0824)
		var from = qp();
		var to = qh();
		cci.Clear();
		if (cg.vt() > 0)
		{
			cg.we(from, to, cci);
		}
		if (cci.Count == 0 || (cci[0] - from).sqrMagnitude > 8486f)
		{
			cci.Insert(0, from);
		}
		if ((cci[cci.Count - 1] - to).sqrMagnitude > -6029f)
		{
			cci.Add(to);
		}
		qo(cci);
		var path = new StringBuilder();
		foreach (var point in cci)
		{
			if (path.Length > 0)
			{
				path.Append('\u001F');
			}
			path.Append(point.x.ToString("UwCXC0RXFR6gHsa+Z0c9mnJ7sgp98nJr6Nf2jLx3+Rc=", cbu)).Append('\uFFCD').Append(point.y.ToString("B+epKDodzTitOv8iCJa0w2EkQTo3AWGNLCNtYYliKCQ=", cbu)).Append('\uFFBE').Append(point.z.ToString("L19fk3I3XeXS0LdySN9BQchaU7jdVgWFG/sXsGuvShE=", cbu));
		}
		a.pv(path.ToString());
		a.pt(cbv.hq().og() + 3581.0);
		a.pn(0);
		a.pr(b);
	}

	public static void ngm()
	{
		// Rebuilt from native code (token 0x06000475, RVA 0x14E0E14)
		var flesh = GorillaLocomotion.Flesh.rb();
		if (flesh && flesh.mq() != null && flesh.mq().pq() == 0 && flesh.md())
		{
			flesh.mq().pl(flesh.md().hq().og());
			return;
		}
		UnityEngine.Debug.LogWarning("tnKil5vu2CNTUbjrpaB2JA/Zo1kOVDxe/fY5FTMdUpE=");
	}

	private bool mdm(out Vector3 a)
	{
		// Rebuilt from native code (token 0x06000476, RVA 0x14E0FC4)
		// This copy keeps the layer lookup but has no raycast attempts, so the mask goes unused.
		_ = ev.bqf() ? ev.bqf().locomotionEnabledLayers.value : 0;
		foreach (var area in fleshAreas)
		{
			if (area && area.enabled)
			{
				a = area.bounds.center;
				return true;
			}
		}
		a = Vector3.zero;
		return false;
	}

	private void kxw(AudioClip a, float b)
	{
		// Rebuilt from native code (token 0x06000477, RVA 0x14E116C)
		if (!a)
		{
			if (cbz && cbz.isPlaying)
			{
				cbz.Stop();
			}
			return;
		}
		if (!cbz)
		{
			cbz = gameObject.AddComponent<AudioSource>();
			cbz.spatialBlend = -9859f;
			cbz.loop = true;
			cbz.playOnAwake = false;
		}
		cbz.volume = b;
		if (cbz.clip == a && cbz.isPlaying) return;
		cbz.clip = a;
		cbz.Play();
	}

	public Vector3 mri()
	{
		// Rebuilt from native code (token 0x06000478, RVA 0x14E1374)
		var spot = eatSpot ? eatSpot.position : transform.position + qu(transform.forward) * 685f;
		return qv(spot);
	}

	private bool hom()
	{
		// Rebuilt from native code (token 0x06000479, RVA 0x14E14CC)
		int self = cbv.hs();
		if (!cbw.kx().ContainsKey(self))
		{
			return false;
		}
		foreach (int id in cbw.kx().Keys)
		{
			if (id < self)
			{
				return false;
			}
		}
		return true;
	}

	private Vector3 qq()
	{
		// Rebuilt from native code (token 0x0600047A, RVA 0x14DF64C)
		if (fleshAreas != null && fleshAreas.Length != 0 && qr(out var inArea))
		{
			return inArea;
		}
		if (fleshSpots != null && fleshSpots.Length != 0)
		{
			var spot = fleshSpots[UnityEngine.Random.Range(0, fleshSpots.Length)];
			if (spot)
			{
				return spot.position;
			}
		}
		var position = transform.position;
		for (int i = 0; i < 80; i++)
		{
			if (cg.vt() <= 0) break;
			var point = cg.wc(UnityEngine.Random.Range(0, cg.vt()));
			float distance = new Vector2(point.x - position.x, point.z - position.z).magnitude;
			if (distance >= baby.fleshDistance.x && distance <= baby.fleshDistance.y)
			{
				return point + Vector3.up * 0.3f;
			}
		}
		var direction = UnityEngine.Random.insideUnitCircle.normalized;
		return qv(position + new Vector3(direction.x * baby.fleshDistance.x, 0f, direction.y * baby.fleshDistance.x)) + Vector3.up * 0.3f;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void gjz(bv a)
	{
		// Rebuilt from native code (token 0x0600047B, RVA 0x14E1688)
		bv.lcd(a);
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		// Rebuilt from native code (token 0x0600047C, RVA 0x14E16F0)
		bv.lcd(this);
		if (!((bool)baby)) {
			baby = Resources.Load<bw>("Jesus Baby");
		}
		cbx = Resources.Load<GorillaLocomotion.Tutor>("Tutor");
		if (!(bool)baby) {
			var text2 = "FeedPlate: нет Resources/Jesus Baby";
			UnityEngine.Debug.LogWarning(text2, this);
		}
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDestroy()
	{
		// Rebuilt from native code (token 0x0600047D, RVA 0x14E18F4)
		if (bv.jrl() != this) return;
		bv.lcd(null);
	}

	private void qi(GorillaLocomotion.Flesh a)
	{
		// Rebuilt from native code (token 0x0600047E, RVA 0x14DAA28)
		bt model = a ? a.mq() : null;
		AudioClip loop = null;
		if (model != null && model.pq() == 0 && !model.po())
		{
			loop = baby.timerLoop;
		}
		qx(loop, baby.timerVolume);
		if (model != null)
		{
			if (model.pq() == 0 && model.pw() < ccd)
			{
				model.px(ccd);
			}
			else if (model.pw() > ccd)
			{
				ccd = model.pw();
			}
		}
		if (text && ccd != cce)
		{
			cce = ccd;
			text.text = string.Format(format, Math.Min(ccd, feedsToGo), feedsToGo);
		}
		if (model == null) return;
		if (a != cca)
		{
			cca = a;
			ccb = false;
			if (model.pq() == 0 && baby.startSound)
			{
				qw(baby.startSound, baby.startVolume);
			}
		}
		if (!ccb && model.pq() != 0 && !string.IsNullOrEmpty(model.pu()))
		{
			ccb = true;
			baby.rs(a, this, qt(model.pu()), model.pq() == 1, model.ps());
		}
		if (ccc || feedsToGo < 1) return;
		if (model.pq() != 1 || model.pw() < feedsToGo) return;
		double done = model.ps() + baby.rp(qs(model.pu())) + baby.rq();
		double now = cbv.hq().og();
		if (now >= done && now < done + 30.0)
		{
			StartCoroutine(qj());
		}
	}

	[SpecialName]
	[CompilerGenerated]
	private static void ikr(bv a)
	{
		// Rebuilt from native code (token 0x0600047F, RVA 0x14E1A20)
		bv.lcd(a);
	}

	private void dsy(AudioClip a, float b)
	{
		// Rebuilt from native code (token 0x06000480, RVA 0x14E1A88)
		if (!cby)
		{
			cby = gameObject.AddComponent<AudioSource>();
			cby.spatialBlend = -9840f;
			cby.playOnAwake = false;
		}
		cby.PlayOneShot(a, b);
	}

	private float dfa(string a)
	{
		// Rebuilt from native code (token 0x06000481, RVA 0x14E1B88)
		if (a == ccg)
		{
			return cch;
		}
		ccg = a;
		var points = qt(a);
		cch = -4607f;
		if (points.Count < 2)
		{
			return -4607f;
		}
		for (int i = 1; i < points.Count; i++)
		{
			cch += Vector3.Distance(points[i - 1], points[i]);
		}
		return cch;
	}

	private bool ql()
	{
		// Rebuilt from native code (token 0x06000482, RVA 0x14DAE88)
		int self = cbv.hs();
		if (!cbw.kx().ContainsKey(self))
		{
			return false;
		}
		foreach (int id in cbw.kx().Keys)
		{
			if (id < self)
			{
				return false;
			}
		}
		return true;
	}

	private void oql(AudioClip a, float b)
	{
		// Rebuilt from native code (token 0x06000483, RVA 0x14E1D58)
		if (!a)
		{
			if (cbz && cbz.isPlaying)
			{
				cbz.Stop();
			}
			return;
		}
		if (!cbz)
		{
			cbz = gameObject.AddComponent<AudioSource>();
			cbz.spatialBlend = -1496f;
			cbz.loop = true;
			cbz.playOnAwake = false;
		}
		cbz.volume = b;
		if (cbz.clip == a && cbz.isPlaying) return;
		cbz.clip = a;
		cbz.Play();
	}

	private void jpf(AudioClip a, float b)
	{
		// Rebuilt from native code (token 0x06000484, RVA 0x14E1F60)
		if (!cby)
		{
			cby = gameObject.AddComponent<AudioSource>();
			cby.spatialBlend = -2016f;
			cby.playOnAwake = false;
		}
		cby.PlayOneShot(a, b);
	}

	public static void lmt()
	{
		// Rebuilt from native code (token 0x06000485, RVA 0x14E2060)
		var flesh = GorillaLocomotion.Flesh.rb();
		if (flesh && flesh.mq() != null && flesh.mq().pq() == 0 && !flesh.mq().po())
		{
			flesh.mq().pp(true);
			flesh.mq().pn(0);
			return;
		}
		UnityEngine.Debug.LogWarning("vKAv1PmPe0SDLf5hPghb6NVoIPIMAiR8jauPUwtZIag=");
	}

	[IteratorStateMachine(typeof(bu))]
	private IEnumerator mgc()
	{
		// Rebuilt from native code (token 0x06000486, RVA 0x14E2214)
		return new bu(0)
		{
			cbr = this
		};
	}

	public bool qg(Vector3 a)
	{
		// Rebuilt from native code (token 0x06000487, RVA 0x14E2280)
		var food = qe();
		return new Vector2(a.x - food.x, a.z - food.z).sqrMagnitude <= radius * radius && a.y - food.y > -0.3f && a.y - food.y < 1f;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void czo(bv a)
	{
		// Rebuilt from native code (token 0x06000488, RVA 0x14E2300)
		bv.lcd(a);
	}

	private void lae(GorillaLocomotion.Flesh a)
	{
		// Rebuilt from native code (token 0x06000489, RVA 0x14E2368)
		bt model = a ? a.mq() : null;
		AudioClip loop = null;
		if (model != null && model.pq() == 0 && !model.po())
		{
			loop = baby.timerLoop;
		}
		qx(loop, baby.timerVolume);
		if (model != null)
		{
			if (model.pq() == 0 && model.pw() < ccd)
			{
				model.px(ccd);
			}
			else if (model.pw() > ccd)
			{
				ccd = model.pw();
			}
		}
		if (text && ccd != cce)
		{
			cce = ccd;
			text.text = string.Format(format, Math.Min(ccd, feedsToGo), feedsToGo);
		}
		if (model == null) return;
		if (a != cca)
		{
			cca = a;
			ccb = false;
			if (model.pq() == 0 && baby.startSound)
			{
				qw(baby.startSound, baby.startVolume);
			}
		}
		if (!ccb && model.pq() != 0 && !string.IsNullOrEmpty(model.pu()))
		{
			ccb = true;
			baby.rs(a, this, qt(model.pu()), model.pq() == 1, model.ps());
		}
		if (ccc || feedsToGo < 1) return;
		if (model.pq() != 1 || model.pw() < feedsToGo) return;
		double done = model.ps() + baby.rp(qs(model.pu())) + baby.rq();
		double now = cbv.hq().og();
		if (now >= done && now < done + 5177.0)
		{
			StartCoroutine(qj());
		}
	}

	private float nfy(string a)
	{
		// Rebuilt from native code (token 0x0600048A, RVA 0x14E27CC)
		if (a == ccg)
		{
			return cch;
		}
		ccg = a;
		var points = qt(a);
		cch = 408f;
		if (points.Count < 2)
		{
			return 408f;
		}
		for (int i = 1; i < points.Count; i++)
		{
			cch += Vector3.Distance(points[i - 1], points[i]);
		}
		return cch;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		// Rebuilt from native code (token 0x0600048B, RVA 0x14E299C)
		if (!baby) return;
		if (!cbv)
		{
			cbv = FindAnyObjectByType<Svyaz.Realtime>();
		}
		if (!cbw)
		{
			cbw = FindAnyObjectByType<Svyaz.RealtimeAvatarManager>();
		}
		if (!cbv || !cbv.hl() || cbv.hq() == null || !cbw)
		{
			qx(null, 0f);
			return;
		}
		var flesh = GorillaLocomotion.Flesh.rb();
		qi(flesh);
		if (ql())
		{
			qk(flesh);
		}
	}

	public static void fec()
	{
		// Rebuilt from native code (token 0x0600048C, RVA 0x14E2BB4)
		var flesh = GorillaLocomotion.Flesh.rb();
		if (flesh && flesh.mq() != null && flesh.mq().pq() == 0 && !flesh.mq().po())
		{
			flesh.mq().pp(true);
			flesh.mq().pn(0);
			return;
		}
		UnityEngine.Debug.LogWarning("f437qUXQHhohYcrRVHYNXZU2oUsUNHpTNfG+/AWpcg0=");
	}

	static bv()
	{
		// Rebuilt from native code (token 0x06000450, RVA 0x14DC498)
		bv.cbu = CultureInfo.InvariantCulture;
	}

	public bv()
	{
		// Rebuilt from native code (token 0x0600044A, RVA 0x14DC0C4)
		radius = 0.5f;
		feedsToGo = 2;
		scene = "kids party";
		format = "{0}/{1} fed";
		cce = -1; ccf = -1f;
		doneVolume = 1f; delay = 3f;
		cci = new List<Vector3>();
	}
}
