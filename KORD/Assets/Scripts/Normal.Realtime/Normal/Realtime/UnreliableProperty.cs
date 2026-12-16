using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Normal.Realtime.Serialization;

namespace Normal.Realtime
{
	public sealed class UnreliableProperty<T> : IUnconfirmedProperty, IProperty<T>, IProperty
	{
		internal const int __resendCount = 2;

		private readonly PropertySerializer<T> serializer;

		private readonly IEqualityComparer<T> comparer;

		private T _value;

		private T _initialSerializedValue;

		private bool _resendEnabled;

		private int _resendCount;

		internal bool useRedundantWrites => false;

		public T value
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		public bool dirty { get; private set; }

		public UnreliableProperty(uint propertyID, T value)
		{
		}

		public void SetRedundantWritesEnabled(bool value)
		{
		}

		private void UpdateValue(T value)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private bool ShouldWrite(StreamContext context)
		{
			return false;
		}

		public int WriteLength(StreamContext context)
		{
			return 0;
		}

		public bool Write(WriteStream stream, StreamContext context)
		{
			return false;
		}

		public bool Read(ReadStream stream, StreamContext context)
		{
			return false;
		}

		public bool ReadValue(ReadStream stream, StreamContext context)
		{
			return false;
		}

		private bool ReadByteArray(ReadStream stream, StreamContext context)
		{
			return false;
		}
	}
}
