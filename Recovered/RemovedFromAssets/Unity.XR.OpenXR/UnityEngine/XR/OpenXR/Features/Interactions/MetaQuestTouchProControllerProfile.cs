using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.XR;
using UnityEngine.Scripting;
using UnityEngine.XR.OpenXR.Input;

namespace UnityEngine.XR.OpenXR.Features.Interactions
{
	public class MetaQuestTouchProControllerProfile : OpenXRInteractionFeature
	{
		[InputControlLayout(displayName = "Meta Quest Pro Touch Controller(OpenXR)", commonUsages = new string[] { "LeftHand", "RightHand" })]
		[Preserve]
		public class QuestProTouchController : XRControllerWithRumble
		{
			[Preserve]
			[InputControl(aliases = new string[] { "Primary2DAxis", "Joystick" }, usage = "Primary2DAxis")]
			public StickControl thumbstick { get; private set; }

			[InputControl(aliases = new string[] { "GripAxis", "squeeze" }, usage = "Grip")]
			[Preserve]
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

			[Preserve]
			[InputControl(aliases = new string[] { "B", "Y", "buttonB", "buttonY" }, usage = "SecondaryButton")]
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

			[Preserve]
			[InputControl(aliases = new string[] { "JoystickOrPadPressed", "thumbstickClick", "joystickClicked" }, usage = "Primary2DAxisClick")]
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

			[Preserve]
			[InputControl(offset = 0u, alias = "aimPose", usage = "Pointer")]
			public UnityEngine.InputSystem.XR.PoseControl pointer { get; private set; }

			[Preserve]
			[InputControl(offset = 28u, usage = "IsTracked")]
			public new ButtonControl isTracked { get; private set; }

			[Preserve]
			[InputControl(offset = 32u, usage = "TrackingState")]
			public new IntegerControl trackingState { get; private set; }

			[Preserve]
			[InputControl(offset = 36u, noisy = true, alias = "gripPosition")]
			public new Vector3Control devicePosition { get; private set; }

			[Preserve]
			[InputControl(offset = 48u, noisy = true, alias = "gripOrientation")]
			public new QuaternionControl deviceRotation { get; private set; }

			[InputControl(offset = 96u)]
			[Preserve]
			public Vector3Control pointerPosition { get; private set; }

			[Preserve]
			[InputControl(offset = 108u, alias = "pointerOrientation")]
			public QuaternionControl pointerRotation { get; private set; }

			[InputControl(usage = "Haptic")]
			[Preserve]
			public HapticControl haptic { get; private set; }

			[Preserve]
			[InputControl(usage = "ThumbrestForce")]
			public AxisControl thumbrestForce { get; private set; }

			[Preserve]
			[InputControl(usage = "StylusForce")]
			public AxisControl stylusForce { get; private set; }

			[Preserve]
			[InputControl(usage = "TriggerCurl")]
			public AxisControl triggerCurl { get; private set; }

			[InputControl(usage = "TriggerSlide")]
			[Preserve]
			public AxisControl triggerSlide { get; private set; }

			[Preserve]
			[InputControl(usage = "TriggerProximity")]
			public ButtonControl triggerProximity { get; private set; }

			[Preserve]
			[InputControl(usage = "ThumbProximity")]
			public ButtonControl thumbProximity { get; private set; }

			[Preserve]
			[InputControl(usage = "HapticTrigger")]
			public HapticControl hapticTrigger { get; private set; }

			[InputControl(usage = "HapticThumb")]
			[Preserve]
			public HapticControl hapticThumb { get; private set; }

			protected override void FinishSetup()
			{
			}
		}

		public const string featureId = "com.unity.openxr.feature.input.metaquestpro";

		public const string profile = "/interaction_profiles/facebook/touch_controller_pro";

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

		public const string thumbrestForce = "/input/thumbrest/force";

		public const string stylusForce = "/input/stylus_fb/force";

		public const string triggerCurl = "/input/trigger/curl_fb";

		public const string triggerSlide = "/input/trigger/slide_fb";

		public const string triggerProximity = "/input/trigger/proximity_fb";

		public const string thumbProximity = "/input/thumb_fb/proximity_fb";

		public const string hapticTrigger = "/output/trigger_haptic_fb";

		public const string hapticThumb = "/output/thumb_haptic_fb";

		private const string kDeviceLocalizedName = "Meta Quest Pro Touch Controller OpenXR";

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
