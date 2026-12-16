using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.SceneManagement;
using Debug = UnityEngine.Debug;

namespace GorillaLocomotion
{
	[RequireComponent(typeof(Collider))]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : Has RuntimeInitializeOnLoadMethodAttribute.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : Has RuntimeInitializeOnLoadMethodAttribute.")]
	public class SceneTeleporter : MonoBehaviour
	{
		[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
		private sealed class cp : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int cla;

			private object clb;

			public ev clc;

			public SceneTeleporter cld;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return ys();
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return yu();
				}
			}

			[DebuggerHidden]
			private void kkx()
			{
				// Rebuilt from native code (token 0x060007B7, RVA 0x152F634)

			}

			[DebuggerHidden]
			private void hvu()
			{
				// Rebuilt from native code (token 0x060007B8, RVA 0x152F638)

			}

			[DebuggerHidden]
			private void yt()
			{
				// Rebuilt from native code (token 0x060007B9, RVA 0x152F63C)
				throw new NotSupportedException();
			}

			void IEnumerator.Reset()
			{
				//ILSpy generated this explicit interface implementation from .override directive in yt
				this.yt();
			}

			[DebuggerHidden]
			private object ys()
			{
				// Rebuilt from native code (token 0x060007BA, RVA 0x152F674)
				return clb;
			}

			[SpecialName]
			[DebuggerHidden]
			private object kfi()
			{
				// Rebuilt from native code (token 0x060007BB, RVA 0x152F67C)
				return clb;
			}

			[SpecialName]
			[DebuggerHidden]
			private object kbf()
			{
				// Rebuilt from native code (token 0x060007BC, RVA 0x152F684)
				return clb;
			}

			[DebuggerHidden]
			private object yu()
			{
				// Rebuilt from native code (token 0x060007BD, RVA 0x152F68C)
				return clb;
			}

			[DebuggerHidden]
			private void ps()
			{
				// Rebuilt from native code (token 0x060007BE, RVA 0x152F694)

			}

			[DebuggerHidden]
			private void yr()
			{
				// Rebuilt from native code (token 0x060007BF, RVA 0x152F698)

			}

			void IDisposable.Dispose()
			{
				//ILSpy generated this explicit interface implementation from .override directive in yr
				this.yr();
			}

			[SpecialName]
			[DebuggerHidden]
			private object hkb()
			{
				// Rebuilt from native code (token 0x060007C0, RVA 0x152F69C)
				return clb;
			}

			[SpecialName]
			[DebuggerHidden]
			private object lkc()
			{
				// Rebuilt from native code (token 0x060007C1, RVA 0x152F6A4)
				return clb;
			}

			[SpecialName]
			[DebuggerHidden]
			private object gkp()
			{
				// Rebuilt from native code (token 0x060007C2, RVA 0x152F6AC)
				return clb;
			}

			[NotObfuscatedCause("Because of compatibility component: .Net Framework - Compatibility : Is Special.")]
			private bool MoveNext()
			{
				// Rebuilt from native code (token 0x060007C3, RVA 0x152F6B4)
				// Iterator body of SceneTeleporter.yx (also brt/fge/dfh/klp).
				SceneTeleporter sceneTeleporter = cld;
				switch (cla)
				{
				case 0:
					cla = -1;
					cle = true;
					clc.disableMovement = true;
					if (sceneTeleporter.sound)
					{
						GameObject gameObject = new GameObject("scene teleport sound");
						DontDestroyOnLoad(gameObject);
						AudioSource audioSource = gameObject.AddComponent<AudioSource>();
						audioSource.spatialBlend = 0f;
						audioSource.PlayOneShot(sceneTeleporter.sound, sceneTeleporter.volume);
						Destroy(gameObject, sceneTeleporter.sound.length + 0.1f);
					}
					if (sceneTeleporter.delay > 0f)
					{
						clb = new WaitForSeconds(sceneTeleporter.delay);
						cla = 1;
						return true;
					}
					break;
				case 1:
					cla = -1;
					break;
				default:
					return false;
				}
				cle = false;
				SceneManager.LoadScene(sceneTeleporter.scene);
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			public cp(int a)
			{
				// Rebuilt from native code (token 0x060007C4, RVA 0x152EE38)
				cla = a;
			}
		}

