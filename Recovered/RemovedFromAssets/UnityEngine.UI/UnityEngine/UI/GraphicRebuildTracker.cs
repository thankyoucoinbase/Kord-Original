using UnityEngine.UI.Collections;

namespace UnityEngine.UI
{
	public static class GraphicRebuildTracker
	{
		private static IndexedSet<Graphic> m_Tracked = new IndexedSet<Graphic>();

		private static bool s_Initialized;

		public static void TrackGraphic(Graphic g)
		{
			if (!s_Initialized)
			{
				CanvasRenderer.onRequestRebuild += OnRebuildRequested;
				s_Initialized = true;
			}
			m_Tracked.AddUnique(g);
		}

		public static void UnTrackGraphic(Graphic g)
		{
			m_Tracked.Remove(g);
		}

		public static void DisableTrackGraphic(Graphic g)
		{
			m_Tracked.DisableItem(g);
		}

		private static void OnRebuildRequested()
		{
			StencilMaterial.ClearAll();
			for (int i = 0; i < m_Tracked.Count; i++)
			{
				m_Tracked[i].OnRebuildRequested();
			}
		}
	}
}
