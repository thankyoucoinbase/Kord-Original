using Normal.Utility;
using UnityEngine;

namespace Normal
{
	public class NormcoreProjectSettings : ScriptableObject
	{
		[SerializeField]
		private NormcoreLogLevel _logLevel;

		[SerializeField]
		private bool _disableWelcomeMessage;

		[SerializeField]
		private bool _allowChangingEasySyncPropertyIDs;

		[SerializeField]
		private bool _disableForceRunInBackground;

		[SerializeField]
		private bool _preserveEasySyncBuildFiles;

		internal const string __assetNameWithoutExtension = "NormcoreProjectSettings";

		internal static readonly string __assetName;

		internal static readonly string __runtimeResourcesPath;

		private static readonly string __filePath;

		private static NormcoreProjectSettings __instance;

		public static NormcoreLogLevel logLevel
		{
			get
			{
				return NormcoreLogLevel.Debug;
			}
			set
			{
			}
		}

		internal static NormcoreProjectSettings GetInstance()
		{
			// Rebuilt from native code (token 0x0600000F, RVA 0x24C7CC8)
			if (global::Normal.NormcoreProjectSettings.__instance == null) {
				global::Normal.NormcoreProjectSettings.__instance = global::Normal.NormcoreProjectSettings.Load();
			}
			if (global::Normal.NormcoreProjectSettings.__instance == null) {
				global::Normal.NormcoreProjectSettings.__instance = global::Normal.NormcoreProjectSettings.CreateInstance();
			}
			return global::Normal.NormcoreProjectSettings.__instance;
		}

		private static NormcoreProjectSettings Load()
		{
			// Rebuilt from native code (token 0x06000010, RVA 0x24C7E14)
			return UnityEngine.Resources.Load<global::Normal.NormcoreProjectSettings>(global::Normal.NormcoreProjectSettings.__runtimeResourcesPath + "/NormcoreProjectSettings");
		}

		private static NormcoreProjectSettings CreateInstance()
		{
			return null;
		}

		internal static bool IsPersistent()
		{
			// Rebuilt from native code (token 0x06000012, RVA 0x24C7F04)
			return global::Normal.NormcoreProjectSettings.Load() != null;
		}

		public NormcoreProjectSettings()
		{
			// Rebuilt from native code (token 0x06000015, RVA 0x24C8048)
			_logLevel = global::Normal.Utility.NormcoreLogLevel.Error;
		}

		static NormcoreProjectSettings()
		{
			// Rebuilt from native code (token 0x06000016, RVA 0x24C8058)
			global::Normal.NormcoreProjectSettings.__assetName = "NormcoreProjectSettings.asset";
			global::Normal.NormcoreProjectSettings.__runtimeResourcesPath = "NormcoreProjectSettings";
			global::Normal.NormcoreProjectSettings.__filePath = "ProjectSettings/" + global::Normal.NormcoreProjectSettings.__assetName;
		}
	}
}
