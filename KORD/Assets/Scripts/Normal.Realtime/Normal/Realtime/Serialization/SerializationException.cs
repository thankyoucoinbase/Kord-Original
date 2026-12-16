using System;
using System.IO;

namespace Normal.Realtime.Serialization
{
	public class SerializationException : IOException
	{
		public SerializationException(string message) : base(message)
		{
			// Rebuilt from native code (token 0x06000B0F, RVA 0x25343F0)

		}

		public static SerializationException WriteStreamWriteInvalidPropertyID(uint propertyID)
		{
			return null;
		}

		public static SerializationException WriteBufferLengthExceeded(int length)
		{
			// Rebuilt from native code (token 0x06000B11, RVA 0x2534590)
			var num = length;
			return new global::Normal.Realtime.Serialization.SerializationException("WriteStream buffer limit exceeded (" + num.ToString() + "). Check that the serialized message length was precomputed correctly.");
		}

		public static SerializationException ModelLengthCalculatedIncorrectly(Type modelType, int actualLength, int calculatedLength)
		{
			return null;
		}

		public static SerializationException NegativeModelWriteLength(int length)
		{
			// Rebuilt from native code (token 0x06000B13, RVA 0x253484C)
			var num = length;
			return new global::Normal.Realtime.Serialization.SerializationException("WriteStream was given a negative write length from a model (" + num.ToString() + ")");
		}

		public static SerializationException ReadBufferLengthExceeded(int length)
		{
			// Rebuilt from native code (token 0x06000B14, RVA 0x253273C)
			return new global::Normal.Realtime.Serialization.SerializationException("ReadStream buffer limit exceeded (" + length.ToString() + "). Attempting to read past end of buffer. This usually means the buffer is corrupt or the data model schema has changed.");
		}

		public static SerializationException ReadLengthDelimitedBufferLengthExceeded(int length)
		{
			// Rebuilt from native code (token 0x06000B15, RVA 0x2534904)
			var num = length;
			return new global::Normal.Realtime.Serialization.SerializationException("ReadStream length delimited buffer limit exceeded (" + num.ToString() + "). Attempting to read past end of the buffer for a length delimited property. This usually means the buffer is corrupt or the data model schema has changed.");
		}

		public static SerializationException ReadModelBufferLengthIncorrect(int readLength, int expectedLength)
		{
			return null;
		}

		public static SerializationException RecursionLevelLimitExceeded(uint recursionLevelLimit)
		{
			// Rebuilt from native code (token 0x06000B17, RVA 0x252FDA4)
			var num = recursionLevelLimit;
			return new global::Normal.Realtime.Serialization.SerializationException("ReadStream recursion limit exceeded (" + num.ToString() + "). This usually means a meliciously crafted message. If that's not the case, increase the recursionLevelLimit on the RealtimeReadStream.");
		}

		public static SerializationException InvalidVarint()
		{
			// Rebuilt from native code (token 0x06000B18, RVA 0x25327F4)
			return new global::Normal.Realtime.Serialization.SerializationException("ReadStream encountered an invalid varint (larger than 64 bits).");
		}

		public static SerializationException ReadInvalidType(Serialization.WireType expectedWireType, Serialization.WireType wireType)
		{
			return null;
		}

		public static SerializationException NegativeLengthDelimitedReadLength(int length)
		{
			// Rebuilt from native code (token 0x06000B1A, RVA 0x2530AB8)
			var num = length;
			return new global::Normal.Realtime.Serialization.SerializationException("ReadStream attempted to deserialize a length delimited property with a negative read length (" + num.ToString() + ")");
		}

		public static SerializationException NegativeModelReadLength(int length)
		{
			// Rebuilt from native code (token 0x06000B1B, RVA 0x252FE5C)
			var num = length;
			return new global::Normal.Realtime.Serialization.SerializationException("ReadStream attempted to deserialize a model with a negative read length (" + num.ToString() + ")");
		}

		public static SerializationException SuppliedBufferNotLargeEnough(int length, int maxLength)
		{
			return null;
		}

		public static SerializationException MetaModelSuppliedMismatchedModelType(uint serverModelType, uint localModelType)
		{
			return null;
		}

		public static SerializationException WriteReliablePropertyOnUnreliableChannel()
		{
			// Rebuilt from native code (token 0x06000B1E, RVA 0x2534B48)
			return new global::Normal.Realtime.Serialization.SerializationException("Attempting to write a reliable property to an unreliable channel. This is a bug!");
		}
	}
}
