using System;
using System.Collections.Generic;

namespace Normal.Realtime
{
	public class SessionCapture
	{
		public enum Mode
		{
			Record = 0,
			Playback = 1
		}

		public class DeltaUpdate
		{
			public double timestamp;

			public int sender;

			public byte[] data;

			public bool reliable;

			public uint updateID;

			public bool incoming;

			public bool unreliable
			{
				get
				{
					// Rebuilt from native code (token 0x060006D1, RVA 0x251516C)
					return !reliable;
				}
			}

			public bool outgoing
			{
				get
				{
					// Rebuilt from native code (token 0x060006D2, RVA 0x2515128)
					return !incoming;
				}
			}
		}

		private class PlaybackStream : IDisposable
		{
			private SessionCaptureFileStream _fileStream;

			private double _sendTimestampOffset;

			public bool reading => false;

			public double startTimestamp => 0.0;

			public int clientID => 0;

			public double sendTimestampOffset
			{
				get
				{
					// Rebuilt from native code (token 0x060006D7, RVA 0x2515294)
					return _sendTimestampOffset;
				}
				set
				{
					// Rebuilt from native code (token 0x060006D8, RVA 0x251529C)
					_sendTimestampOffset = value;
				}
			}

			public PlaybackStream(string filePath)
			{
				// Rebuilt from native code (token 0x060006D9, RVA 0x2514FD0)
				_fileStream = new global::Normal.Realtime.SessionCaptureFileStream(filePath, global::Normal.Realtime.SessionCaptureFileStream.Mode.Read);
				_sendTimestampOffset = 0.0;
			}

			~PlaybackStream()
			{
			}

			public void Dispose()
			{
				// Rebuilt from native code (token 0x060006DB, RVA 0x25150BC)
				Dispose(true);
				GC.SuppressFinalize(this);
			}

			private void Dispose(bool disposing)
			{
				// Rebuilt from native code (token 0x060006DC, RVA 0x2515348)
				if (_fileStream == null) return;
				if (disposing) {
					_fileStream.Dispose();
				}
				_fileStream = null;
			}

			public byte[] ReadHeader()
			{
				return null;
			}

			public bool ReadDeltaUpdate(double playbackTime, DeltaUpdate deltaUpdate)
			{
				return false;
			}

			public void SkipToTime(double playbackTime)
			{
			}
		}

		private Mode _mode;

		private bool _recording;

		private bool _playing;

		private string _recordFilePath;

		private SessionCaptureFileStream _recordFileStream;

		private double _playbackTime;

		private Dictionary<int, Dictionary<uint, DeltaUpdate>> _clientToIncomingReliableUpdatesMap;

		private string _primaryPlaybackFilePath;

		private PlaybackStream _primaryPlaybackStream;

		private Queue<DeltaUpdate> _primaryPlaybackDeltaUpdatesToBeProcessed;

		private string[] _secondaryPlaybackFilePaths;

		private Dictionary<int, PlaybackStream> _secondaryPlaybackStreams;

		private Queue<DeltaUpdate> _playbackDeltaUpdates;

		public Mode mode => Mode.Record;

		public bool recording
		{
			get
			{
				// Rebuilt from native code (token 0x060006C3, RVA 0x2514A18)
				return _recording;
			}
		}

		public bool playing
		{
			get
			{
				// Rebuilt from native code (token 0x060006C4, RVA 0x2514A20)
				return _playing;
			}
		}

		public SessionCapture(string recordFilePath)
		{
			// Rebuilt from native code (token 0x060006C5, RVA 0x2514848)
			_recordFilePath = recordFilePath;
			_mode = global::Normal.Realtime.SessionCapture.Mode.Record;
		}

		public SessionCapture(string[] playbackFilePaths)
		{
		}

		~SessionCapture()
		{
		}

		public void StartRecording(int clientID, double startTimestamp, byte[] data)
		{
		}

		public void StopRecording()
		{
			// Rebuilt from native code (token 0x060006C9, RVA 0x2506788)
			if (_recordFileStream != null) {
				_recordFileStream.Dispose();
				_recordFileStream = null;
			}
			_recording = false;
		}

		public void WriteDeltaUpdate(double timestamp, int sender, byte[] data, int dataLength, bool reliable, uint updateID, bool incoming)
		{
		}

		public byte[] StartPlayback()
		{
			return null;
		}

		public void StopPlayback()
		{
		}

		public void PlaybackTick(double deltaTime)
		{
		}

		private static bool AdjustOutgoingUnreliableDeltaUpdateTimestamp(double playbackTime, PlaybackStream playbackStream, DeltaUpdate deltaUpdate)
		{
			return false;
		}

		private static bool AdjustPlaybackStreamSendTimestampOffsetWithOutgoingReliableDeltaUpdate(PlaybackStream playbackStream, Dictionary<uint, DeltaUpdate> incomingReliableUpdates, DeltaUpdate outgoingReliableDeltaUpdate)
		{
			return false;
		}

		public DeltaUpdate ReadDeltaUpdate()
		{
			return null;
		}
	}
}
