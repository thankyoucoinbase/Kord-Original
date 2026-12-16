namespace UnityEngine.XR.OpenXR.NativeTypes
{
	internal struct XrQuaternionf
	{
		private float x;

		private float y;

		private float z;

		private float w;

		public XrQuaternionf(float x, float y, float z, float w)
		{
			this.x = 0f;
			this.y = 0f;
			this.z = 0f;
			this.w = 0f;
		}

		public XrQuaternionf(Quaternion quaternion)
		{
			x = 0f;
			y = 0f;
			z = 0f;
			w = 0f;
		}
	}
}
