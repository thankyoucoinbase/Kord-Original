using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Normal.Realtime
{
	[DisallowMultipleComponent]
	[AddComponentMenu("Normcore/Realtime Transform")]
	public sealed class RealtimeTransform : RealtimeComponent<RealtimeTransformModel>, IRealtimeTransformCallbacks
	{
		[CompilerGenerated]
		private sealed class _003CFixedUpdateEnumerator_003Ed__58 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public RealtimeTransform _003C_003E4__this;

			private WaitForFixedUpdate _003Cwait_003E5__2;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CFixedUpdateEnumerator_003Ed__58(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		[SerializeField]
		private bool _interpolate;

		[SerializeField]
		private bool _syncPosition;

		[SerializeField]
		private bool _syncRotation;

		[SerializeField]
		private bool _syncScale;

		[SerializeField]
		private bool _syncVelocity;

		[SerializeField]
		private bool _maintainOwnershipWhileSleeping;

		[SerializeField]
		private bool _autoRequestOwnership;

		private IRealtimeTransformStrategy _strategy;

		private Rigidbody _rigidbody;

		private Rigidbody2D _rigidbody2D;

		private Coroutine _fixedUpdateCoroutine;

		private bool _isActiveAndEnabledCached;

		public bool syncTransform
		{
			get
			{
				// Rebuilt from native code (token 0x060001DC, RVA 0x24D99B0)
				if (!this.syncPosition || !this.syncRotation) {
					return false;
				}
				return this.syncScale;
			}
			set
			{
				// Rebuilt from native code (token 0x060001DD, RVA 0x24D9AD4)
				SyncTransform(value);
			}
		}

		[Obsolete("This property is deprecated. Use syncPosition instead.")]
		public bool isSyncingPosition
		{
			get
			{
				// Rebuilt from native code (token 0x060001DE, RVA 0x24D9B14)
				return this.syncPosition;
			}
		}

		public bool syncPosition
		{
			get
			{
				// Rebuilt from native code (token 0x060001DF, RVA 0x24D99E4)
				if (model == null) {
					return _syncPosition;
				}
				return model.syncPosition;
			}
			set
			{
				// Rebuilt from native code (token 0x060001E0, RVA 0x24D9B60)
				SyncPosition(value);
			}
		}

		[Obsolete("This property is deprecated. Use syncRotation instead.")]
		public bool isSyncingRotation
		{
			get
			{
				// Rebuilt from native code (token 0x060001E1, RVA 0x24D9BBC)
				return this.syncRotation;
			}
		}

		public bool syncRotation
		{
			get
			{
				// Rebuilt from native code (token 0x060001E2, RVA 0x24D9A34)
				if (model == null) {
					return _syncRotation;
				}
				return model.syncRotation;
			}
			set
			{
				// Rebuilt from native code (token 0x060001E3, RVA 0x24D9C08)
				SyncRotation(value);
			}
		}

		[Obsolete("This property is deprecated. Use syncScale instead.")]
		public bool isSyncingScale
		{
			get
			{
				// Rebuilt from native code (token 0x060001E4, RVA 0x24D9C64)
				return this.syncScale;
			}
		}

		public bool syncScale
		{
			get
			{
				// Rebuilt from native code (token 0x060001E5, RVA 0x24D9A84)
				if (model == null) {
					return _syncScale;
				}
				return model.syncScale;
			}
			set
			{
				// Rebuilt from native code (token 0x060001E6, RVA 0x24D9CB0)
				SyncScale(value);
			}
		}

		[Obsolete("This property is deprecated. Use syncVelocity instead.")]
		public bool isSyncingVelocity
		{
			get
			{
				// Rebuilt from native code (token 0x060001E7, RVA 0x24D9D0C)
				bool flag;
				if (!this.syncPosition) {
					flag = false;
				} else {
					flag = _syncVelocity;
				}
				return flag;
			}
		}

		public bool syncVelocity
		{
			get
			{
				// Rebuilt from native code (token 0x060001E8, RVA 0x24D9D38)
				bool flag;
				if (!this.syncPosition) {
					flag = false;
				} else {
					flag = _syncVelocity;
				}
				return flag;
			}
		}

		[Obsolete("This property is deprecated. Use syncAngularVelocity instead.")]
		public bool isSyncingAngularVelocity
		{
			get
			{
				// Rebuilt from native code (token 0x060001E9, RVA 0x24D9D64)
				bool flag;
				if (!this.syncRotation) {
					flag = false;
				} else {
					flag = _syncVelocity;
				}
				return flag;
			}
		}

		public bool syncAngularVelocity
		{
			get
			{
				// Rebuilt from native code (token 0x060001EA, RVA 0x24D9D90)
				bool flag;
				if (!this.syncRotation) {
					flag = false;
				} else {
					flag = _syncVelocity;
				}
				return flag;
			}
		}

		public bool maintainOwnershipWhileSleeping
		{
			get
			{
				// Rebuilt from native code (token 0x060001EB, RVA 0x24D9DBC)
				return _maintainOwnershipWhileSleeping;
			}
			set
			{
				// Rebuilt from native code (token 0x060001EC, RVA 0x24D9DC4)
				_maintainOwnershipWhileSleeping = value;
			}
		}

		public bool isPhysicsOwnershipAvailable
		{
			get
			{
				// Rebuilt from native code (token 0x060001ED, RVA 0x24D9DD0)
				bool flag;
				if (!this.isUnownedSelf) {
					flag = false;
				} else if (model == null) {
					flag = true;
				} else {
					flag = (model.physicsState & (RealtimeTransformModel.PhysicsState)4) == 0;
				}
				return flag;
			}
		}

		public bool isInterpolationWarmedUp
		{
			get
			{
				// Rebuilt from native code (token 0x060001EE, RVA 0x24D9E64)
				bool flag;
				if (!this.isOwnedLocallySelf) {
					if (_strategy == null) {
						flag = false;
						return flag;
					}
					return _strategy.isInterpolationWarmedUp;
				}
				flag = true;
				return flag;
			}
		}

		public float interpolationDelay
		{
			get
			{
				// Rebuilt from native code (token 0x060001EF, RVA 0x24D9F3C)
				if (this.isOwnedLocallySelf || _strategy == null) {
					return 0;
				}
				return _strategy.interpolationDelay;
			}
		}

		internal bool isActiveAndEnabledCached
		{
			get
			{
				// Rebuilt from native code (token 0x060001F0, RVA 0x24DA010)
				return _isActiveAndEnabledCached;
			}
		}

		private void SyncTransform(bool value)
		{
			// Rebuilt from native code (token 0x060001F1, RVA 0x24D9ADC)
			SyncPosition(value);
			SyncRotation(value);
			SyncScale(value);
		}

		private void SyncPosition(bool value)
		{
			// Rebuilt from native code (token 0x060001F2, RVA 0x24D9B68)
			if (model != null) {
				model.syncPosition = value;
			}
			_syncPosition = value;
		}

		private void SyncRotation(bool value)
		{
			// Rebuilt from native code (token 0x060001F3, RVA 0x24D9C10)
			if (model != null) {
				model.syncRotation = value;
			}
			_syncRotation = value;
		}

		private void SyncScale(bool value)
		{
			// Rebuilt from native code (token 0x060001F4, RVA 0x24D9CB8)
			if (model != null) {
				model.syncScale = value;
			}
			_syncScale = value;
		}

		private void Awake()
		{
			// Rebuilt from native code (token 0x060001F5, RVA 0x24DA1C8)
			_rigidbody = GetComponent<Rigidbody>();
			_rigidbody2D = GetComponent<Rigidbody2D>();
		}

		private void Reset()
		{
			// Rebuilt from native code (token 0x060001F6, RVA 0x24DA258)
			_autoRequestOwnership = true;
		}

		private void OnEnable()
		{
			// Rebuilt from native code (token 0x060001F7, RVA 0x24DA264)
			global::Normal.Realtime.PlayerLoop.RegisterRealtimeTransform(this);
			if ((bool)_rigidbody || (bool)_rigidbody2D) {
				_fixedUpdateCoroutine = StartCoroutine(FixedUpdateEnumerator());
			}
			if (!(_strategy == null || model == null)) {
				_strategy.Enable(model);
			}
			_isActiveAndEnabledCached = true;
		}

		private void OnDisable()
		{
			// Rebuilt from native code (token 0x060001F8, RVA 0x24DA448)
			global::Normal.Realtime.PlayerLoop.UnregisterRealtimeTransform(this);
			if (_fixedUpdateCoroutine != null) {
				StopCoroutine(_fixedUpdateCoroutine);
			}
			_isActiveAndEnabledCached = false;
		}

		internal void RealtimeTransformUpdate()
		{
			// Rebuilt from native code (token 0x060001F9, RVA 0x24DA4BC)
			if (_strategy == null) return;
			if (model == null) return;
			_strategy.Update(model);
		}

		[IteratorStateMachine(typeof(_003CFixedUpdateEnumerator_003Ed__58))]
		private IEnumerator FixedUpdateEnumerator()
		{
			return null;
		}

		private void OnCollisionEnter(Collision collision)
		{
		}

		private void OnCollisionStay(Collision collision)
		{
		}

		private void OnCollisionExit(Collision collision)
		{
		}

		private void OnCollisionEnter2D(Collision2D collision)
		{
		}

		private void OnCollisionStay2D(Collision2D collision)
		{
		}

		private void OnCollisionExit2D(Collision2D collision)
		{
		}

		private void OnDestroy()
		{
			// Rebuilt from native code (token 0x06000201, RVA 0x24DA890)
			UnsubscribeStrategyEvents(model);
		}

		protected override void OnRealtimeModelReplaced(RealtimeTransformModel previousModel, RealtimeTransformModel currentModel)
		{
		}

		private void OnDidConnectToRoom(Realtime realtime)
		{
			// Rebuilt from native code (token 0x06000203, RVA 0x24DADF8)
			AutoRequestOwnershipIfNeeded();
		}

		private void AutoRequestOwnershipIfNeeded()
		{
		}

		private void SubscribeStrategyEvents(RealtimeTransformModel model)
		{
			// Rebuilt from native code (token 0x06000205, RVA 0x24DADDC)
			if (model == null) return;
			model.callbacks = this;
		}

		private void UnsubscribeStrategyEvents(RealtimeTransformModel model)
		{
		}

		void IRealtimeTransformCallbacks.OnTransformWillWrite(RealtimeTransformModel model)
		{
		}

		void IRealtimeTransformCallbacks.OnTransformDidReadProperties(RealtimeTransformModel model, RealtimeTransformModel.PropertyChangeSet changes)
		{
		}

		private IRealtimeTransformStrategy GetOrCreateStrategy()
		{
			return null;
		}

		internal void SetTransformValues(Vector3 position, Quaternion rotation, Vector3 scale)
		{
		}

		internal void SetTransformFromModel()
		{
		}

		internal void SetModelValues(Vector3 position, Quaternion rotation, Vector3 scale)
		{
		}

		internal void SetModelFromTransform()
		{
		}

		public void SnapTo(Vector3 localPosition)
		{
		}

		public void SnapTo(Vector3 localPosition, Quaternion localRotation)
		{
		}

		public void SnapTo(Vector3 localPosition, Quaternion localRotation, Vector3 localScale)
		{
		}

		private void SkipStrategyInterpolation()
		{
		}

		private void RemoveRigidbodyVelocity()
		{
		}

		private void ApplyTransformPositionToRigidbody()
		{
		}

		private void ApplyTransformRotationToRigidbody()
		{
		}

		public RealtimeTransform()
		{
			// Rebuilt from native code (token 0x06000215, RVA 0x24DBEC4)
			_syncVelocity = 0x1010101 != 0;
			_interpolate = true; _syncPosition = true; _syncRotation = true; _syncScale = true;
		}
	}
}
