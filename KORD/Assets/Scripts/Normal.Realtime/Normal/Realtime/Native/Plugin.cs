using System;
using System.Runtime.InteropServices;
using AOT;

namespace Normal.Realtime.Native
{
	public static class Plugin
	{
		public enum LogLevel
		{
			LogLevelInfo = 0,
			LogLevelWarning = 1,
			LogLevelError = 2
		}

		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		private delegate int LogDelegate(LogLevel logLevel, string message);

		private const string __realtimeDLLName = "RealtimeClient";

		public static LogLevel logLevel;

		static Plugin()
		{
		}

		public static bool VerifyPluginVersion()
		{
			return false;
		}

		[PreserveSig]
		public static extern bool CheckPluginVersion(int major, int minor, int patch);

		private static void SetUpLogging()
		{
		}

		[PreserveSig]
		public static extern void SetLogFunction(IntPtr logFunction);

		[MonoPInvokeCallback(typeof(LogDelegate))]
		private static int Log(LogLevel level, string message)
		{
			return 0;
		}

		[PreserveSig]
		public static extern IntPtr MatcherCreate(string matcherURL);

		[PreserveSig]
		public static extern void MatcherDelete(IntPtr matcher);

		[PreserveSig]
		public static extern void MatcherConnect(IntPtr matcher);

		[PreserveSig]
		public static extern void MatcherDisconnect(IntPtr matcher);

		[PreserveSig]
		public static extern void MatcherTick(IntPtr matcher);

		[PreserveSig]
		public static extern string MatcherSendRequest(IntPtr matcher, string requestType, string requestDataJSONString, float timeout);

		[PreserveSig]
		public static extern int MatcherGetRequestState(IntPtr matcher, string requestGUID);

		[PreserveSig]
		public static extern bool MatcherTryGetRequestError(IntPtr matcher, string requestGUID, out RequestErrorBridged error);

		[PreserveSig]
		public static extern bool MatcherTryGetRequestResponse(IntPtr matcher, string requestGUID, out RequestResponseBridged response);

		[PreserveSig]
		public static extern string MatcherGetRequestFailMessage(IntPtr matcher, string requestGUID);

		[PreserveSig]
		public static extern void MatcherClearRequest(IntPtr matcher, string requestGUID);

		[PreserveSig]
		public static extern bool ClientSetUpNetworkStack();

		[PreserveSig]
		public static extern bool ClientTearDownNetworkStack();

		[PreserveSig]
		public static extern IntPtr ClientCreate();

		[PreserveSig]
		public static extern void ClientDelete(IntPtr client);

		[PreserveSig]
		public static extern string ClientStartConnection(IntPtr client);

		[PreserveSig]
		public static extern void ClientConnect(IntPtr client, string serverAnswer);

		[PreserveSig]
		public static extern void ClientDisconnect(IntPtr client);

		[PreserveSig]
		public static extern void ClientSetAutoDisconnectEnabled(IntPtr client, bool enabled);

		[PreserveSig]
		public static extern void ClientBumpAutoDisconnectTime(IntPtr client);

		[PreserveSig]
		public static extern bool ClientGetStateEvent(IntPtr client, out ClientStateEventBridged clientStateEvent);

		[PreserveSig]
		public static extern int ClientGetClientID(IntPtr client);

		[PreserveSig]
		public static extern double ClientGetRoomTime(IntPtr client);

		[PreserveSig]
		public static extern float ClientGetPing(IntPtr client);

		[PreserveSig]
		public static extern bool ClientNormcorePrivate_SendKickClientMessage(IntPtr client, int clientID, string message, string context, bool shouldAutoReconnect);

		[PreserveSig]
		public static extern bool ClientSendPersistenceMessage(IntPtr client, byte[] data, int dataLength, bool reliable);

		[PreserveSig]
		public static extern bool ClientReceiveIncomingPersistenceMessage(IntPtr client, out PersistenceMessageEvent persistenceMessageEvent);

		[PreserveSig]
		public static extern bool ClientReceiveIncomingPersistenceMessageData(IntPtr client, byte[] data, int dataLength);

		[PreserveSig]
		public static extern bool ClientSendRPCMessage(IntPtr client, byte[] data, int dataLength, bool reliable);

