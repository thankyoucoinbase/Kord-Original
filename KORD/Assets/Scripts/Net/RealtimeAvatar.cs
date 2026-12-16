using System;
using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace Svyaz
{
	[AddComponentMenu("Svyaz/Realtime Avatar")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[DefaultExecutionOrder(-90)]
	public class RealtimeAvatar : bf<z>
	{
		// .ctor rebuilt from native code (token 0x06000230, RVA 0x1440220): only calls the base constructor
		[Serializable]
		[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
		[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
		[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
		public class LocalPlayer
		{
			// .ctor rebuilt from native code (token 0x06000256, RVA 0x1441138): only calls the base constructor
			[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
			public Transform root;

			[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
			public Transform head;

			[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
			public Transform leftHand;

			[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
			public Transform rightHand;
		}

		[SerializeField]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		private Transform _head;

		[SerializeField]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		private Transform _leftHand;

		[SerializeField]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		private Transform _rightHand;

		private LocalPlayer bwo__BackingField;

		private bool bwp__BackingField;

		private RealtimeAvatarManager bwq;

		private void dlo()
		{
			// Rebuilt from native code (token 0x06000225, RVA 0x143FA68)
			var player = bwo__BackingField;
			if (player == null)
			{
				return;
			}
			if (player.root)
			{
				transform.SetPositionAndRotation(player.root.position, player.root.rotation);
				transform.localScale = player.root.localScale;
			}
			kp(_head, player.head);
			kp(_leftHand, player.leftHand);
			kp(_rightHand, player.rightHand);
		}

		private static void ivj(Transform a, Transform b)
		{
			// Rebuilt from native code (token 0x06000226, RVA 0x143FCE4)
			if (!a || !b)
			{
				return;
			}
			a.SetPositionAndRotation(b.position, b.rotation);
		}

		[SpecialName]
		public Transform ki()
		{
			// Rebuilt from native code (token 0x06000227, RVA 0x143FDFC)
			return _rightHand;
		}

		[SpecialName]
		[CompilerGenerated]
		public LocalPlayer kj()
		{
			// Rebuilt from native code (token 0x06000228, RVA 0x143FE04)
			return bwo__BackingField;
		}

		[SpecialName]
		[CompilerGenerated]
		private void cco(bool a)
		{
			// Rebuilt from native code (token 0x06000229, RVA 0x143FE0C)
			bwp__BackingField = a;
		}

		[SpecialName]
		public Transform kh()
		{
			// Rebuilt from native code (token 0x0600022A, RVA 0x143FE18)
			return _leftHand;
		}

		[SpecialName]
		[CompilerGenerated]
		private void km(bool a)
		{
			// Rebuilt from native code (token 0x0600022B, RVA 0x143FE20)
			bwp__BackingField = a;
		}

		private void mcm()
		{
			// Rebuilt from native code (token 0x0600022C, RVA 0x143FE2C)
			if (bwq)
			{
				bwq.lg(this);
			}
		}

		[SpecialName]
		public Transform kda()
		{
			// Rebuilt from native code (token 0x0600022D, RVA 0x1440208)
			return _leftHand;
		}

		[SpecialName]
		[CompilerGenerated]
		private void koz(LocalPlayer a)
		{
			// Rebuilt from native code (token 0x0600022E, RVA 0x1440210)
			bwo__BackingField = a;
		}

		[SpecialName]
		[CompilerGenerated]
		private void kk(LocalPlayer a)
		{
			// Rebuilt from native code (token 0x0600022F, RVA 0x1440218)
			bwo__BackingField = a;
		}

		private static void hg(Transform a, Transform b)
		{
			// Rebuilt from native code (token 0x06000231, RVA 0x1440268)
			if (!a || !b)
			{
				return;
			}
			a.SetPositionAndRotation(b.position, b.rotation);
		}

		[SpecialName]
		[CompilerGenerated]
		public LocalPlayer cul()
		{
			// Rebuilt from native code (token 0x06000232, RVA 0x1440380)
			return bwo__BackingField;
		}

		internal void kn(LocalPlayer a)
		{
			// Rebuilt from native code (token 0x06000233, RVA 0x1440388)
			bwp__BackingField = true;
			bwo__BackingField = a;
			ko();
		}

		private static void fkt(Transform a, Transform b)
		{
			// Rebuilt from native code (token 0x06000234, RVA 0x1440510)
			if (!a || !b)
			{
				return;
			}
			a.SetPositionAndRotation(b.position, b.rotation);
		}

		private void crv()
		{
			// Rebuilt from native code (token 0x06000235, RVA 0x1440628)
			var player = bwo__BackingField;
			if (player == null)
			{
				return;
			}
			if (player.root)
			{
				transform.SetPositionAndRotation(player.root.position, player.root.rotation);
				transform.localScale = player.root.localScale;
			}
			kp(_head, player.head);
			kp(_leftHand, player.leftHand);
			kp(_rightHand, player.rightHand);
		}

		private void hal()
		{
			// Rebuilt from native code (token 0x06000236, RVA 0x144078C)
			var player = bwo__BackingField;
			if (player == null)
			{
				return;
			}
			if (player.root)
			{
				transform.SetPositionAndRotation(player.root.position, player.root.rotation);
				transform.localScale = player.root.localScale;
			}
			kp(_head, player.head);
			kp(_leftHand, player.leftHand);
			kp(_rightHand, player.rightHand);
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void OnDestroy()
		{
			// Rebuilt from native code (token 0x06000237, RVA 0x14408F0)
			if (bwq)
			{
				bwq.lg(this);
			}
		}

		[SpecialName]
		public Transform bwo()
		{
			// Rebuilt from native code (token 0x06000238, RVA 0x1440970)
			return _leftHand;
		}

		[SpecialName]
		[CompilerGenerated]
		private void hdn(bool a)
		{
			// Rebuilt from native code (token 0x06000239, RVA 0x1440978)
			bwp__BackingField = a;
		}

		private void oke()
		{
			// Rebuilt from native code (token 0x0600023A, RVA 0x1440984)
			if (bwq)
			{
				bwq.lg(this);
			}
		}

		private void hjb()
		{
			// Rebuilt from native code (token 0x0600023B, RVA 0x1440A04)
			ko();
		}

		[SpecialName]
		[CompilerGenerated]
		private void bnq(bool a)
		{
			// Rebuilt from native code (token 0x0600023C, RVA 0x1440A08)
			bwp__BackingField = a;
		}

		internal void foz(LocalPlayer a)
		{
			// Rebuilt from native code (token 0x0600023D, RVA 0x1440A14)
			bwp__BackingField = true;
			bwo__BackingField = a;
			ko();
		}

		[SpecialName]
		[CompilerGenerated]
		public LocalPlayer lrx()
		{
			// Rebuilt from native code (token 0x0600023E, RVA 0x1440A38)
			return bwo__BackingField;
		}

		[SpecialName]
		public Transform kg()
		{
			// Rebuilt from native code (token 0x0600023F, RVA 0x1440A40)
			return _head;
		}

		[SpecialName]
		[CompilerGenerated]
		private void oiw(LocalPlayer a)
		{
			// Rebuilt from native code (token 0x06000240, RVA 0x1440A48)
			bwo__BackingField = a;
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void FixedUpdate()
		{
			// Rebuilt from native code (token 0x06000241, RVA 0x1440A50)
			ko();
		}

		private void lsd()
		{
			// Rebuilt from native code (token 0x06000242, RVA 0x1440A54)
			ko();
		}

		private void nrm()
		{
			// Rebuilt from native code (token 0x06000243, RVA 0x1440A58)
			if (bwq)
			{
				bwq.lg(this);
			}
		}

		private void ko()
		{
			// Rebuilt from native code (token 0x06000244, RVA 0x14403AC)
			var player = bwo__BackingField;
			if (player == null)
			{
				return;
			}
			if (player.root)
			{
				transform.SetPositionAndRotation(player.root.position, player.root.rotation);
				transform.localScale = player.root.localScale;
			}
			kp(_head, player.head);
			kp(_leftHand, player.leftHand);
			kp(_rightHand, player.rightHand);
		}

		[SpecialName]
		public Transform izc()
		{
			// Rebuilt from native code (token 0x06000245, RVA 0x1440AD8)
			return _leftHand;
		}

		private void hih()
		{
			// Rebuilt from native code (token 0x06000246, RVA 0x1440AE0)
			var player = bwo__BackingField;
			if (player == null)
			{
				return;
			}
			if (player.root)
			{
				transform.SetPositionAndRotation(player.root.position, player.root.rotation);
				transform.localScale = player.root.localScale;
			}
			kp(_head, player.head);
			kp(_leftHand, player.leftHand);
			kp(_rightHand, player.rightHand);
		}

		[SpecialName]
		[CompilerGenerated]
		private void cjz(LocalPlayer a)
		{
			// Rebuilt from native code (token 0x06000247, RVA 0x1440C44)
			bwo__BackingField = a;
		}

		private void cot()
		{
			// Rebuilt from native code (token 0x06000248, RVA 0x1440C4C)
			if (bwq)
			{
				bwq.lg(this);
			}
		}

		private static void jyq(Transform a, Transform b)
		{
			// Rebuilt from native code (token 0x06000249, RVA 0x1440CCC)
			if (!a || !b)
			{
				return;
			}
			a.SetPositionAndRotation(b.position, b.rotation);
		}

		[SpecialName]
		public Transform nwf()
		{
			// Rebuilt from native code (token 0x0600024A, RVA 0x1440DE4)
			return _head;
		}

		[SpecialName]
		public Transform cko()
		{
			// Rebuilt from native code (token 0x0600024B, RVA 0x1440DEC)
			return _leftHand;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool kl()
		{
			// Rebuilt from native code (token 0x0600024C, RVA 0x1440DF4)
			return bwp__BackingField;
		}

		[SpecialName]
		[CompilerGenerated]
		private void ivv(bool a)
		{
			// Rebuilt from native code (token 0x0600024D, RVA 0x1440DFC)
			bwp__BackingField = a;
		}

		[SpecialName]
		[CompilerGenerated]
		private void hil(LocalPlayer a)
		{
			// Rebuilt from native code (token 0x0600024E, RVA 0x1440E08)
			bwo__BackingField = a;
		}

		[SpecialName]
		public Transform fas()
		{
			// Rebuilt from native code (token 0x0600024F, RVA 0x1440E10)
			return _rightHand;
		}

		private void hlo()
		{
			// Rebuilt from native code (token 0x06000250, RVA 0x1440E18)
			ko();
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void LateUpdate()
		{
			// Rebuilt from native code (token 0x06000251, RVA 0x1440E1C)
			ko();
		}

		[SpecialName]
		public Transform kwe()
		{
			// Rebuilt from native code (token 0x06000252, RVA 0x1440E20)
			return _rightHand;
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void Update()
		{
			// Rebuilt from native code (token 0x06000253, RVA 0x1440E28)
			ko();
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void Start()
		{
			// Rebuilt from native code (token 0x06000254, RVA 0x1440E2C)
			bwq = md() ? md().GetComponent<RealtimeAvatarManager>() : null;
			if (!bwq)
			{
				Debug.LogError("[Svyaz] RealtimeAvatar без RealtimeAvatarManager на Realtime", this);
				return;
			}
			bwq.lf(mf(), this);
		}

		private static void kp(Transform a, Transform b)
		{
			// Rebuilt from native code (token 0x06000255, RVA 0x143FBCC)
			if (!a || !b)
			{
				return;
			}
			a.SetPositionAndRotation(b.position, b.rotation);
		}
	}
}
