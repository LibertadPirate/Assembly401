using System;
using UnityEngine.LowLevel;

namespace CustomPlayerLoopSystem
{
	// Token: 0x02000D06 RID: 3334
	public struct UNetUpdate
	{
		// Token: 0x1400012F RID: 303
		// (add) Token: 0x06006774 RID: 26484 RVA: 0x0042753C File Offset: 0x0042573C
		// (remove) Token: 0x06006775 RID: 26485 RVA: 0x00427570 File Offset: 0x00425770
		public static event Action OnUpdate;

		// Token: 0x06006776 RID: 26486 RVA: 0x004275A4 File Offset: 0x004257A4
		public static PlayerLoopSystem GetNewSystem()
		{
			return new PlayerLoopSystem
			{
				type = typeof(UNetUpdate),
				updateDelegate = new PlayerLoopSystem.UpdateFunction(UNetUpdate.UpdateFunction)
			};
		}

		// Token: 0x06006777 RID: 26487 RVA: 0x001BD260 File Offset: 0x001BB460
		public static void UpdateFunction()
		{
			Action onUpdate = UNetUpdate.OnUpdate;
			if (onUpdate == null)
			{
				return;
			}
			onUpdate();
		}
	}
}
