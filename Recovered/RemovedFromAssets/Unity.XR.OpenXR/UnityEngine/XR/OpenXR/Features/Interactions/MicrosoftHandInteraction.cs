using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.XR;
using UnityEngine.Scripting;

namespace UnityEngine.XR.OpenXR.Features.Interactions
{
	public class MicrosoftHandInteraction : OpenXRInteractionFeature
	{
		[InputControlLayout(displayName = "Hololens Hand (OpenXR)", commonUsages = new string[] { "LeftHand", "RightHand" })]
		[Preserve]
		public class HoloLensHand : XRController
		{
			[InputControl(usage = "PrimaryAxis")]
			[Preserve]
			public AxisControl select { get; private set; }

			[InputControl(aliases = new string[] { "Primary", "selectbutton" }, usages = new string[] { "PrimaryButton" })]
			[Preserve]
			public ButtonControl selectPressed { get; private set; }

			[InputControl(alias = "Secondary", usage = "Grip")]
			[Preserve]
			public AxisControl squeeze { get; private set; }

			[InputControl(aliases = new string[] { "GripButton", "squeezeClicked" }, usages = new string[] { "GripButton" })]
			[Preserve]
			public ButtonControl squeezePressed { get; private set; }

			[InputControl(offset = 0u, alias = "device", usage = "Device")]
			[Preserve]
			public PoseControl devicePose { get; private set; }

			[Preserve]
			[InputControl(offset = 0u, usage = "Pointer")]
			public PoseControl pointer { get; private set; }

			[Preserve]
			[InputControl(offset = 132u)]
			public new ButtonControl isTracked { get; private set; }

			[Preserve]
			[InputControl(offset = 136u)]
			public new IntegerControl trackingState { get; private set; }

			[Preserve]
			[InputControl(offset = 20u, alias = "gripPosition")]
			public new Vector3Control devicePosition { get; private set; }

			[Preserve]
			[InputControl(offset = 32u, alias = "gripOrientation")]
			public new QuaternionControl deviceRotation { get; private set; }

			[Preserve]
			[InputControl(offset = 80u)]
			public Vector3Control pointerPosition { get; private set; }

			[Preserve]
			[InputControl(offset = 92u, alias = "pointerOrientation")]
			public QuaternionControl pointerRotation { get; private set; }

			protected override void FinishSetup()
			{
			}
		}

		public const string featureId = "com.unity.openxr.feature.input.handtracking";

		public const string extensionString = "XR_MSFT_hand_interaction";

		public const string profile = "/interaction_profiles/microsoft/hand_interaction";

		public const string select = "/input/select/value";

		public const string squeeze = "/input/squeeze/value";

		public const string grip = "/input/grip/pose";

		public const string aim = "/input/aim/pose";

		private const string kDeviceLocalizedName = "HoloLens Hand OpenXR";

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
