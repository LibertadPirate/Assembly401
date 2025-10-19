using System;
using UnityEngine.LowLevel;

namespace CustomPlayerLoopSystem
{
	// Token: 0x02000D09 RID: 3337
	public struct StartOfFrame
	{
		// Token: 0x14000132 RID: 306
		// (add) Token: 0x06006780 RID: 26496 RVA: 0x00427728 File Offset: 0x00425928
		// (remove) Token: 0x06006781 RID: 26497 RVA: 0x0042775C File Offset: 0x0042595C
		public static event Action OnUpdate;

		// Token: 0x06006782 RID: 26498 RVA: 0x00427790 File Offset: 0x00425990
		public static PlayerLoopSystem GetNewSystem()
		{
			return new PlayerLoopSystem
			{
				type = typeof(StartOfFrame),
				updateDelegate = new PlayerLoopSystem.UpdateFunction(StartOfFrame.UpdateFunction)
			};
		}

		// Token: 0x06006783 RID: 26499 RVA: 0x001BD293 File Offset: 0x001BB493
		public static void UpdateFunction()
		{
			Action onUpdate = StartOfFrame.OnUpdate;
			if (onUpdate == null)
			{
				return;
			}
			onUpdate();
		}
	}
}
