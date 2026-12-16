using UnityEditor;
using UnityEngine;

namespace TMPro
{
	public class TMP_PackageResourceImporterWindow : EditorWindow
	{
		[SerializeField]
		private TMP_PackageResourceImporter m_ResourceImporter;

		private static TMP_PackageResourceImporterWindow m_ImporterWindow;

		public static void ShowPackageImporterWindow()
		{
			if (m_ImporterWindow == null)
			{
				m_ImporterWindow = EditorWindow.GetWindow<TMP_PackageResourceImporterWindow>();
				m_ImporterWindow.titleContent = new GUIContent("TMP Importer");
				m_ImporterWindow.Focus();
			}
		}

		private void OnEnable()
		{
			SetEditorWindowSize();
			if (m_ResourceImporter == null)
			{
				m_ResourceImporter = new TMP_PackageResourceImporter();
			}
			if (m_ResourceImporter.m_IsImportingExamples)
			{
				m_ResourceImporter.RegisterResourceImportCallback();
			}
		}

		private void OnDestroy()
		{
			m_ResourceImporter.OnDestroy();
		}

		private void OnGUI()
		{
			m_ResourceImporter.OnGUI();
		}

		private void OnInspectorUpdate()
		{
			Repaint();
		}

		private void SetEditorWindowSize()
		{
			Vector2 vector = (minSize = new Vector2(640f, 210f));
			maxSize = vector;
		}
	}
}
