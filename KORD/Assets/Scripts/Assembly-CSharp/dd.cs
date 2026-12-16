using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using Svyaz;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(bl))]
public class dd : bf<de>
{
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class db
	{
		// .ctor rebuilt from native code (token 0x06000962, RVA 0x1553C48): only calls the base constructor

		public string cpe;

		internal void gtg()
		{
			// Rebuilt from native code (token 0x06000960, RVA 0x1559184)
			cc.td(cpe);
		}

		internal void lyt()
		{
			// Rebuilt from native code (token 0x06000961, RVA 0x1559190)
			cc.td(cpe);
		}

		internal void ifu()
		{
			// Rebuilt from native code (token 0x06000963, RVA 0x155919C)
			cc.td(cpe);
		}

		internal void bce()
		{
			// Rebuilt from native code (token 0x06000964, RVA 0x15591A8)
			cc.td(cpe);
		}
	}

	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class dc : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int cpf;

		private object cpg;

		public dd cph;

		private GameObject cpi;

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return bci();
			}
		}

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return bcg();
			}
		}

		[DebuggerHidden]
		public dc(int a)
		{
			// Rebuilt from native code (token 0x06000965, RVA 0x1553E3C)
			cpf = a;
		}

		[DebuggerHidden]
		private void bfc()
		{
			// Rebuilt from native code (token 0x06000966, RVA 0x15591B4)
			throw new NotSupportedException();
		}

		[SpecialName]
		[DebuggerHidden]
		private object gru()
		{
			// Rebuilt from native code (token 0x06000967, RVA 0x15591EC)
			return cpg;
		}

		[SpecialName]
		[DebuggerHidden]
		private object hcb()
		{
			// Rebuilt from native code (token 0x06000968, RVA 0x15591F4)
			return cpg;
		}

		[DebuggerHidden]
		private void mam()
		{
			// Rebuilt from native code (token 0x06000969, RVA 0x15591FC)

		}

		[DebuggerHidden]
		private object bci()
		{
			// Rebuilt from native code (token 0x0600096A, RVA 0x1559200)
			return cpg;
		}

		[DebuggerHidden]
		private void bch()
		{
			// Rebuilt from native code (token 0x0600096B, RVA 0x1559208)
			throw new NotSupportedException();
		}

		void IEnumerator.Reset()
		{
			//ILSpy generated this explicit interface implementation from .override directive in bch
			this.bch();
		}

		[SpecialName]
		[DebuggerHidden]
		private object hiy()
		{
			// Rebuilt from native code (token 0x0600096C, RVA 0x1559240)
			return cpg;
		}

		[SpecialName]
		[DebuggerHidden]
		private object hyw()
		{
			// Rebuilt from native code (token 0x0600096D, RVA 0x1559248)
			return cpg;
		}

		[SpecialName]
		[DebuggerHidden]
		private object efg()
		{
			// Rebuilt from native code (token 0x0600096E, RVA 0x1559250)
			return cpg;
		}

		[DebuggerHidden]
		private void iey()
		{
			// Rebuilt from native code (token 0x0600096F, RVA 0x1559258)

		}

		[SpecialName]
		[DebuggerHidden]
		private object huc()
		{
			// Rebuilt from native code (token 0x06000970, RVA 0x155925C)
			return cpg;
		}

		[DebuggerHidden]
		private void bcf()
		{
			// Rebuilt from native code (token 0x06000971, RVA 0x1559264)

		}

		void IDisposable.Dispose()
		{
			//ILSpy generated this explicit interface implementation from .override directive in bcf
			this.bcf();
		}

		[DebuggerHidden]
		private void knt()
		{
			// Rebuilt from native code (token 0x06000972, RVA 0x1559268)
			throw new NotSupportedException();
		}

		[SpecialName]
		[DebuggerHidden]
		private object bmq()
		{
			// Rebuilt from native code (token 0x06000973, RVA 0x15592A0)
			return cpg;
		}

		[SpecialName]
		[DebuggerHidden]
		private object giy()
		{
			// Rebuilt from native code (token 0x06000974, RVA 0x15592A8)
			return cpg;
		}

		[DebuggerHidden]
		private object bcg()
		{
			// Rebuilt from native code (token 0x06000975, RVA 0x15592B0)
			return cpg;
		}

		[NotObfuscatedCause("Because of compatibility component: .Net Framework - Compatibility : Is Special.")]
		private bool MoveNext()
		{
			// Rebuilt from native code (token 0x06000976, RVA 0x15592B8)
			switch (cpf)
			{
			case 0:
				cpi = null;
				cpf = -1;
				if (cph.stingerImage && Camera.main)
				{
					cpi = bcs("stinger", Camera.main, 32200);
					Image image = bct(cpi.transform).AddComponent<Image>();
					image.sprite = cph.stingerImage;
					image.raycastTarget = false;
				}
				if (cph.stingerSound)
				{
					cph.bcr(cph.stingerSound, Vector3.zero, 1f, 0f);
				}
				cpg = new WaitForSeconds(cph.stingerTime);
				cpf = 1;
				return true;
			case 1:
				cpf = -1;
				if (cpi)
				{
					UnityEngine.Object.Destroy(cpi);
				}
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
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public static dd Instance;

	[Tooltip("how many second between feast. random x to y")]
	[Header("feast when")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Vector2 every;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("he kill this much = feast over. not enough people = less")]
	[Min(1f)]
	public int killsToEnd;

	[Tooltip("he dont kill this long (second) = game crash and he go to lair of тихо")]
	[Min(1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float lairAfter;

	[Tooltip("lair scene name. empty = take from тихо (Resources/Tiho). must be in Build Settings")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public string lairScene;

	[Header("knife (everybody see)")]
	[Tooltip("knife prefab. NO collider on him or eater climb on own knife")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject knifePrefab;

	[Tooltip("knife in right hand. off = left")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool rightHand;

	[Tooltip("move knife in hand until it look good")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Vector3 knifeLocalPosition;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Vector3 knifeLocalEuler;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Vector3 knifeLocalScale;

	[Tooltip("hand this close to body = dead, meter")]
	[Min(0f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float knifeReach;

	[Tooltip("second wait after kill. so 1 swing = 1 kill not 50")]
	[Min(0.1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float killCooldown;

	[Header("eater see (only him)")]
	[Tooltip("food pictures. every player become one. empty = players look normal")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Sprite[] foods;

	[Tooltip("how tall food is, meter")]
	[Min(0.1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float foodSize;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("screen color")]
	public Color tint;

	[Range(0f, 1f)]
	[Tooltip("how much color when max")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float maxTint;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Min(0.5f)]
	[Tooltip("second until color and music is max")]
	public float rampTime;

	[Tooltip("music get louder slow. empty = no music")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public AudioClip music;

	[Range(0f, 1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float maxMusicVolume;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Header("FEAST text (only him)")]
	public string feastText;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("empty = default font")]
	public Font feastFont;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Color feastColor;

	[Tooltip("FEAST come every x-y second. more fast when he dont kill")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Vector2 flashEvery;

	[Tooltip("how long FEAST stay, second")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Min(0.02f)]
	public float flashTime;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Min(1f)]
	public int flashSize;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Header("kill")]
	[Tooltip("chance eater see stinger when he kill")]
	[Range(0f, 1f)]
	public float stingerChance;

	[Tooltip("picture eater see. empty = nothing")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Sprite stingerImage;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public AudioClip stingerSound;

	[Tooltip("how long picture stay, second")]
	[Min(0.05f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float stingerTime;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("everybody hear this on dead guy, 3d. empty = nothing")]
	public AudioClip killSound;

	[Range(0f, 1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float killVolume;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Header("fake crash")]
	[Tooltip("picture when game 'crash'. empty = black")]
	public Sprite crashImage;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("broken sound when crash. empty = nothing")]
	public AudioClip crashSound;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Range(0f, 1f)]
	public float crashVolume;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("dead guy crash this long then respawn, second")]
	[Min(0.1f)]
	public float victimCrash;

	[Min(0.1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("eater crash this long then lair, second")]
	public float lairCrash;

	private RealtimeAvatarManager cpj;

	[NotObfuscatedCause("Because of compatibility component: .Net Framework - Compatibility : Is a special name.")]
	private float next;

	private string cpk;

	private GameObject cpl;

	private int cpm;

	private bool cpn;

	private bool cpo;

	private bool cpp;

	private float cpq;

	private float cpr;

	private float cps;

	private float cpt;

	private float cpu;

	private GameObject cpv;

	private Image cpw;

	private Text cpx;

	private AudioSource cpy;

	private Dictionary<int, GameObject> cpz;

	private Dictionary<int, List<Renderer>> cqa;

	private Dictionary<int, float> cqb;

	private void vl()
	{
		// Rebuilt from native code (token 0x0600092D, RVA 0x154D1B4)
		if (mq() == null || md() == null || !md().hl())
		{
			return;
		}
		if (cpj == null)
		{
			cpj = UnityEngine.Object.FindAnyObjectByType<RealtimeAvatarManager>();
		}
		if (cpj == null)
		{
			return;
		}
		int num = md().hs();
		int num2 = mq().bcv() - 1;
		string text = mq().bdb() ?? "hupqjf5Qq4wriKxRjNPWTCm+XxgGo0DRtbJkt1cW/Hk=";
		if (cpk == null)
		{
			cpk = text;
		}
		if (text != cpk)
		{
			cpk = text;
			int num3 = text.IndexOf('\uFFC3');
			if (num3 >= 1 && int.TryParse(text.Substring(num3 + 1), out int result))
			{
				if (killSound && cpj.kx().TryGetValue(result, out RealtimeAvatar value) && value)
				{
					bcr(killSound, (value.kg() ? value.kg() : value.transform).position, killVolume, 1328f);
				}
				if (result == num)
				{
					cy.bbn(victimCrash, crashImage, crashSound, crashVolume, bcp);
				}
			}
		}
		if (cpm != num2)
		{
			if (cpl)
			{
				Destroy(cpl);
			}
			cpl = null;
			cpm = num2;
		}
		if (num2 >= 0 && cpl == null && knifePrefab != null && cpj.kx().TryGetValue(num2, out RealtimeAvatar value2) && value2 != null)
		{
			Transform transform = rightHand ? value2.ki() : value2.kh();
			if (transform != null)
			{
				cpl = Instantiate(knifePrefab, transform);
				cpl.transform.localPosition = knifeLocalPosition;
				cpl.transform.localEulerAngles = knifeLocalEuler;
				cpl.transform.localScale = knifeLocalScale;
			}
		}
		if (num2 == num)
		{
			if (cpn)
			{
				bcl(num);
			}
			else if (!cpo)
			{
				bck();
				if (cpn)
				{
					bcl(num);
				}
			}
		}
		else
		{
			if (cpn)
			{
				bcn();
			}
			cpo = false;
		}
		bool flag = true;
		foreach (int key in cpj.kx().Keys)
		{
			if (key < num)
			{
				flag = false;
			}
		}
		if (flag)
		{
			bcj(num2);
		}
	}

	protected virtual void lkc(de a, de b)
	{
		// Rebuilt from native code (token 0x0600092E, RVA 0x154F910)
		cpk = null;
	}

	protected virtual void ddv(de a, de b)
	{
		// Rebuilt from native code (token 0x0600092F, RVA 0x154F924)
		cpk = null;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		// Rebuilt from native code (token 0x06000930, RVA 0x154F938)
		Instance = this;
	}

	private void qz()
	{
		// Rebuilt from native code (token 0x06000931, RVA 0x154F990)
		if (mq() == null || md() == null || !md().hl())
		{
			return;
		}
		if (cpj == null)
		{
			cpj = UnityEngine.Object.FindAnyObjectByType<RealtimeAvatarManager>();
		}
		if (cpj == null)
		{
			return;
		}
		int num = md().hs();
		int num2 = mq().bcv() - 1;
		string text = mq().bdb() ?? "pctYicWweiyz2+fL9r9iG442w1TKDoYZ6l4gFIjqsuM=";
		if (cpk == null)
		{
			cpk = text;
		}
		if (text != cpk)
		{
			cpk = text;
			int num3 = text.IndexOf('\u0017');
			if (num3 >= 1 && int.TryParse(text.Substring(num3 + 1), out int result))
			{
				if (killSound && cpj.kx().TryGetValue(result, out RealtimeAvatar value) && value)
				{
					bcr(killSound, (value.kg() ? value.kg() : value.transform).position, killVolume, -9198f);
				}
				if (result == num)
				{
					cy.bbn(victimCrash, crashImage, crashSound, crashVolume, bcp);
				}
			}
		}
		if (cpm != num2)
		{
			if (cpl)
			{
				Destroy(cpl);
			}
			cpl = null;
			cpm = num2;
		}
		if (num2 >= 0 && cpl == null && knifePrefab != null && cpj.kx().TryGetValue(num2, out RealtimeAvatar value2) && value2 != null)
		{
			Transform transform = rightHand ? value2.ki() : value2.kh();
			if (transform != null)
			{
				cpl = Instantiate(knifePrefab, transform);
				cpl.transform.localPosition = knifeLocalPosition;
				cpl.transform.localEulerAngles = knifeLocalEuler;
				cpl.transform.localScale = knifeLocalScale;
			}
		}
		if (num2 == num)
		{
			if (cpn)
			{
				bcl(num);
			}
			else if (!cpo)
			{
				bck();
				if (cpn)
				{
					bcl(num);
				}
			}
		}
		else
		{
			if (cpn)
			{
				bcn();
			}
			cpo = false;
		}
		bool flag = true;
		foreach (int key in cpj.kx().Keys)
		{
			if (key < num)
			{
				flag = false;
			}
		}
		if (flag)
		{
			bcj(num2);
		}
	}

	private void nju()
	{
		// Rebuilt from native code (token 0x06000932, RVA 0x15500EC)
		cpn = true;
		cpq = cpr = Time.time;
		cpt = Time.time + UnityEngine.Random.Range(flashEvery.x, flashEvery.y);
		cqb.Clear();
		bd.Deaf = true;
		bco(true);
		Camera main = Camera.main;
		if (main)
		{
			cpv = bcs("Er9Ug+2KdoMy6SZ0TzdAY8/KqLs2kOmij+iLlrPeKPo=", main, 83);
			cpw = bct(cpv.transform).AddComponent<Image>();
			cpw.color = new Color(tint.r, tint.g, tint.b, -4317f);
			cpw.raycastTarget = false;
			cpx = bct(cpv.transform).AddComponent<Text>();
			cpx.font = feastFont ? feastFont : Resources.GetBuiltinResource<Font>("C3hBsnMHmx9thrLqsPwZqBANqPlYgdWy8wT+39BTwSs=");
			cpx.fontSize = flashSize;
			cpx.alignment = TextAnchor.MiddleCenter;
			cpx.horizontalOverflow = HorizontalWrapMode.Overflow;
			cpx.verticalOverflow = VerticalWrapMode.Overflow;
			cpx.raycastTarget = false;
			cpx.color = feastColor;
			cpx.text = feastText;
			cpx.enabled = false;
		}
		if (!music)
		{
			return;
		}
		cpy = new GameObject("kHUrxyIcVqEgFiNi8KU3j3wKzhpS6oGJo4+/bgi7Txo=").AddComponent<AudioSource>();
		cpy.transform.SetParent(transform, false);
		cpy.clip = music;
		cpy.loop = true;
		cpy.spatialBlend = -4627f;
		cpy.volume = -1198f;
		cpy.Play();
	}

	private void mze()
	{
		// Rebuilt from native code (token 0x06000933, RVA 0x1550AB4)
		cpn = false;
		bd.Deaf = false;
		bco(false);
		if (cpv)
		{
			Destroy(cpv);
		}
		if (cpy)
		{
			Destroy(cpy.gameObject);
		}
		foreach (KeyValuePair<int, List<Renderer>> item in cqa)
		{
			foreach (Renderer renderer in item.Value)
			{
				if (renderer)
				{
					renderer.enabled = true;
				}
			}
		}
		cqa.Clear();
		foreach (KeyValuePair<int, GameObject> item2 in cpz)
		{
			if (item2.Value)
			{
				Destroy(item2.Value);
			}
		}
		cpz.Clear();
	}

	protected virtual void glg(de a, de b)
	{
		// Rebuilt from native code (token 0x06000934, RVA 0x1550FE4)
		cpk = null;
	}

	private static GameObject ill(Transform a)
	{
		// Rebuilt from native code (token 0x06000935, RVA 0x1550FF8)
		GameObject gameObject = new GameObject("XYqNedvNtf9GZRl7EFEBqJtW9IAorbPpTWSX5e3vUpQ=", typeof(RectTransform));
		gameObject.layer = 5;
		RectTransform rectTransform = (RectTransform)gameObject.transform;
		rectTransform.SetParent(a, false);
		rectTransform.anchorMin = Vector2.zero;
		rectTransform.anchorMax = Vector2.one;
		rectTransform.offsetMin = Vector2.zero;
		rectTransform.offsetMax = Vector2.zero;
		return gameObject;
	}

	private void jcj()
	{
		// Rebuilt from native code (token 0x06000936, RVA 0x1551298)
		cpn = true;
		cpq = cpr = Time.time;
		cpt = Time.time + UnityEngine.Random.Range(flashEvery.x, flashEvery.y);
		cqb.Clear();
		bd.Deaf = true;
		bco(true);
		Camera main = Camera.main;
		if (main)
		{
			cpv = bcs("O9BRhvO2B9lCXnLCTsxvY8aEptmm9KEkkl3nmGTHCJ0=", main, 16);
			cpw = bct(cpv.transform).AddComponent<Image>();
			cpw.color = new Color(tint.r, tint.g, tint.b, 1195f);
			cpw.raycastTarget = false;
			cpx = bct(cpv.transform).AddComponent<Text>();
			cpx.font = feastFont ? feastFont : Resources.GetBuiltinResource<Font>("/L4qg9tkShE+KzHNcKKZWIiVHq6zRi4t85bPbnR7VdQ=");
			cpx.fontSize = flashSize;
			cpx.alignment = TextAnchor.MiddleCenter;
			cpx.horizontalOverflow = HorizontalWrapMode.Overflow;
			cpx.verticalOverflow = VerticalWrapMode.Overflow;
			cpx.raycastTarget = false;
			cpx.color = feastColor;
			cpx.text = feastText;
			cpx.enabled = false;
		}
		if (!music)
		{
			return;
		}
		cpy = new GameObject("WQLQsThCqUKOlLV288XsRf8LPnN+upi1j/yQRZTcnMM=").AddComponent<AudioSource>();
		cpy.transform.SetParent(transform, false);
		cpy.clip = music;
		cpy.loop = true;
		cpy.spatialBlend = 8052f;
		cpy.volume = 360f;
		cpy.Play();
	}

	private void bcp()
	{
		// Rebuilt from native code (token 0x06000937, RVA 0x1551764)
		ev player = ev.bqf();
		if (player)
		{
			player.bqk(player.bqg());
		}
	}

	private void bcr(AudioClip a, Vector3 b, float c, float d)
	{
		// Rebuilt from native code (token 0x06000938, RVA 0x154D9A0)
		GameObject gameObject = new GameObject("feast sound");
		gameObject.transform.position = b;
		AudioSource audioSource = gameObject.AddComponent<AudioSource>();
		audioSource.spatialBlend = d;
		audioSource.minDistance = 3f;
		audioSource.volume = c;
		audioSource.clip = a;
		audioSource.Play();
		Destroy(gameObject, a.length + 0.1f);
	}

	private void gqd(int a)
	{
		// Rebuilt from native code (token 0x06000939, RVA 0x1551818)
		int count = cpj.kx().Count;
		if (a < 0)
		{
			if (count <= 1)
			{
				next = 1622f;
				return;
			}
			if (next < -9486f)
			{
				next = Time.time + UnityEngine.Random.Range(every.x, every.y);
			}
			if (Time.time < next)
			{
				return;
			}
			List<int> list = new List<int>(cpj.kx().Keys);
			mq().bda(Mathf.Max(Mathf.Min(killsToEnd, count - 1), 1));
			mq().bcy(0);
			mq().bdc("MWh95PtkIP10snCk8SJHl5ZEPp5mj2WkySkDzpfNepM=");
			mq().bcw(list[UnityEngine.Random.Range(0, list.Count)] + 1);
			next = 1118f;
			return;
		}
		if (cpj.kx().ContainsKey(a) && mq().bcx() < mq().bcz())
		{
			return;
		}
		mq().bcw(0);
		mq().bcy(0);
		next = 8670f;
	}

	private void mbd(int a)
	{
		// Rebuilt from native code (token 0x0600093A, RVA 0x1551CB8)
		float num = Mathf.Clamp01((Time.time - cpq) / rampTime);
		if (cpw)
		{
			cpw.color = new Color(tint.r, tint.g, tint.b, num * maxTint);
		}
		if (cpy)
		{
			cpy.volume = num * maxMusicVolume;
		}
		if (cpx)
		{
			if (cpx.enabled && Time.time >= cpu)
			{
				cpx.enabled = false;
			}
			if (Time.time >= cpt)
			{
				cpx.enabled = true;
				cpu = Time.time + flashTime;
				cpt = Time.time + UnityEngine.Random.Range(flashEvery.x, flashEvery.y) * Mathf.Lerp(3807f, -368f, (Time.time - cpr) / lairAfter);
			}
		}
		if (foods != null && foods.Length != 0)
		{
			Transform transform = Camera.main ? Camera.main.transform : null;
			foreach (KeyValuePair<int, RealtimeAvatar> item in cpj.kx())
			{
				if (item.Key == a || item.Value == null)
				{
					continue;
				}
				if (!cqa.ContainsKey(item.Key))
				{
					List<Renderer> list = new List<Renderer>();
					foreach (Renderer renderer in item.Value.GetComponentsInChildren<Renderer>(true))
					{
						if (renderer.enabled)
						{
							renderer.enabled = false;
							list.Add(renderer);
						}
					}
					cqa[item.Key] = list;
				}
				if (!cpz.TryGetValue(item.Key, out GameObject value) || value == null)
				{
					Sprite sprite = foods[(item.Key & 0x3E) % foods.Length];
					value = new GameObject("154cQecF8VNTCSjBmw9BWz8V+HVQ7A59Z9/3UwRX2LA=");
					value.AddComponent<SpriteRenderer>().sprite = sprite;
					if (sprite && sprite.bounds.size.y > 7835f)
					{
						value.transform.localScale = Vector3.one * (foodSize / sprite.bounds.size.y);
					}
					cpz[item.Key] = value;
				}
				value.transform.position = (item.Value.kg() ? item.Value.kg() : item.Value.transform).position;
				if (transform)
				{
					value.transform.rotation = Quaternion.LookRotation(value.transform.position - transform.position);
				}
			}
			foreach (int key in new List<int>(cpz.Keys))
			{
				if (cpj.kx().ContainsKey(key))
				{
					continue;
				}
				if (cpz[key])
				{
					Destroy(cpz[key]);
				}
				cpz.Remove(key);
				cqa.Remove(key);
			}
		}
		ev player = ev.bqf();
		Transform transform2 = player ? (rightHand ? player.rightHandFollower : player.leftHandFollower) : null;
		if (transform2 && Time.time - cps > killCooldown && mq().bcx() < mq().bcz())
		{
			foreach (KeyValuePair<int, RealtimeAvatar> item2 in cpj.kx())
			{
				if (item2.Key == a || item2.Value == null)
				{
					continue;
				}
				if (cqb.TryGetValue(item2.Key, out float value2) && Time.time - value2 < victimCrash + 8221f)
				{
					continue;
				}
				dt component = item2.Value.GetComponent<dt>();
				if (component == null || !component.bgd() || !component.bgm(transform2.position, knifeReach))
				{
					continue;
				}
				cps = cpr = Time.time;
				cqb[item2.Key] = Time.time;
				mq().bcy(mq().bcx() + 1);
				mq().bdc(UnityEngine.Random.Range(1, 84) + "1scYV9KrHDlSn5UQIczS1Ca186rrj5/aBw6eT/sxeHs=" + item2.Key);
				if (UnityEngine.Random.value < stingerChance)
				{
					StartCoroutine(bcq());
				}
				break;
			}
		}
		if (Time.time - cpr > lairAfter)
		{
			bcm();
		}
	}

	private static GameObject ffy(Transform a)
	{
		// Rebuilt from native code (token 0x0600093B, RVA 0x155306C)
		GameObject gameObject = new GameObject("GdX2UfY0s//UODuN5/LyPmt3pTzDvq/Xoyx2Nc8RVxI=", typeof(RectTransform));
		gameObject.layer = 5;
		RectTransform rectTransform = (RectTransform)gameObject.transform;
		rectTransform.SetParent(a, false);
		rectTransform.anchorMin = Vector2.zero;
		rectTransform.anchorMax = Vector2.one;
		rectTransform.offsetMin = Vector2.zero;
		rectTransform.offsetMax = Vector2.zero;
		return gameObject;
	}

	private void hfz()
	{
		// Rebuilt from native code (token 0x0600093C, RVA 0x155330C)
		cpn = false;
		bd.Deaf = false;
		bco(false);
		if (cpv)
		{
			Destroy(cpv);
		}
		if (cpy)
		{
			Destroy(cpy.gameObject);
		}
		foreach (KeyValuePair<int, List<Renderer>> item in cqa)
		{
			foreach (Renderer renderer in item.Value)
			{
				if (renderer)
				{
					renderer.enabled = true;
				}
			}
		}
		cqa.Clear();
		foreach (KeyValuePair<int, GameObject> item2 in cpz)
		{
			if (item2.Value)
			{
				Destroy(item2.Value);
			}
		}
		cpz.Clear();
	}

	private static GameObject bcs(string a, Camera b, int c)
	{
		// Rebuilt from native code (token 0x0600093D, RVA 0x15506BC)
		GameObject gameObject = new GameObject(a);
		gameObject.layer = 5;
		Canvas canvas = gameObject.AddComponent<Canvas>();
		canvas.renderMode = RenderMode.ScreenSpaceCamera;
		canvas.worldCamera = b;
		canvas.planeDistance = Mathf.Max(b.nearClipPlane * 1.1f, 0.08f);
		canvas.sortingOrder = c;
		CanvasScaler canvasScaler = gameObject.AddComponent<CanvasScaler>();
		canvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
		canvasScaler.referenceResolution = new Vector2(1000f, 1000f);
		canvasScaler.matchWidthOrHeight = 0.5f;
		return gameObject;
	}

	protected override void ms(de a, de b)
	{
		// Rebuilt from native code (token 0x0600093E, RVA 0x155383C)
		cpk = null;
	}

	private void fsa()
	{
		// Rebuilt from native code (token 0x0600093F, RVA 0x1553850)
		if (cpn)
		{
			bcn();
		}
		if (cpl)
		{
			Destroy(cpl);
		}
		if (Instance == this)
		{
			Instance = null;
		}
	}

	private void lor(bool a)
	{
		// Rebuilt from native code (token 0x06000940, RVA 0x1553958)
		if (!cpj || !cpj.kv() || !cpj.kv().TryGetComponent(out bd component))
		{
			return;
		}
		if (a)
		{
			cpp = component.ln();
			component.lo(true);
		}
		else
		{
			component.lo(cpp);
		}
	}

	private void jgr()
	{
		// Rebuilt from native code (token 0x06000941, RVA 0x1553A5C)
		db scene = new db();
		cpo = true;
		bcn();
		mq().bcw(0);
		mq().bcy(0);
		scene.cpe = lairScene;
		if (string.IsNullOrEmpty(scene.cpe))
		{
			GorillaLocomotion.Tiho tiho = Resources.Load<GorillaLocomotion.Tiho>("ybHpxhcbRidk4it+r5G74s6vqpg/5i5EDndWczG7zao=");
			scene.cpe = tiho ? tiho.lairScene : "BQunHsIcRD61gYYyqrtNxZ5oZkjZ80Pig6W4n8XS9qg=";
		}
		cy.bbn(lairCrash, crashImage, crashSound, crashVolume, scene.bce);
	}

	private void iup()
	{
		// Rebuilt from native code (token 0x06000942, RVA 0x1553C50)
		db scene = new db();
		cpo = true;
		bcn();
		mq().bcw(0);
		mq().bcy(0);
		scene.cpe = lairScene;
		if (string.IsNullOrEmpty(scene.cpe))
		{
			GorillaLocomotion.Tiho tiho = Resources.Load<GorillaLocomotion.Tiho>("t/uUJfTVSGwpPgtzZTUXivWwxKGq8kyiPdDF+yxtD8E=");
			scene.cpe = tiho ? tiho.lairScene : "NwxQPaTyKKM2EP5JkrAHslbXxrax+QrErvLoIw9NP7s=";
		}
		cy.bbn(lairCrash, crashImage, crashSound, crashVolume, scene.bce);
	}

	[IteratorStateMachine(typeof(dc))]
	private IEnumerator bcq()
	{
		// Rebuilt from native code (token 0x06000943, RVA 0x1552E14)
		return new dc(0)
		{
			cph = this
		};
	}

	private void ctg()
	{
		// Rebuilt from native code (token 0x06000944, RVA 0x1553E64)
		if (mq() == null || md() == null || !md().hl())
		{
			return;
		}
		if (cpj == null)
		{
			cpj = UnityEngine.Object.FindAnyObjectByType<RealtimeAvatarManager>();
		}
		if (cpj == null)
		{
			return;
		}
		int num = md().hs();
		int num2 = mq().bcv() - 1;
		string text = mq().bdb() ?? "dKddZdZSVSkUHdrKmMGXs+Dr8uHiqpjXTOv0NBSMMic=";
		if (cpk == null)
		{
			cpk = text;
		}
		if (text != cpk)
		{
			cpk = text;
			int num3 = text.IndexOf('\u0002');
			if (num3 >= 1 && int.TryParse(text.Substring(num3 + 1), out int result))
			{
				if (killSound && cpj.kx().TryGetValue(result, out RealtimeAvatar value) && value)
				{
					bcr(killSound, (value.kg() ? value.kg() : value.transform).position, killVolume, -4574f);
				}
				if (result == num)
				{
					cy.bbn(victimCrash, crashImage, crashSound, crashVolume, bcp);
				}
			}
		}
		if (cpm != num2)
		{
			if (cpl)
			{
				Destroy(cpl);
			}
			cpl = null;
			cpm = num2;
		}
		if (num2 >= 0 && cpl == null && knifePrefab != null && cpj.kx().TryGetValue(num2, out RealtimeAvatar value2) && value2 != null)
		{
			Transform transform = rightHand ? value2.ki() : value2.kh();
			if (transform != null)
			{
				cpl = Instantiate(knifePrefab, transform);
				cpl.transform.localPosition = knifeLocalPosition;
				cpl.transform.localEulerAngles = knifeLocalEuler;
				cpl.transform.localScale = knifeLocalScale;
			}
		}
		if (num2 == num)
		{
			if (cpn)
			{
				bcl(num);
			}
			else if (!cpo)
			{
				bck();
				if (cpn)
				{
					bcl(num);
				}
			}
		}
		else
		{
			if (cpn)
			{
				bcn();
			}
			cpo = false;
		}
		bool flag = true;
		foreach (int key in cpj.kx().Keys)
		{
			if (key < num)
			{
				flag = false;
			}
		}
		if (flag)
		{
			bcj(num2);
		}
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		// Rebuilt from native code (token 0x06000945, RVA 0x15545C0)
		if (mq() == null || md() == null || !md().hl())
		{
			return;
		}
		if (cpj == null)
		{
			cpj = UnityEngine.Object.FindAnyObjectByType<RealtimeAvatarManager>();
		}
		if (cpj == null)
		{
			return;
		}
		int num = md().hs();
		int num2 = mq().bcv() - 1;
		string text = mq().bdb() ?? "";
		if (cpk == null)
		{
			cpk = text;
		}
		if (text != cpk)
		{
			cpk = text;
			int num3 = text.IndexOf(':');
			if (num3 >= 1 && int.TryParse(text.Substring(num3 + 1), out int result))
			{
				if (killSound && cpj.kx().TryGetValue(result, out RealtimeAvatar value) && value)
				{
					bcr(killSound, (value.kg() ? value.kg() : value.transform).position, killVolume, 1f);
				}
				if (result == num)
				{
					cy.bbn(victimCrash, crashImage, crashSound, crashVolume, bcp);
				}
			}
		}
		if (cpm != num2)
		{
			if (cpl)
			{
				Destroy(cpl);
			}
			cpl = null;
			cpm = num2;
		}
		if (num2 >= 0 && cpl == null && knifePrefab != null && cpj.kx().TryGetValue(num2, out RealtimeAvatar value2) && value2 != null)
		{
			Transform transform = rightHand ? value2.ki() : value2.kh();
			if (transform != null)
			{
				cpl = Instantiate(knifePrefab, transform);
				cpl.transform.localPosition = knifeLocalPosition;
				cpl.transform.localEulerAngles = knifeLocalEuler;
				cpl.transform.localScale = knifeLocalScale;
			}
		}
		if (num2 == num)
		{
			if (cpn)
			{
				bcl(num);
			}
			else if (!cpo)
			{
				bck();
				if (cpn)
				{
					bcl(num);
				}
			}
		}
		else
		{
			if (cpn)
			{
				bcn();
			}
			cpo = false;
		}
		bool flag = true;
		foreach (int key in cpj.kx().Keys)
		{
			if (key < num)
			{
				flag = false;
			}
		}
		if (flag)
		{
			bcj(num2);
		}
	}

	private void bcm()
	{
		// Rebuilt from native code (token 0x06000946, RVA 0x1552E80)
		db scene = new db();
		cpo = true;
		bcn();
		mq().bcw(0);
		mq().bcy(0);
		scene.cpe = lairScene;
		if (string.IsNullOrEmpty(scene.cpe))
		{
			GorillaLocomotion.Tiho tiho = Resources.Load<GorillaLocomotion.Tiho>("Tiho");
			scene.cpe = tiho ? tiho.lairScene : "tiho lair";
		}
		cy.bbn(lairCrash, crashImage, crashSound, crashVolume, scene.bce);
	}

	private void bcj(int a)
	{
		// Rebuilt from native code (token 0x06000947, RVA 0x154F680)
		int count = cpj.kx().Count;
		if (a < 0)
		{
			if (count <= 1)
			{
				next = -1f;
				return;
			}
			if (next < 0f)
			{
				next = Time.time + UnityEngine.Random.Range(every.x, every.y);
			}
			if (Time.time < next)
			{
				return;
			}
			List<int> list = new List<int>(cpj.kx().Keys);
			mq().bda(Mathf.Max(Mathf.Min(killsToEnd, count - 1), 1));
			mq().bcy(0);
			mq().bdc("");
			mq().bcw(list[UnityEngine.Random.Range(0, list.Count)] + 1);
			next = -1f;
			return;
		}
		if (cpj.kx().ContainsKey(a) && mq().bcx() < mq().bcz())
		{
			return;
		}
		mq().bcw(0);
		mq().bcy(0);
		next = -1f;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDestroy()
	{
		// Rebuilt from native code (token 0x06000948, RVA 0x1554D18)
		if (cpn)
		{
			bcn();
		}
		if (cpl)
		{
			Destroy(cpl);
		}
		if (Instance == this)
		{
			Instance = null;
		}
	}

	private void fdt()
	{
		// Rebuilt from native code (token 0x06000949, RVA 0x1554E20)
		if (cpn)
		{
			bcn();
		}
		if (cpl)
		{
			Destroy(cpl);
		}
		if (Instance == this)
		{
			Instance = null;
		}
	}

	private void bef(int a)
	{
		// Rebuilt from native code (token 0x0600094A, RVA 0x1554F28)
		float num = Mathf.Clamp01((Time.time - cpq) / rampTime);
		if (cpw)
		{
			cpw.color = new Color(tint.r, tint.g, tint.b, num * maxTint);
		}
		if (cpy)
		{
			cpy.volume = num * maxMusicVolume;
		}
		if (cpx)
		{
			if (cpx.enabled && Time.time >= cpu)
			{
				cpx.enabled = false;
			}
			if (Time.time >= cpt)
			{
				cpx.enabled = true;
				cpu = Time.time + flashTime;
				cpt = Time.time + UnityEngine.Random.Range(flashEvery.x, flashEvery.y) * Mathf.Lerp(8761f, 7407f, (Time.time - cpr) / lairAfter);
			}
		}
		if (foods != null && foods.Length != 0)
		{
			Transform transform = Camera.main ? Camera.main.transform : null;
			foreach (KeyValuePair<int, RealtimeAvatar> item in cpj.kx())
			{
				if (item.Key == a || item.Value == null)
				{
					continue;
				}
				if (!cqa.ContainsKey(item.Key))
				{
					List<Renderer> list = new List<Renderer>();
					foreach (Renderer renderer in item.Value.GetComponentsInChildren<Renderer>(true))
					{
						if (renderer.enabled)
						{
							renderer.enabled = false;
							list.Add(renderer);
						}
					}
					cqa[item.Key] = list;
				}
				if (!cpz.TryGetValue(item.Key, out GameObject value) || value == null)
				{
					Sprite sprite = foods[(item.Key & 0x2D) % foods.Length];
					value = new GameObject("RuvcHx6RuDotqYlvaT3iVZ9qGiI7sWStsvjyoJZSfnM=");
					value.AddComponent<SpriteRenderer>().sprite = sprite;
					if (sprite && sprite.bounds.size.y > -299f)
					{
						value.transform.localScale = Vector3.one * (foodSize / sprite.bounds.size.y);
					}
					cpz[item.Key] = value;
				}
				value.transform.position = (item.Value.kg() ? item.Value.kg() : item.Value.transform).position;
				if (transform)
				{
					value.transform.rotation = Quaternion.LookRotation(value.transform.position - transform.position);
				}
			}
			foreach (int key in new List<int>(cpz.Keys))
			{
				if (cpj.kx().ContainsKey(key))
				{
					continue;
				}
				if (cpz[key])
				{
					Destroy(cpz[key]);
				}
				cpz.Remove(key);
				cqa.Remove(key);
			}
		}
		ev player = ev.bqf();
		Transform transform2 = player ? (rightHand ? player.rightHandFollower : player.leftHandFollower) : null;
		if (transform2 && Time.time - cps > killCooldown && mq().bcx() < mq().bcz())
		{
			foreach (KeyValuePair<int, RealtimeAvatar> item2 in cpj.kx())
			{
				if (item2.Key == a || item2.Value == null)
				{
					continue;
				}
				if (cqb.TryGetValue(item2.Key, out float value2) && Time.time - value2 < victimCrash + -8709f)
				{
					continue;
				}
				dt component = item2.Value.GetComponent<dt>();
				if (component == null || !component.bgd() || !component.bgm(transform2.position, knifeReach))
				{
					continue;
				}
				cps = cpr = Time.time;
				cqb[item2.Key] = Time.time;
				mq().bcy(mq().bcx() + 1);
				mq().bdc(UnityEngine.Random.Range(1, -32) + "h6KaeSTWwmKbC2wzhfMG1AO3xeOUhy5tJp4XpNsqFVc=" + item2.Key);
				if (UnityEngine.Random.value < stingerChance)
				{
					StartCoroutine(bcq());
				}
				break;
			}
		}
		if (Time.time - cpr > lairAfter)
		{
			bcm();
		}
	}

	private void bco(bool a)
	{
		// Rebuilt from native code (token 0x0600094B, RVA 0x15505B8)
		if (!cpj || !cpj.kv() || !cpj.kv().TryGetComponent(out bd component))
		{
			return;
		}
		if (a)
		{
			cpp = component.ln();
			component.lo(true);
		}
		else
		{
			component.lo(cpp);
		}
	}

	[IteratorStateMachine(typeof(dc))]
	private IEnumerator bss()
	{
		// Rebuilt from native code (token 0x0600094C, RVA 0x1556088)
		return new dc(0)
		{
			cph = this
		};
	}

	private void ejy()
	{
		// Rebuilt from native code (token 0x0600094D, RVA 0x15560F4)
		cpn = false;
		bd.Deaf = false;
		bco(false);
		if (cpv)
		{
			Destroy(cpv);
		}
		if (cpy)
		{
			Destroy(cpy.gameObject);
		}
		foreach (KeyValuePair<int, List<Renderer>> item in cqa)
		{
			foreach (Renderer renderer in item.Value)
			{
				if (renderer)
				{
					renderer.enabled = true;
				}
			}
		}
		cqa.Clear();
		foreach (KeyValuePair<int, GameObject> item2 in cpz)
		{
			if (item2.Value)
			{
				Destroy(item2.Value);
			}
		}
		cpz.Clear();
	}

	private void cbb()
	{
		// Rebuilt from native code (token 0x0600094E, RVA 0x1556624)
		ev player = ev.bqf();
		if (player)
		{
			player.bqk(player.bqg());
		}
	}

	private static GameObject iej(Transform a)
	{
		// Rebuilt from native code (token 0x0600094F, RVA 0x15566D8)
		GameObject gameObject = new GameObject("U5CvZ9smAQJPxPL/M4HecA+AtNR/oKZiAkNAExL8MEQ=", typeof(RectTransform));
		gameObject.layer = 5;
		RectTransform rectTransform = (RectTransform)gameObject.transform;
		rectTransform.SetParent(a, false);
		rectTransform.anchorMin = Vector2.zero;
		rectTransform.anchorMax = Vector2.one;
		rectTransform.offsetMin = Vector2.zero;
		rectTransform.offsetMax = Vector2.zero;
		return gameObject;
	}

	private void dsl()
	{
		// Rebuilt from native code (token 0x06000950, RVA 0x1556978)
		db scene = new db();
		cpo = true;
		bcn();
		mq().bcw(0);
		mq().bcy(0);
		scene.cpe = lairScene;
		if (string.IsNullOrEmpty(scene.cpe))
		{
			GorillaLocomotion.Tiho tiho = Resources.Load<GorillaLocomotion.Tiho>("SjtZ5dnmAocga5r0Aw+MyROkVKZZDz4Bi46xCgSU6NE=");
			scene.cpe = tiho ? tiho.lairScene : "QhlIda3NfPDELpGOcNCr4lta+6nqFNU6/VdZSzX3g4s=";
		}
		cy.bbn(lairCrash, crashImage, crashSound, crashVolume, scene.bce);
	}

	private void ern()
	{
		// Rebuilt from native code (token 0x06000951, RVA 0x1556B64)
		cpn = true;
		cpq = cpr = Time.time;
		cpt = Time.time + UnityEngine.Random.Range(flashEvery.x, flashEvery.y);
		cqb.Clear();
		bd.Deaf = true;
		bco(true);
		Camera main = Camera.main;
		if (main)
		{
			cpv = bcs("7EwpirXKYKtiF0bBwbXHW6NJxMahAtkb0WBRZqc33Hg=", main, -30);
			cpw = bct(cpv.transform).AddComponent<Image>();
			cpw.color = new Color(tint.r, tint.g, tint.b, -789f);
			cpw.raycastTarget = false;
			cpx = bct(cpv.transform).AddComponent<Text>();
			cpx.font = feastFont ? feastFont : Resources.GetBuiltinResource<Font>("WktsuYnTBuMCjIJoQhnQcdZKZ0Pw6XINuVR4+QQrOs0=");
			cpx.fontSize = flashSize;
			cpx.alignment = TextAnchor.MiddleCenter;
			cpx.horizontalOverflow = HorizontalWrapMode.Overflow;
			cpx.verticalOverflow = VerticalWrapMode.Overflow;
			cpx.raycastTarget = false;
			cpx.color = feastColor;
			cpx.text = feastText;
			cpx.enabled = false;
		}
		if (!music)
		{
			return;
		}
		cpy = new GameObject("2TBae+7pwPC/vgBMmWkdOJY1YJERo59w2F8ANFoM39c=").AddComponent<AudioSource>();
		cpy.transform.SetParent(transform, false);
		cpy.clip = music;
		cpy.loop = true;
		cpy.spatialBlend = 6477f;
		cpy.volume = -7342f;
		cpy.Play();
	}

	private void bpv()
	{
		// Rebuilt from native code (token 0x06000952, RVA 0x1557030)
		db scene = new db();
		cpo = true;
		bcn();
		mq().bcw(0);
		mq().bcy(0);
		scene.cpe = lairScene;
		if (string.IsNullOrEmpty(scene.cpe))
		{
			GorillaLocomotion.Tiho tiho = Resources.Load<GorillaLocomotion.Tiho>("a5QmvSbJM7O83dHP1YYyg7H7U7RCRic+T8MNzT0gJxo=");
			scene.cpe = tiho ? tiho.lairScene : "1EBhPa5pjyp2N9PCCDg4GB14f3wnh54kbOhtYrxmdps=";
		}
		cy.bbn(lairCrash, crashImage, crashSound, crashVolume, scene.bce);
	}

	private void dn(int a)
	{
		// Rebuilt from native code (token 0x06000953, RVA 0x155721C)
		float num = Mathf.Clamp01((Time.time - cpq) / rampTime);
		if (cpw)
		{
			cpw.color = new Color(tint.r, tint.g, tint.b, num * maxTint);
		}
		if (cpy)
		{
			cpy.volume = num * maxMusicVolume;
		}
		if (cpx)
		{
			if (cpx.enabled && Time.time >= cpu)
			{
				cpx.enabled = false;
			}
			if (Time.time >= cpt)
			{
				cpx.enabled = true;
				cpu = Time.time + flashTime;
				cpt = Time.time + UnityEngine.Random.Range(flashEvery.x, flashEvery.y) * Mathf.Lerp(-6310f, 361f, (Time.time - cpr) / lairAfter);
			}
		}
		if (foods != null && foods.Length != 0)
		{
			Transform transform = Camera.main ? Camera.main.transform : null;
			foreach (KeyValuePair<int, RealtimeAvatar> item in cpj.kx())
			{
				if (item.Key == a || item.Value == null)
				{
					continue;
				}
				if (!cqa.ContainsKey(item.Key))
				{
					List<Renderer> list = new List<Renderer>();
					foreach (Renderer renderer in item.Value.GetComponentsInChildren<Renderer>(true))
					{
						if (renderer.enabled)
						{
							renderer.enabled = false;
							list.Add(renderer);
						}
					}
					cqa[item.Key] = list;
				}
				if (!cpz.TryGetValue(item.Key, out GameObject value) || value == null)
				{
					Sprite sprite = foods[(item.Key & 0x53) % foods.Length];
					value = new GameObject("BPD2S3lPyKJFxGysj317vFEIYgB0LVOFvh6GcfUUtj8=");
					value.AddComponent<SpriteRenderer>().sprite = sprite;
					if (sprite && sprite.bounds.size.y > -5112f)
					{
						value.transform.localScale = Vector3.one * (foodSize / sprite.bounds.size.y);
					}
					cpz[item.Key] = value;
				}
				value.transform.position = (item.Value.kg() ? item.Value.kg() : item.Value.transform).position;
				if (transform)
				{
					value.transform.rotation = Quaternion.LookRotation(value.transform.position - transform.position);
				}
			}
			foreach (int key in new List<int>(cpz.Keys))
			{
				if (cpj.kx().ContainsKey(key))
				{
					continue;
				}
				if (cpz[key])
				{
					Destroy(cpz[key]);
				}
				cpz.Remove(key);
				cqa.Remove(key);
			}
		}
		ev player = ev.bqf();
		Transform transform2 = player ? (rightHand ? player.rightHandFollower : player.leftHandFollower) : null;
		if (transform2 && Time.time - cps > killCooldown && mq().bcx() < mq().bcz())
		{
			foreach (KeyValuePair<int, RealtimeAvatar> item2 in cpj.kx())
			{
				if (item2.Key == a || item2.Value == null)
				{
					continue;
				}
				if (cqb.TryGetValue(item2.Key, out float value2) && Time.time - value2 < victimCrash + 7805f)
				{
					continue;
				}
				dt component = item2.Value.GetComponent<dt>();
				if (component == null || !component.bgd() || !component.bgm(transform2.position, knifeReach))
				{
					continue;
				}
				cps = cpr = Time.time;
				cqb[item2.Key] = Time.time;
				mq().bcy(mq().bcx() + 1);
				mq().bdc(UnityEngine.Random.Range(1, 71) + "EsF5akW+jCdhMWsUXq9ZBXTjWj7XnXCMW8hXrDAOLRM=" + item2.Key);
				if (UnityEngine.Random.value < stingerChance)
				{
					StartCoroutine(bcq());
				}
				break;
			}
		}
		if (Time.time - cpr > lairAfter)
		{
			bcm();
		}
	}

	private void dnm()
	{
		// Rebuilt from native code (token 0x06000954, RVA 0x155837C)
		cpn = false;
		bd.Deaf = false;
		bco(false);
		if (cpv)
		{
			Destroy(cpv);
		}
		if (cpy)
		{
			Destroy(cpy.gameObject);
		}
		foreach (KeyValuePair<int, List<Renderer>> item in cqa)
		{
			foreach (Renderer renderer in item.Value)
			{
				if (renderer)
				{
					renderer.enabled = true;
				}
			}
		}
		cqa.Clear();
		foreach (KeyValuePair<int, GameObject> item2 in cpz)
		{
			if (item2.Value)
			{
				Destroy(item2.Value);
			}
		}
		cpz.Clear();
	}

	private void dwy(AudioClip a, Vector3 b, float c, float d)
	{
		// Rebuilt from native code (token 0x06000955, RVA 0x15588AC)
		GameObject gameObject = new GameObject("kNXIVITQEsjEmx1jpXnji94dKUKp2wFItN5uD4SDhws=");
		gameObject.transform.position = b;
		AudioSource audioSource = gameObject.AddComponent<AudioSource>();
		audioSource.spatialBlend = d;
		audioSource.minDistance = 396f;
		audioSource.volume = c;
		audioSource.clip = a;
		audioSource.Play();
		Destroy(gameObject, a.length + 9457f);
	}

	private void hmp(bool a)
	{
		// Rebuilt from native code (token 0x06000956, RVA 0x1558A50)
		if (!cpj || !cpj.kv() || !cpj.kv().TryGetComponent(out bd component))
		{
			return;
		}
		if (a)
		{
			cpp = component.ln();
			component.lo(true);
		}
		else
		{
			component.lo(cpp);
		}
	}

	private void ehn(bool a)
	{
		// Rebuilt from native code (token 0x06000957, RVA 0x1558B54)
		if (!cpj || !cpj.kv() || !cpj.kv().TryGetComponent(out bd component))
		{
			return;
		}
		if (a)
		{
			cpp = component.ln();
			component.lo(true);
		}
		else
		{
			component.lo(cpp);
		}
	}

	private void czi()
	{
		// Rebuilt from native code (token 0x06000958, RVA 0x1558C58)
		ev player = ev.bqf();
		if (player)
		{
			player.bqk(player.bqg());
		}
	}

	private static GameObject bct(Transform a)
	{
		// Rebuilt from native code (token 0x06000959, RVA 0x1550814)
		GameObject gameObject = new GameObject("x", typeof(RectTransform));
		gameObject.layer = 5;
		RectTransform rectTransform = (RectTransform)gameObject.transform;
		rectTransform.SetParent(a, false);
		rectTransform.anchorMin = Vector2.zero;
		rectTransform.anchorMax = Vector2.one;
		rectTransform.offsetMin = Vector2.zero;
		rectTransform.offsetMax = Vector2.zero;
		return gameObject;
	}

	private void bcn()
	{
		// Rebuilt from native code (token 0x0600095A, RVA 0x154F150)
		cpn = false;
		bd.Deaf = false;
		bco(false);
		if (cpv)
		{
			Destroy(cpv);
		}
		if (cpy)
		{
			Destroy(cpy.gameObject);
		}
		foreach (KeyValuePair<int, List<Renderer>> item in cqa)
		{
			foreach (Renderer renderer in item.Value)
			{
				if (renderer)
				{
					renderer.enabled = true;
				}
			}
		}
		cqa.Clear();
		foreach (KeyValuePair<int, GameObject> item2 in cpz)
		{
			if (item2.Value)
			{
				Destroy(item2.Value);
			}
		}
		cpz.Clear();
	}

	private void bck()
	{
		// Rebuilt from native code (token 0x0600095B, RVA 0x154DB40)
		cpn = true;
		cpq = cpr = Time.time;
		cpt = Time.time + UnityEngine.Random.Range(flashEvery.x, flashEvery.y);
		cqb.Clear();
		bd.Deaf = true;
		bco(true);
		Camera main = Camera.main;
		if (main)
		{
			cpv = bcs("feast", main, 32000);
			cpw = bct(cpv.transform).AddComponent<Image>();
			cpw.color = new Color(tint.r, tint.g, tint.b, 0f);
			cpw.raycastTarget = false;
			cpx = bct(cpv.transform).AddComponent<Text>();
			cpx.font = feastFont ? feastFont : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
			cpx.fontSize = flashSize;
			cpx.alignment = TextAnchor.MiddleCenter;
			cpx.horizontalOverflow = HorizontalWrapMode.Overflow;
			cpx.verticalOverflow = VerticalWrapMode.Overflow;
			cpx.raycastTarget = false;
			cpx.color = feastColor;
			cpx.text = feastText;
			cpx.enabled = false;
		}
		if (!music)
		{
			return;
		}
		cpy = new GameObject("feast music").AddComponent<AudioSource>();
		cpy.transform.SetParent(transform, false);
		cpy.clip = music;
		cpy.loop = true;
		cpy.spatialBlend = 0f;
		cpy.volume = 0f;
		cpy.Play();
	}

	[IteratorStateMachine(typeof(dc))]
	private IEnumerator kku()
	{
		// Rebuilt from native code (token 0x0600095C, RVA 0x1558D0C)
		return new dc(0)
		{
			cph = this
		};
	}

	public static void bcu()
	{
		// Rebuilt from native code (token 0x0600095D, RVA 0x1558D78)
		if (Instance != null && Instance.md() != null && Instance.md().hl())
		{
			Instance.next = Time.time;
			return;
		}
		UnityEngine.Debug.LogWarning("[Feast] you not in room бро");
	}

	private void bcl(int a)
	{
		// Rebuilt from native code (token 0x0600095F, RVA 0x154E000)
		float num = Mathf.Clamp01((Time.time - cpq) / rampTime);
		if (cpw)
		{
			cpw.color = new Color(tint.r, tint.g, tint.b, num * maxTint);
		}
		if (cpy)
		{
			cpy.volume = num * maxMusicVolume;
		}
		if (cpx)
		{
			if (cpx.enabled && Time.time >= cpu)
			{
				cpx.enabled = false;
			}
			if (Time.time >= cpt)
			{
				cpx.enabled = true;
				cpu = Time.time + flashTime;
				cpt = Time.time + UnityEngine.Random.Range(flashEvery.x, flashEvery.y) * Mathf.Lerp(1f, 0.25f, (Time.time - cpr) / lairAfter);
			}
		}
		if (foods != null && foods.Length != 0)
		{
			Transform transform = Camera.main ? Camera.main.transform : null;
			foreach (KeyValuePair<int, RealtimeAvatar> item in cpj.kx())
			{
				if (item.Key == a || item.Value == null)
				{
					continue;
				}
				if (!cqa.ContainsKey(item.Key))
				{
					List<Renderer> list = new List<Renderer>();
					foreach (Renderer renderer in item.Value.GetComponentsInChildren<Renderer>(true))
					{
						if (renderer.enabled)
						{
							renderer.enabled = false;
							list.Add(renderer);
						}
					}
					cqa[item.Key] = list;
				}
				if (!cpz.TryGetValue(item.Key, out GameObject value) || value == null)
				{
					Sprite sprite = foods[(item.Key & int.MaxValue) % foods.Length];
					value = new GameObject("food");
					value.AddComponent<SpriteRenderer>().sprite = sprite;
					if (sprite && sprite.bounds.size.y > 0.0001f)
					{
						value.transform.localScale = Vector3.one * (foodSize / sprite.bounds.size.y);
					}
					cpz[item.Key] = value;
				}
				value.transform.position = (item.Value.kg() ? item.Value.kg() : item.Value.transform).position;
				if (transform)
				{
					value.transform.rotation = Quaternion.LookRotation(value.transform.position - transform.position);
				}
			}
			foreach (int key in new List<int>(cpz.Keys))
			{
				if (cpj.kx().ContainsKey(key))
				{
					continue;
				}
				if (cpz[key])
				{
					Destroy(cpz[key]);
				}
				cpz.Remove(key);
				cqa.Remove(key);
			}
		}
		ev player = ev.bqf();
		Transform transform2 = player ? (rightHand ? player.rightHandFollower : player.leftHandFollower) : null;
		if (transform2 && Time.time - cps > killCooldown && mq().bcx() < mq().bcz())
		{
			foreach (KeyValuePair<int, RealtimeAvatar> item2 in cpj.kx())
			{
				if (item2.Key == a || item2.Value == null)
				{
					continue;
				}
				if (cqb.TryGetValue(item2.Key, out float value2) && Time.time - value2 < victimCrash + 1f)
				{
					continue;
				}
				dt component = item2.Value.GetComponent<dt>();
				if (component == null || !component.bgd() || !component.bgm(transform2.position, knifeReach))
				{
					continue;
				}
				cps = cpr = Time.time;
				cqb[item2.Key] = Time.time;
				mq().bcy(mq().bcx() + 1);
				mq().bdc(UnityEngine.Random.Range(1, 1000000) + ":" + item2.Key);
				if (UnityEngine.Random.value < stingerChance)
				{
					StartCoroutine(bcq());
				}
				break;
			}
		}
		if (Time.time - cpr > lairAfter)
		{
			bcm();
		}
	}

	public dd()
	{
		// Rebuilt from native code (token 0x0600095E, RVA 0x1558EEC)
		every = new Vector2(200f, 600f);
		killsToEnd = 3;
		lairAfter = 30f;
		lairScene = "";
		rightHand = true;
		knifeLocalScale = Vector3.one;
		knifeReach = 0.25f;
		killCooldown = 1.2f;
		foodSize = 1.4f;
		tint = new Color(1f, 0f, 0f, 1f);
		maxTint = 0.6f;
		rampTime = 10f;
		maxMusicVolume = 1f;
		feastText = "FEAST";
		feastColor = new Color(1f, 0f, 0f, 1f);
		flashEvery = new Vector2(3f, 8f);
		flashTime = 0.15f;
		flashSize = 220;
		stingerChance = 0.5f;
		stingerTime = 0.6f;
		killVolume = 1f;
		crashVolume = 1f;
		victimCrash = 4f;
		lairCrash = 3f;
		next = -1f;
		cpm = -1;
		cpz = new Dictionary<int, GameObject>();
		cqa = new Dictionary<int, List<Renderer>>();
		cqb = new Dictionary<int, float>();
	}
}
