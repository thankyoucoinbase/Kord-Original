using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Normal.Realtime.Serialization;

namespace Normal.Realtime.Collections
{
	public class StringKeyDictionary<TValue> : RealtimeModel, Normal.Realtime.Serialization.ICollection, IStreamWriter, IStreamReader, IEnumerable<KeyValuePair<string, TValue>>, IEnumerable where TValue : RealtimeModel, new()
	{
		public delegate void DidInsertModelForKey(StringKeyDictionary<TValue> dictionary, string key, TValue model, bool remote);

		public delegate void DidRemoveModelForKey(StringKeyDictionary<TValue> dictionary, string key, bool remote);

		public delegate void DidClearAllModels(StringKeyDictionary<TValue> dictionary, bool remote);

		private class ModelExtension : IMetaModelExtension, IStreamReader, IStreamWriter
		{
			private enum PropertyID : uint
			{
				DictionaryVersion = 1u,
				KeyIDs = 2u,
				KeyVersions = 3u,
				DictionaryUpdate = 4u
			}

			private class KeyIDsModel : IModel, IStreamWriter, IStreamReader
			{
				private Dictionary<string, uint> _keyToKeyIDMap;

				private Dictionary<uint, string> _keyIDToKeyMap;

				public bool TryGetKeyID(string key, out uint keyID)
				{
					keyID = default;
					return false;
				}

				public bool TryGetKey(uint keyID, out string key)
				{
					key = null;
					return false;
				}

				public void SetKeyID(string key, uint keyID)
				{
				}

				public void Clear()
				{
				}

				public int WriteLength(StreamContext context)
				{
					return 0;
				}

				public void Write(WriteStream stream, StreamContext context)
				{
				}

				public void Read(ReadStream stream, StreamContext context)
				{
				}

				public KeyIDsModel()
				{
					// Rebuilt from native code (token 0x060009AE, RVA 0x1CC86C8)
					_keyToKeyIDMap = new Dictionary<string, uint>();
					_keyIDToKeyMap = new Dictionary<uint, string>();
				}
			}

			private class KeyVersionsModel : IModel, IStreamWriter, IStreamReader
			{
				private Dictionary<uint, byte> _keyVersions;

				public byte GetKeyVersion(uint keyID)
				{
					return 0;
				}

				public void SetKeyVersion(uint keyID, byte keyVersion)
				{
				}

				public void Clear()
				{
				}

				public int WriteLength(StreamContext context)
				{
					return 0;
				}

				public void Write(WriteStream stream, StreamContext context)
				{
				}

				public void Read(ReadStream stream, StreamContext context)
				{
				}

				public KeyVersionsModel()
				{
					// Rebuilt from native code (token 0x060009B6, RVA 0x1CCF3E0)
					_keyVersions = new Dictionary<uint, byte>();
				}
			}

			internal class DictionaryUpdate : IModel, IStreamWriter, IStreamReader
			{
				public class Update : IModel, IStreamWriter, IStreamReader
				{
					public enum Operation : uint
					{
						Reject = 0u,
						Insert = 1u,
						Remove = 2u,
						Clear = 3u
					}

					private enum PropertyID : uint
					{
						Operation = 0u,
						DictionaryVersion = 1u,
						Key = 2u,
						KeyID = 3u,
						KeyVersion = 4u,
						Value = 5u
					}

					public bool createdByServer;

					public Operation requestedOperation;

					public Operation responseOperation;

					public byte dictionaryVersion;

					public string key;

					public uint keyID;

					public byte keyVersion;

					public TValue value;

					public Action<bool> completionHandler;

					public Update(bool createdByServer)
					{
						// Rebuilt from native code (token 0x060009C8, RVA 0x2053ED8)
						this.createdByServer = createdByServer;
					}

					public Update(byte dictionaryVersion, string key, uint keyID, byte keyVersion, TValue value, Action<bool> completionHandler)
					{
						// Rebuilt from native code (token 0x060009C9, RVA 0x2053F00)
						createdByServer = false;
						this.dictionaryVersion = dictionaryVersion;
						requestedOperation = (StringKeyDictionary<TValue>.ModelExtension.DictionaryUpdate.Update.Operation)(1);
						this.key = key;
						this.keyID = keyID;
						this.keyVersion = keyVersion;
						this.value = value;
						this.completionHandler = completionHandler;
					}

					public Update(byte dictionaryVersion, uint keyID, byte keyVersion, Action<bool> completionHandler)
					{
						// Rebuilt from native code (token 0x060009CA, RVA 0x2053F8C)
						if (!((ulong)(keyVersion & 0xFF) < (ulong)64)) {
							UnityEngine.Debug.LogError("Dictionary Update created with invalid key version. This is bug!");
						}
						this.completionHandler = completionHandler;
						createdByServer = false;
						requestedOperation = (StringKeyDictionary<TValue>.ModelExtension.DictionaryUpdate.Update.Operation)(2);
						this.dictionaryVersion = dictionaryVersion;
						this.keyID = keyID;
						this.keyVersion = keyVersion;
					}

					public Update(byte dictionaryVersion, Action<bool> completionHandler)
					{
						// Rebuilt from native code (token 0x060009CB, RVA 0x2054058)
						this.completionHandler = completionHandler;
						this.dictionaryVersion = dictionaryVersion;
						createdByServer = false;
						requestedOperation = (StringKeyDictionary<TValue>.ModelExtension.DictionaryUpdate.Update.Operation)(3);
					}

					public int WriteLength(StreamContext context)
					{
						return 0;
					}

					public void Write(WriteStream stream, StreamContext context)
					{
					}

					public void Read(ReadStream stream, StreamContext context)
					{
					}
				}

