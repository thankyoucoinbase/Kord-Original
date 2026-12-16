using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace TMPro
{
	[Serializable]
	public class TMP_PackageResourceImporter
	{
		private bool m_EssentialResourcesImported;

		private bool m_ExamplesAndExtrasResourcesImported;

		internal bool m_IsImportingExamples;

		public void OnDestroy()
		{
		}

		public void OnGUI()
		{
			m_EssentialResourcesImported = File.Exists("Assets/TextMesh Pro/Resources/TMP Settings.asset");
			m_ExamplesAndExtrasResourcesImported = Directory.Exists("Assets/TextMesh Pro/Examples & Extras");
			GUILayout.BeginVertical();
			GUILayout.BeginVertical(EditorStyles.helpBox);
			GUILayout.Label("TMP Essentials", EditorStyles.boldLabel);
			GUILayout.Label("This appears to be the first time you access TextMesh Pro, as such we need to add resources to your project that are essential for using TextMesh Pro. These new resources will be placed at the root of your project in the \"TextMesh Pro\" folder.", new GUIStyle(EditorStyles.label)
			{
				wordWrap = true
			});
			GUILayout.Space(5f);
			GUI.enabled = !m_EssentialResourcesImported;
			if (GUILayout.Button("Import TMP Essentials"))
			{
				AssetDatabase.importPackageCompleted += ImportCallback;
				AssetDatabase.ImportPackage(GetPackageFullPath() + "/Package Resources/TMP Essential Resources.unitypackage", interactive: false);
			}
			GUILayout.Space(5f);
			GUI.enabled = true;
			GUILayout.EndVertical();
			GUILayout.BeginVertical(EditorStyles.helpBox);
			GUILayout.Label("TMP Examples & Extras", EditorStyles.boldLabel);
			GUILayout.Label("The Examples & Extras package contains addition resources and examples that will make discovering and learning about TextMesh Pro's powerful features easier. These additional resources will be placed in the same folder as the TMP essential resources.", new GUIStyle(EditorStyles.label)
			{
				wordWrap = true
			});
			GUILayout.Space(5f);
			GUI.enabled = m_EssentialResourcesImported && !m_ExamplesAndExtrasResourcesImported;
			if (GUILayout.Button("Import TMP Examples & Extras"))
			{
				m_IsImportingExamples = true;
				AssetDatabase.ImportPackage(GetPackageFullPath() + "/Package Resources/TMP Examples & Extras.unitypackage", interactive: false);
			}
			GUILayout.Space(5f);
			GUI.enabled = true;
			GUILayout.EndVertical();
			GUILayout.EndVertical();
			GUILayout.Space(5f);
		}

		internal void RegisterResourceImportCallback()
		{
			AssetDatabase.importPackageCompleted += ImportCallback;
		}

		private void ImportCallback(string packageName)
		{
			if (packageName == "TMP Essential Resources")
			{
				m_EssentialResourcesImported = true;
				TMPro_EventManager.ON_RESOURCES_LOADED();
				SettingsService.NotifySettingsProviderChanged();
			}
			else if (packageName == "TMP Examples & Extras")
			{
				m_ExamplesAndExtrasResourcesImported = true;
				m_IsImportingExamples = false;
			}
			Debug.Log("[" + packageName + "] have been imported.");
			AssetDatabase.importPackageCompleted -= ImportCallback;
		}

		private static string GetPackageFullPath()
		{
			string fullPath = Path.GetFullPath("Packages/com.unity.textmeshpro");
			if (Directory.Exists(fullPath))
			{
				return fullPath;
			}
			fullPath = Path.GetFullPath("Assets/..");
			if (Directory.Exists(fullPath))
			{
				if (Directory.Exists(fullPath + "/Assets/Packages/com.unity.TextMeshPro/Editor Resources"))
				{
					return fullPath + "/Assets/Packages/com.unity.TextMeshPro";
				}
				if (Directory.Exists(fullPath + "/Assets/TextMesh Pro/Editor Resources"))
				{
					return fullPath + "/Assets/TextMesh Pro";
				}
				string text = ValidateLocation(Directory.GetDirectories(fullPath, "TextMesh Pro", SearchOption.AllDirectories), fullPath);
				if (text != null)
				{
					return fullPath + text;
				}
			}
			return null;
		}

		private static string ValidateLocation(string[] paths, string projectPath)
		{
			for (int i = 0; i < paths.Length; i++)
			{
				if (Directory.Exists(paths[i] + "/Editor Resources"))
				{
					return paths[i].Replace(projectPath, "").TrimStart('\\', '/');
				}
			}
			return null;
		}

		public static void ImportResources(bool importEssentials, bool importExamples, bool interactive)
		{
			string packageFullPath = GetPackageFullPath();
			if (importEssentials)
			{
				AssetDatabase.ImportPackage(packageFullPath + "/Package Resources/TMP Essential Resources.unitypackage", interactive);
			}
			if (importExamples)
			{
				AssetDatabase.ImportPackage(packageFullPath + "/Package Resources/TMP Examples & Extras.unitypackage", interactive);
			}
		}
	}
}
