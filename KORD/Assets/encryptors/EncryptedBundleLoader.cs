using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;

[NotObfuscatedCause("Class: Because of some type skipping settings.")]
[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: Obfuscator - Compatibility : Has the DoNotObfuscateClassAttribute.")]
[NotObfuscatedCause("Class: Because of compatibility component: Obfuscator - Compatibility : Has the DoNotObfuscateClassAttribute.")]
[DoNotObfuscateClass]
public static class EncryptedBundleLoader
{
	// The five loader entry points share this iterator class (the binary's IteratorStateMachine attributes all name it),
	// so it is kept as written instead of being folded back into a yield method.
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[CompilerGenerated]
	private sealed class _003CLoadAndOpenScene_003Ed__2 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private int _003C_003E1__state;

		[NotObfuscatedCause("Because of some type skipping settings.")]
		private object _003C_003E2__current;

		[NotObfuscatedCause("Because of some type skipping settings.")]
		public string sceneName;

		[NotObfuscatedCause("Because of some type skipping settings.")]
		private byte[] _003Ckey_003E5__2;

		[NotObfuscatedCause("Because of some type skipping settings.")]
		private UnityWebRequest _003Creq_003E5__3;

		[NotObfuscatedCause("Because of some type skipping settings.")]
		private AssetBundleCreateRequest _003CbundleReq_003E5__4;

		[NotObfuscatedCause("Because of some type skipping settings.")]
		object IEnumerator<object>.Current
		{
			[NotObfuscatedCause("Because of some type skipping settings.")]
			[DebuggerHidden]
			get
			{
				// Rebuilt from native code (token 0x06000030, RVA 0x141D174)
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
				// Rebuilt from native code (token 0x06000041, RVA 0x141D904)
				return _003C_003E2__current;
			}
		}

		[SpecialName]
		[DebuggerHidden]
		private object nli()
		{
			// Rebuilt from native code (token 0x06000031, RVA 0x141D17C)
			return _003C_003E2__current;
		}

		[SpecialName]
		[DebuggerHidden]
		private object jld()
		{
			// Rebuilt from native code (token 0x06000032, RVA 0x141D184)
			return _003C_003E2__current;
		}

		[DebuggerHidden]
		private void lxb()
		{
			// Rebuilt from native code (token 0x06000033, RVA 0x141D18C)
			throw new NotSupportedException();
		}

		[SpecialName]
		[DebuggerHidden]
		private object fgc()
		{
			// Rebuilt from native code (token 0x06000034, RVA 0x141D1C4)
			return _003C_003E2__current;
		}

		[NotObfuscatedCause("Because of some type skipping settings.")]
		[NotObfuscatedCause("Because of compatibility component: .Net Framework - Compatibility : Is Special.")]
		private bool MoveNext()
		{
			// Rebuilt from native code (token 0x06000035, RVA 0x141D1CC)
			switch (_003C_003E1__state)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				if (_loadedBundle != null)
				{
					SceneManager.LoadScene(sceneName);
					return false;
				}
				_003Ckey_003E5__2 = CryptoHelper.GetDecryptionKey();
				if (_003Ckey_003E5__2 == null)
				{
					Application.Quit();
					return false;
				}
				_003Creq_003E5__3 = UnityWebRequest.Get(Path.Combine(Application.streamingAssetsPath, ENCRYPTED_BUNDLE));
				_003C_003E2__current = _003Creq_003E5__3.SendWebRequest();
				_003C_003E1__state = 1;
				return true;
			case 1:
			{
				_003C_003E1__state = -1;
				if (_003Creq_003E5__3.result != UnityWebRequest.Result.Success)
				{
					Application.Quit();
					return false;
				}
				byte[] array = CryptoHelper.Decrypt(_003Creq_003E5__3.downloadHandler.data, _003Ckey_003E5__2, CryptoHelper.GetIV());
				if (array == null)
				{
					Application.Quit();
					return false;
				}
				_003CbundleReq_003E5__4 = AssetBundle.LoadFromMemoryAsync(array);
				_003C_003E2__current = _003CbundleReq_003E5__4;
				_003C_003E1__state = 2;
				return true;
			}
			case 2:
				_003C_003E1__state = -1;
				_loadedBundle = _003CbundleReq_003E5__4.assetBundle;
				if (_loadedBundle == null)
				{
					Application.Quit();
					return false;
				}
				SceneManager.LoadScene(sceneName);
				return false;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		private void fme()
		{
			// Rebuilt from native code (token 0x06000036, RVA 0x141D51C)
		}

		[SpecialName]
		[DebuggerHidden]
		private object lh()
		{
			// Rebuilt from native code (token 0x06000037, RVA 0x141D520)
			return _003C_003E2__current;
		}

		private bool iwe()
		{
			// Rebuilt from native code (token 0x06000038, RVA 0x141D528)
			switch (_003C_003E1__state)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				if (_loadedBundle != null)
				{
					SceneManager.LoadScene(sceneName);
					return false;
				}
				_003Ckey_003E5__2 = CryptoHelper.GetDecryptionKey();
				if (_003Ckey_003E5__2 == null)
				{
					Application.Quit();
					return false;
				}
				_003Creq_003E5__3 = UnityWebRequest.Get(Path.Combine(Application.streamingAssetsPath, "B8pSrazaf3KcMQS9UXBCYnhoSX2gVxVbRIz5OoDHVQY="));
				_003C_003E2__current = _003Creq_003E5__3.SendWebRequest();
				_003C_003E1__state = 1;
				return true;
			case 1:
			{
				_003C_003E1__state = -1;
				if (_003Creq_003E5__3.result != UnityWebRequest.Result.Success)
				{
					Application.Quit();
					return false;
				}
				byte[] array = CryptoHelper.Decrypt(_003Creq_003E5__3.downloadHandler.data, _003Ckey_003E5__2, CryptoHelper.GetIV());
				if (array == null)
				{
					Application.Quit();
					return false;
				}
				_003CbundleReq_003E5__4 = AssetBundle.LoadFromMemoryAsync(array);
				_003C_003E2__current = _003CbundleReq_003E5__4;
				_003C_003E1__state = 2;
				return true;
			}
			case 2:
				_003C_003E1__state = -1;
				_loadedBundle = _003CbundleReq_003E5__4.assetBundle;
				if (_loadedBundle == null)
				{
					Application.Quit();
					return false;
				}
				SceneManager.LoadScene(sceneName);
				return false;
			}
		}

		[DebuggerHidden]
		private void byt()
		{
			// Rebuilt from native code (token 0x06000039, RVA 0x141D878)
		}

		[NotObfuscatedCause("Because of some type skipping settings.")]
		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			// Rebuilt from native code (token 0x0600003A, RVA 0x141D87C)
			throw new NotSupportedException();
		}

		[SpecialName]
		[DebuggerHidden]
		private object oy()
		{
			// Rebuilt from native code (token 0x0600003B, RVA 0x141D8B4)
			return _003C_003E2__current;
		}

		[NotObfuscatedCause("Because of some type skipping settings.")]
		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			// Rebuilt from native code (token 0x0600003C, RVA 0x141D8BC)
		}

		[DebuggerHidden]
		private void nho()
		{
			// Rebuilt from native code (token 0x0600003D, RVA 0x141D8C0)
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		public _003CLoadAndOpenScene_003Ed__2(int _003C_003E1__state)
		{
			// Rebuilt from native code (token 0x0600003E, RVA 0x141CF9C)
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		private void fwt()
		{
			// Rebuilt from native code (token 0x0600003F, RVA 0x141D8F8)
		}

		[SpecialName]
		[DebuggerHidden]
		private object jpl()
		{
			// Rebuilt from native code (token 0x06000040, RVA 0x141D8FC)
			return _003C_003E2__current;
		}
	}

	[NotObfuscatedCause("Because of some type skipping settings.")]
	private const string ENCRYPTED_BUNDLE = "main_scene.encrypted";

	[NotObfuscatedCause("Because of some type skipping settings.")]
	private static AssetBundle _loadedBundle;

	[NotObfuscatedCause("Because of some type skipping settings.")]
	[IteratorStateMachine(typeof(_003CLoadAndOpenScene_003Ed__2))]
	public static IEnumerator LoadAndOpenScene(string sceneName = "Main_Scene")
	{
		// Rebuilt from native code (token 0x0600002B, RVA 0x141CF30)
		return new _003CLoadAndOpenScene_003Ed__2(0)
		{
			sceneName = sceneName
		};
	}

	[IteratorStateMachine(typeof(_003CLoadAndOpenScene_003Ed__2))]
	public static IEnumerator lqc(string sceneName = "Main_Scene")
	{
		// Rebuilt from native code (token 0x0600002C, RVA 0x141CFC4)
		return new _003CLoadAndOpenScene_003Ed__2(0)
		{
			sceneName = sceneName
		};
	}

	[IteratorStateMachine(typeof(_003CLoadAndOpenScene_003Ed__2))]
	public static IEnumerator fkh(string sceneName = "Main_Scene")
	{
		// Rebuilt from native code (token 0x0600002D, RVA 0x141D030)
		return new _003CLoadAndOpenScene_003Ed__2(0)
		{
			sceneName = sceneName
		};
	}

	[IteratorStateMachine(typeof(_003CLoadAndOpenScene_003Ed__2))]
	public static IEnumerator oiy(string sceneName = "Main_Scene")
	{
		// Rebuilt from native code (token 0x0600002E, RVA 0x141D09C)
		return new _003CLoadAndOpenScene_003Ed__2(0)
		{
			sceneName = sceneName
		};
	}

	[IteratorStateMachine(typeof(_003CLoadAndOpenScene_003Ed__2))]
	public static IEnumerator kqm(string sceneName = "Main_Scene")
	{
		// Rebuilt from native code (token 0x0600002F, RVA 0x141D108)
		return new _003CLoadAndOpenScene_003Ed__2(0)
		{
			sceneName = sceneName
		};
	}
}
