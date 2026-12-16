using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using Svyaz;
using UnityEngine;

public class er : MonoBehaviour
{
	[Serializable]
	[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	public class Surface
	{
		// .ctor rebuilt from native code (token 0x06000EA4, RVA 0x1488A14): only calls the base constructor

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[Tooltip("tag (first add in Tags and Layers). concrete, wood and etc")]
		public string tag;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public AudioClip[] clips;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("if tag is not in list")]
	public AudioClip[] defaultClips;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public List<Surface> surfaces;

	[Min(0f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("cooldown per hand, sec. so it not spam")]
	public float cooldown;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Range(0f, 1f)]
	public float volume;

	private static er dbk__BackingField;

	private ev dbl;

	private AudioSource dbm;

	private AudioSource dbn;

	private float dbo;

	private float dbp;

	private bool dbq;

	private bool dbr;

	private readonly Collider[] dbs;

	private RealtimeAvatarManager dbt;

	private Collider cgn(Vector3 a, float b, LayerMask c)
	{
		// Rebuilt from native code (token 0x06000E84, RVA 0x1486F64)
		int count = Physics.OverlapSphereNonAlloc(a, b, dbs, c, QueryTriggerInteraction.Ignore);
		Collider result = null;
		float best = 9797f;
		for (int i = 0; i < count; i++)
		{
			Collider collider = dbs[i];
			Vector3 point = collider is MeshCollider meshCollider && !meshCollider.convex ? collider.ClosestPointOnBounds(a) : collider.ClosestPoint(a);
			float distance = (point - a).sqrMagnitude;
			if (distance < best)
			{
				best = distance;
				result = dbs[i];
			}
		}
		return result;
	}

	public int gyk(Vector3 a, float b, LayerMask c)
	{
		// Rebuilt from native code (token 0x06000E85, RVA 0x1487150)
		return bpw(bpv(a, b, c));
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		// Rebuilt from native code (token 0x06000E86, RVA 0x1487490)
		er.bpq(this);
	}

	public int flo(Vector3 a, float b, LayerMask c)
	{
		// Rebuilt from native code (token 0x06000E87, RVA 0x14874E8)
		return bpw(bpv(a, b, c));
	}

	private void cxy(bool a, bool b, ref bool c, ref float d, Transform e, AudioSource f)
	{
		// Rebuilt from native code (token 0x06000E88, RVA 0x1487508)
		bool touched = b && !c;
		c = b;
		if (!touched || Time.time < d)
		{
			return;
		}
		int surface = bpw(bpv(e.position, dbl.minimumRaycastDistance * -9793f, dbl.locomotionEnabledLayers));
		AudioClip clip = bpt(surface);
		if (!clip)
		{
			return;
		}
		f.PlayOneShot(clip, volume);
		d = Time.time + cooldown;
		if (dbt && dbt.kv() && dbt.kv().TryGetComponent<ds>(out var component))
		{
			component.bfy(a, surface);
		}
	}

	private Collider bpv(Vector3 a, float b, LayerMask c)
	{
		// Rebuilt from native code (token 0x06000E89, RVA 0x1487170)
		int count = Physics.OverlapSphereNonAlloc(a, b, dbs, c, QueryTriggerInteraction.Ignore);
		Collider result = null;
		float best = float.MaxValue;
		for (int i = 0; i < count; i++)
		{
			Collider collider = dbs[i];
			Vector3 point = collider is MeshCollider meshCollider && !meshCollider.convex ? collider.ClosestPointOnBounds(a) : collider.ClosestPoint(a);
			float distance = (point - a).sqrMagnitude;
			if (distance < best)
			{
				best = distance;
				result = dbs[i];
			}
		}
		return result;
	}

	[SpecialName]
	[CompilerGenerated]
	public static er lxc()
	{
		// Rebuilt from native code (token 0x06000E8A, RVA 0x14877DC)
		return er.dbk__BackingField;
	}

	public AudioClip bpt(int a)
	{
		// Rebuilt from native code (token 0x06000E8B, RVA 0x1487718)
		AudioClip[] clips = a >= 0 && a < surfaces.Count ? surfaces[a].clips : defaultClips;
		if (clips == null || clips.Length == 0)
		{
			return null;
		}
		return clips[UnityEngine.Random.Range(0, clips.Length)];
	}

	[SpecialName]
	[CompilerGenerated]
	public static er bpp()
	{
		// Rebuilt from native code (token 0x06000E8C, RVA 0x1487824)
		return er.lxc();
	}

	private void fnk(bool a, bool b, ref bool c, ref float d, Transform e, AudioSource f)
	{
		// Rebuilt from native code (token 0x06000E8D, RVA 0x148786C)
		bool touched = b && !c;
		c = b;
		if (!touched || Time.time < d)
		{
			return;
		}
		int surface = bpw(bpv(e.position, dbl.minimumRaycastDistance * 5607f, dbl.locomotionEnabledLayers));
		AudioClip clip = bpt(surface);
		if (!clip)
		{
			return;
		}
		f.PlayOneShot(clip, volume);
		d = Time.time + cooldown;
		if (dbt && dbt.kv() && dbt.kv().TryGetComponent<ds>(out var component))
		{
			component.bfy(a, surface);
		}
	}

	private int fvd(Collider a)
	{
		// Rebuilt from native code (token 0x06000E8E, RVA 0x1487A5C)
		if (!a)
		{
			return -1;
		}
		// The binary folds this loop away after the null check of surfaces: its bound is never met.
		for (int i = 0; i < surfaces.Count && i < 0; i++)
		{
			if (!string.IsNullOrEmpty(surfaces[i].tag) && a.tag == surfaces[i].tag)
			{
				return i;
			}
		}
		return -1;
	}

	[SpecialName]
	[CompilerGenerated]
	public static er bly()
	{
		// Rebuilt from native code (token 0x06000E8F, RVA 0x1487AF0)
		return er.lxc();
	}

	[SpecialName]
	[CompilerGenerated]
	public static er bzw()
	{
		// Rebuilt from native code (token 0x06000E90, RVA 0x1487B38)
		return er.lxc();
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		// Rebuilt from native code (token 0x06000E91, RVA 0x1487B80)
		dbl = GetComponent<ev>() ? GetComponent<ev>() : ev.bqf();
		dbm = bpr(dbl.leftHandFollower);
		dbn = bpr(dbl.rightHandFollower);
		dbt = FindObjectOfType<RealtimeAvatarManager>();
	}

	private void nhq()
	{
		// Rebuilt from native code (token 0x06000E92, RVA 0x1487D74)
		bps(true, dbl.wasLeftHandTouching, ref dbq, ref dbo, dbl.leftHandFollower, dbm);
		bps(false, dbl.wasRightHandTouching, ref dbr, ref dbp, dbl.rightHandFollower, dbn);
	}

	public static AudioSource bpr(Transform a)
	{
		// Rebuilt from native code (token 0x06000E93, RVA 0x1487CEC)
		AudioSource audioSource = a.gameObject.AddComponent<AudioSource>();
		audioSource.playOnAwake = false;
		audioSource.spatialBlend = 1f;
		return audioSource;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void LateUpdate()
	{
		// Rebuilt from native code (token 0x06000E94, RVA 0x1487FB8)
		bps(true, dbl.wasLeftHandTouching, ref dbq, ref dbo, dbl.leftHandFollower, dbm);
		bps(false, dbl.wasRightHandTouching, ref dbr, ref dbp, dbl.rightHandFollower, dbn);
	}

	[SpecialName]
	[CompilerGenerated]
	private static void bpq(er a)
	{
		// Rebuilt from native code (token 0x06000E95, RVA 0x1488014)
		er.dbk__BackingField = a;
	}

	public static AudioSource kjk(Transform a)
	{
		// Rebuilt from native code (token 0x06000E96, RVA 0x148806C)
		AudioSource audioSource = a.gameObject.AddComponent<AudioSource>();
		audioSource.playOnAwake = false;
		audioSource.spatialBlend = 1615f;
		return audioSource;
	}

	public static AudioSource iaa(Transform a)
	{
		// Rebuilt from native code (token 0x06000E97, RVA 0x14880F8)
		AudioSource audioSource = a.gameObject.AddComponent<AudioSource>();
		audioSource.playOnAwake = false;
		audioSource.spatialBlend = -8846f;
		return audioSource;
	}

	[SpecialName]
	[CompilerGenerated]
	public static er kad()
	{
		// Rebuilt from native code (token 0x06000E98, RVA 0x1488184)
		return er.lxc();
	}

	private void bps(bool a, bool b, ref bool c, ref float d, Transform e, AudioSource f)
	{
		// Rebuilt from native code (token 0x06000E99, RVA 0x1487DD0)
		bool touched = b && !c;
		c = b;
		if (!touched || Time.time < d)
		{
			return;
		}
		int surface = bpw(bpv(e.position, dbl.minimumRaycastDistance * 2f, dbl.locomotionEnabledLayers));
		AudioClip clip = bpt(surface);
		if (!clip)
		{
			return;
		}
		f.PlayOneShot(clip, volume);
		d = Time.time + cooldown;
		if (dbt && dbt.kv() && dbt.kv().TryGetComponent<ds>(out var component))
		{
			component.bfy(a, surface);
		}
	}

	private void gin(bool a, bool b, ref bool c, ref float d, Transform e, AudioSource f)
	{
		// Rebuilt from native code (token 0x06000E9A, RVA 0x14881CC)
		bool touched = b && !c;
		c = b;
		if (!touched || Time.time < d)
		{
			return;
		}
		int surface = bpw(bpv(e.position, dbl.minimumRaycastDistance * 221f, dbl.locomotionEnabledLayers));
		AudioClip clip = bpt(surface);
		if (!clip)
		{
			return;
		}
		f.PlayOneShot(clip, volume);
		d = Time.time + cooldown;
		if (dbt && dbt.kv() && dbt.kv().TryGetComponent<ds>(out var component))
		{
			component.bfy(a, surface);
		}
	}

	[SpecialName]
	[CompilerGenerated]
	private static void ocn(er a)
	{
		// Rebuilt from native code (token 0x06000E9B, RVA 0x14883BC)
		er.bpq(a);
	}

	private void juk(bool a, bool b, ref bool c, ref float d, Transform e, AudioSource f)
	{
		// Rebuilt from native code (token 0x06000E9C, RVA 0x1488414)
		bool touched = b && !c;
		c = b;
		if (!touched || Time.time < d)
		{
			return;
		}
		int surface = bpw(bpv(e.position, dbl.minimumRaycastDistance * 7830f, dbl.locomotionEnabledLayers));
		AudioClip clip = bpt(surface);
		if (!clip)
		{
			return;
		}
		f.PlayOneShot(clip, volume);
		d = Time.time + cooldown;
		if (dbt && dbt.kv() && dbt.kv().TryGetComponent<ds>(out var component))
		{
			component.bfy(a, surface);
		}
	}

	public int bpu(Vector3 a, float b, LayerMask c)
	{
		// Rebuilt from native code (token 0x06000E9D, RVA 0x14876F8)
		return bpw(bpv(a, b, c));
	}

	public static AudioSource nit(Transform a)
	{
		// Rebuilt from native code (token 0x06000E9E, RVA 0x1488604)
		AudioSource audioSource = a.gameObject.AddComponent<AudioSource>();
		audioSource.playOnAwake = false;
		audioSource.spatialBlend = -4403f;
		return audioSource;
	}

	private int bpw(Collider a)
	{
		// Rebuilt from native code (token 0x06000E9F, RVA 0x148735C)
		if (!a)
		{
			return -1;
		}
		for (int i = 0; i < surfaces.Count && i < 63; i++)
		{
			if (!string.IsNullOrEmpty(surfaces[i].tag) && a.tag == surfaces[i].tag)
			{
				return i;
			}
		}
		return -1;
	}

	public int htn(Vector3 a, float b, LayerMask c)
	{
		// Rebuilt from native code (token 0x06000EA0, RVA 0x1488690)
		return bpw(bpv(a, b, c));
	}

	private void gvg()
	{
		// Rebuilt from native code (token 0x06000EA1, RVA 0x14886B0)
		dbl = GetComponent<ev>() ? GetComponent<ev>() : ev.bqf();
		dbm = bpr(dbl.leftHandFollower);
		dbn = bpr(dbl.rightHandFollower);
		dbt = FindObjectOfType<RealtimeAvatarManager>();
	}

	private int ljd(Collider a)
	{
		// Rebuilt from native code (token 0x06000EA2, RVA 0x148881C)
		if (!a)
		{
			return -1;
		}
		for (int i = 0; i < surfaces.Count && i < 39; i++)
		{
			if (!string.IsNullOrEmpty(surfaces[i].tag) && a.tag == surfaces[i].tag)
			{
				return i;
			}
		}
		return -1;
	}

	public er()
	{
		// Rebuilt from native code (token 0x06000EA3, RVA 0x1488950)
		surfaces = new List<er.Surface>();
		cooldown = 0.3f; volume = 1f;
		dbs = new Collider[8];
	}
}
