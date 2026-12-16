using System.Collections.Generic;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.XR;
using UnityEngine.Scripting;
using UnityEngine.XR.OpenXR.Input;

namespace UnityEngine.XR.OpenXR.Features.Interactions
{
	public class HandCommonPosesInteraction : OpenXRInteractionFeature
	{
		[InputControlLayout(displayName = "Hand Interaction Poses (OpenXR)", commonUsages = new string[] { "LeftHand", "RightHand" }, isGenericTypeOfDevice = true)]
		[Preserve]
		public class HandInteractionPoses : OpenXRDevice
		{
			[InputControl(offset = 0u, aliases = new string[] { "device", "gripPose" }, usage = "Device")]
			[Preserve]
			public UnityEngine.InputSystem.XR.PoseControl devicePose { get; private set; }

			[InputControl(offset = 0u, alias = "aimPose", usage = "Pointer")]
			[Preserve]
			public UnityEngine.InputSystem.XR.PoseControl pointer { get; private set; }

			[InputControl(offset = 0u)]
			[Preserve]
			public UnityEngine.InputSystem.XR.PoseControl pokePose { get; private set; }

			[InputControl(offset = 0u)]
			[Preserve]
			public UnityEngine.InputSystem.XR.PoseControl pinchPose { get; private set; }

			protected override void FinishSetup()
			{
			}
		}

		public const string featureId = "com.unity.openxr.feature.input.handinteractionposes";

		public const string profile = "/interaction_profiles/unity/hand_interaction_poses";

		public const string grip = "/input/grip/pose";

		public const string aim = "/input/aim/pose";

		public const string poke = "/input/poke_ext/pose";

		public const string pinch = "/input/pinch_ext/pose";

		private const string kDeviceLocalizedName = "Hand Interaction Poses OpenXR";

		public const string extensionString = "XR_EXT_hand_interaction";

		internal override bool IsAdditive => false;

		protected internal override bool OnInstanceCreate(ulong instance)
		{
			return false;
		}

		protected override void RegisterDeviceLayout()
		{
		}

		protected override void UnregisterDeviceLayout()
		{
		}

		protected override InteractionProfileType GetInteractionProfileType()
		{
			return InteractionProfileType.Device;
		}

		protected override string GetDeviceLayoutName()
		{
			return null;
		}

		protected override void RegisterActionMapsWithRuntime()
		{
		}

		internal override void AddAdditiveActions(List<ActionMapConfig> actionMaps, ActionMapConfig additiveMap)
		{
		}
	}
}
