namespace UnityEngine.XR.OpenXR.NativeTypes
{
	internal struct XrVector2f
	{
		private float x;

		private float y;

		public XrVector2f(float x, float y)
		{
			this.x = 0f;
			this.y = 0f;
		}

		public XrVector2f(Vector2 value)
		{
			x = 0f;
			y = 0f;
		}
	}
}
