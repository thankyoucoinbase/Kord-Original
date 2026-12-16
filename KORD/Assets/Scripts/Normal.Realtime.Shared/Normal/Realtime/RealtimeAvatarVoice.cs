using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Normal.Realtime.Native;
using UnityEngine;

namespace Normal.Realtime
{
	[AddComponentMenu("Normcore/Avatar/Realtime Avatar Voice")]
	[DefaultExecutionOrder(-1)]
	public class RealtimeAvatarVoice : RealtimeComponent<RealtimeAvatarVoiceModel>
	{
		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass37_0
		{
			public bool? permissionRequestResult;

			internal void _003CRequestMicrophonePermissionAndConnectLocalAudioStreamTask_003Eb__0(string _)
			{
			}

			internal void _003CRequestMicrophonePermissionAndConnectLocalAudioStreamTask_003Eb__1(string _)
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003CRequestMicrophonePermissionAndConnectLocalAudioStreamTask_003Ed__37 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			private _003C_003Ec__DisplayClass37_0 _003C_003E8__1;

			public RealtimeAvatarVoice _003C_003E4__this;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CRequestMicrophonePermissionAndConnectLocalAudioStreamTask_003Ed__37(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		private bool _mute;

		private OculusMicrophoneDevice _oculusMicrophoneDevice;

		private Normal.Realtime.Native.Microphone _nativeMicrophoneDevice;

		private MicrophoneDevice _unityMicrophoneDevice;

		private AudioDeviceDataReader _unityMicrophoneDeviceDataReader;

		private int _microphoneSampleRate;

		private int _microphoneChannels;

		private int _microphoneFrameSize;

		private float[] _microphoneFrameData;

		private AudioInputStream _microphoneStream;

		private AudioPreprocessor _audioPreprocessor;

		private AudioPreprocessorPlaybackListener _audioPreprocessorPlaybackListener;

		private float _microphoneDbLevel;

		private AudioOutput _audioOutput;

		private bool _rebuildAudioStream;

		private float _remoteAttemptsElapsedTime;

		private Coroutine _microphonePermissionCheckTask;

		public float voiceVolume { get; private set; }

		public bool mute
		{
			get
			{
				// Rebuilt from native code (token 0x06000094, RVA 0x24E62CC)
				return _mute;
			}
			set
			{
				// Rebuilt from native code (token 0x06000095, RVA 0x24E62D4)
				SetMute(value);
			}
		}

		private bool _hasMicrophone
		{
			get
			{
				// Rebuilt from native code (token 0x06000098, RVA 0x24E64CC)
				if (_oculusMicrophoneDevice != null || _nativeMicrophoneDevice != null) {
					return true;
				}
				return _unityMicrophoneDevice != null;
			}
		}

		public event Action<float[]> voiceData;

		private void Update()
		{
			// Rebuilt from native code (token 0x06000099, RVA 0x24E64F4)
			if (_rebuildAudioStream) {
				ConnectAudioStream();
			}
			SendMicrophoneData();
			CalculateVoiceVolume();
		}

		private void OnDestroy()
		{
		}

		private void CalculateVoiceVolume()
		{
		}

		protected override void OnRealtimeModelReplaced(RealtimeAvatarVoiceModel previousModel, RealtimeAvatarVoiceModel currentModel)
		{
			// Rebuilt from native code (token 0x0600009C, RVA 0x24E6D28)
			if (previousModel != null) {
				previousModel.clientIDDidChange -= ClientIDUpdated;
				previousModel.streamIDDidChange -= StreamIDUpdated;
			}
			if (currentModel != null) {
				currentModel.clientIDDidChange += ClientIDUpdated;
				currentModel.streamIDDidChange += StreamIDUpdated;
			}
			_rebuildAudioStream = true;
			_remoteAttemptsElapsedTime = 0f;
		}

		private void ClientIDUpdated(RealtimeAvatarVoiceModel model, int clientID)
		{
			// Rebuilt from native code (token 0x0600009D, RVA 0x24E6FBC)
			if (this.isOwnedLocallyInHierarchy) return;
			_rebuildAudioStream = true;
			_remoteAttemptsElapsedTime = 0f;
		}

		private void StreamIDUpdated(RealtimeAvatarVoiceModel model, int streamID)
		{
			// Rebuilt from native code (token 0x0600009E, RVA 0x24E7018)
			if (this.isOwnedLocallyInHierarchy) return;
			_rebuildAudioStream = true;
			_remoteAttemptsElapsedTime = 0f;
		}

		private void ConnectAudioStream()
		{
			// Rebuilt from native code (token 0x0600009F, RVA 0x24E6520)
			DisconnectAudioStream();
			if (model == null) return;
			if (!this.isOwnedLocallyInHierarchy) {
				ConnectRemoteAudioStream(out _rebuildAudioStream); return;
			}
			RequestMicrophonePermissionAndConnectLocalAudioStream();
			_rebuildAudioStream = false;
		}

		private void RequestMicrophonePermissionAndConnectLocalAudioStream()
		{
			// Rebuilt from native code (token 0x060000A0, RVA 0x24E7074)
			if (_microphonePermissionCheckTask == null) {
				_microphonePermissionCheckTask = StartCoroutine(RequestMicrophonePermissionAndConnectLocalAudioStreamTask());
			}
		}

		[IteratorStateMachine(typeof(_003CRequestMicrophonePermissionAndConnectLocalAudioStreamTask_003Ed__37))]
		private IEnumerator RequestMicrophonePermissionAndConnectLocalAudioStreamTask()
		{
			return null;
		}

		private void ConnectLocalAudioStream()
		{
		}

		private void ConnectRemoteAudioStream(out bool shouldRetry)
		{
			shouldRetry = default;
		}

		private void DisconnectAudioStream()
		{
		}

		private void SendMicrophoneData()
		{
		}

		private bool GetMicrophoneAudioData(float[] audioData)
		{
			// Rebuilt from native code (token 0x060000A6, RVA 0x24E7CAC)
			if (_oculusMicrophoneDevice == null) {
				if (_nativeMicrophoneDevice == null) {
					if (_unityMicrophoneDeviceDataReader == null) {
						return false;
					}
					return _unityMicrophoneDeviceDataReader.GetData(audioData);
				}
				return _nativeMicrophoneDevice.GetAudioData(audioData);
			}
			return _oculusMicrophoneDevice.GetAudioData(audioData);
		}

		private void SetMute(bool mute)
		{
		}

		public RealtimeAvatarVoice()
		{
			// Rebuilt from native code (token 0x060000A8, RVA 0x24E7CE0)
			_microphoneDbLevel = -42f;
		}
	}
}
