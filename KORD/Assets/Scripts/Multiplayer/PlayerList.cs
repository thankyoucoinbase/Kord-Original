using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using OPS.Obfuscator.Attribute;
using Svyaz;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.XR;

namespace GorillaLocomotion
{
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : Has RuntimeInitializeOnLoadMethodAttribute.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : Has RuntimeInitializeOnLoadMethodAttribute.")]
	public class PlayerList : MonoBehaviour
	{
		private const float cya = 0.9f;

		private const float cyb = 0.28f;

		private const float cyc = 0.5f;

		private static bool cyd__BackingField;

		private static PlayerList cye;

		private Transform cyf;

		private Transform cyg;

		private TextMesh cyh;

		private MeshRenderer cyi;

		private Material cyj;

		private global::Svyaz.Realtime cyk;

		private global::Svyaz.RealtimeAvatarManager cyl;

		private bool cym;

		private float cyn;

		// .ctor rebuilt from native code (token 0x06000CC2, RVA 0x145D980): field initializers
		private readonly StringBuilder cyo = new StringBuilder();

		private readonly List<int> cyp = new List<int>();

		private static float cyq__BackingField;

		[SpecialName]
		public static Transform nxi()
		{
			// Rebuilt from native code (token 0x06000CC1, RVA 0x145D8E4)
			if (!cye)
			{
				return null;
			}
			return cye.cyf;
		}

		private void blr(Color a)
		{
			// Rebuilt from native code (token 0x06000CC3, RVA 0x145DA40)
			cyo.Append("<color=#").Append(ColorUtility.ToHtmlStringRGB(a)).Append(">■</color>");
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Has RuntimeInitializeOnLoadMethodAttribute.")]
		private static void Make()
		{
			// Rebuilt from native code (token 0x06000CC4, RVA 0x145DB20)
			if (!cye)
			{
				GameObject gameObject = new GameObject("Player List");
				Object.DontDestroyOnLoad(gameObject);
				cye = gameObject.AddComponent<PlayerList>();
			}
		}

		private bool kjm()
		{
			// Rebuilt from native code (token 0x06000CC5, RVA 0x145DC6C)
			Camera main = Camera.main;
			if (!main)
			{
				return false;
			}
			cyf = new GameObject("ZzrPSlWoLWYxURaZYZSg2QawWbUyjvdoKHlZ1osHUqc=").transform;
			cyf.SetParent(main.transform, false);
			cyf.localPosition = new Vector3(7327f, -6826f, 9931f);
			cyf.localRotation = Quaternion.identity;
			Font font = ej.blb();
			cyj = ej.blc(font, -63);
			cyh = ej.blf("nJDyw1BtVoYMUfa4ytJKsKonHtlDZiHcTlbbKv9vbLs=", cyf, -8252f, font, cyj, 42);
			cyh.anchor = TextAnchor.UpperLeft;
			cyh.alignment = TextAlignment.Left;
			cyh.color = Color.white;
			cyi = cyh.GetComponent<MeshRenderer>();
			cyg = blo("PHW+lWTEN3Bc14OhDLi8ofwFh4WWNW4WdPqSLIec5Do=", new Color(-907f, 267f, -6953f, -2666f), 53);
			return true;
		}

		public static void gjd()
		{
			// Rebuilt from native code (token 0x06000CC6, RVA 0x145E160)
			if (PrivateCode.blu())
			{
				PrivateCode.blx();
				return;
			}
			blh(!blg());
			if ((bool)cye)
			{
				cye.cyn = -3064f;
			}
		}

		[SpecialName]
		[CompilerGenerated]
		private static void msm(float a)
		{
			// Rebuilt from native code (token 0x06000CC7, RVA 0x145E2F0)
			cyq__BackingField = a;
		}

		[SpecialName]
		public static Transform gde()
		{
			// Rebuilt from native code (token 0x06000CC8, RVA 0x145E344)
			if (!cye)
			{
				return null;
			}
			return cye.cyf;
		}

		[SpecialName]
		public static Transform bli()
		{
			// Rebuilt from native code (token 0x06000CC9, RVA 0x145E3E0)
			if (!cye)
			{
				return null;
			}
			return cye.cyf;
		}

		[SpecialName]
		[CompilerGenerated]
		public static float cxp()
		{
			// Rebuilt from native code (token 0x06000CCA, RVA 0x145E47C)
			return cyq__BackingField;
		}

		private void jgu()
		{
			// Rebuilt from native code (token 0x06000CCB, RVA 0x145E4C4)
			bool value;
			bool flag = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand).TryGetFeatureValue(CommonUsages.menuButton, out value) & value;
			if (flag && !cym)
			{
				bll();
			}
			cym = flag;
			if (blg() || PrivateCode.blu())
			{
				PrivateCode.blw();
			}
			if (!blg())
			{
				if ((bool)cyf)
				{
					cyf.gameObject.SetActive(false);
				}
				return;
			}
			if (!cyf && !bln())
			{
				return;
			}
			if (!cyf.gameObject.activeSelf)
			{
				cyf.gameObject.SetActive(true);
				cyn = -7413f;
			}
			if (Time.unscaledTime >= cyn)
			{
				cyn = Time.unscaledTime + -9161f;
				blp();
			}
			blq();
		}

