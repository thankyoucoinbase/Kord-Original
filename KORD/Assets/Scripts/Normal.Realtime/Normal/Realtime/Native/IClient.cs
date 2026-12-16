using System;

namespace Normal.Realtime.Native
{
	public interface IClient : IDisposable
	{
		event PersistenceMessageReceived persistenceMessageReceived;

		event RPCMessageReceived rpcMessageReceived;

		event AudioOutputStreamCreated audioOutputStreamCreated;

		event AudioOutputStreamClosed audioOutputStreamClosed;

		[Obsolete("This method is deprecated. Use Ping() instead.")]
		NetworkInfo GetNetworkStatistics();

		string StartConnection();

		void Connect(string serverAnswer);

		void Disconnect();

		void ReceiveIncomingMessages();

		void BumpAutoDisconnectTime();

		ClientType Type();

		bool GetStateEvent(out ClientStateEvent clientStateEvent);

		int ClientID();

		double RoomTime();

		float Ping();

		AudioInputStream CreateAudioInputStream(bool voice, int sampleRate, int channels);

		void ReceiveAudioEventMessages();

		AudioOutputStream GetAudioOutputStream(int clientID, int streamID);

		bool NormcorePrivate_SendKickClientMessage(int clientID, string message, string context, bool shouldAutoReconnect);

		bool SendPersistenceMessage(byte[] data, int dataLength, bool reliable);

		bool SendRPCMessage(byte[] data, int dataLength, bool reliable);

		bool SetProfilingEnabled(bool enabled);

		bool TryGetProfilingSample(out ProfilingSample profilingSample);

		ConnectionStatistics? GetConnectionStatistics(ChannelFlags channels);
	}
}
