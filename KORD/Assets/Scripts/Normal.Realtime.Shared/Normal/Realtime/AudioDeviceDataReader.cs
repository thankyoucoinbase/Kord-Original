namespace Normal.Realtime
{
	public class AudioDeviceDataReader
	{
		private int _previousLocalWriteHeadPosition;

		private int _writeHeadLoopCount;

		private int _readHeadPosition;

		public MicrophoneDevice microphone { get; private set; }

		public AudioDeviceDataReader(MicrophoneDevice microphone)
		{
		}

		public bool GetData(float[] buffer)
		{
			return false;
		}

		public bool GetMostRecentData(float[] buffer)
		{
			return false;
		}
	}
}
