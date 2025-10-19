using System;
using Comfort.Common;
using UnityEngine;

namespace EFT.AssetsManager
{
	// Token: 0x020020E9 RID: 8425
	[DisallowMultipleComponent]
	public class PlayerZombiePoolObject : PlayerPoolObject
	{
		// Token: 0x0601076C RID: 67436 RVA: 0x0062D814 File Offset: 0x0062BA14
		public override void SetupAnimator()
		{
			ResourceKey zombie_ANIMATOR_CONTROLLER = ResourceKeyManagerAbstractClass.ZOMBIE_ANIMATOR_CONTROLLER;
			if (!BackendConfigAbstractClass.Config.UseBodyFastAnimator)
			{
				this.Animator.runtimeAnimatorController = Singleton<IEasyAssets>.Instance.GetAsset(zombie_ANIMATOR_CONTROLLER);
			}
			this.Animator.keepAnimatorStateOnDisable = true;
			this.Animator.enabled = false;
		}
	}
}
