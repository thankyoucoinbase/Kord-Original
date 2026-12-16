using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.XR;
using UnityEngine.Scripting;
using UnityEngine.XR.OpenXR.Input;

namespace UnityEngine.XR.OpenXR.Features.Interactions
{
	public class KHRSimpleControllerProfile : OpenXRInteractionFeature
	{
		[InputControlLayout(displayName = "Khronos Simple Controller (OpenXR)", commonUsages = new string[] { "LeftHand", "RightHand" })]
		[Preserve]
		public class KHRSimpleController : XRControllerWithRumble
		{
			[Preserve]
			[InputControl(aliases = new string[] { "Secondary", "selectbutton" }, usage = "PrimaryButton")]
			public ButtonControl select { get; private set; }

			[Preserve]
			[InputControl(aliases = new string[] { "Primary", "menubutton" }, usage = "MenuButton")]
			public ButtonControl menu { get; private set; }

			[Preserve]
			[InputControl(offset = 0u, aliases = new string[] { "device", "gripPose" }, usage = "Device")]
			public UnityEngine.InputSystem.XR.PoseControl devicePose { get; private set; }

			[InputControl(offset = 0u, alias = "aimPose", usage = "Pointer")]
			[Preserve]
			public UnityEngine.InputSystem.XR.PoseControl pointer { get; private set; }

			[Preserve]
			[InputControl(offset = 2u)]
			public new ButtonControl isTracked { get; private set; }

			[Preserve]
			[InputControl(offset = 4u)]
			public new IntegerControl trackingState { get; private set; }

			[Preserve]
			[InputControl(offset = 8u, alias = "gripPosition")]
			public new Vector3Control devicePosition { get; private set; }

			[Preserve]
			[InputControl(offset = 20u, alias = "gripOrientation")]
			public new QuaternionControl deviceRotation { get; private set; }

			[Preserve]
			[InputControl(offset = 68u)]
			public Vector3Control pointerPosition { get; private set; }

			[InputControl(offset = 80u, alias = "pointerOrientation")]
			[Preserve]
			public QuaternionControl pointerRotation { get; private set; }

			[InputControl(usage = "Haptic")]
			[Preserve]
			public HapticControl haptic { get; private set; }

			protected override void FinishSetup()
			{
			}
		}

		public const string featureId = "com.unity.openxr.feature.input.khrsimpleprofile";

		public const string profile = "/interaction_profiles/khr/simple_controller";

		public const string select = "/input/select/click";

		public const string menu = "/input/menu/click";

		public const string grip = "/input/grip/pose";

		public const string aim = "/input/aim/pose";

		public const string haptic = "/output/haptic";

		private const string kDeviceLocalizedName = "KHR Simple Controller OpenXR";

		protected override void RegisterDeviceLayout()
		{
		}

		protected override void UnregisterDeviceLayout()
		{
		}

		protected override string GetDeviceLayoutName()
		{
			return null;
		}

		protected override void RegisterActionMapsWithRuntime()
		{
		}
	}
}
