using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using LiteNetLib;
using LiteNetLib.Utils;
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Svyaz
{
	[DefaultExecutionOrder(-100)]
	[AddComponentMenu("Svyaz/Realtime")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	public class Realtime : MonoBehaviour
	{
		[Serializable]
		[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
		[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
		[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
		[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
		[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
		public class JoinRoomOnStartOptions
		{
			[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
			public enum x
			{
				[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
				[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
				RoomName = 0,
				[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
				[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
				NextAvailableRoom = 1,
				[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
				[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
				OfflineRoom = 2
			}

			[SerializeField]
			[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
			private bool _enabled;

			[SerializeField]
			[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
			private x _mode;

			[SerializeField]
			[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
			private string _roomName;

			[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
			[SerializeField]
			private string _roomGroupName;

			[SerializeField]
			[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
			private int _roomCapacity;

			[SpecialName]
			public void gy(x a)
			{
				// Rebuilt from native code (token 0x060001F6, RVA 0x143F2C4)
				_mode = a;
			}

			[SpecialName]
			public x hie()
			{
				// Rebuilt from native code (token 0x060001F7, RVA 0x143F2CC)
				return _mode;
			}

			[SpecialName]
			public void irk(int a)
			{
				// Rebuilt from native code (token 0x060001F8, RVA 0x143F2D4)
				_roomCapacity = a;
			}

			[SpecialName]
			public string hb()
			{
				// Rebuilt from native code (token 0x060001F9, RVA 0x143F2DC)
				return _roomGroupName;
			}

			[SpecialName]
			public string gz()
			{
				// Rebuilt from native code (token 0x060001FA, RVA 0x143F2E4)
				return _roomName;
			}

			[SpecialName]
			public bool dur()
			{
				// Rebuilt from native code (token 0x060001FB, RVA 0x143F2EC)
				return _enabled;
			}

			[SpecialName]
			public bool gv()
			{
				// Rebuilt from native code (token 0x060001FC, RVA 0x143F2F4)
				return _enabled;
			}

			[SpecialName]
			public string fzi()
			{
				// Rebuilt from native code (token 0x060001FD, RVA 0x143F2FC)
				return _roomName;
			}

			[SpecialName]
			public void dxc(string a)
			{
				// Rebuilt from native code (token 0x060001FE, RVA 0x143F304)
				_roomName = a;
			}

			[SpecialName]
			public void fcw(x a)
			{
				// Rebuilt from native code (token 0x060001FF, RVA 0x143F30C)
				_mode = a;
			}

			[SpecialName]
			public int hd()
			{
				// Rebuilt from native code (token 0x06000200, RVA 0x143F314)
				return _roomCapacity;
			}

			[SpecialName]
			public void iuj(int a)
			{
				// Rebuilt from native code (token 0x06000201, RVA 0x143F31C)
				_roomCapacity = a;
			}

			[SpecialName]
			public bool iiz()
			{
				// Rebuilt from native code (token 0x06000202, RVA 0x143F324)
				return _enabled;
			}

			[SpecialName]
			public void jbe(string a)
			{
				// Rebuilt from native code (token 0x06000203, RVA 0x143F32C)
				_roomGroupName = a;
			}

			[SpecialName]
			public int emb()
			{
				// Rebuilt from native code (token 0x06000204, RVA 0x143F334)
				return _roomCapacity;
			}

			[SpecialName]
			public void hc(string a)
			{
				// Rebuilt from native code (token 0x06000205, RVA 0x143F33C)
				_roomGroupName = a;
			}

			[SpecialName]
			public void mwz(x a)
			{
				// Rebuilt from native code (token 0x06000206, RVA 0x143F344)
				_mode = a;
			}

			[SpecialName]
			public int fzl()
			{
				// Rebuilt from native code (token 0x06000207, RVA 0x143F34C)
				return _roomCapacity;
			}

			[SpecialName]
			public string cae()
			{
				// Rebuilt from native code (token 0x06000208, RVA 0x143F354)
				return _roomName;
			}

			[SpecialName]
			public void he(int a)
			{
				// Rebuilt from native code (token 0x06000209, RVA 0x143F35C)
				_roomCapacity = a;
			}

			[SpecialName]
			public x gx()
			{
				// Rebuilt from native code (token 0x0600020A, RVA 0x143F364)
				return _mode;
			}

			[SpecialName]
			public void cqs(string a)
			{
				// Rebuilt from native code (token 0x0600020B, RVA 0x143F36C)
				_roomName = a;
			}

			[SpecialName]
			public int jha()
			{
				// Rebuilt from native code (token 0x0600020D, RVA 0x143F40C)
				return _roomCapacity;
			}

			[SpecialName]
			public void chb(x a)
			{
				// Rebuilt from native code (token 0x0600020E, RVA 0x143F414)
				_mode = a;
			}

			[SpecialName]
			public void hiv(string a)
			{
				// Rebuilt from native code (token 0x0600020F, RVA 0x143F41C)
				_roomGroupName = a;
			}

			[SpecialName]
			public void gw(bool a)
			{
				// Rebuilt from native code (token 0x06000210, RVA 0x143F424)
				_enabled = a;
			}

			[SpecialName]
			public int cei()
			{
				// Rebuilt from native code (token 0x06000211, RVA 0x143F430)
				return _roomCapacity;
			}

			[SpecialName]
			public void osr(string a)
			{
				// Rebuilt from native code (token 0x06000212, RVA 0x143F438)
				_roomGroupName = a;
			}

			[SpecialName]
			public void eha(int a)
			{
				// Rebuilt from native code (token 0x06000213, RVA 0x143F440)
				_roomCapacity = a;
			}

			[SpecialName]
			public void ha(string a)
			{
				// Rebuilt from native code (token 0x06000214, RVA 0x143F448)
				_roomName = a;
			}

			[SpecialName]
			public void nwx(string a)
			{
				// Rebuilt from native code (token 0x06000215, RVA 0x143F450)
				_roomName = a;
			}

			[SpecialName]
			public string kuw()
			{
				// Rebuilt from native code (token 0x06000216, RVA 0x143F458)
				return _roomGroupName;
			}

			public JoinRoomOnStartOptions()
			{
				// Rebuilt from native code (token 0x0600020C, RVA 0x143F374)
				_mode = global::Svyaz.Realtime.JoinRoomOnStartOptions.x.NextAvailableRoom;
				_roomName = "Test Room";
				_roomGroupName = "";
				_roomCapacity = 10;
			}
		}

		[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
		[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
		[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
		public struct InstantiateOptions
		{
			[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
			public bool ownedByClient;

			[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
			public bool preventOwnershipTakeover;

			[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
			public bool destroyWhenOwnerLeaves;

			[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
			public bool destroyWhenLastClientLeaves;

			[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
			public global::Svyaz.Realtime useInstance;
		}

		[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
		internal sealed class y
		{
			public global::Svyaz.Realtime buo;

			public uint bup;

			public int buq;

			public int bur;

			public byte bus;

			public byte[] but;

			public readonly Dictionary<ushort, byte[]> buu;

			public readonly Dictionary<ushort, int> buv;

			public bl buw;

			public bool bux;

			public bool buy;

			public y()
			{
				// Rebuilt from native code (token 0x06000217, RVA 0x143F460)
				buq = -1;
				but = Array.Empty<byte>();
				buu = new Dictionary<ushort, byte[]>();
				buv = new Dictionary<ushort, int>();
			}
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		// .cctor rebuilt from native code (token 0x06000152, RVA 0x1433BE4): field initializers
		public static readonly InstantiateOptions Defaults = new InstantiateOptions
		{
			ownedByClient = true,
			destroyWhenOwnerLeaves = true,
			destroyWhenLastClientLeaves = true
		};

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[SerializeField]
		[Tooltip("join by itself on Start. most maps: OFF (GroupTravel does it, with version)")]
		// .ctor rebuilt from native code (token 0x06000195, RVA 0x1439038): field initializers
		private JoinRoomOnStartOptions _joinRoomOnStartOptions = new JoinRoomOnStartOptions();

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		[Tooltip("relay ip:port. empty = from gist server.txt (normal)")]
		public string server = "";

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		[Tooltip("move updates per second (avatars, RealtimeTransform)")]
		public float sendRate = 20f;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public static string gistServer;

		private static global::Svyaz.Realtime buz__BackingField;

		private bool bva__BackingField;

		private bool bvb__BackingField;

		private bm bvc__BackingField;

		private int bvd__BackingField = -1;

		private int bve__BackingField = -1;

		private int bvf__BackingField = -1;

		private bool bvg__BackingField;

		private Action<global::Svyaz.Realtime> bvh__BackingField;

		private Action<global::Svyaz.Realtime> bvi__BackingField;

		private Action<global::Svyaz.Realtime, int> bvj__BackingField;

		private Action<global::Svyaz.Realtime, int> bvk__BackingField;

		private Action<global::Svyaz.Realtime> bvl__BackingField;

		internal Action<int, NetDataReader> bvm;

		private NetManager bvn;

		private NetPeer bvo;

		private bool bvp;

		private bool bvq;

		private bool bvr;

		private bool bvs;

		private bool bvt;

		private int bvu;

		private byte[] bvv;

		private Task<IPAddress[]> bvw;

		private int bvx;

		private readonly NetDataWriter bvy = new NetDataWriter();

		private readonly NetDataWriter bvz = new NetDataWriter();

		private readonly List<int> bwa = new List<int>();

		private readonly Dictionary<uint, y> bwb = new Dictionary<uint, y>();

		private readonly List<bh> bwc = new List<bh>();

		private readonly System.Random bwd = new System.Random();

		private readonly HashSet<uint> bwe = new HashSet<uint>();

		private float bwf;

		private float bwg;

		private float bwh;

		private float bwi;

		private double bwj;

		private double bwk;

		private int bwl;

		private static readonly List<bl> bwm = new List<bl>();

		private const string bwn = "svyaz.server";

		public event Action<global::Svyaz.Realtime> bvh
		{
			add
			{
				ic(value);
			}
			remove
			{
				ie(value);
			}
		}

		public event Action<global::Svyaz.Realtime> bvi
		{
			add
			{
				@if(value);
			}
			remove
			{
				ig(value);
			}
		}

		public event Action<global::Svyaz.Realtime, int> bvj
		{
			add
			{
				ih(value);
			}
			remove
			{
				ii(value);
			}
		}

		public event Action<global::Svyaz.Realtime, int> bvk
		{
			add
			{
				ij(value);
			}
			remove
			{
				ik(value);
			}
		}

		public event Action<global::Svyaz.Realtime> bvl
		{
			add
			{
				il(value);
			}
			remove
			{
				im(value);
			}
		}

		private void jd(bn a)
		{
			// Rebuilt from native code (token 0x06000100, RVA 0x142D3EC)
			bvy.Reset();
			bvy.Put((byte)a);
		}

		[SpecialName]
		internal double iax()
		{
			// Rebuilt from native code (token 0x06000101, RVA 0x142D42C)
			return Time.realtimeSinceStartupAsDouble + bwj;
		}

		[SpecialName]
		[CompilerGenerated]
		private void hy(int a)
		{
			// Rebuilt from native code (token 0x06000102, RVA 0x142D44C)
			bvf__BackingField = a;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool hl()
		{
			// Rebuilt from native code (token 0x06000103, RVA 0x142D454)
			return bva__BackingField;
		}

		[SpecialName]
		[CompilerGenerated]
		private void hm(bool a)
		{
			// Rebuilt from native code (token 0x06000104, RVA 0x142D45C)
			bva__BackingField = a;
		}

		public void ip(string a, string b, bm.ConnectOptions c = default(bm.ConnectOptions), bm.QuickmatchOptions d = default(bm.QuickmatchOptions))
		{
			// Rebuilt from native code (token 0x06000105, RVA 0x142CE28)
			if (!iv(a) || !iv(b))
			{
				return;
			}
			var writer = new NetDataWriter();
			writer.Put((byte)bn.JoinCode);
			writer.oh(a);
			writer.oh(b);
			iw(writer.CopyData());
		}

		public void ir()
		{
			// Rebuilt from native code (token 0x06000106, RVA 0x142D688)
			bvg__BackingField = false;
			it();
			bvc__BackingField = new bm(this, "offline", null, 1, false, true);
			bvd__BackingField = 0;
			bwa.Add(0);
			bvr = true;
			ji();
		}

		[SpecialName]
		public bool hp()
		{
			// Rebuilt from native code (token 0x06000107, RVA 0x142DDDC)
			return !bva__BackingField && !bvb__BackingField;
		}

		private void dso(bn a)
		{
			// Rebuilt from native code (token 0x06000108, RVA 0x142DDFC)
			bvy.Reset();
			bvy.Put((byte)a);
		}

		public void ig(Action<global::Svyaz.Realtime> a)
		{
			// Rebuilt from native code (token 0x06000109, RVA 0x142BCCC)
			Action<Realtime> current = bvi__BackingField;
			Action<Realtime> previous;
			do
			{
				previous = current;
				current = Interlocked.CompareExchange(ref bvi__BackingField, (Action<Realtime>)Delegate.Remove(previous, a), previous);
			}
			while (current != previous);
		}

		public void ii(Action<global::Svyaz.Realtime, int> a)
		{
			// Rebuilt from native code (token 0x0600010A, RVA 0x142DE3C)
			Action<Realtime, int> current = bvj__BackingField;
			Action<Realtime, int> previous;
			do
			{
				previous = current;
				current = Interlocked.CompareExchange(ref bvj__BackingField, (Action<Realtime, int>)Delegate.Remove(previous, a), previous);
			}
			while (current != previous);
		}

		[SpecialName]
		[CompilerGenerated]
		private static void pd(global::Svyaz.Realtime a)
		{
			// Rebuilt from native code (token 0x0600010B, RVA 0x142DEEC)
			global::Svyaz.Realtime.buz__BackingField = a;
		}

		private static void lwt(Scene a, LoadSceneMode b)
		{
			// Rebuilt from native code (token 0x0600010C, RVA 0x142DF4C)
			bwm.RemoveAll(v => !v);
			var roots = a.GetRootGameObjects();
			Realtime realtime = null;
			foreach (var root in roots)
			{
				if (!realtime)
				{
					realtime = root.GetComponentInChildren<Realtime>(true);
				}
			}
			var used = new HashSet<uint>();
			foreach (var root in roots)
			{
				foreach (var view in root.GetComponentsInChildren<bl>(true))
				{
					if (view.bzn)
					{
						continue;
					}
					if (view.transform.parent && view.transform.parent.GetComponentInParent<bl>(true))
					{
						continue;
					}
					var path = a.name + "UqgpgO1+MTwYLWmfzWrQa87pv4sf0qiqM6QktOTzZYs=" + kd(view.transform);
					var id = (global::bq.oq(path) & 0xFFFFFFF7u) | 0xFFFFFFA7u;
					if (!used.Add(id))
					{
						var n = 1;
						do
						{
							id = (global::bq.oq(path + "WSN2nunb1luZUSHx+wQr9AqUFGOA/35MSFp8WCTI3d0=" + n.ToString()) & 2u) | 0x5Du;
							n++;
						}
						while (!used.Add(id));
					}
					view.bzm = id;
					ke(view, realtime);
					bwm.Add(view);
				}
			}
		}

		[SpecialName]
		[CompilerGenerated]
		private void blg(int a)
		{
			// Rebuilt from native code (token 0x0600010D, RVA 0x142E9BC)
			bvf__BackingField = a;
		}

		private void fmw()
		{
			// Rebuilt from native code (token 0x0600010E, RVA 0x142E9C4)
			if (!_joinRoomOnStartOptions.gv())
			{
				return;
			}
			if (_joinRoomOnStartOptions.gx() == JoinRoomOnStartOptions.x.RoomName)
			{
				iq(_joinRoomOnStartOptions.gz());
			}
			else if (_joinRoomOnStartOptions.gx() == JoinRoomOnStartOptions.x.OfflineRoom)
			{
				ir();
			}
			else
			{
				io(_joinRoomOnStartOptions.hb(), _joinRoomOnStartOptions.hd());
			}
		}

		private void bcv(bn a)
		{
			// Rebuilt from native code (token 0x0600010F, RVA 0x142EA1C)
			bvy.Reset();
			bvy.Put((byte)a);
		}

		private void kfn(bl a, y b)
		{
			// Rebuilt from native code (token 0x06000110, RVA 0x142EA5C)
			b.buw = a;
			a.bzl = b;
			for (var i = 0; i < a.bzp.Length; i++)
			{
				if (a.bzp[i])
				{
					a.bzp[i].mp(b, i << 6);
				}
			}
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void Start()
		{
			// Rebuilt from native code (token 0x06000111, RVA 0x142EB70)
			if (!_joinRoomOnStartOptions.gv())
			{
				return;
			}
			if (_joinRoomOnStartOptions.gx() == JoinRoomOnStartOptions.x.RoomName)
			{
				iq(_joinRoomOnStartOptions.gz());
			}
			else if (_joinRoomOnStartOptions.gx() == JoinRoomOnStartOptions.x.OfflineRoom)
			{
				ir();
			}
			else
			{
				io(_joinRoomOnStartOptions.hb(), _joinRoomOnStartOptions.hd());
			}
		}

		private void nbj(DeliveryMethod a = DeliveryMethod.ReliableOrdered)
		{
			// Rebuilt from native code (token 0x06000112, RVA 0x142EBC8)
			if (bvo == null || bvo.ConnectionState != ConnectionState.Connected)
			{
				return;
			}
			if (bvc__BackingField == null || !bvc__BackingField.bzt)
			{
				bvo.Send(bvy, 0, a);
			}
		}

		private void jx(y a, ushort b, byte[] c)
		{
			// Rebuilt from native code (token 0x06000113, RVA 0x142EC08)
			if (c.Length > 2048)
			{
				Debug.LogError(string.Format("[Svyaz] свойство {0} = {1} байт, больше 2048 - не шлю", b, c.Length));
				return;
			}
			a.buv[b] = a.buv.TryGetValue(b, out var pending) ? pending + 1 : 1;
			jd(bn.Set);
			bvy.Put(a.bup);
			bvy.Put(b);
			bvy.Put(c);
			je();
		}

		private void ira(NetPeer a)
		{
			// Rebuilt from native code (token 0x06000114, RVA 0x142EE34)
			bvo = a;
			bvp = false;
			bwk = -167.0;
			bwl = 0;
			bwi = -8958f;
			bvu = 0;
			if (string.IsNullOrEmpty(server))
			{
				PlayerPrefs.SetString("bbLGz4BcsYoW0edjo4AcILD9iyOsN+1ecUyJdQm2MGE=", a.Address?.ToString() + "M4YrQKBE2SCwMLy52805iaK6kKp18DQ2xWddNNI8gV8=" + a.Port.ToString());
			}
			if (bvv != null)
			{
				ix();
			}
		}

		[SpecialName]
		[CompilerGenerated]
		public int hs()
		{
			// Rebuilt from native code (token 0x06000115, RVA 0x142EFD4)
			return bvd__BackingField;
		}

		[SpecialName]
		[CompilerGenerated]
		private void mbi(bool a)
		{
			// Rebuilt from native code (token 0x06000116, RVA 0x142EFDC)
			bva__BackingField = a;
		}

		public void ij(Action<global::Svyaz.Realtime, int> a)
		{
			// Rebuilt from native code (token 0x06000117, RVA 0x142EFE8)
			Action<Realtime, int> current = bvk__BackingField;
			Action<Realtime, int> previous;
			do
			{
				previous = current;
				current = Interlocked.CompareExchange(ref bvk__BackingField, (Action<Realtime, int>)Delegate.Combine(previous, a), previous);
			}
			while (current != previous);
		}

		public static GameObject bse(string a)
		{
			// Rebuilt from native code (token 0x06000118, RVA 0x142F098)
			return global::Svyaz.Realtime.jp(a, Vector3.zero, Quaternion.identity, global::Svyaz.Realtime.Defaults);
		}

		private void ofn(NetDataReader a)
		{
			// Rebuilt from native code (token 0x06000119, RVA 0x142F3C4)
			bvq = false;
			var name = a.oi();
			var code = a.oi();
			var capacity = a.GetByte();
			var isPrivate = a.GetByte();
			bvd__BackingField = a.GetInt();
			bwa.Clear();
			int count = a.GetUShort();
			for (var i = 0; i < count; i++)
			{
				bwa.Add(a.GetInt());
			}
			bvc__BackingField = new bm(this, name, code, capacity, isPrivate == 0, false);
			bwb.Clear();
			bvr = true;
			bvs = true;
		}

		[SpecialName]
		[CompilerGenerated]
		public static global::Svyaz.Realtime ngv()
		{
			// Rebuilt from native code (token 0x0600011A, RVA 0x142F5B8)
			return global::Svyaz.Realtime.buz__BackingField;
		}

		[SpecialName]
		[CompilerGenerated]
		private void bot(bool a)
		{
			// Rebuilt from native code (token 0x0600011B, RVA 0x142F610)
			bva__BackingField = a;
		}

		public void iq(string a, bm.ConnectOptions b = default(bm.ConnectOptions))
		{
			// Rebuilt from native code (token 0x0600011C, RVA 0x142CD4C)
			if (!iv(a))
			{
				return;
			}
			var writer = new NetDataWriter();
			writer.Put((byte)bn.JoinName);
			writer.oh(a);
			writer.Put((byte)Math.Max(Math.Min(_joinRoomOnStartOptions.hd(), 20), 1));
			iw(writer.CopyData());
		}

		private void gaq()
		{
			// Rebuilt from native code (token 0x0600011D, RVA 0x142F61C)
			global::Svyaz.Realtime.buz__BackingField = this;
			bwj = DateTime.UtcNow.Subtract(DateTime.UnixEpoch).TotalSeconds - Time.realtimeSinceStartupAsDouble;
		}

		public static void dnf(bl a)
		{
			// Rebuilt from native code (token 0x0600011E, RVA 0x142F758)
			jt(a ? a.gameObject : null);
		}

		public void bq()
		{
			// Rebuilt from native code (token 0x0600011F, RVA 0x142FA58)
			jd((bn)0x3D);
			je(DeliveryMethod.ReliableOrdered);
		}

		[SpecialName]
		[CompilerGenerated]
		private void cen(int a)
		{
			// Rebuilt from native code (token 0x06000120, RVA 0x142FA78)
			bve__BackingField = a;
		}

		[SpecialName]
		[CompilerGenerated]
		public static global::Svyaz.Realtime omj()
		{
			// Rebuilt from native code (token 0x06000121, RVA 0x142FA80)
			return global::Svyaz.Realtime.buz__BackingField;
		}

		[SpecialName]
		[CompilerGenerated]
		public void bhg(Action<global::Svyaz.Realtime> a)
		{
			// Rebuilt from native code (token 0x06000122, RVA 0x142FAD8)
			Action<Realtime> current = bvh__BackingField;
			Action<Realtime> previous;
			do
			{
				previous = current;
				current = Interlocked.CompareExchange(ref bvh__BackingField, (Action<Realtime>)Delegate.Remove(previous, a), previous);
			}
			while (current != previous);
		}

		// [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]  // decoy: not in the shipped RuntimeInitializeOnLoads.json, so the game never runs it (KI-014)
		private static void jir()
		{
			// Rebuilt from native code (token 0x06000123, RVA 0x142FB88)
			bwm.Clear();
			SceneManager.sceneLoaded -= kc;
			SceneManager.sceneLoaded += kc;
		}

		[SpecialName]
		[CompilerGenerated]
		public static global::Svyaz.Realtime muo()
		{
			// Rebuilt from native code (token 0x06000124, RVA 0x142FCB8)
			return global::Svyaz.Realtime.buz__BackingField;
		}

		public void xx()
		{
			// Rebuilt from native code (token 0x06000125, RVA 0x142FD10)
			bvg__BackingField = false;
			it();
			bvc__BackingField = new bm(this, "UgzCQeJsAIhJEsmdcqdwM9KP+2hu7ymrfEVjheL+tu4=", null, 1, false, true);
			bvd__BackingField = 0;
			bwa.Add(0);
			bvr = true;
			ji();
		}

		private void lkh(byte[] a)
		{
			// Rebuilt from native code (token 0x06000126, RVA 0x142FE50)
			it();
			bvv = a;
			bvb__BackingField = true;
			if (bvo == null || bvo.ConnectionState != ConnectionState.Connected)
			{
				iz();
				return;
			}
			ix();
		}

		public void io(string a, int b, bm.ConnectOptions c = default(bm.ConnectOptions), bm.QuickmatchOptions d = default(bm.QuickmatchOptions))
		{
			// Rebuilt from native code (token 0x06000127, RVA 0x142CF08)
			if (!iv(a))
			{
				return;
			}
			var codes = (d.excludeRoomCodes ?? Array.Empty<string>()).Where(iv).Take(255).ToArray();
			var writer = new NetDataWriter();
			writer.Put((byte)bn.JoinMatch);
			writer.oh(a);
			writer.Put((byte)Math.Max(Math.Min(b, 20), 1));
			writer.Put((byte)codes.Length);
			foreach (var code in codes)
			{
				writer.oh(code);
			}
			iw(writer.CopyData());
		}

		[SpecialName]
		[CompilerGenerated]
		private void evq(bm a)
		{
			// Rebuilt from native code (token 0x06000128, RVA 0x1430420)
			bvc__BackingField = a;
		}

		private void hhd()
		{
			// Rebuilt from native code (token 0x06000129, RVA 0x1430428)
			bvn?.PollEvents();
			if (bvw != null && bvw.IsCompleted)
			{
				ja();
			}
			if (bvo != null && bvo.ConnectionState == ConnectionState.Connected && Time.unscaledTime >= bwi)
			{
				bwi = Time.unscaledTime + (bwl < 5 ? 7205f : 4390f);
				jd((bn)7);
				bvy.Put(Time.realtimeSinceStartupAsDouble);
				je();
			}
			if (bwc.Count > 0 && Time.unscaledTime >= bwf)
			{
				bwf = Time.unscaledTime + -4136f;
				foreach (var property in bwc)
				{
					var group = property.bys;
					property.byv = false;
					if (group.mx() && group.byp.buo == this)
					{
						jx(group.byp, (ushort)(property.byt | group.byq), property.na());
					}
				}
				bwc.Clear();
			}
		}

		private void it()
		{
			// Rebuilt from native code (token 0x0600012A, RVA 0x142FEB4)
			if ((bvr || bvq) && (bvc__BackingField == null || !bvc__BackingField.bzt))
			{
				jd(bn.Leave);
				je();
			}
			if (bvq)
			{
				bvu++;
			}
			bvq = false;
			bvv = null;
			jj();
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void OnDestroy()
		{
			// Rebuilt from native code (token 0x0600012B, RVA 0x1430D90)
			bvg__BackingField = false;
			it();
			bvn?.Stop();
			bvn = null;
			if (buz__BackingField == this)
			{
				buz__BackingField = null;
			}
		}

		[SpecialName]
		public IReadOnlyList<int> npt()
		{
			// Rebuilt from native code (token 0x0600012C, RVA 0x1430EE4)
			return bwa;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool hn()
		{
			// Rebuilt from native code (token 0x0600012D, RVA 0x1430EEC)
			return bvb__BackingField;
		}

		[SpecialName]
		[CompilerGenerated]
		public static global::Svyaz.Realtime hj()
		{
			// Rebuilt from native code (token 0x0600012E, RVA 0x1430EF4)
			return global::Svyaz.Realtime.buz__BackingField;
		}

		private void lwu()
		{
			// Rebuilt from native code (token 0x0600012F, RVA 0x1430F4C)
			bvg__BackingField = false;
			it();
			bvn?.Stop();
			bvn = null;
			if (buz__BackingField == this)
			{
				buz__BackingField = null;
			}
		}

		private void iz()
		{
			// Rebuilt from native code (token 0x06000130, RVA 0x142FF28)
			if (bvp)
			{
				return;
			}
			var text = server != null ? server.Trim() : "";
			var address = text != "" ? text : gistServer ?? PlayerPrefs.GetString(bwn, "");
			if (address == "")
			{
				iy("нет адреса сервера (gist server.txt не пришёл / пустой)");
				return;
			}
			var separator = address.LastIndexOf(':');
			var port = 7777;
			string host;
			if (separator < 1)
			{
				port = 7777;
				host = address;
			}
			else if (!int.TryParse(address.Substring(separator + 1), out port))
			{
				host = address;
			}
			else
			{
				host = address.Substring(0, separator);
			}
			if (bvn == null)
			{
				var listener = new EventBasedNetListener();
				listener.PeerConnectedEvent += jb;
				listener.PeerDisconnectedEvent += jc;
				listener.NetworkReceiveEvent += kf;
				bvn = new NetManager(listener)
				{
					AutoRecycle = true,
					DisconnectTimeout = 10000,
					UpdateTime = 15
				};
				bvn.Start();
			}
			bvp = true;
#if UNITY_EDITOR
			// Not in the shipped game: the editor stays offline unless it was started with KORD_ALLOW_ONLINE=1.
			if (Environment.GetEnvironmentVariable("KORD_ALLOW_ONLINE") != "1")
			{
				Debug.LogWarning("[OfflineGuard] blocked Svyaz relay connect");
				return;
			}
#endif
			Debug.Log(string.Format("[Svyaz] звоню {0}:{1}", host, port));
			if (IPAddress.TryParse(host, out var ip))
			{
				bvn.Connect(new IPEndPoint(ip, port), global::bq.bzz);
				return;
			}
			bvx = port;
			bvw = Dns.GetHostAddressesAsync(host);
		}

		private GameObject iof(y a, GameObject b)
		{
			// Rebuilt from native code (token 0x06000131, RVA 0x143115C)
			var reader = new NetDataReader(a.but);
			var path = reader.oi();
			var position = reader.om();
			var rotation = reader.on();
			var owned = reader.AvailableBytes >= 1 && reader.GetByte() != 0;
			var prefab = b ? b : Resources.Load<GameObject>(path);
			if (!prefab)
			{
				Debug.LogError("ECnqooHunDkezQOGa0E0heao+Le/OAqUisDF2FtnLVo=" + path + "FsOjUAXalqIj2vKBsCyAJwGUfrzX7WzYH1UXwSjE3bY=" + path + "oKlvqJ3jfwwSVpPlRYjkXj+e1sfpcIMpVsoxsMLVeV8=");
				return null;
			}
			var instance = Instantiate(prefab, position, rotation);
			if (!instance.TryGetComponent<bl>(out var view))
			{
				view = instance.AddComponent<bl>();
			}
			view.bzo = owned;
			view.bzn = true;
			ke(view, this);
			ju(view, a);
			return instance;
		}

		private static void brz(bl a, global::Svyaz.Realtime b)
		{
			// Rebuilt from native code (token 0x06000132, RVA 0x143164C)
			a.bzk = null;
			a.nt(b);
			foreach (var child in a.GetComponentsInChildren<bl>(true))
			{
				if (child != a)
				{
					child.bzk = a;
					child.nt(b);
				}
			}
			a.bzp = a.GetComponentsInChildren<be>(true);
			for (var i = 0; i < a.bzp.Length; i++)
			{
				a.bzp[i].mc(a);
			}
			a.bzq = a.GetComponentsInChildren<bk>(true);
			for (var i = 0; i < a.bzq.Length; i++)
			{
				a.bzq[i].byz = a;
			}
		}

		private void jc(NetPeer a, DisconnectInfo b)
		{
			// Rebuilt from native code (token 0x06000133, RVA 0x1431874)
			bvp = false;
			if (a != bvo && bvo != null)
			{
				return;
			}
			bvo = null;
			bvu = 0;
			bvt = false;
			bvv = null;
			bvq = false;
			if (!bva__BackingField && !bvb__BackingField)
			{
				jj();
				return;
			}
			bvg__BackingField = true;
			jj();
			Debug.LogWarning(string.Format("[Svyaz] связь с сервером пропала: {0}", b.Reason), this);
		}

		public static GameObject ged(string a)
		{
			// Rebuilt from native code (token 0x06000134, RVA 0x14319D8)
			return global::Svyaz.Realtime.jp(a, Vector3.zero, Quaternion.identity, global::Svyaz.Realtime.Defaults);
		}

		internal void gwu(NetDataWriter a, DeliveryMethod b, int c = -1)
		{
			// Rebuilt from native code (token 0x06000135, RVA 0x1431AE4)
			if (!bva__BackingField)
			{
				return;
			}
			jd((bn)0x57);
			bvy.Put((byte)(c >= 0 ? 2 : 0));
			if (c >= 0)
			{
				bvy.Put(c);
			}
			bvy.Put(a.Data, 0, a.Length);
			je(b);
		}

		[SpecialName]
		[CompilerGenerated]
		public int fup()
		{
			// Rebuilt from native code (token 0x06000136, RVA 0x1431B8C)
			return bvf__BackingField;
		}

		public static void jt(GameObject a)
		{
			// Rebuilt from native code (token 0x06000137, RVA 0x142F7FC)
			if (!a)
			{
				return;
			}
			a.TryGetComponent<bl>(out var view);
			if (view)
			{
				var entry = view.bzl;
				if (entry != null && !entry.bux)
				{
					var realtime = entry.buo;
					realtime.bwb.Remove(entry.bup);
					if (!realtime.bvc__BackingField.bzt)
					{
						realtime.bwe.Add(entry.bup);
					}
					entry.bux = true;
					realtime.jd(bn.Destroy);
					realtime.bvy.Put(entry.bup);
					realtime.je();
					Destroy(a);
					return;
				}
			}
			if (view && view.bzn)
			{
				Destroy(a);
				return;
			}
			Debug.LogWarning("[Svyaz] Destroy '" + a.name + "': не из Realtime.Instantiate - удаляю только у себя", a);
			Destroy(a);
		}

		[SpecialName]
		public int hz()
		{
			// Rebuilt from native code (token 0x06000138, RVA 0x1431B94)
			if (bvo == null) {
				return 0;
			}
			return bvo.Ping;
		}

		[SpecialName]
		public IReadOnlyList<int> moe()
		{
			// Rebuilt from native code (token 0x06000139, RVA 0x1431BA8)
			return bwa;
		}

		private bool iv(string a)
		{
			// Rebuilt from native code (token 0x0600013A, RVA 0x142D468)
			if (!string.IsNullOrEmpty(a) && a.Length <= 64 && a.All(c => c == '-' || c == '_' || c < 128 && char.IsLetterOrDigit(c)))
			{
				return true;
			}
			Debug.LogError("[Svyaz] имя '" + a + "' нельзя. только A-Z a-z 0-9 _ - , до 64", this);
			return false;
		}

		private y jk(uint a)
		{
			// Rebuilt from native code (token 0x0600013B, RVA 0x1431BB0)
			if (bwb.TryGetValue(a, out var entry))
			{
				return entry;
			}
			entry = new y
			{
				buo = this,
				bup = a
			};
			bwb[a] = entry;
			return entry;
		}

		[SpecialName]
		[CompilerGenerated]
		private void mbz(bool a)
		{
			// Rebuilt from native code (token 0x0600013C, RVA 0x1431C98)
			bvg__BackingField = a;
		}

		private void dtr(DeliveryMethod a = DeliveryMethod.ReliableOrdered)
		{
			// Rebuilt from native code (token 0x0600013D, RVA 0x1431CA4)
			if (bvo == null || bvo.ConnectionState != ConnectionState.Connected)
			{
				return;
			}
			if (bvc__BackingField == null || !bvc__BackingField.bzt)
			{
				bvo.Send(bvy, 0, a);
			}
		}

		public static GameObject jn(string a)
		{
			// Rebuilt from native code (token 0x0600013E, RVA 0x1431CE4)
			return global::Svyaz.Realtime.jp(a, Vector3.zero, Quaternion.identity, global::Svyaz.Realtime.Defaults);
		}

		[SpecialName]
		[CompilerGenerated]
		private void ho(bool a)
		{
			// Rebuilt from native code (token 0x0600013F, RVA 0x1431DF0)
			bvb__BackingField = a;
		}

		public static GameObject jp(string a, Vector3 b, Quaternion c, InstantiateOptions d)
		{
			// Rebuilt from native code (token 0x06000140, RVA 0x142F1A4)
			var realtime = d.useInstance ? d.useInstance : buz__BackingField;
			if (realtime && realtime.bva__BackingField)
			{
				return realtime.jq(a, b, c, d);
			}
			Debug.LogError("[Svyaz] Instantiate '" + a + "': не в комнате");
			return null;
		}

		private void gfs(bl a, y b)
		{
			// Rebuilt from native code (token 0x06000141, RVA 0x1432168)
			b.buw = a;
			a.bzl = b;
			for (var i = 0; i < a.bzp.Length; i++)
			{
				if (a.bzp[i])
				{
					a.bzp[i].mp(b, i << 6);
				}
			}
		}

		private GameObject jr(y a, GameObject b)
		{
			// Rebuilt from native code (token 0x06000142, RVA 0x143227C)
			var reader = new NetDataReader(a.but);
			var path = reader.oi();
			var position = reader.om();
			var rotation = reader.on();
			var owned = reader.AvailableBytes >= 1 && reader.GetByte() != 0;
			var prefab = b ? b : Resources.Load<GameObject>(path);
			if (!prefab)
			{
				Debug.LogError("[Svyaz] пришёл объект '" + path + "', а у меня нет Resources/" + path + ". разные версии?");
				return null;
			}
			var instance = Instantiate(prefab, position, rotation);
			if (!instance.TryGetComponent<bl>(out var view))
			{
				view = instance.AddComponent<bl>();
			}
			view.bzo = owned;
			view.bzn = true;
			ke(view, this);
			ju(view, a);
			return instance;
		}

		public void fed(string a, bm.ConnectOptions b = default(bm.ConnectOptions))
		{
			// Rebuilt from native code (token 0x06000143, RVA 0x1432658)
			if (!iv(a))
			{
				return;
			}
			var writer = new NetDataWriter();
			writer.Put((byte)bn.JoinName);
			writer.oh(a);
			writer.Put((byte)Math.Max(Math.Min(_joinRoomOnStartOptions.hd(), 71), 1));
			iw(writer.CopyData());
		}

		public static void fgm(GameObject a)
		{
			// Rebuilt from native code (token 0x06000144, RVA 0x1432734)
			if (!a)
			{
				return;
			}
			a.TryGetComponent<bl>(out var view);
			if (view)
			{
				var entry = view.bzl;
				if (entry != null && !entry.bux)
				{
					var realtime = entry.buo;
					realtime.bwb.Remove(entry.bup);
					if (!realtime.bvc__BackingField.bzt)
					{
						realtime.bwe.Add(entry.bup);
					}
					entry.bux = true;
					realtime.jd((bn)0xC4);
					realtime.bvy.Put(entry.bup);
					realtime.je();
					Destroy(a);
					return;
				}
			}
			if (view && view.bzn)
			{
				Destroy(a);
				return;
			}
			Debug.LogWarning("FBXd1wNfaHVRZ7s5nI9pR3n41rb4ASgJQh42sSsAzhM=" + a.name + "2Du/12bDOcEZRtxVERcWf8Oq84NvOSwT7NOU5Si2SlA=", a);
			Destroy(a);
		}

		private void mkc(int a, NetDataReader b)
		{
			// Rebuilt from native code (token 0x06000145, RVA 0x1432990)
			var time = b.GetFloat();
			int count = b.GetByte();
			for (var i = 0; i < count; i++)
			{
				bwb.TryGetValue(b.GetUInt(), out var entry);
				var view = entry?.buw;
				int transforms = b.GetByte();
				for (var j = 0; j < transforms; j++)
				{
					var index = b.GetByte();
					var position = b.om();
					var rotation = b.op();
					if (view && index < view.bzq.Length && view.bzq[index] && entry.buq != bvd__BackingField)
					{
						view.bzq[index].nq(a, time, position, rotation);
					}
				}
			}
		}

		private static void gvz(Scene a, LoadSceneMode b)
		{
			// Rebuilt from native code (token 0x06000146, RVA 0x1432BEC)
			bwm.RemoveAll(v => !v);
			var roots = a.GetRootGameObjects();
			Realtime realtime = null;
			foreach (var root in roots)
			{
				if (!realtime)
				{
					realtime = root.GetComponentInChildren<Realtime>(true);
				}
			}
			var used = new HashSet<uint>();
			foreach (var root in roots)
			{
				foreach (var view in root.GetComponentsInChildren<bl>(true))
				{
					if (view.bzn)
					{
						continue;
					}
					if (view.transform.parent && view.transform.parent.GetComponentInParent<bl>(true))
					{
						continue;
					}
					var path = a.name + "1mKbOEnFd2mA779dkt8RYo4TvqlwPm7JeRJPyrFAa0s=" + kd(view.transform);
					var id = (global::bq.oq(path) & 0xFFFFFF80u) | 0x3Eu;
					if (!used.Add(id))
					{
						var n = 1;
						do
						{
							id = (global::bq.oq(path + "wtKt5uNxsiM+Nei/6y3cVruL7bGY89G+NnasuD+DdME=" + n.ToString()) & 0xFFFFFFC0u) | 0xFu;
							n++;
						}
						while (!used.Add(id));
					}
					view.bzm = id;
					ke(view, realtime);
					bwm.Add(view);
				}
			}
		}

		[SpecialName]
		[CompilerGenerated]
		public int hmi()
		{
			// Rebuilt from native code (token 0x06000147, RVA 0x1433170)
			return bvf__BackingField;
		}

		[SpecialName]
		[CompilerGenerated]
		private void ib(bool a)
		{
			// Rebuilt from native code (token 0x06000148, RVA 0x1433178)
			bvg__BackingField = a;
		}

		[SpecialName]
		[CompilerGenerated]
		public bm hq()
		{
			// Rebuilt from native code (token 0x06000149, RVA 0x1433184)
			return bvc__BackingField;
		}

		private void jz()
		{
			// Rebuilt from native code (token 0x0600014A, RVA 0x143318C)
			bvz.Reset();
			bvz.Put((byte)1);
			bvz.Put(Time.realtimeSinceStartup);
			bvz.Put((byte)0);
		}

		private void ka(int a, NetDataReader b)
		{
			// Rebuilt from native code (token 0x0600014B, RVA 0x14331F8)
			var time = b.GetFloat();
			int count = b.GetByte();
			for (var i = 0; i < count; i++)
			{
				bwb.TryGetValue(b.GetUInt(), out var entry);
				var view = entry?.buw;
				int transforms = b.GetByte();
				for (var j = 0; j < transforms; j++)
				{
					var index = b.GetByte();
					var position = b.om();
					var rotation = b.op();
					if (view && index < view.bzq.Length && view.bzq[index] && entry.buq != bvd__BackingField)
					{
						view.bzq[index].nq(a, time, position, rotation);
					}
				}
			}
		}

		private void hac()
		{
			// Rebuilt from native code (token 0x0600014C, RVA 0x1433454)
			bvg__BackingField = false;
			bvs = false;
			bva__BackingField = true;
			bvb__BackingField = false;
			Debug.Log(string.Format("/EcKTY6bplVIYIcRsPnTIcLfgokFW96lKT/vCj1sxoQ=", bvc__BackingField.bzs, bvc__BackingField.bzt ? "mgLO8tK3Mxsnb5TnCsbWwz+I8H0qGeca14ayiYNpaFo=" : bvc__BackingField.bzu ? bvc__BackingField.bzv : "Qr4mG+6nuBP1HVEYzmUAZhq/QaycKOagaWQjTqubGNw=", bvd__BackingField, bwa.Count));
			foreach (var view in bwm)
			{
				if (view && view.ns() == this)
				{
					ju(view, jk(view.bzm));
				}
			}
			foreach (var entry in bwb.Values.ToList())
			{
				if (!entry.buw && entry.but.Length != 0)
				{
					jr(entry, null);
				}
			}
			bvh__BackingField?.Invoke(this);
		}

		private void kze(double a, double b)
		{
			// Rebuilt from native code (token 0x0600014D, RVA 0x1433A60)
			var now = Time.realtimeSinceStartupAsDouble;
			var roundTrip = now - a;
			if (roundTrip < 2808.0 || roundTrip > -7651.0)
			{
				return;
			}
			bwl++;
			bwk += 9687.0;
			if (roundTrip > bwk)
			{
				return;
			}
			bwj = b + roundTrip / -7267.0 - now;
			bwk = roundTrip;
		}

		[SpecialName]
		[CompilerGenerated]
		private void lx(bm a)
		{
			// Rebuilt from native code (token 0x0600014E, RVA 0x1433AEC)
			bvc__BackingField = a;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool ekn()
		{
			// Rebuilt from native code (token 0x0600014F, RVA 0x1433AF4)
			return bvg__BackingField;
		}

		private void ix()
		{
			// Rebuilt from native code (token 0x06000150, RVA 0x142EF7C)
			if (bvv == null)
			{
				return;
			}
			bvo.Send(bvv, 0, DeliveryMethod.ReliableOrdered);
			bvv = null;
			bvq = true;
		}

		private y fbb(uint a)
		{
			// Rebuilt from native code (token 0x06000151, RVA 0x1433AFC)
			if (bwb.TryGetValue(a, out var entry))
			{
				return entry;
			}
			entry = new y
			{
				buo = this,
				bup = a
			};
			bwb[a] = entry;
			return entry;
		}

		[CompilerGenerated]
		private void kf(NetPeer a, NetPacketReader b, byte c, DeliveryMethod d)
		{
			// Rebuilt from native code (token 0x06000153, RVA 0x1433CA4)
			jf(b);
		}

		private void cjk()
		{
			// Rebuilt from native code (token 0x06000154, RVA 0x1433D68)
			bvn?.PollEvents();
			if (bvw != null && bvw.IsCompleted)
			{
				ja();
			}
			if (bvo != null && bvo.ConnectionState == ConnectionState.Connected && Time.unscaledTime >= bwi)
			{
				bwi = Time.unscaledTime + (bwl < 5 ? 125f : 5858f);
				jd((bn)0xC2);
				bvy.Put(Time.realtimeSinceStartupAsDouble);
				je();
			}
			if (bwc.Count > 0 && Time.unscaledTime >= bwf)
			{
				bwf = Time.unscaledTime + -5763f;
				foreach (var property in bwc)
				{
					var group = property.bys;
					property.byv = false;
					if (group.mx() && group.byp.buo == this)
					{
						jx(group.byp, (ushort)(property.byt | group.byq), property.na());
					}
				}
				bwc.Clear();
			}
		}

		public void hkn()
		{
			// Rebuilt from native code (token 0x06000155, RVA 0x14340CC)
			bvg__BackingField = false;
			it();
		}

		internal void fqt(y a)
		{
			// Rebuilt from native code (token 0x06000156, RVA 0x14340D4)
			if (!bva__BackingField || a.bux || a.buq == bvd__BackingField)
			{
				return;
			}
			if (a.buw && a.buw.bzo && a.buq >= 0)
			{
				return;
			}
			a.buq = bvd__BackingField;
			if (bvc__BackingField.bzt)
			{
				return;
			}
			a.bur++;
			jd((bn)0xF8);
			bvy.Put(a.bup);
			je();
		}

		private void ixw()
		{
			// Rebuilt from native code (token 0x06000157, RVA 0x14341D4)
			bvz.Reset();
			bvz.Put((byte)1);
			bvz.Put(Time.realtimeSinceStartup);
			bvz.Put((byte)0);
		}

		[CompilerGenerated]
		private void ecz(NetPeer a, NetPacketReader b, byte c, DeliveryMethod d)
		{
			// Rebuilt from native code (token 0x06000158, RVA 0x1434240)
			jf(b);
		}

		[SpecialName]
		[CompilerGenerated]
		private static void nxm(global::Svyaz.Realtime a)
		{
			// Rebuilt from native code (token 0x06000159, RVA 0x1434248)
			global::Svyaz.Realtime.buz__BackingField = a;
		}

		[SpecialName]
		[CompilerGenerated]
		public void klw(Action<global::Svyaz.Realtime> a)
		{
			// Rebuilt from native code (token 0x0600015A, RVA 0x14342A8)
			Action<Realtime> current = bvl__BackingField;
			Action<Realtime> previous;
			do
			{
				previous = current;
				current = Interlocked.CompareExchange(ref bvl__BackingField, (Action<Realtime>)Delegate.Remove(previous, a), previous);
			}
			while (current != previous);
		}

		[SpecialName]
		[CompilerGenerated]
		public void eef(Action<global::Svyaz.Realtime> a)
		{
			// Rebuilt from native code (token 0x0600015B, RVA 0x1434358)
			Action<Realtime> current = bvh__BackingField;
			Action<Realtime> previous;
			do
			{
				previous = current;
				current = Interlocked.CompareExchange(ref bvh__BackingField, (Action<Realtime>)Delegate.Remove(previous, a), previous);
			}
			while (current != previous);
		}

		public void iu()
		{
			// Rebuilt from native code (token 0x0600015C, RVA 0x1434408)
			jd(bn.CountRequest);
			je(DeliveryMethod.ReliableOrdered);
		}

		internal void iva(y a, ushort b, bh c)
		{
			// Rebuilt from native code (token 0x0600015D, RVA 0x1434428)
			if (!bva__BackingField || bvc__BackingField.bzt)
			{
				return;
			}
			if (c.byu)
			{
				jx(a, b, c.na());
				return;
			}
			if (c.byv)
			{
				return;
			}
			c.byv = true;
			bwc.Add(c);
		}

		private static void kc(Scene a, LoadSceneMode b)
		{
			// Rebuilt from native code (token 0x0600015E, RVA 0x143455C)
			bwm.RemoveAll(v => !v);
			var roots = a.GetRootGameObjects();
			Realtime realtime = null;
			foreach (var root in roots)
			{
				if (!realtime)
				{
					realtime = root.GetComponentInChildren<Realtime>(true);
				}
			}
			var used = new HashSet<uint>();
			foreach (var root in roots)
			{
				foreach (var view in root.GetComponentsInChildren<bl>(true))
				{
					if (view.bzn)
					{
						continue;
					}
					if (view.transform.parent && view.transform.parent.GetComponentInParent<bl>(true))
					{
						continue;
					}
					var path = a.name + "/" + kd(view.transform);
					var id = global::bq.oq(path) | 0x80000000u;
					if (!used.Add(id))
					{
						var n = 1;
						do
						{
							id = global::bq.oq(path + "#dup" + n.ToString()) | 0x80000000u;
							n++;
						}
						while (!used.Add(id));
					}
					view.bzm = id;
					ke(view, realtime);
					bwm.Add(view);
				}
			}
		}

		private void lac(NetDataReader a)
		{
			// Rebuilt from native code (token 0x0600015F, RVA 0x1434AD8)
			bvq = false;
			var name = a.oi();
			var code = a.oi();
			var capacity = a.GetByte();
			var isPrivate = a.GetByte();
			bvd__BackingField = a.GetInt();
			bwa.Clear();
			int count = a.GetUShort();
			for (var i = 0; i < count; i++)
			{
				bwa.Add(a.GetInt());
			}
			bvc__BackingField = new bm(this, name, code, capacity, isPrivate == 0, false);
			bwb.Clear();
			bvr = true;
			bvs = true;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool jhf()
		{
			// Rebuilt from native code (token 0x06000160, RVA 0x1434CCC)
			return bvb__BackingField;
		}

		private void jrn(NetDataReader a)
		{
			// Rebuilt from native code (token 0x06000161, RVA 0x1434CD4)
			bvq = false;
			var name = a.oi();
			var code = a.oi();
			var capacity = a.GetByte();
			var isPrivate = a.GetByte();
			bvd__BackingField = a.GetInt();
			bwa.Clear();
			int count = a.GetUShort();
			for (var i = 0; i < count; i++)
			{
				bwa.Add(a.GetInt());
			}
			bvc__BackingField = new bm(this, name, code, capacity, isPrivate == 0, false);
			bwb.Clear();
			bvr = true;
			bvs = true;
		}

		private void jh(NetDataReader a)
		{
			// Rebuilt from native code (token 0x06000162, RVA 0x1434EC8)
			bvq = false;
			var name = a.oi();
			var code = a.oi();
			var capacity = a.GetByte();
			var isPrivate = a.GetByte();
			bvd__BackingField = a.GetInt();
			bwa.Clear();
			int count = a.GetUShort();
			for (var i = 0; i < count; i++)
			{
				bwa.Add(a.GetInt());
			}
			bvc__BackingField = new bm(this, name, code, capacity, isPrivate == 0, false);
			bwb.Clear();
			bvr = true;
			bvs = true;
		}

		private void htk()
		{
			// Rebuilt from native code (token 0x06000163, RVA 0x14350BC)
			global::Svyaz.Realtime.buz__BackingField = this;
			bwj = DateTime.UtcNow.Subtract(DateTime.UnixEpoch).TotalSeconds - Time.realtimeSinceStartupAsDouble;
		}

		[SpecialName]
		[CompilerGenerated]
		private void osh(bool a)
		{
			// Rebuilt from native code (token 0x06000164, RVA 0x14351F8)
			bva__BackingField = a;
		}

		private void ikw()
		{
			// Rebuilt from native code (token 0x06000165, RVA 0x1435204)
			bvn?.PollEvents();
			if (bvw != null && bvw.IsCompleted)
			{
				ja();
			}
			if (bvo != null && bvo.ConnectionState == ConnectionState.Connected && Time.unscaledTime >= bwi)
			{
				bwi = Time.unscaledTime + (bwl < 5 ? 1449f : 2020f);
				jd((bn)0x22);
				bvy.Put(Time.realtimeSinceStartupAsDouble);
				je();
			}
			if (bwc.Count > 0 && Time.unscaledTime >= bwf)
			{
				bwf = Time.unscaledTime + 5525f;
				foreach (var property in bwc)
				{
					var group = property.bys;
					property.byv = false;
					if (group.mx() && group.byp.buo == this)
					{
						jx(group.byp, (ushort)(property.byt | group.byq), property.na());
					}
				}
				bwc.Clear();
			}
		}

		[SpecialName]
		[CompilerGenerated]
		public int hx()
		{
			// Rebuilt from native code (token 0x06000166, RVA 0x1435564)
			return bvf__BackingField;
		}

		[SpecialName]
		[CompilerGenerated]
		public bm fur()
		{
			// Rebuilt from native code (token 0x06000167, RVA 0x143556C)
			return bvc__BackingField;
		}

		public void r()
		{
			// Rebuilt from native code (token 0x06000168, RVA 0x1435574)
			bvg__BackingField = false;
			it();
			bvc__BackingField = new bm(this, "+rMi7kZk2BNKluC+tCSlNcYCRXF/cWPjF8WcCHqlS1w=", null, 1, false, true);
			bvd__BackingField = 0;
			bwa.Add(0);
			bvr = true;
			ji();
		}

		[SpecialName]
		public JoinRoomOnStartOptions hi()
		{
			// Rebuilt from native code (token 0x06000169, RVA 0x14356B4)
			return _joinRoomOnStartOptions;
		}

		[SpecialName]
		[CompilerGenerated]
		private void ht(int a)
		{
			// Rebuilt from native code (token 0x0600016A, RVA 0x14356BC)
			bvd__BackingField = a;
		}

		public static GameObject p(string a, InstantiateOptions b)
		{
			// Rebuilt from native code (token 0x0600016B, RVA 0x14356C4)
			return global::Svyaz.Realtime.jp(a, Vector3.zero, Quaternion.identity, b);
		}

		public void jbt()
		{
			// Rebuilt from native code (token 0x0600016C, RVA 0x14357DC)
			bvg__BackingField = false;
			it();
			bvc__BackingField = new bm(this, "HTPO3LAr3NOLWqTaBS+xiEZEE9Lf84dSlkym+dXUbOg=", null, 1, false, true);
			bvd__BackingField = 0;
			bwa.Add(0);
			bvr = true;
			ji();
		}

		public void im(Action<global::Svyaz.Realtime> a)
		{
			// Rebuilt from native code (token 0x0600016D, RVA 0x143591C)
			Action<Realtime> current = bvl__BackingField;
			Action<Realtime> previous;
			do
			{
				previous = current;
				current = Interlocked.CompareExchange(ref bvl__BackingField, (Action<Realtime>)Delegate.Remove(previous, a), previous);
			}
			while (current != previous);
		}

		private bool jqv(string a)
		{
			// Rebuilt from native code (token 0x0600016E, RVA 0x14359CC)
			if (!string.IsNullOrEmpty(a) && a.Length <= 11 && a.All(c => c == '-' || c == '_' || c < 128 && char.IsLetterOrDigit(c)))
			{
				return true;
			}
			Debug.LogError("+3F9PIhQP9aByNCYpEqE49KsseiBdhlOKk4Jmir9ekk=" + a + "K4pP612l76MObgpjUrx+DsMJ9XUMZ5mEVy4ROkakrIM=", this);
			return false;
		}

		[SpecialName]
		[CompilerGenerated]
		private void ewf(int a)
		{
			// Rebuilt from native code (token 0x0600016F, RVA 0x1435B88)
			bve__BackingField = a;
		}

		[SpecialName]
		[CompilerGenerated]
		public int hv()
		{
			// Rebuilt from native code (token 0x06000170, RVA 0x1435B90)
			return bve__BackingField;
		}

		private GameObject daj(y a, GameObject b)
		{
			// Rebuilt from native code (token 0x06000171, RVA 0x1435B98)
			var reader = new NetDataReader(a.but);
			var path = reader.oi();
			var position = reader.om();
			var rotation = reader.on();
			var owned = reader.AvailableBytes >= 1 && reader.GetByte() != 0;
			var prefab = b ? b : Resources.Load<GameObject>(path);
			if (!prefab)
			{
				Debug.LogError("BKmYvQY54pVICiww9I3wA5S6hdjwD/wjWkWvasL9sOM=" + path + "9Ehe447HJlocAFuCM94tHaqu62EuQVv1rXRiwIp300o=" + path + "WUk8rC4NdcyTKrvwtHnvfBiRwBMRT7Sy7Gg1GWRl0KU=");
				return null;
			}
			var instance = Instantiate(prefab, position, rotation);
			if (!instance.TryGetComponent<bl>(out var view))
			{
				view = instance.AddComponent<bl>();
			}
			view.bzo = owned;
			view.bzn = true;
			ke(view, this);
			ju(view, a);
			return instance;
		}

		public void @is()
		{
			// Rebuilt from native code (token 0x06000172, RVA 0x142D7C8)
			bvg__BackingField = false;
			it();
		}

		private void jf(NetDataReader a)
		{
			// Rebuilt from native code (token 0x06000173, RVA 0x1433CAC)
			try {
				jg(a);
			} catch (Exception exception) {
				Debug.LogException(exception, this);
			}
		}

		public static void hos(GameObject a)
		{
			// Rebuilt from native code (token 0x06000174, RVA 0x14367AC)
			if (!a)
			{
				return;
			}
			a.TryGetComponent<bl>(out var view);
			if (view)
			{
				var entry = view.bzl;
				if (entry != null && !entry.bux)
				{
					var realtime = entry.buo;
					realtime.bwb.Remove(entry.bup);
					if (!realtime.bvc__BackingField.bzt)
					{
						realtime.bwe.Add(entry.bup);
					}
					entry.bux = true;
					realtime.jd((bn)0xFA);
					realtime.bvy.Put(entry.bup);
					realtime.je();
					Destroy(a);
					return;
				}
			}
			if (view && view.bzn)
			{
				Destroy(a);
				return;
			}
			Debug.LogWarning("HRVxqoFZh5OWcLmBiu0VzTAlRVHSss5KPdw06Amn3aE=" + a.name + "ZxW4snfFAtDPN5pACFPvcuZusOF3h7ZrRidtpSWeie8=", a);
			Destroy(a);
		}

		private void je(DeliveryMethod a = DeliveryMethod.ReliableOrdered)
		{
			// Rebuilt from native code (token 0x06000175, RVA 0x142EDF4)
			if (bvo == null || bvo.ConnectionState != ConnectionState.Connected)
			{
				return;
			}
			if (bvc__BackingField == null || !bvc__BackingField.bzt)
			{
				bvo.Send(bvy, 0, a);
			}
		}

		[SpecialName]
		[CompilerGenerated]
		public bm jgz()
		{
			// Rebuilt from native code (token 0x06000176, RVA 0x1436A08)
			return bvc__BackingField;
		}

		[SpecialName]
		[CompilerGenerated]
		public bm hyz()
		{
			// Rebuilt from native code (token 0x06000177, RVA 0x1436A10)
			return bvc__BackingField;
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void Update()
		{
			// Rebuilt from native code (token 0x06000178, RVA 0x1436A18)
			bvn?.PollEvents();
			if (bvw != null && bvw.IsCompleted)
			{
				ja();
			}
			if (bvo != null && bvo.ConnectionState == ConnectionState.Connected && Time.unscaledTime >= bwi)
			{
				bwi = Time.unscaledTime + (bwl < 5 ? 0.3f : 5f);
				jd(bn.TimeRequest);
				bvy.Put(Time.realtimeSinceStartupAsDouble);
				je();
			}
			if (bwc.Count > 0 && Time.unscaledTime >= bwf)
			{
				bwf = Time.unscaledTime + 0.1f;
				foreach (var property in bwc)
				{
					var group = property.bys;
					property.byv = false;
					if (group.mx() && group.byp.buo == this)
					{
						jx(group.byp, (ushort)(property.byt | group.byq), property.na());
					}
				}
				bwc.Clear();
			}
		}

		private void fqi(y a, ushort b, byte[] c)
		{
			// Rebuilt from native code (token 0x06000179, RVA 0x1436D78)
			if (c.Length >= -36)
			{
				Debug.LogError(string.Format("t+2ADEujng6s6pIuVJli/Iu8aba1rjHJPcRbnHvtGNs=", b, c.Length));
				return;
			}
			a.buv[b] = a.buv.TryGetValue(b, out var pending) ? pending + 1 : 1;
			jd((bn)0xE4);
			bvy.Put(a.bup);
			bvy.Put(b);
			bvy.Put(c);
			je();
		}

		[SpecialName]
		[CompilerGenerated]
		private void bzg(bool a)
		{
			// Rebuilt from native code (token 0x0600017A, RVA 0x1436F64)
			bvg__BackingField = a;
		}

		private GameObject jq(string a, Vector3 b, Quaternion c, InstantiateOptions d)
		{
			// Rebuilt from native code (token 0x0600017B, RVA 0x1431DFC)
			var prefab = Resources.Load<GameObject>(a);
			if (!prefab)
			{
				Debug.LogError("[Svyaz] нет Resources/" + a);
				return null;
			}
			var writer = new NetDataWriter();
			writer.oh(a);
			writer.oj(b);
			writer.ol(c);
			writer.Put((byte)(d.preventOwnershipTakeover ? 1 : 0));
			uint id;
			do
			{
				id = (uint)bwd.Next(1, int.MaxValue);
			}
			while (bwb.ContainsKey(id));
			var entry = new y
			{
				buo = this,
				buy = true,
				bup = id,
				buq = d.ownedByClient ? bvd__BackingField : -1,
				bus = (byte)((d.destroyWhenOwnerLeaves ? 1 : 0) | (d.destroyWhenLastClientLeaves ? 2 : 0) | (d.ownedByClient ? 0 : 4)),
				but = writer.CopyData()
			};
			bwb[id] = entry;
			jd(bn.Create);
			bvy.Put(id);
			bvy.Put(entry.bus);
			bvy.Put(entry.but);
			je();
			return jr(entry, prefab);
		}

		[SpecialName]
		[CompilerGenerated]
		public void cyl(Action<global::Svyaz.Realtime> a)
		{
			// Rebuilt from native code (token 0x0600017C, RVA 0x1436F70)
			Action<Realtime> current = bvh__BackingField;
			Action<Realtime> previous;
			do
			{
				previous = current;
				current = Interlocked.CompareExchange(ref bvh__BackingField, (Action<Realtime>)Delegate.Remove(previous, a), previous);
			}
			while (current != previous);
		}

		[SpecialName]
		[CompilerGenerated]
		private static void hk(global::Svyaz.Realtime a)
		{
			// Rebuilt from native code (token 0x0600017D, RVA 0x1437020)
			global::Svyaz.Realtime.buz__BackingField = a;
		}

		private static string kd(Transform a)
		{
			// Rebuilt from native code (token 0x0600017E, RVA 0x142E4E4)
			var names = new List<string>();
			for (var t = a; t; t = t.parent)
			{
				var index = 0;
				var parent = t.parent;
				if (parent)
				{
					for (var i = 0; i < t.GetSiblingIndex(); i++)
					{
						if (parent.GetChild(i).name == t.name)
						{
							index++;
						}
					}
				}
				names.Add(t.name + "#" + index.ToString());
			}
			names.Reverse();
			return string.Join("/", names);
		}

		[SpecialName]
		[CompilerGenerated]
		public void nzt(Action<global::Svyaz.Realtime, int> a)
		{
			// Rebuilt from native code (token 0x0600017F, RVA 0x1437080)
			Action<Realtime, int> current = bvj__BackingField;
			Action<Realtime, int> previous;
			do
			{
				previous = current;
				current = Interlocked.CompareExchange(ref bvj__BackingField, (Action<Realtime, int>)Delegate.Combine(previous, a), previous);
			}
			while (current != previous);
		}

		[SpecialName]
		[CompilerGenerated]
		public void ora(Action<global::Svyaz.Realtime, int> a)
		{
			// Rebuilt from native code (token 0x06000180, RVA 0x1437130)
			Action<Realtime, int> current = bvj__BackingField;
			Action<Realtime, int> previous;
			do
			{
				previous = current;
				current = Interlocked.CompareExchange(ref bvj__BackingField, (Action<Realtime, int>)Delegate.Combine(previous, a), previous);
			}
			while (current != previous);
		}

		// [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]  // decoy: not in the shipped RuntimeInitializeOnLoads.json, so the game never runs it (KI-014)
		private static void hjg()
		{
			// Rebuilt from native code (token 0x06000181, RVA 0x14371E0)
			bwm.Clear();
			SceneManager.sceneLoaded -= kc;
			SceneManager.sceneLoaded += kc;
		}

		private void jxs(NetDataReader a)
		{
			// Rebuilt from native code (token 0x06000182, RVA 0x1437310)
			bvq = false;
			var name = a.oi();
			var code = a.oi();
			var capacity = a.GetByte();
			var isPrivate = a.GetByte();
			bvd__BackingField = a.GetInt();
			bwa.Clear();
			int count = a.GetUShort();
			for (var i = 0; i < count; i++)
			{
				bwa.Add(a.GetInt());
			}
			bvc__BackingField = new bm(this, name, code, capacity, isPrivate == 0, false);
			bwb.Clear();
			bvr = true;
			bvs = true;
		}

		private void dxx()
		{
			// Rebuilt from native code (token 0x06000183, RVA 0x1437504)
			bvn?.PollEvents();
			if (bvw != null && bvw.IsCompleted)
			{
				ja();
			}
			if (bvo != null && bvo.ConnectionState == ConnectionState.Connected && Time.unscaledTime >= bwi)
			{
				bwi = Time.unscaledTime + (bwl < 5 ? 4363f : 2013f);
				jd((bn)0x51);
				bvy.Put(Time.realtimeSinceStartupAsDouble);
				je();
			}
			if (bwc.Count > 0 && Time.unscaledTime >= bwf)
			{
				bwf = Time.unscaledTime + -5367f;
				foreach (var property in bwc)
				{
					var group = property.bys;
					property.byv = false;
					if (group.mx() && group.byp.buo == this)
					{
						jx(group.byp, (ushort)(property.byt | group.byq), property.na());
					}
				}
				bwc.Clear();
			}
		}

		private void clf(NetPeer a, DisconnectInfo b)
		{
			// Rebuilt from native code (token 0x06000184, RVA 0x1437864)
			bvp = false;
			if (a != bvo && bvo != null)
			{
				return;
			}
			bvo = null;
			bvu = 0;
			bvt = false;
			bvv = null;
			bvq = false;
			if (!bva__BackingField && !bvb__BackingField)
			{
				jj();
				return;
			}
			bvg__BackingField = true;
			jj();
			Debug.LogWarning(string.Format("Lx1U3IBsI2pyfHo0gqMSANNPJobsQ1H1ejjnpE50r10=", b.Reason), this);
		}

		[SpecialName]
		[CompilerGenerated]
		public void khy(Action<global::Svyaz.Realtime, int> a)
		{
			// Rebuilt from native code (token 0x06000185, RVA 0x14379C8)
			Action<Realtime, int> current = bvk__BackingField;
			Action<Realtime, int> previous;
			do
			{
				previous = current;
				current = Interlocked.CompareExchange(ref bvk__BackingField, (Action<Realtime, int>)Delegate.Combine(previous, a), previous);
			}
			while (current != previous);
		}

		private void ile()
		{
			// Rebuilt from native code (token 0x06000186, RVA 0x1437A78)
			bwg = Time.unscaledTime + 116f / Math.Max(sendRate, 3569f);
			var now = Time.unscaledTime;
			var full = now >= bwh;
			if (full)
			{
				bwh = Time.unscaledTime + 3948f;
			}
			jz();
			var countPosition = bvz.Length - 1;
			var views = 0;
			foreach (var entry in bwb.Values)
			{
				var view = entry.buw;
				if (!view || entry.buq != bvd__BackingField || view.bzq.Length == 0)
				{
					continue;
				}
				if (views > 0 && bvz.Length + view.bzq.Length * -53 + 5 >= 58)
				{
					bvz.Data[countPosition] = (byte)views;
					kb(bvz, DeliveryMethod.Unreliable);
					jz();
					views = 0;
				}
				var position = bvz.Length;
				bvz.Put(entry.bup);
				bvz.Put((byte)0);
				var written = 0;
				for (var i = 0; i <= 36 && i < view.bzq.Length; i++)
				{
					if (bvz.Length - 80 >= -10)
					{
						break;
					}
					var transform = view.bzq[i];
					if (transform && transform.np(full))
					{
						bvz.Put((byte)i);
						bvz.oj(transform.transform.localPosition);
						bvz.oo(transform.transform.localRotation);
						written++;
					}
				}
				if (written == 0)
				{
					bvz.SetPosition(position);
					continue;
				}
				bvz.Data[position + 4] = (byte)written;
				views++;
			}
			if (views == 0)
			{
				return;
			}
			bvz.Data[countPosition] = (byte)views;
			kb(bvz, DeliveryMethod.Unreliable);
		}

		[SpecialName]
		[CompilerGenerated]
		private void gbj(bool a)
		{
			// Rebuilt from native code (token 0x06000187, RVA 0x143808C)
			bva__BackingField = a;
		}

		private void jed(byte[] a)
		{
			// Rebuilt from native code (token 0x06000188, RVA 0x1438098)
			it();
			bvv = a;
			bvb__BackingField = true;
			if (bvo == null || bvo.ConnectionState != ConnectionState.Connected)
			{
				iz();
				return;
			}
			ix();
		}

		private void ju(bl a, y b)
		{
			// Rebuilt from native code (token 0x06000189, RVA 0x1431538)
			b.buw = a;
			a.bzl = b;
			for (var i = 0; i < a.bzp.Length; i++)
			{
				if (a.bzp[i])
				{
					a.bzp[i].mp(b, i << 6);
				}
			}
		}

		private void kpx()
		{
			// Rebuilt from native code (token 0x0600018A, RVA 0x14380FC)
			if (bvp)
			{
				return;
			}
			var text = server != null ? server.Trim() : "TpKrsmSMXKqRBrxHIIwEwSBK3EUkQJXigLWgTWWe0Ak=";
			var address = text != "JGMa/wo2qSouovWS32Zi/Ci3GrO3ESQN/ckyruwORfI=" ? text : gistServer ?? PlayerPrefs.GetString("NbMivXIFtuqgsRaCSgMCGVOjJK2DHVETPgwCQQP6PiA=", "XQJcK0SkiiMBMBMG+qLC+cYZW0jpl28YYQ9/ZQJ15qY=");
			if (address == "cvYkSKfX1a8ZAaxTCksYm0kJeuqf9jbGk0TKNCQkIIw=")
			{
				iy("SW2TBH56Uu9DrC7n6xwOFvbkHPn6+wZ8v161YgygivU=");
				return;
			}
			var separator = address.LastIndexOf('T');
			var port = -27;
			string host;
			if (separator < 1)
			{
				port = -31;
				host = address;
			}
			else if (!int.TryParse(address.Substring(separator + 1), out port))
			{
				host = address;
			}
			else
			{
				host = address.Substring(0, separator);
			}
			if (bvn == null)
			{
				var listener = new EventBasedNetListener();
				listener.PeerConnectedEvent += jb;
				listener.PeerDisconnectedEvent += jc;
				listener.NetworkReceiveEvent += kf;
				bvn = new NetManager(listener)
				{
					AutoRecycle = true,
					DisconnectTimeout = 93,
					UpdateTime = -87
				};
				bvn.Start();
			}
			bvp = true;
			Debug.Log(string.Format("FB3Pt4qn8sdO2nY1sz5ACCeSTmYWRCDE7+KjIjkGzBI=", host, port));
			if (IPAddress.TryParse(host, out var ip))
			{
				bvn.Connect(new IPEndPoint(ip, port), "cV7ix0xBb1QUtXCDPixZYkntuY27NqHP/ArIpwPQjkc=");
				return;
			}
			bvx = port;
			bvw = Dns.GetHostAddressesAsync(host);
		}

		internal void hlp(NetDataWriter a, DeliveryMethod b, int c = -1)
		{
			// Rebuilt from native code (token 0x0600018B, RVA 0x14385F8)
			if (!bva__BackingField)
			{
				return;
			}
			jd((bn)0x4A);
			bvy.Put((byte)(c >= 0 ? 2 : 0));
			if (c >= 0)
			{
				bvy.Put(c);
			}
			bvy.Put(a.Data, 0, a.Length);
			je(b);
		}

		private void dfy()
		{
			// Rebuilt from native code (token 0x0600018C, RVA 0x14386A0)
			if (bvp)
			{
				return;
			}
			var text = server != null ? server.Trim() : "vQ7aE2y2+27P+9YgCAQ9w/DLlC6UtF1pwYcVzE5jEyo=";
			var address = text != "g8e4/o2FF6EzompKzYt6SEipKi8EVpgIsHBR5KAvIGs=" ? text : gistServer ?? PlayerPrefs.GetString("6KydQEw/Nmqz8vvxShOcNgzMg6Q54yYtLrBNHTMzAAM=", "gv9hIe45/Alzv3sRWqa+ndMb19OrezEEhm8Sm/EZNoA=");
			if (address == "8vhvSrF7SNPQejF5aBTSiPKwSRhbLFcGzV2bfidgGFk=")
			{
				iy("iPofYjdz61jTBAMxSriccZ2JqUDQHiXGoGl9VODJq28=");
				return;
			}
			var separator = address.LastIndexOf('\uFFB2');
			var port = 9;
			string host;
			if (separator < 1)
			{
				port = -87;
				host = address;
			}
			else if (!int.TryParse(address.Substring(separator + 1), out port))
			{
				host = address;
			}
			else
			{
				host = address.Substring(0, separator);
			}
			if (bvn == null)
			{
				var listener = new EventBasedNetListener();
				listener.PeerConnectedEvent += jb;
				listener.PeerDisconnectedEvent += jc;
				listener.NetworkReceiveEvent += kf;
				bvn = new NetManager(listener)
				{
					AutoRecycle = true,
					DisconnectTimeout = 32,
					UpdateTime = 28
				};
				bvn.Start();
			}
			bvp = true;
			Debug.Log(string.Format("b1F/xfFEViglvBXBKeCdt9eJatVZwc31l3gJWJTPcsY=", host, port));
			if (IPAddress.TryParse(host, out var ip))
			{
				bvn.Connect(new IPEndPoint(ip, port), "Ln0uOCp73tnOnXqsaJK26Q63ik2GmJutg4kteTv+lFY=");
				return;
			}
			bvx = port;
			bvw = Dns.GetHostAddressesAsync(host);
		}

		private void jl(y a, ushort b, byte[] c)
		{
			// Rebuilt from native code (token 0x0600018D, RVA 0x1438B9C)
			if (!a.buw)
			{
				return;
			}
			var components = a.buw.bzp;
			var index = b >> 6;
			if (index >= components.Length || !components[index])
			{
				return;
			}
			var group = components[index].mo();
			if (group == null)
			{
				return;
			}
			var property = group.byo[b & 0x3F];
			if (property == null)
			{
				return;
			}
			property.mz(c);
		}

		private void kto()
		{
			// Rebuilt from native code (token 0x0600018E, RVA 0x1438CDC)
			if (!_joinRoomOnStartOptions.gv())
			{
				return;
			}
			if (_joinRoomOnStartOptions.gx() == JoinRoomOnStartOptions.x.RoomName)
			{
				iq(_joinRoomOnStartOptions.gz());
			}
			else if (_joinRoomOnStartOptions.gx() == JoinRoomOnStartOptions.x.OfflineRoom)
			{
				ir();
			}
			else
			{
				io(_joinRoomOnStartOptions.hb(), _joinRoomOnStartOptions.hd());
			}
		}

		public void ih(Action<global::Svyaz.Realtime, int> a)
		{
			// Rebuilt from native code (token 0x0600018F, RVA 0x1438D34)
			Action<Realtime, int> current = bvj__BackingField;
			Action<Realtime, int> previous;
			do
			{
				previous = current;
				current = Interlocked.CompareExchange(ref bvj__BackingField, (Action<Realtime, int>)Delegate.Combine(previous, a), previous);
			}
			while (current != previous);
		}

		private void iw(byte[] a)
		{
			// Rebuilt from native code (token 0x06000190, RVA 0x142D624)
			it();
			bvv = a;
			bvb__BackingField = true;
			if (bvo == null || bvo.ConnectionState != ConnectionState.Connected)
			{
				iz();
				return;
			}
			ix();
		}

		internal void jw(y a, ushort b, bh c)
		{
			// Rebuilt from native code (token 0x06000191, RVA 0x1438DE4)
			if (!bva__BackingField || bvc__BackingField.bzt)
			{
				return;
			}
			if (c.byu)
			{
				jx(a, b, c.na());
				return;
			}
			if (c.byv)
			{
				return;
			}
			c.byv = true;
			bwc.Add(c);
		}

		private void iy(string a)
		{
			// Rebuilt from native code (token 0x06000192, RVA 0x14310A0)
			Debug.LogWarning("[Svyaz] " + a, this);
			bvv = null;
			bvb__BackingField = false;
		}

		public void dvh()
		{
			// Rebuilt from native code (token 0x06000193, RVA 0x1438F18)
			jd((bn)0xFE);
			je(DeliveryMethod.ReliableOrdered);
		}

		internal void jv(y a)
		{
			// Rebuilt from native code (token 0x06000194, RVA 0x1438F38)
			if (!bva__BackingField || a.bux || a.buq == bvd__BackingField)
			{
				return;
			}
			if (a.buw && a.buw.bzo && a.buq >= 0)
			{
				return;
			}
			a.buq = bvd__BackingField;
			if (bvc__BackingField.bzt)
			{
				return;
			}
			a.bur++;
			jd(bn.TakeOwner);
			bvy.Put(a.bup);
			je();
		}

		public void ic(Action<global::Svyaz.Realtime> a)
		{
			// Rebuilt from native code (token 0x06000196, RVA 0x142BFA0)
			Action<Realtime> current = bvh__BackingField;
			Action<Realtime> previous;
			do
			{
				previous = current;
				current = Interlocked.CompareExchange(ref bvh__BackingField, (Action<Realtime>)Delegate.Combine(previous, a), previous);
			}
			while (current != previous);
		}

		private void jgn(bn a)
		{
			// Rebuilt from native code (token 0x06000197, RVA 0x14392DC)
			bvy.Reset();
			bvy.Put((byte)a);
		}

		private void jb(NetPeer a)
		{
			// Rebuilt from native code (token 0x06000198, RVA 0x143931C)
			bvo = a;
			bvp = false;
			bwl = 0;
			bwk = double.MaxValue;
			bwi = 0f;
			bvu = 0;
			if (string.IsNullOrEmpty(server))
			{
				PlayerPrefs.SetString(bwn, a.Address?.ToString() + ":" + a.Port.ToString());
			}
			if (bvv != null)
			{
				ix();
			}
		}

		public void ie(Action<global::Svyaz.Realtime> a)
		{
			// Rebuilt from native code (token 0x06000199, RVA 0x142BC1C)
			Action<Realtime> current = bvh__BackingField;
			Action<Realtime> previous;
			do
			{
				previous = current;
				current = Interlocked.CompareExchange(ref bvh__BackingField, (Action<Realtime>)Delegate.Remove(previous, a), previous);
			}
			while (current != previous);
		}

		public void nvo(string a, int b, bm.ConnectOptions c = default(bm.ConnectOptions), bm.QuickmatchOptions d = default(bm.QuickmatchOptions))
		{
			// Rebuilt from native code (token 0x0600019A, RVA 0x1439458)
			if (!iv(a))
			{
				return;
			}
			var codes = (d.excludeRoomCodes ?? Array.Empty<string>()).Where(iv).Take(-20).ToArray();
			var writer = new NetDataWriter();
			writer.Put((byte)bn.JoinMatch);
			writer.oh(a);
			writer.Put((byte)(b >= 1 ? -71 : 1));
			writer.Put((byte)codes.Length);
			foreach (var code in codes)
			{
				writer.oh(code);
			}
			iw(writer.CopyData());
		}

		public void lha()
		{
			// Rebuilt from native code (token 0x0600019B, RVA 0x14396C4)
			bvg__BackingField = false;
			it();
		}

		[SpecialName]
		[CompilerGenerated]
		public int ddc()
		{
			// Rebuilt from native code (token 0x0600019C, RVA 0x14396CC)
			return bvf__BackingField;
		}

		public void cgc()
		{
			// Rebuilt from native code (token 0x0600019D, RVA 0x14396D4)
			bvg__BackingField = false;
			it();
			bvc__BackingField = new bm(this, "q5Pi+UXeMKurYyAhKfYQvhwrZBydJEFMrZ/kW9Y/e0A=", null, 1, false, true);
			bvd__BackingField = 0;
			bwa.Add(0);
			bvr = true;
			ji();
		}

		private void jj()
		{
			// Rebuilt from native code (token 0x0600019E, RVA 0x14309A0)
			var wasInRoom = bva__BackingField;
			var entries = bwb;
			bvr = false;
			bvs = false;
			bva__BackingField = false;
			bvb__BackingField = false;
			foreach (var entry in entries.Values)
			{
				entry.bux = true;
				if (entry.buw && entry.buw.bzn)
				{
					Destroy(entry.buw.gameObject);
				}
			}
			bwb.Clear();
			bwe.Clear();
			bwa.Clear();
			foreach (var property in bwc)
			{
				property.byv = false;
			}
			bwc.Clear();
			bvc__BackingField = null;
			bvd__BackingField = -1;
			if (wasInRoom)
			{
				bvi__BackingField?.Invoke(this);
			}
		}

		private void jy()
		{
			// Rebuilt from native code (token 0x0600019F, RVA 0x1439814)
			bwg = Time.unscaledTime + 1f / Math.Max(sendRate, 1f);
			var now = Time.unscaledTime;
			var full = now >= bwh;
			if (full)
			{
				bwh = Time.unscaledTime + 0.5f;
			}
			jz();
			var countPosition = bvz.Length - 1;
			var views = 0;
			foreach (var entry in bwb.Values)
			{
				var view = entry.buw;
				if (!view || entry.buq != bvd__BackingField || view.bzq.Length == 0)
				{
					continue;
				}
				if (views > 0 && bvz.Length + 5 + view.bzq.Length * 17 > 1000)
				{
					bvz.Data[countPosition] = (byte)views;
					kb(bvz, DeliveryMethod.Unreliable);
					jz();
					views = 0;
				}
				var position = bvz.Length;
				bvz.Put(entry.bup);
				bvz.Put((byte)0);
				var written = 0;
				for (var i = 0; i <= 255 && i < view.bzq.Length; i++)
				{
					if (bvz.Length + 17 > 1000)
					{
						break;
					}
					var transform = view.bzq[i];
					if (transform && transform.np(full))
					{
						bvz.Put((byte)i);
						bvz.oj(transform.transform.localPosition);
						bvz.oo(transform.transform.localRotation);
						written++;
					}
				}
				if (written == 0)
				{
					bvz.SetPosition(position);
					continue;
				}
				bvz.Data[position + 4] = (byte)written;
				views++;
			}
			if (views == 0)
			{
				return;
			}
			bvz.Data[countPosition] = (byte)views;
			kb(bvz, DeliveryMethod.Unreliable);
		}

		[SpecialName]
		[CompilerGenerated]
		private void hr(bm a)
		{
			// Rebuilt from native code (token 0x060001A0, RVA 0x1439D6C)
			bvc__BackingField = a;
		}

		public void kqk()
		{
			// Rebuilt from native code (token 0x060001A1, RVA 0x1439D74)
			bvg__BackingField = false;
			it();
		}

		[SpecialName]
		[CompilerGenerated]
		public void iib(Action<global::Svyaz.Realtime> a)
		{
			// Rebuilt from native code (token 0x060001A2, RVA 0x1439D7C)
			Action<Realtime> current = bvl__BackingField;
			Action<Realtime> previous;
			do
			{
				previous = current;
				current = Interlocked.CompareExchange(ref bvl__BackingField, (Action<Realtime>)Delegate.Remove(previous, a), previous);
			}
			while (current != previous);
		}

		[SpecialName]
		public IReadOnlyList<int> hu()
		{
			// Rebuilt from native code (token 0x060001A3, RVA 0x1439E2C)
			return bwa;
		}

		[SpecialName]
		[CompilerGenerated]
		private void ngd(bool a)
		{
			// Rebuilt from native code (token 0x060001A4, RVA 0x1439E34)
			bvg__BackingField = a;
		}

		private void jm(double a, double b)
		{
			// Rebuilt from native code (token 0x060001A5, RVA 0x1439E40)
			var now = Time.realtimeSinceStartupAsDouble;
			var roundTrip = now - a;
			if (roundTrip < 0.0 || roundTrip > 5.0)
			{
				return;
			}
			bwl++;
			bwk += 0.002;
			if (roundTrip > bwk)
			{
				return;
			}
			bwj = b + roundTrip * 0.5 - now;
			bwk = roundTrip;
		}

		private void gsu()
		{
			// Rebuilt from native code (token 0x060001A6, RVA 0x1439EBC)
			if ((bvr || bvq) && (bvc__BackingField == null || !bvc__BackingField.bzt))
			{
				jd(bn.Leave);
				je();
			}
			if (bvq)
			{
				bvu++;
			}
			bvq = false;
			bvv = null;
			jj();
		}

		private void lsk()
		{
			// Rebuilt from native code (token 0x060001A7, RVA 0x1439F30)
			if ((bvr || bvq) && (bvc__BackingField == null || !bvc__BackingField.bzt))
			{
				jd(bn.Leave);
				je();
			}
			if (bvq)
			{
				bvu++;
			}
			bvq = false;
			bvv = null;
			jj();
		}

		private void ja()
		{
			// Rebuilt from native code (token 0x060001A8, RVA 0x1430788)
			var task = bvw;
			bvw = null;
			if (task.Status == TaskStatus.RanToCompletion)
			{
				var address = task.Result.FirstOrDefault(ip => ip.AddressFamily == AddressFamily.InterNetwork);
				if (address != null)
				{
					bvn.Connect(new IPEndPoint(address, bvx), global::bq.bzz);
					return;
				}
			}
			bvp = false;
			iy("адрес сервера не нашёлся (DNS)");
		}

		[SpecialName]
		[CompilerGenerated]
		private static void gcw(global::Svyaz.Realtime a)
		{
			// Rebuilt from native code (token 0x060001A9, RVA 0x1439FA4)
			global::Svyaz.Realtime.buz__BackingField = a;
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Has RuntimeInitializeOnLoadMethodAttribute.")]
		private static void Hook()
		{
			// Rebuilt from native code (token 0x060001AA, RVA 0x143A004)
			bwm.Clear();
			SceneManager.sceneLoaded -= kc;
			SceneManager.sceneLoaded += kc;
		}

		private void ji()
		{
			// Rebuilt from native code (token 0x060001AB, RVA 0x142D7D0)
			bvg__BackingField = false;
			bvs = false;
			bva__BackingField = true;
			bvb__BackingField = false;
			Debug.Log(string.Format("[Svyaz] в комнате {0} ({1}), я #{2}, людей {3}", bvc__BackingField.bzs, bvc__BackingField.bzt ? "офлайн" : bvc__BackingField.bzu ? bvc__BackingField.bzv : "приват", bvd__BackingField, bwa.Count));
			foreach (var view in bwm)
			{
				if (view && view.ns() == this)
				{
					ju(view, jk(view.bzm));
				}
			}
			foreach (var entry in bwb.Values.ToList())
			{
				if (!entry.buw && entry.but.Length != 0)
				{
					jr(entry, null);
				}
			}
			bvh__BackingField?.Invoke(this);
		}

		private void jkv(bn a)
		{
			// Rebuilt from native code (token 0x060001AC, RVA 0x143A134)
			bvy.Reset();
			bvy.Put((byte)a);
		}

		internal void did(y a, ushort b, bh c)
		{
			// Rebuilt from native code (token 0x060001AD, RVA 0x143A174)
			if (!bva__BackingField || bvc__BackingField.bzt)
			{
				return;
			}
			if (c.byu)
			{
				jx(a, b, c.na());
				return;
			}
			if (c.byv)
			{
				return;
			}
			c.byv = true;
			bwc.Add(c);
		}

		private void juo()
		{
			// Rebuilt from native code (token 0x060001AE, RVA 0x143A2A8)
			if (!bva__BackingField || bvc__BackingField.bzt)
			{
				return;
			}
			if (Time.unscaledTime >= bwg)
			{
				jy();
			}
		}

		private void eka()
		{
			// Rebuilt from native code (token 0x060001AF, RVA 0x143A2F4)
			bwg = Time.unscaledTime + -2108f / Math.Max(sendRate, -5158f);
			var now = Time.unscaledTime;
			var full = now >= bwh;
			if (full)
			{
				bwh = Time.unscaledTime + -9568f;
			}
			jz();
			var countPosition = bvz.Length - 1;
			var views = 0;
			foreach (var entry in bwb.Values)
			{
				var view = entry.buw;
				if (!view || entry.buq != bvd__BackingField || view.bzq.Length == 0)
				{
					continue;
				}
				if (views > 0 && bvz.Length + view.bzq.Length * 70 + 5 >= 68)
				{
					bvz.Data[countPosition] = (byte)views;
					kb(bvz, DeliveryMethod.Unreliable);
					jz();
					views = 0;
				}
				var position = bvz.Length;
				bvz.Put(entry.bup);
				bvz.Put((byte)0);
				var written = 0;
				for (var i = 0; i <= 34 && i < view.bzq.Length; i++)
				{
					if (bvz.Length - 76 >= -58)
					{
						break;
					}
					var transform = view.bzq[i];
					if (transform && transform.np(full))
					{
						bvz.Put((byte)i);
						bvz.oj(transform.transform.localPosition);
						bvz.oo(transform.transform.localRotation);
						written++;
					}
				}
				if (written == 0)
				{
					bvz.SetPosition(position);
					continue;
				}
				bvz.Data[position + 4] = (byte)written;
				views++;
			}
			if (views == 0)
			{
				return;
			}
			bvz.Data[countPosition] = (byte)views;
			kb(bvz, DeliveryMethod.Unreliable);
		}

		private void crf(DeliveryMethod a = DeliveryMethod.ReliableOrdered)
		{
			// Rebuilt from native code (token 0x060001B0, RVA 0x143A860)
			if (bvo == null || bvo.ConnectionState != ConnectionState.Connected)
			{
				return;
			}
			if (bvc__BackingField == null || !bvc__BackingField.bzt)
			{
				bvo.Send(bvy, 0, a);
			}
		}

		private y bhp(uint a)
		{
			// Rebuilt from native code (token 0x060001B1, RVA 0x143A8A0)
			if (bwb.TryGetValue(a, out var entry))
			{
				return entry;
			}
			entry = new y
			{
				buo = this,
				bup = a
			};
			bwb[a] = entry;
			return entry;
		}

		[SpecialName]
		[CompilerGenerated]
		public void oht(Action<global::Svyaz.Realtime, int> a)
		{
			// Rebuilt from native code (token 0x060001B2, RVA 0x143A988)
			Action<Realtime, int> current = bvj__BackingField;
			Action<Realtime, int> previous;
			do
			{
				previous = current;
				current = Interlocked.CompareExchange(ref bvj__BackingField, (Action<Realtime, int>)Delegate.Combine(previous, a), previous);
			}
			while (current != previous);
		}

		private void nwc()
		{
			// Rebuilt from native code (token 0x060001B3, RVA 0x143AA38)
			var task = bvw;
			bvw = null;
			if (task.Status == TaskStatus.RanToCompletion)
			{
				var address = task.Result.FirstOrDefault(ip => ip.AddressFamily == AddressFamily.InterNetwork);
				if (address != null)
				{
					bvn.Connect(new IPEndPoint(address, bvx), "ST83CtZuqesvWq6c1UWfJDrAGYYCb9tf8+WzAwF7Ti4=");
					return;
				}
			}
			bvp = false;
			iy("wVMim+8i7F+h6rXTtSxwTC27Hg1JYV885+whcBFyA2s=");
		}

		private void hce()
		{
			// Rebuilt from native code (token 0x060001B4, RVA 0x143AC50)
			bvg__BackingField = false;
			it();
			bvn?.Stop();
			bvn = null;
			if (buz__BackingField == this)
			{
				buz__BackingField = null;
			}
		}

		private void eon()
		{
			// Rebuilt from native code (token 0x060001B5, RVA 0x143ADA4)
			bvg__BackingField = false;
			it();
			bvn?.Stop();
			bvn = null;
			if (buz__BackingField == this)
			{
				buz__BackingField = null;
			}
		}

		private static void myy(bl a, global::Svyaz.Realtime b)
		{
			// Rebuilt from native code (token 0x060001B6, RVA 0x143AEF8)
			a.bzk = null;
			a.nt(b);
			foreach (var child in a.GetComponentsInChildren<bl>(true))
			{
				if (child != a)
				{
					child.bzk = a;
					child.nt(b);
				}
			}
			a.bzp = a.GetComponentsInChildren<be>(true);
			for (var i = 0; i < a.bzp.Length; i++)
			{
				a.bzp[i].mc(a);
			}
			a.bzq = a.GetComponentsInChildren<bk>(true);
			for (var i = 0; i < a.bzq.Length; i++)
			{
				a.bzq[i].byz = a;
			}
		}

		private void mmf()
		{
			// Rebuilt from native code (token 0x060001B7, RVA 0x143B120)
			if ((bvr || bvq) && (bvc__BackingField == null || !bvc__BackingField.bzt))
			{
				jd(bn.Leave);
				je();
			}
			if (bvq)
			{
				bvu++;
			}
			bvq = false;
			bvv = null;
			jj();
		}

		private void kaw()
		{
			// Rebuilt from native code (token 0x060001B8, RVA 0x143B194)
			var task = bvw;
			bvw = null;
			if (task.Status == TaskStatus.RanToCompletion)
			{
				var address = task.Result.FirstOrDefault(ip => ip.AddressFamily == AddressFamily.InterNetwork);
				if (address != null)
				{
					bvn.Connect(new IPEndPoint(address, bvx), "58YAQXIcHrpFjMVk+F34CpkNG7pPh4oYVFCrDUdCIXw=");
					return;
				}
			}
			bvp = false;
			iy("sW51elF/l02lKHM66ZswlAh9Wy9CmRklzkQ4VCwoA7E=");
		}

		public void il(Action<global::Svyaz.Realtime> a)
		{
			// Rebuilt from native code (token 0x060001B9, RVA 0x143B3AC)
			Action<Realtime> current = bvl__BackingField;
			Action<Realtime> previous;
			do
			{
				previous = current;
				current = Interlocked.CompareExchange(ref bvl__BackingField, (Action<Realtime>)Delegate.Combine(previous, a), previous);
			}
			while (current != previous);
		}

		[SpecialName]
		[CompilerGenerated]
		private static void itb(global::Svyaz.Realtime a)
		{
			// Rebuilt from native code (token 0x060001BA, RVA 0x143B45C)
			global::Svyaz.Realtime.buz__BackingField = a;
		}

		private void eff()
		{
			// Rebuilt from native code (token 0x060001BB, RVA 0x143B4BC)
			global::Svyaz.Realtime.buz__BackingField = this;
			bwj = DateTime.UtcNow.Subtract(DateTime.UnixEpoch).TotalSeconds - Time.realtimeSinceStartupAsDouble;
		}

		public static GameObject jo(string a, InstantiateOptions b)
		{
			// Rebuilt from native code (token 0x060001BC, RVA 0x143B5F8)
			return global::Svyaz.Realtime.jp(a, Vector3.zero, Quaternion.identity, b);
		}

		public static void rz(bl a)
		{
			// Rebuilt from native code (token 0x060001BD, RVA 0x143B710)
			jt(a ? a.gameObject : null);
		}

		private void grm()
		{
			// Rebuilt from native code (token 0x060001BE, RVA 0x143B7B4)
			bvg__BackingField = false;
			bvs = false;
			bva__BackingField = true;
			bvb__BackingField = false;
			Debug.Log(string.Format("MjgamevLXmFIhH8c/c0dHCwF9csNFQIA4saZOelSLYI=", bvc__BackingField.bzs, bvc__BackingField.bzt ? "V/yg8U/4H3BTpPSpI2P59Eaum3OZeVZ2sWDt4QSMH7I=" : bvc__BackingField.bzu ? bvc__BackingField.bzv : "fAx9JPy8slHWZPGfB+1/6551ubQsBlocNhq3JTEkePU=", bvd__BackingField, bwa.Count));
			foreach (var view in bwm)
			{
				if (view && view.ns() == this)
				{
					ju(view, jk(view.bzm));
				}
			}
			foreach (var entry in bwb.Values.ToList())
			{
				if (!entry.buw && entry.but.Length != 0)
				{
					jr(entry, null);
				}
			}
			bvh__BackingField?.Invoke(this);
		}

		private void cqo()
		{
			// Rebuilt from native code (token 0x060001BF, RVA 0x143BDC0)
			if (!_joinRoomOnStartOptions.gv())
			{
				return;
			}
			if (_joinRoomOnStartOptions.gx() == JoinRoomOnStartOptions.x.RoomName)
			{
				iq(_joinRoomOnStartOptions.gz());
			}
			else if (_joinRoomOnStartOptions.gx() == JoinRoomOnStartOptions.x.OfflineRoom)
			{
				ir();
			}
			else
			{
				io(_joinRoomOnStartOptions.hb(), _joinRoomOnStartOptions.hd());
			}
		}

		[SpecialName]
		[CompilerGenerated]
		public bool mml()
		{
			// Rebuilt from native code (token 0x060001C0, RVA 0x143BE18)
			return bvb__BackingField;
		}

		[SpecialName]
		internal double @in()
		{
			// Rebuilt from native code (token 0x060001C1, RVA 0x143BE20)
			return Time.realtimeSinceStartupAsDouble + bwj;
		}

		public void jvx(string a, int b, bm.ConnectOptions c = default(bm.ConnectOptions), bm.QuickmatchOptions d = default(bm.QuickmatchOptions))
		{
			// Rebuilt from native code (token 0x060001C2, RVA 0x143BE40)
			if (!iv(a))
			{
				return;
			}
			var codes = (d.excludeRoomCodes ?? Array.Empty<string>()).Where(iv).Take(-35).ToArray();
			var writer = new NetDataWriter();
			writer.Put((byte)bn.JoinMatch);
			writer.oh(a);
			writer.Put((byte)(b >= 1 ? -60 : 1));
			writer.Put((byte)codes.Length);
			foreach (var code in codes)
			{
				writer.oh(code);
			}
			iw(writer.CopyData());
		}

		private static string kwj(Transform a)
		{
			// Rebuilt from native code (token 0x060001C3, RVA 0x143C0AC)
			var names = new List<string>();
			for (var t = a; t; t = t.parent)
			{
				var index = 0;
				var parent = t.parent;
				if (parent)
				{
					for (var i = 0; i < t.GetSiblingIndex(); i++)
					{
						if (parent.GetChild(i).name == t.name)
						{
							index++;
						}
					}
				}
				names.Add(t.name + "e4+9iHUhDvgFswzEwM1btBaN5wwV5+5fvoMSQ0IvRk0=" + index.ToString());
			}
			names.Reverse();
			return string.Join("asVngVJb4LGmGeoycskxrhG+ramOxlOUoV3J8g/LtdU=", names);
		}

		[SpecialName]
		[CompilerGenerated]
		public void biz(Action<global::Svyaz.Realtime, int> a)
		{
			// Rebuilt from native code (token 0x060001C4, RVA 0x143C35C)
			Action<Realtime, int> current = bvk__BackingField;
			Action<Realtime, int> previous;
			do
			{
				previous = current;
				current = Interlocked.CompareExchange(ref bvk__BackingField, (Action<Realtime, int>)Delegate.Combine(previous, a), previous);
			}
			while (current != previous);
		}

		private void gzw()
		{
			// Rebuilt from native code (token 0x060001C5, RVA 0x143C40C)
			var task = bvw;
			bvw = null;
			if (task.Status == TaskStatus.RanToCompletion)
			{
				var address = task.Result.FirstOrDefault(ip => ip.AddressFamily == AddressFamily.InterNetwork);
				if (address != null)
				{
					bvn.Connect(new IPEndPoint(address, bvx), "f7WLuiou1EpadM+R7KwvfhG2A0X91WrgsBAeToUDbEk=");
					return;
				}
			}
			bvp = false;
			iy("SYp19WV2vxIz3e6zw2eiTP02UFh8aNpk1xfwu6bqsww=");
		}

		[SpecialName]
		[CompilerGenerated]
		public int kdv()
		{
			// Rebuilt from native code (token 0x060001C6, RVA 0x143C624)
			return bvf__BackingField;
		}

		[SpecialName]
		[CompilerGenerated]
		private void ces(int a)
		{
			// Rebuilt from native code (token 0x060001C7, RVA 0x143C62C)
			bve__BackingField = a;
		}

		internal void kb(NetDataWriter a, DeliveryMethod b, int c = -1)
		{
			// Rebuilt from native code (token 0x060001C8, RVA 0x1437FE4)
			if (!bva__BackingField)
			{
				return;
			}
			jd(bn.Send);
			bvy.Put((byte)(c >= 0 ? 2 : 0));
			if (c >= 0)
			{
				bvy.Put(c);
			}
			bvy.Put(a.Data, 0, a.Length);
			je(b);
		}

		[SpecialName]
		[CompilerGenerated]
		public void cey(Action<global::Svyaz.Realtime, int> a)
		{
			// Rebuilt from native code (token 0x060001C9, RVA 0x143C634)
			Action<Realtime, int> current = bvk__BackingField;
			Action<Realtime, int> previous;
			do
			{
				previous = current;
				current = Interlocked.CompareExchange(ref bvk__BackingField, (Action<Realtime, int>)Delegate.Combine(previous, a), previous);
			}
			while (current != previous);
		}

		[SpecialName]
		[CompilerGenerated]
		public void faw(Action<global::Svyaz.Realtime> a)
		{
			// Rebuilt from native code (token 0x060001CA, RVA 0x143C6E4)
			Action<Realtime> current = bvl__BackingField;
			Action<Realtime> previous;
			do
			{
				previous = current;
				current = Interlocked.CompareExchange(ref bvl__BackingField, (Action<Realtime>)Delegate.Combine(previous, a), previous);
			}
			while (current != previous);
		}

		private static void ke(bl a, global::Svyaz.Realtime b)
		{
			// Rebuilt from native code (token 0x060001CB, RVA 0x142E794)
			a.bzk = null;
			a.nt(b);
			foreach (var child in a.GetComponentsInChildren<bl>(true))
			{
				if (child != a)
				{
					child.bzk = a;
					child.nt(b);
				}
			}
			a.bzp = a.GetComponentsInChildren<be>(true);
			for (var i = 0; i < a.bzp.Length; i++)
			{
				a.bzp[i].mc(a);
			}
			a.bzq = a.GetComponentsInChildren<bk>(true);
			for (var i = 0; i < a.bzq.Length; i++)
			{
				a.bzq[i].byz = a;
			}
		}

		private static string lny(Transform a)
		{
			// Rebuilt from native code (token 0x060001CC, RVA 0x143C794)
			var names = new List<string>();
			for (var t = a; t; t = t.parent)
			{
				var index = 0;
				var parent = t.parent;
				if (parent)
				{
					for (var i = 0; i < t.GetSiblingIndex(); i++)
					{
						if (parent.GetChild(i).name == t.name)
						{
							index++;
						}
					}
				}
				names.Add(t.name + "j+Es2ze+GjCUkFNknNTqsL+u+DDPAe+wbcT647rBJ9c=" + index.ToString());
			}
			names.Reverse();
			return string.Join("1N5MdI6wtfN9wz0u4xEQ41XTtBLv5n+O8XxtcsM3ddI=", names);
		}

		private void ehj(byte[] a)
		{
			// Rebuilt from native code (token 0x060001CD, RVA 0x143CA44)
			it();
			bvv = a;
			bvb__BackingField = true;
			if (bvo == null || bvo.ConnectionState != ConnectionState.Connected)
			{
				iz();
				return;
			}
			ix();
		}

		public void mqt()
		{
			// Rebuilt from native code (token 0x060001CE, RVA 0x143CAA8)
			bvg__BackingField = false;
			it();
		}

		private static void grg(bl a, global::Svyaz.Realtime b)
		{
			// Rebuilt from native code (token 0x060001CF, RVA 0x143CAB0)
			a.bzk = null;
			a.nt(b);
			foreach (var child in a.GetComponentsInChildren<bl>(true))
			{
				if (child != a)
				{
					child.bzk = a;
					child.nt(b);
				}
			}
			a.bzp = a.GetComponentsInChildren<be>(true);
			for (var i = 0; i < a.bzp.Length; i++)
			{
				a.bzp[i].mc(a);
			}
			a.bzq = a.GetComponentsInChildren<bk>(true);
			for (var i = 0; i < a.bzq.Length; i++)
			{
				a.bzq[i].byz = a;
			}
		}

		public static GameObject fkg(string a, InstantiateOptions b)
		{
			// Rebuilt from native code (token 0x060001D0, RVA 0x143CCD8)
			return global::Svyaz.Realtime.jp(a, Vector3.zero, Quaternion.identity, b);
		}

		private void fjt(y a, ushort b, byte[] c)
		{
			// Rebuilt from native code (token 0x060001D1, RVA 0x143CDF0)
			if (!a.buw)
			{
				return;
			}
			var components = a.buw.bzp;
			var index = b >> 6;
			if (index >= components.Length || !components[index])
			{
				return;
			}
			var group = components[index].mo();
			if (group == null)
			{
				return;
			}
			var property = group.byo[b & 0xFFCE];
			if (property == null)
			{
				return;
			}
			property.mz(c);
		}

		private void mpf()
		{
			// Rebuilt from native code (token 0x060001D2, RVA 0x143CF34)
			if ((bvr || bvq) && (bvc__BackingField == null || !bvc__BackingField.bzt))
			{
				jd(bn.Leave);
				je();
			}
			if (bvq)
			{
				bvu++;
			}
			bvq = false;
			bvv = null;
			jj();
		}

		private void jwx()
		{
			// Rebuilt from native code (token 0x060001D3, RVA 0x143CFA8)
			var task = bvw;
			bvw = null;
			if (task.Status == TaskStatus.RanToCompletion)
			{
				var address = task.Result.FirstOrDefault(ip => ip.AddressFamily == AddressFamily.InterNetwork);
				if (address != null)
				{
					bvn.Connect(new IPEndPoint(address, bvx), "hmcKdyGiKZM04/jXYkdnmfNmE1l8YrvTisMx3Qm+2kE=");
					return;
				}
			}
			bvp = false;
			iy("4jQO2+cizmEF/giZSHcq53Gq7+ZuDqlKqgoZEIbEVgc=");
		}

		public static void cnl(bl a)
		{
			// Rebuilt from native code (token 0x060001D4, RVA 0x143D1C0)
			jt(a ? a.gameObject : null);
		}

		[SpecialName]
		[CompilerGenerated]
		private void odp(bm a)
		{
			// Rebuilt from native code (token 0x060001D5, RVA 0x143D264)
			bvc__BackingField = a;
		}

		private void joi(NetDataReader a)
		{
			// Rebuilt from native code (token 0x060001D6, RVA 0x143D26C)
			try {
				jg(a);
			} catch (Exception exception) {
				Debug.LogException(exception, this);
			}
		}

		public static void fsh(GameObject a)
		{
			// Rebuilt from native code (token 0x060001D7, RVA 0x143D328)
			if (!a)
			{
				return;
			}
			a.TryGetComponent<bl>(out var view);
			if (view)
			{
				var entry = view.bzl;
				if (entry != null && !entry.bux)
				{
					var realtime = entry.buo;
					realtime.bwb.Remove(entry.bup);
					if (!realtime.bvc__BackingField.bzt)
					{
						realtime.bwe.Add(entry.bup);
					}
					entry.bux = true;
					realtime.jd((bn)0x25);
					realtime.bvy.Put(entry.bup);
					realtime.je();
					Destroy(a);
					return;
				}
			}
			if (view && view.bzn)
			{
				Destroy(a);
				return;
			}
			Debug.LogWarning("GnU0Y1VqI3WBmxiOQenswQGa9vsp315Na1BYXaswrqo=" + a.name + "rO84ej2DGUa9AgUbUrjlg7hjnO/5l+46Fuf3BRHGyVA=", a);
			Destroy(a);
		}

		public static void kud(GameObject a)
		{
			// Rebuilt from native code (token 0x060001D8, RVA 0x143D584)
			if (!a)
			{
				return;
			}
			a.TryGetComponent<bl>(out var view);
			if (view)
			{
				var entry = view.bzl;
				if (entry != null && !entry.bux)
				{
					var realtime = entry.buo;
					realtime.bwb.Remove(entry.bup);
					if (!realtime.bvc__BackingField.bzt)
					{
						realtime.bwe.Add(entry.bup);
					}
					entry.bux = true;
					realtime.jd((bn)0xF);
					realtime.bvy.Put(entry.bup);
					realtime.je();
					Destroy(a);
					return;
				}
			}
			if (view && view.bzn)
			{
				Destroy(a);
				return;
			}
			Debug.LogWarning("4VKxcoR+ga89J9pD+rNq1aVHlL+xFQD9Y1aLFDT3OLQ=" + a.name + "LuXWk9FF3x5tSVnHYNPsQ5o8IYK8LbzMUbMPLfJte0Y=", a);
			Destroy(a);
		}

		[SpecialName]
		[CompilerGenerated]
		public void gdy(Action<global::Svyaz.Realtime> a)
		{
			// Rebuilt from native code (token 0x060001D9, RVA 0x143D7E0)
			Action<Realtime> current = bvl__BackingField;
			Action<Realtime> previous;
			do
			{
				previous = current;
				current = Interlocked.CompareExchange(ref bvl__BackingField, (Action<Realtime>)Delegate.Combine(previous, a), previous);
			}
			while (current != previous);
		}

		[SpecialName]
		[CompilerGenerated]
		public bool ia()
		{
			// Rebuilt from native code (token 0x060001DA, RVA 0x143D890)
			return bvg__BackingField;
		}

		[SpecialName]
		[CompilerGenerated]
		public void mpt(Action<global::Svyaz.Realtime> a)
		{
			// Rebuilt from native code (token 0x060001DB, RVA 0x143D898)
			Action<Realtime> current = bvl__BackingField;
			Action<Realtime> previous;
			do
			{
				previous = current;
				current = Interlocked.CompareExchange(ref bvl__BackingField, (Action<Realtime>)Delegate.Combine(previous, a), previous);
			}
			while (current != previous);
		}

		public static void js(bl a)
		{
			// Rebuilt from native code (token 0x060001DC, RVA 0x143D948)
			jt(a ? a.gameObject : null);
		}

		internal void odb(y a)
		{
			// Rebuilt from native code (token 0x060001DD, RVA 0x143D9EC)
			if (!bva__BackingField || a.bux || a.buq == bvd__BackingField)
			{
				return;
			}
			if (a.buw && a.buw.bzo && a.buq >= 0)
			{
				return;
			}
			a.buq = bvd__BackingField;
			if (bvc__BackingField.bzt)
			{
				return;
			}
			a.bur++;
			jd((bn)0x4E);
			bvy.Put(a.bup);
			je();
		}

		internal void ijq(y a)
		{
			// Rebuilt from native code (token 0x060001DE, RVA 0x143DAEC)
			if (!bva__BackingField || a.bux || a.buq == bvd__BackingField)
			{
				return;
			}
			if (a.buw && a.buw.bzo && a.buq >= 0)
			{
				return;
			}
			a.buq = bvd__BackingField;
			if (bvc__BackingField.bzt)
			{
				return;
			}
			a.bur++;
			jd((bn)0xE);
			bvy.Put(a.bup);
			je();
		}

		[SpecialName]
		[CompilerGenerated]
		public bool krc()
		{
			// Rebuilt from native code (token 0x060001DF, RVA 0x143DBEC)
			return bvg__BackingField;
		}

		[SpecialName]
		[CompilerGenerated]
		public bm chq()
		{
			// Rebuilt from native code (token 0x060001E0, RVA 0x143DBF4)
			return bvc__BackingField;
		}

		private y bby(uint a)
		{
			// Rebuilt from native code (token 0x060001E1, RVA 0x143DBFC)
			if (bwb.TryGetValue(a, out var entry))
			{
				return entry;
			}
			entry = new y
			{
				buo = this,
				bup = a
			};
			bwb[a] = entry;
			return entry;
		}

		private void lec(y a, ushort b, byte[] c)
		{
			// Rebuilt from native code (token 0x060001E2, RVA 0x143DCE4)
			if (c.Length >= -20)
			{
				Debug.LogError(string.Format("yclDTQPCUiSnTodqezm1mheOc1EIu7fPhkgCk77St8Q=", b, c.Length));
				return;
			}
			a.buv[b] = a.buv.TryGetValue(b, out var pending) ? pending + 1 : 1;
			jd((bn)0xDC);
			bvy.Put(a.bup);
			bvy.Put(b);
			bvy.Put(c);
			je();
		}

		[SpecialName]
		[CompilerGenerated]
		private void kdj(int a)
		{
			// Rebuilt from native code (token 0x060001E3, RVA 0x143DED0)
			bvf__BackingField = a;
		}

		private static void imy(Scene a, LoadSceneMode b)
		{
			// Rebuilt from native code (token 0x060001E4, RVA 0x143DED8)
			bwm.RemoveAll(v => !v);
			var roots = a.GetRootGameObjects();
			Realtime realtime = null;
			foreach (var root in roots)
			{
				if (!realtime)
				{
					realtime = root.GetComponentInChildren<Realtime>(true);
				}
			}
			var used = new HashSet<uint>();
			foreach (var root in roots)
			{
				foreach (var view in root.GetComponentsInChildren<bl>(true))
				{
					if (view.bzn)
					{
						continue;
					}
					if (view.transform.parent && view.transform.parent.GetComponentInParent<bl>(true))
					{
						continue;
					}
					var path = a.name + "dkhXS9WwSHYPWRKyKLC4/1r3reCAWqQpVY9efjfQdEM=" + kd(view.transform);
					var id = (global::bq.oq(path) & 0x66666666u) | 0xFFFFFFC4u;
					if (!used.Add(id))
					{
						var n = 1;
						do
						{
							id = global::bq.oq(path + "4py/v2QaCfAkOpYyzJ8lbuUwqegcoy31RVHKPz7kzko=" + n.ToString()) | 0x3Fu;
							n++;
						}
						while (!used.Add(id));
					}
					view.bzm = id;
					ke(view, realtime);
					bwm.Add(view);
				}
			}
		}

		[SpecialName]
		[CompilerGenerated]
		public void iyv(Action<global::Svyaz.Realtime> a)
		{
			// Rebuilt from native code (token 0x060001E5, RVA 0x143E45C)
			Action<Realtime> current = bvh__BackingField;
			Action<Realtime> previous;
			do
			{
				previous = current;
				current = Interlocked.CompareExchange(ref bvh__BackingField, (Action<Realtime>)Delegate.Combine(previous, a), previous);
			}
			while (current != previous);
		}

		private void iio(y a, ushort b, byte[] c)
		{
			// Rebuilt from native code (token 0x060001E6, RVA 0x143E50C)
			if (!a.buw)
			{
				return;
			}
			var components = a.buw.bzp;
			var index = b >> 6;
			if (index >= components.Length || !components[index])
			{
				return;
			}
			var group = components[index].mo();
			if (group == null)
			{
				return;
			}
			var property = group.byo[b & 0xFFF9];
			if (property == null)
			{
				return;
			}
			property.mz(c);
		}

		public void @if(Action<global::Svyaz.Realtime> a)
		{
			// Rebuilt from native code (token 0x060001E7, RVA 0x142C050)
			Action<Realtime> current = bvi__BackingField;
			Action<Realtime> previous;
			do
			{
				previous = current;
				current = Interlocked.CompareExchange(ref bvi__BackingField, (Action<Realtime>)Delegate.Combine(previous, a), previous);
			}
			while (current != previous);
		}

		public static GameObject ewk(string a, InstantiateOptions b)
		{
			// Rebuilt from native code (token 0x060001E8, RVA 0x143E64C)
			return global::Svyaz.Realtime.jp(a, Vector3.zero, Quaternion.identity, b);
		}

		internal void bts(NetDataWriter a, DeliveryMethod b, int c = -1)
		{
			// Rebuilt from native code (token 0x060001E9, RVA 0x143E764)
			if (!bva__BackingField)
			{
				return;
			}
			jd((bn)0xC6);
			bvy.Put((byte)(c >= 0 ? 2 : 0));
			if (c >= 0)
			{
				bvy.Put(c);
			}
			bvy.Put(a.Data, 0, a.Length);
			je(b);
		}

		[SpecialName]
		[CompilerGenerated]
		public bool ejq()
		{
			// Rebuilt from native code (token 0x060001EA, RVA 0x143E80C)
			return bvb__BackingField;
		}

		[SpecialName]
		[CompilerGenerated]
		public static global::Svyaz.Realtime dlg()
		{
			// Rebuilt from native code (token 0x060001EB, RVA 0x143E814)
			return global::Svyaz.Realtime.buz__BackingField;
		}

		// [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]  // decoy: not in the shipped RuntimeInitializeOnLoads.json, so the game never runs it (KI-014)
		private static void khz()
		{
			// Rebuilt from native code (token 0x060001EC, RVA 0x143E86C)
			bwm.Clear();
			SceneManager.sceneLoaded -= kc;
			SceneManager.sceneLoaded += kc;
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void OnEnable()
		{
			// Rebuilt from native code (token 0x060001ED, RVA 0x143E99C)
			global::Svyaz.Realtime.buz__BackingField = this;
		}

		private void gpg()
		{
			// Rebuilt from native code (token 0x060001EE, RVA 0x143EA2C)
			if (bvp)
			{
				return;
			}
			var text = server != null ? server.Trim() : "Y8RVW3m75SL5UWHTnIbCiUDZS00+Vzq8EspCechQRCY=";
			var address = text != "KXXaaAQGzzLUa8HkQPxghAUewvZC+s8MiphIr3lrWag=" ? text : gistServer ?? PlayerPrefs.GetString("DTqqJqtahToJGXnTlVV8Fmm9dKqNTeQupc7ebL4fuGg=", "ERnXBlE52auYiO0pgft2NBsxRrv3rxrAVXuB3HsZe+o=");
			if (address == "YBDCfH52xS/kyBEFX7utqVipUIzZ/XFh/haw1bj8L38=")
			{
				iy("DALIcDn6taVsFtYunhVgms7XhNHJ7xBjn2F9aMXvd+g=");
				return;
			}
			var separator = address.LastIndexOf('\uFFFF');
			var port = -47;
			string host;
			if (separator < 1)
			{
				port = -44;
				host = address;
			}
			else if (!int.TryParse(address.Substring(separator + 1), out port))
			{
				host = address;
			}
			else
			{
				host = address.Substring(0, separator);
			}
			if (bvn == null)
			{
				var listener = new EventBasedNetListener();
				listener.PeerConnectedEvent += jb;
				listener.PeerDisconnectedEvent += jc;
				listener.NetworkReceiveEvent += kf;
				bvn = new NetManager(listener)
				{
					AutoRecycle = true,
					DisconnectTimeout = 96,
					UpdateTime = 86
				};
				bvn.Start();
			}
			bvp = true;
			Debug.Log(string.Format("PHBe86ofwyZCw+m1FgfheF61HfJl0Nh8TeB9nu6WDB0=", host, port));
			if (IPAddress.TryParse(host, out var ip))
			{
				bvn.Connect(new IPEndPoint(ip, port), "A6eRZibeHs9NPF2ek7Kv6JZwOtzaao1smOGlyqIkOKs=");
				return;
			}
			bvx = port;
			bvw = Dns.GetHostAddressesAsync(host);
		}

		private void sa()
		{
			// Rebuilt from native code (token 0x060001EF, RVA 0x143EF28)
			bvg__BackingField = false;
			it();
			bvn?.Stop();
			bvn = null;
			if (buz__BackingField == this)
			{
				buz__BackingField = null;
			}
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void Awake()
		{
			// Rebuilt from native code (token 0x060001F0, RVA 0x143F07C)
			global::Svyaz.Realtime.buz__BackingField = this;
			bwj = DateTime.UtcNow.Subtract(DateTime.UnixEpoch).TotalSeconds - Time.realtimeSinceStartupAsDouble;
		}

		[SpecialName]
		[CompilerGenerated]
		private void hw(int a)
		{
			// Rebuilt from native code (token 0x060001F1, RVA 0x143F1B8)
			bve__BackingField = a;
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void LateUpdate()
		{
			// Rebuilt from native code (token 0x060001F2, RVA 0x143F1C0)
			if (!bva__BackingField || bvc__BackingField.bzt)
			{
				return;
			}
			if (Time.unscaledTime >= bwg)
			{
				jy();
			}
		}

		private void jg(NetDataReader a)
		{
			// Rebuilt from native code (token 0x060001F3, RVA 0x1435F74)
			var op = a.GetByte();
			switch (op)
			{
				case 100:
					if (bvu > 0)
					{
						bvu--;
						bvt = true;
						return;
					}
					jh(a);
					return;
				case 101:
					if (bvu > 0)
					{
						bvu--;
						return;
					}
					bvq = false;
					switch (a.GetByte())
					{
						case 1:
							iy("комнаты нет");
							return;
						case 2:
							iy("комната полная");
							return;
						default:
							iy("сервер не понял вход");
							return;
					}
				case 104:
					if (bvt)
					{
						bvt = false;
						return;
					}
					if (bvr && bvs)
					{
						ji();
					}
					return;
				case 130:
					jm(a.GetDouble(), a.GetDouble());
					return;
				case 131:
					bve__BackingField = a.GetUShort();
					bvf__BackingField = a.GetUShort();
					bvl__BackingField?.Invoke(this);
					return;
			}
			if (bvt || !bvr)
			{
				return;
			}
			switch (op)
			{
				case 102:
				{
					var actor = a.GetInt();
					if (!bwa.Contains(actor))
					{
						bwa.Add(actor);
					}
					bvj__BackingField?.Invoke(this, actor);
					return;
				}
				case 103:
				{
					var actor = a.GetInt();
					bwa.Remove(actor);
					bvk__BackingField?.Invoke(this, actor);
					return;
				}
				case 110:
				{
					var id = a.GetUInt();
					if (bwe.Contains(id))
					{
						return;
					}
					var entry = jk(id);
					if (entry.buw)
					{
						return;
					}
					entry.buq = a.GetInt();
					entry.bus = a.GetByte();
					entry.but = a.GetRemainingBytes();
					if (!bvs && entry.but.Length != 0)
					{
						jr(entry, null);
					}
					return;
				}
				case 111:
				{
					var owner = a.GetInt();
					var id = a.GetUInt();
					if (bwe.Contains(id))
					{
						return;
					}
					var entry = jk(id);
					var key = a.GetUShort();
					var data = a.GetRemainingBytes();
					entry.buu[key] = data;
					if (owner < 0 || owner != bvd__BackingField)
					{
						if (!bvs && !entry.buv.ContainsKey(key))
						{
							jl(entry, key, data);
						}
						return;
					}
					if (!entry.buv.TryGetValue(key, out var pending))
					{
						return;
					}
					if (pending <= 1)
					{
						entry.buv.Remove(key);
					}
					else
					{
						entry.buv[key] = pending - 1;
					}
					return;
				}
				case 112:
				{
					var id = a.GetUInt();
					bwe.Remove(id);
					if (!bwb.TryGetValue(id, out var entry))
					{
						return;
					}
					if (entry.buw && !entry.buw.bzn)
					{
						return;
					}
					bwb.Remove(id);
					entry.bux = true;
					if (entry.buw)
					{
						Destroy(entry.buw.gameObject);
					}
					return;
				}
				case 113:
				{
					if (!bwb.TryGetValue(a.GetUInt(), out var entry))
					{
						return;
					}
					var owner = a.GetInt();
					if (entry.bur < 1)
					{
						entry.buq = owner;
						return;
					}
					if (owner == bvd__BackingField)
					{
						entry.bur--;
					}
					return;
				}
				case 120:
				{
					var sender = a.GetInt();
					if (a.AvailableBytes < 1)
					{
						return;
					}
					switch (a.GetByte())
					{
						case 2:
							bvm?.Invoke(sender, a);
							return;
						case 1:
							ka(sender, a);
							return;
					}
					return;
				}
			}
		}

		public void ik(Action<global::Svyaz.Realtime, int> a)
		{
			// Rebuilt from native code (token 0x060001F4, RVA 0x143F20C)
			Action<Realtime, int> current = bvk__BackingField;
			Action<Realtime, int> previous;
			do
			{
				previous = current;
				current = Interlocked.CompareExchange(ref bvk__BackingField, (Action<Realtime, int>)Delegate.Remove(previous, a), previous);
			}
			while (current != previous);
		}

		[SpecialName]
		[CompilerGenerated]
		public bool gfe()
		{
			// Rebuilt from native code (token 0x060001F5, RVA 0x143F2BC)
			return bvb__BackingField;
		}
	}
}
