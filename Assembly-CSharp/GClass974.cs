using System;
using System.Collections.Generic;

// Token: 0x020008AB RID: 2219
public class GClass974 : IComparer<StencilShadow>
{
	// Token: 0x0600484D RID: 18509 RVA: 0x001A7EC1 File Offset: 0x001A60C1
	public int Compare(StencilShadow x, StencilShadow y)
	{
		if (x.ActualDrawPriority == y.ActualDrawPriority)
		{
			if (x == y)
			{
				return 0;
			}
			if (x.GetInstanceID() >= y.GetInstanceID())
			{
				return 1;
			}
			return -1;
		}
		else
		{
			if (x.ActualDrawPriority >= y.ActualDrawPriority)
			{
				return 1;
			}
			return -1;
		}
	}
}
