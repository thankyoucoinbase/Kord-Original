using UnityEngine;

namespace Normal.Realtime
{
	internal abstract class RealtimeTransformRigidbodyBase<TBodyFrame, TStateFrame> : IRealtimeTransformStrategy where TBodyFrame : struct where TStateFrame : struct
	{
		private readonly InterpolationDelay _delay;

		private double _fixedRoomTime;

		private bool _fixedRoomTimeInitialized;

		private int _prevModelOwner;

		internal bool skipNextInterpolation;

		protected RealtimeTransform _component { get; private set; }

		protected Timeline<TBodyFrame> _physicsBodyTimeline { get; set; }

		protected Timeline<TStateFrame> _physicsStateTimeline { get; private set; }

		private double roomTime => 0.0;

		public bool isInterpolationWarmedUp => false;

		public float interpolationDelay => 0f;

		protected RealtimeTransformRigidbodyBase(RealtimeTransform realtimeTransform)
		{
		}

		private void ResetFixedRoomTime()
		{
		}

		private void InitializeFixedRoomTime()
		{
		}

		private void IncrementFixedRoomTime()
		{
		}

		private void CorrectFixedRoomTimeDrift()
		{
		}

		private static double ReconstructFixedTimestamp(double packetRoomTime, float fixedTimeOffset)
		{
			return 0.0;
		}

		public void Reset(RealtimeTransformModel model)
		{
		}

		public void Enable(RealtimeTransformModel model)
		{
		}

		public void Update(RealtimeTransformModel model)
		{
		}

		public void FixedUpdate(RealtimeTransformModel model)
		{
		}

		public void OnLocalModelWillWrite(RealtimeTransformModel model)
		{
		}

		public void OnRemoteModelDidRead(RealtimeTransformModel model, RealtimeTransformModel.PropertyChangeSet changes)
		{
		}

		private bool HasAcquiredOwnershipSinceLastFixedUpdate(RealtimeTransformModel model)
		{
			return false;
		}

		private void ResetWithLocalModel(RealtimeTransformModel model)
		{
		}

		protected virtual void ResetWithRemoteModel(RealtimeTransformModel model)
		{
		}

		private void RemoteFixedUpdate(RealtimeTransformModel model)
		{
		}

		private void ClearTimelines()
		{
		}

		private static bool IsPhysicsBodyChanged(RealtimeTransformModel.PropertyChangeSet changes)
		{
			return false;
		}

		private static bool IsPhysicsStateChanged(RealtimeTransformModel.PropertyChangeSet changes)
		{
			return false;
		}

		protected abstract TBodyFrame ModelToBodyFrame(RealtimeTransformModel model);

		protected abstract TStateFrame ModelToStateFrame(RealtimeTransformModel model);

		protected abstract void SetPhysicsBodyValues(in TBodyFrame frame);

		protected abstract void SetPhysicsStateValues(in TStateFrame frame, bool modelIsUnownedSelf);

		private void ClearOwnershipIfSleeping(RealtimeTransformModel model)
		{
		}

		protected abstract void AddPhysicsBodyFrame(RealtimeTransformModel model, double timestamp, bool useModelVelocity, bool useModelAngularVelocity);

		protected abstract void AddPhysicsStateFrame(RealtimeTransformModel model, double timestamp);

		protected virtual void SetModelFromRigidbody(RealtimeTransformModel model)
		{
		}

		protected abstract bool IsNotKinematicAndSleeping();

		protected abstract void WakeUp();

		protected void TakeOverCollidingRigidbodyIfOwnedByWorld(Component ourRigidbody, Component otherRigidbody)
		{
		}
	}
}
