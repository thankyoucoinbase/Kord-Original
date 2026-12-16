using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.Scripting;

namespace Unity.XR.Oculus.Input
{
	[Preserve]
	[InputControlLayout(hideInUI = true, displayName = "Oculus Headset (w/ on-headset controls)")]
	public class OculusHMDExtended : OculusHMD
	{
		[Preserve]
		[InputControl]
		public ButtonControl back { get; private set; }

		[InputControl]
		[Preserve]
		public Vector2Control touchpad { get; private set; }

		protected override void FinishSetup()
		{
		}
	}
}
