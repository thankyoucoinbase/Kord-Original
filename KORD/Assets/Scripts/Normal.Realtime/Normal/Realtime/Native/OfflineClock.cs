namespace Normal.Realtime.Native
{
	internal struct OfflineClock
	{
		internal double _systemStartTime;

		internal double _unityStartTime;

		public void Initialize()
		{
			// Rebuilt from native code (token 0x0600082D, RVA 0x2522BC0)
			_systemStartTime = System.DateTime.UtcNow.Subtract(System.DateTime.UnixEpoch).TotalSeconds;
			_unityStartTime = UnityEngine.Time.realtimeSinceStartupAsDouble;
		}

		public double UnixEpochSeconds()
		{
			// Rebuilt from native code (token 0x0600082E, RVA 0x2522E3C)
			double num;
			if (_systemStartTime == 0) {
				num = 0;
			} else {
				num = _systemStartTime + (UnityEngine.Time.realtimeSinceStartupAsDouble - _unityStartTime);
			}
			return num;
		}
	}
}
