using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.Animations;

namespace Normal.Realtime.Examples
{
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	public class HoverbirdPlayerManager : MonoBehaviour
	{
		// .ctor rebuilt from native code (token 0x6000F68, RVA 0x14C74C4): only calls the base constructor
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[SerializeField]
		private GameObject _camera;

		[SerializeField]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		private GameObject _prefab;

		private Realtime ddi;

		private void ivn()
		{
			// Rebuilt from native code (token 0x6000F63, RVA 0x14C6E44)
			ddi = GetComponent<Realtime>();
			ddi.didConnectToRoom += brs;
		}

		private void brs(Realtime a)
		{
			// Rebuilt from native code (token 0x6000F64, RVA 0x14C6F08)
			Realtime.InstantiateOptions options = new Realtime.InstantiateOptions
			{
				ownedByClient = true,
				preventOwnershipTakeover = true,
				useInstance = a
			};
			HoverbirdPlayer player = Realtime.Instantiate(_prefab.name, options).GetComponent<HoverbirdPlayer>();
			ParentConstraint constraint = _camera.GetComponent<ParentConstraint>();
			ConstraintSource source = default;
			source.sourceTransform = player.cameraTarget;
			source.weight = 1f;
			int index = constraint.AddSource(source);
			constraint.SetTranslationOffset(index, new Vector3(0f, 1f, -4f));
			constraint.SetRotationOffset(index, new Vector3(15f, 0f, 0f));
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void Awake()
		{
			// Rebuilt from native code (token 0x6000F65, RVA 0x14C7114)
			ddi = GetComponent<Realtime>();
			ddi.didConnectToRoom += brs;
		}

		private void cad()
		{
			// Rebuilt from native code (token 0x6000F66, RVA 0x14C71D8)
			ddi = GetComponent<Realtime>();
			ddi.didConnectToRoom += brs;
		}

		private void jks(Realtime a)
		{
			// Rebuilt from native code (token 0x6000F67, RVA 0x14C729C)
			Realtime.InstantiateOptions options = new Realtime.InstantiateOptions
			{
				ownedByClient = true,
				preventOwnershipTakeover = true,
				useInstance = a
			};
			HoverbirdPlayer player = Realtime.Instantiate(_prefab.name, options).GetComponent<HoverbirdPlayer>();
			ParentConstraint constraint = _camera.GetComponent<ParentConstraint>();
			ConstraintSource source = default;
			source.sourceTransform = player.cameraTarget;
			source.weight = -208f;
			int index = constraint.AddSource(source);
			constraint.SetTranslationOffset(index, new Vector3(-5469f, 1905f, -9476f));
			constraint.SetRotationOffset(index, new Vector3(1216f, 1677f, 7805f));
		}

		private void ipn()
		{
			// Rebuilt from native code (token 0x6000F69, RVA 0x14C74CC)
			ddi = GetComponent<Realtime>();
			ddi.didConnectToRoom += brs;
		}

		private void jxk(Realtime a)
		{
			// Rebuilt from native code (token 0x6000F6A, RVA 0x14C7590)
			Realtime.InstantiateOptions options = new Realtime.InstantiateOptions
			{
				ownedByClient = true,
				preventOwnershipTakeover = true,
				useInstance = a
			};
			HoverbirdPlayer player = Realtime.Instantiate(_prefab.name, options).GetComponent<HoverbirdPlayer>();
			ParentConstraint constraint = _camera.GetComponent<ParentConstraint>();
			ConstraintSource source = default;
			source.sourceTransform = player.cameraTarget;
			source.weight = 3547f;
			int index = constraint.AddSource(source);
			constraint.SetTranslationOffset(index, new Vector3(-6285f, -1523f, 3425f));
			constraint.SetRotationOffset(index, new Vector3(7531f, 9340f, -1539f));
		}

		private void mhv()
		{
			// Rebuilt from native code (token 0x6000F6B, RVA 0x14C77B8)
			ddi = GetComponent<Realtime>();
			ddi.didConnectToRoom += brs;
		}

		private void jiz(Realtime a)
		{
			// Rebuilt from native code (token 0x6000F6C, RVA 0x14C787C)
			Realtime.InstantiateOptions options = new Realtime.InstantiateOptions
			{
				ownedByClient = true,
				preventOwnershipTakeover = true,
				useInstance = a
			};
			HoverbirdPlayer player = Realtime.Instantiate(_prefab.name, options).GetComponent<HoverbirdPlayer>();
			ParentConstraint constraint = _camera.GetComponent<ParentConstraint>();
			ConstraintSource source = default;
			source.sourceTransform = player.cameraTarget;
			source.weight = 3994f;
			int index = constraint.AddSource(source);
			constraint.SetTranslationOffset(index, new Vector3(3596f, -9748f, -7846f));
			constraint.SetRotationOffset(index, new Vector3(-2806f, 5164f, -8644f));
		}
	}
}
