using System;
using UnityEngine.LowLevel;

namespace CustomPlayerLoopSystem
{
	// Token: 0x02000D0B RID: 3339
	public struct StartOfUpdate
	{
		// Token: 0x14000134 RID: 308
		// (add) Token: 0x06006788 RID: 26504 RVA: 0x00427870 File Offset: 0x00425A70
		// (remove) Token: 0x06006789 RID: 26505 RVA: 0x004278A4 File Offset: 0x00425AA4
		public static event Action OnUpdate;

		// Token: 0x0600678A RID: 26506 RVA: 0x004278D8 File Offset: 0x00425AD8
		public static PlayerLoopSystem GetNewSystem()
		{
			return new PlayerLoopSystem
			{
				type = typeof(StartOfUpdate),
				updateDelegate = new PlayerLoopSystem.UpdateFunction(StartOfUpdate.UpdateFunction)
			};
		}

		// Token: 0x0600678B RID: 26507 RVA: 0x001BD2B5 File Offset: 0x001BB4B5
		public static void UpdateFunction()
		{
			Action onUpdate = StartOfUpdate.OnUpdate;
			if (onUpdate == null)
			{
				return;
			}
			onUpdate();
		}
	}
}
