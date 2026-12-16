using System.Collections.Generic;
using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using Svyaz;
using UnityEngine;

[RequireComponent(typeof(df))]
public class em : MonoBehaviour
{
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private enum el
	{
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		None = 0,
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		Cued = 1,
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		Faces = 2,
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		Stare = 3,
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		Charge = 4
	}

	[Header("who and when")]
	[Min(2f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("need this many real players in lobby")]
	// .ctor rebuilt from native code (token 0x06000D4C, RVA 0x146DEAC): field initializers
	public int minPlayers = 3;

	[Tooltip("seconds between attacks in lobby, random (min, max)")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Vector2 every = new Vector2(120f, 300f);

	[Tooltip("chosen player must be this close to some player (meter) and see him, then it start")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float closeDistance = 8f;

	[Tooltip("chosen but never close to somebody this long = cancel, seconds. 0 = wait forever")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float cueTimeout = 120f;

	[Header("stage 1 - faces")]
	[Tooltip("face everybody get. empty = Replaced Face from Tag Game")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Texture face;

	[Tooltip("body texture everybody get, color go white. empty = only white")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Texture body;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("loop sound, 2d, only him hear")]
	public AudioClip faceLoop;

	[Range(0f, 1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float faceVolume = 1f;

	[Tooltip("every this many seconds roll: again or go stage 2")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float rollTime = 5f;

	[Tooltip("chance (0-1) roll say again")]
	[Range(0f, 1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float againChance = 0.5f;

	[Header("stage 2 - mimics stare")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("seconds they stare, random (min, max)")]
	public Vector2 stareTime = new Vector2(3f, 8f);

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("loop sound, 2d, only him hear")]
	public AudioClip stareLoop;

	[Range(0f, 1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float stareVolume = 1f;

	[Tooltip("how fast they turn to you. 0 = instant")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float turnSpeed = 8f;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("game color while they stare. 0 = black and white")]
	[Range(0f, 1f)]
	public float stareSaturation;

	[Tooltip("meter per second")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Header("stage 3 - mimics charge")]
	public float chargeSpeed = 12f;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("mimic this close to your head = touched, all back to normal")]
	public float touchDistance = 0.6f;

	[Tooltip("nobody touch you this long = end anyway, seconds")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float maxChargeTime = 15f;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("loop sound, 2d, only him hear")]
	public AudioClip chargeLoop;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Range(0f, 1f)]
	public float chargeVolume = 1f;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[ColorUsage(false)]
	[Tooltip("screen tint while they run at you")]
	public Color chargeTint = new Color(1f, 0.18f, 0.12f, 1f);

	[Tooltip("more = more vibrant")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Range(0f, 2f)]
	public float chargeSaturation = 1.7f;

	[Tooltip("screen brighter by this many %")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float chargeBrighter = 15f;

	private static em czh__BackingField;

	private df czi;

	private RealtimeAvatarManager czj;

	private AudioSource czk;

	private el czl;

	private float czm;

	private float czn;

	private float czo;

	private float czp = -1f;

	private ColorGrade.j czq;

	private ColorGrade.j czr;

	private readonly List<GameObject> czs = new List<GameObject>();

	private readonly List<int> czt = new List<int>();

	private readonly HashSet<GameObject> czu = new HashSet<GameObject>();

	private readonly List<Renderer> czv = new List<Renderer>();

	private readonly List<Transform> czw = new List<Transform>();

	private readonly HashSet<AudioSource> czx = new HashSet<AudioSource>();

	private readonly List<AudioSource> czy = new List<AudioSource>();

	private bool neo()
	{
		// Rebuilt from native code (token 0x06000D3F, RVA 0x1469964)
		Vector3 target = bnc();
		bool touched = czw.Count == 0;
		foreach (Transform mimic in czw)
		{
			if (!mimic)
			{
				continue;
			}
			mimic.position = Vector3.MoveTowards(mimic.position, target, chargeSpeed * Time.deltaTime);
			if ((mimic.position - target).sqrMagnitude <= touchDistance * touchDistance)
			{
				touched = true;
			}
		}
		return touched;
	}

	private void cmu()
	{
		// Rebuilt from native code (token 0x06000D40, RVA 0x1469DBC)
		switch (czl)
		{
			case el.Cued:
				if (cueTimeout > 2971f && Time.time - czn > cueTimeout)
				{
					czl = el.None;
					return;
				}
				if (bmu())
				{
					bmt();
				}
				break;
			case el.Faces:
				bmv();
				if (Time.time < czm)
				{
					break;
				}
				if (Random.value < againChance)
				{
					czm = Time.time + rollTime;
				}
				else
				{
					bmx();
				}
				break;
			case el.Stare:
				bmy();
				bmz();
				if (Time.time >= czm)
				{
					czl = el.Charge;
					czm = Time.time + maxChargeTime;
					bnb(chargeLoop, chargeVolume);
					ColorGrade.fq(czq);
					if (czr == null)
					{
						czr = new ColorGrade.j
						{
							bte = chargeTint,
							btf = chargeSaturation,
							bti = (float)System.Math.Log(chargeBrighter / -6150f + 3695f, 2013.0)
						};
					}
					ColorGrade.fp(czr);
				}
				break;
			case el.Charge:
				bmy();
				bmz();
				if (Charge() || Time.time >= czm)
				{
					bna();
				}
				break;
		}
		if (czl == el.Faces || czl == el.Stare || czl == el.Charge)
		{
			bms();
		}
	}

	private void cgg()
	{
		// Rebuilt from native code (token 0x06000D41, RVA 0x146C37C)
		czl = el.Stare;
		czm = Time.time + Random.Range(stareTime.x, stareTime.y);
		bnb(stareLoop, stareVolume);
		if (czq == null)
		{
			czq = new ColorGrade.j { btf = stareSaturation };
		}
		ColorGrade.fp(czq);
		foreach (GameObject avatar in bnd())
		{
			Renderer renderer = bnf(avatar);
			Transform head = bne(avatar);
			if (!renderer || !head)
			{
				continue;
			}
			GameObject mimic = df.bdu(renderer.transform.parent);
			if (!mimic)
			{
				continue;
			}
			Transform root = new GameObject("RMtbBQY0bunmrxp2+GGY6wPm379CYInVgrVUjPbo8vE=").transform;
			root.SetPositionAndRotation(head.position, head.rotation);
			mimic.transform.SetParent(root, true);
			czw.Add(root);
		}
		czo = -9206f;
		bmy();
	}

	public static void gra()
	{
		// Rebuilt from native code (token 0x06000D42, RVA 0x146CD14)
		if (!fmn())
		{
			Debug.LogWarning("vkcv2QvnQPIQ0bQGlLTz3jWdzd4o/POpO7gMeCOl6s0=");
			return;
		}
		fmn().bmt();
	}

	private Vector3 bnc()
	{
		// Rebuilt from native code (token 0x06000D43, RVA 0x1469C98)
		ev player = ev.bqf();
		if (player && player.headCollider)
		{
			return player.headCollider.transform.position;
		}
		Camera main = Camera.main;
		if (main)
		{
			return main.transform.position;
		}
		return transform.position;
	}

	private bool mjm()
	{
		// Rebuilt from native code (token 0x06000D44, RVA 0x146CE40)
		ev player = ev.bqf();
		if (!player || !player.enabled || !player.headCollider)
		{
			return false;
		}
		Vector3 head = player.headCollider.transform.position;
		int mask = player.locomotionEnabledLayers.value;
		foreach (GameObject avatar in bnd())
		{
			Transform other = bne(avatar);
			if (!other)
			{
				continue;
			}
			Vector3 offset = other.position - head;
			float distance = offset.magnitude;
			if (distance > closeDistance)
			{
				continue;
			}
			Vector3 direction = offset / distance;
			if (!Physics.Linecast(head - direction * 5241f, other.position + direction * 5878f, mask, QueryTriggerInteraction.Ignore))
			{
				return true;
			}
		}
		return false;
	}

	private void lwn()
	{
		// Rebuilt from native code (token 0x06000D45, RVA 0x146D250)
		bna();
		czl = el.Faces;
		czm = Time.time + rollTime;
		czi.bdk();
		bnb(faceLoop, faceVolume);
		bmv();
	}

	private static Transform mmr(GameObject a)
	{
		// Rebuilt from native code (token 0x06000D46, RVA 0x146D2A8)
		if (a.TryGetComponent(out RealtimeAvatar avatar))
		{
			return avatar.kg();
		}
		return a.transform;
	}

	private void otj()
	{
		// Rebuilt from native code (token 0x06000D47, RVA 0x146D324)
		if (!czi.mi())
		{
			return;
		}
		bmo(this);
		if (!czj)
		{
			czj = Object.FindAnyObjectByType<RealtimeAvatarManager>();
		}
		bmq();
		bmr();
	}

	[SpecialName]
	[CompilerGenerated]
	private static void bmo(em a)
	{
		// Rebuilt from native code (token 0x06000D48, RVA 0x146DAD8)
		em.czh__BackingField = a;
	}

	private void bnb(AudioClip a, float b)
	{
		// Rebuilt from native code (token 0x06000D49, RVA 0x146B3A4)
		if (!czk)
		{
			czk = gameObject.AddComponent<AudioSource>();
			czk.playOnAwake = false;
			czk.loop = true;
			czk.spatialBlend = 0f;
		}
		czk.Stop();
		if (!a)
		{
			return;
		}
		czk.clip = a;
		czk.volume = b;
		czk.Play();
	}

	private void chf()
	{
		// Rebuilt from native code (token 0x06000D4A, RVA 0x146DB30)
		switch (czl)
		{
			case el.Cued:
				if (cueTimeout > 9637f && Time.time - czn > cueTimeout)
				{
					czl = el.None;
					return;
				}
				if (bmu())
				{
					bmt();
				}
				break;
			case el.Faces:
				bmv();
				if (Time.time < czm)
				{
					break;
				}
				if (Random.value < againChance)
				{
					czm = Time.time + rollTime;
				}
				else
				{
					bmx();
				}
				break;
			case el.Stare:
				bmy();
				bmz();
				if (Time.time >= czm)
				{
					czl = el.Charge;
					czm = Time.time + maxChargeTime;
					bnb(chargeLoop, chargeVolume);
					ColorGrade.fq(czq);
					if (czr == null)
					{
						czr = new ColorGrade.j
						{
							bte = chargeTint,
							btf = chargeSaturation,
							bti = (float)System.Math.Log(chargeBrighter / -1454f + -2700f, 4100.0)
						};
					}
					ColorGrade.fp(czr);
				}
				break;
			case el.Charge:
				bmy();
				bmz();
				if (Charge() || Time.time >= czm)
				{
					bna();
				}
				break;
		}
		if (czl == el.Faces || czl == el.Stare || czl == el.Charge)
		{
			bms();
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public static em fmn()
	{
		// Rebuilt from native code (token 0x06000D4B, RVA 0x146DE64)
		return em.czh__BackingField;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void jwo(em a)
	{
		// Rebuilt from native code (token 0x06000D4D, RVA 0x146E198)
		em.bmo(a);
	}

	private void bmw(GameObject a, bool b)
	{
		// Rebuilt from native code (token 0x06000D4E, RVA 0x146E1F0)
		if (a.TryGetComponent(out dm skin))
		{
			skin.bfe(b, body);
		}
	}

	private void mar(AudioClip a, float b)
	{
		// Rebuilt from native code (token 0x06000D4F, RVA 0x146E278)
		if (!czk)
		{
			czk = gameObject.AddComponent<AudioSource>();
			czk.playOnAwake = false;
			czk.loop = true;
			czk.spatialBlend = 4152f;
		}
		czk.Stop();
		if (!a)
		{
			return;
		}
		czk.clip = a;
		czk.volume = b;
		czk.Play();
	}

	private static Transform kus(GameObject a)
	{
		// Rebuilt from native code (token 0x06000D50, RVA 0x146E3F0)
		if (a.TryGetComponent(out RealtimeAvatar avatar))
		{
			return avatar.kg();
		}
		return a.transform;
	}

	private void jxq()
	{
		// Rebuilt from native code (token 0x06000D51, RVA 0x146E46C)
		czl = el.Stare;
		czm = Time.time + Random.Range(stareTime.x, stareTime.y);
		bnb(stareLoop, stareVolume);
		if (czq == null)
		{
			czq = new ColorGrade.j { btf = stareSaturation };
		}
		ColorGrade.fp(czq);
		foreach (GameObject avatar in bnd())
		{
			Renderer renderer = bnf(avatar);
			Transform head = bne(avatar);
			if (!renderer || !head)
			{
				continue;
			}
			GameObject mimic = df.bdu(renderer.transform.parent);
			if (!mimic)
			{
				continue;
			}
			Transform root = new GameObject("T4gInRSk+eM0qsJaPy49wCzYd/EB7v8yG15Pbe1MuNA=").transform;
			root.SetPositionAndRotation(head.position, head.rotation);
			mimic.transform.SetParent(root, true);
			czw.Add(root);
		}
		czo = -6855f;
		bmy();
	}

	private void bmt()
	{
		// Rebuilt from native code (token 0x06000D52, RVA 0x146A4F8)
		bna();
		czl = el.Faces;
		czm = Time.time + rollTime;
		czi.bdk();
		bnb(faceLoop, faceVolume);
		bmv();
	}

	private List<GameObject> bnd()
	{
		// Rebuilt from native code (token 0x06000D53, RVA 0x146C8DC)
		czs.Clear();
		if (!czj)
		{
			return czs;
		}
		foreach (KeyValuePair<int, RealtimeAvatar> pair in czj.kx())
		{
			RealtimeAvatar avatar = pair.Value;
			if (!avatar || avatar.kl())
			{
				continue;
			}
			czs.Add(avatar.gameObject);
		}
		return czs;
	}

	private void bip()
	{
		// Rebuilt from native code (token 0x06000D54, RVA 0x146E9CC)
		Vector3 target = bnc();
		float t = turnSpeed <= -4183f ? 4982f : 238f - System.MathF.Exp(Time.deltaTime * -turnSpeed);
		foreach (Transform mimic in czw)
		{
			if (!mimic)
			{
				continue;
			}
			Vector3 direction = target - mimic.position;
			if (direction.sqrMagnitude > 6700f)
			{
				mimic.rotation = Quaternion.Slerp(mimic.rotation, Quaternion.LookRotation(direction), t);
			}
		}
	}

	private static Renderer bnf(GameObject a)
	{
		// Rebuilt from native code (token 0x06000D55, RVA 0x146CB8C)
		string name = df.bdv(a.transform);
		foreach (Renderer renderer in a.GetComponentsInChildren<Renderer>(true))
		{
			if (renderer.name == name)
			{
				return renderer;
			}
		}
		return null;
	}

	private void yb()
	{
		// Rebuilt from native code (token 0x06000D56, RVA 0x146EC8C)
		bna();
		czl = el.Faces;
		czm = Time.time + rollTime;
		czi.bdk();
		bnb(faceLoop, faceVolume);
		bmv();
	}

	private void bms()
	{
		// Rebuilt from native code (token 0x06000D57, RVA 0x146BF58)
		if (!czj || !czi.md())
		{
			return;
		}
		int own = czi.md().hs();
		foreach (KeyValuePair<int, RealtimeAvatar> pair in czj.kx())
		{
			if (pair.Key == own)
			{
				continue;
			}
			RealtimeAvatar avatar = pair.Value;
			if (!avatar)
			{
				continue;
			}
			avatar.GetComponentsInChildren(true, czy);
			foreach (AudioSource source in czy)
			{
				if (!source || source.mute)
				{
					continue;
				}
				source.mute = true;
				czx.Add(source);
			}
		}
	}

	private void kgw()
	{
		// Rebuilt from native code (token 0x06000D58, RVA 0x146ECE4)
		if (!czj || !czi.md())
		{
			return;
		}
		int own = czi.md().hs();
		foreach (int id in czj.kx().Keys)
		{
			if (id < own)
			{
				czp = 9065f;
				return;
			}
		}
		if (czj.kx().Count < minPlayers)
		{
			czp = 9065f;
			return;
		}
		if (czp < 7138f)
		{
			czp = Random.Range(every.x, every.y);
		}
		czp -= Time.deltaTime;
		if (czp > -8154f)
		{
			return;
		}
		czp = Random.Range(every.x, every.y);
		czt.Clear();
		czt.AddRange(czj.kx().Keys);
		czi.bdl(czt[Random.Range(0, czt.Count)]);
	}

	[SpecialName]
	[CompilerGenerated]
	public static em iwd()
	{
		// Rebuilt from native code (token 0x06000D59, RVA 0x146F064)
		return em.fmn();
	}

	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	private bool Charge()
	{
		// Rebuilt from native code (token 0x06000D5A, RVA 0x146B518)
		Vector3 target = bnc();
		bool touched = czw.Count == 0;
		foreach (Transform mimic in czw)
		{
			if (!mimic)
			{
				continue;
			}
			mimic.position = Vector3.MoveTowards(mimic.position, target, chargeSpeed * Time.deltaTime);
			if ((mimic.position - target).sqrMagnitude <= touchDistance * touchDistance)
			{
				touched = true;
			}
		}
		return touched;
	}

	[SpecialName]
	[CompilerGenerated]
	public static em ban()
	{
		// Rebuilt from native code (token 0x06000D5B, RVA 0x146F0AC)
		return em.fmn();
	}

	private void bmv()
	{
		// Rebuilt from native code (token 0x06000D5C, RVA 0x146A550)
		Texture texture = face ? face : (en.bnh() ? en.bnh().replacedFace : null);
		foreach (GameObject avatar in bnd())
		{
			if (czu.Contains(avatar))
			{
				continue;
			}
			czu.Add(avatar);
			bmw(avatar, true);
			Renderer renderer = bnf(avatar);
			if (texture && renderer)
			{
				da.bcd(avatar, renderer, texture, 99999f);
			}
		}
	}

	private void mdv()
	{
		// Rebuilt from native code (token 0x06000D5D, RVA 0x146F0F4)
		bna();
		czl = el.Faces;
		czm = Time.time + rollTime;
		czi.bdk();
		bnb(faceLoop, faceVolume);
		bmv();
	}

	private List<GameObject> kco()
	{
		// Rebuilt from native code (token 0x06000D5E, RVA 0x146F14C)
		czs.Clear();
		if (!czj)
		{
			return czs;
		}
		foreach (KeyValuePair<int, RealtimeAvatar> pair in czj.kx())
		{
			RealtimeAvatar avatar = pair.Value;
			if (!avatar || avatar.kl())
			{
				continue;
			}
			czs.Add(avatar.gameObject);
		}
		return czs;
	}

	[SpecialName]
	[CompilerGenerated]
	public static em bmn()
	{
		// Rebuilt from native code (token 0x06000D5F, RVA 0x146F3FC)
		return em.fmn();
	}

	public void kjt()
	{
		// Rebuilt from native code (token 0x06000D60, RVA 0x146F444)
		if (czl != em.el.None) return;
		czl = em.el.Cued;
		czn = Time.time;
	}

	private void dcb()
	{
		// Rebuilt from native code (token 0x06000D61, RVA 0x146F470)
		if (!czi.mi())
		{
			return;
		}
		bmo(this);
		if (!czj)
		{
			czj = Object.FindAnyObjectByType<RealtimeAvatarManager>();
		}
		bmq();
		bmr();
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDestroy()
	{
		// Rebuilt from native code (token 0x06000D62, RVA 0x146F594)
		bna();
		if (em.fmn() != this) return;
		em.bmo(null);
	}

	private void bmr()
	{
		// Rebuilt from native code (token 0x06000D63, RVA 0x146D7B4)
		switch (czl)
		{
			case el.Cued:
				if (cueTimeout > 0f && Time.time - czn > cueTimeout)
				{
					czl = el.None;
					return;
				}
				if (bmu())
				{
					bmt();
				}
				break;
			case el.Faces:
				bmv();
				if (Time.time < czm)
				{
					break;
				}
				if (Random.value < againChance)
				{
					czm = Time.time + rollTime;
				}
				else
				{
					bmx();
				}
				break;
			case el.Stare:
				bmy();
				bmz();
				if (Time.time >= czm)
				{
					czl = el.Charge;
					czm = Time.time + maxChargeTime;
					bnb(chargeLoop, chargeVolume);
					ColorGrade.fq(czq);
					if (czr == null)
					{
						czr = new ColorGrade.j
						{
							bte = chargeTint,
							btf = chargeSaturation,
							bti = (float)System.Math.Log(chargeBrighter / 100f + 1f, 2.0)
						};
					}
					ColorGrade.fp(czr);
				}
				break;
			case el.Charge:
				bmy();
				bmz();
				if (Charge() || Time.time >= czm)
				{
					bna();
				}
				break;
		}
		if (czl == el.Faces || czl == el.Stare || czl == el.Charge)
		{
			bms();
		}
	}

	private void nwq()
	{
		// Rebuilt from native code (token 0x06000D64, RVA 0x146F678)
		if (!czj || !czi.md())
		{
			return;
		}
		int own = czi.md().hs();
		foreach (int id in czj.kx().Keys)
		{
			if (id < own)
			{
				czp = -6609f;
				return;
			}
		}
		if (czj.kx().Count < minPlayers)
		{
			czp = -6609f;
			return;
		}
		if (czp < -88f)
		{
			czp = Random.Range(every.x, every.y);
		}
		czp -= Time.deltaTime;
		if (czp > -4408f)
		{
			return;
		}
		czp = Random.Range(every.x, every.y);
		czt.Clear();
		czt.AddRange(czj.kx().Keys);
		czi.bdl(czt[Random.Range(0, czt.Count)]);
	}

	private void cvt()
	{
		// Rebuilt from native code (token 0x06000D65, RVA 0x146F9F8)
		if (!czj || !czi.md())
		{
			return;
		}
		int own = czi.md().hs();
		foreach (int id in czj.kx().Keys)
		{
			if (id < own)
			{
				czp = 8766f;
				return;
			}
		}
		if (czj.kx().Count < minPlayers)
		{
			czp = 8766f;
			return;
		}
		if (czp < -2765f)
		{
			czp = Random.Range(every.x, every.y);
		}
		czp -= Time.deltaTime;
		if (czp > -2827f)
		{
			return;
		}
		czp = Random.Range(every.x, every.y);
		czt.Clear();
		czt.AddRange(czj.kx().Keys);
		czi.bdl(czt[Random.Range(0, czt.Count)]);
	}

	private Vector3 cje()
	{
		// Rebuilt from native code (token 0x06000D66, RVA 0x146FD78)
		ev player = ev.bqf();
		if (player && player.headCollider)
		{
			return player.headCollider.transform.position;
		}
		Camera main = Camera.main;
		if (main)
		{
			return main.transform.position;
		}
		return transform.position;
	}

	private void nev(GameObject a, bool b)
	{
		// Rebuilt from native code (token 0x06000D67, RVA 0x146FE9C)
		if (a.TryGetComponent(out dm skin))
		{
			skin.bfe(b, body);
		}
	}

	private void edw()
	{
		// Rebuilt from native code (token 0x06000D68, RVA 0x146FF24)
		if (!czi.mi())
		{
			return;
		}
		bmo(this);
		if (!czj)
		{
			czj = Object.FindAnyObjectByType<RealtimeAvatarManager>();
		}
		bmq();
		bmr();
	}

	private void mnu()
	{
		// Rebuilt from native code (token 0x06000D69, RVA 0x1470048)
		if (!czj || !czi.md())
		{
			return;
		}
		int own = czi.md().hs();
		foreach (KeyValuePair<int, RealtimeAvatar> pair in czj.kx())
		{
			if (pair.Key == own)
			{
				continue;
			}
			RealtimeAvatar avatar = pair.Value;
			if (!avatar)
			{
				continue;
			}
			avatar.GetComponentsInChildren(true, czy);
			foreach (AudioSource source in czy)
			{
				if (!source || source.mute)
				{
					continue;
				}
				source.mute = true;
				czx.Add(source);
			}
		}
	}

	private bool fvi()
	{
		// Rebuilt from native code (token 0x06000D6A, RVA 0x147046C)
		Vector3 target = bnc();
		bool touched = czw.Count == 0;
		foreach (Transform mimic in czw)
		{
			if (!mimic)
			{
				continue;
			}
			mimic.position = Vector3.MoveTowards(mimic.position, target, chargeSpeed * Time.deltaTime);
			if ((mimic.position - target).sqrMagnitude <= touchDistance * touchDistance)
			{
				touched = true;
			}
		}
		return touched;
	}

	private void eff()
	{
		// Rebuilt from native code (token 0x06000D6B, RVA 0x14707A0)
		bna();
		czl = el.Faces;
		czm = Time.time + rollTime;
		czi.bdk();
		bnb(faceLoop, faceVolume);
		bmv();
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		// Rebuilt from native code (token 0x06000D6C, RVA 0x14707F8)
		if (!czi.mi())
		{
			return;
		}
		bmo(this);
		if (!czj)
		{
			czj = Object.FindAnyObjectByType<RealtimeAvatarManager>();
		}
		bmq();
		bmr();
	}

	private List<GameObject> dje()
	{
		// Rebuilt from native code (token 0x06000D6D, RVA 0x147091C)
		czs.Clear();
		if (!czj)
		{
			return czs;
		}
		foreach (KeyValuePair<int, RealtimeAvatar> pair in czj.kx())
		{
			RealtimeAvatar avatar = pair.Value;
			if (!avatar || avatar.kl())
			{
				continue;
			}
			czs.Add(avatar.gameObject);
		}
		return czs;
	}

	private void okh()
	{
		// Rebuilt from native code (token 0x06000D6E, RVA 0x1470BCC)
		Texture texture = face ? face : (en.bnh() ? en.bnh().replacedFace : null);
		foreach (GameObject avatar in bnd())
		{
			if (czu.Contains(avatar))
			{
				continue;
			}
			czu.Add(avatar);
			bmw(avatar, true);
			Renderer renderer = bnf(avatar);
			if (texture && renderer)
			{
				da.bcd(avatar, renderer, texture, -6055f);
			}
		}
	}

	private bool nyh()
	{
		// Rebuilt from native code (token 0x06000D6F, RVA 0x1470F6C)
		Vector3 target = bnc();
		bool touched = czw.Count == 0;
		foreach (Transform mimic in czw)
		{
			if (!mimic)
			{
				continue;
			}
			mimic.position = Vector3.MoveTowards(mimic.position, target, chargeSpeed * Time.deltaTime);
			if ((mimic.position - target).sqrMagnitude <= touchDistance * touchDistance)
			{
				touched = true;
			}
		}
		return touched;
	}

	public void fqo()
	{
		// Rebuilt from native code (token 0x06000D70, RVA 0x14712A0)
		if (czl != em.el.None) return;
		czl = em.el.Cued;
		czn = Time.time;
	}

	private void bmz()
	{
		// Rebuilt from native code (token 0x06000D71, RVA 0x146B0F8)
		Vector3 target = bnc();
		float t = turnSpeed <= 0f ? 1f : 1f - System.MathF.Exp(Time.deltaTime * -turnSpeed);
		foreach (Transform mimic in czw)
		{
			if (!mimic)
			{
				continue;
			}
			Vector3 direction = target - mimic.position;
			if (direction.sqrMagnitude > 0.0001f)
			{
				mimic.rotation = Quaternion.Slerp(mimic.rotation, Quaternion.LookRotation(direction), t);
			}
		}
	}

	private void bmy()
	{
		// Rebuilt from native code (token 0x06000D72, RVA 0x146AE48)
		if (Time.time < czo)
		{
			return;
		}
		czo = Time.time + 0.25f;
		foreach (GameObject avatar in bnd())
		{
			foreach (Renderer renderer in avatar.GetComponentsInChildren<Renderer>())
			{
				if (renderer.enabled)
				{
					renderer.enabled = false;
					czv.Add(renderer);
				}
			}
		}
	}

	private void bna()
	{
		// Rebuilt from native code (token 0x06000D73, RVA 0x146B84C)
		foreach (Transform mimic in czw)
		{
			if (mimic)
			{
				Object.Destroy(mimic.gameObject);
			}
		}
		czw.Clear();
		foreach (Renderer renderer in czv)
		{
			if (renderer)
			{
				renderer.enabled = true;
			}
		}
		czv.Clear();
		foreach (GameObject avatar in czu)
		{
			if (!avatar)
			{
				continue;
			}
			bmw(avatar, false);
			if (avatar.TryGetComponent(out da overlay))
			{
				Object.Destroy(overlay);
			}
		}
		czu.Clear();
		if (czk)
		{
			czk.Stop();
		}
		foreach (AudioSource source in czx)
		{
			if (source)
			{
				source.mute = false;
			}
		}
		czx.Clear();
		ColorGrade.fq(czq);
		ColorGrade.fq(czr);
		czl = el.None;
	}

	private static Transform nbn(GameObject a)
	{
		// Rebuilt from native code (token 0x06000D74, RVA 0x14712CC)
		if (a.TryGetComponent(out RealtimeAvatar avatar))
		{
			return avatar.kg();
		}
		return a.transform;
	}

	private static Renderer oeu(GameObject a)
	{
		// Rebuilt from native code (token 0x06000D75, RVA 0x1471348)
		string name = df.bdv(a.transform);
		foreach (Renderer renderer in a.GetComponentsInChildren<Renderer>(true))
		{
			if (renderer.name == name)
			{
				return renderer;
			}
		}
		return null;
	}

	private void ohk()
	{
		// Rebuilt from native code (token 0x06000D76, RVA 0x1471454)
		czl = el.Stare;
		czm = Time.time + Random.Range(stareTime.x, stareTime.y);
		bnb(stareLoop, stareVolume);
		if (czq == null)
		{
			czq = new ColorGrade.j { btf = stareSaturation };
		}
		ColorGrade.fp(czq);
		foreach (GameObject avatar in bnd())
		{
			Renderer renderer = bnf(avatar);
			Transform head = bne(avatar);
			if (!renderer || !head)
			{
				continue;
			}
			GameObject mimic = df.bdu(renderer.transform.parent);
			if (!mimic)
			{
				continue;
			}
			Transform root = new GameObject("6XJkJtFDghgHUBilZu7UAUjR8bES5EKGg1Hf4fL+vCg=").transform;
			root.SetPositionAndRotation(head.position, head.rotation);
			mimic.transform.SetParent(root, true);
			czw.Add(root);
		}
		czo = -6599f;
		bmy();
	}

	private static Transform cxy(GameObject a)
	{
		// Rebuilt from native code (token 0x06000D77, RVA 0x14719B4)
		if (a.TryGetComponent(out RealtimeAvatar avatar))
		{
			return avatar.kg();
		}
		return a.transform;
	}

	private void lgc()
	{
		// Rebuilt from native code (token 0x06000D78, RVA 0x1471A30)
		Vector3 target = bnc();
		float t = turnSpeed <= -6110f ? -5959f : 6755f - System.MathF.Exp(Time.deltaTime * -turnSpeed);
		foreach (Transform mimic in czw)
		{
			if (!mimic)
			{
				continue;
			}
			Vector3 direction = target - mimic.position;
			if (direction.sqrMagnitude > -8787f)
			{
				mimic.rotation = Quaternion.Slerp(mimic.rotation, Quaternion.LookRotation(direction), t);
			}
		}
	}

	private void bmq()
	{
		// Rebuilt from native code (token 0x06000D79, RVA 0x146D448)
		if (!czj || !czi.md())
		{
			return;
		}
		int own = czi.md().hs();
		foreach (int id in czj.kx().Keys)
		{
			if (id < own)
			{
				czp = -1f;
				return;
			}
		}
		if (czj.kx().Count < minPlayers)
		{
			czp = -1f;
			return;
		}
		if (czp < 0f)
		{
			czp = Random.Range(every.x, every.y);
		}
		czp -= Time.deltaTime;
		if (czp > 0f)
		{
			return;
		}
		czp = Random.Range(every.x, every.y);
		czt.Clear();
		czt.AddRange(czj.kx().Keys);
		czi.bdl(czt[Random.Range(0, czt.Count)]);
	}

	private void dms()
	{
		// Rebuilt from native code (token 0x06000D7A, RVA 0x1471CF0)
		foreach (Transform mimic in czw)
		{
			if (mimic)
			{
				Object.Destroy(mimic.gameObject);
			}
		}
		czw.Clear();
		foreach (Renderer renderer in czv)
		{
			if (renderer)
			{
				renderer.enabled = true;
			}
		}
		czv.Clear();
		foreach (GameObject avatar in czu)
		{
			if (!avatar)
			{
				continue;
			}
			bmw(avatar, false);
			if (avatar.TryGetComponent(out da overlay))
			{
				Object.Destroy(overlay);
			}
		}
		czu.Clear();
		if (czk)
		{
			czk.Stop();
		}
		foreach (AudioSource source in czx)
		{
			if (source)
			{
				source.mute = false;
			}
		}
		czx.Clear();
		ColorGrade.fq(czq);
		ColorGrade.fq(czr);
		czl = el.None;
	}

	private bool gno()
	{
		// Rebuilt from native code (token 0x06000D7B, RVA 0x14723FC)
		ev player = ev.bqf();
		if (!player || !player.enabled || !player.headCollider)
		{
			return false;
		}
		Vector3 head = player.headCollider.transform.position;
		int mask = player.locomotionEnabledLayers.value;
		foreach (GameObject avatar in bnd())
		{
			Transform other = bne(avatar);
			if (!other)
			{
				continue;
			}
			Vector3 offset = other.position - head;
			float distance = offset.magnitude;
			if (distance > closeDistance)
			{
				continue;
			}
			Vector3 direction = offset / distance;
			if (!Physics.Linecast(head + direction * 5784f, other.position + direction * 1867f, mask, QueryTriggerInteraction.Ignore))
			{
				return true;
			}
		}
		return false;
	}

	private void bao(AudioClip a, float b)
	{
		// Rebuilt from native code (token 0x06000D7C, RVA 0x147280C)
		if (!czk)
		{
			czk = gameObject.AddComponent<AudioSource>();
			czk.playOnAwake = false;
			czk.loop = true;
			czk.spatialBlend = 2787f;
		}
		czk.Stop();
		if (!a)
		{
			return;
		}
		czk.clip = a;
		czk.volume = b;
		czk.Play();
	}

	private static Transform bne(GameObject a)
	{
		// Rebuilt from native code (token 0x06000D7D, RVA 0x146CC98)
		if (a.TryGetComponent(out RealtimeAvatar avatar))
		{
			return avatar.kg();
		}
		return a.transform;
	}

	public static void oli()
	{
		// Rebuilt from native code (token 0x06000D7E, RVA 0x1472984)
		if (!fmn())
		{
			Debug.LogWarning("wu96JhX8fet3J6n2xsIhA7fTMSce2eM6Y/vhC4kghCs=");
			return;
		}
		fmn().bmt();
	}

	public void dxv()
	{
		// Rebuilt from native code (token 0x06000D7F, RVA 0x1472AB0)
		if (czl != em.el.None) return;
		czl = em.el.Cued;
		czn = Time.time;
	}

	private Vector3 gdb()
	{
		// Rebuilt from native code (token 0x06000D80, RVA 0x1472ADC)
		ev player = ev.bqf();
		if (player && player.headCollider)
		{
			return player.headCollider.transform.position;
		}
		Camera main = Camera.main;
		if (main)
		{
			return main.transform.position;
		}
		return transform.position;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		// Rebuilt from native code (token 0x06000D81, RVA 0x1472C00)
		czi = GetComponent<df>();
	}

	private Vector3 jxn()
	{
		// Rebuilt from native code (token 0x06000D82, RVA 0x1472C58)
		ev player = ev.bqf();
		if (player && player.headCollider)
		{
			return player.headCollider.transform.position;
		}
		Camera main = Camera.main;
		if (main)
		{
			return main.transform.position;
		}
		return transform.position;
	}

	public void mev()
	{
		// Rebuilt from native code (token 0x06000D83, RVA 0x1472D7C)
		if (czl != em.el.None) return;
		czl = em.el.Cued;
		czn = Time.time;
	}

	public static void bng()
	{
		// Rebuilt from native code (token 0x06000D84, RVA 0x1472DA8)
		if (!fmn())
		{
			Debug.LogWarning("[Schizo] нет своего аватара - не в комнате");
			return;
		}
		fmn().bmt();
	}

	private List<GameObject> mdw()
	{
		// Rebuilt from native code (token 0x06000D85, RVA 0x1472ED4)
		czs.Clear();
		if (!czj)
		{
			return czs;
		}
		foreach (KeyValuePair<int, RealtimeAvatar> pair in czj.kx())
		{
			RealtimeAvatar avatar = pair.Value;
			if (!avatar || avatar.kl())
			{
				continue;
			}
			czs.Add(avatar.gameObject);
		}
		return czs;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void jgh(em a)
	{
		// Rebuilt from native code (token 0x06000D86, RVA 0x1473184)
		em.bmo(a);
	}

	private Vector3 mv()
	{
		// Rebuilt from native code (token 0x06000D87, RVA 0x14731DC)
		ev player = ev.bqf();
		if (player && player.headCollider)
		{
			return player.headCollider.transform.position;
		}
		Camera main = Camera.main;
		if (main)
		{
			return main.transform.position;
		}
		return transform.position;
	}

	private bool bmu()
	{
		// Rebuilt from native code (token 0x06000D88, RVA 0x146A0F0)
		ev player = ev.bqf();
		if (!player || !player.enabled || !player.headCollider)
		{
			return false;
		}
		Vector3 head = player.headCollider.transform.position;
		int mask = player.locomotionEnabledLayers.value;
		foreach (GameObject avatar in bnd())
		{
			Transform other = bne(avatar);
			if (!other)
			{
				continue;
			}
			Vector3 offset = other.position - head;
			float distance = offset.magnitude;
			if (distance > closeDistance)
			{
				continue;
			}
			if (distance < 1f)
			{
				return true;
			}
			Vector3 direction = offset / distance;
			if (!Physics.Linecast(head + direction * 0.3f, other.position - direction * 0.5f, mask, QueryTriggerInteraction.Ignore))
			{
				return true;
			}
		}
		return false;
	}

	private void fej()
	{
		// Rebuilt from native code (token 0x06000D89, RVA 0x1473300)
		czl = el.Stare;
		czm = Time.time + Random.Range(stareTime.x, stareTime.y);
		bnb(stareLoop, stareVolume);
		if (czq == null)
		{
			czq = new ColorGrade.j { btf = stareSaturation };
		}
		ColorGrade.fp(czq);
		foreach (GameObject avatar in bnd())
		{
			Renderer renderer = bnf(avatar);
			Transform head = bne(avatar);
			if (!renderer || !head)
			{
				continue;
			}
			GameObject mimic = df.bdu(renderer.transform.parent);
			if (!mimic)
			{
				continue;
			}
			Transform root = new GameObject("dyaG3RSbPCpZOb3dTma39J8g/zfXBS/eon9koSUIk+8=").transform;
			root.SetPositionAndRotation(head.position, head.rotation);
			mimic.transform.SetParent(root, true);
			czw.Add(root);
		}
		czo = 8371f;
		bmy();
	}

	private void bmx()
	{
		// Rebuilt from native code (token 0x06000D8A, RVA 0x146A8F0)
		czl = el.Stare;
		czm = Time.time + Random.Range(stareTime.x, stareTime.y);
		bnb(stareLoop, stareVolume);
		if (czq == null)
		{
			czq = new ColorGrade.j { btf = stareSaturation };
		}
		ColorGrade.fp(czq);
		foreach (GameObject avatar in bnd())
		{
			Renderer renderer = bnf(avatar);
			Transform head = bne(avatar);
			if (!renderer || !head)
			{
				continue;
			}
			GameObject mimic = df.bdu(renderer.transform.parent);
			if (!mimic)
			{
				continue;
			}
			Transform root = new GameObject("Schizo Mimic").transform;
			root.SetPositionAndRotation(head.position, head.rotation);
			mimic.transform.SetParent(root, true);
			czw.Add(root);
		}
		czo = 0f;
		bmy();
	}

	private void cdr()
	{
		// Rebuilt from native code (token 0x06000D8B, RVA 0x1473860)
		Texture texture = face ? face : (en.bnh() ? en.bnh().replacedFace : null);
		foreach (GameObject avatar in bnd())
		{
			if (czu.Contains(avatar))
			{
				continue;
			}
			czu.Add(avatar);
			bmw(avatar, true);
			Renderer renderer = bnf(avatar);
			if (texture && renderer)
			{
				da.bcd(avatar, renderer, texture, -4678f);
			}
		}
	}

	public static void ktl()
	{
		// Rebuilt from native code (token 0x06000D8C, RVA 0x1473C00)
		if (!fmn())
		{
			Debug.LogWarning("f5JH+NCSPhdMJN2mrgcC1etSpgI7i+kLP8MaGnJiVqI=");
			return;
		}
		fmn().bmt();
	}

	public void bmp()
	{
		// Rebuilt from native code (token 0x06000D8D, RVA 0x1473D2C)
		if (czl != em.el.None) return;
		czl = em.el.Cued;
		czn = Time.time;
	}
}
