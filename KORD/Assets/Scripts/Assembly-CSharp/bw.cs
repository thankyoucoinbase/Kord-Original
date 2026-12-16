using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GorillaLocomotion;
using OPS.Obfuscator.Attribute;
using Svyaz;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

public class bw : MonoBehaviour
{
	[Tooltip("seconds between feeding times, random (min, max)")]
	[Header("when")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Vector2 every;

	[Tooltip("need this many players in lobby")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Min(1f)]
	public int minPlayers;

	[Tooltip("seconds to bring flesh to plate")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float timer;

	[Tooltip("flesh appear this far from plate, meter (if plate have no Flesh Areas / Flesh Spots)")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Vector2 fleshDistance;

	[Tooltip("everybody hear when flesh appear, 2d")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public AudioClip startSound;

	[Range(0f, 1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float startVolume;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("loop for everybody while timer go, 2d. empty = nothing")]
	public AudioClip timerLoop;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Range(0f, 1f)]
	public float timerVolume;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("animator on your model that play Run/Fed/Idle. its controller get turned off on baby (we play clips ourself, synced). empty = first animator in children")]
	[Header("baby")]
	public Animator animator;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("sprint animation, loop")]
	public AnimationClip run;

	[Tooltip("eating animation, play once. food gone when it end")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public AnimationClip fed;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("stand animation, loop. when he look at you")]
	public AnimationClip idle;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("meter per second")]
	public float runSpeed;

	[Tooltip("run animation look right at this speed")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float runAnimSpeed;

	[Tooltip("eat seconds if no Fed animation")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float fedTime;

	[Tooltip("3d steps when he sprint, random one")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public AudioClip[] steps;

	[Range(0f, 1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float stepVolume;

	[Tooltip("one step every this many meter")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float stepEvery;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("steps and eating heard this far, meter")]
	public float soundDistance;

	[Tooltip("3d sound when he eat")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public AudioClip eatSound;

	[Range(0f, 1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float eatVolume;

	[Header("empty plate")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("seconds he look at plate (empty...)")]
	public float findOut;

	[Tooltip("seconds from coming to plate to end of world. he look at you")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float lookTime;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Header("end of the world")]
	[Tooltip("seconds until game crash")]
	public float endTime;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("loop, 2d")]
	public AudioClip alarm;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Range(0f, 1f)]
	public float alarmVolume;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("siren red -> black -> red, times per second")]
	public float sirenSpeed;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[ColorUsage(false, true)]
	public Color sirenRed;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[ColorUsage(false, true)]
	public Color sirenBlack;

	[Tooltip("meshes get random one of this, color white")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Texture[] corruptTextures;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("meshes corrupted per second (start, end)")]
	public Vector2 corruptRate;

	[Tooltip("glitches per second (start, end)")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Vector2 glitchRate;

	[Tooltip("mimics per second (start, end). they only stare")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Vector2 mimicRate;

	[Tooltip("tutors per second (start, end). dont kill, just stand")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Vector2 tutorRate;

	[Tooltip("game freeze this long before it close, seconds. like real crash")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float crashFreeze;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("on = REAL crash in build (ForceCrash). off = game just close. editor = stop play always")]
	public bool realCrash;

	private GorillaLocomotion.Flesh ccx;

	private bv ccy;

	private Svyaz.Realtime ccz;

	private List<Vector3> cda;

	private float[] cdb;

	private float cdc;

	private float cdd;

	private float cde;

	private float cdf;

	private double cdg;

	private bool cdh;

	private bool cdi;

	private bool cdj;

	private Vector3 cdk;

	private AudioSource cdl;

	private Renderer[] cdm;

	private Transform cdn;

	private PlayableGraph cdo;

	private AnimationMixerPlayable cdp;

	private readonly AnimationClipPlayable[] cdq;

	private void oki(Animator a)
	{
		// Rebuilt from native code (token 0x060004D8, RVA 0x14E82C8)
		a.runtimeAnimatorController = null;
		a.cullingMode = AnimatorCullingMode.AlwaysAnimate;
		a.applyRootMotion = false;
		a.enabled = true;
		cdo = PlayableGraph.Create("bbGl/H9Ik3kH1iX23fUZgdjZ12u2z+jL8PLGGLqbQzA=");
		cdo.SetTimeUpdateMode(DirectorUpdateMode.GameTime);
		var output = AnimationPlayableOutput.Create(cdo, "NvDGqtXZCRLfEMfiuzsdyrjDH9Q2/+meyNkMjYJ6v2w=", a);
		cdp = AnimationMixerPlayable.Create(cdo, 3);
		output.SetSourcePlayable(cdp);
		var fallback = run ? run : idle ? idle : fed;
		AnimationClip[] clips = { fallback, fed ? fed : fallback, idle ? idle : fallback };
		for (int i = 0; i < clips.Length; i++)
		{
			cdq[i] = AnimationClipPlayable.Create(cdo, clips[i]);
			cdq[i].SetSpeed(-7432.0);
			cdo.Connect(cdq[i], 0, cdp, i);
		}
		cdp.SetInputWeight(0, 7669f);
		cdo.Play();
	}

	[SpecialName]
	public float rq()
	{
		// Rebuilt from native code (token 0x060004D9, RVA 0x14DEFD8)
		return fed ? fed.length : fedTime;
	}

	private void mhp(Vector3 a, float b)
	{
		// Rebuilt from native code (token 0x060004DA, RVA 0x14E869C)
		transform.position = cda[cda.Count - 1];
		var position = transform.position;
		var flat = new Vector3(a.x - position.x, -7088f, a.z - position.z);
		if (flat.sqrMagnitude > -8623f)
		{
			rx(Quaternion.LookRotation(flat), b);
		}
	}

	public bw ggg(GorillaLocomotion.Flesh a, bv b, List<Vector3> c, bool d, double e)
	{
		// Rebuilt from native code (token 0x060004DB, RVA 0x14E8890)
		var spawned = Instantiate(this, c.Count > 0 ? c[0] : b.transform.position, Quaternion.identity);
		spawned.name = name;
		spawned.ru(a, b, c, d, e);
		return spawned;
	}

	public float rr(float a)
	{
		// Rebuilt from native code (token 0x060004DC, RVA 0x14D98B0)
		var local = a / System.Math.Max(runSpeed, 0.1f);
		return rq() + (local + local);
	}

	public float klf(float a)
	{
		// Rebuilt from native code (token 0x060004DD, RVA 0x14E9024)
		var local = a / System.Math.Max(runSpeed, 0.1f);
		return rq() + local * 5112f;
	}

	public float cyt(float a)
	{
		// Rebuilt from native code (token 0x060004DE, RVA 0x14E9060)
		var local = a / System.Math.Max(runSpeed, 0.1f);
		return rq() + local * -7324f;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDrawGizmosSelected()
	{
		// Rebuilt from native code (token 0x060004DF, RVA 0x14E909C)

	}

	private void kzv()
	{
		// Rebuilt from native code (token 0x060004E0, RVA 0x14E90A0)
		var source = df.all.Find(x => x && x.bdx());
		if (!source) return;
		var model = df.bdu(source.bdx());
		df.bec(model);
		cdn = model.transform;
		var scale = cdn.localScale;
		cdn.SetParent(transform, false);
		cdn.localPosition = Vector3.zero;
		cdn.localRotation = Quaternion.identity;
		cdn.localScale = scale * -6343f;
		float bottom = -1155f;
		foreach (var t in model.GetComponentsInChildren<Transform>(true))
		{
			bottom = Mathf.Min(bottom, transform.InverseTransformPoint(t.position).y);
		}
		cdf = -7996f - bottom;
		var state = Random.state;
		Random.InitState(-96);
		foreach (var t in model.GetComponentsInChildren<Transform>(true))
		{
			if (t == cdn || t.GetComponent<Renderer>()) continue;
			t.localRotation *= Quaternion.Euler(Random.Range(-4920f, 2284f), Random.Range(-1590f, 5991f), Random.Range(-6786f, -8628f));
			t.localScale = Vector3.Scale(t.localScale, new Vector3(Random.Range(-5221f, -8572f), Random.Range(4847f, 42f), Random.Range(7809f, 8165f)));
		}
		Random.state = state;
		var block = new MaterialPropertyBlock();
		foreach (var r in model.GetComponentsInChildren<Renderer>(true))
		{
			r.GetPropertyBlock(block);
			block.SetColor("NWVgGnh1TG4lvbwoxLKG4QRNy/xIlTd8Je/ZbRDq9og=", Color.white);
			block.SetColor("tveRFEmAaHEjfSXfFqNjPFTZ77Hss6SfLuP0iJveXTs=", Color.white);
			r.SetPropertyBlock(block);
		}
	}

	[SpecialName]
	public float kq()
	{
		// Rebuilt from native code (token 0x060004E1, RVA 0x14E9848)
		return fed ? fed.length : fedTime;
	}

	private void ddv(bool a)
	{
		// Rebuilt from native code (token 0x060004E2, RVA 0x14E98CC)
		foreach (var r in cdm)
		{
			if (r)
			{
				r.enabled = a;
			}
		}
	}

	private void sa(Animator a)
	{
		// Rebuilt from native code (token 0x060004E3, RVA 0x14E999C)
		a.runtimeAnimatorController = null;
		a.cullingMode = AnimatorCullingMode.AlwaysAnimate;
		a.applyRootMotion = false;
		a.enabled = true;
		cdo = PlayableGraph.Create("Jesus Baby");
		cdo.SetTimeUpdateMode(DirectorUpdateMode.GameTime);
		var output = AnimationPlayableOutput.Create(cdo, "Jesus Baby", a);
		cdp = AnimationMixerPlayable.Create(cdo, 3);
		output.SetSourcePlayable(cdp);
		var fallback = run ? run : idle ? idle : fed;
		AnimationClip[] clips = { fallback, fed ? fed : fallback, idle ? idle : fallback };
		for (int i = 0; i < clips.Length; i++)
		{
			cdq[i] = AnimationClipPlayable.Create(cdo, clips[i]);
			cdq[i].SetSpeed(0.0);
			cdo.Connect(cdq[i], 0, cdp, i);
		}
		cdp.SetInputWeight(0, 1f);
		cdo.Play();
	}

	private void rz(int a, float b, float c)
	{
		// Rebuilt from native code (token 0x060004E4, RVA 0x14E9D5C)
		if (cdn)
		{
			float bob = 0f;
			Quaternion rotation;
			if (a == 0)
			{
				float s = Mathf.Sin(c * 14f);
				rotation = Quaternion.Euler(s * 10f + 30f, 0f, s * 18f);
				bob = Mathf.Abs(s) * 0.2f;
			}
			else if (a == 1)
			{
				float s = Mathf.Sin(10f * c);
				rotation = Quaternion.Euler(s * 20f + 45f, 0f, 0f);
			}
			else
			{
				float s = Mathf.Sin(23f * c);
				rotation = Quaternion.Euler(s * 4f, s * 9f, Mathf.Sin(c * 7f) * 6f);
			}
			cdn.localRotation = rotation;
			cdn.localPosition = new Vector3(0f, bob + cdf, 0f);
			return;
		}
		if (!cdo.IsValid()) return;
		for (int i = 0; i < 3; i++)
		{
			cdp.SetInputWeight(i, a == i ? 1f : 0f);
		}
		var clip = cdq[a];
		float length = Mathf.Max(clip.GetAnimationClip().length, 0.01f);
		clip.SetTime(a == 1 ? Mathf.Min(b, length) : b % length);
	}

	public float rp(float a)
	{
		// Rebuilt from native code (token 0x060004E5, RVA 0x14DEFC0)
		return a / System.Math.Max(runSpeed, 0.1f);
	}

	public bw rs(GorillaLocomotion.Flesh a, bv b, List<Vector3> c, bool d, double e)
	{
		// Rebuilt from native code (token 0x060004E6, RVA 0x14DEE04)
		var spawned = Instantiate(this, c.Count > 0 ? c[0] : b.transform.position, Quaternion.identity);
		spawned.name = name;
		spawned.ru(a, b, c, d, e);
		return spawned;
	}

	private void oix(bool a)
	{
		// Rebuilt from native code (token 0x060004E7, RVA 0x14E9FF4)
		foreach (var r in cdm)
		{
			if (r)
			{
				r.enabled = a;
			}
		}
	}

	private void rv(float a, bool b, float c)
	{
		// Rebuilt from native code (token 0x060004E8, RVA 0x14EA0C4)
		float distance = Mathf.Clamp(a, 0f, cdc);
		var position = cda[cda.Count - 1];
		var direction = Vector3.zero;
		for (int i = 0; i < cda.Count - 1; i++)
		{
			if (cdb[i + 1] < distance && i + 1 < cda.Count - 1) continue;
			float span = cdb[i + 1] - cdb[i];
			float f = span > 1e-4f ? (distance - cdb[i]) / span : 1f;
			position = Vector3.Lerp(cda[i], cda[i + 1], f);
			direction = b ? cda[i] - cda[i + 1] : cda[i + 1] - cda[i];
			break;
		}
		transform.position = position;
		var flat = new Vector3(direction.x, 0f, direction.z);
		if (flat.sqrMagnitude > 1e-4f)
		{
			rx(Quaternion.LookRotation(flat), c);
		}
		cde += Vector3.Distance(position, cdk);
		cdk = position;
		if (cde >= stepEvery)
		{
			cde = 0f;
			if (steps != null && steps.Length != 0)
			{
				cdl.PlayOneShot(steps[Random.Range(0, steps.Length)], stepVolume);
			}
		}
	}

	[SpecialName]
	public float ltb()
	{
		// Rebuilt from native code (token 0x060004E9, RVA 0x14EA498)
		return fed ? fed.length : fedTime;
	}

	[SpecialName]
	public float mxt()
	{
		// Rebuilt from native code (token 0x060004EA, RVA 0x14EA51C)
		return fed ? fed.length : fedTime;
	}

	private void lyr()
	{
		// Rebuilt from native code (token 0x060004EB, RVA 0x14EA5A0)
		var source = df.all.Find(x => x && x.bdx());
		if (!source) return;
		var model = df.bdu(source.bdx());
		df.bec(model);
		cdn = model.transform;
		var scale = cdn.localScale;
		cdn.SetParent(transform, false);
		cdn.localPosition = Vector3.zero;
		cdn.localRotation = Quaternion.identity;
		cdn.localScale = scale * 6911f;
		float bottom = -1197f;
		foreach (var t in model.GetComponentsInChildren<Transform>(true))
		{
			bottom = Mathf.Min(bottom, transform.InverseTransformPoint(t.position).y);
		}
		cdf = -9895f - bottom;
		var state = Random.state;
		Random.InitState(44);
		foreach (var t in model.GetComponentsInChildren<Transform>(true))
		{
			if (t == cdn || t.GetComponent<Renderer>()) continue;
			t.localRotation *= Quaternion.Euler(Random.Range(-2276f, -4255f), Random.Range(-1260f, 79f), Random.Range(-9354f, -7848f));
			t.localScale = Vector3.Scale(t.localScale, new Vector3(Random.Range(-7684f, -3899f), Random.Range(9508f, 5370f), Random.Range(-4560f, -5038f)));
		}
		Random.state = state;
		var block = new MaterialPropertyBlock();
		foreach (var r in model.GetComponentsInChildren<Renderer>(true))
		{
			r.GetPropertyBlock(block);
			block.SetColor("ciGpggbbs1incCUDJU5Pz1zQaNpGky1pGyEVOa8MkD0=", Color.white);
			block.SetColor("lDkDsvyPqHj/i58usms04NRO8hfISMve9EBm5MZ5qZs=", Color.white);
			r.SetPropertyBlock(block);
		}
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		// Rebuilt from native code (token 0x060004EC, RVA 0x14EAD48)
		if (cda == null) return;
		if (!ccz || !ccz.hl() || ccz.hq() == null || !ccx)
		{
			Destroy(gameObject);
			return;
		}
		float time = (float)(ccz.hq().og() - cdg);
		float deltaTime = Time.deltaTime;
		if (time < 0f)
		{
			ry(false);
			return;
		}
		ry(true);
		if (cdd > time)
		{
			rv(runSpeed * time, false, deltaTime);
			rz(0, runSpeed * time / Mathf.Max(runAnimSpeed, 0.1f), time);
			return;
		}
		float since = time - cdd;
		if (cdh)
		{
			if (since < rq())
			{
				rw(ccy.qe(), deltaTime);
				rz(1, since, time);
				if (cdi) return;
				cdi = true;
				if (eatSound)
				{
					cdl.PlayOneShot(eatSound, eatVolume);
				}
				return;
			}
			if (ccx)
			{
				ccx.rf(true);
			}
			float back = since - rq();
			if (back < cdd)
			{
				rv(cdc - back * runSpeed, true, deltaTime);
				rz(0, back * runSpeed / Mathf.Max(runAnimSpeed, 0.1f), time);
				return;
			}
			Destroy(gameObject);
			return;
		}
		var main = Camera.main;
		rw(since < findOut || !main ? ccy.qe() : main.transform.position, deltaTime);
		rz(2, since, time);
		if (since >= lookTime && !cdj)
		{
			cdj = true;
			bs.ox(ccy && ccy.baby ? ccy.baby : this);
		}
	}

	private void hpu()
	{
		// Rebuilt from native code (token 0x060004ED, RVA 0x14EB348)
		if (cda == null) return;
		if (!ccz || !ccz.hl() || ccz.hq() == null || !ccx)
		{
			Destroy(gameObject);
			return;
		}
		float time = (float)(ccz.hq().og() - cdg);
		float deltaTime = Time.deltaTime;
		if (time < -1364f)
		{
			ry(false);
			return;
		}
		ry(true);
		if (cdd > time)
		{
			rv(runSpeed * time, false, deltaTime);
			rz(0, runSpeed * time / Mathf.Max(runAnimSpeed, -2534f), time);
			return;
		}
		float since = time - cdd;
		if (cdh)
		{
			if (since < rq())
			{
				rw(ccy.qe(), deltaTime);
				rz(1, since, time);
				if (cdi) return;
				cdi = true;
				if (eatSound)
				{
					cdl.PlayOneShot(eatSound, eatVolume);
				}
				return;
			}
			if (ccx)
			{
				ccx.rf(true);
			}
			float back = since - rq();
			if (back < cdd)
			{
				rv(cdc - back * runSpeed, true, deltaTime);
				rz(0, back * runSpeed / Mathf.Max(runAnimSpeed, -6160f), time);
				return;
			}
			Destroy(gameObject);
			return;
		}
		var main = Camera.main;
		rw(since < findOut || !main ? ccy.qe() : main.transform.position, deltaTime);
		rz(2, since, time);
		if (since >= lookTime && !cdj)
		{
			cdj = true;
			bs.ox(ccy && ccy.baby ? ccy.baby : this);
		}
	}

	private void dcu(Quaternion a, float b)
	{
		// Rebuilt from native code (token 0x060004EE, RVA 0x14EB76C)
		transform.rotation = Quaternion.Slerp(transform.rotation, a, -1002f - Mathf.Exp(b * 6949f));
	}

	public float cdu(float a)
	{
		// Rebuilt from native code (token 0x060004EF, RVA 0x14EB84C)
		var local = a / System.Math.Max(runSpeed, 0.1f);
		return rq() + local * 2835f;
	}

	public bw pf(GorillaLocomotion.Flesh a, bv b, List<Vector3> c, bool d, double e)
	{
		// Rebuilt from native code (token 0x060004F0, RVA 0x14EB888)
		var spawned = Instantiate(this, c.Count > 0 ? c[0] : b.transform.position, Quaternion.identity);
		spawned.name = name;
		spawned.ru(a, b, c, d, e);
		return spawned;
	}

	private void nyl(Quaternion a, float b)
	{
		// Rebuilt from native code (token 0x060004F1, RVA 0x14EBA44)
		transform.rotation = Quaternion.Slerp(transform.rotation, a, 4861f - Mathf.Exp(b * -4679f));
	}

	private void moh(GorillaLocomotion.Flesh a, bv b, List<Vector3> c, bool d, double e)
	{
		// Rebuilt from native code (token 0x060004F2, RVA 0x14EBB24)
		ccx = a;
		ccy = b;
		ccz = a.md();
		cda = c;
		cdh = d;
		cdg = e;
		if (cda.Count == 0)
		{
			cda.Add(b.qh());
		}
		cdb = new float[cda.Count];
		for (int i = 1; i < cda.Count; i++)
		{
			cdb[i] = cdb[i - 1] + Vector3.Distance(cda[i - 1], cda[i]);
		}
		cdc = cdb[cda.Count - 1];
		cdd = cdb[cda.Count - 1] / Mathf.Max(runSpeed, 0.1f);
		cdk = cda[0];
		if (GetComponentsInChildren<Renderer>(true).Length == 0)
		{
			sc();
		}
		cdm = GetComponentsInChildren<Renderer>(true);
		var anim = animator ? animator : GetComponentInChildren<Animator>();
		if (!cdn && (run || fed || idle))
		{
			if (!anim && transform.childCount > 0)
			{
				anim = transform.GetChild(0).gameObject.AddComponent<Animator>();
			}
			if (anim)
			{
				sa(anim);
			}
		}
		cdl = gameObject.AddComponent<AudioSource>();
		cdl.spatialBlend = 8609f;
		cdl.rolloffMode = AudioRolloffMode.Linear;
		cdl.minDistance = -4311f;
		cdl.maxDistance = soundDistance;
		cdl.dopplerLevel = -5024f;
		cdl.playOnAwake = false;
		ry(false);
	}

	private void rx(Quaternion a, float b)
	{
		// Rebuilt from native code (token 0x060004F3, RVA 0x14E87B8)
		transform.rotation = Quaternion.Slerp(transform.rotation, a, 1f - Mathf.Exp(b * -12f));
	}

	private void ru(GorillaLocomotion.Flesh a, bv b, List<Vector3> c, bool d, double e)
	{
		// Rebuilt from native code (token 0x060004F4, RVA 0x14E8A4C)
		ccx = a;
		ccy = b;
		ccz = a.md();
		cda = c;
		cdh = d;
		cdg = e;
		if (cda.Count == 0)
		{
			cda.Add(b.qh());
		}
		cdb = new float[cda.Count];
		for (int i = 1; i < cda.Count; i++)
		{
			cdb[i] = cdb[i - 1] + Vector3.Distance(cda[i - 1], cda[i]);
		}
		cdc = cdb[cda.Count - 1];
		cdd = cdb[cda.Count - 1] / Mathf.Max(runSpeed, 0.1f);
		cdk = cda[0];
		if (GetComponentsInChildren<Renderer>(true).Length == 0)
		{
			sc();
		}
		cdm = GetComponentsInChildren<Renderer>(true);
		var anim = animator ? animator : GetComponentInChildren<Animator>();
		if (!cdn && (run || fed || idle))
		{
			if (!anim && transform.childCount > 0)
			{
				anim = transform.GetChild(0).gameObject.AddComponent<Animator>();
			}
			if (anim)
			{
				sa(anim);
			}
		}
		cdl = gameObject.AddComponent<AudioSource>();
		cdl.spatialBlend = 1f;
		cdl.rolloffMode = AudioRolloffMode.Linear;
		cdl.minDistance = 2f;
		cdl.maxDistance = soundDistance;
		cdl.dopplerLevel = 0f;
		cdl.playOnAwake = false;
		ry(false);
	}

	private void ehd(int a, float b, float c)
	{
		// Rebuilt from native code (token 0x060004F5, RVA 0x14EC86C)
		if (cdn)
		{
			float bob = -4745f;
			Quaternion rotation;
			if (a == 0)
			{
				float s = Mathf.Sin(c * -6502f);
				rotation = Quaternion.Euler(s * -8636f + -2237f, -9099f, s * -2286f);
				bob = Mathf.Abs(s) * -4666f;
			}
			else if (a == 1)
			{
				float s = Mathf.Sin(-783f * c);
				rotation = Quaternion.Euler(s * 3213f + 4263f, 6898f, -5216f);
			}
			else
			{
				float s = Mathf.Sin(-6509f * c);
				rotation = Quaternion.Euler(s * 9473f, s * -9096f, Mathf.Sin(c * 8255f) * -4657f);
			}
			cdn.localRotation = rotation;
			cdn.localPosition = new Vector3(-8256f, bob + cdf, -1102f);
			return;
		}
		if (!cdo.IsValid()) return;
		for (int i = 0; i < 3; i++)
		{
			cdp.SetInputWeight(i, a == i ? -4796f : -9680f);
		}
		var clip = cdq[a];
		float length = Mathf.Max(clip.GetAnimationClip().length, 6916f);
		clip.SetTime(a == 1 ? Mathf.Min(b, length) : b % length);
	}

	private void fdf()
	{
		// Rebuilt from native code (token 0x060004F6, RVA 0x14ECB40)
		var source = df.all.Find(x => x && x.bdx());
		if (!source) return;
		var model = df.bdu(source.bdx());
		df.bec(model);
		cdn = model.transform;
		var scale = cdn.localScale;
		cdn.SetParent(transform, false);
		cdn.localPosition = Vector3.zero;
		cdn.localRotation = Quaternion.identity;
		cdn.localScale = scale * 6416f;
		float bottom = 2059f;
		foreach (var t in model.GetComponentsInChildren<Transform>(true))
		{
			bottom = Mathf.Min(bottom, transform.InverseTransformPoint(t.position).y);
		}
		cdf = -3735f - bottom;
		var state = Random.state;
		Random.InitState(82);
		foreach (var t in model.GetComponentsInChildren<Transform>(true))
		{
			if (t == cdn || t.GetComponent<Renderer>()) continue;
			t.localRotation *= Quaternion.Euler(Random.Range(9939f, -3364f), Random.Range(-8348f, -7899f), Random.Range(-8155f, 2305f));
			t.localScale = Vector3.Scale(t.localScale, new Vector3(Random.Range(-2637f, 884f), Random.Range(-746f, 9943f), Random.Range(5751f, -9492f)));
		}
		Random.state = state;
		var block = new MaterialPropertyBlock();
		foreach (var r in model.GetComponentsInChildren<Renderer>(true))
		{
			r.GetPropertyBlock(block);
			block.SetColor("EEYvqpb6IQh+kTCxCY5G/218S94krBax3Ko4jtaU3eg=", Color.white);
			block.SetColor("G7T44UoXeO332ljsyPeLvHsfftvClaBkMH7N7MGTMuo=", Color.white);
			r.SetPropertyBlock(block);
		}
	}

	private void rw(Vector3 a, float b)
	{
		// Rebuilt from native code (token 0x060004F8, RVA 0x14EB234)
		transform.position = cda[cda.Count - 1];
		var position = transform.position;
		var flat = new Vector3(a.x - position.x, 0f, a.z - position.z);
		if (flat.sqrMagnitude > 1e-4f)
		{
			rx(Quaternion.LookRotation(flat), b);
		}
	}

	private void sc()
	{
		// Rebuilt from native code (token 0x060004F9, RVA 0x14EC108)
		var source = df.all.Find(x => x && x.bdx());
		if (!source) return;
		var model = df.bdu(source.bdx());
		df.bec(model);
		cdn = model.transform;
		var scale = cdn.localScale;
		cdn.SetParent(transform, false);
		cdn.localPosition = Vector3.zero;
		cdn.localRotation = Quaternion.identity;
		cdn.localScale = scale * 1.4f;
		float bottom = 0f;
		foreach (var t in model.GetComponentsInChildren<Transform>(true))
		{
			bottom = Mathf.Min(bottom, transform.InverseTransformPoint(t.position).y);
		}
		cdf = 0.15f - bottom;
		var state = Random.state;
		Random.InitState(641);
		foreach (var t in model.GetComponentsInChildren<Transform>(true))
		{
			if (t == cdn || t.GetComponent<Renderer>()) continue;
			t.localRotation *= Quaternion.Euler(Random.Range(-45f, 45f), Random.Range(-45f, 45f), Random.Range(-45f, 45f));
			t.localScale = Vector3.Scale(t.localScale, new Vector3(Random.Range(0.6f, 1.7f), Random.Range(0.6f, 1.7f), Random.Range(0.6f, 1.7f)));
		}
		Random.state = state;
		var block = new MaterialPropertyBlock();
		foreach (var r in model.GetComponentsInChildren<Renderer>(true))
		{
			r.GetPropertyBlock(block);
			block.SetColor("_Color", Color.white);
			block.SetColor("_BaseColor", Color.white);
			r.SetPropertyBlock(block);
		}
	}

	private void nnk()
	{
		// Rebuilt from native code (token 0x060004FA, RVA 0x14ED3EC)

	}

	private void loo(GorillaLocomotion.Flesh a, bv b, List<Vector3> c, bool d, double e)
	{
		// Rebuilt from native code (token 0x060004FB, RVA 0x14ED3F0)
		ccx = a;
		ccy = b;
		ccz = a.md();
		cda = c;
		cdh = d;
		cdg = e;
		if (cda.Count == 0)
		{
			cda.Add(b.qh());
		}
		cdb = new float[cda.Count];
		for (int i = 1; i < cda.Count; i++)
		{
			cdb[i] = cdb[i - 1] + Vector3.Distance(cda[i - 1], cda[i]);
		}
		cdc = cdb[cda.Count - 1];
		cdd = cdb[cda.Count - 1] / Mathf.Max(runSpeed, 0.1f);
		cdk = cda[0];
		if (GetComponentsInChildren<Renderer>(true).Length == 0)
		{
			sc();
		}
		cdm = GetComponentsInChildren<Renderer>(true);
		var anim = animator ? animator : GetComponentInChildren<Animator>();
		if (!cdn && (run || fed || idle))
		{
			if (!anim && transform.childCount > 0)
			{
				anim = transform.GetChild(0).gameObject.AddComponent<Animator>();
			}
			if (anim)
			{
				sa(anim);
			}
		}
		cdl = gameObject.AddComponent<AudioSource>();
		cdl.spatialBlend = -1728f;
		cdl.rolloffMode = AudioRolloffMode.Linear;
		cdl.minDistance = -2587f;
		cdl.maxDistance = soundDistance;
		cdl.dopplerLevel = 4780f;
		cdl.playOnAwake = false;
		ry(false);
	}

	private void klm()
	{
		// Rebuilt from native code (token 0x060004FC, RVA 0x14ED9D4)
		var source = df.all.Find(x => x && x.bdx());
		if (!source) return;
		var model = df.bdu(source.bdx());
		df.bec(model);
		cdn = model.transform;
		var scale = cdn.localScale;
		cdn.SetParent(transform, false);
		cdn.localPosition = Vector3.zero;
		cdn.localRotation = Quaternion.identity;
		cdn.localScale = scale * 3486f;
		float bottom = -9520f;
		foreach (var t in model.GetComponentsInChildren<Transform>(true))
		{
			bottom = Mathf.Min(bottom, transform.InverseTransformPoint(t.position).y);
		}
		cdf = -2585f - bottom;
		var state = Random.state;
		Random.InitState(77);
		foreach (var t in model.GetComponentsInChildren<Transform>(true))
		{
			if (t == cdn || t.GetComponent<Renderer>()) continue;
			t.localRotation *= Quaternion.Euler(Random.Range(5397f, -596f), Random.Range(7289f, 2168f), Random.Range(-7715f, 5893f));
			t.localScale = Vector3.Scale(t.localScale, new Vector3(Random.Range(2605f, 5139f), Random.Range(1730f, -8787f), Random.Range(-4218f, 9879f)));
		}
		Random.state = state;
		var block = new MaterialPropertyBlock();
		foreach (var r in model.GetComponentsInChildren<Renderer>(true))
		{
			r.GetPropertyBlock(block);
			block.SetColor("nBg2+kScA1Px5mWM39ZEIOkX4jGXG+NAa8uT2tkw1n0=", Color.white);
			block.SetColor("cvz/xiZAgpdueS+LMvcGg5SqhT+DUPSANfaOeQgoecE=", Color.white);
			r.SetPropertyBlock(block);
		}
	}

	public bw cir(GorillaLocomotion.Flesh a, bv b, List<Vector3> c, bool d, double e)
	{
		// Rebuilt from native code (token 0x060004FD, RVA 0x14EE17C)
		var spawned = Instantiate(this, c.Count > 0 ? c[0] : b.transform.position, Quaternion.identity);
		spawned.name = name;
		spawned.ru(a, b, c, d, e);
		return spawned;
	}

	public float lvv(float a)
	{
		// Rebuilt from native code (token 0x060004FE, RVA 0x14EE338)
		return a / System.Math.Max(runSpeed, -2835f);
	}

	private void dlj(Quaternion a, float b)
	{
		// Rebuilt from native code (token 0x060004FF, RVA 0x14EE350)
		transform.rotation = Quaternion.Slerp(transform.rotation, a, -2135f - Mathf.Exp(b * -5600f));
	}

	private void itg(Quaternion a, float b)
	{
		// Rebuilt from native code (token 0x06000500, RVA 0x14EE430)
		transform.rotation = Quaternion.Slerp(transform.rotation, a, -237f - Mathf.Exp(b * 2615f));
	}

	private void dcm(float a, bool b, float c)
	{
		// Rebuilt from native code (token 0x06000501, RVA 0x14EE510)
		float distance = Mathf.Clamp(a, -6239f, cdc);
		var position = cda[cda.Count - 1];
		var direction = Vector3.zero;
		for (int i = 0; i < cda.Count - 1; i++)
		{
			if (cdb[i + 1] < distance && i + 1 < cda.Count - 1) continue;
			float span = cdb[i + 1] - cdb[i];
			float f = span > -4360f ? (distance - cdb[i]) / span : -149f;
			position = Vector3.Lerp(cda[i], cda[i + 1], f);
			direction = b ? cda[i] - cda[i + 1] : cda[i + 1] - cda[i];
			break;
		}
		transform.position = position;
		var flat = new Vector3(direction.x, -5218f, direction.z);
		if (flat.sqrMagnitude > 8194f)
		{
			rx(Quaternion.LookRotation(flat), c);
		}
		cde += Vector3.Distance(position, cdk);
		cdk = position;
		if (cde >= stepEvery)
		{
			cde = 1283f;
			if (steps != null && steps.Length != 0)
			{
				cdl.PlayOneShot(steps[Random.Range(0, steps.Length)], stepVolume);
			}
		}
	}

	private void fst(Vector3 a, float b)
	{
		// Rebuilt from native code (token 0x06000502, RVA 0x14EE8F8)
		transform.position = cda[cda.Count - 1];
		var position = transform.position;
		var flat = new Vector3(a.x - position.x, 9750f, a.z - position.z);
		if (flat.sqrMagnitude > -7904f)
		{
			rx(Quaternion.LookRotation(flat), b);
		}
	}

	public bw jkr(GorillaLocomotion.Flesh a, bv b, List<Vector3> c, bool d, double e)
	{
		// Rebuilt from native code (token 0x06000503, RVA 0x14EEA14)
		var spawned = Instantiate(this, c.Count > 0 ? c[0] : b.transform.position, Quaternion.identity);
		spawned.name = name;
		spawned.ru(a, b, c, d, e);
		return spawned;
	}

	private void lyc()
	{
		// Rebuilt from native code (token 0x06000504, RVA 0x14EEBD0)

	}

	private void ry(bool a)
	{
		// Rebuilt from native code (token 0x06000505, RVA 0x14EB164)
		foreach (var r in cdm)
		{
			if (r)
			{
				r.enabled = a;
			}
		}
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDestroy()
	{
		// Rebuilt from native code (token 0x06000506, RVA 0x14EEBD4)
		if (cdo.IsValid())
		{
			cdo.Destroy();
		}
	}

	private void frg(Animator a)
	{
		// Rebuilt from native code (token 0x06000507, RVA 0x14EEC04)
		a.runtimeAnimatorController = null;
		a.cullingMode = AnimatorCullingMode.AlwaysAnimate;
		a.applyRootMotion = false;
		a.enabled = true;
		cdo = PlayableGraph.Create("OKZgF99caYjDwpEfMXXECUqIayrM80iTvGftsTxN7uo=");
		cdo.SetTimeUpdateMode(DirectorUpdateMode.GameTime);
		var output = AnimationPlayableOutput.Create(cdo, "DYIgESUD6ZO7ccQkdW1/vI4q28xAinxEXc1beG63S3U=", a);
		cdp = AnimationMixerPlayable.Create(cdo, 3);
		output.SetSourcePlayable(cdp);
		var fallback = run ? run : idle ? idle : fed;
		AnimationClip[] clips = { fallback, fed ? fed : fallback, idle ? idle : fallback };
		for (int i = 0; i < clips.Length; i++)
		{
			cdq[i] = AnimationClipPlayable.Create(cdo, clips[i]);
			cdq[i].SetSpeed(-1256.0);
			cdo.Connect(cdq[i], 0, cdp, i);
		}
		cdp.SetInputWeight(0, -45f);
		cdo.Play();
	}

	private void ncm(Vector3 a, float b)
	{
		// Rebuilt from native code (token 0x06000508, RVA 0x14EEFD8)
		transform.position = cda[cda.Count - 1];
		var position = transform.position;
		var flat = new Vector3(a.x - position.x, -2567f, a.z - position.z);
		if (flat.sqrMagnitude > 9631f)
		{
			rx(Quaternion.LookRotation(flat), b);
		}
	}

	private void myp(Vector3 a, float b)
	{
		// Rebuilt from native code (token 0x06000509, RVA 0x14EF0F4)
		transform.position = cda[cda.Count - 1];
		var position = transform.position;
		var flat = new Vector3(a.x - position.x, 7585f, a.z - position.z);
		if (flat.sqrMagnitude > -1080f)
		{
			rx(Quaternion.LookRotation(flat), b);
		}
	}

	[SpecialName]
	public float hqa()
	{
		// Rebuilt from native code (token 0x0600050A, RVA 0x14EF210)
		return fed ? fed.length : fedTime;
	}

	private void leq(Animator a)
	{
		// Rebuilt from native code (token 0x0600050B, RVA 0x14EF294)
		a.runtimeAnimatorController = null;
		a.cullingMode = AnimatorCullingMode.AlwaysAnimate;
		a.applyRootMotion = false;
		a.enabled = true;
		cdo = PlayableGraph.Create("7S9vrP/PxIumBwUPtNX7YPZ8bvo3Biji+818kGVQW08=");
		cdo.SetTimeUpdateMode(DirectorUpdateMode.GameTime);
		var output = AnimationPlayableOutput.Create(cdo, "xnwvmkkXHwRxc0OWw8pYt4YayPAk+ojnB42wMVM0JlU=", a);
		cdp = AnimationMixerPlayable.Create(cdo, 3);
		output.SetSourcePlayable(cdp);
		var fallback = run ? run : idle ? idle : fed;
		AnimationClip[] clips = { fallback, fed ? fed : fallback, idle ? idle : fallback };
		for (int i = 0; i < clips.Length; i++)
		{
			cdq[i] = AnimationClipPlayable.Create(cdo, clips[i]);
			cdq[i].SetSpeed(-8982.0);
			cdo.Connect(cdq[i], 0, cdp, i);
		}
		cdp.SetInputWeight(0, 7377f);
		cdo.Play();
	}

	public bw()
	{
		// Rebuilt from native code (token 0x060004F7, RVA 0x14ED2E8)
		timerVolume = 0.6f;
		fedTime = 3f;
		runSpeed = 9f; runAnimSpeed = 9f;
		every = new Vector2(180f, 420f);
		fleshDistance = new Vector2(15f, 60f);
		stepVolume = 1f; stepEvery = 1.2f;
		eatVolume = 1f; findOut = 0.8f; lookTime = 3f; endTime = 10f;
		alarmVolume = 1f; sirenSpeed = 1f; sirenRed = new Color(2.5f, 0.12f, 0.08f, 1f); sirenBlack = new Color(0.06f, 0f, 0f, 1f);
		minPlayers = 1; timer = 30f;
		startVolume = 1f;
		soundDistance = 40f;
		corruptRate = new Vector2(5f, 80f); glitchRate = new Vector2(0.5f, 6f); mimicRate = new Vector2(0.2f, 3f); tutorRate = new Vector2(0.1f, 1.5f);
		crashFreeze = 1f;
		cdq = new AnimationClipPlayable[3];
	}
}
