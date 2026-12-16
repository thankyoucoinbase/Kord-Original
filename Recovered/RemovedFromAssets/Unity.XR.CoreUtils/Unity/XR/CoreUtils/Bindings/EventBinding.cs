using System;

namespace Unity.XR.CoreUtils.Bindings
{
	public struct EventBinding : IEventBinding
	{
		private bool m_IsBound;

		public Action BindAction { get; set; }

		public Action UnbindAction { get; set; }

		public bool IsBound => false;

		public EventBinding(Action bindAction, Action unBindAction)
		{
			BindAction = null;
			UnbindAction = null;
			m_IsBound = false;
		}

		public void Bind()
		{
		}

		public void Unbind()
		{
		}

		public void ClearBinding()
		{
		}
	}
}
