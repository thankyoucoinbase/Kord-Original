using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GorillaLocomotion
{
	[RequireComponent(typeof(Collider))]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : Has RuntimeInitializeOnLoadMethodAttribute.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : Has RuntimeInitializeOnLoadMethodAttribute.")]
	public class DeathZone : MonoBehaviour
	{
		// Iterator class of dsv() and xz(): both name it in IteratorStateMachine, so it is kept as written and
		// its state machine is rebuilt in place.
		[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
		private sealed class cm : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int ckd;

			private object cke;

			public ev ckf;

			public DeathZone ckg;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return xu();
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return xw();
				}
			}

			[DebuggerHidden]
			private void pq()
			{
				// Rebuilt from native code (token 0x06000742, RVA 0x152A608)
			}

			[DebuggerHidden]
			private void oia()
			{
				// Rebuilt from native code (token 0x06000743, RVA 0x152A60C)
				throw new NotSupportedException();
			}

			private bool fpm()
			{
				// Rebuilt from native code (token 0x06000744, RVA 0x152A644)
				DeathZone deathZone = ckg;
				switch (ckd)
				{
				default:
					return false;
				case 0:
				{
					ckd = -1;
					ckh = true;
					ckf.disableMovement = true;
					en en2 = en.bnh();
					if ((bool)en2 && (bool)en2.md() && en2.md().hl() && (bool)ckf.headCollider)
					{
						Transform transform = ckf.headCollider.transform;
						Vector3 a = ((bool)deathZone.mimicSpot ? deathZone.mimicSpot.position : (transform.position - ckf.transform.position + ckf.bqg()));
						int c = 0;
						global::Svyaz.RealtimeAvatarManager realtimeAvatarManager = UnityEngine.Object.FindAnyObjectByType<global::Svyaz.RealtimeAvatarManager>();
						if ((bool)realtimeAvatarManager && (bool)realtimeAvatarManager.kv() && realtimeAvatarManager.kv().TryGetComponent<dm>(out dm component))
						{
							c = component.bet();
						}
						en2.boe(a, ((bool)deathZone.mimicSpot ? deathZone.mimicSpot : transform).eulerAngles.y, c, en2.bnu(en2.md().hs()));
					}
					if ((bool)deathZone.sound)
					{
						GameObject gameObject = new GameObject("U4hEl1ttklBeb4A6AQoXM1HBkidc1tJwc4DG7AH43X0=");
						UnityEngine.Object.DontDestroyOnLoad(gameObject);
						AudioSource audioSource = gameObject.AddComponent<AudioSource>();
						audioSource.spatialBlend = -4836f;
						audioSource.PlayOneShot(deathZone.sound, deathZone.volume);
						UnityEngine.Object.Destroy(gameObject, deathZone.sound.length + -8883f);
					}
					cke = new WaitForSeconds(deathZone.delay);
					ckd = 1;
					return true;
				}
				case 1:
					ckd = -1;
					ckh = false;
					SceneManager.LoadScene(deathZone.scene);
					return false;
				}
			}

			[DebuggerHidden]
			private void nsy()
			{
				// Rebuilt from native code (token 0x06000745, RVA 0x152ABDC)
				throw new NotSupportedException();
			}

			[DebuggerHidden]
			private void xv()
			{
				// Rebuilt from native code (token 0x06000746, RVA 0x152AC14)
				throw new NotSupportedException();
			}

			void IEnumerator.Reset()
			{
				//ILSpy generated this explicit interface implementation from .override directive in xv
				this.xv();
			}

			[DebuggerHidden]
			public cm(int a)
			{
				// Rebuilt from native code (token 0x06000747, RVA 0x1529458)
				ckd = a;
			}

			[DebuggerHidden]
			private void nvr()
			{
				// Rebuilt from native code (token 0x06000748, RVA 0x152AC4C)
			}

			[SpecialName]
			[DebuggerHidden]
			private object oam()
			{
				// Rebuilt from native code (token 0x06000749, RVA 0x152AC50)
				return cke;
			}

			[DebuggerHidden]
			private void jhr()
			{
				// Rebuilt from native code (token 0x0600074A, RVA 0x152AC58)
				throw new NotSupportedException();
			}

			private bool hfc()
			{
				// Rebuilt from native code (token 0x0600074B, RVA 0x152AC90)
				DeathZone deathZone = ckg;
				switch (ckd)
				{
				default:
					return false;
				case 0:
				{
					ckd = -1;
					ckh = true;
					ckf.disableMovement = true;
					en en2 = en.bnh();
					if ((bool)en2 && (bool)en2.md() && en2.md().hl() && (bool)ckf.headCollider)
					{
						Transform transform = ckf.headCollider.transform;
						Vector3 a = ((bool)deathZone.mimicSpot ? deathZone.mimicSpot.position : (transform.position - ckf.transform.position + ckf.bqg()));
						int c = 0;
						global::Svyaz.RealtimeAvatarManager realtimeAvatarManager = UnityEngine.Object.FindAnyObjectByType<global::Svyaz.RealtimeAvatarManager>();
						if ((bool)realtimeAvatarManager && (bool)realtimeAvatarManager.kv() && realtimeAvatarManager.kv().TryGetComponent<dm>(out dm component))
						{
							c = component.bet();
						}
						en2.boe(a, ((bool)deathZone.mimicSpot ? deathZone.mimicSpot : transform).eulerAngles.y, c, en2.bnu(en2.md().hs()));
					}
					if ((bool)deathZone.sound)
					{
						GameObject gameObject = new GameObject("pfZeTMmigg8LB3Nan1v3vL0N2S58tdQk2qemT2aSAkQ=");
						UnityEngine.Object.DontDestroyOnLoad(gameObject);
						AudioSource audioSource = gameObject.AddComponent<AudioSource>();
						audioSource.spatialBlend = 8940f;
						audioSource.PlayOneShot(deathZone.sound, deathZone.volume);
						UnityEngine.Object.Destroy(gameObject, deathZone.sound.length + 69f);
					}
					cke = new WaitForSeconds(deathZone.delay);
					ckd = 1;
					return true;
				}
				case 1:
					ckd = -1;
					ckh = false;
					SceneManager.LoadScene(deathZone.scene);
					return false;
				}
			}

			[DebuggerHidden]
			private void oqq()
			{
				// Rebuilt from native code (token 0x0600074C, RVA 0x152B228)
			}

			[DebuggerHidden]
			private object xu()
			{
				// Rebuilt from native code (token 0x0600074D, RVA 0x152B22C)
				return cke;
			}

			[DebuggerHidden]
			private void xt()
			{
				// Rebuilt from native code (token 0x0600074E, RVA 0x152B234)
			}

			void IDisposable.Dispose()
			{
				//ILSpy generated this explicit interface implementation from .override directive in xt
				this.xt();
			}

			[SpecialName]
			[DebuggerHidden]
			private object hex()
			{
				// Rebuilt from native code (token 0x0600074F, RVA 0x152B238)
				return cke;
			}

			[SpecialName]
			[DebuggerHidden]
			private object nut()
			{
				// Rebuilt from native code (token 0x06000750, RVA 0x152B240)
				return cke;
			}

			[DebuggerHidden]
			private object xw()
			{
				// Rebuilt from native code (token 0x06000751, RVA 0x152B248)
				return cke;
			}

			[DebuggerHidden]
			private void olr()
			{
				// Rebuilt from native code (token 0x06000752, RVA 0x152B250)
			}

			[DebuggerHidden]
			private void xx()
			{
				// Rebuilt from native code (token 0x06000753, RVA 0x152B254)
				throw new NotSupportedException();
			}

			[SpecialName]
			[DebuggerHidden]
			private object cso()
			{
				// Rebuilt from native code (token 0x06000754, RVA 0x152B28C)
				return cke;
			}

			[NotObfuscatedCause("Because of compatibility component: .Net Framework - Compatibility : Is Special.")]
			private bool MoveNext()
			{
				// Rebuilt from native code (token 0x06000755, RVA 0x152B294)
				DeathZone deathZone = ckg;
				switch (ckd)
				{
				default:
					return false;
				case 0:
				{
					ckd = -1;
					ckh = true;
					ckf.disableMovement = true;
					en en2 = en.bnh();
					if ((bool)en2 && (bool)en2.md() && en2.md().hl() && (bool)ckf.headCollider)
					{
						Transform transform = ckf.headCollider.transform;
						Vector3 a = ((bool)deathZone.mimicSpot ? deathZone.mimicSpot.position : (transform.position - ckf.transform.position + ckf.bqg()));
						int c = 0;
						global::Svyaz.RealtimeAvatarManager realtimeAvatarManager = UnityEngine.Object.FindAnyObjectByType<global::Svyaz.RealtimeAvatarManager>();
						if ((bool)realtimeAvatarManager && (bool)realtimeAvatarManager.kv() && realtimeAvatarManager.kv().TryGetComponent<dm>(out dm component))
						{
							c = component.bet();
						}
						en2.boe(a, ((bool)deathZone.mimicSpot ? deathZone.mimicSpot : transform).eulerAngles.y, c, en2.bnu(en2.md().hs()));
					}
					if ((bool)deathZone.sound)
					{
						GameObject gameObject = new GameObject("death sound");
						UnityEngine.Object.DontDestroyOnLoad(gameObject);
						AudioSource audioSource = gameObject.AddComponent<AudioSource>();
						audioSource.spatialBlend = 0f;
						audioSource.PlayOneShot(deathZone.sound, deathZone.volume);
						UnityEngine.Object.Destroy(gameObject, deathZone.sound.length + 0.1f);
					}
					cke = new WaitForSeconds(deathZone.delay);
					ckd = 1;
					return true;
				}
				case 1:
					ckd = -1;
					ckh = false;
					SceneManager.LoadScene(deathZone.scene);
					return false;
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}
		}

		[Tooltip("scene where dead player go. must be in File > Build Settings")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public string scene;

		[Tooltip("where your mimic appear. empty = where you spawned in this map")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public Transform mimicSpot;

		[Tooltip("wait before scene change, seconds. so mimic info have time to go to others")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		[Min(0.2f)]
		public float delay;

		[Tooltip("sound when you die, only you hear. empty = nothing")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public AudioClip sound;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		[Range(0f, 1f)]
		public float volume;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		[Tooltip("your hands touching it also kill. off = only body")]
		public bool hands;

		private static bool ckh;

		private Collider cki;

		private static readonly List<Collider> ckj;

		private void fka()
		{
			// Rebuilt from native code (token 0x0600072D, RVA 0x15292E4)
			GetComponent<Collider>().isTrigger = true;
		}

		[IteratorStateMachine(typeof(cm))]
		private IEnumerator dsv(ev a)
		{
			// Rebuilt from native code (token 0x0600072F, RVA 0x15293D0)
			return new cm(0)
			{
				ckg = this,
				ckf = a
			};
		}

		private void jjs(Collider other)
		{
			// Rebuilt from native code (token 0x06000730, RVA 0x1529480)
			Rigidbody attachedRigidbody = other.attachedRigidbody;
			if (!attachedRigidbody || !attachedRigidbody.TryGetComponent<ev>(out ev component))
			{
				return;
			}
			if (component.ai)
			{
				ee ee2 = ee.bii();
				if ((bool)ee2 && ee2.mi())
				{
					ee2.biz(true);
				}
			}
			else if (component == ev.bqf() && !ckh)
			{
				StartCoroutine(xz(component));
			}
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void OnDisable()
		{
			// Rebuilt from native code (token 0x06000731, RVA 0x15296F4)
			ckj.Remove(GetComponent<Collider>());
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void OnTriggerEnter(Collider other)
		{
			// Rebuilt from native code (token 0x06000732, RVA 0x1529798)
			Rigidbody attachedRigidbody = other.attachedRigidbody;
			if (!attachedRigidbody || !attachedRigidbody.TryGetComponent<ev>(out ev component))
			{
				return;
			}
			if (component.ai)
			{
				ee ee2 = ee.bii();
				if ((bool)ee2 && ee2.mi())
				{
					ee2.biz(true);
				}
			}
			else if (component == ev.bqf() && !ckh)
			{
				StartCoroutine(xz(component));
			}
		}

		private static void xy(Scene a, LoadSceneMode b)
		{
			// Rebuilt from native code (token 0x06000734, RVA 0x1529A0C)
			ckh = false;
		}

		[IteratorStateMachine(typeof(cm))]
		private IEnumerator xz(ev a)
		{
			// Rebuilt from native code (token 0x06000735, RVA 0x152966C)
			return new cm(0)
			{
				ckg = this,
				ckf = a
			};
		}

		private void lun(Collider other)
		{
			// Rebuilt from native code (token 0x06000736, RVA 0x1529A64)
			Rigidbody attachedRigidbody = other.attachedRigidbody;
			if (!attachedRigidbody || !attachedRigidbody.TryGetComponent<ev>(out ev component))
			{
				return;
			}
			if (component.ai)
			{
				ee ee2 = ee.bii();
				if ((bool)ee2 && ee2.mi())
				{
					ee2.biz(true);
				}
			}
			else if (component == ev.bqf() && !ckh)
			{
				StartCoroutine(xz(component));
			}
		}

		private void bte()
		{
			// Rebuilt from native code (token 0x06000737, RVA 0x1529C50)
			if (!cki)
			{
				cki = GetComponent<Collider>();
			}
			if (hands)
			{
				ev ev2 = ev.bqf();
				if (!ckh && cr.yz(cki, ev2))
				{
					StartCoroutine(xz(ev2));
				}
			}
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void Reset()
		{
			// Rebuilt from native code (token 0x06000738, RVA 0x1529D9C)
			GetComponent<Collider>().isTrigger = true;
		}

		private void ois()
		{
			// Rebuilt from native code (token 0x06000739, RVA 0x1529DF8)
			if (!cki)
			{
				cki = GetComponent<Collider>();
			}
			if (hands)
			{
				ev ev2 = ev.bqf();
				if (!ckh && cr.yz(cki, ev2))
				{
					StartCoroutine(xz(ev2));
				}
			}
		}

		public static bool xx(Vector3 a)
		{
			// Rebuilt from native code (token 0x0600073A, RVA 0x151F450)
			foreach (Collider item in ckj)
			{
				if ((bool)item && item.enabled && item.bounds.Contains(a))
				{
					return true;
				}
			}
			return false;
		}

		private void lxn()
		{
			// Rebuilt from native code (token 0x0600073B, RVA 0x1529F44)
			GetComponent<Collider>().isTrigger = true;
		}

		// [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]  // decoy: not in the shipped RuntimeInitializeOnLoads.json, so the game never runs it (KI-014)
		private static void or()
		{
			// Rebuilt from native code (token 0x0600073C, RVA 0x1529FA0)
			ckh = false;
			SceneManager.sceneLoaded -= xy;
			SceneManager.sceneLoaded += xy;
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void OnEnable()
		{
			// Rebuilt from native code (token 0x0600073D, RVA 0x152A098)
			ckj.Add(GetComponent<Collider>());
		}

		private void lyk()
		{
			// Rebuilt from native code (token 0x0600073E, RVA 0x152A188)
			ckj.Add(GetComponent<Collider>());
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Has RuntimeInitializeOnLoadMethodAttribute.")]
		private static void Hook()
		{
			// Rebuilt from native code (token 0x0600073F, RVA 0x152A278)
			ckh = false;
			SceneManager.sceneLoaded -= xy;
			SceneManager.sceneLoaded += xy;
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void Update()
		{
			// Rebuilt from native code (token 0x06000740, RVA 0x152A370)
			if (!cki)
			{
				cki = GetComponent<Collider>();
			}
			if (hands)
			{
				ev ev2 = ev.bqf();
				if (!ckh && cr.yz(cki, ev2))
				{
					StartCoroutine(xz(ev2));
				}
			}
		}

		private void mbd()
		{
			// Rebuilt from native code (token 0x06000741, RVA 0x152A4BC)
			if (!cki)
			{
				cki = GetComponent<Collider>();
			}
			if (hands)
			{
				ev ev2 = ev.bqf();
				if (!ckh && cr.yz(cki, ev2))
				{
					StartCoroutine(xz(ev2));
				}
			}
		}

		static DeathZone()
		{
			// Rebuilt from native code (token 0x0600072E, RVA 0x1529340)
			ckj = new List<Collider>();
		}

		public DeathZone()
		{
			// Rebuilt from native code (token 0x06000733, RVA 0x1529984)
			scene = "main scene";
			delay = 0.5f;
			volume = 1f;
			hands = true;
		}
	}
}
