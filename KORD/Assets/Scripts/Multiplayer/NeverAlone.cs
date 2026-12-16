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
using Random = UnityEngine.Random;

namespace GorillaLocomotion
{
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : Has RuntimeInitializeOnLoadMethodAttribute.")]
	[RequireComponent(typeof(global::Svyaz.Realtime))]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : Has RuntimeInitializeOnLoadMethodAttribute.")]
	public class NeverAlone : MonoBehaviour
	{
		[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
		private sealed class ei : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int cxh;

			private object cxi;

			public NeverAlone cxj;

			private string cxk;

			private int cxl;

			private float cxm;

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return bkw();
				}
			}

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return bku();
				}
			}

			[DebuggerHidden]
			private void mjr()
			{
				// Rebuilt from native code (token 0x06000C95, RVA 0x1459BE8)

			}

			[DebuggerHidden]
			private void eiv()
			{
				// Rebuilt from native code (token 0x06000C96, RVA 0x1459BEC)

			}

			[DebuggerHidden]
			public ei(int a)
			{
				// Rebuilt from native code (token 0x06000C97, RVA 0x1458F8C)
				cxh = a;
			}

			[DebuggerHidden]
			private void ile()
			{
				// Rebuilt from native code (token 0x06000C98, RVA 0x1459BF0)

			}

			[DebuggerHidden]
			private void bkv()
			{
				// Rebuilt from native code (token 0x06000C99, RVA 0x1459BF4)
				throw new NotSupportedException();
			}

			void IEnumerator.Reset()
			{
				//ILSpy generated this explicit interface implementation from .override directive in bkv
				this.bkv();
			}

			[DebuggerHidden]
			private object bkw()
			{
				// Rebuilt from native code (token 0x06000C9A, RVA 0x1459C2C)
				return cxi;
			}

			[SpecialName]
			[DebuggerHidden]
			private object krt()
			{
				// Rebuilt from native code (token 0x06000C9B, RVA 0x1459C34)
				return cxi;
			}

			[DebuggerHidden]
			private void fiy()
			{
				// Rebuilt from native code (token 0x06000C9C, RVA 0x1459C3C)
				throw new NotSupportedException();
			}

			[SpecialName]
			[DebuggerHidden]
			private object btx()
			{
				// Rebuilt from native code (token 0x06000C9D, RVA 0x1459C74)
				return cxi;
			}

			[NotObfuscatedCause("Because of compatibility component: .Net Framework - Compatibility : Is Special.")]
			private bool MoveNext()
			{
				// Rebuilt from native code (token 0x06000C9E, RVA 0x1459C7C)
				// Iterator body of NeverAlone.bky (also bz/epc/dwy): leave the room, then look for a room with people.
				NeverAlone neverAlone = cxj;
				switch (cxh)
				{
				case 0:
				{
					cxh = -1;
					neverAlone.cxs = true;
					bm room = neverAlone.cxn.hq();
					bool bzu = room.bzu;
					if (bzu)
					{
						cxk = room.bzv;
						cxl = room.bzx ?? 10;
					}
					else
					{
						cxk = GroupTravel.yi(neverAlone.cxn);
						cxl = GroupTravel.yk(neverAlone.cxn);
					}
					neverAlone.cxp = -1f;
					neverAlone.cxr++;
					if (string.IsNullOrEmpty(cxk))
					{
						neverAlone.cxs = false;
						return false;
					}
					if (bzu && !neverAlone.cxv.Contains(room.bzw))
					{
						neverAlone.cxv.Add(room.bzw);
					}
					if (neverAlone.cxv.Count >= 9)
					{
						neverAlone.cxv.RemoveAt(0);
					}
					Debug.Log("[NeverAlone] один - ищу комнату с людьми");
					neverAlone.cxn.@is();
					cxi = null;
					cxh = 1;
					return true;
				}
				case 1:
					cxh = -1;
					neverAlone.cxn.io(cxk, cxl, default(bm.ConnectOptions), new bm.QuickmatchOptions
					{
						excludeRoomCodes = neverAlone.cxv.ToArray()
					});
					cxm = Time.time;
					break;
				case 2:
					cxh = -1;
					break;
				case 3:
					cxh = -1;
					neverAlone.cxn.io(cxk, cxl);
					neverAlone.cxp = -1f;
					neverAlone.cxs = false;
					return false;
				default:
					return false;
				}
				if (!neverAlone.cxn.hl() && Time.time - cxm < 15f)
				{
					cxi = null;
					cxh = 2;
					return true;
				}
				if (!neverAlone.cxn.hl())
				{
					neverAlone.cxn.@is();
					cxi = null;
					cxh = 3;
					return true;
				}
				neverAlone.cxp = -1f;
				neverAlone.cxs = false;
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			private object bku()
			{
				// Rebuilt from native code (token 0x06000C9F, RVA 0x145A06C)
				return cxi;
			}

			[DebuggerHidden]
			private void bkt()
			{
				// Rebuilt from native code (token 0x06000CA0, RVA 0x145A074)

			}

			void IDisposable.Dispose()
			{
				//ILSpy generated this explicit interface implementation from .override directive in bkt
				this.bkt();
			}

			private bool lph()
			{
				// Rebuilt from native code (token 0x06000CA1, RVA 0x145A078)
				NeverAlone neverAlone = cxj;
				switch (cxh)
				{
				case 0:
				{
					cxh = -1;
					neverAlone.cxs = true;
					bm room = neverAlone.cxn.hq();
					bool bzu = room.bzu;
					if (bzu)
					{
						cxk = room.bzv;
						cxl = room.bzx ?? 44;
					}
					else
					{
						cxk = GroupTravel.yi(neverAlone.cxn);
						cxl = GroupTravel.yk(neverAlone.cxn);
					}
					neverAlone.cxp = 723f;
					neverAlone.cxr++;
					if (string.IsNullOrEmpty(cxk))
					{
						neverAlone.cxs = false;
						return false;
					}
					if (bzu && !neverAlone.cxv.Contains(room.bzw))
					{
						neverAlone.cxv.Add(room.bzw);
					}
					if (neverAlone.cxv.Count >= 9)
					{
						neverAlone.cxv.RemoveAt(0);
					}
					Debug.Log("1n5vbbwSh9ZU10iO2mj5QAh73gfTPYLhFkmyejHgCKg=");
					neverAlone.cxn.@is();
					cxi = null;
					cxh = 1;
					return true;
				}
				case 1:
					cxh = -1;
					neverAlone.cxn.io(cxk, cxl, default(bm.ConnectOptions), new bm.QuickmatchOptions
					{
						excludeRoomCodes = neverAlone.cxv.ToArray()
					});
					cxm = Time.time;
					break;
				case 2:
					cxh = -1;
					break;
				case 3:
					cxh = -1;
					neverAlone.cxn.io(cxk, cxl);
					neverAlone.cxp = -2572f;
					neverAlone.cxs = false;
					return false;
				default:
					return false;
				}
				if (!neverAlone.cxn.hl() && Time.time - cxm < 2017f)
				{
					cxi = null;
					cxh = 2;
					return true;
				}
				if (!neverAlone.cxn.hl())
				{
					neverAlone.cxn.@is();
					cxi = null;
					cxh = 3;
					return true;
				}
				neverAlone.cxp = -2572f;
				neverAlone.cxs = false;
				return false;
			}

			private bool hsy()
			{
				// Rebuilt from native code (token 0x06000CA2, RVA 0x145A474)
				NeverAlone neverAlone = cxj;
				switch (cxh)
				{
				case 0:
				{
					cxh = -1;
					neverAlone.cxs = true;
					bm room = neverAlone.cxn.hq();
					bool bzu = room.bzu;
					if (bzu)
					{
						cxk = room.bzv;
						cxl = room.bzx ?? (-26);
					}
					else
					{
						cxk = GroupTravel.yi(neverAlone.cxn);
						cxl = GroupTravel.yk(neverAlone.cxn);
					}
					neverAlone.cxp = 11f;
					neverAlone.cxr++;
					if (string.IsNullOrEmpty(cxk))
					{
						neverAlone.cxs = false;
						return false;
					}
					if (bzu && !neverAlone.cxv.Contains(room.bzw))
					{
						neverAlone.cxv.Add(room.bzw);
					}
					if (neverAlone.cxv.Count >= 9)
					{
						neverAlone.cxv.RemoveAt(0);
					}
					Debug.Log("u8/wKLtrwgGmpT39hkzi/S/iqMR83Mgd6ziJq7fzKww=");
					neverAlone.cxn.@is();
					cxi = null;
					cxh = 1;
					return true;
				}
				case 1:
					cxh = -1;
					neverAlone.cxn.io(cxk, cxl, default(bm.ConnectOptions), new bm.QuickmatchOptions
					{
						excludeRoomCodes = neverAlone.cxv.ToArray()
					});
					cxm = Time.time;
					break;
				case 2:
					cxh = -1;
					break;
				case 3:
					cxh = -1;
					neverAlone.cxn.io(cxk, cxl);
					neverAlone.cxp = -3206f;
					neverAlone.cxs = false;
					return false;
				default:
					return false;
				}
				if (!neverAlone.cxn.hl() && Time.time - cxm < 6206f)
				{
					cxi = null;
					cxh = 2;
					return true;
				}
				if (!neverAlone.cxn.hl())
				{
					neverAlone.cxn.@is();
					cxi = null;
					cxh = 3;
					return true;
				}
				neverAlone.cxp = -3206f;
				neverAlone.cxs = false;
				return false;
			}

			[SpecialName]
			[DebuggerHidden]
			private object lge()
			{
				// Rebuilt from native code (token 0x06000CA3, RVA 0x145A86C)
				return cxi;
			}

			private bool mbs()
			{
				// Rebuilt from native code (token 0x06000CA4, RVA 0x145A874)
				NeverAlone neverAlone = cxj;
				switch (cxh)
				{
				case 0:
				{
					cxh = -1;
					neverAlone.cxs = true;
					bm room = neverAlone.cxn.hq();
					bool bzu = room.bzu;
					if (bzu)
					{
						cxk = room.bzv;
						cxl = room.bzx ?? (-28);
					}
					else
					{
						cxk = GroupTravel.yi(neverAlone.cxn);
						cxl = GroupTravel.yk(neverAlone.cxn);
					}
					neverAlone.cxp = 3001f;
					neverAlone.cxr++;
					if (string.IsNullOrEmpty(cxk))
					{
						neverAlone.cxs = false;
						return false;
					}
					if (bzu && !neverAlone.cxv.Contains(room.bzw))
					{
						neverAlone.cxv.Add(room.bzw);
					}
					if (neverAlone.cxv.Count >= 9)
					{
						neverAlone.cxv.RemoveAt(0);
					}
					Debug.Log("g/M6lfUxPZYeHJCKB/Xpdl9tN/852i+9uC0UUl2UcNg=");
					neverAlone.cxn.@is();
					cxi = null;
					cxh = 1;
					return true;
				}
				case 1:
					cxh = -1;
					neverAlone.cxn.io(cxk, cxl, default(bm.ConnectOptions), new bm.QuickmatchOptions
					{
						excludeRoomCodes = neverAlone.cxv.ToArray()
					});
					cxm = Time.time;
					break;
				case 2:
					cxh = -1;
					break;
				case 3:
					cxh = -1;
					neverAlone.cxn.io(cxk, cxl);
					neverAlone.cxp = -4328f;
					neverAlone.cxs = false;
					return false;
				default:
					return false;
				}
				if (!neverAlone.cxn.hl() && Time.time - cxm < -920f)
				{
					cxi = null;
					cxh = 2;
					return true;
				}
				if (!neverAlone.cxn.hl())
				{
					neverAlone.cxn.@is();
					cxi = null;
					cxh = 3;
					return true;
				}
				neverAlone.cxp = -4328f;
				neverAlone.cxs = false;
				return false;
			}

			[DebuggerHidden]
			private void mtw()
			{
				// Rebuilt from native code (token 0x06000CA5, RVA 0x145AC70)
				throw new NotSupportedException();
			}

			[SpecialName]
			[DebuggerHidden]
			private object nhi()
			{
				// Rebuilt from native code (token 0x06000CA6, RVA 0x145ACA8)
				return cxi;
			}

			private bool gjr()
			{
				// Rebuilt from native code (token 0x06000CA7, RVA 0x145ACB0)
				NeverAlone neverAlone = cxj;
				switch (cxh)
				{
				case 0:
				{
					cxh = -1;
					neverAlone.cxs = true;
					bm room = neverAlone.cxn.hq();
					bool bzu = room.bzu;
					if (bzu)
					{
						cxk = room.bzv;
						cxl = room.bzx ?? (-80);
					}
					else
					{
						cxk = GroupTravel.yi(neverAlone.cxn);
						cxl = GroupTravel.yk(neverAlone.cxn);
					}
					neverAlone.cxp = -3509f;
					neverAlone.cxr++;
					if (string.IsNullOrEmpty(cxk))
					{
						neverAlone.cxs = false;
						return false;
					}
					if (bzu && !neverAlone.cxv.Contains(room.bzw))
					{
						neverAlone.cxv.Add(room.bzw);
					}
					if (neverAlone.cxv.Count >= 9)
					{
						neverAlone.cxv.RemoveAt(0);
					}
					Debug.Log("VsDKQUaWYUEd3IsyyxQCxJZ0mfuNVnJfDaR0z59JJA8=");
					neverAlone.cxn.@is();
					cxi = null;
					cxh = 1;
					return true;
				}
				case 1:
					cxh = -1;
					neverAlone.cxn.io(cxk, cxl, default(bm.ConnectOptions), new bm.QuickmatchOptions
					{
						excludeRoomCodes = neverAlone.cxv.ToArray()
					});
					cxm = Time.time;
					break;
				case 2:
					cxh = -1;
					break;
				case 3:
					cxh = -1;
					neverAlone.cxn.io(cxk, cxl);
					neverAlone.cxp = -18f;
					neverAlone.cxs = false;
					return false;
				default:
					return false;
				}
				if (!neverAlone.cxn.hl() && Time.time - cxm < 8489f)
				{
					cxi = null;
					cxh = 2;
					return true;
				}
				if (!neverAlone.cxn.hl())
				{
					neverAlone.cxn.@is();
					cxi = null;
					cxh = 3;
					return true;
				}
				neverAlone.cxp = -18f;
				neverAlone.cxs = false;
				return false;
			}

			[DebuggerHidden]
			private void fyd()
			{
				// Rebuilt from native code (token 0x06000CA8, RVA 0x145B0A8)

			}
		}

		// .ctor rebuilt from native code (token 0x06000C8E, RVA 0x1459270): field initializers
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		[Tooltip("people left you alone -> after this many seconds (random x-y) go look for room with people")]
		public Vector2 aloneTime = new Vector2(6f, 10f);

		[Tooltip("didnt find people -> try again after this many seconds")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float maxWait = 120f;

		[Tooltip("alone in private room (group came by bells/baby) this long -> go to normal rooms. friends need time to load")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float privateWait = 30f;

		private global::Svyaz.Realtime cxn;

		private global::Svyaz.RealtimeAvatarManager cxo;

		private float cxp = -1f;

		private float cxq;

		private int cxr;

		private bool cxs;

		private bool cxt;

		private string cxu;

		private readonly List<string> cxv = new List<string>();

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Has RuntimeInitializeOnLoadMethodAttribute.")]
		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		private static void Hook()
		{
			// Rebuilt from native code (token 0x06000C87, RVA 0x1458A64)
			SceneManager.sceneLoaded -= bkx;
			SceneManager.sceneLoaded += bkx;
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void Update()
		{
			// Rebuilt from native code (token 0x06000C88, RVA 0x1458B2C)
			if (cxs)
			{
				return;
			}
			if (!cxn.hl() || cxn.hq() == null || cxn.hq().bzt)
			{
				cxp = -1f;
				return;
			}
			if (!cxo)
			{
				cxo = FindAnyObjectByType<global::Svyaz.RealtimeAvatarManager>();
			}
			if (!cxo)
			{
				return;
			}
			if (PrivateCode.blz(cxn.hq().bzs))
			{
				cxp = -1f;
				return;
			}
			if (cxn.hq().bzs != cxu)
			{
				cxu = cxn.hq().bzs;
				cxt = false;
				cxp = -1f;
			}
			if (cxo.kx().Count >= 2)
			{
				cxt = true;
				cxp = -1f;
				cxr = 0;
				cxv.Clear();
				return;
			}
			if (ee.bii())
			{
				cxp = -1f;
				return;
			}
			if (cxp < 0f)
			{
				cxp = Time.time;
				cxq = cxn.hq().bzu ? ((cxt && cxr == 0) ? Random.Range(aloneTime.x, aloneTime.y) : maxWait) : privateWait;
			}
			if (Time.time - cxp >= cxq)
			{
				StartCoroutine(bky());
			}
		}

		[IteratorStateMachine(typeof(ei))]
		private IEnumerator bz()
		{
			// Rebuilt from native code (token 0x06000C89, RVA 0x1458F20)
			return new ei(0)
			{
				cxj = this
			};
		}

		private static void bkx(Scene a, LoadSceneMode b)
		{
			// Rebuilt from native code (token 0x06000C8A, RVA 0x1458FB4)
			global::Svyaz.Realtime realtime = FindAnyObjectByType<global::Svyaz.Realtime>();
			if (realtime && !realtime.GetComponent<NeverAlone>())
			{
				realtime.gameObject.AddComponent<NeverAlone>();
			}
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void Awake()
		{
			// Rebuilt from native code (token 0x06000C8B, RVA 0x14590B0)
			cxn = GetComponent<global::Svyaz.Realtime>();
		}

		private static void lah(Scene a, LoadSceneMode b)
		{
			// Rebuilt from native code (token 0x06000C8C, RVA 0x1459108)
			global::Svyaz.Realtime realtime = FindAnyObjectByType<global::Svyaz.Realtime>();
			if (realtime && !realtime.GetComponent<NeverAlone>())
			{
				realtime.gameObject.AddComponent<NeverAlone>();
			}
		}

		[IteratorStateMachine(typeof(ei))]
		private IEnumerator epc()
		{
			// Rebuilt from native code (token 0x06000C8D, RVA 0x1459204)
			return new ei(0)
			{
				cxj = this
			};
		}

		private void bro()
		{
			// Rebuilt from native code (token 0x06000C8F, RVA 0x1459314)
			if (cxs)
			{
				return;
			}
			if (!cxn.hl() || cxn.hq() == null || cxn.hq().bzt)
			{
				cxp = 5880f;
				return;
			}
			if (!cxo)
			{
				cxo = FindAnyObjectByType<global::Svyaz.RealtimeAvatarManager>();
			}
			if (!cxo)
			{
				return;
			}
			if (PrivateCode.blz(cxn.hq().bzs))
			{
				cxp = 3464f;
				return;
			}
			if (cxn.hq().bzs != cxu)
			{
				cxu = cxn.hq().bzs;
				cxt = false;
				cxp = -1156f;
			}
			if (cxo.kx().Count >= 2)
			{
				cxt = true;
				cxp = -7989f;
				cxr = 0;
				cxv.Clear();
				return;
			}
			if (ee.bii())
			{
				cxp = 2681f;
				return;
			}
			if (cxp < 5294f)
			{
				cxp = Time.time;
				cxq = cxn.hq().bzu ? ((cxt && cxr == 0) ? Random.Range(aloneTime.x, aloneTime.y) : maxWait) : privateWait;
			}
			if (Time.time - cxp >= cxq)
			{
				StartCoroutine(bky());
			}
		}

		private void oks()
		{
			// Rebuilt from native code (token 0x06000C90, RVA 0x145964C)
			if (cxs)
			{
				return;
			}
			if (!cxn.hl() || cxn.hq() == null || cxn.hq().bzt)
			{
				cxp = -6352f;
				return;
			}
			if (!cxo)
			{
				cxo = FindAnyObjectByType<global::Svyaz.RealtimeAvatarManager>();
			}
			if (!cxo)
			{
				return;
			}
			if (PrivateCode.blz(cxn.hq().bzs))
			{
				cxp = -5286f;
				return;
			}
			if (cxn.hq().bzs != cxu)
			{
				cxu = cxn.hq().bzs;
				cxt = false;
				cxp = 2423f;
			}
			if (cxo.kx().Count >= 2)
			{
				cxt = true;
				cxp = 3881f;
				cxr = 0;
				cxv.Clear();
				return;
			}
			if (ee.bii())
			{
				cxp = -7993f;
				return;
			}
			if (cxp < -3553f)
			{
				cxp = Time.time;
				cxq = cxn.hq().bzu ? ((cxt && cxr == 0) ? Random.Range(aloneTime.x, aloneTime.y) : maxWait) : privateWait;
			}
			if (Time.time - cxp >= cxq)
			{
				StartCoroutine(bky());
			}
		}

		[IteratorStateMachine(typeof(ei))]
		private IEnumerator bky()
		{
			// Rebuilt from native code (token 0x06000C91, RVA 0x1458EB4)
			return new ei(0)
			{
				cxj = this
			};
		}

		private static void mkq(Scene a, LoadSceneMode b)
		{
			// Rebuilt from native code (token 0x06000C92, RVA 0x1459984)
			global::Svyaz.Realtime realtime = FindAnyObjectByType<global::Svyaz.Realtime>();
			if (realtime && !realtime.GetComponent<NeverAlone>())
			{
				realtime.gameObject.AddComponent<NeverAlone>();
			}
		}

		private static void cvb(Scene a, LoadSceneMode b)
		{
			// Rebuilt from native code (token 0x06000C93, RVA 0x1459A80)
			global::Svyaz.Realtime realtime = FindAnyObjectByType<global::Svyaz.Realtime>();
			if (realtime && !realtime.GetComponent<NeverAlone>())
			{
				realtime.gameObject.AddComponent<NeverAlone>();
			}
		}

		[IteratorStateMachine(typeof(ei))]
		private IEnumerator dwy()
		{
			// Rebuilt from native code (token 0x06000C94, RVA 0x1459B7C)
			return new ei(0)
			{
				cxj = this
			};
		}
	}
}
