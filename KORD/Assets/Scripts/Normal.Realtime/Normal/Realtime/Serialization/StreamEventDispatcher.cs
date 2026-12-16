using System.Collections.Generic;

namespace Normal.Realtime.Serialization
{
	public class StreamEventDispatcher
	{
		public delegate void StreamUpdateCallback(uint updateID);

		private readonly Dictionary<uint, HashSet<StreamUpdateCallback>> _storage;

		private bool _mutationLock;

		public void AddStreamCallback(uint updateID, StreamUpdateCallback callback)
		{
		}

		public void RemoveStreamCallback(StreamUpdateCallback callback)
		{
		}

		public void InvokeCallbacksForUpdateID(uint updateID)
		{
		}

		private void SafeInvoke(StreamUpdateCallback handler, uint updateID)
		{
			// Rebuilt from native code (token 0x06000B8F, RVA 0x25369C8)
			if ((object)handler == null) return;
			try {
				handler.Invoke(updateID);
			} catch (System.Exception exception) {
				UnityEngine.Debug.LogException(exception);
				UnityEngine.Debug.LogError(System.String.Format("Caught an exception while invoking a stream callback: {0}", handler));
			}
		}

		public StreamEventDispatcher()
		{
			// Rebuilt from native code (token 0x06000B90, RVA 0x2536AB8)
			_storage = new Dictionary<uint, HashSet<global::Normal.Realtime.Serialization.StreamEventDispatcher.StreamUpdateCallback>>();
		}
	}
}
