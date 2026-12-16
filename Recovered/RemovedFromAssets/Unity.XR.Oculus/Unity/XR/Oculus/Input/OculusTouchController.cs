using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.XR;
using UnityEngine.Scripting;

namespace Unity.XR.Oculus.Input
{
	[Preserve]
	[InputControlLayout(displayName = "Oculus Touch Controller", commonUsages = new string[] { "LeftHand", "RightHand" })]
	public class OculusTouchController : XRControllerWithRumble
	{
		[Preserve]
		[InputControl(aliases = new string[] { "Primary2DAxis", "Joystick" })]
		public Vector2Control thumbstick { get; private set; }

		[InputControl]
		[Preserve]
		public AxisControl trigger { get; private set; }

		[InputControl]
		[Preserve]
		public AxisControl grip { get; private set; }

		[Preserve]
		[InputControl(aliases = new string[] { "A", "X", "Alternate" })]
		public ButtonControl primaryButton { get; private set; }

		[InputControl(aliases = new string[] { "B", "Y", "Primary" })]
		[Preserve]
		public ButtonControl secondaryButton { get; private set; }

		[InputControl(aliases = new string[] { "GripButton" })]
		[Preserve]
		public ButtonControl gripPressed { get; private set; }

		[InputControl]
		[Preserve]
		public ButtonControl start { get; private set; }

		[InputControl(aliases = new string[] { "JoystickOrPadPressed", "thumbstickClick" })]
		[Preserve]
		public ButtonControl thumbstickClicked { get; private set; }

		[InputControl(aliases = new string[] { "ATouched", "XTouched", "ATouch", "XTouch" })]
		[Preserve]
		public ButtonControl primaryTouched { get; private set; }

		[InputControl(aliases = new string[] { "BTouched", "YTouched", "BTouch", "YTouch" })]
		[Preserve]
		public ButtonControl secondaryTouched { get; private set; }

		[InputControl(aliases = new string[] { "indexTouch", "indexNearTouched" })]
		[Preserve]
		public AxisControl triggerTouched { get; private set; }

		[Preserve]
		[InputControl(aliases = new string[] { "indexButton", "indexTouched" })]
		public ButtonControl triggerPressed { get; private set; }

		[Preserve]
		[InputControl(aliases = new string[] { "JoystickOrPadTouched", "thumbstickTouch" })]
		public ButtonControl thumbstickTouched { get; private set; }

		[Preserve]
		[InputControl(aliases = new string[] { "controllerTrackingState" })]
		public new IntegerControl trackingState { get; private set; }

		[InputControl(aliases = new string[] { "ControllerIsTracked" })]
		[Preserve]
		public new ButtonControl isTracked { get; private set; }

		[Preserve]
		[InputControl(aliases = new string[] { "controllerPosition" })]
		public new Vector3Control devicePosition { get; private set; }

		[Preserve]
		[InputControl(aliases = new string[] { "controllerRotation" })]
		public new QuaternionControl deviceRotation { get; private set; }

		[InputControl(aliases = new string[] { "controllerVelocity" })]
		[Preserve]
		public Vector3Control deviceVelocity { get; private set; }

		[Preserve]
		[InputControl(aliases = new string[] { "controllerAngularVelocity" })]
		public Vector3Control deviceAngularVelocity { get; private set; }

		[InputControl(aliases = new string[] { "controllerAcceleration" })]
		[Preserve]
		public Vector3Control deviceAcceleration { get; private set; }

		[InputControl(aliases = new string[] { "controllerAngularAcceleration" })]
		[Preserve]
		public Vector3Control deviceAngularAcceleration { get; private set; }

		protected override void FinishSetup()
		{
		}
	}
}
