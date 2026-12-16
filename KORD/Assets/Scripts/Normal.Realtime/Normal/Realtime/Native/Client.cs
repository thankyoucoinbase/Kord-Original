using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Normal.Realtime.Native
{
	public class Client : IClient, IDisposable
	{
		private static int __numberOfClients;

		private static readonly object __numberOfClientsLock;

		private IntPtr _nativeClient;

		private List<AudioOutputStream> _audioOutputStreams;

		private byte[] _persistenceMessageBuffer;

		private byte[] _rpcMessageBuffer;

		public event PersistenceMessageReceived persistenceMessageReceived;

		public event RPCMessageReceived rpcMessageReceived;

		public event AudioOutputStreamCreated audioOutputStreamCreated;

		public event AudioOutputStreamClosed audioOutputStreamClosed;

		private static bool SetUpNetworkStackIfNeeded()
		{
			return false;
		}

		private static bool TearDownNetworkStackIfNeeded()
		{
			return false;
		}

		~Client()
		{
		}

		public void Dispose()
		{
			// Rebuilt from native code (token 0x060007C6, RVA 0x251F98C)
			Dispose(true);
			GC.SuppressFinalize(this);
		}

		private void Dispose(bool disposing)
		{
		}

		private void ConfigureAutoDisconnect()
		{
		}

		public NetworkInfo GetNetworkStatistics()
		{
			return default;
		}

		public string StartConnection()
		{
			return null;
		}

		public void Connect(string serverAnswer)
		{
		}

		public void Disconnect()
		{
		}

		public void ReceiveIncomingMessages()
		{
			// Rebuilt from native code (token 0x060007CD, RVA 0x251FEBC)
			BumpAutoDisconnectTime();
			ReceiveAudioEventMessages();
			ReceivePersistenceMessages();
			ReceiveRPCMessages();
		}

		public void BumpAutoDisconnectTime()
		{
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
			return 0;
		}

		public double RoomTime()
		{
			return 0.0;
		}

		public float Ping()
		{
			return 0f;
		}

		public AudioInputStream CreateAudioInputStream(bool voice, int sampleRate, int channels)
		{
			return null;
		}

		public void ReceiveAudioEventMessages()
		{
		}

		private void ReceiveAudioOutputStreamCreated(IntPtr nativeAudioOutputStream, IntPtr nativeAudioOutputStreamIdentifier)
		{
		}

		private void ReceivedAudioOutputStreamClosed(IntPtr nativeAudioOutputStreamIdentifier)
		{
		}

		public AudioOutputStream GetAudioOutputStream(int clientID, int streamID)
		{
			return null;
		}

		public bool NormcorePrivate_SendKickClientMessage(int clientID, string message, string context, bool shouldAutoReconnect)
		{
			return false;
		}

		public bool SendPersistenceMessage(byte[] data, int dataLength, bool reliable)
		{
			return false;
		}

		private void ReceivePersistenceMessages()
		{
		}

		public bool SendRPCMessage(byte[] data, int dataLength, bool reliable)
		{
			return false;
		}

		private void ReceiveRPCMessages()
		{
		}

		public bool SetProfilingEnabled(bool enabled)
		{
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
