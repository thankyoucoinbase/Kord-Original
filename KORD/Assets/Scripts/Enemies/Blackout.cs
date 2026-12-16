using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.UI;

namespace GorillaLocomotion
{
	[NotObfuscatedCause("Class: Because the type might be a type called through reflection.")]
	[NotObfuscatedCause("Namespace: Because the type might be a type called through reflection.")]
	public class Blackout : MonoBehaviour
	{
		// .ctor rebuilt from native code (token 0x060003BF, RVA 0x144F324): only calls the base constructor
		private const int cae = 5;

		[NotObfuscatedCause("Because of compatibility component: .Net Framework - Compatibility : Is a special name.")]
		private static Blackout current;

		private Camera caf;

		private CameraClearFlags cag;

		private Color cah;

		private int cai;

		private float caj;

		private Text cak;

		private ev cal;

		private bool can;

		private bool cao;

		private float cap;

		public static void inl(float a, string b, Font c, Color d)
		{
			// Rebuilt from native code (token 0x060003BB, RVA 0x144E650)
			if (!current)
			{
				Camera main = Camera.main;
				if ((bool)main)
				{
					current = new GameObject("KAQqsn51s+QbhAKLINd7yiBIUNJxMdFBdiBpSPO9H9A=").AddComponent<Blackout>();
					current.ou(main, a, b, c, d);
				}
			}
			else
			{
				current.caj = Mathf.Max(current.caj, Time.time + a);
				current.cak.text = b;
			}
		}