				private List<Update> _updates;

				public uint updateID;

				public List<Update> updates => null;

				public bool hasUpdates => false;

				public void Reset()
				{
				}

				public void InsertValueForKey(byte dictionaryVersion, string key, TValue value, Action<bool> completionHandler)
				{
				}

				public void InsertValueForKeyID(byte dictionaryVersion, uint keyID, byte keyVersion, TValue value, Action<bool> completionHandler)
				{
				}

				public void RemoveValueForKeyID(byte dictionaryVersion, uint keyID, byte keyVersion, Action<bool> completionHandler)
				{
				}

				public void ClearDictionary(byte dictionaryVersion, Action<bool> completionHandler)
				{
				}

				public int WriteLength(StreamContext context)
				{
					return 0;
				}

				public void Write(WriteStream stream, StreamContext context)
				{
				}

				public void Read(ReadStream stream, StreamContext context)
				{
				}
			}

			private StringKeyDictionary<TValue> _dictionary;

			private byte _dictionaryVersion;

			private KeyIDsModel _keyIDsModel;

			private KeyVersionsModel _keyVersionsModel;

			private DictionaryUpdate _pendingUpdates;

			private Queue<DictionaryUpdate> _inflightUpdates;

			public uint modelType
			{
				get
				{
					// Rebuilt from native code (token 0x060009A2, RVA 0x1E97BF8)
					return 5;
				}
			}

			public DictionaryUpdate pendingUpdates
			{
				get
				{
					// Rebuilt from native code (token 0x060009A3, RVA 0x1E97C00)
					return _pendingUpdates;
				}
			}

			public ModelExtension(StringKeyDictionary<TValue> dictionary)
			{
			}

			public bool TryGetKeyIDForKey(string key, out uint keyID)
			{
				keyID = default;
				return false;
			}

			public bool TryGetKeyForKeyID(uint keyID, out string key)
			{
				key = null;
				return false;
			}

			public void InsertValueForKey(string key, TValue value, Action<bool> completionHandler)
			{
			}

			public bool RemoveValueForKey(string key, Action<bool> completionHandler)
			{
				return false;
			}

			public void ClearDictionary(Action<bool> completionHandler)
			{
			}

			public int WriteLength(StreamContext context)
			{
				return 0;
			}

			public void Write(WriteStream stream, StreamContext context)
			{
			}

			public void Read(ReadStream stream, StreamContext context)
			{
			}

			private static byte GetNextKeyVersion(byte keyVersion)
			{
				// Rebuilt from native code (token 0x060009AD, RVA 0x1E99544)
				return (byte)(keyVersion + 1 & 0x3F);
			}
		}

		[CompilerGenerated]
		private sealed class _003CGetEnumerator_003Ed__29 : IEnumerator<KeyValuePair<string, TValue>>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private KeyValuePair<string, TValue> _003C_003E2__current;

			public StringKeyDictionary<TValue> _003C_003E4__this;

			private Dictionary<string, TValue>.Enumerator _003C_003E7__wrap1;

			private Dictionary<uint, TValue>.Enumerator _003C_003E7__wrap2;

			KeyValuePair<string, TValue> IEnumerator<KeyValuePair<string, TValue>>.Current
			{
				[DebuggerHidden]
				get
				{
					return default;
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
			public _003CGetEnumerator_003Ed__29(int _003C_003E1__state)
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

			private void _003C_003Em__Finally1()
			{
			}

			private void _003C_003Em__Finally2()
			{
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		private ModelExtension _modelExtension;

		private Dictionary<uint, TValue> _storage;

		private Dictionary<string, TValue> _offlineStorage;

		public TValue this[string key] => null;

		public int Count => 0;

		private bool offlineMode => false;

		public event DidInsertModelForKey didInsertModelForKey;

		public event DidRemoveModelForKey didRemoveModelForKey;

		public event DidClearAllModels didClearAllModels;

		public void Insert(string key, TValue value, Action<bool> completionHandler)
		{
		}

		public void Remove(string key, Action<bool> completionHandler)
		{
		}

		public void Clear(Action<bool> completionHandler)
		{
		}

		public bool TryGetValue(string key, out TValue value)
		{
			value = null;
			return false;
		}

		public bool ContainsKey(string key)
		{
			return false;
		}

		public bool ContainsValue(TValue value)
		{
			return false;
		}

		private void InsertValueForKeyID(uint keyID, TValue value)
		{
		}

		private bool RemoveValueForKeyID(uint keyID)
		{
			return false;
		}

		private void ClearDictionary()
		{
		}

		[IteratorStateMachine(typeof(StringKeyDictionary<>._003CGetEnumerator_003Ed__29))]
		public IEnumerator<KeyValuePair<string, TValue>> GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		internal override void SetRoom(Room newRoom)
		{
		}

		public uint GetCollectionTypeID()
		{
			return 0u;
		}

		protected override int WriteLength(StreamContext context)
		{
			return 0;
		}

		protected override void Write(WriteStream stream, StreamContext context)
		{
		}

		protected override void Read(ReadStream stream, StreamContext context)
		{
		}

		private void FireDidInsertModelForKey(string key, TValue model, bool remote)
		{
		}

		private void FireDidRemoveModelForKey(string key, bool remote)
		{
		}

		private void FireDidClearAllModels(bool remote)
		{
		}

		private void MigrateToOfflineMode()
		{
		}

		private void OfflineInsert(string key, TValue value, Action<bool> completionHandler)
		{
		}

		private void OfflineRemove(string key, Action<bool> completionHandler)
		{
		}

		private void OfflineClear(Action<bool> completionHandler)
		{
		}
	}
}
