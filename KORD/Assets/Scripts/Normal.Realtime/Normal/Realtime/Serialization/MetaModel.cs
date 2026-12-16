using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Normal.Realtime.Serialization
{
	public class MetaModel : IStreamReader, IStreamWriter
	{
		private struct OwnerID : IEquatable<OwnerID>
		{
			public int value;

			public static implicit operator OwnerID(int value)
			{
				// Rebuilt from native code (token 0x06000A10, RVA 0x253164C)
				return value;
			}

			public static implicit operator int(OwnerID value)
			{
				// Rebuilt from native code (token 0x06000A11, RVA 0x2532270)
				return value.value;
			}

			public bool Equals(OwnerID other)
			{
				return false;
			}

			public override bool Equals(object obj)
			{
				return false;
			}

			public override int GetHashCode()
			{
				// Rebuilt from native code (token 0x06000A14, RVA 0x25322FC)
				return value;
			}

			public static bool operator ==(OwnerID left, OwnerID right)
			{
				// Rebuilt from native code (token 0x06000A15, RVA 0x2532304)
				return left == right;
			}

			public static bool operator !=(OwnerID left, OwnerID right)
			{
				// Rebuilt from native code (token 0x06000A16, RVA 0x2532310)
				return left != right;
			}

			public override string ToString()
			{
				// Rebuilt from native code (token 0x06000A17, RVA 0x253231C)
				return value.ToString();
			}
		}

		[StructLayout((LayoutKind)0, Size = 1)]
		[RealtimeWireType(Serialization.WireType.Varint)]
		private struct OwnerIDSerializer : ISerializer<OwnerID>, ISerializer
		{
			public int Length(OwnerID value)
			{
				// Rebuilt from native code (token 0x06000A18, RVA 0x2532324)
				return global::Normal.Realtime.Serialization.WriteStream.WriteRawVarint32Length(global::Normal.Realtime.Serialization.WriteStream.ConvertNegativeOneIntToUInt(value.value));
			}

			public void Write(ref WriteStream stream, OwnerID value)
			{
			}

			public void Read(ref ReadStream stream, ref OwnerID value)
			{
			}
		}

		[StructLayout((LayoutKind)0, Size = 1)]
		[RealtimeWireType(Serialization.WireType.Varint)]
		private struct LifetimeFlagsSerializer : ISerializer<LifetimeFlags>, ISerializer
		{
			public int Length(LifetimeFlags value)
			{
				// Rebuilt from native code (token 0x06000A1B, RVA 0x25323B0)
				return global::Normal.Realtime.Serialization.WriteStream.WriteRawVarint32Length((uint)value);
			}

			public void Write(ref WriteStream stream, LifetimeFlags value)
			{
			}

			public void Read(ref ReadStream stream, ref LifetimeFlags value)
			{
			}
		}

		public delegate void OwnerIDDidChange(in StreamContext context);

		public delegate void OnLengthShouldInvalidate();

		[Flags]
		public enum LifetimeFlags : uint
		{
			Default = 0u,
			DestroyWhenOwnerOrLastClientLeaves = 1u,
			PreventOwnershipTakeover = 2u,
			DestroyWhenLastClientLeaves = 4u,
			DestroyWhenOwnerLeaves = 8u
		}

		private enum PropertyID : uint
		{
			ModelType = 1u,
			OwnerID = 2u,
			LifetimeFlags = 3u,
			ModelExtension = 4u
		}

		public const uint ReservedPropertyID = 0u;

		private ReliableProperty<OwnerID> _ownerIDProperty;

		private ReliableProperty<LifetimeFlags> _lifetimeFlagsProperty;

		public bool isFreshModel { get; private set; }

		public int ownerID
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public LifetimeFlags lifetimeFlags
		{
			get
			{
				return LifetimeFlags.Default;
			}
			set
			{
			}
		}

		protected virtual uint modelType => 0u;

		protected virtual IMetaModelExtension modelExtension => null;

		public event OwnerIDDidChange ownerIDDidChange;

		public event OnLengthShouldInvalidate reliableLengthShouldInvalidate;

		static MetaModel()
		{
			// Rebuilt from native code (token 0x060009FB, RVA 0x25314F4)
			global::Normal.Realtime.Serialization.SerializerResolver.Register<global::Normal.Realtime.Serialization.MetaModel.OwnerID, global::Normal.Realtime.Serialization.MetaModel.OwnerIDSerializer>();
			global::Normal.Realtime.Serialization.SerializerResolver.Register<global::Normal.Realtime.Serialization.MetaModel.LifetimeFlags, global::Normal.Realtime.Serialization.MetaModel.LifetimeFlagsSerializer>();
		}

		protected void InvalidateReliableLength()
		{
			// Rebuilt from native code (token 0x06000A08, RVA 0x2531654)
			reliableLengthShouldInvalidate?.Invoke();
		}

		public MetaModel()
		{
		}

		public MetaModel(int ownerID, LifetimeFlags lifetimeFlags)
		{
			// Rebuilt from native code (token 0x06000A0A, RVA 0x25319B4)
			this.ownerID = ownerID;
			this.lifetimeFlags = lifetimeFlags;
		}

		int IStreamWriter.WriteLength(StreamContext context)
		{
			return 0;
		}

		void IStreamWriter.Write(WriteStream stream, StreamContext context)
		{
		}

		void IStreamReader.Read(ReadStream stream, StreamContext context)
		{
		}

		private void OnOwnerIDDidRevert(IConfirmedProperty property, uint updateID, in StreamContext context)
		{
			// Rebuilt from native code (token 0x06000A0E, RVA 0x2532268)
			FireOwnerIDDidChange(in context);
		}

		private void FireOwnerIDDidChange(in StreamContext context)
		{
			// Rebuilt from native code (token 0x06000A0F, RVA 0x25320EC)
			if ((object)ownerIDDidChange == null) return;
			try {
				ownerIDDidChange.Invoke(context);
			} catch (System.Exception exception) {
				UnityEngine.Debug.LogException(exception);
			}
		}
	}
	public class MetaModel<T> : MetaModel where T : IMetaModelExtension
	{
		private T _modelExtension;

		protected override uint modelType => 0u;

		protected override IMetaModelExtension modelExtension => null;

		public MetaModel(T modelExtension)
		{
		}
	}
}
