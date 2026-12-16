using System;
using Normal.Realtime.Serialization;
using UnityEngine;

namespace Normal.Realtime
{
	internal class AvatarIKHintModel : RealtimeModel
	{
		private struct InterpolatedFrame
		{
			public float weight;

			public Vector3 position;
		}

		private class Interpolator : IInterpolator<InterpolatedFrame>, IInterpolator
		{
			private static readonly IInterpolator<float> _weightInterpolator;

			private static readonly IInterpolator<Vector3> _positionInterpolator;

			public Type valueType
			{
				get
				{
					// Rebuilt from native code (token 0x060000B6, RVA 0x24CEEE8)
					return typeof(global::Normal.Realtime.AvatarIKHintModel.InterpolatedFrame);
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
				// Rebuilt from native code (token 0x060000B9, RVA 0x24CF0F0)
				global::Normal.Realtime.AvatarIKHintModel.Interpolator._weightInterpolator = global::Normal.Realtime.InterpolatorResolver.GetInterpolator<float>();
				global::Normal.Realtime.AvatarIKHintModel.Interpolator._positionInterpolator = global::Normal.Realtime.InterpolatorResolver.GetInterpolator<Vector3>();
			}
		}

		private enum PropertyID : uint
		{
			Weight = 1u,
			Position = 2u
		}

		private float _weight;

		private Vector3 _position;

		private static readonly Interpolator _interpolator;

		private Timeline<InterpolatedFrame> _timeline;

		private readonly InterpolationDelay _delay;

		private InterpolatedFrame? _interpolatedFrame;

		private double _lastInterpolatedRoomTime;

		private ReliableProperty<float> _weightProperty;

		private ReliableProperty<Vector3> _positionProperty;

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

		public Vector3 position
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		public float weightInterpolated => 0f;

		public Vector3 positionInterpolated => default;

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
			// Rebuilt from native code (token 0x060000B4, RVA 0x24CEE3C)
			_weight = this.weight;
			var position = this.position;
			_position.x = position.x; _position.y = position.y;
			_position.z = position.z;
		}

		public AvatarIKHintModel() : base(null, null)
		{
			// Rebuilt from native code (token 0x060000AF, RVA 0x24CE85C)
			_weightProperty = new global::Normal.Realtime.ReliableProperty<float>(1, _weight);
			_positionProperty = new global::Normal.Realtime.ReliableProperty<Vector3>(2, _position);
		}

		static AvatarIKHintModel()
		{
			// Rebuilt from native code (token 0x060000B5, RVA 0x24CEE64)
			global::Normal.Realtime.AvatarIKHintModel._interpolator = new global::Normal.Realtime.AvatarIKHintModel.Interpolator();
		}
	}
}
