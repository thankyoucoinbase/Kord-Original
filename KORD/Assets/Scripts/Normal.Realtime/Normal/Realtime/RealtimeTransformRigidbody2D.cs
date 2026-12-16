using UnityEngine;

namespace Normal.Realtime
{
	internal sealed class RealtimeTransformRigidbody2D : RealtimeTransformRigidbodyBase<Rigidbody2DPhysicsBodyFrame, Rigidbody2DPhysicsStateFrame>
	{
		private readonly Rigidbody2D _rigidbody;

		private Vector2 _velocityPrevWrite;

		private float _angularVelocityPrevWrite;

		public RealtimeTransformRigidbody2D(RealtimeTransform realtimeTransform)
			: base((RealtimeTransform)null)
		{
		}

		protected override void ResetWithRemoteModel(RealtimeTransformModel model)
		{
		}

		protected override Rigidbody2DPhysicsBodyFrame ModelToBodyFrame(RealtimeTransformModel model)
		{
			return default;
		}

		protected override Rigidbody2DPhysicsStateFrame ModelToStateFrame(RealtimeTransformModel model)
		{
			return default;
		}

		protected override void SetPhysicsBodyValues(in Rigidbody2DPhysicsBodyFrame frame)
		{
		}

		protected override void SetPhysicsStateValues(in Rigidbody2DPhysicsStateFrame frame, bool modelIsUnownedSelf)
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

		public void OnCollisionEnter2D(Collision2D collision)
		{
		}

		public void OnCollisionExit2D(Collision2D collision)
		{
		}

		public void OnCollisionStay2D(Collision2D collision)
		{
		}

		private static Vector2 DeriveVelocity(Vector2 start, Vector2 end, float dt)
		{
			// Rebuilt from native code (token 0x060002C8, RVA 0x24EBB34)
			float num;
			float num2;
			if (!(Mathf.Abs(0 - dt) < (System.Math.Max(Mathf.Abs(dt), 0) * 1e-06f > (Mathf.Epsilon * 8f) ? System.Math.Max(Mathf.Abs(dt), 0) * 1e-06f : Mathf.Epsilon * 8f))) {
				num = (end.x - start.x) / dt;
				num2 = (end.y - start.y) / dt;
			} else {
				num = Vector2.zero.x;
				num2 = Vector2.zero.y;
			}
			return new Vector2(num, num2);
		}

		private static float DeriveAngularVelocity(float start, float end, float dt)
		{
			// Rebuilt from native code (token 0x060002C9, RVA 0x24EBC1C)
			float num;
			if (Mathf.Abs(0 - dt) < (System.Math.Max(Mathf.Abs(dt), 0) * 1e-06f > (Mathf.Epsilon * 8f) ? System.Math.Max(Mathf.Abs(dt), 0) * 1e-06f : Mathf.Epsilon * 8f)) {
				num = 0;
			} else {
				num = (end - start) / dt;
			}
			return num;
		}
	}
}
