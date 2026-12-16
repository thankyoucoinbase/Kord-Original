using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.XR;
using UnityEngine.Scripting;
using UnityEngine.XR.OpenXR.Input;

namespace UnityEngine.XR.OpenXR.Features.Interactions
{
	public class HTCViveControllerProfile : OpenXRInteractionFeature
	{
		[InputControlLayout(displayName = "HTC Vive Controller (OpenXR)", commonUsages = new string[] { "LeftHand", "RightHand" })]
		[Preserve]
		public class ViveController : XRControllerWithRumble
		{
			[Preserve]
			[InputControl(aliases = new string[] { "Secondary", "selectbutton" }, usage = "SystemButton")]
			public ButtonControl select { get; private set; }

			[Preserve]
			[InputControl(aliases = new string[] { "GripAxis", "squeeze" }, usage = "Grip")]
			public AxisControl grip { get; private set; }

			[Preserve]
			[InputControl(aliases = new string[] { "GripButton", "squeezeClicked" }, usage = "GripButton")]
			public ButtonControl gripPressed { get; private set; }

			[InputControl(aliases = new string[] { "Primary", "menubutton" }, usage = "MenuButton")]
			[Preserve]
			public ButtonControl menu { get; private set; }

			[Preserve]
			[InputControl(alias = "triggeraxis", usage = "Trigger")]
			public AxisControl trigger { get; private set; }

			[Preserve]
			[InputControl(alias = "triggerbutton", usage = "TriggerButton")]
			public ButtonControl triggerPressed { get; private set; }

			[Preserve]
			[InputControl(aliases = new string[] { "Primary2DAxis", "touchpadaxes", "touchpad" }, usage = "Primary2DAxis")]
			public StickControl trackpad { get; private set; }

			[InputControl(aliases = new string[] { "joystickorpadpressed", "touchpadpressed" }, usage = "Primary2DAxisClick")]
			[Preserve]
			public ButtonControl trackpadClicked { get; private set; }

			[Preserve]
			[InputControl(aliases = new string[] { "joystickorpadtouched", "touchpadtouched" }, usage = "Primary2DAxisTouch")]
			public ButtonControl trackpadTouched { get; private set; }

			[InputControl(offset = 0u, aliases = new string[] { "device", "gripPose" }, usage = "Device")]
			[Preserve]
			public UnityEngine.InputSystem.XR.PoseControl devicePose { get; private set; }

			[InputControl(offset = 0u, alias = "aimPose", usage = "Pointer")]
			[Preserve]
			public UnityEngine.InputSystem.XR.PoseControl pointer { get; private set; }

			[Preserve]
			[InputControl(offset = 26u)]
			public new ButtonControl isTracked { get; private set; }

			[Preserve]
			[InputControl(offset = 28u)]
			public new IntegerControl trackingState { get; private set; }

			[Preserve]
			[InputControl(offset = 32u, alias = "gripPosition")]
			public new Vector3Control devicePosition { get; private set; }

			[Preserve]
			[InputControl(offset = 44u, alias = "gripOrientation")]
			public new QuaternionControl deviceRotation { get; private set; }

			[InputControl(offset = 92u)]
			[Preserve]
			public Vector3Control pointerPosition { get; private set; }

			[InputControl(offset = 104u, alias = "pointerOrientation")]
			[Preserve]
			public QuaternionControl pointerRotation { get; private set; }

			[Preserve]
			[InputControl(usage = "Haptic")]
			public HapticControl haptic { get; private set; }

			protected override void FinishSetup()
			{
			}
		}

		public const string featureId = "com.unity.openxr.feature.input.htcvive";

		public const string profile = "/interaction_profiles/htc/vive_controller";

		public const string system = "/input/system/click";

		public const string squeeze = "/input/squeeze/click";

		public const string menu = "/input/menu/click";

		public const string trigger = "/input/trigger/value";

		public const string triggerClick = "/input/trigger/click";

		public const string trackpad = "/input/trackpad";

		public const string trackpadClick = "/input/trackpad/click";

		public const string trackpadTouch = "/input/trackpad/touch";

		public const string grip = "/input/grip/pose";

		public const string aim = "/input/aim/pose";

		public const string haptic = "/output/haptic";

		private const string kDeviceLocalizedName = "HTC Vive Controller OpenXR";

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
