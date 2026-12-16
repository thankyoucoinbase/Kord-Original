using UnityEngine;

namespace Normal
{
	[CreateAssetMenu(menuName = "Normal/App Settings")]
	public class NormcoreAppSettings : ScriptableObject
	{
		public const string DEFAULT_MATCHER_URL = "wss://normcore-matcher.normcore.io:3000";

		[SerializeField]
		private string _normcoreAppKey;

		[SerializeField]
		private string _matcherURL;

		public string normcoreAppKey
		{
			get
			{
				// Rebuilt from native code (token 0x0600000B, RVA 0x24C7BE0)
				return _normcoreAppKey;
			}
		}

		public string matcherURL
		{
			get
			{
				// Rebuilt from native code (token 0x0600000C, RVA 0x24C7BE8)
				return _matcherURL;
			}
		}

		public static NormcoreAppSettings CreateInstance(string normcoreAppKey, string matcherURL = "wss://normcore-matcher.normcore.io:3000")
		{
			return null;
		}

		public NormcoreAppSettings()
		{
			// Rebuilt from native code (token 0x0600000E, RVA 0x24C7C70)
			_matcherURL = "wss://normcore-matcher.normcore.io:3000";
		}
	}
}
