using System;
using UnityEngine.LowLevel;

namespace CustomPlayerLoopSystem
{
	// Token: 0x02000D02 RID: 3330
	public struct EndOfUpdate
	{
		// Token: 0x1400012C RID: 300
		// (add) Token: 0x06006765 RID: 26469 RVA: 0x00427314 File Offset: 0x00425514
		// (remove) Token: 0x06006766 RID: 26470 RVA: 0x00427348 File Offset: 0x00425548
		public static event Action OnUpdate;

		// Token: 0x06006767 RID: 26471 RVA: 0x0042737C File Offset: 0x0042557C
		public static PlayerLoopSystem GetNewSystem()
		{
			return new PlayerLoopSystem
			{
				type = typeof(EndOfUpdate),
				updateDelegate = new PlayerLoopSystem.UpdateFunction(EndOfUpdate.UpdateFunction)
			};
		}

		// Token: 0x06006768 RID: 26472 RVA: 0x001BD214 File Offset: 0x001BB414
		public static void UpdateFunction()
		{
			Action onUpdate = EndOfUpdate.OnUpdate;
			if (onUpdate == null)
			{
				return;
			}
			onUpdate();
		}
	}
}
