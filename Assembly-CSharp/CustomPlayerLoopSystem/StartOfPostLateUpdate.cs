using System;
using UnityEngine.LowLevel;

namespace CustomPlayerLoopSystem
{
	// Token: 0x02000D0A RID: 3338
	public struct StartOfPostLateUpdate
	{
		// Token: 0x14000133 RID: 307
		// (add) Token: 0x06006784 RID: 26500 RVA: 0x004277CC File Offset: 0x004259CC
		// (remove) Token: 0x06006785 RID: 26501 RVA: 0x00427800 File Offset: 0x00425A00
		public static event Action OnUpdate;

		// Token: 0x06006786 RID: 26502 RVA: 0x00427834 File Offset: 0x00425A34
		public static PlayerLoopSystem GetNewSystem()
		{
			return new PlayerLoopSystem
			{
				type = typeof(StartOfPostLateUpdate),
				updateDelegate = new PlayerLoopSystem.UpdateFunction(StartOfPostLateUpdate.UpdateFunction)
			};
		}

		// Token: 0x06006787 RID: 26503 RVA: 0x001BD2A4 File Offset: 0x001BB4A4
		public static void UpdateFunction()
		{
			Action onUpdate = StartOfPostLateUpdate.OnUpdate;
			if (onUpdate == null)
			{
				return;
			}
			onUpdate();
		}
	}
}
