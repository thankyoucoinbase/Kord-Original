using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.Scripting;

namespace Unity.XR.Oculus.Input
{
	[Preserve]
	[InputControlLayout(displayName = "Oculus Tracking Reference")]
	public class OculusTrackingReference : InputDevice
	{
		[InputControl(aliases = new string[] { "trackingReferenceTrackingState" })]
		[Preserve]
		public IntegerControl trackingState { get; private set; }

		[InputControl(aliases = new string[] { "trackingReferenceIsTracked" })]
		[Preserve]
		public ButtonControl isTracked { get; private set; }

		[Preserve]
		[InputControl]
		public Vector3Control devicePosition { get; private set; }

		[Preserve]
		[InputControl]
		public QuaternionControl deviceRotation { get; private set; }

		protected override void FinishSetup()
		{
		}
	}
}
