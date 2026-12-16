using OPS.Obfuscator.Attribute;
using UnityEngine;

public class br : MonoBehaviour
{
	[Tooltip("random one each time")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public AudioClip[] clips;

	[Tooltip("seconds between sounds (random min, max)")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Vector2 every;

	[Tooltip("this far behind your head, meter (min, max)")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Vector2 distance;

	[Tooltip("random to the side, degree. 0 = exactly behind")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Range(0f, 90f)]
	public float spread;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Range(0f, 1f)]
	public float volume;

	[Tooltip("random pitch (min, max). 1 1 = no change")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Vector2 pitch;

	[Tooltip("past this far = silent, meter")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float hearDistance;

	private AudioSource cad;

	[NotObfuscatedCause("Because of compatibility component: .Net Framework - Compatibility : Is a special name.")]
	private float next;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		// Rebuilt from native code (token 0x060003B1, RVA 0x144DD90)
		cad = new GameObject("Behind Sound").AddComponent<AudioSource>();
		cad.transform.SetParent(transform, false);
		cad.playOnAwake = false;
		cad.spatialBlend = 1f;
		cad.rolloffMode = AudioRolloffMode.Linear;
		cad.minDistance = 1f;
		cad.maxDistance = hearDistance;
		cad.dopplerLevel = 0f;
		next = Time.time + os(every);
		if (clips == null || clips.Length == 0)
		{
			Debug.LogWarning("[BehindSound] Clips пустой - тихо", this);
		}
	}

	private static float os(Vector2 a)
	{
		// Rebuilt from native code (token 0x060003B2, RVA 0x144DFB8)
		return Random.Range(Mathf.Min(a.x, a.y), Mathf.Max(a.x, a.y));
	}

	public void or()
	{
		// Rebuilt from native code (token 0x060003B3, RVA 0x144DFD0)
		if (!cad || clips == null || clips.Length == 0)
		{
			return;
		}
		AudioClip a = clips[Random.Range(0, clips.Length)];
		Transform b = Camera.main ? Camera.main.transform : (ev.jpx() && ev.jpx().headCollider ? ev.jpx().headCollider.transform : null);
		if (!a || !b)
		{
			return;
		}
		Vector3 c = -b.forward;
		c.y = 0f;
		if (c.sqrMagnitude < 0.01f)
		{
			c = b.up * (b.forward.y >= 0f ? 1f : -1f);
			c.y = 0f;
		}
		Vector3 d = Quaternion.Euler(0f, Random.Range(-spread, spread), 0f) * c.normalized;
		cad.transform.position = b.position + d * os(distance);
		cad.pitch = os(pitch);
		cad.PlayOneShot(a, volume);
	}

	private void gyv()
	{
		// Rebuilt from native code (token 0x060003B4, RVA 0x144E450)
		if (Time.time < next)
		{
			return;
		}
		next = Time.time + os(every);
		or();
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		// Rebuilt from native code (token 0x060003B6, RVA 0x144E4E8)
		if (Time.time < next)
		{
			return;
		}
		next = Time.time + os(every);
		or();
	}

	private void cf()
	{
		// Rebuilt from native code (token 0x060003B7, RVA 0x144E550)
		if (Time.time < next)
		{
			return;
		}
		next = Time.time + os(every);
		or();
	}

	private static float mgq(Vector2 a)
	{
		// Rebuilt from native code (token 0x060003B8, RVA 0x144E5B8)
		return Random.Range(Mathf.Min(a.x, a.y), Mathf.Max(a.x, a.y));
	}

	private void bxf()
	{
		// Rebuilt from native code (token 0x060003B9, RVA 0x144E5D0)
		if (Time.time < next)
		{
			return;
		}
		next = Time.time + os(every);
		or();
	}

	private static float fjq(Vector2 a)
	{
		// Rebuilt from native code (token 0x060003BA, RVA 0x144E638)
		return Random.Range(Mathf.Min(a.x, a.y), Mathf.Max(a.x, a.y));
	}

	public br()
	{
		// Rebuilt from native code (token 0x060003B5, RVA 0x144E4B8)
		every = new Vector2(30f, 90f);
		distance = new Vector2(2f, 5f);
		spread = 35f;
		volume = 0.8f;
		pitch = new Vector2(0.9f, 1.1f);
		hearDistance = 25f;
	}
}
