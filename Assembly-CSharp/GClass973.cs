using System;
using System.Collections.Generic;

// Token: 0x020008A5 RID: 2213
public class GClass973 : IComparer<AnalyticSource>
{
	// Token: 0x0600480B RID: 18443 RVA: 0x001A7BCC File Offset: 0x001A5DCC
	public int Compare(AnalyticSource x, AnalyticSource y)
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
