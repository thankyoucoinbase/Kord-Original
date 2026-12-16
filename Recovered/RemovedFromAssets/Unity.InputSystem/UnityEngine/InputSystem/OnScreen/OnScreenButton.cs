using UnityEngine.EventSystems;
using UnityEngine.InputSystem.Layouts;

namespace UnityEngine.InputSystem.OnScreen
{
	[HelpURL("https://docs.unity3d.com/Packages/com.unity.inputsystem@1.7/manual/OnScreen.html#on-screen-buttons")]
	[AddComponentMenu("Input/On-Screen Button")]
	public class OnScreenButton : OnScreenControl, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
	{
		[SerializeField]
		[InputControl(layout = "Button")]
		private string m_ControlPath;

		protected override string controlPathInternal
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public void OnPointerUp(PointerEventData eventData)
		{
		}

		public void OnPointerDown(PointerEventData eventData)
		{
		}
	}
}
