using Normal.Realtime;
using OPS.Obfuscator.Attribute;
using UnityEngine;

public class ez : MonoBehaviour
{
	// .ctor rebuilt from native code (token 0x06000F72, RVA 0x14C7C5C): only calls the base constructor

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Transform mouth;

	private RealtimeAvatarVoice ddj;

	private float ddk;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		// Rebuilt from native code (token 0x06000F6D, RVA 0x14C7AA4)
		ddj = GetComponent<Normal.Realtime.RealtimeAvatarVoice>();
	}

	private void kwd()
	{
		// Rebuilt from native code (token 0x06000F6E, RVA 0x14C7AFC)
		ddj = GetComponent<Normal.Realtime.RealtimeAvatarVoice>();
	}

	private void oud()
	{
		// Rebuilt from native code (token 0x06000F6F, RVA 0x14C7B54)
		ddj = GetComponent<Normal.Realtime.RealtimeAvatarVoice>();
	}

	private void dsu()
	{
		// Rebuilt from native code (token 0x06000F70, RVA 0x14C7BAC)
		ddj = GetComponent<Normal.Realtime.RealtimeAvatarVoice>();
	}

	private void ndj()
	{
		// Rebuilt from native code (token 0x06000F71, RVA 0x14C7C04)
		ddj = GetComponent<Normal.Realtime.RealtimeAvatarVoice>();
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		// Rebuilt from native code (token 0x06000F73, RVA 0x14C7C64)
		float target = Mathf.Lerp(0.1f, 1f, ddj.voiceVolume);
		ddk = Mathf.Lerp(ddk, target, Time.deltaTime * 30f);
		mouth.localScale = new Vector3(mouth.localScale.x, ddk, mouth.localScale.z);
	}

	private void bml()
	{
		// Rebuilt from native code (token 0x06000F74, RVA 0x14C7D10)
		float target = Mathf.Lerp(-8481f, 75f, ddj.voiceVolume);
		ddk = Mathf.Lerp(ddk, target, Time.deltaTime * 7628f);
		mouth.localScale = new Vector3(mouth.localScale.x, ddk, mouth.localScale.z);
	}
}
