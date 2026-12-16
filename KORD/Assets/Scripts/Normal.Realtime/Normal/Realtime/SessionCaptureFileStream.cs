using System.IO;
using System.IO.Compression;

namespace Normal.Realtime
{
	public class SessionCaptureFileStream
	{
		public enum Mode
		{
			Write = 0,
			Read = 1
		}

		private string _filePath;

		private Mode _mode;

		private FileStream _fileStream;

		private GZipStream _gzipStream;

		private bool _writing;

		private bool _reading;

		private double _startTimestamp;

		private int _clientID;

		private uint _nextUpdateDeltaTimestamp;

		public string filePath
		{
			get
			{
				// Rebuilt from native code (token 0x060006E3, RVA 0x25157B0)
				return _filePath;
			}
		}

		public Mode mode => Mode.Write;

		public bool writing
		{
			get
			{
				// Rebuilt from native code (token 0x060006E5, RVA 0x25157C0)
				return _writing;
			}
		}

		public bool reading
		{
			get
			{
				// Rebuilt from native code (token 0x060006E6, RVA 0x25157C8)
				return _reading;
			}
		}

		public double startTimestamp
		{
			get
			{
				// Rebuilt from native code (token 0x060006E7, RVA 0x25157D0)
				return _startTimestamp;
			}
		}

		public int clientID
		{
			get
			{
				// Rebuilt from native code (token 0x060006E8, RVA 0x25157D8)
				return _clientID;
			}
		}

		public SessionCaptureFileStream(string filePath, Mode mode)
		{
		}

		~SessionCaptureFileStream()
		{
		}

		public void Dispose()
		{
			// Rebuilt from native code (token 0x060006EB, RVA 0x2514D08)
			Dispose(true);
			System.GC.SuppressFinalize(this);
		}

		private void Dispose(bool disposing)
		{
			// Rebuilt from native code (token 0x060006EC, RVA 0x2515878)
			Flush();
			if (_gzipStream != null) {
				if (disposing) {
					_gzipStream.Dispose();
				}
				_gzipStream = null;
			}
			if (_fileStream == null) return;
			if (disposing) {
				_fileStream.Dispose();
			}
			_fileStream = null;
		}

		public void WriteHeader(int clientID, double startTimestamp, byte[] data)
		{
		}

		public void Flush()
		{
			// Rebuilt from native code (token 0x060006EE, RVA 0x25158EC)
			if (_gzipStream != null) {
				_gzipStream.Flush();
			}
			if (_fileStream == null) return;
			_fileStream.Flush();
		}

		public void WriteDeltaUpdate(double timestamp, int sender, byte[] data, int dataLength, bool reliable, uint updateID, bool incoming)
		{
		}

		public byte[] ReadHeader()
		{
			return null;
		}

		public bool PeekNextUpdateDeltaTimestamp(out double deltaTimestamp)
		{
			deltaTimestamp = default;
			return false;
		}

		public bool ReadDeltaUpdate(double playbackTime, ref double timestamp, ref int sender, ref byte[] data, ref bool reliable, ref uint updateID, ref bool incoming)
		{
			return false;
		}

		public void SkipToTime(double playbackTime)
		{
			// Rebuilt from native code (token 0x060006F3, RVA 0x25156BC)
			if (!_reading) return;
			var local = 0.0;
			int num = 0;
			byte[] array = default;
			bool flag2 = false;
			uint num2 = 0;
			bool flag = false;
			while (ReadDeltaUpdate(playbackTime, ref local, ref num, ref array, ref flag2, ref num2, ref flag)) {
			}
		}

		private void ReadNextUpdateDeltaTimestamp()
		{
			// Rebuilt from native code (token 0x060006F4, RVA 0x2515D30)
			if (global::Normal.Realtime.SessionCaptureFileStream.ReadVarint32FromStream(_gzipStream, out _nextUpdateDeltaTimestamp)) return;
			UnityEngine.Debug.Log("SessionCaptureFileStream: Reached end of session. Reading stopped.");
			_reading = false;
		}

		private void PrematurelyReachedEndOfStream()
		{
			// Rebuilt from native code (token 0x060006F5, RVA 0x2515C2C)
			UnityEngine.Debug.LogError("SessionCaptureFileStream: Prematurely reached end of stream. This usually means the session file was terminated improperly or is corrupt. Reading stopped.");
			_reading = false;
		}

		private static void WriteVarint32ToStream(Stream stream, uint value)
		{
		}

		private static bool ReadVarint32FromStream(Stream stream, out uint value)
		{
			value = default;
			return false;
		}

		private static void WriteDoubleToStream(Stream stream, double value)
		{
		}

		private static double ReadDoubleFromStream(Stream stream)
		{
			return 0.0;
		}

		private static uint CombineSenderReliableAndIncoming(int sender, bool reliable, bool incoming)
		{
			// Rebuilt from native code (token 0x060006FA, RVA 0x2515ADC)
			return (uint)(((((reliable ? 2 : 0) & 0xFFFFFFFE) | (incoming ? 1 : 0)) & 3) | (global::Normal.Realtime.Serialization.WriteStream.ConvertNegativeOneIntToUInt(sender) << 2));
		}

		private static void SplitSenderReliableAndIncoming(uint value, out int sender, out bool reliable, out bool incoming)
		{
			// Rebuilt from native code (token 0x060006FB, RVA 0x2515DE8)
			sender = global::Normal.Realtime.Serialization.ReadStream.ConvertUIntToNegativeOneInt(value >> 2);
			reliable = ((value >> 1) & 1) != 0;
			incoming = (value & 1) != 0;
		}
	}
}
