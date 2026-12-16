using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine.Serialization;
using UnityEngine.XR.OpenXR.Features;

namespace UnityEngine.XR.OpenXR
{
	[Serializable]
	public class OpenXRSettings : ScriptableObject
	{
		public enum RenderMode
		{
			MultiPass = 0,
			SinglePassInstanced = 1
		}

		public enum DepthSubmissionMode
		{
			None = 0,
			Depth16Bit = 1,
			Depth24Bit = 2
		}

		public enum BackendFovationApi : byte
		{
			Legacy = 0,
			SRPFoveation = 1
		}

		[SerializeField]
		[HideInInspector]
		[FormerlySerializedAs("extensions")]
		internal OpenXRFeature[] features;

		[SerializeField]
		private RenderMode m_renderMode;

		[SerializeField]
		private DepthSubmissionMode m_depthSubmissionMode;

		[SerializeField]
		private bool m_optimizeBufferDiscards;

		[SerializeField]
		private bool m_symmetricProjection;

		private const string LibraryName = "UnityOpenXR";

		private static OpenXRSettings s_RuntimeInstance;

		public int featureCount => 0;

		public RenderMode renderMode
		{
			get
			{
				return RenderMode.MultiPass;
			}
			set
			{
			}
		}

		public DepthSubmissionMode depthSubmissionMode
		{
			get
			{
				return DepthSubmissionMode.None;
			}
			set
			{
			}
		}

		public bool optimizeBufferDiscards
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool symmetricProjection
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public BackendFovationApi foveatedRenderingApi => BackendFovationApi.Legacy;

		public static OpenXRSettings ActiveBuildTargetInstance => null;

		public static OpenXRSettings Instance => null;

		public static bool AllowRecentering => false;

		public static float FloorOffset => 0f;

		public TFeature GetFeature<TFeature>() where TFeature : OpenXRFeature
		{
			return null;
		}

		public OpenXRFeature GetFeature(Type featureType)
		{
			return null;
		}

		public OpenXRFeature[] GetFeatures<TFeature>()
		{
			return null;
		}

		public OpenXRFeature[] GetFeatures(Type featureType)
		{
			return null;
		}

		public int GetFeatures<TFeature>(List<TFeature> featuresOut) where TFeature : OpenXRFeature
		{
			return 0;
		}

		public int GetFeatures(Type featureType, List<OpenXRFeature> featuresOut)
		{
			return 0;
		}

		public OpenXRFeature[] GetFeatures()
		{
			return null;
		}

		public int GetFeatures(List<OpenXRFeature> featuresOut)
		{
			return 0;
		}

		private void ApplyRenderSettings()
		{
		}

		[PreserveSig]
		private static extern void Internal_SetRenderMode(RenderMode renderMode);

		[PreserveSig]
		private static extern RenderMode Internal_GetRenderMode();

		[PreserveSig]
		private static extern void Internal_SetDepthSubmissionMode(DepthSubmissionMode depthSubmissionMode);

		[PreserveSig]
		private static extern DepthSubmissionMode Internal_GetDepthSubmissionMode();

		[PreserveSig]
		private static extern void Internal_SetSymmetricProjection(bool enabled);

		[PreserveSig]
		private static extern void Internal_SetOptimizeBufferDiscards(bool enabled);

		[PreserveSig]
		private static extern void Internal_SetUsedFoveatedRenderingApi(BackendFovationApi api);

		[PreserveSig]
		internal static extern BackendFovationApi Internal_GetUsedFoveatedRenderingApi();

		private void Awake()
		{
		}

		internal void ApplySettings()
		{
		}

		private static OpenXRSettings GetInstance(bool useActiveBuildTarget)
		{
			return null;
		}

		public static void SetAllowRecentering(bool allowRecentering, float floorOffset = 1.5f)
		{
		}

		public static void RefreshRecenterSpace()
		{
		}

		[PreserveSig]
		private static extern void Internal_SetAllowRecentering(bool active, float height);

		[PreserveSig]
		private static extern void Internal_RegenerateTrackingOrigin();

		[PreserveSig]
		private static extern bool Internal_GetAllowRecentering();

		[PreserveSig]
		private static extern float Internal_GetFloorOffset();
	}
}
