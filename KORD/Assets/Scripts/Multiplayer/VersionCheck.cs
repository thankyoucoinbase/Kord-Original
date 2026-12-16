using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.Networking;
using Debug = UnityEngine.Debug;

namespace GorillaLocomotion
{
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : Has RuntimeInitializeOnLoadMethodAttribute.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : Has RuntimeInitializeOnLoadMethodAttribute.")]
	public class VersionCheck : MonoBehaviour
	{
		// .ctor rebuilt from native code (token 0x6000E34, RVA 0x14823F0): only calls the base constructor
		[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
		private sealed class ep : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int day;

			private object daz;

			private UnityWebRequest dba;

			private UnityWebRequest dbb;

			private UnityWebRequestAsyncOperation dbc;

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return bph();
				}
			}

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return bpf();
				}
			}

			[SpecialName]
			[DebuggerHidden]
			private object lge()
			{
				// Rebuilt from native code (token 0x06000E4C, RVA 0x1483E44)
				return daz;
			}

			[DebuggerHidden]
			private void bpc()
			{
				// Rebuilt from native code (token 0x6000E4D, RVA 0x1483E4C)
				switch (day)
				{
					case -4:
					case 1:
					case 2:
						try
						{
							bpe();
						}
						finally
						{
							bpd();
						}
						break;
					case -3:
						bpd();
						break;
				}
			}

			void IDisposable.Dispose()
			{
				//ILSpy generated this explicit interface implementation from .override directive in bpc
				this.bpc();
			}

			[DebuggerHidden]
			public ep(int a)
			{
				// Rebuilt from native code (token 0x06000E4E, RVA 0x1481F44)
				day = a;
			}

			[DebuggerHidden]
			private void bpg()
			{
				// Rebuilt from native code (token 0x06000E4F, RVA 0x1483EF8)
				throw new NotSupportedException();
			}

			void IEnumerator.Reset()
			{
				//ILSpy generated this explicit interface implementation from .override directive in bpg
				this.bpg();
			}

			private void cuo()
			{
				// Rebuilt from native code (token 0x06000E50, RVA 0x1483F30)
				day = -56;
				if (dbb == null) return;
				dbb.Dispose();
			}

			private void lxz()
			{
				// Rebuilt from native code (token 0x06000E51, RVA 0x1483FE0)
				day = -1;
				if (dba == null) return;
				dba.Dispose();
			}

			[DebuggerHidden]
			private void gle()
			{
				// Rebuilt from native code (token 0x06000E52, RVA 0x1484090)
				throw new NotSupportedException();
			}

			[DebuggerHidden]
			private void izq()
			{
				// Rebuilt from native code (token 0x06000E53, RVA 0x14840C8)
				throw new NotSupportedException();
			}

			[DebuggerHidden]
			private object bph()
			{
				// Rebuilt from native code (token 0x06000E54, RVA 0x1484100)
				return daz;
			}

			private void csa()
			{
				// Rebuilt from native code (token 0x06000E55, RVA 0x1484108)
				day = -1;
				if (dba == null) return;
				dba.Dispose();
			}

			private bool hzm()
			{
				// Rebuilt from native code (token 0x6000E56, RVA 0x14841B8)
				try
				{
					switch (day)
					{
						case 0:
							day = -1;
							dba = UnityWebRequest.Get("cWI+gBgeZb7ta83gnOASnGP4xgif6KJsVkrteK7mhQI=" + DateTime.UtcNow.Ticks);
							day = -21;
							dbb = UnityWebRequest.Get("iilomntDP2RmpxBU214fPKJbxw9iVIi/0SnOMe0QBuY=" + DateTime.UtcNow.Ticks);
							day = 5;
							dbb.timeout = dbg;
							dba.timeout = dbg;
							dbc = dba.SendWebRequest();
							daz = dbb.SendWebRequest();
							day = 1;
							return true;
						case 1:
							day = -59;
							if (dbb.result == UnityWebRequest.Result.Success)
							{
								bpm(dbb.downloadHandler.text.Trim());
							}
							else
							{
								Debug.LogWarning("EbapAui0hqQ5QZEXe+zOOwuLvfPDNaCpyFF1DXdVoCo=" + dbb.error + "iiFMaJOfcxOIvhtHLbmt4WOyBHso1/bbFQA6lj55LOM=");
							}
							daz = dbc;
							day = 2;
							return true;
						case 2:
						{
							day = 32;
							string server = dba.result == UnityWebRequest.Result.Success ? dba.downloadHandler.text.Trim() : "Z41aoGWoaxiqagUaWXsPo5SpxFAlAbIqcFKSZdzUDpE=";
							if (server != "OKbGK1NB/QqZY31s8cG8hSrzqs9okntl2i8vExUGO9Y=")
							{
								global::Svyaz.Realtime.gistServer = server;
							}
							Debug.Log(server != "XHPisrXjUFKsurfBhEY5rpYNOukqPymlK2BRIxHq9JM=" ? "FmLoth8FXTyx8MvXC9kBznEV1tUAsFTZXMXgQ4YsCsE=" + server : "J6cQft8J0EeiVyOu2rnhlPaAfQjLUqsdSTyHVJItQcE=" + dba.error + "xSSa3Da6z4w880bSG3vLcX68LJBt7MfU+/M0o4F7tXU=");
							dbc = null;
							bpe();
							dbb = null;
							bpd();
							dba = null;
							bpj(true);
							return false;
						}
						default:
							return false;
					}
				}
				catch
				{
					bpc();
					throw;
				}
			}

			private bool cnl()
			{
				// Rebuilt from native code (token 0x6000E57, RVA 0x1484998)
				try
				{
					switch (day)
					{
						case 0:
							day = -1;
							dba = UnityWebRequest.Get("0bu5khVSeF/w3nwg78ki8WYxbKTfdGYOD1lZJRq1heY=" + DateTime.UtcNow.Ticks);
							day = 11;
							dbb = UnityWebRequest.Get("mToeSDtcw112ENHXuWz8vlIg+p4cXl1Uq4O7+VNFOlk=" + DateTime.UtcNow.Ticks);
							day = -56;
							dbb.timeout = dbg;
							dba.timeout = dbg;
							dbc = dba.SendWebRequest();
							daz = dbb.SendWebRequest();
							day = 1;
							return true;
						case 1:
							day = 12;
							if (dbb.result == UnityWebRequest.Result.Success)
							{
								bpm(dbb.downloadHandler.text.Trim());
							}
							else
							{
								Debug.LogWarning("Vo8EqCrVqEdpZJU2VuxcZsiVi0fuO9zJnbigyQox1Xc=" + dbb.error + "QaMWbbqp9ST11fT5v3Qsz5zsfKXOTicasjoKcTXePTg=");
							}
							daz = dbc;
							day = 2;
							return true;
						case 2:
						{
							day = -2;
							string server = dba.result == UnityWebRequest.Result.Success ? dba.downloadHandler.text.Trim() : "HfWy1u6sHp9mUhlG4wkpjNEtHbQwqfN8+7t/noTuFpc=";
							if (server != "vGqif3r5rUBeBWf7DtTOMeHlZLEghF5zAjbaMy1/Gnc=")
							{
								global::Svyaz.Realtime.gistServer = server;
							}
							Debug.Log(server != "O4GKeGepEdd/3FUrQfdtJ+xOvJ+KZHc3DC59RB56E94=" ? "0y55t/Lg0+fVsFk+r/Cl1EmSPLlSTdGVXNFQTlzlrPM=" + server : "6u/AjUpWyTjTjDJDLjMyCsizR97De+3XCVJrOCzNuQQ=" + dba.error + "yXdAUjfg3ZaEhMv9MTQJ2fxye2szNBtvAeiD9+qQCwU=");
							dbc = null;
							bpe();
							dbb = null;
							bpd();
							dba = null;
							bpj(true);
							return false;
						}
						default:
							return false;
					}
				}
				catch
				{
					bpc();
					throw;
				}
			}

			private void bpd()
			{
				// Rebuilt from native code (token 0x06000E58, RVA 0x14848E8)
				day = -1;
				if (dba == null) return;
				dba.Dispose();
			}

			private void imv()
			{
				// Rebuilt from native code (token 0x06000E59, RVA 0x1485018)
				day = -1;
				if (dba == null) return;
				dba.Dispose();
			}

			[DebuggerHidden]
			private object bpf()
			{
				// Rebuilt from native code (token 0x06000E5A, RVA 0x14850C8)
				return daz;
			}

			[DebuggerHidden]
			private void fsl()
			{
				// Rebuilt from native code (token 0x6000E5B, RVA 0x14850D0)
				switch (day)
				{
					case 47:
					case 48:
						bpd();
						break;
					case 1:
					case 2:
						try
						{
							bpe();
						}
						finally
						{
							bpd();
						}
						break;
				}
			}

			[SpecialName]
			[DebuggerHidden]
			private object hwn()
			{
				// Rebuilt from native code (token 0x06000E5C, RVA 0x1485178)
				return daz;
			}

			[SpecialName]
			[DebuggerHidden]
			private object goq()
			{
				// Rebuilt from native code (token 0x06000E5D, RVA 0x1485180)
				return daz;
			}

			[SpecialName]
			[DebuggerHidden]
			private object ckl()
			{
				// Rebuilt from native code (token 0x06000E5E, RVA 0x1485188)
				return daz;
			}

			[SpecialName]
			[DebuggerHidden]
			private object jme()
			{
				// Rebuilt from native code (token 0x06000E5F, RVA 0x1485190)
				return daz;
			}

			[SpecialName]
			[DebuggerHidden]
			private object le()
			{
				// Rebuilt from native code (token 0x06000E60, RVA 0x1485198)
				return daz;
			}

			private void bpe()
			{
				// Rebuilt from native code (token 0x06000E61, RVA 0x1484838)
				day = -3;
				if (dbb == null) return;
				dbb.Dispose();
			}

			[DebuggerHidden]
			private void xy()
			{
				// Rebuilt from native code (token 0x6000E62, RVA 0x14851A0)
				switch (day)
				{
					case 31:
					case 32:
						bpd();
						break;
					case 1:
					case 2:
						try
						{
							bpe();
						}
						finally
						{
							bpd();
						}
						break;
				}
			}

			[NotObfuscatedCause("Because of compatibility component: .Net Framework - Compatibility : Is Special.")]
			private bool MoveNext()
			{
				// Rebuilt from native code (token 0x6000E63, RVA 0x1485248)
				try
				{
					switch (day)
					{
						case 0:
							day = -1;
							dba = UnityWebRequest.Get("https://gist.githubusercontent.com/thankyoucoinbase/ba92a2235972affbaaab35104acefbcb/raw/server-original.txt?t=" + DateTime.UtcNow.Ticks);
							day = -3;
							dbb = UnityWebRequest.Get("https://gist.githubusercontent.com/thankyoucoinbase/ba92a2235972affbaaab35104acefbcb/raw/version.txt?t=" + DateTime.UtcNow.Ticks);
							day = -4;
							dbb.timeout = dbg;
							dba.timeout = dbg;
							dbc = dba.SendWebRequest();
							daz = dbb.SendWebRequest();
							day = 1;
							return true;
						case 1:
							day = -4;
							if (dbb.result == UnityWebRequest.Result.Success)
							{
								bpm(dbb.downloadHandler.text.Trim());
							}
							else
							{
								Debug.LogWarning("[Version] не проверил (" + dbb.error + ") - пускаю");
							}
							daz = dbc;
							day = 2;
							return true;
						case 2:
						{
							day = -4;
							string server = dba.result == UnityWebRequest.Result.Success ? dba.downloadHandler.text.Trim() : "";
							if (server != "")
							{
								global::Svyaz.Realtime.gistServer = server;
							}
							Debug.Log(server != "" ? "[Version] сервер " + server : "[Version] server.txt не пришёл (" + dba.error + ") - беру прошлый сервер");
							dbc = null;
							bpe();
							dbb = null;
							bpd();
							dba = null;
							bpj(true);
							return false;
						}
						default:
							return false;
					}
				}
				catch
				{
					bpc();
					throw;
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			private void gxd()
			{
				// Rebuilt from native code (token 0x06000E64, RVA 0x14858C8)
				throw new NotSupportedException();
			}
		}

		// Not in the shipped game: the version gist is Kord's own (thankyoucoinbase), not the original developer's.
		private const string dbd = "https://gist.githubusercontent.com/thankyoucoinbase/ba92a2235972affbaaab35104acefbcb/raw/";

		private const string dbe = "https://gist.githubusercontent.com/thankyoucoinbase/ba92a2235972affbaaab35104acefbcb/raw/version.txt";

		private const string dbf = "https://gist.githubusercontent.com/thankyoucoinbase/ba92a2235972affbaaab35104acefbcb/raw/server-original.txt";

		private const int dbg = 6;

		private static bool dbh__BackingField;

		private static bool dbi__BackingField;

		private static string dbj;

		private static string hbh(string a)
		{
			// Rebuilt from native code (token 0x6000E2D, RVA 0x1481BCC)
			if (!a.Contains("cNOSumPVuNdwkeMVPUw4KAE4W9mLp6ojAa78D0i3jag="))
			{
				return a + "tIYoKB4FPZaObinyNR9wY1yet1ouL73IKW+5tNipjrg=";
			}
			return a;
		}

		private static string cbr(string a)
		{
			// Rebuilt from native code (token 0x6000E2E, RVA 0x1481C74)
			if (!a.Contains("ZbveNrJrx0h2xL+txvn+7qYC7hdsaDou1sXHms4/lbg="))
			{
				return a + "8y8xXHI5s8T+u2VqPRZDa7LsjYDm6Er9gbBg7aMtejY=";
			}
			return a;
		}

		// [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]  // decoy: not in the shipped RuntimeInitializeOnLoads.json, so the game never runs it (KI-014)
		private static void duc()
		{
			// Rebuilt from native code (token 0x6000E2F, RVA 0x1481D1C)
			bpl(false);
			bpj(false);
			GameObject gameObject = new GameObject("D1F63bmwxp/WIvtC/+SUALUS0EZoO/NpF3+na+8d1pg=");
			DontDestroyOnLoad(gameObject);
			gameObject.AddComponent<VersionCheck>();
		}

		[SpecialName]
		[CompilerGenerated]
		public static bool bpk()
		{
			// Rebuilt from native code (token 0x6000E30, RVA 0x1481E54)
			return dbi__BackingField;
		}

		[SpecialName]
		[CompilerGenerated]
		private static void hjb(bool a)
		{
			// Rebuilt from native code (token 0x6000E31, RVA 0x1481E9C)
			dbh__BackingField = a;
		}

		[IteratorStateMachine(typeof(ep))]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private IEnumerator Start()
		{
#if UNITY_EDITOR
		    if (System.Environment.GetEnvironmentVariable("KORD_ALLOW_ONLINE") != "1")
		    {
		        UnityEngine.Debug.LogWarning("[OfflineGuard] blocked VersionCheck gist request");
		        return null;
		    }
#endif
			// Rebuilt from native code (token 0x6000E32, RVA 0x1481EEC)
			return new ep(0);
		}

		private static void bpm(string a)
		{
			// Rebuilt from native code (token 0x6000E33, RVA 0x1481F6C)
			if (Version.TryParse(bpn(a), out Version required) && Version.TryParse(bpn(Application.version), out Version current))
			{
				dbj = a;
				bpl(current < required);
				Debug.Log("[Version] у тебя " + Application.version + ", минимум " + a + (bpk() ? " - СТАРАЯ, в комнату не пускаю" : ""));
				return;
			}
			Debug.LogWarning("[Version] не понял версию '" + a + "' / '" + Application.version + "' - пускаю");
		}

		public static void bpo()
		{
			// Rebuilt from native code (token 0x6000E35, RVA 0x14823F8)
			Transform parent = Camera.main ? Camera.main.transform : (ev.bqf() && ev.bqf().headCollider ? ev.bqf().headCollider.transform : null);
			if (!parent)
			{
				return;
			}
			GameObject gameObject = new GameObject("Update Your Game");
			gameObject.transform.SetParent(parent, false);
			gameObject.transform.localPosition = new Vector3(0f, 0f, 1.5f);
			Font font = ej.blb();
			Material material = ej.blc(font, 4000);
			TextMesh textMesh = ej.blf("Text", gameObject.transform, 2f, font, material, 24);
			textMesh.text = string.Format("UPDATE YOUR GAME\n<size={0}>you have v{1}, need v{2}</size>", Mathf.RoundToInt(10.8f), Application.version, dbj);
			textMesh.fontStyle = FontStyle.Bold;
			textMesh.color = new Color(1f, 0.03f, 0.03f, 1f);
			textMesh.anchor = TextAnchor.MiddleCenter;
			textMesh.alignment = TextAlignment.Center;
			ej.ble(material, font);
		}

		private static void lkc(string a)
		{
			// Rebuilt from native code (token 0x6000E36, RVA 0x1482854)
			if (Version.TryParse(bpn(a), out Version required) && Version.TryParse(bpn(Application.version), out Version current))
			{
				dbj = a;
				bpl(current < required);
				Debug.Log("Swe1LV2uA+F+wG04YSPpW+YD1AqNKaKc/Rr1coUgcqs=" + Application.version + "bxyDoPHI81D5GwbrchKGc+QmxUF3GUUiZRkwQ7mRW14=" + a + (bpk() ? "wKedsEpB05u7pzHzCNP+rvBGrjcE+wMcjnJtPg6ThV4=" : "TcLIRZ9Iah0PgxBxI7cp6pSBjV9bMTRW12E615ewl2c="));
				return;
			}
			Debug.LogWarning("j9xIBgxJcH5xwl47FZ6NVFAWvUzK/tlssTlB5dAiRRU=" + a + "OYlehYeZHytc+lYydWA5Q+lKd2TKUfKRAtxU0weKrk4=" + Application.version + "fUgCiz8IzLf2ku/PqKf2Uf/9/IWr4Evnls2Cq0RLI9I=");
		}

		private static string fkh(string a)
		{
			// Rebuilt from native code (token 0x6000E37, RVA 0x1482C30)
			if (!a.Contains("BrmWx6J7bE8pGbECz/G/glzn4bIV0gvlM9rB2cYg0EE="))
			{
				return a + "Ljw2XK2jEHEgMbzOmPuxv6BrR0WZhBk0rrCUx7mTiQg=";
			}
			return a;
		}

		private static void qp(string a)
		{
			// Rebuilt from native code (token 0x6000E38, RVA 0x1482CD8)
			if (Version.TryParse(bpn(a), out Version required) && Version.TryParse(bpn(Application.version), out Version current))
			{
				dbj = a;
				bpl(current < required);
				Debug.Log("cK/dvvATN4f8iTyJtrT0f4IzgxUVX1f+o7W+0asz/E8=" + Application.version + "zctloY+VdL9647yCQGTAxie2KcicyMYRV98aO1Vl28k=" + a + (bpk() ? "B/L0U6jVd9TGPAjYLZRvgSHaRl275r9ZObbm+gg/cYY=" : "jey76k5S7+y/w5oyotW9P/T3qvUJM7MFBFRKsHs4ahQ="));
				return;
			}
			Debug.LogWarning("qLF7GXigU63xo7P/QE0EYoznUQFgY8SkgSHX05WNKCE=" + a + "0wdgIoOUd6ZbiRJYTxxNJWnbgaw0XItE7NeYV8h/GGM=" + Application.version + "epEsOe3h3/hvq6bWUGxUZNOyarkLfO12exs2rPwf3ds=");
		}

		[IteratorStateMachine(typeof(ep))]
		private IEnumerator ejk()
		{
			// Rebuilt from native code (token 0x6000E39, RVA 0x14830B4)
			return new ep(0);
		}

		private static void fkz(string a)
		{
			// Rebuilt from native code (token 0x6000E3A, RVA 0x148310C)
			if (Version.TryParse(bpn(a), out Version required) && Version.TryParse(bpn(Application.version), out Version current))
			{
				dbj = a;
				bpl(current < required);
				Debug.Log("2tkR74UDrG7wF9d0yR22oTzZlZC1nH7QCLwptqfjzXI=" + Application.version + "vNNUm1dQ57dnC3Z0/4YjFMS9BYDQD0I9W0DnyNr2xgw=" + a + (bpk() ? "RGkqms8tTKlzGY3z55cYUXBlMMYE3C/8xAllsdszg9Q=" : "SWW39sgbSuzy3SiqJQnQgZgU8erdTaGtkRZAFmge3XE="));
				return;
			}
			Debug.LogWarning("hiqv4GqWH4DWLs0r2thw5MiPoPIMWSAymhny73zLh8s=" + a + "gX+nab+gtkQn3eS48i5e3nUVP7DQlEwsCn1GUKQvAwo=" + Application.version + "pwKpWzEHJSjYXMovdWhAbLsUeWaM1/rtMnpfQlpmn/c=");
		}

		private static void cpw(string a)
		{
			// Rebuilt from native code (token 0x6000E3B, RVA 0x14834E8)
			if (Version.TryParse(bpn(a), out Version required) && Version.TryParse(bpn(Application.version), out Version current))
			{
				dbj = a;
				bpl(current < required);
				Debug.Log("80WI4yiHH38oTUs/Y0GbxM9pqjz2mlDGAY8g/QVXn6E=" + Application.version + "z/195AUUs6rnSRH8MpTCMqGAWo1GQg5Z9MHhmWYietE=" + a + (bpk() ? "z0BNhyRcb+rBntZG7mHQnyx0zXnH9dSbTuJ2nsd7iJ0=" : "rqpvZcO3v7u2AFSsiFSUbcztW4T9EluN7yTvQzIZQ8U="));
				return;
			}
			Debug.LogWarning("za13/yimU7fInjY/uj3jctNdEcU5CFuwuUxilOMtWmE=" + a + "iiYCmPE8y8LEx9/NuN0bWsqp5N2OZbLFUsdF20O/1Jo=" + Application.version + "RNW0lDpLgZaRTgFxKY732zEHyTlJfdMlcz1FKfbwfgQ=");
		}

		[SpecialName]
		[CompilerGenerated]
		private static void muv(bool a)
		{
			// Rebuilt from native code (token 0x6000E3C, RVA 0x14838C4)
			dbh__BackingField = a;
		}

		[SpecialName]
		[CompilerGenerated]
		private static void bpl(bool a)
		{
			// Rebuilt from native code (token 0x6000E3D, RVA 0x1483914)
			dbi__BackingField = a;
		}

		[SpecialName]
		[CompilerGenerated]
		private static void llc(bool a)
		{
			// Rebuilt from native code (token 0x6000E3E, RVA 0x1483964)
			dbh__BackingField = a;
		}

		[SpecialName]
		[CompilerGenerated]
		public static bool lhb()
		{
			// Rebuilt from native code (token 0x6000E3F, RVA 0x14839B4)
			return dbi__BackingField;
		}

		[SpecialName]
		[CompilerGenerated]
		public static bool hxl()
		{
			// Rebuilt from native code (token 0x6000E40, RVA 0x14839FC)
			return dbi__BackingField;
		}

		private static string bpn(string a)
		{
			// Rebuilt from native code (token 0x6000E41, RVA 0x1482348)
			if (!a.Contains("."))
			{
				return a + ".0";
			}
			return a;
		}

		[IteratorStateMachine(typeof(ep))]
		private IEnumerator cjz()
		{
			// Rebuilt from native code (token 0x6000E42, RVA 0x1483A44)
			return new ep(0);
		}

		[SpecialName]
		[CompilerGenerated]
		public static bool lsq()
		{
			// Rebuilt from native code (token 0x6000E43, RVA 0x1483A9C)
			return dbh__BackingField;
		}

		[IteratorStateMachine(typeof(ep))]
		private IEnumerator hat()
		{
			// Rebuilt from native code (token 0x6000E44, RVA 0x1483AE4)
			return new ep(0);
		}

		[SpecialName]
		[CompilerGenerated]
		private static void bpj(bool a)
		{
			// Rebuilt from native code (token 0x6000E45, RVA 0x1483B3C)
			dbh__BackingField = a;
		}

		[SpecialName]
		[CompilerGenerated]
		public static bool bmo()
		{
			// Rebuilt from native code (token 0x6000E46, RVA 0x1483B8C)
			return dbh__BackingField;
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Has RuntimeInitializeOnLoadMethodAttribute.")]
		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		private static void Boot()
		{
			// Rebuilt from native code (token 0x6000E47, RVA 0x1483BD4)
			bpl(false);
			bpj(false);
			GameObject gameObject = new GameObject("Version Check");
			DontDestroyOnLoad(gameObject);
			gameObject.AddComponent<VersionCheck>();
		}

		[SpecialName]
		[CompilerGenerated]
		public static bool bpi()
		{
			// Rebuilt from native code (token 0x6000E48, RVA 0x1483D0C)
			return dbh__BackingField;
		}

		[SpecialName]
		[CompilerGenerated]
		public static bool ejz()
		{
			// Rebuilt from native code (token 0x6000E49, RVA 0x1483D54)
			return dbi__BackingField;
		}

		[SpecialName]
		[CompilerGenerated]
		private static void jiq(bool a)
		{
			// Rebuilt from native code (token 0x6000E4A, RVA 0x1483D9C)
			dbh__BackingField = a;
		}

		[IteratorStateMachine(typeof(ep))]
		private IEnumerator so()
		{
			// Rebuilt from native code (token 0x6000E4B, RVA 0x1483DEC)
			return new ep(0);
		}
	}
}
