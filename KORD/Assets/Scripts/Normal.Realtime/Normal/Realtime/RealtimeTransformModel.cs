using System;
using System.Runtime.CompilerServices;
using Normal.Realtime.Serialization;
using UnityEngine;

namespace Normal.Realtime
{
	public class RealtimeTransformModel : RealtimeModel
	{
		[Flags]
		public enum PhysicsState
		{
			Default = 0,
			ShouldExtrapolate = 1,
			UseGravity = 2,
			IsKinematic = 4,
			IsSleeping = 8,
			MaintainOwnershipWhileSleeping = 0x10
		}

		[Obsolete]
		public delegate void TransformWriteHandler(RealtimeTransformModel sender);

		[Obsolete]
		public delegate void TransformReadHandler(RealtimeTransformModel sender, PropertyChangeSet changes);

		public enum PropertyID : uint
		{
			Position = 1u,
			Rotation = 2u,
			Scale = 3u,
			Velocity = 4u,
			AngularVelocity = 5u,
			PhysicsState = 7u,
			PhysicsBodyTimeOffset = 9u,
			PhysicsStateTimeOffset = 10u,
			SyncPosition = 11u,
			SyncRotation = 12u,
			SyncScale = 13u,
			SkipInterpolation = 14u
		}

		public class PropertyChangeSet : Normal.Realtime.PropertyChangeSet
		{
			public bool position
			{
				get
				{
					// Rebuilt from native code (token 0x06000271, RVA 0x24DF060)
					bool flag = false;
					return Contains(1, out flag) & flag;
				}
			}

			public bool rotation
			{
				get
				{
					// Rebuilt from native code (token 0x06000272, RVA 0x24DF08C)
					bool flag = false;
					return Contains(2, out flag) & flag;
				}
			}

			public bool scale
			{
				get
				{
					// Rebuilt from native code (token 0x06000273, RVA 0x24DF0B8)
					bool flag = false;
					return Contains(3, out flag) & flag;
				}
			}

			public bool velocity
			{
				get
				{
					// Rebuilt from native code (token 0x06000274, RVA 0x24DF0E4)
					bool flag = false;
					return Contains(4, out flag) & flag;
				}
			}

			public bool angularVelocity
			{
				get
				{
					// Rebuilt from native code (token 0x06000275, RVA 0x24DF110)
					bool flag = false;
					return Contains(5, out flag) & flag;
				}
			}

			public bool physicsState
			{
				get
				{
					// Rebuilt from native code (token 0x06000276, RVA 0x24DF13C)
					bool flag = false;
					return Contains(7, out flag) & flag;
				}
			}

			public bool physicsBodyTimeOffset
			{
				get
				{
					// Rebuilt from native code (token 0x06000277, RVA 0x24DF168)
					bool flag = false;
					return Contains(9, out flag) & flag;
				}
			}

			public bool physicsStateTimeOffset
			{
				get
				{
					// Rebuilt from native code (token 0x06000278, RVA 0x24DF194)
					bool flag = false;
					return Contains(10, out flag) & flag;
				}
			}

			public bool syncPosition
			{
				get
				{
					// Rebuilt from native code (token 0x06000279, RVA 0x24DF1C0)
					bool flag = false;
					return Contains(11, out flag) & flag;
				}
			}

			public bool syncRotation
			{
				get
				{
					// Rebuilt from native code (token 0x0600027A, RVA 0x24DF1EC)
					bool flag = false;
					return Contains(12, out flag) & flag;
				}
			}

			public bool syncScale
			{
				get
				{
					// Rebuilt from native code (token 0x0600027B, RVA 0x24DF218)
					bool flag = false;
					return Contains(13, out flag) & flag;
				}
			}

			public bool skipInterpolation
			{
				get
				{
					// Rebuilt from native code (token 0x0600027C, RVA 0x24DF244)
					bool flag = false;
					return Contains(14, out flag) & flag;
				}
			}

			public PropertyChangeSet()
				: base(0u)
			{
				// Rebuilt from native code (token 0x0600027D, RVA 0x24DDDAC)

			}
		}

