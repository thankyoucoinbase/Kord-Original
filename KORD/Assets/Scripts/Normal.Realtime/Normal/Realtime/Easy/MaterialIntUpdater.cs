using UnityEngine;

namespace Normal.Realtime.Easy
{
	internal sealed class MaterialIntUpdater : MaterialPropertyUpdater<int>
	{
		public MaterialIntUpdater(int nameID) : base(nameID)
		{
			// Rebuilt from native code (token 0x060008DB, RVA 0x252936C)

		}

		protected override int GetValue(int nameID, Material from)
		{
			return 0;
		}

		protected override void SetValue(int nameID, Material to, int value)
		{
		}

		protected override int GetValue(int nameID, MaterialPropertyBlock from)
		{
			return 0;
		}

		protected override void SetValue(int nameID, MaterialPropertyBlock to, int value)
		{
		}
	}
}
