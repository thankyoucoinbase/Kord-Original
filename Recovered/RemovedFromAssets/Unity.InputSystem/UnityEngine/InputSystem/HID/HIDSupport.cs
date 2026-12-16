using UnityEngine.InputSystem.Utilities;

namespace UnityEngine.InputSystem.HID
{
	public static class HIDSupport
	{
		public struct HIDPageUsage
		{
			public HID.UsagePage page;

			public int usage;

			public HIDPageUsage(HID.UsagePage page, int usage)
			{
				this.page = HID.UsagePage.Undefined;
				this.usage = 0;
			}

			public HIDPageUsage(HID.GenericDesktop usage)
			{
				page = HID.UsagePage.Undefined;
				this.usage = 0;
			}
		}

		private static HIDPageUsage[] s_SupportedHIDUsages;

		public static ReadOnlyArray<HIDPageUsage> supportedHIDUsages
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		internal static void Initialize()
		{
		}
	}
}
