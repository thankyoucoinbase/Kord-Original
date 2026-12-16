using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Normal.Realtime.Native
{
	public class OfflineClient : IClient, IDisposable
	{
		private OfflineClock _clock;

		private bool _connected;

		private int _audioInputStreamID;

		private readonly Queue<ClientStateEvent> _stateEvents;

		public event PersistenceMessageReceived persistenceMessageReceived;

		public event RPCMessageReceived rpcMessageReceived;

		public event AudioOutputStreamCreated audioOutputStreamCreated;

		public event AudioOutputStreamClosed audioOutputStreamClosed;

		public void Dispose()
		{
			// Rebuilt from native code (token 0x06000818, RVA 0x2522A4C)

		}

		public NetworkInfo GetNetworkStatistics()
		{
			return default;
		}

		public string StartConnection()
		{
			// Rebuilt from native code (token 0x0600081A, RVA 0x2522A60)
			throw new Exception("Bypass the matcher flow for offline mode. Call IClient.Connect() directly.");
		}

		public void Connect(string serverAnswer)
		{
		}

		public void Disconnect()
		{
		}

		public void ReceiveIncomingMessages()
		{
			// Rebuilt from native code (token 0x0600081D, RVA 0x2522D34)

		}

		public void BumpAutoDisconnectTime()
		{
			// Rebuilt from native code (token 0x0600081E, RVA 0x2522D38)

		}

		public ClientType Type()
		{
			return ClientType.NetworkClient;
		}

		public bool GetStateEvent(out ClientStateEvent clientStateEvent)
		{
			clientStateEvent = default;
			return false;
		}

		public int ClientID()
		{
			// Rebuilt from native code (token 0x06000821, RVA 0x2522DF8)
			return (_connected ? 1 : 0) - 1;
		}

		public double RoomTime()
		{
			// Rebuilt from native code (token 0x06000822, RVA 0x2522E04)
			double num;
			if (_clock._systemStartTime == 0) {
				num = 0;
			} else {
				num = _clock._systemStartTime + (UnityEngine.Time.realtimeSinceStartupAsDouble - _clock._unityStartTime);
			}
			return num;
		}

		public float Ping()
		{
			// Rebuilt from native code (token 0x06000823, RVA 0x2522E74)
			return 0;
		}

		public AudioInputStream CreateAudioInputStream(bool voice, int sampleRate, int channels)
		{
			return null;
		}

		public void ReceiveAudioEventMessages()
		{
			// Rebuilt from native code (token 0x06000825, RVA 0x2522FA8)

		}

		public AudioOutputStream GetAudioOutputStream(int clientID, int streamID)
		{
			// Rebuilt from native code (token 0x06000826, RVA 0x2522FAC)
			return null;
		}

		public bool NormcorePrivate_SendKickClientMessage(int clientID, string message, string context, bool shouldAutoReconnect)
		{
			// Rebuilt from native code (token 0x06000827, RVA 0x2522FB4)
			return true;
		}

		public bool SendPersistenceMessage(byte[] data, int dataLength, bool reliable)
		{
			// Rebuilt from native code (token 0x06000828, RVA 0x2522FBC)
			throw new Exception("Serialization is skipped in offline mode, and no persistence messages are expected.");
		}

		public bool SendRPCMessage(byte[] data, int dataLength, bool reliable)
		{
			// Rebuilt from native code (token 0x06000829, RVA 0x2523008)
			return true;
		}

		public bool SetProfilingEnabled(bool enabled)
		{
			// Rebuilt from native code (token 0x0600082A, RVA 0x2523010)
			return false;
		}

		public bool TryGetProfilingSample(out ProfilingSample profilingSample)
		{
			profilingSample = default;
			return false;
		}

		public ConnectionStatistics? GetConnectionStatistics(ChannelFlags channels)
		{
			return null;
		}
	}
}