		[PreserveSig]
		public static extern bool ClientReceiveIncomingRPCMessage(IntPtr client, out RPCMessageEvent persistenceMessageEvent);

		[PreserveSig]
		public static extern bool ClientReceiveIncomingRPCMessageData(IntPtr client, byte[] data, int dataLength);

		[PreserveSig]
		public static extern IntPtr ClientCreateAudioInputStream(IntPtr client, bool voice, int sampleRate, int channels);

		[PreserveSig]
		public static extern void ClientDeleteAudioInputStream(IntPtr audioInputStream);

		[PreserveSig]
		public static extern void ClientDeleteAudioOutputStream(IntPtr audioOutputStream);

		[PreserveSig]
		public static extern bool ClientReceiveIncomingAudioStreamEvent(IntPtr client, out AudioStreamEvent audioStreamEvent);

		[PreserveSig]
		public static extern bool ClientSetProfilingEnabled(IntPtr client, bool enabled);

		[PreserveSig]
		public static extern bool ClientTryGetProfilingSample(IntPtr client, out ProfilingSample profilingSample);

		[PreserveSig]
		public static extern void ClientGetConnectionStatistics(IntPtr client, out ConnectionStatisticsBridged statistics, ChannelFlagsBridged channels);

		[PreserveSig]
		public static extern int AudioInputStreamGetClientID(IntPtr audioInputStream);

		[PreserveSig]
		public static extern int AudioInputStreamGetStreamID(IntPtr audioInputStream);

		[PreserveSig]
		public static extern void AudioInputStreamClose(IntPtr audioInputStream);

		[PreserveSig]
		public static extern bool AudioInputStreamSendRawAudioData(IntPtr audioInputStream, float[] audioData, int audioDataLength);

		[PreserveSig]
		public static extern void AudioInputStreamSendQueuedMessages(IntPtr audioInputStream);

		[PreserveSig]
		public static extern int AudioOutputStreamGetClientID(IntPtr audioOutputStream);

		[PreserveSig]
		public static extern int AudioOutputStreamGetStreamID(IntPtr audioOutputStream);

		[PreserveSig]
		public static extern int AudioOutputStreamGetSampleRate(IntPtr audioOutputStream);

		[PreserveSig]
		public static extern void AudioOutputStreamSetSampleRate(IntPtr audioOutputStream, int sampleRate);

		[PreserveSig]
		public static extern int AudioOutputStreamGetChannels(IntPtr audioOutputStream);

		[PreserveSig]
		public static extern int AudioOutputStreamGetIsOpen(IntPtr audioOutputStream);

		[PreserveSig]
		public static extern int AudioOutputStreamGetAudioData(IntPtr audioOutputStream, float[] audioData, int audioDataLength);

		[PreserveSig]
		public static extern IntPtr AudioPreprocessorCreate(int recordSampleRate, int recordFrameSize, bool automaticGainControl, bool noiseSuppression, bool reverbSuppression, bool echoCancellation, int playbackSampleRate, int playbackChannels, float tail);

		[PreserveSig]
		public static extern void AudioPreprocessorDelete(IntPtr audioPreprocessor);

		[PreserveSig]
		public static extern bool AudioPreprocessorProcessRecordFrame(IntPtr audioPreprocessor, float[] audioData, int audioDataLength);

		[PreserveSig]
		public static extern bool AudioPreprocessorProcessPlaybackFrame(IntPtr audioPreprocessor, float[] audioData, int audioDataLength);

		[PreserveSig]
		public static extern bool MicrophonePlatformSupported();

		[PreserveSig]
		public static extern IntPtr MicrophoneCreate();

		[PreserveSig]
		public static extern void MicrophoneDelete(IntPtr microphone);

		[PreserveSig]
		public static extern bool MicrophoneStart(IntPtr microphone);

		[PreserveSig]
		public static extern void MicrophoneStop(IntPtr microphone);

		[PreserveSig]
		public static extern int MicrophoneGetSampleRate(IntPtr microphone);

		[PreserveSig]
		public static extern int MicrophoneGetChannels(IntPtr microphone);

		[PreserveSig]
		public static extern bool MicrophoneGetAudioData(IntPtr microphone, float[] audioData, int audioDataLength);
	}
}
