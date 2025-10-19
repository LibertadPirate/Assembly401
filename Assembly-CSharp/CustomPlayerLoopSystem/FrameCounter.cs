using System;
using System.Threading;
using UnityEngine;
using UnityEngine.LowLevel;

namespace CustomPlayerLoopSystem
{
	// Token: 0x02000D03 RID: 3331
	public struct FrameCounter
	{
		// Token: 0x17000E8F RID: 3727
		// (get) Token: 0x06006769 RID: 26473 RVA: 0x001BD225 File Offset: 0x001BB425
		public static int CurrentFrame
		{
			get
			{
				return FrameCounter.CurrentFrame_1;
			}
		}

		// Token: 0x0600676A RID: 26474 RVA: 0x004273B8 File Offset: 0x004255B8
		public static PlayerLoopSystem GetNewSystem()
		{
			return new PlayerLoopSystem
			{
				type = typeof(FrameCounter),
				updateDelegate = new PlayerLoopSystem.UpdateFunction(FrameCounter.UpdateFunction)
			};
		}

		// Token: 0x0600676B RID: 26475 RVA: 0x001BD22C File Offset: 0x001BB42C
		public static void UpdateFunction()
		{
			Interlocked.Exchange(ref FrameCounter.CurrentFrame_1, Time.frameCount);
		}

		// Token: 0x04005A98 RID: 23192
		[NonSerialized]
		public static int CurrentFrame_1;
	}
}
