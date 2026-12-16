using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.XR;
using UnityEngine.Scripting;
using UnityEngine.XR.OpenXR.Input;

namespace UnityEngine.XR.OpenXR.Features.Interactions
{
	public class HPReverbG2ControllerProfile : OpenXRInteractionFeature
	{
		[InputControlLayout(displayName = "HP Reverb G2 Controller (OpenXR)", commonUsages = new string[] { "LeftHand", "RightHand" })]
		[Preserve]
		public class ReverbG2Controller : XRControllerWithRumble
		{
			[InputControl(aliases = new string[] { "A", "X", "buttonA", "buttonX" }, usage = "PrimaryButton")]
			[Preserve]
			public ButtonControl primaryButton { get; private set; }

			[Preserve]
			[InputControl(aliases = new string[] { "B", "Y", "buttonB", "buttonY" }, usage = "SecondaryButton")]
			public ButtonControl secondaryButton { get; private set; }

			[Preserve]
			[InputControl(aliases = new string[] { "Primary", "menubutton" }, usage = "MenuButton")]
			public ButtonControl menu { get; private set; }

			[InputControl(aliases = new string[] { "GripAxis", "squeeze" }, usage = "Grip")]
			[Preserve]
			public AxisControl grip { get; private set; }

			[Preserve]
			[InputControl(aliases = new string[] { "GripButton", "squeezeClicked" }, usage = "GripButton")]
			public ButtonControl gripPressed { get; private set; }

			[Preserve]
			[InputControl(usage = "Trigger")]
			public AxisControl trigger { get; private set; }

			[InputControl(aliases = new string[] { "indexButton", "indexTouched", "triggerbutton" }, usage = "TriggerButton")]
			[Preserve]
			public ButtonControl triggerPressed { get; private set; }

			[Preserve]
			[InputControl(aliases = new string[] { "Primary2DAxis", "Joystick" }, usage = "Primary2DAxis")]
			public StickControl thumbstick { get; private set; }

			[Preserve]
			[InputControl(aliases = new string[] { "JoystickOrPadPressed", "thumbstickClick", "joystickClicked" }, usage = "Primary2DAxisClick")]
			public ButtonControl thumbstickClicked { get; private set; }

			[InputControl(offset = 0u, aliases = new string[] { "device", "gripPose" }, usage = "Device")]
			[Preserve]
			public UnityEngine.InputSystem.XR.PoseControl devicePose { get; private set; }

			[Preserve]
			[InputControl(offset = 0u, alias = "aimPose", usage = "Pointer")]
			public UnityEngine.InputSystem.XR.PoseControl pointer { get; private set; }

			[Preserve]
			[InputControl(offset = 29u)]
			public new ButtonControl isTracked { get; private set; }

			[Preserve]
			[InputControl(offset = 32u)]
			public new IntegerControl trackingState { get; private set; }

			[Preserve]
			[InputControl(offset = 36u, alias = "gripPosition")]
			public new Vector3Control devicePosition { get; private set; }

			[Preserve]
			[InputControl(offset = 48u, alias = "gripOrientation")]
			public new QuaternionControl deviceRotation { get; private set; }

			[InputControl(offset = 96u)]
			[Preserve]
			public Vector3Control pointerPosition { get; private set; }

			[Preserve]
			[InputControl(offset = 108u, alias = "pointerOrientation")]
			public QuaternionControl pointerRotation { get; private set; }

			[Preserve]
			[InputControl(usage = "Haptic")]
			public HapticControl haptic { get; private set; }

			protected override void FinishSetup()
			{
			}
		}

		public const string featureId = "com.unity.openxr.feature.input.hpreverb";

		public const string profile = "/interaction_profiles/hp/mixed_reality_controller";

		public const string buttonX = "/input/x/click";

		public const string buttonY = "/input/y/click";

		public const string buttonA = "/input/a/click";

		public const string buttonB = "/input/b/click";

		public const string menu = "/input/menu/click";

		public const string squeeze = "/input/squeeze/value";

		public const string trigger = "/input/trigger/value";

		public const string thumbstick = "/input/thumbstick";

		public const string thumbstickClick = "/input/thumbstick/click";

		public const string grip = "/input/grip/pose";

		public const string aim = "/input/aim/pose";

		public const string haptic = "/output/haptic";

		private const string kDeviceLocalizedName = "HP Reverb G2 Controller OpenXR";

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