		// .ctor rebuilt from native code (token 0x060007A9, RVA 0x152EC44): field initializers
		[Tooltip("scene name to load. must be in File > Build Settings")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public string scene = "FUcked scene";

		[Tooltip("sound when you go, only you hear. empty = nothing")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public AudioClip sound;

		[Range(0f, 1f)]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float volume = 1f;

		[Tooltip("wait before load, seconds")]
		[Min(0f)]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float delay = 0.2f;

		[Tooltip("your hands touching it also count. off = only body")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public bool hands = true;

		private static bool cle;

		private Collider clf;

		private bool clg;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void Awake()
		{
			// Rebuilt from native code (token 0x060007A1, RVA 0x152E694)
			clf = GetComponent<Collider>();
		}

		private void yw(ev a)
		{
			// Rebuilt from native code (token 0x060007A2, RVA 0x152E6EC)
			if (cle)
			{
				return;
			}
			if (!Application.CanStreamedLevelBeLoaded(scene))
			{
				Debug.LogWarning("Scene Teleporter: сцены '" + scene + "' нет в File > Build Settings", this);
				return;
			}
			StartCoroutine(yx(a));
		}

		private static void yv(Scene a, LoadSceneMode b)
		{
			// Rebuilt from native code (token 0x060007A3, RVA 0x152E8C8)
			cle = false;
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void Reset()
		{
			// Rebuilt from native code (token 0x060007A4, RVA 0x152E910)
			GetComponent<Collider>().isTrigger = true;
		}

		// [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]  // decoy: not in the shipped RuntimeInitializeOnLoads.json, so the game never runs it (KI-014)
		private static void ojb()
		{
			// Rebuilt from native code (token 0x060007A5, RVA 0x152E96C)
			cle = false;
			SceneManager.sceneLoaded -= yv;
			SceneManager.sceneLoaded += yv;
		}

		private void jnp()
		{
			// Rebuilt from native code (token 0x060007A6, RVA 0x152EA54)
			GetComponent<Collider>().isTrigger = true;
		}

		private void mra(Collider other)
		{
			// Rebuilt from native code (token 0x060007A7, RVA 0x152EAB0)
			ev player = ev.bqf();
			if (player && other.attachedRigidbody && other.attachedRigidbody.gameObject == player.gameObject)
			{
				yw(player);
			}
		}

		private static void jhg(Scene a, LoadSceneMode b)
		{
			// Rebuilt from native code (token 0x060007A8, RVA 0x152EBFC)
			cle = false;
		}

		// [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]  // decoy: not in the shipped RuntimeInitializeOnLoads.json, so the game never runs it (KI-014)
		private static void kdg()
		{
			// Rebuilt from native code (token 0x060007AA, RVA 0x152ECC8)
			cle = false;
			SceneManager.sceneLoaded -= yv;
			SceneManager.sceneLoaded += yv;
		}

		[IteratorStateMachine(typeof(cp))]
		private IEnumerator brt(ev a)
		{
			// Rebuilt from native code (token 0x060007AB, RVA 0x152EDB0)
			return new cp(0)
			{
				cld = this,
				clc = a
			};
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void Update()
		{
			// Rebuilt from native code (token 0x060007AC, RVA 0x152EE60)
			if (hands && cr.yz(clf, ev.bqf()))
			{
				if (!clg)
				{
					yw(ev.bqf());
				}
				clg = true;
			}
			else
			{
				clg = false;
			}
		}

		private void mey()
		{
			// Rebuilt from native code (token 0x060007AD, RVA 0x152EF18)
			GetComponent<Collider>().isTrigger = true;
		}

		private void hzg(Collider other)
		{
			// Rebuilt from native code (token 0x060007AE, RVA 0x152EF74)
			ev player = ev.bqf();
			if (player && other.attachedRigidbody && other.attachedRigidbody.gameObject == player.gameObject)
			{
				yw(player);
			}
		}

		private void nlh()
		{
			// Rebuilt from native code (token 0x060007AF, RVA 0x152F0C0)
			GetComponent<Collider>().isTrigger = true;
		}

		[IteratorStateMachine(typeof(cp))]
		private IEnumerator fge(ev a)
		{
			// Rebuilt from native code (token 0x060007B0, RVA 0x152F11C)
			return new cp(0)
			{
				cld = this,
				clc = a
			};
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Has RuntimeInitializeOnLoadMethodAttribute.")]
		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		private static void Hook()
		{
			// Rebuilt from native code (token 0x060007B1, RVA 0x152F1A4)
			cle = false;
			SceneManager.sceneLoaded -= yv;
			SceneManager.sceneLoaded += yv;
		}

		[IteratorStateMachine(typeof(cp))]
		private IEnumerator dfh(ev a)
		{
			// Rebuilt from native code (token 0x060007B2, RVA 0x152F28C)
			return new cp(0)
			{
				cld = this,
				clc = a
			};
		}

		private void cut(Collider other)
		{
			// Rebuilt from native code (token 0x060007B3, RVA 0x152F314)
			ev player = ev.bqf();
			if (player && other.attachedRigidbody && other.attachedRigidbody.gameObject == player.gameObject)
			{
				yw(player);
			}
		}

		[IteratorStateMachine(typeof(cp))]
		private IEnumerator yx(ev a)
		{
			// Rebuilt from native code (token 0x060007B4, RVA 0x152E840)
			return new cp(0)
			{
				cld = this,
				clc = a
			};
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void OnTriggerEnter(Collider other)
		{
			// Rebuilt from native code (token 0x060007B5, RVA 0x152F460)
			ev player = ev.bqf();
			if (player && other.attachedRigidbody && other.attachedRigidbody.gameObject == player.gameObject)
			{
				yw(player);
			}
		}

		[IteratorStateMachine(typeof(cp))]
		private IEnumerator klp(ev a)
		{
			// Rebuilt from native code (token 0x060007B6, RVA 0x152F5AC)
			return new cp(0)
			{
				cld = this,
				clc = a
			};
		}
	}
}
