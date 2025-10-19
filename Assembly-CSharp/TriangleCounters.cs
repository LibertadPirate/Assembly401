using System;
using System.Collections.Generic;

// Token: 0x02000215 RID: 533
[Serializable]
public class TriangleCounters
{
	// Token: 0x1700034D RID: 845
	// (get) Token: 0x06000CB9 RID: 3257 RVA: 0x0017E0C8 File Offset: 0x0017C2C8
	public int Count
	{
		get
		{
			return this.Counters.Count;
		}
	}

	// Token: 0x06000CBA RID: 3258 RVA: 0x0017E0D5 File Offset: 0x0017C2D5
	public void Clear()
	{
		this.Counters = new List<TriangleCounter>();
	}

	// Token: 0x04000B17 RID: 2839
	public List<TriangleCounter> Counters = new List<TriangleCounter>();
}
