using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.XR;
using UnityEngine.Scripting;
using UnityEngine.XR.OpenXR.Input;

namespace UnityEngine.XR.OpenXR.Features.Interactions
{
	public class OculusTouchControllerProfile : OpenXRInteractionFeature
	{
		[Preserve]
		[InputControlLayout(displayName = "Oculus Touch Controller (OpenXR)", commonUsages = new string[] { "LeftHand", "RightHand" })]
		public class OculusTouchController : XRControllerWithRumble
		{
			[InputControl(aliases = new string[] { "Primary2DAxis", "Joystick" }, usage = "Primary2DAxis")]
			[Preserve]
			public StickControl thumbstick { get; private set; }

			[Preserve]
			[InputControl(aliases = new string[] { "GripAxis", "squeeze" }, usage = "Grip")]
			public AxisControl grip { get; private set; }

			[Preserve]
			[InputControl(aliases = new string[] { "GripButton", "squeezeClicked" }, usage = "GripButton")]
			public ButtonControl gripPressed { get; private set; }

			[InputControl(aliases = new string[] { "Primary", "menuButton", "systemButton" }, usage = "MenuButton")]
			[Preserve]
			public ButtonControl menu { get; private set; }

			[Preserve]
			[InputControl(aliases = new string[] { "A", "X", "buttonA", "buttonX" }, usage = "PrimaryButton")]
			public ButtonControl primaryButton { get; private set; }

			[Preserve]
			[InputControl(aliases = new string[] { "ATouched", "XTouched", "ATouch", "XTouch", "buttonATouched", "buttonXTouched" }, usage = "PrimaryTouch")]
			public ButtonControl primaryTouched { get; private set; }

			[InputControl(aliases = new string[] { "B", "Y", "buttonB", "buttonY" }, usage = "SecondaryButton")]
			[Preserve]
			public ButtonControl secondaryButton { get; private set; }

			[InputControl(aliases = new string[] { "BTouched", "YTouched", "BTouch", "YTouch", "buttonBTouched", "buttonYTouched" }, usage = "SecondaryTouch")]
			[Preserve]
			public ButtonControl secondaryTouched { get; private set; }

			[InputControl(usage = "Trigger")]
			[Preserve]
			public AxisControl trigger { get; private set; }

			[InputControl(aliases = new string[] { "indexButton", "indexTouched", "triggerbutton" }, usage = "TriggerButton")]
			[Preserve]
			public ButtonControl triggerPressed { get; private set; }

			[Preserve]
			[InputControl(aliases = new string[] { "indexTouch", "indexNearTouched" }, usage = "TriggerTouch")]
			public ButtonControl triggerTouched { get; private set; }

			[InputControl(aliases = new string[] { "JoystickOrPadPressed", "thumbstickClick", "joystickClicked" }, usage = "Primary2DAxisClick")]
			[Preserve]
			public ButtonControl thumbstickClicked { get; private set; }

			[Preserve]
			[InputControl(aliases = new string[] { "JoystickOrPadTouched", "thumbstickTouch", "joystickTouched" }, usage = "Primary2DAxisTouch")]
			public ButtonControl thumbstickTouched { get; private set; }

			[Preserve]
			[InputControl(usage = "ThumbrestTouch")]
			public ButtonControl thumbrestTouched { get; private set; }

			[InputControl(offset = 0u, aliases = new string[] { "device", "gripPose" }, usage = "Device")]
			[Preserve]
			public UnityEngine.InputSystem.XR.PoseControl devicePose { get; private set; }

			[InputControl(offset = 0u, alias = "aimPose", usage = "Pointer")]
			[Preserve]
			public UnityEngine.InputSystem.XR.PoseControl pointer { get; private set; }

			[InputControl(offset = 28u, usage = "IsTracked")]
			[Preserve]
			public new ButtonControl isTracked { get; private set; }

			[InputControl(offset = 32u, usage = "TrackingState")]
			[Preserve]
			public new IntegerControl trackingState { get; private set; }

			[Preserve]
			[InputControl(offset = 36u, noisy = true, alias = "gripPosition")]
			public new Vector3Control devicePosition { get; private set; }

			[InputControl(offset = 48u, noisy = true, alias = "gripOrientation")]
			[Preserve]
			public new QuaternionControl deviceRotation { get; private set; }

			[Preserve]
			[InputControl(offset = 96u)]
			public Vector3Control pointerPosition { get; private set; }

			[Preserve]
			[InputControl(offset = 108u, alias = "pointerOrientation")]
			public QuaternionControl pointerRotation { get; private set; }

			[InputControl(usage = "Haptic")]
			[Preserve]
			public HapticControl haptic { get; private set; }

			protected override void FinishSetup()
			{
			}
		}

		public const string featureId = "com.unity.openxr.feature.input.oculustouch";

		public const string profile = "/interaction_profiles/oculus/touch_controller";

		public const string buttonX = "/input/x/click";

		public const string buttonXTouch = "/input/x/touch";

		public const string buttonY = "/input/y/click";

		public const string buttonYTouch = "/input/y/touch";

		public const string menu = "/input/menu/click";

		public const string buttonA = "/input/a/click";

		public const string buttonATouch = "/input/a/touch";

		public const string buttonB = "/input/b/click";

		public const string buttonBTouch = "/input/b/touch";

		public const string system = "/input/system/click";

		public const string squeeze = "/input/squeeze/value";

		public const string trigger = "/input/trigger/value";

		public const string triggerTouch = "/input/trigger/touch";

		public const string thumbstick = "/input/thumbstick";

		public const string thumbstickClick = "/input/thumbstick/click";

		public const string thumbstickTouch = "/input/thumbstick/touch";

		public const string thumbrest = "/input/thumbrest/touch";

		public const string grip = "/input/grip/pose";

		public const string aim = "/input/aim/pose";

		public const string haptic = "/output/haptic";

		private const string kDeviceLocalizedName = "Oculus Touch Controller OpenXR";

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
