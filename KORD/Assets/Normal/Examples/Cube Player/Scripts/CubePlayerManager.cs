using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace Normal.Realtime.Examples
{
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	public class CubePlayerManager : MonoBehaviour
	{
		// .ctor rebuilt from native code (token 0x6000F1D, RVA 0x14C32A8): only calls the base constructor
		[SerializeField]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		private GameObject _prefab;

		private Realtime dcz;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void Awake()
		{
			// Rebuilt from native code (token 0x6000F1B, RVA 0x14C2FF8)
			dcz = GetComponent<Realtime>();
			dcz.didConnectToRoom += brb;
		}

		private void hxs(Realtime a)
		{
			// Rebuilt from native code (token 0x6000F1C, RVA 0x14C30BC)
			Realtime.InstantiateOptions options = new Realtime.InstantiateOptions
			{
				ownedByClient = true,
				preventOwnershipTakeover = true,
				useInstance = a
			};
			Realtime.Instantiate(_prefab.name, Vector3.up, Quaternion.identity, options);
		}

		private void brb(Realtime a)
		{
			// Rebuilt from native code (token 0x6000F1E, RVA 0x14C32B0)
			Realtime.InstantiateOptions options = new Realtime.InstantiateOptions
			{
				ownedByClient = true,
				preventOwnershipTakeover = true,
				useInstance = a
			};
			Realtime.Instantiate(_prefab.name, Vector3.up, Quaternion.identity, options);
		}

		private void cds(Realtime a)
		{
			// Rebuilt from native code (token 0x6000F1F, RVA 0x14C349C)
			Realtime.InstantiateOptions options = new Realtime.InstantiateOptions
			{
				ownedByClient = true,
				preventOwnershipTakeover = true,
				useInstance = a
			};
			Realtime.Instantiate(_prefab.name, Vector3.up, Quaternion.identity, options);
		}

		private void onl()
		{
			// Rebuilt from native code (token 0x6000F20, RVA 0x14C3688)
			dcz = GetComponent<Realtime>();
			dcz.didConnectToRoom += brb;
		}

		private void hmk()
		{
			// Rebuilt from native code (token 0x6000F21, RVA 0x14C374C)
			dcz = GetComponent<Realtime>();
			dcz.didConnectToRoom += brb;
		}
	}
}
