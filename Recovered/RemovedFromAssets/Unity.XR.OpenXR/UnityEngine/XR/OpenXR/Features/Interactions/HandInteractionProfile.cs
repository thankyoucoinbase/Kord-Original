using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.XR;
using UnityEngine.Scripting;

namespace UnityEngine.XR.OpenXR.Features.Interactions
{
	public class HandInteractionProfile : OpenXRInteractionFeature
	{
		[Preserve]
		[InputControlLayout(displayName = "Hand Interaction (OpenXR)", commonUsages = new string[] { "LeftHand", "RightHand" })]
		public class HandInteraction : XRController
		{
			[Preserve]
			[InputControl(offset = 0u, aliases = new string[] { "device", "gripPose" }, usage = "Device")]
			public PoseControl devicePose { get; private set; }

			[InputControl(offset = 0u, alias = "aimPose", usage = "Pointer")]
			[Preserve]
			public PoseControl pointer { get; private set; }

			[Preserve]
			[InputControl(offset = 0u, usage = "Poke")]
			public PoseControl pokePose { get; private set; }

			[Preserve]
			[InputControl(offset = 0u, usage = "Pinch")]
			public PoseControl pinchPose { get; private set; }

			[InputControl(usage = "PinchValue")]
			[Preserve]
			public AxisControl pinchValue { get; private set; }

			[Preserve]
			[InputControl(usage = "PinchTouched")]
			public ButtonControl pinchTouched { get; private set; }

			[InputControl(usage = "PinchReady")]
			[Preserve]
			public ButtonControl pinchReady { get; private set; }

			[InputControl(usage = "PointerActivateValue")]
			[Preserve]
			public AxisControl pointerActivateValue { get; private set; }

			[Preserve]
			[InputControl(usage = "PointerActivated")]
			public ButtonControl pointerActivated { get; private set; }

			[InputControl(usage = "PointerActivateReady")]
			[Preserve]
			public ButtonControl pointerActivateReady { get; private set; }

			[Preserve]
			[InputControl(usage = "GraspValue")]
			public AxisControl graspValue { get; private set; }

			[Preserve]
			[InputControl(usage = "GraspFirm")]
			public ButtonControl graspFirm { get; private set; }

			[Preserve]
			[InputControl(usage = "GraspReady")]
			public ButtonControl graspReady { get; private set; }

			[Preserve]
			[InputControl(offset = 2u)]
			public new ButtonControl isTracked { get; private set; }

			[Preserve]
			[InputControl(offset = 4u)]
			public new IntegerControl trackingState { get; private set; }

			[Preserve]
			[InputControl(offset = 8u, noisy = true, alias = "gripPosition")]
			public new Vector3Control devicePosition { get; private set; }

			[Preserve]
			[InputControl(offset = 20u, noisy = true, alias = "gripRotation")]
			public new QuaternionControl deviceRotation { get; private set; }

			[Preserve]
			[InputControl(offset = 68u, noisy = true)]
			public Vector3Control pointerPosition { get; private set; }

			[InputControl(offset = 80u, noisy = true)]
			[Preserve]
			public QuaternionControl pointerRotation { get; private set; }

			[Preserve]
			[InputControl(offset = 128u, noisy = true)]
			public Vector3Control pokePosition { get; private set; }

			[Preserve]
			[InputControl(offset = 140u, noisy = true)]
			public QuaternionControl pokeRotation { get; private set; }

			[Preserve]
			[InputControl(offset = 188u, noisy = true)]
			public Vector3Control pinchPosition { get; private set; }

			[InputControl(offset = 200u, noisy = true)]
			[Preserve]
			public QuaternionControl pinchRotation { get; private set; }

			protected override void FinishSetup()
			{
			}
		}

		public const string featureId = "com.unity.openxr.feature.input.handinteraction";

		public const string profile = "/interaction_profiles/ext/hand_interaction_ext";

		public const string grip = "/input/grip/pose";

		public const string aim = "/input/aim/pose";

		public const string poke = "/input/poke_ext/pose";

		public const string pinch = "/input/pinch_ext/pose";

		public const string pinchValue = "/input/pinch_ext/value";

		public const string pinchReady = "/input/pinch_ext/ready_ext";

		public const string pointerActivateValue = "/input/aim_activate_ext/value";

		public const string pointerActivateReady = "/input/aim_activate_ext/ready_ext";

		public const string graspValue = "/input/grasp_ext/value";

		public const string graspReady = "/input/grasp_ext/ready_ext";

		private const string kDeviceLocalizedName = "Hand Interaction OpenXR";

		public const string extensionString = "XR_EXT_hand_interaction";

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

		protected override string GetDeviceLayoutName()
		{
			return null;
		}

		protected override void RegisterActionMapsWithRuntime()
		{
		}
	}
}
