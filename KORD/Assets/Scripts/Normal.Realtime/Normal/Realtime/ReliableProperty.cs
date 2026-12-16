using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Normal.Realtime.Serialization;

namespace Normal.Realtime
{
	public sealed class ReliableProperty<T> : IConfirmedProperty, IProperty<T>, IProperty
	{
		private readonly PropertySerializer<T> serializer;

		private readonly IEqualityComparer<T> comparer;

		private T _confirmed;

		private T _value;

		private InflightUpdateSubscription? _inflight;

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

		public event OnDidRevertDelegate onDidRevert;

		public ReliableProperty(uint propertyID, T value)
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

		public void Confirm(uint updateID, in StreamContext context)
		{
		}

		public void UnsubscribeCallback()
		{
		}

		void IConfirmedProperty.Confirm(uint updateID, in StreamContext context)
		{
		}
	}
}
