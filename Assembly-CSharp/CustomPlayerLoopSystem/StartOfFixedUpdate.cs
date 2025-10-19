using System;
using UnityEngine.LowLevel;

namespace CustomPlayerLoopSystem
{
	// Token: 0x02000D08 RID: 3336
	public struct StartOfFixedUpdate
	{
		// Token: 0x14000131 RID: 305
		// (add) Token: 0x0600677C RID: 26492 RVA: 0x00427684 File Offset: 0x00425884
		// (remove) Token: 0x0600677D RID: 26493 RVA: 0x004276B8 File Offset: 0x004258B8
		public static event Action OnUpdate;

		// Token: 0x0600677E RID: 26494 RVA: 0x004276EC File Offset: 0x004258EC
		public static PlayerLoopSystem GetNewSystem()
		{
			return new PlayerLoopSystem
			{
				type = typeof(StartOfFixedUpdate),
				updateDelegate = new PlayerLoopSystem.UpdateFunction(StartOfFixedUpdate.UpdateFunction)
			};
		}

		// Token: 0x0600677F RID: 26495 RVA: 0x001BD282 File Offset: 0x001BB482
		public static void UpdateFunction()
		{
			Action onUpdate = StartOfFixedUpdate.OnUpdate;
			if (onUpdate == null)
			{
				return;
			}
			onUpdate();
		}
	}
}
