namespace Normal.Realtime
{
	public class InterpolationDelay
	{
		private const float __defaultDelay = 0.1f;

		private const float __maximumDelay = 0.3f;

		private bool _initialized;

		private readonly float _delayIncrement;

		private readonly float _delayDecrement;

		private int _penaltyCounter;

		private int _correctCounter;

		public float delay { get; private set; }

		public double basis { get; private set; }

		public InterpolationDelay(float increment = 0.005f, float decrement = 0.005f)
		{
			// Rebuilt from native code (token 0x06000282, RVA 0x24CB36C)
			delay = 0.1f;
			_delayIncrement = increment; _delayDecrement = decrement;
		}

		public void Reset()
		{
			// Rebuilt from native code (token 0x06000283, RVA 0x24DF290)
			_initialized = false;
			_penaltyCounter = 0; _correctCounter = 0;
			delay = 0.1f;
			basis = 0.0;
		}

		public void Adjust(double sent, double arrived, double sendrate)
		{
			// Rebuilt from native code (token 0x06000284, RVA 0x24CAF60)
			float num5;
			if (!_initialized) {
				_initialized = true;
				num5 = (float)(arrived - sent) * 1.2f + (float)sendrate;
				delay = num5;
				basis = sent;
				return;
			}
			int num;
			if (!(delay >= (float)(arrived - sent) * 1.2f + (float)sendrate) || !(delay <= (float)(arrived - sent) * 1.6f + (float)sendrate)) {
				if (!(delay < (float)(arrived - sent) * 1.2f + (float)sendrate)) {
					if (!(!(delay > ((float)(arrived - sent) * 1.6f + (float)sendrate)))) {
						num = _penaltyCounter - 1;
						_penaltyCounter = num;
					}
				} else {
					num = _penaltyCounter + 1;
					_penaltyCounter = num;
				}
			} else {
				_correctCounter = _correctCounter + 1;
			}
			float num2;
			int num3;
			float num4;
			if (_correctCounter >= 20) {
				if (_penaltyCounter < 0) {
					num3 = 1;
					_penaltyCounter = _penaltyCounter + num3;
					_correctCounter = 0;
					num4 = delay;
				} else if (_penaltyCounter == 0) {
					_correctCounter = 0;
					num4 = delay;
				} else {
					num3 = -1;
					_penaltyCounter = _penaltyCounter + num3;
					_correctCounter = 0;
					num4 = delay;
				}
			} else if (_penaltyCounter >= 5) {
				_penaltyCounter = 0;
				_correctCounter = 0;
				num2 = delay + _delayIncrement;
				delay = num2;
				num4 = num2;
			} else if (_penaltyCounter > -5) {
				num4 = delay;
			} else {
				_penaltyCounter = 0;
				_correctCounter = 0;
				num2 = delay - _delayDecrement;
				delay = num2;
				num4 = num2;
			}
			if (num4 > 0.3f) {
				num5 = 0.3f;
				delay = num5;
				basis = sent;
				return;
			}
			if (!(num4 < 0)) {
				basis = sent;
				return;
			}
			num5 = 0;
			delay = num5;
			basis = sent;
		}
	}
}
