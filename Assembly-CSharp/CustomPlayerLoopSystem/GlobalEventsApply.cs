using System;
using UnityEngine.LowLevel;

namespace CustomPlayerLoopSystem
{
	// Token: 0x02000D04 RID: 3332
	public struct GlobalEventsApply
	{
		// Token: 0x1400012D RID: 301
		// (add) Token: 0x0600676C RID: 26476 RVA: 0x004273F4 File Offset: 0x004255F4
		// (remove) Token: 0x0600676D RID: 26477 RVA: 0x00427428 File Offset: 0x00425628
		public static event Action OnUpdate;

		// Token: 0x0600676E RID: 26478 RVA: 0x0042745C File Offset: 0x0042565C
		public static PlayerLoopSystem GetNewSystem()
		{
			return new PlayerLoopSystem
			{
				type = typeof(GlobalEventsApply),
				updateDelegate = new PlayerLoopSystem.UpdateFunction(GlobalEventsApply.UpdateFunction)
			};
		}

		// Token: 0x0600676F RID: 26479 RVA: 0x001BD23E File Offset: 0x001BB43E
		public static void UpdateFunction()
		{
			Action onUpdate = GlobalEventsApply.OnUpdate;
			if (onUpdate == null)
			{
				return;
			}
			onUpdate();
		}
	}
}
