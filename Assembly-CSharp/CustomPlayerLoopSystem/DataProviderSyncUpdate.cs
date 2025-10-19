using System;
using UnityEngine.LowLevel;

namespace CustomPlayerLoopSystem
{
	// Token: 0x02000CFF RID: 3327
	public struct DataProviderSyncUpdate
	{
		// Token: 0x14000129 RID: 297
		// (add) Token: 0x06006759 RID: 26457 RVA: 0x00427128 File Offset: 0x00425328
		// (remove) Token: 0x0600675A RID: 26458 RVA: 0x0042715C File Offset: 0x0042535C
		public static event Action OnUpdate;

		// Token: 0x0600675B RID: 26459 RVA: 0x00427190 File Offset: 0x00425390
		public static PlayerLoopSystem GetNewSystem()
		{
			return new PlayerLoopSystem
			{
				type = typeof(DataProviderSyncUpdate),
				updateDelegate = new PlayerLoopSystem.UpdateFunction(DataProviderSyncUpdate.UpdateFunction)
			};
		}

		// Token: 0x0600675C RID: 26460 RVA: 0x001BD1E1 File Offset: 0x001BB3E1
		public static void UpdateFunction()
		{
			Action onUpdate = DataProviderSyncUpdate.OnUpdate;
			if (onUpdate == null)
			{
				return;
			}
			onUpdate();
		}
	}
}
