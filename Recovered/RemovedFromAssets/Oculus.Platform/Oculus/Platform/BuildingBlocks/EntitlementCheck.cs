using System;
using System.Runtime.CompilerServices;
using Oculus.Platform.Models;
using UnityEngine;

namespace Oculus.Platform.BuildingBlocks
{
	public class EntitlementCheck : MonoBehaviour
	{
		public bool quitAppOnNotEntitled;

		[CompilerGenerated]
		private Action m_UserFailedEntitlementCheck;

		[CompilerGenerated]
		private Action m_UserPassedEntitlementCheck;

		public event Action UserFailedEntitlementCheck
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event Action UserPassedEntitlementCheck
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		private void Start()
		{
		}

		public void PerformUserEntitlementCheck()
		{
		}

		public void PlatformInitializeCallback(Message<PlatformInitialize> msg)
		{
		}

		private void EntitlementCheckCallback(Message msg)
		{
		}

		private void QuitAppOnFailure()
		{
		}
	}
}
