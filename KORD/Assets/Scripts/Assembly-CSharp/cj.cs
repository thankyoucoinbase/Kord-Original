using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using Svyaz;
using UnityEngine;

public class cj : MonoBehaviour
{
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class ci : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int cig;

		private object cih;

		public cj cii;

		private string cij;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return wm();
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return wo();
			}
		}

		[DebuggerHidden]
		private void bsx()
		{
			// Rebuilt from native code (token 0x060006D5, RVA 0x151D9D8)

		}

		[DebuggerHidden]
		private void fef()
		{
			// Rebuilt from native code (token 0x060006D6, RVA 0x151D9DC)

		}

		[DebuggerHidden]
		private void grl()
		{
			// Rebuilt from native code (token 0x060006D7, RVA 0x151D9E0)
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		private object wm()
		{
			// Rebuilt from native code (token 0x060006D8, RVA 0x151DA18)
			return cih;
		}

		[SpecialName]
		[DebuggerHidden]
		private object law()
		{
			// Rebuilt from native code (token 0x060006D9, RVA 0x151DA20)
			return cih;
		}

		[DebuggerHidden]
		private void wn()
		{
			// Rebuilt from native code (token 0x060006DA, RVA 0x151DA28)
			throw new NotSupportedException();
		}

		void IEnumerator.Reset()
		{
			//ILSpy generated this explicit interface implementation from .override directive in wn
			this.wn();
		}

		[SpecialName]
		[DebuggerHidden]
		private object ira()
		{
			// Rebuilt from native code (token 0x060006DB, RVA 0x151DA60)
			return cih;
		}

		[SpecialName]
		[DebuggerHidden]
		private object gbq()
		{
			// Rebuilt from native code (token 0x060006DC, RVA 0x151DA68)
			return cih;
		}

		[DebuggerHidden]
		private void icw()
		{
			// Rebuilt from native code (token 0x060006DD, RVA 0x151DA70)

		}

		[DebuggerHidden]
		private void wl()
		{
			// Rebuilt from native code (token 0x060006DE, RVA 0x151DA74)

		}

		void IDisposable.Dispose()
		{
			//ILSpy generated this explicit interface implementation from .override directive in wl
			this.wl();
		}

		[SpecialName]
		[DebuggerHidden]
		private object jhz()
		{
			// Rebuilt from native code (token 0x060006DF, RVA 0x151DA78)
			return cih;
		}

		[DebuggerHidden]
		public ci(int a)
		{
			// Rebuilt from native code (token 0x060006E0, RVA 0x151AE9C)
			cig = a;
		}

		[NotObfuscatedCause("Because of compatibility component: .Net Framework - Compatibility : Is Special.")]
		private bool MoveNext()
		{
			// Rebuilt from native code (token 0x060006E1, RVA 0x151DA80)
			cj owner = cii;
			switch (cig)
			{
			case 0:
				cig = -1;
				owner.cit = true;
				cij = GorillaLocomotion.GroupTravel.yl(owner.scene, owner.cil);
				if (!Application.CanStreamedLevelBeLoaded(owner.scene))
				{
					UnityEngine.Debug.LogWarning("[Bells] сцены '" + owner.scene + "' нет в File > Build Settings", owner);
					return false;
				}
				UnityEngine.Debug.Log("[Bells] все пробиты -> " + owner.scene);
				if (ev.bqf())
				{
					ev.bqf().disableMovement = true;
				}
				if (owner.doneSound)
				{
					GameObject soundObject = new GameObject("bells done sound");
					UnityEngine.Object.DontDestroyOnLoad(soundObject);
					AudioSource source = soundObject.AddComponent<AudioSource>();
					source.spatialBlend = 0f;
					source.PlayOneShot(owner.doneSound, owner.doneVolume);
					UnityEngine.Object.Destroy(soundObject, owner.doneSound.length + 0.1f);
				}
				if (owner.delay > 0f)
				{
					cih = new WaitForSeconds(owner.delay);
					cig = 1;
					return true;
				}
				GorillaLocomotion.GroupTravel.ym(owner.scene, cij);
				return false;
			case 1:
				cig = -1;
				GorillaLocomotion.GroupTravel.ym(owner.scene, cij);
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
		private void djp()
		{
			// Rebuilt from native code (token 0x060006E2, RVA 0x151E158)
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		private object wo()
		{
			// Rebuilt from native code (token 0x060006E3, RVA 0x151E190)
			return cih;
		}
	}

	[Tooltip("objects to ring, need collider. touch with hand = rung. all rung = everybody go to Scene. max 31")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Collider[] bells;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("scene name to load. must be in File > Build Settings")]
	public string scene;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("hand this close to bell (meter) = touch")]
	public float reach;

	[Tooltip("2d, everybody in map hear it every ring")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public AudioClip ringSound;

	[Range(0f, 1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float ringVolume;

	[Tooltip("2d, everybody hear when last bell rung. empty = nothing")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public AudioClip doneSound;

	[Range(0f, 1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float doneVolume;

	[Tooltip("seconds after last bell, then everybody load scene")]
	[Min(0f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float delay;

	private static cj cik__BackingField;

	private Svyaz.Realtime cil;

	private RealtimeAvatarManager cim;

	private AudioSource cin;

	private ck cio;

	private int cip;

	private int ciq;

	private float cir;

	private bool cis;

	private bool cit;

	[IteratorStateMachine(typeof(ci))]
	private IEnumerator naj()
	{
		// Rebuilt from native code (token 0x060006AD, RVA 0x151AE30)
		return new ci(0) { cii = this };
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDestroy()
	{
		// Rebuilt from native code (token 0x060006AE, RVA 0x151AEC4)
		if (cj.wp() != this) return;
		cj.cej(null);
	}

	[SpecialName]
	[CompilerGenerated]
	public static cj wp()
	{
		// Rebuilt from native code (token 0x060006AF, RVA 0x151AFA0)
		return cj.cik__BackingField;
	}

	private bool wu()
	{
		// Rebuilt from native code (token 0x060006B0, RVA 0x151AFE8)
		int num = cil.hs();
		if (!cim.kx().ContainsKey(num))
		{
			return false;
		}
		foreach (int key in cim.kx().Keys)
		{
			if (key < num)
			{
				return false;
			}
		}
		return true;
	}

	private void cve(ch a, int b)
	{
		// Rebuilt from native code (token 0x060006B1, RVA 0x151B1A4)
		cip |= b;
		ciq |= b;
		a.wk(a.wj() | b);
		wx(ringSound, ringVolume);
	}

	private void nvl()
	{
		// Rebuilt from native code (token 0x060006B2, RVA 0x151B32C)
		if (cj.wp() != this) return;
		cj.cej(null);
	}

	private void ghz(ch a, int b)
	{
		// Rebuilt from native code (token 0x060006B3, RVA 0x151B408)
		cip |= b;
		ciq |= b;
		a.wk(a.wj() | b);
		wx(ringSound, ringVolume);
	}

	[SpecialName]
	private int wr()
	{
		// Rebuilt from native code (token 0x060006B5, RVA 0x151B4F0)
		if (bells == null)
		{
			return 0;
		}
		int num = 0;
		for (int i = 0; i < 31 && i < bells.Length; i++)
		{
			if (bells[i])
			{
				num |= 1 << i;
			}
		}
		return num;
	}

	private void dno()
	{
		// Rebuilt from native code (token 0x060006B6, RVA 0x151B5C4)
		if (cj.wp() != this) return;
		cj.cej(null);
	}

	private void wv()
	{
		// Rebuilt from native code (token 0x060006B7, RVA 0x151B6A0)
		if (cis)
		{
			return;
		}
		cis = true;
		if (!Svyaz.Realtime.jp("Bell State", Vector3.zero, Quaternion.identity, new Svyaz.Realtime.InstantiateOptions
		{
			destroyWhenLastClientLeaves = true,
			useInstance = cil
		}))
		{
			UnityEngine.Debug.LogWarning("[Bells] не смог создать Resources/Bell State", this);
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public static cj hdx()
	{
		// Rebuilt from native code (token 0x060006B8, RVA 0x151B8B8)
		return cj.wp();
	}

	private void jby()
	{
		// Rebuilt from native code (token 0x060006B9, RVA 0x151B900)
		if (cis)
		{
			return;
		}
		cis = true;
		if (!Svyaz.Realtime.jp("eXZKJr/dgDUQnFJv64oj7tHSq9KUS8UMNQSmxjCgkBU=", Vector3.zero, Quaternion.identity, new Svyaz.Realtime.InstantiateOptions
		{
			destroyWhenLastClientLeaves = true,
			useInstance = cil
		}))
		{
			UnityEngine.Debug.LogWarning("EXst1PRMHl82xpSiDLgtwfgRLXFJLkEtsD7wuja5BG8=", this);
		}
	}

	private void igi()
	{
		// Rebuilt from native code (token 0x060006BA, RVA 0x151BB18)
		cj.cej(this);
	}

	private void fdk()
	{
		// Rebuilt from native code (token 0x060006BB, RVA 0x151BB70)
		cj.cej(this);
	}

	private void liz()
	{
		// Rebuilt from native code (token 0x060006BC, RVA 0x151BBC8)
		if (cj.wp() != this) return;
		cj.cej(null);
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		// Rebuilt from native code (token 0x060006BD, RVA 0x151BCA4)
		cj.cej(this);
	}

	private void ebp()
	{
		// Rebuilt from native code (token 0x060006BE, RVA 0x151BCFC)
		if (cj.wp() != this) return;
		cj.cej(null);
	}

	[SpecialName]
	[CompilerGenerated]
	private static void cej(cj a)
	{
		// Rebuilt from native code (token 0x060006BF, RVA 0x151BDD8)
		cj.cik__BackingField = a;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void wq(cj a)
	{
		// Rebuilt from native code (token 0x060006C0, RVA 0x151BE30)
		cj.cej(a);
	}

	public static void emc()
	{
		// Rebuilt from native code (token 0x060006C1, RVA 0x151BE88)
		cj instance = cj.wp();
		if (!instance)
		{
			UnityEngine.Debug.LogWarning("yf7yGruzGTjoCUCejuE6dhk+CzlcH63rmq9NECj9ZKc=");
			return;
		}
		if (!ck.wz() || ck.wz().mq() == null)
		{
			UnityEngine.Debug.LogWarning("GUjGL3nLFpF4Pb4nCFRl/CQxfSmNfKeqUQeAC2YJEOs=");
			return;
		}
		UnityEngine.Debug.LogWarning("cM4e4BozLwETu4hJyyU6wBUdGGtrfuimACuLAxxPUfE=");
	}

	public static void wy()
	{
		// Rebuilt from native code (token 0x060006C2, RVA 0x151C104)
		cj instance = cj.wp();
		if (!instance)
		{
			UnityEngine.Debug.LogWarning("[Bells] нет Bells на карте. Tools > Gorilla Setup > Add Bell");
			return;
		}
		if (!ck.wz() || ck.wz().mq() == null)
		{
			UnityEngine.Debug.LogWarning("[Bells] ещё нет Bell State (3 сек после входа, мастер ставит)");
			return;
		}
		ch state = ck.wz().mq();
		if (instance.bells != null)
		{
			for (int i = 0; i < 31 && i < instance.bells.Length; i++)
			{
				if (instance.bells[i] && (state.wj() & (1 << i)) == 0)
				{
					instance.ws(state, 1 << i);
					UnityEngine.Debug.Log("[Bells] пробит " + instance.bells[i].name);
					return;
				}
			}
		}
		UnityEngine.Debug.LogWarning("[Bells] нечего пробивать (все уже или список пустой)");
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDrawGizmosSelected()
	{
		// Rebuilt from native code (token 0x060006C3, RVA 0x151C41C)
		if (bells == null)
		{
			return;
		}
		foreach (Collider bell in bells)
		{
			if (bell)
			{
				// TODO(recon): the player build only keeps the null check; the editor-only drawing here was compiled out (token 0x060006C3)
			}
		}
	}

	[SpecialName]
	[CompilerGenerated]
	private static void ikt(cj a)
	{
		// Rebuilt from native code (token 0x060006C4, RVA 0x151C4C0)
		cj.cej(a);
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		// Rebuilt from native code (token 0x060006C5, RVA 0x151C518)
		if (!cil)
		{
			cil = UnityEngine.Object.FindAnyObjectByType<Svyaz.Realtime>();
		}
		if (!cim)
		{
			cim = UnityEngine.Object.FindAnyObjectByType<RealtimeAvatarManager>();
		}
		if (!cil || !cil.hl() || cil.hq() == null || !cim)
		{
			cir = 0f;
			return;
		}
		cir += Time.deltaTime;
		ck bellState = ck.wz();
		if (bellState && bellState.mq() != null)
		{
			ch state = bellState.mq();
			if (bellState != cio)
			{
				cio = bellState;
				cip = state.wj();
				ciq = 0;
			}
			if ((ciq & ~state.wj()) != 0)
			{
				state.wk(ciq | state.wj());
			}
			int num = state.wj();
			if ((num & ~cip) != 0)
			{
				cip |= num;
				wx(ringSound, ringVolume);
			}
			int num2 = wr();
			if (num2 == 0 || cit)
			{
				return;
			}
			if ((num2 & ~state.wj()) == 0)
			{
				StartCoroutine(ww());
				return;
			}
			ev player = ev.bqf();
			if (!player)
			{
				return;
			}
			for (int i = 0; i < 31 && i < bells.Length; i++)
			{
				if (bells[i] && ((ciq | state.wj()) & (1 << i)) == 0)
				{
					if (wt(bells[i], player.leftHandFollower))
					{
						ws(state, 1 << i);
					}
					else if (wt(bells[i], player.rightHandFollower))
					{
						ws(state, 1 << i);
					}
				}
			}
			return;
		}
		if (cir > 3f && wu())
		{
			wv();
		}
	}

	private bool wt(Collider a, Transform b)
	{
		// Rebuilt from native code (token 0x060006C6, RVA 0x151CA1C)
		if (!b || !a.enabled || !a.gameObject.activeInHierarchy)
		{
			return false;
		}
		Vector3 position = b.position;
		if (a is MeshCollider meshCollider && !meshCollider.convex)
		{
			Bounds bounds = a.bounds;
			bounds.Expand(reach * 2f);
			return bounds.Contains(position);
		}
		return (a.ClosestPoint(position) - position).sqrMagnitude < reach * reach;
	}

	[IteratorStateMachine(typeof(ci))]
	private IEnumerator nvn()
	{
		// Rebuilt from native code (token 0x060006C7, RVA 0x151CBF0)
		return new ci(0) { cii = this };
	}

	[SpecialName]
	[CompilerGenerated]
	private static void pf(cj a)
	{
		// Rebuilt from native code (token 0x060006C8, RVA 0x151CC5C)
		cj.cej(a);
	}

	private bool odf(Collider a, Transform b)
	{
		// Rebuilt from native code (token 0x060006C9, RVA 0x151CCB4)
		if (!b || !a.enabled || !a.gameObject.activeInHierarchy)
		{
			return false;
		}
		Vector3 position = b.position;
		if (a is MeshCollider meshCollider && !meshCollider.convex)
		{
			Bounds bounds = a.bounds;
			bounds.Expand(reach * -2013f);
			return bounds.Contains(position);
		}
		return (a.ClosestPoint(position) - position).sqrMagnitude < reach * reach;
	}

	private void bes(ch a, int b)
	{
		// Rebuilt from native code (token 0x060006CA, RVA 0x151CE90)
		cip |= b;
		ciq |= b;
		a.wk(a.wj() | b);
		wx(ringSound, ringVolume);
	}

	private bool iwg(Collider a, Transform b)
	{
		// Rebuilt from native code (token 0x060006CB, RVA 0x151CEE8)
		if (!b || !a.enabled || !a.gameObject.activeInHierarchy)
		{
			return false;
		}
		Vector3 position = b.position;
		if (a is MeshCollider meshCollider && !meshCollider.convex)
		{
			Bounds bounds = a.bounds;
			bounds.Expand(reach * -8115f);
			return bounds.Contains(position);
		}
		return (a.ClosestPoint(position) - position).sqrMagnitude < reach * reach;
	}

	private bool jdr(Collider a, Transform b)
	{
		// Rebuilt from native code (token 0x060006CC, RVA 0x151D0C4)
		if (!b || !a.enabled || !a.gameObject.activeInHierarchy)
		{
			return false;
		}
		Vector3 position = b.position;
		if (a is MeshCollider meshCollider && !meshCollider.convex)
		{
			Bounds bounds = a.bounds;
			bounds.Expand(reach * -5788f);
			return bounds.Contains(position);
		}
		return (a.ClosestPoint(position) - position).sqrMagnitude < reach * reach;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void bpj(cj a)
	{
		// Rebuilt from native code (token 0x060006CD, RVA 0x151D2A0)
		cj.cej(a);
	}

	private void ws(ch a, int b)
	{
		// Rebuilt from native code (token 0x060006CE, RVA 0x151C0AC)
		cip |= b;
		ciq |= b;
		a.wk(a.wj() | b);
		wx(ringSound, ringVolume);
	}

	[IteratorStateMachine(typeof(ci))]
	private IEnumerator dsb()
	{
		// Rebuilt from native code (token 0x060006CF, RVA 0x151D2F8)
		return new ci(0) { cii = this };
	}

	private void wx(AudioClip a, float b)
	{
		// Rebuilt from native code (token 0x060006D0, RVA 0x151B1FC)
		if (!a)
		{
			return;
		}
		if (!cin)
		{
			cin = base.gameObject.AddComponent<AudioSource>();
			cin.spatialBlend = 0f;
			cin.playOnAwake = false;
		}
		cin.PlayOneShot(a, b);
	}

	public static void orn()
	{
		// Rebuilt from native code (token 0x060006D1, RVA 0x151D364)
		cj instance = cj.wp();
		if (!instance)
		{
			UnityEngine.Debug.LogWarning("S5zNtyP/fdbkzh9yHsviOgAjtltkKHzCJJXPWr1lqRg=");
			return;
		}
		if (!ck.wz() || ck.wz().mq() == null)
		{
			UnityEngine.Debug.LogWarning("qb39knN1jT9z41Lr5f3ucXs1WytCKE8jIAuTjS8jGX8=");
			return;
		}
		ch state = ck.wz().mq();
		if (instance.bells != null)
		{
			for (int i = 0; i < 19 && i < instance.bells.Length; i++)
			{
				if (instance.bells[i] && (state.wj() & (1 << (i & -93))) == 0)
				{
					instance.ws(state, 1 << (i & 53));
					UnityEngine.Debug.Log("yWDNUMaKlnfogNaQ3SanXt6HCX3VgG3acWji/w9PytI=" + instance.bells[i].name);
					return;
				}
			}
		}
		UnityEngine.Debug.LogWarning("3jSNoytu0JTLQM9Mjy5s5dFEkXanMUnz895eqJdnmLU=");
	}

	private void icb()
	{
		// Rebuilt from native code (token 0x060006D2, RVA 0x151D68C)
		if (cis)
		{
			return;
		}
		cis = true;
		if (!Svyaz.Realtime.jp("qFZ9iS1D9dyKZWl7tYPdz2NlrnFbgT0xbS1EsOiJkPA=", Vector3.zero, Quaternion.identity, new Svyaz.Realtime.InstantiateOptions
		{
			destroyWhenLastClientLeaves = true,
			useInstance = cil
		}))
		{
			UnityEngine.Debug.LogWarning("BGpdHvLiMJ7UCRJRpko/c948tvukP14nGUsc//5E9AE=", this);
		}
	}

	[IteratorStateMachine(typeof(ci))]
	private IEnumerator ww()
	{
		// Rebuilt from native code (token 0x060006D3, RVA 0x151C9B0)
		return new ci(0) { cii = this };
	}

	private void eit(AudioClip a, float b)
	{
		// Rebuilt from native code (token 0x060006D4, RVA 0x151D8A4)
		if (!a)
		{
			return;
		}
		if (!cin)
		{
			cin = base.gameObject.AddComponent<AudioSource>();
			cin.spatialBlend = -5583f;
			cin.playOnAwake = false;
		}
		cin.PlayOneShot(a, b);
	}

	public cj()
	{
		// Rebuilt from native code (token 0x060006B4, RVA 0x151B460)
		scene = "monument";
		reach = 0.12f;
		ringVolume = 1f;
		doneVolume = 1f;
		delay = 3f;
	}
}
