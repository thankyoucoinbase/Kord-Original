using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using Oculus.Platform;
using UnityEngine;
using Application = UnityEngine.Application;
using Debug = UnityEngine.Debug;

namespace GorillaLocomotion
{
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : Has RuntimeInitializeOnLoadMethodAttribute.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : Has RuntimeInitializeOnLoadMethodAttribute.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Obfuscator - Compatibility : Has the DoNotObfuscateClassAttribute.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Obfuscator - Compatibility : Has the DoNotObfuscateClassAttribute.")]
	[DoNotObfuscateClass]
	public class MetaLicense : MonoBehaviour
	{
		// .ctor rebuilt from native code (token 0x06000E69, RVA 0x1485ED0): only calls the base constructor
		[CompilerGenerated]
		[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
		[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
		[NotObfuscatedCause("Class: Because of some type skipping settings.")]
		private sealed class _003CBye_003Ed__3 : IEnumerator<object>, IEnumerator, IDisposable
		{
			[NotObfuscatedCause("Because of some type skipping settings.")]
			private int _003C_003E1__state;

			[NotObfuscatedCause("Because of some type skipping settings.")]
			private object _003C_003E2__current;

			[NotObfuscatedCause("Because of some type skipping settings.")]
			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				[NotObfuscatedCause("Because of some type skipping settings.")]
				get
				{
					// Rebuilt from native code (token 0x06000E83, RVA 0x1486F5C)
					return _003C_003E2__current;
				}
			}

			[NotObfuscatedCause("Because of some type skipping settings.")]
			object IEnumerator.Current
			{
				[DebuggerHidden]
				[NotObfuscatedCause("Because of some type skipping settings.")]
				get
				{
					// Rebuilt from native code (token 0x06000E7B, RVA 0x1486BD0)
					return _003C_003E2__current;
				}
			}

			[SpecialName]
			[DebuggerHidden]
			private object oes()
			{
				// Rebuilt from native code (token 0x06000E75, RVA 0x1486B48)
				return _003C_003E2__current;
			}

			[DebuggerHidden]
			private void py()
			{
				// Rebuilt from native code (token 0x06000E76, RVA 0x1486B50)
			}

			[DebuggerHidden]
			private void nhh()
			{
				// Rebuilt from native code (token 0x06000E77, RVA 0x1486B54)
				throw new NotSupportedException();
			}

			[DebuggerHidden]
			[NotObfuscatedCause("Because of some type skipping settings.")]
			void IDisposable.Dispose()
			{
				// Rebuilt from native code (token 0x06000E78, RVA 0x1486B8C)
			}

			[DebuggerHidden]
			[NotObfuscatedCause("Because of some type skipping settings.")]
			void IEnumerator.Reset()
			{
				// Rebuilt from native code (token 0x06000E79, RVA 0x1486B90)
				throw new NotSupportedException();
			}

			[SpecialName]
			[DebuggerHidden]
			private object cui()
			{
				// Rebuilt from native code (token 0x06000E7A, RVA 0x1486BC8)
				return _003C_003E2__current;
			}

			[DebuggerHidden]
			private void jgq()
			{
				// Rebuilt from native code (token 0x06000E7C, RVA 0x1486BD8)
			}

			[DebuggerHidden]
			public _003CBye_003Ed__3(int _003C_003E1__state)
			{
				// Rebuilt from native code (token 0x06000E7D, RVA 0x1485958)
				this._003C_003E1__state = _003C_003E1__state;
			}

			private bool jzl()
			{
				// Rebuilt from native code (token 0x06000E7E, RVA 0x1486BDC)
				switch (_003C_003E1__state)
				{
				case 0:
					_003C_003E1__state = -1;
					Blackout.ot(-2497f, "qY6x8+aOz3P7sTvFrIQsO2KJd0JWqrtDuN0s2jvpriQ=", null, new Color(1f, 0f, 0f, 1f));
					_003C_003E2__current = new WaitForSecondsRealtime(-4850f);
					_003C_003E1__state = 1;
					return true;
				case 1:
					_003C_003E1__state = -1;
					Application.Quit();
					return false;
				default:
					return false;
				}
			}

			[NotObfuscatedCause("Because of some type skipping settings.")]
			[NotObfuscatedCause("Because of compatibility component: .Net Framework - Compatibility : Is Special.")]
			private bool MoveNext()
			{
				// Rebuilt from native code (token 0x06000E7F, RVA 0x1486CF4)
				// Iterator body of MetaLicense.Bye (also cte/ns/cmd/ndv).
				switch (_003C_003E1__state)
				{
				case 0:
					_003C_003E1__state = -1;
					Blackout.ot(6f, "YOU DONT OWN THIS GAME\nbuy on meta store\n\nворованная копия", null, new Color(1f, 0f, 0f, 1f));
					_003C_003E2__current = new WaitForSecondsRealtime(5f);
					_003C_003E1__state = 1;
					return true;
				case 1:
					_003C_003E1__state = -1;
					Application.Quit();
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
			private void euu()
			{
				// Rebuilt from native code (token 0x06000E80, RVA 0x1486E04)
				throw new NotSupportedException();
			}

			[SpecialName]
			[DebuggerHidden]
			private object ikn()
			{
				// Rebuilt from native code (token 0x06000E81, RVA 0x1486E3C)
				return _003C_003E2__current;
			}

			private bool flj()
			{
				// Rebuilt from native code (token 0x06000E82, RVA 0x1486E44)
				switch (_003C_003E1__state)
				{
				case 0:
					_003C_003E1__state = -1;
					Blackout.ot(-1904f, "DsjzJINZZxVF1BChKBaNLXUQfe76tx444ct7OjoJ6mE=", null, new Color(1f, 0f, 0f, 1f));
					_003C_003E2__current = new WaitForSecondsRealtime(-4100f);
					_003C_003E1__state = 1;
					return true;
				case 1:
					_003C_003E1__state = -1;
					Application.Quit();
					return false;
				default:
					return false;
				}
			}
		}

		[IteratorStateMachine(typeof(_003CBye_003Ed__3))]
		private IEnumerator cte()
		{
			// Rebuilt from native code (token 0x06000E65, RVA 0x1485900)
			return new _003CBye_003Ed__3(0);
		}

		// [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]  // decoy: not in the shipped RuntimeInitializeOnLoads.json, so the game never runs it (KI-014)
		private static void elw()
		{
			// Rebuilt from native code (token 0x06000E66, RVA 0x1485980)
			if (!Application.isEditor && !Debug.isDebugBuild && Application.platform == RuntimePlatform.WindowsPlayer)
			{
				GameObject gameObject = new GameObject("8xcXEYg0nbEOds1tYdcepvblzVXijf42DBCEjgf9FoA=");
				DontDestroyOnLoad(gameObject);
				gameObject.AddComponent<MetaLicense>();
			}
		}

		private void hkc()
		{
			// Rebuilt from native code (token 0x06000E67, RVA 0x1485AE8)
			try
			{
				Core.AsyncInitialize();
				Entitlements.IsUserEntitledToApplication().OnComplete(Got);
			}
			catch (Exception ex)
			{
				Debug.LogError("s5E4ybu4TJCdC9MG0sQYVnj77gSN5EBzWXVVcELDeKY=" + ex.Message);
				Destroy(base.gameObject);
			}
		}

		private void iky()
		{
			// Rebuilt from native code (token 0x06000E68, RVA 0x1485CDC)
			try
			{
				Core.AsyncInitialize();
				Entitlements.IsUserEntitledToApplication().OnComplete(Got);
			}
			catch (Exception ex)
			{
				Debug.LogError("5O4I03ad0In76yfLsCv4WNu6wCJjZRjhBXiwDqkQX00=" + ex.Message);
				Destroy(base.gameObject);
			}
		}

		private void ody(Message m)
		{
			// Rebuilt from native code (token 0x06000E6A, RVA 0x1485ED8)
			if (!m.IsError)
			{
				Destroy(base.gameObject);
				return;
			}
			Debug.LogError("jc4gzPNqDy+V1KvPVQjllknk/IdNzlHFb0Zj207akiw=" + ((m.GetError() != null) ? m.GetError().Message : "f543SjarB4P0XU9ryIogTIurepSq/ua+fVtcrQc04Ls="));
			StartCoroutine(Bye());
		}

		[NotObfuscatedCause("Because of some type skipping settings.")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void Start()
		{
			// Rebuilt from native code (token 0x06000E6B, RVA 0x14860A0)
			try
			{
				Core.AsyncInitialize();
				Entitlements.IsUserEntitledToApplication().OnComplete(Got);
			}
			catch (Exception ex)
			{
				Debug.LogError("[Meta] no init: " + ex.Message);
				Destroy(base.gameObject);
			}
		}

		[IteratorStateMachine(typeof(_003CBye_003Ed__3))]
		private IEnumerator ns()
		{
			// Rebuilt from native code (token 0x06000E6C, RVA 0x1486294)
			return new _003CBye_003Ed__3(0);
		}

		private void ikf()
		{
			// Rebuilt from native code (token 0x06000E6D, RVA 0x14862EC)
			try
			{
				Core.AsyncInitialize();
				Entitlements.IsUserEntitledToApplication().OnComplete(Got);
			}
			catch (Exception ex)
			{
				Debug.LogError("H/IvnSJuL4VYkRIOQF9Zlq4iW78y33/VJ83+7cHf6os=" + ex.Message);
				Destroy(base.gameObject);
			}
		}

		[IteratorStateMachine(typeof(_003CBye_003Ed__3))]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private IEnumerator Bye()
		{
			// Rebuilt from native code (token 0x06000E6E, RVA 0x1486048)
			return new _003CBye_003Ed__3(0);
		}

		[IteratorStateMachine(typeof(_003CBye_003Ed__3))]
		private IEnumerator cmd()
		{
			// Rebuilt from native code (token 0x06000E6F, RVA 0x14864E0)
			return new _003CBye_003Ed__3(0);
		}

		private void nmk(Message m)
		{
			// Rebuilt from native code (token 0x06000E70, RVA 0x1486538)
			if (!m.IsError)
			{
				Destroy(base.gameObject);
				return;
			}
			Debug.LogError("fk+20Ztgndx5ku9/5f3lJRZQol/+goC3eczbTlp8wH0=" + ((m.GetError() != null) ? m.GetError().Message : "lCpJOmp770vdtzFr9z6YXXeH8OQ+W0P7z/5YzoROgvw="));
			StartCoroutine(Bye());
		}

		private void dle(Message m)
		{
			// Rebuilt from native code (token 0x06000E71, RVA 0x14866A8)
			if (!m.IsError)
			{
				Destroy(base.gameObject);
				return;
			}
			Debug.LogError("cuu7s6u7m2BXgkZRFMA6NH3X0ozcPjjmTmtrIiHHjzQ=" + ((m.GetError() != null) ? m.GetError().Message : "NJmFU92qy8xUg+fZ/am6PR6ZB3awb/UzstRkQE94Po8="));
			StartCoroutine(Bye());
		}

		[NotObfuscatedCause("Because of some type skipping settings.")]
		private void Got(Message m)
		{
			// Rebuilt from native code (token 0x06000E72, RVA 0x1486818)
			if (!m.IsError)
			{
				Destroy(base.gameObject);
				return;
			}
			Debug.LogError("[Meta] he dont own game: " + ((m.GetError() != null) ? m.GetError().Message : "?"));
			StartCoroutine(Bye());
		}

		[NotObfuscatedCause("Because of some type skipping settings.")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Has RuntimeInitializeOnLoadMethodAttribute.")]
		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		private static void Boot()
		{
			// Rebuilt from native code (token 0x06000E73, RVA 0x1486988)
			if (!Application.isEditor && !Debug.isDebugBuild && Application.platform == RuntimePlatform.Android)
			{
				GameObject gameObject = new GameObject("meta license");
				DontDestroyOnLoad(gameObject);
				gameObject.AddComponent<MetaLicense>();
			}
		}

		[IteratorStateMachine(typeof(_003CBye_003Ed__3))]
		private IEnumerator ndv()
		{
			// Rebuilt from native code (token 0x06000E74, RVA 0x1486AF0)
			return new _003CBye_003Ed__3(0);
		}
	}
}
