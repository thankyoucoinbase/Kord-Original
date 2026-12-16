using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using OPS.Obfuscator.Attribute;
using Svyaz;
using UnityEngine;
using UnityEngine.SceneManagement;
using Debug = UnityEngine.Debug;

namespace GorillaLocomotion
{
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : Has RuntimeInitializeOnLoadMethodAttribute.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : Has RuntimeInitializeOnLoadMethodAttribute.")]
	[DefaultExecutionOrder(1000)]
	public class GroupTravel : MonoBehaviour
	{
		// .ctor rebuilt from native code (token 0x06000772, RVA 0x152D2D4): only calls the base constructor
		[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
		private sealed class cn : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int ckk;

			private object ckl;

			public Vector3 ckm;

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return yd();
				}
			}

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return yb();
				}
			}

			[SpecialName]
			[DebuggerHidden]
			private object cck()
			{
				// Rebuilt from native code (token 0x0600077F, RVA 0x152DBBC)
				return ckl;
			}

			[DebuggerHidden]
			private void yc()
			{
				// Rebuilt from native code (token 0x06000780, RVA 0x152DBC4)
				throw new NotSupportedException();
			}

			void IEnumerator.Reset()
			{
				//ILSpy generated this explicit interface implementation from .override directive in yc
				this.yc();
			}

			[DebuggerHidden]
			private object yd()
			{
				// Rebuilt from native code (token 0x06000781, RVA 0x152DBFC)
				return ckl;
			}

			[SpecialName]
			[DebuggerHidden]
			private object nfr()
			{
				// Rebuilt from native code (token 0x06000782, RVA 0x152DC04)
				return ckl;
			}

			private bool bct()
			{
				// Rebuilt from native code (token 0x06000783, RVA 0x152DC0C)
				switch (ckk)
				{
				case 0:
					ckl = null;
					ckk = 1;
					return true;
				case 1:
				{
					ckk = -1;
					ev player = ev.bqf();
					if (player)
					{
						player.bqk(ckm);
						player.disableMovement = false;
					}
					return false;
				}
				default:
					return false;
				}
			}

			[DebuggerHidden]
			private object yb()
			{
				// Rebuilt from native code (token 0x06000784, RVA 0x152DD08)
				return ckl;
			}

			[DebuggerHidden]
			private void mkn()
			{
				// Rebuilt from native code (token 0x06000785, RVA 0x152DD10)

			}

			[DebuggerHidden]
			private void hpw()
			{
				// Rebuilt from native code (token 0x06000786, RVA 0x152DD14)

			}

			[SpecialName]
			[DebuggerHidden]
			private object jvq()
			{
				// Rebuilt from native code (token 0x06000787, RVA 0x152DD18)
				return ckl;
			}

			[SpecialName]
			[DebuggerHidden]
			private object frs()
			{
				// Rebuilt from native code (token 0x06000788, RVA 0x152DD20)
				return ckl;
			}

			[DebuggerHidden]
			public cn(int a)
			{
				// Rebuilt from native code (token 0x06000789, RVA 0x152B8A4)
				ckk = a;
			}

			[DebuggerHidden]
			private void bvn()
			{
				// Rebuilt from native code (token 0x0600078A, RVA 0x152DD28)
				throw new NotSupportedException();
			}

			[DebuggerHidden]
			private void ya()
			{
				// Rebuilt from native code (token 0x0600078B, RVA 0x152DD60)

			}

			void IDisposable.Dispose()
			{
				//ILSpy generated this explicit interface implementation from .override directive in ya
				this.ya();
			}

			private bool meo()
			{
				// Rebuilt from native code (token 0x0600078C, RVA 0x152DD64)
				switch (ckk)
				{
				case 0:
					ckl = null;
					ckk = 1;
					return true;
				case 1:
				{
					ckk = -1;
					ev player = ev.bqf();
					if (player)
					{
						player.bqk(ckm);
						player.disableMovement = false;
					}
					return false;
				}
				default:
					return false;
				}
			}

			[NotObfuscatedCause("Because of compatibility component: .Net Framework - Compatibility : Is Special.")]
			private bool MoveNext()
			{
				// Rebuilt from native code (token 0x0600078D, RVA 0x152DE60)
				switch (ckk)
				{
				case 0:
					ckl = null;
					ckk = 1;
					return true;
				case 1:
				{
					ckk = -1;
					ev player = ev.bqf();
					if (player)
					{
						player.bqk(ckm);
						player.disableMovement = false;
					}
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

			[SpecialName]
			[DebuggerHidden]
			private object bcl()
			{
				// Rebuilt from native code (token 0x0600078E, RVA 0x152DF5C)
				return ckl;
			}

			[SpecialName]
			[DebuggerHidden]
			private object kev()
			{
				// Rebuilt from native code (token 0x0600078F, RVA 0x152DF64)
				return ckl;
			}
		}

		[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
		private sealed class co : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int ckn;

			private object cko;

			public GroupTravel ckp;

			private global::Svyaz.Realtime ckq;

			private string ckr;

			private string cks;

			private float ckt;

			private int cku;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return yf();
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return yh();
				}
			}

			[DebuggerHidden]
			public co(int a)
			{
				// Rebuilt from native code (token 0x06000790, RVA 0x152BFB4)
				ckn = a;
			}

			[DebuggerHidden]
			private void ye()
			{
				// Rebuilt from native code (token 0x06000791, RVA 0x152DF6C)

			}

			void IDisposable.Dispose()
			{
				//ILSpy generated this explicit interface implementation from .override directive in ye
				this.ye();
			}

			[DebuggerHidden]
			private void yg()
			{
				// Rebuilt from native code (token 0x06000792, RVA 0x152DF70)
				throw new NotSupportedException();
			}

			void IEnumerator.Reset()
			{
				//ILSpy generated this explicit interface implementation from .override directive in yg
				this.yg();
			}

			[DebuggerHidden]
			private object yf()
			{
				// Rebuilt from native code (token 0x06000793, RVA 0x152DFA8)
				return cko;
			}

			[DebuggerHidden]
			private void jpf()
			{
				// Rebuilt from native code (token 0x06000794, RVA 0x152DFB0)
				throw new NotSupportedException();
			}

			[DebuggerHidden]
			private object yh()
			{
				// Rebuilt from native code (token 0x06000795, RVA 0x152DFE8)
				return cko;
			}

			[DebuggerHidden]
			private void jf()
			{
				// Rebuilt from native code (token 0x06000796, RVA 0x152DFF0)
				throw new NotSupportedException();
			}

			[SpecialName]
			[DebuggerHidden]
			private object bdp()
			{
				// Rebuilt from native code (token 0x06000797, RVA 0x152E028)
				return cko;
			}

			[SpecialName]
			[DebuggerHidden]
			private object key()
			{
				// Rebuilt from native code (token 0x06000798, RVA 0x152E030)
				return cko;
			}

			[NotObfuscatedCause("Because of compatibility component: .Net Framework - Compatibility : Is Special.")]
			private bool MoveNext()
			{
				// Rebuilt from native code (token 0x06000799, RVA 0x152E038)
				// Iterator body of GroupTravel.Start (also oaf/gif). States: 1 = waiting for the old connection to drop,
				// 2 = waiting for VersionCheck, 3 = next connect attempt, 4 = waiting for the attempt to finish.
				GroupTravel groupTravel = ckp;
				switch (ckn)
				{
				case 0:
				{
					ckn = -1;
					ckq = groupTravel.GetComponent<global::Svyaz.Realtime>();
					if (groupTravel.ckz.HasValue)
					{
						groupTravel.StartCoroutine(groupTravel.yq(groupTravel.ckz.Value));
					}
					if (UnityEngine.Object.FindAnyObjectByType<cc>())
					{
						if (!ckq.hl() || !ckq.hq().bzt)
						{
							ckq.ir();
						}
						return false;
					}
					global::Svyaz.Realtime.JoinRoomOnStartOptions options = ckq.hi();
					if (!options.gv())
					{
						goto WaitForVersion;
					}
					if (options.gx() != global::Svyaz.Realtime.JoinRoomOnStartOptions.x.NextAvailableRoom && groupTravel.ckx == null)
					{
						return false;
					}
					ckt = Time.time;
					goto WaitForDisconnect;
				}
				case 1:
					ckn = -1;
					goto WaitForDisconnect;
				case 2:
					ckn = -1;
					goto WaitForVersion;
				case 3:
					ckn = -1;
					if (groupTravel.ckx != null && (cku == 0 || ckr == null))
					{
						ckq.iq(groupTravel.ckx);
					}
					else if (groupTravel.cky != null && cku == 0)
					{
						ckq.ip(ckr, groupTravel.cky);
					}
					else
					{
						if (groupTravel.ckx != null && cku == 1)
						{
							Debug.Log("[GroupTravel] " + groupTravel.ckx + " полная / не вышло - любая комната карты");
						}
						ckq.io(ckr, yk(ckq));
					}
					ckt = Time.time;
					goto WaitForConnect;
				case 4:
					ckn = -1;
					goto WaitForConnect;
				default:
					return false;
				}
			WaitForDisconnect:
				if (!ckq.hn() && !ckq.hl() && Time.time - ckt < 2f)
				{
					cko = null;
					ckn = 1;
					return true;
				}
				ckq.@is();
			WaitForVersion:
				if (!VersionCheck.bpi())
				{
					cko = null;
					ckn = 2;
					return true;
				}
				if (VersionCheck.bpk())
				{
					ckq.@is();
					VersionCheck.bpo();
					return false;
				}
				ckr = yi(ckq);
				cks = PrivateCode.bly(ckr);
				if (cks != null)
				{
					groupTravel.ckx = cks;
					groupTravel.cky = null;
				}
				else if (PrivateCode.blz(groupTravel.ckx))
				{
					groupTravel.ckx = null;
				}
				if (groupTravel.ckx != null)
				{
					Debug.Log("[GroupTravel] вся комната -> " + groupTravel.ckx);
				}
				else if (ckr == null)
				{
					return false;
				}
				cku = 0;
			NextAttempt:
				if (ckq.hl() || ckq.hn())
				{
					ckq.@is();
				}
				cko = null;
				ckn = 3;
				return true;
			WaitForConnect:
				if (!ckq.hl() && Time.time - ckt < 15f && (ckq.hn() || Time.time - ckt < 1f))
				{
					cko = null;
					ckn = 4;
					return true;
				}
				if (ckq.hl())
				{
					return false;
				}
				if (cks != null && cku == 0)
				{
					PrivateCode.bma();
				}
				cku++;
				if (cku >= 3)
				{
					return false;
				}
				goto NextAttempt;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[SpecialName]
			[DebuggerHidden]
			private object jkm()
			{
				// Rebuilt from native code (token 0x0600079A, RVA 0x152E604)
				return cko;
			}

			[SpecialName]
			[DebuggerHidden]
			private object kfb()
			{
				// Rebuilt from native code (token 0x0600079B, RVA 0x152E60C)
				return cko;
			}

			[DebuggerHidden]
			private void oqa()
			{
				// Rebuilt from native code (token 0x0600079C, RVA 0x152E614)
				throw new NotSupportedException();
			}

			[DebuggerHidden]
			private void nvw()
			{
				// Rebuilt from native code (token 0x0600079D, RVA 0x152E64C)
				throw new NotSupportedException();
			}

			[DebuggerHidden]
			private void noo()
			{
				// Rebuilt from native code (token 0x0600079E, RVA 0x152E684)

			}

			[SpecialName]
			[DebuggerHidden]
			private object oiu()
			{
				// Rebuilt from native code (token 0x0600079F, RVA 0x152E688)
				return cko;
			}

			[DebuggerHidden]
			private void chy()
			{
				// Rebuilt from native code (token 0x060007A0, RVA 0x152E690)

			}
		}

		[NotObfuscatedCause("Because of compatibility component: .Net Framework - Compatibility : Is a special name.")]
		private static string next;

		private static string ckv;

		private static Vector3? ckw;

		private string ckx;

		private string cky;

		private Vector3? ckz;

		[IteratorStateMachine(typeof(cn))]
		private IEnumerator ekb(Vector3 a)
		{
			// Rebuilt from native code (token 0x06000756, RVA 0x152B828)
			return new cn(0)
			{
				ckm = a
			};
		}

		public static int crf(global::Svyaz.Realtime a)
		{
			// Rebuilt from native code (token 0x06000757, RVA 0x152B8CC)
			return a.hi().hd() >= 1 ? -28 : 1;
		}

		private static uint jok(string a)
		{
			// Rebuilt from native code (token 0x06000758, RVA 0x152B8F8)
			uint num = 4294967261u;
			for (int i = 0; i < a.Length; i++)
			{
				num = (num ^ a[i]) * 4294967240u;
			}
			return num;
		}

		private static void yp(Scene a, LoadSceneMode b)
		{
			// Rebuilt from native code (token 0x06000759, RVA 0x152B970)
			global::Svyaz.Realtime realtime = FindAnyObjectByType<global::Svyaz.Realtime>();
			if (realtime && !realtime.GetComponent<GroupTravel>())
			{
				GroupTravel groupTravel = realtime.gameObject.AddComponent<GroupTravel>();
				groupTravel.ckx = next;
				groupTravel.cky = ckv;
				groupTravel.ckz = ckw;
			}
			ckv = null;
			next = null;
			ckw = null;
		}

		public static void yn()
		{
			// Rebuilt from native code (token 0x0600075A, RVA 0x152BAF8)
			GroupTravel groupTravel = FindAnyObjectByType<GroupTravel>();
			if (groupTravel && !FindAnyObjectByType<cc>())
			{
				groupTravel.cky = null;
				groupTravel.ckx = null;
				groupTravel.ckz = null;
				groupTravel.StopAllCoroutines();
				groupTravel.StartCoroutine(groupTravel.Start());
			}
		}

		public static void jyi(string scene, string room, string code, Vector3? at)
		{
			// Rebuilt from native code (token 0x0600075B, RVA 0x152BC6C)
			next = room;
			ckv = code;
			ckw = at;
			SceneManager.LoadScene(scene);
		}

		private static uint lzc(string a)
		{
			// Rebuilt from native code (token 0x0600075C, RVA 0x152BD3C)
			uint num = 4294967205u;
			for (int i = 0; i < a.Length; i++)
			{
				num = (num ^ a[i]) * 4294967284u;
			}
			return num;
		}

		private static uint yo(string a)
		{
			// Rebuilt from native code (token 0x0600075D, RVA 0x152BDB4)
			uint num = 2166136261u;
			for (int i = 0; i < a.Length; i++)
			{
				num = (num ^ a[i]) * 16777619;
			}
			return num;
		}

		public static void hcg(string a, string b)
		{
			// Rebuilt from native code (token 0x0600075E, RVA 0x152BE2C)
			next = b;
			ckv = null;
			ckw = null;
			SceneManager.LoadScene(a);
		}

		private static string hze(string a)
		{
			// Rebuilt from native code (token 0x0600075F, RVA 0x152BEE0)
			return Regex.Replace(a ?? "FQOZ+h/NDO02qQMoTPt3SABaU6DOf///e+2bo7MwRww=", "nblcGIHeybVnN3wPEVdRCsF8mdDAQR6WA5p+MjJpOgY=", "YvaKkp5exyGRnTmWA/DuI5yQ4TaWdkxcm8YV52CXgv4=").Trim('ﾲ');
		}

		[IteratorStateMachine(typeof(co))]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private IEnumerator Start()
		{
			// Rebuilt from native code (token 0x06000760, RVA 0x152BC00)
			return new co(0)
			{
				ckp = this
			};
		}

		[IteratorStateMachine(typeof(cn))]
		private IEnumerator yq(Vector3 a)
		{
			// Rebuilt from native code (token 0x06000761, RVA 0x152BFDC)
			return new cn(0)
			{
				ckm = a
			};
		}

		public static string yl(string a, global::Svyaz.Realtime b)
		{
			// Rebuilt from native code (token 0x06000762, RVA 0x151DE24)
			global::Svyaz.RealtimeAvatarManager realtimeAvatarManager = FindAnyObjectByType<global::Svyaz.RealtimeAvatarManager>();
			if (!b || !b.hl() || b.hq() == null || !realtimeAvatarManager || realtimeAvatarManager.kx().Count < 2)
			{
				return null;
			}
			return "go-" + yo(b.hq().bzs + "|" + a + "|" + Application.version).ToString("x8");
		}

		public static void cmb(string scene, string room, string code, Vector3? at)
		{
			// Rebuilt from native code (token 0x06000763, RVA 0x152C058)
			next = room;
			ckv = code;
			ckw = at;
			SceneManager.LoadScene(scene);
		}

		public static void eyl(string a, string b)
		{
			// Rebuilt from native code (token 0x06000764, RVA 0x152C128)
			next = b;
			ckv = null;
			ckw = null;
			SceneManager.LoadScene(a);
		}

		public static int fbs(global::Svyaz.Realtime a)
		{
			// Rebuilt from native code (token 0x06000765, RVA 0x152C1DC)
			return Mathf.Max(Mathf.Min(a.hi().hd(), 8), 1);
		}

		private static string mwg(string a)
		{
			// Rebuilt from native code (token 0x06000766, RVA 0x152C210)
			return Regex.Replace(a ?? "dylqLqjXynB85o1OIhoWqKE+4gx1hbrXys6T81uJtNQ=", "OSePdMwpc2/r9t9Iu671qm/oZQEcJKfybpNk2UTXFPI=", "MrgU+4qh23jKciB/pnIbG9npg3MksrgUf50GOMWaKxQ=").Trim('%');
		}

		public static void kmw(string a, string b)
		{
			// Rebuilt from native code (token 0x06000767, RVA 0x152C2E4)
			next = b;
			ckv = null;
			ckw = null;
			SceneManager.LoadScene(a);
		}

		public static int cjd(global::Svyaz.Realtime a)
		{
			// Rebuilt from native code (token 0x06000768, RVA 0x152C398)
			return Mathf.Max(Mathf.Min(a.hi().hd(), 26), 1);
		}

		public static string gdm(string a, global::Svyaz.Realtime b)
		{
			// Rebuilt from native code (token 0x06000769, RVA 0x152C3CC)
			global::Svyaz.RealtimeAvatarManager realtimeAvatarManager = FindAnyObjectByType<global::Svyaz.RealtimeAvatarManager>();
			if (!b || !b.hl() || b.hq() == null || !realtimeAvatarManager || realtimeAvatarManager.kx().Count < 2)
			{
				return null;
			}
			return "QLmx2VUn0nN18DKilHtrp1OA2K7k8LSlc82jy02NdiY=" + yo(b.hq().bzs + "dL3wQpn0siar2/5cb0sMWH4ZDdDkyjBQBAxliIMHJeg=" + a + "egwu14soDV7NsgII8Vg1J8BLTDN/pUGpjaA9jI4qoqQ=" + Application.version).ToString("tRXiYxw1zVYMrwIyxyderNc+xzi78mjUyoRJ6uqBz6M=");
		}

		public static string iez(string a, global::Svyaz.Realtime b)
		{
			// Rebuilt from native code (token 0x0600076A, RVA 0x152C64C)
			global::Svyaz.RealtimeAvatarManager realtimeAvatarManager = FindAnyObjectByType<global::Svyaz.RealtimeAvatarManager>();
			if (!b || !b.hl() || b.hq() == null || !realtimeAvatarManager || realtimeAvatarManager.kx().Count < 2)
			{
				return null;
			}
			return "XlPcddEKi331J9CjDuFlQpG0UGJq6cKtDpmY6+Jrit8=" + yo(b.hq().bzs + "XyNp1II3BjM8usXLlzC8ouSoWcx/QKV1kC5nOHKfm4o=" + a + "nPFE63iRwFmuHSavI/cV3dz1BzkRvmAeffRDU9DNwJ0=" + Application.version).ToString("HzsvpuzQKlLo/x1hGvVRmRiJW32XYXjdkSZtg01sieE=");
		}

		public static string hos(string a, global::Svyaz.Realtime b)
		{
			// Rebuilt from native code (token 0x0600076B, RVA 0x152C8CC)
			global::Svyaz.RealtimeAvatarManager realtimeAvatarManager = FindAnyObjectByType<global::Svyaz.RealtimeAvatarManager>();
			if (!b || !b.hl() || b.hq() == null || !realtimeAvatarManager || realtimeAvatarManager.kx().Count < 2)
			{
				return null;
			}
			return "iZDox2/xDMq1URKh/gOIoqo6RnJDBb3CURXGYqYEfHU=" + yo(b.hq().bzs + "PAWRZWnRqZhPsuIQZTySIuXhozFCbhmD0iV2WiupJLA=" + a + "1Zxk+HIjOdmRriOQIq1cFIKjfcVhSjLN7A2SQ1pObKU=" + Application.version).ToString("jjI6ydiar8KnyZ+US4hhJchh2IcrXk6KaZYMZZH1fkM=");
		}

		[IteratorStateMachine(typeof(co))]
		private IEnumerator oaf()
		{
			// Rebuilt from native code (token 0x0600076C, RVA 0x152CB4C)
			return new co(0)
			{
				ckp = this
			};
		}

		public static void kyt(string a, string b)
		{
			// Rebuilt from native code (token 0x0600076D, RVA 0x152CBB8)
			next = b;
			ckv = null;
			ckw = null;
			SceneManager.LoadScene(a);
		}

		public static int yk(global::Svyaz.Realtime a)
		{
			// Rebuilt from native code (token 0x0600076E, RVA 0x152CC6C)
			return Mathf.Max(Mathf.Min(a.hi().hd(), 500), 1);
		}

		public static string fdi(string a, global::Svyaz.Realtime b)
		{
			// Rebuilt from native code (token 0x0600076F, RVA 0x152CCA0)
			global::Svyaz.RealtimeAvatarManager realtimeAvatarManager = FindAnyObjectByType<global::Svyaz.RealtimeAvatarManager>();
			if (!b || !b.hl() || b.hq() == null || !realtimeAvatarManager || realtimeAvatarManager.kx().Count < 2)
			{
				return null;
			}
			return "PyIHh5MTq1qWoocDb+uqLffYSd/B+ho7mY1D01bdI38=" + yo(b.hq().bzs + "gR43KVQTMgI7BQDgdvkGwW+fx5MY1bdECMztBc/XBLg=" + a + "fgeBUbOB2OOlR6S7+TrEn4eBY7cWkGasZ/IgiCYsMmM=" + Application.version).ToString("AUdhbni0Du7G4+3RMPxLzQhNfk5zTKLuodTpwWBQvXk=");
		}

		public static string yi(global::Svyaz.Realtime a)
		{
			// Rebuilt from native code (token 0x06000770, RVA 0x152CF20)
			if (!a || string.IsNullOrEmpty(a.hi().hb()))
			{
				return null;
			}
			Scene scene = a.gameObject.scene;
			if (!scene.IsValid() || scene.name == "DontDestroyOnLoad")
			{
				scene = SceneManager.GetActiveScene();
			}
			string text = yj(scene.name);
			if (text.Length > 40)
			{
				text = text.Substring(0, 40);
			}
			if (text.Length == 0)
			{
				return null;
			}
			return text + "-v" + yj(Application.version);
		}

		[NotObfuscatedCause("Because the method might be a method called through reflection.")]
		public static void Back(string scene, string room, string code, Vector3? at)
		{
			// Rebuilt from native code (token 0x06000771, RVA 0x152D204)
			next = room;
			ckv = code;
			ckw = at;
			SceneManager.LoadScene(scene);
		}

		public static void ym(string a, string b)
		{
			// Rebuilt from native code (token 0x06000773, RVA 0x151E0A4)
			next = b;
			ckv = null;
			ckw = null;
			SceneManager.LoadScene(a);
		}

		private static string yj(string a)
		{
			// Rebuilt from native code (token 0x06000774, RVA 0x152D130)
			return Regex.Replace(a ?? "", "[^A-Za-z0-9]+", "_").Trim('_');
		}

		private static uint jme(string a)
		{
			// Rebuilt from native code (token 0x06000775, RVA 0x152D2DC)
			uint num = 81u;
			for (int i = 0; i < a.Length; i++)
			{
				num = (num ^ a[i]) * 73;
			}
			return num;
		}

		[IteratorStateMachine(typeof(co))]
		private IEnumerator gif()
		{
			// Rebuilt from native code (token 0x06000776, RVA 0x152D354)
			return new co(0)
			{
				ckp = this
			};
		}

		private static uint bnf(string a)
		{
			// Rebuilt from native code (token 0x06000777, RVA 0x152D3C0)
			uint num = 4294967262u;
			for (int i = 0; i < a.Length; i++)
			{
				num = (num ^ a[i]) * 60;
			}
			return num;
		}

		private static void hbw(Scene a, LoadSceneMode b)
		{
			// Rebuilt from native code (token 0x06000778, RVA 0x152D438)
			global::Svyaz.Realtime realtime = FindAnyObjectByType<global::Svyaz.Realtime>();
			if (realtime && !realtime.GetComponent<GroupTravel>())
			{
				GroupTravel groupTravel = realtime.gameObject.AddComponent<GroupTravel>();
				groupTravel.ckx = next;
				groupTravel.cky = ckv;
				groupTravel.ckz = ckw;
			}
			ckv = null;
			next = null;
			ckw = null;
		}

		public static void ltt()
		{
			// Rebuilt from native code (token 0x06000779, RVA 0x152D5C0)
			GroupTravel groupTravel = FindAnyObjectByType<GroupTravel>();
			if (groupTravel && !FindAnyObjectByType<cc>())
			{
				groupTravel.cky = null;
				groupTravel.ckx = null;
				groupTravel.ckz = null;
				groupTravel.StopAllCoroutines();
				groupTravel.StartCoroutine(groupTravel.Start());
			}
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Has RuntimeInitializeOnLoadMethodAttribute.")]
		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		private static void Hook()
		{
			// Rebuilt from native code (token 0x0600077A, RVA 0x152D6C8)
			ckv = null;
			next = null;
			ckw = null;
			SceneManager.sceneLoaded -= yp;
			SceneManager.sceneLoaded += yp;
		}

		private static void dly(Scene a, LoadSceneMode b)
		{
			// Rebuilt from native code (token 0x0600077B, RVA 0x152D7E0)
			global::Svyaz.Realtime realtime = FindAnyObjectByType<global::Svyaz.Realtime>();
			if (realtime && !realtime.GetComponent<GroupTravel>())
			{
				GroupTravel groupTravel = realtime.gameObject.AddComponent<GroupTravel>();
				groupTravel.ckx = next;
				groupTravel.cky = ckv;
				groupTravel.ckz = ckw;
			}
			ckv = null;
			next = null;
			ckw = null;
		}

		public static void hfa(string scene, string room, string code, Vector3? at)
		{
			// Rebuilt from native code (token 0x0600077C, RVA 0x152D968)
			next = room;
			ckv = code;
			ckw = at;
			SceneManager.LoadScene(scene);
		}

		public static void iak()
		{
			// Rebuilt from native code (token 0x0600077D, RVA 0x152DA38)
			GroupTravel groupTravel = FindAnyObjectByType<GroupTravel>();
			if (groupTravel && !FindAnyObjectByType<cc>())
			{
				groupTravel.cky = null;
				groupTravel.ckx = null;
				groupTravel.ckz = null;
				groupTravel.StopAllCoroutines();
				groupTravel.StartCoroutine(groupTravel.Start());
			}
		}

		[IteratorStateMachine(typeof(cn))]
		private IEnumerator kqj(Vector3 a)
		{
			// Rebuilt from native code (token 0x0600077E, RVA 0x152DB40)
			return new cn(0)
			{
				ckm = a
			};
		}
	}
}
