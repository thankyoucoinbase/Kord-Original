using UnityEngine;

namespace Normal.Realtime.Easy
{
	internal abstract class MaterialPropertyUpdater<TValue> : PropertyUpdater<TValue>
	{
		private int _nameID;

		public MaterialPropertyUpdater(int nameID)
		{
		}

		public override TValue GetValue(object from)
		{
			return default;
		}

		public override void SetValue(object to, TValue value)
		{
		}

		protected abstract TValue GetValue(int nameID, Material from);

		protected abstract void SetValue(int nameID, Material to, TValue value);

		protected abstract TValue GetValue(int nameID, MaterialPropertyBlock from);

		protected abstract void SetValue(int nameID, MaterialPropertyBlock to, TValue value);
	}
}
