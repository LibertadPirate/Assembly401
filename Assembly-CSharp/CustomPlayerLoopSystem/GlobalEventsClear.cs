using System;
using UnityEngine.LowLevel;

namespace CustomPlayerLoopSystem
{
	// Token: 0x02000D05 RID: 3333
	public struct GlobalEventsClear
	{
		// Token: 0x1400012E RID: 302
		// (add) Token: 0x06006770 RID: 26480 RVA: 0x00427498 File Offset: 0x00425698
		// (remove) Token: 0x06006771 RID: 26481 RVA: 0x004274CC File Offset: 0x004256CC
		public static event Action OnUpdate;

		// Token: 0x06006772 RID: 26482 RVA: 0x00427500 File Offset: 0x00425700
		public static PlayerLoopSystem GetNewSystem()
		{
			return new PlayerLoopSystem
			{
				type = typeof(GlobalEventsClear),
				updateDelegate = new PlayerLoopSystem.UpdateFunction(GlobalEventsClear.UpdateFunction)
			};
		}

		// Token: 0x06006773 RID: 26483 RVA: 0x001BD24F File Offset: 0x001BB44F
		public static void UpdateFunction()
		{
			Action onUpdate = GlobalEventsClear.OnUpdate;
			if (onUpdate == null)
			{
				return;
			}
			onUpdate();
		}
	}
}
