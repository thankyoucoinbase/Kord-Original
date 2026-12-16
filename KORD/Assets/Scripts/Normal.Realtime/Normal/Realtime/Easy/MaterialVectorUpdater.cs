using UnityEngine;

namespace Normal.Realtime.Easy
{
	internal sealed class MaterialVectorUpdater : MaterialPropertyUpdater<Vector4>
	{
		public MaterialVectorUpdater(int nameID) : base(nameID)
		{
			// Rebuilt from native code (token 0x060008E5, RVA 0x25294E4)

		}

		protected override Vector4 GetValue(int nameID, Material from)
		{
			return default;
		}

		protected override void SetValue(int nameID, Material to, Vector4 value)
		{
		}

		protected override Vector4 GetValue(int nameID, MaterialPropertyBlock from)
		{
			return default;
		}

		protected override void SetValue(int nameID, MaterialPropertyBlock to, Vector4 value)
		{
		}
	}
}
