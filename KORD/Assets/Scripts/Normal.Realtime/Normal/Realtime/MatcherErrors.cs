using System.Collections.Generic;
using Newtonsoft.Json;
using Normal.Realtime.Native;

namespace Normal.Realtime
{
	internal static class MatcherErrors
	{
		private static class ErrorCode
		{
			public const string ClientParseError = "CLIENT_PARSE_ERROR";

			public const string LegacyMatcherError = "LEGACY_MATCHER_ERROR";

			public const string RoomNameEmpty = "ROOM_NAME_EMPTY";

			public const string RoomNameInvalidLength = "ROOM_NAME_INVALID_LENGTH";

			public const string QuickmatchRoomGroupNameEmpty = "QUICKMATCH_ROOM_GROUP_NAME_EMPTY";

			public const string QuickmatchRoomGroupNameInvalidLength = "QUICKMATCH_ROOM_GROUP_NAME_INVALID_LENGTH";

			public const string QuickmatchRoomGroupNameFormatInvalid = "QUICKMATCH_ROOM_GROUP_NAME_FORMAT_INVALID";

			public const string QuickmatchRoomCodeEmpty = "QUICKMATCH_ROOM_CODE_EMPTY";

			public const string QuickmatchRoomCodeInvalidLength = "QUICKMATCH_ROOM_CODE_INVALID_LENGTH";

			public const string QuickmatchRoomCodeFormatInvalid = "QUICKMATCH_ROOM_CODE_FORMAT_INVALID";

			public const string QuickmatchCapacityInvalid = "QUICKMATCH_CAPACITY_INVALID";

			public const string AppKeyEmpty = "APP_KEY_EMPTY";

			public const string RoomServerOptionsInvalid = "ROOM_SERVER_OPTIONS_INVALID";

			public const string AppNotFound = "APP_NOT_FOUND";

			public const string AppDisabled = "APP_DISABLED";

			public const string AppPaused = "APP_PAUSED";

			public const string AppInvalidEntitlement = "APP_INVALID_ENTITLEMENT";

			public const string RateLimit = "RATE_LIMIT";

			public const string ClientServerVersionMismatch = "CLIENT_SERVER_VERSION_MISMATCH";

			public const string WebhookRejectedRequest = "WEBHOOK_REJECTED_REQUEST";

			public const string QuickmatchRoomNotFound = "QUICKMATCH_ROOM_NOT_FOUND";

			public const string QuickmatchRoomFull = "QUICKMATCH_ROOM_FULL";

			public const string InternalServerError = "INTERNAL_SERVER_ERROR";

			public const string BadRequest = "BAD_REQUEST";
		}

		[JsonObject]
		private struct RoomNameLengthData
		{
			public int length;
		}

		[JsonObject]
		private struct QuickmatchRoomGroupNameInvalidLengthData
		{
			public int length;
		}

		[JsonObject]
		private struct QuickmatchRoomGroupNameFormatInvalidData
		{
			public string reason;
		}

		[JsonObject]
		private struct QuickmatchRoomCodeInvalidLengthData
		{
			public int length;
		}

		[JsonObject]
		private struct QuickmatchRoomCodeFormatInvalidData
		{
			public string roomCode;
		}

		[JsonObject]
		private struct QuickmatchCapacityInvalidData
		{
			public int roomSize;
		}

		[JsonObject]
		private struct RoomServerOptionsInvalidData
		{
			[JsonObject]
			public struct ValidationError
			{
				public string field;

				public string error;
			}

			public List<ValidationError> validationErrors;
		}

		[JsonObject]
		private struct AppDisabledData
		{
			public string reason;
		}

		[JsonObject]
		private struct ApplicationEntitlementData
		{
			public string appKey;

			public string feature;

			public string reason;
		}

		[JsonObject]
		private struct ClientServerVersionMismatchData
		{
			public string clientVersion;

			public string serverVersion;
		}

		[JsonObject]
		private struct WebhookRejectedRequestData
		{
			public string errorMessage;

			public string errorContext;
		}

		[JsonObject]
		private struct QuickmatchRoomNotFoundData
		{
			public string roomName;
		}

		[JsonObject]
		private struct BadRequestData
		{
			public string reason;
		}

		public static MatcherErrorException GetExceptionForError(RequestErrorBridged error)
		{
			return null;
		}

		private static bool TryParseRequestErrorData<T>(RequestErrorBridged error, out T data) where T : struct
		{
			// Rebuilt from native code (token 0x060005C8, RVA 0x17622C4)
			bool flag = false;
			if (!System.String.IsNullOrEmpty(error.data)) {
				try {
					data = JsonConvert.DeserializeObject<T>(error.data);
					flag = true;
					return flag;
				} catch (System.Exception exception) {
					UnityEngine.Debug.LogException(exception);
					data = default;
					flag = false;
					return flag;
				}
			}
			data = default;
			flag = false;
			return flag;
		}
	}
}
