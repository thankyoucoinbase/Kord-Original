using UnityEngine;

namespace Normal.Realtime.Easy
{
	internal sealed class MaterialFloatUpdater : MaterialPropertyUpdater<float>
	{
		public MaterialFloatUpdater(int nameID) : base(nameID)
		{
			// Rebuilt from native code (token 0x060008D6, RVA 0x25292B4)

		}

		protected override float GetValue(int nameID, Material from)
		{
			return 0f;
		}

		protected override void SetValue(int nameID, Material to, float value)
		{
		}

		protected override float GetValue(int nameID, MaterialPropertyBlock from)
		{
			return 0f;
		}

		protected override void SetValue(int nameID, MaterialPropertyBlock to, float value)
		{
		}
	}
}
