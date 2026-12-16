using Normal.Utility;

namespace Normal.Realtime
{
	public class Timeline<T> where T : struct
	{
		private struct TimelineEntry
		{
			public double time;

			public T value;
		}

		public delegate T TimelineInterpolator(in T a, in T b, float t);

		public delegate T TimelineExtrapolator(in T frame, float deltaTime);

		private const int __bufferSize = 10;

		private readonly RingBuffer<TimelineEntry> _buffer;

		private readonly TimelineInterpolator _interpolator;

		private readonly TimelineExtrapolator _extrapolator;

		private double _newestTime;

		private double _oldestTime;

		public bool isEmpty => false;

		public bool isNotEmpty => false;

		private static T __defaultInterpolator(in T a, in T b, float t)
		{
			return default;
		}

		private static T __defaultExtrapolator(in T frame, float deltaTime)
		{
			return default;
		}

		public Timeline()
		{
		}

		public Timeline(TimelineInterpolator interpolator)
		{
		}

		public Timeline(TimelineInterpolator interpolator, TimelineExtrapolator extrapolator)
		{
		}

		public Timeline(IInterpolator<T> interpolator)
		{
		}

		public void Clear()
		{
		}

		private void ThrowIfEmpty()
		{
		}

		public bool IsTimeInsideTimeline(double time)
		{
			return false;
		}

		public bool IsTimeAheadTimeline(double time)
		{
			return false;
		}

		public bool IsTimeBehindTimeline(double time)
		{
			return false;
		}

		public double GetNewestTime()
		{
			return 0.0;
		}

		public T GetNewestValue()
		{
			return default;
		}

		public T GetValueAtIndex(int index)
		{
			return default;
		}

		public double GetOldestTime()
		{
			return 0.0;
		}

		public T GetOldestValue()
		{
			return default;
		}

		public void Add(double time, T value)
		{
		}

		public T Get(double time)
		{
			return default;
		}
	}
}
