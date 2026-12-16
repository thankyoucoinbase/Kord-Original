using System;

namespace Normal.Realtime.Native
{
	public class AudioInputStream : IDisposable
	{
		internal struct OfflineModeData
		{
			public int clientID;

			public int streamID;
		}

		private IntPtr _nativeAudioInputStream;

		private OfflineModeData? _offlineMode;

		public AudioInputStream(IntPtr nativeAudioInputStream)
		{
		}

		internal AudioInputStream(OfflineModeData offlineModeData)
		{
		}

		~AudioInputStream()
		{
		}

		public void Dispose()
		{
			// Rebuilt from native code (token 0x060007A0, RVA 0x251D17C)
			Dispose(false);
			GC.SuppressFinalize(this);
		}

		private void Dispose(bool disposing)
		{
		}

		public int ClientID()
		{
			return 0;
		}

		public int StreamID()
		{
			return 0;
		}

		public void Close()
		{
		}

		public bool SendRawAudioData(float[] audioData)
		{
			return false;
		}

		public void SendQueuedMessages()
		{
		}
	}
}
