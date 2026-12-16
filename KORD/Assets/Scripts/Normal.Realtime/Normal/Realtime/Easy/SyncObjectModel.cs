using System.Collections.Generic;
using Normal.Realtime.Serialization;

namespace Normal.Realtime.Easy
{
	internal class SyncObjectModel : RealtimeModel
	{
		private object _target;

		private readonly InterpolationDelay _delay;

		private Dictionary<IProperty, IPropertyUpdater> _propertyUpdaters;

		private Dictionary<IProperty, IPropertyInterpolator> _propertyInterpolators;

		private Dictionary<uint, IProperty> _reliableProperties;

		private Dictionary<uint, IProperty> _unreliableProperties;

		public bool hasInterpolatedProperties => false;

		public void SetTarget(object target)
		{
			// Rebuilt from native code (token 0x060008B2, RVA 0x25276E4)
			_target = target;
		}

		public void AddProperty(SyncID id, IProperty property, IPropertyUpdater updater, IPropertyInterpolator interpolator)
		{
		}

		private void OnDidRevert(IProperty property)
		{
		}

		public void GetValuesFromSources()
		{
			// Rebuilt from native code (token 0x060008B5, RVA 0x2527AC8)
			if (_target == null) return;
			if (_target.Equals(null)) return;
			bool flag2 = false;
			GetValuesFromSources(_reliableProperties, out flag2);
			bool flag = false;
			GetValuesFromSources(_unreliableProperties, out flag);
			if (!(!flag2)) {
				InvalidateReliableLength();
			}
			if (!flag) return;
			InvalidateUnreliableLength();
		}

		public void SetValuesToTargets()
		{
			// Rebuilt from native code (token 0x060008B6, RVA 0x2527DAC)
			if (_target == null) return;
			if (!_target.Equals(null)) {
				SetValuesToTargets(_reliableProperties);
				SetValuesToTargets(_unreliableProperties);
			}
		}

		public void SetValuesInterpolated()
		{
		}

		protected override void OnWillWriteWrapper()
		{
			// Rebuilt from native code (token 0x060008B8, RVA 0x252833C)
			if (!this.isOwnedRemotelyInHierarchy) {
				GetValuesFromSources(); return;
			}
			SetValuesToTargets();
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

		private bool ReadProperty(ReadStream stream, StreamContext context, Dictionary<uint, IProperty> properties, uint propertyID)
		{
			return false;
		}

		private void GetValuesFromSources(Dictionary<uint, IProperty> properties, out bool changed)
		{
			changed = default;
		}

		private void SetValuesToTargets(Dictionary<uint, IProperty> properties)
		{
		}

		private void AdjustDelay(double timestamp)
		{
		}

		private bool IsTargetValid()
		{
			// Rebuilt from native code (token 0x060008C1, RVA 0x2527A94)
			bool flag;
			if (_target == null) {
				flag = false;
			} else {
				flag = !_target.Equals(null);
			}
			return flag;
		}

		public SyncObjectModel() : base(null, null)
		{
			// Rebuilt from native code (token 0x060008B1, RVA 0x2527534)
			UseModelEvent(global::Normal.Realtime.RealtimeModelEvent.OnWillWrite);
		}
	}
}
