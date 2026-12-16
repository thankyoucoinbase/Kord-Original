using System.IO;

namespace Normal.Realtime.Serialization
{
	public class BufferAnalyzer
	{
		public uint recursionLevelLimit;

		private uint _recursionLevel;

		private ReadBuffer _buffer;

		private StringWriter _stringWriter;

		private int _currentModelEndPosition;

		private uint _lastCollectionTypeID;

		public string AnalyzeBuffer(ReadBuffer buffer, bool readUpdateID, bool readPacketTime = true)
		{
			return null;
		}

		private void ReadRawModel()
		{
		}

		private bool ReadNextPropertyID()
		{
			return false;
		}

		private void ReadRawPropertyKey(out uint propertyID, out Serialization.WireType wireType)
		{
			propertyID = default;
			wireType = default;
		}

		private static string GetIndentStringForLevel(int level)
		{
			// Rebuilt from native code (token 0x060009DB, RVA 0x252FF14)
			if (level < 1) {
				return "";
			}
			string text;
			string text2;
			if (level == 1) {
				text = "";
			} else {
				var text3 = "";
				var local = level - 1;
				while (true) {
					text2 = text3 + "  ";
					if (local != 1) {
						text3 = text2;
						local = local - 1;
						continue;
					}
					break;
				}
				text = text2;
			}
			return text + "- ";
		}

		public BufferAnalyzer()
		{
			// Rebuilt from native code (token 0x060009DC, RVA 0x2530CA0)
			recursionLevelLimit = 64;
		}
	}
}
