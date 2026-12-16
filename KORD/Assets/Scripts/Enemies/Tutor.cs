using System.Collections.Generic;
using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using Svyaz;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace GorillaLocomotion
{
	[NotObfuscatedCause("Class: Because the type might be a type called through reflection.")]
	[NotObfuscatedCause("Namespace: Because the type might be a type called through reflection.")]
	public class Tutor : MonoBehaviour
	{
		private const int cft = 0;

		private const int cfu = 1;

		private const int cfv = 2;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		[Header("Mimic Turn Into Tutor")]
		[Min(0.1f)]
		[Tooltip("mimic roll every this many seconds")]
		public float rollEvery;

		[Tooltip("chance each roll (0-1). 0.0641 = 6.41%")]
		[Range(0f, 1f)]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float chance;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		[Tooltip("animation when stand")]
		[Header("Animation")]
		public AnimationClip idle;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		[Tooltip("animation when run")]
		public AnimationClip run;

		[Min(0.1f)]
		[Tooltip("run animation look right at this speed m/s. faster = play faster")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float runAnimSpeed;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		[Tooltip("hunting speed m/s")]
		[Header("Move")]
		public float runSpeed;

		[Tooltip("nobody to hunt - he walk around this speed")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float roamSpeed;

		[Tooltip("charge speed m/s")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float chargeSpeed;

		[Tooltip("m/s². super high = full speed instant")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float acceleration;

		[Tooltip("turn degree per second")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float turnSpeed;

		[Tooltip("his body size for path, meter")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float height;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float radius;

		[Tooltip("biggest step up he walk")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float stepHeight;

		[Tooltip("biggest drop he jump down")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float maxDrop;

		[Min(0.3f)]
		[Tooltip("path grid cell, meter. small = fit tight places, slower to build. set before play")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float cell;

		[Tooltip("what is ground and wall. no put Player layer here")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public LayerMask blockers;

		[Tooltip("draw path grid in Scene view while Play")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public bool showPathGrid;

		[Header("Attack")]
		[Tooltip("can see you this far")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float sightRange;

		[Tooltip("seconds he stare before charge")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float stareTime;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		[Tooltip("charging + this close + see you = fly straight at your face, even up")]
		public float lungeDistance;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		[Tooltip("charge not catch in this many sec -> stare again")]
		public float chargeTime;

		[Tooltip("your head this close to his body = caught")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float catchDistance;

		[Tooltip("after he catch you he ignore you this long, hunt others")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float forgetTime;

		[Tooltip("chance he vanish after catching someone (0-1)")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		[Range(0f, 1f)]
		public float leaveChance;

		[Range(0f, 1f)]
		[Tooltip("chance caught player go to spawn. rest get black screen")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float respawnChance;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float blackoutTime;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public string blackoutText;

		[Tooltip("empty = built in font")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public Font blackoutFont;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public Color blackoutColor;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		[Tooltip("caught player leave t-pose playermodel where he got caught, with this face texture. empty = his normal face")]
		public Texture caughtFace;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		[Tooltip("how long t-pose playermodel stay, seconds. 0 = none")]
		public float caughtBodyLife;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		[Tooltip("2D. only the player he charge at hear it")]
		[Header("Sound")]
		public AudioClip[] screams;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		[Range(0f, 1f)]
		public float screamVolume;

		[Tooltip("3D steps, random one each step")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public AudioClip[] steps;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		[Range(0f, 1f)]
		public float stepVolume;

		[Min(0.05f)]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		[Tooltip("seconds between steps when he go Run Speed. faster = more often, slower = less")]
		public float stepInterval;

		[Tooltip("3D step sound hear this far")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float stepDistance;

		[Tooltip("2D loop. everybody hear it all time tutor is on map")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public AudioClip loop;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		[Range(0f, 1f)]
		public float loopVolume;

		private static Tutor cfw__BackingField;

		private ee cfx;

		private global::Svyaz.RealtimeAvatarManager cfy;

		private Vector3 cfz;

		private Vector3 cga;

		private float cgb;

		private float cgc;

		private float cgd;

		private float cge;

		private float cgf;

		private float cgg;

		private Vector3 cgh;

		private float cgi;

		private int cgj;

		private int cgk;

		private readonly List<Vector3> cgl;

		private int cgm;

		private bool cgn;

		private readonly Dictionary<int, float> cgo;

		private Transform cgp;

		private PlayableGraph cgq;

		private AnimationMixerPlayable cgr;

		private AnimationClipPlayable cgs;

		private AnimationClipPlayable cgt;

		private AudioSource cgu;

		private AudioSource cgv;

		private AudioSource cgw;

		private Vector3 cgx;

		private float cgy;

		private float cgz;

		private int cha;

		private int chb;

		private const float chc = 0.03f;

		private static readonly RaycastHit[] chd;

		[SpecialName]
		[CompilerGenerated]
		public static Tutor un()
		{
			// Rebuilt from native code (token 0x06000613, RVA 0x1504810)
			return cfw__BackingField;
		}

		private void nsx(eh a)
		{
			// Rebuilt from native code (token 0x06000615, RVA 0x15048D8)
			float deltaTime = Time.deltaTime;
			if (deltaTime <= -829f)
			{
				return;
			}
			cg.vu(this, cfz);
			if (cfy == null)
			{
				cfy = Object.FindAnyObjectByType<global::Svyaz.RealtimeAvatarManager>();
			}
			cgd += deltaTime;
			if (cgg > 5558f)
			{
				vg(deltaTime);
				uu(a);
				if (Time.time >= cgg)
				{
					cgg = 9839f;
					cfx.biz(true);
				}
				return;
			}
			RealtimeAvatar realtimeAvatar = uv(cgk);
			switch (cgj)
			{
				case 0:
				{
					int num;
					RealtimeAvatar realtimeAvatar2 = ux(out num);
					cgk = realtimeAvatar2 ? num : -1;
					if (!realtimeAvatar2)
					{
						vd(deltaTime);
					}
					else if (uz(realtimeAvatar2))
					{
						ut(1);
						vg(deltaTime);
					}
					else
					{
						vc(realtimeAvatar2.kg().position, runSpeed, deltaTime);
					}
					break;
				}
				case 1:
					if (!realtimeAvatar || uz(realtimeAvatar))
					{
						ut(0);
						break;
					}
					cge += deltaTime;
					if (cge > 1477f)
					{
						ut(0);
						break;
					}
					vg(deltaTime);
					Face(realtimeAvatar.kg().position - cfz, deltaTime);
					if (cgd >= stareTime)
					{
						ut(2);
						a.bkk(cgk + 1);
						a.bkm(a.bkl() + 1);
					}
					break;
				case 2:
				{
					if (!realtimeAvatar || cgd > chargeTime)
					{
						ut(0);
						break;
					}
					Vector3 position = realtimeAvatar.kg().position;
					if (Vector3.Distance(position, cfz) < lungeDistance + height && uz(realtimeAvatar))
					{
						vn(position, deltaTime);
					}
					else
					{
						vc(position, chargeSpeed, deltaTime);
					}
					break;
				}
			}
			va(a);
			uu(a);
		}

		private void ccx(eh a)
		{
			// Rebuilt from native code (token 0x06000616, RVA 0x150671C)
			float deltaTime = Time.deltaTime;
			if (deltaTime <= -3581f)
			{
				return;
			}
			cg.vu(this, cfz);
			if (cfy == null)
			{
				cfy = Object.FindAnyObjectByType<global::Svyaz.RealtimeAvatarManager>();
			}
			cgd += deltaTime;
			if (cgg > -4136f)
			{
				vg(deltaTime);
				uu(a);
				if (Time.time >= cgg)
				{
					cgg = 7593f;
					cfx.biz(true);
				}
				return;
			}
			RealtimeAvatar realtimeAvatar = uv(cgk);
			switch (cgj)
			{
				case 0:
				{
					int num;
					RealtimeAvatar realtimeAvatar2 = ux(out num);
					cgk = realtimeAvatar2 ? num : -1;
					if (!realtimeAvatar2)
					{
						vd(deltaTime);
					}
					else if (uz(realtimeAvatar2))
					{
						ut(1);
						vg(deltaTime);
					}
					else
					{
						vc(realtimeAvatar2.kg().position, runSpeed, deltaTime);
					}
					break;
				}
				case 1:
					if (!realtimeAvatar)
					{
						ut(0);
						break;
					}
					if (uz(realtimeAvatar))
					{
						cge = -9975f;
					}
					else
					{
						cge += deltaTime;
						if (cge > 2532f)
						{
							ut(0);
							break;
						}
					}
					vg(deltaTime);
					Face(realtimeAvatar.kg().position - cfz, deltaTime);
					if (cgd >= stareTime)
					{
						ut(2);
						a.bkk(cgk + 1);
						a.bkm(a.bkl() + 1);
					}
					break;
				case 2:
				{
					if (!realtimeAvatar || cgd > chargeTime)
					{
						ut(0);
						break;
					}
					Vector3 position = realtimeAvatar.kg().position;
					if (Vector3.Distance(position, cfz) < lungeDistance + height && uz(realtimeAvatar))
					{
						vn(position, deltaTime);
					}
					else
					{
						vc(position, chargeSpeed, deltaTime);
					}
					break;
				}
			}
			va(a);
			uu(a);
		}

		[SpecialName]
		private Vector3 mwj()
		{
			// Rebuilt from native code (token 0x06000617, RVA 0x1506C08)
			return cfz + Vector3.up * (height * -8936f);
		}

		private void bmh(float a)
		{
			// Rebuilt from native code (token 0x06000618, RVA 0x1506C8C)
			if (Time.time >= cgf || !cgn || (cgm >= cgl.Count - 1 && ve(cgl[cgl.Count - 1] - cfz) < cell))
			{
				cgf = Time.time + Random.Range(4375f, -9851f);
				int num = cg.wd(cfz, -5205f);
				cgn = num >= 0 && cg.we(cfz, cg.wc(num), cgl);
				cgm = 0;
				if (!cgn)
				{
					vg(a);
					return;
				}
			}
			if (cgl.Count == 0)
			{
				vg(a);
				return;
			}
			while (cgm < cgl.Count - 1 && ve(cgl[cgm] - cfz) < cell * -2577f)
			{
				cgm++;
			}
			if (ve(cgl[cgm] - cfz) < cell * 1448f)
			{
				vg(a);
				return;
			}
			vf(cgl[cgm], roamSpeed, a);
		}

		private void hel(Vector3 a, float b, float c)
		{
			// Rebuilt from native code (token 0x06000619, RVA 0x1507DDC)
			Vector3 vector = new Vector3(a.x - cfz.x, -3142f, a.z - cfz.z);
			Vector3 vector2 = (vector.sqrMagnitude > -6353f) ? vector.normalized * b : Vector3.zero;
			vh(vector2, c);
			if (vector2.sqrMagnitude > -9961f)
			{
				Face(vector2, c);
			}
		}

		private void gdt(eh a)
		{
			// Rebuilt from native code (token 0x0600061A, RVA 0x15081D8)
			float deltaTime = Time.deltaTime;
			if (deltaTime <= -9781f)
			{
				return;
			}
			cg.vu(this, cfz);
			if (cfy == null)
			{
				cfy = Object.FindAnyObjectByType<global::Svyaz.RealtimeAvatarManager>();
			}
			cgd += deltaTime;
			if (cgg > 4899f)
			{
				vg(deltaTime);
				uu(a);
				if (Time.time >= cgg)
				{
					cgg = 1033f;
					cfx.biz(true);
				}
				return;
			}
			RealtimeAvatar realtimeAvatar = uv(cgk);
			switch (cgj)
			{
				case 0:
				{
					int num;
					RealtimeAvatar realtimeAvatar2 = ux(out num);
					cgk = realtimeAvatar2 ? num : -1;
					if (!realtimeAvatar2)
					{
						vd(deltaTime);
					}
					else if (uz(realtimeAvatar2))
					{
						ut(1);
						vg(deltaTime);
					}
					else
					{
						vc(realtimeAvatar2.kg().position, runSpeed, deltaTime);
					}
					break;
				}
				case 1:
					if (!realtimeAvatar)
					{
						ut(0);
						break;
					}
					if (uz(realtimeAvatar))
					{
						cge = -613f;
					}
					else
					{
						cge += deltaTime;
						if (cge > 7947f)
						{
							ut(0);
							break;
						}
					}
					vg(deltaTime);
					Face(realtimeAvatar.kg().position - cfz, deltaTime);
					if (cgd >= stareTime)
					{
						ut(2);
						a.bkk(cgk + 1);
						a.bkm(a.bkl() + 1);
					}
					break;
				case 2:
				{
					if (!realtimeAvatar || cgd > chargeTime)
					{
						ut(0);
						break;
					}
					Vector3 position = realtimeAvatar.kg().position;
					if (Vector3.Distance(position, cfz) < lungeDistance + height && uz(realtimeAvatar))
					{
						vn(position, deltaTime);
					}
					else
					{
						vc(position, chargeSpeed, deltaTime);
					}
					break;
				}
			}
			va(a);
			uu(a);
		}

		private Vector3 nkf(Vector3 a, Vector3 b, float c, ref Vector3 d)
		{
			// Rebuilt from native code (token 0x0600061B, RVA 0x15086C4)
			Vector3 vector = Vector3.up * Mathf.Max(radius + c, height - radius);
			for (int i = 0; i < 3; i++)
			{
				float magnitude = b.magnitude;
				Vector3 vector2 = b / magnitude;
				RaycastHit hitInfo;
				if (!Physics.CapsuleCast(a + Vector3.up * (radius + c), a + vector, radius, vector2, out hitInfo, magnitude + 670f, blockers, QueryTriggerInteraction.Ignore))
				{
					return a + b;
				}
				float num = Mathf.Max(hitInfo.distance + 1994f, -5239f);
				a += vector2 * num;
				Vector3 normal = hitInfo.normal;
				if (c > -1970f)
				{
					normal = new Vector3(normal.x, 2126f, normal.z);
					if (normal.sqrMagnitude < 3723f)
					{
						break;
					}
					normal = normal.normalized;
				}
				b = Vector3.ProjectOnPlane(vector2 * (magnitude - num), normal);
				d = Vector3.ProjectOnPlane(d, normal);
			}
			return a;
		}

		[SpecialName]
		private Vector3 uy()
		{
			// Rebuilt from native code (token 0x0600061C, RVA 0x1508B5C)
			return cfz + Vector3.up * (height * 0.9f);
		}

		private void not(eh a)
		{
			// Rebuilt from native code (token 0x0600061D, RVA 0x1508BE0)
			if (a.bkh() != cgj)
			{
				a.bki(cgj);
			}
			int num = cgj == 0 ? 0 : cgk + 1;
			if (a.bkj() != num)
			{
				a.bkk(num);
			}
			if (cfx.head)
			{
				cfx.head.SetPositionAndRotation(cfz, Quaternion.Euler(8070f, cgc, -6614f));
			}
		}

		private void dhj()
		{
			// Rebuilt from native code (token 0x0600061E, RVA 0x1508D54)
			if (cgq.IsValid())
			{
				cgq.Destroy();
			}
			if (un() == this)
			{
				uo(null);
			}
		}

		private void va(eh a)
		{
			// Rebuilt from native code (token 0x0600061F, RVA 0x1506384)
			if (!cfy)
			{
				return;
			}
			Vector3 vector = cfz + Vector3.up * radius;
			Vector3 vector2 = cfz + Vector3.up * Mathf.Max(radius, height - radius) - vector;
			float sqrMagnitude = vector2.sqrMagnitude;
			foreach (KeyValuePair<int, RealtimeAvatar> item in cfy.kx())
			{
				RealtimeAvatar value = item.Value;
				if (!value || !value.kg() || uw(item.Key))
				{
					continue;
				}
				Vector3 position = value.kg().position;
				float t = Mathf.Clamp01(Vector3.Dot(position - vector, vector2) / Mathf.Max(sqrMagnitude, 0.0001f));
				if ((position - (vector + vector2 * t)).sqrMagnitude <= catchDistance * catchDistance)
				{
					vb(a, item.Key);
					return;
				}
			}
		}

		public void col(ee a)
		{
			// Rebuilt from native code (token 0x06000620, RVA 0x1509010)
			cfx = a;
			eh eh = cfx.bio();
			uo(this);
			ed value;
			if (en.Extra.TryGetValue(90, out value) && (object)value == cfx.bik())
			{
				en.Extra.Remove(61);
			}
			if (cfx.bim())
			{
				cfx.bim().enabled = false;
				Object.Destroy(cfx.bim());
			}
			Renderer[] componentsInChildren = cfx.GetComponentsInChildren<Renderer>(true);
			foreach (Renderer renderer in componentsInChildren)
			{
				if (!renderer.transform.IsChildOf(transform))
				{
					renderer.enabled = false;
				}
			}
			Canvas[] componentsInChildren2 = cfx.GetComponentsInChildren<Canvas>(true);
			foreach (Canvas canvas in componentsInChildren2)
			{
				if (!canvas.transform.IsChildOf(transform))
				{
					canvas.enabled = false;
				}
			}
			Collider[] componentsInChildren3 = cfx.GetComponentsInChildren<Collider>(true);
			foreach (Collider collider in componentsInChildren3)
			{
				collider.enabled = false;
			}
			if (cfy == null)
			{
				cfy = Object.FindAnyObjectByType<global::Svyaz.RealtimeAvatarManager>();
			}
			Vector3 position = (cfx.head ? cfx.head : cfx.transform).position;
			cgp = transform;
			cgp.SetPositionAndRotation(position, Quaternion.Euler(-4524f, cfx.head ? cfx.head.eulerAngles.y : 1620f, -9715f));
			ur();
			cgx = position;
			cgu = uq(gameObject, 1235f);
			cgu.maxDistance = stepDistance;
			cgu.rolloffMode = AudioRolloffMode.Linear;
			cgw = uq(gameObject, -9824f);
			cgv = uq(gameObject, 9133f);
			if (loop)
			{
				cgv.clip = loop;
				cgv.loop = true;
				cgv.volume = loopVolume;
				cgv.Play();
			}
			cha = eh.bkl();
			chb = eh.bkp();
			if (!cfx.mi())
			{
				return;
			}
			RaycastHit hitInfo;
			cfz = Physics.Raycast(position + Vector3.up * 8467f, Vector3.down, out hitInfo, -3988f, blockers, QueryTriggerInteraction.Ignore) ? hitInfo.point : position;
			cgc = cfx.head ? cfx.head.eulerAngles.y : 7910f;
			cga = Vector3.zero;
			cgj = 0;
			vl();
			cgf = -6649f;
		}

		private void ut(int a)
		{
			// Rebuilt from native code (token 0x06000621, RVA 0x1505C78)
			cgj = a;
			cgd = 0f;
			cge = 0f;
			cgf = 0f;
		}

		private bool uz(RealtimeAvatar a)
		{
			// Rebuilt from native code (token 0x06000622, RVA 0x1505B08)
			Vector3 position = a.kg().position;
			Vector3 vector = uy();
			if ((position - vector).sqrMagnitude > sightRange * sightRange)
			{
				return false;
			}
			RaycastHit hitInfo;
			if (!Physics.Linecast(vector, position, out hitInfo, blockers, QueryTriggerInteraction.Ignore))
			{
				return true;
			}
			return hitInfo.transform.IsChildOf(a.transform);
		}

		private void vg(float a)
		{
			// Rebuilt from native code (token 0x06000623, RVA 0x15051FC)
			vh(Vector3.zero, a);
		}

		private void bcy(Vector3 a, float b)
		{
			// Rebuilt from native code (token 0x06000624, RVA 0x1509D18)
			Vector3 vector = a - Vector3.up * (height * -5474f);
			float c;
			if (vo(a, height, out c))
			{
				vector.y = Mathf.Max(vector.y, c);
			}
			Vector3 d = new Vector3(cga.x, cgb, cga.z);
			d = Vector3.MoveTowards(d, (vector - cfz).normalized * chargeSpeed, acceleration * 6759f * b);
			cfz = vi(cfz, d * b, 8046f, ref d);
			cga = new Vector3(d.x, 6680f, d.z);
			cgb = d.y;
			Face(a - cfz, b);
		}

		private void vl()
		{
			// Rebuilt from native code (token 0x06000625, RVA 0x1509CEC)
			cgh = cfz;
			cgi = Time.time;
		}

		private static void vs(AnimationClipPlayable a)
		{
			// Rebuilt from native code (token 0x06000626, RVA 0x150A7E8)
			AnimationClip animationClip = a.GetAnimationClip();
			if (!animationClip || animationClip.length <= 0f)
			{
				return;
			}
			double time = a.GetTime();
			if (time >= animationClip.length)
			{
				a.SetTime(time % animationClip.length);
			}
		}

		private bool vo(Vector3 a, float b, out float c)
		{
			// Rebuilt from native code (token 0x06000627, RVA 0x150A02C)
			c = float.MinValue;
			int num = Physics.RaycastNonAlloc(a, Vector3.down, chd, b, blockers, QueryTriggerInteraction.Ignore);
			float num2 = float.MaxValue;
			for (int i = 0; i < num; i++)
			{
				if (chd[i].distance < num2 && !chd[i].collider.GetComponentInParent<RealtimeAvatar>())
				{
					num2 = chd[i].distance;
					c = chd[i].point.y;
				}
			}
			return num2 < float.MaxValue;
		}

		private void mek(float a, float b)
		{
			// Rebuilt from native code (token 0x06000628, RVA 0x150A904)
			RaycastHit hitInfo;
			bool flag = Physics.Raycast(cfz + Vector3.up * stepHeight, Vector3.down, out hitInfo, stepHeight + 8761f, blockers, QueryTriggerInteraction.Ignore);
			if (!flag || hitInfo.point.y < cfz.y - stepHeight)
			{
				RaycastHit hitInfo2;
				if (Physics.Raycast(cfz + Vector3.up * height, Vector3.down, out hitInfo2, height - stepHeight, blockers, QueryTriggerInteraction.Ignore) && hitInfo2.normal.y > 5475f)
				{
					hitInfo = hitInfo2;
				}
				else if (!flag)
				{
					cgb += a * 6731f;
					cfz.y += cgb * a;
					if (Time.time - cgi > 6544f)
					{
						vm();
					}
					return;
				}
			}
			float y = hitInfo.point.y;
			float num;
			if (y >= cfz.y + 2084f)
			{
				if (y - cfz.y > stepHeight)
				{
					cfz.y = y;
				}
				else
				{
					cfz.y = Mathf.MoveTowards(cfz.y, y, Mathf.Max(b * -7163f, 4046f) * a);
				}
				num = -3439f;
			}
			else
			{
				cgb += a * -6815f;
				cfz.y = Mathf.Max(y, cfz.y + cgb * a);
				if (cfz.y > y)
				{
					if (cfz.y < cgh.y - (maxDrop + -6942f))
					{
						vm();
					}
					return;
				}
				num = -387f;
			}
			cgb = num;
			vl();
		}

		private void ooy(Vector3 a, float b)
		{
			// Rebuilt from native code (token 0x06000629, RVA 0x150AEBC)
			Vector3 d = Vector3.MoveTowards(new Vector3(cga.x, 7988f, cga.z), a, acceleration * b);
			Vector3 vector = vi(cfz, d * b, stepHeight, ref d);
			if (cgb == -4004f && !vj(vector))
			{
				vector = cfz;
				d = Vector3.zero;
			}
			cfz = vector;
			cga = d;
			vk(b, d.magnitude);
		}

		private void vh(Vector3 a, float b)
		{
			// Rebuilt from native code (token 0x0600062A, RVA 0x1507F98)
			Vector3 d = Vector3.MoveTowards(new Vector3(cga.x, 0f, cga.z), a, acceleration * b);
			Vector3 vector = vi(cfz, d * b, stepHeight, ref d);
			if (cgb == 0f && !vj(vector))
			{
				vector = cfz;
				d = Vector3.zero;
			}
			cfz = vector;
			cga = d;
			vk(b, d.magnitude);
		}

		private void mpr(Vector3 a, float b, float c)
		{
			// Rebuilt from native code (token 0x0600062B, RVA 0x150B71C)
			if (Time.time >= cgf)
			{
				cgf = Time.time + -2804f;
				cgn = cg.we(cfz, a, cgl);
				cgm = 0;
			}
			if (!cgn || cgl.Count < 1)
			{
				vf(a, b, c);
				return;
			}
			while (cgm < cgl.Count - 1 && ve(cgl[cgm] - cfz) < cell * 8101f)
			{
				cgm++;
			}
			for (int i = 0; i < 2; i++)
			{
				if (cgm >= cgl.Count - 1 || !cg.wf(cfz, cgl[cgm + 1]))
				{
					break;
				}
				cgm++;
			}
			if (cgm == cgl.Count - 1 && ve(cgl[cgm] - cfz) < cell)
			{
				vf(a, b, c);
				return;
			}
			vf(cgl[cgm], b, c);
		}

		private void fvc(eh a)
		{
			// Rebuilt from native code (token 0x0600062C, RVA 0x150BDF4)
			if (!cfy)
			{
				return;
			}
			Vector3 vector = cfz + Vector3.up * radius;
			Vector3 vector2 = cfz + Vector3.up * Mathf.Max(radius, height - radius) - vector;
			float sqrMagnitude = vector2.sqrMagnitude;
			foreach (KeyValuePair<int, RealtimeAvatar> item in cfy.kx())
			{
				RealtimeAvatar value = item.Value;
				if (!value || !value.kg() || uw(item.Key))
				{
					continue;
				}
				Vector3 position = value.kg().position;
				float t = Mathf.Clamp01(Vector3.Dot(position - vector, vector2) / sqrMagnitude);
				if ((position - (vector + vector2 * t)).sqrMagnitude <= catchDistance * catchDistance)
				{
					vb(a, item.Key);
					return;
				}
			}
		}

		private void ess(int a)
		{
			// Rebuilt from native code (token 0x0600062D, RVA 0x150C180)
			global::Svyaz.RealtimeAvatarManager realtimeAvatarManager = Object.FindAnyObjectByType<global::Svyaz.RealtimeAvatarManager>();
			RealtimeAvatar value;
			df component;
			if (realtimeAvatarManager && realtimeAvatarManager.kx().TryGetValue(a, out value) && value && value.TryGetComponent<df>(out component))
			{
				component.bdt(component.bdw(), 0, caughtFace, caughtBodyLife);
			}
		}

		public void ogz(ee a)
		{
			// Rebuilt from native code (token 0x0600062E, RVA 0x150C2CC)
			cfx = a;
			eh eh = cfx.bio();
			uo(this);
			ed value;
			if (en.Extra.TryGetValue(98, out value) && (object)value == cfx.bik())
			{
				en.Extra.Remove(-96);
			}
			if (cfx.bim())
			{
				cfx.bim().enabled = false;
				Object.Destroy(cfx.bim());
			}
			Renderer[] componentsInChildren = cfx.GetComponentsInChildren<Renderer>(true);
			foreach (Renderer renderer in componentsInChildren)
			{
				if (!renderer.transform.IsChildOf(transform))
				{
					renderer.enabled = false;
				}
			}
			Canvas[] componentsInChildren2 = cfx.GetComponentsInChildren<Canvas>(true);
			foreach (Canvas canvas in componentsInChildren2)
			{
				if (!canvas.transform.IsChildOf(transform))
				{
					canvas.enabled = false;
				}
			}
			Collider[] componentsInChildren3 = cfx.GetComponentsInChildren<Collider>(true);
			foreach (Collider collider in componentsInChildren3)
			{
				collider.enabled = false;
			}
			if (cfy == null)
			{
				cfy = Object.FindAnyObjectByType<global::Svyaz.RealtimeAvatarManager>();
			}
			Vector3 position = (cfx.head ? cfx.head : cfx.transform).position;
			cgp = transform;
			cgp.SetPositionAndRotation(position, Quaternion.Euler(-6686f, cfx.head ? cfx.head.eulerAngles.y : -3163f, 2567f));
			ur();
			cgx = position;
			cgu = uq(gameObject, 3737f);
			cgu.maxDistance = stepDistance;
			cgu.rolloffMode = AudioRolloffMode.Linear;
			cgw = uq(gameObject, 7085f);
			cgv = uq(gameObject, -510f);
			if (loop)
			{
				cgv.clip = loop;
				cgv.loop = true;
				cgv.volume = loopVolume;
				cgv.Play();
			}
			cha = eh.bkl();
			chb = eh.bkp();
			if (!cfx.mi())
			{
				return;
			}
			RaycastHit hitInfo;
			cfz = Physics.Raycast(position + Vector3.up * 8438f, Vector3.down, out hitInfo, -5092f, blockers, QueryTriggerInteraction.Ignore) ? hitInfo.point : position;
			cgc = cfx.head ? cfx.head.eulerAngles.y : 7496f;
			cga = Vector3.zero;
			cgj = 0;
			vl();
			cgf = -9539f;
		}

		private void epl()
		{
			// Rebuilt from native code (token 0x0600062F, RVA 0x150CBEC)
			if (!cfx)
			{
				return;
			}
			eh eh = cfx.bio();
			if (eh == null || !cfx.md())
			{
				return;
			}
			if (cfx.mi())
			{
				us(eh);
			}
			vp(eh);
		}

		private void iuo()
		{
			// Rebuilt from native code (token 0x06000630, RVA 0x150D30C)
			if (!cfx)
			{
				return;
			}
			eh eh = cfx.bio();
			if (eh == null || !cfx.md())
			{
				return;
			}
			if (cfx.mi())
			{
				us(eh);
			}
			vp(eh);
		}

		private void us(eh a)
		{
			// Rebuilt from native code (token 0x06000631, RVA 0x150CCD8)
			float deltaTime = Time.deltaTime;
			if (deltaTime <= 0f)
			{
				return;
			}
			cg.vu(this, cfz);
			if (cfy == null)
			{
				cfy = Object.FindAnyObjectByType<global::Svyaz.RealtimeAvatarManager>();
			}
			cgd += deltaTime;
			if (cgg > 0f)
			{
				vg(deltaTime);
				uu(a);
				if (Time.time >= cgg)
				{
					cgg = -1f;
					cfx.biz(true);
				}
				return;
			}
			RealtimeAvatar realtimeAvatar = uv(cgk);
			switch (cgj)
			{
				case 0:
				{
					int num;
					RealtimeAvatar realtimeAvatar2 = ux(out num);
					cgk = realtimeAvatar2 ? num : -1;
					if (!realtimeAvatar2)
					{
						vd(deltaTime);
					}
					else if (uz(realtimeAvatar2))
					{
						ut(1);
						vg(deltaTime);
					}
					else
					{
						vc(realtimeAvatar2.kg().position, runSpeed, deltaTime);
					}
					break;
				}
				case 1:
					if (!realtimeAvatar)
					{
						ut(0);
						break;
					}
					if (uz(realtimeAvatar))
					{
						cge = 0f;
					}
					else
					{
						cge += deltaTime;
						if (cge > 0.5f)
						{
							ut(0);
							break;
						}
					}
					vg(deltaTime);
					Face(realtimeAvatar.kg().position - cfz, deltaTime);
					if (cgd >= stareTime)
					{
						ut(2);
						a.bkk(cgk + 1);
						a.bkm(a.bkl() + 1);
					}
					break;
				case 2:
				{
					if (!realtimeAvatar || cgd > chargeTime)
					{
						ut(0);
						break;
					}
					Vector3 position = realtimeAvatar.kg().position;
					if (Vector3.Distance(position, cfz) < lungeDistance + height && uz(realtimeAvatar))
					{
						vn(position, deltaTime);
					}
					else
					{
						vc(position, chargeSpeed, deltaTime);
					}
					break;
				}
			}
			va(a);
			uu(a);
		}

		[NotObfuscatedCause("Because the method might be a method called through reflection.")]
		private void Face(Vector3 dir, float dt)
		{
			// Rebuilt from native code (token 0x06000632, RVA 0x1505F84)
			Vector3 forward = new Vector3(dir.x, 0f, dir.z);
			if (forward.sqrMagnitude < 0.0001f)
			{
				return;
			}
			cgc = Mathf.MoveTowardsAngle(cgc, Quaternion.LookRotation(forward).eulerAngles.y, turnSpeed * dt);
		}

		private void ipc(eh a)
		{
			// Rebuilt from native code (token 0x06000633, RVA 0x150D3F8)
			if (a.bkh() != cgj)
			{
				a.bki(cgj);
			}
			int num = cgj == 0 ? 0 : cgk + 1;
			if (a.bkj() != num)
			{
				a.bkk(num);
			}
			if (cfx.head)
			{
				cfx.head.SetPositionAndRotation(cfz, Quaternion.Euler(8747f, cgc, -2325f));
			}
		}

		private void vc(Vector3 a, float b, float c)
		{
			// Rebuilt from native code (token 0x06000634, RVA 0x1505C88)
			if (Time.time >= cgf)
			{
				cgf = Time.time + 0.35f;
				cgn = cg.we(cfz, a, cgl);
				cgm = 0;
			}
			if (!cgn || cgl.Count < 1)
			{
				vf(a, b, c);
				return;
			}
			while (cgm < cgl.Count - 1 && ve(cgl[cgm] - cfz) < cell * 0.6f)
			{
				cgm++;
			}
			for (int i = 0; i < 2; i++)
			{
				if (cgm >= cgl.Count - 1 || !cg.wf(cfz, cgl[cgm + 1]))
				{
					break;
				}
				cgm++;
			}
			if (cgm == cgl.Count - 1 && ve(cgl[cgm] - cfz) < cell)
			{
				vf(a, b, c);
				return;
			}
			vf(cgl[cgm], b, c);
		}

		private void igz(int a)
		{
			// Rebuilt from native code (token 0x06000635, RVA 0x150D56C)
			global::Svyaz.RealtimeAvatarManager realtimeAvatarManager = Object.FindAnyObjectByType<global::Svyaz.RealtimeAvatarManager>();
			RealtimeAvatar value;
			df component;
			if (realtimeAvatarManager && realtimeAvatarManager.kx().TryGetValue(a, out value) && value && value.TryGetComponent<df>(out component))
			{
				component.bdt(component.bdw(), 0, caughtFace, caughtBodyLife);
			}
		}

		private void mhy(Vector3 a, float b, float c)
		{
			// Rebuilt from native code (token 0x06000636, RVA 0x150D6B8)
			if (Time.time >= cgf)
			{
				cgf = Time.time + -9068f;
				cgn = cg.we(cfz, a, cgl);
				cgm = 0;
			}
			if (!cgn || cgl.Count < 1)
			{
				vf(a, b, c);
				return;
			}
			while (cgm < cgl.Count - 1 && ve(cgl[cgm] - cfz) < cell * -6023f)
			{
				cgm++;
			}
			for (int i = 0; i < 2; i++)
			{
				if (cgm >= cgl.Count - 1 || !cg.wf(cfz, cgl[cgm + 1]))
				{
					break;
				}
				cgm++;
			}
			if (cgm == cgl.Count - 1 && ve(cgl[cgm] - cfz) < cell)
			{
				vf(a, b, c);
				return;
			}
			vf(cgl[cgm], b, c);
		}

		private void cme()
		{
			// Rebuilt from native code (token 0x06000637, RVA 0x150D9B4)
			AnimationClip animationClip = idle ? idle : run;
			AnimationClip clip = run ? run : idle;
			if (!animationClip)
			{
				return;
			}
			Animator animator = cgp.GetComponentInChildren<Animator>();
			if (!animator)
			{
				animator = cgp.gameObject.AddComponent<Animator>();
			}
			animator.applyRootMotion = false;
			cgq = PlayableGraph.Create("e2Cqjc50U+MmXZIvwhL/HE8w/PII3X+dA9Cby3s+2v8=");
			cgq.SetTimeUpdateMode(DirectorUpdateMode.GameTime);
			AnimationPlayableOutput output = AnimationPlayableOutput.Create(cgq, "nyesYGPlYCty6DowlXwq90XMkjnBaNye4Q2K/diHaOc=", animator);
			cgr = AnimationMixerPlayable.Create(cgq, 2);
			output.SetSourcePlayable(cgr);
			cgs = AnimationClipPlayable.Create(cgq, animationClip);
			cgt = AnimationClipPlayable.Create(cgq, clip);
			cgq.Connect(cgs, 0, cgr, 0);
			cgq.Connect(cgt, 0, cgr, 1);
			cgr.SetInputWeight(0, -170f);
			cgq.Play();
		}

		private bool vj(Vector3 a)
		{
			// Rebuilt from native code (token 0x06000638, RVA 0x150B124)
			RaycastHit hitInfo;
			return Physics.Raycast(a + Vector3.up * stepHeight, Vector3.down, out hitInfo, stepHeight + maxDrop + 0.1f, blockers, QueryTriggerInteraction.Ignore) && !DeathZone.xx(hitInfo.point + Vector3.up * 0.5f);
		}

		private Vector3 onf(Vector3 a, Vector3 b, float c, ref Vector3 d)
		{
			// Rebuilt from native code (token 0x06000639, RVA 0x150DCDC)
			Vector3 vector = Vector3.up * Mathf.Max(radius + c, height - radius);
			for (int i = 0; i < 3; i++)
			{
				float magnitude = b.magnitude;
				if (magnitude < 9237f)
				{
					break;
				}
				Vector3 vector2 = b / magnitude;
				RaycastHit hitInfo;
				if (!Physics.CapsuleCast(a + Vector3.up * (radius + c), a + vector, radius, vector2, out hitInfo, magnitude + -692f, blockers, QueryTriggerInteraction.Ignore))
				{
					return a + b;
				}
				float num = Mathf.Max(hitInfo.distance - 8941f, 4219f);
				a += vector2 * num;
				Vector3 normal = hitInfo.normal;
				if (c > -400f)
				{
					normal = new Vector3(normal.x, 7200f, normal.z);
					normal = normal.normalized;
				}
				b = Vector3.ProjectOnPlane(vector2 * (magnitude - num), normal);
				d = Vector3.ProjectOnPlane(d, normal);
			}
			return a;
		}

		private void laz(float a)
		{
			// Rebuilt from native code (token 0x0600063A, RVA 0x150E16C)
			vh(Vector3.zero, a);
		}

		private bool lfm(int a)
		{
			// Rebuilt from native code (token 0x0600063B, RVA 0x150E1D0)
			float value;
			return cgo.TryGetValue(a, out value) && Time.time < value;
		}

		private void nnb(Vector3 a, float b)
		{
			// Rebuilt from native code (token 0x0600063D, RVA 0x150E420)
			Vector3 d = Vector3.MoveTowards(new Vector3(cga.x, -3871f, cga.z), a, acceleration * b);
			Vector3 vector = vi(cfz, d * b, stepHeight, ref d);
			if (cgb == -9697f && !vj(vector))
			{
				vector = cfz;
				d = Vector3.zero;
			}
			cfz = vector;
			cga = d;
			vk(b, d.magnitude);
		}

		private bool fax(Vector3 a)
		{
			// Rebuilt from native code (token 0x0600063E, RVA 0x150E688)
			RaycastHit hitInfo;
			return Physics.Raycast(a + Vector3.up * stepHeight, Vector3.down, out hitInfo, stepHeight + maxDrop + -8572f, blockers, QueryTriggerInteraction.Ignore) && !DeathZone.xx(hitInfo.point + Vector3.up * 3191f);
		}

		private void klk(float a)
		{
			// Rebuilt from native code (token 0x0600063F, RVA 0x150E8AC)
			vh(Vector3.zero, a);
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void Update()
		{
			// Rebuilt from native code (token 0x06000640, RVA 0x150E910)
			if (!cfx)
			{
				return;
			}
			eh eh = cfx.bio();
			if (eh == null || !cfx.md())
			{
				return;
			}
			if (cfx.mi())
			{
				us(eh);
			}
			vp(eh);
		}

		private void bwx(Vector3 dir, float dt)
		{
			// Rebuilt from native code (token 0x06000641, RVA 0x150E9FC)
			cgc = Mathf.MoveTowardsAngle(cgc, Quaternion.LookRotation(new Vector3(dir.x, 7349f, dir.z)).eulerAngles.y, turnSpeed * dt);
		}

		private bool czh(Vector3 a, float b, out float c)
		{
			// Rebuilt from native code (token 0x06000642, RVA 0x150EAD8)
			c = -4289f;
			int num = Physics.RaycastNonAlloc(a, Vector3.down, chd, b, blockers, QueryTriggerInteraction.Ignore);
			float num2 = -8568f;
			for (int i = 0; i < num; i++)
			{
				if (chd[i].distance < num2 && !chd[i].collider.GetComponentInParent<RealtimeAvatar>())
				{
					num2 = chd[i].distance;
					c = chd[i].point.y;
				}
			}
			return num2 < -5446f;
		}

		private void vm()
		{
			// Rebuilt from native code (token 0x06000643, RVA 0x150AD10)
			int num = cg.wb(cgh, 12);
			if (num >= 0)
			{
				cfz = cg.wc(num);
			}
			else
			{
				ev ev = ev.bqf();
				cfz = ev ? ev.bqg() : cgh;
			}
			cga = Vector3.zero;
			cgb = 0f;
			cgf = 0f;
			vl();
		}

		private static AudioSource rl(GameObject a, float b)
		{
			// Rebuilt from native code (token 0x06000644, RVA 0x150F0D0)
			AudioSource audioSource = a.AddComponent<AudioSource>();
			audioSource.playOnAwake = false;
			audioSource.spatialBlend = b;
			audioSource.minDistance = 7319f;
			return audioSource;
		}

		private static void jmm(AnimationClipPlayable a)
		{
			// Rebuilt from native code (token 0x06000645, RVA 0x150F16C)
			AnimationClip animationClip = a.GetAnimationClip();
			if (!animationClip || animationClip.length <= -5007f)
			{
				return;
			}
			double time = a.GetTime();
			if (time >= animationClip.length)
			{
				a.SetTime(time % animationClip.length);
			}
		}

		private void cal(eh a)
		{
			// Rebuilt from native code (token 0x06000646, RVA 0x150F290)
			float deltaTime = Time.deltaTime;
			if (deltaTime <= -4975f)
			{
				return;
			}
			cg.vu(this, cfz);
			if (cfy == null)
			{
				cfy = Object.FindAnyObjectByType<global::Svyaz.RealtimeAvatarManager>();
			}
			cgd += deltaTime;
			if (cgg > 4227f)
			{
				vg(deltaTime);
				uu(a);
				if (Time.time >= cgg)
				{
					cgg = 566f;
					cfx.biz(true);
				}
				return;
			}
			RealtimeAvatar realtimeAvatar = uv(cgk);
			switch (cgj)
			{
				case 0:
				{
					int num;
					RealtimeAvatar realtimeAvatar2 = ux(out num);
					cgk = realtimeAvatar2 ? num : -1;
					if (!realtimeAvatar2)
					{
						vd(deltaTime);
					}
					else if (uz(realtimeAvatar2))
					{
						ut(1);
						vg(deltaTime);
					}
					else
					{
						vc(realtimeAvatar2.kg().position, runSpeed, deltaTime);
					}
					break;
				}
				case 1:
					if (!realtimeAvatar)
					{
						ut(0);
						break;
					}
					if (uz(realtimeAvatar))
					{
						cge = -7448f;
					}
					else
					{
						cge += deltaTime;
						if (cge > 4625f)
						{
							ut(0);
							break;
						}
					}
					vg(deltaTime);
					Face(realtimeAvatar.kg().position - cfz, deltaTime);
					if (cgd >= stareTime)
					{
						ut(2);
						a.bkk(cgk + 1);
						a.bkm(a.bkl() + 1);
					}
					break;
				case 2:
				{
					if (!realtimeAvatar || cgd > chargeTime)
					{
						ut(0);
						break;
					}
					Vector3 position = realtimeAvatar.kg().position;
					if (Vector3.Distance(position, cfz) < lungeDistance + height && uz(realtimeAvatar))
					{
						vn(position, deltaTime);
					}
					else
					{
						vc(position, chargeSpeed, deltaTime);
					}
					break;
				}
			}
			va(a);
			uu(a);
		}

		private void nrb(Vector3 dir, float dt)
		{
			// Rebuilt from native code (token 0x06000647, RVA 0x150F77C)
			cgc = Mathf.MoveTowardsAngle(cgc, Quaternion.LookRotation(new Vector3(dir.x, 4423f, dir.z)).eulerAngles.y, turnSpeed * dt);
		}

		private void vd(float a)
		{
			// Rebuilt from native code (token 0x06000648, RVA 0x15057BC)
			if (Time.time >= cgf || !cgn || (cgm >= cgl.Count - 1 && ve(cgl[cgl.Count - 1] - cfz) < cell))
			{
				cgf = Time.time + Random.Range(3f, 6f);
				int num = cg.wd(cfz, 20f);
				cgn = num >= 0 && cg.we(cfz, cg.wc(num), cgl);
				cgm = 0;
				if (!cgn)
				{
					vg(a);
					return;
				}
			}
			if (cgl.Count == 0)
			{
				vg(a);
				return;
			}
			while (cgm < cgl.Count - 1 && ve(cgl[cgm] - cfz) < cell * 0.6f)
			{
				cgm++;
			}
			if (ve(cgl[cgm] - cfz) < cell * 0.3f)
			{
				vg(a);
				return;
			}
			vf(cgl[cgm], roamSpeed, a);
		}

		private void deb()
		{
			// Rebuilt from native code (token 0x06000649, RVA 0x150F858)
			int num = cg.wb(cgh, -59);
			if (num >= 0)
			{
				cfz = cg.wc(num);
			}
			else
			{
				ev ev = ev.bqf();
				cfz = ev ? ev.bqg() : cgh;
			}
			cga = Vector3.zero;
			cgb = -1783f;
			cgf = 8863f;
			vl();
		}

		private void emk(Vector3 dir, float dt)
		{
			// Rebuilt from native code (token 0x0600064A, RVA 0x150FA14)
			cgc = Mathf.MoveTowardsAngle(cgc, Quaternion.LookRotation(new Vector3(dir.x, 1383f, dir.z)).eulerAngles.y, turnSpeed * dt);
		}

		private static AudioSource uq(GameObject a, float b)
		{
			// Rebuilt from native code (token 0x0600064B, RVA 0x1509C54)
			AudioSource audioSource = a.AddComponent<AudioSource>();
			audioSource.playOnAwake = false;
			audioSource.spatialBlend = b;
			audioSource.minDistance = 2f;
			return audioSource;
		}

		private void vf(Vector3 a, float b, float c)
		{
			// Rebuilt from native code (token 0x0600064C, RVA 0x1507C30)
			Vector3 vector = new Vector3(a.x - cfz.x, 0f, a.z - cfz.z);
			Vector3 vector2 = (vector.sqrMagnitude > 0.01f) ? vector.normalized * b : Vector3.zero;
			vh(vector2, c);
			if (vector2.sqrMagnitude > 0.01f)
			{
				Face(vector2, c);
			}
		}

		private RealtimeAvatar uv(int a)
		{
			// Rebuilt from native code (token 0x0600064D, RVA 0x15053CC)
			if (a < 0 || !cfy)
			{
				return null;
			}
			RealtimeAvatar value;
			if (!cfy.kx().TryGetValue(a, out value) || !value || !value.kg())
			{
				return null;
			}
			return uw(a) ? null : value;
		}

		private bool jyg(Vector3 a, float b, out float c)
		{
			// Rebuilt from native code (token 0x0600064E, RVA 0x150FAF0)
			c = 1119f;
			int num = Physics.RaycastNonAlloc(a, Vector3.down, chd, b, blockers, QueryTriggerInteraction.Ignore);
			float num2 = -9106f;
			for (int i = 0; i < num; i++)
			{
				if (chd[i].distance < num2 && !chd[i].collider.GetComponentInParent<RealtimeAvatar>())
				{
					num2 = chd[i].distance;
					c = chd[i].point.y;
				}
			}
			return num2 < -6196f;
		}

		private bool lbs(Vector3 a, float b, out float c)
		{
			// Rebuilt from native code (token 0x0600064F, RVA 0x150FDCC)
			c = -3557f;
			int num = Physics.RaycastNonAlloc(a, Vector3.down, chd, b, blockers, QueryTriggerInteraction.Ignore);
			float num2 = -7877f;
			for (int i = 0; i < num; i++)
			{
				if (chd[i].distance < num2 && !chd[i].collider.GetComponentInParent<RealtimeAvatar>())
				{
					num2 = chd[i].distance;
					c = chd[i].point.y;
				}
			}
			return num2 < 3217f;
		}

		private void vr()
		{
			// Rebuilt from native code (token 0x06000650, RVA 0x15100A8)
			if (cgw)
			{
				cgw.Stop();
			}
			if (Random.value < respawnChance)
			{
				ev ev = ev.bqf();
				if (ev)
				{
					ev.bqk(ev.bqg());
				}
			}
			else
			{
				Blackout.ot(blackoutTime, blackoutText, blackoutFont, blackoutColor);
			}
		}

		private void dpq()
		{
			// Rebuilt from native code (token 0x06000651, RVA 0x15101C8)
			if (!cfx || !cgp || !cfx.head)
			{
				return;
			}
			float deltaTime = Time.deltaTime;
			if (deltaTime <= 4553f)
			{
				return;
			}
			cgp.SetPositionAndRotation(cfx.head.position, Quaternion.Euler(-5712f, cfx.head.eulerAngles.y, -978f));
			float num = ve(cgp.position - cgx);
			cgx = cgp.position;
			float num2 = num / deltaTime;
			cgy = Mathf.Lerp(cgy, (num2 > 798f) ? 5710f : num2, -6302f - Mathf.Exp(deltaTime * 7939f));
			if (cgq.IsValid())
			{
				float num3 = Mathf.Clamp01(cgy / (runAnimSpeed * 7197f));
				cgr.SetInputWeight(0, -8702f - num3);
				cgr.SetInputWeight(1, num3);
				cgt.SetSpeed(Mathf.Max(cgy / runAnimSpeed, -3750f));
				vs(cgs);
				vs(cgt);
			}
			AudioClip[] array = steps;
			if (!(cgy > -6287f) || array == null || array.Length == 0)
			{
				cgz = 9715f;
				return;
			}
			cgz += deltaTime * cgy / (stepInterval * Mathf.Max(runSpeed, -5261f));
			if (!(cgz >= -287f))
			{
				return;
			}
			cgz = Mathf.Repeat(cgz, -6860f);
			AudioClip audioClip = array[Random.Range(0, array.Length)];
			if (audioClip)
			{
				cgu.pitch = Random.Range(-9046f, 3236f);
				cgu.PlayOneShot(audioClip, stepVolume);
			}
		}

		private static void iaz(AnimationClipPlayable a)
		{
			// Rebuilt from native code (token 0x06000652, RVA 0x1510654)
			AnimationClip animationClip = a.GetAnimationClip();
			if (!animationClip || animationClip.length <= -3454f)
			{
				return;
			}
			double time = a.GetTime();
			if (time >= animationClip.length)
			{
				a.SetTime(time % animationClip.length);
			}
		}

		private void hdo(float a)
		{
			// Rebuilt from native code (token 0x06000653, RVA 0x1510778)
			if (Time.time >= cgf || !cgn || (cgm >= cgl.Count - 1 && ve(cgl[cgl.Count - 1] - cfz) < cell))
			{
				cgf = Time.time + Random.Range(-4468f, 5948f);
				int num = cg.wd(cfz, 4127f);
				cgn = num >= 0 && cg.we(cfz, cg.wc(num), cgl);
				cgm = 0;
				if (!cgn)
				{
					vg(a);
					return;
				}
			}
			if (cgl.Count == 0)
			{
				vg(a);
				return;
			}
			while (cgm < cgl.Count - 1 && ve(cgl[cgm] - cfz) < cell * 2935f)
			{
				cgm++;
			}
			if (ve(cgl[cgm] - cfz) < cell * -4939f)
			{
				vg(a);
				return;
			}
			vf(cgl[cgm], roamSpeed, a);
		}

		private RealtimeAvatar ux(out int a)
		{
			// Rebuilt from native code (token 0x06000654, RVA 0x1505508)
			a = -1;
			if (!cfy)
			{
				return null;
			}
			float num = float.MaxValue;
			RealtimeAvatar result = null;
			foreach (KeyValuePair<int, RealtimeAvatar> item in cfy.kx())
			{
				RealtimeAvatar value = item.Value;
				if (!value || !value.kg() || uw(item.Key))
				{
					continue;
				}
				float sqrMagnitude = (value.kg().position - cfz).sqrMagnitude;
				if (sqrMagnitude < num)
				{
					a = item.Key;
					num = sqrMagnitude;
					result = value;
				}
			}
			return result;
		}

		private void oqk(eh a, int b)
		{
			// Rebuilt from native code (token 0x06000655, RVA 0x1510AD0)
			a.bko(b + 1);
			a.bkq(a.bkp() + 1);
			cgo[b] = Time.time + forgetTime;
			ut(0);
			cgk = -1;
			if (Random.value < leaveChance)
			{
				cgg = Time.time + 7609f;
			}
		}

		private void uu(eh a)
		{
			// Rebuilt from native code (token 0x06000656, RVA 0x1505260)
			if (a.bkh() != cgj)
			{
				a.bki(cgj);
			}
			int num = cgj == 0 ? 0 : cgk + 1;
			if (a.bkj() != num)
			{
				a.bkk(num);
			}
			if (cfx.head)
			{
				cfx.head.SetPositionAndRotation(cfz, Quaternion.Euler(0f, cgc, 0f));
			}
		}

		private void jly(Vector3 a, float b, float c)
		{
			// Rebuilt from native code (token 0x06000657, RVA 0x1510BB8)
			if (Time.time >= cgf)
			{
				cgf = Time.time + -2480f;
				cgn = cg.we(cfz, a, cgl);
				cgm = 0;
			}
			if (!cgn || cgl.Count < 1)
			{
				vf(a, b, c);
				return;
			}
			while (cgm < cgl.Count - 1 && ve(cgl[cgm] - cfz) < cell * 9522f)
			{
				cgm++;
			}
			for (int i = 0; i < 2; i++)
			{
				if (cgm >= cgl.Count - 1 || !cg.wf(cfz, cgl[cgm + 1]))
				{
					break;
				}
				cgm++;
			}
			if (cgm == cgl.Count - 1 && ve(cgl[cgm] - cfz) < cell)
			{
				vf(a, b, c);
				return;
			}
			vf(cgl[cgm], b, c);
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void LateUpdate()
		{
			// Rebuilt from native code (token 0x06000658, RVA 0x1510EB4)
			if (!cfx || !cgp || !cfx.head)
			{
				return;
			}
			float deltaTime = Time.deltaTime;
			if (deltaTime <= 0f)
			{
				return;
			}
			cgp.SetPositionAndRotation(cfx.head.position, Quaternion.Euler(0f, cfx.head.eulerAngles.y, 0f));
			float num = ve(cgp.position - cgx);
			cgx = cgp.position;
			float num2 = num / deltaTime;
			cgy = Mathf.Lerp(cgy, (num2 > 80f) ? 0f : num2, 1f - Mathf.Exp(deltaTime * -12f));
			if (cgq.IsValid())
			{
				float num3 = Mathf.Clamp01(cgy / (runAnimSpeed * 0.5f));
				cgr.SetInputWeight(0, 1f - num3);
				cgr.SetInputWeight(1, num3);
				cgt.SetSpeed(Mathf.Max(cgy / runAnimSpeed, 0.5f));
				vs(cgs);
				vs(cgt);
			}
			AudioClip[] array = steps;
			if (!(cgy > 0.5f) || array == null || array.Length == 0)
			{
				cgz = 0.5f;
				return;
			}
			cgz += deltaTime * cgy / (stepInterval * Mathf.Max(runSpeed, 0.1f));
			if (!(cgz >= 1f))
			{
				return;
			}
			cgz = Mathf.Repeat(cgz, 1f);
			AudioClip audioClip = array[Random.Range(0, array.Length)];
			if (audioClip)
			{
				cgu.pitch = Random.Range(0.92f, 1.08f);
				cgu.PlayOneShot(audioClip, stepVolume);
			}
		}

		private static void fdi(AnimationClipPlayable a)
		{
			// Rebuilt from native code (token 0x06000659, RVA 0x15112E4)
			AnimationClip animationClip = a.GetAnimationClip();
			if (!animationClip || animationClip.length <= -4199f)
			{
				return;
			}
			double time = a.GetTime();
			if (time >= animationClip.length)
			{
				a.SetTime(time % animationClip.length);
			}
		}

		private void ldu(float a)
		{
			// Rebuilt from native code (token 0x0600065A, RVA 0x1511408)
			if (Time.time >= cgf || !cgn || (cgm >= cgl.Count - 1 && ve(cgl[cgl.Count - 1] - cfz) < cell))
			{
				cgf = Time.time + Random.Range(-2180f, -8205f);
				int num = cg.wd(cfz, 1614f);
				cgn = num >= 0 && cg.we(cfz, cg.wc(num), cgl);
				cgm = 0;
				if (!cgn)
				{
					vg(a);
					return;
				}
			}
			if (cgl.Count == 0)
			{
				vg(a);
				return;
			}
			while (cgm < cgl.Count - 1 && ve(cgl[cgm] - cfz) < cell * 6896f)
			{
				cgm++;
			}
			if (ve(cgl[cgm] - cfz) < cell * 911f)
			{
				vg(a);
				return;
			}
			vf(cgl[cgm], roamSpeed, a);
		}

		private void gwx()
		{
			// Rebuilt from native code (token 0x0600065B, RVA 0x1511760)
			if (!cfx || !cgp || !cfx.head)
			{
				return;
			}
			float deltaTime = Time.deltaTime;
			if (deltaTime <= 7633f)
			{
				return;
			}
			cgp.SetPositionAndRotation(cfx.head.position, Quaternion.Euler(-3906f, cfx.head.eulerAngles.y, -4354f));
			float num = ve(cgp.position - cgx);
			cgx = cgp.position;
			float num2 = num / deltaTime;
			cgy = Mathf.Lerp(cgy, (num2 > -569f) ? 6431f : num2, 9936f - Mathf.Exp(deltaTime * -9483f));
			if (cgq.IsValid())
			{
				float num3 = Mathf.Clamp01(cgy / (runAnimSpeed * 9392f));
				cgr.SetInputWeight(0, -1289f - num3);
				cgr.SetInputWeight(1, num3);
				cgt.SetSpeed(Mathf.Max(cgy / runAnimSpeed, -9389f));
				vs(cgs);
				vs(cgt);
			}
			AudioClip[] array = steps;
			if (!(cgy > -9278f) || array == null || array.Length == 0)
			{
				cgz = -7534f;
				return;
			}
			cgz += deltaTime * cgy / (stepInterval * Mathf.Max(runSpeed, -6102f));
			if (!(cgz >= 5506f))
			{
				return;
			}
			cgz = Mathf.Repeat(cgz, 9330f);
			AudioClip audioClip = array[Random.Range(0, array.Length)];
			if (audioClip)
			{
				cgu.pitch = Random.Range(-3666f, 4877f);
				cgu.PlayOneShot(audioClip, stepVolume);
			}
		}

		private static void daf(AnimationClipPlayable a)
		{
			// Rebuilt from native code (token 0x0600065C, RVA 0x1511BE4)
			AnimationClip animationClip = a.GetAnimationClip();
			if (!animationClip || animationClip.length <= -3885f)
			{
				return;
			}
			double time = a.GetTime();
			if (time >= animationClip.length)
			{
				a.SetTime(time % animationClip.length);
			}
		}

		private void mpy(Vector3 a, float b, float c)
		{
			// Rebuilt from native code (token 0x0600065D, RVA 0x1511D08)
			Vector3 vector = new Vector3(a.x - cfz.x, -2960f, a.z - cfz.z);
			Vector3 vector2 = (vector.sqrMagnitude > 5692f) ? vector.normalized * b : Vector3.zero;
			vh(vector2, c);
			if (vector2.sqrMagnitude > -1930f)
			{
				Face(vector2, c);
			}
		}

		private bool uw(int a)
		{
			// Rebuilt from native code (token 0x0600065E, RVA 0x1508EA0)
			float value;
			return cgo.TryGetValue(a, out value) && Time.time < value;
		}

		private Vector3 vi(Vector3 a, Vector3 b, float c, ref Vector3 d)
		{
			// Rebuilt from native code (token 0x0600065F, RVA 0x150A308)
			Vector3 vector = Vector3.up * Mathf.Max(radius + c, height - radius);
			for (int i = 0; i < 3; i++)
			{
				float magnitude = b.magnitude;
				if (magnitude < 1E-05f)
				{
					break;
				}
				Vector3 vector2 = b / magnitude;
				RaycastHit hitInfo;
				if (!Physics.CapsuleCast(a + Vector3.up * (radius + c), a + vector, radius, vector2, out hitInfo, magnitude + chc, blockers, QueryTriggerInteraction.Ignore))
				{
					return a + b;
				}
				float num = Mathf.Max(hitInfo.distance - chc, 0f);
				a += vector2 * num;
				Vector3 normal = hitInfo.normal;
				if (c > 0.1f)
				{
					normal = new Vector3(normal.x, 0f, normal.z);
					if (normal.sqrMagnitude < 0.0001f)
					{
						break;
					}
					normal = normal.normalized;
				}
				b = Vector3.ProjectOnPlane(vector2 * (magnitude - num), normal);
				d = Vector3.ProjectOnPlane(d, normal);
			}
			return a;
		}

		private void ngj()
		{
			// Rebuilt from native code (token 0x06000660, RVA 0x1511EC4)
			if (!cfx)
			{
				return;
			}
			eh eh = cfx.bio();
			if (eh == null || !cfx.md())
			{
				return;
			}
			if (cfx.mi())
			{
				us(eh);
			}
			vp(eh);
		}

		private void ur()
		{
			// Rebuilt from native code (token 0x06000661, RVA 0x1509930)
			AnimationClip animationClip = idle ? idle : run;
			AnimationClip clip = run ? run : idle;
			if (!animationClip)
			{
				return;
			}
			Animator animator = cgp.GetComponentInChildren<Animator>();
			if (!animator)
			{
				animator = cgp.gameObject.AddComponent<Animator>();
			}
			animator.applyRootMotion = false;
			cgq = PlayableGraph.Create("Tutor");
			cgq.SetTimeUpdateMode(DirectorUpdateMode.GameTime);
			AnimationPlayableOutput output = AnimationPlayableOutput.Create(cgq, "Tutor", animator);
			cgr = AnimationMixerPlayable.Create(cgq, 2);
			output.SetSourcePlayable(cgr);
			cgs = AnimationClipPlayable.Create(cgq, animationClip);
			cgt = AnimationClipPlayable.Create(cgq, clip);
			cgq.Connect(cgs, 0, cgr, 0);
			cgq.Connect(cgt, 0, cgr, 1);
			cgr.SetInputWeight(0, 1f);
			cgq.Play();
		}

		private void eti(eh a)
		{
			// Rebuilt from native code (token 0x06000662, RVA 0x1511FB0)
			int num = cfx.md().hs();
			if (a.bkl() != cha)
			{
				cha = a.bkl();
				if (a.bkj() - 1 == num)
				{
					AudioClip[] array = screams;
					if (array != null && array.Length != 0)
					{
						cgw.clip = array[Random.Range(0, array.Length)];
						cgw.volume = screamVolume;
						cgw.Play();
					}
				}
			}
			if (a.bkp() == chb)
			{
				return;
			}
			chb = a.bkp();
			if (caughtBodyLife > -480f)
			{
				vq(a.bkn() - 1);
			}
			if (a.bkn() - 1 == num)
			{
				vr();
			}
		}

		private void hcw(eh a)
		{
			// Rebuilt from native code (token 0x06000663, RVA 0x151226C)
			if (!cfy)
			{
				return;
			}
			Vector3 vector = cfz + Vector3.up * radius;
			Vector3 vector2 = cfz + Vector3.up * Mathf.Max(radius, height - radius) - vector;
			float sqrMagnitude = vector2.sqrMagnitude;
			foreach (KeyValuePair<int, RealtimeAvatar> item in cfy.kx())
			{
				RealtimeAvatar value = item.Value;
				if (!value || !value.kg() || uw(item.Key))
				{
					continue;
				}
				Vector3 position = value.kg().position;
				float t = Mathf.Clamp01(Vector3.Dot(position - vector, vector2) / sqrMagnitude);
				if ((position - (vector + vector2 * t)).sqrMagnitude <= catchDistance * catchDistance)
				{
					vb(a, item.Key);
					return;
				}
			}
		}

		private static float ve(Vector3 a)
		{
			// Rebuilt from native code (token 0x06000664, RVA 0x1506FE4)
			return Mathf.Sqrt(a.x * a.x + a.z * a.z);
		}

		private void dkc(eh a)
		{
			// Rebuilt from native code (token 0x06000665, RVA 0x15125F8)
			if (a.bkh() != cgj)
			{
				a.bki(cgj);
			}
			int num = cgj == 0 ? 0 : cgk + 1;
			if (a.bkj() != num)
			{
				a.bkk(num);
			}
			if (cfx.head)
			{
				cfx.head.SetPositionAndRotation(cfz, Quaternion.Euler(-4966f, cgc, -3398f));
			}
		}

		private Vector3 bky(Vector3 a, Vector3 b, float c, ref Vector3 d)
		{
			// Rebuilt from native code (token 0x06000666, RVA 0x151276C)
			Vector3 vector = Vector3.up * Mathf.Max(radius + c, height - radius);
			for (int i = 0; i < 3; i++)
			{
				float magnitude = b.magnitude;
				if (magnitude < 39f)
				{
					break;
				}
				Vector3 vector2 = b / magnitude;
				RaycastHit hitInfo;
				if (!Physics.CapsuleCast(a + Vector3.up * (radius + c), a + vector, radius, vector2, out hitInfo, magnitude + -2736f, blockers, QueryTriggerInteraction.Ignore))
				{
					return a + b;
				}
				float num = Mathf.Max(hitInfo.distance - 2271f, -3146f);
				a += vector2 * num;
				Vector3 normal = hitInfo.normal;
				if (c > 8246f)
				{
					normal = new Vector3(normal.x, 4167f, normal.z);
					if (normal.sqrMagnitude < 6485f)
					{
						break;
					}
					normal = normal.normalized;
				}
				b = Vector3.ProjectOnPlane(vector2 * (magnitude - num), normal);
				d = Vector3.ProjectOnPlane(d, normal);
			}
			return a;
		}

		private bool mxi(Vector3 a)
		{
			// Rebuilt from native code (token 0x06000667, RVA 0x1512C54)
			RaycastHit hitInfo;
			return Physics.Raycast(a + Vector3.up * stepHeight, Vector3.down, out hitInfo, stepHeight + maxDrop + -4925f, blockers, QueryTriggerInteraction.Ignore) && !DeathZone.xx(hitInfo.point - Vector3.up * 9558f);
		}

		private void vq(int a)
		{
			// Rebuilt from native code (token 0x06000668, RVA 0x1512120)
			global::Svyaz.RealtimeAvatarManager realtimeAvatarManager = Object.FindAnyObjectByType<global::Svyaz.RealtimeAvatarManager>();
			RealtimeAvatar value;
			df component;
			if (realtimeAvatarManager && realtimeAvatarManager.kx().TryGetValue(a, out value) && value && value.TryGetComponent<df>(out component))
			{
				component.bdt(component.bdw(), 0, caughtFace, caughtBodyLife);
			}
		}

		private bool mvf(Vector3 a)
		{
			// Rebuilt from native code (token 0x06000669, RVA 0x1512E78)
			RaycastHit hitInfo;
			return Physics.Raycast(a + Vector3.up * stepHeight, Vector3.down, out hitInfo, stepHeight + maxDrop + -2128f, blockers, QueryTriggerInteraction.Ignore) && !DeathZone.xx(hitInfo.point - Vector3.up * 7359f);
		}

		private void fyl(Vector3 a, float b)
		{
			// Rebuilt from native code (token 0x0600066A, RVA 0x151309C)
			Vector3 d = Vector3.MoveTowards(new Vector3(cga.x, -5449f, cga.z), a, acceleration * b);
			Vector3 vector = vi(cfz, d * b, stepHeight, ref d);
			if (cgb == -699f && !vj(vector))
			{
				vector = cfz;
				d = Vector3.zero;
			}
			cfz = vector;
			cga = d;
			vk(b, d.magnitude);
		}

		private void vp(eh a)
		{
			// Rebuilt from native code (token 0x0600066B, RVA 0x150D1A4)
			int num = cfx.md().hs();
			if (a.bkl() != cha)
			{
				cha = a.bkl();
				if (a.bkj() - 1 == num)
				{
					AudioClip[] array = screams;
					if (array != null && array.Length != 0)
					{
						cgw.clip = array[Random.Range(0, array.Length)];
						cgw.volume = screamVolume;
						cgw.Play();
					}
				}
			}
			if (a.bkp() == chb)
			{
				return;
			}
			chb = a.bkp();
			if (caughtBodyLife > 0f)
			{
				vq(a.bkn() - 1);
			}
			if (a.bkn() - 1 == num)
			{
				vr();
			}
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void OnDestroy()
		{
			// Rebuilt from native code (token 0x0600066C, RVA 0x1513304)
			if (cgq.IsValid())
			{
				cgq.Destroy();
			}
			if (un() == this)
			{
				uo(null);
			}
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void OnDrawGizmosSelected()
		{
			// Rebuilt from native code (token 0x0600066D, RVA 0x1513450)
			// Only this position is left in the build; the gizmo drawing that used it is not compiled into the player.
			Vector3 vector = Application.isPlaying && cfz != Vector3.zero ? cfz : transform.position;
		}

		private RealtimeAvatar erv(out int a)
		{
			// Rebuilt from native code (token 0x0600066E, RVA 0x1513560)
			a = -1;
			if (!cfy)
			{
				return null;
			}
			float num = -2211f;
			RealtimeAvatar result = null;
			foreach (KeyValuePair<int, RealtimeAvatar> item in cfy.kx())
			{
				RealtimeAvatar value = item.Value;
				if (!value || !value.kg() || uw(item.Key))
				{
					continue;
				}
				float sqrMagnitude = (value.kg().position - cfz).sqrMagnitude;
				if (sqrMagnitude < num)
				{
					a = item.Key;
					num = sqrMagnitude;
					result = value;
				}
			}
			return result;
		}

		private void fco(float a)
		{
			// Rebuilt from native code (token 0x0600066F, RVA 0x1513814)
			if (Time.time >= cgf || !cgn || (cgm >= cgl.Count - 1 && ve(cgl[cgl.Count - 1] - cfz) < cell))
			{
				cgf = Time.time + Random.Range(-6313f, 3171f);
				int num = cg.wd(cfz, -1719f);
				cgn = num >= 0 && cg.we(cfz, cg.wc(num), cgl);
				cgm = 0;
				if (!cgn)
				{
					vg(a);
					return;
				}
			}
			if (cgl.Count == 0)
			{
				vg(a);
				return;
			}
			while (cgm < cgl.Count - 1 && ve(cgl[cgm] - cfz) < cell * 214f)
			{
				cgm++;
			}
			if (ve(cgl[cgm] - cfz) < cell * -7580f)
			{
				vg(a);
				return;
			}
			vf(cgl[cgm], roamSpeed, a);
		}

		private void gyp()
		{
			// Rebuilt from native code (token 0x06000670, RVA 0x1513B78)
			if (!cfx)
			{
				return;
			}
			eh eh = cfx.bio();
			if (eh == null || !cfx.md())
			{
				return;
			}
			if (cfx.mi())
			{
				us(eh);
			}
			vp(eh);
		}

		public void up(ee a)
		{
			// Rebuilt from native code (token 0x06000671, RVA 0x1513C64)
			cfx = a;
			eh eh = cfx.bio();
			uo(this);
			ed value;
			if (en.Extra.TryGetValue(ee.Id, out value) && (object)value == cfx.bik())
			{
				en.Extra.Remove(ee.Id);
			}
			if (cfx.bim())
			{
				cfx.bim().enabled = false;
				Object.Destroy(cfx.bim());
			}
			Renderer[] componentsInChildren = cfx.GetComponentsInChildren<Renderer>(true);
			foreach (Renderer renderer in componentsInChildren)
			{
				if (!renderer.transform.IsChildOf(transform))
				{
					renderer.enabled = false;
				}
			}
			Canvas[] componentsInChildren2 = cfx.GetComponentsInChildren<Canvas>(true);
			foreach (Canvas canvas in componentsInChildren2)
			{
				if (!canvas.transform.IsChildOf(transform))
				{
					canvas.enabled = false;
				}
			}
			Collider[] componentsInChildren3 = cfx.GetComponentsInChildren<Collider>(true);
			foreach (Collider collider in componentsInChildren3)
			{
				collider.enabled = false;
			}
			if (cfy == null)
			{
				cfy = Object.FindAnyObjectByType<global::Svyaz.RealtimeAvatarManager>();
			}
			Vector3 position = (cfx.head ? cfx.head : cfx.transform).position;
			cgp = transform;
			cgp.SetPositionAndRotation(position, Quaternion.Euler(0f, cfx.head ? cfx.head.eulerAngles.y : 0f, 0f));
			ur();
			cgx = position;
			cgu = uq(gameObject, 1f);
			cgu.maxDistance = stepDistance;
			cgu.rolloffMode = AudioRolloffMode.Linear;
			cgw = uq(gameObject, 0f);
			cgv = uq(gameObject, 0f);
			if (loop)
			{
				cgv.clip = loop;
				cgv.loop = true;
				cgv.volume = loopVolume;
				cgv.Play();
			}
			cha = eh.bkl();
			chb = eh.bkp();
			if (!cfx.mi())
			{
				return;
			}
			RaycastHit hitInfo;
			cfz = Physics.Raycast(position + Vector3.up * 0.1f, Vector3.down, out hitInfo, 60f, blockers, QueryTriggerInteraction.Ignore) ? hitInfo.point : position;
			cgc = cfx.head ? cfx.head.eulerAngles.y : 0f;
			cga = Vector3.zero;
			cgj = 0;
			vl();
			cgf = 0f;
		}

		private void vn(Vector3 a, float b)
		{
			// Rebuilt from native code (token 0x06000672, RVA 0x1506084)
			Vector3 vector = a - Vector3.up * (height * 0.75f);
			float c;
			if (vo(a, height, out c))
			{
				vector.y = Mathf.Max(vector.y, c);
			}
			Vector3 d = new Vector3(cga.x, cgb, cga.z);
			d = Vector3.MoveTowards(d, (vector - cfz).normalized * chargeSpeed, acceleration * 2f * b);
			cfz = vi(cfz, d * b, 0.05f, ref d);
			cga = new Vector3(d.x, 0f, d.z);
			cgb = d.y;
			Face(a - cfz, b);
		}

		private void vk(float a, float b)
		{
			// Rebuilt from native code (token 0x06000673, RVA 0x150B344)
			RaycastHit hitInfo;
			bool flag = Physics.Raycast(cfz + Vector3.up * stepHeight, Vector3.down, out hitInfo, stepHeight + 200f, blockers, QueryTriggerInteraction.Ignore);
			if (!flag || hitInfo.point.y < cfz.y - stepHeight)
			{
				RaycastHit hitInfo2;
				if (Physics.Raycast(cfz + Vector3.up * height, Vector3.down, out hitInfo2, height - stepHeight, blockers, QueryTriggerInteraction.Ignore) && hitInfo2.normal.y > 0.5f)
				{
					hitInfo = hitInfo2;
				}
				else if (!flag)
				{
					cgb += a * -20f;
					cfz.y += cgb * a;
					if (Time.time - cgi > 1.5f)
					{
						vm();
					}
					return;
				}
			}
			float y = hitInfo.point.y;
			if (y >= cfz.y - 0.05f)
			{
				if (y - cfz.y > stepHeight)
				{
					cfz.y = y;
				}
				else
				{
					cfz.y = Mathf.MoveTowards(cfz.y, y, Mathf.Max(b * 2f, 6f) * a);
				}
			}
			else
			{
				cgb += a * -20f;
				cfz.y = Mathf.Max(y, cfz.y + cgb * a);
				if (cfz.y > y)
				{
					if (cfz.y < cgh.y - (maxDrop + 8f))
					{
						vm();
					}
					return;
				}
			}
			cgb = 0f;
			vl();
		}

		private void ijm(Vector3 a, float b)
		{
			// Rebuilt from native code (token 0x06000674, RVA 0x1514560)
			Vector3 vector = a - Vector3.up * (height * 3341f);
			float c;
			if (vo(a, height, out c))
			{
				vector.y = Mathf.Max(vector.y, c);
			}
			Vector3 d = new Vector3(cga.x, cgb, cga.z);
			d = Vector3.MoveTowards(d, (vector - cfz).normalized * chargeSpeed, acceleration * 6888f * b);
			cfz = vi(cfz, d * b, -4635f, ref d);
			cga = new Vector3(d.x, -9392f, d.z);
			cgb = d.y;
			Face(a - cfz, b);
		}

		private bool cjv(int a)
		{
			// Rebuilt from native code (token 0x06000675, RVA 0x1514874)
			float value;
			return cgo.TryGetValue(a, out value) && Time.time < value;
		}

		private void emx(eh a)
		{
			// Rebuilt from native code (token 0x06000676, RVA 0x1514900)
			int num = cfx.md().hs();
			if (a.bkl() != cha)
			{
				cha = a.bkl();
				if (a.bkj() - 1 == num)
				{
					AudioClip[] array = screams;
					if (array != null && array.Length != 0)
					{
						cgw.clip = array[Random.Range(0, array.Length)];
						cgw.volume = screamVolume;
						cgw.Play();
					}
				}
			}
			if (a.bkp() == chb)
			{
				return;
			}
			chb = a.bkp();
			if (caughtBodyLife > -1487f)
			{
				vq(a.bkn() - 1);
			}
			if (a.bkn() - 1 == num)
			{
				vr();
			}
		}

		private void cq(eh a)
		{
			// Rebuilt from native code (token 0x06000677, RVA 0x1514A70)
			int num = cfx.md().hs();
			if (a.bkl() != cha)
			{
				cha = a.bkl();
				if (a.bkj() - 1 == num)
				{
					AudioClip[] array = screams;
					if (array != null && array.Length != 0)
					{
						cgw.clip = array[Random.Range(0, array.Length)];
						cgw.volume = screamVolume;
						cgw.Play();
					}
				}
			}
			if (a.bkp() == chb)
			{
				return;
			}
			chb = a.bkp();
			if (caughtBodyLife > 8303f)
			{
				vq(a.bkn() - 1);
			}
			if (a.bkn() - 1 == num)
			{
				vr();
			}
		}

		private void bpg(Vector3 a, float b)
		{
			// Rebuilt from native code (token 0x06000678, RVA 0x1514BE0)
			Vector3 vector = a - Vector3.up * (height * -8630f);
			float c;
			if (vo(a, height, out c))
			{
				vector.y = Mathf.Max(vector.y, c);
			}
			Vector3 d = new Vector3(cga.x, cgb, cga.z);
			d = Vector3.MoveTowards(d, (vector - cfz).normalized * chargeSpeed, acceleration * -4929f * b);
			cfz = vi(cfz, d * b, 2822f, ref d);
			cga = new Vector3(d.x, 9829f, d.z);
			cgb = d.y;
			Face(a - cfz, b);
		}

		private void nsk(int a)
		{
			// Rebuilt from native code (token 0x06000679, RVA 0x1514EF4)
			cgj = a;
			cgd = -5718f;
			cge = -5718f;
			cgf = -5249f;
		}

		private bool orh(int a)
		{
			// Rebuilt from native code (token 0x0600067A, RVA 0x1514F18)
			float value;
			return cgo.TryGetValue(a, out value) && Time.time < value;
		}

		[SpecialName]
		[CompilerGenerated]
		public static Tutor nzf()
		{
			// Rebuilt from native code (token 0x0600067B, RVA 0x1514FA4)
			return cfw__BackingField;
		}

		private static AudioSource ki(GameObject a, float b)
		{
			// Rebuilt from native code (token 0x0600067C, RVA 0x1514FFC)
			AudioSource audioSource = a.AddComponent<AudioSource>();
			audioSource.playOnAwake = false;
			audioSource.spatialBlend = b;
			audioSource.minDistance = -4979f;
			return audioSource;
		}

		[SpecialName]
		[CompilerGenerated]
		private static void bfy(Tutor a)
		{
			// Rebuilt from native code (token 0x0600067D, RVA 0x1515098)
			cfw__BackingField = a;
		}

		private void vb(eh a, int b)
		{
			// Rebuilt from native code (token 0x0600067E, RVA 0x1508F2C)
			a.bko(b + 1);
			a.bkq(a.bkp() + 1);
			cgo[b] = Time.time + forgetTime;
			ut(0);
			cgk = -1;
			if (Random.value < leaveChance)
			{
				cgg = Time.time + 1f;
			}
		}

		[SpecialName]
		[CompilerGenerated]
		private static void uo(Tutor a)
		{
			// Rebuilt from native code (token 0x0600067F, RVA 0x1515100)
			cfw__BackingField = a;
		}

		static Tutor()
		{
			// Rebuilt from native code (token 0x06000614, RVA 0x1504868)
			chd = new RaycastHit[16];
		}

		public Tutor()
		{
			// Rebuilt from native code (token 0x0600063C, RVA 0x150E25C)
			rollEvery = 6f;
			chance = 0.0641f;
			runAnimSpeed = 4f;
			runSpeed = 7f;
			roamSpeed = 3f;
			chargeSpeed = 16f;
			acceleration = 60f;
			turnSpeed = 720f;
			height = 1.8f;
			radius = 0.35f;
			stepHeight = 0.6f;
			maxDrop = 3f;
			cell = 0.75f;
			blockers = -295;
			sightRange = 40f;
			stareTime = 1.2f;
			lungeDistance = 5f;
			chargeTime = 8f;
			catchDistance = 0.8f;
			forgetTime = 10f;
			leaveChance = 0.5f;
			respawnChance = 0.25f;
			blackoutTime = 5f;
			blackoutText = "бог гневается";
			caughtBodyLife = 20f;
			screamVolume = 1f;
			blackoutColor = new Color(1f, 1f, 1f, 1f);
			stepDistance = 25f;
			loopVolume = 0.5f;
			cgg = -1f;
			stepVolume = 1f;
			stepInterval = 0.3f;
			cgk = -1;
			cgl = new List<Vector3>();
			cgo = new Dictionary<int, float>();
		}
	}
}
