using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.XR;
using UnityEngine.Scripting;
using UnityEngine.XR.OpenXR.Input;

namespace UnityEngine.XR.OpenXR.Features.Interactions
{
	public class ValveIndexControllerProfile : OpenXRInteractionFeature
	{
		[Preserve]
		[InputControlLayout(displayName = "Index Controller (OpenXR)", commonUsages = new string[] { "LeftHand", "RightHand" })]
		public class ValveIndexController : XRControllerWithRumble
		{
			[Preserve]
			[InputControl(alias = "systemButton", usage = "MenuButton")]
			public ButtonControl system { get; private set; }

			[InputControl(usage = "MenuTouch")]
			[Preserve]
			public ButtonControl systemTouched { get; private set; }

			[InputControl(usage = "PrimaryButton")]
			[Preserve]
			public ButtonControl primaryButton { get; private set; }

			[InputControl(usage = "PrimaryTouch")]
			[Preserve]
			public ButtonControl primaryTouched { get; private set; }

			[Preserve]
			[InputControl(usage = "SecondaryButton")]
			public ButtonControl secondaryButton { get; private set; }

			[InputControl(usage = "SecondaryTouch")]
			[Preserve]
			public ButtonControl secondaryTouched { get; private set; }

			[InputControl(aliases = new string[] { "GripAxis", "squeeze" }, usage = "Grip")]
			[Preserve]
			public AxisControl grip { get; private set; }

			[Preserve]
			[InputControl(aliases = new string[] { "GripButton", "squeezeClicked" }, usage = "GripButton")]
			public ButtonControl gripPressed { get; private set; }

			[Preserve]
			[InputControl(alias = "squeezeForce", usage = "GripForce")]
			public AxisControl gripForce { get; private set; }

			[InputControl(usage = "Trigger")]
			[Preserve]
			public AxisControl trigger { get; private set; }

			[InputControl(usage = "TriggerButton")]
			[Preserve]
			public ButtonControl triggerPressed { get; private set; }

			[InputControl(usage = "TriggerTouch")]
			[Preserve]
			public ButtonControl triggerTouched { get; private set; }

			[Preserve]
			[InputControl(aliases = new string[] { "joystick", "Primary2DAxis" }, usage = "Primary2DAxis")]
			public StickControl thumbstick { get; private set; }

			[InputControl(alias = "joystickClicked", usage = "Primary2DAxisClick")]
			[Preserve]
			public ButtonControl thumbstickClicked { get; private set; }

			[Preserve]
			[InputControl(alias = "joystickTouched", usage = "Primary2DAxisTouch")]
			public ButtonControl thumbstickTouched { get; private set; }

			[Preserve]
			[InputControl(aliases = new string[] { "touchpad", "Secondary2DAxis" }, usage = "Secondary2DAxis")]
			public StickControl trackpad { get; private set; }

			[Preserve]
			[InputControl(alias = "touchpadTouched", usage = "Secondary2DAxisTouch")]
			public ButtonControl trackpadTouched { get; private set; }

			[Preserve]
			[InputControl(alias = "touchpadForce", usage = "Secondary2DAxisForce")]
			public AxisControl trackpadForce { get; private set; }

			[InputControl(offset = 0u, aliases = new string[] { "device", "gripPose" }, usage = "Device")]
			[Preserve]
			public UnityEngine.InputSystem.XR.PoseControl devicePose { get; private set; }

			[Preserve]
			[InputControl(offset = 0u, alias = "aimPose", usage = "Pointer")]
			public UnityEngine.InputSystem.XR.PoseControl pointer { get; private set; }

			[InputControl(offset = 53u)]
			[Preserve]
			public new ButtonControl isTracked { get; private set; }

			[Preserve]
			[InputControl(offset = 56u)]
			public new IntegerControl trackingState { get; private set; }

			[InputControl(offset = 60u, alias = "gripPosition")]
			[Preserve]
			public new Vector3Control devicePosition { get; private set; }

			[Preserve]
			[InputControl(offset = 72u, alias = "gripOrientation")]
			public new QuaternionControl deviceRotation { get; private set; }

			[Preserve]
			[InputControl(offset = 120u)]
			public Vector3Control pointerPosition { get; private set; }

			[Preserve]
			[InputControl(offset = 132u, alias = "pointerOrientation")]
			public QuaternionControl pointerRotation { get; private set; }

			[Preserve]
			[InputControl(usage = "Haptic")]
			public HapticControl haptic { get; private set; }

			protected override void FinishSetup()
			{
			}
		}

		public const string featureId = "com.unity.openxr.feature.input.valveindex";

		public const string profile = "/interaction_profiles/valve/index_controller";

		public const string system = "/input/system/click";

		public const string systemTouch = "/input/system/touch";

		public const string buttonA = "/input/a/click";

		public const string buttonATouch = "/input/a/touch";

		public const string buttonB = "/input/b/click";

		public const string buttonBTouch = "/input/b/touch";

		public const string squeeze = "/input/squeeze/value";

		public const string squeezeForce = "/input/squeeze/force";

		public const string triggerClick = "/input/trigger/click";

		public const string trigger = "/input/trigger/value";

		public const string triggerTouch = "/input/trigger/touch";

		public const string thumbstick = "/input/thumbstick";

		public const string thumbstickClick = "/input/thumbstick/click";

		public const string thumbstickTouch = "/input/thumbstick/touch";

		public const string trackpad = "/input/trackpad";

		public const string trackpadForce = "/input/trackpad/force";

		public const string trackpadTouch = "/input/trackpad/touch";

		public const string grip = "/input/grip/pose";

		public const string aim = "/input/aim/pose";

		public const string haptic = "/output/haptic";

		private const string kDeviceLocalizedName = "Index Controller OpenXR";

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