		[RealtimeProperty(1u, false, false, true)]
		private Vector3 _position;

		[RealtimeProperty(2u, false, false, true)]
		private Quaternion _rotation;

		[RealtimeProperty(3u, false, false, true)]
		private Vector3 _scale;

		[RealtimeProperty(4u, false, false, true)]
		private Vector3 _velocity;

		[RealtimeProperty(5u, false, false, true)]
		private Vector3 _angularVelocity;

		[RealtimeProperty(7u, true, false, true)]
		private PhysicsState _physicsState;

		[RealtimeProperty(9u, false, false, true)]
		private float _physicsBodyTimeOffset;

		[RealtimeProperty(10u, true, false, true)]
		private float _physicsStateTimeOffset;

		[RealtimeProperty(11u, true, false, true)]
		private bool _syncPosition;

		[RealtimeProperty(12u, true, false, true)]
		private bool _syncRotation;

		[RealtimeProperty(13u, true, false, true)]
		private bool _syncScale;

		[RealtimeProperty(14u, false, false, true)]
		private bool _skipInterpolation;

		private const float __epsilonPosition = 1E-10f;

		private const float __epsilonRotation = 1E-06f;

		private const float __epsilonScale = 1E-10f;

		private const float __epsilonVelocity = 1E-10f;

		private const float __epsilonAngularVelocity = 1E-10f;

		internal IRealtimeTransformCallbacks callbacks;

		private UnreliableProperty<Vector3> _positionProperty;

		private UnreliableProperty<Quaternion> _rotationProperty;

		private UnreliableProperty<Vector3> _scaleProperty;

		private UnreliableProperty<Vector3> _velocityProperty;

		private UnreliableProperty<Vector3> _angularVelocityProperty;

		private ReliableProperty<uint> _physicsStateProperty;

		private UnreliableProperty<float> _physicsBodyTimeOffsetProperty;

		private ReliableProperty<float> _physicsStateTimeOffsetProperty;

		private ReliableProperty<bool> _syncPositionProperty;

		private ReliableProperty<bool> _syncRotationProperty;

		private ReliableProperty<bool> _syncScaleProperty;

		private UnreliableProperty<bool> _skipInterpolationProperty;

		private readonly PropertyChangeSet _propertyChangeSet;

		public bool useGravity
		{
			get
			{
				// Rebuilt from native code (token 0x0600022B, RVA 0x24DCCB0)
				return (((int)this.physicsState >> 1) & 1) != 0;
			}
			set
			{
				// Rebuilt from native code (token 0x0600022C, RVA 0x24DCCC4)
				SetPhysicsFlag(global::Normal.Realtime.RealtimeTransformModel.PhysicsState.UseGravity, value);
			}
		}

		public bool isKinematic
		{
			get
			{
				// Rebuilt from native code (token 0x0600022D, RVA 0x24D9E50)
				return (((int)this.physicsState >> 2) & 1) != 0;
			}
			set
			{
				// Rebuilt from native code (token 0x0600022E, RVA 0x24DCCD0)
				SetPhysicsFlag(global::Normal.Realtime.RealtimeTransformModel.PhysicsState.IsKinematic, value);
			}
		}

		public bool isSleeping
		{
			get
			{
				// Rebuilt from native code (token 0x0600022F, RVA 0x24DADFC)
				return (((int)this.physicsState >> 3) & 1) != 0;
			}
			set
			{
				// Rebuilt from native code (token 0x06000230, RVA 0x24DCCDC)
				SetPhysicsFlag(global::Normal.Realtime.RealtimeTransformModel.PhysicsState.IsSleeping, value);
			}
		}

		public bool maintainOwnershipWhileSleeping
		{
			get
			{
				// Rebuilt from native code (token 0x06000231, RVA 0x24DCCE8)
				return (((int)this.physicsState >> 4) & 1) != 0;
			}
			set
			{
				// Rebuilt from native code (token 0x06000232, RVA 0x24DCCFC)
				SetPhysicsFlag(global::Normal.Realtime.RealtimeTransformModel.PhysicsState.MaintainOwnershipWhileSleeping, value);
			}
		}