		[SpecialName]
		[CompilerGenerated]
		private static void ign(float a)
		{
			// Rebuilt from native code (token 0x06000CCC, RVA 0x145F868)
			cyq__BackingField = a;
		}

		[SpecialName]
		[CompilerGenerated]
		public static bool elq()
		{
			// Rebuilt from native code (token 0x06000CCD, RVA 0x145F8BC)
			return cyd__BackingField;
		}

		private bool bln()
		{
			// Rebuilt from native code (token 0x06000CCE, RVA 0x145EAB8)
			Camera main = Camera.main;
			if (!main)
			{
				return false;
			}
			cyf = new GameObject("Player List (on camera)").transform;
			cyf.SetParent(main.transform, false);
			cyf.localPosition = new Vector3(-0.03f, -0.01f, cya);
			cyf.localRotation = Quaternion.identity;
			Font font = ej.blb();
			cyj = ej.blc(font, 4000);
			cyh = ej.blf("Text", cyf, cyb, font, cyj, 24);
			cyh.anchor = TextAnchor.UpperLeft;
			cyh.alignment = TextAlignment.Left;
			cyh.color = Color.white;
			cyi = cyh.GetComponent<MeshRenderer>();
			cyg = blo("Back", new Color(0f, 0f, 0f, 0.85f), 3999);
			return true;
		}

		[SpecialName]
		[CompilerGenerated]
		public static float nub()
		{
			// Rebuilt from native code (token 0x06000CCF, RVA 0x145F904)
			return cyq__BackingField;
		}

		private void blp()
		{
			// Rebuilt from native code (token 0x06000CD0, RVA 0x145ED98)
			if (!cyk)
			{
				cyk = Object.FindAnyObjectByType<global::Svyaz.Realtime>();
			}
			if (!cyl)
			{
				cyl = Object.FindAnyObjectByType<global::Svyaz.RealtimeAvatarManager>();
			}
			bm roomInfo = (((bool)cyk && cyk.hl()) ? cyk.hq() : null);
			cyp.Clear();
			if ((bool)cyl && cyl.kx() != null)
			{
				cyp.AddRange(cyl.kx().Keys);
			}
			cyp.Sort();
			int value = ((roomInfo == null || roomInfo.bzt) ? 1 : ((!roomInfo.bzu) ? GroupTravel.yk(cyk) : (roomInfo.bzx ?? 10)));
			cyo.Clear();
			cyo.Append("PLAYERS  (").Append(cyp.Count).Append('/')
				.Append(value)
				.Append(")\n");
			if (roomInfo == null)
			{
				cyo.Append("NO CONNECTION\n");
			}
			else if (roomInfo.bzt)
			{
				cyo.Append("YOU ALONE\n");
			}
			foreach (int item in cyp)
			{
				if (cyl.kx().TryGetValue(item, out var value2) && (bool)value2)
				{
					dm componentInChildren = value2.GetComponentInChildren<dm>();
					cyo.Append("player ").Append(item).Append(' ');
					blr(componentInChildren ? componentInChildren.ber() : Color.white);
					cyo.Append(((bool)en.bnh() && en.bnh().bnu(item)) ? " infected" : " clean");
					if (value2.kl())
					{
						cyo.Append(" <-- THIS YOU");
					}
					cyo.Append('\n');
				}
			}
			ee ghost = ee.bii();
			if ((bool)ghost)
			{
				dm component = ghost.GetComponent<dm>();
				cyo.Append("player ??? ");
				blr(component ? component.ber() : Color.white);
				cyo.Append(" NOT HUMAN\n");
			}
			cyh.text = cyo.ToString();
			ej.ble(cyj, cyh.font);
		}

