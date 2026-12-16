using System;
using Normal.Realtime.Serialization;

namespace Normal.Realtime
{
	internal class AnimatorParameterModel : RealtimeModel
	{
		private struct InterpolatedFrame
		{
			public float floatValue;
		}

		private class Interpolator : IInterpolator<InterpolatedFrame>, IInterpolator
		{
			private static readonly IInterpolator<float> _floatValueInterpolator;

			public Type valueType
			{
				get
				{
					// Rebuilt from native code (token 0x06000086, RVA 0x24CC9E0)
					return typeof(global::Normal.Realtime.AnimatorParameterModel.InterpolatedFrame);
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
				// Rebuilt from native code (token 0x06000089, RVA 0x24CCB3C)
				global::Normal.Realtime.AnimatorParameterModel.Interpolator._floatValueInterpolator = global::Normal.Realtime.InterpolatorResolver.GetInterpolator<float>();
			}
		}

		private enum PropertyID : uint
		{
			NameHash = 1u,
			FloatValue = 2u,
			IntValue = 3u
		}

		private int _nameHash;

		private float _floatValue;

		private int _intValue;

		private static readonly Interpolator _interpolator;

		private Timeline<InterpolatedFrame> _timeline;

		private readonly InterpolationDelay _delay;

		private InterpolatedFrame? _interpolatedFrame;

		private double _lastInterpolatedRoomTime;

		private ReliableProperty<int> _nameHashProperty;

		private ReliableProperty<float> _floatValueProperty;

		private ReliableProperty<int> _intValueProperty;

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

		public float floatValue
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public int intValue
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public float floatValueInterpolated => 0f;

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
			// Rebuilt from native code (token 0x06000084, RVA 0x24CC92C)
			_nameHash = this.nameHash;
			_floatValue = this.floatValue;
			_intValue = this.intValue;
		}

		public AnimatorParameterModel() : base(null, null)
		{
			// Rebuilt from native code (token 0x0600007F, RVA 0x24CC260)
			_nameHashProperty = new global::Normal.Realtime.ReliableProperty<int>(1, _nameHash);
			_floatValueProperty = new global::Normal.Realtime.ReliableProperty<float>(2, _floatValue);
			_intValueProperty = new global::Normal.Realtime.ReliableProperty<int>(3, _intValue);
		}

		static AnimatorParameterModel()
		{
			// Rebuilt from native code (token 0x06000085, RVA 0x24CC95C)
			global::Normal.Realtime.AnimatorParameterModel._interpolator = new global::Normal.Realtime.AnimatorParameterModel.Interpolator();
		}
	}
}