		private void ou(Camera a, float b, string c, Font d, Color e)
		{
			// Rebuilt from native code (token 0x060003BC, RVA 0x144E8A8)
			caf = a;
			caj = Time.time + b;
			cag = caf.clearFlags;
			cah = caf.backgroundColor;
			cai = caf.cullingMask;
			caf.clearFlags = CameraClearFlags.Color;
			caf.backgroundColor = Color.black;
			caf.cullingMask = 32;
			cap = AudioListener.volume;
			AudioListener.volume = 0f;
			cal = ev.bqf();
			if ((bool)cal)
			{
				cal.bqk(cal.bqg());
				can = cal.enabled;
				cal.enabled = false;
				if (cal.TryGetComponent<Rigidbody>(out Rigidbody component))
				{
					cao = component.isKinematic;
					component.velocity = Vector3.zero;
					component.isKinematic = true;
				}
			}
			base.gameObject.layer = cae;
			Canvas canvas = base.gameObject.AddComponent<Canvas>();
			canvas.renderMode = RenderMode.ScreenSpaceCamera;
			canvas.worldCamera = caf;
			canvas.planeDistance = Mathf.Max(caf.nearClipPlane * 2f, 0.5f);
			canvas.sortingOrder = 32000;
			CanvasScaler canvasScaler = base.gameObject.AddComponent<CanvasScaler>();
			canvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
			canvasScaler.referenceResolution = new Vector2(1000f, 1000f);
			canvasScaler.matchWidthOrHeight = 0.5f;
			GameObject gameObject = new GameObject("Text", typeof(RectTransform));
			gameObject.layer = cae;
			RectTransform rectTransform = (RectTransform)gameObject.transform;
			rectTransform.SetParent(base.transform, false);
			rectTransform.anchorMin = Vector2.zero;
			rectTransform.anchorMax = Vector2.one;
			rectTransform.offsetMin = (rectTransform.offsetMax = Vector2.zero);
			cak = gameObject.AddComponent<Text>();
			cak.font = ((bool)d ? d : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"));
			cak.fontSize = 64;
			cak.alignment = TextAnchor.MiddleCenter;
			cak.horizontalOverflow = HorizontalWrapMode.Overflow;
			cak.verticalOverflow = VerticalWrapMode.Overflow;
			cak.raycastTarget = false;
			cak.color = e;
			cak.text = c;
		}

		private void dak()
		{
			// Rebuilt from native code (token 0x060003BD, RVA 0x144F01C)
			if (!caf || Time.time >= caj)
			{
				Destroy(base.gameObject);
			}
		}

		public static void ot(float a, string b, Font c, Color d)
		{
			// Rebuilt from native code (token 0x060003BE, RVA 0x144F0CC)
			if (!current)
			{
				Camera main = Camera.main;
				if ((bool)main)
				{
					current = new GameObject("Blackout").AddComponent<Blackout>();
					current.ou(main, a, b, c, d);
				}
			}
			else
			{
				current.caj = Mathf.Max(current.caj, Time.time + a);
				current.cak.text = b;
			}
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void OnDestroy()
		{
			// Rebuilt from native code (token 0x060003C0, RVA 0x144F32C)
			if ((bool)caf)
			{
				caf.clearFlags = cag;
				caf.backgroundColor = cah;
				caf.cullingMask = cai;
			}
			AudioListener.volume = cap;
			if ((bool)cal)
			{
				if (cal.TryGetComponent<Rigidbody>(out Rigidbody component))
				{
					component.isKinematic = cao;
				}
				cal.enabled = can;
				cal.bqk(cal.bqg());
			}
			if (current == this)
			{
				current = null;
			}
		}

		private void hwl()
		{
			// Rebuilt from native code (token 0x060003C1, RVA 0x144F4DC)
			if ((bool)caf)
			{
				caf.clearFlags = cag;
				caf.backgroundColor = cah;
				caf.cullingMask = cai;
			}
			AudioListener.volume = cap;
			if ((bool)cal)
			{
				if (cal.TryGetComponent<Rigidbody>(out Rigidbody component))
				{
					component.isKinematic = cao;
				}
				cal.enabled = can;
				cal.bqk(cal.bqg());
			}
			if (current == this)
			{
				current = null;
			}
		}

		public static void ctr(float a, string b, Font c, Color d)
		{
			// Rebuilt from native code (token 0x060003C2, RVA 0x144F68C)
			if (!current)
			{
				Camera main = Camera.main;
				if ((bool)main)
				{
					current = new GameObject("6Pa9e/sgnfC3piiz6Vmrd8zsLEcFu78izOXETVOv2as=").AddComponent<Blackout>();
					current.ou(main, a, b, c, d);
				}
			}
			else
			{
				current.caj = Mathf.Max(current.caj, Time.time + a);
				current.cak.text = b;
			}
		}

		private void fpw()
		{
			// Rebuilt from native code (token 0x060003C3, RVA 0x144F8E4)
			if ((bool)caf)
			{
				caf.clearFlags = cag;
				caf.backgroundColor = cah;
				caf.cullingMask = cai;
			}
			AudioListener.volume = cap;
			if ((bool)cal)
			{
				if (cal.TryGetComponent<Rigidbody>(out Rigidbody component))
				{
					component.isKinematic = cao;
				}
				cal.enabled = can;
				cal.bqk(cal.bqg());
			}
			if (current == this)
			{
				current = null;
			}
		}

		public static void lss(float a, string b, Font c, Color d)
		{
			// Rebuilt from native code (token 0x060003C4, RVA 0x144FA94)
			if (!current)
			{
				Camera main = Camera.main;
				if ((bool)main)
				{
					current = new GameObject("c50ftjFAxG8/61sFQQT5sinWzrAkoluolcj30bEgG7k=").AddComponent<Blackout>();
					current.ou(main, a, b, c, d);
				}
			}
			else
			{
				current.caj = Mathf.Max(current.caj, Time.time + a);
				current.cak.text = b;
			}
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void Update()
		{
			// Rebuilt from native code (token 0x060003C5, RVA 0x144FCEC)
			if (!caf || Time.time >= caj)
			{
				Destroy(base.gameObject);
			}
		}

		public static void glm(float a, string b, Font c, Color d)
		{
			// Rebuilt from native code (token 0x060003C6, RVA 0x144FD9C)
			if (!current)
			{
				Camera main = Camera.main;
				if ((bool)main)
				{
					current = new GameObject("KRn/zgCqYBrLCB1YHXXxfAeR18rmafYz6DtdDGvxXWU=").AddComponent<Blackout>();
					current.ou(main, a, b, c, d);
				}
			}
			else
			{
				current.caj = Mathf.Max(current.caj, Time.time + a);
				current.cak.text = b;
			}
		}

		private void lgw()
		{
			// Rebuilt from native code (token 0x060003C7, RVA 0x144FFF4)
			if (!caf || Time.time >= caj)
			{
				Destroy(base.gameObject);
			}
		}

		private void dvj()
		{
			// Rebuilt from native code (token 0x060003C8, RVA 0x14500A4)
			if ((bool)caf)
			{
				caf.clearFlags = cag;
				caf.backgroundColor = cah;
				caf.cullingMask = cai;
			}
			AudioListener.volume = cap;
			if ((bool)cal)
			{
				if (cal.TryGetComponent<Rigidbody>(out Rigidbody component))
				{
					component.isKinematic = cao;
				}
				cal.enabled = can;
				cal.bqk(cal.bqg());
			}
			if (current == this)
			{
				current = null;
			}
		}
	}
}
