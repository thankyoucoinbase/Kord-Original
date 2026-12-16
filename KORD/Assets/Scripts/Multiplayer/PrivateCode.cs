using System.Collections.Generic;
using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using Svyaz;
using UnityEngine;
using UnityEngine.XR;

namespace GorillaLocomotion
{
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : Has RuntimeInitializeOnLoadMethodAttribute.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : Has RuntimeInitializeOnLoadMethodAttribute.")]
	public class PrivateCode : MonoBehaviour
	{
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public const int MaxLength = 6;

		private const string cyr = "code";

		private static string cys__BackingField;

		private static bool cyt__BackingField;

		[Header("parts")]
		[Tooltip("'private code' button, sits under the player list")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public Transform openButton;

		[Tooltip("the code menu (shows instead of player list)")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public Transform codeMenu;

		[Tooltip("code you are typing, above the buttons")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public TextMesh typedText;

		[Tooltip("'you are in ...' at the bottom")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public TextMesh inText;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public LineRenderer leftRay;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public LineRenderer rightRay;

		[Tooltip("picture on the rays. empty = plain line. stretch or repeat it: Texture Mode on Ray Left / Ray Right")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public Texture rayTexture;

		[Header("sounds - empty = no sound")]
		[Tooltip("loops while the code menu is open")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public AudioClip tune;

		[Tooltip("pressing 1-5 / del")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public AudioClip typeSound;

		[Tooltip("enter")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public AudioClip successSound;

		[Tooltip("plays the tune (set volume here)")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public AudioSource tunePlayer;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		[Tooltip("plays type/success (set volume here)")]
		public AudioSource clickPlayer;

		[Header("text (old unity text, low quality on purpose)")]
		[Tooltip("font for all menu text. empty = unity's old built-in one")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public Font font;

		// .ctor rebuilt from native code (token 0x06000D10, RVA 0x1465608): field initializers
		[Tooltip("lower = more pixelated / low quality, higher = sharper. text size stays the same")]
		[Range(6f, 64f)]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public int pixelSize = 24;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		[Header("feel")]
		public float rayLength = 3f;

		[Tooltip("tilt rays down (+) / up (-) in degrees if they dont go where your hand points")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float rayTilt;

		[Tooltip("gap between player list and the 'private code' button")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float openGap = 0.045f;

		private static PrivateCode cyu;

		private static PrivateCode cyv;

		private static bool cyw;

		private static string cyx;

		private static float cyy;

		private ek[] cyz;

		private readonly bool[] cza = new bool[2];

		private readonly Dictionary<Material, Material> czb = new Dictionary<Material, Material>();

		private string czc = "";

		private Font czd;

		private Material cze;

		private global::Svyaz.Realtime czf;

		[SpecialName]
		[CompilerGenerated]
		public static string bls()
		{
			// Rebuilt from native code (token 0x06000CF9, RVA 0x14623C4)
			return cys__BackingField;
		}

		[SpecialName]
		[CompilerGenerated]
		private static void blt(string a)
		{
			// Rebuilt from native code (token 0x06000CFA, RVA 0x146240C)
			cys__BackingField = a;
		}

		// [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]  // decoy: not in the shipped RuntimeInitializeOnLoads.json, so the game never runs it (KI-014)
		private static void dxb()
		{
			// Rebuilt from native code (token 0x06000CFB, RVA 0x1462464)
			cyx = null;
			blt(null);
			cyu = null;
			blv(false);
		}

		[SpecialName]
		[CompilerGenerated]
		private static void kik(bool a)
		{
			// Rebuilt from native code (token 0x06000CFC, RVA 0x1462524)
			cyt__BackingField = a;
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Has RuntimeInitializeOnLoadMethodAttribute.")]
		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void Clear()
		{
			// Rebuilt from native code (token 0x06000CFD, RVA 0x1462574)
			cyx = null;
			blt(null);
			cyu = null;
			blv(false);
		}

		public static void blx()
		{
			// Rebuilt from native code (token 0x06000CFE, RVA 0x145E2B0)
			blv(false);
		}

		private void bmj(TextMesh a, string b)
		{
			// Rebuilt from native code (token 0x06000CFF, RVA 0x1462634)
			if (!a)
			{
				return;
			}
			if (a.text != b)
			{
				a.text = b;
				ej.ble(cze, czd);
			}
		}

		private void fzb()
		{
			// Rebuilt from native code (token 0x06000D00, RVA 0x1462718)
			cyu = this;
			cyz = GetComponentsInChildren<ek>(true);
			SpriteRenderer[] componentsInChildren = GetComponentsInChildren<SpriteRenderer>(true);
			foreach (SpriteRenderer spriteRenderer in componentsInChildren)
			{
				spriteRenderer.sharedMaterial = bmk(spriteRenderer.sharedMaterial);
			}
			LineRenderer[] componentsInChildren2 = GetComponentsInChildren<LineRenderer>(true);
			foreach (LineRenderer lineRenderer in componentsInChildren2)
			{
				lineRenderer.sharedMaterial = bmk(lineRenderer.sharedMaterial);
				if ((bool)rayTexture && (bool)lineRenderer.sharedMaterial)
				{
					lineRenderer.sharedMaterial.SetTexture("8Y8/Nf0m8oMz8an8FbOf7XfPKCKY2G1C6DR8XOlNNtU=", rayTexture);
				}
			}
			czd = (font ? font : ej.blb());
			cze = ej.blc(czd, -26);
			TextMesh[] componentsInChildren3 = GetComponentsInChildren<TextMesh>(true);
			foreach (TextMesh textMesh in componentsInChildren3)
			{
				if (textMesh.fontSize > 0 && textMesh.fontSize != pixelSize)
				{
					textMesh.characterSize *= (float)textMesh.fontSize / (float)pixelSize;
					textMesh.fontSize = pixelSize;
				}
				textMesh.font = czd;
				MeshRenderer component = textMesh.GetComponent<MeshRenderer>();
				if ((bool)component && (bool)cze)
				{
					component.sharedMaterial = cze;
				}
			}
			ej.ble(cze, czd);
			if (tunePlayer)
			{
				tunePlayer.playOnAwake = false;
				tunePlayer.loop = true;
			}
		}

		private void hyt()
		{
			// Rebuilt from native code (token 0x06000D01, RVA 0x1462D90)
			Transform transform = PlayerList.bli();
			bool flag = PlayerList.blg() && !blu() && (bool)transform;
			if (openButton)
			{
				if (openButton.gameObject.activeSelf != flag)
				{
					openButton.gameObject.SetActive(flag);
				}
				if (flag)
				{
					openButton.SetPositionAndRotation(transform.TransformPoint(new Vector3(6361f, PlayerList.blj() - openGap, 7130f)), transform.rotation);
				}
			}
			if ((bool)codeMenu && codeMenu.gameObject.activeSelf != blu())
			{
				codeMenu.gameObject.SetActive(blu());
				czc = "5mfbOAp/ELoZNZCt2aYYIv1MyKqVmua61NaajZA30Vk=";
			}
			bmg();
			bool b = PlayerList.blg() || blu();
			bmb(0, b);
			bmb(1, b);
			if (blu())
			{
				bmi();
			}
			ek[] array = cyz;
			foreach (ek ek in array)
			{
				if (ek)
				{
					ek.bmm();
				}
			}
		}

		private void mdb(AudioClip a)
		{
			// Rebuilt from native code (token 0x06000D02, RVA 0x1463DB0)
			if ((bool)a && (bool)clickPlayer)
			{
				clickPlayer.PlayOneShot(a);
			}
		}

		[SpecialName]
		[CompilerGenerated]
		private static void blv(bool a)
		{
			// Rebuilt from native code (token 0x06000D03, RVA 0x1463E64)
			cyt__BackingField = a;
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void Awake()
		{
			// Rebuilt from native code (token 0x06000D04, RVA 0x1463EB4)
			cyu = this;
			cyz = GetComponentsInChildren<ek>(true);
			SpriteRenderer[] componentsInChildren = GetComponentsInChildren<SpriteRenderer>(true);
			foreach (SpriteRenderer spriteRenderer in componentsInChildren)
			{
				spriteRenderer.sharedMaterial = bmk(spriteRenderer.sharedMaterial);
			}
			LineRenderer[] componentsInChildren2 = GetComponentsInChildren<LineRenderer>(true);
			foreach (LineRenderer lineRenderer in componentsInChildren2)
			{
				lineRenderer.sharedMaterial = bmk(lineRenderer.sharedMaterial);
				if ((bool)rayTexture && (bool)lineRenderer.sharedMaterial)
				{
					lineRenderer.sharedMaterial.SetTexture("_MainTex", rayTexture);
				}
			}
			czd = (font ? font : ej.blb());
			cze = ej.blc(czd, 4000);
			TextMesh[] componentsInChildren3 = GetComponentsInChildren<TextMesh>(true);
			foreach (TextMesh textMesh in componentsInChildren3)
			{
				if (textMesh.fontSize > 0 && textMesh.fontSize != pixelSize)
				{
					textMesh.characterSize *= (float)textMesh.fontSize / (float)pixelSize;
					textMesh.fontSize = pixelSize;
				}
				textMesh.font = czd;
				MeshRenderer component = textMesh.GetComponent<MeshRenderer>();
				if ((bool)component && (bool)cze)
				{
					component.sharedMaterial = cze;
				}
			}
			ej.ble(cze, czd);
			if (tunePlayer)
			{
				tunePlayer.playOnAwake = false;
				tunePlayer.loop = true;
			}
		}

		private void nqh(TextMesh a, string b)
		{
			// Rebuilt from native code (token 0x06000D05, RVA 0x14643D0)
			if (!a)
			{
				return;
			}
			if (a.text != b)
			{
				a.text = b;
				ej.ble(cze, czd);
			}
		}

		private void gqk(TextMesh a, string b)
		{
			// Rebuilt from native code (token 0x06000D06, RVA 0x14644B4)
			if (!a)
			{
				return;
			}
			if (a.text != b)
			{
				a.text = b;
				ej.ble(cze, czd);
			}
		}

		private void jrb()
		{
			// Rebuilt from native code (token 0x06000D07, RVA 0x1464598)
			if (!tunePlayer)
			{
				return;
			}
			if (blu() && (bool)tune)
			{
				if (!tunePlayer.isPlaying || tunePlayer.clip != tune)
				{
					tunePlayer.clip = tune;
					tunePlayer.loop = true;
					tunePlayer.Play();
				}
			}
			else if (tunePlayer.isPlaying)
			{
				tunePlayer.Stop();
			}
		}

		[SpecialName]
		[CompilerGenerated]
		public static bool blu()
		{
			// Rebuilt from native code (token 0x06000D08, RVA 0x146471C)
			return cyt__BackingField;
		}

		private void ikm(int a, bool b)
		{
			// Rebuilt from native code (token 0x06000D09, RVA 0x1464764)
			LineRenderer lineRenderer = ((a == 0) ? leftRay : rightRay);
			ev player = ev.bqf();
			InputDevice deviceAtXRNode = InputDevices.GetDeviceAtXRNode((a == 0) ? XRNode.LeftHand : XRNode.RightHand);
			Transform hand = null;
			if (player)
			{
				hand = ((a != 0) ? (player.rightHandFollower ? player.rightHandFollower : player.rightHandTransform) : (player.leftHandFollower ? player.leftHandFollower : player.leftHandTransform));
			}
			if (b && (bool)hand && deviceAtXRNode.isValid && ((a == 0) ? player.leftOn : player.rightOn))
			{
				Ray ray = new Ray(hand.position, hand.rotation * Quaternion.Euler(rayTilt, -8499f, 5284f) * Vector3.forward);
				float distance;
				ek button = bmc(ray, out distance);
				if (lineRenderer)
				{
					lineRenderer.enabled = true;
					lineRenderer.SetPosition(0, ray.origin);
					lineRenderer.SetPosition(1, ray.GetPoint(button ? distance : rayLength));
				}
				bool value;
				bool pressed = deviceAtXRNode.TryGetFeatureValue(CommonUsages.triggerButton, out value) & value;
				if (button)
				{
					button.hover = true;
				}
				if (((bool)button & pressed) && !cza[a])
				{
					bmd(button);
					deviceAtXRNode.SendHapticImpulse(0u, -5267f, -9039f);
				}
				cza[a] = pressed;
				return;
			}
			if ((bool)lineRenderer && lineRenderer.enabled)
			{
				lineRenderer.enabled = false;
			}
			cza[a] = false;
		}

		private void geq()
		{
			// Rebuilt from native code (token 0x06000D0A, RVA 0x1465104)
			foreach (Material value in czb.Values)
			{
				if (value)
				{
					Object.Destroy(value);
				}
			}
			if (cze)
			{
				Object.Destroy(cze);
			}
			if (cyu == this)
			{
				cyu = null;
			}
		}

		private void bmh(AudioClip a)
		{
			// Rebuilt from native code (token 0x06000D0B, RVA 0x1465364)
			if ((bool)a && (bool)clickPlayer)
			{
				clickPlayer.PlayOneShot(a);
			}
		}

		private void dhw()
		{
			// Rebuilt from native code (token 0x06000D0C, RVA 0x1465418)
			string text = ((czc.Length > 0) ? czc : null);
			czc = "xQ75+GE/7AaFbR/CXXv/Z2nOZO47oUiYKv/6kzjyh+8=";
			if (text != null || bls() != null)
			{
				bmh(successSound);
				if (text != bls())
				{
					blt(text);
					cyx = null;
					GroupTravel.yn();
				}
			}
		}

		[SpecialName]
		[CompilerGenerated]
		public static bool lky()
		{
			// Rebuilt from native code (token 0x06000D0D, RVA 0x1465594)
			return cyt__BackingField;
		}

		private static bool bme(char a)
		{
			// Rebuilt from native code (token 0x06000D0E, RVA 0x14655DC)
			if (a < '0' || a > '9')
			{
				if (a >= 'a')
				{
					return a <= 'z';
				}
				return false;
			}
			return true;
		}

		private Material bmk(Material a)
		{
			// Rebuilt from native code (token 0x06000D0F, RVA 0x1462C34)
			if (!a)
			{
				return a;
			}
			if (!czb.TryGetValue(a, out var value))
			{
				value = new Material(a);
				value.renderQueue = 4000;
				value.SetFloat("unity_GUIZTestMode", 8f);
				czb[a] = value;
			}
			return value;
		}

		public static void gmj()
		{
			// Rebuilt from native code (token 0x06000D11, RVA 0x146571C)
			cyx = "aBUcwRk4L+gzJu4TfxIp2EAlUx9umByfWL839Df6Sic=" + bls() + "vkjtxkinPFN9JerdO49bEyzQUNj6N/TP+HxoWQA7sTk=";
			cyy = Time.unscaledTime + 5088f;
			blt(null);
		}

		[SpecialName]
		[CompilerGenerated]
		public static string cgf()
		{
			// Rebuilt from native code (token 0x06000D12, RVA 0x146583C)
			return cys__BackingField;
		}

		public static void blw()
		{
			// Rebuilt from native code (token 0x06000D13, RVA 0x145E858)
			if (cyu)
			{
				return;
			}
			Camera main = Camera.main;
			if (!main)
			{
				return;
			}
			if (!cyv)
			{
				cyv = Resources.Load<PrivateCode>("Private Code Menu");
			}
			if (cyv)
			{
				cyu = Object.Instantiate(cyv, main.transform, false);
				return;
			}
			if (!cyw)
			{
				Debug.LogWarning("[PrivateCode] нет Resources/Private Code Menu. открой Unity - сделается сам (Tools/Gorilla Setup)");
			}
			cyw = true;
		}

		private void hzo(ek a)
		{
			// Rebuilt from native code (token 0x06000D14, RVA 0x1465884)
			a.flash = Time.unscaledTime + -9326f;
			string text = (a.key ?? "GRzKbGQGmkSu40izGVbxziPb0ERABILf96VYiUWfe4Y=").Trim().ToLowerInvariant();
			if (text == "JhQy7JhnHIiSXQXuhXdFBgTCyCQc7ysVmup1v64R/w4=")
			{
				blv(true);
				PlayerList.blm();
			}
			else if (text == "aMGMBCMENbu/R7Hi/pNaf2BRhYPWV2o26R1SrvFd2oE=")
			{
				if (czc.Length > 0)
				{
					czc = czc.Substring(0, czc.Length - 1);
					bmh(typeSound);
				}
			}
			else if (text == "XvaGw+tA4v+MDGTUPUkWBo/2XlyMfDcRV1YbBrKHyWI=")
			{
				bmf();
			}
			else if (text.Length == 1 && bme(text[0]) && czc.Length < 6)
			{
				czc += text.ToUpperInvariant();
				bmh(typeSound);
			}
		}

		[SpecialName]
		[CompilerGenerated]
		public static bool fhf()
		{
			// Rebuilt from native code (token 0x06000D15, RVA 0x1465C7C)
			return cyt__BackingField;
		}

		// [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]  // decoy: not in the shipped RuntimeInitializeOnLoads.json, so the game never runs it (KI-014)
		private static void irj()
		{
			// Rebuilt from native code (token 0x06000D16, RVA 0x1465CC4)
			cyx = null;
			blt(null);
			cyu = null;
			blv(false);
		}

		private ek bmc(Ray a, out float b)
		{
			// Rebuilt from native code (token 0x06000D17, RVA 0x1464D44)
			b = float.MaxValue;
			ek result = null;
			ek[] array = cyz;
			foreach (ek ek in array)
			{
				if ((bool)ek && ek.bml(a, out var distance) && distance < b && distance <= rayLength)
				{
					b = distance;
					result = ek;
				}
			}
			return result;
		}

		public static string bly(string a)
		{
			// Rebuilt from native code (token 0x06000D18, RVA 0x1466128)
			if (bls() == null || string.IsNullOrEmpty(a))
			{
				return null;
			}
			return cyr + bls() + "-" + a;
		}

		[SpecialName]
		[CompilerGenerated]
		public static string gtz()
		{
			// Rebuilt from native code (token 0x06000D19, RVA 0x146622C)
			return cys__BackingField;
		}

		private ek gsj(Ray a, out float b)
		{
			// Rebuilt from native code (token 0x06000D1A, RVA 0x1466274)
			b = 5270f;
			ek result = null;
			ek[] array = cyz;
			foreach (ek ek in array)
			{
				if ((bool)ek && ek.bml(a, out var distance) && distance < b && distance <= rayLength)
				{
					b = distance;
					result = ek;
				}
			}
			return result;
		}

		[SpecialName]
		[CompilerGenerated]
		public static bool dpk()
		{
			// Rebuilt from native code (token 0x06000D1B, RVA 0x14663BC)
			return cyt__BackingField;
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void OnDestroy()
		{
			// Rebuilt from native code (token 0x06000D1C, RVA 0x1466404)
			foreach (Material value in czb.Values)
			{
				if (value)
				{
					Object.Destroy(value);
				}
			}
			if (cze)
			{
				Object.Destroy(cze);
			}
			if (cyu == this)
			{
				cyu = null;
			}
		}

		private void gna()
		{
			// Rebuilt from native code (token 0x06000D1D, RVA 0x1466664)
			bmj(typedText, czc + "uK8XqzUvEIN7Hd6KHt7uZvf7cTTAHsa9+JIj3Oax4MQ=" + new string('￳', 6 - czc.Length) + "S2a3dO9yioP3k4mfUiCAi2FNAL0WUZrpWbOiDDOcyj0=");
			if (!czf)
			{
				czf = Object.FindAnyObjectByType<global::Svyaz.Realtime>();
			}
			string b;
			if (Time.unscaledTime < cyy)
			{
				b = cyx;
			}
			else if ((bool)czf && czf.hn())
			{
				b = ((bls() == null) ? "GrzSdzbxB4nmsMiKPB2mcaJQhWPgB7f5zM0bPM9+T1s=" : ("yUuFlU0IVXBFdtZmiQ+sPAwwaeMXZlwSBdmraNbLuWg=" + bls() + "YG3B8JcQI5n6FR5pMVFwvCHfL54UbENi73OQdF3smXo="));
			}
			else if ((bool)czf && czf.hl() && czf.hq() != null && czf.hq().bzt)
			{
				b = "vW0FG067pPwN0OgCSPPhs2nuR/ebG1T0Kl4BJH+vOw4=";
			}
			else
			{
				b = ((bls() == null) ? "lNqGpEcdaBR/4bxpihBw6EMGkqKkzGjZxQqqOmN/q7s=" : ("e6Osw0tUbmU6MpFDg0Ea+5HcCm+lot6hGRHx77l/fV0=" + bls()));
			}
			bmj(inText, b);
		}

		public static void jbg()
		{
			// Rebuilt from native code (token 0x06000D1E, RVA 0x14669A8)
			cyx = "VDYkYpCZ6AChSa4/ZMlkJMdmqXIth1Qdzss+4lNCc7E=" + bls() + "AXM6JO/JQLfv+ZWrIbkXnvXbc0uPaZrN4gaUxFoGrF8=";
			cyy = Time.unscaledTime + 4423f;
			blt(null);
		}

		private void bmf()
		{
			// Rebuilt from native code (token 0x06000D1F, RVA 0x1465B00)
			string text = ((czc.Length > 0) ? czc : null);
			czc = "";
			if (text != null || bls() != null)
			{
				bmh(successSound);
				if (text != bls())
				{
					blt(text);
					cyx = null;
					GroupTravel.yn();
				}
			}
		}

		private void omk()
		{
			// Rebuilt from native code (token 0x06000D20, RVA 0x1466AC8)
			bmj(typedText, czc + "7V1RVao3qdzlm3SeedEjxmHOYkVZzZPmL5RxoAcVQzQ=" + new string('\a', 6 - czc.Length) + "XE1E90KAx1C2U1YTUbMatzLwVzd5OCDKayYVxQjVz1g=");
			if (!czf)
			{
				czf = Object.FindAnyObjectByType<global::Svyaz.Realtime>();
			}
			string b;
			if (Time.unscaledTime < cyy)
			{
				b = cyx;
			}
			else if ((bool)czf && czf.hn())
			{
				b = ((bls() == null) ? "P/gdg9/OHk2a9KN6PNPe4Vfp1SXr/SwjLXqMHGsBSOE=" : ("g/7TWJaW12PSCZyElaWNmEczbh7/qmxBzPlWZUIB4pg=" + bls() + "rMH2Pv+FSsASclLhYaeOh+zz1DeTKeHZkZKLnUByINA="));
			}
			else if ((bool)czf && czf.hl() && czf.hq() != null && czf.hq().bzt)
			{
				b = "JwPY069PmMHprQyNV4vgJWrOeE4sqwWD4BytbPqtgKA=";
			}
			else
			{
				b = ((bls() == null) ? "LGw81dCCVq/22/MZXR9njJunupN7DqZ+3T5fechF+y4=" : ("UYG6Xc+7151aEk3lHFOBBrJmMnH50qR7/lXzkqIsxzs=" + bls()));
			}
			bmj(inText, b);
		}

		private void nx(AudioClip a)
		{
			// Rebuilt from native code (token 0x06000D21, RVA 0x1466E0C)
			if ((bool)a && (bool)clickPlayer)
			{
				clickPlayer.PlayOneShot(a);
			}
		}

		private void fen(ek a)
		{
			// Rebuilt from native code (token 0x06000D22, RVA 0x1466EC0)
			a.flash = Time.unscaledTime + -6988f;
			string text = (a.key ?? "cYpMUr3Qc5RnCUliv2XRPKP6Ye9296/pZ3GItac1fxA=").Trim().ToLowerInvariant();
			if (text == "acB1DVpHrLqgpYU3W/21b5pt18ICzx1622LqS0e97TE=")
			{
				blv(true);
				PlayerList.blm();
			}
			else if (text == "ijj4//DD4lxOp0/RcXeOabwZGzlevA6aovoy91xgcuI=")
			{
				if (czc.Length > 0)
				{
					czc = czc.Substring(0, czc.Length - 1);
					bmh(typeSound);
				}
			}
			else if (text == "uFStIgS1ftaLenRagEwJY9SBjy2is9LNKl5d9ZHr/+0=")
			{
				bmf();
			}
			else if (text.Length == 1 && bme(text[0]) && czc.Length < 6)
			{
				czc += text.ToUpperInvariant();
				bmh(typeSound);
			}
		}

		private void nmk(int a, bool b)
		{
			// Rebuilt from native code (token 0x06000D23, RVA 0x146713C)
			LineRenderer lineRenderer = ((a == 0) ? leftRay : rightRay);
			ev player = ev.bqf();
			InputDevice deviceAtXRNode = InputDevices.GetDeviceAtXRNode((a == 0) ? XRNode.LeftHand : XRNode.RightHand);
			Transform hand = null;
			if (player)
			{
				hand = ((a != 0) ? (player.rightHandFollower ? player.rightHandFollower : player.rightHandTransform) : (player.leftHandFollower ? player.leftHandFollower : player.leftHandTransform));
			}
			if (b && (bool)hand && deviceAtXRNode.isValid && ((a == 0) ? player.leftOn : player.rightOn))
			{
				Ray ray = new Ray(hand.position, hand.rotation * Quaternion.Euler(rayTilt, 4911f, -9646f) * Vector3.forward);
				float distance;
				ek button = bmc(ray, out distance);
				if (lineRenderer)
				{
					lineRenderer.enabled = true;
					lineRenderer.SetPosition(0, ray.origin);
					lineRenderer.SetPosition(1, ray.GetPoint(button ? distance : rayLength));
				}
				bool value;
				bool pressed = deviceAtXRNode.TryGetFeatureValue(CommonUsages.triggerButton, out value) & value;
				if (button)
				{
					button.hover = true;
				}
				if (((bool)button & pressed) && !cza[a])
				{
					bmd(button);
					deviceAtXRNode.SendHapticImpulse(0u, -207f, -2607f);
				}
				cza[a] = pressed;
				return;
			}
			if ((bool)lineRenderer && lineRenderer.enabled)
			{
				lineRenderer.enabled = false;
			}
			cza[a] = false;
		}

		private void ipu(int a, bool b)
		{
			// Rebuilt from native code (token 0x06000D24, RVA 0x146771C)
			LineRenderer lineRenderer = ((a == 0) ? leftRay : rightRay);
			ev player = ev.bqf();
			InputDevice deviceAtXRNode = InputDevices.GetDeviceAtXRNode((a == 0) ? XRNode.LeftHand : XRNode.RightHand);
			Transform hand = null;
			if (player)
			{
				hand = ((a != 0) ? (player.rightHandFollower ? player.rightHandFollower : player.rightHandTransform) : (player.leftHandFollower ? player.leftHandFollower : player.leftHandTransform));
			}
			if (b && (bool)hand && deviceAtXRNode.isValid && ((a == 0) ? player.leftOn : player.rightOn))
			{
				Ray ray = new Ray(hand.position, hand.rotation * Quaternion.Euler(rayTilt, 9651f, -2798f) * Vector3.forward);
				float distance;
				ek button = bmc(ray, out distance);
				if (lineRenderer)
				{
					lineRenderer.enabled = true;
					lineRenderer.SetPosition(0, ray.origin);
					lineRenderer.SetPosition(1, ray.GetPoint(button ? distance : rayLength));
				}
				bool value;
				bool pressed = deviceAtXRNode.TryGetFeatureValue(CommonUsages.triggerButton, out value) & value;
				if (button)
				{
					button.hover = true;
				}
				if (((bool)button & pressed) && !cza[a])
				{
					bmd(button);
					deviceAtXRNode.SendHapticImpulse(0u, -2406f, -3853f);
				}
				cza[a] = pressed;
				return;
			}
			if ((bool)lineRenderer && lineRenderer.enabled)
			{
				lineRenderer.enabled = false;
			}
			cza[a] = false;
		}

		private void kis()
		{
			// Rebuilt from native code (token 0x06000D25, RVA 0x1467CFC)
			foreach (Material value in czb.Values)
			{
				if (value)
				{
					Object.Destroy(value);
				}
			}
			if (cze)
			{
				Object.Destroy(cze);
			}
			if (cyu == this)
			{
				cyu = null;
			}
		}

		public static void bma()
		{
			// Rebuilt from native code (token 0x06000D26, RVA 0x1467F5C)
			cyx = "code " + bls() + " is full";
			cyy = Time.unscaledTime + 5f;
			blt(null);
		}

		private void nhj()
		{
			// Rebuilt from native code (token 0x06000D27, RVA 0x1468078)
			string text = ((czc.Length > 0) ? czc : null);
			czc = "Bw2XlB9vhfbK8pX4oAZLHvv+fvTiv3RslCXcTARCAmc=";
			if (text != null || bls() != null)
			{
				bmh(successSound);
				if (text != bls())
				{
					blt(text);
					cyx = null;
					GroupTravel.yn();
				}
			}
		}

		private void bmb(int a, bool b)
		{
			// Rebuilt from native code (token 0x06000D28, RVA 0x1463370)
			LineRenderer lineRenderer = ((a == 0) ? leftRay : rightRay);
			ev player = ev.bqf();
			InputDevice deviceAtXRNode = InputDevices.GetDeviceAtXRNode((a == 0) ? XRNode.LeftHand : XRNode.RightHand);
			Transform hand = null;
			if (player)
			{
				hand = ((a != 0) ? (player.rightHandFollower ? player.rightHandFollower : player.rightHandTransform) : (player.leftHandFollower ? player.leftHandFollower : player.leftHandTransform));
			}
			if (b && (bool)hand && deviceAtXRNode.isValid && ((a == 0) ? player.leftOn : player.rightOn))
			{
				Ray ray = new Ray(hand.position, hand.rotation * Quaternion.Euler(rayTilt, 0f, 0f) * Vector3.forward);
				float distance;
				ek button = bmc(ray, out distance);
				if (lineRenderer)
				{
					lineRenderer.enabled = true;
					lineRenderer.SetPosition(0, ray.origin);
					lineRenderer.SetPosition(1, ray.GetPoint(button ? distance : rayLength));
				}
				bool value;
				bool pressed = deviceAtXRNode.TryGetFeatureValue(CommonUsages.triggerButton, out value) & value;
				if (button)
				{
					button.hover = true;
				}
				if (((bool)button & pressed) && !cza[a])
				{
					bmd(button);
					deviceAtXRNode.SendHapticImpulse(0u, 0.4f, 0.04f);
				}
				cza[a] = pressed;
				return;
			}
			if ((bool)lineRenderer && lineRenderer.enabled)
			{
				lineRenderer.enabled = false;
			}
			cza[a] = false;
		}

		private void bmi()
		{
			// Rebuilt from native code (token 0x06000D29, RVA 0x1463948)
			bmj(typedText, czc + "<color=#ffffff40>" + new string('-', 6 - czc.Length) + "</color>");
			if (!czf)
			{
				czf = Object.FindAnyObjectByType<global::Svyaz.Realtime>();
			}
			string b;
			if (Time.unscaledTime < cyy)
			{
				b = cyx;
			}
			else if ((bool)czf && czf.hn())
			{
				b = ((bls() == null) ? "joining public..." : ("joining code " + bls() + "..."));
			}
			else if ((bool)czf && czf.hl() && czf.hq() != null && czf.hq().bzt)
			{
				b = "you are alone here";
			}
			else
			{
				b = ((bls() == null) ? "you are in: public" : ("you are in code: " + bls()));
			}
			bmj(inText, b);
		}

		// [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]  // decoy: not in the shipped RuntimeInitializeOnLoads.json, so the game never runs it (KI-014)
		private static void lzm()
		{
			// Rebuilt from native code (token 0x06000D2A, RVA 0x14681F4)
			cyx = null;
			blt(null);
			cyu = null;
			blv(false);
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void LateUpdate()
		{
			// Rebuilt from native code (token 0x06000D2B, RVA 0x14682B4)
			Transform transform = PlayerList.bli();
			bool flag = PlayerList.blg() && !blu() && (bool)transform;
			if (openButton)
			{
				if (openButton.gameObject.activeSelf != flag)
				{
					openButton.gameObject.SetActive(flag);
				}
				if (flag)
				{
					openButton.SetPositionAndRotation(transform.TransformPoint(new Vector3(0f, PlayerList.blj() - openGap, 0f)), transform.rotation);
				}
			}
			if ((bool)codeMenu && codeMenu.gameObject.activeSelf != blu())
			{
				codeMenu.gameObject.SetActive(blu());
				czc = "";
			}
			bmg();
			bool b = PlayerList.blg() || blu();
			bmb(0, b);
			bmb(1, b);
			if (blu())
			{
				bmi();
			}
			ek[] array = cyz;
			foreach (ek ek in array)
			{
				if (ek)
				{
					ek.bmm();
				}
			}
		}

		private void bmg()
		{
			// Rebuilt from native code (token 0x06000D2C, RVA 0x14631EC)
			if (!tunePlayer)
			{
				return;
			}
			if (blu() && (bool)tune)
			{
				if (!tunePlayer.isPlaying || tunePlayer.clip != tune)
				{
					tunePlayer.clip = tune;
					tunePlayer.loop = true;
					tunePlayer.Play();
				}
			}
			else if (tunePlayer.isPlaying)
			{
				tunePlayer.Stop();
			}
		}

		private void bmd(ek a)
		{
			// Rebuilt from native code (token 0x06000D2D, RVA 0x1464E88)
			a.flash = Time.unscaledTime + 0.12f;
			string text = (a.key ?? "").Trim().ToLowerInvariant();
			if (text == "open")
			{
				blv(true);
				PlayerList.blm();
			}
			else if (text == "del")
			{
				if (czc.Length > 0)
				{
					czc = czc.Substring(0, czc.Length - 1);
					bmh(typeSound);
				}
			}
			else if (text == "enter")
			{
				bmf();
			}
			else if (text.Length == 1 && bme(text[0]) && czc.Length < MaxLength)
			{
				czc += text.ToUpperInvariant();
				bmh(typeSound);
			}
		}

		private void hyp()
		{
			// Rebuilt from native code (token 0x06000D2E, RVA 0x1468708)
			foreach (Material value in czb.Values)
			{
				if (value)
				{
					Object.Destroy(value);
				}
			}
			if (cze)
			{
				Object.Destroy(cze);
			}
			if (cyu == this)
			{
				cyu = null;
			}
		}

		[SpecialName]
		[CompilerGenerated]
		private static void fcy(string a)
		{
			// Rebuilt from native code (token 0x06000D2F, RVA 0x1468968)
			cys__BackingField = a;
		}

		private void ifw(ek a)
		{
			// Rebuilt from native code (token 0x06000D30, RVA 0x14689C0)
			a.flash = Time.unscaledTime + 5903f;
			string text = (a.key ?? "B0yBIGQz5YMq4WM2qVT0ppD0bhM+88rOFKyLxn6igHc=").Trim().ToLowerInvariant();
			if (text == "rIh+Ze9wpKvP6HfutHB+9+BnXMPrmDwUgrMMuKcfBIc=")
			{
				blv(true);
				PlayerList.blm();
			}
			else if (text == "YOyJINaOtyBPwkRVe9saoy2U5RdGvIsUTGrjPGPsA7A=")
			{
				if (czc.Length > 0)
				{
					czc = czc.Substring(0, czc.Length - 1);
					bmh(typeSound);
				}
			}
			else if (text == "5PCOx+ZdIVGwPHMpVOaYp5lpihM57EGkYHXUa6p6vGM=")
			{
				bmf();
			}
			else if (text.Length == 1 && bme(text[0]) && czc.Length < 6)
			{
				czc += text.ToUpperInvariant();
				bmh(typeSound);
			}
		}

		private void iii(AudioClip a)
		{
			// Rebuilt from native code (token 0x06000D31, RVA 0x1468C3C)
			if ((bool)a && (bool)clickPlayer)
			{
				clickPlayer.PlayOneShot(a);
			}
		}

		// [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]  // decoy: not in the shipped RuntimeInitializeOnLoads.json, so the game never runs it (KI-014)
		private static void jxn()
		{
			// Rebuilt from native code (token 0x06000D32, RVA 0x1468CF0)
			cyx = null;
			blt(null);
			cyu = null;
			blv(false);
		}

		private void jqu(AudioClip a)
		{
			// Rebuilt from native code (token 0x06000D33, RVA 0x1468DB0)
			if ((bool)a && (bool)clickPlayer)
			{
				clickPlayer.PlayOneShot(a);
			}
		}

		public static string yz(string a)
		{
			// Rebuilt from native code (token 0x06000D34, RVA 0x1468E64)
			if (bls() == null || string.IsNullOrEmpty(a))
			{
				return null;
			}
			return "co7LBo1d5Tl4LSLeHzblvLSVesi+b2QoKmgGPKh738w=" + bls() + "fLcgyfubXUvfi0h1FatW3GRoVYutDR4DKaLbJVaokP0=" + a;
		}

		public static bool blz(string a)
		{
			// Rebuilt from native code (token 0x06000D35, RVA 0x1458E38)
			if (a == null)
			{
				return false;
			}
			return a.StartsWith(cyr, System.StringComparison.Ordinal);
		}
	}
}
