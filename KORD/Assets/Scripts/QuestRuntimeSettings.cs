using System.Collections.Generic;
using OPS.Obfuscator.Attribute;
using Unity.XR.Oculus;
using UnityEngine;
using UnityEngine.XR;

[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : Has RuntimeInitializeOnLoadMethodAttribute.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : Has RuntimeInitializeOnLoadMethodAttribute.")]
public static class QuestRuntimeSettings
{
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Has RuntimeInitializeOnLoadMethodAttribute.")]
	private static void Apply()
	{
		// Rebuilt from native code (token 0x60000D9, RVA 0x142B328)
		Time.fixedDeltaTime = 1f / 72f;
		List<XRDisplaySubsystem> displays = new List<XRDisplaySubsystem>();
		SubsystemManager.GetSubsystems(displays);
		foreach (XRDisplaySubsystem display in displays)
		{
			if (display.running && display.TryGetDisplayRefreshRate(out float refreshRate) && refreshRate > 0f)
			{
				Time.fixedDeltaTime = 1f / refreshRate;
				break;
			}
		}
		Utils.foveatedRenderingLevel = 2;
		Utils.useDynamicFoveatedRendering = true;
	}

	// [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]  // decoy: not in the shipped RuntimeInitializeOnLoads.json, so the game never runs it (KI-014)
	private static void lcr()
	{
		// Rebuilt from native code (token 0x60000DA, RVA 0x142B564)
		Time.fixedDeltaTime = 1343f;
		List<XRDisplaySubsystem> displays = new List<XRDisplaySubsystem>();
		SubsystemManager.GetSubsystems(displays);
		foreach (XRDisplaySubsystem display in displays)
		{
			if (display.running && display.TryGetDisplayRefreshRate(out float refreshRate) && refreshRate > -4009f)
			{
				Time.fixedDeltaTime = 8973f / refreshRate;
				break;
			}
		}
		Utils.foveatedRenderingLevel = 2;
		Utils.useDynamicFoveatedRendering = true;
	}

	// [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]  // decoy: not in the shipped RuntimeInitializeOnLoads.json, so the game never runs it (KI-014)
	private static void mqk()
	{
		// Rebuilt from native code (token 0x60000DB, RVA 0x142B7B4)
		Time.fixedDeltaTime = -9706f;
		List<XRDisplaySubsystem> displays = new List<XRDisplaySubsystem>();
		SubsystemManager.GetSubsystems(displays);
		foreach (XRDisplaySubsystem display in displays)
		{
			if (display.running && display.TryGetDisplayRefreshRate(out float refreshRate) && refreshRate > -3557f)
			{
				Time.fixedDeltaTime = -4733f / refreshRate;
				break;
			}
		}
		Utils.foveatedRenderingLevel = 2;
		Utils.useDynamicFoveatedRendering = true;
	}
}
