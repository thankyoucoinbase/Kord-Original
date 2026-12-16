using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Normal.Realtime.Serialization
{
	public class WriteStream
	{
		private WriteBuffer _buffer;

		public static uint ConvertNegativeOneIntToUInt(int value)
		{
			// Rebuilt from native code (token 0x06000BA6, RVA 0x253774C)
			return (uint)((value >= 0 ? value : -1) + 1);
		}

		public static int Vector2ToBytesLength()
		{
			// Rebuilt from native code (token 0x06000BA7, RVA 0x253775C)
			return 8;
		}

		public static byte[] Vector2ToBytes(Vector2 value)
		{
			// Rebuilt from native code (token 0x06000BA8, RVA 0x2537764)
			int num = 0;
			var array = new byte[8];
			global::Normal.Realtime.Serialization.WriteStream.FloatToBytes(value.x, array, ref num);
			global::Normal.Realtime.Serialization.WriteStream.FloatToBytes(value.y, array, ref num);
			return array;
		}

		public static int Vector3ToBytesLength()
		{
			// Rebuilt from native code (token 0x06000BA9, RVA 0x2537904)
			return 12;
		}

		public static byte[] Vector3ToBytes(Vector3 value)
		{
			// Rebuilt from native code (token 0x06000BAA, RVA 0x253790C)
			int num = 0;
			var array = new byte[12];
			global::Normal.Realtime.Serialization.WriteStream.FloatToBytes(value.x, array, ref num);
			global::Normal.Realtime.Serialization.WriteStream.FloatToBytes(value.y, array, ref num);
			global::Normal.Realtime.Serialization.WriteStream.FloatToBytes(value.z, array, ref num);
			return array;
		}

		public static int QuaternionToBytesLength()
		{
			// Rebuilt from native code (token 0x06000BAB, RVA 0x25379B0)
			return 16;
		}

		public static byte[] QuaternionToBytes(Quaternion value)
		{
			// Rebuilt from native code (token 0x06000BAC, RVA 0x25379B8)
			int num = 0;
			var array = new byte[16];
			global::Normal.Realtime.Serialization.WriteStream.FloatToBytes(value.x, array, ref num);
			global::Normal.Realtime.Serialization.WriteStream.FloatToBytes(value.y, array, ref num);
			global::Normal.Realtime.Serialization.WriteStream.FloatToBytes(value.z, array, ref num);
			global::Normal.Realtime.Serialization.WriteStream.FloatToBytes(value.w, array, ref num);
			return array;
		}

		public static int ColorToBytesLength()
		{
			// Rebuilt from native code (token 0x06000BAD, RVA 0x2537A68)
			return 16;
		}

		public static byte[] ColorToBytes(Color value)
		{
			// Rebuilt from native code (token 0x06000BAE, RVA 0x2537A70)
			int num = 0;
			var array = new byte[16];
			global::Normal.Realtime.Serialization.WriteStream.FloatToBytes(value.r, array, ref num);
			global::Normal.Realtime.Serialization.WriteStream.FloatToBytes(value.g, array, ref num);
			global::Normal.Realtime.Serialization.WriteStream.FloatToBytes(value.b, array, ref num);
			global::Normal.Realtime.Serialization.WriteStream.FloatToBytes(value.a, array, ref num);
			return array;
		}

		public static int FloatToBytesLength()
		{
			// Rebuilt from native code (token 0x06000BAF, RVA 0x2537B20)
			return 4;
		}

		public static void FloatToBytes(float value, byte[] buffer, ref int offset)
		{
		}

		public static int WriteNullLength(uint propertyID)
		{
			// Rebuilt from native code (token 0x06000BB1, RVA 0x2537B28)
			if ((ulong)(propertyID << 3) >= (ulong)0x80) {
				if ((ulong)(propertyID << 3) >= (ulong)0x4000) {
					if ((ulong)(propertyID << 3) >= (ulong)0x200000) {
						return ((int)((uint)(propertyID << 3) >> 28) != 0 ? 5 : 4);
					}
					return 3;
				}
				return 2;
			}
			return 1;
		}

		public static int WriteVarint32Length(uint propertyID, uint value)
		{
			// Rebuilt from native code (token 0x06000BB2, RVA 0x2537BBC)
			int num;
			if ((ulong)((1 & 7) | (propertyID << 3)) < (ulong)0x80) {
				num = 1;
			} else if ((ulong)((1 & 7) | (propertyID << 3)) >= (ulong)0x4000) {
				if ((ulong)((1 & 7) | (propertyID << 3)) >= (ulong)0x200000) {
					num = ((int)((uint)((1 & 7) | (propertyID << 3)) >> 28) != 0 ? 5 : 4);
				} else {
					num = 3;
				}
			} else {
				num = 2;
			}
			int num2;
			if ((ulong)value >= (ulong)0x80) {
				if ((ulong)value >= (ulong)0x4000) {
					if ((ulong)value >= (ulong)0x200000) {
						num2 = ((value >> 28) != 0 ? 5 : 4);
					} else {
						num2 = 3;
					}
				} else {
					num2 = 2;
				}
			} else {
				num2 = 1;
			}
			return num2 + num;
		}

		public static int WriteVarint64Length(uint propertyID, ulong value)
		{
			// Rebuilt from native code (token 0x06000BB3, RVA 0x2537C8C)
			int num;
			if ((ulong)((1 & 7) | (propertyID << 3)) < (ulong)0x80) {
				num = 1;
			} else if ((ulong)((1 & 7) | (propertyID << 3)) >= (ulong)0x4000) {
				if ((ulong)((1 & 7) | (propertyID << 3)) >= (ulong)0x200000) {
					num = ((int)((uint)((1 & 7) | (propertyID << 3)) >> 28) != 0 ? 5 : 4);
				} else {
					num = 3;
				}
			} else {
				num = 2;
			}
			return global::Normal.Realtime.Serialization.WriteStream.WriteRawVarint64Length(value) + num;
		}

		public static int WriteFloatLength(uint propertyID)
		{
			// Rebuilt from native code (token 0x06000BB4, RVA 0x2537D78)
			if ((ulong)((2 & 7) | (propertyID << 3)) >= (ulong)0x80) {
				if ((ulong)((2 & 7) | (propertyID << 3)) >= (ulong)0x4000) {
					if ((ulong)((2 & 7) | (propertyID << 3)) >= (ulong)0x200000) {
						return ((int)((uint)((2 & 7) | (propertyID << 3)) >> 28) != 0 ? 9 : 8);
					}
					return 7;
				}
				return 6;
			}
			return 5;
		}

		public static int WriteDoubleLength(uint propertyID)
		{
			// Rebuilt from native code (token 0x06000BB5, RVA 0x2537DCC)
			if ((ulong)((3 & 7) | (propertyID << 3)) >= (ulong)0x80) {
				if ((ulong)((3 & 7) | (propertyID << 3)) >= (ulong)0x4000) {
					if ((ulong)((3 & 7) | (propertyID << 3)) >= (ulong)0x200000) {
						return ((int)((uint)((3 & 7) | (propertyID << 3)) >> 28) != 0 ? 13 : 12);
					}
					return 11;
				}
				return 10;
			}
			return 9;
		}

		[Obsolete("WriteBytesLength without a byte array reference is obsolete. Please recompile your models.")]
		public static int WriteBytesLength(uint propertyID, int numberOfBytes)
		{
			// Rebuilt from native code (token 0x06000BB6, RVA 0x2537E20)
			int num;
			if ((ulong)((4 & 7) | (propertyID << 3)) >= (ulong)0x80) {
				if ((ulong)((4 & 7) | (propertyID << 3)) >= (ulong)0x4000) {
					if ((ulong)((4 & 7) | (propertyID << 3)) >= (ulong)0x200000) {
						num = ((int)((uint)((4 & 7) | (propertyID << 3)) >> 28) != 0 ? 5 : 4);
					} else {
						num = 3;
					}
				} else {
					num = 2;
				}
			} else {
				num = 1;
			}
			int num2;
			if ((ulong)numberOfBytes >= (ulong)0x80) {
				if ((ulong)numberOfBytes >= (ulong)0x4000) {
					if ((ulong)numberOfBytes >= (ulong)0x200000) {
						num2 = ((int)((uint)numberOfBytes >> 28) != 0 ? 5 : 4);
					} else {
						num2 = 3;
					}
				} else {
					num2 = 2;
				}
			} else {
				num2 = 1;
			}
			return num + numberOfBytes + num2;
		}

		public static int WriteBytesLength(uint propertyID, byte[] value)
		{
			// Rebuilt from native code (token 0x06000BB7, RVA 0x2537EFC)
			int num;
			int num2;
			int num3;
			int length;
			int num4;
			int num5;
			int num6;
			if ((ulong)((4 & 7) | (propertyID << 3)) >= (ulong)0x80) {
				if ((ulong)((4 & 7) | (propertyID << 3)) >= (ulong)0x4000) {
					if ((ulong)((4 & 7) | (propertyID << 3)) >= (ulong)0x200000) {
						if (value != null) {
							num = ((int)((uint)((4 & 7) | (propertyID << 3)) >> 28) != 0 ? 5 : 4);
						} else {
							num2 = ((int)((uint)((4 & 7) | (propertyID << 3)) >> 28) != 0 ? 5 : 4);
							num3 = num2;
							length = 0;
							num4 = 1;
							num5 = num3;
							num6 = length;
							return num6 + num5 + num4;
						}
					} else {
						if (value == null) {
							num2 = 3;
							num3 = num2;
							length = 0;
							num4 = 1;
							num5 = num3;
							num6 = length;
							return num6 + num5 + num4;
						}
						num = 3;
					}
				} else if (value != null) {
					num = 2;
				} else {
					num2 = 2;
					num3 = num2;
					length = 0;
					num4 = 1;
					num5 = num3;
					num6 = length;
					return num6 + num5 + num4;
				}
			} else if (value != null) {
				num = 1;
			} else {
				num2 = 1;
				num3 = num2;
				length = 0;
				num4 = 1;
				num5 = num3;
				num6 = length;
				return num6 + num5 + num4;
			}
			if ((ulong)value.Length < (ulong)0x80) {
				num3 = num;
				length = value.Length;
				num4 = 1;
				num5 = num3;
				num6 = length;
				return num6 + num5 + num4;
			}
			if ((ulong)value.Length >= (ulong)0x4000) {
				if ((ulong)value.Length >= (ulong)0x200000) {
					num4 = ((int)((uint)value.Length >> 28) != 0 ? 5 : 4);
					num5 = num;
					num6 = value.Length;
					return num6 + num5 + num4;
				}
				num4 = 3;
				num5 = num;
				num6 = value.Length;
				return num6 + num5 + num4;
			}
			num4 = 2;
			num5 = num;
			num6 = value.Length;
			return num6 + num5 + num4;
		}

		public static int WriteStringLength(uint propertyID, string value)
		{
			// Rebuilt from native code (token 0x06000BB8, RVA 0x2537FF8)
			int num;
			if ((ulong)((4 & 7) | (propertyID << 3)) >= (ulong)0x80) {
				if ((ulong)((4 & 7) | (propertyID << 3)) >= (ulong)0x4000) {
					if ((ulong)((4 & 7) | (propertyID << 3)) >= (ulong)0x200000) {
						num = ((int)((uint)((4 & 7) | (propertyID << 3)) >> 28) != 0 ? 5 : 4);
					} else {
						num = 3;
					}
				} else {
					num = 2;
				}
			} else {
				num = 1;
			}
			return global::Normal.Realtime.Serialization.WriteStream.WriteRawStringLength(value) + num;
		}

		public static int WriteModelLength(uint propertyID, IStreamWriter model, StreamContext context, bool forceWriteFullModel = false)
		{
			return 0;
		}

		public static int WriteCollectionLength(uint propertyID, ICollection collection, StreamContext context, bool forceWriteFullModel = false)
		{
			return 0;
		}

		private static int WriteRawPropertyKeyLength(uint propertyID, Serialization.WireType wireType)
		{
			// Rebuilt from native code (token 0x06000BBB, RVA 0x2537B70)
			if ((ulong)(((int)wireType) | (propertyID << 3)) >= (ulong)0x80) {
				if ((ulong)(((int)wireType) | (propertyID << 3)) >= (ulong)0x4000) {
					if ((ulong)(((int)wireType) | (propertyID << 3)) >= (ulong)0x200000) {
						return ((int)((uint)(((int)wireType) | (propertyID << 3)) >> 28) != 0 ? 5 : 4);
					}
					return 3;
				}
				return 2;
			}
			return 1;
		}

		private static int WriteRawByteLength()
		{
			// Rebuilt from native code (token 0x06000BBC, RVA 0x2538588)
			return 1;
		}

		internal static int WriteRawVarint32Length(uint value)
		{
			// Rebuilt from native code (token 0x06000BBD, RVA 0x2537C48)
			if ((ulong)value >= (ulong)0x80) {
				if ((ulong)value >= (ulong)0x4000) {
					if ((ulong)value >= (ulong)0x200000) {
						return ((value >> 28) != 0 ? 5 : 4);
					}
					return 3;
				}
				return 2;
			}
			return 1;
		}

		internal static int WriteRawVarint64Length(ulong value)
		{
			// Rebuilt from native code (token 0x06000BBE, RVA 0x2537CE8)
			if ((ulong)value >= (ulong)0x80) {
				if ((ulong)value >= (ulong)0x4000) {
					if ((ulong)value >= (ulong)0x200000) {
						if ((value >> 28) != 0) {
							if ((value >> 35) != 0) {
								if ((value >> 42) != 0) {
									if ((value >> 49) != 0) {
										if ((value >> 56) != 0) {
											return (value < 0 ? 10 : 9);
										}
										return 8;
									}
									return 7;
								}
								return 6;
							}
							return 5;
						}
						return 4;
					}
					return 3;
				}
				return 2;
			}
			return 1;
		}

		private static int WriteRawFloatLength()
		{
			// Rebuilt from native code (token 0x06000BBF, RVA 0x2537DC4)
			return 4;
		}

		private static int WriteRawDoubleLength()
		{
			// Rebuilt from native code (token 0x06000BC0, RVA 0x2537E18)
			return 8;
		}

		[Obsolete("WriteRawBytesLength without a byte array reference is obsolete. Please recompile your models.")]
		private static int WriteRawBytesLength(int numberOfBytes)
		{
			// Rebuilt from native code (token 0x06000BC1, RVA 0x2537EB4)
			int num;
			if ((ulong)numberOfBytes >= (ulong)0x80) {
				if ((ulong)numberOfBytes >= (ulong)0x4000) {
					if ((ulong)numberOfBytes >= (ulong)0x200000) {
						num = ((int)((uint)numberOfBytes >> 28) != 0 ? 5 : 4);
					} else {
						num = 3;
					}
				} else {
					num = 2;
				}
			} else {
				num = 1;
			}
			return num + numberOfBytes;
		}

		private static int WriteRawBytesLength(byte[] value)
		{
			// Rebuilt from native code (token 0x06000BC2, RVA 0x2537FA4)
			int length;
			int length2;
			int num;
			if (value == null) {
				length = 0;
			} else if ((ulong)value.Length < (ulong)0x80) {
				length = value.Length;
			} else {
				if ((ulong)value.Length >= (ulong)0x4000) {
					if ((ulong)value.Length >= (ulong)0x200000) {
						length2 = value.Length;
						num = ((int)((uint)value.Length >> 28) != 0 ? 5 : 4);
						return num + length2;
					}
					length2 = value.Length;
					num = 3;
					return num + length2;
				}
				length2 = value.Length;
				num = 2;
				return num + length2;
			}
			length2 = length;
			num = 1;
			return num + length2;
		}

		private static int WriteRawStringLength(string value)
		{
			return 0;
		}

		private static int WriteRawModelLength(IStreamWriter model, StreamContext context)
		{
			// Rebuilt from native code (token 0x06000BC4, RVA 0x2538590)
			int num;
			var modelWriteLength = global::Normal.Realtime.Serialization.WriteStream.GetModelWriteLength(model, context);
			if ((ulong)modelWriteLength >= (ulong)0x80) {
				if ((ulong)modelWriteLength >= (ulong)0x4000) {
					if ((ulong)modelWriteLength >= (ulong)0x200000) {
						num = ((int)((uint)modelWriteLength >> 28) != 0 ? 5 : 4);
					} else {
						num = 3;
					}
				} else {
					num = 2;
				}
			} else {
				num = 1;
			}
			return num + modelWriteLength;
		}

		private static int WriteRawModelLength(IStreamWriter model, int modelWriteLength, StreamContext context)
		{
			// Rebuilt from native code (token 0x06000BC5, RVA 0x2538320)
			int num;
			if ((ulong)modelWriteLength >= (ulong)0x80) {
				if ((ulong)modelWriteLength >= (ulong)0x4000) {
					if ((ulong)modelWriteLength >= (ulong)0x200000) {
						num = ((int)((uint)modelWriteLength >> 28) != 0 ? 5 : 4);
					} else {
						num = 3;
					}
				} else {
					num = 2;
				}
			} else {
				num = 1;
			}
			return num + modelWriteLength;
		}

		private static int WriteRawCollectionLength(ICollection collection, StreamContext context)
		{
			return 0;
		}

		private static int WriteRawCollectionLength(ICollection collection, int collectionWriteLength, StreamContext context)
		{
			return 0;
		}

		private static int GetModelWriteLength(IStreamWriter model, StreamContext context)
		{
			return 0;
		}

		public WriteStream(WriteBuffer buffer)
		{
			// Rebuilt from native code (token 0x06000BC9, RVA 0x2538648)
			_buffer = buffer;
		}

		public void SerializeModel(IStreamWriter model, StreamContext context)
		{
		}

		public void WriteNull(uint propertyID)
		{
			// Rebuilt from native code (token 0x06000BCB, RVA 0x2538848)
			WriteRawPropertyKey(propertyID, global::Normal.Realtime.Serialization.Serialization.WireType.Null);
		}

		public void WriteVarint32(uint propertyID, uint value)
		{
		}

		public void WriteVarint64(uint propertyID, ulong value)
		{
		}

		public void WriteFloat(uint propertyID, float value)
		{
		}

		public void WriteDouble(uint propertyID, double value)
		{
		}

		public void WriteBytes(uint propertyID, byte[] value)
		{
			// Rebuilt from native code (token 0x06000BD0, RVA 0x2538984)
			WriteRawPropertyKey(propertyID, global::Normal.Realtime.Serialization.Serialization.WireType.LengthDelimited);
			WriteRawBytes(value);
		}

		public void WriteBytes(uint propertyID, byte[] value, int offset, int length)
		{
			// Rebuilt from native code (token 0x06000BD1, RVA 0x2538A10)
			WriteRawPropertyKey(propertyID, global::Normal.Realtime.Serialization.Serialization.WireType.LengthDelimited);
			WriteRawBytes(value, offset, length);
		}

		public void WriteString(uint propertyID, string value)
		{
			// Rebuilt from native code (token 0x06000BD2, RVA 0x2538AB0)
			WriteRawPropertyKey(propertyID, global::Normal.Realtime.Serialization.Serialization.WireType.LengthDelimited);
			WriteRawString(value);
		}

		public void WriteModel(uint propertyID, IStreamWriter value, StreamContext context, bool forceWriteFullModel = false)
		{
		}

		public void WriteCollection(uint propertyID, ICollection value, StreamContext context, bool forceWriteFullModel = false)
		{
		}

		private void WriteRawPropertyKey(uint propertyID, Serialization.WireType wireType)
		{
		}

		private void WriteRawBytes(byte[] value)
		{
		}

		private void WriteRawBytes(byte[] value, int offset, int length)
		{
		}

		private void WriteRawString(string value)
		{
		}

		private void WriteRawModel(IStreamWriter model, StreamContext context)
		{
			// Rebuilt from native code (token 0x06000BD9, RVA 0x25387D0)
			WriteRawModel(model, global::Normal.Realtime.Serialization.WriteStream.GetModelWriteLength(model, context), context);
		}

		private void WriteRawModel(IStreamWriter model, int modelWriteLength, StreamContext context)
		{
		}

		private void WriteRawCollection(ICollection collection, StreamContext context)
		{
			// Rebuilt from native code (token 0x06000BDB, RVA 0x2538FC0)
			WriteRawCollection(collection, global::Normal.Realtime.Serialization.WriteStream.GetModelWriteLength(collection, context), context);
		}

		private void WriteRawCollection(ICollection collection, int collectionWriteLength, StreamContext context)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Obsolete("Use WriteStream#LengthStructBool")]
		public static int LengthBool(bool value)
		{
			// Rebuilt from native code (token 0x06000BDD, RVA 0x2539038)
			return 1;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int LengthStructBool(bool value)
		{
			// Rebuilt from native code (token 0x06000BDE, RVA 0x2539040)
			return 1;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Obsolete("Use WriteStream#LengthStructByte")]
		public static int LengthByte(byte value)
		{
			// Rebuilt from native code (token 0x06000BDF, RVA 0x2539048)
			return ((sbyte)value < 0 ? 2 : 1);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int LengthStructByte(byte value)
		{
			// Rebuilt from native code (token 0x06000BE0, RVA 0x253905C)
			return ((sbyte)value < 0 ? 2 : 1);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Obsolete("Use WriteStream#LengthStructSByte")]
		public static int LengthSByte(sbyte value)
		{
			// Rebuilt from native code (token 0x06000BE1, RVA 0x2539070)
			return ((sbyte)value < 0 ? 5 : 1);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int LengthStructSByte(sbyte value)
		{
			// Rebuilt from native code (token 0x06000BE2, RVA 0x2539084)
			return ((sbyte)value < 0 ? 5 : 1);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Obsolete("Use WriteStream#LengthStructUShort")]
		public static int LengthUShort(ushort value)
		{
			// Rebuilt from native code (token 0x06000BE3, RVA 0x2539098)
			return ((ulong)(value & 0xFFFF) >= (ulong)0x80 ? ((ulong)(value & 0xFFFF) >= (ulong)0x4000 ? 3 : 2) : 1);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int LengthStructUShort(ushort value)
		{
			// Rebuilt from native code (token 0x06000BE4, RVA 0x25390B4)
			if ((ulong)(value & 0xFFFF) >= (ulong)0x80) {
				return ((ulong)(value & 0xFFFF) >= (ulong)0x4000 ? 3 : 2);
			}
			return 1;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Obsolete("Use WriteStream#LengthStructShort")]
		public static int LengthShort(short value)
		{
			// Rebuilt from native code (token 0x06000BE5, RVA 0x25390D8)
			if ((ulong)(value & 0xFFFF) >= (ulong)0x80) {
				if ((ulong)(value & 0xFFFF) >= (ulong)0x4000) {
					return ((short)value >= 0 ? 3 : 5);
				}
				return 2;
			}
			return 1;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int LengthStructShort(short value)
		{
			// Rebuilt from native code (token 0x06000BE6, RVA 0x2539114)
			if ((ulong)(value & 0xFFFF) >= (ulong)0x80) {
				if ((ulong)(value & 0xFFFF) >= (ulong)0x4000) {
					return ((short)value >= 0 ? 3 : 5);
				}
				return 2;
			}
			return 1;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Obsolete("Use WriteStream#LengthStructUInt")]
		public static int LengthUInt(uint value)
		{
			// Rebuilt from native code (token 0x06000BE7, RVA 0x2539150)
			if ((ulong)value >= (ulong)0x80) {
				if ((ulong)value >= (ulong)0x4000) {
					if ((ulong)value >= (ulong)0x200000) {
						return ((value >> 28) != 0 ? 5 : 4);
					}
					return 3;
				}
				return 2;
			}
			return 1;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int LengthStructUInt(uint value)
		{
			// Rebuilt from native code (token 0x06000BE8, RVA 0x2539194)
			if ((ulong)value >= (ulong)0x80) {
				if ((ulong)value >= (ulong)0x4000) {
					if ((ulong)value >= (ulong)0x200000) {
						return ((value >> 28) != 0 ? 5 : 4);
					}
					return 3;
				}
				return 2;
			}
			return 1;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Obsolete("Use WriteStream#LengthStructInt")]
		public static int LengthInt(int value)
		{
			// Rebuilt from native code (token 0x06000BE9, RVA 0x25391D8)
			if ((ulong)value >= (ulong)0x80) {
				if ((ulong)value >= (ulong)0x4000) {
					if ((ulong)value >= (ulong)0x200000) {
						return ((int)((uint)value >> 28) != 0 ? 5 : 4);
					}
					return 3;
				}
				return 2;
			}
			return 1;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int LengthStructInt(int value)
		{
			// Rebuilt from native code (token 0x06000BEA, RVA 0x253921C)
			if ((ulong)value >= (ulong)0x80) {
				if ((ulong)value >= (ulong)0x4000) {
					if ((ulong)value >= (ulong)0x200000) {
						return ((int)((uint)value >> 28) != 0 ? 5 : 4);
					}
					return 3;
				}
				return 2;
			}
			return 1;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int LengthStructULong(ulong value)
		{
			// Rebuilt from native code (token 0x06000BEB, RVA 0x2539260)
			return global::Normal.Realtime.Serialization.WriteStream.WriteRawVarint64Length(value);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int LengthStructLong(long value)
		{
			// Rebuilt from native code (token 0x06000BEC, RVA 0x2539264)
			return global::Normal.Realtime.Serialization.WriteStream.WriteRawVarint64Length((ulong)value);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Obsolete("Use WriteStream#LengthStructFloat")]
		public static int LengthFloat(float value)
		{
			// Rebuilt from native code (token 0x06000BED, RVA 0x2539268)
			return 4;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int LengthStructFloat(float value)
		{
			// Rebuilt from native code (token 0x06000BEE, RVA 0x2539270)
			return 4;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Obsolete("Use WriteStream#LengthStructDouble")]
		public static int LengthDouble(double value)
		{
			// Rebuilt from native code (token 0x06000BEF, RVA 0x2539278)
			return 8;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int LengthStructDouble(double value)
		{
			// Rebuilt from native code (token 0x06000BF0, RVA 0x2539280)
			return 8;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Obsolete("Use WriteStream#LengthStructString")]
		public static int LengthString(string value)
		{
			// Rebuilt from native code (token 0x06000BF1, RVA 0x2539288)
			return global::Normal.Realtime.Serialization.WriteStream.WriteRawStringLength(value);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int LengthStructString(string value)
		{
			// Rebuilt from native code (token 0x06000BF2, RVA 0x253928C)
			return global::Normal.Realtime.Serialization.WriteStream.WriteRawStringLength(value);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Obsolete("Use WriteStream#LengthStructBytes")]
		public static int LengthBytes(byte[] value)
		{
			// Rebuilt from native code (token 0x06000BF3, RVA 0x2539290)
			int length;
			int length2;
			int num;
			if (value == null) {
				length = 0;
			} else if ((ulong)value.Length < (ulong)0x80) {
				length = value.Length;
			} else {
				if ((ulong)value.Length >= (ulong)0x4000) {
					if ((ulong)value.Length >= (ulong)0x200000) {
						length2 = value.Length;
						num = ((int)((uint)value.Length >> 28) != 0 ? 5 : 4);
						return num + length2;
					}
					length2 = value.Length;
					num = 3;
					return num + length2;
				}
				length2 = value.Length;
				num = 2;
				return num + length2;
			}
			length2 = length;
			num = 1;
			return num + length2;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int LengthStructBytes(byte[] value)
		{
			// Rebuilt from native code (token 0x06000BF4, RVA 0x25392E4)
			int length;
			int length2;
			int num;
			if (value == null) {
				length = 0;
			} else if ((ulong)value.Length < (ulong)0x80) {
				length = value.Length;
			} else {
				if ((ulong)value.Length >= (ulong)0x4000) {
					if ((ulong)value.Length >= (ulong)0x200000) {
						length2 = value.Length;
						num = ((int)((uint)value.Length >> 28) != 0 ? 5 : 4);
						return num + length2;
					}
					length2 = value.Length;
					num = 3;
					return num + length2;
				}
				length2 = value.Length;
				num = 2;
				return num + length2;
			}
			length2 = length;
			num = 1;
			return num + length2;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Obsolete("Use WriteStream#LengthStructVarint32")]
		private static int LengthVarint32(uint value)
		{
			// Rebuilt from native code (token 0x06000BF5, RVA 0x2539338)
			if ((ulong)value >= (ulong)0x80) {
				if ((ulong)value >= (ulong)0x4000) {
					if ((ulong)value >= (ulong)0x200000) {
						return ((value >> 28) != 0 ? 5 : 4);
					}
					return 3;
				}
				return 2;
			}
			return 1;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static int LengthStructVarint32(uint value)
		{
			// Rebuilt from native code (token 0x06000BF6, RVA 0x253937C)
			if ((ulong)value >= (ulong)0x80) {
				if ((ulong)value >= (ulong)0x4000) {
					if ((ulong)value >= (ulong)0x200000) {
						return ((value >> 28) != 0 ? 5 : 4);
					}
					return 3;
				}
				return 2;
			}
			return 1;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static int LengthStructVarint64(ulong value)
		{
			// Rebuilt from native code (token 0x06000BF7, RVA 0x25393C0)
			return global::Normal.Realtime.Serialization.WriteStream.WriteRawVarint64Length(value);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int LengthPropertyHeader(in PropertyHeader header)
		{
			// Rebuilt from native code (token 0x06000BF8, RVA 0x25393C4)
			if ((ulong)((int)header.propertyWireType | (header.propertyID << 3)) >= (ulong)0x80) {
				if ((ulong)((int)header.propertyWireType | (header.propertyID << 3)) >= (ulong)0x4000) {
					if ((ulong)((int)header.propertyWireType | (header.propertyID << 3)) >= (ulong)0x200000) {
						return ((int)((uint)((int)header.propertyWireType | (header.propertyID << 3)) >> 28) != 0 ? 5 : 4);
					}
					return 3;
				}
				return 2;
			}
			return 1;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Obsolete("Use WriteStream#WriteStructBool")]
		public void WriteBool(bool value)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void WriteStructBool(bool value)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Obsolete("Use WriteStream#WriteStructByte")]
		public void WriteByte(byte value)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void WriteStructByte(byte value)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Obsolete("Use WriteStream#WriteStructSByte")]
		public void WriteSByte(sbyte value)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void WriteStructSByte(sbyte value)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Obsolete("Use WriteStream#WriteStructUShort")]
		public void WriteUShort(ushort value)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void WriteStructUShort(ushort value)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Obsolete("Use WriteStream#WriteStructShort")]
		public void WriteShort(short value)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void WriteStructShort(short value)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Obsolete("Use WriteStream#WriteStructUInt")]
		public void WriteUInt(uint value)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void WriteStructUInt(uint value)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Obsolete("Use WriteStream#WriteStructInt")]
		public void WriteInt(int value)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void WriteStructInt(int value)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void WriteStructULong(ulong value)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void WriteStructLong(long value)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Obsolete("Use WriteStream#WriteStructInt")]
		public void WriteFloat(float value)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void WriteStructFloat(float value)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Obsolete("Use WriteStream#WriteStructDouble")]
		public void WriteDouble(double value)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void WriteStructDouble(double value)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Obsolete("Use WriteStream#WriteStructString")]
		public void WriteString(string value)
		{
			// Rebuilt from native code (token 0x06000C0D, RVA 0x253966C)
			WriteRawString(value);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void WriteStructString(string value)
		{
			// Rebuilt from native code (token 0x06000C0E, RVA 0x2539670)
			WriteRawString(value);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Obsolete("Use WriteStream#WriteStructBytes")]
		public void WriteBytes(byte[] value)
		{
			// Rebuilt from native code (token 0x06000C0F, RVA 0x2539674)
			WriteRawBytes(value);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void WriteStructBytes(byte[] value)
		{
			// Rebuilt from native code (token 0x06000C10, RVA 0x2539678)
			WriteRawBytes(value);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void WritePropertyHeader(in PropertyHeader header)
		{
			// Rebuilt from native code (token 0x06000C11, RVA 0x253967C)
			WriteRawPropertyKey(header.propertyID, header.propertyWireType);
		}
	}
}
