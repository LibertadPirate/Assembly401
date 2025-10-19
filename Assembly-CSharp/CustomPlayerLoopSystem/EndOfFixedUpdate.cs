using System;
using UnityEngine.LowLevel;

namespace CustomPlayerLoopSystem
{
	// Token: 0x02000D00 RID: 3328
	public struct EndOfFixedUpdate
	{
		// Token: 0x1400012A RID: 298
		// (add) Token: 0x0600675D RID: 26461 RVA: 0x004271CC File Offset: 0x004253CC
		// (remove) Token: 0x0600675E RID: 26462 RVA: 0x00427200 File Offset: 0x00425400
		public static event Action OnUpdate;

		// Token: 0x0600675F RID: 26463 RVA: 0x00427234 File Offset: 0x00425434
		public static PlayerLoopSystem GetNewSystem()
		{
			return new PlayerLoopSystem
			{
				type = typeof(EndOfFixedUpdate),
				updateDelegate = new PlayerLoopSystem.UpdateFunction(EndOfFixedUpdate.UpdateFunction)
			};
		}

		// Token: 0x06006760 RID: 26464 RVA: 0x001BD1F2 File Offset: 0x001BB3F2
		public static void UpdateFunction()
		{
			Action onUpdate = EndOfFixedUpdate.OnUpdate;
			if (onUpdate == null)
			{
				return;
			}
			onUpdate();
		}
	}
}
