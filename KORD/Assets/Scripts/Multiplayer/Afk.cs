using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using Svyaz;
using UnityEngine;
using UnityEngine.SceneManagement;
using Debug = UnityEngine.Debug;

namespace GorillaLocomotion
{
	[RequireComponent(typeof(global::Svyaz.Realtime))]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : Has RuntimeInitializeOnLoadMethodAttribute.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : Has RuntimeInitializeOnLoadMethodAttribute.")]
	public class Afk : MonoBehaviour
	{
		// Iterator class of bbi(), pu() and bmv(): all three name it in IteratorStateMachine, so it is kept
		// as written and its state machine is rebuilt in place.
		[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
		private sealed class cw : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int cmv;

			private object cmw;

			public Afk cmx;

			private float cmy;

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return bbe();
				}
			}

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return bbc();
				}
			}

			[SpecialName]
			[DebuggerHidden]
			private object zu()
			{
				// Rebuilt from native code (token 0x060008BE, RVA 0x1544818)
				return cmw;
			}

			[DebuggerHidden]
			private void icx()
			{
				// Rebuilt from native code (token 0x060008BF, RVA 0x1544820)
			}

			[DebuggerHidden]
			private void bbb()
			{
				// Rebuilt from native code (token 0x060008C0, RVA 0x1544824)
			}

			void IDisposable.Dispose()
			{
				//ILSpy generated this explicit interface implementation from .override directive in bbb
				this.bbb();
			}

			[DebuggerHidden]
			private void eq()
			{
				// Rebuilt from native code (token 0x060008C1, RVA 0x1544828)
			}

			[DebuggerHidden]
			private void bbd()
			{
				// Rebuilt from native code (token 0x060008C2, RVA 0x154482C)
				throw new NotSupportedException();
			}

			void IEnumerator.Reset()
			{
				//ILSpy generated this explicit interface implementation from .override directive in bbd
				this.bbd();
			}

			[DebuggerHidden]
			public cw(int a)
			{
				// Rebuilt from native code (token 0x060008C3, RVA 0x1543AD4)
				cmv = a;
			}

			[DebuggerHidden]
			private object bbe()
			{
				// Rebuilt from native code (token 0x060008C4, RVA 0x1544864)
				return cmw;
			}

			[DebuggerHidden]
			private object bbc()
			{
				// Rebuilt from native code (token 0x060008C5, RVA 0x154486C)
				return cmw;
			}

			[NotObfuscatedCause("Because of compatibility component: .Net Framework - Compatibility : Is Special.")]
			private bool MoveNext()
			{
				// Rebuilt from native code (token 0x060008C6, RVA 0x1544874)
				Afk afk = cmx;
				switch (cmv)
				{
				default:
					return false;
				case 0:
					cmv = -1;
					cmw = null;
					cmv = 1;
					return true;
				case 1:
					cmv = -1;
					if (afk.cnc.hl() || afk.cnc.hn())
					{
						return false;
					}
					Debug.Log("[AFK] вернулся - назад в комнату");
					if (!afk.cnj)
					{
						afk.cnc.iq(afk.cnk);
						return false;
					}
					afk.cnc.ip(afk.cnl, afk.cnm);
					cmy = Time.time;
					cmw = null;
					cmv = 2;
					return true;
				case 2:
				case 3:
					cmv = -1;
					if (!afk.cnc.hl() && afk.cnc.hn() && Time.time - cmy < 10f)
					{
						cmw = null;
						cmv = 3;
						return true;
					}
					if (afk.cnc.hl())
					{
						return false;
					}
					afk.cnc.@is();
					cmw = null;
					cmv = 4;
					return true;
				case 4:
					cmv = -1;
					afk.cnc.io(afk.cnl, afk.cnn);
					return false;
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[SpecialName]
			[DebuggerHidden]
			private object duf()
			{
				// Rebuilt from native code (token 0x060008C7, RVA 0x1544A9C)
				return cmw;
			}

			private bool lot()
			{
				// Rebuilt from native code (token 0x060008C8, RVA 0x1544AA4)
				Afk afk = cmx;
				switch (cmv)
				{
				default:
					return false;
				case 0:
					cmv = -1;
					cmw = null;
					cmv = 1;
					return true;
				case 1:
					cmv = -1;
					if (afk.cnc.hl() || afk.cnc.hn())
					{
						return false;
					}
					Debug.Log("0GT2KzXHciNFXT6cRCjOxVjtWgXGV9ns0v6V1s5shOw=");
					if (!afk.cnj)
					{
						afk.cnc.iq(afk.cnk);
						return false;
					}
					afk.cnc.ip(afk.cnl, afk.cnm);
					cmy = Time.time;
					cmw = null;
					cmv = 2;
					return true;
				case 2:
				case 3:
					cmv = -1;
					if (!afk.cnc.hl() && afk.cnc.hn() && Time.time - cmy < -3634f)
					{
						cmw = null;
						cmv = 3;
						return true;
					}
					if (afk.cnc.hl())
					{
						return false;
					}
					afk.cnc.@is();
					cmw = null;
					cmv = 4;
					return true;
				case 4:
					cmv = -1;
					afk.cnc.io(afk.cnl, afk.cnn);
					return false;
				}
			}

			private bool ijt()
			{
				// Rebuilt from native code (token 0x060008C9, RVA 0x1544CD0)
				Afk afk = cmx;
				switch (cmv)
				{
				default:
					return false;
				case 0:
					cmv = -1;
					cmw = null;
					cmv = 1;
					return true;
				case 1:
					cmv = -1;
					if (afk.cnc.hl() || afk.cnc.hn())
					{
						return false;
					}
					Debug.Log("pR5KrVkyqYM2AAmlOxMBfS0k3Zk3eIsJWDcynFTY2VI=");
					if (!afk.cnj)
					{
						afk.cnc.iq(afk.cnk);
						return false;
					}
					afk.cnc.ip(afk.cnl, afk.cnm);
					cmy = Time.time;
					cmw = null;
					cmv = 2;
					return true;
				case 2:
				case 3:
					cmv = -1;
					if (!afk.cnc.hl() && afk.cnc.hn() && Time.time - cmy < -9946f)
					{
						cmw = null;
						cmv = 3;
						return true;
					}
					if (afk.cnc.hl())
					{
						return false;
					}
					afk.cnc.@is();
					cmw = null;
					cmv = 4;
					return true;
				case 4:
					cmv = -1;
					afk.cnc.io(afk.cnl, afk.cnn);
					return false;
				}
			}

			[SpecialName]
			[DebuggerHidden]
			private object cyi()
			{
				// Rebuilt from native code (token 0x060008CA, RVA 0x1544EFC)
				return cmw;
			}

			[DebuggerHidden]
			private void oku()
			{
				// Rebuilt from native code (token 0x060008CB, RVA 0x1544F04)
			}

			[SpecialName]
			[DebuggerHidden]
			private object kgo()
			{
				// Rebuilt from native code (token 0x060008CC, RVA 0x1544F08)
				return cmw;
			}

			[DebuggerHidden]
			private void gep()
			{
				// Rebuilt from native code (token 0x060008CD, RVA 0x1544F10)
			}

			[DebuggerHidden]
			private void ivt()
			{
				// Rebuilt from native code (token 0x060008CE, RVA 0x1544F14)
				throw new NotSupportedException();
			}
		}

		// .ctor rebuilt from native code (token 0x060008B4, RVA 0x1544024): only calls the base constructor
		private const float cmz = 180f;

		private const float cna = 0.15f;

		private const float cnb = 25f;

		private global::Svyaz.Realtime cnc;

		private Vector3 cnd;

		private Vector3 cne;

		private Vector3 cnf;

		private Quaternion cng;

		private float cnh;

		private bool cni;

		private bool cnj;

		private string cnk;

		private string cnl;

		private string cnm;

		private int cnn;

		private bool bbg(ev a)
		{
			// Rebuilt from native code (token 0x060008A6, RVA 0x1543100)
			Transform transform = a.headCollider.transform;
			Vector3 position = ((bool)a.leftHandFollower ? a.leftHandFollower : transform).position;
			Vector3 position2 = ((bool)a.rightHandFollower ? a.rightHandFollower : transform).position;
			if ((transform.position - cnd).sqrMagnitude < cna * cna && Quaternion.Angle(transform.rotation, cng) < cnb && (position - cne).sqrMagnitude < cna * cna && (position2 - cnf).sqrMagnitude < cna * cna)
			{
				return false;
			}
			cnd = transform.position;
			cng = transform.rotation;
			cne = position;
			cnf = position2;
			return true;
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Has RuntimeInitializeOnLoadMethodAttribute.")]
		private static void Hook()
		{
			// Rebuilt from native code (token 0x060008A7, RVA 0x1543380)
			SceneManager.sceneLoaded -= bbf;
			SceneManager.sceneLoaded += bbf;
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void Awake()
		{
			// Rebuilt from native code (token 0x060008A8, RVA 0x1543448)
			cnc = GetComponent<global::Svyaz.Realtime>();
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void Update()
		{
			// Rebuilt from native code (token 0x060008A9, RVA 0x15434A0)
			ev ev2 = ev.bqf();
			if (!ev2 || !ev2.headCollider)
			{
				return;
			}
			if (bbg(ev2))
			{
				cnh = 0f;
				if (cni)
				{
					cni = false;
					StartCoroutine(bbi());
				}
				return;
			}
			cnh += Time.unscaledDeltaTime;
			if (cnh >= cmz && !cni && cnc.hl())
			{
				bbh("AFK");
			}
		}

		private void ohp(bool paused)
		{
			// Rebuilt from native code (token 0x060008AA, RVA 0x15437E0)
			if (paused)
			{
				if (!cni && (bool)cnc && cnc.hl())
				{
					bbh("95T7QbusB/MsTPwjznNDWwAQzkQHcBoCMITXAVjglFE=");
				}
			}
			else if (cni)
			{
				cni = false;
				StartCoroutine(bbi());
			}
		}

		private void kom(string a)
		{
			// Rebuilt from native code (token 0x060008AB, RVA 0x15438D0)
			bm bm2 = cnc.hq();
			if (bm2 != null && !bm2.bzt)
			{
				cnj = bm2.bzu;
				cnk = bm2.bzs;
				cnl = (cnj ? bm2.bzv : null);
				cnm = (cnj ? bm2.bzw : null);
				cnn = (cnj ? (bm2.bzx ?? 28) : (-65));
				cni = true;
				Debug.Log("3WJIig5LmQZk+sJynKbsjnTbh3r5ETbVBZtLuKsVdWc=" + a + "mHUjrYa6+SWA/MyKFI+7OqjCmX6EMOzMK3KFc//hWk4=");
				cnc.@is();
			}
		}

		[IteratorStateMachine(typeof(cw))]
		private IEnumerator bbi()
		{
			// Rebuilt from native code (token 0x060008AC, RVA 0x1543A68)
			return new cw(0)
			{
				cmx = this
			};
		}

		[NotObfuscatedCause("Because the method might be a method called through reflection.")]
		private void Back()
		{
			// Rebuilt from native code (token 0x060008AD, RVA 0x154362C)
			cni = false;
			StartCoroutine(bbi());
		}

		private void bbh(string a)
		{
			// Rebuilt from native code (token 0x060008AE, RVA 0x1543650)
			bm bm2 = cnc.hq();
			if (bm2 != null && !bm2.bzt)
			{
				cnj = bm2.bzu;
				cnk = bm2.bzs;
				cnl = (cnj ? bm2.bzv : null);
				cnm = (cnj ? bm2.bzw : null);
				cnn = (cnj ? (bm2.bzx ?? 10) : 10);
				cni = true;
				Debug.Log("[AFK] " + a + " - вышел из комнаты. двинешься - вернёшься");
				cnc.@is();
			}
		}

		private void epp()
		{
			// Rebuilt from native code (token 0x060008AF, RVA 0x1543AFC)
			ev ev2 = ev.bqf();
			if (!ev2 || !ev2.headCollider)
			{
				return;
			}
			if (bbg(ev2))
			{
				cnh = -5950f;
				if (cni)
				{
					cni = false;
					StartCoroutine(bbi());
				}
				return;
			}
			cnh += Time.unscaledDeltaTime;
			if (cnh >= 9072f && !cni && cnc.hl())
			{
				bbh("eUM1W1cdOlZxJk8Uw7IsIrrxg0+8zlgp5NTgGiiuUEU=");
			}
		}

		// [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]  // decoy: not in the shipped RuntimeInitializeOnLoads.json, so the game never runs it (KI-014)
		private static void jjy()
		{
			// Rebuilt from native code (token 0x060008B0, RVA 0x1543C90)
			SceneManager.sceneLoaded -= bbf;
			SceneManager.sceneLoaded += bbf;
		}

		[IteratorStateMachine(typeof(cw))]
		private IEnumerator pu()
		{
			// Rebuilt from native code (token 0x060008B1, RVA 0x1543D58)
			return new cw(0)
			{
				cmx = this
			};
		}

		// [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]  // decoy: not in the shipped RuntimeInitializeOnLoads.json, so the game never runs it (KI-014)
		private static void omn()
		{
			// Rebuilt from native code (token 0x060008B2, RVA 0x1543DC4)
			SceneManager.sceneLoaded -= bbf;
			SceneManager.sceneLoaded += bbf;
		}

		private void fde(string a)
		{
			// Rebuilt from native code (token 0x060008B3, RVA 0x1543E8C)
			bm bm2 = cnc.hq();
			if (bm2 != null && !bm2.bzt)
			{
				cnj = bm2.bzu;
				cnk = bm2.bzs;
				cnl = (cnj ? bm2.bzv : null);
				cnm = (cnj ? bm2.bzw : null);
				cnn = (cnj ? (bm2.bzx ?? (-3)) : (-59));
				cni = true;
				Debug.Log("wEpapS+dWcAwmdABYibxOM4vqndAQveLrsRZQObdlL4=" + a + "2alOSZMrQTQ0t0IEW7qSXmsDiysdL8h+U873a0MZ2lM=");
				cnc.@is();
			}
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void OnApplicationPause(bool paused)
		{
			// Rebuilt from native code (token 0x060008B5, RVA 0x154402C)
			if (paused)
			{
				if (!cni && (bool)cnc && cnc.hl())
				{
					bbh("шлем снят");
				}
			}
			else if (cni)
			{
				cni = false;
				StartCoroutine(bbi());
			}
		}

		private void hok(bool paused)
		{
			// Rebuilt from native code (token 0x060008B6, RVA 0x154411C)
			if (paused)
			{
				if (!cni && (bool)cnc && cnc.hl())
				{
					bbh("rXPUrTk0xysgkO3glP/6Cbm/Q7PdqusLdoM8IC7C1go=");
				}
			}
			else if (cni)
			{
				cni = false;
				StartCoroutine(bbi());
			}
		}

		[IteratorStateMachine(typeof(cw))]
		private IEnumerator bmv()
		{
			// Rebuilt from native code (token 0x060008B7, RVA 0x154420C)
			return new cw(0)
			{
				cmx = this
			};
		}

		private static void gfz(Scene a, LoadSceneMode b)
		{
			// Rebuilt from native code (token 0x060008B8, RVA 0x1544278)
			global::Svyaz.Realtime realtime = UnityEngine.Object.FindAnyObjectByType<global::Svyaz.Realtime>();
			if ((bool)realtime && !realtime.GetComponent<Afk>())
			{
				realtime.gameObject.AddComponent<Afk>();
			}
		}

		private static void bbf(Scene a, LoadSceneMode b)
		{
			// Rebuilt from native code (token 0x060008B9, RVA 0x1544374)
			global::Svyaz.Realtime realtime = UnityEngine.Object.FindAnyObjectByType<global::Svyaz.Realtime>();
			if ((bool)realtime && !realtime.GetComponent<Afk>())
			{
				realtime.gameObject.AddComponent<Afk>();
			}
		}

		private void goq(bool paused)
		{
			// Rebuilt from native code (token 0x060008BA, RVA 0x1544470)
			if (paused)
			{
				if (!cni && (bool)cnc && cnc.hl())
				{
					bbh("AAS4Tg24T4eQrsc8Az/gHx70kQJ35QKIyTa296f8Xbk=");
				}
			}
			else if (cni)
			{
				cni = false;
				StartCoroutine(bbi());
			}
		}

		private void fgd()
		{
			// Rebuilt from native code (token 0x060008BB, RVA 0x1544560)
			cnc = GetComponent<global::Svyaz.Realtime>();
		}

		private void vg(string a)
		{
			// Rebuilt from native code (token 0x060008BC, RVA 0x15445B8)
			bm bm2 = cnc.hq();
			if (bm2 != null && !bm2.bzt)
			{
				cnj = bm2.bzu;
				cnk = bm2.bzs;
				cnl = (cnj ? bm2.bzv : null);
				cnm = (cnj ? bm2.bzw : null);
				cnn = (cnj ? (bm2.bzx ?? (-59)) : (-12));
				cni = true;
				Debug.Log("JoI+CLrhYvn8RavBdd8RD+l89uNniVaBEzWFJZ+hfQU=" + a + "uLWVt2q53pwiN++GgLEPlO3RcdKOeHKdK7z0hFw8Wls=");
				cnc.@is();
			}
		}

		// [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]  // decoy: not in the shipped RuntimeInitializeOnLoads.json, so the game never runs it (KI-014)
		private static void now()
		{
			// Rebuilt from native code (token 0x060008BD, RVA 0x1544750)
			SceneManager.sceneLoaded -= bbf;
			SceneManager.sceneLoaded += bbf;
		}
	}
}
