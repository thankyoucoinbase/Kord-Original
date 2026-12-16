using System;
using Normal.Realtime.Serialization;

namespace Normal.Realtime
{
	internal class AnimatorLayerModel : RealtimeModel
	{
		private struct InterpolatedFrame
		{
			public float weight;
		}

		private class Interpolator : IInterpolator<InterpolatedFrame>, IInterpolator
		{
			private static readonly IInterpolator<float> _weightInterpolator;

			public Type valueType
			{
				get
				{
					// Rebuilt from native code (token 0x06000070, RVA 0x24CBB4C)
					return typeof(global::Normal.Realtime.AnimatorLayerModel.InterpolatedFrame);
				}
			}

			public InterpolatedFrame Interpolate(in InterpolatedFrame a, in InterpolatedFrame b, float t)
			{
				return default;
			}

			InterpolatedFrame IInterpolator<InterpolatedFrame>.Interpolate(in InterpolatedFrame a, in InterpolatedFrame b, float t)
			{
				return default;
			}

			static Interpolator()
			{
				// Rebuilt from native code (token 0x06000073, RVA 0x24CBCA8)
				global::Normal.Realtime.AnimatorLayerModel.Interpolator._weightInterpolator = global::Normal.Realtime.InterpolatorResolver.GetInterpolator<float>();
			}
		}

		private enum PropertyID : uint
		{
			NameHash = 1u,
			Weight = 2u,
			IsInTransition = 3u,
			CurrentStatePathHash = 4u,
			CurrentStateNormalizedTime = 5u
		}

		private int _nameHash;

		private float _weight;

		private bool _isInTransition;

		private int _currentStatePathHash;

		private float _currentStateNormalizedTime;

		private static readonly Interpolator _interpolator;

		private Timeline<InterpolatedFrame> _timeline;

		private readonly InterpolationDelay _delay;

		private InterpolatedFrame? _interpolatedFrame;

		private double _lastInterpolatedRoomTime;

		private ReliableProperty<int> _nameHashProperty;

		private ReliableProperty<float> _weightProperty;

		private ReliableProperty<bool> _isInTransitionProperty;

		private ReliableProperty<int> _currentStatePathHashProperty;

		private ReliableProperty<float> _currentStateNormalizedTimeProperty;

		public int nameHash
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public float weight
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public bool isInTransition
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public int currentStatePathHash
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public float currentStateNormalizedTime
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float weightInterpolated => 0f;

		private InterpolatedFrame? GetInterpolatedFrame()
		{
			return null;
		}

		private void AddTimelineFrame(double timestamp)
		{
		}

		public void ClearLocalInterpolation()
		{
		}

		protected override void OnParentReplaced(RealtimeModel previousParent, RealtimeModel currentParent)
		{
		}

		protected override int WriteLength(StreamContext context)
		{
			return 0;
		}

		protected override void Write(WriteStream stream, StreamContext context)
		{
		}

		protected override void Read(ReadStream stream, StreamContext context)
		{
		}

		private void UpdateBackingFields()
		{
			// Rebuilt from native code (token 0x0600006E, RVA 0x24CBA7C)
			_nameHash = this.nameHash;
			_weight = this.weight;
			_isInTransition = this.isInTransition;
			_currentStatePathHash = this.currentStatePathHash;
			_currentStateNormalizedTime = this.currentStateNormalizedTime;
		}

		public AnimatorLayerModel() : base(null, null)
		{
			// Rebuilt from native code (token 0x06000069, RVA 0x24CB0CC)
			_nameHashProperty = new global::Normal.Realtime.ReliableProperty<int>(1, _nameHash);
			_weightProperty = new global::Normal.Realtime.ReliableProperty<float>(2, _weight);
			_isInTransitionProperty = new global::Normal.Realtime.ReliableProperty<bool>(3, _isInTransition);
			_currentStatePathHashProperty = new global::Normal.Realtime.ReliableProperty<int>(4, _currentStatePathHash);
			_currentStateNormalizedTimeProperty = new global::Normal.Realtime.ReliableProperty<float>(5, _currentStateNormalizedTime);
		}

		static AnimatorLayerModel()
		{
			// Rebuilt from native code (token 0x0600006F, RVA 0x24CBAC8)
			global::Normal.Realtime.AnimatorLayerModel._interpolator = new global::Normal.Realtime.AnimatorLayerModel.Interpolator();
		}
	}
}
