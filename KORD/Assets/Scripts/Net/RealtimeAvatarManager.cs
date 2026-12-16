using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace Svyaz
{
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[AddComponentMenu("Svyaz/Realtime Avatar Manager")]
	[RequireComponent(typeof(global::Svyaz.Realtime))]
	public class RealtimeAvatarManager : MonoBehaviour
	{
		[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
		[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
		[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
		public delegate void AvatarCreatedDestroyed(RealtimeAvatarManager avatarManager, RealtimeAvatar avatar, bool isLocalAvatar);

		[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
		private sealed class ba
		{
			// .ctor rebuilt from native code (token 0x0600029F, RVA 0x1441608): only calls the base constructor
			public RealtimeAvatar bwr;

			public Func<KeyValuePair<int, RealtimeAvatar>, bool> bws;

			internal bool kr(KeyValuePair<int, RealtimeAvatar> a)
			{
				// Rebuilt from native code (token 0x060002A0, RVA 0x1443CCC)
				return a.Value == bwr;
			}

			internal bool fvx(KeyValuePair<int, RealtimeAvatar> a)
			{
				// Rebuilt from native code (token 0x060002A1, RVA 0x1443D44)
				return a.Value == bwr;
			}
		}

		[SerializeField]
		[Tooltip("must be in a Resources folder")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		private GameObject _localAvatarPrefab;

		// .ctor rebuilt from native code (token 0x0600025F, RVA 0x14416C4): field initializers
		[SerializeField]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		private RealtimeAvatar.LocalPlayer _localPlayer = new RealtimeAvatar.LocalPlayer();

		private RealtimeAvatar bwt__BackingField;

		private readonly Dictionary<int, RealtimeAvatar> bwu__BackingField = new Dictionary<int, RealtimeAvatar>();

		private AvatarCreatedDestroyed bwv__BackingField;

		private AvatarCreatedDestroyed bww__BackingField;

		private global::Svyaz.Realtime bwx;

		public event AvatarCreatedDestroyed bwv
		{
			add
			{
				ky(value);
			}
			remove
			{
				kz(value);
			}
		}

		public event AvatarCreatedDestroyed bww
		{
			add
			{
				la(value);
			}
			remove
			{
				lb(value);
			}
		}

		private void pd()
		{
			// Rebuilt from native code (token 0x06000257, RVA 0x1441140)
			le();
		}

		[SpecialName]
		public void kt(GameObject a)
		{
			// Rebuilt from native code (token 0x06000258, RVA 0x1441200)
			_localAvatarPrefab = a;
		}

		internal void eta(int a, RealtimeAvatar b)
		{
			// Rebuilt from native code (token 0x06000259, RVA 0x1441208)
			if (a < 0)
			{
				return;
			}
			bwu__BackingField[a] = b;
			bwv__BackingField?.Invoke(this, b, b.kl());
		}

		internal void kuw(RealtimeAvatar a)
		{
			// Rebuilt from native code (token 0x0600025A, RVA 0x14412AC)
			var keys = bwu__BackingField.Where(pair => pair.Value == a).Select(pair => pair.Key).ToList();
			foreach (var key in keys)
			{
				bwu__BackingField.Remove(key);
			}
			bww__BackingField?.Invoke(this, a, a.kl());
		}

		[SpecialName]
		[CompilerGenerated]
		public RealtimeAvatar mde()
		{
			// Rebuilt from native code (token 0x0600025B, RVA 0x1441610)
			return bwt__BackingField;
		}

		[SpecialName]
		[CompilerGenerated]
		public Dictionary<int, RealtimeAvatar> kx()
		{
			// Rebuilt from native code (token 0x0600025C, RVA 0x1441618)
			return bwu__BackingField;
		}

		public void lb(AvatarCreatedDestroyed a)
		{
			// Rebuilt from native code (token 0x0600025D, RVA 0x1441620)
			AvatarCreatedDestroyed current = bww__BackingField;
			AvatarCreatedDestroyed previous;
			do
			{
				previous = current;
				current = Interlocked.CompareExchange(ref bww__BackingField, (AvatarCreatedDestroyed)Delegate.Remove(previous, a), previous);
			}
			while (current != previous);
		}

		[SpecialName]
		public RealtimeAvatar.LocalPlayer ksy()
		{
			// Rebuilt from native code (token 0x0600025E, RVA 0x14416BC)
			return _localPlayer;
		}

		[SpecialName]
		[CompilerGenerated]
		private void fiv(RealtimeAvatar a)
		{
			// Rebuilt from native code (token 0x06000260, RVA 0x1441784)
			bwt__BackingField = a;
		}

		private void fyp()
		{
			// Rebuilt from native code (token 0x06000261, RVA 0x144178C)
			le();
		}

		[SpecialName]
		[CompilerGenerated]
		public void bav(AvatarCreatedDestroyed a)
		{
			// Rebuilt from native code (token 0x06000262, RVA 0x1441790)
			AvatarCreatedDestroyed current = bww__BackingField;
			AvatarCreatedDestroyed previous;
			do
			{
				previous = current;
				current = Interlocked.CompareExchange(ref bww__BackingField, (AvatarCreatedDestroyed)Delegate.Remove(previous, a), previous);
			}
			while (current != previous);
		}

		[SpecialName]
		[CompilerGenerated]
		public RealtimeAvatar bma()
		{
			// Rebuilt from native code (token 0x06000263, RVA 0x144182C)
			return bwt__BackingField;
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void OnDestroy()
		{
			// Rebuilt from native code (token 0x06000264, RVA 0x1441834)
			if (bwx)
			{
				bwx.ie(lc);
			}
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void Awake()
		{
			// Rebuilt from native code (token 0x06000265, RVA 0x1441900)
			bwx = GetComponent<global::Svyaz.Realtime>();
			bwx.ic(lc);
		}

		public void lxb()
		{
			// Rebuilt from native code (token 0x06000266, RVA 0x14419C4)
			if (!bwx.hl() || bwt__BackingField)
			{
				return;
			}
			if (!_localAvatarPrefab)
			{
				Debug.LogWarning("Um/sYj1wLwmnX4ZklN8SEXbu9aYqg+Tb9p79bT/80ik=", this);
				return;
			}
			var avatar = global::Svyaz.Realtime.jo(_localAvatarPrefab.name, new global::Svyaz.Realtime.InstantiateOptions
			{
				ownedByClient = true,
				preventOwnershipTakeover = true,
				destroyWhenOwnerLeaves = true,
				destroyWhenLastClientLeaves = true,
				useInstance = bwx
			});
			if (!avatar)
			{
				return;
			}
			bwt__BackingField = avatar.GetComponent<RealtimeAvatar>();
			if (!bwt__BackingField)
			{
				Debug.LogError("VE4nH/c73YZL9HoHKObuGk8qVqtM3HLPihBrnnPCyas=", avatar);
				return;
			}
			bwt__BackingField.kn(_localPlayer);
		}

		[SpecialName]
		[CompilerGenerated]
		private void kw(RealtimeAvatar a)
		{
			// Rebuilt from native code (token 0x06000267, RVA 0x1441C54)
			bwt__BackingField = a;
		}

		internal void lf(int a, RealtimeAvatar b)
		{
			// Rebuilt from native code (token 0x06000268, RVA 0x1441094)
			if (a < 0)
			{
				return;
			}
			bwu__BackingField[a] = b;
			bwv__BackingField?.Invoke(this, b, b.kl());
		}

		internal void lg(RealtimeAvatar a)
		{
			// Rebuilt from native code (token 0x06000269, RVA 0x143FEAC)
			var keys = bwu__BackingField.Where(pair => pair.Value == a).Select(pair => pair.Key).ToList();
			foreach (var key in keys)
			{
				bwu__BackingField.Remove(key);
			}
			bww__BackingField?.Invoke(this, a, a.kl());
		}

		[SpecialName]
		public void nhp(GameObject a)
		{
			// Rebuilt from native code (token 0x0600026A, RVA 0x1441C5C)
			_localAvatarPrefab = a;
		}

		public void le()
		{
			// Rebuilt from native code (token 0x0600026B, RVA 0x1441144)
			if (!bwt__BackingField)
			{
				bwt__BackingField = null;
				return;
			}
			global::Svyaz.Realtime.jt(bwt__BackingField.gameObject);
			bwt__BackingField = null;
		}

		[SpecialName]
		[CompilerGenerated]
		private void bs(RealtimeAvatar a)
		{
			// Rebuilt from native code (token 0x0600026C, RVA 0x1441C64)
			bwt__BackingField = a;
		}

		private void bzy()
		{
			// Rebuilt from native code (token 0x0600026D, RVA 0x1441C6C)
			bwx = GetComponent<global::Svyaz.Realtime>();
			bwx.ic(lc);
		}

		[SpecialName]
		public RealtimeAvatar.LocalPlayer ku()
		{
			// Rebuilt from native code (token 0x0600026E, RVA 0x1441D30)
			return _localPlayer;
		}

		private void ffc(global::Svyaz.Realtime a)
		{
			// Rebuilt from native code (token 0x0600026F, RVA 0x1441D38)
			if (!this.isActiveAndEnabled) return;
			ld();
		}

		[SpecialName]
		[CompilerGenerated]
		public void ckv(AvatarCreatedDestroyed a)
		{
			// Rebuilt from native code (token 0x06000270, RVA 0x1441FF0)
			AvatarCreatedDestroyed current = bwv__BackingField;
			AvatarCreatedDestroyed previous;
			do
			{
				previous = current;
				current = Interlocked.CompareExchange(ref bwv__BackingField, (AvatarCreatedDestroyed)Delegate.Combine(previous, a), previous);
			}
			while (current != previous);
		}

		private void lc(global::Svyaz.Realtime a)
		{
			// Rebuilt from native code (token 0x06000271, RVA 0x144208C)
			if (!this.isActiveAndEnabled) return;
			ld();
		}

		[SpecialName]
		public GameObject nlo()
		{
			// Rebuilt from native code (token 0x06000272, RVA 0x14420B4)
			return _localAvatarPrefab;
		}

		public void la(AvatarCreatedDestroyed a)
		{
			// Rebuilt from native code (token 0x06000273, RVA 0x14420BC)
			AvatarCreatedDestroyed current = bww__BackingField;
			AvatarCreatedDestroyed previous;
			do
			{
				previous = current;
				current = Interlocked.CompareExchange(ref bww__BackingField, (AvatarCreatedDestroyed)Delegate.Combine(previous, a), previous);
			}
			while (current != previous);
		}

		internal void ntp(int a, RealtimeAvatar b)
		{
			// Rebuilt from native code (token 0x06000274, RVA 0x1442158)
			if (a < 0)
			{
				return;
			}
			bwu__BackingField[a] = b;
			bwv__BackingField?.Invoke(this, b, b.kl());
		}

		public void dsy()
		{
			// Rebuilt from native code (token 0x06000275, RVA 0x14421FC)
			if (!bwx.hl() || bwt__BackingField)
			{
				return;
			}
			if (!_localAvatarPrefab)
			{
				Debug.LogWarning("XQ9Gt/MaOxBvWjUJ3bMQr+IdFKUn3XjcWJXmzz4SiSs=", this);
				return;
			}
			var avatar = global::Svyaz.Realtime.jo(_localAvatarPrefab.name, new global::Svyaz.Realtime.InstantiateOptions
			{
				ownedByClient = true,
				preventOwnershipTakeover = true,
				destroyWhenOwnerLeaves = true,
				destroyWhenLastClientLeaves = true,
				useInstance = bwx
			});
			if (!avatar)
			{
				return;
			}
			bwt__BackingField = avatar.GetComponent<RealtimeAvatar>();
			if (!bwt__BackingField)
			{
				Debug.LogError("z3rK1qhiXBAbmtyBPMasXVrvkKS1BWZ/l2pfXTNr0Vw=", avatar);
				return;
			}
			bwt__BackingField.kn(_localPlayer);
		}

		internal void nbj(RealtimeAvatar a)
		{
			// Rebuilt from native code (token 0x06000276, RVA 0x144248C)
			var keys = bwu__BackingField.Where(pair => pair.Value == a).Select(pair => pair.Key).ToList();
			foreach (var key in keys)
			{
				bwu__BackingField.Remove(key);
			}
			bww__BackingField?.Invoke(this, a, a.kl());
		}

		[SpecialName]
		public GameObject npq()
		{
			// Rebuilt from native code (token 0x06000277, RVA 0x14427E8)
			return _localAvatarPrefab;
		}

		private void oj()
		{
			// Rebuilt from native code (token 0x06000278, RVA 0x14427F0)
			bwx = GetComponent<global::Svyaz.Realtime>();
			bwx.ic(lc);
		}

		[SpecialName]
		[CompilerGenerated]
		private void mah(RealtimeAvatar a)
		{
			// Rebuilt from native code (token 0x06000279, RVA 0x14428B4)
			bwt__BackingField = a;
		}

		[SpecialName]
		[CompilerGenerated]
		public void cta(AvatarCreatedDestroyed a)
		{
			// Rebuilt from native code (token 0x0600027A, RVA 0x14428BC)
			AvatarCreatedDestroyed current = bww__BackingField;
			AvatarCreatedDestroyed previous;
			do
			{
				previous = current;
				current = Interlocked.CompareExchange(ref bww__BackingField, (AvatarCreatedDestroyed)Delegate.Remove(previous, a), previous);
			}
			while (current != previous);
		}

		private void fnc()
		{
			// Rebuilt from native code (token 0x0600027B, RVA 0x1442958)
			le();
		}

		[SpecialName]
		[CompilerGenerated]
		public RealtimeAvatar kv()
		{
			// Rebuilt from native code (token 0x0600027C, RVA 0x144295C)
			return bwt__BackingField;
		}

		[SpecialName]
		[CompilerGenerated]
		public void hcb(AvatarCreatedDestroyed a)
		{
			// Rebuilt from native code (token 0x0600027D, RVA 0x1442964)
			AvatarCreatedDestroyed current = bww__BackingField;
			AvatarCreatedDestroyed previous;
			do
			{
				previous = current;
				current = Interlocked.CompareExchange(ref bww__BackingField, (AvatarCreatedDestroyed)Delegate.Combine(previous, a), previous);
			}
			while (current != previous);
		}

		[SpecialName]
		[CompilerGenerated]
		public void ocv(AvatarCreatedDestroyed a)
		{
			// Rebuilt from native code (token 0x0600027E, RVA 0x1442A00)
			AvatarCreatedDestroyed current = bww__BackingField;
			AvatarCreatedDestroyed previous;
			do
			{
				previous = current;
				current = Interlocked.CompareExchange(ref bww__BackingField, (AvatarCreatedDestroyed)Delegate.Remove(previous, a), previous);
			}
			while (current != previous);
		}

		public void ld()
		{
			// Rebuilt from native code (token 0x0600027F, RVA 0x1441D60)
			if (!bwx.hl() || bwt__BackingField)
			{
				return;
			}
			if (!_localAvatarPrefab)
			{
				Debug.LogWarning("[Svyaz] нет Local Avatar Prefab - меня никто не увидит", this);
				return;
			}
			var avatar = global::Svyaz.Realtime.jo(_localAvatarPrefab.name, new global::Svyaz.Realtime.InstantiateOptions
			{
				ownedByClient = true,
				preventOwnershipTakeover = true,
				destroyWhenOwnerLeaves = true,
				destroyWhenLastClientLeaves = true,
				useInstance = bwx
			});
			if (!avatar)
			{
				return;
			}
			bwt__BackingField = avatar.GetComponent<RealtimeAvatar>();
			if (!bwt__BackingField)
			{
				Debug.LogError("[Svyaz] на префабе аватара нет RealtimeAvatar", avatar);
				return;
			}
			bwt__BackingField.kn(_localPlayer);
		}

		[SpecialName]
		[CompilerGenerated]
		public void feu(AvatarCreatedDestroyed a)
		{
			// Rebuilt from native code (token 0x06000280, RVA 0x1442A9C)
			AvatarCreatedDestroyed current = bww__BackingField;
			AvatarCreatedDestroyed previous;
			do
			{
				previous = current;
				current = Interlocked.CompareExchange(ref bww__BackingField, (AvatarCreatedDestroyed)Delegate.Remove(previous, a), previous);
			}
			while (current != previous);
		}

		[SpecialName]
		public RealtimeAvatar.LocalPlayer bjn()
		{
			// Rebuilt from native code (token 0x06000281, RVA 0x1442B38)
			return _localPlayer;
		}

		private void bcz()
		{
			// Rebuilt from native code (token 0x06000282, RVA 0x1442B40)
			bwx = GetComponent<global::Svyaz.Realtime>();
			bwx.ic(lc);
		}

		[SpecialName]
		public GameObject ks()
		{
			// Rebuilt from native code (token 0x06000283, RVA 0x1442C04)
			return _localAvatarPrefab;
		}

		[SpecialName]
		[CompilerGenerated]
		public RealtimeAvatar iuq()
		{
			// Rebuilt from native code (token 0x06000284, RVA 0x1442C0C)
			return bwt__BackingField;
		}

		internal void ebe(int a, RealtimeAvatar b)
		{
			// Rebuilt from native code (token 0x06000285, RVA 0x1442C14)
			if (a < 0)
			{
				return;
			}
			bwu__BackingField[a] = b;
			bwv__BackingField?.Invoke(this, b, b.kl());
		}

		public void loa()
		{
			// Rebuilt from native code (token 0x06000286, RVA 0x1442CB8)
			if (!bwx.hl() || bwt__BackingField)
			{
				return;
			}
			if (!_localAvatarPrefab)
			{
				Debug.LogWarning("Cjpi6DkHf8EEiowA95+S6Il1T4HkdskUSz89A/7cr8g=", this);
				return;
			}
			var avatar = global::Svyaz.Realtime.jo(_localAvatarPrefab.name, new global::Svyaz.Realtime.InstantiateOptions
			{
				ownedByClient = true,
				preventOwnershipTakeover = true,
				destroyWhenOwnerLeaves = true,
				destroyWhenLastClientLeaves = true,
				useInstance = bwx
			});
			if (!avatar)
			{
				return;
			}
			bwt__BackingField = avatar.GetComponent<RealtimeAvatar>();
			if (!bwt__BackingField)
			{
				Debug.LogError("f68xjEl0IegQ4rB72X6gysx1qvaC2+2UcE6c+cl8wyg=", avatar);
				return;
			}
			bwt__BackingField.kn(_localPlayer);
		}

		private void mjy()
		{
			// Rebuilt from native code (token 0x06000287, RVA 0x1442F48)
			le();
		}

		[SpecialName]
		[CompilerGenerated]
		public Dictionary<int, RealtimeAvatar> lux()
		{
			// Rebuilt from native code (token 0x06000288, RVA 0x1442F4C)
			return bwu__BackingField;
		}

		private void cny()
		{
			// Rebuilt from native code (token 0x06000289, RVA 0x1442F54)
			bwx = GetComponent<global::Svyaz.Realtime>();
			bwx.ic(lc);
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void OnEnable()
		{
			// Rebuilt from native code (token 0x0600028A, RVA 0x1443018)
			if (bwx.hl())
			{
				ld();
			}
		}

		[SpecialName]
		[CompilerGenerated]
		public void kwg(AvatarCreatedDestroyed a)
		{
			// Rebuilt from native code (token 0x0600028B, RVA 0x1443040)
			AvatarCreatedDestroyed current = bwv__BackingField;
			AvatarCreatedDestroyed previous;
			do
			{
				previous = current;
				current = Interlocked.CompareExchange(ref bwv__BackingField, (AvatarCreatedDestroyed)Delegate.Combine(previous, a), previous);
			}
			while (current != previous);
		}

		public void ctc()
		{
			// Rebuilt from native code (token 0x0600028C, RVA 0x14430DC)
			if (!bwx.hl() || bwt__BackingField)
			{
				return;
			}
			if (!_localAvatarPrefab)
			{
				Debug.LogWarning("xIFHbgaeFFRncAHFTjrMn3M3iTG5RqTCnRv71ycelB8=", this);
				return;
			}
			var avatar = global::Svyaz.Realtime.jo(_localAvatarPrefab.name, new global::Svyaz.Realtime.InstantiateOptions
			{
				ownedByClient = true,
				preventOwnershipTakeover = true,
				destroyWhenOwnerLeaves = true,
				destroyWhenLastClientLeaves = true,
				useInstance = bwx
			});
			if (!avatar)
			{
				return;
			}
			bwt__BackingField = avatar.GetComponent<RealtimeAvatar>();
			if (!bwt__BackingField)
			{
				Debug.LogError("iKEV/VhcxdaVoRpq688iFM9aVUQ59iB93IXQ66M8LUg=", avatar);
				return;
			}
			bwt__BackingField.kn(_localPlayer);
		}

		private void lpp(global::Svyaz.Realtime a)
		{
			// Rebuilt from native code (token 0x0600028D, RVA 0x144336C)
			if (!this.isActiveAndEnabled) return;
			ld();
		}

		public void kz(AvatarCreatedDestroyed a)
		{
			// Rebuilt from native code (token 0x0600028E, RVA 0x1443394)
			AvatarCreatedDestroyed current = bwv__BackingField;
			AvatarCreatedDestroyed previous;
			do
			{
				previous = current;
				current = Interlocked.CompareExchange(ref bwv__BackingField, (AvatarCreatedDestroyed)Delegate.Remove(previous, a), previous);
			}
			while (current != previous);
		}

		public void ky(AvatarCreatedDestroyed a)
		{
			// Rebuilt from native code (token 0x0600028F, RVA 0x1443430)
			AvatarCreatedDestroyed current = bwv__BackingField;
			AvatarCreatedDestroyed previous;
			do
			{
				previous = current;
				current = Interlocked.CompareExchange(ref bwv__BackingField, (AvatarCreatedDestroyed)Delegate.Combine(previous, a), previous);
			}
			while (current != previous);
		}

		[SpecialName]
		[CompilerGenerated]
		public void ina(AvatarCreatedDestroyed a)
		{
			// Rebuilt from native code (token 0x06000290, RVA 0x14434CC)
			AvatarCreatedDestroyed current = bww__BackingField;
			AvatarCreatedDestroyed previous;
			do
			{
				previous = current;
				current = Interlocked.CompareExchange(ref bww__BackingField, (AvatarCreatedDestroyed)Delegate.Combine(previous, a), previous);
			}
			while (current != previous);
		}

		internal void kze(RealtimeAvatar a)
		{
			// Rebuilt from native code (token 0x06000291, RVA 0x1443568)
			var keys = bwu__BackingField.Where(pair => pair.Value == a).Select(pair => pair.Key).ToList();
			foreach (var key in keys)
			{
				bwu__BackingField.Remove(key);
			}
			bww__BackingField?.Invoke(this, a, a.kl());
		}

		[SpecialName]
		[CompilerGenerated]
		public void frh(AvatarCreatedDestroyed a)
		{
			// Rebuilt from native code (token 0x06000292, RVA 0x14438C4)
			AvatarCreatedDestroyed current = bwv__BackingField;
			AvatarCreatedDestroyed previous;
			do
			{
				previous = current;
				current = Interlocked.CompareExchange(ref bwv__BackingField, (AvatarCreatedDestroyed)Delegate.Combine(previous, a), previous);
			}
			while (current != previous);
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void OnDisable()
		{
			// Rebuilt from native code (token 0x06000293, RVA 0x1443960)
			le();
		}
	}
}
