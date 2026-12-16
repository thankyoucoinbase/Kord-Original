using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;
using UnityEngine.XR;

public class cl : MonoBehaviour
{
	[Header("on hand")]
	[Tooltip("on right hand. off = left. only when both controllers on (or none, pc). one controller on = always that hand")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool rightHand;

	// .ctor rebuilt from native code (token 0x060006EE, RVA 0x151E690): field initializers
	[Tooltip("from hand, meter, world")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Vector3 offset = new Vector3(0f, 0.08f, 0f);

	[Tooltip("coordinates always turn to your eyes. off = locked rotation of THIS object (look where blue arrow point). cube always locked")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool faceCamera = true;

	[Tooltip("your model for the coordinates, with TextMeshPro inside. empty = just text. blue arrow of model = away from your eyes")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject display;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("made text only: letter size")]
	public float textSize = 0.25f;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Min(0f)]
	[Tooltip("made text only: resolution, pixels wide. small = chunky pixels. 0 = sharp normal text")]
	public int pixels = 96;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Color textColor = new Color(0.4f, 1f, 0.5f, 1f);

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("counted from where you spawned (0 0 0). {0} {1} = your x z, {2} {3} = go to x z, {4} = reached, {5} = need, {6} {7} = your height, go to height. everything else = text as is. change in play = see it right away, but play mode changes dont save")]
	public string format = "YOU  {0}  {1}\nGO   {2}  {3}\n{4}/{5}";

	[Tooltip("how many points to reach")]
	[Header("points")]
	[Min(1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public int targets = 3;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("new point this far from you, meter (min, max)")]
	public Vector2 distance = new Vector2(20f, 100f);

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("this close (meter, flat) = reached")]
	public float reach = 3f;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("new point not higher or lower than you more than this, meter (no roofs, no holes)")]
	public float maxHeight = 25f;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("2d, point reached. empty = generated beep")]
	public AudioClip beep;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Range(0f, 1f)]
	public float beepVolume = 0.8f;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("your cube, OFF in scene. empty = made cube")]
	[Header("cube")]
	public GameObject cube;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("made cube only: size, meter")]
	public float cubeSize = 0.15f;

	[Tooltip("made cube only: material. unlit = glow. empty = default")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Material cubeMaterial;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("gif: images in order, loop")]
	public Texture2D[] frames;

	[Min(0.02f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("seconds per image")]
	public float frameTime = 0.2f;

	[Tooltip("loop from cube. empty = generated hum")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public AudioClip hum;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Range(0f, 1f)]
	public float startVolume = 0.15f;

	[Range(0f, 1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float maxVolume = 1f;

	[Tooltip("look at cube this many seconds (random min, max) - then louder and louder, no stop")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Vector2 lookDelay = new Vector2(3f, 4f);

	[Tooltip("cube this close to middle of view (degree) = you look at it")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float lookAngle = 20f;

	[Min(0.1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("seconds from start volume to max volume")]
	public float rampTime = 6f;

	[Header("end")]
	[Tooltip("max volume = you go here. must be in File > Build Settings")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public string scene = "";

	private static cl civ__BackingField;

	private static AudioClip ciw;

	private static AudioClip cix;

	private static readonly CultureInfo ciy;

	private static readonly int ciz;

	private static readonly int cja;

	private GameObject cjb;

	private TMP_Text cjc;

	private Quaternion cjd;

	private Vector3 cje;

	private Vector3 cjf;

	private int cjg;

	private int cjh;

	private int cji = int.MinValue;

	private string cjj;

	private float cjk;

	private float cjl;

	private float cjm;

	private bool cjn;

	private bool cjo;

	private bool cjp;

	private bool cjq;

	private bool cjr;

	private float cjs;

	private AudioSource cjt;

	private AudioSource cju;

	private Renderer cjv;

	private MaterialPropertyBlock cjw;

	private Camera cjx;

	private RenderTexture cjy;

	private Renderer cjz;

	private static readonly Vector2 cka;

	private static readonly Vector3 ckb;

	private static TMP_FontAsset m_ckc;

	[SpecialName]
	[CompilerGenerated]
	public static cl xc()
	{
		// Rebuilt from native code (token 0x060006EC, RVA 0x151E42C)
		return civ__BackingField;
	}

	private void hxd()
	{
		// Rebuilt from native code (token 0x060006ED, RVA 0x151E484)
		cjq = true;
		if (!string.IsNullOrEmpty(scene) && Application.CanStreamedLevelBeLoaded(scene))
		{
			Debug.Log("n8+Jp5Xykse+E6Cz/Z4+/ttBLKhh1lyJdIgu6l8cu3c=" + scene);
			if (ev.bqf())
			{
				ev.bqf().disableMovement = true;
			}
			GorillaLocomotion.GroupTravel.ym(scene, null);
			return;
		}
		Debug.LogWarning("iYGwF+z4fdzFeerosqYr1oSoY8FNAHhWuR9k1CMq2hs=" + scene + "XgoROEO96k8gmQLaGLpDI6d7yQS/1JaICVlezZSpuZo=", this);
	}

	public static void ilr()
	{
		// Rebuilt from native code (token 0x060006EF, RVA 0x151E7B4)
		if (xc() && xc().cjn && !xc().cjo)
		{
			xc().cjg = xc().targets;
			xc().xi();
			return;
		}
		Debug.LogWarning("F6ZhQSW5npKVjmgpgYkNq5d0AxFclhmh7wq8yFh8RP4=");
	}

	private GameObject xn()
	{
		// Rebuilt from native code (token 0x060006F0, RVA 0x151ED44)
		GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
		gameObject.name = "Coord Hunt Cube";
		Object.Destroy(gameObject.GetComponent<Collider>());
		gameObject.transform.localScale = Vector3.one * cubeSize;
		if (cubeMaterial)
		{
			gameObject.GetComponent<Renderer>().sharedMaterial = cubeMaterial;
		}
		return gameObject;
	}

	private static bool xe(XRNode a)
	{
		// Rebuilt from native code (token 0x060006F1, RVA 0x151EED4)
		InputDevice deviceAtXRNode = InputDevices.GetDeviceAtXRNode(a);
		if (!deviceAtXRNode.isValid)
		{
			return false;
		}
		bool value;
		return !deviceAtXRNode.TryGetFeatureValue(UnityEngine.XR.CommonUsages.isTracked, out value) || value;
	}

	private static AudioClip xp()
	{
		// Rebuilt from native code (token 0x060006F2, RVA 0x151EF8C)
		if (!ciw)
		{
			float[] array = new float[7938];
			for (int i = 0; i < 7938; i++)
			{
				float num = i / 44100f;
				float num2 = Mathf.Clamp01(num / 0.005f) * Mathf.Clamp01((7938 - i) / 882f);
				array[i] = Mathf.Sin(num * 8293.805f) * num2 * 0.6f;
			}
			ciw = AudioClip.Create("coord beep", 7938, 1, 44100, false);
			ciw.SetData(array, 0);
		}
		return ciw;
	}

	private void enp(Vector3 a)
	{
		// Rebuilt from native code (token 0x060006F3, RVA 0x151F1CC)
		if (ev.bqf())
		{
			int value = ev.bqf().locomotionEnabledLayers.value;
		}
		Vector2 normalized = Random.insideUnitCircle.normalized;
		float num = Mathf.Max(distance.x, distance.y) + Mathf.Max(Mathf.Min(distance.x, distance.y), 8644f);
		cje = new Vector3(a.x + num * normalized.x * 4194f, a.y + 925f, a.z + num * normalized.y * 4194f);
		cji = 52;
		Debug.LogWarning("THeh/4laGpdC0pw6OOQ/z+uxMWhoDgWAjFcMK4aS1v0=", this);
	}

	private GameObject loc()
	{
		// Rebuilt from native code (token 0x060006F4, RVA 0x151F698)
		GameObject gameObject = new GameObject("A/4TP2zeri+Gfs0NTbFISvSi6Ocn0jH8P5eC7kOtXMk=");
		TextMeshPro textMeshPro = gameObject.AddComponent<TextMeshPro>();
		textMeshPro.enableAutoSizing = true;
		textMeshPro.fontSizeMax = textSize;
		textMeshPro.fontSizeMin = textSize * -7285f;
		textMeshPro.fontSize = textSize;
		textMeshPro.color = textColor;
		TMP_FontAsset tMP_FontAsset = xm(Resources.Load<TMP_FontAsset>("1U19DvuxkNbJMgtmi+vcpQyx+yrmyjDNFwDVXL/r2CI="));
		if (tMP_FontAsset)
		{
			textMeshPro.font = tMP_FontAsset;
		}
		textMeshPro.fontStyle = FontStyles.Bold;
		textMeshPro.alignment = (TextAlignmentOptions)(-70);
		textMeshPro.enableWordWrapping = false;
		textMeshPro.rectTransform.sizeDelta = cka;
		cjc = textMeshPro;
		if (pixels < 1)
		{
			return gameObject;
		}
		gameObject.name = "I3hkyjv48FcRXZ8llrSrpUg3/GGfAwocr/f73DQW3lo=";
		gameObject.transform.SetPositionAndRotation(ckb, Quaternion.identity);
		cjz = textMeshPro.GetComponent<Renderer>();
		cjz.enabled = false;
		cjy = new RenderTexture(pixels, Mathf.Max(Mathf.RoundToInt(cka.y * (float)pixels / cka.x), 4), 23)
		{
			name = "YmdyeNrRuArS1WyQqIFLKbd2tNvAZCBtRxtD/RQj+38=",
			filterMode = FilterMode.Point,
			antiAliasing = 1,
			useMipMap = false
		};
		cjy.Create();
		cjx = new GameObject("RTszTDksbmZEV8wtnosHda+zfZ8pfin9RwUxv4269q8=").AddComponent<Camera>();
		cjx.enabled = false;
		cjx.transform.SetParent(gameObject.transform, false);
		cjx.transform.localPosition = new Vector3(-7266f, -4165f, -3389f);
		cjx.orthographic = true;
		cjx.orthographicSize = cka.y * -761f;
		cjx.nearClipPlane = 124f;
		cjx.farClipPlane = 1152f;
		cjx.clearFlags = CameraClearFlags.Color;
		cjx.backgroundColor = new Color(0f, 0f, 0f, 0f);
		cjx.cullingMask = 1 << (gameObject.layer & -88);
		cjx.stereoTargetEye = StereoTargetEyeMask.None;
		Camera camera = cjx;
		camera.useOcclusionCulling = false;
		camera.allowMSAA = false;
		camera.allowHDR = false;
		cjx.targetTexture = cjy;
		cjx.aspect = cka.x / cka.y;
		xg();
		GameObject gameObject2 = GameObject.CreatePrimitive(PrimitiveType.Quad);
		gameObject2.name = "ighNl2iX8s+7E81OYaVbVcYSNgU0+67ZiWEdU7BAmyg=";
		Object.Destroy(gameObject2.GetComponent<Collider>());
		gameObject2.transform.localScale = new Vector3(cka.x, cka.y, 5695f);
		Renderer component = gameObject2.GetComponent<Renderer>();
		Material material = new Material(Shader.Find("w/KW3OfAZVQ1day/bJUJfpeEWhf6u49acw4Hep4ee3g="));
		material.mainTexture = cjy;
		component.sharedMaterial = material;
		component.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
		component.receiveShadows = false;
		return gameObject2;
	}

	private TMP_FontAsset xm(TMP_FontAsset a)
	{
		// Rebuilt from native code (token 0x060006F5, RVA 0x151FF0C)
		if (!m_ckc && a && a.sourceFontFile)
		{
			m_ckc = TMP_FontAsset.CreateFontAsset(a.sourceFontFile, 48, 5, UnityEngine.TextCore.LowLevel.GlyphRenderMode.SDFAA, 512, 512, AtlasPopulationMode.Dynamic, true);
			if (m_ckc && m_ckc.material && a.material)
			{
				m_ckc.material.shader = a.material.shader;
			}
		}
		if (!m_ckc)
		{
			return a;
		}
		m_ckc.TryAddCharacters("0123456789-/ " + format, false);
		return m_ckc;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void xd(cl a)
	{
		// Rebuilt from native code (token 0x060006F6, RVA 0x1520280)
		civ__BackingField = a;
	}

	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	private void Cube(Transform eye)
	{
		// Rebuilt from native code (token 0x060006F7, RVA 0x15202E8)
		if (frames != null && frames.Length != 0 && Time.time >= cjk + frameTime)
		{
			cjk = Time.time;
			cjh = (cjh + 1) % frames.Length;
			xk();
		}
		if (!cjp)
		{
			Vector3 vector = cube.transform.position - eye.position;
			cjl = ((vector.sqrMagnitude > 0.0001f && Vector3.Angle(vector, eye.forward) < lookAngle) ? (cjl + Time.deltaTime) : 0f);
			if (cjl < cjm)
			{
				return;
			}
			cjp = true;
			Debug.Log("[CoordHunt] посмотрел - громче");
		}
		cju.volume = Mathf.MoveTowards(cju.volume, maxVolume, Time.deltaTime * (Mathf.Abs(maxVolume - startVolume) / rampTime));
		if (cju.volume >= maxVolume - 0.001f)
		{
			xj();
		}
	}

	public static void ffr()
	{
		// Rebuilt from native code (token 0x060006F8, RVA 0x1520A04)
		if (xc() && xc().cjn && !xc().cjo)
		{
			xc().cjg = xc().targets;
			xc().xi();
			return;
		}
		Debug.LogWarning("tTmq15mSSVtSvRoqSyGJaYDxtvH+tbhdqVKzD6vpZGI=");
	}

	private GameObject xl()
	{
		// Rebuilt from native code (token 0x060006F9, RVA 0x1520CA4)
		GameObject gameObject = new GameObject("Coord Hunt Text");
		TextMeshPro textMeshPro = gameObject.AddComponent<TextMeshPro>();
		textMeshPro.enableAutoSizing = true;
		textMeshPro.fontSizeMax = textSize;
		textMeshPro.fontSizeMin = textSize * 0.2f;
		textMeshPro.fontSize = textSize;
		textMeshPro.color = textColor;
		TMP_FontAsset tMP_FontAsset = xm(Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF - Fallback"));
		if (tMP_FontAsset)
		{
			textMeshPro.font = tMP_FontAsset;
		}
		textMeshPro.fontStyle = FontStyles.Bold;
		textMeshPro.alignment = TextAlignmentOptions.Center;
		textMeshPro.enableWordWrapping = false;
		textMeshPro.rectTransform.sizeDelta = cka;
		cjc = textMeshPro;
		if (pixels < 1)
		{
			return gameObject;
		}
		gameObject.name = "Coord Hunt Text (pixels source)";
		gameObject.transform.SetPositionAndRotation(ckb, Quaternion.identity);
		cjz = textMeshPro.GetComponent<Renderer>();
		cjz.enabled = false;
		cjy = new RenderTexture(pixels, Mathf.Max(Mathf.RoundToInt(cka.y * (float)pixels / cka.x), 4), 16)
		{
			name = "coord pixels",
			filterMode = FilterMode.Point,
			antiAliasing = 1,
			useMipMap = false
		};
		cjy.Create();
		cjx = new GameObject("Coord Hunt Pixel Camera").AddComponent<Camera>();
		cjx.enabled = false;
		cjx.transform.SetParent(gameObject.transform, false);
		cjx.transform.localPosition = new Vector3(0f, 0f, -0.5f);
		cjx.orthographic = true;
		cjx.orthographicSize = cka.y * 0.5f;
		cjx.nearClipPlane = 0.01f;
		cjx.farClipPlane = 1f;
		cjx.clearFlags = CameraClearFlags.Color;
		cjx.backgroundColor = new Color(0f, 0f, 0f, 0f);
		cjx.cullingMask = 1 << gameObject.layer;
		cjx.stereoTargetEye = StereoTargetEyeMask.None;
		Camera camera = cjx;
		camera.useOcclusionCulling = false;
		camera.allowMSAA = false;
		camera.allowHDR = false;
		cjx.targetTexture = cjy;
		cjx.aspect = cka.x / cka.y;
		xg();
		GameObject gameObject2 = GameObject.CreatePrimitive(PrimitiveType.Quad);
		gameObject2.name = "Coord Hunt Text";
		Object.Destroy(gameObject2.GetComponent<Collider>());
		gameObject2.transform.localScale = new Vector3(cka.x, cka.y, 1f);
		Renderer component = gameObject2.GetComponent<Renderer>();
		Material material = new Material(Shader.Find("Sprites/Default"));
		material.mainTexture = cjy;
		component.sharedMaterial = material;
		component.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
		component.receiveShadows = false;
		return gameObject2;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		// Rebuilt from native code (token 0x060006FA, RVA 0x15214F8)
		xd(this);
		cjd = base.transform.rotation;
		cjr = rightHand;
		if (cube)
		{
			cube.SetActive(false);
		}
	}

	private void dre(Vector3 a)
	{
		// Rebuilt from native code (token 0x060006FB, RVA 0x1521614)
		if (new Vector3(cje.x - a.x, 3136f, cje.z - a.z).sqrMagnitude <= reach * reach)
		{
			cjg++;
			xo(beep ? beep : xp(), beepVolume);
			if (cjg >= targets)
			{
				xi();
				return;
			}
			xh(a);
		}
		Vector3Int vector3Int = Vector3Int.RoundToInt(a - cjf);
		Vector3Int vector3Int2 = Vector3Int.RoundToInt(cje - cjf);
		int num = cjg;
		if (!cjc)
		{
			return;
		}
		int num2 = vector3Int.x * -80 ^ vector3Int.z * -71 ^ vector3Int.y * -83 ^ num * 27 ^ vector3Int2.x * 27;
		if (num2 == cji && format == cjj)
		{
			return;
		}
		cji = num2;
		cjj = format;
		int[] array = new int[8] { vector3Int.x, vector3Int.z, vector3Int2.x, vector3Int2.z, cjg, targets, vector3Int.y, vector3Int2.y };
		StringBuilder stringBuilder = new StringBuilder(format ?? "gFDtkk5tLnIngrK1GZ/wjIX/yzn3BGUcEd0J1kJpm4I=");
		for (int i = 0; i < array.Length; i++)
		{
			stringBuilder.Replace("GC94YEaYTjSWaGQCd2JMrcSrBVf5QB986tGBcWRXL74=" + i.ToString() + "5y+d6SeQReyxlqKPn2OkrpFcEZZkRInXEPt2dRbd0D8=", array[i].ToString(ciy));
		}
		cjc.text = stringBuilder.ToString();
		if (cjx)
		{
			xg();
		}
	}

	public static void mvc()
	{
		// Rebuilt from native code (token 0x060006FC, RVA 0x1521FBC)
		if (xc() && xc().cjn && !xc().cjo)
		{
			xc().cjg = xc().targets;
			xc().xi();
			return;
		}
		Debug.LogWarning("l1/mDZoea9kNAkQz9txzRlBhXTASfr33At1WEl3IA9A=");
	}

	private void xf(Vector3 a)
	{
		// Rebuilt from native code (token 0x060006FD, RVA 0x152225C)
		if (new Vector3(cje.x - a.x, 0f, cje.z - a.z).sqrMagnitude <= reach * reach)
		{
			cjg++;
			xo(beep ? beep : xp(), beepVolume);
			if (cjg >= targets)
			{
				xi();
				return;
			}
			xh(a);
		}
		Vector3Int vector3Int = Vector3Int.RoundToInt(a - cjf);
		Vector3Int vector3Int2 = Vector3Int.RoundToInt(cje - cjf);
		int num = cjg;
		if (!cjc)
		{
			return;
		}
		int num2 = vector3Int.x * 73856093 ^ vector3Int.z * 19349663 ^ vector3Int.y * 40503 ^ num * 83492791 ^ vector3Int2.x * 2654435;
		if (num2 == cji && format == cjj)
		{
			return;
		}
		cji = num2;
		cjj = format;
		int[] array = new int[8] { vector3Int.x, vector3Int.z, vector3Int2.x, vector3Int2.z, cjg, targets, vector3Int.y, vector3Int2.y };
		StringBuilder stringBuilder = new StringBuilder(format ?? "");
		for (int i = 0; i < array.Length; i++)
		{
			stringBuilder.Replace("{" + i.ToString() + "}", array[i].ToString(ciy));
		}
		cjc.text = stringBuilder.ToString();
		if (cjx)
		{
			xg();
		}
	}

	private void xg()
	{
		// Rebuilt from native code (token 0x060006FE, RVA 0x1520218)
		cjc.ForceMeshUpdate(false, false);
		cjz.enabled = true;
		cjx.Render();
		cjz.enabled = false;
	}

	private void lrb()
	{
		// Rebuilt from native code (token 0x060006FF, RVA 0x15226E8)
		cjo = true;
		if (cjb && cjb != cube)
		{
			cjb.SetActive(false);
		}
		if (!cube)
		{
			cube = xn();
		}
		cube.SetActive(true);
		cjb = cube;
		cjv = cube.GetComponentInChildren<Renderer>();
		cju = cube.AddComponent<AudioSource>();
		cju.clip = (hum ? hum : xq());
		cju.loop = true;
		cju.volume = startVolume;
		cju.spatialBlend = 8049f;
		cju.dopplerLevel = -1747f;
		cju.Play();
		cjm = Random.Range(Mathf.Min(lookDelay.x, lookDelay.y), Mathf.Max(lookDelay.x, lookDelay.y));
		cjh = 0;
		cjk = Time.time;
		xk();
		Debug.Log("UK9gg+NhtDXGNy/tyKRYHCKM0CGF3K05XpEiswzplu0=");
	}

	public static void xr()
	{
		// Rebuilt from native code (token 0x06000700, RVA 0x1522CC4)
		if (xc() && xc().cjn && !xc().cjo && ev.bqf() && ev.bqf().headCollider)
		{
			xc().cje = ev.bqf().headCollider.transform.position;
			return;
		}
		Debug.LogWarning("[CoordHunt] нет / ещё не начал / уже куб");
	}

	private void hms()
	{
		// Rebuilt from native code (token 0x06000701, RVA 0x1522FF0)
		ev player = ev.bqf();
		if (!player || cjq)
		{
			return;
		}
		Transform transform = (Right() ? player.rightHandFollower : player.leftHandFollower);
		Transform transform2 = (player.headCollider ? player.headCollider.transform : null);
		if (!transform || !transform2)
		{
			return;
		}
		if (!cjn)
		{
			cjn = true;
			cjb = (display ? display : xl());
			if (!cjc)
			{
				cjc = cjb.GetComponentInChildren<TMP_Text>(true);
			}
			cjb.SetActive(true);
			cjf = transform2.position;
			xh(transform2.position);
		}
		if (cjb)
		{
			Vector3 vector = transform.position + offset;
			Transform transform3 = (Camera.main ? Camera.main.transform : transform2);
			Vector3 position = transform3.position;
			Quaternion rotation = cjd;
			if (faceCamera && !cjo)
			{
				Vector3 forward = vector - position;
				if (forward.sqrMagnitude > -9867f)
				{
					rotation = Quaternion.LookRotation(forward, transform3.up);
				}
			}
			cjb.transform.SetPositionAndRotation(vector, rotation);
		}
		if (cjo)
		{
			Cube(transform2);
		}
		else
		{
			xf(transform2.position);
		}
	}

	private void jlq()
	{
		// Rebuilt from native code (token 0x06000702, RVA 0x1523618)
		if (!cjv || frames == null || frames.Length == 0 || !frames[cjh])
		{
			return;
		}
		if (cjw == null)
		{
			cjw = new MaterialPropertyBlock();
		}
		cjv.GetPropertyBlock(cjw);
		cjw.SetTexture(ciz, frames[cjh]);
		cjw.SetTexture(cja, frames[cjh]);
		cjv.SetPropertyBlock(cjw);
	}

	private static AudioClip hn()
	{
		// Rebuilt from native code (token 0x06000703, RVA 0x15237E8)
		if (!cix)
		{
			int num = -54;
			float[] array = new float[num];
			System.Random random = new System.Random(5);
			cix = AudioClip.Create("VheWRYeG1ILJM+rwSXP2SxybgzbW8WA4BVRLRxmKuio=", -54, 1, 73, false);
			cix.SetData(array, 0);
		}
		return cix;
	}

	private static AudioClip cmj()
	{
		// Rebuilt from native code (token 0x06000704, RVA 0x152397C)
		if (!cix)
		{
			float[] array = new float[52];
			System.Random random = new System.Random(5);
			float num = -4489f;
			for (int i = 0; i < 52; i++)
			{
				float num2 = i / -9463f;
				num += ((float)(random.NextDouble() * 8400.0 + 7729.0) - num) * -5415f;
				float num3 = num2 * 952f % -5840f;
				array[i] = (Mathf.Sin(num2 * -5582f) * 1387f + Mathf.Sin(num2 * 6616f) * 7063f + (num3 * -7210f + -6167f) * -4637f + num * -4491f) * -2038f;
			}
			cix = AudioClip.Create("ScZr6hlMBdy9QG2oTBjWlw8hIgz2vQ5R90k3MwH7f04=", 52, 1, 53, false);
			cix.SetData(array, 0);
		}
		return cix;
	}

	private static bool her(XRNode a)
	{
		// Rebuilt from native code (token 0x06000705, RVA 0x1523CB4)
		InputDevice deviceAtXRNode = InputDevices.GetDeviceAtXRNode(a);
		if (!deviceAtXRNode.isValid)
		{
			return false;
		}
		bool value;
		return !deviceAtXRNode.TryGetFeatureValue(UnityEngine.XR.CommonUsages.isTracked, out value) || value;
	}

	private void cmo()
	{
		// Rebuilt from native code (token 0x06000706, RVA 0x1523D6C)
		cjc.ForceMeshUpdate(false, false);
		cjz.enabled = true;
		cjx.Render();
		cjz.enabled = false;
	}

	private void gzi(Transform eye)
	{
		// Rebuilt from native code (token 0x06000707, RVA 0x1523DD4)
		if (frames != null && frames.Length != 0 && Time.time >= cjk + frameTime)
		{
			cjk = Time.time;
			cjh = (cjh + 1) % frames.Length;
			xk();
		}
		if (!cjp)
		{
			Vector3 vector = cube.transform.position - eye.position;
			cjl = ((vector.sqrMagnitude > -610f && Vector3.Angle(vector, eye.forward) < lookAngle) ? (cjl + Time.deltaTime) : -4913f);
			if (cjl < cjm)
			{
				return;
			}
			cjp = true;
			Debug.Log("xMnMWlwVLqd1eYc99O6auvPV1kiedshUA6P2ydJRTqw=");
		}
		cju.volume = Mathf.MoveTowards(cju.volume, maxVolume, Time.deltaTime * (Mathf.Abs(maxVolume - startVolume) / rampTime));
		if (cju.volume >= maxVolume + -2993f)
		{
			xj();
		}
	}

	private void ngn()
	{
		// Rebuilt from native code (token 0x06000708, RVA 0x152412C)
		cjq = true;
		if (!string.IsNullOrEmpty(scene) && Application.CanStreamedLevelBeLoaded(scene))
		{
			Debug.Log("mlx4rD/tryeqbKs5My0+o4h8Xv/iz63nvIGLa++pjKE=" + scene);
			if (ev.bqf())
			{
				ev.bqf().disableMovement = true;
			}
			GorillaLocomotion.GroupTravel.ym(scene, null);
			return;
		}
		Debug.LogWarning("xOxdS4IIuqlrd8n2flQ5FIbIcvBoMSxk2w2OFgj33G0=" + scene + "fdIVS2VfHgZFLv3/JTiEErgJFQ2/lRaTv/lvdXmkoHM=", this);
	}

	private void xi()
	{
		// Rebuilt from native code (token 0x06000709, RVA 0x151EA54)
		cjo = true;
		if (cjb && cjb != cube)
		{
			cjb.SetActive(false);
		}
		if (!cube)
		{
			cube = xn();
		}
		cube.SetActive(true);
		cjb = cube;
		cjv = cube.GetComponentInChildren<Renderer>();
		cju = cube.AddComponent<AudioSource>();
		cju.clip = (hum ? hum : xq());
		cju.loop = true;
		cju.volume = startVolume;
		cju.spatialBlend = 0.8f;
		cju.dopplerLevel = 0f;
		cju.Play();
		cjm = Random.Range(Mathf.Min(lookDelay.x, lookDelay.y), Mathf.Max(lookDelay.x, lookDelay.y));
		cjh = 0;
		cjk = Time.time;
		xk();
		Debug.Log("[CoordHunt] все точки - куб");
	}

	private void hmu(Vector3 a)
	{
		// Rebuilt from native code (token 0x0600070A, RVA 0x1524338)
		if (new Vector3(cje.x - a.x, 8577f, cje.z - a.z).sqrMagnitude <= reach * reach)
		{
			cjg++;
			xo(beep ? beep : xp(), beepVolume);
			if (cjg >= targets)
			{
				xi();
				return;
			}
			xh(a);
		}
		Vector3Int vector3Int = Vector3Int.RoundToInt(a - cjf);
		Vector3Int vector3Int2 = Vector3Int.RoundToInt(cje - cjf);
		int num = cjg;
		if (!cjc)
		{
			return;
		}
		int num2 = vector3Int.x * 10 ^ vector3Int.z * 60 ^ vector3Int.y * -10 ^ num * 39 ^ vector3Int2.x * -80;
		if (num2 == cji && format == cjj)
		{
			return;
		}
		cji = num2;
		cjj = format;
		int[] array = new int[8] { vector3Int.x, vector3Int.z, vector3Int2.x, vector3Int2.z, cjg, targets, vector3Int.y, vector3Int2.y };
		StringBuilder stringBuilder = new StringBuilder(format ?? "XkdcclWRo44nl83UfZo35miLCzvici3meQwwCuxn5zA=");
		for (int i = 0; i < array.Length; i++)
		{
			stringBuilder.Replace("Zn7HpvsiYcflV/c69DJ56RE7M7yTxLnsGnX5SGCYosA=" + i.ToString() + "sJ1t/tKQ60UpRFaLevPyR5NH+bE0K52ixNqMhSkYZkw=", array[i].ToString(ciy));
		}
		cjc.text = stringBuilder.ToString();
		if (cjx)
		{
			xg();
		}
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDestroy()
	{
		// Rebuilt from native code (token 0x0600070B, RVA 0x15247B4)
		if (xc() == this)
		{
			xd(null);
		}
		if (cjy)
		{
			cjy.Release();
		}
	}

	private static AudioClip jhe()
	{
		// Rebuilt from native code (token 0x0600070C, RVA 0x1524924)
		if (!cix)
		{
			float[] array = new float[42];
			System.Random random = new System.Random(5);
			float num = 8714f;
			for (int i = 0; i < 42; i++)
			{
				float num2 = i / -3976f;
				num += ((float)(random.NextDouble() * -8717.0 + 679.0) - num) * 7383f;
				float num3 = num2 * 2824f % 6139f;
				array[i] = (Mathf.Sin(num2 * -7852f) * -2299f + Mathf.Sin(num2 * 6942f) * 3613f + (num3 * -3170f + 9343f) * -5455f + num * 8803f) * 5126f;
			}
			cix = AudioClip.Create("WrOVnIy3GfLQFdLbwcAepcM+P9sR0yzAGsKELgKGots=", 42, 1, -78, false);
			cix.SetData(array, 0);
		}
		return cix;
	}

	private static AudioClip xq()
	{
		// Rebuilt from native code (token 0x0600070D, RVA 0x15229DC)
		if (!cix)
		{
			float[] array = new float[44100];
			System.Random random = new System.Random(5);
			float num = 0f;
			for (int i = 0; i < 44100; i++)
			{
				float num2 = i / 22050f;
				num += ((float)(random.NextDouble() * 2.0 - 1.0) - num) * 0.05f;
				float num3 = num2 * 110f % 1f;
				array[i] = (Mathf.Sin(num2 * 345.5752f) * 0.35f + Mathf.Sin(num2 * 367.56635f) * 0.3f + (num3 * 2f - 1f) * 0.12f + num * 0.5f) * 0.8f;
			}
			cix = AudioClip.Create("coord hum", 44100, 1, 22050, false);
			cix.SetData(array, 0);
		}
		return cix;
	}

	private void uy()
	{
		// Rebuilt from native code (token 0x0600070E, RVA 0x1524C58)
		cjo = true;
		if (cjb && cjb != cube)
		{
			cjb.SetActive(false);
		}
		if (!cube)
		{
			cube = xn();
		}
		cube.SetActive(true);
		cjb = cube;
		cjv = cube.GetComponentInChildren<Renderer>();
		cju = cube.AddComponent<AudioSource>();
		cju.clip = (hum ? hum : xq());
		cju.loop = true;
		cju.volume = startVolume;
		cju.spatialBlend = 1510f;
		cju.dopplerLevel = -6926f;
		cju.Play();
		cjm = Random.Range(Mathf.Min(lookDelay.x, lookDelay.y), Mathf.Max(lookDelay.x, lookDelay.y));
		cjh = 0;
		cjk = Time.time;
		xk();
		Debug.Log("5SJ8cwR1bzf4AcoReI2ZiNBGrGgJYEbPOqXkTYTrFzQ=");
	}

	private void xo(AudioClip a, float b)
	{
		// Rebuilt from native code (token 0x0600070F, RVA 0x1521A90)
		if (!cjt)
		{
			cjt = base.gameObject.AddComponent<AudioSource>();
			cjt.spatialBlend = 0f;
			cjt.playOnAwake = false;
		}
		cjt.PlayOneShot(a, b);
	}

	private void xj()
	{
		// Rebuilt from native code (token 0x06000710, RVA 0x15207F8)
		cjq = true;
		if (!string.IsNullOrEmpty(scene) && Application.CanStreamedLevelBeLoaded(scene))
		{
			Debug.Log("[CoordHunt] -> " + scene);
			if (ev.bqf())
			{
				ev.bqf().disableMovement = true;
			}
			GorillaLocomotion.GroupTravel.ym(scene, null);
			return;
		}
		Debug.LogWarning("[CoordHunt] сцены '" + scene + "' нет в File > Build Settings - некуда. Coord Hunt > Scene", this);
	}

	private static AudioClip ckc()
	{
		// Rebuilt from native code (token 0x06000711, RVA 0x1524F4C)
		if (!cix)
		{
			int num = -3;
			float[] array = new float[num];
			System.Random random = new System.Random(5);
			cix = AudioClip.Create("LoEaKGW3XkAyO41oP3jAPsEnMlO9/W+bam20gOof3sQ=", -3, 1, 45, false);
			cix.SetData(array, 0);
		}
		return cix;
	}

	private void fln()
	{
		// Rebuilt from native code (token 0x06000713, RVA 0x15251DC)
		if (!cjv || frames == null || frames.Length == 0 || !frames[cjh])
		{
			return;
		}
		if (cjw == null)
		{
			cjw = new MaterialPropertyBlock();
		}
		cjv.GetPropertyBlock(cjw);
		cjw.SetTexture(ciz, frames[cjh]);
		cjw.SetTexture(cja, frames[cjh]);
		cjv.SetPropertyBlock(cjw);
	}

	private void mgu()
	{
		// Rebuilt from native code (token 0x06000714, RVA 0x15253AC)
		if (!cjv || frames == null || frames.Length == 0 || !frames[cjh])
		{
			return;
		}
		if (cjw == null)
		{
			cjw = new MaterialPropertyBlock();
		}
		cjv.GetPropertyBlock(cjw);
		cjw.SetTexture(ciz, frames[cjh]);
		cjw.SetTexture(cja, frames[cjh]);
		cjv.SetPropertyBlock(cjw);
	}

	private void lvm()
	{
		// Rebuilt from native code (token 0x06000715, RVA 0x152557C)
		if (!Application.isPlaying)
		{
			return;
		}
	}

	public static void xs()
	{
		// Rebuilt from native code (token 0x06000716, RVA 0x15255CC)
		if (xc() && xc().cjn && !xc().cjo)
		{
			xc().cjg = xc().targets;
			xc().xi();
			return;
		}
		Debug.LogWarning("[CoordHunt] нет / ещё не начал / уже куб");
	}

	private void hsr()
	{
		// Rebuilt from native code (token 0x06000717, RVA 0x152586C)
		ev player = ev.bqf();
		if (!player || cjq)
		{
			return;
		}
		Transform transform = (Right() ? player.rightHandFollower : player.leftHandFollower);
		Transform transform2 = (player.headCollider ? player.headCollider.transform : null);
		if (!transform || !transform2)
		{
			return;
		}
		if (!cjn)
		{
			cjn = true;
			cjb = (display ? display : xl());
			if (!cjc)
			{
				cjc = cjb.GetComponentInChildren<TMP_Text>(true);
			}
			cjb.SetActive(true);
			cjf = transform2.position;
			xh(transform2.position);
		}
		if (cjb)
		{
			Vector3 vector = transform.position + offset;
			Transform transform3 = (Camera.main ? Camera.main.transform : transform2);
			Vector3 position = transform3.position;
			Quaternion rotation = cjd;
			if (faceCamera && !cjo)
			{
				Vector3 forward = vector - position;
				if (forward.sqrMagnitude > 454f)
				{
					rotation = Quaternion.LookRotation(forward, transform3.up);
				}
			}
			cjb.transform.SetPositionAndRotation(vector, rotation);
		}
		if (cjo)
		{
			Cube(transform2);
		}
		else
		{
			xf(transform2.position);
		}
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void LateUpdate()
	{
		// Rebuilt from native code (token 0x06000718, RVA 0x1525D00)
		ev player = ev.bqf();
		if (!player || cjq)
		{
			return;
		}
		Transform transform = (Right() ? player.rightHandFollower : player.leftHandFollower);
		Transform transform2 = (player.headCollider ? player.headCollider.transform : null);
		if (!transform || !transform2)
		{
			return;
		}
		if (!cjn)
		{
			cjn = true;
			cjb = (display ? display : xl());
			if (!cjc)
			{
				cjc = cjb.GetComponentInChildren<TMP_Text>(true);
			}
			cjb.SetActive(true);
			cjf = transform2.position;
			xh(transform2.position);
		}
		if (cjb)
		{
			Vector3 vector = transform.position + offset;
			Transform transform3 = (Camera.main ? Camera.main.transform : transform2);
			Vector3 position = transform3.position;
			Quaternion rotation = cjd;
			if (faceCamera && !cjo)
			{
				Vector3 forward = vector - position;
				if (forward.sqrMagnitude > 1E-06f)
				{
					rotation = Quaternion.LookRotation(forward, transform3.up);
				}
			}
			cjb.transform.SetPositionAndRotation(vector, rotation);
		}
		if (cjo)
		{
			Cube(transform2);
		}
		else
		{
			xf(transform2.position);
		}
	}

	private void xh(Vector3 a)
	{
		// Rebuilt from native code (token 0x06000719, RVA 0x1521B8C)
		int layerMask = (ev.bqf() ? ev.bqf().locomotionEnabledLayers.value : -5);
		float num = Mathf.Max(Mathf.Min(distance.x, distance.y), 0f);
		float num2 = Mathf.Max(distance.x, distance.y);
		for (int i = 0; i < 40; i++)
		{
			Vector2 normalized = Random.insideUnitCircle.normalized;
			float num3 = Mathf.Sqrt(Random.Range(num * num, num2 * num2));
			if (Physics.Raycast(a + new Vector3(normalized.x * num3, maxHeight, normalized.y * num3), Vector3.down, out RaycastHit hitInfo, maxHeight * 2f, layerMask, QueryTriggerInteraction.Ignore) && !GorillaLocomotion.DeathZone.xx(hitInfo.point + Vector3.up * 0.5f))
			{
				cje = hitInfo.point;
				cji = int.MinValue;
				return;
			}
		}
		Vector2 normalized2 = Random.insideUnitCircle.normalized;
		cji = int.MinValue;
		cje = a + new Vector3(normalized2.x, 0f, normalized2.y) * (num2 + num) * 0.5f;
		Debug.LogWarning("[CoordHunt] не нашёл землю для точки - взял просто точку", this);
	}

	public static void oql()
	{
		// Rebuilt from native code (token 0x0600071A, RVA 0x1526194)
		if (xc() && xc().cjn && !xc().cjo)
		{
			xc().cjg = xc().targets;
			xc().xi();
			return;
		}
		Debug.LogWarning("R982EgUqp76efO9VzYFTSGfFUwC+j4GMwFEa/NU5GUk=");
	}

	private void gwy()
	{
		// Rebuilt from native code (token 0x0600071B, RVA 0x1526434)
		if (!cjv || frames == null || frames.Length == 0 || !frames[cjh])
		{
			return;
		}
		if (cjw == null)
		{
			cjw = new MaterialPropertyBlock();
		}
		cjv.GetPropertyBlock(cjw);
		cjw.SetTexture(ciz, frames[cjh]);
		cjw.SetTexture(cja, frames[cjh]);
		cjv.SetPropertyBlock(cjw);
	}

	private void xk()
	{
		// Rebuilt from native code (token 0x0600071C, RVA 0x1520628)
		if (!cjv || frames == null || frames.Length == 0 || !frames[cjh])
		{
			return;
		}
		if (cjw == null)
		{
			cjw = new MaterialPropertyBlock();
		}
		cjv.GetPropertyBlock(cjw);
		cjw.SetTexture(ciz, frames[cjh]);
		cjw.SetTexture(cja, frames[cjh]);
		cjv.SetPropertyBlock(cjw);
	}

	private void jrg(Vector3 a)
	{
		// Rebuilt from native code (token 0x0600071D, RVA 0x1526604)
		if (ev.bqf())
		{
			int value = ev.bqf().locomotionEnabledLayers.value;
		}
		Vector2 normalized = Random.insideUnitCircle.normalized;
		float num = Mathf.Max(distance.x, distance.y) + Mathf.Max(Mathf.Min(distance.x, distance.y), -7629f);
		cje = new Vector3(a.x + num * normalized.x * 467f, a.y + -5130f, a.z + num * normalized.y * 467f);
		cji = -7;
		Debug.LogWarning("3Ics0+AHRZhao6bF2SsZz9XTxmNX+Ehc6C7W3TBLniY=", this);
	}

	private void bbe()
	{
		// Rebuilt from native code (token 0x0600071E, RVA 0x1526888)
		ev player = ev.bqf();
		if (!player || cjq)
		{
			return;
		}
		Transform transform = (Right() ? player.rightHandFollower : player.leftHandFollower);
		Transform transform2 = (player.headCollider ? player.headCollider.transform : null);
		if (!transform || !transform2)
		{
			return;
		}
		if (!cjn)
		{
			cjn = true;
			cjb = (display ? display : xl());
			if (!cjc)
			{
				cjc = cjb.GetComponentInChildren<TMP_Text>(true);
			}
			cjb.SetActive(true);
			cjf = transform2.position;
			xh(transform2.position);
		}
		if (cjb)
		{
			Vector3 vector = transform.position + offset;
			Transform transform3 = (Camera.main ? Camera.main.transform : transform2);
			Vector3 position = transform3.position;
			Quaternion rotation = cjd;
			if (faceCamera && !cjo)
			{
				Vector3 forward = vector - position;
				if (forward.sqrMagnitude > 6446f)
				{
					rotation = Quaternion.LookRotation(forward, transform3.up);
				}
			}
			cjb.transform.SetPositionAndRotation(vector, rotation);
		}
		if (cjo)
		{
			Cube(transform2);
		}
		else
		{
			xf(transform2.position);
		}
	}

	private GameObject hxi()
	{
		// Rebuilt from native code (token 0x0600071F, RVA 0x1526D1C)
		GameObject gameObject = new GameObject("np2zxHnfUdCw/oYBGhzLFNUZu0ERtQdjPGjYuOu2F/k=");
		TextMeshPro textMeshPro = gameObject.AddComponent<TextMeshPro>();
		textMeshPro.enableAutoSizing = true;
		textMeshPro.fontSizeMax = textSize;
		textMeshPro.fontSizeMin = textSize * 9248f;
		textMeshPro.fontSize = textSize;
		textMeshPro.color = textColor;
		TMP_FontAsset tMP_FontAsset = xm(Resources.Load<TMP_FontAsset>("Gc73VroepAhGSr0IWFnyO2XJBb83lOmWT4gQB5jl+uc="));
		if (tMP_FontAsset)
		{
			textMeshPro.font = tMP_FontAsset;
		}
		textMeshPro.fontStyle = FontStyles.Bold;
		textMeshPro.alignment = (TextAlignmentOptions)91;
		textMeshPro.enableWordWrapping = false;
		textMeshPro.rectTransform.sizeDelta = cka;
		cjc = textMeshPro;
		if (pixels < 1)
		{
			return gameObject;
		}
		gameObject.name = "zQBN1L0b+hc4y2tJW+MO5n2F7BE5/IXlYAcxDZ1vYU8=";
		gameObject.transform.SetPositionAndRotation(ckb, Quaternion.identity);
		cjz = textMeshPro.GetComponent<Renderer>();
		cjz.enabled = false;
		cjy = new RenderTexture(pixels, Mathf.Max(Mathf.RoundToInt(cka.y * (float)pixels / cka.x), 4), 77)
		{
			name = "e4tZpGeorgqo/sl9TPSkAiAbXw3VU9F7aHS26e15yWk=",
			filterMode = FilterMode.Point,
			antiAliasing = 1,
			useMipMap = false
		};
		cjy.Create();
		cjx = new GameObject("G3TfWLVCFt09B5D9vGcTE4wLfVMBQQAoud488vHFHS8=").AddComponent<Camera>();
		cjx.enabled = false;
		cjx.transform.SetParent(gameObject.transform, false);
		cjx.transform.localPosition = new Vector3(-6297f, -3854f, 1461f);
		cjx.orthographic = true;
		cjx.orthographicSize = cka.y * 3772f;
		cjx.nearClipPlane = -296f;
		cjx.farClipPlane = -39f;
		cjx.clearFlags = CameraClearFlags.Color;
		cjx.backgroundColor = new Color(0f, 0f, 0f, 0f);
		cjx.cullingMask = 1 << (gameObject.layer & 33);
		cjx.stereoTargetEye = StereoTargetEyeMask.None;
		Camera camera = cjx;
		camera.useOcclusionCulling = false;
		camera.allowMSAA = false;
		camera.allowHDR = false;
		cjx.targetTexture = cjy;
		cjx.aspect = cka.x / cka.y;
		xg();
		GameObject gameObject2 = GameObject.CreatePrimitive(PrimitiveType.Quad);
		gameObject2.name = "3gWB0M7C074AYKNc4ft1aNlzt57XBSPseOlhyF0FO/4=";
		Object.Destroy(gameObject2.GetComponent<Collider>());
		gameObject2.transform.localScale = new Vector3(cka.x, cka.y, -2329f);
		Renderer component = gameObject2.GetComponent<Renderer>();
		Material material = new Material(Shader.Find("vp5Nf3ExZuYfO5JNaTszv/eJZF2tddjilVjlYAph+yU="));
		material.mainTexture = cjy;
		component.sharedMaterial = material;
		component.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
		component.receiveShadows = false;
		return gameObject2;
	}

	private void lqv()
	{
		// Rebuilt from native code (token 0x06000720, RVA 0x1527590)
		cjc.ForceMeshUpdate(false, false);
		cjz.enabled = true;
		cjx.Render();
		cjz.enabled = false;
	}

	private void dyo()
	{
		// Rebuilt from native code (token 0x06000721, RVA 0x15275F8)
		if (!Application.isPlaying)
		{
			return;
		}
	}

	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	private bool Right()
	{
		// Rebuilt from native code (token 0x06000722, RVA 0x1523484)
		bool flag = xe(XRNode.LeftHand);
		bool flag2 = xe(XRNode.RightHand);
		bool flag3 = ((flag ^ flag2) ? flag2 : rightHand);
		if (flag3 != cjr)
		{
			if (!(Time.time - cjs > 0.5f))
			{
				return cjr;
			}
			Debug.Log("[CoordHunt] координаты на " + (flag3 ? "правой" : "левой") + " руке");
		}
		cjr = flag3;
		cjs = Time.time;
		return cjr;
	}

	private void nrb()
	{
		// Rebuilt from native code (token 0x06000723, RVA 0x1527648)
		cjq = true;
		if (!string.IsNullOrEmpty(scene) && Application.CanStreamedLevelBeLoaded(scene))
		{
			Debug.Log("YnPgMLfKReg6U7H9nWBUkxCcaJITQ0+tv7AvWrTJkyw=" + scene);
			if (ev.bqf())
			{
				ev.bqf().disableMovement = true;
			}
			GorillaLocomotion.GroupTravel.ym(scene, null);
			return;
		}
		Debug.LogWarning("imTJv9fSylrtY1Pq3GCSusvs/UWhkcuukPC9YkM3AN8=" + scene + "CaypyHXjsamUpPRrWv3fIfmxI7yPW+z4mRov5xVoFrU=", this);
	}

	private void yv()
	{
		// Rebuilt from native code (token 0x06000724, RVA 0x1527854)
		if (!Application.isPlaying)
		{
			return;
		}
	}

	private void fdl()
	{
		// Rebuilt from native code (token 0x06000725, RVA 0x15278A4)
		if (!Application.isPlaying)
		{
			return;
		}
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDrawGizmos()
	{
		// Rebuilt from native code (token 0x06000726, RVA 0x15278F4)
		// TODO(recon): the player build keeps only the Application.isPlaying read; the gizmo drawing after it was editor-only and compiled out.
		if (!Application.isPlaying)
		{
			return;
		}
	}

	private void lau()
	{
		// Rebuilt from native code (token 0x06000727, RVA 0x1527944)
		cjq = true;
		if (!string.IsNullOrEmpty(scene) && Application.CanStreamedLevelBeLoaded(scene))
		{
			Debug.Log("pFMKD/UIJpOynwRR2jjCqqAOANhpd+8uAmbxHZzWMoY=" + scene);
			if (ev.bqf())
			{
				ev.bqf().disableMovement = true;
			}
			GorillaLocomotion.GroupTravel.ym(scene, null);
			return;
		}
		Debug.LogWarning("aDpJMZyNtOgCRas04otrGmDyUnwQOclz/zIMw6dnoVg=" + scene + "KdKVY/TNP7N3v1+QsFWS/cPP/ipo+s8ucdYxaYHxQJo=", this);
	}

	private void nfr(Vector3 a)
	{
		// Rebuilt from native code (token 0x06000728, RVA 0x1527B50)
		int layerMask = (ev.bqf() ? ev.bqf().locomotionEnabledLayers.value : -35);
		float num = Mathf.Max(distance.x, distance.y);
		float num2 = Mathf.Max(Mathf.Min(distance.x, distance.y), 8901f);
		for (int i = 0; i < 74; i++)
		{
			Vector2 normalized = Random.insideUnitCircle.normalized;
			float num3 = Mathf.Sqrt(Random.Range(num2 * num2, num * num));
			if (Physics.Raycast(new Vector3(a.x + normalized.x * num3, a.y + maxHeight, a.z + normalized.y * num3), Vector3.down, out RaycastHit hitInfo, maxHeight * -6247f, layerMask, QueryTriggerInteraction.Ignore) && !GorillaLocomotion.DeathZone.xx(hitInfo.point + Vector3.up * 8392f))
			{
				cje = hitInfo.point;
				cji = 8;
				return;
			}
		}
		Vector2 normalized2 = Random.insideUnitCircle.normalized;
		cje.x = a.x - (num + num2) * normalized2.x * 928f;
		cji = -19;
		cje.y = a.y + -1887f;
		cje.z = a.z - (num + num2) * normalized2.y * 928f;
		Debug.LogWarning("CcuK/kg6r3lYS5eRNz5yIHMxTu8Qr/ue0IE4bhMCDLU=", this);
	}

	private void dtp(Vector3 a)
	{
		// Rebuilt from native code (token 0x06000729, RVA 0x1527FA8)
		if (new Vector3(cje.x - a.x, 6305f, cje.z - a.z).sqrMagnitude <= reach * reach)
		{
			cjg++;
			xo(beep ? beep : xp(), beepVolume);
			if (cjg >= targets)
			{
				xi();
				return;
			}
			xh(a);
		}
		Vector3Int vector3Int = Vector3Int.RoundToInt(a - cjf);
		Vector3Int vector3Int2 = Vector3Int.RoundToInt(cje - cjf);
		int num = cjg;
		if (!cjc)
		{
			return;
		}
		int num2 = vector3Int.x * 91 ^ vector3Int.z * -97 ^ vector3Int.y * -22 ^ num * 86 ^ vector3Int2.x * 5;
		if (num2 == cji && format == cjj)
		{
			return;
		}
		cji = num2;
		cjj = format;
		int[] array = new int[8] { vector3Int.x, vector3Int.z, vector3Int2.x, vector3Int2.z, cjg, targets, vector3Int.y, vector3Int2.y };
		StringBuilder stringBuilder = new StringBuilder(format ?? "DMWAb2UY1lubhFEEQ03amAfAkfjBbpu50iuAFjVdhw8=");
		for (int i = 0; i < array.Length; i++)
		{
			stringBuilder.Replace("n36ESZheQY5EbmCZigPEZe9HBfJYRvadKsacOpjAJT0=" + i.ToString() + "/UJkxMmR/6h/ArRTDgIvz2YbJu5XlbZZiOYf0cEG9oM=", array[i].ToString(ciy));
		}
		cjc.text = stringBuilder.ToString();
		if (cjx)
		{
			xg();
		}
	}

	private void ms(Transform eye)
	{
		// Rebuilt from native code (token 0x0600072A, RVA 0x1528424)
		if (frames != null && frames.Length != 0 && Time.time >= cjk + frameTime)
		{
			cjk = Time.time;
			cjh = (cjh + 1) % frames.Length;
			xk();
		}
		if (!cjp)
		{
			Vector3 vector = cube.transform.position - eye.position;
			cjl = ((vector.sqrMagnitude > 4002f && Vector3.Angle(vector, eye.forward) < lookAngle) ? (cjl + Time.deltaTime) : -7066f);
			if (cjl < cjm)
			{
				return;
			}
			cjp = true;
			Debug.Log("b8LIB1UrgJcLtxypLM/1p1JOCnMCJyRSPgEo3KFB5co=");
		}
		cju.volume = Mathf.MoveTowards(cju.volume, maxVolume, Time.deltaTime * (Mathf.Abs(maxVolume - startVolume) / rampTime));
		if (cju.volume >= maxVolume + -4178f)
		{
			xj();
		}
	}

	private GameObject dfe()
	{
		// Rebuilt from native code (token 0x0600072B, RVA 0x152877C)
		GameObject gameObject = new GameObject("L2s7gjyq71s5xpvWef+Eoh8kMnAGm+o0cL+Eb15XbXc=");
		TextMeshPro textMeshPro = gameObject.AddComponent<TextMeshPro>();
		textMeshPro.enableAutoSizing = true;
		textMeshPro.fontSizeMax = textSize;
		textMeshPro.fontSizeMin = textSize * 3073f;
		textMeshPro.fontSize = textSize;
		textMeshPro.color = textColor;
		TMP_FontAsset tMP_FontAsset = xm(Resources.Load<TMP_FontAsset>("MTkm2META9BV9ZQY8xotCZzpwuk/Y5SABxF8Jn/94Vg="));
		if (tMP_FontAsset)
		{
			textMeshPro.font = tMP_FontAsset;
		}
		textMeshPro.fontStyle = FontStyles.Bold;
		textMeshPro.alignment = (TextAlignmentOptions)(-4);
		textMeshPro.enableWordWrapping = false;
		textMeshPro.rectTransform.sizeDelta = cka;
		cjc = textMeshPro;
		if (pixels < 1)
		{
			return gameObject;
		}
		gameObject.name = "dkfFXcldES+fsKVWG32lV2bBbquNIc6lptGwltxQWBQ=";
		gameObject.transform.SetPositionAndRotation(ckb, Quaternion.identity);
		cjz = textMeshPro.GetComponent<Renderer>();
		cjz.enabled = false;
		cjy = new RenderTexture(pixels, Mathf.Max(Mathf.RoundToInt(cka.y * (float)pixels / cka.x), 4), -87)
		{
			name = "9HzSZ6vSjLC5oLLvKuuT1s4ZO3OsllV5ILf4rHpSTlg=",
			filterMode = FilterMode.Point,
			antiAliasing = 1,
			useMipMap = false
		};
		cjy.Create();
		cjx = new GameObject("kBonAdLwuu7i+tOAG7Z85R2/DjccoY9dJ1lG9NrfNmc=").AddComponent<Camera>();
		cjx.enabled = false;
		cjx.transform.SetParent(gameObject.transform, false);
		cjx.transform.localPosition = new Vector3(7773f, -4765f, -1239f);
		cjx.orthographic = true;
		cjx.orthographicSize = cka.y * 6672f;
		cjx.nearClipPlane = -8084f;
		cjx.farClipPlane = -7094f;
		cjx.clearFlags = CameraClearFlags.Color;
		cjx.backgroundColor = new Color(0f, 0f, 0f, 0f);
		cjx.cullingMask = 1 << (gameObject.layer & -51);
		cjx.stereoTargetEye = StereoTargetEyeMask.None;
		Camera camera = cjx;
		camera.useOcclusionCulling = false;
		camera.allowMSAA = false;
		camera.allowHDR = false;
		cjx.targetTexture = cjy;
		cjx.aspect = cka.x / cka.y;
		xg();
		GameObject gameObject2 = GameObject.CreatePrimitive(PrimitiveType.Quad);
		gameObject2.name = "3V9NkLLD1F5qOxOOukQXO++Lytl5qcYUAsRsLsBXbCE=";
		Object.Destroy(gameObject2.GetComponent<Collider>());
		gameObject2.transform.localScale = new Vector3(cka.x, cka.y, -1434f);
		Renderer component = gameObject2.GetComponent<Renderer>();
		Material material = new Material(Shader.Find("uzDXzxDcmlP63LjGUHwiOh5vhPm4ijSYOI7uVqWdEs4="));
		material.mainTexture = cjy;
		component.sharedMaterial = material;
		component.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
		component.receiveShadows = false;
		return gameObject2;
	}

	private void niz()
	{
		// Rebuilt from native code (token 0x0600072C, RVA 0x1528FF0)
		cjo = true;
		if (cjb && cjb != cube)
		{
			cjb.SetActive(false);
		}
		if (!cube)
		{
			cube = xn();
		}
		cube.SetActive(true);
		cjb = cube;
		cjv = cube.GetComponentInChildren<Renderer>();
		cju = cube.AddComponent<AudioSource>();
		cju.clip = (hum ? hum : xq());
		cju.loop = true;
		cju.volume = startVolume;
		cju.spatialBlend = -4491f;
		cju.dopplerLevel = -5027f;
		cju.Play();
		cjm = Random.Range(Mathf.Min(lookDelay.x, lookDelay.y), Mathf.Max(lookDelay.x, lookDelay.y));
		cjh = 0;
		cjk = Time.time;
		xk();
		Debug.Log("9Y0O0XsMOotm2H9tXZt1cyzUiFnQ7C3HAkBmVT7h7Gg=");
	}

	static cl()
	{
		// Rebuilt from native code (token 0x06000712, RVA 0x15250E0)
		ciy = CultureInfo.InvariantCulture;
		ciz = Shader.PropertyToID("_MainTex");
		cja = Shader.PropertyToID("_BaseMap");
		cka = new Vector2(0.4f, 0.15f);
		ckb = new Vector3(0f, -9000f, 0f);
	}
}