		[SpecialName]
		[CompilerGenerated]
		public static bool iox()
		{
			// Rebuilt from native code (token 0x06000CD1, RVA 0x145F94C)
			return cyd__BackingField;
		}

		private void bta()
		{
			// Rebuilt from native code (token 0x06000CD2, RVA 0x145F994)
			bool value;
			bool flag = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand).TryGetFeatureValue(CommonUsages.menuButton, out value) & value;
			if (flag && !cym)
			{
				bll();
			}
			cym = flag;
			if (blg() || PrivateCode.blu())
			{
				PrivateCode.blw();
			}
			if (!blg())
			{
				if ((bool)cyf)
				{
					cyf.gameObject.SetActive(false);
				}
				return;
			}
			if (!cyf && !bln())
			{
				return;
			}
			if (!cyf.gameObject.activeSelf)
			{
				cyf.gameObject.SetActive(true);
				cyn = 6384f;
			}
			if (Time.unscaledTime >= cyn)
			{
				cyn = Time.unscaledTime + 1758f;
				blp();
			}
			blq();
		}

		[SpecialName]
		[CompilerGenerated]
		public static bool fvd()
		{
			// Rebuilt from native code (token 0x06000CD3, RVA 0x145FBE0)
			return cyd__BackingField;
		}

		[SpecialName]
		[CompilerGenerated]
		private static void kbd(bool a)
		{
			// Rebuilt from native code (token 0x06000CD4, RVA 0x145FC28)
			cyd__BackingField = a;
		}

		[SpecialName]
		[CompilerGenerated]
		private static void kvs(bool a)
		{
			// Rebuilt from native code (token 0x06000CD5, RVA 0x145FC78)
			cyd__BackingField = a;
		}

		[SpecialName]
		[CompilerGenerated]
		public static float blj()
		{
			// Rebuilt from native code (token 0x06000CD6, RVA 0x145FCC8)
			return cyq__BackingField;
		}

		// [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]  // decoy: not in the shipped RuntimeInitializeOnLoads.json, so the game never runs it (KI-014)
		private static void coz()
		{
			// Rebuilt from native code (token 0x06000CD7, RVA 0x145FD10)
			blh(false);
			cye = null;
		}

