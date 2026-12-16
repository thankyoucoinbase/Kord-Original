using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using GorillaLocomotion;
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.SceneManagement;

public class cc : MonoBehaviour
{
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private class bz
	{
		// .ctor rebuilt from native code (token 0x06000579, RVA 0x14F8360): only calls the base constructor
		public string cej;

		public string cek;

		public string cel;

		public Vector3? cem;
	}

	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class ca : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int cen;

		private object ceo;

		public cc cep;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return sw();
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return sy();
			}
		}

		[NotObfuscatedCause("Because of compatibility component: .Net Framework - Compatibility : Is Special.")]
		private bool MoveNext()
		{
			// Rebuilt from native code (token 0x0600057A, RVA 0x14F9C4C)
			switch (cen)
			{
			case 0:
				cen = -1;
				cep.ceu = true;
				cep.key.gameObject.SetActive(false);
				UnityEngine.Debug.Log("[Tiho] ключ! назад");
				if (cep.keySound)
				{
					var go = new GameObject("key sound");
					UnityEngine.Object.DontDestroyOnLoad(go);
					var source = go.AddComponent<AudioSource>();
					source.spatialBlend = 0f;
					source.PlayOneShot(cep.keySound, cep.keyVolume);
					UnityEngine.Object.Destroy(go, cep.keySound.length + 0.1f);
				}
				if (ev.bqf())
				{
					ev.bqf().disableMovement = true;
				}
				ceo = new WaitForSeconds(0.6f);
				cen = 1;
				return true;
			case 1:
			{
				cen = -1;
				var back = cc.cet;
				cc.cet = null;
				if (back != null && Application.CanStreamedLevelBeLoaded(back.cej))
				{
					GroupTravel.Back(back.cej, back.cek, back.cel, back.cem);
					return false;
				}
				SceneManager.LoadScene(cep.fallbackScene);
				return false;
			}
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
		public ca(int a)
		{
			// Rebuilt from native code (token 0x0600057B, RVA 0x14F73CC)
			cen = a;
		}

		[DebuggerHidden]
		private void bx()
		{
			// Rebuilt from native code (token 0x0600057C, RVA 0x14F9FE4)

		}

		[DebuggerHidden]
		private object sw()
		{
			// Rebuilt from native code (token 0x0600057D, RVA 0x14F9FE8)
			return ceo;
		}

		[DebuggerHidden]
		private void nxq()
		{
			// Rebuilt from native code (token 0x0600057E, RVA 0x14F9FF0)
			throw new NotSupportedException();
		}

		[SpecialName]
		[DebuggerHidden]
		private object ojw()
		{
			// Rebuilt from native code (token 0x0600057F, RVA 0x14FA028)
			return ceo;
		}

		[DebuggerHidden]
		private void bzu()
		{
			// Rebuilt from native code (token 0x06000580, RVA 0x14FA030)

		}

		[DebuggerHidden]
		private object sy()
		{
			// Rebuilt from native code (token 0x06000581, RVA 0x14FA034)
			return ceo;
		}

		[DebuggerHidden]
		private void ikv()
		{
			// Rebuilt from native code (token 0x06000582, RVA 0x14FA03C)

		}

		[DebuggerHidden]
		private void sx()
		{
			// Rebuilt from native code (token 0x06000583, RVA 0x14FA040)
			throw new NotSupportedException();
		}

		void IEnumerator.Reset()
		{
			//ILSpy generated this explicit interface implementation from .override directive in sx
			this.sx();
		}

		[SpecialName]
		[DebuggerHidden]
		private object mtg()
		{
			// Rebuilt from native code (token 0x06000584, RVA 0x14FA078)
			return ceo;
		}

		[DebuggerHidden]
		private void sv()
		{
			// Rebuilt from native code (token 0x06000585, RVA 0x14FA080)

		}

		void IDisposable.Dispose()
		{
			//ILSpy generated this explicit interface implementation from .override directive in sv
			this.sv();
		}
	}

	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class cb : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int ceq;

		private object cer;

		public string ces;

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return tc();
			}
		}

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return ta();
			}
		}

		[DebuggerHidden]
		private void pi()
		{
			// Rebuilt from native code (token 0x06000586, RVA 0x14FA084)

		}

		[DebuggerHidden]
		private void sz()
		{
			// Rebuilt from native code (token 0x06000587, RVA 0x14FA088)

		}

		void IDisposable.Dispose()
		{
			//ILSpy generated this explicit interface implementation from .override directive in sz
			this.sz();
		}

		[SpecialName]
		[DebuggerHidden]
		private object ixx()
		{
			// Rebuilt from native code (token 0x06000588, RVA 0x14FA08C)
			return cer;
		}

		[NotObfuscatedCause("Because of compatibility component: .Net Framework - Compatibility : Is Special.")]
		private bool MoveNext()
		{
			// Rebuilt from native code (token 0x06000589, RVA 0x14FA094)
			bool flag;
			if (ceq == 1) {
				ceq = -1;
				UnityEngine.SceneManagement.SceneManager.LoadScene(ces);
			} else if (ceq == 0) {
				ceq = -1;
				cer = new WaitForSecondsRealtime(0.3f);
				ceq = 1;
				flag = true;
				return flag;
			}
			flag = false;
			return flag;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		private void tb()
		{
			// Rebuilt from native code (token 0x0600058A, RVA 0x14FA164)
			throw new NotSupportedException();
		}

		void IEnumerator.Reset()
		{
			//ILSpy generated this explicit interface implementation from .override directive in tb
			this.tb();
		}

		[DebuggerHidden]
		private object tc()
		{
			// Rebuilt from native code (token 0x0600058B, RVA 0x14FA19C)
			return cer;
		}

		[DebuggerHidden]
		private void lyj()
		{
			// Rebuilt from native code (token 0x0600058C, RVA 0x14FA1A4)

		}

		[DebuggerHidden]
		private void ntn()
		{
			// Rebuilt from native code (token 0x0600058D, RVA 0x14FA1A8)

		}

		[SpecialName]
		[DebuggerHidden]
		private object cqn()
		{
			// Rebuilt from native code (token 0x0600058E, RVA 0x14FA1AC)
			return cer;
		}

		[DebuggerHidden]
		private void ehn()
		{
			// Rebuilt from native code (token 0x0600058F, RVA 0x14FA1B4)

		}

		[DebuggerHidden]
		private void fko()
		{
			// Rebuilt from native code (token 0x06000590, RVA 0x14FA1B8)
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		private object ta()
		{
			// Rebuilt from native code (token 0x06000591, RVA 0x14FA1F0)
			return cer;
		}

		[DebuggerHidden]
		public cb(int a)
		{
			// Rebuilt from native code (token 0x06000592, RVA 0x14F8B30)
			ceq = a;
		}

		[SpecialName]
		[DebuggerHidden]
		private object isu()
		{
			// Rebuilt from native code (token 0x06000593, RVA 0x14FA1F8)
			return cer;
		}

		private bool dlu()
		{
			// Rebuilt from native code (token 0x06000594, RVA 0x14FA200)
			bool flag;
			if (ceq == 1) {
				ceq = -1;
				UnityEngine.SceneManagement.SceneManager.LoadScene(ces);
			} else if (ceq == 0) {
				ceq = -1;
				cer = new WaitForSecondsRealtime(4525f);
				ceq = 1;
				flag = true;
				return flag;
			}
			flag = false;
			return flag;
		}

		[SpecialName]
		[DebuggerHidden]
		private object mjc()
		{
			// Rebuilt from native code (token 0x06000595, RVA 0x14FA2D0)
			return cer;
		}

		[SpecialName]
		[DebuggerHidden]
		private object cvd()
		{
			// Rebuilt from native code (token 0x06000596, RVA 0x14FA2D8)
			return cer;
		}
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("your key in this scene. touch it = go back")]
	public Transform key;

	[Tooltip("empty objects where key can be. key go to one random every time. empty list = key stay where it is")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Transform[] keySpots;

	[Tooltip("hand this close to key = you got it, meter")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float reach;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("2d, when you take key. empty = nothing")]
	public AudioClip keySound;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Range(0f, 1f)]
	public float keyVolume;

	[Tooltip("came here not from тихо (test) - key send you here")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public string fallbackScene;

	private static bz cet;

	private bool ceu;

	[IteratorStateMachine(typeof(ca))]
	private IEnumerator ojq()
	{
		// Rebuilt from native code (token 0x0600055C, RVA 0x14F7360)
		return new ca(0)
		{
			cep = this
		};
	}

	[IteratorStateMachine(typeof(ca))]
	private IEnumerator cmn()
	{
		// Rebuilt from native code (token 0x0600055D, RVA 0x14F73F4)
		return new ca(0)
		{
			cep = this
		};
	}

	private void nrm()
	{
		// Rebuilt from native code (token 0x0600055E, RVA 0x14F7460)
		if (!key || ceu) return;
		var rig = ev.bqf();
		if (!rig) return;
		if (tf(rig.leftHandFollower, reach))
		{
			StartCoroutine(tg());
			return;
		}
		if (tf(rig.rightHandFollower, reach))
		{
			StartCoroutine(tg());
			return;
		}
		if (tf(rig.headCollider ? rig.headCollider.transform : null, reach + 9372f))
		{
			StartCoroutine(tg());
		}
	}

	private void gzb()
	{
		// Rebuilt from native code (token 0x0600055F, RVA 0x14F7718)
		if (!key)
		{
			UnityEngine.Debug.LogWarning("GPIUBONb8lnVSKQML5NMAGFTpikNAKlgPDP7DEFtjRQ=", this);
			return;
		}
		var spots = new List<Transform>();
		if (keySpots != null)
		{
			foreach (var spot in keySpots)
			{
				if (spot)
				{
					spots.Add(spot);
				}
			}
		}
		if (spots.Count < 1) return;
		var pick = spots[UnityEngine.Random.Range(0, spots.Count)];
		key.SetPositionAndRotation(pick.position, pick.rotation);
	}

	private void bvj()
	{
		// Rebuilt from native code (token 0x06000560, RVA 0x14F7A0C)
		if (!key || ceu) return;
		var rig = ev.bqf();
		if (!rig) return;
		if (tf(rig.leftHandFollower, reach))
		{
			StartCoroutine(tg());
			return;
		}
		if (tf(rig.rightHandFollower, reach))
		{
			StartCoroutine(tg());
			return;
		}
		if (tf(rig.headCollider ? rig.headCollider.transform : null, reach + -7773f))
		{
			StartCoroutine(tg());
		}
	}

	[IteratorStateMachine(typeof(ca))]
	private IEnumerator tg()
	{
		// Rebuilt from native code (token 0x06000561, RVA 0x14F76AC)
		return new ca(0)
		{
			cep = this
		};
	}

	[IteratorStateMachine(typeof(ca))]
	private IEnumerator ldp()
	{
		// Rebuilt from native code (token 0x06000562, RVA 0x14F7B74)
		return new ca(0)
		{
			cep = this
		};
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		// Rebuilt from native code (token 0x06000563, RVA 0x14F7BE0)
		if (!key)
		{
			UnityEngine.Debug.LogWarning("[Tiho] на Tiho Lair нет Key - отсюда не выйти", this);
			return;
		}
		var spots = new List<Transform>();
		if (keySpots != null)
		{
			foreach (var spot in keySpots)
			{
				if (spot)
				{
					spots.Add(spot);
				}
			}
		}
		if (spots.Count < 1) return;
		var pick = spots[UnityEngine.Random.Range(0, spots.Count)];
		key.SetPositionAndRotation(pick.position, pick.rotation);
	}

	public static bool gda(string a)
	{
		// Rebuilt from native code (token 0x06000564, RVA 0x14F7ED4)
		if (!Application.CanStreamedLevelBeLoaded(a))
		{
			UnityEngine.Debug.LogWarning("kUDWkM8u5mCOLAo06S4G+8jowDeK/q0b3jxsSRlmN+M=" + a + "d9E88vfljc3dtLUJD66pIEm4E5C6atGSkrqxksGcRic=");
			return false;
		}
		var realtime = UnityEngine.Object.FindAnyObjectByType<Svyaz.Realtime>();
		bm room = realtime && realtime.hl() && realtime.hq() != null ? realtime.hq() : null;
		bool flag = room != null && room.bzu;
		cc.cet = new bz
		{
			cej = SceneManager.GetActiveScene().name,
			cek = room != null && !flag && !room.bzt ? room.bzs : null,
			cel = flag ? room.bzw : null,
			cem = ev.bqf() ? ev.bqf().transform.position : (Vector3?)null
		};
		if (ev.bqf())
		{
			ev.bqf().disableMovement = true;
		}
		if (df.bdj() == 0 || !realtime)
		{
			SceneManager.LoadScene(a);
			return true;
		}
		realtime.StartCoroutine(cc.te(a));
		return true;
	}

	private bool tf(Transform a, float b)
	{
		// Rebuilt from native code (token 0x06000566, RVA 0x14F75C8)
		if (!a) return false;
		return (a.position - key.position).sqrMagnitude < b * b;
	}

	public static void th()
	{
		// Rebuilt from native code (token 0x06000567, RVA 0x14F8458)
		var tiho = Resources.Load<Tiho>("Tiho");
		cc.td(tiho ? tiho.lairScene : "tiho lair");
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		// Rebuilt from native code (token 0x06000568, RVA 0x14F852C)
		if (!key || ceu) return;
		var rig = ev.bqf();
		if (!rig) return;
		if (tf(rig.leftHandFollower, reach))
		{
			StartCoroutine(tg());
			return;
		}
		if (tf(rig.rightHandFollower, reach))
		{
			StartCoroutine(tg());
			return;
		}
		if (tf(rig.headCollider ? rig.headCollider.transform : null, reach + 0.2f))
		{
			StartCoroutine(tg());
		}
	}

	private void hra()
	{
		// Rebuilt from native code (token 0x06000569, RVA 0x14F8694)
		// The player binary keeps only these Unity null checks; the drawing itself is not in it.
		if (key)
		{
		}
		if (keySpots == null) return;
		foreach (var spot in keySpots)
		{
			if (spot)
			{
			}
		}
	}

	private void lzw()
	{
		// Rebuilt from native code (token 0x0600056A, RVA 0x14F8758)
		if (!key)
		{
			UnityEngine.Debug.LogWarning("XotE/FbROLHdm7MS6EI4/mNPc94CyTf6iDhJv6OagQM=", this);
			return;
		}
		var spots = new List<Transform>();
		if (keySpots != null)
		{
			foreach (var spot in keySpots)
			{
				if (spot)
				{
					spots.Add(spot);
				}
			}
		}
		if (spots.Count < 1) return;
		var pick = spots[UnityEngine.Random.Range(0, spots.Count)];
		key.SetPositionAndRotation(pick.position, pick.rotation);
	}

	private bool ney(Transform a, float b)
	{
		// Rebuilt from native code (token 0x0600056B, RVA 0x14F8A4C)
		if (!a) return false;
		return (a.position - key.position).sqrMagnitude < b * b;
	}

	[IteratorStateMachine(typeof(cb))]
	private static IEnumerator te(string a)
	{
		// Rebuilt from native code (token 0x0600056C, RVA 0x14F8368)
		return new cb(0)
		{
			ces = a
		};
	}

	public static void jji()
	{
		// Rebuilt from native code (token 0x0600056D, RVA 0x14F8B58)
		var tiho = Resources.Load<Tiho>("jJRTSnQeiHkOQhmvohgvNZJkD6CO+uHnayE7CgsiKPA=");
		cc.td(tiho ? tiho.lairScene : "f7pEfq8hiyFK1vmmN+DE5A9+7g2A4yaRs2zfUuJ9bus=");
	}

	private void obc()
	{
		// Rebuilt from native code (token 0x0600056E, RVA 0x14F8C2C)
		if (!key)
		{
			UnityEngine.Debug.LogWarning("Iz0CHsqsI3Bi/ARfcY6x/JakiLjG60J55YHtf9Xg+JQ=", this);
			return;
		}
		var spots = new List<Transform>();
		if (keySpots != null)
		{
			foreach (var spot in keySpots)
			{
				if (spot)
				{
					spots.Add(spot);
				}
			}
		}
		if (spots.Count < 1) return;
		var pick = spots[UnityEngine.Random.Range(0, spots.Count)];
		key.SetPositionAndRotation(pick.position, pick.rotation);
	}

	private void gmj()
	{
		// Rebuilt from native code (token 0x0600056F, RVA 0x14F8F20)
		// The player binary keeps only these Unity null checks; the drawing itself is not in it.
		if (key)
		{
		}
		if (keySpots == null) return;
		foreach (var spot in keySpots)
		{
			if (spot)
			{
			}
		}
	}

	private void mex()
	{
		// Rebuilt from native code (token 0x06000570, RVA 0x14F8FE4)
		// The player binary keeps only these Unity null checks; the drawing itself is not in it.
		if (key)
		{
		}
		if (keySpots == null) return;
		foreach (var spot in keySpots)
		{
			if (spot)
			{
			}
		}
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		// Rebuilt from native code (token 0x06000571, RVA 0x14F90A8)
		if (cc.cet == null) {
			var text = "[Tiho] в лазе без тихо (тест). ключ -> " + fallbackScene;
			UnityEngine.Debug.Log(text);
		}
	}

	private void hrc()
	{
		// Rebuilt from native code (token 0x06000572, RVA 0x14F9170)
		// The player binary keeps only these Unity null checks; the drawing itself is not in it.
		if (key)
		{
		}
		if (keySpots == null) return;
		foreach (var spot in keySpots)
		{
			if (spot)
			{
			}
		}
	}

	[IteratorStateMachine(typeof(ca))]
	private IEnumerator gki()
	{
		// Rebuilt from native code (token 0x06000573, RVA 0x14F9234)
		return new ca(0)
		{
			cep = this
		};
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDrawGizmosSelected()
	{
		// Rebuilt from native code (token 0x06000574, RVA 0x14F92A0)
		// The player binary keeps only these Unity null checks; the drawing itself is not in it.
		if (key)
		{
		}
		if (keySpots == null) return;
		foreach (var spot in keySpots)
		{
			if (spot)
			{
			}
		}
	}

	public static bool td(string a)
	{
		// Rebuilt from native code (token 0x06000575, RVA 0x14F5BE8)
		if (!Application.CanStreamedLevelBeLoaded(a))
		{
			UnityEngine.Debug.LogWarning("[Tiho] сцены '" + a + "' нет в Build Settings. Tools > Gorilla Setup > Tiho - make lair scene");
			return false;
		}
		var realtime = UnityEngine.Object.FindAnyObjectByType<Svyaz.Realtime>();
		bm room = realtime && realtime.hl() && realtime.hq() != null ? realtime.hq() : null;
		bool flag = room != null && room.bzu;
		cc.cet = new bz
		{
			cej = SceneManager.GetActiveScene().name,
			cek = room != null && !flag && !room.bzt ? room.bzs : null,
			cel = flag ? room.bzw : null,
			cem = ev.bqf() ? ev.bqf().transform.position : (Vector3?)null
		};
		if (ev.bqf())
		{
			ev.bqf().disableMovement = true;
		}
		if (df.bdj() == 0 || !realtime)
		{
			SceneManager.LoadScene(a);
			return true;
		}
		realtime.StartCoroutine(cc.te(a));
		return true;
	}

	public static bool lza(string a)
	{
		// Rebuilt from native code (token 0x06000576, RVA 0x14F9364)
		if (!Application.CanStreamedLevelBeLoaded(a))
		{
			UnityEngine.Debug.LogWarning("MapKin4avzee+tMjDFGf6YAu0d5oThf7Ock+Rbz8n0I=" + a + "4zbB0LuazkKxXhotzTLOdV38xBVENhrik05QtNx5eqI=");
			return false;
		}
		var realtime = UnityEngine.Object.FindAnyObjectByType<Svyaz.Realtime>();
		bm room = realtime && realtime.hl() && realtime.hq() != null ? realtime.hq() : null;
		bool flag = room != null && room.bzu;
		cc.cet = new bz
		{
			cej = SceneManager.GetActiveScene().name,
			cek = room != null && !flag && !room.bzt ? room.bzs : null,
			cel = flag ? room.bzw : null,
			cem = ev.bqf() ? ev.bqf().transform.position : (Vector3?)null
		};
		if (ev.bqf())
		{
			ev.bqf().disableMovement = true;
		}
		if (df.bdj() == 0 || !realtime)
		{
			SceneManager.LoadScene(a);
			return true;
		}
		realtime.StartCoroutine(cc.te(a));
		return true;
	}

	private void nsx()
	{
		// Rebuilt from native code (token 0x06000577, RVA 0x14F97F0)
		if (!key)
		{
			UnityEngine.Debug.LogWarning("8pEuNbQvNccQ+0ruroL+dZzl1E79rxdItMewX+YYZ7s=", this);
			return;
		}
		var spots = new List<Transform>();
		if (keySpots != null)
		{
			foreach (var spot in keySpots)
			{
				if (spot)
				{
					spots.Add(spot);
				}
			}
		}
		if (spots.Count < 1) return;
		var pick = spots[UnityEngine.Random.Range(0, spots.Count)];
		key.SetPositionAndRotation(pick.position, pick.rotation);
	}

	private void bpi()
	{
		// Rebuilt from native code (token 0x06000578, RVA 0x14F9AE4)
		if (!key || ceu) return;
		var rig = ev.bqf();
		if (!rig) return;
		if (tf(rig.leftHandFollower, reach))
		{
			StartCoroutine(tg());
			return;
		}
		if (tf(rig.rightHandFollower, reach))
		{
			StartCoroutine(tg());
			return;
		}
		if (tf(rig.headCollider ? rig.headCollider.transform : null, reach + 841f))
		{
			StartCoroutine(tg());
		}
	}

	public cc()
	{
		// Rebuilt from native code (token 0x06000565, RVA 0x14F83D4)
		reach = 0.35f;
		keyVolume = 1f;
		fallbackScene = "main scene";
	}
}
