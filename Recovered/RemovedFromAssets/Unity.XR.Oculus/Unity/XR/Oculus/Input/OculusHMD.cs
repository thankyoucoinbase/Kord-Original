using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.XR;
using UnityEngine.Scripting;

namespace Unity.XR.Oculus.Input
{
	[InputControlLayout(displayName = "Oculus Headset")]
	[Preserve]
	public class OculusHMD : XRHMD
	{
		[Preserve]
		[InputControl]
		public ButtonControl userPresence { get; private set; }

		[Preserve]
		[InputControl(aliases = new string[] { "devicetrackingstate" })]
		public new IntegerControl trackingState { get; private set; }

		[Preserve]
		[InputControl(aliases = new string[] { "deviceistracked" })]
		public new ButtonControl isTracked { get; private set; }

		[InputControl]
		[Preserve]
		public new Vector3Control devicePosition { get; private set; }

		[Preserve]
		[InputControl]
		public new QuaternionControl deviceRotation { get; private set; }

		[Preserve]
		[InputControl]
		public Vector3Control deviceAngularVelocity { get; private set; }

		[Preserve]
		[InputControl]
		public Vector3Control deviceAcceleration { get; private set; }

		[Preserve]
		[InputControl]
		public Vector3Control deviceAngularAcceleration { get; private set; }

		[Preserve]
		[InputControl]
		public new Vector3Control leftEyePosition { get; private set; }

		[Preserve]
		[InputControl]
		public new QuaternionControl leftEyeRotation { get; private set; }

		[InputControl]
		[Preserve]
		public Vector3Control leftEyeAngularVelocity { get; private set; }

		[InputControl]
		[Preserve]
		public Vector3Control leftEyeAcceleration { get; private set; }

		[Preserve]
		[InputControl]
		public Vector3Control leftEyeAngularAcceleration { get; private set; }

		[Preserve]
		[InputControl]
		public new Vector3Control rightEyePosition { get; private set; }

		[InputControl]
		[Preserve]
		public new QuaternionControl rightEyeRotation { get; private set; }

		[Preserve]
		[InputControl]
		public Vector3Control rightEyeAngularVelocity { get; private set; }

		[Preserve]
		[InputControl]
		public Vector3Control rightEyeAcceleration { get; private set; }

		[Preserve]
		[InputControl]
		public Vector3Control rightEyeAngularAcceleration { get; private set; }

		[Preserve]
		[InputControl]
		public new Vector3Control centerEyePosition { get; private set; }

		[Preserve]
		[InputControl]
		public new QuaternionControl centerEyeRotation { get; private set; }

		[Preserve]
		[InputControl]
		public Vector3Control centerEyeAngularVelocity { get; private set; }

		[InputControl]
		[Preserve]
		public Vector3Control centerEyeAcceleration { get; private set; }

		[Preserve]
		[InputControl]
		public Vector3Control centerEyeAngularAcceleration { get; private set; }

		protected override void FinishSetup()
		{
		}
	}
}
