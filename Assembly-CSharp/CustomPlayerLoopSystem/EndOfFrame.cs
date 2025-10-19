using System;
using UnityEngine.LowLevel;

namespace CustomPlayerLoopSystem
{
	// Token: 0x02000D01 RID: 3329
	public struct EndOfFrame
	{
		// Token: 0x1400012B RID: 299
		// (add) Token: 0x06006761 RID: 26465 RVA: 0x00427270 File Offset: 0x00425470
		// (remove) Token: 0x06006762 RID: 26466 RVA: 0x004272A4 File Offset: 0x004254A4
		public static event Action OnUpdate;

		// Token: 0x06006763 RID: 26467 RVA: 0x004272D8 File Offset: 0x004254D8
		public static PlayerLoopSystem GetNewSystem()
		{
			return new PlayerLoopSystem
			{
				type = typeof(EndOfFrame),
				updateDelegate = new PlayerLoopSystem.UpdateFunction(EndOfFrame.UpdateFunction)
			};
		}

		// Token: 0x06006764 RID: 26468 RVA: 0x001BD203 File Offset: 0x001BB403
		public static void UpdateFunction()
		{
			Action onUpdate = EndOfFrame.OnUpdate;
			if (onUpdate == null)
			{
				return;
			}
			onUpdate();
		}
	}
}
