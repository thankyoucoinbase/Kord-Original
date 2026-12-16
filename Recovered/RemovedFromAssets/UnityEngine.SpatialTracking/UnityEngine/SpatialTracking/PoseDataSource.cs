using System.Collections.Generic;
using UnityEngine.XR;

namespace UnityEngine.SpatialTracking
{
	public static class PoseDataSource
	{
		internal static List<XRNodeState> nodeStates;

		internal static PoseDataFlags GetNodePoseData(XRNode node, out Pose resultPose)
		{
			resultPose = default;
			return PoseDataFlags.NoData;
		}

		public static bool TryGetDataFromSource(TrackedPoseDriver.TrackedPose poseSource, out Pose resultPose)
		{
			resultPose = default;
			return false;
		}

		public static PoseDataFlags GetDataFromSource(TrackedPoseDriver.TrackedPose poseSource, out Pose resultPose)
		{
			resultPose = default;
			return PoseDataFlags.NoData;
		}
	}
}
