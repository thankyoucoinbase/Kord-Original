using UnityEngine;

namespace Normal.Realtime.Easy
{
	internal sealed class MaterialColorUpdater : MaterialPropertyUpdater<Color>
	{
		public MaterialColorUpdater(int nameID) : base(nameID)
		{
			// Rebuilt from native code (token 0x060008E0, RVA 0x252942C)

		}

		protected override Color GetValue(int nameID, Material from)
		{
			return default;
		}

		protected override void SetValue(int nameID, Material to, Color value)
		{
		}

		protected override Color GetValue(int nameID, MaterialPropertyBlock from)
		{
			return default;
		}

		protected override void SetValue(int nameID, MaterialPropertyBlock to, Color value)
		{
		}
	}
}