		public double timestamp { get; private set; }

		public bool hasTransformChanges => false;

		public bool hasPhysicsBodyChanges => false;

		public bool hasPhysicsStateChanges => false;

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

		public Vector3 scale
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		public Vector3 velocity
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		public Vector3 angularVelocity
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		public float rotation2D
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public Vector2 velocity2D
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		public float angularVelocity2D
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float physicsBodyTimeOffset
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public PhysicsState physicsState
		{
			get
			{
				return PhysicsState.Default;
			}
			set
			{
			}
		}

		public float physicsStateTimeOffset
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public bool syncPosition
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool syncRotation
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool syncScale
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool skipInterpolation
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		[Obsolete]
		public event TransformWriteHandler onWillWrite;

		[Obsolete]
		public event TransformReadHandler onDidRead;

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static bool IsVectorNaN(Vector3 v)
		{
			// Rebuilt from native code (token 0x0600021C, RVA 0x24DC0A8)
			if ((ulong)(BitConverter.SingleToInt32Bits(v.x) & 0x7FFFFFFF) > (ulong)(0x7F800000) || !((ulong)(BitConverter.SingleToInt32Bits(v.y) & 0x7FFFFFFF) <= (ulong)0x7F800000)) {
				return true;
			}
			return (ulong)(BitConverter.SingleToInt32Bits(v.z) & 0x7FFFFFFF) > (ulong)(0x7F800000);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static bool IsVectorNaN(Vector2 v)
		{
			// Rebuilt from native code (token 0x0600021D, RVA 0x24DC0EC)
			return ((ulong)(BitConverter.SingleToInt32Bits(v.x) & 0x7FFFFFFF) > (ulong)(0x7F800000)) | ((ulong)(BitConverter.SingleToInt32Bits(v.y) & 0x7FFFFFFF) > (ulong)(0x7F800000));
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static bool IsVectorEqual(Vector3 a, Vector3 b, float epsilon)
		{
			// Rebuilt from native code (token 0x0600021E, RVA 0x24DC118)
			return (a.z - b.z) * (a.z - b.z) + ((a.x - b.x) * (a.x - b.x) + (a.y - b.y) * (a.y - b.y)) < epsilon;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static bool IsQuaternionNaN(Quaternion q)
		{
			// Rebuilt from native code (token 0x0600021F, RVA 0x24DC144)
			if ((ulong)(BitConverter.SingleToInt32Bits(q.x) & 0x7FFFFFFF) > (ulong)(0x7F800000) || (ulong)(BitConverter.SingleToInt32Bits(q.y) & 0x7FFFFFFF) > (ulong)(0x7F800000) || !((ulong)(BitConverter.SingleToInt32Bits(q.z) & 0x7FFFFFFF) <= (ulong)0x7F800000)) {
				return true;
			}
			return (ulong)(BitConverter.SingleToInt32Bits(q.w) & 0x7FFFFFFF) > (ulong)(0x7F800000);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static bool IsQuaternionEqual(Quaternion a, Quaternion b, float epsilon)
		{
			// Rebuilt from native code (token 0x06000220, RVA 0x24DC198)
			return 1f - (a.w * b.w + (a.z * b.z + (a.x * b.x + a.y * b.y))) < epsilon;
		}

		public void SetSafePosition(Vector3 p)
		{
			// Rebuilt from native code (token 0x06000221, RVA 0x24DB4C8)
			if ((ulong)(BitConverter.SingleToInt32Bits(p.x) & 0x7FFFFFFF) > (ulong)(0x7F800000)) return;
			if ((ulong)(BitConverter.SingleToInt32Bits(p.y) & 0x7FFFFFFF) > (ulong)(0x7F800000)) return;
			if ((ulong)(BitConverter.SingleToInt32Bits(p.z) & 0x7FFFFFFF) > (ulong)(0x7F800000)) return;
			var position = this.position;
			if (!((position.z - p.z) * (position.z - p.z) + ((position.x - p.x) * (position.x - p.x) + (position.y - p.y) * (position.y - p.y)) < 1e-10f)) {
				this.position = p;
			}
		}

		public void SetSafeRotation(Quaternion r)
		{
			// Rebuilt from native code (token 0x06000222, RVA 0x24DB580)
			if ((ulong)(BitConverter.SingleToInt32Bits(r.x) & 0x7FFFFFFF) > (ulong)(0x7F800000)) return;
			if ((ulong)(BitConverter.SingleToInt32Bits(r.y) & 0x7FFFFFFF) > (ulong)(0x7F800000)) return;
			if ((ulong)(BitConverter.SingleToInt32Bits(r.z) & 0x7FFFFFFF) > (ulong)(0x7F800000)) return;
			if ((ulong)(BitConverter.SingleToInt32Bits(r.w) & 0x7FFFFFFF) > (ulong)(0x7F800000)) return;
			var rotation = this.rotation;
			if (!(1f - (r.w * rotation.w + (r.z * rotation.z + (r.x * rotation.x + r.y * rotation.y))) < 1e-06f)) {
				this.rotation = r;
			}
		}

		public void SetSafeRotation2D(float r)
		{
			// Rebuilt from native code (token 0x06000223, RVA 0x24DC388)
			if ((ulong)(BitConverter.SingleToInt32Bits(r) & 0x7FFFFFFF) <= (ulong)0x7F800000) {
				this.rotation2D = r;
			}
		}

		public void SetSafeScale(Vector3 s)
		{
			// Rebuilt from native code (token 0x06000224, RVA 0x24DB654)
			if ((ulong)(BitConverter.SingleToInt32Bits(s.x) & 0x7FFFFFFF) > (ulong)(0x7F800000)) return;
			if ((ulong)(BitConverter.SingleToInt32Bits(s.y) & 0x7FFFFFFF) > (ulong)(0x7F800000)) return;
			if ((ulong)(BitConverter.SingleToInt32Bits(s.z) & 0x7FFFFFFF) > (ulong)(0x7F800000)) return;
			var scale = this.scale;
			if (!((scale.z - s.z) * (scale.z - s.z) + ((scale.x - s.x) * (scale.x - s.x) + (scale.y - s.y) * (scale.y - s.y)) < 1e-10f)) {
				this.scale = s;
			}
		}

		public void SetSafeVelocity(Vector3 v)
		{
			// Rebuilt from native code (token 0x06000225, RVA 0x24DC588)
			if ((ulong)(BitConverter.SingleToInt32Bits(v.x) & 0x7FFFFFFF) > (ulong)(0x7F800000)) return;
			if ((ulong)(BitConverter.SingleToInt32Bits(v.y) & 0x7FFFFFFF) > (ulong)(0x7F800000)) return;
			if ((ulong)(BitConverter.SingleToInt32Bits(v.z) & 0x7FFFFFFF) > (ulong)(0x7F800000)) return;
			var velocity = this.velocity;
			if (!((velocity.z - v.z) * (velocity.z - v.z) + ((velocity.x - v.x) * (velocity.x - v.x) + (velocity.y - v.y) * (velocity.y - v.y)) < 1e-10f)) {
				this.velocity = v;
			}
		}

		public void SetSafeVelocity2D(Vector2 v)
		{
			// Rebuilt from native code (token 0x06000226, RVA 0x24DC768)
			if ((ulong)(BitConverter.SingleToInt32Bits(v.x) & 0x7FFFFFFF) > (ulong)(0x7F800000)) return;
			if ((ulong)(BitConverter.SingleToInt32Bits(v.y) & 0x7FFFFFFF) > (ulong)(0x7F800000)) return;
			this.velocity2D = v;
		}

		public void SetSafeAngularVelocity(Vector3 v)
		{
			// Rebuilt from native code (token 0x06000227, RVA 0x24DC850)
			if ((ulong)(BitConverter.SingleToInt32Bits(v.x) & 0x7FFFFFFF) > (ulong)(0x7F800000)) return;
			if ((ulong)(BitConverter.SingleToInt32Bits(v.y) & 0x7FFFFFFF) > (ulong)(0x7F800000)) return;
			if ((ulong)(BitConverter.SingleToInt32Bits(v.z) & 0x7FFFFFFF) > (ulong)(0x7F800000)) return;
			var angularVelocity = this.angularVelocity;
			if (!((angularVelocity.z - v.z) * (angularVelocity.z - v.z) + ((angularVelocity.x - v.x) * (angularVelocity.x - v.x) + (angularVelocity.y - v.y) * (angularVelocity.y - v.y)) < 1e-10f)) {
				this.angularVelocity = v;
			}
		}

		public void SetSafeAngularVelocity2D(float v)
		{
			// Rebuilt from native code (token 0x06000228, RVA 0x24DCA30)
			if ((ulong)(BitConverter.SingleToInt32Bits(v) & 0x7FFFFFFF) <= (ulong)0x7F800000) {
				this.angularVelocity2D = v;
			}
		}

		private bool GetPhysicsFlag(PhysicsState flag)
		{
			// Rebuilt from native code (token 0x06000229, RVA 0x24DCB50)
			return (flag & ~this.physicsState) == 0;
		}

		private void SetPhysicsFlag(PhysicsState flag, bool value)
		{
		}

		[RealtimeCallback(RealtimeModelEvent.OnWillWrite)]
		private void OnWillWrite()
		{
			// Rebuilt from native code (token 0x06000237, RVA 0x24DCF88)
			if (callbacks == null) return;
			callbacks.OnTransformWillWrite(this);
		}

		[RealtimeCallback(RealtimeModelEvent.OnDidReadProperties)]
		private void OnDidReadProperties(PropertyChangeSet changes)
		{
			// Rebuilt from native code (token 0x06000238, RVA 0x24DD034)
			if (callbacks == null) return;
			callbacks.OnTransformDidReadProperties(this, changes);
		}

		protected override void OnWillWriteWrapper()
		{
			// Rebuilt from native code (token 0x0600025C, RVA 0x24DD5A4)
			OnWillWrite();
		}

		protected override void OnDynamicDidReadWrapper()
		{
		}

		protected override void OnParentReplaced(RealtimeModel previousParent, RealtimeModel currentParent)
		{
		}

		private void physicsStatePropertyDidRevert(IConfirmedProperty property, uint updateID, in StreamContext context)
		{
		}

		private void physicsStateTimeOffsetPropertyDidRevert(IConfirmedProperty property, uint updateID, in StreamContext context)
		{
		}

		private void syncPositionPropertyDidRevert(IConfirmedProperty property, uint updateID, in StreamContext context)
		{
		}

		private void syncRotationPropertyDidRevert(IConfirmedProperty property, uint updateID, in StreamContext context)
		{
		}

		private void syncScalePropertyDidRevert(IConfirmedProperty property, uint updateID, in StreamContext context)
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
			// Rebuilt from native code (token 0x06000268, RVA 0x24DED00)
			var position = this.position;
			_position.x = position.x; _position.y = position.y;
			_position.z = position.z;
			var rotation = this.rotation;
			_rotation.x = rotation.x; _rotation.y = rotation.y;
			_rotation.z = rotation.z; _rotation.w = rotation.w;
			var scale = this.scale;
			_scale.x = scale.x; _scale.y = scale.y;
			_scale.z = scale.z;
			var velocity = this.velocity;
			_velocity.x = velocity.x; _velocity.y = velocity.y;
			_velocity.z = velocity.z;
			var angularVelocity = this.angularVelocity;
			_angularVelocity.x = angularVelocity.x;
			_angularVelocity.y = angularVelocity.y;
			_angularVelocity.z = angularVelocity.z;
			_physicsState = this.physicsState;
			_physicsBodyTimeOffset = this.physicsBodyTimeOffset;
			_physicsStateTimeOffset = this.physicsStateTimeOffset;
			_syncPosition = this.syncPosition;
			_syncRotation = this.syncRotation;
			_syncScale = this.syncScale;
			_skipInterpolation = this.skipInterpolation;
		}
	}
}
