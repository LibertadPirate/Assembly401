using System;
using UnityEngine.LowLevel;

namespace CustomPlayerLoopSystem
{
	// Token: 0x02000D07 RID: 3335
	public struct PostUNetUpdate
	{
		// Token: 0x14000130 RID: 304
		// (add) Token: 0x06006778 RID: 26488 RVA: 0x004275E0 File Offset: 0x004257E0
		// (remove) Token: 0x06006779 RID: 26489 RVA: 0x00427614 File Offset: 0x00425814
		public static event Action OnUpdate;

		// Token: 0x0600677A RID: 26490 RVA: 0x00427648 File Offset: 0x00425848
		public static PlayerLoopSystem GetNewSystem()
		{
			return new PlayerLoopSystem
			{
				type = typeof(PostUNetUpdate),
				updateDelegate = new PlayerLoopSystem.UpdateFunction(PostUNetUpdate.UpdateFunction)
			};
		}

		// Token: 0x0600677B RID: 26491 RVA: 0x001BD271 File Offset: 0x001BB471
		public static void UpdateFunction()
		{
			Action onUpdate = PostUNetUpdate.OnUpdate;
			if (onUpdate == null)
			{
				return;
			}
			onUpdate();
		}
	}
}