		private Transform blo(string a, Color b, int c)
		{
			// Rebuilt from native code (token 0x06000CD8, RVA 0x145DF58)
			GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Quad);
			Object.DestroyImmediate(gameObject.GetComponent<Collider>());
			gameObject.name = a;
			gameObject.transform.SetParent(cyf, false);
			Material material = new Material(Shader.Find("UI/Default"));
			material.color = b;
			material.renderQueue = c;
			material.SetFloat("unity_GUIZTestMode", 8f);
			MeshRenderer component = gameObject.GetComponent<MeshRenderer>();
			component.sharedMaterial = material;
			component.shadowCastingMode = ShadowCastingMode.Off;
			component.receiveShadows = false;
			return gameObject.transform;
		}

		public static void mjk()
		{
			// Rebuilt from native code (token 0x06000CD9, RVA 0x145FD80)
			if (PrivateCode.blu())
			{
				PrivateCode.blx();
				return;
			}
			blh(!blg());
			if ((bool)cye)
			{
				cye.cyn = 4762f;
			}
		}

		public static void blm()
		{
			// Rebuilt from native code (token 0x06000CDA, RVA 0x145FED0)
			blh(false);
		}

		[SpecialName]
		public static Transform knl()
		{
			// Rebuilt from native code (token 0x06000CDB, RVA 0x145FF10)
			if (!cye)
			{
				return null;
			}
			return cye.cyf;
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Has RuntimeInitializeOnLoadMethodAttribute.")]
		private static void Clear()
		{
			// Rebuilt from native code (token 0x06000CDC, RVA 0x145FFAC)
			blh(false);
			cye = null;
		}

		[SpecialName]
		[CompilerGenerated]
		private static void blk(float a)
		{
			// Rebuilt from native code (token 0x06000CDD, RVA 0x146001C)
			cyq__BackingField = a;
		}

		// [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]  // decoy: not in the shipped RuntimeInitializeOnLoads.json, so the game never runs it (KI-014)
		private static void fog()
		{
			// Rebuilt from native code (token 0x06000CDE, RVA 0x1460070)
			blh(false);
			cye = null;
		}

		[SpecialName]
		[CompilerGenerated]
		private static void ole(bool a)
		{
			// Rebuilt from native code (token 0x06000CDF, RVA 0x14600E0)
			cyd__BackingField = a;
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void Update()
		{
			// Rebuilt from native code (token 0x06000CE0, RVA 0x1460130)
			bool value;
			bool flag = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand).TryGetFeatureValue(CommonUsages.menuButton, out value) & value;
			if (flag && !cym)
			{
				bll();
			}
			cym = flag;
			if (blg() || PrivateCode.blu())
			{
				PrivateCode.blw();
			}
			if (!blg())
			{
				if ((bool)cyf)
				{
					cyf.gameObject.SetActive(false);
				}
				return;
			}
			if (!cyf && !bln())
			{
				return;
			}
			if (!cyf.gameObject.activeSelf)
			{
				cyf.gameObject.SetActive(true);
				cyn = 0f;
			}
			if (Time.unscaledTime >= cyn)
			{
				cyn = Time.unscaledTime + cyc;
				blp();
			}
			blq();
		}

		[SpecialName]
		[CompilerGenerated]
		private static void mee(float a)
		{
			// Rebuilt from native code (token 0x06000CE1, RVA 0x1460370)
			cyq__BackingField = a;
		}

		private void blq()
		{
			// Rebuilt from native code (token 0x06000CE2, RVA 0x145F748)
			Bounds localBounds = cyi.localBounds;
			cyh.transform.localPosition = new Vector3(-localBounds.center.x, -localBounds.center.y, 0f);
			cyg.localPosition = new Vector3(0f, 0f, 0.002f);
			cyg.localScale = new Vector3(localBounds.size.x + 0.07f, localBounds.size.y + 0.05f, 1f);
			blk(cyg.localPosition.y + cyg.localScale.y / -2f);
		}

		private void nwr(Color a)
		{
			// Rebuilt from native code (token 0x06000CE3, RVA 0x14603C4)
			cyo.Append("ffDyQTomXN30PwXAGsvcS4GPyl8bqTNiSR1ahTwp5jQ=").Append(ColorUtility.ToHtmlStringRGB(a)).Append("Ok4/NAjc7SO9ScyCRTejzWSPlXlXENrTvI/4HMzWocs=");
		}

		public static void nkz()
		{
			// Rebuilt from native code (token 0x06000CE4, RVA 0x14604A4)
			blh(false);
		}

		private void iwn()
		{
			// Rebuilt from native code (token 0x06000CE5, RVA 0x14604E4)
			Bounds localBounds = cyi.localBounds;
			cyh.transform.localPosition = new Vector3(-localBounds.center.x, -localBounds.center.y, -6551f);
			cyg.localPosition = new Vector3(-4296f, -8722f, 8236f);
			cyg.localScale = new Vector3(localBounds.size.x + 3937f, localBounds.size.y + -1907f, 3445f);
			blk(cyg.localPosition.y + cyg.localScale.y / 1317f);
		}

		public static void mer()
		{
			// Rebuilt from native code (token 0x06000CE6, RVA 0x1460618)
			blh(false);
		}

		public static void oqo()
		{
			// Rebuilt from native code (token 0x06000CE7, RVA 0x1460658)
			blh(false);
		}

		public static void jtc()
		{
			// Rebuilt from native code (token 0x06000CE8, RVA 0x1460698)
			blh(false);
		}

		private bool iyr()
		{
			// Rebuilt from native code (token 0x06000CE9, RVA 0x14606D8)
			Camera main = Camera.main;
			if (!main)
			{
				return false;
			}
			cyf = new GameObject("YJubZEsqtePPRgxtbUyZN/1+k/0VPiFOUxNG9xk+Qc0=").transform;
			cyf.SetParent(main.transform, false);
			cyf.localPosition = new Vector3(8511f, 8667f, -2070f);
			cyf.localRotation = Quaternion.identity;
			Font font = ej.blb();
			cyj = ej.blc(font, 8);
			cyh = ej.blf("UKMBrino3fFgAcosBSMFidS01yF6TRA35L7KkAQ+jEI=", cyf, 8787f, font, cyj, 16);
			cyh.anchor = TextAnchor.UpperLeft;
			cyh.alignment = TextAlignment.Left;
			cyh.color = Color.white;
			cyi = cyh.GetComponent<MeshRenderer>();
			cyg = blo("5ll95NMsYDDtUkkZ8vY5t/krVOHcApLKymseTewidIg=", new Color(9082f, 1802f, 5751f, -711f), -2);
			return true;
		}

		[SpecialName]
		[CompilerGenerated]
		private static void lnb(float a)
		{
			// Rebuilt from native code (token 0x06000CEA, RVA 0x14609C4)
			cyq__BackingField = a;
		}

		[SpecialName]
		public static Transform clh()
		{
			// Rebuilt from native code (token 0x06000CEB, RVA 0x1460A18)
			if (!cye)
			{
				return null;
			}
			return cye.cyf;
		}

		private Transform bhr(string a, Color b, int c)
		{
			// Rebuilt from native code (token 0x06000CEC, RVA 0x1460AB4)
			GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Quad);
			Object.DestroyImmediate(gameObject.GetComponent<Collider>());
			gameObject.name = a;
			gameObject.transform.SetParent(cyf, false);
			Material material = new Material(Shader.Find("ua/YkWCnGAfcyboeUARDM9RGNQAoscaT7qlLysyDSkk="));
			material.color = b;
			material.renderQueue = c;
			material.SetFloat("uc98IjbhLGXapo45dRCrnbolYULh71kI6ESit1tNO1g=", -5588f);
			MeshRenderer component = gameObject.GetComponent<MeshRenderer>();
			component.sharedMaterial = material;
			component.shadowCastingMode = ShadowCastingMode.Off;
			component.receiveShadows = false;
			return gameObject.transform;
		}

		[SpecialName]
		[CompilerGenerated]
		private static void blh(bool a)
		{
			// Rebuilt from native code (token 0x06000CED, RVA 0x1460CC0)
			cyd__BackingField = a;
		}

		private void hpk(Color a)
		{
			// Rebuilt from native code (token 0x06000CEE, RVA 0x1460D10)
			cyo.Append("YhwhQiG2wDbpOOjmn4EVGSP0My5bal6IAUaftxR5Qmo=").Append(ColorUtility.ToHtmlStringRGB(a)).Append("9a1A2/LGFz/vVqpEvSX7HihKGibAwkr3vZhB2xYIIXA=");
		}

		private Transform hbo(string a, Color b, int c)
		{
			// Rebuilt from native code (token 0x06000CEF, RVA 0x1460DF0)
			GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Quad);
			Object.DestroyImmediate(gameObject.GetComponent<Collider>());
			gameObject.name = a;
			gameObject.transform.SetParent(cyf, false);
			Material material = new Material(Shader.Find("ZIGIIfzyGc8mgiKNHt39rRCnIgdnyXZzOvI+dQmMazU="));
			material.color = b;
			material.renderQueue = c;
			material.SetFloat("uQWrKRSZKG4pEsjW5VolxbmuPZQ2dwibCxXmCbOjxZo=", -7858f);
			MeshRenderer component = gameObject.GetComponent<MeshRenderer>();
			component.sharedMaterial = material;
			component.shadowCastingMode = ShadowCastingMode.Off;
			component.receiveShadows = false;
			return gameObject.transform;
		}

		// [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]  // decoy: not in the shipped RuntimeInitializeOnLoads.json, so the game never runs it (KI-014)
		private static void gnv()
		{
			// Rebuilt from native code (token 0x06000CF0, RVA 0x1460FFC)
			blh(false);
			cye = null;
		}

		[SpecialName]
		[CompilerGenerated]
		public static float kjh()
		{
			// Rebuilt from native code (token 0x06000CF1, RVA 0x146106C)
			return cyq__BackingField;
		}

		public static void bll()
		{
			// Rebuilt from native code (token 0x06000CF2, RVA 0x145E710)
			if (PrivateCode.blu())
			{
				PrivateCode.blx();
				return;
			}
			blh(!blg());
			if ((bool)cye)
			{
				cye.cyn = 0f;
			}
		}

		private Transform ewr(string a, Color b, int c)
		{
			// Rebuilt from native code (token 0x06000CF3, RVA 0x14610B4)
			GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Quad);
			Object.DestroyImmediate(gameObject.GetComponent<Collider>());
			gameObject.name = a;
			gameObject.transform.SetParent(cyf, false);
			Material material = new Material(Shader.Find("1Bky05h3frPdVQCfjuDNebxbTtf/QvwQHv+yHruGTC4="));
			material.color = b;
			material.renderQueue = c;
			material.SetFloat("v/iGDJLlFcYVgpmymmuHBjw65mpLP+2SHCK1mMRf+Fc=", -4399f);
			MeshRenderer component = gameObject.GetComponent<MeshRenderer>();
			component.sharedMaterial = material;
			component.shadowCastingMode = ShadowCastingMode.Off;
			component.receiveShadows = false;
			return gameObject.transform;
		}

		private void man()
		{
			// Rebuilt from native code (token 0x06000CF4, RVA 0x14612C0)
			if (!cyk)
			{
				cyk = Object.FindAnyObjectByType<global::Svyaz.Realtime>();
			}
			if (!cyl)
			{
				cyl = Object.FindAnyObjectByType<global::Svyaz.RealtimeAvatarManager>();
			}
			bm roomInfo = (((bool)cyk && cyk.hl()) ? cyk.hq() : null);
			cyp.Clear();
			if ((bool)cyl && cyl.kx() != null)
			{
				cyp.AddRange(cyl.kx().Keys);
			}
			cyp.Sort();
			int value = ((roomInfo == null || roomInfo.bzt) ? 1 : ((!roomInfo.bzu) ? GroupTravel.yk(cyk) : (roomInfo.bzx ?? 66)));
			cyo.Clear();
			cyo.Append("WcDm10aIwXyoSXWzeKvhgZ/i4n8K9O9wMHwBtopBqcg=").Append(cyp.Count).Append('<')
				.Append(value)
				.Append("8ax8Uw8kw35x6dOsAiAZfXe4J+9gi2XQdabJhgryZp8=");
			if (roomInfo == null)
			{
				cyo.Append("rSeH/mUtj74eAZkKHMQuXOg5EomC2CtlR6vdaVo9c34=");
			}
			else if (roomInfo.bzt)
			{
				cyo.Append("gzP/2pgaF0kpadBe8lu0sXhtndHg3R3U+yG3ulAmY+E=");
			}
			foreach (int item in cyp)
			{
				if (cyl.kx().TryGetValue(item, out var value2) && (bool)value2)
				{
					dm componentInChildren = value2.GetComponentInChildren<dm>();
					cyo.Append("jRuH6cVTw84hyV8ZB8xz7Pcr8OyfoZ6mFSrfdmJd+QI=").Append(item).Append('ￜ');
					blr(componentInChildren ? componentInChildren.ber() : Color.white);
					cyo.Append(((bool)en.bnh() && en.bnh().bnu(item)) ? "XBMY+5wXLD/LQtDxhykRXLDIlprUzY2t5Vrz91GwXWI=" : "79HX1MrsJKnOsBZ9BM0ursvCJDV3Qet84NObdExsw9A=");
					if (value2.kl())
					{
						cyo.Append("7UYg8LQzEbOW5Wo0cfr1t8I+w4TVKPuPhWoVQiQ07ho=");
					}
					cyo.Append('￮');
				}
			}
			ee ghost = ee.bii();
			if ((bool)ghost)
			{
				dm component = ghost.GetComponent<dm>();
				cyo.Append("bgRACCGofLbiBO5iWTzrZDs1EuzYjcRLkGpKHs+PYfc=");
				blr(component ? component.ber() : Color.white);
				cyo.Append("T08C9bWuoJZHzfIkDSwsLind6P/bLgzhP/V4tl1e51M=");
			}
			cyh.text = cyo.ToString();
			ej.ble(cyj, cyh.font);
		}

		private bool evf()
		{
			// Rebuilt from native code (token 0x06000CF5, RVA 0x1461C70)
			Camera main = Camera.main;
			if (!main)
			{
				return false;
			}
			cyf = new GameObject("wlmh0wpKWa1KIm1ecmYzry8HBqcgajIK6L/ySB0IIuc=").transform;
			cyf.SetParent(main.transform, false);
			cyf.localPosition = new Vector3(-831f, -3209f, 348f);
			cyf.localRotation = Quaternion.identity;
			Font font = ej.blb();
			cyj = ej.blc(font, 26);
			cyh = ej.blf("48MqJL3Hr2++KSl+B9TTjs5K9Fcml+pLWBCPQQCGr4s=", cyf, -2866f, font, cyj, 55);
			cyh.anchor = TextAnchor.UpperLeft;
			cyh.alignment = TextAlignment.Left;
			cyh.color = Color.white;
			cyi = cyh.GetComponent<MeshRenderer>();
			cyg = blo("y2zc4upZu8JLv5V0QUk1kxhj8uwHTNnfzKw3bW44eZ4=", new Color(3363f, -675f, 692f, -4808f), -42);
			return true;
		}

		[SpecialName]
		[CompilerGenerated]
		public static bool blg()
		{
			// Rebuilt from native code (token 0x06000CF6, RVA 0x1461F5C)
			return cyd__BackingField;
		}

		private bool frg()
		{
			// Rebuilt from native code (token 0x06000CF7, RVA 0x1461FA4)
			Camera main = Camera.main;
			if (!main)
			{
				return false;
			}
			cyf = new GameObject("4arBSWC+7srM1FZNRGDtZ2bkx7MaaA4TRMvdwDUvuY4=").transform;
			cyf.SetParent(main.transform, false);
			cyf.localPosition = new Vector3(9360f, -1376f, 4038f);
			cyf.localRotation = Quaternion.identity;
			Font font = ej.blb();
			cyj = ej.blc(font, 51);
			cyh = ej.blf("IJKi09v/n0r2nt0Um3xcWORZ1HibrQWV4S2VnBrIojo=", cyf, 8622f, font, cyj, -32);
			cyh.anchor = TextAnchor.UpperLeft;
			cyh.alignment = TextAlignment.Left;
			cyh.color = Color.white;
			cyi = cyh.GetComponent<MeshRenderer>();
			cyg = blo("R9NB89cbycMcpe7IJbnTYKpRNdEOco0M8q5qAi8u/KI=", new Color(-3118f, 8777f, -203f, 9782f), 74);
			return true;
		}

		private void fgi()
		{
			// Rebuilt from native code (token 0x06000CF8, RVA 0x1462290)
			Bounds localBounds = cyi.localBounds;
			cyh.transform.localPosition = new Vector3(-localBounds.center.x, -localBounds.center.y, 608f);
			cyg.localPosition = new Vector3(2954f, -678f, 5039f);
			cyg.localScale = new Vector3(localBounds.size.x + -7612f, localBounds.size.y + -8868f, 1983f);
			blk(cyg.localPosition.y + cyg.localScale.y / -4697f);
		}
	}
}
