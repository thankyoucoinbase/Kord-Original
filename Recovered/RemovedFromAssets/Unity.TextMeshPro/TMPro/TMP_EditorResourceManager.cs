using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace TMPro
{
	public class TMP_EditorResourceManager
	{
		private static TMP_EditorResourceManager s_Instance;

		private readonly List<UnityEngine.Object> m_ObjectUpdateQueue = new List<UnityEngine.Object>();

		private HashSet<int> m_ObjectUpdateQueueLookup = new HashSet<int>();

		private readonly List<UnityEngine.Object> m_ObjectReImportQueue = new List<UnityEngine.Object>();

		private HashSet<int> m_ObjectReImportQueueLookup = new HashSet<int>();

		private readonly List<TMP_FontAsset> m_FontAssetDefinitionRefreshQueue = new List<TMP_FontAsset>();

		private HashSet<int> m_FontAssetDefinitionRefreshQueueLookup = new HashSet<int>();

		public static TMP_EditorResourceManager instance
		{
			get
			{
				if (s_Instance == null)
				{
					s_Instance = new TMP_EditorResourceManager();
				}
				return s_Instance;
			}
		}

		private TMP_EditorResourceManager()
		{
			Camera.onPostRender = (Camera.CameraCallback)Delegate.Combine(Camera.onPostRender, new Camera.CameraCallback(OnCameraPostRender));
			Canvas.willRenderCanvases += OnPreRenderCanvases;
		}

		private void OnCameraPostRender(Camera cam)
		{
			if (cam.cameraType == CameraType.SceneView)
			{
				DoPostRenderUpdates();
			}
		}

		private void OnPreRenderCanvases()
		{
			DoPreRenderUpdates();
		}

		internal static void RegisterResourceForReimport(UnityEngine.Object obj)
		{
			instance.InternalRegisterResourceForReimport(obj);
		}

		private void InternalRegisterResourceForReimport(UnityEngine.Object obj)
		{
			int instanceID = obj.GetInstanceID();
			if (!m_ObjectReImportQueueLookup.Contains(instanceID))
			{
				m_ObjectReImportQueueLookup.Add(instanceID);
				m_ObjectReImportQueue.Add(obj);
			}
		}

		internal static void RegisterResourceForUpdate(UnityEngine.Object obj)
		{
			instance.InternalRegisterResourceForUpdate(obj);
		}

		private void InternalRegisterResourceForUpdate(UnityEngine.Object obj)
		{
			int instanceID = obj.GetInstanceID();
			if (!m_ObjectUpdateQueueLookup.Contains(instanceID))
			{
				m_ObjectUpdateQueueLookup.Add(instanceID);
				m_ObjectUpdateQueue.Add(obj);
			}
		}

		internal static void RegisterFontAssetForDefinitionRefresh(TMP_FontAsset fontAsset)
		{
			instance.InternalRegisterFontAssetForDefinitionRefresh(fontAsset);
		}

		private void InternalRegisterFontAssetForDefinitionRefresh(TMP_FontAsset fontAsset)
		{
			int instanceID = fontAsset.GetInstanceID();
			if (!m_FontAssetDefinitionRefreshQueueLookup.Contains(instanceID))
			{
				m_FontAssetDefinitionRefreshQueueLookup.Add(instanceID);
				m_FontAssetDefinitionRefreshQueue.Add(fontAsset);
			}
		}

		private void DoPostRenderUpdates()
		{
			int count = m_ObjectUpdateQueue.Count;
			for (int i = 0; i < count; i++)
			{
				UnityEngine.Object obj = m_ObjectUpdateQueue[i];
				if (obj != null)
				{
					EditorUtility.SetDirty(obj);
				}
			}
			if (count > 0)
			{
				m_ObjectUpdateQueue.Clear();
				m_ObjectUpdateQueueLookup.Clear();
			}
			int count2 = m_ObjectReImportQueue.Count;
			for (int j = 0; j < count2; j++)
			{
				UnityEngine.Object obj2 = m_ObjectReImportQueue[j];
				if (obj2 != null)
				{
					AssetDatabase.ImportAsset(AssetDatabase.GetAssetPath(obj2));
				}
			}
			if (count2 > 0)
			{
				m_ObjectReImportQueue.Clear();
				m_ObjectReImportQueueLookup.Clear();
			}
		}

		private void DoPreRenderUpdates()
		{
			for (int i = 0; i < m_FontAssetDefinitionRefreshQueue.Count; i++)
			{
				TMP_FontAsset tMP_FontAsset = m_FontAssetDefinitionRefreshQueue[i];
				if (tMP_FontAsset != null)
				{
					tMP_FontAsset.ReadFontAssetDefinition();
					TMPro_EventManager.ON_FONT_PROPERTY_CHANGED(isChanged: true, tMP_FontAsset);
				}
			}
			if (m_FontAssetDefinitionRefreshQueue.Count > 0)
			{
				m_FontAssetDefinitionRefreshQueue.Clear();
				m_FontAssetDefinitionRefreshQueueLookup.Clear();
			}
		}
	}
}
