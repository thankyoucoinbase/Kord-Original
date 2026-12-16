using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.XR;
using UnityEngine.Scripting;

namespace Unity.XR.Oculus.Input
{
	[Preserve]
	[InputControlLayout(hideInUI = true, displayName = "GearVR Controller", commonUsages = new string[] { "LeftHand", "RightHand" })]
	public class GearVRTrackedController : XRController
	{
		[Preserve]
		[InputControl]
		public Vector2Control touchpad { get; private set; }

		[Preserve]
		[InputControl]
		public AxisControl trigger { get; private set; }

		[Preserve]
		[InputControl]
		public ButtonControl back { get; private set; }

		[InputControl]
		[Preserve]
		public ButtonControl triggerPressed { get; private set; }

		[Preserve]
		[InputControl]
		public ButtonControl touchpadClicked { get; private set; }

		[InputControl]
		[Preserve]
		public ButtonControl touchpadTouched { get; private set; }

		[Preserve]
		[InputControl]
		public new IntegerControl trackingState { get; private set; }

		[Preserve]
		[InputControl]
		public new ButtonControl isTracked { get; private set; }

		[Preserve]
		[InputControl]
		public new Vector3Control devicePosition { get; private set; }

		[InputControl]
		[Preserve]
		public new QuaternionControl deviceRotation { get; private set; }

		[InputControl]
		[Preserve]
		public Vector3Control deviceAngularVelocity { get; private set; }

		[Preserve]
		[InputControl]
		public Vector3Control deviceAcceleration { get; private set; }

		[Preserve]
		[InputControl]
		public Vector3Control deviceAngularAcceleration { get; private set; }

		protected override void FinishSetup()
		{
		}
	}
}
