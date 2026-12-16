namespace UnityEngine.XR.OpenXR.NativeTypes
{
	internal struct XrVector3f
	{
		private float x;

		private float y;

		private float z;

		public XrVector3f(float x, float y, float z)
		{
			this.x = 0f;
			this.y = 0f;
			this.z = 0f;
		}

		public XrVector3f(Vector3 value)
		{
			x = 0f;
			y = 0f;
			z = 0f;
		}
	}
}
