using UnityEngine;

namespace Normal.Realtime
{
	internal sealed class RealtimeTransformRigidbody : RealtimeTransformRigidbodyBase<RigidbodyPhysicsBodyFrame, RigidbodyPhysicsStateFrame>
	{
		private readonly Rigidbody _rigidbody;

		private Vector3 _velocityPrevWrite;

		private Vector3 _angularVelocityPrevWrite;

		public RealtimeTransformRigidbody(RealtimeTransform realtimeTransform)
			: base((RealtimeTransform)null)
		{
		}

		protected override void ResetWithRemoteModel(RealtimeTransformModel model)
		{
		}

		protected override RigidbodyPhysicsBodyFrame ModelToBodyFrame(RealtimeTransformModel model)
		{
			return default;
		}

		protected override RigidbodyPhysicsStateFrame ModelToStateFrame(RealtimeTransformModel model)
		{
			return default;
		}

		protected override void SetPhysicsBodyValues(in RigidbodyPhysicsBodyFrame frame)
		{
		}

		protected override void SetPhysicsStateValues(in RigidbodyPhysicsStateFrame frame, bool modelIsUnownedSelf)
		{
		}

		protected override void AddPhysicsBodyFrame(RealtimeTransformModel model, double timestamp, bool useModelVelocity, bool useModelAngularVelocity)
		{
		}

		protected override void AddPhysicsStateFrame(RealtimeTransformModel model, double timestamp)
		{
		}

		protected override void SetModelFromRigidbody(RealtimeTransformModel model)
		{
		}

		protected override bool IsNotKinematicAndSleeping()
		{
			return false;
		}

		protected override void WakeUp()
		{
		}

		private bool ShouldSendVelocity()
		{
			return false;
		}

		private bool ShouldSendAngularVelocity()
		{
			return false;
		}

		public void OnCollisionEnter(Collision collision)
		{
		}

		public void OnCollisionExit(Collision collision)
		{
		}

		public void OnCollisionStay(Collision collision)
		{
		}

		private static Vector3 DeriveVelocity(Vector3 start, Vector3 end, float dt)
		{
			// Rebuilt from native code (token 0x060002B6, RVA 0x24EA630)
			float num;
			float num2;
			float num3;
			if (!(Mathf.Abs(0 - dt) < (System.Math.Max(Mathf.Abs(dt), 0) * 1e-06f > (Mathf.Epsilon * 8f) ? System.Math.Max(Mathf.Abs(dt), 0) * 1e-06f : Mathf.Epsilon * 8f))) {
				num = (end.x - start.x) / dt;
				num2 = (end.y - start.y) / dt;
				num3 = (end.z - start.z) / dt;
			} else {
				num = Vector3.zero.x;
				num2 = Vector3.zero.y;
				num3 = Vector3.zero.z;
			}
			return new Vector3(num, num2, num3);
		}

		private static Vector3 DeriveAngularVelocity(Quaternion start, Quaternion end, float dt)
		{
			return default;
		}
	}
}
