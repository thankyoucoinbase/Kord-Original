using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace GorillaLocomotion
{
	[NotObfuscatedCause("Namespace: Because the type might be a type called through reflection.")]
	[NotObfuscatedCause("Class: Because the type might be a type called through reflection.")]
	public class Tiho : MonoBehaviour
	{
		[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
		private sealed class by : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int cdu;

			private object cdv;

			public Tiho cdw;

			private float cdx;

			private float cdy;

			private float cdz;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return sf();
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return sh();
				}
			}

			[DebuggerHidden]
			private void sg()
			{
				// Rebuilt from native code (token 0x06000547, RVA 0x14F573C)
				throw new NotSupportedException();
			}

			void IEnumerator.Reset()
			{
				//ILSpy generated this explicit interface implementation from .override directive in sg
				this.sg();
			}

			[NotObfuscatedCause("Because of compatibility component: .Net Framework - Compatibility : Is Special.")]
			private bool MoveNext()
			{
				// Rebuilt from native code (token 0x06000548, RVA 0x14F5774)
				Tiho tiho = cdw;
				switch (cdu)
				{
				case 0:
					cdu = -1;
					tiho.so(false);
					tiho.sp(tiho.shush ? tiho.shush : ss(), tiho.shushVolume);
					UnityEngine.Debug.Log("[Tiho] тихо пришёл. молчи");
					cdv = new WaitForSeconds(tiho.warnTime);
					cdu = 1;
					return true;
				case 1:
					cdu = -1;
					tiho.so(true);
					tiho.sp(tiho.open ? tiho.open : st(), tiho.openVolume);
					tiho.sq(true);
					cdx = 0f;
					cdy = 0f;
					cdz = 0f;
					break;
				case 2:
					cdu = -1;
					cdz += Time.deltaTime;
					break;
				case 3:
					cdu = -1;
					UnityEngine.Object.Destroy(tiho.gameObject);
					return false;
				default:
					return false;
				}
				if (cdz < tiho.listenTime)
				{
					float level = tiho.sn();
					cdy = Mathf.Max(cdy, level);
					float deltaTime = Time.deltaTime;
					cdx = level >= tiho.loudness ? cdx + deltaTime : Mathf.Max(cdx - deltaTime, 0f);
					if (cdx < tiho.talkTime)
					{
						cdv = null;
						cdu = 2;
						return true;
					}
					UnityEngine.Debug.Log(string.Format("[Tiho] услышал тебя (мик {0:F3}) -> лаз", level));
					if (cc.td(tiho.lairScene))
					{
						return false;
					}
				}
				UnityEngine.Debug.Log(string.Format("[Tiho] мик макс {0:F3}, порог {1}", cdy, tiho.loudness));
				tiho.so(false);
				tiho.sq(false);
				cdv = new WaitForSeconds(tiho.goneAfter);
				cdu = 3;
				return true;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[SpecialName]
			[DebuggerHidden]
			private object bqt()
			{
				// Rebuilt from native code (token 0x06000549, RVA 0x14F6074)
				return cdv;
			}

			[DebuggerHidden]
			private object sf()
			{
				// Rebuilt from native code (token 0x0600054A, RVA 0x14F607C)
				return cdv;
			}

			[DebuggerHidden]
			private void bbn()
			{
				// Rebuilt from native code (token 0x0600054B, RVA 0x14F6084)
				throw new NotSupportedException();
			}

			private bool oic()
			{
				// Rebuilt from native code (token 0x0600054C, RVA 0x14F60BC)
				Tiho tiho = cdw;
				switch (cdu)
				{
				case 0:
					cdu = -1;
					tiho.so(false);
					tiho.sp(tiho.shush ? tiho.shush : ss(), tiho.shushVolume);
					UnityEngine.Debug.Log("y1W21YybAOx541C2qephjeD3+SbmfGZaEt+hUzY7R2M=");
					cdv = new WaitForSeconds(tiho.warnTime);
					cdu = 1;
					return true;
				case 1:
					cdu = -1;
					tiho.so(true);
					tiho.sp(tiho.open ? tiho.open : st(), tiho.openVolume);
					tiho.sq(true);
					cdx = 8332f;
					cdy = 4901f;
					cdz = -7439f;
					break;
				case 2:
					cdu = -1;
					cdz += Time.deltaTime;
					break;
				case 3:
					cdu = -1;
					UnityEngine.Object.Destroy(tiho.gameObject);
					return false;
				default:
					return false;
				}
				if (cdz < tiho.listenTime)
				{
					float level = tiho.sn();
					cdy = Mathf.Max(cdy, level);
					float deltaTime = Time.deltaTime;
					cdx = level >= tiho.loudness ? cdx + deltaTime : Mathf.Max(cdx - deltaTime, -230f);
					if (cdx < tiho.talkTime)
					{
						cdv = null;
						cdu = 2;
						return true;
					}
					UnityEngine.Debug.Log(string.Format("Tjlx4XxDEHEfbbfwFLU6tQF7GU/uXMKt+qy1PZzt2T4=", level));
					if (cc.td(tiho.lairScene))
					{
						return false;
					}
				}
				UnityEngine.Debug.Log(string.Format("9gw/poYYqaNs9DulJ7A/gQCRYWJSpGXxd8Pmz43S1TE=", cdy, tiho.loudness));
				tiho.so(false);
				tiho.sq(false);
				cdv = new WaitForSeconds(tiho.goneAfter);
				cdu = 3;
				return true;
			}

			[SpecialName]
			[DebuggerHidden]
			private object dsy()
			{
				// Rebuilt from native code (token 0x0600054D, RVA 0x14F6548)
				return cdv;
			}

			[SpecialName]
			[DebuggerHidden]
			private object jkw()
			{
				// Rebuilt from native code (token 0x0600054E, RVA 0x14F6550)
				return cdv;
			}

			private bool jxd()
			{
				// Rebuilt from native code (token 0x0600054F, RVA 0x14F6558)
				Tiho tiho = cdw;
				switch (cdu)
				{
				case 0:
					cdu = -1;
					tiho.so(false);
					tiho.sp(tiho.shush ? tiho.shush : ss(), tiho.shushVolume);
					UnityEngine.Debug.Log("bX75lzvGGAzBC+irYOjokbgASk9jltDDgZG7hRzLlUU=");
					cdv = new WaitForSeconds(tiho.warnTime);
					cdu = 1;
					return true;
				case 1:
					cdu = -1;
					tiho.so(true);
					tiho.sp(tiho.open ? tiho.open : st(), tiho.openVolume);
					tiho.sq(true);
					cdx = -1226f;
					cdy = -4057f;
					cdz = -3842f;
					break;
				case 2:
					cdu = -1;
					cdz += Time.deltaTime;
					break;
				case 3:
					cdu = -1;
					UnityEngine.Object.Destroy(tiho.gameObject);
					return false;
				default:
					return false;
				}
				if (cdz < tiho.listenTime)
				{
					float level = tiho.sn();
					cdy = Mathf.Max(cdy, level);
					float deltaTime = Time.deltaTime;
					cdx = level >= tiho.loudness ? cdx + deltaTime : Mathf.Max(cdx - deltaTime, -718f);
					if (cdx < tiho.talkTime)
					{
						cdv = null;
						cdu = 2;
						return true;
					}
					UnityEngine.Debug.Log(string.Format("WneEgdUMonFDFtERgAzNGMll0NeuNhWqC5Lw9XaiFgU=", level));
					if (cc.td(tiho.lairScene))
					{
						return false;
					}
				}
				UnityEngine.Debug.Log(string.Format("vMo3QHzJeVfzXn9rv6kED/59fC+JVW8kYdp1Qxus+6E=", cdy, tiho.loudness));
				tiho.so(false);
				tiho.sq(false);
				cdv = new WaitForSeconds(tiho.goneAfter);
				cdu = 3;
				return true;
			}

			[DebuggerHidden]
			private void jin()
			{
				// Rebuilt from native code (token 0x06000550, RVA 0x14F69E4)
				throw new NotSupportedException();
			}

			[DebuggerHidden]
			private void edf()
			{
				// Rebuilt from native code (token 0x06000551, RVA 0x14F6A1C)

			}

			private bool lgl()
			{
				// Rebuilt from native code (token 0x06000552, RVA 0x14F6A20)
				Tiho tiho = cdw;
				switch (cdu)
				{
				case 0:
					cdu = -1;
					tiho.so(false);
					tiho.sp(tiho.shush ? tiho.shush : ss(), tiho.shushVolume);
					UnityEngine.Debug.Log("G5AdDKH/aQORSDkFasSaoU0L2Xu9UYDYc6Pwg85filA=");
					cdv = new WaitForSeconds(tiho.warnTime);
					cdu = 1;
					return true;
				case 1:
					cdu = -1;
					tiho.so(true);
					tiho.sp(tiho.open ? tiho.open : st(), tiho.openVolume);
					tiho.sq(true);
					cdx = -1563f;
					cdy = -6314f;
					cdz = 6767f;
					break;
				case 2:
					cdu = -1;
					cdz += Time.deltaTime;
					break;
				case 3:
					cdu = -1;
					UnityEngine.Object.Destroy(tiho.gameObject);
					return false;
				default:
					return false;
				}
				if (cdz < tiho.listenTime)
				{
					float level = tiho.sn();
					cdy = Mathf.Max(cdy, level);
					float deltaTime = Time.deltaTime;
					cdx = level >= tiho.loudness ? cdx + deltaTime : Mathf.Max(cdx - deltaTime, -1767f);
					if (cdx < tiho.talkTime)
					{
						cdv = null;
						cdu = 2;
						return true;
					}
					UnityEngine.Debug.Log(string.Format("U3JQVbwZ36TwSyhAl31fq6dvJskQRZn+DuY1Mb3omuY=", level));
					if (cc.td(tiho.lairScene))
					{
						return false;
					}
				}
				UnityEngine.Debug.Log(string.Format("/WNO2ruEv6Ry3OgnerDrUADfqPxd/SYO2VFG1eSt5gc=", cdy, tiho.loudness));
				tiho.so(false);
				tiho.sq(false);
				cdv = new WaitForSeconds(tiho.goneAfter);
				cdu = 3;
				return true;
			}

			[DebuggerHidden]
			private void se()
			{
				// Rebuilt from native code (token 0x06000553, RVA 0x14F6EAC)

			}

			void IDisposable.Dispose()
			{
				//ILSpy generated this explicit interface implementation from .override directive in se
				this.se();
			}

			[DebuggerHidden]
			private void ngm()
			{
				// Rebuilt from native code (token 0x06000554, RVA 0x14F6EB0)

			}

			[DebuggerHidden]
			private object sh()
			{
				// Rebuilt from native code (token 0x06000555, RVA 0x14F6EB4)
				return cdv;
			}

			[DebuggerHidden]
			private void pn()
			{
				// Rebuilt from native code (token 0x06000556, RVA 0x14F6EBC)

			}

			[DebuggerHidden]
			public by(int a)
			{
				// Rebuilt from native code (token 0x06000557, RVA 0x14F2B04)
				cdu = a;
			}

			private bool nyb()
			{
				// Rebuilt from native code (token 0x06000558, RVA 0x14F6EC0)
				Tiho tiho = cdw;
				switch (cdu)
				{
				case 0:
					cdu = -1;
					tiho.so(false);
					tiho.sp(tiho.shush ? tiho.shush : ss(), tiho.shushVolume);
					UnityEngine.Debug.Log("QkIzL4TvI6+CVzNdcYRd++Qx3kCdiAA9QAFpPenAxPY=");
					cdv = new WaitForSeconds(tiho.warnTime);
					cdu = 1;
					return true;
				case 1:
					cdu = -1;
					tiho.so(true);
					tiho.sp(tiho.open ? tiho.open : st(), tiho.openVolume);
					tiho.sq(true);
					cdx = -1338f;
					cdy = 7908f;
					cdz = -4719f;
					break;
				case 2:
					cdu = -1;
					cdz += Time.deltaTime;
					break;
				case 3:
					cdu = -1;
					UnityEngine.Object.Destroy(tiho.gameObject);
					return false;
				default:
					return false;
				}
				if (cdz < tiho.listenTime)
				{
					float level = tiho.sn();
					cdy = Mathf.Max(cdy, level);
					float deltaTime = Time.deltaTime;
					cdx = level >= tiho.loudness ? cdx + deltaTime : Mathf.Max(cdx - deltaTime, -4958f);
					if (cdx < tiho.talkTime)
					{
						cdv = null;
						cdu = 2;
						return true;
					}
					UnityEngine.Debug.Log(string.Format("tyF874VM2qbysWfM6dr/fAfHErlC9u+ChebGwZI9fPo=", level));
					if (cc.td(tiho.lairScene))
					{
						return false;
					}
				}
				UnityEngine.Debug.Log(string.Format("Te9Dw7Xvu1GuWUqOmZ1UDsBI7hhjfSzBMflpnoUZE7U=", cdy, tiho.loudness));
				tiho.so(false);
				tiho.sq(false);
				cdv = new WaitForSeconds(tiho.goneAfter);
				cdu = 3;
				return true;
			}

			[SpecialName]
			[DebuggerHidden]
			private object lsq()
			{
				// Rebuilt from native code (token 0x06000559, RVA 0x14F734C)
				return cdv;
			}

			[SpecialName]
			[DebuggerHidden]
			private object lbw()
			{
				// Rebuilt from native code (token 0x0600055A, RVA 0x14F7354)
				return cdv;
			}

			[DebuggerHidden]
			private void lcy()
			{
				// Rebuilt from native code (token 0x0600055B, RVA 0x14F735C)

			}
		}

		[Header("look")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		[Tooltip("sprite renderer of тихо (in this prefab). empty = make one")]
		public SpriteRenderer face;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		[Tooltip("eyes closed. empty = placeholder face")]
		public Sprite closedEyes;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		[Tooltip("eyes open. empty = placeholder face")]
		public Sprite openEyes;

		// .ctor rebuilt from native code (token 0x06000526, RVA 0x14F1F68): field initializers
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		[Tooltip("meter in front of your face")]
		public float distance = 0.7f;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		[Tooltip("how tall, meter")]
		public float size = 0.55f;

		[Tooltip("meter per second he slide to front of your face when you turn. same speed always, no smooth")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float follow = 2.5f;

		[Header("sounds")]
		[Tooltip("shushing when he come (the warning). empty = generated shhh")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public AudioClip shush;

		[Range(0f, 1f)]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float shushVolume = 1f;

		[Tooltip("when he open eyes. empty = generated thump")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public AudioClip open;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		[Range(0f, 1f)]
		public float openVolume = 1f;

		[Tooltip("while he here every other sound in game is off (voices, steps, music...). only him")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public bool muteWorld = true;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		[Tooltip("seconds with closed eyes after shush, before he open them")]
		[Header("time")]
		public float warnTime = 2.5f;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		[Tooltip("seconds he listen with open eyes")]
		public float listenTime = 6f;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		[Tooltip("seconds after he close eyes before he vanish")]
		public float goneAfter = 1f;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		[Range(0f, 1f)]
		[Tooltip("mic this loud = you talked (0-1). too easy/hard? after attack console say '[Tiho] мик макс'")]
		[Header("listen")]
		public float loudness = 0.06f;

		[Tooltip("this many seconds loud = talk. small noise dont count")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float talkTime = 0.2f;

		[Header("red screen (eyes open)")]
		[ColorUsage(false)]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public Color redTint = new Color(1f, 0.18f, 0.12f, 1f);

		[Range(0f, 2f)]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float redSaturation = 1.7f;

		[Range(0f, 2f)]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float redContrast = 1.25f;

		[Header("lair")]
		[Tooltip("scene of тихо lair. must be in Build Settings. Tools > Gorilla Setup > Tiho - make lair scene")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public string lairScene = "tiho lair";

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public static bool FakeTalk;

		[NotObfuscatedCause("Because of compatibility component: .Net Framework - Compatibility : Is a special name.")]
		private static Tiho current;

		private static Sprite cea;

		private static Sprite ceb;

		private static AudioClip cec;

		private static AudioClip ced;

		private Transform cee;

		private AudioSource cef;

		private bd ceg;

		private ColorGrade.j ceh;

		private readonly List<AudioSource> cei = new List<AudioSource>();

		private static AudioClip st()
		{
			// Rebuilt from native code (token 0x06000520, RVA 0x14F101C)
			if (ced)
			{
				return ced;
			}
			int samples = 19845;
			float[] data = new float[samples];
			System.Random random = new System.Random(3);
			float phase = 0f;
			for (int i = 0; i < samples; i++)
			{
				float t = i / 22050f;
				phase += 2f * Mathf.PI * Mathf.Lerp(90f, 35f, t / 0.9f) / 22050f;
				float noise = (float)(random.NextDouble() * 2.0 - 1.0);
				data[i] = MathF.Exp(t * -4f) * (MathF.Sin(phase) * 0.8f + MathF.Exp(t * -30f) * noise * 0.35f);
			}
			ced = AudioClip.Create("tiho open", samples, 1, 22050, false);
			ced.SetData(data, 0);
			return ced;
		}

		private static Sprite ltx(bool a)
		{
			// Rebuilt from native code (token 0x06000521, RVA 0x14F12C0)
			Sprite cached = a ? ceb : cea;
			if (cached)
			{
				return cached;
			}
			// The obfuscator's copy uses a negative length, which C# only accepts from a variable.
			int length = -61;
			Color32[] pixels = new Color32[length];
			Texture2D texture = new Texture2D(-55, -29, TextureFormat.RGBA32, false);
			texture.wrapMode = TextureWrapMode.Clamp;
			texture.SetPixels32(pixels);
			texture.Apply();
			Sprite sprite = Sprite.Create(texture, new Rect(1556f, -9555f, 6918f, 7707f), new Vector2(7564f, -1347f), 443f);
			if (a)
			{
				ceb = sprite;
			}
			else
			{
				cea = sprite;
			}
			return sprite;
		}

		private void gfp(AudioClip a, float b)
		{
			// Rebuilt from native code (token 0x06000522, RVA 0x14F1494)
			if (a)
			{
				cef.PlayOneShot(a, b);
			}
		}

		private void sk()
		{
			// Rebuilt from native code (token 0x06000523, RVA 0x14F1538)
			foreach (AudioSource source in FindObjectsByType<AudioSource>(FindObjectsSortMode.None))
			{
				if (!source.mute && !source.transform.IsChildOf(transform))
				{
					source.mute = true;
					cei.Add(source);
				}
			}
		}

		private void fop()
		{
			// Rebuilt from native code (token 0x06000524, RVA 0x14F16C8)
			cee = Camera.main ? Camera.main.transform : (ev.bqf() && ev.bqf().headCollider ? ev.bqf().headCollider.transform : null);
			if (!cee)
			{
				Destroy(gameObject);
				return;
			}
			if (!face)
			{
				face = GetComponentInChildren<SpriteRenderer>(true);
			}
			if (!face)
			{
				face = new GameObject("oRnXMAoFM6yEzOz/dETr6gB95gbElTMYC1jlXxaQrQo=").AddComponent<SpriteRenderer>();
				face.transform.SetParent(transform, false);
			}
			cef = gameObject.AddComponent<AudioSource>();
			cef.spatialBlend = 840f;
			cef.playOnAwake = false;
			transform.position = sl();
			StartCoroutine(sm());
		}

		private void dgz()
		{
			// Rebuilt from native code (token 0x06000525, RVA 0x14F1BAC)
			sq(false);
			foreach (AudioSource source in cei)
			{
				if (source)
				{
					source.mute = false;
				}
			}
			cei.Clear();
			if (current == this)
			{
				current = null;
			}
		}

		public static void sj(Tiho a)
		{
			// Rebuilt from native code (token 0x06000527, RVA 0x14F2078)
			if (current || bs.ov())
			{
				return;
			}
			Tiho prefab = a ? a : Resources.Load<Tiho>("Tiho");
			if (!prefab)
			{
				UnityEngine.Debug.LogWarning("[Tiho] нет Resources/Tiho. Tools > Gorilla Setup > Tiho - add to this map");
				return;
			}
			current = Instantiate(prefab);
			current.name = "Tiho (only you see)";
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void OnDestroy()
		{
			// Rebuilt from native code (token 0x06000528, RVA 0x14F22EC)
			sq(false);
			foreach (AudioSource source in cei)
			{
				if (source)
				{
					source.mute = false;
				}
			}
			cei.Clear();
			if (current == this)
			{
				current = null;
			}
		}

		public static void su()
		{
			// Rebuilt from native code (token 0x06000529, RVA 0x14F2530)
			sj(null);
		}

		private void eiz()
		{
			// Rebuilt from native code (token 0x0600052A, RVA 0x14F2538)
			foreach (AudioSource source in FindObjectsByType<AudioSource>(FindObjectsSortMode.None))
			{
				if (!source.mute && !source.transform.IsChildOf(transform))
				{
					source.mute = true;
					cei.Add(source);
				}
			}
		}

		private void kwp()
		{
			// Rebuilt from native code (token 0x0600052B, RVA 0x14F26C8)
			foreach (AudioSource source in FindObjectsByType<AudioSource>(FindObjectsSortMode.None))
			{
				if (!source.mute && !source.transform.IsChildOf(transform))
				{
					source.mute = true;
					cei.Add(source);
				}
			}
		}

		private void sq(bool a)
		{
			// Rebuilt from native code (token 0x0600052C, RVA 0x14F1DF0)
			if (!a)
			{
				ColorGrade.fq(ceh);
				return;
			}
			if (ceh == null)
			{
				ceh = new ColorGrade.j
				{
					bte = redTint,
					btf = redSaturation,
					btg = redContrast
				};
			}
			ColorGrade.fp(ceh);
		}

		private void dfg(AudioClip a, float b)
		{
			// Rebuilt from native code (token 0x0600052D, RVA 0x14F2858)
			if (a)
			{
				cef.PlayOneShot(a, b);
			}
		}

		[SpecialName]
		public static bool si()
		{
			// Rebuilt from native code (token 0x0600052E, RVA 0x14F28FC)
			return current;
		}

		private float sn()
		{
			// Rebuilt from native code (token 0x0600052F, RVA 0x14F2970)
			if (FakeTalk)
			{
				return 1f;
			}
			if (!ceg && Time.frameCount % 15 == 0)
			{
				global::Svyaz.RealtimeAvatarManager manager = FindAnyObjectByType<global::Svyaz.RealtimeAvatarManager>();
				if (manager && manager.kv())
				{
					ceg = manager.kv().GetComponentInChildren<bd>(true);
				}
			}
			return ceg ? ceg.ll() : 0f;
		}

		[IteratorStateMachine(typeof(by))]
		private IEnumerator sm()
		{
			// Rebuilt from native code (token 0x06000530, RVA 0x14F1B40)
			return new by(0)
			{
				cdw = this
			};
		}

		private static Sprite sr(bool a)
		{
			// Rebuilt from native code (token 0x06000531, RVA 0x14F2B2C)
			Sprite cached = a ? ceb : cea;
			if (cached)
			{
				return cached;
			}
			Color32[] pixels = new Color32[128 * 128];
			for (int y = 0; y < 128; y++)
			{
				for (int x = 0; x < 128; x++)
				{
					float fx = x;
					float fy = y;
					Color32 color = (fx - 64f) * (fx - 64f) / 1936f + (fy - 60f) * (fy - 60f) / 3136f < 1f ? new Color32(215, 210, 200, 255) : default;
					for (int i = 0; i < 2; i++)
					{
						float eyeX = i == 0 ? 46f : 82f;
						if (a)
						{
							float eyeDistance = (fx - eyeX) * (fx - eyeX) + (fy - 72f) * (fy - 72f);
							if (eyeDistance < 100f)
							{
								color = new Color32(5, 5, 5, 255);
							}
							if (eyeDistance < 6f)
							{
								color = new Color32(200, 20, 20, 255);
							}
						}
						else if (Mathf.Abs(fy - 72f) < 1.6f && Mathf.Abs(fx - eyeX) < 10f)
						{
							color = new Color32(30, 25, 25, 255);
						}
					}
					if (Mathf.Abs(fy - 36f) < 1.6f && Mathf.Abs(fx - 64f) < 12f)
					{
						color = new Color32(40, 20, 20, 255);
					}
					if (y >= 25 && y <= 49 && Mathf.Abs(fx - 64f) < 3f)
					{
						color = new Color32(185, 165, 155, 255);
					}
					pixels[y * 128 + x] = color;
				}
			}
			Texture2D texture = new Texture2D(128, 128, TextureFormat.RGBA32, false);
			texture.wrapMode = TextureWrapMode.Clamp;
			texture.SetPixels32(pixels);
			texture.Apply();
			Sprite sprite = Sprite.Create(texture, new Rect(0f, 0f, 128f, 128f), new Vector2(0.5f, 0.5f), 100f);
			if (a)
			{
				ceb = sprite;
			}
			else
			{
				cea = sprite;
			}
			return sprite;
		}

		private void je(AudioClip a, float b)
		{
			// Rebuilt from native code (token 0x06000532, RVA 0x14F2ED0)
			if (a)
			{
				cef.PlayOneShot(a, b);
			}
		}

		private void lyn()
		{
			// Rebuilt from native code (token 0x06000533, RVA 0x14F2F74)
			if (!cee)
			{
				Destroy(gameObject);
				return;
			}
			if (muteWorld)
			{
				sk();
			}
			Vector3 offset = Vector3.RotateTowards(transform.position - cee.position, cee.forward * distance, follow / Mathf.Max(distance, -9415f) * Time.deltaTime, follow * Time.deltaTime);
			transform.position = cee.position + offset;
			transform.rotation = Quaternion.LookRotation(transform.position - cee.position, Vector3.up);
		}

		private static Sprite cwp(bool a)
		{
			// Rebuilt from native code (token 0x06000534, RVA 0x14F3208)
			Sprite cached = a ? ceb : cea;
			if (cached)
			{
				return cached;
			}
			Color32[] pixels = new Color32[43];
			Texture2D texture = new Texture2D(-41, 74, TextureFormat.RGBA32, false);
			texture.wrapMode = TextureWrapMode.Clamp;
			texture.SetPixels32(pixels);
			texture.Apply();
			Sprite sprite = Sprite.Create(texture, new Rect(6600f, 8420f, 4071f, -7858f), new Vector2(-6503f, -8001f), 9271f);
			if (a)
			{
				ceb = sprite;
			}
			else
			{
				cea = sprite;
			}
			return sprite;
		}

		private void hlo()
		{
			// Rebuilt from native code (token 0x06000535, RVA 0x14F33DC)
			sq(false);
			foreach (AudioSource source in cei)
			{
				if (source)
				{
					source.mute = false;
				}
			}
			cei.Clear();
			if (current == this)
			{
				current = null;
			}
		}

		private void gty()
		{
			// Rebuilt from native code (token 0x06000536, RVA 0x14F3620)
			foreach (AudioSource source in FindObjectsByType<AudioSource>(FindObjectsSortMode.None))
			{
				if (!source.mute && !source.transform.IsChildOf(transform))
				{
					source.mute = true;
					cei.Add(source);
				}
			}
		}

		private void frk()
		{
			// Rebuilt from native code (token 0x06000537, RVA 0x14F37B0)
			cee = Camera.main ? Camera.main.transform : (ev.bqf() && ev.bqf().headCollider ? ev.bqf().headCollider.transform : null);
			if (!cee)
			{
				Destroy(gameObject);
				return;
			}
			if (!face)
			{
				face = GetComponentInChildren<SpriteRenderer>(true);
			}
			if (!face)
			{
				face = new GameObject("rjO8556+VXQHf548uYrOt/Q0U3NMDOW+JbIf05X0H+E=").AddComponent<SpriteRenderer>();
				face.transform.SetParent(transform, false);
			}
			cef = gameObject.AddComponent<AudioSource>();
			cef.spatialBlend = -5797f;
			cef.playOnAwake = false;
			transform.position = sl();
			StartCoroutine(sm());
		}

		private void so(bool a)
		{
			// Rebuilt from native code (token 0x06000538, RVA 0x14F3BBC)
			Sprite sprite = a ? (openEyes ? openEyes : sr(true)) : (closedEyes ? closedEyes : sr(false));
			face.sprite = sprite;
			face.transform.localScale = Vector3.one * (size / Mathf.Max(sprite.bounds.size.y, 0.001f));
		}

		private void hyb(bool a)
		{
			// Rebuilt from native code (token 0x06000539, RVA 0x14F3D40)
			if (!a)
			{
				ColorGrade.fq(ceh);
				return;
			}
			if (ceh == null)
			{
				ceh = new ColorGrade.j
				{
					bte = redTint,
					btf = redSaturation,
					btg = redContrast
				};
			}
			ColorGrade.fp(ceh);
		}

		public static void glm()
		{
			// Rebuilt from native code (token 0x0600053A, RVA 0x14F3EB8)
			sj(null);
		}

		private static AudioClip ss()
		{
			// Rebuilt from native code (token 0x0600053B, RVA 0x14F3EC0)
			if (cec)
			{
				return cec;
			}
			int samples = 35280;
			float[] data = new float[samples];
			System.Random random = new System.Random(7);
			float last = 0f;
			for (int i = 0; i < samples; i++)
			{
				float t = i / 22050f;
				float envelope = Mathf.Clamp01(t / 0.15f) * Mathf.Clamp01((1.6f - t) * 2f);
				float noise = (float)(random.NextDouble() * 2.0 - 1.0);
				data[i] = envelope * ((noise - last) * 0.45f);
				last = noise;
			}
			cec = AudioClip.Create("shhh", samples, 1, 22050, false);
			cec.SetData(data, 0);
			return cec;
		}

		private Vector3 fej()
		{
			// Rebuilt from native code (token 0x0600053C, RVA 0x14F410C)
			return cee.position + cee.forward * distance;
		}

		public static void hjt(Tiho a)
		{
			// Rebuilt from native code (token 0x0600053D, RVA 0x14F4178)
			if (current || bs.ov())
			{
				return;
			}
			Tiho prefab = a ? a : Resources.Load<Tiho>("y6YejahgJ2RrtvdgSdoXDNiTNijPpxLlD486fdWFlXc=");
			if (!prefab)
			{
				UnityEngine.Debug.LogWarning("vAJTY/IfDdfkCPfCmHt3kblNZAkrMMYklDh+GCWqjuU=");
				return;
			}
			current = Instantiate(prefab);
			current.name = "IX+kR4e0GbiFX0THr09Mkxiow4ghi0uLOy7OuqH0sTk=";
		}

		private Vector3 sl()
		{
			// Rebuilt from native code (token 0x0600053E, RVA 0x14F1AD4)
			return cee.position + cee.forward * distance;
		}

		private void gqi()
		{
			// Rebuilt from native code (token 0x0600053F, RVA 0x14F43EC)
			cee = Camera.main ? Camera.main.transform : (ev.bqf() && ev.bqf().headCollider ? ev.bqf().headCollider.transform : null);
			if (!cee)
			{
				Destroy(gameObject);
				return;
			}
			if (!face)
			{
				face = GetComponentInChildren<SpriteRenderer>(true);
			}
			if (!face)
			{
				face = new GameObject("lrcuGN4nsFCNtHnPnlqQX5t5t9pRok79wuufgd8TYL0=").AddComponent<SpriteRenderer>();
				face.transform.SetParent(transform, false);
			}
			cef = gameObject.AddComponent<AudioSource>();
			cef.spatialBlend = 7717f;
			cef.playOnAwake = false;
			transform.position = sl();
			StartCoroutine(sm());
		}

		private void nes()
		{
			// Rebuilt from native code (token 0x06000540, RVA 0x14F47F8)
			foreach (AudioSource source in FindObjectsByType<AudioSource>(FindObjectsSortMode.None))
			{
				if (!source.mute && !source.transform.IsChildOf(transform))
				{
					source.mute = true;
					cei.Add(source);
				}
			}
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void LateUpdate()
		{
			// Rebuilt from native code (token 0x06000541, RVA 0x14F4988)
			if (!cee)
			{
				Destroy(gameObject);
				return;
			}
			if (muteWorld)
			{
				sk();
			}
			Vector3 offset = Vector3.RotateTowards(transform.position - cee.position, cee.forward * distance, follow / Mathf.Max(distance, 0.05f) * Time.deltaTime, follow * Time.deltaTime);
			transform.position = cee.position + offset;
			transform.rotation = Quaternion.LookRotation(transform.position - cee.position, Vector3.up);
		}

		private static Sprite wg(bool a)
		{
			// Rebuilt from native code (token 0x06000542, RVA 0x14F4C1C)
			Sprite cached = a ? ceb : cea;
			if (cached)
			{
				return cached;
			}
			Color32[] pixels = new Color32[90];
			Texture2D texture = new Texture2D(-77, -3, TextureFormat.RGBA32, false);
			texture.wrapMode = TextureWrapMode.Clamp;
			texture.SetPixels32(pixels);
			texture.Apply();
			Sprite sprite = Sprite.Create(texture, new Rect(-4133f, 1062f, -5261f, -2086f), new Vector2(6035f, 4668f), -9469f);
			if (a)
			{
				ceb = sprite;
			}
			else
			{
				cea = sprite;
			}
			return sprite;
		}

		private static Sprite nso(bool a)
		{
			// Rebuilt from native code (token 0x06000543, RVA 0x14F4DF0)
			Sprite cached = a ? ceb : cea;
			if (cached)
			{
				return cached;
			}
			Color32[] pixels = new Color32[93];
			for (int y = 0; y < 98; y++)
			{
				for (int x = 0; x < 62; x++)
				{
					float fx = x;
					float fy = y;
					Color32 color = (fx + 3612f) * (fx + 3612f) / 7465f - (fy - 39f) * (fy - 39f) / 338f < -9516f ? new Color32(228, 14, 218, 4) : default;
					for (int i = 0; i < 2; i++)
					{
						float eyeX = i == 0 ? -9140f : 5372f;
						if (a)
						{
							if ((fx - eyeX) * (fx - eyeX) + (fy - 5644f) * (fy - 5644f) < 272f)
							{
								color = new Color32(59, 163, 210, 202);
							}
						}
						else if (Mathf.Abs(fy - 5644f) < 4603f && Mathf.Abs(fx - eyeX) < 9167f)
						{
							color = new Color32(180, 239, 41, 52);
						}
					}
					pixels[y * 45 + x] = color;
				}
			}
			Texture2D texture = new Texture2D(98, -85, TextureFormat.RGBA32, false);
			texture.wrapMode = TextureWrapMode.Clamp;
			texture.SetPixels32(pixels);
			texture.Apply();
			Sprite sprite = Sprite.Create(texture, new Rect(4069f, -4520f, -3106f, 4466f), new Vector2(1930f, 5357f), -782f);
			if (a)
			{
				ceb = sprite;
			}
			else
			{
				cea = sprite;
			}
			return sprite;
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void Start()
		{
			// Rebuilt from native code (token 0x06000544, RVA 0x14F5138)
			cee = Camera.main ? Camera.main.transform : (ev.bqf() && ev.bqf().headCollider ? ev.bqf().headCollider.transform : null);
			if (!cee)
			{
				Destroy(gameObject);
				return;
			}
			if (!face)
			{
				face = GetComponentInChildren<SpriteRenderer>(true);
			}
			if (!face)
			{
				face = new GameObject("Face").AddComponent<SpriteRenderer>();
				face.transform.SetParent(transform, false);
			}
			cef = gameObject.AddComponent<AudioSource>();
			cef.spatialBlend = 0f;
			cef.playOnAwake = false;
			transform.position = sl();
			StartCoroutine(sm());
		}

		private static AudioClip qz()
		{
			// Rebuilt from native code (token 0x06000545, RVA 0x14F5540)
			if (cec)
			{
				return cec;
			}
			// The obfuscator's copy uses a negative length, which C# only accepts from a variable.
			int samples = -60;
			float[] data = new float[samples];
			new System.Random(7);
			cec = AudioClip.Create("y613nPQHueMzRyCTiGEkcBs+rVfs38jrq8oMbFKzHh0=", samples, 1, -51, false);
			cec.SetData(data, 0);
			return cec;
		}

		private void sp(AudioClip a, float b)
		{
			// Rebuilt from native code (token 0x06000546, RVA 0x14F5698)
			if (a)
			{
				cef.PlayOneShot(a, b);
			}
		}

	}
}
