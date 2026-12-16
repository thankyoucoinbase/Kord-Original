using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.UI;

public class cy : MonoBehaviour
{
	// .ctor rebuilt from native code (token 0x060008D1, RVA 0x1545544): only calls the base constructor

	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class cx : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int cno;

		private object cnp;

		public cy cnq;

		public Camera cnr;

		public Sprite cns;

		public AudioClip cnu;

		public float cnv;

		public float cnw;

		private Image cnx;

		private ev cny;

		private bool cnz;

		private RectTransform coa;

		private float cob;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return bbk();
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return bbm();
			}
		}

		[DebuggerHidden]
		private void jgo()
		{
			// Rebuilt from native code (token 0x060008DD, RVA 0x1546824)
		}

		[NotObfuscatedCause("Because of compatibility component: .Net Framework - Compatibility : Is Special.")]
		private bool MoveNext()
		{
			// Rebuilt from native code (token 0x060008DE, RVA 0x1546828)
			int num = cno;
			cy cy2 = cnq;
			if (num != 0)
			{
				if (num != 1)
				{
					return false;
				}
				cno = -1;
				cob += Time.unscaledDeltaTime;
			}
			else
			{
				cno = -1;
				cy2.coe = AudioListener.volume;
				cy2.gameObject.layer = 5;
				Canvas canvas = cy2.gameObject.AddComponent<Canvas>();
				canvas.renderMode = RenderMode.ScreenSpaceCamera;
				canvas.worldCamera = cnr;
				canvas.planeDistance = Mathf.Max(cnr.nearClipPlane * 2f, 0.08f);
				canvas.sortingOrder = 32500;
				Image image = cy2.bbp("bg").AddComponent<Image>();
				image.color = new Color(0f, 0f, 0f, 1f);
				cnx = null;
				if (cns)
				{
					cnx = cy2.bbp("pic").AddComponent<Image>();
					cnx.sprite = cns;
				}
				cny = ev.jpx();
				cnz = cny && cny.disableMovement;
				if (cny)
				{
					cny.disableMovement = true;
				}
				if (cnu)
				{
					AudioSource audioSource = cy2.gameObject.AddComponent<AudioSource>();
					audioSource.spatialBlend = 0f;
					audioSource.clip = cnu;
					audioSource.volume = cnv;
					audioSource.Play();
				}
				coa = (cnx ? cnx : image).rectTransform;
				cob = 0f;
			}
			if (cob < cnw)
			{
				coa.anchoredPosition = new Vector2(UnityEngine.Random.Range(-18f, 18f), UnityEngine.Random.Range(-18f, 18f));
				if (cnx)
				{
					cnx.color = new Color(1f, 1f, 1f, (UnityEngine.Random.value < 0.15f) ? 0.3f : 1f);
				}
				AudioListener.volume = (UnityEngine.Random.value < 0.4f) ? (cy2.coe * UnityEngine.Random.value) : cy2.coe;
				cnp = null;
				cno = 1;
				return true;
			}
			cy2.cof = true;
			AudioListener.volume = cy2.coe;
			if (cny)
			{
				cny.disableMovement = cnz;
			}
			coc = null;
			UnityEngine.Object.Destroy(cy2.gameObject);
			cy2.cod?.Invoke();
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		private void bbl()
		{
			// Rebuilt from native code (token 0x060008DF, RVA 0x1546E0C)
			throw new NotSupportedException();
		}

		void IEnumerator.Reset()
		{
			//ILSpy generated this explicit interface implementation from .override directive in bbl
			this.bbl();
		}

		[DebuggerHidden]
		private object bbk()
		{
			// Rebuilt from native code (token 0x060008E0, RVA 0x1546E44)
			return cnp;
		}

		[DebuggerHidden]
		public cx(int a)
		{
			// Rebuilt from native code (token 0x060008E1, RVA 0x1545BE0)
			cno = a;
		}

		[DebuggerHidden]
		private object bbm()
		{
			// Rebuilt from native code (token 0x060008E2, RVA 0x1546E4C)
			return cnp;
		}

		[DebuggerHidden]
		private void ddu()
		{
			// Rebuilt from native code (token 0x060008E3, RVA 0x1546E54)
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		private void kzm()
		{
			// Rebuilt from native code (token 0x060008E4, RVA 0x1546E8C)
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		private void bbj()
		{
			// Rebuilt from native code (token 0x060008E5, RVA 0x1546EC4)
		}

		void IDisposable.Dispose()
		{
			//ILSpy generated this explicit interface implementation from .override directive in bbj
			this.bbj();
		}

		[DebuggerHidden]
		private void btv()
		{
			// Rebuilt from native code (token 0x060008E6, RVA 0x1546EC8)
		}
	}

	private static cy coc;

	private Action cod;

	private float coe;

	private bool cof;

	public static void bbn(float a, Sprite b, AudioClip c, float d, Action e)
	{
		// Rebuilt from native code (token 0x060008CF, RVA 0x1544F4C)
		if (coc)
		{
			coc.cod += e;
			return;
		}
		Camera main = Camera.main;
		if (main == null)
		{
			e?.Invoke();
			return;
		}
		coc = new GameObject("crash").AddComponent<cy>();
		coc.cod = e;
		coc.StartCoroutine(coc.bbo(main, Mathf.Max(a, 0.1f), b, c, d));
	}

	private GameObject jvb(string a)
	{
		// Rebuilt from native code (token 0x060008D0, RVA 0x15452C0)
		GameObject gameObject = new GameObject(a, typeof(RectTransform));
		gameObject.layer = 5;
		RectTransform rectTransform = (RectTransform)gameObject.transform;
		rectTransform.SetParent(transform, false);
		rectTransform.anchorMin = Vector2.zero;
		rectTransform.anchorMax = Vector2.one;
		rectTransform.offsetMin = (rectTransform.offsetMax = Vector2.zero);
		return gameObject;
	}

	private GameObject jsb(string a)
	{
		// Rebuilt from native code (token 0x060008D2, RVA 0x154554C)
		GameObject gameObject = new GameObject(a, typeof(RectTransform));
		gameObject.layer = 5;
		RectTransform rectTransform = (RectTransform)gameObject.transform;
		rectTransform.SetParent(transform, false);
		rectTransform.anchorMin = Vector2.zero;
		rectTransform.anchorMax = Vector2.one;
		rectTransform.offsetMin = (rectTransform.offsetMax = Vector2.zero);
		return gameObject;
	}

	private void nge()
	{
		// Rebuilt from native code (token 0x060008D3, RVA 0x15457D0)
		if (!cof)
		{
			AudioListener.volume = coe;
		}
		if (coc == this)
		{
			coc = null;
		}
	}

	private GameObject bbp(string a)
	{
		// Rebuilt from native code (token 0x060008D4, RVA 0x154588C)
		GameObject gameObject = new GameObject(a, typeof(RectTransform));
		gameObject.layer = 5;
		RectTransform rectTransform = (RectTransform)gameObject.transform;
		rectTransform.SetParent(transform, false);
		rectTransform.anchorMin = Vector2.zero;
		rectTransform.anchorMax = Vector2.one;
		rectTransform.offsetMin = (rectTransform.offsetMax = Vector2.zero);
		return gameObject;
	}

	[IteratorStateMachine(typeof(cx))]
	private IEnumerator cex(Camera a, float b, Sprite c, AudioClip d, float e)
	{
		// Rebuilt from native code (token 0x060008D5, RVA 0x1545B10)
		return new cx(0)
		{
			cnq = this,
			cnr = a,
			cnw = b,
			cns = c,
			cnu = d,
			cnv = e
		};
	}

	public static void iku(float a, Sprite b, AudioClip c, float d, Action e)
	{
		// Rebuilt from native code (token 0x060008D6, RVA 0x1545C08)
		if (coc)
		{
			coc.cod += e;
			return;
		}
		Camera main = Camera.main;
		if (main == null)
		{
			e?.Invoke();
			return;
		}
		coc = new GameObject("iyoEPa1Xj4ZCnU++OjD0av6jg8CQo/oJeJDvPcJ1dTs=").AddComponent<cy>();
		coc.cod = e;
		coc.StartCoroutine(coc.bbo(main, Mathf.Max(a, -3797f), b, c, d));
	}

	public static void fff(float a, Sprite b, AudioClip c, float d, Action e)
	{
		// Rebuilt from native code (token 0x060008D7, RVA 0x1545EAC)
		if (coc)
		{
			coc.cod += e;
			return;
		}
		Camera main = Camera.main;
		if (main == null)
		{
			e?.Invoke();
			return;
		}
		coc = new GameObject("oVKWJTGdqNXk7GLZFAF/E397JiLEk2xsuaHh1DR0mnE=").AddComponent<cy>();
		coc.cod = e;
		coc.StartCoroutine(coc.bbo(main, Mathf.Max(a, 5142f), b, c, d));
	}

	[IteratorStateMachine(typeof(cx))]
	private IEnumerator cma(Camera a, float b, Sprite c, AudioClip d, float e)
	{
		// Rebuilt from native code (token 0x060008D8, RVA 0x1546150)
		return new cx(0)
		{
			cnq = this,
			cnr = a,
			cnw = b,
			cns = c,
			cnu = d,
			cnv = e
		};
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDestroy()
	{
		// Rebuilt from native code (token 0x060008D9, RVA 0x1546220)
		if (!cof)
		{
			AudioListener.volume = coe;
		}
		if (coc == this)
		{
			coc = null;
		}
	}

	public static void mtd(float a, Sprite b, AudioClip c, float d, Action e)
	{
		// Rebuilt from native code (token 0x060008DA, RVA 0x15462DC)
		if (coc)
		{
			coc.cod += e;
			return;
		}
		Camera main = Camera.main;
		if (main == null)
		{
			e?.Invoke();
			return;
		}
		coc = new GameObject("NrUauTx53FLHJJALTFb0/QPsBNb5DuUqbI+706FvUvE=").AddComponent<cy>();
		coc.cod = e;
		coc.StartCoroutine(coc.bbo(main, Mathf.Max(a, 7202f), b, c, d));
	}

	public static void cag(float a, Sprite b, AudioClip c, float d, Action e)
	{
		// Rebuilt from native code (token 0x060008DB, RVA 0x1546580)
		if (coc)
		{
			coc.cod += e;
			return;
		}
		Camera main = Camera.main;
		if (main == null)
		{
			e?.Invoke();
			return;
		}
		coc = new GameObject("y8r5xT6tRnLMR9uuVYvfNnGubaHFJ8/vTa29CLBX0p8=").AddComponent<cy>();
		coc.cod = e;
		coc.StartCoroutine(coc.bbo(main, Mathf.Max(a, 5605f), b, c, d));
	}

	[IteratorStateMachine(typeof(cx))]
	private IEnumerator bbo(Camera a, float b, Sprite c, AudioClip d, float e)
	{
		// Rebuilt from native code (token 0x060008DC, RVA 0x15451F0)
		return new cx(0)
		{
			cnq = this,
			cnr = a,
			cnw = b,
			cns = c,
			cnu = d,
			cnv = e
		};
	}
}
