using System;
using Normal.Realtime.Serialization;
using UnityEngine;

namespace Normal.Realtime
{
	internal class AvatarIKGoalModel : RealtimeModel
	{
		private struct InterpolatedFrame
		{
			public float positionWeight;

			public float rotationWeight;

			public Vector3 position;

			public Quaternion rotation;
		}

		private class Interpolator : IInterpolator<InterpolatedFrame>, IInterpolator
		{
			private static readonly IInterpolator<float> _positionWeightInterpolator;

			private static readonly IInterpolator<float> _rotationWeightInterpolator;

			private static readonly IInterpolator<Vector3> _positionInterpolator;

			private static readonly IInterpolator<Quaternion> _rotationInterpolator;

			public Type valueType
			{
				get
				{
					// Rebuilt from native code (token 0x060000A1, RVA 0x24CDE3C)
					return typeof(global::Normal.Realtime.AvatarIKGoalModel.InterpolatedFrame);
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
				// Rebuilt from native code (token 0x060000A4, RVA 0x24CE174)
				global::Normal.Realtime.AvatarIKGoalModel.Interpolator._positionWeightInterpolator = global::Normal.Realtime.InterpolatorResolver.GetInterpolator<float>();
				global::Normal.Realtime.AvatarIKGoalModel.Interpolator._rotationWeightInterpolator = global::Normal.Realtime.InterpolatorResolver.GetInterpolator<float>();
				global::Normal.Realtime.AvatarIKGoalModel.Interpolator._positionInterpolator = global::Normal.Realtime.InterpolatorResolver.GetInterpolator<Vector3>();
				global::Normal.Realtime.AvatarIKGoalModel.Interpolator._rotationInterpolator = global::Normal.Realtime.InterpolatorResolver.GetInterpolator<Quaternion>();
			}
		}

		private enum PropertyID : uint
		{
			PositionWeight = 1u,
			RotationWeight = 2u,
			Position = 3u,
			Rotation = 4u
		}

		private float _positionWeight;

		private float _rotationWeight;

		private Vector3 _position;

		private Quaternion _rotation;

		private static readonly Interpolator _interpolator;

		private Timeline<InterpolatedFrame> _timeline;

		private readonly InterpolationDelay _delay;

		private InterpolatedFrame? _interpolatedFrame;

		private double _lastInterpolatedRoomTime;

		private ReliableProperty<float> _positionWeightProperty;

		private ReliableProperty<float> _rotationWeightProperty;

		private ReliableProperty<Vector3> _positionProperty;

		private ReliableProperty<Quaternion> _rotationProperty;

		public float positionWeight
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float rotationWeight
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

		public Quaternion rotation
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		public float positionWeightInterpolated => 0f;

		public float rotationWeightInterpolated => 0f;

		public Vector3 positionInterpolated => default;

		public Quaternion rotationInterpolated => default;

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
			// Rebuilt from native code (token 0x0600009F, RVA 0x24CDD74)
			_positionWeight = this.positionWeight;
			_rotationWeight = this.rotationWeight;
			var position = this.position;
			_position.x = position.x; _position.y = position.y;
			_position.z = position.z;
			var rotation = this.rotation;
			_rotation.x = rotation.x; _rotation.y = rotation.y;
			_rotation.z = rotation.z; _rotation.w = rotation.w;
		}

		public AvatarIKGoalModel() : base(null, null)
		{
			// Rebuilt from native code (token 0x0600009A, RVA 0x24CD4D0)
			_positionWeightProperty = new global::Normal.Realtime.ReliableProperty<float>(1, _positionWeight);
			_rotationWeightProperty = new global::Normal.Realtime.ReliableProperty<float>(2, _rotationWeight);
			_positionProperty = new global::Normal.Realtime.ReliableProperty<Vector3>(3, _position);
			_rotationProperty = new global::Normal.Realtime.ReliableProperty<Quaternion>(4, _rotation);
		}

		static AvatarIKGoalModel()
		{
			// Rebuilt from native code (token 0x060000A0, RVA 0x24CDDB8)
			global::Normal.Realtime.AvatarIKGoalModel._interpolator = new global::Normal.Realtime.AvatarIKGoalModel.Interpolator();
		}
	}
}
