namespace Normal.Utility
{
	public class RingBuffer<T>
	{
		private readonly T[] _buffer;

		private int _front;

		private int _count;

		public int capacity => 0;

		public int count => 0;

		public bool isEmpty => false;

		public bool isFull => false;

		public T front => default;

		public T back => default;

		public T this[int index]
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		public T next => default;

		public RingBuffer(int capacity)
		{
		}

		private int InternalIndex(int index)
		{
			return 0;
		}

		private T GetElement(int index, bool safe = true)
		{
			return default;
		}

		private void SetElement(int index, T value, bool safe = true)
		{
		}

		private void ThrowIfEmpty()
		{
		}

		private void ThrowIfOutOfRange(int index)
		{
		}

		public void Enqueue(T value)
		{
		}

		public T Dequeue()
		{
			return default;
		}

		public T DequeueFront()
		{
			return default;
		}

		public void Clear()
		{
		}
	}
}
