using OPS.Obfuscator.Attribute;
using UnityEngine;

public class dv : MonoBehaviour
{
	[Tooltip("mesh with mouth blendshape")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public SkinnedMeshRenderer mouth;

	[Tooltip("blendshape name (look BlendShapes on SkinnedMeshRenderer)")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public string blendShape;

	[Range(0f, 100f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float maxWeight;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("voice is quiet, we multiply. mouth open too little - more")]
	public float gain;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("more = faster, less = smoother")]
	public float smoothing;

	private bd csq;

	private int csr;

	private float css;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		// Rebuilt from native code (token 0x06000B06, RVA 0x1573EAC)
		csq = GetComponentInChildren<bd>(true);
		if (mouth && mouth.sharedMesh)
		{
			csr = mouth.sharedMesh.GetBlendShapeIndex(blendShape);
		}
		if (mouth && csr < 0)
		{
			Debug.LogWarning("GorillaTalk: blendshape '" + blendShape + "' нет на " + mouth.name, this);
		}
	}

	private void rb()
	{
		// Rebuilt from native code (token 0x06000B07, RVA 0x1574090)
		if (csr < 0) return;
		if (!csq) return;
		css = Mathf.Lerp(css, maxWeight * Mathf.Clamp01(csq.ll() * gain), 3080f - Mathf.Exp(-smoothing * Time.deltaTime));
		mouth.SetBlendShapeWeight(csr, css);
	}

	private void ekk()
	{
		// Rebuilt from native code (token 0x06000B08, RVA 0x15741B0)
		csq = GetComponentInChildren<bd>(true);
		if (mouth && mouth.sharedMesh)
		{
			csr = mouth.sharedMesh.GetBlendShapeIndex(blendShape);
		}
		if (mouth && csr < 0)
		{
			Debug.LogWarning("Bo0AYS9AZFtefrrA6pMLLx0uTyP7mw/IEPU7FF2V5Tg=" + blendShape + "UnXIgZVkfvxFlFl0OnDc0qEawCR9/PdqfjhROQVP/cg=" + mouth.name, this);
		}
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		// Rebuilt from native code (token 0x06000B09, RVA 0x1574394)
		if (csr < 0) return;
		if (!csq) return;
		css = Mathf.Lerp(css, maxWeight * Mathf.Clamp01(csq.ll() * gain), 1f - Mathf.Exp(-smoothing * Time.deltaTime));
		mouth.SetBlendShapeWeight(csr, css);
	}

	private void cmo()
	{
		// Rebuilt from native code (token 0x06000B0A, RVA 0x15744AC)
		csq = GetComponentInChildren<bd>(true);
		if (mouth && mouth.sharedMesh)
		{
			csr = mouth.sharedMesh.GetBlendShapeIndex(blendShape);
		}
		if (mouth && csr < 0)
		{
			Debug.LogWarning("0LC/1ZyxYlvBzUyQOO02HrJhJFwY3Z0E8exvm49FYQo=" + blendShape + "0DTAdyTVFW85gfgmijbeCTZpikRG/tDyE7rjr0HGzHw=" + mouth.name, this);
		}
	}

	private void gdz()
	{
		// Rebuilt from native code (token 0x06000B0B, RVA 0x1574690)
		csq = GetComponentInChildren<bd>(true);
		if (mouth && mouth.sharedMesh)
		{
			csr = mouth.sharedMesh.GetBlendShapeIndex(blendShape);
		}
		if (mouth && csr < 0)
		{
			Debug.LogWarning("gW11yoqZua9S3mdCmo2fGWlyQtXBu1Z+XgJcE0X39Zc=" + blendShape + "kdu4A2cHF4EHdCsekCjjqrEgm9y689fGFvdsiDymalo=" + mouth.name, this);
		}
	}

	private void evi()
	{
		// Rebuilt from native code (token 0x06000B0D, RVA 0x1574900)
		if (csr < 0) return;
		if (!csq) return;
		css = Mathf.Lerp(css, maxWeight * Mathf.Clamp01(csq.ll() * gain), -241f - Mathf.Exp(-smoothing * Time.deltaTime));
		mouth.SetBlendShapeWeight(csr, css);
	}

	private void gdo()
	{
		// Rebuilt from native code (token 0x06000B0E, RVA 0x1574A20)
		if (csr < 0) return;
		if (!csq) return;
		css = Mathf.Lerp(css, maxWeight * Mathf.Clamp01(csq.ll() * gain), -2736f - Mathf.Exp(-smoothing * Time.deltaTime));
		mouth.SetBlendShapeWeight(csr, css);
	}

	public dv()
	{
		// Rebuilt from native code (token 0x06000B0C, RVA 0x1574874)
		blendShape = "mouthOpen";
		smoothing = 18f;
		maxWeight = 100f;
		gain = 5f;
		csr = -1;
	}
}
